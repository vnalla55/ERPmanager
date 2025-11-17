using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Net;
using System.Security.Claims;
using System;
using Microsoft.Extensions.Logging;
using Rogue.API.Repository;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProjectCustomerApprovalController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ProjectCustomerApprovalController> _logger;
        private readonly IProjectRepo _projectRepo;

        public ProjectCustomerApprovalController(ILogger<ProjectCustomerApprovalController> logger, IProjectRepo projectRepo)
        {
            _logger = logger;
            _projectRepo = projectRepo;
        }
        #endregion

        #region ChangeCustomerApprovedStatus
        /// <summary>
        /// Changes the customer approved or reject status of a project based on the provided request data.
        /// </summary>
        /// <param name="request">An object containing the approval status and related details for the project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null, the Id is empty, or the status is rejected without a reason.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the status change process.
        /// </returns>
        [HttpPost]
        [Route("ChangeCustomerApprovedStatus")]
        public IActionResult ChangeCustomerApprovedStatus(ApproveRejectViewModel request)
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
                response = _projectRepo.ChangeCustomerApprovedStatus(request);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController ChangeCustomerApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region GetQuoteCustomerApprovalData
        /// <summary>
        /// Retrieves the details of Quote Customer Approval Data.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project to be edited.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the project details.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the projectId is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetQuoteCustomerApprovalData")]
        public IActionResult GetQuoteCustomerApprovalData(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetQuoteCustomerApprovalData(projectId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController GetQuoteCustomerApprovalData - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
