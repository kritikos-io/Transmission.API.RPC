namespace Kritikos.Transmission.API.RPC.Arguments;

/// <summary>
/// Session fields.
/// </summary>
public sealed class SessionFields
{
  private SessionFields()
  {
  }

  /// <summary>
  /// alt-speed-down.
  /// </summary>
  public const string ALTSPEEDDOWN = "alt-speed-down";

  /// <summary>
  /// alt-speed-enabled.
  /// </summary>
  public const string ALTSPEEDENABLED = "alt-speed-enabled";

  /// <summary>
  /// alt-speed-time-begin.
  /// </summary>
  public const string ALTSPEEDTIMEBEGIN = "alt-speed-time-begin";

  /// <summary>
  /// alt-speed-time-enabled.
  /// </summary>
  public const string ALTSPEEDTIMEENABLED = "alt-speed-time-enabled";

  /// <summary>
  /// alt-speed-time-end.
  /// </summary>
  public const string ALTSPEEDTIMEEND = "alt-speed-time-end";

  /// <summary>
  /// alt-speed-time-day.
  /// </summary>
  public const string ALTSPEEDTIMEDAY = "alt-speed-time-day";

  /// <summary>
  /// alt-speed-up.
  /// </summary>
  public const string ALTSPEEDUP = "alt-speed-up";

  /// <summary>
  /// blocklist-url.
  /// </summary>
  public const string BLOCKLISTURL = "blocklist-url";

  /// <summary>
  /// blocklist-enabled.
  /// </summary>
  public const string BLOCKLISTENABLED = "blocklist-enabled";

  /// <summary>
  /// blocklist-size.
  /// </summary>
  public const string BLOCKLISTSIZE = "blocklist-size";

  /// <summary>
  /// cache-size-mb.
  /// </summary>
  public const string CACHESIZEMB = "cache-size-mb";

  /// <summary>
  /// default-trackers.
  /// </summary>
  public const string DEFAULTTRACKERS = "default-trackers";

  /// <summary>
  /// dht-enabled.
  /// </summary>
  public const string DHTENABLED = "dht-enabled";

  /// <summary>
  /// download-dir.
  /// </summary>
  public const string DOWNLOADDIR = "download-dir";

  /// <summary>
  /// download-dir-free-space.
  /// </summary>
  public const string DOWNLOADDIRFREESPACE = "download-dir-free-space";

  /// <summary>
  /// download-queue-size.
  /// </summary>
  public const string DOWNLOADQUEUESIZE = "download-queue-size";

  /// <summary>
  /// download-queue-enabled.
  /// </summary>
  public const string DOWNLOADQUEUEENABLED = "download-queue-enabled";

  /// <summary>
  /// encryption.
  /// </summary>
  public const string ENCRYPTION = "encryption";

  /// <summary>
  /// idle-seeding-limit.
  /// </summary>
  public const string IDLESEEDINGLIMIT = "idle-seeding-limit";

  /// <summary>
  /// idle-seeding-limit-enabled.
  /// </summary>
  public const string IDLESEEDINGLIMITENABLED = "idle-seeding-limit-enabled";

  /// <summary>
  /// incomplete-dir.
  /// </summary>
  public const string INCOMPLETEDIR = "incomplete-dir";

  /// <summary>
  /// incomplete-dir-enabled.
  /// </summary>
  public const string INCOMPLETEDIRENABLED = "incomplete-dir-enabled";

  /// <summary>
  /// lpd-enabled.
  /// </summary>
  public const string LPDENABLED = "lpd-enabled";

  /// <summary>
  /// peer-limit-global.
  /// </summary>
  public const string PEERLIMITGLOBAL = "peer-limit-global";

  /// <summary>
  /// peer-limit-per-torrent.
  /// </summary>
  public const string PEERLIMITPERTORRENT = "peer-limit-per-torrent";

  /// <summary>
  /// pex-enabled.
  /// </summary>
  public const string PEXENABLED = "pex-enabled";

  /// <summary>
  /// peer-port.
  /// </summary>
  public const string PEERPORT = "peer-port";

  /// <summary>
  /// peer-port-random-on-start.
  /// </summary>
  public const string PEERPORTRANDOMONSTART = "peer-port-random-on-start";

  /// <summary>
  /// port-forwarding-enabled.
  /// </summary>
  public const string PORTFORWARDINGENABLED = "port-forwarding-enabled";

  /// <summary>
  /// queue-stalled-enabled.
  /// </summary>
  public const string QUEUESTALLEDENABLED = "queue-stalled-enabled";

  /// <summary>
  /// queue-stalled-minutes.
  /// </summary>
  public const string QUEUESTALLEDMINUTES = "queue-stalled-minutes";

  /// <summary>
  /// rename-partial-files.
  /// </summary>
  public const string RENAMEPARTIALFILES = "rename-partial-files";

  /// <summary>
  /// session-id.
  /// </summary>
  public const string SESSIONID = "session-id";

  /// <summary>
  /// script-torrent-added-filename.
  /// </summary>
  public const string SCRIPTTORRENTADDEDFILENAME = "script-torrent-added-filename";

  /// <summary>
  /// script-torrent-added-enabled.
  /// </summary>
  public const string SCRIPTTORRENTADDEDENABLED = "script-torrent-added-enabled";

  /// <summary>
  /// script-torrent-done-filename.
  /// </summary>
  public const string SCRIPTTORRENTDONEFILENAME = "script-torrent-done-filename";

