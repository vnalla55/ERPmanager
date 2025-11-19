---
name: quickbooks-integration-patterns
version: 1.0.0
category: integration/external-api
tags: [quickbooks, oauth2, api-integration, sync-patterns, webhooks, rate-limiting]
description: Comprehensive QuickBooks Online API integration patterns for SoloManager including OAuth 2.0 authentication, entity mapping, sync strategies, error handling, rate limiting, and webhook integration. Use when implementing QuickBooks integrations, troubleshooting sync issues, or optimizing API performance.
author: Stephen Baltazar
last_updated: 2025-11-18
applies_to: SoloManager QuickBooks Online Integration
related_agents: [api-resilience-specialist, dotnet-async-specialist]
related_skills: [api-integration-resilience, dotnet-performance-patterns]
---

# QuickBooks Integration Patterns for SoloManager

## Overview
Comprehensive patterns and best practices for integrating SoloManager with QuickBooks Online API, including authentication, entity synchronization, error handling, and real-time updates.

## When to Use This Skill
- Implementing QuickBooks Online OAuth 2.0 authentication
- Syncing invoices, customers, payments, or items between systems
- Troubleshooting QuickBooks API integration issues
- Implementing webhook handlers for real-time updates
- Optimizing QuickBooks API performance and rate limiting
- Handling QuickBooks-specific error codes and validation

## QuickBooks Online API Architecture

### API Endpoints
```
Base URL: https://quickbooks.api.intuit.com/v3/company/{realmId}
OAuth: https://appcenter.intuit.com/connect/oauth2
Discovery: https://developer.api.intuit.com/.well-known/openid_configuration
```

### Authentication Flow
```
1. Authorization Code Flow (OAuth 2.0)
   ↓
2. User redirects to Intuit Authorization URL
   ↓
3. User grants permission → Authorization code returned
   ↓
4. Exchange code for access token + refresh token
   ↓
5. Access token (expires in 1 hour) + Refresh token (expires in 100 days)
   ↓
6. Refresh access token before expiry using refresh token
```

## 1. OAuth 2.0 Authentication Implementation

### Configuration (appsettings.json)
```json
{
  "QuickBooks": {
    "ClientId": "YOUR_CLIENT_ID",
    "ClientSecret": "YOUR_CLIENT_SECRET",
    "RedirectUri": "https://yourdomain.com/quickbooks/callback",
    "Environment": "Production",
    "AuthorizationUrl": "https://appcenter.intuit.com/connect/oauth2",
    "TokenEndpoint": "https://oauth.platform.intuit.com/oauth2/v1/tokens/bearer",
    "RevokeEndpoint": "https://developer.api.intuit.com/v2/oauth2/tokens/revoke",
    "Scopes": "com.intuit.quickbooks.accounting openid profile email phone address"
  }
}
```

### OAuth Service Implementation

```csharp
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Rogue.API.Services.QuickBooks
{
    public interface IQuickBooksOAuthService
    {
        string GetAuthorizationUrl(string state);
        Task<QuickBooksTokenResponse> ExchangeCodeForTokenAsync(string code, string realmId);
        Task<QuickBooksTokenResponse> RefreshAccessTokenAsync(string refreshToken);
        Task RevokeTokenAsync(string token);
        Task<bool> ValidateTokenAsync(string accessToken, string realmId);
    }

    public class QuickBooksOAuthService : IQuickBooksOAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly QuickBooksConfiguration _config;
        private readonly ILogger<QuickBooksOAuthService> _logger;

        public QuickBooksOAuthService(
            HttpClient httpClient,
            IOptions<QuickBooksConfiguration> config,
            ILogger<QuickBooksOAuthService> logger)
        {
            _httpClient = httpClient;
            _config = config.Value;
            _logger = logger;
        }

        public string GetAuthorizationUrl(string state)
        {
            var queryParams = new Dictionary<string, string>
            {
                { "client_id", _config.ClientId },
                { "response_type", "code" },
                { "scope", _config.Scopes },
                { "redirect_uri", _config.RedirectUri },
                { "state", state }
            };

            var query = string.Join("&", queryParams.Select(kvp =>
                $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));

            return $"{_config.AuthorizationUrl}?{query}";
        }

        public async Task<QuickBooksTokenResponse> ExchangeCodeForTokenAsync(
            string code,
            string realmId)
        {
            var requestContent = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "authorization_code" },
                { "code", code },
                { "redirect_uri", _config.RedirectUri }
            });

            // Basic authentication header
            var credentials = Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes($"{_config.ClientId}:{_config.ClientSecret}"));
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);

            var response = await _httpClient.PostAsync(_config.TokenEndpoint, requestContent);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonConvert.DeserializeObject<QuickBooksTokenResponse>(responseContent);

            // Store realm ID with token
            tokenResponse.RealmId = realmId;
            tokenResponse.ExpiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
            tokenResponse.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(100);

            _logger.LogInformation(
                "Successfully exchanged authorization code for tokens. RealmId: {RealmId}",
                realmId);

            return tokenResponse;
        }

        public async Task<QuickBooksTokenResponse> RefreshAccessTokenAsync(string refreshToken)
        {
            var requestContent = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "refresh_token", refreshToken }
            });

            var credentials = Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes($"{_config.ClientId}:{_config.ClientSecret}"));
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);

            var response = await _httpClient.PostAsync(_config.TokenEndpoint, requestContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to refresh access token: {Error}", errorContent);
                throw new QuickBooksAuthenticationException("Failed to refresh access token", errorContent);
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonConvert.DeserializeObject<QuickBooksTokenResponse>(responseContent);

            tokenResponse.ExpiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
            tokenResponse.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(100);

            _logger.LogInformation("Successfully refreshed access token");

            return tokenResponse;
        }

        public async Task RevokeTokenAsync(string token)
        {
            var requestContent = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "token", token }
            });

            var credentials = Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes($"{_config.ClientId}:{_config.ClientSecret}"));
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);

            var response = await _httpClient.PostAsync(_config.RevokeEndpoint, requestContent);
            response.EnsureSuccessStatusCode();

            _logger.LogInformation("Successfully revoked token");
        }

        public async Task<bool> ValidateTokenAsync(string accessToken, string realmId)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await _httpClient.GetAsync(
                    $"https://quickbooks.api.intuit.com/v3/company/{realmId}/companyinfo/{realmId}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token validation failed");
                return false;
            }
        }
    }

    public class QuickBooksTokenResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonProperty("x_refresh_token_expires_in")]
        public int RefreshTokenExpiresIn { get; set; }

        public string RealmId { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime RefreshTokenExpiresAt { get; set; }
    }

    public class QuickBooksAuthenticationException : Exception
    {
        public string ErrorDetails { get; }

        public QuickBooksAuthenticationException(string message, string errorDetails)
            : base(message)
        {
            ErrorDetails = errorDetails;
        }
    }
}
```

