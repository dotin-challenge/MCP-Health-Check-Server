using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace McpServer.IntegrationTests;

public class ToolCallTests : IClassFixture<McpServerFactory>
{
	private readonly HttpClient _client;

	public ToolCallTests(McpServerFactory factory)
	{
		_client = factory.CreateClient();
	}

	[Fact]
	public async Task ToolCall_Returns_Accepted()
	{
		// Initialize
		var init = await _client.PostAsync("/mcp/initialize", null);
		var doc = JsonDocument.Parse(await init.Content.ReadAsStringAsync());
		var sessionId = doc.RootElement.GetProperty("session_id").GetGuid();

		// Handshake (keep connection open)
		_ = _client.GetAsync(
			$"/mcp/handshake/{sessionId}",
			HttpCompletionOption.ResponseHeadersRead
		);

		var payload = new
		{
			sessionId = sessionId,
			name = "check_api_status",
			input = new
			{
				url = "https://example.com"
			}
		};

		var response = await _client.PostAsJsonAsync(
			"/mcp/tools/call",
			payload
		);

		Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
	}
}