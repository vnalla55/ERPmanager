using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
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
    public class PerDiemSettingController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<PerDiemSettingController> _logger;
        private readonly IPerDiemSettingRepo _perDiemSettingRepo;
        private readonly IClaimsHelper _claimsHelper;

        public PerDiemSettingController(ILogger<PerDiemSettingController> logger, IPerDiemSettingRepo perDiemSettingRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _perDiemSettingRepo = perDiemSettingRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllPerDiemSetting
        /// <summary>
        /// Retrieves a list of per diem settings based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter per diem settings.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the response with the list of per diem settings.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found based on the search criteria.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the data.
        /// </returns>
        [HttpPost]
        [Route("GetAllPerDiemSetting")]
        public IActionResult GetAllPerDiemSetting([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _perDiemSettingRepo.GetAllPerDiemSetting(request);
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

                _logger.LogError($"PerDiemSettingController GetAllPerDiemSetting - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a per diem setting based on the provided information.
        /// </summary>
        /// <param name="request">The per diem setting details to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the response with the status of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required fields.
        /// Returns <see cref="HttpStatusCode.AlreadyReported"/> if a duplicate record is detected.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] PerDiemSettingViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Name) || string.IsNullOrEmpty(request.Billable) || request.PayDiemRate <= 0 || request.CustomerId <= 0 || request.UOMId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicateRecord = _perDiemSettingRepo.IsDuplicatePerDiemSetting(request.Name, request.Id);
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
                response = _perDiemSettingRepo.SavePerDiemSetting(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemSettingController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a per diem setting for editing based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the per diem setting to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the response with the details of the per diem setting.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is invalid or missing.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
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
                response = _perDiemSettingRepo.GetPerDiemSetting(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemSettingController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a per diem setting based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the per diem setting to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the status of the delete operation.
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
                response = _perDiemSettingRepo.DeletePerDiemSetting(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemSettingController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Retrieves the data required for adding a new per diem setting like list of customer..
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the data needed to add a new per diem setting.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no data is found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the data.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _perDiemSettingRepo.Add();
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
                _logger.LogError($"PerDiemSettingController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the approved or reject status of a per diem setting.
        /// </summary>
        /// <param name="request">An instance of <see cref="ApproveRejectViewModel"/> containing the ID of the per diem setting to update, 
        /// the new approval status, and optionally a rejection reason if the status is rejected.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the status change operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid (e.g., missing required fields).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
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
                var result = _perDiemSettingRepo.ChangeApprovedStatus(request, userId);
                response = result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region PerDiemSettingNameFilter
        /// <summary>
        /// Retrieves a list of per diem setting names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of per diem setting names.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval.
        /// </returns>
        [HttpGet]
        [Route("PerDiemSettingNameFilter")]
        public IActionResult PerDiemSettingNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _perDiemSettingRepo.PerDiemSettingNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemSettingController PerDiemSettingNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region PerDiemSettingUOMFilter
        /// <summary>
        /// Retrieves a list of per diem setting units of measure (UOM) for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of UOMs for per diem settings.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval.
        /// </returns>
        [HttpGet]
        [Route("PerDiemSettingUOMFilter")]
        public IActionResult PerDiemSettingUOMFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _perDiemSettingRepo.PerDiemSettingUOMFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemSettingController PerDiemSettingUOMFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region PerDiemCustomerFilter
        /// <summary>
        /// Retrieves a list of per diem setting customers for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of customers for per diem settings.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval.
        /// </returns>
        [HttpGet]
        [Route("PerDiemCustomerFilter")]
        public IActionResult PerDiemCustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _perDiemSettingRepo.PerDiemCustomerFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemSettingController PerDiemCustomerFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion 
    }
}