## 2. Entity Mapping Patterns

### Invoice Entity Mapping

```csharp
using Intuit.Ipp.Data;
using System.Linq;

namespace Rogue.API.Services.QuickBooks.Mappers
{
    public interface IQuickBooksInvoiceMapper
    {
        Invoice MapToQuickBooks(SoloManagerInvoice soloInvoice);
        SoloManagerInvoice MapFromQuickBooks(Invoice qbInvoice);
        void UpdateSoloManagerInvoice(SoloManagerInvoice soloInvoice, Invoice qbInvoice);
    }

    public class QuickBooksInvoiceMapper : IQuickBooksInvoiceMapper
    {
        private readonly IQuickBooksCustomerMapper _customerMapper;
        private readonly IQuickBooksItemMapper _itemMapper;

        public QuickBooksInvoiceMapper(
            IQuickBooksCustomerMapper customerMapper,
            IQuickBooksItemMapper itemMapper)
        {
            _customerMapper = customerMapper;
            _itemMapper = itemMapper;
        }

        public Invoice MapToQuickBooks(SoloManagerInvoice soloInvoice)
        {
            var qbInvoice = new Invoice
            {
                // Header information
                DocNumber = soloInvoice.InvoiceNumber,
                TxnDate = soloInvoice.InvoiceDate,
                TxnDateSpecified = true,
                DueDate = soloInvoice.DueDate,
                DueDateSpecified = true,

                // Customer reference
                CustomerRef = new ReferenceType
                {
                    Value = soloInvoice.QuickBooksCustomerId,
                    name = soloInvoice.CustomerName
                },

                // Line items
                Line = soloInvoice.LineItems.Select(li => new Line
                {
                    DetailType = LineDetailTypeEnum.SalesItemLineDetail,
                    DetailTypeSpecified = true,
                    Amount = li.Amount,
                    AmountSpecified = true,
                    Description = li.Description,

                    SalesItemLineDetail = new SalesItemLineDetail
                    {
                        ItemRef = new ReferenceType
                        {
                            Value = li.QuickBooksItemId,
                            name = li.ItemName
                        },
                        Qty = li.Quantity,
                        QtySpecified = true,
                        UnitPrice = li.UnitPrice,
                        UnitPriceSpecified = true,
                        TaxCodeRef = li.IsTaxable
                            ? new ReferenceType { Value = "TAX" }
                            : new ReferenceType { Value = "NON" }
                    }
                }).ToArray(),

                // Custom fields for SoloManager reference
                CustomField = new CustomField[]
                {
                    new CustomField
                    {
                        DefinitionId = "1", // SoloManager Invoice ID
                        Type = CustomFieldTypeEnum.StringType,
                        TypeSpecified = true,
                        StringValue = soloInvoice.Id.ToString()
                    },
                    new CustomField
                    {
                        DefinitionId = "2", // Project Number
                        Type = CustomFieldTypeEnum.StringType,
                        TypeSpecified = true,
                        StringValue = soloInvoice.ProjectNumber
                    }
                }
            };

            return qbInvoice;
        }

        public SoloManagerInvoice MapFromQuickBooks(Invoice qbInvoice)
        {
            var soloInvoice = new SoloManagerInvoice
            {
                QuickBooksInvoiceId = qbInvoice.Id,
                QuickBooksSyncToken = qbInvoice.SyncToken,
                InvoiceNumber = qbInvoice.DocNumber,
                InvoiceDate = qbInvoice.TxnDate,
                DueDate = qbInvoice.DueDate,
                QuickBooksCustomerId = qbInvoice.CustomerRef.Value,
                CustomerName = qbInvoice.CustomerRef.name,
                TotalAmount = qbInvoice.TotalAmt,
                Balance = qbInvoice.Balance,
                Status = MapInvoiceStatus(qbInvoice),

                LineItems = qbInvoice.Line
                    .Where(l => l.DetailType == LineDetailTypeEnum.SalesItemLineDetail)
                    .Select(l => new SoloManagerInvoiceLineItem
                    {
                        QuickBooksItemId = l.SalesItemLineDetail.ItemRef.Value,
                        ItemName = l.SalesItemLineDetail.ItemRef.name,
                        Description = l.Description,
                        Quantity = l.SalesItemLineDetail.Qty,
                        UnitPrice = l.SalesItemLineDetail.UnitPrice,
                        Amount = l.Amount,
                        IsTaxable = l.SalesItemLineDetail.TaxCodeRef?.Value == "TAX"
                    }).ToList(),

                LastSyncedAt = DateTime.UtcNow
            };

            // Extract custom fields
            var customFields = qbInvoice.CustomField;
            if (customFields != null)
            {
                var soloIdField = customFields.FirstOrDefault(cf => cf.DefinitionId == "1");
                if (soloIdField != null && Guid.TryParse(soloIdField.StringValue, out var soloId))
                {
                    soloInvoice.Id = soloId;
                }

                var projectField = customFields.FirstOrDefault(cf => cf.DefinitionId == "2");
                if (projectField != null)
                {
                    soloInvoice.ProjectNumber = projectField.StringValue;
                }
            }

            return soloInvoice;
        }

        public void UpdateSoloManagerInvoice(SoloManagerInvoice soloInvoice, Invoice qbInvoice)
        {
            soloInvoice.QuickBooksInvoiceId = qbInvoice.Id;
            soloInvoice.QuickBooksSyncToken = qbInvoice.SyncToken;
            soloInvoice.TotalAmount = qbInvoice.TotalAmt;
            soloInvoice.Balance = qbInvoice.Balance;
            soloInvoice.Status = MapInvoiceStatus(qbInvoice);
            soloInvoice.LastSyncedAt = DateTime.UtcNow;
        }

        private string MapInvoiceStatus(Invoice qbInvoice)
        {
            if (qbInvoice.Balance == 0)
                return "Paid";
            else if (qbInvoice.DueDate < DateTime.Today)
                return "Overdue";
            else
                return "Open";
        }
    }
}
```

