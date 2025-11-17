using Microsoft.AspNetCore.Mvc;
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
    public class MileageRequestController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<MileageRequestController> _logger;
        private readonly IMileageRequestRepo _mileageRequestRepo;
        private readonly IClaimsHelper _claimsHelper;

        public MileageRequestController(ILogger<MileageRequestController> logger, IMileageRequestRepo mileageRequestRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _mileageRequestRepo = mileageRequestRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Get All Records 
        /// <summary>
        /// Retrieves a list of mileage requests based on the specified search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter mileage requests.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of mileage requests.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpPost]
        [Route("GetAllMileageRequest")]
        public IActionResult GetAllMileageRequest([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _mileageRequestRepo.GetAllMileageRequest(request);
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

                _logger.LogError($"MileageRequest GetAllMileageRequest - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add
        /// <summary>
        /// Retrieves the default data needed to add a new mileage request like Employees,MileageSetting etc.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the default data for adding a mileage request.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _mileageRequestRepo.Add();
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequest Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        /// <summary>
        /// Retrieves the mileage setting for a specified ID.
        /// </summary>
        /// <param name="mileageSettingId">The ID of the mileage setting to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the mileage setting details.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is invalid or <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetMileageSetting")]
        public IActionResult GetMileageSetting(Guid mileageSettingId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (mileageSettingId == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _mileageRequestRepo.GetMileageSetting(mileageSettingId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"MileageRequest GetMileageRequest - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Save & Update
        /// <summary>
        /// Saves a mileage request. Creates a new record if the ID is empty, or updates an existing record if the ID is not empty.
        /// </summary>
        /// <param name="request">The mileage request details to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or if the employee ID is not provided.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] MileageRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.EmployeeId == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _mileageRequestRepo.SaveMileageRequest(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"MileageRequest Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves a mileage request by its ID for editing purposes.
        /// </summary>
        /// <param name="Id">The ID of the mileage request to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the mileage request details.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _mileageRequestRepo.GetMileageRequestByID(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"MileageRequest Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a mileage request by its ID.
        /// </summary>
        /// <param name="Id">The ID of the mileage request to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is null or empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the delete operation.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string Id)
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
                response = _mileageRequestRepo.DeleteMileageRequest(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"MileageRequest Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the approved or reject status of a mileage request.
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> containing the request details, including the ID, approval status, and optional rejection reason.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the status change operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid, such as missing ID or rejection reason without an appropriate status.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the status change operation.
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
                var result = _mileageRequestRepo.ChangeApprovedStatus(request, userId);
                response = result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequest ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetEmployeeFilter
        /// <summary>
        /// Retrieves a list of employee filters for mileage requests.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of employee filters.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("GetEmployeeFilter")]
        public IActionResult GetEmployeeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _mileageRequestRepo.GetEmployeeFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"MileageRequestController GetEmployeeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetMileageFilter
        /// <summary>
        /// Retrieves a list of mileage filters for mileage requests.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of mileage filters.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("GetMileageFilter")]
        public IActionResult GetMileageFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _mileageRequestRepo.GetMileageFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"MileageRequestController GetMileageFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
