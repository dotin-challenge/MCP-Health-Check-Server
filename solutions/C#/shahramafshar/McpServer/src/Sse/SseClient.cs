using System.Text.Json;

namespace McpServer.Api.Sse;


public sealed class SseClient
{
	private readonly HttpResponse _response;

	public SseClient(HttpResponse response)
	{
		_response = response;
	}

	public async Task SendAsync(string eventName, object payload)
	{
		await _response.WriteAsync($"event: {eventName}\n");
		await _response.WriteAsync($"data: {JsonSerializer.Serialize(payload)}\n\n");
		await _response.Body.FlushAsync();
	}

	public async Task HoldOpenAsync(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			await Task.Delay(TimeSpan.FromSeconds(15), token);
			await _response.WriteAsync(": keep-alive\n\n");
			await _response.Body.FlushAsync();
		}
	}
}