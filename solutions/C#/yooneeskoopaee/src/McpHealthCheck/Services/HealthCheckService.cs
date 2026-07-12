namespace McpHealthCheck.Services;

public class HealthCheckService
{
    private readonly HttpClient _httpClient;

    public HealthCheckService()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };
    }

    public List<object> GetToolDefinitions()
    {
        return new List<object>
        {
            new
            {
                name = "check_api_status",
                description = "Check if an API endpoint is accessible",
                inputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        url = new
                        {
                            type = "string",
                            description = "The URL to check"
                        }
                    },
                    required = new[] { "url" }
                }
            }
        };
    }

    public async Task<object> ExecuteAsync(string toolName, Dictionary<string, object> input)
    {
        if (toolName != "check_api_status")
        {
            throw new ArgumentException($"Unknown tool: {toolName}");
        }

        if (!input.TryGetValue("url", out var urlObj))
        {
            throw new ArgumentException("Missing 'url' parameter");
        }

        var url = urlObj.ToString() ?? string.Empty;

        try
        {
            var response = await _httpClient.GetAsync(url);

            return new
            {
                url,
                status = (int)response.StatusCode,
                statusText = response.StatusCode.ToString(),
                accessible = response.IsSuccessStatusCode,
                checkedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            return new
            {
                url,
                status = (int?)null,
                statusText = (string?)null,
                accessible = false,
                checkedAt = DateTime.UtcNow,
                error = ex.Message
            };
        }
    }
}
