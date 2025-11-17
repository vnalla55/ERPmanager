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
    public class ApprovalsRequestsController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<UserController> _logger;
        private readonly IApprovalsRequestsRepo _workFlowApprovalRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IHostEnvironment _hostEnvironment;

        public ApprovalsRequestsController(ILogger<UserController> logger, IApprovalsRequestsRepo workFlowApprovalRepo, IClaimsHelper claimsHelper, IHostEnvironment hostEnvironment)
        {
            _logger = logger;
            _workFlowApprovalRepo = workFlowApprovalRepo;
            _claimsHelper = claimsHelper;
            _hostEnvironment = hostEnvironment;
        }
        #endregion
      

        #region Get Approvals Requests List

        /// <summary>
        /// Get all work flow approval from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with work flow approval if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetApprovalsRequestsList")]
        public IActionResult GetApprovalsRequestsList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _workFlowApprovalRepo.GetApprovalsRequestsRepoList(request,Guid.Parse(userId));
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

                _logger.LogError($"ApprovalsRequestsController GetApprovalsRequestsList - {ex}");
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

                _logger.LogError($"ApprovalsRequestsController ApprovalTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region ChangeApprovedStatus
        /// <summary>
        /// Updates the approved or reject status of a approval request based on the provided request.
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> containing the approval request ID, approval status, and optional rejection reason.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required information.
        /// <br/>Returns <see cref="HttpStatusCode.OK"/> on successful update of the approval status.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.Id == Guid.Empty || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _workFlowApprovalRepo.ChangeApprovedStatus(request, Guid.Parse(userId),null);
                response = result;

            }
            catch (Exception ex)
            {
                _logger.LogError($"ApprovalsRequestsController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
      
        #endregion
    }
}
