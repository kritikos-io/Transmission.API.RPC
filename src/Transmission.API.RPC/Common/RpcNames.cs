namespace Kritikos.Transmission.API.RPC.Common;

using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Text;
using System.Text.Json.Serialization.Metadata;

/// <summary>
/// Translates RPC member names between the legacy Transmission spelling (a mix of
/// kebab-case and camelCase) and the all-snake_case spelling introduced with RPC
/// semver 6.0.0 in Transmission 4.1.0.
/// <para>
/// The legacy spelling stays the annotated source of truth on the DTOs and the
/// snake_case form is derived from it, because legacy-to-snake is a total function
/// while the reverse is ambiguous: <c>download-dir</c> (session-get) and
/// <c>downloadDir</c> (torrent-get) both collapse to <c>download_dir</c>. Reverse
/// lookups are therefore scoped by <see cref="RpcNameScope"/>.
/// </para>
/// </summary>
internal static class RpcNames
{
  /// <summary>
  /// Legacy names whose snake_case form cannot be derived mechanically, either
  /// because the 4.1 rename was not a pure re-spelling (<c>cache-size-mb</c>) or
  /// because a run of capitals would be split per-letter (<c>isUTP</c>).
  /// </summary>
  private static readonly FrozenDictionary<string, string> LegacyOverrides =
    new Dictionary<string, string>(StringComparer.Ordinal)
    {
      ["cache-size-mb"] = "cache_size_mib",
      ["isUTP"] = "is_utp",
    }.ToFrozenDictionary(StringComparer.Ordinal);

  private static readonly ConcurrentDictionary<string, string> ModernCache = new(StringComparer.Ordinal);

  private static readonly string[] LegacyTorrentFieldNames =
  [
    "activityDate",
    "addedDate",
    "availability",
    "bandwidthPriority",
    "comment",
    "corruptEver",
    "creator",
    "dateCreated",
    "desiredAvailable",
    "doneDate",
    "downloadDir",
    "downloadedEver",
    "downloadLimit",
    "downloadLimited",
    "editDate",
    "error",
    "errorString",
    "eta",
    "etaIdle",
    "file-count",
    "files",
    "fileStats",
    "group",
    "hashString",
    "haveUnchecked",
    "haveValid",
    "honorsSessionLimits",
    "id",
    "isFinished",
    "isPrivate",
    "isStalled",
    "labels",
    "leftUntilDone",
    "magnetLink",
    "manualAnnounceTime",
    "maxConnectedPeers",
    "metadataPercentComplete",
    "name",
    "peer-limit",
    "peers",
    "peersConnected",
    "peersFrom",
    "peersGettingFromUs",
    "peersSendingToUs",
    "percentComplete",
    "percentDone",
    "pieces",
    "pieceCount",
    "pieceSize",
    "priorities",
    "primary-mime-type",
    "queuePosition",
    "rateDownload",
    "rateUpload",
    "recheckProgress",
    "secondsDownloading",
    "secondsSeeding",
    "seedIdleLimit",
    "seedIdleMode",
    "seedRatioLimit",
    "seedRatioMode",
    "sequentialDownload",
    "sequentialDownloadFromPiece",
    "sizeWhenDone",
    "startDate",
    "status",
    "trackers",
    "trackerList",
    "trackerStats",
    "totalSize",
    "torrentFile",
    "uploadedEver",
    "uploadLimit",
    "uploadLimited",
    "uploadRatio",
    "wanted",
    "webseeds",
    "webseedsEx",
    "webseedsSendingToUs",
  ];

