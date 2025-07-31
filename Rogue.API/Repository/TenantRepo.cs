using System.Linq;
using Rogue.API.Data;
using Rogue.API.IRepository;
using Rogue.Common.Enums;
using Rogue.Common.Models;

namespace Rogue.API.Repository
{
    public class TenantRepo : ITenantRepo
    {
        private readonly MasterDbContext _db;

        public TenantRepo(MasterDbContext db)
        {
            _db = db;
        }

        ApiResponseModel ITenantRepo.GetAllCompany()
        {
            ApiResponseModel response = new ApiResponseModel();

            TenantModelData tenantData = new TenantModelData();

            IQueryable<TenantViewModel> tenantModels = (from t in _db.Tenants
                                                select new TenantViewModel()
                                                {
                                                    DbName = t.DbName,
                                                    Id = t.Id,
                                                    TenantKey = t.TenantKey,
                                                    UserTenants = t.UserTenants
                                                });

            tenantData.Total = tenantModels.Count();
            tenantData.Data = tenantModels.ToList();

            response.Data = tenantData;

            return response;
        }
    }
}
