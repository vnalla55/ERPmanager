using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.DBModels;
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
    public class HaulerManagementController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<HaulerManagementController> _logger;
        private readonly IHaulerManagementRepo _haulerManagementRepo;
        private readonly IClaimsHelper _claimsHelper;

        public HaulerManagementController(ILogger<HaulerManagementController> logger, IHaulerManagementRepo haulerManagementRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _haulerManagementRepo = haulerManagementRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllHauler
        /// <summary>
        /// Retrieves a list of all haulers based on the search criteria provided in the request.
        /// </summary>
        /// <param name="request">The search criteria for retrieving haulers.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of haulers that match the search criteria.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetAllHauler")]
        public IActionResult GetAllHauler([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _haulerManagementRepo.GetAllHauler(request);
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

                _logger.LogError($"HaulerManagementController GetAllHauler - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a hauler record based on the provided details.
        /// </summary>
        /// <param name="request">The details of the hauler to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save or update operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if a duplicate record is found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save or update process.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] HaulerViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.HaulerName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicateRecord = _haulerManagementRepo.IsDuplicateHauler(request.HaulerName, request.Id);
                if (isDuplicateRecord)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = "Record already exists!";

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
                response = _haulerManagementRepo.SaveHauler(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HaulerManagementController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific hauler based on the provided hauler ID.
        /// </summary>
        /// <param name="haulerId">The ID of the hauler to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the requested hauler.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the hauler ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string haulerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(haulerId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _haulerManagementRepo.GetHauler(haulerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HaulerManagementController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a hauler based on the provided hauler ID.
        /// </summary>
        /// <param name="haulerId">The ID of the hauler to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the hauler ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string haulerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(haulerId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _haulerManagementRepo.DeleteHauler(haulerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HaulerManagementController Delete - {ex}");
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
                response = _haulerManagementRepo.AllDeleteHauler(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HaulerManagementController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
