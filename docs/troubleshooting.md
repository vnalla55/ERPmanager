# Troubleshooting Common Issues

**Last Updated:** 2025-11-17

This document provides solutions for common issues encountered during SoloManager development.

---

## Build Problems

### Package Conflicts
**Symptom:** NuGet package restore failures or version conflicts

**Solution:**
- Clear NuGet cache: `dotnet nuget locals all --clear`
- Restore packages: `dotnet restore`
- Check project references and package versions

### Target Framework
**Symptom:** Build errors related to framework version

**Solution:**
- Ensure .NET 6 SDK is installed: `dotnet --version`
- Verify all projects target .NET 6 in `.csproj` files
- Update Visual Studio to latest version

### Missing Dependencies
**Symptom:** Build errors about missing assemblies or types

**Solution:**
- Check project references in `.csproj` files
- Verify all package versions are .NET 6 compatible
- Rebuild solution: `dotnet build --no-incremental`

---

## Runtime Issues

### Database Connectivity
**Symptom:** Cannot connect to SQL Server database

**Solution:**
- Verify connection strings in `appsettings.json`
- Check SQL Server access permissions
- Test database connectivity: `sqlcmd -S servername -U username -P password`
- Verify firewall settings allow SQL Server port 1433

### Authentication Failures
**Symptom:** 401 Unauthorized errors or JWT token issues

**Solution:**
- Check JWT configuration in `appsettings.json`
- Verify token expiration settings
- Ensure symmetric key matches between token generation and validation
- Check user roles and permissions in database

### File Access
**Symptom:** File upload/download failures

**Solution:**
- Ensure proper permissions for `Resources/` directory
- Check disk space availability
- Verify file path configuration in `appsettings.json`
- Check IIS application pool identity permissions (if deployed to IIS)

---

## Performance Issues

### Slow Queries
**Symptom:** Database queries taking >2 seconds

**Solution:**
- Review LINQ expressions and generated SQL
- Add appropriate indexes to frequently queried columns
- Use `.AsNoTracking()` for read-only queries
- Avoid N+1 query patterns
- Use SQL Server Profiler to analyze query execution

### Memory Usage
**Symptom:** High memory consumption or out-of-memory errors

**Solution:**
- Monitor object disposal and garbage collection
- Ensure `IDisposable` objects are properly disposed
- Use `using` statements for DbContext and file streams
- Check for memory leaks with dotMemory or similar tools

### Concurrent Users
**Symptom:** Deadlocks or performance degradation under load

**Solution:**
- Check for thread safety issues in shared resources
- Review database transaction isolation levels
- Avoid sync-over-async patterns (`.Result`, `.Wait()`)
- Implement proper connection pooling

---

## Specialist Invocation

For automatic troubleshooting assistance, see:
- [Error-Specialist Mapping](./specialists/error-specialist-mapping.md)
- [Execution Protocols](./protocols/execution-protocols.md)

---

**Related Documentation:**
- [Business Domains](./architecture/business-domains.md)
- [Future Roadmap](./roadmap.md)
- [Database Configuration](../CLAUDE.md#database-configuration)
