namespace Kritikos.Transmission.API.RPC.Entity;

#nullable enable
using System.Text.Json.Serialization;

/// <summary>
/// Rename torrent result information.
/// </summary>
public class RenameTorrentInfo
{
  /// <summary>
  /// Gets or sets the torrent's unique Id.
  /// </summary>
  [JsonPropertyName("id")]
  public int Id { get; set; }

  /// <summary>
  /// Gets or sets file path.
  /// </summary>
  [JsonPropertyName("path")]
  public string? Path { get; set; }

  /// <summary>
  /// Gets or sets file name.
  /// </summary>
  [JsonPropertyName("name")]
  public string? Name { get; set; }
}
