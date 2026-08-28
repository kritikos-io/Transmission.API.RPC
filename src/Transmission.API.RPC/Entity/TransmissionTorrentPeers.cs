namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

/// <summary>
/// Torrent peers.
/// </summary>
public class TransmissionTorrentPeers
{
  /// <summary>
  /// Gets or sets address.
  /// </summary>
  [JsonPropertyName("address")]
  public string? Address { get; set; }

  /// <summary>
  /// Gets or sets the number of bytes downloaded from this peer.
  /// </summary>
  [JsonPropertyName("bytesToClient")]
  public long? BytesToClient { get; set; }

  /// <summary>
  /// Gets or sets the number of bytes uploaded to this peer.
  /// </summary>
  [JsonPropertyName("bytesToPeer")]
  public long? BytesToPeer { get; set; }

  /// <summary>
  /// Gets or sets the peer's BitTorrent peer id.
  /// </summary>
  [JsonPropertyName("peerId")]
  public string? PeerId { get; set; }

  /// <summary>
  /// Gets or sets client name.
  /// </summary>
  [JsonPropertyName("clientName")]
  public string? ClientName { get; set; }

  /// <summary>
  /// Gets or sets client is choked.
  /// </summary>
  [JsonPropertyName("clientIsChoked")]
  public bool? ClientIsChoked { get; set; }

  /// <summary>
  /// Gets or sets client is Interested.
  /// </summary>
  [JsonPropertyName("clientIsInterested")]
  public bool? ClientIsInterested { get; set; }

  /// <summary>
  /// Gets or sets flag string.
  /// </summary>
  [JsonPropertyName("flagStr")]
  public string? FlagStr { get; set; }

  /// <summary>
  /// Gets or sets is downloading from.
  /// </summary>
  [JsonPropertyName("isDownloadingFrom")]
  public bool? IsDownloadingFrom { get; set; }

  /// <summary>
  /// Gets or sets is encrypted.
  /// </summary>
  [JsonPropertyName("isEncrypted")]
  public bool? IsEncrypted { get; set; }

  /// <summary>
  /// Gets or sets is incoming.
  /// </summary>
  [JsonPropertyName("isIncoming")]
  public bool? IsIncoming { get; set; }

  /// <summary>
  /// Gets or sets is uploading to.
  /// </summary>
  [JsonPropertyName("isUploadingTo")]
  public bool? IsUploadingTo { get; set; }

  /// <summary>
  /// Gets or sets is UTP.
  /// </summary>
  [JsonPropertyName("isUTP")]
  public bool? IsUtp { get; set; }

  /// <summary>
  /// Gets or sets peer is choked.
  /// </summary>
  [JsonPropertyName("peerIsChoked")]
  public bool? PeerIsChoked { get; set; }

  /// <summary>
  /// Gets or sets peer is Interested.
  /// </summary>
  [JsonPropertyName("peerIsInterested")]
  public bool? PeerIsInterested { get; set; }

  /// <summary>
  /// Gets or sets port.
  /// </summary>
  [JsonPropertyName("port")]
  public long? Port { get; set; }

  /// <summary>
  /// Gets or sets progress.
  /// </summary>
  [JsonPropertyName("progress")]
  public double? Progress { get; set; }

  /// <summary>
  /// Gets or sets rate to client.
  /// </summary>
  [JsonPropertyName("rateToClient")]
  public long? RateToClient { get; set; }

  /// <summary>
  /// Gets or sets rate to peer.
  /// </summary>
  [JsonPropertyName("rateToPeer")]
  public long? RateToPeer { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether the peer supports NAT holepunching,
  /// available from Transmission 4.2.0.
  /// </summary>
  [JsonPropertyName("supportsHolepunch")]
  public bool? SupportsHolepunch { get; set; }
}
