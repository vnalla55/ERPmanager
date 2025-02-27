using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class JobClassTypeController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<JobClassTypeController> _logger;
        private readonly IJobClassTypeRepo _jobClassRepo;
        private readonly IClaimsHelper _claimsHelper;

        public JobClassTypeController(ILogger<JobClassTypeController> logger, IJobClassTypeRepo jobClassRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _jobClassRepo = jobClassRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllJobClassType
        /// <summary>
        /// Retrieves a list of all job class types based on the specified search criteria.
        /// </summary>
        /// <param name="request">An object containing search criteria for filtering job class types.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found for the given criteria.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of job class types in the response data.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpPost]
        [Route("GetAllJobClassType")]
        public IActionResult GetAllJobClassType([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobClassRepo.GetAllJobClassType(request);
                if (result != null)
                {
                    response.Data = result.Data;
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

                _logger.LogError($"JobClassTypeController GetAllJobClassType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add
        /// <summary>
        /// Adds a new job class type and returns the result of the operation.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if the operation does not create a record (though this seems unlikely for an add operation).
        /// <br/>On successful addition, returns <see cref="HttpStatusCode.OK"/> with the details of the added job class type in the response data.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobClassRepo.Add();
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
                _logger.LogError($"JobClassTypeController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a job class type based on the provided data.
        /// </summary>
        /// <param name="request">The <see cref="JobClassTypeViewModel"/> containing the job class type data to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request data is invalid (e.g., if the name is missing).
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if a job class type with the same name already exists.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// <br/>On successful save or update, returns <see cref="HttpStatusCode.OK"/> with the result of the save operation in the response data.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] JobClassTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.JobClassTypeName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _jobClassRepo.IsDuplicateJobClassTypeName(request.JobClassTypeName, request.JobClassTypeId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Job Type Name {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.JobClassTypeId != Guid.Empty)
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
                response = _jobClassRepo.SaveJobClassType(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobClassTypeController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific job class type for editing based on the provided ID.
        /// </summary>
        /// <param name="jobClassTypeId">The unique identifier of the job class type to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the job class type details for the specified ID.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is empty or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the job class type.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the job class type details in the response data.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid jobClassTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (jobClassTypeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobClassRepo.GetJobClassType(jobClassTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobClassTypeController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a specific job class type based on the provided ID.
        /// </summary>
        /// <param name="jobClassTypeId">The unique identifier of the job class type to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the deletion operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is empty or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// <br/>On successful deletion, returns <see cref="HttpStatusCode.OK"/> with a confirmation message.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid jobClassTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (jobClassTypeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobClassRepo.DeleteJobClassType(jobClassTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobClassTypeController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        [HttpPost]
        [Route("AllDelete")]
        public IActionResult AllDelete([FromBody] List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!ids.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response = _jobClassRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobClassTypeController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        [HttpPost]
        [Route("FillBillingTypeBasedOnBranch")]
        public IActionResult FillBillingTypeBasedOnBranch([FromBody] List<long> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!ids.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response = _jobClassRepo.FillBillingTypeBasedOnBranch(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobClassTypeController FillBillingTypeBasedOnBranch - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region JobClassTypeNameFilter
        /// <summary>
        /// Retrieves a list of job class type names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of job class type names.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("JobClassTypeNameFilter")]
        public IActionResult JobClassTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobClassRepo.JobClassTypeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobClassTypeController JobClassTypeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetApproveBy

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with approveby dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetApproveBy")]
        public IActionResult GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobClassRepo.GetApproveBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCategoryController GetApproveBy - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _jobClassRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobClassTypeController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
    }
}
