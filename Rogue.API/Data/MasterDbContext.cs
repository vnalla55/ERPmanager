using Microsoft.EntityFrameworkCore;
using Rogue.Common.DBModels;

namespace Rogue.API.Data
{
    public class MasterDbContext : DbContext
    {
        public MasterDbContext(DbContextOptions<MasterDbContext> options) : base(options) { }

        public DbSet<MasterUsers> Users { get; set; }
        public DbSet<UserTenant> UserTenants { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<MasterGridViewColumnDynamic> MasterGridViewColumnDynamic { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserTenant>()
                .HasOne(ut => ut.User)
                .WithMany(u => u.UserTenants)
                .HasForeignKey(ut => ut.UserId);

            modelBuilder.Entity<UserTenant>()
                .HasOne(ut => ut.Tenant)
                .WithMany(t => t.UserTenants)
                .HasForeignKey(ut => ut.TenantId);
        }
    }
}