using System.Net;
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Rogue.Common.DBModels;
using Rogue.API.IRepository;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Security.Claims;
using Rogue.API.Helpers;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class TenantController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<TenantController> _logger;
        private readonly ITenantRepo _tenantRepo;
        private readonly IClaimsHelper _claimsHelper;


        public TenantController(ILogger<TenantController> logger, ITenantRepo userRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _tenantRepo = userRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        [HttpPost]
        [Route("GetAllTenant")]
        public IActionResult GetAllCompany([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _tenantRepo.GetAllTenant(request);
                if (result != null)
                {
                    response = result;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TenantController GetAllTenant - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("GetByTenantId")]
        public IActionResult GetByTenantId(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(Id))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _tenantRepo.GetTenantById(Guid.Parse(Id));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TenantController GetByTenantId - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] TenantViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.DbName) || string.IsNullOrEmpty(request.TenantKey))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                if (request.Id == Guid.Empty)
                {
                    response = _tenantRepo.CreateTenant(request, Guid.Parse(userId));
                } else
                {
                    response = _tenantRepo.UpdateTenant(request, Guid.Parse(userId));
                }
                
               
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {                
                response = _tenantRepo.DeleteTenant(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TenantController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

    }
}