## 3. Synchronization Strategies

### Full Sync Pattern (Initial Setup)

```csharp
namespace Rogue.API.Services.QuickBooks.Sync
{
    public interface IQuickBooksFullSyncService
    {
        Task<FullSyncResult> PerformFullSyncAsync(string realmId, CancellationToken cancellationToken);
    }

    public class QuickBooksFullSyncService : IQuickBooksFullSyncService
    {
        private readonly IQuickBooksApiClient _apiClient;
        private readonly IInvoiceRepo _invoiceRepo;
        private readonly ICustomerRepo _customerRepo;
        private readonly ILogger<QuickBooksFullSyncService> _logger;
        private const int BATCH_SIZE = 1000;

        public QuickBooksFullSyncService(
            IQuickBooksApiClient apiClient,
            IInvoiceRepo invoiceRepo,
            ICustomerRepo customerRepo,
            ILogger<QuickBooksFullSyncService> logger)
        {
            _apiClient = apiClient;
            _invoiceRepo = invoiceRepo;
            _customerRepo = customerRepo;
            _logger = logger;
        }

        public async Task<FullSyncResult> PerformFullSyncAsync(
            string realmId,
            CancellationToken cancellationToken)
        {
            var result = new FullSyncResult
            {
                StartTime = DateTime.UtcNow
            };

            try
            {
                // Step 1: Sync Customers (required before invoices)
                _logger.LogInformation("Starting full customer sync for realm {RealmId}", realmId);
                result.CustomersProcessed = await SyncAllCustomersAsync(realmId, cancellationToken);

                // Step 2: Sync Items
                _logger.LogInformation("Starting full item sync for realm {RealmId}", realmId);
                result.ItemsProcessed = await SyncAllItemsAsync(realmId, cancellationToken);

                // Step 3: Sync Invoices
                _logger.LogInformation("Starting full invoice sync for realm {RealmId}", realmId);
                result.InvoicesProcessed = await SyncAllInvoicesAsync(realmId, cancellationToken);

                // Step 4: Sync Payments
                _logger.LogInformation("Starting full payment sync for realm {RealmId}", realmId);
                result.PaymentsProcessed = await SyncAllPaymentsAsync(realmId, cancellationToken);

                result.Success = true;
                result.EndTime = DateTime.UtcNow;

                _logger.LogInformation(
                    "Full sync completed successfully. Duration: {Duration}s, " +
                    "Customers: {Customers}, Items: {Items}, Invoices: {Invoices}, Payments: {Payments}",
                    (result.EndTime - result.StartTime).TotalSeconds,
                    result.CustomersProcessed,
                    result.ItemsProcessed,
                    result.InvoicesProcessed,
                    result.PaymentsProcessed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Full sync failed for realm {RealmId}", realmId);
                result.Success = false;
                result.ErrorMessage = ex.Message;
                result.EndTime = DateTime.UtcNow;
            }

            return result;
        }

        private async Task<int> SyncAllInvoicesAsync(string realmId, CancellationToken cancellationToken)
        {
            var totalProcessed = 0;
            var startPosition = 1;

            while (!cancellationToken.IsCancellationRequested)
            {
                // Query invoices in batches
                var query = $"SELECT * FROM Invoice STARTPOSITION {startPosition} MAXRESULTS {BATCH_SIZE}";
                var invoices = await _apiClient.QueryAsync<Invoice>(realmId, query);

                if (invoices == null || !invoices.Any())
                    break;

                // Process batch
                foreach (var qbInvoice in invoices)
                {
                    try
                    {
                        await ProcessInvoiceAsync(qbInvoice);
                        totalProcessed++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to process invoice {InvoiceId}", qbInvoice.Id);
                    }
                }

                // Check if more results
                if (invoices.Count < BATCH_SIZE)
                    break;

                startPosition += BATCH_SIZE;

                // Rate limiting: QuickBooks allows 500 requests per minute
                await Task.Delay(120, cancellationToken); // ~120ms between requests = ~500/min
            }

            return totalProcessed;
        }

        private async Task ProcessInvoiceAsync(Invoice qbInvoice)
        {
            // Check if invoice already exists
            var existingInvoice = await _invoiceRepo.GetByQuickBooksIdAsync(qbInvoice.Id);

            if (existingInvoice == null)
            {
                // Create new invoice
                var newInvoice = _invoiceMapper.MapFromQuickBooks(qbInvoice);
                await _invoiceRepo.AddAsync(newInvoice);
            }
            else
            {
                // Update existing invoice if QuickBooks version is newer
                if (int.Parse(qbInvoice.SyncToken) > int.Parse(existingInvoice.QuickBooksSyncToken))
                {
                    _invoiceMapper.UpdateSoloManagerInvoice(existingInvoice, qbInvoice);
                    await _invoiceRepo.UpdateAsync(existingInvoice);
                }
            }
        }

        // Similar methods for SyncAllCustomersAsync, SyncAllItemsAsync, SyncAllPaymentsAsync
    }

    public class FullSyncResult
    {
        public bool Success { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int CustomersProcessed { get; set; }
        public int ItemsProcessed { get; set; }
        public int InvoicesProcessed { get; set; }
        public int PaymentsProcessed { get; set; }
        public string ErrorMessage { get; set; }
    }
}
```

