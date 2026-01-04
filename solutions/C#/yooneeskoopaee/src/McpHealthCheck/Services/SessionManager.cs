namespace McpHealthCheck.Services;

public class SessionManager
{
    private readonly Dictionary<string, SessionInfo> _sessions = new();
    private readonly ILogger<SessionManager> _logger;

    public SessionManager(ILogger<SessionManager> logger)
    {
        _logger = logger;
    }

    public string CreateSession(string clientInfo)
    {
        var sessionId = $"session_{Guid.NewGuid():N}";

        _sessions[sessionId] = new SessionInfo
        {
            SessionId = sessionId,
            ClientInfo = clientInfo,
            CreatedAt = DateTime.UtcNow
        };

        _logger.LogInformation("Created new session {SessionId} for client {ClientInfo}",
            sessionId, clientInfo);

        return sessionId;
    }

    public bool ValidateSession(string sessionId)
    {
        return _sessions.ContainsKey(sessionId);
    }

    public int GetActiveSessionCount()
    {
        return _sessions.Count;
    }

    private class SessionInfo
    {
        public required string SessionId { get; set; }
        public required string ClientInfo { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
