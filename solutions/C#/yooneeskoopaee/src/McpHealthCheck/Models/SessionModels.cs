using System.Threading.Channels;

namespace McpHealthCheckServer.Models;

/// <summary>
/// Session management models
/// </summary>
public class Session
{
    public string SessionId { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;
    public ClientInfo? ClientInfo { get; init; }
    public Channel<SseEvent> EventChannel { get; init; } = Channel.CreateUnbounded<SseEvent>();
    public bool IsHandshakeCompleted { get; set; }
    public CancellationTokenSource CancellationTokenSource { get; init; } = new();
}

public record SseEvent
{
    public string EventType { get; init; } = string.Empty;
    public string Data { get; init; } = string.Empty;
    public string? Id { get; init; }
}
