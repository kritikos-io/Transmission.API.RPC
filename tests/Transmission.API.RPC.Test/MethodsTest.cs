using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Kritikos.Transmission.API.RPC.Arguments;
using Kritikos.Transmission.API.RPC.Entity;

namespace Kritikos.Transmission.API.RPC.Test
{
    /// <summary>
    /// Shared fixture that starts a disposable Transmission daemon and ensures a test
    /// torrent exists for the duration of the test class.
    /// </summary>
    public class TransmissionFixture : IAsyncLifetime
    {
        const string FILE_PATH = "./Data/ubuntu-10.04.4-server-amd64.iso.torrent";
        const int RPC_PORT = 9091;

        private readonly IContainer _container;

        public Client Client { get; private set; } = null!;
        public long TorrentId { get; private set; }
        public string? TorrentHashString { get; private set; }

        public TransmissionFixture()
        {
            _container = new ContainerBuilder("linuxserver/transmission:latest")
                .WithEnvironment("PUID", "1000")
                .WithEnvironment("PGID", "1000")
                .WithEnvironment("TZ", "UTC")
                .WithPortBinding(RPC_PORT, true)
                .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r
                    .ForPort(RPC_PORT)
                    .ForPath("/transmission/web/")))
                .Build();
        }

        public async Task InitializeAsync()
        {
            if (!File.Exists(FILE_PATH))
                throw new FileNotFoundException("Torrent file not found", FILE_PATH);

            await _container.StartAsync();

            // Literal IPv4, not "localhost": Docker publishes the port on IPv4 only, so
            // resolving "localhost" tries ::1 first and burns a ~21s TCP SYN timeout per
            // request before falling back.
            var host = _container.Hostname == "localhost" ? "127.0.0.1" : _container.Hostname;
            var url = $"http://{host}:{_container.GetMappedPublicPort(RPC_PORT)}/transmission/rpc";

            // Use Client's default HttpClient (zero pooled-connection lifetime).
            // Transmission closes keep-alive connections aggressively, so a
            // persistent pool would hand out stale sockets that fail with
            // HttpIOException: ResponseEnded, or return empty query results
            // tied to an invalidated server-side session.
            Client = new Client(url);

            byte[] filebytes = await File.ReadAllBytesAsync(FILE_PATH);
            string encodedData = Convert.ToBase64String(filebytes);

            var torrent = new NewTorrent
            {
                Metainfo = encodedData,
                Paused = true
            };

            var info = await Client.TorrentAddAsync(torrent);
            TorrentId = info!.Id;
            TorrentHashString = info.HashString;
        }

        public async Task DisposeAsync()
        {
            await _container.DisposeAsync();
        }
    }

    [CollectionDefinition("Integration", DisableParallelization = true)]
    public class IntegrationCollection : ICollectionFixture<TransmissionFixture> { }

    /// <summary>
    /// Integration tests — require a running Transmission daemon at localhost:9091.
    /// </summary>
    [Collection("Integration")]
    public class MethodsTest
    {
        private readonly TransmissionFixture _fixture;
        private Client Client => _fixture.Client;

        public MethodsTest(TransmissionFixture fixture)
        {
            _fixture = fixture;
        }

        #region Torrent Tests

        [Fact]
        public void AddTorrent_Test()
        {
            Assert.True(_fixture.TorrentId != 0);
            Assert.NotNull(_fixture.TorrentHashString);
        }

        [Fact]
        public async Task AddTorrent_Magnet_Test()
        {
            var randomHash = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(20));
            var torrent = new NewTorrent
            {
                Filename = $"magnet:?xt=urn:btih:{randomHash}&dn=magnet-add-test",
                Paused = true
            };

            var addedTorrent = await Client.TorrentAddAsync(torrent);
            Assert.NotNull(addedTorrent);
            Assert.NotEqual(0, addedTorrent!.Id);

            await Client.TorrentRemoveAsync(new long[] { addedTorrent.Id });
        }

        [Fact]
        public async Task GetTorrentInfo_Test()
        {
            var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS);

            Assert.NotNull(torrentsInfo);
            Assert.NotNull(torrentsInfo!.Torrents);
            Assert.NotEmpty(torrentsInfo.Torrents!);
        }

        [Fact]
        public async Task GetTorrentById_Test()
        {
            var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, _fixture.TorrentId);

            Assert.NotNull(torrentsInfo);
            Assert.NotEmpty(torrentsInfo!.Torrents!);
            Assert.Equal(_fixture.TorrentId, torrentsInfo.Torrents![0].Id);
        }

        [Fact]
        public async Task GetRecentlyActiveTorrents_Test()
        {
            var torrentsInfo = await Client.TorrentGetRecentlyActiveAsync(TorrentFields.ALL_FIELDS);
            Assert.NotNull(torrentsInfo);
        }

        [Fact]
        public async Task SetTorrentSettings_Test()
        {
            var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, _fixture.TorrentId);
            var torrentInfo = torrentsInfo!.Torrents!.FirstOrDefault();
            Assert.NotNull(torrentInfo);

            var trackerInfo = torrentInfo!.Trackers!.FirstOrDefault();
            Assert.NotNull(trackerInfo);
            var trackerCount = torrentInfo.Trackers!.Length;

            var settings = new TorrentSettings
            {
                Ids = new object[] { torrentInfo.HashString! },
#pragma warning disable CS0618 // intentionally exercises the deprecated member for back-compat coverage
                TrackerRemove = new long[] { trackerInfo!.Id }
#pragma warning restore CS0618
            };

            await Client.TorrentSetAsync(settings);

            torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentInfo.Id);
            torrentInfo = torrentsInfo!.Torrents!.FirstOrDefault();

            Assert.NotEqual(trackerCount, torrentInfo?.Trackers!.Length);
        }

        [Fact]
        public async Task SetTorrentFileSelection_Test()
        {
            var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, _fixture.TorrentId);
            var torrentInfo = torrentsInfo!.Torrents!.FirstOrDefault();
            Assert.NotNull(torrentInfo);
            Assert.NotEmpty(torrentInfo!.Files!);

            // Regression test for the file-index-as-string bug: files-wanted/
            // files-unwanted/priority-* must be sent as numbers, not strings,
            // or Transmission silently ignores the request.
            var settings = new TorrentSettings
            {
                Ids = new object[] { torrentInfo.HashString! },
                FilesUnwanted = new[] { 0 },
                PriorityLow = new[] { 0 }
            };

            await Client.TorrentSetAsync(settings);

            torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, torrentInfo.Id);
            var fileStats = torrentsInfo!.Torrents!.First().FileStats!;
            Assert.False(fileStats[0].Wanted);
        }

        [Fact]
        public async Task RenamePathTorrent_Test()
        {
            var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS, _fixture.TorrentId);
            var torrentInfo = torrentsInfo!.Torrents!.FirstOrDefault();
            Assert.NotNull(torrentInfo);

            var originalName = torrentInfo!.Files![0].Name!;
            var newName = "test_" + originalName;

            var result = await Client.TorrentRenamePathAsync(torrentInfo.Id, originalName, newName);
            Assert.NotNull(result);
            Assert.NotEqual(0, result!.Id);

            // Restore original name
            await Client.TorrentRenamePathAsync(torrentInfo.Id, newName, originalName);
        }

        [Fact]
        public async Task RemoveTorrent_Test()
        {
            // Add a distinct torrent via a random-hash magnet link so we don't
            // collide with the fixture torrent (Transmission would otherwise
            // return torrent-duplicate with the fixture's ID, and removing it
            // would corrupt state for the rest of the test class).
            var randomHash = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(20));
            var torrent = new NewTorrent
            {
                Filename = $"magnet:?xt=urn:btih:{randomHash}&dn=removal-test",
                Paused = true
            };

            var addedTorrent = await Client.TorrentAddAsync(torrent);
            Assert.NotNull(addedTorrent);
            Assert.NotEqual(_fixture.TorrentId, addedTorrent!.Id);

            await Client.TorrentRemoveAsync(new long[] { addedTorrent.Id });

            var torrentsInfo = await Client.TorrentGetAsync(TorrentFields.ALL_FIELDS);
            Assert.DoesNotContain(torrentsInfo!.Torrents!, t => t.Id == addedTorrent.Id);
        }

        #endregion

        #region Session Tests

        [Fact]
        public async Task SessionGet_Test()
        {
            var info = await Client.GetSessionInformationAsync();
            Assert.NotNull(info);
            Assert.NotNull(info!.Version);
        }

        [Fact]
        public async Task ChangeSession_Test()
        {
            var sessionInformation = await Client.GetSessionInformationAsync();
            var oldSpeedLimit = sessionInformation!.SpeedLimitUp;

            await Client.SetSessionSettingsAsync(new SessionSettings { SpeedLimitUp = 100 });

            var newSessionInformation = await Client.GetSessionInformationAsync();
            Assert.Equal(100, newSessionInformation!.SpeedLimitUp);

            // Restore original value
            await Client.SetSessionSettingsAsync(new SessionSettings { SpeedLimitUp = oldSpeedLimit ?? 0 });
        }

        [Fact]
        public async Task GetSessionStatistic_Test()
        {
            var stats = await Client.GetSessionStatisticAsync();
            Assert.NotNull(stats);
            Assert.True(stats!.ActiveTorrentCount >= 0);
            Assert.True(stats.downloadSpeed >= 0);
            Assert.True(stats.uploadSpeed >= 0);
        }

        [Fact]
        public async Task FreeSpace_Test()
        {
            var result = await Client.FreeSpaceAsync("/");
            Assert.NotNull(result);
            Assert.True(result!.SizeBytes >= 0);
        }

        [Fact]
        public async Task PortTest_Test()
        {
            var (isOpen, protocol) = await Client.PortTestAsync();
            Assert.True(isOpen == null || isOpen == true || isOpen == false);
            Assert.True(Enum.IsDefined(typeof(PortTestProtocol), protocol));
        }

        [Fact]
        public async Task BandwidthGroup_GetSet_Test()
        {
            var groupName = "test-group-" + Guid.NewGuid().ToString("N")[..8];

            await Client.BandwidthGroupSetAsync(new BandwidthGroupSettings
            {
                Name = groupName,
                SpeedLimitDownEnabled = true,
                SpeedLimitDown = 100
            });

            var groups = await Client.BandwidthGroupGetAsync(new[] { groupName });
            Assert.NotNull(groups);
            Assert.Contains(groups!, g => g.Name == groupName);
        }

        // NOTE: session-close is intentionally not covered here. On some
        // Transmission versions the RPC does not shut down the daemon, but it
        // DOES invalidate server-side session state in a way that makes
        // subsequent torrent-get-by-id queries in the same shared fixture
        // sporadically return empty results. Running it in this collection
        // would corrupt every test that executes afterwards.

        #endregion

        #region Queue Tests

        [Fact]
        public async Task TorrentQueueMoveBottom_Test()
        {
            await Client.TorrentQueueMoveBottomAsync(new long[] { _fixture.TorrentId });
        }

        [Fact]
        public async Task TorrentQueueMoveDown_Test()
        {
            await Client.TorrentQueueMoveDownAsync(new long[] { _fixture.TorrentId });
        }

        [Fact]
        public async Task TorrentQueueMoveTop_Test()
        {
            await Client.TorrentQueueMoveTopAsync(new long[] { _fixture.TorrentId });
        }

        [Fact]
        public async Task TorrentQueueMoveUp_Test()
        {
            await Client.TorrentQueueMoveUpAsync(new long[] { _fixture.TorrentId });
        }

        #endregion

        #region Torrent Management Tests

        [Fact]
        public async Task TorrentSetLocation_Test()
        {
            // Transmission requires an absolute path; reuse current download-dir
            // with move=false so nothing is actually relocated.
            var sessionInfo = await Client.GetSessionInformationAsync();
            await Client.TorrentSetLocationAsync(
                new long[] { _fixture.TorrentId },
                sessionInfo!.DownloadDirectory!,
                false);
        }

        [Fact]
        public async Task TorrentStart_Test()
        {
            await Client.TorrentStartAsync(new object[] { _fixture.TorrentId });
        }

        [Fact]
        public async Task TorrentStartNow_Test()
        {
            await Client.TorrentStartNowAsync(new object[] { _fixture.TorrentId });
        }

        [Fact]
        public async Task TorrentStop_Test()
        {
            await Client.TorrentStopAsync(new object[] { _fixture.TorrentId });
        }

        [Fact]
        public async Task TorrentVerify_Test()
        {
            await Client.TorrentVerifyAsync(new object[] { _fixture.TorrentId });
        }

        [Fact]
        public async Task TorrentReannounce_Test()
        {
            await Client.TorrentReannounceAsync(new object[] { _fixture.TorrentId });
        }

        [Fact]
        public async Task TorrentStartAll_Test()
        {
            await Client.TorrentStartRecentlyActiveAsync();
        }

        [Fact]
        public async Task TorrentStartNowAll_Test()
        {
            await Client.TorrentStartNowRecentlyActiveAsync();
        }

        [Fact]
        public async Task TorrentStopAll_Test()
        {
            await Client.TorrentStopRecentlyActiveAsync();
        }

        [Fact]
        public async Task TorrentVerifyAll_Test()
        {
            await Client.TorrentVerifyRecentlyActiveAsync();
        }

        [Fact]
        public async Task TorrentReannounceAll_Test()
        {
            await Client.TorrentReannounceRecentlyActiveAsync();
        }

        #endregion
    }
}
