namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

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
