using System.Net;

namespace McpServer.UnitTests.Tools;

public sealed class FakeHttpHandler : HttpMessageHandler
{
	private readonly HttpStatusCode _status;

	public FakeHttpHandler(HttpStatusCode status)
	{
		_status = status;
	}

	protected override Task<HttpResponseMessage> SendAsync(
		HttpRequestMessage request,
		CancellationToken cancellationToken)
	{
		return Task.FromResult(
			new HttpResponseMessage(_status)
		);
	}
}
