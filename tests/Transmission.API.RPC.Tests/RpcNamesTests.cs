namespace Kritikos.Transmission.API.RPC.Tests;

using System.Reflection;
using System.Text.Json;

using Kritikos.Transmission.API.RPC.Arguments;
using Kritikos.Transmission.API.RPC.Common;
using Kritikos.Transmission.API.RPC.Entity;

/// <summary>
/// Unit tests for the legacy/snake_case name translation and the two request envelopes.
/// These need no daemon.
/// </summary>
public class RpcNamesTests
{
  public static IEnumerable<string> TorrentFieldValues => ConstantsOf(typeof(TorrentFields));

  public static IEnumerable<string> SessionFieldValues => ConstantsOf(typeof(SessionFields));

  [Test]
  [MethodDataSource(nameof(TorrentFieldValues))]
  public async Task ToLegacy_TorrentField_RoundTripsBackToSnakeCase(string field)
  {
    await Assert.That(field).IsEqualTo(RpcNames.ToModern(field));

    var legacy = RpcNames.ToLegacy(field, RpcNameScope.Torrent);
    await Assert.That(RpcNames.ToModern(legacy)).IsEqualTo(field);
  }

  [Test]
  [MethodDataSource(nameof(SessionFieldValues))]
  public async Task ToLegacy_SessionField_RoundTripsBackToSnakeCase(string field)
  {
    await Assert.That(field).IsEqualTo(RpcNames.ToModern(field));

    var legacy = RpcNames.ToLegacy(field, RpcNameScope.Session);
    await Assert.That(RpcNames.ToModern(legacy)).IsEqualTo(field);
  }

  [Test]
  public async Task ToModern_LegacySpellings_ProduceSnakeCase()
  {
    await Assert.That(RpcNames.ToModern("downloadDir")).IsEqualTo("download_dir");
    await Assert.That(RpcNames.ToModern("download-dir")).IsEqualTo("download_dir");
    await Assert.That(RpcNames.ToModern("primary-mime-type")).IsEqualTo("primary_mime_type");
    await Assert.That(RpcNames.ToModern("webseedsSendingToUs")).IsEqualTo("webseeds_sending_to_us");
    await Assert.That(RpcNames.ToModern("torrent-get")).IsEqualTo("torrent_get");
  }

  [Test]
  public async Task ToModern_NonMechanicalNames_UseOverrideTable()
  {
    // A naive split would yield is_u_t_p.
    await Assert.That(RpcNames.ToModern("isUTP")).IsEqualTo("is_utp");

    // 4.1.0 renamed rather than re-spelled this one.
    await Assert.That(RpcNames.ToModern("cache-size-mb")).IsEqualTo("cache_size_mib");
  }

  [Test]
  public async Task ToLegacy_AmbiguousName_ResolvesPerScope()
  {
    await Assert.That(RpcNames.ToLegacy("download_dir", RpcNameScope.Torrent)).IsEqualTo("downloadDir");
    await Assert.That(RpcNames.ToLegacy("download_dir", RpcNameScope.Session)).IsEqualTo("download-dir");
  }

  [Test]
  public async Task ToLegacy_UnknownName_PassesThrough()
    => await Assert.That(RpcNames.ToLegacy("some_custom_field", RpcNameScope.Torrent))
      .IsEqualTo("some_custom_field");

  [Test]
  public async Task ToJson_Bespoke_UsesLegacyEnvelopeAndNames()
  {
    var request = new TransmissionRequest(
      "torrent-get",
      new Dictionary<string, object>
      {
        { "fields", new[] { TorrentFields.DOWNLOADDIR, TorrentFields.FILECOUNT } },
        { "ids", "recently-active" },
      })
    {
      Tag = 42,
    };

    using var document = JsonDocument.Parse(request.ToJson(TransmissionProtocol.Bespoke));
    var root = document.RootElement;

    await Assert.That(root.GetProperty("method").GetString()).IsEqualTo("torrent-get");
    await Assert.That(root.GetProperty("tag").GetInt64()).IsEqualTo(42L);

    var arguments = root.GetProperty("arguments");
    var fields = arguments.GetProperty("fields");

    await Assert.That(fields[0].GetString()).IsEqualTo("downloadDir");
    await Assert.That(fields[1].GetString()).IsEqualTo("file-count");
    await Assert.That(arguments.GetProperty("ids").GetString()).IsEqualTo("recently-active");
  }

