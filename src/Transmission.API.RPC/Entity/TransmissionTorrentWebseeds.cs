namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

/// <summary>
/// A single webseed of a torrent, as reported by the <c>webseeds_ex</c> field
/// (available from Transmission 4.2.0; supersedes the plain <c>webseeds</c> URL list).
/// </summary>
public class TransmissionTorrentWebseeds
{
  /// <summary>
  /// Gets or sets the webseed URL.
  /// </summary>
  [JsonPropertyName("url")]
  public string? Url { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether we are currently downloading from this webseed.
  /// </summary>
  [JsonPropertyName("isDownloading")]
  public bool? IsDownloading { get; set; }

  /// <summary>
  /// Gets or sets the current download rate from this webseed, in bytes per second.
  /// </summary>
  [JsonPropertyName("downloadBytesPerSecond")]
  public long? DownloadBytesPerSecond { get; set; }
}
