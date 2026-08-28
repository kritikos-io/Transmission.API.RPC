namespace Kritikos.Transmission.API.RPC.Entity;

#nullable enable
using System.Text.Json.Serialization;

/// <summary>
/// Torrent information.
/// </summary>
public class TorrentInfo
{
  /// <summary>
  /// Gets or sets the torrent's unique Id.
  /// </summary>
  [JsonPropertyName("id")]
  public long Id { get; set; }

  /// <summary>
  /// Gets or sets activity date.
  /// </summary>
  [JsonPropertyName("activityDate")]
  public long? ActivityDate { get; set; }

  /// <summary>
  /// Gets or sets added date.
  /// </summary>
  [JsonPropertyName("addedDate")]
  public long? AddedDate { get; set; }

  /// <summary>
  /// Gets or sets availability.
  /// </summary>
  [JsonPropertyName("availability")]
  [JsonConverter(typeof(IntOrArrayConverter))] // Without this converter, Transmission < 4.0.0 leads to an error.
  public long[]? Availability { get; set; }

  /// <summary>
  /// Gets or sets torrents bandwidth priority.
  /// </summary>
  [JsonPropertyName("bandwidthPriority")]
  public long? BandwidthPriority { get; set; }

  /// <summary>
  /// Gets or sets comment.
  /// </summary>
  [JsonPropertyName("comment")]
  public string? Comment { get; set; }

  /// <summary>
  /// Gets or sets corrupt ever.
  /// </summary>
  [JsonPropertyName("corruptEver")]
  public long? CorruptEver { get; set; }

  /// <summary>
  /// Gets or sets creator.
  /// </summary>
  [JsonPropertyName("creator")]
  public string? Creator { get; set; }

  /// <summary>
  /// Gets or sets date created.
  /// </summary>
  [JsonPropertyName("dateCreated")]
  public long? DateCreated { get; set; }

  /// <summary>
  /// Gets or sets desired available.
  /// </summary>
  [JsonPropertyName("desiredAvailable")]
  public long? DesiredAvailable { get; set; }

  /// <summary>
  /// Gets or sets done date.
  /// </summary>
  [JsonPropertyName("doneDate")]
  public long? DoneDate { get; set; }

  /// <summary>
  /// Gets or sets download directory.
  /// </summary>
  [JsonPropertyName("downloadDir")]
  public string? DownloadDir { get; set; }

  /// <summary>
  /// Gets or sets downloaded ever.
  /// </summary>
  [JsonPropertyName("downloadedEver")]
  public long? DownloadedEver { get; set; }

  /// <summary>
  /// Gets or sets download limit.
  /// </summary>
  [JsonPropertyName("downloadLimit")]
  public long? DownloadLimit { get; set; }

  /// <summary>
  /// Gets or sets download limited.
  /// </summary>
  [JsonPropertyName("downloadLimited")]
  public bool? DownloadLimited { get; set; }

  /// <summary>
  /// Gets or sets edit date.
  /// </summary>
  [JsonPropertyName("editDate")]
  public long? EditDate { get; set; }

  /// <summary>
  /// Gets or sets error.
  /// </summary>
  [JsonPropertyName("error")]
  public long? Error { get; set; }

  /// <summary>
  /// Gets or sets error string.
  /// </summary>
  [JsonPropertyName("errorString")]
  public string? ErrorString { get; set; }

  /// <summary>
  /// Gets or sets eTA.
  /// </summary>
  [JsonPropertyName("eta")]
  public long? Eta { get; set; }

  /// <summary>
  /// Gets or sets eTA idle.
  /// </summary>
  [JsonPropertyName("etaIdle")]
  public long? EtaIdle { get; set; }

  /// <summary>
  /// Gets or sets file count.
  /// </summary>
  [JsonPropertyName("file-count")]
  public long? FileCount { get; set; }

  /// <summary>
  /// Gets or sets files.
  /// </summary>
  [JsonPropertyName("files")]
  public TransmissionTorrentFiles[]? Files { get; set; }

  /// <summary>
  /// Gets or sets file stats.
  /// </summary>
  [JsonPropertyName("fileStats")]
  public TransmissionTorrentFileStats[]? FileStats { get; set; }

