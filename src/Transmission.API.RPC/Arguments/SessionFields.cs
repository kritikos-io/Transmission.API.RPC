namespace Kritikos.Transmission.API.RPC.Arguments;

/// <summary>
/// Session fields.
/// <para>
/// Values are the snake_case spelling introduced with RPC semver 6.0.0
/// (Transmission 4.1.0). They are translated back to the legacy kebab-case and
/// camelCase spellings automatically when the client talks the bespoke protocol,
/// and the legacy spellings are still accepted as input.
/// </para>
/// </summary>
public sealed class SessionFields
{
  /// <summary>
  /// alt_speed_down (legacy alt-speed-down).
  /// </summary>
  public const string ALTSPEEDDOWN = "alt_speed_down";

  /// <summary>
  /// alt_speed_enabled (legacy alt-speed-enabled).
  /// </summary>
  public const string ALTSPEEDENABLED = "alt_speed_enabled";

  /// <summary>
  /// alt_speed_time_begin (legacy alt-speed-time-begin).
  /// </summary>
  public const string ALTSPEEDTIMEBEGIN = "alt_speed_time_begin";

  /// <summary>
  /// alt_speed_time_enabled (legacy alt-speed-time-enabled).
  /// </summary>
  public const string ALTSPEEDTIMEENABLED = "alt_speed_time_enabled";

  /// <summary>
  /// alt_speed_time_end (legacy alt-speed-time-end).
  /// </summary>
  public const string ALTSPEEDTIMEEND = "alt_speed_time_end";

  /// <summary>
  /// alt_speed_time_day (legacy alt-speed-time-day).
  /// </summary>
  public const string ALTSPEEDTIMEDAY = "alt_speed_time_day";

  /// <summary>
  /// alt_speed_up (legacy alt-speed-up).
  /// </summary>
  public const string ALTSPEEDUP = "alt_speed_up";

  /// <summary>
  /// anti_brute_force_enabled (legacy anti-brute-force-enabled).
  /// </summary>
  public const string ANTIBRUTEFORCEENABLED = "anti_brute_force_enabled";

  /// <summary>
  /// blocklist_url (legacy blocklist-url).
  /// </summary>
  public const string BLOCKLISTURL = "blocklist_url";

  /// <summary>
  /// blocklist_enabled (legacy blocklist-enabled).
  /// </summary>
  public const string BLOCKLISTENABLED = "blocklist_enabled";

  /// <summary>
  /// blocklist_size (legacy blocklist-size).
  /// </summary>
  public const string BLOCKLISTSIZE = "blocklist_size";

  /// <summary>
  /// cache_size_mib (legacy cache-size-mb; renamed, not just re-spelled).
  /// </summary>
  public const string CACHESIZEMB = "cache_size_mib";

  /// <summary>
  /// default_trackers (legacy default-trackers).
  /// </summary>
  public const string DEFAULTTRACKERS = "default_trackers";

  /// <summary>
  /// dht_enabled (legacy dht-enabled).
  /// </summary>
  public const string DHTENABLED = "dht_enabled";

  /// <summary>
  /// download_dir (legacy download-dir).
  /// </summary>
  public const string DOWNLOADDIR = "download_dir";

  /// <summary>
  /// download_dir_free_space (legacy download-dir-free-space).
  /// </summary>
  public const string DOWNLOADDIRFREESPACE = "download_dir_free_space";

  /// <summary>
  /// download_queue_size (legacy download-queue-size).
  /// </summary>
  public const string DOWNLOADQUEUESIZE = "download_queue_size";

  /// <summary>
  /// download_queue_enabled (legacy download-queue-enabled).
  /// </summary>
  public const string DOWNLOADQUEUEENABLED = "download_queue_enabled";

  /// <summary>
  /// encryption.
  /// </summary>
  public const string ENCRYPTION = "encryption";

  /// <summary>
  /// idle_seeding_limit (legacy idle-seeding-limit).
  /// </summary>
  public const string IDLESEEDINGLIMIT = "idle_seeding_limit";

