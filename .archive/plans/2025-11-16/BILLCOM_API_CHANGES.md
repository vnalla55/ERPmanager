# Bill.com API V2 to V3 Migration Guide

**Date:** 2025-11-15
**Status:** Ready for Implementation
**Related:** BILLCOM_404_ANALYSIS.md

---

## Executive Summary

This document maps all V2 endpoints currently used in SoloManager to their V3 equivalents, documenting request/response changes, authentication differences, and code modification requirements.

---

## Authentication Changes

### V2 Authentication (OLD - DEPRECATED)

**Endpoint:** `POST /api/v2/Login.json`

**Request Format:**
```http
POST https://api-sandbox.bill.com/api/v2/Login.json
Content-Type: application/x-www-form-urlencoded

userName=user@example.com
password=password123
orgId=organization_id
devKey=developer_key
```

**Response:**
```json
{
  "response_status": 0,
  "response_message": "Success",
  "response_data": {
    "sessionId": "abc123xyz...",
    "userId": "user_id_value",
    "orgId": "org_id_value"
  }
}
```

**Issues:**
- Uses form-urlencoded (not JSON)
- Different base URL structure
- Legacy response format

### V3 Authentication (NEW - CURRENT)

**Endpoint:** `POST /v3/login`

**Request Format:**
```http
POST https://gateway.stage.bill.com/connect/v3/login
Content-Type: application/json

{
  "username": "user@example.com",
  "password": "password123",
  "organizationId": "organization_id",
  "devKey": "developer_key"
}
```

**Response:**
```json
{
  "id": "session_id_value",
  "userId": "user_id_value",
  "userName": "user@example.com",
  "organizationId": "org_id_value",
  "createdTime": "2025-11-15T12:00:00.000Z",
  "expirationTime": "2025-11-15T12:35:00.000Z"
}
```

**Key Differences:**
- ✅ JSON request body (not form-urlencoded)
- ✅ Property name changes: `userName` → `username`, `orgId` → `organizationId`
- ✅ Response includes `expirationTime` (35 minutes from creation)
- ✅ Session ID is in `id` field (not nested in `response_data.sessionId`)
- ✅ Cleaner base URL structure

**Code Changes Required:**
```csharp
// OLD (V2)
var payload = new Dictionary<string, string>
{
    { "userName", billDotComSetting.Username },
    { "password", billDotComSetting.Password },
    { "orgId", billDotComSetting.OrganizationId },
    { "devKey", billDotComSetting.DeveloperKey }
};
var content = new FormUrlEncodedContent(payload);

// NEW (V3)
var payload = new
{
    username = billDotComSetting.Username,
    password = billDotComSetting.Password,
    organizationId = billDotComSetting.OrganizationId,
    devKey = billDotComSetting.DeveloperKey
};
var jsonPayload = JsonConvert.SerializeObject(payload);
var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
```

---

## Session Management Changes

### V2 Session (OLD)

- No expiration time provided in response
- No validation endpoint
- Manual session tracking required
- Session ID stored in database Setting table

### V3 Session (NEW)

**Validation Endpoint:** `GET /v3/login/session`

**Request:**
```http
GET https://gateway.stage.bill.com/connect/v3/login/session
Headers:
  sessionId: {session_id}
  devKey: {developer_key}
```

**Response (Valid Session):**
```json
{
  "id": "session_id",
  "userId": "user_id",
  "userName": "user@example.com",
  "organizationId": "org_id",
  "createdTime": "2025-11-15T12:00:00.000Z",
  "expirationTime": "2025-11-15T12:35:00.000Z",
  "status": "active"
}
```

**Response (Expired Session):**
```json
{
  "error": {
    "statusCode": 401,
    "message": "Session expired or invalid"
  }
}
```