  /// <summary>
  /// Gets or sets group.
  /// </summary>
  [JsonPropertyName("group")]
  public string? Group { get; set; }

  /// <summary>
  /// Gets or sets hash string.
  /// </summary>
  [JsonPropertyName("hashString")]
  public string? HashString { get; set; }

  /// <summary>
  /// Gets or sets have unchecked.
  /// </summary>
  [JsonPropertyName("haveUnchecked")]
  public long? HaveUnchecked { get; set; }

  /// <summary>
  /// Gets or sets have valid.
  /// </summary>
  [JsonPropertyName("haveValid")]
  public long? HaveValid { get; set; }

  /// <summary>
  /// Gets or sets honors session limits.
  /// </summary>
  [JsonPropertyName("honorsSessionLimits")]
  public bool? HonorsSessionLimits { get; set; }

  /// <summary>
  /// Gets or sets is finished.
  /// </summary>
  [JsonPropertyName("isFinished")]
  public bool? IsFinished { get; set; }

  /// <summary>
  /// Gets or sets is private.
  /// </summary>
  [JsonPropertyName("isPrivate")]
  public bool? IsPrivate { get; set; }

  /// <summary>
  /// Gets or sets is stalled.
  /// </summary>
  [JsonPropertyName("isStalled")]
  public bool? IsStalled { get; set; }

  /// <summary>
  /// Gets or sets labels.
  /// </summary>
  [JsonPropertyName("labels")]
  public string[]? Labels { get; set; }

  /// <summary>
  /// Gets or sets left until done.
  /// </summary>
  [JsonPropertyName("leftUntilDone")]
  public long? LeftUntilDone { get; set; }

  /// <summary>
  /// Gets or sets magnet link.
  /// </summary>
  [JsonPropertyName("magnetLink")]
  public string? MagnetLink { get; set; }

  /// <summary>
  /// Gets or sets manual announce time.
  /// </summary>
  [JsonPropertyName("manualAnnounceTime")]
  public long? ManualAnnounceTime { get; set; }

  /// <summary>
  /// Gets or sets max connected peers.
  /// </summary>
  [JsonPropertyName("maxConnectedPeers")]
  public long? MaxConnectedPeers { get; set; }

  /// <summary>
  /// Gets or sets metadata percent complete.
  /// </summary>
  [JsonPropertyName("metadataPercentComplete")]
  public double? MetadataPercentComplete { get; set; }

  /// <summary>
  /// Gets or sets name.
  /// </summary>
  [JsonPropertyName("name")]
  public string? Name { get; set; }

  /// <summary>
  /// Gets or sets peer limit.
  /// </summary>
  [JsonPropertyName("peer-limit")]
  public long? PeerLimit { get; set; }

  /// <summary>
  /// Gets or sets peers.
  /// </summary>
  [JsonPropertyName("peers")]
  public TransmissionTorrentPeers[]? Peers { get; set; }

  /// <summary>
  /// Gets or sets peers connected.
  /// </summary>
  [JsonPropertyName("peersConnected")]
  public long? PeersConnected { get; set; }

  /// <summary>
  /// Gets or sets peers from.
  /// </summary>
  [JsonPropertyName("peersFrom")]
  public TransmissionTorrentPeersFrom? PeersFrom { get; set; }

  /// <summary>
  /// Gets or sets peers getting from us.
  /// </summary>
  [JsonPropertyName("peersGettingFromUs")]
  public long? PeersGettingFromUs { get; set; }

  /// <summary>
  /// Gets or sets peers sending to us.
  /// </summary>
  [JsonPropertyName("peersSendingToUs")]
  public long? PeersSendingToUs { get; set; }

  /// <summary>
  /// Gets or sets percent complete.
  /// </summary>
  [JsonPropertyName("percentComplete")]
  public double? PercentComplete { get; set; }

  /// <summary>
  /// Gets or sets percent done.
  /// </summary>
  [JsonPropertyName("percentDone")]
  public double? PercentDone { get; set; }

  /// <summary>
  /// Gets or sets pieces.
  /// </summary>
  [JsonPropertyName("pieces")]
  public string? Pieces { get; set; }

  /// <summary>
  /// Gets or sets piece count.
  /// </summary>
  [JsonPropertyName("pieceCount")]
  public long? PieceCount { get; set; }

