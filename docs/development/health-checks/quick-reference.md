# Health Check Quick Reference

**Quick Links:**
- Full Analysis: [DATABASE_HEALTH_CHECK_ANALYSIS.md](DATABASE_HEALTH_CHECK_ANALYSIS.md)
- Implementation: [HEALTH_CHECK_IMPLEMENTATION_GUIDE.md](HEALTH_CHECK_IMPLEMENTATION_GUIDE.md)
- Executive Summary: [HEALTH_CHECK_SUMMARY.md](HEALTH_CHECK_SUMMARY.md)

---

## Test Health Endpoints

```bash
# Overall health
curl https://localhost:44365/health

# Readiness (for orchestration/load balancers)
curl https://localhost:44365/health/ready

# Liveness (lightweight, no DB queries)
curl https://localhost:44365/health/live
```

---

## Current Health Checks

| Check | File | Purpose | Threshold |
|-------|------|---------|-----------|
| **database** | DatabaseHealthCheck.cs | DB connectivity | <500ms to connect |
| **login** | LoginHealthCheck.cs | Email lookup performance | <150ms (network DB) |
| **dbcontext** | Built-in | EF Core model validation | Automatic |

---

## Incoming Health Checks (Week 2)

| Check | File | Purpose | Threshold |
|-------|------|---------|-----------|
| **connection-pool** | ConnectionPoolHealthCheck.cs | Pool utilization | <90% capacity |
| **index-health** | IndexHealthCheck.cs | Index fragmentation | <10% fragmented |

---

## Performance Thresholds

### Email Lookup (Critical Login Path)

| Environment | Healthy | Degraded | Unhealthy |
|-------------|---------|----------|-----------|
| **Local (localhost)** | <50ms | 50-150ms | >150ms |
| **LAN** | <100ms | 100-300ms | >300ms |
| **Cloud (same region)** | <150ms | 150-450ms | >450ms |
| **Remote (4.151.208.93)** | <150ms | 150-500ms | >500ms |

Current configuration: Network-aware (auto-detects)

---

## Connection String Checklist

### Development (appsettings.Development.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;Min Pool Size=0;Max Pool Size=25;MultipleActiveResultSets=True;Connection Timeout=30;Command Timeout=60;"
  }
}
```

### Production (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;Min Pool Size=10;Max Pool Size=100;Connection Lifetime=300;MultipleActiveResultSets=True;Connection Timeout=30;Command Timeout=60;"
  }
}
```

**Key Differences:**
- Development: Min Pool=0 (no idle connections), Max=25
- Production: Min Pool=10 (pre-warmed), Max=100

---

## Required Database Indexes

Run this script to verify/create indexes:

```sql
-- Email lookup for login (REQUIRED)
CREATE NONCLUSTERED INDEX IX_Users_EmailId 
ON dbo.Users(EmailId) 
INCLUDE (PasswordHash, IsEnable)
WITH (FILLFACTOR = 90);

-- Status filtering
CREATE NONCLUSTERED INDEX IX_Users_Status
ON dbo.Users(Status)
WHERE Status = 1;

-- Enabled users
CREATE NONCLUSTERED INDEX IX_Users_IsEnable
ON dbo.Users(IsEnable)
WHERE IsEnable = 1;
```

**Verify indexes exist:**
```sql
SELECT * FROM sys.indexes 
WHERE object_id = OBJECT_ID('Users');
```

---

## Health Check Response Format

```json
{
  "status": "Healthy",  // or "Degraded", "Unhealthy"
  "checks": [
    {
      "name": "database",
      "status": "Healthy",
      "description": "Database is healthy",
      "data": {
        "Database": "SoloManager_Dev",
        "Server": "4.151.208.93,1433",
        "UsersTableCount": 45,
        "DurationMs": 12
      },
      "duration": 0.0123
    },
    {
      "name": "login",
      "status": "Healthy",
      "data": {
        "EmailLookupMs": 8.5,
        "ActiveUsers": 38
      }
    }
  ],
  "totalDuration": 0.0245
}
```

---

## Troubleshooting

### Issue: Empty connection string error

**Symptom:** `InvalidOperationException: A connection string named 'DefaultConnection' could not be found.`

**Fix:** Update `appsettings.Development.json` with valid connection string

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;..."
  }
}
```

---

### Issue: Health check returns "Unhealthy" with connection failed

**Symptom:** 
```json
{
  "status": "Unhealthy",
  "description": "Cannot connect to database"
}
```

**Fix:** 
1. Verify SQL Server is accessible: `ping 4.151.208.93`
2. Verify credentials in connection string
3. Check firewall allows port 1433
4. Run locally: `sqlcmd -S 4.151.208.93,1433 -U solodevuser -P 1careStar -Q "SELECT 1"`

---

### Issue: Email lookup degraded (>150ms)

**Symptom:** 
```json
{
  "name": "login",
  "status": "Degraded",
  "description": "Email lookup slower than expected: 280ms"
}
```

**Causes:**
1. Missing index on EmailId column
2. Index fragmented (>10%)
3. Network latency to SQL Server
4. SQL Server under load

**Fix:**
1. Verify index exists: `SELECT * FROM sys.indexes WHERE name = 'IX_Users_EmailId'`
2. Check fragmentation: 
   ```sql
   SELECT avg_fragmentation_in_percent 
   FROM sys.dm_db_index_physical_stats(DB_ID(), OBJECT_ID('Users'), NULL, NULL, 'LIMITED')
   WHERE index_id = (SELECT index_id FROM sys.indexes WHERE name = 'IX_Users_EmailId')
   ```
3. Rebuild if >30% fragmented:
   ```sql
   ALTER INDEX IX_Users_EmailId ON Users REBUILD;
   ```

---

### Issue: Connection pool near capacity

**Symptom:**
```json
{
  "name": "connection-pool",
  "status": "Unhealthy",
  "description": "Connection pool near capacity: 95/100 open"
}
```

**Causes:**
1. Connection leak (not closing DbContext)
2. Blocking queries holding connections
3. High concurrent user load

**Fix:**
1. Review logs for slow queries (>60 seconds)
2. Check for unclosed `using` statements in data access code
3. Look for deadlock patterns
4. If legitimate load: increase Max Pool Size

---

## Development Workflow

### Local Development

1. **Build and run:**
   ```bash
   cd Rogue.API
   dotnet run --urls "https://localhost:44365"
   ```

2. **Check health:**
   ```bash
   curl https://localhost:44365/health/ready
   ```

3. **If health check fails:**
   - Check appsettings.Development.json has connection string
   - Verify can connect to SQL Server: `sqlcmd -S 4.151.208.93,1433 -U solodevuser -P 1careStar`
   - Check Rogue.API logs in `Logs/` directory

### Running Tests

```bash
# Run all tests
dotnet test