**Implementation Pattern:**
```csharp
private async Task<bool> ValidateAndRefreshSession()
{
    var bcSetting = GetBillDotComSettings();

    using (HttpClient client = new HttpClient())
    {
        client.DefaultRequestHeaders.Add("sessionId", bcSetting.SessionId);
        client.DefaultRequestHeaders.Add("devKey", bcSetting.DeveloperKey);

        var url = bcSetting.AppEnvironment == "Sandbox"
            ? "https://gateway.stage.bill.com/connect/v3/login/session"
            : "https://gateway.bill.com/connect/v3/login/session";

        var response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            // Session expired - re-authenticate
            var loginResult = await LoginToBillDotComV3();
            return loginResult.Code == 200;
        }

        // Parse expiration time and set refresh timer
        var sessionData = JsonConvert.DeserializeObject<BillComSessionResponse>(
            await response.Content.ReadAsStringAsync());

        var expiresAt = DateTime.Parse(sessionData.expirationTime);
        var timeUntilExpiration = expiresAt - DateTime.UtcNow;

        _logger.LogInformation($"Bill.com session valid for {timeUntilExpiration.TotalMinutes:F1} more minutes");

        return true;
    }
}
```

---

## Endpoint Migration Map

### 1. Vendors

**V2 Endpoint:** `List/User.json` ❌ (INCORRECT - This is users, not vendors)

**Actual V2 Vendor Endpoint:** `List/Vendor.json`

**Request (V2):**
```http
POST https://api-sandbox.bill.com/api/v2/List/Vendor.json
Headers:
  sessionId: {session_id}
  devKey: {developer_key}
Content-Type: application/x-www-form-urlencoded

start=0
max=100
sort=createdTime desc
filters=[{"field":"isActive","op":"=","value":"1"}]
```

**V3 Endpoint:** `GET /v3/vendors` ✅

**Request (V3):**
```http
GET https://gateway.stage.bill.com/connect/v3/vendors?sort=createdTime:desc&max=100&page={nextPageToken}
Headers:
  sessionId: {session_id}
  devKey: {developer_key}
```

**Query Parameters:**
- `sort` - Sort field and direction (e.g., `createdTime:desc`)
- `max` - Results per page (1-100, default 20)
- `page` - Pagination token from previous response
- `filter` - Filter criteria (format TBD from docs)

**Response Changes:**

V2 Response:
```json
{
  "response_status": 0,
  "response_data": [
    {
      "id": "vendor_id",
      "name": "Vendor Name",
      "email": "vendor@example.com",
      "isActive": "1",
      "createdTime": "2025-01-01 12:00:00"
    }
  ]
}
```

V3 Response:
```json
{
  "results": [
    {
      "id": "vendor_id",
      "name": "Vendor Name",
      "accountType": "vendor",
      "email": "vendor@example.com",
      "phone": "555-1234",
      "archived": false,
      "address": {
        "line1": "123 Main St",
        "city": "San Francisco",
        "stateOrProvince": "CA",
        "zipOrPostalCode": "94105"
      },
      "createdTime": "2025-01-01T12:00:00.000Z",
      "updatedTime": "2025-01-15T10:30:00.000Z"
    }
  ],
  "nextPage": "eyJza2lwIjoxMDB9",
  "hasMore": true
}
```

**Key Differences:**
- ✅ V3 uses `results` array (not `response_data`)
- ✅ V3 includes `address` as nested object
- ✅ V3 uses ISO 8601 timestamps (not string format)
- ✅ V3 uses `archived` boolean (not `isActive` string)
- ✅ V3 pagination uses `nextPage` token (not offset-based)

**Code Migration:**

```csharp
// OLD (V2)
var dataValue = new BillComListOperation
{
    sort = new[] { new BillComListSort { field = "createdTime", asc = false } },
    start = (currentPage - 1) * maxRecord,
    max = maxRecord,
    filters = new[] { new BillComListFilter { field = "isActive", op = "=", value = "1" } }
};
var jsonPayload = JsonConvert.SerializeObject(dataValue);
var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
HttpResponseMessage response = await client.PostAsync(url, content);

// NEW (V3)
var url = currentPage == 1
    ? $"{bcSetting.BaseApiUrl}vendors?sort=createdTime:desc&max={maxRecord}"
    : $"{bcSetting.BaseApiUrl}vendors?page={nextPageToken}&max={maxRecord}";

client.DefaultRequestHeaders.Add("sessionId", bcSetting.SessionId);
client.DefaultRequestHeaders.Add("devKey", bcSetting.DeveloperKey);

HttpResponseMessage response = await client.GetAsync(url);
```

**Response Parsing:**