  /// <summary>
  /// Gets or sets piece size.
  /// </summary>
  [JsonPropertyName("pieceSize")]
  public long? PieceSize { get; set; }

  /// <summary>
  /// Gets or sets priorities.
  /// </summary>
  [JsonPropertyName("priorities")]
  public long[]? Priorities { get; set; }

  /// <summary>
  /// Gets or sets primary mime type.
  /// </summary>
  [JsonPropertyName("primary-mime-type")]
  public string? PrimaryMimeType { get; set; }

  /// <summary>
  /// Gets or sets queue position.
  /// </summary>
  [JsonPropertyName("queuePosition")]
  public long? QueuePosition { get; set; }

  /// <summary>
  /// Gets or sets rate download.
  /// </summary>
  [JsonPropertyName("rateDownload")]
  public long? RateDownload { get; set; }

  /// <summary>
  /// Gets or sets rate upload.
  /// </summary>
  [JsonPropertyName("rateUpload")]
  public long? RateUpload { get; set; }

  /// <summary>
  /// Gets or sets recheck progress.
  /// </summary>
  [JsonPropertyName("recheckProgress")]
  public double? RecheckProgress { get; set; }

  /// <summary>
  /// Gets or sets seconds downloading.
  /// </summary>
  [JsonPropertyName("secondsDownloading")]
  public long? SecondsDownloading { get; set; }

  /// <summary>
  /// Gets or sets seconds seeding.
  /// </summary>
  [JsonPropertyName("secondsSeeding")]
  public long? SecondsSeeding { get; set; }

  /// <summary>
  /// Gets or sets seed idle limit.
  /// </summary>
  [JsonPropertyName("seedIdleLimit")]
  public long? SeedIdleLimit { get; set; }

  /// <summary>
  /// Gets or sets seed idle mode.
  /// </summary>
  [JsonPropertyName("seedIdleMode")]
  public long? SeedIdleMode { get; set; }

  /// <summary>
  /// Gets or sets seed ratio limit.
  /// </summary>
  [JsonPropertyName("seedRatioLimit")]
  public double? SeedRatioLimit { get; set; }

  /// <summary>
  /// Gets or sets seed ratio mode.
  /// </summary>
  [JsonPropertyName("seedRatioMode")]
  public long? SeedRatioMode { get; set; }

  /// <summary>
  /// Gets or sets sequential Download.
  /// </summary>
  [JsonPropertyName("sequentialDownload")]
  public bool? SequentialDownload { get; set; }

  /// <summary>
  /// Gets or sets size when done.
  /// </summary>
  [JsonPropertyName("sizeWhenDone")]
  public long? SizeWhenDone { get; set; }

  /// <summary>
  /// Gets or sets start date.
  /// </summary>
  [JsonPropertyName("startDate")]
  public long? StartDate { get; set; }

  /// <summary>
  /// Gets or sets status.
  /// </summary>
  [JsonPropertyName("status")]
  public long? Status { get; set; }

  /// <summary>
  /// Gets or sets trackers.
  /// </summary>
  [JsonPropertyName("trackers")]
  public TransmissionTorrentTrackers[]? Trackers { get; set; }

  /// <summary>
  /// Gets or sets tracker list:
  /// A string of announce URLs, one per line, with a blank
  /// line between tiers.
  /// </summary>
  [JsonPropertyName("trackerList")]
  public string? TrackerList { get; set; }

  /// <summary>
  /// Gets or sets tracker stats.
  /// </summary>
  [JsonPropertyName("trackerStats")]
  public TransmissionTorrentTrackerStats[]? TrackerStats { get; set; }

  /// <summary>
  /// Gets or sets total size.
  /// </summary>
  [JsonPropertyName("totalSize")]
  public long? TotalSize { get; set; }

  /// <summary>
  /// Gets or sets torrent file.
  /// </summary>
  [JsonPropertyName("torrentFile")]
  public string? TorrentFile { get; set; }

  /// <summary>
  /// Gets or sets uploaded ever.
  /// </summary>
  [JsonPropertyName("uploadedEver")]
  public long? UploadedEver { get; set; }

  /// <summary>
  /// Gets or sets upload limit.
  /// </summary>
  [JsonPropertyName("uploadLimit")]
  public long? UploadLimit { get; set; }

