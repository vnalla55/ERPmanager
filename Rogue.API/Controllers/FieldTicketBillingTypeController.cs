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
    public class FieldTicketBillingTypeController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<FieldTicketBillingTypeController> _logger;
        private readonly IFieldTicketBillingTypeRepo _fieldTicketBillingTypeRepo;
        private readonly IClaimsHelper _claimsHelper;

        public FieldTicketBillingTypeController(ILogger<FieldTicketBillingTypeController> logger, IFieldTicketBillingTypeRepo equipmentGLCodeRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _fieldTicketBillingTypeRepo = equipmentGLCodeRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllFieldTicketBillingType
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
        [Route("GetAllFieldTicketBillingType")]
        public IActionResult GetAllFieldTicketBillingType([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _fieldTicketBillingTypeRepo.GetAllFieldTicketBillingType(request);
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

                _logger.LogError($"FieldTicketBillingTypeController GetAllFieldTicketBillingType - {ex}");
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
                var result = _fieldTicketBillingTypeRepo.Add();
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
        /// A <see cref="FieldTicketBillingTypeViewModel"/> containing the details of the field ticket billing type to be saved.
        /// </param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the save operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request data is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if a duplicate field ticket billing type name is found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save process.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] FieldTicketBillingTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.BillingTypeName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _fieldTicketBillingTypeRepo.IsDuplicateFieldTicketBillingType(request.BillingTypeName, request.BillingTypeId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Field Ticket Billing Type Name {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.BillingTypeId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _fieldTicketBillingTypeRepo.SaveFieldTicketBillingType(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBillingTypeController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific field ticket billing type for editing based on the provided ID.
        /// </summary>
        /// <param name="fieldTicketBillingTypeId">
        /// A string representing the unique ID of the field ticket billing type to be edited.
        /// </param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the field ticket billing type details.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string fieldTicketBillingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(fieldTicketBillingTypeId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _fieldTicketBillingTypeRepo.GetFieldTicketBillingType(fieldTicketBillingTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBillingTypeController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a specific field ticket billing type based on the provided ID.
        /// </summary>
        /// <param name="fieldTicketBillingTypeId">
        /// A string representing the unique ID of the field ticket billing type to be deleted.
        /// </param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the success or failure of the deletion process.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string fieldTicketBillingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(fieldTicketBillingTypeId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _fieldTicketBillingTypeRepo.DeleteFieldTicketBillingType(fieldTicketBillingTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBillingTypeController Delete - {ex}");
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
                response = _fieldTicketBillingTypeRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBillingTypeController AllDelete - {ex}");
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
                response = _fieldTicketBillingTypeRepo.BillingTypeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBillingTypeController BillingTypeNameFilter - {ex}");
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
                response = _fieldTicketBillingTypeRepo.BillingTypeCodeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FieldTicketBillingTypeController BillingTypeCodeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