# Run specific health check tests
dotnet test Rogue.API.Tests --filter "HealthCheck"

# Run with verbose output
dotnet test Rogue.API.Tests -v normal
```

---

## Monitoring & Alerts

### Application Insights

Health checks are automatically exposed to Application Insights if configured:

```json
{
  "ApplicationInsights": {
    "InstrumentationKey": "your-key-here"
  }
}
```

### Custom Alerts (Recommended)

Set up in Azure:
```
Alert: Login health check status = Unhealthy
  Threshold: Any occurrence
  Action: Email DBA + create incident
  Severity: High

Alert: Email lookup duration > 300ms
  Threshold: Sustained >5 minutes
  Action: Slack notification
  Severity: Medium
```

---

## Database Maintenance

### Weekly Index Maintenance

```sql
-- Check fragmentation
SELECT 
    OBJECT_NAME(ips.object_id) as TableName,
    i.name as IndexName,
    ips.avg_fragmentation_in_percent as FragmentationPercent
FROM sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'LIMITED') ips
INNER JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id
WHERE ips.avg_fragmentation_in_percent > 10
ORDER BY ips.avg_fragmentation_in_percent DESC;

-- Rebuild fragmented indexes (>30%)
ALTER INDEX IX_Users_EmailId ON Users REBUILD;

-- Reorganize moderately fragmented (10-30%)
ALTER INDEX IX_Users_Status ON Users REORGANIZE;
```

### Monthly Health Check

```bash
# 1. Verify all health checks return Healthy
curl https://localhost:44365/health/ready

# 2. Check connection pool utilization
# (Should be <50% during normal operation)

# 3. Review logs for errors
tail -f Logs/log-*.txt

# 4. Check index fragmentation
# (Should be <10% for active indexes)
```

---

## Performance Targets

### Health Check Endpoints

| Endpoint | Target | Reason |
|----------|--------|--------|
| `/health` | <100ms | Overall system health |
| `/health/ready` | <200ms | Includes DB checks |
| `/health/live` | <50ms | Lightweight, no DB |

### Database Operations

| Operation | Target | Notes |
|-----------|--------|-------|
| Email lookup | 100-150ms | Network DB, with index |
| Users count | 50-100ms | With AsNoTracking() |
| Connection acquire | <50ms | From pool |
| Index seek | <10ms | With proper index |

---

## Key Files

| File | Purpose | Updated |
|------|---------|---------|
| `Rogue.API/appsettings.json` | Production config | Configuration |
| `Rogue.API/appsettings.Development.json` | Dev config | Configuration |
| `Rogue.API/Startup.cs` | Register health checks | Startup |
| `Rogue.API/HealthChecks/DatabaseHealthCheck.cs` | DB connectivity | Implementation |
| `Rogue.API/HealthChecks/LoginHealthCheck.cs` | Login system health | Implementation |
| `scripts/sql/create-critical-indexes.sql` | Index creation | Database |

---

## 30-Second Diagnostic

**Problem: Application slow or health checks failing**

1. Run health checks:
   ```bash
   curl https://localhost:44365/health/ready
   ```

2. Check which component is unhealthy and read description

3. For database health issues:
   ```sql
   -- Verify database connectivity
   SELECT 1;
   
   -- Check table exists
   SELECT COUNT(*) FROM Users;
   
   -- Check indexes
   SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID('Users');
   ```

4. For login performance issues:
   ```sql
   -- Check email index exists
   SELECT * FROM sys.indexes WHERE name = 'IX_Users_EmailId';
   
   -- Check fragmentation
   SELECT avg_fragmentation_in_percent FROM sys.dm_db_index_physical_stats(...)
   WHERE index_id = (SELECT index_id FROM sys.indexes WHERE name = 'IX_Users_EmailId')
   ```

5. Review health check endpoint response for specific data

---

## Additional Resources

- [Full Analysis](DATABASE_HEALTH_CHECK_ANALYSIS.md) - Detailed technical analysis
- [Implementation Guide](HEALTH_CHECK_IMPLEMENTATION_GUIDE.md) - Step-by-step code changes
- [Executive Summary](HEALTH_CHECK_SUMMARY.md) - Business context and timeline
- SQL Server Docs: [Health Checks in ASP.NET Core](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/health-checks)
- Connection String Docs: [SQL Server Connection Strings](https://www.connectionstrings.com/sql-server/)

---

**Last Updated:** 2025-11-17  
**Status:** Production Ready  
**Maintainer:** SQL Database Architecture Team