  /// <summary>
  /// Gets or sets upload limited.
  /// </summary>
  [JsonPropertyName("uploadLimited")]
  public bool? UploadLimited { get; set; }

  /// <summary>
  /// Gets or sets upload ratio.
  /// </summary>
  [JsonPropertyName("uploadRatio")]
  public double? UploadRatio { get; set; }

  /// <summary>
  /// Gets or sets wanted.
  /// </summary>
  [JsonPropertyName("wanted")]
  public bool[]? Wanted { get; set; }

  /// <summary>
  /// Gets or sets web seeds.
  /// </summary>
  [JsonPropertyName("webseeds")]
  public string[]? Webseeds { get; set; }

  /// <summary>
  /// Gets or sets web seeds sending to us.
  /// </summary>
  [JsonPropertyName("webseedsSendingToUs")]
  public long? WebseedsSendingToUs { get; set; }
}

/// <summary>
/// Torrent files.
/// </summary>
public class TransmissionTorrentFiles
{
  /// <summary>
  /// Gets or sets bytes completed.
  /// </summary>
  [JsonPropertyName("bytesCompleted")]
  public long? BytesCompleted { get; set; }

  /// <summary>
  /// Gets or sets length.
  /// </summary>
  [JsonPropertyName("length")]
  public long? Length { get; set; }

  /// <summary>
  /// Gets or sets name.
  /// </summary>
  [JsonPropertyName("name")]
  public string? Name { get; set; }

  /// <summary>
  /// Gets or sets first piece index of file.
  /// </summary>
  [JsonPropertyName("beginPiece")]
  public long? BeginPiece { get; set; }

  /// <summary>
  /// Gets or sets last piece index of file.
  /// </summary>
  [JsonPropertyName("endPiece")]
  public long? EndPiece { get; set; }
}

/// <summary>
/// Torrent file stats.
/// </summary>
public class TransmissionTorrentFileStats
{
  /// <summary>
  /// Gets or sets bytes completed.
  /// </summary>
  [JsonPropertyName("bytesCompleted")]
  public long? BytesCompleted { get; set; }

  /// <summary>
  /// Gets or sets wanted.
  /// </summary>
  [JsonPropertyName("wanted")]
  public bool? Wanted { get; set; }

  /// <summary>
  /// Gets or sets priority.
  /// </summary>
  [JsonPropertyName("priority")]
  public long? Priority { get; set; }
}

/// <summary>
/// Torrent peers.
/// </summary>
public class TransmissionTorrentPeers
{
  /// <summary>
  /// Gets or sets address.
  /// </summary>
  [JsonPropertyName("address")]
  public string? Address { get; set; }

  /// <summary>
  /// Gets or sets client name.
  /// </summary>
  [JsonPropertyName("clientName")]
  public string? ClientName { get; set; }

  /// <summary>
  /// Gets or sets client is choked.
  /// </summary>
  [JsonPropertyName("clientIsChoked")]
  public bool? ClientIsChoked { get; set; }

  /// <summary>
  /// Gets or sets client is Interested.
  /// </summary>
  [JsonPropertyName("clientIsInterested")]
  public bool? ClientIsInterested { get; set; }

  /// <summary>
  /// Gets or sets flag string.
  /// </summary>
  [JsonPropertyName("flagStr")]
  public string? FlagStr { get; set; }

  /// <summary>
  /// Gets or sets is downloading from.
  /// </summary>
  [JsonPropertyName("isDownloadingFrom")]
  public bool? IsDownloadingFrom { get; set; }

  /// <summary>
  /// Gets or sets is encrypted.
  /// </summary>
  [JsonPropertyName("isEncrypted")]
  public bool? IsEncrypted { get; set; }

  /// <summary>
  /// Gets or sets is incoming.
  /// </summary>
  [JsonPropertyName("isIncoming")]
  public bool? IsIncoming { get; set; }

  /// <summary>
  /// Gets or sets is uploading to.
  /// </summary>
  [JsonPropertyName("isUploadingTo")]
  public bool? IsUploadingTo { get; set; }

  /// <summary>
  /// Gets or sets is UTP.
  /// </summary>
  [JsonPropertyName("isUTP")]
  public bool? IsUtp { get; set; }

