using System.Text.Json.Serialization;

namespace McpServer.Api.Models;



public sealed class ToolCallRequest
{
	public Guid SessionId { get; init; }
	public string Name { get; init; } = string.Empty;
	public CheckApiStatusInput Input { get; init; } = new();
}
