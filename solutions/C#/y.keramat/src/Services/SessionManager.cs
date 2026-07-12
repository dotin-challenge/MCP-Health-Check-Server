using src.Models;
using System.Collections.Concurrent;

namespace src.Services
{
    public class SessionManager
    {
        private readonly ConcurrentDictionary<Guid, McpSession> _sessions = new();
        private readonly ILogger<SessionManager> _logger;

        public SessionManager(ILogger<SessionManager> logger)
        {
            _logger = logger;
        }
        public McpSession CreateNewSession()
        {
            var session = new McpSession();
            if (!_sessions.TryAdd(session.SessionId, session))
            {
                _logger.LogError($"Failed to add session {session.SessionId}. GUID conflict.");
                throw new InvalidOperationException("Session ID conflict.");
            }
            _logger.LogInformation($"New session created: {session.SessionId}");
            return session;
        }

        public McpSession? GetSession(Guid sessionId)
        {
            if (_sessions.TryGetValue(sessionId, out var session))
            {
                session.LastActive = DateTime.UtcNow;
                return session;
            }
            return null;
        }

        public async Task SendMcpEventAsync(Guid sessionId, string eventType, object eventData)
        {
            var session = GetSession(sessionId);
            if (session?.SendRawSseMessage is null)
            {
                _logger.LogWarning($"Attempted to send event to session {sessionId} but SSE connection is not established or expired.");
                return;
            }
            var mcpEvent = new McpEvent(eventType, eventData);
            var jsonData = System.Text.Json.JsonSerializer.Serialize(eventData, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            });

            var rawSseMessage = $"event: {eventType}\n" +
                                $"data: {jsonData}\n\n";

            try
            {
                await session.SendRawSseMessage(rawSseMessage);
                _logger.LogDebug($"Event '{eventType}' sent to session {sessionId}.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending SSE message to session {sessionId}. Removing session.");
                RemoveSession(sessionId); 
            }
        }

        public void RemoveSession(Guid sessionId)
        {
            if (_sessions.TryRemove(sessionId, out _))
            {
                _logger.LogInformation($"Session removed: {sessionId}");
            }
        }
        public void CleanupExpiredSessions()
        {
            var expiredSessions = _sessions.Where(p => p.Value.IsExpired).ToList();
            _logger.LogInformation($"Found {expiredSessions.Count} expired sessions to clean up.");

            foreach (var kvp in expiredSessions)
            {
                RemoveSession(kvp.Key);
            }
        }
    }
}
