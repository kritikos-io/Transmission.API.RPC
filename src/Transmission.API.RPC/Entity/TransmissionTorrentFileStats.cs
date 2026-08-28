namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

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