### Incremental Sync Pattern (Delta Changes)

```csharp
namespace Rogue.API.Services.QuickBooks.Sync
{
    public interface IQuickBooksIncrementalSyncService
    {
        Task<IncrementalSyncResult> SyncChangesSinceAsync(
            string realmId,
            DateTime lastSyncTime,
            CancellationToken cancellationToken);
    }

    public class QuickBooksIncrementalSyncService : IQuickBooksIncrementalSyncService
    {
        private readonly IQuickBooksApiClient _apiClient;
        private readonly IInvoiceRepo _invoiceRepo;
        private readonly ILogger<QuickBooksIncrementalSyncService> _logger;

        public async Task<IncrementalSyncResult> SyncChangesSinceAsync(
            string realmId,
            DateTime lastSyncTime,
            CancellationToken cancellationToken)
        {
            var result = new IncrementalSyncResult
            {
                StartTime = DateTime.UtcNow,
                LastSyncTime = lastSyncTime
            };

            try
            {
                // QuickBooks Change Data Capture (CDC) query
                var query = $"SELECT * FROM Invoice WHERE " +
                           $"Metadata.LastUpdatedTime > '{lastSyncTime:yyyy-MM-ddTHH:mm:sszzz}'";

                var changedInvoices = await _apiClient.QueryAsync<Invoice>(realmId, query);

                foreach (var qbInvoice in changedInvoices)
                {
                    try
                    {
                        await ProcessChangedInvoiceAsync(qbInvoice);
                        result.InvoicesProcessed++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to process changed invoice {InvoiceId}", qbInvoice.Id);
                        result.ErrorCount++;
                    }
                }

                result.Success = true;
                result.EndTime = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Incremental sync failed");
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        private async Task ProcessChangedInvoiceAsync(Invoice qbInvoice)
        {
            var existingInvoice = await _invoiceRepo.GetByQuickBooksIdAsync(qbInvoice.Id);

            if (existingInvoice == null)
            {
                // New invoice created in QuickBooks
                var newInvoice = _invoiceMapper.MapFromQuickBooks(qbInvoice);
                await _invoiceRepo.AddAsync(newInvoice);
                _logger.LogInformation("Created new invoice from QuickBooks: {InvoiceId}", qbInvoice.Id);
            }
            else
            {
                // Invoice updated in QuickBooks
                if (int.Parse(qbInvoice.SyncToken) > int.Parse(existingInvoice.QuickBooksSyncToken))
                {
                    _invoiceMapper.UpdateSoloManagerInvoice(existingInvoice, qbInvoice);
                    await _invoiceRepo.UpdateAsync(existingInvoice);
                    _logger.LogInformation("Updated invoice from QuickBooks: {InvoiceId}", qbInvoice.Id);
                }
            }
        }
    }

    public class IncrementalSyncResult
    {
        public bool Success { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime LastSyncTime { get; set; }
        public int InvoicesProcessed { get; set; }
        public int ErrorCount { get; set; }
        public string ErrorMessage { get; set; }
    }
}
```

