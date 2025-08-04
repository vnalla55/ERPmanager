using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.API.IRepository;
using Rogue.Common.DBModels;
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

        public ApiResponseModel GetAllTenant(SearchRequestModel searchRequest)
        {
            ApiResponseModel response = new ApiResponseModel();

            TenantModelData tenantData = new TenantModelData();

            IQueryable<TenantViewModel> tenantModels = (from t in _db.Tenants
                                                        where t.IsDeleted == false || t.IsDeleted == null
                                                        select new TenantViewModel()
                                                        {
                                                            DbName = t.DbName,
                                                            Id = t.Id,
                                                            TenantKey = t.TenantKey
                                                        });

            tenantModels = tenantModels.ApplyFiltering(searchRequest.request.Filters);
            tenantModels = tenantModels.ApplySorting(searchRequest.request.Sorts);
            tenantModels = tenantModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);

            tenantData.Total = tenantModels.Count();
            tenantData.Data = tenantModels.ToList();

            response.Data = tenantData;

            return response;
        }

        public ApiResponseModel GetTenantById(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();

            TenantViewModel tenantModels = (from t in _db.Tenants
                                            where t.Id == Id
                                            select new TenantViewModel()
                                            {
                                                DbName = t.DbName,
                                                Id = t.Id,
                                                TenantKey = t.TenantKey
                                            }).FirstOrDefault();

            response.Data = tenantModels;

            return response;
        }

        public ApiResponseModel CreateTenant(TenantViewModel Request, Guid changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();

            _db.Tenants.Add(new Tenant()
            {
                Id = Guid.NewGuid(),
                DbName = Request.DbName,
                TenantKey = Request.TenantKey,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = changesMadeBy
            });

            _db.SaveChanges();

            response.Message = "New Company Added.";

            return response;
        }

        public ApiResponseModel UpdateTenant(TenantViewModel Request, Guid changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();

            var tenant = _db.Tenants.Where(t => t.Id == Request.Id).FirstOrDefault();

            tenant.UpdatedDate = DateTime.UtcNow;
            tenant.UpdatedBy = changesMadeBy;
            tenant.DbName = Request.DbName;
            tenant.TenantKey = Request.TenantKey;

            _db.Entry(tenant).State = EntityState.Modified;

            _db.Tenants.Update(tenant);

            _db.SaveChanges();

            response.Message = "Company Details Updated.";

            return response;
        }

        public ApiResponseModel DeleteTenant(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();

            var tenantData = _db.Tenants.Where(t => t.Id == Id).FirstOrDefault();

            if (tenantData != null)
            {
                tenantData.IsDeleted = true;

                _db.Entry(tenantData).State = EntityState.Modified;

                _db.Update(tenantData);
                _db.SaveChanges();

                response.Message = "Company Details Deleted.";

            }
            else
            {
                response.Message = "Company details not found!";
            }

            return response;
        }

    }
}
