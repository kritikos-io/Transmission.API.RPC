# Transmission.API.RPC.Tests

Test suite for `Transmission.API.RPC`. Most assertions run against a real Transmission daemon over RPC; the protocol name-translation layer is covered by fast in-process unit tests.

## Getting Started

```powershell
dotnet test                                                        # all tests
dotnet test --treenode-filter "/*/*/ClientTests/FreeSpaceAsync*"   # a subset
dotnet test --treenode-filter "/*/*/RpcNamesTests/*"               # no Docker needed
```

A running Docker engine is the only prerequisite for the integration tests. [Testcontainers][testcontainers] starts a `linuxserver/transmission` container, binds the RPC port to a random host port, and disposes it once the class finishes, so no local Transmission install is needed. The `Data/ubuntu-10.04.4-server-amd64.iso.torrent` fixture is copied to the output directory by the project file.

## Structure

The suite is [TUnit][tunit] on Microsoft.Testing.Platform, across five files:

| File | Daemon | Purpose |
| --- | --- | --- |
| `RpcNamesTests.cs` | none | Name translation, request envelopes, response parsing. |
| `ClientPortTestTests.cs` | none | The optional `ip_protocol` port-test argument, asserted on the outgoing body. |
| `LenientLongConverterTests.cs` | none | Tolerant decoding of the speed-limit fields. |
| `ClientTests.cs` | `4.1.3-r0-ls359` | The full API surface, over the negotiated JSON-RPC transport. |
| `ClientLegacyDaemonTests.cs` | `4.0.6-r6-ls326` | The bespoke transport, which is all a 4.0.x daemon speaks. |

The no-daemon classes drive `Client` through an injected `HttpClient` backed by `CapturingHttpMessageHandler`, a test double that records the request body and replies with a canned response.

Together the two integration classes cover the protocol matrix: 4.1.x with `Auto` (resolves to JSON-RPC), 4.1.x with `Bespoke` forced, and 4.0.x with `Auto` (must stay on `Bespoke`). The fourth cell, 4.0.x with JSON-RPC forced, does not exist — the daemon has no such endpoint.

Both integration classes are marked `[NotInParallel]`: their tests share one daemon and one torrent, so they must run serially. The images are **pinned**, because the assertions depend on which protocol the daemon advertises; `:latest` would silently flip that as upstream moves.

TUnit constructs a fresh instance of the test class for every test, so the shared daemon state lives in `static` fields owned by the `[Before(Class)]` / `[After(Class)]` hooks. `StartDaemonAsync` starts the container, builds the `Client`, and adds the Ubuntu torrent in `Paused` mode, exposing `torrentId` and `torrentHashString`; `StopDaemonAsync` disposes the container, which takes the daemon and all its state with it.

> [!IMPORTANT]
> Two details in the class hook are load-bearing. The client is built from `container.Hostname`, but `localhost` is rewritten to `127.0.0.1`: Docker publishes the mapped port on IPv4 only, so resolving `localhost` tries `::1` first and burns a ~21 s TCP SYN timeout on *every* request, turning a ten-second run into minutes. The client is also created as `new Client(url)` — **without** a custom `HttpClient` — because `Client.cs` builds its default one with `SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.Zero }`, disabling connection pooling. If you ever pass a custom `HttpClient` here, set `PooledConnectionLifetime = TimeSpan.Zero` explicitly or the `ResponseEnded` flakiness returns.

## Test Summary

Named `MethodUnderTest_Condition_ExpectedResult`.

### Protocol translation (`RpcNamesTests`, no daemon)

- **`ToLegacy_TorrentField_RoundTripsBackToSnakeCase`** / **`ToLegacy_SessionField_RoundTripsBackToSnakeCase`** — data-driven over *every* constant in `TorrentFields` and `SessionFields` via reflection. Each value must already be its own modern form, and must survive a modern → legacy → modern round trip.
- **`ToModern_LegacySpellings_ProduceSnakeCase`** — `downloadDir`, `download-dir`, `primary-mime-type`, `webseedsSendingToUs` and the method name `torrent-get`.
- **`ToModern_NonMechanicalNames_UseOverrideTable`** — the two names a mechanical split gets wrong: `isUTP` (→ `is_utp`, not `is_u_t_p`) and `cache-size-mb` (→ `cache_size_mib`, an upstream rename rather than a re-spelling).
- **`ToLegacy_AmbiguousName_ResolvesPerScope`** — `download_dir` maps back to `downloadDir` for torrents but `download-dir` for the session, which is why the reverse tables are scoped.
- **`ToLegacy_UnknownName_PassesThrough`** — unrecognised names are returned unchanged rather than mangled.
- **`ToJson_Bespoke_UsesLegacyEnvelopeAndNames`** / **`ToJson_JsonRpc_UsesModernEnvelopeAndNames`** — the same request serialises to `{method, tag, arguments}` with legacy names, or to `{jsonrpc, method, id, params}` with snake_case names and `recently_active`.
- **`ToJson_Encryption_TranslatesValuePerProtocol`** — the value-level `tolerated` ↔ `allowed` rename.
- **`Parse_JsonRpcSuccess_ExposesResultAsArguments`**, **`Parse_JsonRpcError_ExposesCodeAndErrorString`** and **`TryGetArgument_JsonRpc_TranslatesLegacyKey`** — the JSON-RPC response envelope, including `error.code` / `error.data.error_string`.

