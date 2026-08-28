namespace Kritikos.Transmission.API.RPC.Entity;

/// <summary>
/// Torrent fields.
/// </summary>
public sealed class TorrentFields
{
  private TorrentFields()
  {
  }

  /// <summary>
  /// activityDate.
  /// </summary>
  public const string ACTIVITYDATE = "activityDate";

  /// <summary>
  /// addedDate.
  /// </summary>
  public const string ADDEDDATE = "addedDate";

  /// <summary>
  /// availability.
  /// </summary>
  public const string AVAILABILITY = "availability";

  /// <summary>
  /// bandwidthPriority.
  /// </summary>
  public const string BANDWIDTHPRIORITY = "bandwidthPriority";

  /// <summary>
  /// comment.
  /// </summary>
  public const string COMMENT = "comment";

  /// <summary>
  /// corruptEver.
  /// </summary>
  public const string CORRUPTEVER = "corruptEver";

  /// <summary>
  /// creator.
  /// </summary>
  public const string CREATOR = "creator";

  /// <summary>
  /// dateCreated.
  /// </summary>
  public const string DATECREATED = "dateCreated";

  /// <summary>
  /// desiredAvailable.
  /// </summary>
  public const string DESIREDAVAILABLE = "desiredAvailable";

  /// <summary>
  /// doneDate.
  /// </summary>
  public const string DONEDATE = "doneDate";

  /// <summary>
  /// downloadDir.
  /// </summary>
  public const string DOWNLOADDIR = "downloadDir";

  /// <summary>
  /// downloadedEver.
  /// </summary>
  public const string DOWNLOADEDEVER = "downloadedEver";

  /// <summary>
  /// downloadLimit.
  /// </summary>
  public const string DOWNLOADLIMIT = "downloadLimit";

  /// <summary>
  /// downloadLimited.
  /// </summary>
  public const string DOWNLOADLIMITED = "downloadLimited";

  /// <summary>
  /// editDate.
  /// </summary>
  public const string EDITDATE = "editDate";

  /// <summary>
  /// error.
  /// </summary>
  public const string ERROR = "error";

  /// <summary>
  /// errorString.
  /// </summary>
  public const string ERRORSTRING = "errorString";

  /// <summary>
  /// eta.
  /// </summary>
  public const string ETA = "eta";

  /// <summary>
  /// etaIdle.
  /// </summary>
  public const string ETAIDLE = "etaIdle";

  /// <summary>
  /// file-count.
  /// </summary>
  public const string FILECOUNT = "file-count";

  /// <summary>
  /// files.
  /// </summary>
  public const string FILES = "files";

  /// <summary>
  /// fileStats.
  /// </summary>
  public const string FILESTATS = "fileStats";

  /// <summary>
  /// group.
  /// </summary>
  public const string GROUP = "group";

  /// <summary>
  /// hashString.
  /// </summary>
  public const string HASHSTRING = "hashString";

  /// <summary>
  /// haveUnchecked.
  /// </summary>
  public const string HAVEUNCHECKED = "haveUnchecked";

  /// <summary>
  /// haveValid.
  /// </summary>
  public const string HAVEVALID = "haveValid";

  /// <summary>
  /// honorsSessionLimits.
  /// </summary>
  public const string HONORSSESSIONLIMITS = "honorsSessionLimits";

  /// <summary>
  /// id.
  /// </summary>
  public const string ID = "id";

  /// <summary>
  /// isFinished.
  /// </summary>
  public const string ISFINISHED = "isFinished";

  /// <summary>
  /// isPrivate.
  /// </summary>
  public const string ISPRIVATE = "isPrivate";

  /// <summary>
  /// isStalled.
  /// </summary>
  public const string ISSTALLED = "isStalled";

  /// <summary>
  /// labels.
  /// </summary>
  public const string LABELS = "labels";

  /// <summary>
  /// leftUntilDone.
  /// </summary>
  public const string LEFTUNTILDONE = "leftUntilDone";

  /// <summary>
  /// magnetLink.
  /// </summary>
  public const string MAGNETLINK = "magnetLink";

  /// <summary>
  /// manualAnnounceTime.
  /// </summary>
  public const string MANUALANNOUNCETIME = "manualAnnounceTime";

  /// <summary>
  /// maxConnectedPeers.
  /// </summary>
  public const string MAXCONNECTEDPEERS = "maxConnectedPeers";

  /// <summary>
  /// metadataPercentComplete.
  /// </summary>
  public const string METADATAPERCENTCOMPLETE = "metadataPercentComplete";

  /// <summary>
  /// name.
  /// </summary>
  public const string NAME = "name";

  /// <summary>
  /// peer-limit.
  /// </summary>
  public const string PEERLIMIT = "peer-limit";

  /// <summary>
  /// peers.
  /// </summary>
  public const string PEERS = "peers";

