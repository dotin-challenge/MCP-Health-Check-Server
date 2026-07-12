using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace McpServer.IntegrationTests;

public class HandshakeSseTests : IClassFixture<McpServerFactory>
{
	private readonly HttpClient _client;

	public HandshakeSseTests(McpServerFactory factory)
	{
		_client = factory.CreateClient();
	}

	[Fact]
	public async Task Handshake_Sends_Ready_Event()
	{
		// Initialize
		var init = await _client.PostAsync("/mcp/initialize", null);
		var initDoc = JsonDocument.Parse(await init.Content.ReadAsStringAsync());
		var sessionId = initDoc.RootElement.GetProperty("session_id").GetGuid();

		var request = new HttpRequestMessage(
			HttpMethod.Get,
			$"/mcp/handshake/{sessionId}"
		);
		request.Headers.Accept.Add(
			new MediaTypeWithQualityHeaderValue("text/event-stream")
		);

		var response = await _client.SendAsync(
			request,
			HttpCompletionOption.ResponseHeadersRead
		);

		Assert.True(response.IsSuccessStatusCode);

		using var stream = await response.Content.ReadAsStreamAsync();
		using var reader = new StreamReader(stream, Encoding.UTF8);

		var line1 = await reader.ReadLineAsync(); // event:
		var line2 = await reader.ReadLineAsync(); // data:

		Assert.Equal("event: handshake", line1);
		Assert.Contains("ready", line2);
	}
}