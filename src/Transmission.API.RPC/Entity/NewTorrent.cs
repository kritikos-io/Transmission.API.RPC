namespace Kritikos.Transmission.API.RPC.Entity;

using Kritikos.Transmission.API.RPC.Common;

/// <summary>
/// Information about the torrent file, that will be added.
/// </summary>
public class NewTorrent : ArgumentsBase
{
  /// <summary>
  /// Gets or sets pointer to a string of one or more cookies.
  /// </summary>
  public string Cookies
  {
    get { return GetValue<string>("cookies"); }
    set { this["cookies"] = value; }
  }

  /// <summary>
  /// Gets or sets path to download the torrent to.
  /// </summary>
  public string DownloadDirectory
  {
    get { return GetValue<string>("download-dir"); }
    set { this["download-dir"] = value; }
  }

  /// <summary>
  /// Gets or sets filename (relative to the server) or URL of the .torrent file (Priority than the metadata).
  /// </summary>
  public string Filename
  {
    get { return GetValue<string>("filename"); }
    set { this["filename"] = value; }
  }

  /// <summary>
  /// Gets or sets array of labels applied to the torrent.
  /// </summary>
  public string[] Labels
  {
    get { return GetValue<string[]>("labels"); }
    set { this["labels"] = value; }
  }

  /// <summary>
  /// Gets or sets base64-encoded .torrent content.
  /// </summary>
  public string Metainfo
  {
    get { return GetValue<string>("metainfo"); }
    set { this["metainfo"] = value; }
  }

  /// <summary>
  /// Gets or sets a value indicating whether if true, don't start the torrent.
  /// </summary>
  public bool Paused
  {
    get { return GetValue<bool>("paused"); }
    set { this["paused"] = value; }
  }

  /// <summary>
  /// Gets or sets maximum number of peers.
  /// </summary>
  public long PeerLimit
  {
    get { return GetValue<long>("peer-limit"); }
    set { this["peer-limit"] = value; }
  }

  /// <summary>
  /// Gets or sets torrent's bandwidth priority.
  /// </summary>
  public long BandwidthPriority
  {
    get { return GetValue<long>("bandwidthPriority"); }
    set { this["bandwidthPriority"] = value; }
  }

  /// <summary>
  /// Gets or sets indices of file(s) to download.
  /// </summary>
  public long[] FilesWanted
  {
    get { return GetValue<long[]>("files-wanted"); }
    set { this["files-wanted"] = value; }
  }

  /// <summary>
  /// Gets or sets indices of file(s) to download.
  /// </summary>
  public long[] FilesUnwanted
  {
    get { return GetValue<long[]>("files-unwanted"); }
    set { this["files-unwanted"] = value; }
  }

  /// <summary>
  /// Gets or sets indices of high-priority file(s).
  /// </summary>
  public long[] PriorityHigh
  {
    get { return GetValue<long[]>("priority-high"); }
    set { this["priority-high"] = value; }
  }

  /// <summary>
  /// Gets or sets indices of low-priority file(s).
  /// </summary>
  public long[] PriorityLow
  {
    get { return GetValue<long[]>("priority-low"); }
    set { this["priority-low"] = value; }
  }

  /// <summary>
  /// Gets or sets indices of normal-priority file(s).
  /// </summary>
  public long[] PriorityNormal
  {
    get { return GetValue<long[]>("priority-normal"); }
    set { this["priority-normal"] = value; }
  }

  /// <summary>
  /// Gets or sets a value indicating whether pieces are downloaded sequentially,
  /// available from Transmission 4.1.0.
  /// </summary>
  public bool SequentialDownload
  {
    get { return GetValue<bool>("sequentialDownload"); }
    set { this["sequentialDownload"] = value; }
  }

  /// <summary>
  /// Gets or sets the piece to start sequential download from, available from
  /// Transmission 4.1.0. Only honoured while <see cref="SequentialDownload"/> is set.
  /// </summary>
  public long SequentialDownloadFromPiece
  {
    get { return GetValue<long>("sequentialDownloadFromPiece"); }
    set { this["sequentialDownloadFromPiece"] = value; }
  }
}