## 4. Error Handling and Retry Logic

### QuickBooks-Specific Error Codes

```csharp
namespace Rogue.API.Services.QuickBooks.ErrorHandling
{
    public static class QuickBooksErrorCodes
    {
        // Authentication errors
        public const string AUTH_EXPIRED = "003200";
        public const string AUTH_INVALID = "003100";
        public const string AUTH_INSUFFICIENT_PERMISSIONS = "005110";

        // Validation errors
        public const string VALIDATION_ERROR = "004001";
        public const string DUPLICATE_DOC_NUMBER = "006240";
        public const string STALE_OBJECT = "005010"; // SyncToken mismatch

        // Rate limiting
        public const string THROTTLE_LIMIT = "429";

        // Business logic errors
        public const string REQUIRED_FIELD_MISSING = "004005";
        public const string INVALID_REFERENCE = "004007";
        public const string INACTIVE_CUSTOMER = "004012";
    }

    public class QuickBooksErrorHandler
    {
        private readonly ILogger<QuickBooksErrorHandler> _logger;
        private readonly IQuickBooksOAuthService _oauthService;

        public async Task<T> HandleErrorAsync<T>(
            Func<Task<T>> operation,
            string operationName,
            int maxRetries = 3)
        {
            var retryCount = 0;

            while (retryCount < maxRetries)
            {
                try
                {
                    return await operation();
                }
                catch (QuickBooksApiException qbEx)
                {
                    var errorCode = qbEx.ErrorCode;

                    // Handle specific error codes
                    if (errorCode == QuickBooksErrorCodes.AUTH_EXPIRED)
                    {
                        _logger.LogWarning("Access token expired, refreshing...");
                        await _oauthService.RefreshAccessTokenAsync(/* refreshToken */);
                        retryCount++;
                        continue;
                    }
                    else if (errorCode == QuickBooksErrorCodes.STALE_OBJECT)
                    {
                        _logger.LogWarning("Stale object detected, re-querying latest version...");
                        // Re-query to get latest SyncToken
                        retryCount++;
                        continue;
                    }
                    else if (errorCode == QuickBooksErrorCodes.THROTTLE_LIMIT)
                    {
                        var retryAfter = qbEx.RetryAfterSeconds ?? 60;
                        _logger.LogWarning("Rate limit hit, waiting {Seconds}s", retryAfter);
                        await Task.Delay(TimeSpan.FromSeconds(retryAfter));
                        retryCount++;
                        continue;
                    }
                    else if (errorCode == QuickBooksErrorCodes.DUPLICATE_DOC_NUMBER)
                    {
                        _logger.LogError("Duplicate document number: {Message}", qbEx.Message);
                        throw; // Don't retry, needs user intervention
                    }
                    else
                    {
                        _logger.LogError(qbEx, "QuickBooks API error: {Code} - {Message}",
                            errorCode, qbEx.Message);
                        throw;
                    }
                }
                catch (HttpRequestException httpEx)
                {
                    _logger.LogError(httpEx, "HTTP error during {Operation}", operationName);

                    if (retryCount < maxRetries - 1)
                    {
                        var delay = TimeSpan.FromSeconds(Math.Pow(2, retryCount)); // Exponential backoff
                        await Task.Delay(delay);
                        retryCount++;
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            throw new InvalidOperationException($"Operation {operationName} failed after {maxRetries} retries");
        }
    }

    public class QuickBooksApiException : Exception
    {
        public string ErrorCode { get; set; }
        public int? RetryAfterSeconds { get; set; }
        public string Detail { get; set; }

        public QuickBooksApiException(string message, string errorCode, string detail = null)
            : base(message)
        {
            ErrorCode = errorCode;
            Detail = detail;
        }
    }
}
```

