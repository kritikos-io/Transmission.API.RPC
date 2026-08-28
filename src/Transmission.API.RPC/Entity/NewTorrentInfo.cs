namespace Kritikos.Transmission.API.RPC.Entity;

#nullable enable
using System.Text.Json.Serialization;

/// <summary>
/// Information of added torrent.
/// </summary>
public class NewTorrentInfo
{
  /// <summary>
  /// Gets or sets torrent ID.
  /// </summary>
  [JsonPropertyName("id")]
  public int Id { get; set; }

  /// <summary>
  /// Gets or sets torrent name.
  /// </summary>
  [JsonPropertyName("name")]
  public string? Name { get; set; }

  /// <summary>
  /// Gets or sets torrent Hash.
  /// </summary>
  [JsonPropertyName("hashString")]
  public string? HashString { get; set; }

  /// <summary>
  /// Gets or sets whether the torrent is a duplicate of an existing torrent (add failed).
  /// </summary>
  public bool? Duplicate { get; set; }
}
