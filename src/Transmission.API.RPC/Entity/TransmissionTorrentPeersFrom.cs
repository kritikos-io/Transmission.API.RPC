namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

/// <summary>
/// Torrent peers from.
/// </summary>
public class TransmissionTorrentPeersFrom
{
  /// <summary>
  /// Gets or sets from cache.
  /// </summary>
  [JsonPropertyName("fromCache")]
  public long? FromCache { get; set; }

  /// <summary>
  /// Gets or sets from DHT.
  /// </summary>
  [JsonPropertyName("fromDht")]
  public long? FromDht { get; set; }

  /// <summary>
  /// Gets or sets peers found through NAT holepunching, available from Transmission 4.2.0.
  /// </summary>
  [JsonPropertyName("fromHolepunch")]
  public long? FromHolepunch { get; set; }

  /// <summary>
  /// Gets or sets from incoming.
  /// </summary>
  [JsonPropertyName("fromIncoming")]
  public long? FromIncoming { get; set; }

  /// <summary>
  /// Gets or sets from LPD.
  /// </summary>
  [JsonPropertyName("fromLpd")]
  public long? FromLpd { get; set; }

  /// <summary>
  /// Gets or sets from LTEP.
  /// </summary>
  [JsonPropertyName("fromLtep")]
  public long? FromLtep { get; set; }

  /// <summary>
  /// Gets or sets from PEX.
  /// </summary>
  [JsonPropertyName("fromPex")]
  public long? FromPex { get; set; }

  /// <summary>
  /// Gets or sets from tracker.
  /// </summary>
  [JsonPropertyName("fromTracker")]
  public long? FromTracker { get; set; }
}
