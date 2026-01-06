// Tests/EndToEndTests.cs
using FluentAssertions;
using src.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using src.Tests;
using System.Net.Http.Json;
using System.Text.Json;

namespace McpServer.Tests
{
    public class EndToEndTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public EndToEndTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                BaseAddress = new Uri("http://localhost")
            });
        }

        [Fact(DisplayName = "🌐 Full MCP lifecycle: Initialize → SSE → Tool Execution")]
        public async Task Full_Mcp_Lifecycle_Should_Work_Correctly()
        {
            // === Step 1: Initialize session ===
            var initResp = await _client.PostAsync("/mcp/initialize", null);
            initResp.EnsureSuccessStatusCode();

            var initData = await initResp.Content.ReadFromJsonAsync<InitializeResponse>();
            initData.Should().NotBeNull();
            initData!.SessionId.Should().NotBe(Guid.Empty);
            initData.Tools.Should().ContainSingle(t => t.Name == "check_api_status");

            var sessionId = initData.SessionId;
            var sseUrl = initData.SseUrl;
            sseUrl.Should().NotBeNullOrEmpty();

            // === Step 2: Start SSE listener ===
            var sseListener = new SseListener(_client);
            await sseListener.StartAsync(sseUrl);

            // === Step 3: Execute tool ===
            var execRequest = new ToolExecutionRequest(
                Name: "check_api_status",
                InputData: JsonSerializer.Deserialize<JsonElement>("{\"url\":\"https://example.com\"}")
            );

            var execResp = await _client.PostAsJsonAsync($"/mcp/execute/{sessionId}", execRequest);
            execResp.StatusCode.Should().Be(System.Net.HttpStatusCode.Accepted);

            // === Step 4: Wait for SSE events ===
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var eventList = new List<string>();

            await foreach (var evt in sseListener.Events.ReadAllAsync(cts.Token))
            {
                eventList.Add(evt);

                if (evt.Contains("\"tool_result\"") || evt.Contains("\"result_data\""))
                    break;
            }

            // === Step 5: Assertion ===
            eventList.Should().NotBeEmpty("SSE should return at least one event");

            var resultJson = eventList.Last();
            var resultData = JsonSerializer.Deserialize<JsonElement>(resultJson);

            resultJson.Should().Contain("\"status\"");
            resultJson.Should().Contain("\"checked_at\"");

            // امکان بررسی وضعیت UP/DOWN
            var statusProperty = resultData.GetProperty("result_data").GetProperty("status").GetString();
            statusProperty.Should().BeOneOf("UP", "DOWN");
        }
    }
}