  /// <summary>
  /// script-torrent-done-enabled.
  /// </summary>
  public const string SCRIPTTORRENTDONEENABLED = "script-torrent-done-enabled";

  /// <summary>
  /// script-torrent-done-seeding-filename.
  /// </summary>
  public const string SCRIPTTORRENTDONESEEDINGFILENAME = "script-torrent-done-seeding-filename";

  /// <summary>
  /// script-torrent-done-seeding-enabled.
  /// </summary>
  public const string SCRIPTTORRENTDONESEEDINGENABLED = "script-torrent-done-seeding-enabled";

  /// <summary>
  /// seedRatioLimit.
  /// </summary>
  public const string SEEDRATIOLIMIT = "seedRatioLimit";

  /// <summary>
  /// seedRatioLimited.
  /// </summary>
  public const string SEEDRATIOLIMITED = "seedRatioLimited";

  /// <summary>
  /// seed-queue-size.
  /// </summary>
  public const string SEEDQUEUESIZE = "seed-queue-size";

  /// <summary>
  /// seed-queue-enabled.
  /// </summary>
  public const string SEEDQUEUEENABLED = "seed-queue-enabled";

  /// <summary>
  /// speed-limit-down.
  /// </summary>
  public const string SPEEDLIMITDOWN = "speed-limit-down";

  /// <summary>
  /// speed-limit-down-enabled.
  /// </summary>
  public const string SPEEDLIMITDOWNENABLED = "speed-limit-down-enabled";

  /// <summary>
  /// speed-limit-up.
  /// </summary>
  public const string SPEEDLIMITUP = "speed-limit-up";

  /// <summary>
  /// speed-limit-up-enabled.
  /// </summary>
  public const string SPEEDLIMITUPENABLED = "speed-limit-up-enabled";

  /// <summary>
  /// start-added-torrents.
  /// </summary>
  public const string STARTADDEDTORRENTS = "start-added-torrents";

  /// <summary>
  /// trash-original-torrent-files.
  /// </summary>
  public const string TRASHORIGINALTORRENTFILES = "trash-original-torrent-files";

  /// <summary>
  /// units.
  /// </summary>
  public const string UNITS = "units";

  /// <summary>
  /// utp-enabled.
  /// </summary>
  public const string UTPENABLED = "utp-enabled";

  /// <summary>
  /// config-dir.
  /// </summary>
  public const string CONFIGDIR = "config-dir";

  /// <summary>
  /// rpc-version.
  /// </summary>
  public const string RPCVERSION = "rpc-version";

  /// <summary>
  /// rpc-version-minimum.
  /// </summary>
  public const string RPCVERSIONMINIMUM = "rpc-version-minimum";

  /// <summary>
  /// rpc-version-semver.
  /// </summary>
  public const string RPCVERSIONSEMVER = "rpc-version-semver";

  /// <summary>
  /// version.
  /// </summary>
  public const string VERSION = "version";

  /// <summary>
  /// Gets all fields.
  /// </summary>
  public static string[] ALL_FIELDS
  {
    get
    {
      return new string[]
      {
        ALTSPEEDDOWN,
                  ALTSPEEDENABLED,
                  ALTSPEEDTIMEBEGIN,
                  ALTSPEEDTIMEENABLED,
                  ALTSPEEDTIMEEND,
                  ALTSPEEDTIMEDAY,
                  ALTSPEEDUP,
                  BLOCKLISTURL,
                  BLOCKLISTENABLED,
                  BLOCKLISTSIZE,
                  CACHESIZEMB,
                  DEFAULTTRACKERS,
                  DHTENABLED,
                  DOWNLOADDIR,

                  // DOWNLOAD_DIR_FREE_SPACE, // Deprecated
                  DOWNLOADQUEUESIZE,
                  DOWNLOADQUEUEENABLED,
                  ENCRYPTION,
                  IDLESEEDINGLIMIT,
                  IDLESEEDINGLIMITENABLED,
                  INCOMPLETEDIR,
                  INCOMPLETEDIRENABLED,
                  LPDENABLED,
                  PEERLIMITGLOBAL,
                  PEERLIMITPERTORRENT,
                  PEXENABLED,
                  PEERPORT,
                  PEERPORTRANDOMONSTART,
                  PORTFORWARDINGENABLED,
                  QUEUESTALLEDENABLED,
                  QUEUESTALLEDMINUTES,
                  RENAMEPARTIALFILES,
                  SESSIONID,
                  SCRIPTTORRENTADDEDFILENAME,
                  SCRIPTTORRENTADDEDENABLED,
                  SCRIPTTORRENTDONEFILENAME,
                  SCRIPTTORRENTDONEENABLED,
                  SCRIPTTORRENTDONESEEDINGFILENAME,
                  SCRIPTTORRENTDONESEEDINGENABLED,
                  SEEDRATIOLIMIT,
                  SEEDRATIOLIMITED,
                  SEEDQUEUESIZE,
                  SEEDQUEUEENABLED,
                  SPEEDLIMITDOWN,
                  SPEEDLIMITDOWNENABLED,
                  SPEEDLIMITUP,
                  SPEEDLIMITUPENABLED,
                  STARTADDEDTORRENTS,
                  TRASHORIGINALTORRENTFILES,
                  UNITS,
                  UTPENABLED,
                  CONFIGDIR,
                  RPCVERSION,
                  RPCVERSIONMINIMUM,
                  RPCVERSIONSEMVER,
                  VERSION,
      };
    }
  }
}