  /// <summary>
  /// idle_seeding_limit_enabled (legacy idle-seeding-limit-enabled).
  /// </summary>
  public const string IDLESEEDINGLIMITENABLED = "idle_seeding_limit_enabled";

  /// <summary>
  /// incomplete_dir (legacy incomplete-dir).
  /// </summary>
  public const string INCOMPLETEDIR = "incomplete_dir";

  /// <summary>
  /// incomplete_dir_enabled (legacy incomplete-dir-enabled).
  /// </summary>
  public const string INCOMPLETEDIRENABLED = "incomplete_dir_enabled";

  /// <summary>
  /// lpd_enabled (legacy lpd-enabled).
  /// </summary>
  public const string LPDENABLED = "lpd_enabled";

  /// <summary>
  /// peer_limit_global (legacy peer-limit-global).
  /// </summary>
  public const string PEERLIMITGLOBAL = "peer_limit_global";

  /// <summary>
  /// peer_limit_per_torrent (legacy peer-limit-per-torrent).
  /// </summary>
  public const string PEERLIMITPERTORRENT = "peer_limit_per_torrent";

  /// <summary>
  /// pex_enabled (legacy pex-enabled).
  /// </summary>
  public const string PEXENABLED = "pex_enabled";

  /// <summary>
  /// peer_port (legacy peer-port).
  /// </summary>
  public const string PEERPORT = "peer_port";

  /// <summary>
  /// peer_port_random_on_start (legacy peer-port-random-on-start).
  /// </summary>
  public const string PEERPORTRANDOMONSTART = "peer_port_random_on_start";

  /// <summary>
  /// port_forwarding_enabled (legacy port-forwarding-enabled).
  /// </summary>
  public const string PORTFORWARDINGENABLED = "port_forwarding_enabled";

  /// <summary>
  /// preferred_transports; ordered transport list, available from Transmission 4.1.0.
  /// </summary>
  public const string PREFERREDTRANSPORTS = "preferred_transports";

  /// <summary>
  /// queue_stalled_enabled (legacy queue-stalled-enabled).
  /// </summary>
  public const string QUEUESTALLEDENABLED = "queue_stalled_enabled";

  /// <summary>
  /// queue_stalled_minutes (legacy queue-stalled-minutes).
  /// </summary>
  public const string QUEUESTALLEDMINUTES = "queue_stalled_minutes";

  /// <summary>
  /// rename_partial_files (legacy rename-partial-files).
  /// </summary>
  public const string RENAMEPARTIALFILES = "rename_partial_files";

  /// <summary>
  /// reqq (legacy reqq).
  /// </summary>
  public const string REQQ = "reqq";

  /// <summary>
  /// sequential_download (legacy sequential-download).
  /// </summary>
  public const string SEQUENTIALDOWNLOAD = "sequential_download";

  /// <summary>
  /// tcp_enabled (legacy tcp-enabled). Read-only: rejected by session-set.
  /// </summary>
  public const string TCPENABLED = "tcp_enabled";

  /// <summary>
  /// session_id (legacy session-id).
  /// </summary>
  public const string SESSIONID = "session_id";

  /// <summary>
  /// script_torrent_added_filename (legacy script-torrent-added-filename).
  /// </summary>
  public const string SCRIPTTORRENTADDEDFILENAME = "script_torrent_added_filename";

  /// <summary>
  /// script_torrent_added_enabled (legacy script-torrent-added-enabled).
  /// </summary>
  public const string SCRIPTTORRENTADDEDENABLED = "script_torrent_added_enabled";

  /// <summary>
  /// script_torrent_done_filename (legacy script-torrent-done-filename).
  /// </summary>
  public const string SCRIPTTORRENTDONEFILENAME = "script_torrent_done_filename";

  /// <summary>
  /// script_torrent_done_enabled (legacy script-torrent-done-enabled).
  /// </summary>
  public const string SCRIPTTORRENTDONEENABLED = "script_torrent_done_enabled";

