using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Rogue.Web.Helpers
{
    public interface IApiHelper
    {
        /// <summary>
        /// Sends an asynchronous POST request to the specified API endpoint with a JSON payload and optional JWT token.
        /// </summary>
        /// <param name="endpoint">The API endpoint to send the POST request to.</param>
        /// <param name="body">The JSON payload to include in the POST request. If null, an empty JSON object is sent.</param>
        /// <param name="jwtToken">Optional. The JWT token to include in the request's authorization header. If not provided, the request is sent without an authorization header.</param>
        /// <returns>An <see cref="ApiResponseModel"/> containing the response from the API, including status code and message.</returns>
        /// <remarks>
        /// This method constructs a POST request with the specified endpoint and JSON body. If a JWT token is provided, it is added to the request's authorization header. The method captures the response from the API and deserializes it into an <see cref="ApiResponseModel"/>.
        /// In case of any exception, the method logs the error and returns an <see cref="ApiResponseModel"/> with a status code of 500 and the exception message.
        /// </remarks>
        public Task<ApiResponseModel> PostAsync(string endpoint, string body, string jwtToken = null);

        /// <summary>
        /// Sends an asynchronous GET request to the specified API endpoint with an optional JWT token.
        /// </summary>
        /// <param name="endpoint">The API endpoint to send the GET request to.</param>
        /// <param name="jwtToken">Optional. The JWT token to include in the request's authorization header. If not provided, the request is sent without an authorization header.</param>
        /// <returns>An <see cref="ApiResponseModel"/> containing the response from the API, including status code and message.</returns>
        /// <remarks>
        /// This method constructs a GET request with the specified endpoint. If a JWT token is provided, it is added to the request's authorization header. The method captures the response from the API and deserializes it into an <see cref="ApiResponseModel"/>.
        /// In case of any exception, the method logs the error and returns an <see cref="ApiResponseModel"/> with a status code of 500 and the exception message.
        /// </remarks>
        public Task<ApiResponseModel> GetAsync(string endpoint, string jwtToken = null);

        /// <summary>
        /// Sends an asynchronous POST request to the specified API endpoint with multipart form data and an optional JWT token.
        /// </summary>
        /// <param name="input">The multipart form data to include in the POST request.</param>
        /// <param name="endpoint">The API endpoint to send the POST request to.</param>
        /// <param name="jwtToken">Optional. The JWT token to include in the request's authorization header. If not provided, the request is sent without an authorization header.</param>
        /// <returns>A <see cref="Task{ApiResponseModel}"/> representing the asynchronous operation. The task result contains the response from the API, including status code and message.</returns>
        /// <remarks>
        /// This method constructs a POST request with the specified endpoint and multipart form data. If a JWT token is provided, it is added to the request's authorization header. The method captures the response from the API, including its status code, and deserializes it into an <see cref="ApiResponseModel"/>.
        /// In case of any exception, the method logs the error and rethrows the exception.
        /// </remarks>
        public Task<ApiResponseModel> PostFormDataAsync(MultipartFormDataContent input, string endpoint, string jwtToken = null);

        /// <summary>
        /// Sends an asynchronous DELETE request to the specified API endpoint with an optional JWT token.
        /// </summary>
        /// <param name="endpoint">The API endpoint to send the DELETE request to.</param>
        /// <param name="jwtToken">Optional. The JWT token to include in the request's authorization header. If not provided, the request is sent without an authorization header.</param>
        /// <returns>An <see cref="ApiResponseModel"/> containing the response from the API, including status code and message.</returns>
        /// <remarks>
        /// This method constructs a DELETE request with the specified endpoint. If a JWT token is provided, it is added to the request's authorization header. The method captures the response from the API and deserializes it into an <see cref="ApiResponseModel"/>.
        /// In case of any exception, the method logs the error and returns an <see cref="ApiResponseModel"/> with a status code of 500 and the exception message.
        /// </remarks>
        public Task<ApiResponseModel> DeleteAsync(string endpoint, string jwtToken = null);
    }

    public class ApiHelper : IApiHelper
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        public ApiHelper(HttpClient httpClient, ILogger<ApiHelper> logger, IConfiguration configuration)
        {
            //var clientHandler = new HttpClientHandler
            //{
            //    ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            //};
            //_httpClient = new HttpClient(clientHandler);
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
           
        }

        public async Task<ApiResponseModel> PostAsync(string endpoint, string body, string jwtToken = null)
        {
            //_url = _url + endpoint;
            if (body == null)
                body = string.Empty;

            try
            {
                string baseAddress = _configuration.GetSection("WebApiBaseUrl").Value;
                if (_httpClient.BaseAddress == null)
                {
                    _httpClient.BaseAddress = new Uri(baseAddress);
                }

                _logger.LogInformation($"[DEBUGGER:] API Base Address: {_httpClient.BaseAddress}");
                _logger.LogInformation($"[DEBUGGER:] API Endpoint: {endpoint}");
                _logger.LogInformation($"[DEBUGGER:] Full URL: {_httpClient.BaseAddress}{endpoint}");

                if (jwtToken != null)
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
                var contentData = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.PostAsync(endpoint, contentData);
                string output = await response.Content.ReadAsStringAsync();

                // DIAGNOSTIC: Log raw API response
                _logger.LogInformation($"[DEBUGGER:] API Response Status: {response.StatusCode}");
                _logger.LogInformation($"[DEBUGGER:] API Response Content-Type: {response.Content.Headers.ContentType}");
                _logger.LogInformation($"[DEBUGGER:] API Response Body (first 500 chars): {(output.Length > 500 ? output.Substring(0, 500) : output)}");

                _logger.LogInformation($"[DEBUGGER:] Attempting to deserialize response as ApiResponseModel");
                var deserializedResponse = JsonConvert.DeserializeObject<ApiResponseModel>(output);

                if (deserializedResponse == null)
                {
                    _logger.LogError($"[DEBUGGER:] CRITICAL - Deserialization returned NULL! Response was not valid JSON.");
                    _logger.LogError($"[DEBUGGER:] HTTP Status: {response.StatusCode}");
                    _logger.LogError($"[DEBUGGER:] Raw output: {output}");

                    return new ApiResponseModel
                    {
                        Code = (int)response.StatusCode,
                        Message = $"API returned invalid response (HTTP {(int)response.StatusCode}). Expected JSON, received: {response.Content.Headers.ContentType}"
                    };
                }

                _logger.LogInformation($"[DEBUGGER:] Deserialization successful");
                return deserializedResponse;
            }
            catch (Exception ex)
            {
                ApiResponseModel apiResponse = new ApiResponseModel
                {
                    Message = ex.Message,
                    Code = (int)HttpStatusCode.InternalServerError
                };
                _logger.LogError($"ApiHelper - {ex.Message}");
                return apiResponse;
            }
        }

        public async Task<ApiResponseModel> PostFormDataAsync(MultipartFormDataContent input, string endpoint, string jwtToken = null)
        {
            ApiResponseModel model;

            try
            {
                //StringContent data = new StringContent("");
                //if (input != null)
                //{
                // var json = JsonConvert.SerializeObject(input);
                // data = new StringContent(json, Encoding.UTF8, "application/json");
                //}

                var url = $"{_configuration.GetSection("WebApiBaseUrl").Value}/{endpoint}";

                using var httpClientHandler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };

                using var client = new HttpClient(httpClientHandler)
                {
                    Timeout = TimeSpan.FromMinutes(30)
                };

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

                var response = await client.PostAsync(url, input);
                var responseContent = await response.Content.ReadAsStringAsync();

                model = JsonConvert.DeserializeObject<ApiResponseModel>(responseContent);
                model.Code = (int)response.StatusCode;

                return model;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error calling endpoint: {endpoint}. Error Description: {ex.Message}");
                throw ex;
            }
        }

        public async Task<ApiResponseModel> GetAsync(string endpoint, string jwtToken = null)
        {
            try
            {
                string baseAddress = _configuration.GetSection("WebApiBaseUrl").Value;
                //_httpClient.Timeout = TimeSpan.FromMinutes(30);
                if (_httpClient.BaseAddress == null)
                {
                    _httpClient.BaseAddress = new Uri(baseAddress);
                }
                if (jwtToken != null)
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
                HttpResponseMessage response = await _httpClient.GetAsync(endpoint);
                string output = await response.Content.ReadAsStringAsync();

                var deserializedResponse = JsonConvert.DeserializeObject<ApiResponseModel>(output);
                if (deserializedResponse == null)
                {
                    _logger.LogError($"[DEBUGGER:] GetAsync deserialization returned NULL for endpoint: {endpoint}");
                    return new ApiResponseModel
                    {
                        Code = (int)response.StatusCode,
                        Message = $"API returned invalid response (HTTP {(int)response.StatusCode})"
                    };
                }
                return deserializedResponse;
            }
            catch (Exception ex)
            {
                ApiResponseModel apiResponse = new ApiResponseModel
                {
                    Message = ex.Message,
                    Code = (int)HttpStatusCode.InternalServerError
                };
                _logger.LogError($"ApiHelper - GetMessageAsync {ex}");
                return apiResponse;
            }
        }

        public async Task<ApiResponseModel> DeleteAsync(string endpoint, string jwtToken = null)
        {
            try
            {
                string baseAddress = _configuration.GetSection("WebApiBaseUrl").Value;
                if (_httpClient.BaseAddress == null)
                {
                    _httpClient.BaseAddress = new Uri(baseAddress);
                }
                if (jwtToken != null)
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
                HttpResponseMessage response = await _httpClient.DeleteAsync(endpoint);
                string output = await response.Content.ReadAsStringAsync();

                var deserializedResponse = JsonConvert.DeserializeObject<ApiResponseModel>(output);
                if (deserializedResponse == null)
                {
                    _logger.LogError($"[DEBUGGER:] DeleteAsync deserialization returned NULL for endpoint: {endpoint}");
                    return new ApiResponseModel
                    {
                        Code = (int)response.StatusCode,
                        Message = $"API returned invalid response (HTTP {(int)response.StatusCode})"
                    };
                }
                return deserializedResponse;
            }
            catch (Exception ex)
            {
                ApiResponseModel apiResponse = new ApiResponseModel
                {
                    Message = ex.Message,
                    Code = (int)HttpStatusCode.InternalServerError
                };
                _logger.LogError($"ApiHelper - DeleteMessageAsync {ex.Message}");
                return apiResponse;
            }
        }

    }
}
