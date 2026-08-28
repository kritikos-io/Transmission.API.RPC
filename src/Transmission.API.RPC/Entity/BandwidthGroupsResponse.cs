namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

/// <summary>
/// Wraps the <c>group-get</c> RPC response, which nests the array under a "group" key.
/// </summary>
internal class BandwidthGroupsResponse
{
  /// <summary>
  /// Gets or sets bandwidth groups.
  /// </summary>
  [JsonPropertyName("group")]
  public BandwidthGroup[]? Group { get; set; }
}
