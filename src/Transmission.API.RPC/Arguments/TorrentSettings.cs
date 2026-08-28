namespace Kritikos.Transmission.API.RPC.Arguments;

using Kritikos.Transmission.API.RPC.Common;

/// <summary>
/// Torrent settings.
/// </summary>
public class TorrentSettings : ArgumentsBase
{
  /// <summary>
  /// Gets or sets this torrent's bandwidth tr_priority_t.
  /// </summary>
  public long BandwidthPriority
  {
    get { return GetValue<long>("bandwidthPriority"); }
    set { this["bandwidthPriority"] = value; }
  }

  /// <summary>
  /// Gets or sets maximum download speed (KBps).
  /// </summary>
  public long DownloadLimit
  {
    get { return GetValue<long>("downloadLimit"); }
    set { this["downloadLimit"] = value; }
  }

  /// <summary>
  /// Gets or sets a value indicating whether download limit is honored.
  /// </summary>
  public bool DownloadLimited
  {
    get { return GetValue<bool>("downloadLimited"); }
    set { this["downloadLimited"] = value; }
  }

  /// <summary>
  /// Gets or sets the name of this torrent's bandwidth group.
  /// </summary>
  public string Group
  {
    get { return GetValue<string>("group"); }
    set { this["group"] = value; }
  }

  /// <summary>
  /// Gets or sets a value indicating whether session upload limits are honored.
  /// </summary>
  public bool HonorsSessionLimits
  {
    get { return GetValue<bool>("honorsSessionLimits"); }
    set { this["honorsSessionLimits"] = value; }
  }

  /// <summary>
  /// Gets or sets torrent id array.
  /// </summary>
  public object[] Ids
  {
    get { return GetValue<object[]>("ids"); }
    set { this["ids"] = value; }
  }

  /// <summary>
  /// Gets or sets array of strings containing the labels assigned to the torrent.
  /// </summary>
  public string[] Labels
  {
    get { return GetValue<string[]>("labels"); }
    set { this["labels"] = value; }
  }

  /// <summary>
  /// Gets or sets new location of the torrent's content.
  /// </summary>
  public string Location
  {
    get { return GetValue<string>("location"); }
    set { this["location"] = value; }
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
  /// Gets or sets position of this torrent in its queue [0...n).
  /// </summary>
  public long QueuePosition
  {
    get { return GetValue<long>("queuePosition"); }
    set { this["queuePosition"] = value; }
  }

  /// <summary>
  /// Gets or sets torrent-level number of minutes of seeding inactivity.
  /// </summary>
  public long SeedIdleLimit
  {
    get { return GetValue<long>("seedIdleLimit"); }
    set { this["seedIdleLimit"] = value; }
  }

  /// <summary>
  /// Gets or sets which seeding inactivity mode to use. 0=Global 1=Single 2=Unlimited.
  /// </summary>
  public long SeedIdleMode
  {
    get { return GetValue<long>("seedIdleMode"); }
    set { this["seedIdleMode"] = value; }
  }

  /// <summary>
  /// Gets or sets torrent-level seeding ratio.
  /// </summary>
  public double SeedRatioLimit
  {
    get { return GetValue<double>("seedRatioLimit"); }
    set { this["seedRatioLimit"] = value; }
  }

  /// <summary>
  /// Gets or sets which ratio mode to use. 0=Global 1=Single 2=Unlimited.
  /// </summary>
  public long SeedRatioMode
  {
    get { return GetValue<long>("seedRatioMode"); }
    set { this["seedRatioMode"] = value; }
  }

  /// <summary>
  /// Gets or sets a value indicating whether whether to download the torrent sequentially.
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

  /// <summary>
  /// Gets or sets maximum upload speed (KBps).
  /// </summary>
  public long UploadLimit
  {
    get { return GetValue<long>("uploadLimit"); }
    set { this["uploadLimit"] = value; }
  }

  /// <summary>
  /// Gets or sets a value indicating whether upload limit is honored.
  /// </summary>
  public bool UploadLimited
  {
    get { return GetValue<bool>("uploadLimited"); }
    set { this["uploadLimited"] = value; }
  }

  /// <summary>
  /// Gets or sets strings of announce URLs to add.
  /// </summary>
  [Obsolete("TrackerAdd is obsolete since Transmission 4.0.0, use TrackerList instead.")]
  public string[] TrackerAdd
  {
    get { return GetValue<string[]>("trackerAdd"); }
    set { this["trackerAdd"] = value; }
  }

  /// <summary>
  /// Gets or sets ids of trackers to remove.
  /// </summary>
  [Obsolete("TrackerRemove is obsolete since Transmission 4.0.0, use TrackerList instead.")]
  public long[] TrackerRemove
  {
    get { return GetValue<long[]>("trackerRemove"); }
    set { this["trackerRemove"] = value; }
  }

  /// <summary>
  /// Gets or sets pairs of IDs of announce URLs to replace along with their new value.
  /// </summary>
  [Obsolete("TrackerReplace is obsolete since Transmission 4.0.0, use TrackerList instead.")]
  public KeyValuePair<int, string>[] TrackerReplace
  {
    get { return GetValue<KeyValuePair<int, string>[]>("trackerReplace"); }
    set { this["trackerReplace"] = value; }
  }

  /// <summary>
  /// Gets or sets string of announce URLs, one per line, with a blank line between tiers.
  /// </summary>
  public string[] TrackerList
  {
    get { return GetValue<string[]>("trackerList"); }
    set { this["trackerList"] = value; }
  }

  /// <summary>
  /// Gets or sets files wanted.
  /// </summary>
  public int[] FilesWanted
  {
    get { return GetValue<int[]>("files-wanted"); }
    set { this["files-wanted"] = value; }
  }

  /// <summary>
  /// Gets or sets files unwanted.
  /// </summary>
  public int[] FilesUnwanted
  {
    get { return GetValue<int[]>("files-unwanted"); }
    set { this["files-unwanted"] = value; }
  }

  /// <summary>
  /// Gets or sets high priority files.
  /// </summary>
  public int[] PriorityHigh
  {
    get { return GetValue<int[]>("priority-high"); }
    set { this["priority-high"] = value; }
  }

  /// <summary>
  /// Gets or sets low priority files.
  /// </summary>
  public int[] PriorityLow
  {
    get { return GetValue<int[]>("priority-low"); }
    set { this["priority-low"] = value; }
  }

  /// <summary>
  /// Gets or sets normal priority files.
  /// </summary>
  public int[] PriorityNormal
  {
    get { return GetValue<int[]>("priority-normal"); }
    set { this["priority-normal"] = value; }
  }
}
