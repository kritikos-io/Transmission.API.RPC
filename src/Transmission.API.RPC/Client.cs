#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Kritikos.Transmission.API.RPC.Arguments;
using Kritikos.Transmission.API.RPC.Common;
using Kritikos.Transmission.API.RPC.Entity;

namespace Kritikos.Transmission.API.RPC
{
    /// <summary>
    /// Transmission client
    /// </summary>
    public class Client : ITransmissionClient
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient;
        private readonly string? _authorization;
        private readonly bool _needAuthorization;
        private readonly object _sessionLock = new();
        private readonly object _tagLock = new();

        /// <summary>
        /// Maximum number of times a request is retried after a 409 (stale session ID)
        /// </summary>
        private const int MaxSessionRetries = 3;

        /// <summary>
        /// Maximum number of times a request is retried after a transient network failure
        /// </summary>
        private const int MaxTransientRetries = 5;

        /// <summary>
        /// Url to service
        /// </summary>
        public string Url { get; }

        /// <summary>
        /// Session ID
        /// </summary>
        public string? SessionID { get; private set; }

        /// <summary>
        /// Current Tag
        /// </summary>
        public long CurrentTag { get; private set; }

        /// <summary>
        /// Initialize client
        /// <example>For example
        /// <code>
        /// new Kritikos.Transmission.API.RPC.Client("https://website.com:9091/transmission/rpc")
        /// </code>
        /// </example>
        /// </summary>
        /// <param name="url">URL to Transmission RPC API. Often it looks like schema://host:port/transmission/rpc </param>
        /// <param name="sessionID">Session ID</param>
        /// <param name="login">Login</param>
        /// <param name="password">Password</param>
        public Client(string url, string? sessionID = null, string? login = null, string? password = null)
            : this(url, null, sessionID, login, password)
        {
        }

        /// <summary>
        /// Initialize client with a custom <see cref="HttpClient"/>
        /// </summary>
        /// <param name="url">URL to Transmission RPC API. Often it looks like schema://host:port/transmission/rpc </param>
        /// <param name="httpClient">Custom HttpClient instance (if null, a new instance is created)</param>
        /// <param name="sessionID">Session ID</param>
        /// <param name="login">Login</param>
        /// <param name="password">Password</param>
        public Client(string url, HttpClient? httpClient, string? sessionID = null, string? login = null, string? password = null)
        {
            this.Url = url;
            this.SessionID = sessionID;

            // When no HttpClient is supplied, build one with a short pooled-connection
            // lifetime. Transmission aggressively closes keep-alive connections; without
            // this, HttpClient's default pool hands out half-dead sockets that fail
            // mid-response with HttpIOException: ResponseEnded under rapid back-to-back
            // requests.
            this._httpClient = httpClient ?? new HttpClient(new SocketsHttpHandler
            {
                // Zero disables connection pooling entirely — each request uses a
                // fresh TCP connection, avoiding stale-socket ResponseEnded errors.
                PooledConnectionLifetime = TimeSpan.Zero,
            });

            if (!string.IsNullOrWhiteSpace(login))
            {
                var authBytes = Encoding.UTF8.GetBytes(login + ":" + password);
                var encoded = Convert.ToBase64String(authBytes);

                this._authorization = "Basic " + encoded;
                this._needAuthorization = true;
            }
        }

