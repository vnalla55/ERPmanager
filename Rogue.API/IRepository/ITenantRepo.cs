using System;
using Rogue.Common.Models;

namespace Rogue.API.IRepository
{
    public interface ITenantRepo
    {
        ApiResponseModel GetAllTenant(SearchRequestModel searchRequest);

        public ApiResponseModel GetTenantById(Guid Id);

        public ApiResponseModel CreateTenant(TenantViewModel Request, Guid changesMadeBy);

        public ApiResponseModel UpdateTenant(TenantViewModel Request, Guid changesMadeBy);

        public ApiResponseModel DeleteTenant(Guid Id);
    }
}
