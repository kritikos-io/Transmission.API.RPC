namespace Kritikos.Transmission.API.RPC;

/// <summary>
/// Thrown when a Transmission RPC request completes but reports a non-success result.
/// </summary>
public class RequestFailedException : Exception
{
  /// <summary>
  /// Initializes a new instance of the <see cref="RequestFailedException"/> class.
  /// </summary>
  public RequestFailedException()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="RequestFailedException"/> class.
  /// </summary>
  /// <param name="description">The non-"success" result string returned by Transmission.</param>
  public RequestFailedException(string description)
    : base(description)
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="RequestFailedException"/> class.
  /// </summary>
  /// <param name="description">The non-"success" result string returned by Transmission.</param>
  /// <param name="innerException">The underlying cause.</param>
  public RequestFailedException(string description, Exception innerException)
    : base(description, innerException)
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="RequestFailedException"/> class.
  /// </summary>
  /// <param name="description">The non-"success" result string returned by Transmission.</param>
  /// <param name="code">The JSON-RPC 2.0 error code, when the daemon spoke JSON-RPC 2.0.</param>
  /// <param name="errorString">The JSON-RPC 2.0 <c>error.data.error_string</c>, when present.</param>
  public RequestFailedException(string description, int? code, string? errorString)
    : base(description)
  {
    this.Code = code;
    this.ErrorString = errorString;
  }

  /// <summary>
  /// Gets the JSON-RPC 2.0 error code, or <see langword="null"/> when the bespoke
  /// protocol was used (which carries no numeric code).
  /// </summary>
  public int? Code { get; }

  /// <summary>
  /// Gets the JSON-RPC 2.0 <c>error.data.error_string</c>, or <see langword="null"/>
  /// when the bespoke protocol was used.
  /// </summary>
  public string? ErrorString { get; }
}
