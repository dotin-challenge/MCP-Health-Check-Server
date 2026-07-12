using McpServer.Api.Tools;
using System.Net;
using System.Security;

namespace McpServer.UnitTests.Tools;

public class CheckApiStatusToolTests
{
	[Fact]
	public async Task Should_Return_UP_On_200()
	{
		var handler = new FakeHttpHandler(HttpStatusCode.OK);
		var client = new HttpClient(handler);

		var tool = new CheckApiStatusTool(client);

		var result = await tool.ExecuteAsync("https://example.com");

		var status = result.GetType().GetProperty("status")!.GetValue(result);
		Assert.Equal("UP", status);
	}

	[Fact]
	public async Task Should_Return_DOWN_On_500()
	{
		var handler = new FakeHttpHandler(HttpStatusCode.InternalServerError);
		var client = new HttpClient(handler);

		var tool = new CheckApiStatusTool(client);

		var result = await tool.ExecuteAsync("https://example.com");

		var status = result.GetType().GetProperty("status")!.GetValue(result);
		Assert.Equal("DOWN", status);
	}

	[Fact]
	public async Task Invalid_Url_Should_Throw_SecurityException()
	{
		var client = new HttpClient(new FakeHttpHandler(HttpStatusCode.OK));
		var tool = new CheckApiStatusTool(client);

		await Assert.ThrowsAsync<SecurityException>(() =>
			tool.ExecuteAsync("http://127.0.0.1"));
	}
}
