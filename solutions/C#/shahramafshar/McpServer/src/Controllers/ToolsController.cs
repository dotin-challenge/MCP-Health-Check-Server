using McpServer.Api.Models;
using McpServer.Api.Sessions;
using McpServer.Api.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace McpServer.Api.Controllers;


[ApiController]
[Route("mcp/tools")]
public class ToolsController : ControllerBase
{
	private readonly SessionStore _store;
	private readonly CheckApiStatusTool _tool;

	public ToolsController(SessionStore store, CheckApiStatusTool tool)
	{
		_store = store;
		_tool = tool;
	}

	[HttpPost("call")]
	public async Task<IActionResult> Call(ToolCallRequest request)
	{
		if (!_store.TryGet(request.SessionId, out var session))
			return NotFound();

		if (request.Name != "check_api_status")
			return BadRequest("Unknown tool");

		session.Touch();

		var result = await _tool.ExecuteAsync(request.Input.Url);
		await session.SseClient!.SendAsync("tool_result", result);

		return Accepted();
	}
}