### Port test arguments (`ClientPortTestTests`, no daemon)

- **`PortTestAsync_NoProtocol_OmitsIpProtocolArgument`** / **`PortTestAsync_UnknownProtocol_OmitsIpProtocolArgument`** — omitting the argument preserves the pre-4.1.0 behaviour of letting the daemon choose.
- **`PortTestAsync_Bespoke_SendsLegacyIpProtocolName`** / **`PortTestAsync_JsonRpc_TranslatesToSnakeCaseIpProtocol`** — the argument goes out as `ipProtocol` on the bespoke transport and `ip_protocol` on JSON-RPC.
- **`PortTestAsync_JsonRpc_ReadsSnakeCaseResponse`** — `port_is_open` and `ip_protocol` are read back through the legacy names.

### Tolerant number decoding (`LenientLongConverterTests`, no daemon)

Transmission 4.1.0 returned the session and bandwidth-group speed limits as fractional numbers before 4.1.1 reverted them to integers, which System.Text.Json rejects for a `long` by default.

- **`Read_SessionSpeedLimitAsInteger_IsUnchanged`**, **`Read_SessionSpeedLimitAsFractionalNumber_TruncatesTowardsZero`**, **`Read_SessionSpeedLimitAsNull_StaysNull`** and **`Read_GroupSpeedLimitAsFractionalNumber_TruncatesTowardsZero`**.

### Protocol negotiation (`ClientTests`, 4.1.x daemon)

- **`Protocol_Auto_ResolvesToJsonRpcOnModernDaemons`** — a default client reports `Protocol == Auto` and `ActiveProtocol == JsonRpc`.
- **`Protocol_Bespoke_StillTalksToModernDaemons`** — forcing the legacy transport against a 4.1.x daemon still returns a fully populated torrent.
- **`Protocol_JsonRpc_TalksToDaemonsOnSemver6`** — the same, forcing JSON-RPC.

### Legacy daemon (`ClientLegacyDaemonTests`, 4.0.x daemon)

- **`Protocol_Auto_StaysOnBespokeForOlderDaemons`** — negotiation must *not* upgrade against a daemon reporting a 4.0.x version.
- **`TorrentGetAsync_SnakeCaseFields_AreTranslatedToLegacyNames`** — `ALL_FIELDS` now holds snake_case values, so this fails unless they are translated back; 4.0.x silently drops unknown field names, leaving the properties null.
- **`GetSessionInformationAsync_SnakeCaseSessionFields_RoundTrip`** — the same for `SessionFields`.
- **`SetSessionSettingsAsync_SpeedLimitUp_UpdatesSession`** and **`TorrentGetRecentlyActiveAsync_LegacySentinel_Succeeds`** — writes and the `recently-active` sentinel over the legacy transport.

### Torrent CRUD

- **`TorrentAddAsync_TorrentFile_ReturnsIdAndHash`** — asserts the class hook added the torrent (`torrentId != 0`, `torrentHashString != null`).
- **`TorrentAddAsync_MagnetLink_ReturnsTorrentWithId`** — adds a magnet link with a random SHA-1 hash, checks the returned id, then removes it.
- **`TorrentGetAsync_AllFields_ReturnsTorrents`** — `TorrentGetAsync(ALL_FIELDS)` returns a non-empty array.
- **`TorrentGetAsync_KnownId_ReturnsMatchingTorrent`** — filtering by `torrentId` returns exactly that torrent.
- **`TorrentGetRecentlyActiveAsync_AllFields_ReturnsResult`** — the `recently-active` overload returns a result.
- **`TorrentSetAsync_TrackerRemove_RemovesTracker`** — removing a tracker via `TorrentSetAsync` shrinks `Trackers.Length`. Uses the `[Obsolete]` `TrackerRemove` on purpose, so `CS0618` is suppressed locally.
- **`TorrentSetAsync_FilesUnwanted_MarksFileUnwanted`** — regression test for the file-index-as-string bug: `files-unwanted` and `priority-*` must be sent as numbers or the daemon silently ignores them. Asserts `FileStats[0].Wanted` becomes `false`.
- **`TorrentRenamePathAsync_ExistingFile_ReturnsRenamedTorrent`** — renames the first file, then restores the original name.
- **`TorrentRemoveAsync_AddedTorrent_RemovesFromList`** — adds a separate torrent via a magnet link with a **random SHA-1 hash**, so Transmission cannot answer `torrent-duplicate` with the shared torrent's id, then removes it and confirms it is gone.

