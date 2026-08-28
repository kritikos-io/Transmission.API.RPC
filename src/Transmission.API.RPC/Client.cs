namespace Kritikos.Transmission.API.RPC;

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;

using Kritikos.Transmission.API.RPC.Arguments;
using Kritikos.Transmission.API.RPC.Common;
using Kritikos.Transmission.API.RPC.Entity;

/// <summary>
/// Transmission client.
/// </summary>
public class Client : ITransmissionClient
{
  /// <summary>
  /// Maximum number of times a request is retried after a 409 (stale session ID).
  /// </summary>
  private const int MaxSessionRetries = 3;

  /// <summary>
  /// Maximum number of times a request is retried after a transient network failure.
  /// </summary>
  private const int MaxTransientRetries = 5;

  /// <summary>
  /// First RPC semver that speaks JSON-RPC 2.0 (Transmission 4.1.0).
  /// </summary>
  private const int JsonRpcMajorVersion = 6;

  private readonly HttpClient httpClient;
  private readonly string? authorization;
  private readonly bool needAuthorization;
  private readonly TransmissionProtocol requestedProtocol;
  private readonly Lock sessionLock = new();
  private readonly Lock tagLock = new();
  private readonly Lock negotiationLock = new();

  private TransmissionProtocol activeProtocol;
  private volatile bool protocolNegotiated;
  private Task? negotiationTask;

  /// <summary>
  /// Initializes a new instance of the <see cref="Client"/> class.
  /// Initialize client.
  /// <example>For example
  /// <code>
  /// new Kritikos.Transmission.API.RPC.Client("https://website.com:9091/transmission/rpc")
  /// </code>
  /// </example>
  /// </summary>
  /// <param name="url">URL to Transmission RPC API. Often it looks like schema://host:port/transmission/rpc. </param>
  /// <param name="sessionID">Session ID.</param>
  /// <param name="login">Login.</param>
  /// <param name="password">Password.</param>
  /// <param name="protocol">Wire protocol to use; defaults to negotiating one against the daemon.</param>
  public Client(
    string url,
    string? sessionID = null,
    string? login = null,
    string? password = null,
    TransmissionProtocol protocol = TransmissionProtocol.Auto)
      : this(url, null, sessionID, login, password, protocol)
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="Client"/> class.
  /// Initialize client with a custom <see cref="HttpClient"/>.
  /// </summary>
  /// <param name="url">URL to Transmission RPC API. Often it looks like schema://host:port/transmission/rpc. </param>
  /// <param name="httpClient">
  /// Custom HttpClient instance, or <see langword="null"/> to build one internally.
  /// A supplied instance keeps its own connection pooling: it does not inherit the
  /// internal <c>PooledConnectionLifetime = TimeSpan.Zero</c>. Transmission aggressively
  /// closes keep-alive connections, so without that setting rapid back-to-back requests
  /// fail intermittently with <c>HttpIOException: ResponseEnded</c>.
  /// </param>
  /// <param name="sessionID">Session ID.</param>
  /// <param name="login">Login.</param>
  /// <param name="password">Password.</param>
  /// <param name="protocol">Wire protocol to use; defaults to negotiating one against the daemon.</param>
  public Client(
    string url,
    HttpClient? httpClient,
    string? sessionID = null,
    string? login = null,
    string? password = null,
    TransmissionProtocol protocol = TransmissionProtocol.Auto)
  {
    this.Url = url;
    this.SessionID = sessionID;
    this.requestedProtocol = protocol;

    // Auto starts on the bespoke protocol: it is understood by every daemon
    // version, including the 4.1.x line, so the probe below can only ever be an
    // upgrade and never a hard failure.
    this.activeProtocol = protocol == TransmissionProtocol.JsonRpc
      ? TransmissionProtocol.JsonRpc
      : TransmissionProtocol.Bespoke;
    this.protocolNegotiated = protocol != TransmissionProtocol.Auto;

    // When no HttpClient is supplied, build one with a short pooled-connection
    // lifetime. Transmission aggressively closes keep-alive connections; without
    // this, HttpClient's default pool hands out half-dead sockets that fail
    // mid-response with HttpIOException: ResponseEnded under rapid back-to-back
    // requests.
    this.httpClient = httpClient ?? new HttpClient(new SocketsHttpHandler
    {
      // Zero disables connection pooling entirely — each request uses a
      // fresh TCP connection, avoiding stale-socket ResponseEnded errors.
      PooledConnectionLifetime = TimeSpan.Zero,
    });

    if (!string.IsNullOrWhiteSpace(login))
    {
      var authBytes = Encoding.UTF8.GetBytes(login + ":" + password);
      var encoded = Convert.ToBase64String(authBytes);

      this.authorization = "Basic " + encoded;
      this.needAuthorization = true;
    }
  }