```csharp
// OLD (V2)
var respaginatedallvendor = JsonConvert.DeserializeObject<BillComV2VendorResponse>(responseBody);
foreach (var vendor in respaginatedallvendor.response_data)
{
    bool isActive = vendor.isActive == "1";
    // Process vendor
}

// NEW (V3)
var respaginatedallvendor = JsonConvert.DeserializeObject<VendorListBillDotComResponse>(responseBody);
string nextPageToken = respaginatedallvendor.nextPage;
bool hasMore = respaginatedallvendor.hasMore;

foreach (var vendor in respaginatedallvendor.results)
{
    bool isActive = !vendor.archived;
    // Process vendor
}
```

---

### 2. Payment Terms

**V2 Endpoint:** `POST /api/v2/List/PaymentTerm.json`

**V3 Endpoint:** Status unclear - need to verify if V3 has equivalent

**Research Required:**
- Check if `/v3/payment-terms` exists
- If not, may need to use custom fields or reference data endpoint
- May be part of organization settings in V3

**Placeholder Migration:**
```csharp
// V3 endpoint TBD - consult Bill.com documentation
// Possible endpoints:
// GET /v3/payment-terms
// GET /v3/reference-data/payment-terms
// GET /v3/organization/settings/payment-terms
```

---

### 3. Locations

**V2 Endpoint:** `POST /api/v2/List/Location.json`

**V3 Endpoint:** Likely `GET /v3/locations`

**Migration Pattern (Similar to Vendors):**

```csharp
// V3 Request
GET https://gateway.stage.bill.com/connect/v3/locations?max=100
Headers:
  sessionId: {session_id}
  devKey: {developer_key}
```

**Response (Expected V3 Format):**
```json
{
  "results": [
    {
      "id": "location_id",
      "name": "Main Office",
      "description": "Headquarters location",
      "address": {
        "line1": "123 Main St",
        "city": "San Francisco",
        "stateOrProvince": "CA",
        "zipOrPostalCode": "94105"
      },
      "createdTime": "2025-01-01T12:00:00.000Z"
    }
  ],
  "nextPage": "...",
  "hasMore": true
}
```

---

### 4. Chart of Accounts (GL Codes)

**V2 Endpoint:** `POST /api/v2/List/ChartOfAccount.json`

**V3 Endpoint:** Likely `GET /v3/chart-of-accounts`

**Migration Pattern:**

```csharp
// V3 Request
GET https://gateway.stage.bill.com/connect/v3/chart-of-accounts?max=100
Headers:
  sessionId: {session_id}
  devKey: {developer_key}
```

**Response (Expected V3 Format):**
```json
{
  "results": [
    {
      "id": "account_id",
      "accountNumber": "1000",
      "name": "Cash",
      "accountType": "asset",
      "class": "current",
      "isActive": true,
      "parentAccountId": null,
      "createdTime": "2025-01-01T12:00:00.000Z"
    }
  ],
  "nextPage": "...",
  "hasMore": true
}
```

---

### 5. Bills

**V2 Endpoint:** `POST /api/v2/List/Bill.json`

**V3 Endpoint:** `GET /v3/bills`

**Migration Pattern:**

```csharp
// V3 Request
GET https://gateway.stage.bill.com/connect/v3/bills?max=100&sort=createdTime:desc
Headers:
  sessionId: {session_id}
  devKey: {developer_key}
```

**Response (V3 Format):**
```json
{
  "results": [
    {
      "id": "bill_id",
      "vendorId": "vendor_id",
      "invoiceNumber": "INV-001",
      "invoiceDate": "2025-11-15",
      "dueDate": "2025-12-15",
      "amount": 1500.00,
      "status": "open",
      "createdTime": "2025-11-15T12:00:00.000Z",
      "lineItems": [
        {
          "id": "line_item_id",
          "description": "Service fee",
          "amount": 1500.00,
          "chartOfAccountId": "account_id"
        }
      ]
    }
  ],
  "nextPage": "...",
  "hasMore": true
}
```

---

### 6. Bill Attachments

**Already V3 Compliant** ✅

