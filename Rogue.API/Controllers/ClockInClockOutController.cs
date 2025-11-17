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
    public class ClockInClockOutController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ClockInClockOutController> _logger;
        private readonly IClockInClockOutRepo _clockInClockOutRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ClockInClockOutController(ILogger<ClockInClockOutController> logger, IClockInClockOutRepo clockInClockOutRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _clockInClockOutRepo = clockInClockOutRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllClockInClockOut

        /// <summary>
        /// Get all clock in clock out from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all clock in clock out if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllClockInClockOut")]
        public IActionResult GetAllClockInClockOut([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _clockInClockOutRepo.GetAllClockInClockOut(request);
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

                _logger.LogError($"ClockInClockOutController GetAllClockInClockOut - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _clockInClockOutRepo.Add();
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update clock in clock out in database.
        /// </summary>
        /// <param name="request"><see cref="ClockInClockOutModel"/>The ClockInClockOut model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update clock in clock out message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] ClockInClockOutModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.EmployeeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }


                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != 0)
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
                response = _clockInClockOutRepo.Save(request, changesMadeby, userId);

            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ClockInClockOutController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get clock in clock out by perticular clock in clock out id from database.
        /// </summary>
        /// <param name="Id">The ClockInClockOut identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is less than or eqaul to 0.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the clock in clock out data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _clockInClockOutRepo.GetById(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ClockInClockOutController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeApprovedStatus

        /// <summary>
        /// Change clock in clock out status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input response with bad request.
        /// - A 200 status code if the retrieval is successful, with clock in clock out status changed  to approve or reject successfully in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.NewId == 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _clockInClockOutRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
                response = result;

            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete

        /// <summary>
        /// Delete clock in clock out by perticular clock in clock out id from database.
        /// </summary>
        /// <param name="Id">The ClockInClockOut identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is less than or equal to 0.
        /// - A 404 status code if the ID is wrong.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _clockInClockOutRepo.Delete(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ClockInClockOutController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region FillSupervisorName

        /// <summary>
        /// Fill Users based on his Supervisor
        /// </summary>
        /// <param name="Id">The SupervisorName identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 200 status code if the retrieval is successful, with Users based on his Supervisor dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("FillSupervisorName")]
        public IActionResult FillSupervisorName(Guid Id)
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
                response = _clockInClockOutRepo.FillSupervisorName(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ClockInClockOutController FillSupervisorName - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region Dropdown Filter

        #region ClockInClockOutEmployeeNameFilter

        /// <summary>
        /// This is use for grid column clock in clock out employee name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with employee name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ClockInClockOutEmployeeNameFilter")]
        public IActionResult ClockInClockOutEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _clockInClockOutRepo.ClockInClockOutEmployeeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ClockInClockOut ClockInClockOutEmployeeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ClockInClockOutSupervisorFilter

        /// <summary>
        /// This is use for grid column clock in clock out supervisor dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with supervisor dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ClockInClockOutSupervisorFilter")]
        public IActionResult ClockInClockOutSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _clockInClockOutRepo.ClockInClockOutSupervisorFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ClockInClockOut ClockInClockOutSupervisorFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion 

        #endregion
    }
}
