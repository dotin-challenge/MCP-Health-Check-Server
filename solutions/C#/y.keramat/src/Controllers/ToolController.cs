using src.Core.Interfaces;
using src.Tools;
using Microsoft.AspNetCore.Mvc;
using src.Services;
using System.Text.Json;

namespace src.Controllers;

[ApiController]
[Route("srcmcp/sessions/{sessionId}/tools")]
public class ToolController : ControllerBase
{
    private readonly ISessionManager _sessions;
    private readonly IEnumerable<ITool> _tools;

    public ToolController(ISessionManager sessions, IEnumerable<ITool> tools)
    {
        _sessions = sessions;
        _tools = tools;
    }

    [HttpPost("invoke")]
    public async Task<IActionResult> Invoke(
        Guid sessionId,
        [FromBody] JsonElement body,
        CancellationToken cancellationToken = default)
    {
        _sessions.TryGetSession(sessionId, out var session);
        var name = body.GetProperty("name").GetString();
        var input = body.GetProperty("input");

        var tool = _tools.FirstOrDefault(t => t.Name == name);
        if (tool == null) return BadRequest("Tool not found");

        await tool.ExecuteAsync(input, cancellationToken);

        return Accepted();
    }
}