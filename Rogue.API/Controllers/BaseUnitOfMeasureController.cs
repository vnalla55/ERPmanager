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
    public class BaseUnitOfMeasureController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<BaseUnitOfMeasureController> _logger;
        private readonly IBaseUnitOfMeasureRepo _baseUnitOfMeasureRepo;
        private readonly IClaimsHelper _claimsHelper;

        public BaseUnitOfMeasureController(ILogger<BaseUnitOfMeasureController> logger, IBaseUnitOfMeasureRepo baseUnitOfMeasureRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _baseUnitOfMeasureRepo = baseUnitOfMeasureRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllBaseUnitOfMeasure

        /// <summary>
        /// Get all base unit of measure from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all base unit of measure if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllBaseUnitOfMeasure")]
        public IActionResult GetAllBaseUnitOfMeasure([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _baseUnitOfMeasureRepo.GetAllBaseUnitOfMeasure(request);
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

                _logger.LogError($"BaseUnitOfMeasureController GetAllBaseUnitOfMeasure - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update base unit of measure in database.
        /// </summary>
        /// <param name="request"><see cref="BaseUnitOfMeasureViewModel"/>The BaseUnitOfMeasureViewModel model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update base unit of measure message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] BaseUnitOfMeasureViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.BaseUnitName) || request.MeasureTypeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.BaseUnitOfMeasureId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                }
                response = _baseUnitOfMeasureRepo.SaveBaseUnitOfMeasure(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BaseUnitOfMeasureController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get base unit of measure by perticular base unit of measure id from database.
        /// </summary>
        /// <param name="baseUnitOfMeasureId">The BaseUnitOfMeasureMaster identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the base unit of measure data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid baseUnitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (baseUnitOfMeasureId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _baseUnitOfMeasureRepo.GetBaseUnitOfMeasure(baseUnitOfMeasureId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BaseUnitOfMeasureController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        /// <summary>
        /// Delete base unit of measure by perticular base unit of measure id from database.
        /// </summary>
        /// <param name="baseUnitOfMeasureId">The BaseUnitOfMeasureMaster identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid baseUnitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (baseUnitOfMeasureId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _baseUnitOfMeasureRepo.DeleteBaseUnitOfMeasure(baseUnitOfMeasureId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BaseUnitOfMeasureController Delete - {ex}");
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
                var result = _baseUnitOfMeasureRepo.AddBaseUnitOfMeasure();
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
                _logger.LogError($"BaseUnitOfMeasureController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region FillBaseUnitOfMeasure By measureTypeId

        /// <summary>
        /// Fill dropdown of base unit of measure based on measure type id.
        /// </summary>
        /// <param name="measureTypeId">The MeasureTypeId identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 200 status code if the retrieval is successful, with base unit of measure dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("FillBaseUnitOfMeasure")]
        public IActionResult FillBaseUnitOfMeasure(Guid measureTypeId)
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
                response = _baseUnitOfMeasureRepo.FillBaseUnitOfMeasure(measureTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UnitOfMeasureController FillBaseUnitOfMeasure - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region BaseUnitNameFilter

        /// <summary>
        /// This is use for grid column baseunitname dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with baseunitname dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BaseUnitNameFilter")]
        public IActionResult BaseUnitNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _baseUnitOfMeasureRepo.BaseUnitNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BaseUnitOfMeasureController BaseUnitNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region MeasureTypeNameFilter

        /// <summary>
        /// This is use for grid column measuretypename dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with measuretypename dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("MeasureTypeNameFilter")]
        public IActionResult MeasureTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _baseUnitOfMeasureRepo.MeasureTypeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BaseUnitOfMeasureController MeasureTypeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
