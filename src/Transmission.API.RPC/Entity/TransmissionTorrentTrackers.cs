namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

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
