# Transmission.API.RPC

C# async client library for the [Transmission RPC API](https://github.com/transmission/transmission/blob/main/docs/rpc-spec.md). Targets **.NET 10.0**.

Full documentation and source code: https://github.com/kritikos-io/Transmission.API.RPC

## Supported RPC methods

All methods are implemented. See the GitHub README for the full feature matrix.

## Quick start

```csharp
using Kritikos.Transmission.API.RPC;
using Kritikos.Transmission.API.RPC.Entity;
using Kritikos.Transmission.API.RPC.Arguments;

// URL format: "schema://host:port/transmission/rpc"
// e.g. "https://example.com:9091/transmission/rpc"
var client = new Client(
    "URL",
    sessionID: "PARAM_SESSION_ID",
    login: "PARAM_LOGIN",
    password: "PARAM_PASS");

// All methods are async
var sessionInfo = await client.GetSessionInformationAsync();
var allTorrents = await client.TorrentGetAsync(TorrentFields.ALL_FIELDS);
```

## Adding torrents

```csharp
// From a .torrent file
var fileBytes = File.ReadAllBytes("path/to/file.torrent");
var torrent = new NewTorrent
{
    Metainfo = Convert.ToBase64String(fileBytes),
    Paused = true
};
var added = await client.TorrentAddAsync(torrent);

// From a magnet link
var magnetTorrent = new NewTorrent
{
    Filename = "magnet:?xt=urn:btih:..."
};
var magnetAdded = await client.TorrentAddAsync(magnetTorrent);
```

## Managing torrents

```csharp
await client.TorrentStartAsync(new object[] { added.ID });
await client.TorrentStopAsync(new object[] { added.ID });
await client.TorrentRemoveAsync(new int[] { added.ID }, deleteData: false);
```

## Custom HttpClient

```csharp
var httpClient = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.Zero });
var client = new Client("URL", httpClient, login: "PARAM_LOGIN", password: "PARAM_PASS");
```

> [!IMPORTANT]
> A supplied `HttpClient` keeps its own connection pooling and does **not** inherit the `PooledConnectionLifetime = TimeSpan.Zero` the client applies to the one it builds itself. Transmission aggressively closes keep-alive connections, so without that setting rapid back-to-back requests fail intermittently with `HttpIOException: The response ended prematurely (ResponseEnded)`. This applies to `AddHttpClient` registrations too, where the default lifetime is two minutes.

## Protocol support

Transmission 4.1.0 added a JSON-RPC 2.0 transport with `snake_case` field names alongside
the historical bespoke protocol. The client speaks both and negotiates by default:

```csharp
var client = new Client("URL");                                          // Auto (default)
var legacy = new Client("URL", protocol: TransmissionProtocol.Bespoke);
var modern = new Client("URL", protocol: TransmissionProtocol.JsonRpc);

client.ActiveProtocol; // Bespoke or JsonRpc, resolved on first use
```

Negotiation reads the `X-Transmission-Rpc-Version` header from the CSRF `409` handshake, so
it usually costs no extra round trip. Field names, argument keys and sentinel values are
translated in both directions, so the same code works against 4.0.x and 4.1.x daemons.

Note that `TorrentFields`/`SessionFields` constants now hold the 4.1.0 `snake_case`
spellings; the constant names are unchanged.

## License

MIT
