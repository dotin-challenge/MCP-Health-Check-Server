using Microsoft.AspNetCore.Mvc;
using McpHealthCheckServer.Services;
using System.Text;

namespace McpHealthCheckServer.Controllers;

[ApiController]
[Route("api/sse")]
public class SseController : ControllerBase
{
    private readonly ISessionManager _sessionManager;
    private readonly ILogger<SseController> _logger;

    public SseController(ISessionManager sessionManager, ILogger<SseController> logger)
    {
        _sessionManager = sessionManager;
        _logger = logger;
    }

    /// <summary>
    /// SSE endpoint for receiving events
    /// GET /api/sse/{sessionId}
    /// </summary>
    [HttpGet("{sessionId}")]
    public async Task StreamEvents(string sessionId)
    {
        var session = await _sessionManager.GetSessionAsync(sessionId);

        if (session == null)
        {
            Response.StatusCode = 404;
            await Response.WriteAsync("Session not found");
            return;
        }

        // Set SSE headers
        Response.Headers.Append("Content-Type", "text/event-stream");
        Response.Headers.Append("Cache-Control", "no-cache");
        Response.Headers.Append("Connection", "keep-alive");
        Response.Headers.Append("X-Accel-Buffering", "no");

        _logger.LogInformation("SSE stream started for session {SessionId}", sessionId);

        try
        {
            // Send initial connection event
            await SendSseEvent("connected", $"{{\"sessionId\":\"{sessionId}\"}}", null);

            // Read from channel and send events
            await foreach (var sseEvent in session.EventChannel.Reader.ReadAllAsync(session.CancellationTokenSource.Token))
            {
                await SendSseEvent(sseEvent.EventType, sseEvent.Data, sseEvent.Id);
                await _sessionManager.UpdateLastActivityAsync(sessionId);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("SSE stream cancelled for session {SessionId}", sessionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in SSE stream for session {SessionId}", sessionId);
        }
        finally
        {
            _logger.LogInformation("SSE stream ended for session {SessionId}", sessionId);
        }
    }

    private async Task SendSseEvent(string eventType, string data, string? id)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrEmpty(id))
        {
            sb.AppendLine($"id: {id}");
        }

        sb.AppendLine($"event: {eventType}");
        sb.AppendLine($"data: {data}");
        sb.AppendLine(); // Empty line to signal end of event

        await Response.WriteAsync(sb.ToString());
        await Response.Body.FlushAsync();
    }
}
