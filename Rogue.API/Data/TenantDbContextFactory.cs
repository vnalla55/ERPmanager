using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Rogue.API.Data;
using System;
using System.Linq;

public class TenantDbContextFactory
{
    private readonly IConfiguration _configuration;
    private readonly MasterDbContext _masterDb;

    public TenantDbContextFactory(IConfiguration configuration, MasterDbContext masterDb)
    {
        _configuration = configuration;
        _masterDb = masterDb;
    }

    public RogueDbContext Create()
    {
        Guid tenantId = Guid.NewGuid();
        // get info of tenant from master db
        var tenant = _masterDb.Tenants.FirstOrDefault(t => t.Id == tenantId);
        if (tenant == null)
            throw new Exception("Tenant not found");

        // get base connection string from appsettings
        var baseConn = _configuration["TenantBaseConnection"];
        if (string.IsNullOrEmpty(baseConn))
            throw new Exception("Base connection string missing in configuration");

        // build final connection string dynamically
        var finalConn = $"{baseConn};Database={tenant.DbName}";

        var optionsBuilder = new DbContextOptionsBuilder<RogueDbContext>();
        optionsBuilder.UseSqlServer(finalConn);

        return new RogueDbContext(optionsBuilder.Options);
    }
}
