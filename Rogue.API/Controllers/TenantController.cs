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

namespace Rogue.API.Controllers
{
    public class TenantController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<TenantController> _logger;
        private readonly ITenantRepo _tenantRepo;


        public TenantController(ILogger<TenantController> logger, ITenantRepo userRepo)
        {
            _logger = logger;
            _tenantRepo = userRepo;
        }
        #endregion

        [HttpPost]
        [Route("GetAllCompany")]
        public IActionResult GetAllCompany([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _tenantRepo.GetAllCompany();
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

                _logger.LogError($"TenantController GetAllCompany - {ex}");
            }
            return StatusCode(response.Code, response);
        }

    }
}
