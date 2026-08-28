namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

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
