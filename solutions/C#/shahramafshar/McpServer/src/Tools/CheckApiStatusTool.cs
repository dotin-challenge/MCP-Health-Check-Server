using McpServer.Api.Security;
using System.Diagnostics;

namespace McpServer.Api.Tools;

public sealed class CheckApiStatusTool
{
	private readonly HttpClient _http;

	public CheckApiStatusTool(HttpClient http)
	{
		_http = http;
	}

	public async Task<object> ExecuteAsync(string url)
	{
		SsrfGuard.Validate(url);

		var started = DateTime.UtcNow;
		var sw = Stopwatch.StartNew();

		try
		{
			var resp = await _http.GetAsync(url);
			sw.Stop();

			return new
			{
				url,
				status = resp.IsSuccessStatusCode ? "UP" : "DOWN",
				http_status = (int)resp.StatusCode,
				latency_ms = sw.ElapsedMilliseconds,
				checked_at = started
			};
		}
		catch (Exception ex)
		{
			sw.Stop();
			return new
			{
				url,
				status = "DOWN",
				error = ex.Message,
				checked_at = started
			};
		}
	}
}

