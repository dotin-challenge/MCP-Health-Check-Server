namespace McpHealthCheckServer.Models;

/// <summary>
/// MCP Protocol Models based on specification
/// </summary>
public record InitializeRequest
{
    public string ProtocolVersion { get; init; } = "1.0";
    public ClientInfo ClientInfo { get; init; } = new();
}

public record ClientInfo
{
    public string Name { get; init; } = string.Empty;
    public string Version { get; init; } = string.Empty;
}

public record InitializeResponse
{
    public string SessionId { get; init; } = string.Empty;
    public string ProtocolVersion { get; init; } = "1.0";
    public ServerInfo ServerInfo { get; init; } = new();
    public ServerCapabilities Capabilities { get; init; } = new();
    public List<ToolDefinition> Tools { get; init; } = new();
    public string SseUrl { get; init; } = string.Empty;
}

public record ServerInfo
{
    public string Name { get; init; } = "MCP Health Check Server";
    public string Version { get; init; } = "1.0.0";
}

public record ServerCapabilities
{
    public bool Tools { get; init; } = true;
    public bool Sse { get; init; } = true;
}

public record ToolDefinition
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public ToolInputSchema InputSchema { get; init; } = new();
}

public record ToolInputSchema
{
    public string Type { get; init; } = "object";
    public Dictionary<string, PropertyDefinition> Properties { get; init; } = new();
    public List<string> Required { get; init; } = new();
}

public record PropertyDefinition
{
    public string Type { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}

public record HandshakeRequest
{
    public string SessionId { get; init; } = string.Empty;
}

public record HandshakeResponse
{
    public string Status { get; init; } = "ready";
    public string Message { get; init; } = string.Empty;
}

public record ToolInvocationRequest
{
    public string Name { get; init; } = string.Empty;
    public Dictionary<string, object> Input { get; init; } = new();
}

public record ToolInvocationResponse
{
    public bool Success { get; init; }
    public object? Result { get; init; }
    public string? Error { get; init; }
}

public class InvokeToolRequest
{
    public required string Name { get; set; }
    public required Dictionary<string, object> Input { get; set; }
}
