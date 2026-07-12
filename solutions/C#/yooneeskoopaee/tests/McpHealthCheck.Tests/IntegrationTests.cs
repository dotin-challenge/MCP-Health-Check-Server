using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using McpHealthCheckServer.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace McpHealthCheckServer.Tests;

public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public IntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Initialize_ReturnsSessionIdAndTools()
    {
        // Arrange
        var request = new InitializeRequest
        {
            ClientInfo = new ClientInfo
            {
                Name = "TestClient",
                Version = "1.0"
            }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/mcp/initialize", request);

        // Assert
        Assert.True(response.IsSuccessStatusCode);
        var result = await response.Content.ReadFromJsonAsync<InitializeResponse>();
        Assert.NotNull(result);
        Assert.NotEmpty(result.SessionId);
        Assert.Contains(result.Tools, t => t.Name == "check_api_status");
        Assert.NotEmpty(result.SseUrl);
    }

    [Fact]
    public async Task ToolInvoke_CheckApiStatus_ReturnsResult()
    {
        // Arrange - Initialize session first
        var initRequest = new InitializeRequest
        {
            ClientInfo = new ClientInfo { Name = "Test", Version = "1.0" }
        };
        var initResponse = await _client.PostAsJsonAsync("/api/mcp/initialize", initRequest);
        var initResult = await initResponse.Content.ReadFromJsonAsync<InitializeResponse>();
        Assert.NotNull(initResult);

        // Complete handshake
        await _client.PostAsJsonAsync("/api/mcp/handshake",
            new HandshakeRequest { SessionId = initResult.SessionId });

        // Act - Invoke tool
        var toolRequest = new ToolInvocationRequest
        {
            Name = "check_api_status",
            Input = new Dictionary<string, object>
            {
                ["url"] = "https://www.google.com"
            }
        };

        _client.DefaultRequestHeaders.Add("X-Session-Id", initResult.SessionId);
        var toolResponse = await _client.PostAsJsonAsync("/api/mcp/tools/invoke", toolRequest);

        // Assert
        Assert.True(toolResponse.IsSuccessStatusCode);
        var toolResult = await toolResponse.Content.ReadFromJsonAsync<ToolInvocationResponse>();
        Assert.NotNull(toolResult);
        Assert.True(toolResult.Success);
    }

    [Fact]
    public async Task MultipleSessionsAreIsolated()
    {
        // Create two sessions
        var session1Response = await _client.PostAsJsonAsync("/api/mcp/initialize",
            new InitializeRequest { ClientInfo = new ClientInfo { Name = "Client1", Version = "1.0" } });
        var session1 = await session1Response.Content.ReadFromJsonAsync<InitializeResponse>();

        var session2Response = await _client.PostAsJsonAsync("/api/mcp/initialize",
            new InitializeRequest { ClientInfo = new ClientInfo { Name = "Client2", Version = "1.0" } });
        var session2 = await session2Response.Content.ReadFromJsonAsync<InitializeResponse>();

        // Assert sessions are different
        Assert.NotNull(session1);
        Assert.NotNull(session2);
        Assert.NotEqual(session1.SessionId, session2.SessionId);

        // Verify both sessions exist independently
        var stats = await _client.GetFromJsonAsync<dynamic>("/api/mcp/stats");
        Assert.NotNull(stats);
    }
}