  /// <summary>
  /// Gets url to service.
  /// </summary>
  public string Url { get; }

  /// <summary>
  /// Gets session ID.
  /// </summary>
  public string? SessionID { get; private set; }

  /// <summary>
  /// Gets the protocol requested at construction time.
  /// </summary>
  public TransmissionProtocol Protocol => requestedProtocol;

  /// <summary>
  /// Gets the protocol currently in use. With <see cref="TransmissionProtocol.Auto"/>
  /// this stays <see cref="TransmissionProtocol.Bespoke"/> until the first request
  /// has negotiated the daemon's RPC version.
  /// </summary>
  public TransmissionProtocol ActiveProtocol => activeProtocol;

  /// <summary>
  /// Gets current Tag.
  /// </summary>
  public long CurrentTag { get; private set; }

  /// <summary>
  /// Sends the <c>session-close</c> RPC (API spec §4.5).
  /// <para>
  /// The spec describes this method as "tells the Transmission session to shut
  /// down", but empirically it can behave as a no-op on some daemon versions:
  /// the daemon keeps running and the CSRF <c>X-Transmission-Session-Id</c> is
  /// not rotated. Use <see cref="ResetSessionId"/> to clear the client-side
  /// token and force a fresh handshake without relying on daemon behavior.
  /// </para>
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task CloseSessionAsync()
  {
    var request = new TransmissionRequest("session-close");
    await SendRequestAsync(request);
    ResetSessionId();
  }

  /// <summary>
  /// Clears the cached <c>X-Transmission-Session-Id</c> CSRF token on the
  /// client so that the next RPC request performs a fresh handshake via the
  /// 409 retry flow. Client-side only — does not contact the daemon.
  /// </summary>
  public void ResetSessionId()
  {
    lock (sessionLock)
    {
      SessionID = null;
    }
  }