  /// <summary>
  /// peersConnected.
  /// </summary>
  public const string PEERSCONNECTED = "peersConnected";

  /// <summary>
  /// peersFrom.
  /// </summary>
  public const string PEERSFROM = "peersFrom";

  /// <summary>
  /// peersGettingFromUs.
  /// </summary>
  public const string PEERSGETTINGFROMUS = "peersGettingFromUs";

  /// <summary>
  /// peersSendingToUs.
  /// </summary>
  public const string PEERSSENDINGTOUS = "peersSendingToUs";

  /// <summary>
  /// percentComplete.
  /// </summary>
  public const string PERCENTCOMPLETE = "percentComplete";

  /// <summary>
  /// percentDone.
  /// </summary>
  public const string PERCENTDONE = "percentDone";

  /// <summary>
  /// pieces.
  /// </summary>
  public const string PIECES = "pieces";

  /// <summary>
  /// pieceCount.
  /// </summary>
  public const string PIECECOUNT = "pieceCount";

  /// <summary>
  /// pieceSize.
  /// </summary>
  public const string PIECESIZE = "pieceSize";

  /// <summary>
  /// priorities.
  /// </summary>
  public const string PRIORITIES = "priorities";

  /// <summary>
  /// primary-mime-type.
  /// </summary>
  public const string PRIMARYMIMETYPE = "primary-mime-type";

  /// <summary>
  /// queuePosition.
  /// </summary>
  public const string QUEUEPOSITION = "queuePosition";

  /// <summary>
  /// rateDownload.
  /// </summary>
  public const string RATEDOWNLOAD = "rateDownload";

  /// <summary>
  /// rateUpload.
  /// </summary>
  public const string RATEUPLOAD = "rateUpload";

  /// <summary>
  /// recheckProgress.
  /// </summary>
  public const string RECHECKPROGRESS = "recheckProgress";

  /// <summary>
  /// secondsDownloading.
  /// </summary>
  public const string SECONDSDOWNLOADING = "secondsDownloading";

  /// <summary>
  /// secondsSeeding.
  /// </summary>
  public const string SECONDSSEEDING = "secondsSeeding";

  /// <summary>
  /// seedIdleLimit.
  /// </summary>
  public const string SEEDIDLELIMIT = "seedIdleLimit";

  /// <summary>
  /// seedIdleMode.
  /// </summary>
  public const string SEEDIDLEMODE = "seedIdleMode";

  /// <summary>
  /// seedRatioLimit.
  /// </summary>
  public const string SEEDRATIOLIMIT = "seedRatioLimit";

  /// <summary>
  /// seedRatioMode.
  /// </summary>
  public const string SEEDRATIOMODE = "seedRatioMode";

  /// <summary>
  /// sequentialDownload.
  /// </summary>
  public const string SEQUENTIALDOWNLOAD = "sequentialDownload";

  /// <summary>
  /// sizeWhenDone.
  /// </summary>
  public const string SIZEWHENDONE = "sizeWhenDone";

  /// <summary>
  /// startDate.
  /// </summary>
  public const string STARTDATE = "startDate";

  /// <summary>
  /// status.
  /// </summary>
  public const string STATUS = "status";

  /// <summary>
  /// trackers.
  /// </summary>
  public const string TRACKERS = "trackers";

  /// <summary>
  /// trackerList.
  /// </summary>
  public const string TRACKERLIST = "trackerList";

  /// <summary>
  /// trackerStats.
  /// </summary>
  public const string TRACKERSTATS = "trackerStats";

  /// <summary>
  /// totalSize.
  /// </summary>
  public const string TOTALSIZE = "totalSize";

  /// <summary>
  /// torrentFile.
  /// </summary>
  public const string TORRENTFILE = "torrentFile";

  /// <summary>
  /// uploadedEver.
  /// </summary>
  public const string UPLOADEDEVER = "uploadedEver";

  /// <summary>
  /// uploadLimit.
  /// </summary>
  public const string UPLOADLIMIT = "uploadLimit";

  /// <summary>
  /// uploadLimited.
  /// </summary>
  public const string UPLOADLIMITED = "uploadLimited";

  /// <summary>
  /// uploadRatio.
  /// </summary>
  public const string UPLOADRATIO = "uploadRatio";

  /// <summary>
  /// wanted.
  /// </summary>
  public const string WANTED = "wanted";

  /// <summary>
  /// webseeds.
  /// </summary>
  public const string WEBSEEDS = "webseeds";

  /// <summary>
  /// webseedsSendingToUs.
  /// </summary>
  public const string WEBSEEDSSENDINGTOUS = "webseedsSendingToUs";

  /// <summary>
  /// Gets all fields.
  /// </summary>
  public static string[] ALL_FIELDS
  {
    get
    {
      return new string[]
      {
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
                  WEBSEEDSSENDINGTOUS,
      };
    }
  }
}
