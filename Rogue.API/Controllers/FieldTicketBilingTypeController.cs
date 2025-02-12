using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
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
    public class FieldTicketBilingTypeController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<FieldTicketBilingTypeController> _logger;
        private readonly IFieldTicketBilingTypeRepo _fieldTicketBilingTypeRepo;
        private readonly IClaimsHelper _claimsHelper;

        public FieldTicketBilingTypeController(ILogger<FieldTicketBilingTypeController> logger, IFieldTicketBilingTypeRepo equipmentGLCodeRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _fieldTicketBilingTypeRepo = equipmentGLCodeRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllFieldTicketBilingType
        /// <summary>
        /// Retrieves a list of field ticket billing types based on the specified search criteria.
        /// </summary>
        /// <param name="request">The search criteria for filtering the field ticket billing types.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of field ticket billing types.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetAllFieldTicketBilingType")]
        public IActionResult GetAllFieldTicketBilingType([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _fieldTicketBilingTypeRepo.GetAllFieldTicketBilingType(request);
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

                _logger.LogError($"FieldTicketBilingTypeController GetAllFieldTicketBilingType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region Add
        /// <summary>
        /// Retrieves necessary data for adding a new field ticket billing type.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the data required for adding a new field ticket billing type.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _fieldTicketBilingTypeRepo.Add();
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
        /// Saves a new or existing field ticket billing type based on the provided request data.
        /// </summary>
        /// <param name="request">
        /// A <see cref="FieldTicketBilingTypeViewModel"/> containing the details of the field ticket billing type to be saved.
        /// </param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the save operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request data is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if a duplicate field ticket billing type name is found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save process.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] FieldTicketBilingTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.BilingTypeName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _fieldTicketBilingTypeRepo.IsDuplicateFieldTicketBilingType(request.BilingTypeName, request.BilingTypeId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Field Ticket Biling Type Name {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.BilingTypeId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _fieldTicketBilingTypeRepo.SaveFieldTicketBilingType(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBilingTypeController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific field ticket billing type for editing based on the provided ID.
        /// </summary>
        /// <param name="fieldTicketBilingTypeId">
        /// A string representing the unique ID of the field ticket billing type to be edited.
        /// </param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the field ticket billing type details.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string fieldTicketBilingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(fieldTicketBilingTypeId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _fieldTicketBilingTypeRepo.GetFieldTicketBilingType(fieldTicketBilingTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBilingTypeController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a specific field ticket billing type based on the provided ID.
        /// </summary>
        /// <param name="fieldTicketBilingTypeId">
        /// A string representing the unique ID of the field ticket billing type to be deleted.
        /// </param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the success or failure of the deletion process.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string fieldTicketBilingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(fieldTicketBilingTypeId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _fieldTicketBilingTypeRepo.DeleteFieldTicketBilingType(fieldTicketBilingTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBilingTypeController Delete - {ex}");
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
                response = _fieldTicketBilingTypeRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBilingTypeController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region BillingTypeNameFilter
        /// <summary>
        /// Retrieves a list of available billing type names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of billing type names.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("BillingTypeNameFilter")]
        public IActionResult BillingTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _fieldTicketBilingTypeRepo.BillingTypeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBilingTypeController BillingTypeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region BillingTypeCodeNameFilter
        /// <summary>
        /// Retrieves a list of available billing type codes and names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of billing type codes and names.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("BillingTypeCodeNameFilter")]
        public IActionResult BillingTypeCodeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _fieldTicketBilingTypeRepo.BillingTypeCodeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBilingTypeController BillingTypeCodeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
