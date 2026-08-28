namespace Kritikos.Transmission.API.RPC;

using Kritikos.Transmission.API.RPC.Arguments;
using Kritikos.Transmission.API.RPC.Common;
using Kritikos.Transmission.API.RPC.Entity;

/// <summary>
/// Interface for transmission client.
/// </summary>
public interface ITransmissionClient
{
  /// <summary>
  /// Gets the protocol currently in use. Equals <see cref="Protocol"/> unless that is
  /// <see cref="TransmissionProtocol.Auto"/>, in which case it holds the negotiated
  /// result and is only meaningful after the first request.
  /// </summary>
  TransmissionProtocol ActiveProtocol { get; }

  /// <summary>
  /// Gets current tag.
  /// </summary>
  long CurrentTag { get; }

  /// <summary>
  /// Gets the protocol this client was configured with.
  /// </summary>
  TransmissionProtocol Protocol { get; }

  /// <summary>
  /// Gets session ID.
  /// </summary>
  string? SessionID { get; }

  /// <summary>
  /// Gets host url.
  /// </summary>
  string Url { get; }

  /// <summary>
  /// Update blocklist (API: blocklist-update).
  /// </summary>
  /// <returns>Blocklist size.</returns>
  Task<long?> BlocklistUpdateAsync();

  /// <summary>
  /// Sends the <c>session-close</c> RPC (API: session-close).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task CloseSessionAsync();

  /// <summary>
  /// Clears the cached <c>X-Transmission-Session-Id</c> so that the next
  /// request performs a fresh handshake. Client-side only — does not
  /// contact the daemon.
  /// </summary>
  void ResetSessionId();

  /// <summary>
  /// Get free space is available in a client-specified folder.
  /// </summary>
  /// <param name="path">The directory to query.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task<FreeSpace?> FreeSpaceAsync(string path);

  /// <summary>
  /// Get information of current session (API: session-get).
  /// </summary>
  /// <returns>Session information.</returns>
  Task<SessionInfo?> GetSessionInformationAsync();

  /// <summary>
  /// Get information of current session (API: session-get).
  /// </summary>
  /// <param name="fields">Optional fields of session information.</param>
  /// <returns>Session information.</returns>
  Task<SessionInfo?> GetSessionInformationAsync(string[] fields);

  /// <summary>
  /// Get session stat.
  /// </summary>
  /// <returns>Session stat.</returns>
  Task<Statistic?> GetSessionStatisticAsync();

  /// <summary>
  /// See if your incoming peer port is accessible from the outside world (API: port-test).
  /// </summary>
  /// <param name="ipProtocol">
  /// Optional protocol to test, available from Transmission 4.1.0. Passing
  /// <see cref="PortTestProtocol.Unknown"/> or <see langword="null"/> leaves the choice to the
  /// daemon, preserving the pre-4.1.0 behaviour.
  /// </param>
  /// <returns>A Tuple with a boolean of whether the port test succeeded, and a PortTestProtocol enum of which protocol was used for the test.</returns>
  Task<Tuple<bool?, PortTestProtocol>> PortTestAsync(PortTestProtocol? ipProtocol = null);

  /// <summary>
  /// Set information to current session (API: session-set).
  /// </summary>
  /// <param name="settings">New session settings.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task SetSessionSettingsAsync(SessionSettings settings);

  /// <summary>
  /// Add torrent (API: torrent-add).
  /// </summary>
  /// <param name="torrent">The torrent to add, identified by either a metainfo blob or a filename/magnet link.</param>
  /// <returns>Torrent info (ID, Name and HashString).</returns>
  Task<NewTorrentInfo?> TorrentAddAsync(NewTorrent torrent);

  /// <summary>
  /// Get fields of recently active torrents (API: torrent-get).
  /// </summary>
  /// <param name="fields">Fields of torrents.</param>
  /// <returns>Torrents info.</returns>
  Task<TransmissionTorrents?> TorrentGetRecentlyActiveAsync(string[] fields);

