namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

/// <summary>
/// Session information.
/// </summary>
public class SessionInfo
{
  /// <summary>
  /// Gets or sets max global download speed (KBps).
  /// </summary>
  [JsonPropertyName("alt-speed-down")]
  public long? AlternativeSpeedDown { get; set; }

  /// <summary>
  /// Gets or sets true means use the alt speeds.
  /// </summary>
  [JsonPropertyName("alt-speed-enabled")]
  public bool? AlternativeSpeedEnabled { get; set; }

  /// <summary>
  /// Gets or sets when to turn on alt speeds (units: minutes after midnight).
  /// </summary>
  [JsonPropertyName("alt-speed-time-begin")]
  public long? AlternativeSpeedTimeBegin { get; set; }

  /// <summary>
  /// Gets or sets true means the scheduled on/off times are used.
  /// </summary>
  [JsonPropertyName("alt-speed-time-enabled")]
  public bool? AlternativeSpeedTimeEnabled { get; set; }

  /// <summary>
  /// Gets or sets when to turn off alt speeds.
  /// </summary>
  [JsonPropertyName("alt-speed-time-end")]
  public long? AlternativeSpeedTimeEnd { get; set; }

  /// <summary>
  /// Gets or sets what day(s) to turn on alt speeds.
  /// </summary>
  [JsonPropertyName("alt-speed-time-day")]
  public long? AlternativeSpeedTimeDay { get; set; }

