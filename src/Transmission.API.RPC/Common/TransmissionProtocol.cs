namespace Kritikos.Transmission.API.RPC.Common;

/// <summary>
/// Wire protocol spoken against the Transmission RPC endpoint.
/// </summary>
public enum TransmissionProtocol
{
  /// <summary>
  /// Detect the daemon's capabilities and use <see cref="JsonRpc"/> when the
  /// reported RPC semver is 6.0.0 or newer, otherwise <see cref="Bespoke"/>.
  /// </summary>
  Auto = 0,

  /// <summary>
  /// The historical Transmission envelope: <c>{ method, arguments, tag }</c> in,
  /// <c>{ result, arguments, tag }</c> out, with mixed kebab-case/camelCase member names.
  /// </summary>
  Bespoke = 1,

  /// <summary>
  /// The JSON-RPC 2.0 envelope introduced with RPC semver 6.0.0 in Transmission 4.1.0:
  /// <c>{ jsonrpc, method, params, id }</c> in, <c>{ result }</c> or <c>{ error }</c> out,
  /// with all member names in snake_case.
  /// </summary>
  JsonRpc = 2,
}
