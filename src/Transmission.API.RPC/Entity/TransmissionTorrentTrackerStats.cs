namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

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
  /// Gets or sets the number of peers currently downloading, available from Transmission 4.1.0.
  /// </summary>
  [JsonPropertyName("downloaderCount")]
  public long? DownloaderCount { get; set; }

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
