namespace Kritikos.Transmission.API.RPC;

/// <summary>
/// Thrown when a Transmission RPC request completes but reports a non-success result.
/// </summary>
/// <param name="description">The non-"success" result string returned by Transmission.</param>
public class RequestFailedException(string description) : Exception(description)
{
}