  private static readonly string[] LegacySessionFieldNames =
  [
    "alt-speed-down",
    "alt-speed-enabled",
    "alt-speed-time-begin",
    "alt-speed-time-enabled",
    "alt-speed-time-end",
    "alt-speed-time-day",
    "alt-speed-up",
    "anti-brute-force-enabled",
    "blocklist-url",
    "blocklist-enabled",
    "blocklist-size",
    "cache-size-mb",
    "config-dir",
    "default-trackers",
    "dht-enabled",
    "download-dir",
    "download-dir-free-space",
    "download-queue-size",
    "download-queue-enabled",
    "encryption",
    "idle-seeding-limit",
    "idle-seeding-limit-enabled",
    "incomplete-dir",
    "incomplete-dir-enabled",
    "lpd-enabled",
    "peer-limit-global",
    "peer-limit-per-torrent",
    "pex-enabled",
    "peer-port",
    "peer-port-random-on-start",
    "port-forwarding-enabled",
    "preferred-transports",
    "queue-stalled-enabled",
    "queue-stalled-minutes",
    "rename-partial-files",
    "reqq",
    "sequential-download",
    "tcp-enabled",
    "rpc-version",
    "rpc-version-minimum",
    "rpc-version-semver",
    "session-id",
    "script-torrent-added-filename",
    "script-torrent-added-enabled",
    "script-torrent-done-filename",
    "script-torrent-done-enabled",
    "script-torrent-done-seeding-filename",
    "script-torrent-done-seeding-enabled",
    "seedRatioLimit",
    "seedRatioLimited",
    "seed-queue-size",
    "seed-queue-enabled",
    "speed-limit-down",
    "speed-limit-down-enabled",
    "speed-limit-up",
    "speed-limit-up-enabled",
    "start-added-torrents",
    "trash-original-torrent-files",
    "units",
    "utp-enabled",
    "version",
  ];

  private static readonly FrozenDictionary<string, string> ModernToLegacyTorrent =
    BuildReverseMap(LegacyTorrentFieldNames);

  private static readonly FrozenDictionary<string, string> ModernToLegacySession =
    BuildReverseMap(LegacySessionFieldNames);

  /// <summary>
  /// Converts a member name to its snake_case (RPC semver 6.0.0) spelling.
  /// The conversion is idempotent, so a name that is already snake_case is
  /// returned unchanged — which is what lets callers pass either spelling.
  /// </summary>
  /// <param name="name">A legacy or already-modern member name.</param>
  /// <returns>The snake_case spelling.</returns>
  public static string ToModern(string name)
  {
    if (string.IsNullOrEmpty(name))
    {
      return name;
    }

    return ModernCache.GetOrAdd(name, static key =>
      LegacyOverrides.TryGetValue(key, out var mapped) ? mapped : Snakify(key));
  }

  /// <summary>
  /// Converts a member name to its legacy spelling within the given scope.
  /// Unknown names are returned unchanged so that custom or newer fields still
  /// reach the daemon verbatim.
  /// </summary>
  /// <param name="name">A modern or already-legacy member name.</param>
  /// <param name="scope">The table the reverse lookup belongs to.</param>
  /// <returns>The legacy spelling.</returns>
  public static string ToLegacy(string name, RpcNameScope scope)
  {
    if (string.IsNullOrEmpty(name))
    {
      return name;
    }

    var map = scope switch
    {
      RpcNameScope.Torrent => ModernToLegacyTorrent,
      RpcNameScope.Session => ModernToLegacySession,
      RpcNameScope.None => null,
      _ => null,
    };

    return map is not null && map.TryGetValue(ToModern(name), out var legacy)
      ? legacy
      : name;
  }

  /// <summary>
  /// Determines which reverse table the <c>fields</c> argument of a method draws from.
  /// </summary>
  /// <param name="method">The legacy or modern RPC method name.</param>
  /// <returns>The scope covering that method's field names.</returns>
  public static RpcNameScope ScopeForMethod(string method)
    => ToModern(method) switch
    {
      "torrent_get" => RpcNameScope.Torrent,
      "session_get" => RpcNameScope.Session,
      _ => RpcNameScope.None,
    };

