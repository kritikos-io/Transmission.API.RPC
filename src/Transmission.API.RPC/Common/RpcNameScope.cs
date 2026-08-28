namespace Kritikos.Transmission.API.RPC.Common;

/// <summary>
/// Disambiguates a snake_case member name back to its legacy spelling.
/// The legacy-to-snake direction is a function; the reverse is not
/// (<c>download-dir</c> and <c>downloadDir</c> both yield <c>download_dir</c>),
/// so every reverse lookup must name the table it belongs to.
/// </summary>
internal enum RpcNameScope
{
  /// <summary>No reverse table applies; names pass through unchanged.</summary>
  None = 0,

  /// <summary>Names belonging to <c>torrent-get</c>.</summary>
  Torrent = 1,

  /// <summary>Names belonging to <c>session-get</c>.</summary>
  Session = 2,
}
