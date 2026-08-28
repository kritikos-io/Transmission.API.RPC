namespace Kritikos.Transmission.API.RPC.Tests;

using System.Net.Http;
using System.Text.Json;

using Kritikos.Transmission.API.RPC;
using Kritikos.Transmission.API.RPC.Arguments;
using Kritikos.Transmission.API.RPC.Common;

/// <summary>
/// Unit tests for the optional <c>ip_protocol</c> argument added to port-test in
/// Transmission 4.1.0, asserted against the outgoing request body. These need no daemon.
/// </summary>
public class ClientPortTestTests
{
  private const string BespokeResponse = """{"result":"success","arguments":{"port-is-open":true,"ipProtocol":"ipv4"},"tag":1}""";

  private const string JsonRpcResponse = """{"jsonrpc":"2.0","result":{"port_is_open":true,"ip_protocol":"ipv6"},"id":1}""";

  [Test]
  public async Task PortTestAsync_NoProtocol_OmitsIpProtocolArgument()
  {
    var (client, handler) = CreateClient(TransmissionProtocol.Bespoke, BespokeResponse);

    await client.PortTestAsync();

    await Assert.That(handler.LastRequestBody).DoesNotContain("ipProtocol");
    await Assert.That(handler.LastRequestBody).DoesNotContain("ip_protocol");
  }

  [Test]
  public async Task PortTestAsync_UnknownProtocol_OmitsIpProtocolArgument()
  {
    var (client, handler) = CreateClient(TransmissionProtocol.Bespoke, BespokeResponse);

    await client.PortTestAsync(PortTestProtocol.Unknown);

    await Assert.That(handler.LastRequestBody).DoesNotContain("ipProtocol");
  }

  [Test]
  public async Task PortTestAsync_Bespoke_SendsLegacyIpProtocolName()
  {
    var (client, handler) = CreateClient(TransmissionProtocol.Bespoke, BespokeResponse);

    await client.PortTestAsync(PortTestProtocol.IPv4);

    using var document = JsonDocument.Parse(handler.LastRequestBody!);
    var arguments = document.RootElement.GetProperty("arguments");

    await Assert.That(document.RootElement.GetProperty("method").GetString()).IsEqualTo("port-test");
    await Assert.That(arguments.GetProperty("ipProtocol").GetString()).IsEqualTo("ipv4");
  }

  [Test]
  public async Task PortTestAsync_JsonRpc_TranslatesToSnakeCaseIpProtocol()
  {
    var (client, handler) = CreateClient(TransmissionProtocol.JsonRpc, JsonRpcResponse);

    await client.PortTestAsync(PortTestProtocol.IPV6);

    using var document = JsonDocument.Parse(handler.LastRequestBody!);
    var parameters = document.RootElement.GetProperty("params");

    await Assert.That(document.RootElement.GetProperty("method").GetString()).IsEqualTo("port_test");
    await Assert.That(parameters.GetProperty("ip_protocol").GetString()).IsEqualTo("ipv6");
  }

  [Test]
  public async Task PortTestAsync_JsonRpc_ReadsSnakeCaseResponse()
  {
    var (client, _) = CreateClient(TransmissionProtocol.JsonRpc, JsonRpcResponse);

    var (isOpen, protocol) = await client.PortTestAsync(PortTestProtocol.IPV6);

    await Assert.That(isOpen).IsTrue();
    await Assert.That(protocol).IsEqualTo(PortTestProtocol.IPV6);
  }

  private static (Client Client, CapturingHttpMessageHandler Handler) CreateClient(
    TransmissionProtocol protocol,
    string responseBody)
  {
    var handler = new CapturingHttpMessageHandler(responseBody);
    var client = new Client(
      "http://localhost/transmission/rpc",
      new HttpClient(handler),
      sessionID: "test-session",
      protocol: protocol);

    return (Client: client, Handler: handler);
  }
}
