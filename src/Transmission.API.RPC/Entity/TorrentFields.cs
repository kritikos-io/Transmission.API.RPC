namespace Kritikos.Transmission.API.RPC.Entity;

/// <summary>
/// Torrent fields.
/// <para>
/// Values are the snake_case spelling introduced with RPC semver 6.0.0
/// (Transmission 4.1.0). They are translated back to the legacy camelCase and
/// kebab-case spellings automatically when the client talks the bespoke protocol,
/// and the legacy spellings are still accepted as input.
/// </para>
/// </summary>
public sealed class TorrentFields
{
  /// <summary>
  /// activity_date (legacy activityDate).
  /// </summary>
  public const string ACTIVITYDATE = "activity_date";

  /// <summary>
  /// added_date (legacy addedDate).
  /// </summary>
  public const string ADDEDDATE = "added_date";

  /// <summary>
  /// availability.
  /// </summary>
  public const string AVAILABILITY = "availability";

  /// <summary>
  /// bandwidth_priority (legacy bandwidthPriority).
  /// </summary>
  public const string BANDWIDTHPRIORITY = "bandwidth_priority";

  /// <summary>
  /// comment.
  /// </summary>
  public const string COMMENT = "comment";

  /// <summary>
  /// corrupt_ever (legacy corruptEver).
  /// </summary>
  public const string CORRUPTEVER = "corrupt_ever";

  /// <summary>
  /// creator.
  /// </summary>
  public const string CREATOR = "creator";

  /// <summary>
  /// date_created (legacy dateCreated).
  /// </summary>
  public const string DATECREATED = "date_created";

  /// <summary>
  /// desired_available (legacy desiredAvailable).
  /// </summary>
  public const string DESIREDAVAILABLE = "desired_available";

  /// <summary>
  /// done_date (legacy doneDate).
  /// </summary>
  public const string DONEDATE = "done_date";

  /// <summary>
  /// download_dir (legacy downloadDir).
  /// </summary>
  public const string DOWNLOADDIR = "download_dir";

  /// <summary>
  /// downloaded_ever (legacy downloadedEver).
  /// </summary>
  public const string DOWNLOADEDEVER = "downloaded_ever";

  /// <summary>
  /// download_limit (legacy downloadLimit).
  /// </summary>
  public const string DOWNLOADLIMIT = "download_limit";

  /// <summary>
  /// download_limited (legacy downloadLimited).
  /// </summary>
  public const string DOWNLOADLIMITED = "download_limited";

  /// <summary>
  /// edit_date (legacy editDate).
  /// </summary>
  public const string EDITDATE = "edit_date";

  /// <summary>
  /// error.
  /// </summary>
  public const string ERROR = "error";

  /// <summary>
  /// error_string (legacy errorString).
  /// </summary>
  public const string ERRORSTRING = "error_string";

  /// <summary>
  /// eta.
  /// </summary>
  public const string ETA = "eta";

  /// <summary>
  /// eta_idle (legacy etaIdle).
  /// </summary>
  public const string ETAIDLE = "eta_idle";

  /// <summary>
  /// file_count (legacy file-count).
  /// </summary>
  public const string FILECOUNT = "file_count";

  /// <summary>
  /// files.
  /// </summary>
  public const string FILES = "files";

  /// <summary>
  /// file_stats (legacy fileStats).
  /// </summary>
  public const string FILESTATS = "file_stats";

  /// <summary>
  /// group.
  /// </summary>
  public const string GROUP = "group";

  /// <summary>
  /// hash_string (legacy hashString).
  /// </summary>
  public const string HASHSTRING = "hash_string";

  /// <summary>
  /// have_unchecked (legacy haveUnchecked).
  /// </summary>
  public const string HAVEUNCHECKED = "have_unchecked";

  /// <summary>
  /// have_valid (legacy haveValid).
  /// </summary>
  public const string HAVEVALID = "have_valid";

  /// <summary>
  /// honors_session_limits (legacy honorsSessionLimits).
  /// </summary>
  public const string HONORSSESSIONLIMITS = "honors_session_limits";

  /// <summary>
  /// id.
  /// </summary>
  public const string ID = "id";

  /// <summary>
  /// is_finished (legacy isFinished).
  /// </summary>
  public const string ISFINISHED = "is_finished";

  /// <summary>
  /// is_private (legacy isPrivate).
  /// </summary>
  public const string ISPRIVATE = "is_private";

  /// <summary>
  /// is_stalled (legacy isStalled).
  /// </summary>
  public const string ISSTALLED = "is_stalled";

  /// <summary>
  /// labels.
  /// </summary>
  public const string LABELS = "labels";

  /// <summary>
  /// left_until_done (legacy leftUntilDone).
  /// </summary>
  public const string LEFTUNTILDONE = "left_until_done";

