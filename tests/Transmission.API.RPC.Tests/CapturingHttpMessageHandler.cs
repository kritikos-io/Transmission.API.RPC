namespace Kritikos.Transmission.API.RPC.Tests;

using System.Net;
using System.Net.Http;

/// <summary>
/// Test double that records the request body it was handed and replies with a
/// canned response, so request construction can be asserted without a daemon.
/// </summary>
/// <param name="responseBody">The canned body to reply with.</param>
internal sealed class CapturingHttpMessageHandler(string responseBody) : HttpMessageHandler
{
  public string? LastRequestBody { get; private set; }

  protected override async Task<HttpResponseMessage> SendAsync(
    HttpRequestMessage request,
    CancellationToken cancellationToken)
  {
    if (request.Content is not null)
    {
      LastRequestBody = await request.Content.ReadAsStringAsync(cancellationToken);
    }

    return new HttpResponseMessage(HttpStatusCode.OK)
    {
      Content = new StringContent(responseBody),
    };
  }
}
