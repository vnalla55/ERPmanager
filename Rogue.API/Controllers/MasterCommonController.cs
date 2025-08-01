using System.Net;
using System.Security.Claims;
using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Rogue.API.Helpers;
using Rogue.API.IRepository;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class MasterCommonController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<MasterCommonController> _logger;
        private readonly IMasterCommonRepo _masterCommonRepo;
        private readonly IClaimsHelper _claimsHelper;

        public MasterCommonController(ILogger<MasterCommonController> logger, IMasterCommonRepo masterCommonRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _masterCommonRepo = masterCommonRepo;
           _claimsHelper = claimsHelper;
        }
        #endregion

        [HttpGet]
        [Route("GetGridViewColumnDynamic")]
        public IActionResult GetGridViewColumnDynamic(string gridName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(gridName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                //var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _masterCommonRepo.GetGridViewColumnDynamic(gridName);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetGridViewColumnDynamic - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
