namespace McpHealthCheckServer.Models;

/// <summary>
/// Tool-specific models
/// </summary>
public record HealthCheckInput
{
    public string Url { get; init; } = string.Empty;
}

public record HealthCheckResult
{
    public string Url { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty; // "UP" or "DOWN"
    public int? HttpStatus { get; init; }
    public long? LatencyMs { get; init; }
    public string CheckedAt { get; init; } = string.Empty;
    public string? Error { get; init; }
}
