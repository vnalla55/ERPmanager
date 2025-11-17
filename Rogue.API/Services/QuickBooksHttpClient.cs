using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Rogue.API.Services
{
    /// <summary>
    /// Typed HttpClient for QuickBooks API with automatic resilience policies (retry, circuit breaker, timeout).
    /// Registered in Program.cs with Polly policies via HttpClientFactory.
    /// </summary>
    public class QuickBooksHttpClient : IQuickBooksHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<QuickBooksHttpClient> _logger;

        public QuickBooksHttpClient(HttpClient httpClient, ILogger<QuickBooksHttpClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            // Configure default settings
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "SoloManager/1.0");
        }

        public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("QuickBooks API - Sending {Method} request to {Uri}",
                request.Method, request.RequestUri);

            var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("QuickBooks API - {Method} {Uri} succeeded with status {StatusCode}",
                    request.Method, request.RequestUri, response.StatusCode);
            }
            else
            {
                _logger.LogWarning("QuickBooks API - {Method} {Uri} failed with status {StatusCode}",
                    request.Method, request.RequestUri, response.StatusCode);
            }

            return response;
        }

        public async Task<HttpResponseMessage> GetAsync(string requestUri, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("QuickBooks API - GET {Uri}", requestUri);
            return await _httpClient.GetAsync(requestUri, cancellationToken);
        }

        public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("QuickBooks API - POST {Uri}", requestUri);
            return await _httpClient.PostAsync(requestUri, content, cancellationToken);
        }

        public async Task<HttpResponseMessage> PutAsync(string requestUri, HttpContent content, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("QuickBooks API - PUT {Uri}", requestUri);
            return await _httpClient.PutAsync(requestUri, content, cancellationToken);
        }
    }
}
