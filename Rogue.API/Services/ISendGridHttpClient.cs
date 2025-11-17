using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Rogue.API.Services
{
    /// <summary>
    /// Typed HttpClient interface for SendGrid API integration with resilience policies.
    /// </summary>
    public interface ISendGridHttpClient
    {
        /// <summary>
        /// Sends an HTTP request to SendGrid API with automatic retry, circuit breaker, and timeout handling.
        /// </summary>
        Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Posts data to SendGrid API with resilience policies applied.
        /// </summary>
        Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content, CancellationToken cancellationToken = default);
    }
}
