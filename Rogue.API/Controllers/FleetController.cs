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
    public class FleetController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<FleetController> _logger;
        private readonly IFleetRepo _fleetRepo;
        private readonly IClaimsHelper _claimsHelper;

        public FleetController(ILogger<FleetController> logger, IFleetRepo fleetRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _fleetRepo = fleetRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllFleet
        /// <summary>
        /// Retrieves a list of fleets based on the specified search criteria.
        /// </summary>
        /// <param name="request">The <see cref="SearchRequestModel"/> containing the search parameters.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of fleets.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetAllFleet")]
        public IActionResult GetAllFleet([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _fleetRepo.GetAllFleet(request);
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

                _logger.LogError($"FleetController GetAllFleet - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add
        /// <summary>
        /// Adds a new fleet entry.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the added fleet entry.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if the fleet entry could not be added.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the addition process.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _fleetRepo.Add();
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
                _logger.LogError($"FleetController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or update a fleet entry.
        /// </summary>
        /// <param name="request">The <see cref="FleetViewModel"/> containing fleet details to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the saved fleet entry.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if the fleet name or user with the fleet already exists.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save process.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] FleetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.FleetName) || request.UserId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _fleetRepo.IsDuplicateFleet(request.FleetName, request.FleetId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Fleet Name {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var isUserWithFleetAdded = _fleetRepo.IsUserWithFleetAdded(request.UserId, request.FleetId);
                if (isUserWithFleetAdded)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"User with Fleet Name {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.FleetId > 0)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _fleetRepo.SaveFleet(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FleetController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the fleet details for editing based on the provided fleet ID.
        /// </summary>
        /// <param name="fleetId">The unique identifier of the fleet to be edited.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the fleet details.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the fleet ID is invalid (less than or equal to 0).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long fleetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (fleetId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _fleetRepo.GetFleet(fleetId);
                response.Data = result;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FleetController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes the fleet with the specified fleet ID.
        /// </summary>
        /// <param name="fleetId">The unique identifier of the fleet to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the outcome of the delete operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the fleet ID is invalid (less than or equal to 0).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the delete process.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(long fleetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (fleetId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _fleetRepo.DeleteFleet(fleetId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"FleetController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
