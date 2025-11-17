using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class TimeSheetReportController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<AFENumberController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly ITimeSheetReportRepo _timeSheetReportRepo;

        public TimeSheetReportController(ILogger<AFENumberController> logger, ITimeSheetReportRepo timeSheetReportRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _timeSheetReportRepo = timeSheetReportRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Add
        /// <summary>
        /// Retrieves data for adding a time sheet report based on the provided pay schedule ID.
        /// </summary>
        /// <param name="payScheduleId">The ID of the pay schedule to retrieve data for.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the data if successful.
        /// - A 404 status code if no record is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add(Guid payScheduleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _timeSheetReportRepo.Add(payScheduleId);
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
                _logger.LogError($"TimeSheetReportController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetAllWithPay
        /// <summary>
        /// Retrieves all time sheet reports with pay details based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria to filter the time sheet reports.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of time sheet reports if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllWithPay")]
        public IActionResult GetAllWithPay([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _timeSheetReportRepo.GetAllTimeSheetWithPay(request);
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

                _logger.LogError($"TimeSheetReportController GetAllWithPay - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllWithoutPay
        /// <summary>
        /// Retrieves all time sheet reports without pay details based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria to filter the time sheet reports.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of time sheet reports if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllWithoutPay")]
        public IActionResult GetAllWithoutPay([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _timeSheetReportRepo.GetAllTimeSheetWithoutPay(request);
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

                _logger.LogError($"TimeSheetReportController GetAllWithoutPay - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        /// <summary>
        /// Retrieves detailed time sheet information for a specific employee based on the provided parameters.
        /// </summary>
        /// <param name="empId">The unique identifier of the employee.</param>
        /// <param name="PayScheduleDetailId">The unique identifier of the pay schedule detail.</param>
        /// <param name="timeSheetDate">The date of the time sheet to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the time sheet details if successful.
        /// - A 404 status code if no record is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("EmployeeTimesheetDetail")]
        public IActionResult EmployeeTimesheetDetail(Guid empId, Guid PayScheduleDetailId, DateTime timeSheetDate)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _timeSheetReportRepo.EmployeeTimeSheetDetail(empId, PayScheduleDetailId, timeSheetDate);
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
                _logger.LogError($"TimeSheetReportController EmployeeTimesheetDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #region TimesheetReportPaySchedulerNameFilter
        /// <summary>
        /// Retrieves a list of pay scheduler names for filtering time sheet reports.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of pay scheduler names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("TimesheetReportPaySchedulerNameFilter")]
        public IActionResult TimesheetReportPaySchedulerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _timeSheetReportRepo.TimesheetReportPaySchedulerNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TimeSheetReportController TimesheetReportPaySchedulerNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