  /// <summary>
  /// magnet_link (legacy magnetLink).
  /// </summary>
  public const string MAGNETLINK = "magnet_link";

  /// <summary>
  /// manual_announce_time (legacy manualAnnounceTime).
  /// </summary>
  public const string MANUALANNOUNCETIME = "manual_announce_time";

  /// <summary>
  /// max_connected_peers (legacy maxConnectedPeers).
  /// </summary>
  public const string MAXCONNECTEDPEERS = "max_connected_peers";

  /// <summary>
  /// metadata_percent_complete (legacy metadataPercentComplete).
  /// </summary>
  public const string METADATAPERCENTCOMPLETE = "metadata_percent_complete";

  /// <summary>
  /// name.
  /// </summary>
  public const string NAME = "name";

  /// <summary>
  /// peer_limit (legacy peer-limit).
  /// </summary>
  public const string PEERLIMIT = "peer_limit";

  /// <summary>
  /// peers.
  /// </summary>
  public const string PEERS = "peers";

  /// <summary>
  /// peers_connected (legacy peersConnected).
  /// </summary>
  public const string PEERSCONNECTED = "peers_connected";

  /// <summary>
  /// peers_from (legacy peersFrom).
  /// </summary>
  public const string PEERSFROM = "peers_from";

  /// <summary>
  /// peers_getting_from_us (legacy peersGettingFromUs).
  /// </summary>
  public const string PEERSGETTINGFROMUS = "peers_getting_from_us";

  /// <summary>
  /// peers_sending_to_us (legacy peersSendingToUs).
  /// </summary>
  public const string PEERSSENDINGTOUS = "peers_sending_to_us";

  /// <summary>
  /// percent_complete (legacy percentComplete).
  /// </summary>
  public const string PERCENTCOMPLETE = "percent_complete";

  /// <summary>
  /// percent_done (legacy percentDone).
  /// </summary>
  public const string PERCENTDONE = "percent_done";

  /// <summary>
  /// pieces.
  /// </summary>
  public const string PIECES = "pieces";

  /// <summary>
  /// piece_count (legacy pieceCount).
  /// </summary>
  public const string PIECECOUNT = "piece_count";

  /// <summary>
  /// piece_size (legacy pieceSize).
  /// </summary>
  public const string PIECESIZE = "piece_size";

  /// <summary>
  /// priorities.
  /// </summary>
  public const string PRIORITIES = "priorities";

  /// <summary>
  /// primary_mime_type (legacy primary-mime-type).
  /// </summary>
  public const string PRIMARYMIMETYPE = "primary_mime_type";

  /// <summary>
  /// queue_position (legacy queuePosition).
  /// </summary>
  public const string QUEUEPOSITION = "queue_position";

  /// <summary>
  /// rate_download (legacy rateDownload).
  /// </summary>
  public const string RATEDOWNLOAD = "rate_download";

  /// <summary>
  /// rate_upload (legacy rateUpload).
  /// </summary>
  public const string RATEUPLOAD = "rate_upload";

  /// <summary>
  /// recheck_progress (legacy recheckProgress).
  /// </summary>
  public const string RECHECKPROGRESS = "recheck_progress";

  /// <summary>
  /// seconds_downloading (legacy secondsDownloading).
  /// </summary>
  public const string SECONDSDOWNLOADING = "seconds_downloading";

  /// <summary>
  /// seconds_seeding (legacy secondsSeeding).
  /// </summary>
  public const string SECONDSSEEDING = "seconds_seeding";

  /// <summary>
  /// seed_idle_limit (legacy seedIdleLimit).
  /// </summary>
  public const string SEEDIDLELIMIT = "seed_idle_limit";

  /// <summary>
  /// seed_idle_mode (legacy seedIdleMode).
  /// </summary>
  public const string SEEDIDLEMODE = "seed_idle_mode";

  /// <summary>
  /// seed_ratio_limit (legacy seedRatioLimit).
  /// </summary>
  public const string SEEDRATIOLIMIT = "seed_ratio_limit";

  /// <summary>
  /// seed_ratio_mode (legacy seedRatioMode).
  /// </summary>
  public const string SEEDRATIOMODE = "seed_ratio_mode";

  /// <summary>
  /// sequential_download (legacy sequentialDownload).
  /// </summary>
  public const string SEQUENTIALDOWNLOAD = "sequential_download";

  /// <summary>
  /// sequential_download_from_piece (legacy sequentialDownloadFromPiece).
  /// </summary>
  public const string SEQUENTIALDOWNLOADFROMPIECE = "sequential_download_from_piece";

  /// <summary>
  /// size_when_done (legacy sizeWhenDone).
  /// </summary>
  public const string SIZEWHENDONE = "size_when_done";

