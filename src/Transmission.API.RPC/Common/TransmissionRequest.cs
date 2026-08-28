namespace Kritikos.Transmission.API.RPC.Common;

using System.Text.Json.Serialization;

/// <summary>
/// Transmission request.
/// </summary>
public class TransmissionRequest : CommunicateBase
{
  /// <summary>
  /// Gets or sets name of the method to invoke.
  /// </summary>
  [JsonPropertyName("method")]
  public string Method { get; set; }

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
}
