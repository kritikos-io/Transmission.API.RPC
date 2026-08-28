Transmission-RPC-API
===========================

![Nuget](https://img.shields.io/nuget/v/Kritikos.Transmission.API.RPC)

[Official Transmission RPC specs](https://github.com/transmission/transmission/blob/main/docs/rpc-spec.md)

C# async client library for the Transmission BitTorrent RPC API. Targets .NET 10.0.
Up to date with Transmission RPC specification as of Transmission 4.2.0 (rpc-version-semver 6.1.0)

| Command              | Not Implemented | Implemented|
| -------------------- |:-:|:-:|
| torrent-start        |   | x |
| torrent-start-now    |   | x |
| torrent-stop         |   | x |
| torrent-verify       |   | x |
| torrent-reannounce   |   | x |
| torrent-set          |   | x |
| torrent-get          |   | x |
| torrent-add          |   | x |
| torrent-remove       |   | x |
| torrent-set-location |   | x |
| torrent-rename-path  |   | x |
| session-set          |   | x |
| session-get          |   | x |
| session-stats        |   | x |
| blocklist-update     |   | x |
| port-test            |   | x |
| session-close        |   | x |
| queue-move-top       |   | x |
| queue-move-up        |   | x |
| queue-move-down      |   | x |
| queue-move-bottom    |   | x |
| free-space           |   | x |
| group-set            |   | x |
| group-get            |   | x |


Requirements
-------------

- .NET 10 or later.

How to use
-------------

Install Nuget Package: `PM> Install-Package Kritikos.Transmission.API.RPC`

```C#
using Kritikos.Transmission.API.RPC;
using Kritikos.Transmission.API.RPC.Entity;
using Kritikos.Transmission.API.RPC.Arguments;

// URL might look like "schema://host:port/transmission/rpc"
// for example "https://website.com:9091/transmission/rpc"
var client = new Client("URL", sessionID: "PARAM_SESSION_ID", login: "PARAM_LOGIN", password: "PARAM_PASS");

// All methods are async
var sessionInfo = await client.GetSessionInformationAsync();
var allTorrents = await client.TorrentGetAsync(TorrentFields.ALL_FIELDS);

// Add torrent from file
var fileBytes = File.ReadAllBytes("path/to/file.torrent");
var torrent = new NewTorrent
{
    Metainfo = Convert.ToBase64String(fileBytes),
    Paused = true
};
var added = await client.TorrentAddAsync(torrent);

// Add torrent from magnet link
var magnetTorrent = new NewTorrent
{
    Filename = "magnet:?xt=urn:btih:..."
};
var magnetAdded = await client.TorrentAddAsync(magnetTorrent);

// Manage torrents
await client.TorrentStartAsync(new object[] { added.Id });
await client.TorrentStopAsync(new object[] { added.Id });
await client.TorrentRemoveAsync(new long[] { added.Id }, deleteData: false);
```

To reuse a pooled/configured `HttpClient` (recommended when the client is registered in DI),
use the overload that accepts one:

```C#
var client = new Client("URL", httpClient, "PARAM_SESSION_ID", "PARAM_LOGIN", "PARAM_PASS");
```

> [!IMPORTANT]
> A supplied `HttpClient` keeps its own connection pooling and does **not** inherit the `PooledConnectionLifetime = TimeSpan.Zero` the client applies to the one it builds itself. Transmission aggressively closes keep-alive connections, so without that setting rapid back-to-back requests fail intermittently with `HttpIOException: The response ended prematurely (ResponseEnded)`. This applies to `AddHttpClient` registrations too, where the default lifetime is two minutes.

```C#
var httpClient = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.Zero });
```

Protocol support
-------------

Transmission 4.1.0 (RPC semver `6.0.0`) introduced a JSON-RPC 2.0 transport alongside the
historical bespoke protocol, and renamed every field to `snake_case`. This client speaks
both and picks one for you:

```C#
// Default: negotiate. Falls back to the bespoke protocol on older daemons.
var client = new Client("URL");

// Or pin it.
var legacy = new Client("URL", protocol: TransmissionProtocol.Bespoke);
var modern = new Client("URL", protocol: TransmissionProtocol.JsonRpc);

client.Protocol;       // what you asked for (Auto)
client.ActiveProtocol; // what was negotiated (Bespoke or JsonRpc)
```

With `TransmissionProtocol.Auto` the daemon's `X-Transmission-Rpc-Version` header — returned
with the CSRF `409` that every session already pays for — decides the transport, so
negotiation normally costs no extra round trip. If the header is absent the client probes
`session-get` once and caches the result for the lifetime of the instance.

The protocol choice does not leak into your code. Field constants, argument keys, response
properties and sentinel values (`recently-active`, `encryption`) are translated in both
directions, so the same call works unchanged against a 4.0.x and a 4.1.x daemon.

Breaking changes in 5.0.0
-------------

- **`TorrentFields` and `SessionFields` constants now hold `snake_case` values** — the
  Transmission 4.1.0 spelling (`TorrentFields.DOWNLOADDIR` is `"download_dir"`, not
  `"downloadDir"`). The constant *names* are unchanged, so code that uses them keeps
  working on every daemon version; only code that hard-codes the raw strings is affected.
  `SessionFields.CACHESIZEMB` is now `"cache_size_mib"`, following the upstream rename.
- **`SessionSettings.AlternativeSpeedTimeEnabled` now writes `alt-speed-time-enabled`.**
  Its setter previously wrote to `bandwidthPriority`, so the property silently did nothing
  and corrupted an unrelated argument.
- `TorrentInfo.Webseeds` and the `utp-enabled` session settings are `[Obsolete]`, superseded
  by `TorrentInfo.WebseedsEx` (Transmission 4.2.0) and `PreferredTransports` (4.1.0).
  `SessionInfo.TcpEnabled` is `[Obsolete]` for the same reason, and exists on `SessionInfo`
  only — `session-set` rejects it.
- **Further members are now `[Obsolete]`,** tracking upstream deprecations: `CacheSizeMb`
  (the memory cache is being removed in Transmission 5.0.0), `SessionInfo.RpcVersion` and
  `RpcVersionMinimum` (use `RpcVersionSemver`), and `TorrentInfo.ManualAnnounceTime` (which
  the spec notes never worked). All still deserialise, so they remain readable for
  diagnostics.
- **The synchronous API is gone.** Every RPC call is now asynchronous and suffixed with
  `Async` (`client.TorrentGet(...)` → `await client.TorrentGetAsync(...)`), and
  `ITransmissionClientAsync` has been merged into `ITransmissionClient`.
- **Target framework moved from `net8.0` to `net10.0`.**
- **`Newtonsoft.Json` has been replaced by `System.Text.Json`;** the package no longer has
  any dependencies. Custom `JsonConverter`s written against the old serializer must be ported.
- `TorrentSettings.FilesWanted`, `FilesUnwanted`, `PriorityHigh`, `PriorityLow` and
  `PriorityNormal` are now `int[]` instead of `string[]`, matching the RPC spec — file
  selection and per-file priorities were silently ignored by the daemon before.

Running the tests
-------------

The suite mixes fast unit tests for the name/envelope translation with integration tests
that exercise real Transmission daemons. [Testcontainers](https://dotnet.testcontainers.org/)
starts and disposes pinned `linuxserver/transmission` containers automatically, so the only
prerequisite is a running Docker engine:

```powershell
dotnet test
```

The integration tests cover both halves of the protocol matrix: a 4.1.x daemon (where
`Auto` negotiates JSON-RPC, and the bespoke transport is additionally forced for one test)
and a 4.0.x daemon (where `Auto` must stay on the bespoke transport).

