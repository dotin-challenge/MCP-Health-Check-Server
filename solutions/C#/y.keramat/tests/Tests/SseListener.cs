// Tests/SseListener.cs
using System.Net.Http;
using System.Threading.Channels;

namespace src.Tests
{
    public class SseListener : IDisposable
    {
        private readonly HttpClient _client;
        private readonly CancellationTokenSource _cts = new();
        private readonly Channel<string> _eventChannel = Channel.CreateUnbounded<string>();

        public ChannelReader<string> Events => _eventChannel.Reader;

        public SseListener(HttpClient client)
        {
            _client = client;
        }

        public async Task StartAsync(string sseUrl)
        {
            
            var response = await _client.GetAsync(sseUrl, HttpCompletionOption.ResponseHeadersRead);

            if (!response.IsSuccessStatusCode)
                throw new Exception($"SSE connection failed: {response.StatusCode}");

            var stream = await response.Content.ReadAsStreamAsync(_cts.Token);
            var reader = new StreamReader(stream);

            _ = Task.Run(async () =>
            {
                while (!_cts.IsCancellationRequested)
                {
                    var line = await reader.ReadLineAsync();
                    if (line == null) break;

                    if (line.StartsWith("data:"))
                    {
                        var json = line.Substring("data:".Length).Trim();
                        await _eventChannel.Writer.WriteAsync(json);
                    }
                }
            });
        }

        public void Dispose()
        {
            _cts.Cancel();
        }
    }
}
