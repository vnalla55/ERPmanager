using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ApprovalsHistorysController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<UserController> _logger;
        private readonly IApprovalsHistorysRepo _workFlowApprovalRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IHostEnvironment _hostEnvironment;

        public ApprovalsHistorysController(ILogger<UserController> logger, IApprovalsHistorysRepo workFlowApprovalRepo, IClaimsHelper claimsHelper, IHostEnvironment hostEnvironment)
        {
            _logger = logger;
            _workFlowApprovalRepo = workFlowApprovalRepo;
            _claimsHelper = claimsHelper;
            _hostEnvironment = hostEnvironment;
        }
        #endregion
      

        #region Get Approvals Historys List

        /// <summary>
        /// Get all work flow approval from database
        /// </summary>
        /// <param name="History"><see cref="SearchHistoryModel"/>Search History model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with work flow approval if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetApprovalsHistorysList")]
        public IActionResult GetApprovalsHistorysList([FromBody] SearchRequestModel History)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _workFlowApprovalRepo.GetApprovalsHistorysRepoList(History,Guid.Parse(userId));
                if (response != null)
                {
                    response.Data = response.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ApprovalsHistorysController GetApprovalsHistorysList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region Approval Type Filter
        /// <summary>
        /// Retrieves a list of approval types for filtering.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of approval types if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("ApprovalTypeFilter")]
        public IActionResult ApprovalTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _workFlowApprovalRepo.ApprovalTypeFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ApprovalsHistorysController ApprovalTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