  /// <summary>
  /// Gets or sets peer is choked.
  /// </summary>
  [JsonPropertyName("peerIsChoked")]
  public bool? PeerIsChoked { get; set; }

  /// <summary>
  /// Gets or sets peer is Interested.
  /// </summary>
  [JsonPropertyName("peerIsInterested")]
  public bool? PeerIsInterested { get; set; }

  /// <summary>
  /// Gets or sets port.
  /// </summary>
  [JsonPropertyName("port")]
  public long? Port { get; set; }

  /// <summary>
  /// Gets or sets progress.
  /// </summary>
  [JsonPropertyName("progress")]
  public double? Progress { get; set; }

  /// <summary>
  /// Gets or sets rate to client.
  /// </summary>
  [JsonPropertyName("rateToClient")]
  public long? RateToClient { get; set; }

  /// <summary>
  /// Gets or sets rate to peer.
  /// </summary>
  [JsonPropertyName("rateToPeer")]
  public long? RateToPeer { get; set; }
}

/// <summary>
/// Torrent peers from.
/// </summary>
public class TransmissionTorrentPeersFrom
{
  /// <summary>
  /// Gets or sets from cache.
  /// </summary>
  [JsonPropertyName("fromCache")]
  public long? FromCache { get; set; }

  /// <summary>
  /// Gets or sets from DHT.
  /// </summary>
  [JsonPropertyName("fromDht")]
  public long? FromDht { get; set; }

  /// <summary>
  /// Gets or sets from incoming.
  /// </summary>
  [JsonPropertyName("fromIncoming")]
  public long? FromIncoming { get; set; }

  /// <summary>
  /// Gets or sets from LPD.
  /// </summary>
  [JsonPropertyName("fromLpd")]
  public long? FromLpd { get; set; }

  /// <summary>
  /// Gets or sets from LTEP.
  /// </summary>
  [JsonPropertyName("fromLtep")]
  public long? FromLtep { get; set; }

  /// <summary>
  /// Gets or sets from PEX.
  /// </summary>
  [JsonPropertyName("fromPex")]
  public long? FromPex { get; set; }

  /// <summary>
  /// Gets or sets from tracker.
  /// </summary>
  [JsonPropertyName("fromTracker")]
  public long? FromTracker { get; set; }
}

/// <summary>
/// Torrent trackers.
/// </summary>
public class TransmissionTorrentTrackers
{
  /// <summary>
  /// Gets or sets announce.
  /// </summary>
  [JsonPropertyName("announce")]
  public string? Announce { get; set; }

  /// <summary>
  /// Gets or sets id.
  /// </summary>
  [JsonPropertyName("id")]
  public long Id { get; set; }

  /// <summary>
  /// Gets or sets scrape.
  /// </summary>
  [JsonPropertyName("scrape")]
  public string? Scrape { get; set; }

  /// <summary>
  /// Gets or sets site name.
  /// </summary>
  [JsonPropertyName("sitename")]
  public string? SiteName { get; set; }

  /// <summary>
  /// Gets or sets tier.
  /// </summary>
  [JsonPropertyName("tier")]
  public long? Tier { get; set; }
}

/// <summary>
/// Torrent tracker stats.
/// </summary>
public class TransmissionTorrentTrackerStats
{
  /// <summary>
  /// Gets or sets announce.
  /// </summary>
  [JsonPropertyName("announce")]
  public string? Announce { get; set; }

  /// <summary>
  /// Gets or sets announce state.
  /// </summary>
  [JsonPropertyName("announceState")]
  public long? AnnounceState { get; set; }

  /// <summary>
  /// Gets or sets download count.
  /// </summary>
  [JsonPropertyName("downloadCount")]
  public long? DownloadCount { get; set; }

  /// <summary>
  /// Gets or sets has announced.
  /// </summary>
  [JsonPropertyName("hasAnnounced")]
  public bool? HasAnnounced { get; set; }

  /// <summary>
  /// Gets or sets has scraped.
  /// </summary>
  [JsonPropertyName("hasScraped")]
  public bool? HasScraped { get; set; }

  /// <summary>
  /// Gets or sets host.
  /// </summary>
  [JsonPropertyName("host")]
  public string? Host { get; set; }

