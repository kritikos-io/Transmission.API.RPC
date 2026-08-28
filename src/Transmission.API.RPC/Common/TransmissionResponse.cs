namespace Kritikos.Transmission.API.RPC.Common;

using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Transmission response.
/// </summary>
public class TransmissionResponse : CommunicateBase
{
  private static readonly JsonSerializerOptions ParseOptions = new()
  {
    PropertyNameCaseInsensitive = true,
  };

  /// <summary>
  /// Gets or sets contains "success" on success, or an error string on failure.
  /// </summary>
  [JsonPropertyName("result")]
  public string? Result { get; set; }

  /// <summary>
  /// Gets the JSON-RPC 2.0 <c>error.code</c>, or <see langword="null"/> when the
  /// call succeeded or the bespoke protocol was used.
  /// </summary>
  [JsonIgnore]
  public int? ErrorCode { get; internal set; }

  /// <summary>
  /// Gets the JSON-RPC 2.0 <c>error.data.error_string</c>, falling back to
  /// <c>error.message</c>.
  /// </summary>
  [JsonIgnore]
  public string? ErrorString { get; internal set; }

  /// <summary>
  /// Parses a raw response body according to the protocol it was produced by.
  /// </summary>
  /// <param name="json">The response body.</param>
  /// <param name="protocol">The protocol the request was sent with.</param>
  /// <returns>The parsed response.</returns>
  internal static TransmissionResponse Parse(string json, TransmissionProtocol protocol)
  {
    if (protocol != TransmissionProtocol.JsonRpc)
    {
      var bespoke = JsonSerializer.Deserialize<TransmissionResponse>(json, ParseOptions)
        ?? new TransmissionResponse();
      bespoke.Protocol = protocol;
      return bespoke;
    }

    using var document = JsonDocument.Parse(json);
    var root = document.RootElement;
    var response = new TransmissionResponse { Protocol = protocol };

    if (root.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.Number)
    {
      response.Tag = id.GetInt64();
    }

    if (root.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
    {
      ReadError(error, response);
      return response;
    }

    response.Result = "success";

    if (root.TryGetProperty("result", out var result) && result.ValueKind == JsonValueKind.Object)
    {
      response.Arguments = JsonSerializer.Deserialize<Dictionary<string, object>>(result.GetRawText(), ParseOptions);
    }

    return response;
  }

  /// <summary>
  /// Looks an argument up by its legacy name, translating the key when the
  /// response came back over JSON-RPC 2.0.
  /// </summary>
  /// <param name="legacyName">The legacy spelling of the argument.</param>
  /// <param name="element">The matching element, when present.</param>
  /// <returns><see langword="true"/> when the argument was found.</returns>
  internal bool TryGetArgument(string legacyName, out JsonElement element)
  {
    element = default;

    if (Arguments is null)
    {
      return false;
    }

    var key = Protocol == TransmissionProtocol.JsonRpc
      ? RpcNames.ToModern(legacyName)
      : legacyName;

    if (Arguments.TryGetValue(key, out var value) && value is JsonElement found)
    {
      element = found;
      return true;
    }

    return false;
  }

  private static void ReadError(JsonElement error, TransmissionResponse response)
  {
    string? message = null;
    string? errorString = null;
    string? resultString = null;

    if (error.TryGetProperty("message", out var messageElement) && messageElement.ValueKind == JsonValueKind.String)
    {
      message = messageElement.GetString();
    }

    if (error.TryGetProperty("code", out var code) && code.ValueKind == JsonValueKind.Number)
    {
      response.ErrorCode = code.GetInt32();
    }

    if (error.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object)
    {
      if (data.TryGetProperty("error_string", out var errorStringElement) &&
          errorStringElement.ValueKind == JsonValueKind.String)
      {
        errorString = errorStringElement.GetString();
      }

      if (data.TryGetProperty("result", out var resultElement) &&
          resultElement.ValueKind == JsonValueKind.String)
      {
        resultString = resultElement.GetString();
      }
    }

    response.ErrorString = errorString ?? message;
    response.Result = resultString ?? errorString ?? message ?? "unknown error";
  }
}