  /// <summary>
  /// script_torrent_done_seeding_filename (legacy script-torrent-done-seeding-filename).
  /// </summary>
  public const string SCRIPTTORRENTDONESEEDINGFILENAME = "script_torrent_done_seeding_filename";

  /// <summary>
  /// script_torrent_done_seeding_enabled (legacy script-torrent-done-seeding-enabled).
  /// </summary>
  public const string SCRIPTTORRENTDONESEEDINGENABLED = "script_torrent_done_seeding_enabled";

  /// <summary>
  /// seed_ratio_limit (legacy seedRatioLimit).
  /// </summary>
  public const string SEEDRATIOLIMIT = "seed_ratio_limit";

  /// <summary>
  /// seed_ratio_limited (legacy seedRatioLimited).
  /// </summary>
  public const string SEEDRATIOLIMITED = "seed_ratio_limited";

  /// <summary>
  /// seed_queue_size (legacy seed-queue-size).
  /// </summary>
  public const string SEEDQUEUESIZE = "seed_queue_size";

  /// <summary>
  /// seed_queue_enabled (legacy seed-queue-enabled).
  /// </summary>
  public const string SEEDQUEUEENABLED = "seed_queue_enabled";

  /// <summary>
  /// speed_limit_down (legacy speed-limit-down).
  /// </summary>
  public const string SPEEDLIMITDOWN = "speed_limit_down";

  /// <summary>
  /// speed_limit_down_enabled (legacy speed-limit-down-enabled).
  /// </summary>
  public const string SPEEDLIMITDOWNENABLED = "speed_limit_down_enabled";

  /// <summary>
  /// speed_limit_up (legacy speed-limit-up).
  /// </summary>
  public const string SPEEDLIMITUP = "speed_limit_up";

  /// <summary>
  /// speed_limit_up_enabled (legacy speed-limit-up-enabled).
  /// </summary>
  public const string SPEEDLIMITUPENABLED = "speed_limit_up_enabled";

  /// <summary>
  /// start_added_torrents (legacy start-added-torrents).
  /// </summary>
  public const string STARTADDEDTORRENTS = "start_added_torrents";

  /// <summary>
  /// trash_original_torrent_files (legacy trash-original-torrent-files).
  /// </summary>
  public const string TRASHORIGINALTORRENTFILES = "trash_original_torrent_files";

  /// <summary>
  /// units.
  /// </summary>
  public const string UNITS = "units";

  /// <summary>
  /// utp_enabled (legacy utp-enabled); superseded by preferred_transports in 4.1.0.
  /// </summary>
  public const string UTPENABLED = "utp_enabled";

  /// <summary>
  /// config_dir (legacy config-dir).
  /// </summary>
  public const string CONFIGDIR = "config_dir";

  /// <summary>
  /// rpc_version (legacy rpc-version).
  /// </summary>
  public const string RPCVERSION = "rpc_version";

  /// <summary>
  /// rpc_version_minimum (legacy rpc-version-minimum).
  /// </summary>
  public const string RPCVERSIONMINIMUM = "rpc_version_minimum";

  /// <summary>
  /// rpc_version_semver (legacy rpc-version-semver).
  /// </summary>
  public const string RPCVERSIONSEMVER = "rpc_version_semver";

  /// <summary>
  /// version.
  /// </summary>
  public const string VERSION = "version";

  private SessionFields()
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
        ALTSPEEDDOWN,
        ALTSPEEDENABLED,
        ALTSPEEDTIMEBEGIN,
        ALTSPEEDTIMEENABLED,
        ALTSPEEDTIMEEND,
        ALTSPEEDTIMEDAY,
        ALTSPEEDUP,
        ANTIBRUTEFORCEENABLED,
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
        PREFERREDTRANSPORTS,
        QUEUESTALLEDENABLED,
        QUEUESTALLEDMINUTES,
        RENAMEPARTIALFILES,
        REQQ,
        SEQUENTIALDOWNLOAD,
        TCPENABLED,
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
      ];
    }
  }
}