### Session

- **`GetSessionInformationAsync_RunningDaemon_ReturnsVersion`** — returns a `SessionInfo` with a non-null `Version`.
- **`SetSessionSettingsAsync_SpeedLimitUp_UpdatesSession`** — saves `SpeedLimitUp`, sets it to 100, verifies, restores the original value.
- **`GetSessionStatisticAsync_RunningDaemon_ReturnsNonNegativeCounters`** — non-negative `ActiveTorrentCount`, `DownloadSpeed` and `UploadSpeed`.
- **`FreeSpaceAsync_RootPath_ReturnsNonNegativeSize`** — `FreeSpaceAsync("/")` returns `>= 0`.
- **`PortTestAsync_RunningDaemon_ReturnsDefinedProtocol`** — the returned protocol is a defined enum value; openness itself depends on the network, so it is not asserted.
- **`BandwidthGroupGetAsync_AfterSet_ReturnsGroup`** — creates a uniquely named group via `BandwidthGroupSetAsync` and reads it back.

### Queue

- **`TorrentQueueMoveTopAsync_KnownTorrent_Succeeds`**, **`…MoveUpAsync_…`**, **`…MoveDownAsync_…`** and **`…MoveBottomAsync_…`** — smoke tests for the `queue-move-*` RPCs; they pass if the call does not throw.

### Torrent Control

- **`TorrentSetLocationAsync_SameDirectory_Succeeds`** — Transmission requires an absolute path, so the test reads the current `downloadDir` from `session-get` and calls `TorrentSetLocationAsync` with `move: false`, making it a side-effect-free no-op.
- **`TorrentStartAsync_KnownTorrent_Succeeds`**, **`…StartNowAsync_…`**, **`…StopAsync_…`**, **`…VerifyAsync_…`** and **`…ReannounceAsync_…`** — smoke tests of the matching RPCs against the shared torrent.
- **`TorrentStartRecentlyActiveAsync_NoArguments_Succeeds`** and its `StartNow`, `Stop`, `Verify` and `Reannounce` siblings — the argument-less overloads, which send `ids: "recently-active"`.

## Caveats

### `session-close` is deliberately uncovered

The suite used to contain a `CloseSession_Test`. It was removed — not because `session-close` stops the daemon (empirically, on Transmission 4.1.x it keeps running) but because it invalidates server-side session state such that subsequent `torrent-get` by id calls against the shared daemon start returning empty results. Three runs in five failed afterwards on the tests that look the shared torrent up by id.

`CloseSessionAsync` therefore calls `ResetSessionId()` after the RPC so the next request performs a fresh handshake, and the integration smoke test is gone. Verifying that the method really sends a `session-close` RPC belongs in a unit test over a mocked `HttpMessageHandler`.

The library exposes two independent members here. `Client.ResetSessionId()` is purely client-side: it drops the cached CSRF token, sends no RPC and does not touch the daemon, which is useful to force a new handshake after a credential change. `Client.CloseSessionAsync()` sends the `session-close` RPC and then calls `ResetSessionId()` internally so the client never reuses an invalidated token.

### HTTP resilience lives in the library

These tests used to flake with `HttpIOException: The response ended prematurely. (ResponseEnded)` — each one passed alone but the batch failed, because `HttpClient` reused keep-alive connections Transmission had already closed. The current defences are all in the library rather than the tests:

1. `Client.cs` builds the default `HttpClient` with `SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.Zero }`, so every request opens a fresh TCP connection.
1. `Client.Async.cs` sets `Headers.ConnectionClose = true` on every `HttpRequestMessage`.
1. `Client.Async.cs` retries in `SendRequestAsync` on both `HttpRequestException` and `IOException` — `HttpIOException` derives from `IOException` and can escape straight out of `ReadAsStringAsync`. `maxRetries = 5` with `250 * 2^retry` ms backoff is roughly 7.5 s in total, enough to ride out a briefly unresponsive daemon.

> [!WARNING]
> If you add integration tests that trigger heavy daemon operations, leave these settings alone — the retries already cover it, and reintroducing connection pooling brings the flakiness straight back.

[testcontainers]: https://dotnet.testcontainers.org/
[tunit]: https://tunit.dev/
