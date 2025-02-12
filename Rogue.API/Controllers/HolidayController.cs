using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    public class HolidayController : ControllerBase
    {
        private readonly ILogger<HolidayController> _logger;
        private readonly IHolidayRepo _holidayRepo;
        private readonly IClaimsHelper _claimsHelper;

        public HolidayController(ILogger<HolidayController> logger, IHolidayRepo holidayRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _holidayRepo = holidayRepo;
            _claimsHelper = claimsHelper;

        }

        #region GetAllHolidays
        /// <summary>
        /// Retrieves a list of all holidays based on the specified search criteria.
        /// </summary>
        /// <param name="request">An object containing the search criteria for retrieving holidays.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing a list of holidays that match the search criteria.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no holidays are found based on the search criteria.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetAllHolidays")]
        public IActionResult GetAllHolidays([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _holidayRepo.GetAllHolidays(request);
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

                _logger.LogError($"HolidayController GetAllHolidays - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a holiday entry in the system.
        /// </summary>
        /// <param name="request">A <see cref="HolidayMasterViewModel"/> object containing the holiday details to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the save operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save process.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] HolidayMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Name))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _holidayRepo.SaveHoliday(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HolidayController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific holiday by its ID.
        /// </summary>
        /// <param name="Id">The ID of the holiday to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the holiday details.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is zero.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _holidayRepo.GetHoliday(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HolidayController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a specific holiday by its ID.
        /// </summary>
        /// <param name="Id">The ID of the holiday to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is zero.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _holidayRepo.DeleteHoliday(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HolidayController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ImportExcelSave
        /// <summary>
        /// Imports and saves a list of holidays from an Excel file.
        /// </summary>
        /// <param name="request">A list of <see cref="HolidayMasterViewModel"/> representing the holidays to be imported and saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the import operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the import process.
        /// </returns>
        [HttpPost]
        [Route("ImportExcelSave")]
        public IActionResult ImportExcelSave([FromBody] List<HolidayMasterViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _holidayRepo.ImportExcelSave(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HolidayController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetHolidayNameFilter
        /// <summary>
        /// Retrieves a filter for holiday names.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filter options for holiday names.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetHolidayNameFilter")]
        public IActionResult GetHolidayNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _holidayRepo.GetHolidayNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HolidayController GetHolidayNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