**Current Implementation (Correct):**
```csharp
// Lines 7920-7921, 8009-8010
var url = bcSetting.AppEnvironment == "Sandbox"
    ? $"{bcSetting.BaseApiUrlSandBoxV3}/v3/documents/bills/{billComId}?name={Uri.EscapeDataString(fileName)}"
    : $"{bcSetting.BaseApiUrlProductionV3}/v3/documents/bills/{billComId}?name={Uri.EscapeDataString(fileName)}";
```

**Only Fix Required:** Use correct base URL from database setting

```csharp
// After base URL fix
var url = $"{bcSetting.BaseApiUrl}documents/bills/{billComId}?name={Uri.EscapeDataString(fileName)}";
```

---

### 7. Accounting Classes (Item Classes)

**V2 Endpoint:** `POST /api/v2/List/AccountingClass.json`

**V3 Endpoint:** Likely `GET /v3/accounting-classes`

**Migration Pattern:**

```csharp
// V3 Request
GET https://gateway.stage.bill.com/connect/v3/accounting-classes?max=100
Headers:
  sessionId: {session_id}
  devKey: {developer_key}
```

---

### 8. Customers

**V2 Endpoint:** `POST /api/v2/List/Customer.json`

**V3 Endpoint:** `GET /v3/customers`

**Migration Pattern:**

```csharp
// V3 Request
GET https://gateway.stage.bill.com/connect/v3/customers?max=100&sort=createdTime:desc
Headers:
  sessionId: {session_id}
  devKey: {developer_key}
```

**Response (V3 Format):**
```json
{
  "results": [
    {
      "id": "customer_id",
      "name": "Customer Name",
      "email": "customer@example.com",
      "phone": "555-1234",
      "address": {
        "line1": "456 Oak Ave",
        "city": "Los Angeles",
        "stateOrProvince": "CA",
        "zipOrPostalCode": "90001"
      },
      "archived": false,
      "createdTime": "2025-01-01T12:00:00.000Z"
    }
  ],
  "nextPage": "...",
  "hasMore": true
}
```

---

### 9. Bill Approvers

**V2 Endpoint:** `POST /api/v2/List/ApprovalPolicy.json`

**V3 Endpoint:** Research required - may be `/v3/approval-policies` or `/v3/bill-approvers`

---

## HTTP Method Changes

### V2 Pattern (Everything is POST)

```csharp
// V2 - All list operations are POST with JSON body
var dataValue = new BillComListOperation { start = 0, max = 100 };
var jsonPayload = JsonConvert.SerializeObject(dataValue);
var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
HttpResponseMessage response = await client.PostAsync(url, content);
```

### V3 Pattern (RESTful - GET for lists)

```csharp
// V3 - List operations are GET with query parameters
client.DefaultRequestHeaders.Add("sessionId", bcSetting.SessionId);
client.DefaultRequestHeaders.Add("devKey", bcSetting.DeveloperKey);
HttpResponseMessage response = await client.GetAsync(url);
```

---

## Response Structure Changes

### V2 Response Wrapper

```json
{
  "response_status": 0,
  "response_message": "Success",
  "response_data": { ... }
}
```

**Parsing:**
```csharp
var response = JsonConvert.DeserializeObject<BillComV2Response>(responseBody);
if (response.response_status == 0)
{
    var data = response.response_data;
}
```

### V3 Response Structure

```json
{
  "results": [ ... ],
  "nextPage": "token",
  "hasMore": true
}
```

**Error Response:**
```json
{
  "error": {
    "statusCode": 400,
    "message": "Invalid request",
    "details": [...]
  }
}
```

**Parsing:**
```csharp
if (response.IsSuccessStatusCode)
{
    var data = JsonConvert.DeserializeObject<BillComV3Response>(responseBody);
    var items = data.results;
    var nextPage = data.nextPage;
}
else
{
    var error = JsonConvert.DeserializeObject<BillComV3ErrorResponse>(responseBody);
    _logger.LogError($"Bill.com API error: {error.error.message}");
}
```

---

## Pagination Changes

### V2 Pagination (Offset-Based)

```csharp
int currentPage = 1;
int maxRecord = 100;
int start = (currentPage - 1) * maxRecord;

var dataValue = new BillComListOperation
{
    start = start,
    max = maxRecord
};
```

**Problems with Offset Pagination:**
- ❌ Inconsistent results if data changes between requests
- ❌ Skipped or duplicate records possible
- ❌ Performance degrades with large offsets