        #region Session methods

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
            lock (_sessionLock)
            {
                SessionID = null;
            }
        }

        /// <summary>
        /// Set information to current session (API: session-set)
        /// </summary>
        /// <param name="settings">New session settings</param>
        public async Task SetSessionSettingsAsync(SessionSettings settings)
        {
            var request = new TransmissionRequest("session-set", settings);
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Get session stat
        /// </summary>
        /// <returns>Session stat</returns>
        public async Task<Statistic?> GetSessionStatisticAsync()
        {
            var request = new TransmissionRequest("session-stats");
            var response = await SendRequestAsync(request);
            return response?.Deserialize<Statistic>();
        }

        /// <summary>
        /// Get information of current session (API: session-get)
        /// </summary>
        /// <returns>Session information</returns>
        public async Task<SessionInfo?> GetSessionInformationAsync()
        {
            var request = new TransmissionRequest("session-get");
            var response = await SendRequestAsync(request);
            return response?.Deserialize<SessionInfo>();
        }

        /// <summary>
        /// Get information of current session (API: session-get)
        /// </summary>
        /// <param name="fields">Optional fields of session information</param>
        /// <returns>Session information</returns>
        public async Task<SessionInfo?> GetSessionInformationAsync(string[] fields)
        {
            var arguments = new Dictionary<string, object> { { "fields", fields } };

            var request = new TransmissionRequest("session-get", arguments);
            var response = await SendRequestAsync(request);
            return response?.Deserialize<SessionInfo>();
        }

        #endregion

        #region Torrents methods

        /// <summary>
        /// Add torrent (API: torrent-add)
        /// </summary>
        /// <returns>Torrent info (ID, Name and HashString)</returns>
        public async Task<NewTorrentInfo?> TorrentAddAsync(NewTorrent torrent)
        {
            if (string.IsNullOrWhiteSpace(torrent.Metainfo) && string.IsNullOrWhiteSpace(torrent.Filename))
                throw new ArgumentException("Either \"filename\" or \"metainfo\" must be included.");

            var request = new TransmissionRequest("torrent-add", torrent);
            var response = await SendRequestAsync(request);

            if (response?.Arguments == null)
                return null;

            NewTorrentInfo? result = null;

            if (response.Arguments.TryGetValue("torrent-duplicate", out var dupValue) && dupValue is JsonElement dupElement)
            {
                result = dupElement.Deserialize<NewTorrentInfo>(CommunicateBase.EntityOptions);
                if (result != null)
                    result.Duplicate = true;
            }
            else if (response.Arguments.TryGetValue("torrent-added", out var addValue) && addValue is JsonElement addElement)
            {
                result = addElement.Deserialize<NewTorrentInfo>(CommunicateBase.EntityOptions);
                if (result != null)
                    result.Duplicate = false;
            }

            return result;
        }

        /// <summary>
        /// Set torrent params (API: torrent-set)
        /// </summary>
        /// <param name="settings">Torrent settings</param>
        public async Task TorrentSetAsync(TorrentSettings settings)
        {
            var request = new TransmissionRequest("torrent-set", settings);
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Get fields of recently active torrents (API: torrent-get)
        /// </summary>
        /// <param name="fields">Fields of torrents</param>
        /// <returns>Torrents info</returns>
        public async Task<TransmissionTorrents?> TorrentGetRecentlyActiveAsync(string[] fields)
        {
            var arguments = new Dictionary<string, object>
            {
                { "fields", fields },
                { "ids", "recently-active" }
            };

            var request = new TransmissionRequest("torrent-get", arguments);
            var response = await SendRequestAsync(request);
            return response?.Deserialize<TransmissionTorrents>();
        }

        /// <summary>
        /// Get fields of torrents from ids (API: torrent-get)
        /// </summary>
        /// <param name="fields">Fields of torrents</param>
        /// <param name="ids">IDs of torrents (null or empty for get all torrents)</param>
        /// <returns>Torrents info</returns>
        public async Task<TransmissionTorrents?> TorrentGetAsync(string[] fields, params long[] ids)
        {
            var arguments = new Dictionary<string, object> { { "fields", fields } };

            if (ids != null && ids.Length > 0)
                arguments.Add("ids", ids);

            var request = new TransmissionRequest("torrent-get", arguments);
            var response = await SendRequestAsync(request);
            return response?.Deserialize<TransmissionTorrents>();
        }

        /// <summary>
        /// Remove torrents (API: torrent-remove)
        /// </summary>
        /// <param name="ids">Torrents id</param>
        /// <param name="deleteData">Remove data</param>
        public async Task TorrentRemoveAsync(long[] ids, bool deleteData = false)
        {
            var arguments = new Dictionary<string, object>
            {
                { "ids", ids },
                { "delete-local-data", deleteData }
            };

            var request = new TransmissionRequest("torrent-remove", arguments);
            await SendRequestAsync(request);
        }

        #region Torrent Start

        /// <summary>
        /// Start torrents (API: torrent-start)
        /// </summary>
        /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both</param>
        public async Task TorrentStartAsync(object[] ids)
        {
            var request = new TransmissionRequest("torrent-start", new Dictionary<string, object> { { "ids", ids } });
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Start recently active torrents (API: torrent-start)
        /// </summary>
        public async Task TorrentStartRecentlyActiveAsync()
        {
            var request = new TransmissionRequest("torrent-start", new Dictionary<string, object> { { "ids", "recently-active" } });
            await SendRequestAsync(request);
        }

        #endregion

        #region Torrent Start Now

        /// <summary>
        /// Start now torrents (API: torrent-start-now)
        /// </summary>
        /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both</param>
        public async Task TorrentStartNowAsync(object[] ids)
        {
            var request = new TransmissionRequest("torrent-start-now", new Dictionary<string, object> { { "ids", ids } });
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Start now recently active torrents (API: torrent-start-now)
        /// </summary>
        public async Task TorrentStartNowRecentlyActiveAsync()
        {
            var request = new TransmissionRequest("torrent-start-now", new Dictionary<string, object> { { "ids", "recently-active" } });
            await SendRequestAsync(request);
        }

        #endregion

        #region Torrent Stop

        /// <summary>
        /// Stop torrents (API: torrent-stop)
        /// </summary>
        /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both</param>
        public async Task TorrentStopAsync(object[] ids)
        {
            var request = new TransmissionRequest("torrent-stop", new Dictionary<string, object> { { "ids", ids } });
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Stop recently active torrents (API: torrent-stop)
        /// </summary>
        public async Task TorrentStopRecentlyActiveAsync()
        {
            var request = new TransmissionRequest("torrent-stop", new Dictionary<string, object> { { "ids", "recently-active" } });
            await SendRequestAsync(request);
        }

        #endregion

        #region Torrent Verify

        /// <summary>
        /// Verify torrents (API: torrent-verify)
        /// </summary>
        /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both</param>
        public async Task TorrentVerifyAsync(object[] ids)
        {
            var request = new TransmissionRequest("torrent-verify", new Dictionary<string, object> { { "ids", ids } });
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Verify recently active torrents (API: torrent-verify)
        /// </summary>
        public async Task TorrentVerifyRecentlyActiveAsync()
        {
            var request = new TransmissionRequest("torrent-verify", new Dictionary<string, object> { { "ids", "recently-active" } });
            await SendRequestAsync(request);
        }

        #endregion

        #region Torrent Reannounce

        /// <summary>
        /// Reannounce torrents (API: torrent-reannounce)
        /// </summary>
        /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both</param>
        public async Task TorrentReannounceAsync(object[] ids)
        {
            var request = new TransmissionRequest("torrent-reannounce", new Dictionary<string, object> { { "ids", ids } });
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Reannounce recently active torrents (API: torrent-reannounce)
        /// </summary>
        public async Task TorrentReannounceRecentlyActiveAsync()
        {
            var request = new TransmissionRequest("torrent-reannounce", new Dictionary<string, object> { { "ids", "recently-active" } });
            await SendRequestAsync(request);
        }

        #endregion

        #region Torrent Queue

        /// <summary>
        /// Move torrents in queue on top (API: queue-move-top)
        /// </summary>
        /// <param name="ids">Torrents id</param>
        public async Task TorrentQueueMoveTopAsync(long[] ids)
        {
            var request = new TransmissionRequest("queue-move-top", new Dictionary<string, object> { { "ids", ids } });
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Move up torrents in queue (API: queue-move-up)
        /// </summary>
        /// <param name="ids"></param>
        public async Task TorrentQueueMoveUpAsync(long[] ids)
        {
            var request = new TransmissionRequest("queue-move-up", new Dictionary<string, object> { { "ids", ids } });
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Move down torrents in queue (API: queue-move-down)
        /// </summary>
        /// <param name="ids"></param>
        public async Task TorrentQueueMoveDownAsync(long[] ids)
        {
            var request = new TransmissionRequest("queue-move-down", new Dictionary<string, object> { { "ids", ids } });
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Move torrents to bottom in queue  (API: queue-move-bottom)
        /// </summary>
        /// <param name="ids"></param>
        public async Task TorrentQueueMoveBottomAsync(long[] ids)
        {
            var request = new TransmissionRequest("queue-move-bottom", new Dictionary<string, object> { { "ids", ids } });
            await SendRequestAsync(request);
        }

        #endregion

        /// <summary>
        /// Set new location for torrents files (API: torrent-set-location)
        /// </summary>
        /// <param name="ids">Torrent ids</param>
        /// <param name="location">The new torrent location</param>
        /// <param name="move">Move from previous location</param>
        public async Task TorrentSetLocationAsync(long[] ids, string location, bool move)
        {
            var arguments = new Dictionary<string, object>
            {
                { "ids", ids },
                { "location", location },
                { "move", move }
            };

            var request = new TransmissionRequest("torrent-set-location", arguments);
            await SendRequestAsync(request);
        }

        /// <summary>
        /// Rename a file or directory in a torrent (API: torrent-rename-path)
        /// </summary>
        /// <param name="id">The torrent whose path will be renamed</param>
        /// <param name="path">The path to the file or folder that will be renamed</param>
        /// <param name="name">The file or folder's new name</param>
        public async Task<RenameTorrentInfo?> TorrentRenamePathAsync(long id, string path, string name)
        {
            var arguments = new Dictionary<string, object>
            {
                { "ids", new long[] { id } },
                { "path", path },
                { "name", name }
            };

            var request = new TransmissionRequest("torrent-rename-path", arguments);
            var response = await SendRequestAsync(request);
            return response?.Deserialize<RenameTorrentInfo>();
        }

        #endregion

        #region Bandwidth Groups

        /// <summary>
        /// Get bandwidth groups (API: group-get)
        /// </summary>
        /// <returns></returns>
        public async Task<BandwidthGroup[]?> BandwidthGroupGetAsync()
        {
            var request = new TransmissionRequest("group-get");
            var response = await SendRequestAsync(request);
            return response?.Deserialize<BandwidthGroupsResponse>()?.Group;
        }

        /// <summary>
        /// Get bandwidth groups (API: group-get)
        /// </summary>
        /// <param name="groups">Optional names of groups to get</param>
        /// <returns></returns>
        public async Task<BandwidthGroup[]?> BandwidthGroupGetAsync(string[] groups)
        {
            var arguments = new Dictionary<string, object> { { "group", groups } };

            var request = new TransmissionRequest("group-get", arguments);
            var response = await SendRequestAsync(request);
            return response?.Deserialize<BandwidthGroupsResponse>()?.Group;
        }

        /// <summary>
        /// Set bandwidth groups (API: group-set)
        /// </summary>
        /// <param name="group">A bandwidth group to set</param>
        public async Task BandwidthGroupSetAsync(BandwidthGroupSettings group)
        {
            var request = new TransmissionRequest("group-set", group);
            await SendRequestAsync(request);
        }

        #endregion

        #region System

        /// <summary>
        /// See if your incoming peer port is accessible from the outside world (API: port-test)
        /// </summary>
        /// <returns>A Tuple with a boolean of whether the port test succeeded, and a PortTestProtocol enum of which protocol was used for the test</returns>
        public async Task<Tuple<bool?, PortTestProtocol>> PortTestAsync()
        {
            var request = new TransmissionRequest("port-test");
            var response = await SendRequestAsync(request);

            bool? isOpen = null;
            PortTestProtocol protocol = PortTestProtocol.Unknown;

            if (response?.Arguments != null)
            {
                if (response.Arguments.TryGetValue("port-is-open", out var openValue) && openValue is JsonElement openElement)
                    isOpen = openElement.GetBoolean();

                if (response.Arguments.TryGetValue("ipProtocol", out var protocolValue) &&
                    protocolValue is JsonElement protocolElement &&
                    protocolElement.ValueKind == JsonValueKind.String)
                {
                    protocol = protocolElement.GetString() switch
                    {
                        "ipv4" => PortTestProtocol.IPv4,
                        "ipv6" => PortTestProtocol.IPV6,
                        _ => PortTestProtocol.Unknown
                    };
                }
            }

            return new Tuple<bool?, PortTestProtocol>(isOpen, protocol);
        }

        /// <summary>
        /// Update blocklist (API: blocklist-update)
        /// </summary>
        /// <returns>Blocklist size</returns>
        public async Task<long?> BlocklistUpdateAsync()
        {
            var request = new TransmissionRequest("blocklist-update");
            var response = await SendRequestAsync(request);

            if (response?.Arguments != null &&
                response.Arguments.TryGetValue("blocklist-size", out var value) &&
                value is JsonElement element)
                return element.GetInt64();

            return null;
        }

        /// <summary>
        /// Get free space is available in a client-specified folder.
        /// </summary>
        /// <param name="path">The directory to query</param>
        public async Task<FreeSpace?> FreeSpaceAsync(string path)
        {
            var arguments = new Dictionary<string, object> { { "path", path } };

            var request = new TransmissionRequest("free-space", arguments);
            var response = await SendRequestAsync(request);
            return response?.Deserialize<FreeSpace>();
        }

        #endregion

        private async Task<TransmissionResponse?> SendRequestAsync(TransmissionRequest request)
        {
            long tag;
            lock (_tagLock)
            {
                tag = ++CurrentTag;
            }
            request.Tag = tag;

            for (int attempt = 0; attempt <= MaxSessionRetries; attempt++)
            {
                string? sessionId;
                lock (_sessionLock)
                {
                    sessionId = SessionID;
                }

                for (int retry = 0; retry <= MaxTransientRetries; retry++)
                {
                    try
                    {
                        var httpRequest = new HttpRequestMessage(HttpMethod.Post, Url);

                        if (sessionId != null)
                            httpRequest.Headers.Add("X-Transmission-Session-Id", sessionId);

                        // Force a fresh TCP connection each request. Transmission
                        // aggressively closes keep-alive connections, and HttpClient's
                        // connection pool otherwise hands out half-dead sockets that
                        // fail mid-response with HttpIOException: ResponseEnded.
                        httpRequest.Headers.ConnectionClose = true;

                        if (_needAuthorization)
                            httpRequest.Headers.Add("Authorization", _authorization);

                        httpRequest.Content = new StringContent(request.ToJson(), Encoding.UTF8, "application/json-rpc");

                        using var httpResponse = await _httpClient.SendAsync(httpRequest);

                        if (httpResponse.IsSuccessStatusCode)
                        {
                            var responseString = await httpResponse.Content.ReadAsStringAsync();
                            var result = JsonSerializer.Deserialize<TransmissionResponse>(responseString, _jsonOptions);

                            if (result?.Result != "success")
                                throw new RequestFailedException(result?.Result ?? "unknown error");

                            return result;
                        }
                        else if (httpResponse.StatusCode == HttpStatusCode.Conflict)
                        {
                            if (httpResponse.Headers.TryGetValues("X-Transmission-Session-Id", out var values))
                            {
                                var newSessionId = values.First();
                                lock (_sessionLock)
                                {
                                    SessionID = newSessionId;
                                }
                            }
                            else
                                throw new SessionIdException();

                            // Break the inner retry loop to retry the outer loop with the new session ID
                            break;
                        }
                        else
                            throw new HttpRequestException($"Unexpected status code: {httpResponse.StatusCode}");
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
    }
}
