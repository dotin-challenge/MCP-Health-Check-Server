using Microsoft.AspNetCore.Mvc;
using McpHealthCheck.Services;
using System.Text.Json;
using McpHealthCheckServer.Models;

namespace McpHealthCheck.Controllers;

[ApiController]
[Route("api/mcp")]
public class McpController : ControllerBase
{
    private readonly SessionManager _sessionManager;
    private readonly HealthCheckService _healthCheckService;
    private readonly ILogger<McpController> _logger;

    public McpController(
        SessionManager sessionManager,
        HealthCheckService healthCheckService,
        ILogger<McpController> logger)
    {
        _sessionManager = sessionManager;
        _healthCheckService = healthCheckService;
        _logger = logger;
    }

    [HttpPost("initialize")]
    public IActionResult Initialize([FromBody] InitializeRequest request)
    {
        try
        {
            _logger.LogInformation("Initialize request from {ClientInfo}", request.ClientInfo);

            var sessionId = _sessionManager.CreateSession(request.ClientInfo.Name);
            var tools = _healthCheckService.GetToolDefinitions();

            var response = new
            {
                SessionId = sessionId,  // با حرف بزرگ
                ProtocolVersion = request.ProtocolVersion,
                ServerInfo = new
                {
                    Name = "mcp-healthcheck",
                    Version = "1.0.0"
                },
                Tools = tools,  // با حرف بزرگ
                SseUrl = $"/api/mcp/events/{sessionId}"  // اضافه کردن SSE URL
            };

            return Content(
                JsonSerializer.Serialize(response, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }),
                "application/json"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Initialize");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("handshake")]
    public IActionResult Handshake([FromBody] HandshakeRequest request)
    {
        try
        {
            _logger.LogInformation("Handshake for session: {SessionId}", request.SessionId);

            if (!_sessionManager.ValidateSession(request.SessionId))
            {
                return NotFound(new { error = "Session not found" });
            }

            return Content(
                JsonSerializer.Serialize(new { status = "ready" }),
                "application/json"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Handshake");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("tools/invoke")]
    public async Task<IActionResult> InvokeTool([FromBody] InvokeToolRequest request)
    {
        try
        {
            var sessionId = Request.Headers["X-Session-Id"].ToString();

            _logger.LogInformation("Invoke tool: {ToolName} with session {SessionId}",
                request.Name, sessionId);

            if (string.IsNullOrEmpty(sessionId) || !_sessionManager.ValidateSession(sessionId))
            {
                return Unauthorized(new { error = "Invalid or missing session" });
            }

            var result = await _healthCheckService.ExecuteAsync(request.Name, request.Input);

            var response = new
            {
                success = true,
                result
            };

            return Content(
                JsonSerializer.Serialize(response),
                "application/json"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invoking tool");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("stats")]
    public IActionResult GetStats()
    {
        try
        {
            var response = new
            {
                activeSessions = _sessionManager.GetActiveSessionCount(),
                serverTime = DateTime.UtcNow,
                status = "running"
            };

            return Content(
                JsonSerializer.Serialize(response),
                "application/json"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stats");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("session/{sessionId}")]
    public IActionResult GetSession(string sessionId)
    {
        try
        {
            if (!_sessionManager.ValidateSession(sessionId))
            {
                return NotFound(new { error = "Session not found" });
            }

            var response = new
            {
                sessionId,
                isValid = true,
                createdAt = DateTime.UtcNow
            };

            return Content(
                JsonSerializer.Serialize(response),
                "application/json"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session");
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
