namespace Kritikos.Transmission.API.RPC.Tests;

using System.Security.Cryptography;

using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

using Kritikos.Transmission.API.RPC.Arguments;
using Kritikos.Transmission.API.RPC.Common;
using Kritikos.Transmission.API.RPC.Entity;

/// <summary>
/// Integration tests for <see cref="Client"/>. A disposable Transmission daemon is started
/// once for the class via Testcontainers, so the only prerequisite is a running Docker engine.
/// The image is pinned to a 4.1.x release, whose RPC semver is 6.0.0, so the default
/// <see cref="TransmissionProtocol.Auto"/> negotiation resolves to JSON-RPC and the whole
/// suite exercises that transport. <see cref="ClientLegacyDaemonTests"/> covers the 4.0.x half
/// of the matrix.
/// </summary>
[NotInParallel]
public class ClientTests
{
  private const string ModernImage = "linuxserver/transmission:4.1.3-r0-ls359";
  private const string TorrentFilePath = "./Data/ubuntu-10.04.4-server-amd64.iso.torrent";
  private const int RpcPort = 9091;

  private static IContainer? container;
  private static Client? client;
  private static string? rpcUrl;
  private static long torrentId;
  private static string? torrentHashString;

  private static Client Client => client!;

  [Before(Class)]
  public static async Task StartDaemonAsync()
  {
    if (!File.Exists(TorrentFilePath))
    {
      throw new FileNotFoundException("Torrent file not found", TorrentFilePath);
    }

    container = new ContainerBuilder(ModernImage)
        .WithEnvironment("PUID", "1000")
        .WithEnvironment("PGID", "1000")
        .WithEnvironment("TZ", "UTC")
        .WithPortBinding(RpcPort, true)
        .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r
            .ForPort(RpcPort)
            .ForPath("/transmission/web/")))
        .Build();

    await container.StartAsync();

    // Literal IPv4, not "localhost": Docker publishes the port on IPv4 only, so
    // resolving "localhost" tries ::1 first and burns a ~21s TCP SYN timeout per
    // request before falling back.
    var host = container.Hostname == "localhost" ? "127.0.0.1" : container.Hostname;
    var url = $"http://{host}:{container.GetMappedPublicPort(RpcPort)}/transmission/rpc";
    rpcUrl = url;

    // Use Client's default HttpClient (zero pooled-connection lifetime).
    // Transmission closes keep-alive connections aggressively, so a
    // persistent pool would hand out stale sockets that fail with
    // HttpIOException: ResponseEnded, or return empty query results
    // tied to an invalidated server-side session.
    client = new Client(url);

    var filebytes = await File.ReadAllBytesAsync(TorrentFilePath);
    var encodedData = Convert.ToBase64String(filebytes);

    var torrent = new NewTorrent
    {
      Metainfo = encodedData,
      Paused = true,
    };

    var info = await Client.TorrentAddAsync(torrent);
    torrentId = info!.Id;
    torrentHashString = info.HashString;
  }

  [After(Class)]
  public static async Task StopDaemonAsync()
  {
    if (container is not null)
    {
      await container.DisposeAsync();
    }
  }

  [Test]
  public async Task TorrentAddAsync_TorrentFile_ReturnsIdAndHash()
  {
    await Assert.That(torrentId).IsNotEqualTo(0);
    await Assert.That(torrentHashString).IsNotNull();
  }

  [Test]
  public async Task TorrentAddAsync_MagnetLink_ReturnsTorrentWithId()
  {
    var randomHash = Convert.ToHexString(RandomNumberGenerator.GetBytes(20));
    var torrent = new NewTorrent
    {
      Filename = $"magnet:?xt=urn:btih:{randomHash}&dn=magnet-add-test",
      Paused = true,
    };

    var addedTorrent = await Client.TorrentAddAsync(torrent);

    await Assert.That(addedTorrent).IsNotNull();
    await Assert.That(addedTorrent!.Id).IsNotEqualTo(0);

    await Client.TorrentRemoveAsync([addedTorrent.Id]);
  }

  [Test]
  public async Task TorrentGetAsync_AllFields_ReturnsTorrents()
  {
    var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS);

    await Assert.That(torrentsInfo).IsNotNull();
    await Assert.That(torrentsInfo!.Torrents).IsNotNull();
    await Assert.That(torrentsInfo.Torrents!).IsNotEmpty();
  }

  [Test]
  public async Task TorrentGetAsync_KnownId_ReturnsMatchingTorrent()
  {
    var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentId);

    await Assert.That(torrentsInfo).IsNotNull();
    await Assert.That(torrentsInfo!.Torrents!).IsNotEmpty();
    await Assert.That(torrentsInfo.Torrents![0].Id).IsEqualTo(torrentId);
  }

  [Test]
  public async Task TorrentGetRecentlyActiveAsync_AllFields_ReturnsResult()
  {
    var torrentsInfo = await Client.TorrentGetRecentlyActiveAsync(TorrentFields.ALL_FIELDS);

    await Assert.That(torrentsInfo).IsNotNull();
  }

  [Test]
  public async Task TorrentSetAsync_TrackerRemove_RemovesTracker()
  {
    var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentId);
    var torrentInfo = torrentsInfo!.Torrents!.FirstOrDefault();
    await Assert.That(torrentInfo).IsNotNull();

    var trackerInfo = torrentInfo!.Trackers!.FirstOrDefault();
    await Assert.That(trackerInfo).IsNotNull();
    var trackerCount = torrentInfo.Trackers!.Length;

    var settings = new TorrentSettings
    {
      Ids = [torrentInfo.HashString!],
#pragma warning disable CS0618 // deliberately exercises the deprecated member for back-compat coverage
      TrackerRemove = [trackerInfo!.Id],
#pragma warning restore CS0618
    };

    await Client.TorrentSetAsync(settings);

    torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentInfo.Id);
    torrentInfo = torrentsInfo!.Torrents!.FirstOrDefault();

    await Assert.That(torrentInfo?.Trackers!.Length).IsNotEqualTo(trackerCount);
  }

  [Test]
  public async Task TorrentSetAsync_FilesUnwanted_MarksFileUnwanted()
  {
    var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentId);
    var torrentInfo = torrentsInfo!.Torrents!.FirstOrDefault();
    await Assert.That(torrentInfo).IsNotNull();
    await Assert.That(torrentInfo!.Files!).IsNotEmpty();

    // Regression test for the file-index-as-string bug: files-wanted/
    // files-unwanted/priority-* must be sent as numbers, not strings,
    // or Transmission silently ignores the request.
    var settings = new TorrentSettings
    {
      Ids = [torrentInfo.HashString!],
      FilesUnwanted = [0],
      PriorityLow = [0],
    };

    await Client.TorrentSetAsync(settings);

    torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentInfo.Id);
    var fileStats = torrentsInfo!.Torrents!.First().FileStats!;

    await Assert.That(fileStats[0].Wanted).IsFalse();
  }

  [Test]
  public async Task TorrentRenamePathAsync_ExistingFile_ReturnsRenamedTorrent()
  {
    var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentId);
    var torrentInfo = torrentsInfo!.Torrents!.FirstOrDefault();
    await Assert.That(torrentInfo).IsNotNull();

    var originalName = torrentInfo!.Files![0].Name!;
    var newName = "test_" + originalName;

    var result = await Client.TorrentRenamePathAsync(torrentInfo.Id, originalName, newName);

    await Assert.That(result).IsNotNull();
    await Assert.That(result!.Id).IsNotEqualTo(0);

    // Restore the original name so later tests see the expected layout.
    await Client.TorrentRenamePathAsync(torrentInfo.Id, newName, originalName);
  }

  [Test]
  public async Task TorrentRemoveAsync_AddedTorrent_RemovesFromList()
  {
    // Add a distinct torrent via a random-hash magnet link so we don't
    // collide with the class torrent (Transmission would otherwise
    // return torrent-duplicate with its ID, and removing it would
    // corrupt state for the rest of the test class).
    var randomHash = Convert.ToHexString(RandomNumberGenerator.GetBytes(20));
    var torrent = new NewTorrent
    {
      Filename = $"magnet:?xt=urn:btih:{randomHash}&dn=removal-test",
      Paused = true,
    };

    var addedTorrent = await Client.TorrentAddAsync(torrent);
    await Assert.That(addedTorrent).IsNotNull();

    // Cast: TUnit only bridges user-defined conversions, so comparing int against long fails at runtime.
    await Assert.That((long)addedTorrent!.Id).IsNotEqualTo(torrentId);

    await Client.TorrentRemoveAsync([addedTorrent.Id]);

    var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS);

    await Assert.That(torrentsInfo!.Torrents!).DoesNotContain(t => t.Id == addedTorrent.Id);
  }

  [Test]
  public async Task GetSessionInformationAsync_RunningDaemon_ReturnsVersion()
  {
    var info = await Client.GetSessionInformationAsync();

    await Assert.That(info).IsNotNull();
    await Assert.That(info!.Version).IsNotNull();
  }

  [Test]
  public async Task Protocol_Auto_ResolvesToJsonRpcOnModernDaemons()
  {
    var probe = new Client(rpcUrl!);
    var info = await probe.GetSessionInformationAsync();

    await Assert.That(SupportsJsonRpc(info!.RpcVersionSemver)).IsTrue();
    await Assert.That(probe.Protocol).IsEqualTo(TransmissionProtocol.Auto);
    await Assert.That(probe.ActiveProtocol).IsEqualTo(TransmissionProtocol.JsonRpc);
  }

  [Test]
  public async Task Protocol_Bespoke_StillTalksToModernDaemons()
  {
    var legacyClient = new Client(rpcUrl!, protocol: TransmissionProtocol.Bespoke);

    var torrents = await legacyClient.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentId);

    await Assert.That(legacyClient.ActiveProtocol).IsEqualTo(TransmissionProtocol.Bespoke);
    await Assert.That(torrents!.Torrents!).IsNotEmpty();
    await Assert.That(torrents.Torrents![0].Id).IsEqualTo(torrentId);
    await Assert.That(torrents.Torrents[0].DownloadDir).IsNotNull();
  }

  [Test]
  public async Task Protocol_JsonRpc_TalksToDaemonsOnSemver6()
  {
    var modernClient = new Client(rpcUrl!, protocol: TransmissionProtocol.JsonRpc);

    var torrents = await modernClient.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentId);

    await Assert.That(modernClient.ActiveProtocol).IsEqualTo(TransmissionProtocol.JsonRpc);
    await Assert.That(torrents!.Torrents!).IsNotEmpty();
    await Assert.That(torrents.Torrents![0].Id).IsEqualTo(torrentId);
    await Assert.That(torrents.Torrents[0].DownloadDir).IsNotNull();
  }

  [Test]
  public async Task SetSessionSettingsAsync_SpeedLimitUp_UpdatesSession()
  {
    var sessionInformation = await Client.GetSessionInformationAsync();
    var oldSpeedLimit = sessionInformation!.SpeedLimitUp;

    await Client.SetSessionSettingsAsync(new SessionSettings { SpeedLimitUp = 100 });

    var newSessionInformation = await Client.GetSessionInformationAsync();
    await Assert.That(newSessionInformation!.SpeedLimitUp).IsEqualTo(100);

    // Restore the original value.
    await Client.SetSessionSettingsAsync(new SessionSettings { SpeedLimitUp = oldSpeedLimit ?? 0 });
  }

  [Test]
  public async Task GetSessionStatisticAsync_RunningDaemon_ReturnsNonNegativeCounters()
  {
    var stats = await Client.GetSessionStatisticAsync();

    await Assert.That(stats).IsNotNull();
    await Assert.That(stats!.ActiveTorrentCount!.Value).IsGreaterThanOrEqualTo(0);
    await Assert.That(stats.DownloadSpeed!.Value).IsGreaterThanOrEqualTo(0);
    await Assert.That(stats.UploadSpeed!.Value).IsGreaterThanOrEqualTo(0);
  }

  [Test]
  public async Task FreeSpaceAsync_RootPath_ReturnsNonNegativeSize()
  {
    var result = await Client.FreeSpaceAsync("/");

    await Assert.That(result).IsNotNull();
    await Assert.That(result!.SizeBytes!.Value).IsGreaterThanOrEqualTo(0);
  }

  [Test]
  public async Task PortTestAsync_RunningDaemon_ReturnsDefinedProtocol()
  {
    var (_, protocol) = await Client.PortTestAsync();

    await Assert.That(Enum.IsDefined(protocol)).IsTrue();
  }

  [Test]
  public async Task BandwidthGroupGetAsync_AfterSet_ReturnsGroup()
  {
    var groupName = "test-group-" + Guid.NewGuid().ToString("N")[..8];

    await Client.BandwidthGroupSetAsync(new BandwidthGroupSettings
    {
      Name = groupName,
      SpeedLimitDownEnabled = true,
      SpeedLimitDown = 100,
    });

    var groups = await Client.BandwidthGroupGetAsync([groupName]);

    await Assert.That(groups).IsNotNull();
    await Assert.That(groups).Contains(g => g.Name == groupName);
  }

  // NOTE: session-close is intentionally not covered here. On some Transmission
  // versions the RPC does not shut down the daemon, but it DOES invalidate
  // server-side session state in a way that makes subsequent torrent-get-by-id
  // queries sporadically return empty results, corrupting every test that runs
  // after it against the shared daemon.
  [Test]
  public async Task TorrentQueueMoveBottomAsync_KnownTorrent_Succeeds()
    => await Client.TorrentQueueMoveBottomAsync([torrentId]);

  [Test]
  public async Task TorrentQueueMoveDownAsync_KnownTorrent_Succeeds()
    => await Client.TorrentQueueMoveDownAsync([torrentId]);

  [Test]
  public async Task TorrentQueueMoveTopAsync_KnownTorrent_Succeeds()
    => await Client.TorrentQueueMoveTopAsync([torrentId]);

  [Test]
  public async Task TorrentQueueMoveUpAsync_KnownTorrent_Succeeds()
    => await Client.TorrentQueueMoveUpAsync([torrentId]);

  [Test]
  public async Task TorrentSetLocationAsync_SameDirectory_Succeeds()
  {
    // Transmission requires an absolute path; reuse the current download-dir
    // with move=false so nothing is actually relocated.
    var sessionInfo = await Client.GetSessionInformationAsync();

    await Client.TorrentSetLocationAsync([torrentId], sessionInfo!.DownloadDirectory!, false);
  }

  [Test]
  public async Task TorrentStartAsync_KnownTorrent_Succeeds()
    => await Client.TorrentStartAsync([torrentId]);

  [Test]
  public async Task TorrentStartNowAsync_KnownTorrent_Succeeds()
    => await Client.TorrentStartNowAsync([torrentId]);

  [Test]
  public async Task TorrentStopAsync_KnownTorrent_Succeeds()
    => await Client.TorrentStopAsync([torrentId]);

  [Test]
  public async Task TorrentVerifyAsync_KnownTorrent_Succeeds()
    => await Client.TorrentVerifyAsync([torrentId]);

  [Test]
  public async Task TorrentReannounceAsync_KnownTorrent_Succeeds()
    => await Client.TorrentReannounceAsync([torrentId]);

  [Test]
  public async Task TorrentStartRecentlyActiveAsync_NoArguments_Succeeds()
    => await Client.TorrentStartRecentlyActiveAsync();

  [Test]
  public async Task TorrentStartNowRecentlyActiveAsync_NoArguments_Succeeds()
    => await Client.TorrentStartNowRecentlyActiveAsync();

  [Test]
  public async Task TorrentStopRecentlyActiveAsync_NoArguments_Succeeds()
    => await Client.TorrentStopRecentlyActiveAsync();

  [Test]
  public async Task TorrentVerifyRecentlyActiveAsync_NoArguments_Succeeds()
    => await Client.TorrentVerifyRecentlyActiveAsync();

  [Test]
  public async Task TorrentReannounceRecentlyActiveAsync_NoArguments_Succeeds()
    => await Client.TorrentReannounceRecentlyActiveAsync();

  private static bool SupportsJsonRpc(string? semver)
    => semver is not null
      && semver.Split('.') is [var major, ..]
      && int.TryParse(major, out var parsed)
      && parsed >= 6;
}
