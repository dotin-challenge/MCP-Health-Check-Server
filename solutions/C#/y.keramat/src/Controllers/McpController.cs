using src.Models;
using src.Services;
using src.Tools;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace src.Controllers
{
    [ApiController]
    [Route("mcp")]
    public class McpController : ControllerBase
    {
        private readonly SessionManager _sessionManager;
        private readonly ApiStatusChecker _apiStatusChecker;
        private readonly ILogger<McpController> _logger;
        private readonly string SseBaseUrl;

        public McpController(SessionManager sessionManager, ApiStatusChecker apiStatusChecker, IConfiguration config, ILogger<McpController> logger)
        {
            _sessionManager = sessionManager;
            _apiStatusChecker = apiStatusChecker;
            _logger = logger;
            
            SseBaseUrl = config.GetValue<string>("SseBaseUrl") ?? "/srcmcp/handshake";
        }

        [HttpPost("initialize")]
        public ActionResult<InitializeResponse> InitializeSession()
        {
            var session = _sessionManager.CreateNewSession();

            var tools = new List<ToolDefinition>
            {
                new ToolDefinition(
                    Name: "check_api_status",
                    Description: "Checks the availability and latency of a public HTTP/S API endpoint.",
                    InputSchema: new
                    {
                        url = new { type = "string", description = "The full URL of the API endpoint to check (e.g., https://api.service.com/health)" }
                    }
                )
            };

            var protocolInfo = new McpProtocolInfo(
                ProtocolVersion: "1.0",
                ServerName: "GapGPT-MCP-Server",
                MaxSessionTtlMinutes: (int)session.TimeToLive.TotalMinutes
            );

            var sseUrl = $"{SseBaseUrl}/{session.SessionId}/sse";

            return Ok(new InitializeResponse(
                SessionId: session.SessionId,
                SseUrl: sseUrl,
                Protocol: protocolInfo,
                Tools: tools
            ));
        }

        [HttpGet("handshake/{sessionId}/sse")]
        public async Task HandshakeSse([FromRoute] Guid sessionId)
        {
            var session = _sessionManager.GetSession(sessionId);
            if (session is null)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                await Response.WriteAsync("Session not found or expired.");
                return;
            }
            Response.ContentType = "text/event-stream";
            Response.Headers.CacheControl = "no-cache";
            Response.Headers.Connection = "keep-alive";

            session.SendRawSseMessage = async (rawMessage) =>
            {
                await Response.WriteAsync(rawMessage, HttpContext.RequestAborted);
                await Response.Body.FlushAsync(HttpContext.RequestAborted);
            };

            _logger.LogInformation($"SSE connection established for session: {sessionId}");

            await _sessionManager.SendMcpEventAsync(sessionId, "handshake_complete", new { message = "Session is ready to receive commands." });

            try
            {
                while (!HttpContext.RequestAborted.IsCancellationRequested)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), HttpContext.RequestAborted);

                    await Response.WriteAsync("event: keep_alive\ndata: {}\n\n", HttpContext.RequestAborted);
                    await Response.Body.FlushAsync(HttpContext.RequestAborted);

                    session.LastActive = DateTime.UtcNow;
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"SSE stream error for session {sessionId}.");
            }
            finally
            {
                _logger.LogInformation($"SSE connection closed for session: {sessionId}");
                session.SendRawSseMessage = null; 
            }
        }

        [HttpPost("execute/{sessionId}")]
        public async Task<ActionResult> ExecuteTool([FromRoute] Guid sessionId, [FromBody] ToolExecutionRequest request)
        {
            var session = _sessionManager.GetSession(sessionId);
            if (session is null)
            {
                return NotFound(new { error = "Session not found or expired." });
            }

            if (request.Name != "check_api_status" || request.InputData is not JsonElement inputJson)
            {
                return BadRequest(new { error = "Invalid tool name or input format." });
            }

            _ = Task.Run(async () =>
            {
                try
                {
                    var checkInput = inputJson.Deserialize<CheckApiStatusInput>();
                    if (checkInput == null)
                    {
                        await _sessionManager.SendMcpEventAsync(sessionId, "tool_error", new { tool_name = request.Name, error = "Input data is required for check_api_status." });
                        return;
                    }
                    var result = await _apiStatusChecker.CheckStatusAsync(checkInput);

                    await _sessionManager.SendMcpEventAsync(sessionId, "tool_result", new
                    {
                        tool_name = request.Name,
                        result_id = Guid.NewGuid(),
                        result_data = result
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Execution error for tool {request.Name} in session {sessionId}.");
                    await _sessionManager.SendMcpEventAsync(sessionId, "tool_error", new { tool_name = request.Name, error = $"Internal server error: {ex.Message}" });
                }
            });
            return Accepted(new { message = $"Tool '{request.Name}' execution started for session {sessionId}. Results will be delivered via SSE stream." });
        }
    }
}
