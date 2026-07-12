using McpServer.Api.Sse;

namespace McpServer.Api.Sessions;



public sealed class McpSession
{
	public Guid Id { get; } = Guid.NewGuid();
	public DateTime LastActivityUtc { get; private set; } = DateTime.UtcNow;

	public SseClient? SseClient { get; set; }

	public void Touch() => LastActivityUtc = DateTime.UtcNow;
}