## 5. Webhook Integration for Real-Time Updates

### Webhook Configuration

```csharp
namespace Rogue.API.Services.QuickBooks.Webhooks
{
    public interface IQuickBooksWebhookHandler
    {
        Task<bool> ValidateWebhookSignatureAsync(string payload, string signature);
        Task ProcessWebhookAsync(QuickBooksWebhookPayload payload);
    }

    public class QuickBooksWebhookHandler : IQuickBooksWebhookHandler
    {
        private readonly IQuickBooksConfiguration _config;
        private readonly IQuickBooksIncrementalSyncService _syncService;
        private readonly ILogger<QuickBooksWebhookHandler> _logger;

        public async Task<bool> ValidateWebhookSignatureAsync(string payload, string signature)
        {
            // QuickBooks uses HMAC-SHA256 for webhook signature
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_config.WebhookVerifierToken)))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
                var computedSignature = Convert.ToBase64String(hash);

                return signature == computedSignature;
            }
        }

        public async Task ProcessWebhookAsync(QuickBooksWebhookPayload payload)
        {
            foreach (var eventNotification in payload.EventNotifications)
            {
                var realmId = eventNotification.RealmId;

                foreach (var dataChangeEvent in eventNotification.DataChangeEvent.Entities)
                {
                    try
                    {
                        await ProcessEntityChangeAsync(
                            realmId,
                            dataChangeEvent.Name,
                            dataChangeEvent.Id,
                            dataChangeEvent.Operation);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Failed to process webhook for entity {EntityType} {EntityId}",
                            dataChangeEvent.Name, dataChangeEvent.Id);
                    }
                }
            }
        }

        private async Task ProcessEntityChangeAsync(
            string realmId,
            string entityType,
            string entityId,
            string operation)
        {
            _logger.LogInformation(
                "Processing {Operation} for {EntityType} {EntityId} in realm {RealmId}",
                operation, entityType, entityId, realmId);

            if (entityType == "Invoice")
            {
                if (operation == "Create" || operation == "Update")
                {
                    // Fetch latest version from QuickBooks
                    var invoice = await _apiClient.GetInvoiceAsync(realmId, entityId);
                    await ProcessChangedInvoiceAsync(invoice);
                }
                else if (operation == "Delete")
                {
                    // Mark invoice as deleted/void in SoloManager
                    await _invoiceRepo.MarkAsDeletedAsync(entityId);
                }
            }
            // Handle other entity types (Customer, Payment, etc.)
        }
    }

    public class QuickBooksWebhookPayload
    {
        public List<EventNotification> EventNotifications { get; set; }
    }

    public class EventNotification
    {
        public string RealmId { get; set; }
        public DataChangeEvent DataChangeEvent { get; set; }
    }

    public class DataChangeEvent
    {
        public List<Entity> Entities { get; set; }
    }

    public class Entity
    {
        public string Name { get; set; } // "Invoice", "Customer", etc.
        public string Id { get; set; }
        public string Operation { get; set; } // "Create", "Update", "Delete", "Void"
        public DateTime LastUpdated { get; set; }
    }
}
```

### Webhook Controller

```csharp
namespace Rogue.API.Controllers
{
    [ApiController]
    [Route("api/quickbooks/webhooks")]
    public class QuickBooksWebhookController : ControllerBase
    {
        private readonly IQuickBooksWebhookHandler _webhookHandler;
        private readonly ILogger<QuickBooksWebhookController> _logger;

        public QuickBooksWebhookController(
            IQuickBooksWebhookHandler webhookHandler,
            ILogger<QuickBooksWebhookController> logger)
        {
            _webhookHandler = webhookHandler;
            _logger = logger;
        }

        [HttpPost]
        [AllowAnonymous] // QuickBooks doesn't send authentication headers
        public async Task<IActionResult> ReceiveWebhook()
        {
            try
            {
                // Read raw payload
                using (var reader = new StreamReader(Request.Body))
                {
                    var payload = await reader.ReadToEndAsync();

                    // Validate signature
                    var signature = Request.Headers["intuit-signature"].FirstOrDefault();
                    if (string.IsNullOrEmpty(signature))
                    {
                        _logger.LogWarning("Webhook received without signature");
                        return Unauthorized();
                    }

                    var isValid = await _webhookHandler.ValidateWebhookSignatureAsync(payload, signature);
                    if (!isValid)
                    {
                        _logger.LogWarning("Webhook signature validation failed");
                        return Unauthorized();
                    }

                    // Process webhook
                    var webhookPayload = JsonConvert.DeserializeObject<QuickBooksWebhookPayload>(payload);
                    await _webhookHandler.ProcessWebhookAsync(webhookPayload);

                    return Ok();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing QuickBooks webhook");
                return StatusCode(500);
            }
        }
    }
}
```