### V3 Pagination (Cursor-Based)

```csharp
string nextPageToken = null;
bool hasMoreRecords = true;

while (hasMoreRecords)
{
    var url = string.IsNullOrEmpty(nextPageToken)
        ? $"{bcSetting.BaseApiUrl}vendors?sort=createdTime:desc&max=100"
        : $"{bcSetting.BaseApiUrl}vendors?page={nextPageToken}&max=100";

    var response = await client.GetAsync(url);
    var data = JsonConvert.DeserializeObject<VendorListBillDotComResponse>(
        await response.Content.ReadAsStringAsync());

    // Process data.results

    nextPageToken = data.nextPage;
    hasMoreRecords = data.hasMore && !string.IsNullOrEmpty(nextPageToken);
}
```

**Benefits of Cursor Pagination:**
- ✅ Consistent results even if data changes
- ✅ No duplicate or skipped records
- ✅ Better performance for large datasets
- ✅ Stateless cursor tokens

---

## Data Model Changes

### Model Updates Required

**New Models for V3:**

```csharp
// BillDotComV3Response.cs
public class BillComV3BaseResponse<T>
{
    [JsonProperty("results")]
    public List<T> Results { get; set; }

    [JsonProperty("nextPage")]
    public string NextPage { get; set; }

    [JsonProperty("hasMore")]
    public bool HasMore { get; set; }
}

// BillComV3Vendor.cs
public class BillComV3Vendor
{
    [JsonProperty("id")]
    public string Id { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("accountType")]
    public string AccountType { get; set; }

    [JsonProperty("email")]
    public string Email { get; set; }

    [JsonProperty("phone")]
    public string Phone { get; set; }

    [JsonProperty("archived")]
    public bool Archived { get; set; }

    [JsonProperty("address")]
    public BillComAddress Address { get; set; }

    [JsonProperty("createdTime")]
    public DateTime CreatedTime { get; set; }

    [JsonProperty("updatedTime")]
    public DateTime UpdatedTime { get; set; }
}

// BillComAddress.cs
public class BillComAddress
{
    [JsonProperty("line1")]
    public string Line1 { get; set; }

    [JsonProperty("line2")]
    public string Line2 { get; set; }

    [JsonProperty("city")]
    public string City { get; set; }

    [JsonProperty("stateOrProvince")]
    public string StateOrProvince { get; set; }

    [JsonProperty("zipOrPostalCode")]
    public string ZipOrPostalCode { get; set; }

    [JsonProperty("country")]
    public string Country { get; set; }
}

// BillComV3ErrorResponse.cs
public class BillComV3ErrorResponse
{
    [JsonProperty("error")]
    public BillComError Error { get; set; }
}

public class BillComError
{
    [JsonProperty("statusCode")]
    public int StatusCode { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("details")]
    public List<string> Details { get; set; }
}
```

---

## Error Handling Changes

### V2 Error Response

```json
{
  "response_status": 1,
  "response_message": "Invalid session",
  "response_data": null
}
```

### V3 Error Response

```json
{
  "error": {
    "statusCode": 401,
    "message": "Session expired or invalid",
    "details": [
      "Please login again to obtain a new session"
    ]
  }
}
```

