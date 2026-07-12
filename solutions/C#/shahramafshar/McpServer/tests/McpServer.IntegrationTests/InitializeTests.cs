
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace McpServer.IntegrationTests;


public class InitializeTests : IClassFixture<McpServerFactory>
{
	private readonly HttpClient _client;

	public InitializeTests(McpServerFactory factory)
	{
		_client = factory.CreateClient();
	}

	[Fact]
	public async Task Initialize_Returns_Session_And_Tool()
	{
		var response = await _client.PostAsync("/mcp/initialize", null);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);

		var json = await response.Content.ReadAsStringAsync();
		using var doc = JsonDocument.Parse(json);

		Assert.True(doc.RootElement.TryGetProperty("session_id", out _));

		var tools = doc.RootElement.GetProperty("tools");
		Assert.Contains(
			tools.EnumerateArray(),
			t => t.GetProperty("name").GetString() == "check_api_status"
		);
	}
}
