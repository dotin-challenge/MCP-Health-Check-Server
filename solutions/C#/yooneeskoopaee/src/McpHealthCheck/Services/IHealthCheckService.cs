using McpHealthCheckServer.Models;

namespace McpHealthCheckServer.Services;

public interface IHealthCheckService
{
    /// <summary>
    /// Checks the health of a given URL
    /// </summary>
    Task<HealthCheckResult> CheckApiStatusAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates if URL is safe to check (SSRF protection)
    /// </summary>
    bool IsUrlSafe(string url);
}
