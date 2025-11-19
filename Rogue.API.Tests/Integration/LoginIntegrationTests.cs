using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API.Data;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    /// <summary>
    /// Integration tests for login functionality
    /// Tests run against real database to verify login works after code/DB changes
    /// Run with: dotnet test --filter "Category=Integration"
    /// </summary>
    [Trait("Category", "Integration")]
    public class LoginIntegrationTests : IClassFixture<WebApplicationFactory<Startup>>
    {
        private readonly WebApplicationFactory<Startup> _factory;
        private readonly HttpClient _client;

        public LoginIntegrationTests(WebApplicationFactory<Startup> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact(DisplayName = "Login with valid credentials should return 200 and JWT token")]
        public async Task Login_ValidCredentials_ReturnsSuccessAndToken()
        {
            // Arrange
            var loginRequest = new
            {
                EmailId = "demo@savagegroupllc.com",
                Password = "Globalmgmt"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/login", content);

            // Debugging - output actual response
            var responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[DEBUG] Response Status: {response.StatusCode}");
            Console.WriteLine($"[DEBUG] Response Body: {responseString}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            // Verify response structure
            Assert.True(responseJson.TryGetProperty("code", out var code));
            Assert.Equal(200, code.GetInt32());

            Assert.True(responseJson.TryGetProperty("data", out var data));
            Assert.True(data.TryGetProperty("token", out var token));
            Assert.False(string.IsNullOrEmpty(token.GetString()));

            // Verify JWT token format (3 parts separated by dots)
            var tokenString = token.GetString();
            var parts = tokenString.Split('.');
            Assert.Equal(3, parts.Length);
        }

        [Fact(DisplayName = "Login with invalid password should return 401 or empty result")]
        public async Task Login_InvalidPassword_ReturnsUnauthorized()
        {
            // Arrange
            var loginRequest = new
            {
                EmailId = "demo@savagegroupllc.com",
                Password = "WrongPassword123"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/login", content);

            // Assert - Either returns 200 with error message or 401
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                // If 200, data should be null or empty
                if (responseJson.TryGetProperty("data", out var data))
                {
                    Assert.Equal(JsonValueKind.Null, data.ValueKind);
                }
            }
            else
            {
                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
        }

        [Fact(DisplayName = "Login with non-existent email should return error")]
        public async Task Login_NonExistentEmail_ReturnsError()
        {
            // Arrange
            var loginRequest = new
            {
                EmailId = "nonexistent@example.com",
                Password = "AnyPassword"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/login", content);

            // Assert
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            // Should return 200 with null data (user not found)
            if (responseJson.TryGetProperty("data", out var data))
            {
                Assert.Equal(JsonValueKind.Null, data.ValueKind);
            }
        }

        [Fact(DisplayName = "Login with whitespace in email should succeed (email trimming)")]
        public async Task Login_EmailWithWhitespace_SucceedsAfterTrimming()
        {
            // Arrange
            var loginRequest = new
            {
                EmailId = "  demo@savagegroupllc.com  ", // Extra whitespace
                Password = "Globalmgmt"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/login", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            Assert.True(responseJson.TryGetProperty("data", out var data));
            Assert.NotEqual(JsonValueKind.Null, data.ValueKind);
        }

        [Fact(DisplayName = "Login without email should return BadRequest")]
        public async Task Login_MissingEmail_ReturnsBadRequest()
        {
            // Arrange
            var loginRequest = new
            {
                EmailId = "",
                Password = "AnyPassword"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/login", content);

            // Assert
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            Assert.True(responseJson.TryGetProperty("code", out var code));
            Assert.Equal(400, code.GetInt32());
        }

        [Fact(DisplayName = "Database Users table should be accessible")]
        public async Task Database_UsersTable_IsAccessible()
        {
            // Arrange - Get DbContext from DI container
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

            // Act & Assert
            var canConnect = await dbContext.Database.CanConnectAsync();
            Assert.True(canConnect, "Should be able to connect to database");

            var usersExist = await dbContext.Users.AnyAsync();
            Assert.True(usersExist, "Users table should contain data");
        }

        [Fact(DisplayName = "Database Users table mapping should use 'Users' not 'User'")]
        public async Task Database_UsersTable_HasCorrectTableName()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

            // Act - This will throw if table name is wrong
            var exception = await Record.ExceptionAsync(async () =>
            {
                var count = await dbContext.Users.CountAsync();
            });

            // Assert
            Assert.Null(exception); // Should not throw "Invalid object name 'User'" error
        }
    }
}
