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
    public class DocumentLocationController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<DocumentLocationController> _logger;
        private readonly IDocumentLocationRepo _documentLocationRepo;
        private readonly IClaimsHelper _claimsHelper;

        public DocumentLocationController(ILogger<DocumentLocationController> logger, IDocumentLocationRepo documentLocationRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _documentLocationRepo = documentLocationRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllDocumentLocation

        /// <summary>
        /// Get all document location from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all document location if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllDocumentLocation")]
        public IActionResult GetAllDocumentLocation([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _documentLocationRepo.GetAllDocumentLocation(request);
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

                _logger.LogError($"DocumentLocationController GetAllDocumentLocation - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update document location in database.
        /// </summary>
        /// <param name="request"><see cref="DocumentLocationViewModel"/>The DocumentLocation model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update document location message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] DocumentLocationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.DocumentLocationName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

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
                response = _documentLocationRepo.SaveDocumentLocation(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"DocumentLocationController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get document location by perticular afe document location id from database.
        /// </summary>
        /// <param name="id">The DocumentLocation identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the document location data in the response.
        /// - A 500 status code if an exception occurs.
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
                response = _documentLocationRepo.GetDocumentLocation(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"DocumentLocationController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        /// <summary>
        /// Delete document location by perticular id from database.
        /// </summary>
        /// <param name="id">The DocumentLocation identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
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
                response = _documentLocationRepo.DeleteDocumentLocation(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"DocumentLocationController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

    }
}
