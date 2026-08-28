namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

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