  /// <summary>
  /// Rewrites an argument dictionary for the wire.
  /// <para>
  /// Argument keys are only ever translated legacy-to-modern: they are authored by
  /// this library in the legacy spelling, and the reverse direction would be
  /// ambiguous (<c>torrent-add</c> takes <c>download-dir</c> while a torrent field
  /// of the same method scope is <c>downloadDir</c>). Values of the <c>fields</c>
  /// argument come from caller-supplied constants and are translated in both
  /// directions using the method's scope.
  /// </para>
  /// </summary>
  /// <param name="method">The legacy RPC method name.</param>
  /// <param name="arguments">The arguments keyed by their legacy name.</param>
  /// <param name="protocol">The protocol the request is serialized for.</param>
  /// <returns>A new dictionary suitable for the requested protocol.</returns>
  public static Dictionary<string, object> TranslateArguments(
    string method,
    IReadOnlyDictionary<string, object> arguments,
    TransmissionProtocol protocol)
  {
    var modern = protocol == TransmissionProtocol.JsonRpc;
    var scope = ScopeForMethod(method);
    var result = new Dictionary<string, object>(arguments.Count, StringComparer.Ordinal);

    foreach (var pair in arguments)
    {
      var key = modern ? ToModern(pair.Key) : pair.Key;
      result[key] = TranslateValue(pair.Key, pair.Value, scope, modern);
    }

    return result;
  }

  /// <summary>
  /// <see cref="DefaultJsonTypeInfoResolver"/> modifier that rewrites every
  /// annotated legacy property name to its snake_case counterpart. Running as a
  /// modifier keeps the type context available, so nested DTOs and same-named
  /// members on different types are handled without a global reverse map.
  /// </summary>
  /// <param name="typeInfo">The contract being built.</param>
  public static void ApplyModernNames(JsonTypeInfo typeInfo)
  {
    foreach (var property in typeInfo.Properties)
    {
      property.Name = ToModern(property.Name);
    }
  }

  private static FrozenDictionary<string, string> BuildReverseMap(string[] legacyNames)
  {
    var map = new Dictionary<string, string>(legacyNames.Length, StringComparer.Ordinal);

    foreach (var legacy in legacyNames)
    {
      map[ToModern(legacy)] = legacy;
    }

    return map.ToFrozenDictionary(StringComparer.Ordinal);
  }

  private static string Snakify(string name)
  {
    var builder = new StringBuilder(name.Length + 8);

    foreach (var character in name)
    {
      if (character == '-')
      {
        builder.Append('_');
      }
      else if (char.IsUpper(character))
      {
        if (builder.Length > 0 && builder[^1] != '_')
        {
          builder.Append('_');
        }

        builder.Append(char.ToLowerInvariant(character));
      }
      else
      {
        builder.Append(character);
      }
    }

    return builder.ToString();
  }

  private static object TranslateValue(string legacyKey, object value, RpcNameScope scope, bool modern)
  {
    if (string.Equals(legacyKey, "fields", StringComparison.Ordinal) && value is string[] fields)
    {
      var translated = new string[fields.Length];
      for (var i = 0; i < fields.Length; i++)
      {
        translated[i] = modern ? ToModern(fields[i]) : ToLegacy(fields[i], scope);
      }

      return translated;
    }

    // 4.1.0 renamed the weakest encryption level; the rename is value-level, so
    // it cannot ride along on the key tables.
    if (string.Equals(legacyKey, "encryption", StringComparison.Ordinal) && value is string encryption)
    {
      return modern
        ? (string.Equals(encryption, "tolerated", StringComparison.Ordinal) ? "allowed" : encryption)
        : (string.Equals(encryption, "allowed", StringComparison.Ordinal) ? "tolerated" : encryption);
    }

    // Likewise the sentinel that selects recently-active torrents.
    if (string.Equals(legacyKey, "ids", StringComparison.Ordinal) && value is string ids)
    {
      return modern
        ? (string.Equals(ids, "recently-active", StringComparison.Ordinal) ? "recently_active" : ids)
        : (string.Equals(ids, "recently_active", StringComparison.Ordinal) ? "recently-active" : ids);
    }

    return value;
  }
}