**V3 HTTP Status Codes:**
- `200` - Success
- `400` - Bad Request (validation error)
- `401` - Unauthorized (invalid/expired session)
- `403` - Forbidden (insufficient permissions)
- `404` - Not Found (resource doesn't exist)
- `429` - Too Many Requests (rate limit exceeded)
- `500` - Internal Server Error
- `503` - Service Unavailable

---

## Testing Endpoints Against Sandbox

### Sandbox Credentials Setup

1. Sign up at https://developer.bill.com/docs/api-sandbox-sign-in
2. Obtain sandbox credentials:
   - Username
   - Password
   - Organization ID
   - Developer Key

3. Update database settings:
```sql
UPDATE Setting SET Value = 'Sandbox' WHERE SettingOption = 'BDCEnvironment';
UPDATE Setting SET Value = '{your_sandbox_username}' WHERE SettingOption = 'BDCUsername';
UPDATE Setting SET Value = '{your_sandbox_password}' WHERE SettingOption = 'BDCPassword';
UPDATE Setting SET Value = '{your_sandbox_org_id}' WHERE SettingOption = 'BDCOrganizationId';
UPDATE Setting SET Value = '{your_sandbox_dev_key}' WHERE SettingOption = 'BDCDeveloperKey';
```

### Test Sequence

1. **Test Login:**
   ```bash
   POST https://gateway.stage.bill.com/connect/v3/login
   ```

2. **Test Session Validation:**
   ```bash
   GET https://gateway.stage.bill.com/connect/v3/login/session
   ```

3. **Test Vendor List:**
   ```bash
   GET https://gateway.stage.bill.com/connect/v3/vendors?max=10
   ```

4. **Test Each Endpoint Incrementally**

---

## Migration Checklist

### Preparation
- [ ] Document current V2 endpoints in use
- [ ] Set up Bill.com sandbox account
- [ ] Configure sandbox credentials in development database
- [ ] Create V3 data models (response DTOs)

### Phase 1: Core Infrastructure
- [ ] Update base URL configuration in database
- [ ] Update `GetBillDotComSettings()` to use single base URL
- [ ] Migrate `LoginToBillDotComV3()` to use correct endpoint
- [ ] Implement session validation method
- [ ] Add automatic session refresh logic

### Phase 2: Endpoint Migration (One at a Time)
- [ ] Migrate Vendors endpoint
- [ ] Test vendor sync in sandbox
- [ ] Migrate Payment Terms endpoint
- [ ] Test payment terms sync in sandbox
- [ ] Migrate Locations endpoint
- [ ] Test locations sync in sandbox
- [ ] Migrate Chart of Accounts endpoint
- [ ] Test GL codes sync in sandbox
- [ ] Migrate Bills endpoint
- [ ] Test bill sync in sandbox
- [ ] Migrate Customers endpoint
- [ ] Test customer sync in sandbox

### Phase 3: Write Operations
- [ ] Update bill create/update operations
- [ ] Update vendor create/update operations
- [ ] Update customer create/update operations
- [ ] Update attachment upload operations
- [ ] Test all write operations in sandbox

### Phase 4: Integration Testing
- [ ] Full end-to-end test in sandbox
- [ ] Performance testing (pagination, large datasets)
- [ ] Error scenario testing (expired session, rate limits)
- [ ] Concurrent request testing

### Phase 5: Production Deployment
- [ ] Update production database settings
- [ ] Deploy updated code to staging
- [ ] Smoke test in staging
- [ ] Deploy to production during maintenance window
- [ ] Monitor logs for errors
- [ ] Validate sync jobs complete successfully

---

## Known Gaps (Requires Research)

These endpoints need verification in official Bill.com V3 API documentation:

1. ❓ **Payment Terms** - Endpoint path unclear (`/v3/payment-terms`?)
2. ❓ **Locations** - Endpoint path unclear (`/v3/locations`?)
3. ❓ **Chart of Accounts** - Endpoint path unclear (`/v3/chart-of-accounts`?)
4. ❓ **Accounting Classes** - Endpoint path unclear (`/v3/accounting-classes`?)
5. ❓ **Bill Approvers** - Endpoint path unclear (`/v3/approval-policies`?)
6. ❓ **Bill Notes** - Endpoint path unclear (`/v3/bills/{id}/notes`?)
7. ❓ **Bill Pay** - Endpoint path unclear (`/v3/payments` or `/v3/bill-payments`?)

**Action Required:** Contact Bill.com support or review complete API reference for these endpoints.

---

## References

- **Bill.com V3 API Reference:** https://developer.bill.com/reference/api-reference-overview
- **V3 Login Endpoint:** https://developer.bill.com/reference/login
- **V3 Vendors Endpoint:** https://developer.bill.com/reference/listvendors
- **Bill.com Sandbox:** https://developer.bill.com/docs/api-sandbox-sign-in
- **Bill.com Changelog:** https://developer.bill.com/changelog

---

**Next Actions:**
1. Review this document with development team
2. Verify unknown endpoints with Bill.com documentation/support
3. Create sandbox test account
4. Begin Phase 1 implementation (base URL fix)
5. Test authentication in sandbox

---

**Document Prepared By:** Backend System Architect (Claude Code)
**Last Updated:** 2025-11-15
