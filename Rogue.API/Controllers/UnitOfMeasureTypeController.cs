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
    public class UnitOfMeasureTypeController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<UnitOfMeasureTypeController> _logger;
        private readonly IUnitOfMeasureTypeRepo _unitOfMeasureTypeRepo;
        private readonly IClaimsHelper _claimsHelper;

        public UnitOfMeasureTypeController(ILogger<UnitOfMeasureTypeController> logger, IUnitOfMeasureTypeRepo unitOfMeasureTypeRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _unitOfMeasureTypeRepo = unitOfMeasureTypeRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllUnitOfMeasureType
        /// <summary>
        /// Retrieves a list of unit of measure types based on the search criteria provided.
        /// </summary>
        /// <param name="request">The search criteria used to filter the unit of measure types.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of unit of measure types if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllUnitOfMeasureType")]
        public IActionResult GetAllUnitOfMeasureType([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _unitOfMeasureTypeRepo.GetAllUnitOfMeasureType(request);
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

                _logger.LogError($"UnitOfMeasureTypeController GetAllUnitOfMeasureType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves a unit of measure type based on the provided details.
        /// </summary>
        /// <param name="request">The details of the unit of measure type to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the save operation is successful.
        /// - A 400 status code if the request is invalid (e.g., missing required fields).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] UnitOfMeasureTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.MeasureTypeName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.MeasureTypeId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                }
                response = _unitOfMeasureTypeRepo.SaveUnitOfMeasureType(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UnitOfMeasureTypeController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a unit of measure type for editing based on its ID.
        /// </summary>
        /// <param name="measureTypeId">The ID of the unit of measure type to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the details of the unit of measure type if found.
        /// - A 400 status code if the ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid measureTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (measureTypeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _unitOfMeasureTypeRepo.GetUnitOfMeasureType(measureTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UnitOfMeasureTypeController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a unit of measure type based on its ID.
        /// </summary>
        /// <param name="measureTypeId">The ID of the unit of measure type to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the delete operation is successful.
        /// - A 400 status code if the ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid measureTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (measureTypeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _unitOfMeasureTypeRepo.DeleteUnitOfMeasureType(measureTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UnitOfMeasureTypeController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region UnitOfMeasureTypeNameFilter
        /// <summary>
        /// Retrieves a list of unit of measure type names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of unit of measure type names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("UnitOfMeasureTypeNameFilter")]
        public IActionResult UnitOfMeasureTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _unitOfMeasureTypeRepo.UnitOfMeasureTypeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UnitOfMeasureTypeController UnitOfMeasureTypeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
