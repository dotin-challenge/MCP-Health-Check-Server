using System.Collections.Concurrent;

namespace McpServer.Api.Sessions;


public sealed class SessionStore
{
	private readonly ConcurrentDictionary<Guid, McpSession> _sessions = new();
	private readonly TimeSpan _ttl = TimeSpan.FromMinutes(10);

	public McpSession Create()
	{
		CleanupExpired();
		var session = new McpSession();
		_sessions[session.Id] = session;
		return session;
	}

	public bool TryGet(Guid id, out McpSession session)
	{
		CleanupExpired();
		return _sessions.TryGetValue(id, out session!);
	}

	private void CleanupExpired()
	{
		var now = DateTime.UtcNow;
		foreach (var kv in _sessions)
		{
			if (now - kv.Value.LastActivityUtc > _ttl)
			{
				_sessions.TryRemove(kv.Key, out _);
			}
		}
	}
}
