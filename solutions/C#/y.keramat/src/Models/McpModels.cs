using System.Collections.Concurrent;
using System.Text.Json.Serialization;

namespace src.Models
{
    public record McpProtocolInfo(
        [property: JsonPropertyName("protocol_version")] string ProtocolVersion,
        [property: JsonPropertyName("server_name")] string ServerName,
        [property: JsonPropertyName("max_session_ttl_minutes")] int MaxSessionTtlMinutes
    );

    public record ToolDefinition(
        string Name,
        string Description,
        object InputSchema 
    );

    public record ClientInfo
    {
        public string Name { get; init; } = string.Empty;
        public string Version { get; init; } = string.Empty;
    }

    public record InitializeResponse(
        [property: JsonPropertyName("session_id")] Guid SessionId,
        [property: JsonPropertyName("sse_url")] string SseUrl,
        McpProtocolInfo Protocol,
        IEnumerable<ToolDefinition> Tools
    );

    public record ToolExecutionRequest(
        string Name,
        [property: JsonPropertyName("input")] object InputData
    );

    public record CheckApiStatusInput(string Url);

    public record ToolResult(
        string Status,
        [property: JsonPropertyName("http_status")] int? HttpStatus,
        [property: JsonPropertyName("latency_ms")] long? LatencyMs,
        [property: JsonPropertyName("checked_at")] DateTime CheckedAt,
        string Url,
        string? Error
    );

    public record McpEvent(string Type, object Data);

    public class McpSession
    {
        public Guid SessionId { get; } = Guid.NewGuid();
        public DateTime CreatedAt { get; } = DateTime.UtcNow;
        public DateTime LastActive { get; set; } = DateTime.UtcNow;
        public TimeSpan TimeToLive { get; } = TimeSpan.FromMinutes(5);

        private readonly ConcurrentQueue<McpEvent> _eventQueue = new();

        public Func<string, Task>? SendRawSseMessage { get; set; }

        public void EnqueueEvent(McpEvent mcpEvent)
        {
            _eventQueue.Enqueue(mcpEvent);
        }

        public bool TryDequeueEvent(out McpEvent mcpEvent)
        {
            return _eventQueue.TryDequeue(out mcpEvent);
        }

        public bool IsExpired => DateTime.UtcNow - LastActive > TimeToLive;
    }
}
