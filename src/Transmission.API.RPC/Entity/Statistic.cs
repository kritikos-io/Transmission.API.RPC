namespace Kritikos.Transmission.API.RPC.Entity;

#nullable enable
using System.Text.Json.Serialization;

/// <summary>
/// Statistic.
/// </summary>
public class Statistic
{
  /// <summary>
  /// Gets or sets active torrent count.
  /// </summary>
  [JsonPropertyName("activeTorrentCount")]
  public long? ActiveTorrentCount { get; set; }

  /// <summary>
  /// Gets or sets download speed.
  /// </summary>
  [JsonPropertyName("downloadSpeed")]
  public long? DownloadSpeed { get; set; }

  /// <summary>
  /// Gets or sets paused torrent count.
  /// </summary>
  [JsonPropertyName("pausedTorrentCount")]
  public long? PausedTorrentCount { get; set; }

  /// <summary>
  /// Gets or sets torrent count.
  /// </summary>
  [JsonPropertyName("torrentCount")]
  public long? TorrentCount { get; set; }

  /// <summary>
  /// Gets or sets upload speed.
  /// </summary>
  [JsonPropertyName("uploadSpeed")]
  public long? UploadSpeed { get; set; }

  /// <summary>
  /// Gets or sets cumulative stats.
  /// </summary>
  [JsonPropertyName("cumulative-stats")]
  public CommonStatistic? CumulativeStats { get; set; }

  /// <summary>
  /// Gets or sets current stats.
  /// </summary>
  [JsonPropertyName("current-stats")]
  public CommonStatistic? CurrentStats { get; set; }
}

/// <summary>
/// Common statistic.
/// </summary>
public class CommonStatistic
{
  /// <summary>
  /// Gets or sets uploaded bytes.
  /// </summary>
  [JsonPropertyName("uploadedBytes")]
  public long? UploadedBytes { get; set; }

  /// <summary>
  /// Gets or sets downloaded bytes.
  /// </summary>
  [JsonPropertyName("downloadedBytes")]
  public long? DownloadedBytes { get; set; }

  /// <summary>
  /// Gets or sets files added.
  /// </summary>
  [JsonPropertyName("filesAdded")]
  public long? FilesAdded { get; set; }

  /// <summary>
  /// Gets or sets session count.
  /// </summary>
  [JsonPropertyName("SessionCount")]
  public long? SessionCount { get; set; }

  /// <summary>
  /// Gets or sets seconds active.
  /// </summary>
  [JsonPropertyName("SecondsActive")]
  public long? SecondsActive { get; set; }
}
