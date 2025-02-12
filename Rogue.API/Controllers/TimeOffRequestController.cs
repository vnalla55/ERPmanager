using Microsoft.AspNetCore.Authorization;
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
    [Authorize]
    public class TimeOffRequestController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<TimeOffRequestController> _logger;
        private readonly ITimeOffRequestRepo _timeOffRequestRepo;
        private readonly IClaimsHelper _claimsHelper;

        public TimeOffRequestController(ILogger<TimeOffRequestController> logger, ITimeOffRequestRepo timeOffRequestRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _timeOffRequestRepo = timeOffRequestRepo;
            _claimsHelper = claimsHelper;
        }

        #endregion

        #region GetTimeOffRequests
        /// <summary>
        /// Retrieves a list of time off requests.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of pay scheduler names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetTimeOffRequests")]
        public IActionResult GetTimeOffRequests([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _timeOffRequestRepo.GetTimeOffRequests(request, Guid.Parse(userId));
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

                _logger.LogError($"TimeOffRequestController GetTimeOffRequests - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Retrieves drop down data for new time off request based on the user ID extracted from claims.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the time off request details if successful.
        /// - A 404 status code if no record is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _timeOffRequestRepo.Add(Guid.Parse(userId));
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
                _logger.LogError($"AFENumberController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a time off request based on the provided details.
        /// </summary>
        /// <param name="request">The time off request details to save or update.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the operation is successful.
        /// - A 400 status code if the provided data is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] TimeOffRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.EmployeeId == Guid.Empty || request.StartDate == null || request.StartDate == DateTime.MinValue || request.EndDate == null || request.EndDate == DateTime.MinValue || request.ReasonId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    //request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    //request.CreatedDate = DateTime.UtcNow;
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _timeOffRequestRepo.SaveTimeOffRequest(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TimeOffRequestController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a time off request based on the provided ID.
        /// </summary>
        /// <param name="id">The unique identifier of the time off request to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the time off request details if successful.
        /// - A 400 status code if the ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _timeOffRequestRepo.GetTimeOffRequest(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a time off request based on the provided ID.
        /// </summary>
        /// <param name="id">The unique identifier of the time off request to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the deletion is successful.
        /// - A 400 status code if the ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _timeOffRequestRepo.DeleteTimeOffRequest(id, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TimeOffRequestController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the approved or reject status of a time off request based on the provided data.
        /// </summary>
        /// <param name="request">An instance of <see cref="ApproveRejectViewModel"/> containing the details to update.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the updated result if the operation is successful.
        /// - A 400 status code if the input is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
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
                var result = _timeOffRequestRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
                response = result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequestController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region GetReasonsByEmployeeId
        /// <summary>
        /// Retrieves the list of leave reasons for time off requests based on the employee ID.
        /// </summary>
        /// <param name="employeeId">The ID of the employee for whom to retrieve the reasons.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of reasons if successful.
        /// - A 400 status code if the employee ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetReasonsByEmployeeId")]
        public IActionResult GetReasonsByEmployeeId(Guid employeeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (employeeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _timeOffRequestRepo.GetReasonsByEmployeeId(employeeId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region TimeOffRequestEmployeeNameFilter
        /// <summary>
        /// Retrieves a list of employee names for time off requests based on the current user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of employee names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("TimeOffRequestEmployeeNameFilter")]
        public IActionResult TimeOffRequestEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _timeOffRequestRepo.TimeOffRequestEmployeeNameFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TimeOffRequest TimeOffRequestEmployeeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region TimeOffRequestTimeOffTypeFilter
        /// <summary>
        /// Retrieves a list of time off types for the current user.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of time off types if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("TimeOffRequestTimeOffTypeFilter")]
        public IActionResult TimeOffRequestTimeOffTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _timeOffRequestRepo.TimeOffRequestTimeOffTypeFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TimeOffRequest TimeOffRequestTimeOffTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