  [Test]
  public async Task ToJson_JsonRpc_UsesModernEnvelopeAndNames()
  {
    var request = new TransmissionRequest(
      "torrent-get",
      new Dictionary<string, object>
      {
        { "fields", new[] { TorrentFields.DOWNLOADDIR, TorrentFields.FILECOUNT } },
        { "ids", "recently-active" },
      })
    {
      Tag = 42,
    };

    using var document = JsonDocument.Parse(request.ToJson(TransmissionProtocol.JsonRpc));
    var root = document.RootElement;

    await Assert.That(root.GetProperty("jsonrpc").GetString()).IsEqualTo("2.0");
    await Assert.That(root.GetProperty("method").GetString()).IsEqualTo("torrent_get");
    await Assert.That(root.GetProperty("id").GetInt64()).IsEqualTo(42L);

    var parameters = root.GetProperty("params");
    var fields = parameters.GetProperty("fields");

    await Assert.That(fields[0].GetString()).IsEqualTo("download_dir");
    await Assert.That(fields[1].GetString()).IsEqualTo("file_count");
    await Assert.That(parameters.GetProperty("ids").GetString()).IsEqualTo("recently_active");
  }

  [Test]
  public async Task ToJson_Encryption_TranslatesValuePerProtocol()
  {
    var settings = new SessionSettings { Encryption = "tolerated" };
    var request = new TransmissionRequest("session-set", settings);

    using var legacy = JsonDocument.Parse(request.ToJson(TransmissionProtocol.Bespoke));
    await Assert.That(legacy.RootElement.GetProperty("arguments").GetProperty("encryption").GetString())
      .IsEqualTo("tolerated");

    using var modern = JsonDocument.Parse(request.ToJson(TransmissionProtocol.JsonRpc));
    await Assert.That(modern.RootElement.GetProperty("params").GetProperty("encryption").GetString())
      .IsEqualTo("allowed");
  }

  [Test]
  public async Task Parse_JsonRpcSuccess_ExposesResultAsArguments()
  {
    const string json = """
      { "jsonrpc": "2.0", "id": 7, "result": { "download_dir": "/downloads", "rpc_version_semver": "6.0.0" } }
      """;

    var response = TransmissionResponse.Parse(json, TransmissionProtocol.JsonRpc);

    await Assert.That(response.Result).IsEqualTo("success");
    await Assert.That(response.Tag).IsEqualTo(7L);

    var info = response.Deserialize<SessionInfo>();
    await Assert.That(info!.DownloadDirectory).IsEqualTo("/downloads");
    await Assert.That(info.RpcVersionSemver).IsEqualTo("6.0.0");
  }

  [Test]
  public async Task Parse_JsonRpcError_ExposesCodeAndErrorString()
  {
    const string json = """
      {
        "jsonrpc": "2.0",
        "id": 9,
        "error": {
          "code": 7,
          "message": "HTTP error from backend service",
          "data": { "error_string": "Couldn't test port: No Response (0)" }
        }
      }
      """;

    var response = TransmissionResponse.Parse(json, TransmissionProtocol.JsonRpc);

    await Assert.That(response.ErrorCode).IsEqualTo(7);
    await Assert.That(response.ErrorString).IsEqualTo("Couldn't test port: No Response (0)");
    await Assert.That(response.Result).IsNotEqualTo("success");
  }

  [Test]
  public async Task TryGetArgument_JsonRpc_TranslatesLegacyKey()
  {
    const string json = """
      { "jsonrpc": "2.0", "id": 1, "result": { "blocklist_size": 1234 } }
      """;

    var response = TransmissionResponse.Parse(json, TransmissionProtocol.JsonRpc);

    await Assert.That(response.TryGetArgument("blocklist-size", out var element)).IsTrue();
    await Assert.That(element.GetInt64()).IsEqualTo(1234L);
  }

  private static IEnumerable<string> ConstantsOf(Type type)
    => type
      .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
      .Where(f => f is { IsLiteral: true, IsInitOnly: false } && f.FieldType == typeof(string))
      .Select(f => (string)f.GetRawConstantValue()!);
}