## 6. Rate Limiting and Performance Optimization

### Rate Limiter Implementation

```csharp
using System.Collections.Concurrent;
using System.Threading;

namespace Rogue.API.Services.QuickBooks.RateLimiting
{
    public interface IQuickBooksRateLimiter
    {
        Task WaitForNextSlotAsync(CancellationToken cancellationToken = default);
    }

    public class QuickBooksRateLimiter : IQuickBooksRateLimiter
    {
        // QuickBooks limits: 500 requests per minute per realm
        private const int MAX_REQUESTS_PER_MINUTE = 500;
        private const int WINDOW_SIZE_MS = 60000; // 1 minute

        private readonly ConcurrentQueue<DateTime> _requestTimestamps = new();
        private readonly SemaphoreSlim _semaphore = new(1, 1);
        private readonly ILogger<QuickBooksRateLimiter> _logger;

        public QuickBooksRateLimiter(ILogger<QuickBooksRateLimiter> logger)
        {
            _logger = logger;
        }

        public async Task WaitForNextSlotAsync(CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);

            try
            {
                // Remove timestamps outside the current window
                var cutoffTime = DateTime.UtcNow.AddMilliseconds(-WINDOW_SIZE_MS);
                while (_requestTimestamps.TryPeek(out var oldestTimestamp) &&
                       oldestTimestamp < cutoffTime)
                {
                    _requestTimestamps.TryDequeue(out _);
                }

                // Check if we've hit the rate limit
                if (_requestTimestamps.Count >= MAX_REQUESTS_PER_MINUTE)
                {
                    // Calculate wait time
                    _requestTimestamps.TryPeek(out var oldestInWindow);
                    var waitTime = oldestInWindow.AddMilliseconds(WINDOW_SIZE_MS) - DateTime.UtcNow;

                    if (waitTime > TimeSpan.Zero)
                    {
                        _logger.LogWarning(
                            "Rate limit reached, waiting {WaitTimeMs}ms before next request",
                            waitTime.TotalMilliseconds);

                        await Task.Delay(waitTime, cancellationToken);
                    }
                }

                // Record this request
                _requestTimestamps.Enqueue(DateTime.UtcNow);
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
```

## 7. Idempotency for Safe Retries

### Idempotent Request Pattern

```csharp
namespace Rogue.API.Services.QuickBooks.Idempotency
{
    public interface IQuickBooksIdempotentService
    {
        Task<T> ExecuteIdempotentlyAsync<T>(
            string operationKey,
            Func<Task<T>> operation,
            TimeSpan cacheDuration);
    }

    public class QuickBooksIdempotentService : IQuickBooksIdempotentService
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<QuickBooksIdempotentService> _logger;

        public async Task<T> ExecuteIdempotentlyAsync<T>(
            string operationKey,
            Func<Task<T>> operation,
            TimeSpan cacheDuration)
        {
            // Check if operation already executed
            var cachedResult = await _cache.GetStringAsync(operationKey);
            if (cachedResult != null)
            {
                _logger.LogInformation("Returning cached result for operation {OperationKey}", operationKey);
                return JsonConvert.DeserializeObject<T>(cachedResult);
            }

            // Execute operation
            var result = await operation();

            // Cache result
            await _cache.SetStringAsync(
                operationKey,
                JsonConvert.SerializeObject(result),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = cacheDuration
                });

            return result;
        }
    }

    // Usage example
    public class QuickBooksInvoiceService
    {
        private readonly IQuickBooksIdempotentService _idempotentService;
        private readonly IQuickBooksApiClient _apiClient;

        public async Task<Invoice> CreateInvoiceAsync(SoloManagerInvoice invoice)
        {
            var operationKey = $"qb-create-invoice-{invoice.Id}";

            return await _idempotentService.ExecuteIdempotentlyAsync(
                operationKey,
                async () =>
                {
                    var qbInvoice = _mapper.MapToQuickBooks(invoice);
                    return await _apiClient.CreateInvoiceAsync(invoice.RealmId, qbInvoice);
                },
                cacheDuration: TimeSpan.FromHours(24));
        }
    }
}
```

## 8. Background Job Scheduling with Hangfire

### Recurring Sync Jobs