  /// <summary>
  /// Set information to current session (API: session-set).
  /// </summary>
  /// <param name="settings">New session settings.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task SetSessionSettingsAsync(SessionSettings settings)
  {
    var request = new TransmissionRequest("session-set", settings);
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Get session stat.
  /// </summary>
  /// <returns>Session stat.</returns>
  public async Task<Statistic?> GetSessionStatisticAsync()
  {
    var request = new TransmissionRequest("session-stats");
    var response = await SendRequestAsync(request);
    return response?.Deserialize<Statistic>();
  }

  /// <summary>
  /// Get information of current session (API: session-get).
  /// </summary>
  /// <returns>Session information.</returns>
  public async Task<SessionInfo?> GetSessionInformationAsync()
  {
    var request = new TransmissionRequest("session-get");
    var response = await SendRequestAsync(request);
    return response?.Deserialize<SessionInfo>();
  }

  /// <summary>
  /// Get information of current session (API: session-get).
  /// </summary>
  /// <param name="fields">Optional fields of session information.</param>
  /// <returns>Session information.</returns>
  public async Task<SessionInfo?> GetSessionInformationAsync(string[] fields)
  {
    var arguments = new Dictionary<string, object> { { "fields", fields } };

    var request = new TransmissionRequest("session-get", arguments);
    var response = await SendRequestAsync(request);
    return response?.Deserialize<SessionInfo>();
  }

  /// <summary>
  /// Add torrent (API: torrent-add).
  /// </summary>
  /// <param name="torrent">The torrent to add, identified by either a metainfo blob or a filename/magnet link.</param>
  /// <returns>Torrent info (ID, Name and HashString).</returns>
  public async Task<NewTorrentInfo?> TorrentAddAsync(NewTorrent torrent)
  {
    if (string.IsNullOrWhiteSpace(torrent.Metainfo) && string.IsNullOrWhiteSpace(torrent.Filename))
    {
      throw new ArgumentException("Either \"filename\" or \"metainfo\" must be included.");
    }

    var request = new TransmissionRequest("torrent-add", torrent);
    var response = await SendRequestAsync(request);

    if (response?.Arguments == null)
    {
      return null;
    }

    NewTorrentInfo? result = null;

    if (response.TryGetArgument("torrent-duplicate", out var dupElement))
    {
      result = dupElement.Deserialize<NewTorrentInfo>(CommunicateBase.OptionsFor(response.Protocol));
      if (result != null)
      {
        result.Duplicate = true;
      }
    }
    else if (response.TryGetArgument("torrent-added", out var addElement))
    {
      result = addElement.Deserialize<NewTorrentInfo>(CommunicateBase.OptionsFor(response.Protocol));
      if (result != null)
      {
        result.Duplicate = false;
      }
    }

    return result;
  }

  /// <summary>
  /// Set torrent params (API: torrent-set).
  /// </summary>
  /// <param name="settings">Torrent settings.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentSetAsync(TorrentSettings settings)
  {
    var request = new TransmissionRequest("torrent-set", settings);
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Get fields of recently active torrents (API: torrent-get).
  /// </summary>
  /// <param name="fields">Fields of torrents.</param>
  /// <returns>Torrents info.</returns>
  public async Task<TransmissionTorrents?> TorrentGetRecentlyActiveAsync(string[] fields)
  {
    var arguments = new Dictionary<string, object>
          {
              { "fields", fields },
              { "ids", "recently-active" },
          };

    var request = new TransmissionRequest("torrent-get", arguments);
    var response = await SendRequestAsync(request);
    return response?.Deserialize<TransmissionTorrents>();
  }

  /// <summary>
  /// Get fields of torrents from ids (API: torrent-get).
  /// </summary>
  /// <param name="fields">Fields of torrents.</param>
  /// <param name="ids">IDs of torrents (null or empty for get all torrents).</param>
  /// <returns>Torrents info.</returns>
  public async Task<TransmissionTorrents?> TorrentGetAsync(string[] fields, params long[] ids)
  {
    var arguments = new Dictionary<string, object> { { "fields", fields } };

    if (ids != null && ids.Length > 0)
    {
      arguments.Add("ids", ids);
    }

    var request = new TransmissionRequest("torrent-get", arguments);
    var response = await SendRequestAsync(request);
    return response?.Deserialize<TransmissionTorrents>();
  }

  /// <summary>
  /// Remove torrents (API: torrent-remove).
  /// </summary>
  /// <param name="ids">Torrents id.</param>
  /// <param name="deleteData">Remove data.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentRemoveAsync(long[] ids, bool deleteData = false)
  {
    var arguments = new Dictionary<string, object>
          {
              { "ids", ids },
              { "delete-local-data", deleteData },
          };

    var request = new TransmissionRequest("torrent-remove", arguments);
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Start torrents (API: torrent-start).
  /// </summary>
  /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentStartAsync(object[] ids)
  {
    var request = new TransmissionRequest("torrent-start", new Dictionary<string, object> { { "ids", ids } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Start recently active torrents (API: torrent-start).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentStartRecentlyActiveAsync()
  {
    var request = new TransmissionRequest("torrent-start", new Dictionary<string, object> { { "ids", "recently-active" } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Start now torrents (API: torrent-start-now).
  /// </summary>
  /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentStartNowAsync(object[] ids)
  {
    var request = new TransmissionRequest("torrent-start-now", new Dictionary<string, object> { { "ids", ids } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Start now recently active torrents (API: torrent-start-now).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentStartNowRecentlyActiveAsync()
  {
    var request = new TransmissionRequest("torrent-start-now", new Dictionary<string, object> { { "ids", "recently-active" } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Stop torrents (API: torrent-stop).
  /// </summary>
  /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentStopAsync(object[] ids)
  {
    var request = new TransmissionRequest("torrent-stop", new Dictionary<string, object> { { "ids", ids } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Stop recently active torrents (API: torrent-stop).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentStopRecentlyActiveAsync()
  {
    var request = new TransmissionRequest("torrent-stop", new Dictionary<string, object> { { "ids", "recently-active" } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Verify torrents (API: torrent-verify).
  /// </summary>
  /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentVerifyAsync(object[] ids)
  {
    var request = new TransmissionRequest("torrent-verify", new Dictionary<string, object> { { "ids", ids } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Verify recently active torrents (API: torrent-verify).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentVerifyRecentlyActiveAsync()
  {
    var request = new TransmissionRequest("torrent-verify", new Dictionary<string, object> { { "ids", "recently-active" } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Reannounce torrents (API: torrent-reannounce).
  /// </summary>
  /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentReannounceAsync(object[] ids)
  {
    var request = new TransmissionRequest("torrent-reannounce", new Dictionary<string, object> { { "ids", ids } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Reannounce recently active torrents (API: torrent-reannounce).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentReannounceRecentlyActiveAsync()
  {
    var request = new TransmissionRequest("torrent-reannounce", new Dictionary<string, object> { { "ids", "recently-active" } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Move torrents in queue on top (API: queue-move-top).
  /// </summary>
  /// <param name="ids">Torrents id.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentQueueMoveTopAsync(long[] ids)
  {
    var request = new TransmissionRequest("queue-move-top", new Dictionary<string, object> { { "ids", ids } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Move up torrents in queue (API: queue-move-up).
  /// </summary>
  /// <param name="ids">Torrents id.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentQueueMoveUpAsync(long[] ids)
  {
    var request = new TransmissionRequest("queue-move-up", new Dictionary<string, object> { { "ids", ids } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Move down torrents in queue (API: queue-move-down).
  /// </summary>
  /// <param name="ids">Torrents id.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentQueueMoveDownAsync(long[] ids)
  {
    var request = new TransmissionRequest("queue-move-down", new Dictionary<string, object> { { "ids", ids } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Move torrents to bottom in queue  (API: queue-move-bottom).
  /// </summary>
  /// <param name="ids">Torrents id.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentQueueMoveBottomAsync(long[] ids)
  {
    var request = new TransmissionRequest("queue-move-bottom", new Dictionary<string, object> { { "ids", ids } });
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Set new location for torrents files (API: torrent-set-location).
  /// </summary>
  /// <param name="ids">Torrent ids.</param>
  /// <param name="location">The new torrent location.</param>
  /// <param name="move">Move from previous location.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task TorrentSetLocationAsync(long[] ids, string location, bool move)
  {
    var arguments = new Dictionary<string, object>
          {
              { "ids", ids },
              { "location", location },
              { "move", move },
          };

    var request = new TransmissionRequest("torrent-set-location", arguments);
    await SendRequestAsync(request);
  }

  /// <summary>
  /// Rename a file or directory in a torrent (API: torrent-rename-path).
  /// </summary>
  /// <param name="id">The torrent whose path will be renamed.</param>
  /// <param name="path">The path to the file or folder that will be renamed.</param>
  /// <param name="name">The file or folder's new name.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task<RenameTorrentInfo?> TorrentRenamePathAsync(long id, string path, string name)
  {
    var arguments = new Dictionary<string, object>
          {
              { "ids", new long[] { id } },
              { "path", path },
              { "name", name },
          };

    var request = new TransmissionRequest("torrent-rename-path", arguments);
    var response = await SendRequestAsync(request);
    return response?.Deserialize<RenameTorrentInfo>();
  }

  /// <summary>
  /// Get bandwidth groups (API: group-get).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task<BandwidthGroup[]?> BandwidthGroupGetAsync()
  {
    var request = new TransmissionRequest("group-get");
    var response = await SendRequestAsync(request);
    return response?.Deserialize<BandwidthGroupsResponse>()?.Group;
  }

  /// <summary>
  /// Get bandwidth groups (API: group-get).
  /// </summary>
  /// <param name="groups">Optional names of groups to get.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task<BandwidthGroup[]?> BandwidthGroupGetAsync(string[] groups)
  {
    var arguments = new Dictionary<string, object> { { "group", groups } };

    var request = new TransmissionRequest("group-get", arguments);
    var response = await SendRequestAsync(request);
    return response?.Deserialize<BandwidthGroupsResponse>()?.Group;
  }

  /// <summary>
  /// Set bandwidth groups (API: group-set).
  /// </summary>
  /// <param name="group">A bandwidth group to set.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task BandwidthGroupSetAsync(BandwidthGroupSettings group)
  {
    var request = new TransmissionRequest("group-set", group);
    await SendRequestAsync(request);
  }

  /// <summary>
  /// See if your incoming peer port is accessible from the outside world (API: port-test).
  /// </summary>
  /// <param name="ipProtocol">
  /// Optional protocol to test, available from Transmission 4.1.0. Passing
  /// <see cref="PortTestProtocol.Unknown"/> or <see langword="null"/> leaves the choice to the
  /// daemon, preserving the pre-4.1.0 behaviour.
  /// </param>
  /// <returns>A Tuple with a boolean of whether the port test succeeded, and a PortTestProtocol enum of which protocol was used for the test.</returns>
  public async Task<Tuple<bool?, PortTestProtocol>> PortTestAsync(PortTestProtocol? ipProtocol = null)
  {
    var protocolArgument = ipProtocol switch
    {
      PortTestProtocol.IPv4 => "ipv4",
      PortTestProtocol.IPV6 => "ipv6",
      PortTestProtocol.Unknown => null,
      _ => null,
    };

    var request = protocolArgument is null
      ? new TransmissionRequest("port-test")
      : new TransmissionRequest("port-test", new Dictionary<string, object> { ["ipProtocol"] = protocolArgument });

    var response = await SendRequestAsync(request);

    bool? isOpen = null;
    PortTestProtocol protocol = PortTestProtocol.Unknown;

    if (response is not null)
    {
      if (response.TryGetArgument("port-is-open", out var openElement))
      {
        isOpen = openElement.GetBoolean();
      }

      if (response.TryGetArgument("ipProtocol", out var protocolElement) &&
          protocolElement.ValueKind == JsonValueKind.String)
      {
        protocol = protocolElement.GetString() switch
        {
          "ipv4" => PortTestProtocol.IPv4,
          "ipv6" => PortTestProtocol.IPV6,
          _ => PortTestProtocol.Unknown,
        };
      }
    }

    return new Tuple<bool?, PortTestProtocol>(isOpen, protocol);
  }

  /// <summary>
  /// Update blocklist (API: blocklist-update).
  /// </summary>
  /// <returns>Blocklist size.</returns>
  public async Task<long?> BlocklistUpdateAsync()
  {
    var request = new TransmissionRequest("blocklist-update");
    var response = await SendRequestAsync(request);

    if (response is not null && response.TryGetArgument("blocklist-size", out var element))
    {
      return element.GetInt64();
    }

    return null;
  }

  /// <summary>
  /// Get free space is available in a client-specified folder.
  /// </summary>
  /// <param name="path">The directory to query.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  public async Task<FreeSpace?> FreeSpaceAsync(string path)
  {
    var arguments = new Dictionary<string, object> { { "path", path } };

    var request = new TransmissionRequest("free-space", arguments);
    var response = await SendRequestAsync(request);
    return response?.Deserialize<FreeSpace>();
  }

  private async Task<TransmissionResponse?> SendRequestAsync(TransmissionRequest request)
  {
    await EnsureProtocolAsync();

    long tag;
    lock (tagLock)
    {
      tag = ++CurrentTag;
    }

    request.Tag = tag;

    for (int attempt = 0; attempt <= MaxSessionRetries; attempt++)
    {
      string? sessionId;
      lock (sessionLock)
      {
        sessionId = SessionID;
      }

      for (int retry = 0; retry <= MaxTransientRetries; retry++)
      {
        try
        {
          // Read once per attempt: a 409 can upgrade the protocol mid-flight, and
          // the response must be parsed with whatever the request was sent as.
          var protocol = activeProtocol;
          request.Protocol = protocol;

          var httpRequest = new HttpRequestMessage(HttpMethod.Post, Url);

          if (sessionId != null)
          {
            httpRequest.Headers.Add("X-Transmission-Session-Id", sessionId);
          }

          // Force a fresh TCP connection each request. Transmission
          // aggressively closes keep-alive connections, and HttpClient's
          // connection pool otherwise hands out half-dead sockets that
          // fail mid-response with HttpIOException: ResponseEnded.
          httpRequest.Headers.ConnectionClose = true;

          if (needAuthorization)
          {
            httpRequest.Headers.Add("Authorization", authorization);
          }

          var mediaType = protocol == TransmissionProtocol.JsonRpc
            ? "application/json"
            : "application/json-rpc";

          httpRequest.Content = new StringContent(request.ToJson(protocol), Encoding.UTF8, mediaType);

          using var httpResponse = await httpClient.SendAsync(httpRequest);

          if (httpResponse.IsSuccessStatusCode)
          {
            var responseString = await httpResponse.Content.ReadAsStringAsync();
            var result = TransmissionResponse.Parse(responseString, protocol);

            if (result.Result != "success")
            {
              throw new RequestFailedException(
                result.Result ?? "unknown error",
                result.ErrorCode,
                result.ErrorString);
            }

            return result;
          }
          else if (httpResponse.StatusCode == HttpStatusCode.Conflict)
          {
            // From RPC semver 6.0.0 the CSRF challenge also advertises the RPC
            // version, so Auto can upgrade without spending an extra round trip.
            if (httpResponse.Headers.TryGetValues("X-Transmission-Rpc-Version", out var versions))
            {
              ApplyRpcVersion(versions.FirstOrDefault());
            }

            if (httpResponse.Headers.TryGetValues("X-Transmission-Session-Id", out var values))
            {
              var newSessionId = values.First();
              lock (sessionLock)
              {
                SessionID = newSessionId;
              }
            }
            else
            {
              throw new SessionIdException();
            }

            // Break the inner retry loop to retry the outer loop with the new session ID
            break;
          }
          else
          {
            throw new HttpRequestException($"Unexpected status code: {httpResponse.StatusCode}");
          }
        }
        catch (HttpRequestException) when (retry < MaxTransientRetries)
        {
          await Task.Delay(TimeSpan.FromMilliseconds(250 * Math.Pow(2, retry)));
        }
        catch (IOException) when (retry < MaxTransientRetries)
        {
          // HttpIOException (ResponseEnded) can surface as a bare IOException
          // from ReadAsStringAsync when the server closes mid-stream — retry.
          await Task.Delay(TimeSpan.FromMilliseconds(250 * Math.Pow(2, retry)));
        }
      }
    }

    throw new SessionIdException();
  }

  private Task EnsureProtocolAsync()
  {
    if (protocolNegotiated)
    {
      return Task.CompletedTask;
    }

    lock (negotiationLock)
    {
      return negotiationTask ??= NegotiateProtocolAsync();
    }
  }

  private async Task NegotiateProtocolAsync()
  {
    // Set before the first await: the probe below re-enters SendRequestAsync, which
    // must see negotiation as already done rather than recurse into itself.
    protocolNegotiated = true;

    try
    {
      var info = await GetSessionInformationAsync();
      ApplyRpcVersion(info?.RpcVersionSemver);
    }
    catch (RequestFailedException)
    {
      // A daemon that refuses session-get stays on the bespoke default.
    }
  }

  private void ApplyRpcVersion(string? semver)
  {
    if (requestedProtocol != TransmissionProtocol.Auto || string.IsNullOrEmpty(semver))
    {
      return;
    }

    // Only a dotted semver is trusted. The older integer rpc-version (18 on
    // Transmission 4.0.x) would otherwise read as a major version well past the
    // JSON-RPC threshold and wrongly upgrade the connection.
    var separator = semver.IndexOf('.', StringComparison.Ordinal);
    if (separator <= 0)
    {
      return;
    }

    if (int.TryParse(
          semver.AsSpan(0, separator),
          NumberStyles.Integer,
          CultureInfo.InvariantCulture,
          out var major) &&
        major >= JsonRpcMajorVersion)
    {
      activeProtocol = TransmissionProtocol.JsonRpc;
    }
  }
}
