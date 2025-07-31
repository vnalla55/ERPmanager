using Rogue.API.Data;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.Repository
{
    public interface IMasterUserRepo
    {
        ApiResponseModel Login(SignInViewModel model);
        //List<UserTenantViewModel> GetUserTenants(Guid userId);
    }

    public class MasterUserRepo : IMasterUserRepo
    {
        private readonly MasterDbContext _db;

        public MasterUserRepo(MasterDbContext db)
        {
            _db = db;
        }

        public ApiResponseModel Login(SignInViewModel model)
        {
            var response = new ApiResponseModel();

            var user = _db.Users
                .FirstOrDefault(u => u.Email == model.EmailId && u.PasswordHash == model.Password);

            if (user == null)
            {
                response.Code = 400;
                response.Message = "Invalid email or password.";
                return response;
            }

            response.Code = 200;
            response.Data = new
            {
                User = user,
                Tenants = _db.UserTenants.Where(x => x.UserId == user.Id).ToList()
            };
            return response;
        }

        //public List<UserTenantViewModel> GetUserTenants(Guid userId)
        //{
        //    return (from ut in _db.UserTenants
        //            join t in _db.Tenants on ut.TenantId equals t.Id
        //            where ut.UserId == userId
        //            select new UserTenantViewModel
        //            {
        //                UserTenantId = ut.Id,
        //                TenantId = t.Id,
        //                TenantName = t.Name,
        //                ConnectionString = t.ConnectionString
        //            }).ToList();
        //}

    }

}
