using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Rogue.API.Services
{
    /// <summary>
    /// Typed HttpClient interface for Bill.com API integration with resilience policies.
    /// </summary>
    public interface IBillDotComHttpClient
    {
        /// <summary>
        /// Gets the headers that should be sent with each request.
        /// </summary>
        HttpRequestHeaders DefaultRequestHeaders { get; }

        /// <summary>
        /// Sends an HTTP request to Bill.com API with automatic retry, circuit breaker, and timeout handling.
        /// </summary>
        Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets data from Bill.com API with resilience policies applied.
        /// </summary>
        Task<HttpResponseMessage> GetAsync(string requestUri, CancellationToken cancellationToken = default);

        /// <summary>
        /// Posts data to Bill.com API with resilience policies applied.
        /// </summary>
        Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content, CancellationToken cancellationToken = default);

        /// <summary>
        /// Puts data to Bill.com API with resilience policies applied.
        /// </summary>
        Task<HttpResponseMessage> PutAsync(string requestUri, HttpContent content, CancellationToken cancellationToken = default);
    }
}
