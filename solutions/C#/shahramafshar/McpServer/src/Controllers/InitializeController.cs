using McpServer.Api.Sessions;
using Microsoft.AspNetCore.Mvc;

namespace McpServer.Api.Controllers;


[ApiController]
[Route("mcp/initialize")]
public class InitializeController : ControllerBase
{
	private readonly SessionStore _store;

	public InitializeController(SessionStore store)
	{
		_store = store;
	}

	[HttpPost]
	public IActionResult Initialize()
	{
		var session = _store.Create();

		return Ok(new
		{
			protocol = "mcp/0.1",
			session_id = session.Id,
			tools = new[]
			{
				new
				{
					name = "check_api_status",
					description = "Checks availability of an HTTP endpoint"
				}
			},
			sse_endpoint = $"/mcp/handshake/{session.Id}"
		});
	}
}
