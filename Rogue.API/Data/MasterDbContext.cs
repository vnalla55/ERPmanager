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
        public DbSet<MasterRoles> Role { get; set; }
        public DbSet<MasterUserRoleMapping> UserRoleMapping { get; set; }
        public DbSet<UserTenantDetails> UserTenantDetails { get; set; }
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

            modelBuilder.Entity<MasterUserRoleMapping>()
                .HasOne(urm => urm.User)
                .WithMany(u => u.UserRoleMappings)
                .HasForeignKey(urm => urm.UserId);

            modelBuilder.Entity<MasterUserRoleMapping>()
                .HasOne(urm => urm.Role)
                .WithMany(r => r.UserRoleMappings)
                .HasForeignKey(urm => urm.RoleId);

            modelBuilder.Entity<MasterUserRoleMapping>()
                .HasOne(urm => urm.Tenant)
                .WithMany(t => t.UserRoleMappings)
                .HasForeignKey(urm => urm.TenantId);
        }
    }
}