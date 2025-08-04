using Rogue.API.Data;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.Repository
{
    public interface IMasterUserRepo
    {
        List<TenantViewModel> GetTenantsForUser(Guid userId);
    }

    public class MasterUserRepo : IMasterUserRepo
    {
        private readonly MasterDbContext _db;

        public MasterUserRepo(MasterDbContext db)
        {
            _db = db;
        }

        public List<TenantViewModel> GetTenantsForUser(Guid userId)
        {
            var tenants = (from ut in _db.UserTenants
                           join t in _db.Tenants on ut.TenantId equals t.Id
                           where ut.UserId == userId
                           select new TenantViewModel
                           {
                               Id = t.Id,
                               TenantKey = t.TenantKey,
                               DbName = t.DbName
                           }).ToList();

            return tenants;
        }
    }

}
