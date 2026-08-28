namespace Kritikos.Transmission.API.RPC.Entity;

#nullable enable
using System.Text.Json.Serialization;

/// <summary>
/// FreeSpace.
/// </summary>
public class FreeSpace
{
  /// <summary>
  /// Gets or sets path of the queried directory.
  /// </summary>
  [JsonPropertyName("path")]
  public string? Path { get; set; }

  /// <summary>
  /// Gets or sets the size, in bytes, of the free space in that directory.
  /// </summary>
  [JsonPropertyName("size-bytes")]
  public long? SizeBytes { get; set; }

  /// <summary>
  /// Gets or sets the total capacity, in bytes, of that directory.
  /// </summary>
  [JsonPropertyName("total_size")]
  public long? TotalSize { get; set; }
}
