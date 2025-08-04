using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Rogue.API.Data;
using System;
using System.Linq;

public class TenantDbContextFactory
{
    private readonly IConfiguration _configuration;
    private readonly MasterDbContext _masterDb;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantDbContextFactory(IConfiguration configuration, MasterDbContext masterDb, IHttpContextAccessor httpContextAccessor)
    {
        _configuration = configuration;
        _masterDb = masterDb;
        _httpContextAccessor = httpContextAccessor;
    }

    public RogueDbContext Create()
    {
        Guid tenantId = Guid.Parse("345F4167-D58B-474F-98FD-09D84C71D928");

        var tenant = _masterDb.Tenants.FirstOrDefault(t => t.Id == tenantId);
        if (tenant == null)
            throw new Exception($"Tenant not found for TenantId={tenantId}");

        var baseConn = _configuration["TenantBaseConnection"];
        if (string.IsNullOrEmpty(baseConn))
            throw new Exception("Base connection string missing in configuration");

        var finalConn = $"{baseConn};Database={tenant.DbName}";

        Console.WriteLine($"[DEBUG] Using connection: {finalConn}");

        var optionsBuilder = new DbContextOptionsBuilder<RogueDbContext>();
        optionsBuilder.UseSqlServer(finalConn);

        return new RogueDbContext(optionsBuilder.Options);
    }
    //public RogueDbContext Create()
    //{
    //    var tenantIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("TenantId")?.Value;

    //    if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out Guid tenantId))
    //    {
    //        throw new Exception("No TenantId available. Ensure the user has selected a tenant.");
    //    }

    //    var tenant = _masterDb.Tenants.FirstOrDefault(t => t.Id == tenantId)
    //                 ?? throw new Exception($"Tenant not found for TenantId={tenantId}");

    //    var baseConn = _configuration["TenantBaseConnection"];
    //    var finalConn = $"{baseConn};Database={tenant.DbName}";

    //    var optionsBuilder = new DbContextOptionsBuilder<RogueDbContext>();
    //    optionsBuilder.UseSqlServer(finalConn);

    //    return new RogueDbContext(optionsBuilder.Options);
    //}
}
