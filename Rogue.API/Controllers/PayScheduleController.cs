using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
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
    public class PayScheduleController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<PayScheduleController> _logger;
        private readonly IPayScheduleRepo _payScheduleRepo;
        private readonly IClaimsHelper _claimsHelper;

        public PayScheduleController(ILogger<PayScheduleController> logger, IPayScheduleRepo haulerManagementRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _payScheduleRepo = haulerManagementRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllPaySchedule
        /// <summary>
        /// Retrieves all pay schedules based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria for retrieving pay schedules.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the pay schedule retrieval operation.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpPost]
        [Route("GetAllPaySchedule")]
        public IActionResult GetAllPaySchedule([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _payScheduleRepo.GetAllPaySchedule(request);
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

                _logger.LogError($"PayScheduleController GetAllPaySchedule - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves a pay schedule to the database. Updates an existing record or creates a new one based on the provided details.
        /// </summary>
        /// <param name="request">The pay schedule details to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid (e.g., null or missing required fields).
        /// Returns <see cref="HttpStatusCode.AlreadyReported"/> if a duplicate record is detected.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] PayScheduleViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.PayScheduleName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicateRecord = _payScheduleRepo.IsDuplicatePaySchedule(request.PayScheduleName, request.PayScheduleId);
                if (isDuplicateRecord)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = "Record already exists!";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.PayScheduleId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _payScheduleRepo.SavePaySchedule(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PayScheduleController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves a pay schedule by its ID for editing purposes.
        /// </summary>
        /// <param name="payScheduleId">The ID of the pay schedule to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid (e.g., Guid.Empty).
        /// Returns <see cref="HttpStatusCode.NotFound"/> if the pay schedule with the specified ID does not exist.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid payScheduleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (payScheduleId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _payScheduleRepo.GetPaySchedule(payScheduleId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PayScheduleController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a pay schedule based on the provided ID.
        /// </summary>
        /// <param name="payScheduleId">The ID of the pay schedule to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid (e.g., Guid.Empty).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the delete operation.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid payScheduleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (payScheduleId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _payScheduleRepo.DeletePaySchedule(payScheduleId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PayScheduleController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
        /// <summary>
        /// Retrieves a list of employees assigned to a specific pay schedule based on the provided pay schedule ID.
        /// </summary>
        /// <param name="payScheduleId">The ID of the pay schedule for which the assigned employees are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid (e.g., Guid.Empty).
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no employees are found for the given pay schedule ID.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpGet]
        [Route("GetEmployeeAssignedList")]
        public IActionResult GetEmployeeAssignedList(Guid payScheduleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (payScheduleId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _payScheduleRepo.GetEmployeeAssignedList(payScheduleId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PayScheduleController GetEmployeeAssignedList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
