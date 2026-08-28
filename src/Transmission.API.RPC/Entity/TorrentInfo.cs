namespace Kritikos.Transmission.API.RPC.Entity;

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
  [Obsolete("Deprecated in Transmission 4.1.0. It never worked; do not use it.")]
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
  /// Gets or sets the piece sequential download starts from, available from
  /// Transmission 4.1.0. Only meaningful while <see cref="SequentialDownload"/> is set.
  /// </summary>
  [JsonPropertyName("sequentialDownloadFromPiece")]
  public long? SequentialDownloadFromPiece { get; set; }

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
  [Obsolete("Deprecated in Transmission 4.2.0. Use WebseedsEx instead.")]
  public string[]? Webseeds { get; set; }

  /// <summary>
  /// Gets or sets per-webseed detail, available from Transmission 4.2.0.
  /// </summary>
  [JsonPropertyName("webseedsEx")]
  public TransmissionTorrentWebseeds[]? WebseedsEx { get; set; }

  /// <summary>
  /// Gets or sets web seeds sending to us.
  /// </summary>
  [JsonPropertyName("webseedsSendingToUs")]
  public long? WebseedsSendingToUs { get; set; }
}