  /// <summary>
  /// Gets or sets max global upload speed (KBps).
  /// </summary>
  [JsonPropertyName("alt-speed-up")]
  public long? AlternativeSpeedUp { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether basic brute-force protection is enabled
  /// for the RPC server.
  /// </summary>
  [JsonPropertyName("anti-brute-force-enabled")]
  public bool? AntiBruteForceEnabled { get; set; }

  /// <summary>
  /// Gets or sets location of the blocklist to use for "blocklist-update".
  /// </summary>
  [JsonPropertyName("blocklist-url")]
  public string? BlocklistUrl { get; set; }

  /// <summary>
  /// Gets or sets true means enabled.
  /// </summary>
  [JsonPropertyName("blocklist-enabled")]
  public bool? BlocklistEnabled { get; set; }

  /// <summary>
  /// Gets or sets number of rules in the blocklist.
  /// </summary>
  [JsonPropertyName("blocklist-size")]
  public long? BlocklistSize { get; set; }

  /// <summary>
  /// Gets or sets maximum size of the disk cache (MB).
  /// </summary>
  [JsonPropertyName("cache-size-mb")]
  [Obsolete("Deprecated in Transmission 4.2.0. The memory cache is being removed and this setting is unused; it will be removed in Transmission 5.0.0.")]
  public long? CacheSizeMb { get; set; }

  /// <summary>
  /// Gets or sets default announce URLs, one per line, and a blank line between tiers.
  /// </summary>
  [JsonPropertyName("default-trackers")]
  public string? DefaultTrackers { get; set; }

  /// <summary>
  /// Gets or sets allow DHT in public torrents.
  /// </summary>
  [JsonPropertyName("dht-enabled")]
  public bool? DhtEnabled { get; set; }

  /// <summary>
  /// Gets or sets default path to download torrents.
  /// </summary>
  [JsonPropertyName("download-dir")]
  public string? DownloadDirectory { get; set; }

  /// <summary>
  /// Gets or sets free space in download dir.
  /// </summary>
  [JsonPropertyName("download-dir-free-space")]
  [JsonConverter(typeof(LenientStringConverter))] // some Transmission versions send this as a number, not a string
  [Obsolete("Obsolete since Transmission 4.0.0. Use the free-space method instead.")]
  public string? DownloadDirectoryFreeSpace { get; set; }

  /// <summary>
  /// Gets or sets max number of torrents to download at once (see download-queue-enabled).
  /// </summary>
  [JsonPropertyName("download-queue-size")]
  public long? DownloadQueueSize { get; set; }

  /// <summary>
  /// Gets or sets if true, limit how many torrents can be downloaded at once.
  /// </summary>
  [JsonPropertyName("download-queue-enabled")]
  public bool? DownloadQueueEnabled { get; set; }

  /// <summary>
  /// Gets or sets "required", "preferred", "tolerated".
  /// </summary>
  [JsonPropertyName("encryption")]
  public string? Encryption { get; set; }

  /// <summary>
  /// Gets or sets torrents we're seeding will be stopped if they're idle for this long.
  /// </summary>
  [JsonPropertyName("idle-seeding-limit")]
  public long? IdleSeedingLimit { get; set; }

  /// <summary>
  /// Gets or sets true if the seeding inactivity limit is honored by default.
  /// </summary>
  [JsonPropertyName("idle-seeding-limit-enabled")]
  public bool? IdleSeedingLimitEnabled { get; set; }

  /// <summary>
  /// Gets or sets path for incomplete torrents, when enabled.
  /// </summary>
  [JsonPropertyName("incomplete-dir")]
  public string? IncompleteDirectory { get; set; }

  /// <summary>
  /// Gets or sets true means keep torrents in incomplete-dir until done.
  /// </summary>
  [JsonPropertyName("incomplete-dir-enabled")]
  public bool? IncompleteDirectoryEnabled { get; set; }

  /// <summary>
  /// Gets or sets true means allow Local Peer Discovery in public torrents.
  /// </summary>
  [JsonPropertyName("lpd-enabled")]
  public bool? LpdEnabled { get; set; }

  /// <summary>
  /// Gets or sets maximum global number of peers.
  /// </summary>
  [JsonPropertyName("peer-limit-global")]
  public long? PeerLimitGlobal { get; set; }

  /// <summary>
  /// Gets or sets maximum global number of peers.
  /// </summary>
  [JsonPropertyName("peer-limit-per-torrent")]
  public long? PeerLimitPerTorrent { get; set; }

  /// <summary>
  /// Gets or sets true means allow pex in public torrents.
  /// </summary>
  [JsonPropertyName("pex-enabled")]
  public bool? PexEnabled { get; set; }

  /// <summary>
  /// Gets or sets port number.
  /// </summary>
  [JsonPropertyName("peer-port")]
  public long? PeerPort { get; set; }

  /// <summary>
  /// Gets or sets true means pick a random peer port on launch.
  /// </summary>
  [JsonPropertyName("peer-port-random-on-start")]
  public bool? PeerPortRandomOnStart { get; set; }

  /// <summary>
  /// Gets or sets true means enabled.
  /// </summary>
  [JsonPropertyName("port-forwarding-enabled")]
  public bool? PortForwardingEnabled { get; set; }

  /// <summary>
  /// Gets or sets whether or not to consider idle torrents as stalled.
  /// </summary>
  [JsonPropertyName("queue-stalled-enabled")]
  public bool? QueueStalledEnabled { get; set; }

  /// <summary>
  /// Gets or sets torrents that are idle for N minuets aren't counted toward seed-queue-size or download-queue-size.
  /// </summary>
  [JsonPropertyName("queue-stalled-minutes")]
  public long? QueueStalledMinutes { get; set; }

  /// <summary>
  /// Gets or sets true means append ".part" to incomplete files.
  /// </summary>
  [JsonPropertyName("rename-partial-files")]
  public bool? RenamePartialFiles { get; set; }

  /// <summary>
  /// Gets or sets the number of outstanding block requests a peer may queue in the
  /// client, available from Transmission 4.1.0.
  /// </summary>
  [JsonPropertyName("reqq")]
  public long? Reqq { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether added torrents default to sequential
  /// download, available from Transmission 4.1.0.
  /// </summary>
  [JsonPropertyName("sequential-download")]
  public bool? SequentialDownload { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether TCP is allowed. Read-only: unlike the other
  /// session properties this one is rejected by session-set.
  /// </summary>
  [JsonPropertyName("tcp-enabled")]
  [Obsolete("Deprecated in Transmission 4.1.0. Use PreferredTransports instead.")]
  public bool? TcpEnabled { get; set; }

  /// <summary>
  /// Gets or sets session ID.
  /// </summary>
  [JsonPropertyName("session-id")]
  public string? SessionId { get; set; }

  /// <summary>
  /// Gets or sets filename of the script to run.
  /// </summary>
  [JsonPropertyName("script-torrent-added-filename")]
  public string? ScriptTorrentAddedFilename { get; set; }

  /// <summary>
  /// Gets or sets whether or not to call the "added" script.
  /// </summary>
  [JsonPropertyName("script-torrent-added-enabled")]
  public bool? ScriptTorrentAddedEnabled { get; set; }

  /// <summary>
  /// Gets or sets filename of the script to run.
  /// </summary>
  [JsonPropertyName("script-torrent-done-filename")]
  public string? ScriptTorrentDoneFilename { get; set; }

  /// <summary>
  /// Gets or sets whether or not to call the "done" script.
  /// </summary>
  [JsonPropertyName("script-torrent-done-enabled")]
  public bool? ScriptTorrentDoneEnabled { get; set; }

  /// <summary>
  /// Gets or sets filename of the script to run.
  /// </summary>
  [JsonPropertyName("script-torrent-done-seeding-filename")]
  public string? ScriptTorrentDoneSeedingFilename { get; set; }

  /// <summary>
  /// Gets or sets whether or not to call the "done seeding" script.
  /// </summary>
  [JsonPropertyName("script-torrent-done-seeding-enabled")]
  public bool? ScriptTorrentDoneSeedingEnabled { get; set; }

  /// <summary>
  /// Gets or sets the default seed ratio for torrents to use.
  /// </summary>
  [JsonPropertyName("seedRatioLimit")]
  public double? SeedRatioLimit { get; set; }

  /// <summary>
  /// Gets or sets true if seedRatioLimit is honored by default.
  /// </summary>
  [JsonPropertyName("seedRatioLimited")]
  public bool? SeedRatioLimited { get; set; }

  /// <summary>
  /// Gets or sets max number of torrents to uploaded at once (see seed-queue-enabled).
  /// </summary>
  [JsonPropertyName("seed-queue-size")]
  public long? SeedQueueSize { get; set; }

  /// <summary>
  /// Gets or sets if true, limit how many torrents can be uploaded at once.
  /// </summary>
  [JsonPropertyName("seed-queue-enabled")]
  public bool? SeedQueueEnabled { get; set; }

  /// <summary>
  /// Gets or sets max global download speed (KBps).
  /// </summary>
  [JsonPropertyName("speed-limit-down")]
  [JsonConverter(typeof(LenientLongConverter))] // Transmission 4.1.0 returned this as a fractional number.
  public long? SpeedLimitDown { get; set; }

  /// <summary>
  /// Gets or sets true means enabled.
  /// </summary>
  [JsonPropertyName("speed-limit-down-enabled")]
  public bool? SpeedLimitDownEnabled { get; set; }

  /// <summary>
  ///  Gets or sets max global upload speed (KBps).
  /// </summary>
  [JsonPropertyName("speed-limit-up")]
  [JsonConverter(typeof(LenientLongConverter))] // Transmission 4.1.0 returned this as a fractional number.
  public long? SpeedLimitUp { get; set; }

  /// <summary>
  /// Gets or sets true means enabled.
  /// </summary>
  [JsonPropertyName("speed-limit-up-enabled")]
  public bool? SpeedLimitUpEnabled { get; set; }

  /// <summary>
  /// Gets or sets true means added torrents will be started right away.
  /// </summary>
  [JsonPropertyName("start-added-torrents")]
  public bool? StartAddedTorrents { get; set; }

  /// <summary>
  /// Gets or sets true means the .torrent file of added torrents will be deleted.
  /// </summary>
  [JsonPropertyName("trash-original-torrent-files")]
  public bool? TrashOriginalTorrentFiles { get; set; }

  /// <summary>
  /// Gets or sets units.
  /// </summary>
  [JsonPropertyName("units")]
  public Units? Units { get; set; }

  /// <summary>
  /// Gets or sets true means allow utp.
  /// </summary>
  [JsonPropertyName("utp-enabled")]
  [Obsolete("Deprecated in Transmission 4.1.0. Use PreferredTransports instead.")]
  public bool? UtpEnabled { get; set; }

  /// <summary>
  /// Gets or sets the ordered transport preference, available from Transmission 4.1.0.
  /// Supersedes the <c>tcp-enabled</c>/<c>utp-enabled</c> pair, which cannot express
  /// an ordering.
  /// </summary>
  [JsonPropertyName("preferred-transports")]
  public string[]? PreferredTransports { get; set; }

  /// <summary>
  /// Gets or sets location of transmission's configuration directory.
  /// </summary>
  [JsonPropertyName("config-dir")]
  public string? ConfigDirectory { get; set; }

  /// <summary>
  /// Gets or sets the current RPC API version.
  /// </summary>
  [JsonPropertyName("rpc-version")]
  [Obsolete("Deprecated in Transmission 4.1.0. Use RpcVersionSemver instead.")]
  public long? RpcVersion { get; set; }

  /// <summary>
  /// Gets or sets the minimum RPC API version supported.
  /// </summary>
  [JsonPropertyName("rpc-version-minimum")]
  [Obsolete("Deprecated in Transmission 4.1.0. Use RpcVersionSemver instead.")]
  public long? RpcVersionMinimum { get; set; }

  /// <summary>
  /// Gets or sets current RPC API version in a semver-compatible string.
  /// </summary>
  [JsonPropertyName("rpc-version-semver")]
  public string? RpcVersionSemver { get; set; }

  /// <summary>
  /// Gets or sets long? version string "$version ($revision)".
  /// </summary>
  [JsonPropertyName("version")]
  public string? Version { get; set; }
}
