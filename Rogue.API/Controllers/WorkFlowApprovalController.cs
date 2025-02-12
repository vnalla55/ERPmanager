using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class WorkFlowApprovalController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<UserController> _logger;
        private readonly IWorkFlowApprovalRepo _workFlowApprovalRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IHostEnvironment _hostEnvironment;

        public WorkFlowApprovalController(ILogger<UserController> logger, IWorkFlowApprovalRepo workFlowApprovalRepo, IClaimsHelper claimsHelper, IHostEnvironment hostEnvironment)
        {
            _logger = logger;
            _workFlowApprovalRepo = workFlowApprovalRepo;
            _claimsHelper = claimsHelper;
            _hostEnvironment = hostEnvironment;
        }
        #endregion


        #region Create Approval
        /// <summary>
        /// Retrieves the necessary data to create a new approval request.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no data is found for adding a new approval request.
        /// <br/>On successful retrieval, returns the data required to create a new approval request with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _workFlowApprovalRepo.Add();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalController Create - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }


        /// <summary>
        /// Retrieves the necessary data to create a new approval request Criteria.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no data is found for adding a new approval request Criteria.
        /// <br/>On successful retrieval, returns the data required to create a new approval request with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("ApprovalCriteriaById")]
        public IActionResult ApprovalCriteriaById(int typeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _workFlowApprovalRepo.GetApprovalCriteriaByID(typeId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalController ApprovalCriteriaById - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get Work Flow Approval List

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
        [Route("GetWorkFlowApprovalList")]
        public IActionResult GetWorkFlowApprovalList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _workFlowApprovalRepo.GetWorkFlowApprovalList(request,Guid.Parse(userId));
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

                _logger.LogError($"WorkFlowApprovalController GetWorkFlowApprovalList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        /// <summary>
        /// Deletes a specific Work Flow Approval record by Id.
        /// </summary>
        /// <param name="id">The unique identifier for the Work Flow Approval record to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the deletion is successful.
        /// - A 400 status code if the id is invalid.
        /// - A 404 status code if the Work Flow Approval record is not found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(int id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id <=0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _workFlowApprovalRepo.DeleteWorkFlowApproval(id,Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"WorkFlowApprovalController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }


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

                _logger.LogError($"WorkFlowApproval ApprovalTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a work flow approval request based on the provided request data.
        /// </summary>
        /// <param name="request">An object containing the work flow approval request details to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save process.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] WorkFlowApprovalRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != null)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _workFlowApprovalRepo.SaveWFApproval(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region Edit => GetById

        /// <summary>
        /// Get bid class by perticular  bid class id from database.
        /// </summary>
        /// <param name="bidClassId">The BidClass identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the bid class data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(int id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _workFlowApprovalRepo.GetWorkFlowApproval(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"WorkFlowApproval Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region Branch Mapping Data
        /// <summary>
        /// Retrieves the branch mapping data for a specified branch location.
        /// </summary>
        /// <param name="branchLocationId">The unique identifier for the branch location.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no branch mapping data is found for the given branch location ID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the branch mapping data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillBranchMappingData")]
        public IActionResult FillBranchMappingData(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _workFlowApprovalRepo.FillBranchMappingData(branchLocationId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalController FillBranchMappingData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Department Mapping Data
        /// <summary>
        /// Retrieves the Department mapping data for a specified Department.
        /// </summary>
        /// <param name="deptIds">The unique identifier for the Department.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no branch mapping data is found for the given Department ID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the branch mapping data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillDepartmentUsersData")]
        public IActionResult FillDepartmentUsersData(string deptIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _workFlowApprovalRepo.FillDeptUsersData(deptIds);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalController FillDepartmentUsersData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetCustomerData
        /// <summary>
        /// Retrieves customer data based on the provided identifiers and location details.
        /// </summary>
        /// <param name="customerId">The unique identifier for the customer.</param>
        /// <param name="jobClassTypeId">The unique identifier for the job class type.</param>
        /// <param name="leaseLocationId">The unique identifier for the lease location.</param>
        /// <param name="branchLocationId">The unique identifier for the branch location.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the customer ID is invalid (less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the customer data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetCustomerData")]
        public IActionResult GetCustomerData(string customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(customerId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _workFlowApprovalRepo.GetCustomerData(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobBidController GetCustomerData - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region FillBidClass
        /// <summary>
        /// Retrieves bid class information for a specified project.
        /// </summary>
        /// <param name="projectId">The unique identifier for the project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if <paramref name="projectId"/> is empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the bid class data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillBidClass")]
        public IActionResult FillBidClass(string projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(projectId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _workFlowApprovalRepo.FillBidClass(projectId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController FillBidClass - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region FillBidItem
        /// <summary>
        /// Retrieves a list of bid items associated with a specified project and bid class.
        /// </summary>
        /// <param name="projectId">The unique identifier for the project.</param>
        /// <param name="bidClassId">The unique identifier for the bid class.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if <paramref name="projectId"/> or <paramref name="bidClassId"/> is an empty GUID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the bid item data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>

        [HttpGet]
        [Route("FillBidItem")]
        public IActionResult FillBidItem(string projectId, string bidClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(projectId) || string.IsNullOrEmpty(bidClassId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _workFlowApprovalRepo.FillBidItem(projectId, bidClassId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController FillBidItem - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill Project
        /// <summary>
        /// Retrieves a list of projects associated with a specified customer.
        /// </summary>
        /// <param name="custId">The unique identifier for the customer.</param>
        /// <param name="type">The type of projects to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if <paramref name="custId"/> is less than or equal to 0.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the project data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillCustomerProjects")]
        public IActionResult FillCustomerProjects(string custId, string type)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(custId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _workFlowApprovalRepo.FillProject(custId, type);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController FillCustomerProjects - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
