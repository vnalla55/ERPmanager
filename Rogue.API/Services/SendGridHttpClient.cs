using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Rogue.API.Services
{
    /// <summary>
    /// Typed HttpClient for SendGrid API with automatic resilience policies (retry, circuit breaker, timeout).
    /// Registered in Program.cs with Polly policies via HttpClientFactory.
    /// </summary>
    public class SendGridHttpClient : ISendGridHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<SendGridHttpClient> _logger;

        public SendGridHttpClient(HttpClient httpClient, ILogger<SendGridHttpClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            // Configure default settings
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "SoloManager/1.0");
        }

        public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("SendGrid API - Sending {Method} request to {Uri}",
                request.Method, request.RequestUri);

            var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("SendGrid API - {Method} {Uri} succeeded with status {StatusCode}",
                    request.Method, request.RequestUri, response.StatusCode);
            }
            else
            {
                _logger.LogWarning("SendGrid API - {Method} {Uri} failed with status {StatusCode}",
                    request.Method, request.RequestUri, response.StatusCode);
            }

            return response;
        }

        public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("SendGrid API - POST {Uri}", requestUri);
            return await _httpClient.PostAsync(requestUri, content, cancellationToken);
        }
    }
}
