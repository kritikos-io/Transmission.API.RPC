namespace Kritikos.Transmission.API.RPC.Common;

using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Transmission request.
/// </summary>
public class TransmissionRequest : CommunicateBase
{
  private static readonly JsonSerializerOptions PayloadOptions = new()
  {
    WriteIndented = true,
  };

  /// <summary>
  /// Initializes a new instance of the <see cref="TransmissionRequest"/> class.
  /// Initialize request.
  /// </summary>
  /// <param name="method">Method name.</param>
  public TransmissionRequest(string method)
  {
    this.Method = method;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="TransmissionRequest"/> class.
  /// Initialize request.
  /// </summary>
  /// <param name="method">Method name.</param>
  /// <param name="arguments">Arguments.</param>
  public TransmissionRequest(string method, ArgumentsBase arguments)
  {
    this.Method = method;
    this.Arguments = arguments.Data;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="TransmissionRequest"/> class.
  /// Initialize request.
  /// </summary>
  /// <param name="method">Method name.</param>
  /// <param name="arguments">Arguments.</param>
  public TransmissionRequest(string method, Dictionary<string, object> arguments)
  {
    this.Method = method;
    this.Arguments = arguments;
  }

  /// <summary>
  /// Gets or sets name of the method to invoke.
  /// </summary>
  [JsonPropertyName("method")]
  public string Method { get; set; }

  /// <inheritdoc/>
  public override string ToJson() => ToJson(Protocol);

  /// <summary>
  /// Serializes the request into the envelope of the given protocol, translating
  /// method, argument keys and <c>fields</c> values to the matching spelling.
  /// </summary>
  /// <param name="protocol">The wire protocol to serialize for.</param>
  /// <returns>The JSON payload to POST.</returns>
  internal string ToJson(TransmissionProtocol protocol)
  {
    var arguments = Arguments is null
      ? null
      : RpcNames.TranslateArguments(Method, Arguments, protocol);

    var payload = new Dictionary<string, object?>(StringComparer.Ordinal);

    if (protocol == TransmissionProtocol.JsonRpc)
    {
      payload["jsonrpc"] = "2.0";
      payload["method"] = RpcNames.ToModern(Method);
      payload["id"] = Tag;

      if (arguments is not null)
      {
        payload["params"] = arguments;
      }
    }
    else
    {
      payload["method"] = Method;
      payload["tag"] = Tag;

      if (arguments is not null)
      {
        payload["arguments"] = arguments;
      }
    }

    return JsonSerializer.Serialize(payload, PayloadOptions);
  }
}
