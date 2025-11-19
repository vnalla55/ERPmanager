using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Xunit.Abstractions;

namespace Rogue.API.Tests.Integration
{
    /// <summary>
    /// Diagnostic test to capture actual response from login endpoint
    /// </summary>
    [Trait("Category", "Integration")]
    public class LoginDiagnosticTest : IClassFixture<WebApplicationFactory<Startup>>
    {
        private readonly WebApplicationFactory<Startup> _factory;
        private readonly HttpClient _client;
        private readonly ITestOutputHelper _output;

        public LoginDiagnosticTest(WebApplicationFactory<Startup> factory, ITestOutputHelper output)
        {
            _factory = factory;
            _client = factory.CreateClient();
            _output = output;
        }

        [Fact(DisplayName = "DIAGNOSTIC: Capture full login response")]
        public async Task Diagnostic_CaptureFullLoginResponse()
        {
            // Arrange
            var loginRequest = new
            {
                EmailId = "demo@savagegroupllc.com",
                Password = "Globalmgmt"
            };

            var json = JsonSerializer.Serialize(loginRequest);
            _output.WriteLine($"[DIAGNOSTIC] Request JSON: {json}");

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            _output.WriteLine("[DIAGNOSTIC] Sending POST to /api/login");
            var response = await _client.PostAsync("/api/login", content);

            // Capture response details
            var statusCode = response.StatusCode;
            var responseBody = await response.Content.ReadAsStringAsync();

            _output.WriteLine($"[DIAGNOSTIC] Status Code: {statusCode} ({(int)statusCode})");
            _output.WriteLine($"[DIAGNOSTIC] Response Body: {responseBody}");
            _output.WriteLine($"[DIAGNOSTIC] Response Headers: {response.Headers}");

            // Try to parse response as JSON
            try
            {
                var responseJson = JsonSerializer.Deserialize<JsonElement>(responseBody);
                _output.WriteLine($"[DIAGNOSTIC] Parsed JSON successfully");

                if (responseJson.TryGetProperty("code", out var code))
                {
                    _output.WriteLine($"[DIAGNOSTIC] Response Code: {code.GetInt32()}");
                }

                if (responseJson.TryGetProperty("message", out var message))
                {
                    _output.WriteLine($"[DIAGNOSTIC] Response Message: {message.GetString()}");
                }

                if (responseJson.TryGetProperty("data", out var data))
                {
                    _output.WriteLine($"[DIAGNOSTIC] Response Data: {data}");
                }
            }
            catch (Exception ex)
            {
                _output.WriteLine($"[DIAGNOSTIC] Failed to parse JSON: {ex.Message}");
            }

            // Assert - We're just capturing info, so don't fail
            _output.WriteLine($"[DIAGNOSTIC] Test completed. Review output above.");
        }
    }
}
