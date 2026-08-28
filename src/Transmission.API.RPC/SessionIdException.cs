namespace Kritikos.Transmission.API.RPC;

/// <summary>
/// Thrown when a valid session ID could not be obtained from Transmission.
/// </summary>
public class SessionIdException : Exception
{
  /// <summary>
  /// Initializes a new instance of the <see cref="SessionIdException"/> class.
  /// </summary>
  public SessionIdException()
    : base("Session ID Error")
  {
  }
}
