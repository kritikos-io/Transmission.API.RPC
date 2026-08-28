namespace Kritikos.Transmission.API.RPC;

/// <summary>
/// Thrown when a Transmission RPC request completes but reports a non-success result.
/// </summary>
public class RequestFailedException : Exception
{
  /// <summary>
  /// Initializes a new instance of the <see cref="RequestFailedException"/> class.
  /// Initialize the exception with the RPC's reported result string.
  /// </summary>
  /// <param name="description">The non-"success" result string returned by Transmission.</param>
  public RequestFailedException(string description)
    : base(description)
  {
  }
}

/// <summary>
/// Thrown when a valid session ID could not be obtained from Transmission.
/// </summary>
public class SessionIdException : Exception
{
  /// <summary>
  /// Initializes a new instance of the <see cref="SessionIdException"/> class.
  /// Initialize the exception.
  /// </summary>
  public SessionIdException()
    : base("Session ID Error")
  {
  }
}
