using McpServer.Api.Sessions;
using McpServer.Api.Sse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace McpServer.Api.Controllers;

[ApiController]
[Route("mcp/handshake")]
public class HandshakeController : ControllerBase
{
	private readonly SessionStore _store;

	public HandshakeController(SessionStore store)
	{
		_store = store;
	}

	[HttpGet("{sessionId:guid}")]
	public async Task Get(Guid sessionId)
	{
		if (!_store.TryGet(sessionId, out var session))
		{
			Response.StatusCode = 404;
			return;
		}

		Response.Headers.ContentType = "text/event-stream";

		var sse = new SseClient(Response);
		session.SseClient = sse;
		session.Touch();

		await sse.SendAsync("handshake", new { status = "ready" });
		await sse.HoldOpenAsync(HttpContext.RequestAborted);
	}
}