  /// <summary>
  /// Gets or sets is backup.
  /// </summary>
  [JsonPropertyName("isBackup")]
  public bool? IsBackup { get; set; }

  /// <summary>
  /// Gets or sets last announce peer count.
  /// </summary>
  [JsonPropertyName("lastAnnouncePeerCount")]
  public long? LastAnnouncePeerCount { get; set; }

  /// <summary>
  /// Gets or sets id.
  /// </summary>
  [JsonPropertyName("id")]
  public long? Id { get; set; }

  /// <summary>
  /// Gets or sets last announce result.
  /// </summary>
  [JsonPropertyName("lastAnnounceResult")]
  public string? LastAnnounceResult { get; set; }

  /// <summary>
  /// Gets or sets last announce succeeded.
  /// </summary>
  [JsonPropertyName("lastAnnounceSucceeded")]
  public bool? LastAnnounceSucceeded { get; set; }

  /// <summary>
  /// Gets or sets last announce start time.
  /// </summary>
  [JsonPropertyName("lastAnnounceStartTime")]
  public long? LastAnnounceStartTime { get; set; }

  /// <summary>
  /// Gets or sets last scrape result.
  /// </summary>
  [JsonPropertyName("lastScrapeResult")]
  public string? LastScrapeResult { get; set; }

  /// <summary>
  /// Gets or sets last announce timed out.
  /// </summary>
  [JsonPropertyName("lastAnnounceTimedOut")]
  public bool? LastAnnounceTimedOut { get; set; }

  /// <summary>
  /// Gets or sets last announce time.
  /// </summary>
  [JsonPropertyName("lastAnnounceTime")]
  public long? LastAnnounceTime { get; set; }

  /// <summary>
  /// Gets or sets last scrape scceeded.
  /// </summary>
  [JsonPropertyName("lastScrapeSucceeded")]
  public bool? LastScrapeSucceeded { get; set; }

  /// <summary>
  /// Gets or sets last scrape start time.
  /// </summary>
  [JsonPropertyName("lastScrapeStartTime")]
  public long? LastScrapeStartTime { get; set; }

  /// <summary>
  /// Gets or sets last scrape timed out.
  /// </summary>
  [JsonPropertyName("lastScrapeTimedOut")]
  public bool? LastScrapeTimedOut { get; set; }

  /// <summary>
  /// Gets or sets last scrape time.
  /// </summary>
  [JsonPropertyName("lastScrapeTime")]
  public long? LastScrapeTime { get; set; }

  /// <summary>
  /// Gets or sets scrape.
  /// </summary>
  [JsonPropertyName("scrape")]
  public string? Scrape { get; set; }

  /// <summary>
  /// Gets or sets tier.
  /// </summary>
  [JsonPropertyName("tier")]
  public long? Tier { get; set; }

  /// <summary>
  /// Gets or sets leecher count.
  /// </summary>
  [JsonPropertyName("leecherCount")]
  public long? LeecherCount { get; set; }

  /// <summary>
  /// Gets or sets next announce time.
  /// </summary>
  [JsonPropertyName("nextAnnounceTime")]
  public long? NextAnnounceTime { get; set; }

  /// <summary>
  /// Gets or sets next scrape time.
  /// </summary>
  [JsonPropertyName("nextScrapeTime")]
  public long? NextScrapeTime { get; set; }

  /// <summary>
  /// Gets or sets scrape state.
  /// </summary>
  [JsonPropertyName("scrapeState")]
  public long? ScrapeState { get; set; }

  /// <summary>
  /// Gets or sets seeder count.
  /// </summary>
  [JsonPropertyName("seederCount")]
  public long? SeederCount { get; set; }

  /// <summary>
  /// Gets or sets site name.
  /// </summary>
  [JsonPropertyName("sitename")]
  public string? SiteName { get; set; }
}

/// <summary>
/// Contains arrays of torrents, and removed torrents in an integer array.
/// </summary>
public class TransmissionTorrents
{
  /// <summary>
  /// Gets or sets array of torrents.
  /// </summary>
  [JsonPropertyName("torrents")]
  public TorrentInfo[]? Torrents { get; set; }

  /// <summary>
  /// Gets or sets array of torrent-id numbers of recently-removed torrents.
  /// </summary>
  [JsonPropertyName("removed")]
  public long[]? Removed { get; set; }
}
