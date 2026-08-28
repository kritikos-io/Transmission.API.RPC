namespace Kritikos.Transmission.API.RPC.Tests;

using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

using Kritikos.Transmission.API.RPC.Arguments;
using Kritikos.Transmission.API.RPC.Common;
using Kritikos.Transmission.API.RPC.Entity;

/// <summary>
/// The 4.0.x half of the protocol matrix. Transmission 4.0.x only speaks the bespoke
/// protocol (RPC semver 5.4.0), so this class verifies that
/// <see cref="TransmissionProtocol.Auto"/> stays on the legacy transport and that the
/// snake_case field constants are still translated back to their legacy spellings on
/// the wire.
/// </summary>
[NotInParallel]
public class ClientLegacyDaemonTests
{
  private const string LegacyImage = "linuxserver/transmission:4.0.6-r6-ls326";
  private const string TorrentFilePath = "./Data/ubuntu-10.04.4-server-amd64.iso.torrent";
  private const int RpcPort = 9091;

  private static IContainer? container;
  private static Client? client;
  private static long torrentId;

  private static Client Client => client!;

  [Before(Class)]
  public static async Task StartDaemonAsync()
  {
    container = new ContainerBuilder(LegacyImage)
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

    client = new Client(url);

    var filebytes = await File.ReadAllBytesAsync(TorrentFilePath);

    var torrent = new NewTorrent
    {
      Metainfo = Convert.ToBase64String(filebytes),
      Paused = true,
    };

    var info = await Client.TorrentAddAsync(torrent);
    torrentId = info!.Id;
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
  public async Task Protocol_Auto_StaysOnBespokeForOlderDaemons()
  {
    var info = await Client.GetSessionInformationAsync();

    await Assert.That(info!.Version).StartsWith("4.0");
    await Assert.That(Client.Protocol).IsEqualTo(TransmissionProtocol.Auto);
    await Assert.That(Client.ActiveProtocol).IsEqualTo(TransmissionProtocol.Bespoke);
  }

  [Test]
  public async Task TorrentGetAsync_SnakeCaseFields_AreTranslatedToLegacyNames()
  {
    var torrents = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentId);

    await Assert.That(torrents!.Torrents!).IsNotEmpty();

    var torrent = torrents.Torrents![0];

    // These only populate if downloadDir/primary-mime-type/file-count went out
    // with their legacy spellings; 4.0.x silently drops unknown field names.
    await Assert.That(torrent.Id).IsEqualTo(torrentId);
    await Assert.That(torrent.DownloadDir).IsNotNull();
    await Assert.That(torrent.HashString).IsNotNull();
    await Assert.That(torrent.Files!).IsNotEmpty();
  }

  [Test]
  public async Task SetSessionSettingsAsync_SpeedLimitUp_UpdatesSession()
  {
    var sessionInformation = await Client.GetSessionInformationAsync();
    var oldSpeedLimit = sessionInformation!.SpeedLimitUp;

    await Client.SetSessionSettingsAsync(new SessionSettings { SpeedLimitUp = 100 });

    var updated = await Client.GetSessionInformationAsync();
    await Assert.That(updated!.SpeedLimitUp).IsEqualTo(100);

    await Client.SetSessionSettingsAsync(new SessionSettings { SpeedLimitUp = oldSpeedLimit ?? 0 });
  }

  [Test]
  public async Task GetSessionInformationAsync_SnakeCaseSessionFields_RoundTrip()
  {
    var info = await Client.GetSessionInformationAsync();

    await Assert.That(info!.DownloadDirectory).IsNotNull();
    await Assert.That(info.ConfigDirectory).IsNotNull();
    await Assert.That(info.RpcVersionSemver).IsNotNull();
  }

  [Test]
  public async Task TorrentGetRecentlyActiveAsync_LegacySentinel_Succeeds()
  {
    var torrents = await Client.TorrentGetRecentlyActiveAsync(TorrentFields.ALL_FIELDS);

    await Assert.That(torrents).IsNotNull();
  }
}
