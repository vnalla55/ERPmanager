using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class MileageSettingController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<MileageSettingController> _logger;
        private readonly IMileageSettingRepo _MileageSettingRepo;
        private readonly IClaimsHelper _claimsHelper;

        public MileageSettingController(ILogger<MileageSettingController> logger, IMileageSettingRepo MileageSettingRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _MileageSettingRepo = MileageSettingRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllMileageSetting
        /// <summary>
        /// Retrieves all mileage settings based on the search criteria provided in the request.
        /// </summary>
        /// <param name="request">The search criteria for retrieving mileage settings.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the retrieved mileage settings or a message indicating no records were found.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records match the search criteria, or <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpPost]
        [Route("GetAllMileageSetting")]
        public IActionResult GetAllMileageSetting([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _MileageSettingRepo.GetAllMileageSetting(request);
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

                _logger.LogError($"MileageSettingController GetAllMileageSetting - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a mileage setting based on the provided details in the request.
        /// </summary>
        /// <param name="request">The details of the mileage setting to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided details are invalid or incomplete.
        /// Returns <see cref="HttpStatusCode.AlreadyReported"/> if a duplicate record is detected.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] MileageSettingViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Name) || string.IsNullOrEmpty(request.Billable) || request.RatePerMile <= 0 || request.CustomerIds.Count() <= 0) //|| request.UOMId == Guid.Empty
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicateRecord = _MileageSettingRepo.IsDuplicateOnboardingTemplate(request.Name, request.Id);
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
                response = _MileageSettingRepo.SaveMileageSetting(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"MileageSettingController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves a mileage setting based on the provided ID for editing purposes.
        /// </summary>
        /// <param name="Id">The ID of the mileage setting to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the mileage setting details or a message indicating no record was found.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is invalid or missing.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(Id))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _MileageSettingRepo.GetMileageSetting(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"MileageSettingController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a mileage setting based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the mileage setting to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is invalid or missing.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the delete operation.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(Id))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _MileageSettingRepo.DeleteMileageSetting(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"MileageSettingController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Retrieves data required for adding a new mileage setting like Customer list.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the data necessary for adding a new mileage setting.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no data is found for the add operation.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _MileageSettingRepo.Add();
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
                _logger.LogError($"MileageSettingController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the approved or reject status of a mileage setting.
        /// </summary>
        /// <param name="request">An <see cref="ApproveRejectViewModel"/> containing the details of the approval or rejection, including the ID, approval status, and optional rejection reason.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation. 
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required fields.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the status change operation.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.Id == Guid.Empty || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _MileageSettingRepo.ChangeApprovedStatus(request, userId);
                response = result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageSettingController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region MileageSettingNameFilter
        /// <summary>
        /// Retrieves a list of mileage setting names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of mileage setting names.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("MileageSettingNameFilter")]
        public IActionResult MileageSettingNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _MileageSettingRepo.MileageSettingNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"MileageSettingController MileageSettingNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
