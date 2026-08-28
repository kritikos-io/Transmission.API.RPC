Transmission-RPC-API
===========================

![Publish NuGet](https://github.com/kritikos-io/Transmission.API.RPC/actions/workflows/dotnetcore.yml/badge.svg)
![Nuget](https://img.shields.io/nuget/v/Kritikos.Transmission.API.RPC)

[Official Transmission RPC specs](https://github.com/transmission/transmission/blob/main/docs/rpc-spec.md)

C# async client library for the Transmission BitTorrent RPC API. Targets .NET 10.0.
Up to date with Transmission RPC specification as of Transmission 4.1.0 (rpc-version-semver 5.4.0, rpc-version: 18)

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

Breaking changes in 5.0.0
-------------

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

The test suite consists of integration tests that exercise a real Transmission daemon.
[Testcontainers](https://dotnet.testcontainers.org/) starts and disposes a
`linuxserver/transmission` container automatically, so the only prerequisite is a
running Docker engine:

```powershell
dotnet test
```