  /// <summary>
  /// Get fields of torrents from ids (API: torrent-get).
  /// </summary>
  /// <param name="fields">Fields of torrents.</param>
  /// <param name="ids">IDs of torrents (null or empty for get all torrents).</param>
  /// <returns>Torrents info.</returns>
  Task<TransmissionTorrents?> TorrentGetAsync(string[] fields, params long[] ids);

  /// <summary>
  /// Move torrents to bottom in queue  (API: queue-move-bottom).
  /// </summary>
  /// <param name="ids">Torrents id.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentQueueMoveBottomAsync(long[] ids);

  /// <summary>
  /// Move down torrents in queue (API: queue-move-down).
  /// </summary>
  /// <param name="ids">Torrents id.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentQueueMoveDownAsync(long[] ids);

  /// <summary>
  /// Move torrents in queue on top (API: queue-move-top).
  /// </summary>
  /// <param name="ids">Torrents id.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentQueueMoveTopAsync(long[] ids);

  /// <summary>
  /// Move up torrents in queue (API: queue-move-up).
  /// </summary>
  /// <param name="ids">Torrents id.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentQueueMoveUpAsync(long[] ids);

  /// <summary>
  /// Remove torrents (API: torrent-remove).
  /// </summary>
  /// <param name="ids">Torrents id.</param>
  /// <param name="deleteData">Remove local data.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentRemoveAsync(long[] ids, bool deleteData = false);

  /// <summary>
  /// Rename a file or directory in a torrent (API: torrent-rename-path).
  /// </summary>
  /// <param name="id">The torrent whose path will be renamed.</param>
  /// <param name="path">The path to the file or folder that will be renamed.</param>
  /// <param name="name">The file or folder's new name.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task<RenameTorrentInfo?> TorrentRenamePathAsync(long id, string path, string name);

  /// <summary>
  /// Set torrent params (API: torrent-set).
  /// </summary>
  /// <param name="settings">Torrent settings.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentSetAsync(TorrentSettings settings);

  /// <summary>
  /// Set new location for torrents files (API: torrent-set-location).
  /// </summary>
  /// <param name="ids">Torrent ids.</param>
  /// <param name="location">The new torrent location.</param>
  /// <param name="move">Move from previous location.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentSetLocationAsync(long[] ids, string location, bool move);

  /// <summary>
  /// Start recently active torrents (API: torrent-start).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentStartRecentlyActiveAsync();

  /// <summary>
  /// Start torrents (API: torrent-start).
  /// </summary>
  /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentStartAsync(object[] ids);

  /// <summary>
  /// Start now recently active torrents (API: torrent-start-now).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentStartNowRecentlyActiveAsync();

  /// <summary>
  /// Start now torrents (API: torrent-start-now).
  /// </summary>
  /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentStartNowAsync(object[] ids);

  /// <summary>
  /// Stop recently active torrents (API: torrent-stop).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentStopRecentlyActiveAsync();

  /// <summary>
  /// Stop torrents (API: torrent-stop).
  /// </summary>
  /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentStopAsync(object[] ids);

  /// <summary>
  /// Verify recently active torrents (API: torrent-verify).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentVerifyRecentlyActiveAsync();

  /// <summary>
  /// Verify torrents (API: torrent-verify).
  /// </summary>
  /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentVerifyAsync(object[] ids);

  /// <summary>
  /// Reannounce recently active torrents (API: torrent-reannounce).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentReannounceRecentlyActiveAsync();

  /// <summary>
  /// Reannounce torrents (API: torrent-reannounce).
  /// </summary>
  /// <param name="ids">A list of torrent id numbers, sha1 hash strings, or both.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task TorrentReannounceAsync(object[] ids);

  /// <summary>
  /// Get bandwidth groups (API: group-get).
  /// </summary>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task<BandwidthGroup[]?> BandwidthGroupGetAsync();

  /// <summary>
  /// Get bandwidth groups (API: group-get).
  /// </summary>
  /// <param name="groups">Optional names of groups to get.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task<BandwidthGroup[]?> BandwidthGroupGetAsync(string[] groups);

  /// <summary>
  /// Set bandwidth groups (API: group-set).
  /// </summary>
  /// <param name="group">A bandwidth group to set.</param>
  /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
  Task BandwidthGroupSetAsync(BandwidthGroupSettings group);
}