  /// <summary>
  /// start_date (legacy startDate).
  /// </summary>
  public const string STARTDATE = "start_date";

  /// <summary>
  /// status.
  /// </summary>
  public const string STATUS = "status";

  /// <summary>
  /// trackers.
  /// </summary>
  public const string TRACKERS = "trackers";

  /// <summary>
  /// tracker_list (legacy trackerList).
  /// </summary>
  public const string TRACKERLIST = "tracker_list";

  /// <summary>
  /// tracker_stats (legacy trackerStats).
  /// </summary>
  public const string TRACKERSTATS = "tracker_stats";

  /// <summary>
  /// total_size (legacy totalSize).
  /// </summary>
  public const string TOTALSIZE = "total_size";

  /// <summary>
  /// torrent_file (legacy torrentFile).
  /// </summary>
  public const string TORRENTFILE = "torrent_file";

  /// <summary>
  /// uploaded_ever (legacy uploadedEver).
  /// </summary>
  public const string UPLOADEDEVER = "uploaded_ever";

  /// <summary>
  /// upload_limit (legacy uploadLimit).
  /// </summary>
  public const string UPLOADLIMIT = "upload_limit";

  /// <summary>
  /// upload_limited (legacy uploadLimited).
  /// </summary>
  public const string UPLOADLIMITED = "upload_limited";

  /// <summary>
  /// upload_ratio (legacy uploadRatio).
  /// </summary>
  public const string UPLOADRATIO = "upload_ratio";

  /// <summary>
  /// wanted.
  /// </summary>
  public const string WANTED = "wanted";

  /// <summary>
  /// webseeds.
  /// </summary>
  public const string WEBSEEDS = "webseeds";

  /// <summary>
  /// webseeds_ex; per-webseed detail, available from Transmission 4.1.0.
  /// </summary>
  public const string WEBSEEDSEX = "webseeds_ex";

  /// <summary>
  /// webseeds_sending_to_us (legacy webseedsSendingToUs).
  /// </summary>
  public const string WEBSEEDSSENDINGTOUS = "webseeds_sending_to_us";

  private TorrentFields()
  {
  }

  /// <summary>
  /// Gets all fields.
  /// </summary>
  public static string[] ALL_FIELDS
  {
    get
    {
      return
      [
        ACTIVITYDATE,
        ADDEDDATE,
        AVAILABILITY,
        BANDWIDTHPRIORITY,
        COMMENT,
        CORRUPTEVER,
        CREATOR,
        DATECREATED,
        DESIREDAVAILABLE,
        DONEDATE,
        DOWNLOADDIR,
        DOWNLOADEDEVER,
        DOWNLOADLIMIT,
        DOWNLOADLIMITED,
        EDITDATE,
        ERROR,
        ERRORSTRING,
        ETA,
        ETAIDLE,
        FILECOUNT,
        FILES,
        FILESTATS,
        GROUP,
        HASHSTRING,
        HAVEUNCHECKED,
        HAVEVALID,
        HONORSSESSIONLIMITS,
        ID,
        ISFINISHED,
        ISPRIVATE,
        ISSTALLED,
        LABELS,
        LEFTUNTILDONE,
        MAGNETLINK,
        MANUALANNOUNCETIME,
        MAXCONNECTEDPEERS,
        METADATAPERCENTCOMPLETE,
        NAME,
        PEERLIMIT,
        PEERS,
        PEERSCONNECTED,
        PEERSFROM,
        PEERSGETTINGFROMUS,
        PEERSSENDINGTOUS,
        PERCENTCOMPLETE,
        PERCENTDONE,
        PIECES,
        PIECECOUNT,
        PIECESIZE,
        PRIORITIES,
        PRIMARYMIMETYPE,
        QUEUEPOSITION,
        RATEDOWNLOAD,
        RATEUPLOAD,
        RECHECKPROGRESS,
        SECONDSDOWNLOADING,
        SECONDSSEEDING,
        SEEDIDLELIMIT,
        SEEDIDLEMODE,
        SEEDRATIOLIMIT,
        SEEDRATIOMODE,
        SEQUENTIALDOWNLOAD,
        SEQUENTIALDOWNLOADFROMPIECE,
        SIZEWHENDONE,
        STARTDATE,
        STATUS,
        TRACKERS,
        TRACKERLIST,
        TRACKERSTATS,
        TOTALSIZE,
        TORRENTFILE,
        UPLOADEDEVER,
        UPLOADLIMIT,
        UPLOADLIMITED,
        UPLOADRATIO,
        WANTED,
        WEBSEEDS,
        WEBSEEDSEX,
        WEBSEEDSSENDINGTOUS,
      ];
    }
  }
}
