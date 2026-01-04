using McpHealthCheckServer.Models;

namespace McpHealthCheckServer.Services;

public interface ISessionManager
{
    /// <summary>
    /// Creates a new session and returns the session ID
    /// </summary>
    Task<Session> CreateSessionAsync(ClientInfo clientInfo);

    /// <summary>
    /// Retrieves a session by ID
    /// </summary>
    Task<Session?> GetSessionAsync(string sessionId);

    /// <summary>
    /// Updates the last activity time for a session
    /// </summary>
    Task UpdateLastActivityAsync(string sessionId);

    /// <summary>
    /// Removes a session
    /// </summary>
    Task RemoveSessionAsync(string sessionId);

    /// <summary>
    /// Cleanup expired sessions
    /// </summary>
    Task CleanupExpiredSessionsAsync();

    /// <summary>
    /// Gets all active sessions count
    /// </summary>
    Task<int> GetActiveSessionsCountAsync();
}