```csharp
namespace Rogue.API.Jobs.QuickBooks
{
    public class QuickBooksSyncJobs
    {
        private readonly IQuickBooksIncrementalSyncService _incrementalSync;
        private readonly IQuickBooksFullSyncService _fullSync;
        private readonly ILogger<QuickBooksSyncJobs> _logger;

        public QuickBooksSyncJobs(
            IQuickBooksIncrementalSyncService incrementalSync,
            IQuickBooksFullSyncService fullSync,
            ILogger<QuickBooksSyncJobs> logger)
        {
            _incrementalSync = incrementalSync;
            _fullSync = fullSync;
            _logger = logger;
        }

        [AutomaticRetry(Attempts = 3, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
        public async Task IncrementalSyncJob(string realmId)
        {
            _logger.LogInformation("Starting incremental sync job for realm {RealmId}", realmId);

            var lastSyncTime = await GetLastSyncTimeAsync(realmId);

            var result = await _incrementalSync.SyncChangesSinceAsync(
                realmId,
                lastSyncTime,
                CancellationToken.None);

            if (result.Success)
            {
                await UpdateLastSyncTimeAsync(realmId, result.EndTime);
                _logger.LogInformation(
                    "Incremental sync completed successfully. Processed {Count} invoices",
                    result.InvoicesProcessed);
            }
            else
            {
                _logger.LogError("Incremental sync failed: {Error}", result.ErrorMessage);
                throw new QuickBooksSyncException(result.ErrorMessage);
            }
        }

        [AutomaticRetry(Attempts = 1)] // Full sync is expensive, don't retry automatically
        public async Task FullSyncJob(string realmId)
        {
            _logger.LogInformation("Starting full sync job for realm {RealmId}", realmId);

            var result = await _fullSync.PerformFullSyncAsync(realmId, CancellationToken.None);

            if (!result.Success)
            {
                _logger.LogError("Full sync failed: {Error}", result.ErrorMessage);
                throw new QuickBooksSyncException(result.ErrorMessage);
            }
        }

        // Job registration in Startup.cs
        public static void RegisterRecurringJobs()
        {
            // Incremental sync every 15 minutes during business hours
            RecurringJob.AddOrUpdate<QuickBooksSyncJobs>(
                "quickbooks-incremental-sync",
                x => x.IncrementalSyncJob("realm-id-here"),
                "*/15 6-18 * * 1-5", // Every 15 min, 6am-6pm, Mon-Fri
                TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"));

            // Full sync every Sunday at 2 AM
            RecurringJob.AddOrUpdate<QuickBooksSyncJobs>(
                "quickbooks-full-sync",
                x => x.FullSyncJob("realm-id-here"),
                "0 2 * * 0", // 2 AM on Sundays
                TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"));
        }
    }

    public class QuickBooksSyncException : Exception
    {
        public QuickBooksSyncException(string message) : base(message) { }
    }
}
```

## Best Practices

### 1. Always Use SyncToken for Updates
```csharp
// ✅ CORRECT: Include SyncToken to prevent stale object errors
invoice.SyncToken = existingInvoice.SyncToken;
var updated = await _apiClient.UpdateInvoiceAsync(realmId, invoice);
```

### 2. Handle QuickBooks Field Limitations
```csharp
// ✅ CORRECT: Truncate descriptions to QB limits
lineItem.Description = description.Length > 4000
    ? description.Substring(0, 4000)
    : description;
```

### 3. Use Custom Fields for Cross-Reference
```csharp
// ✅ CORRECT: Store SoloManager IDs in custom fields
invoice.CustomField = new[]
{
    new CustomField
    {
        DefinitionId = "1",
        StringValue = soloManagerInvoiceId.ToString()
    }
};
```

### 4. Implement Circuit Breaker for API Calls
```csharp
// ✅ CORRECT: Use Polly circuit breaker (see api-integration-resilience skill)
var circuitBreaker = Policy
    .Handle<QuickBooksApiException>()
    .CircuitBreakerAsync(5, TimeSpan.FromMinutes(1));
```

### 5. Log All Sync Operations for Audit Trail
```csharp
// ✅ CORRECT: Comprehensive logging
_logger.LogInformation(
    "Synced invoice {InvoiceNumber} to QuickBooks. QB ID: {QBId}, SyncToken: {SyncToken}",
    invoice.InvoiceNumber,
    qbInvoice.Id,
    qbInvoice.SyncToken);
```

## Related Skills
- api-integration-resilience (Polly retry policies, circuit breakers)
- dotnet-performance-patterns (async/await best practices)
- hangfire-patterns (background job scheduling)

## References
- [QuickBooks Online API Documentation](https://developer.intuit.com/app/developer/qbo/docs/api/accounting/all-entities/invoice)
- [OAuth 2.0 for QuickBooks](https://developer.intuit.com/app/developer/qbo/docs/develop/authentication-and-authorization/oauth-2.0)
- [QuickBooks Webhooks Guide](https://developer.intuit.com/app/developer/qbo/docs/develop/webhooks/overview)
- [Rate Limits Documentation](https://developer.intuit.com/app/developer/qbo/docs/develop/troubleshooting/error-codes)

---

**Version:** 1.0.0
**Last Updated:** 2025-11-18
**Applies To:** SoloManager QuickBooks Online Integration
