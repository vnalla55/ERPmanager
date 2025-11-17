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
    public class PerDiemRequestController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ItemClassController> _logger;
        private readonly IPerDiemRequestRepo _perDiemRequestRepo;
        private readonly IClaimsHelper _claimsHelper;

        public PerDiemRequestController(ILogger<ItemClassController> logger, IPerDiemRequestRepo perDiemRequestRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _perDiemRequestRepo = perDiemRequestRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Get All Records 
        /// <summary>
        /// Retrieves all per diem requests based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria for retrieving per diem requests.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing a list of per diem requests matching the search criteria.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval.
        /// </returns>
        [HttpPost]
        [Route("GetAllPerDiemRequest")]
        public IActionResult GetAllPerDiemRequest([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _perDiemRequestRepo.GetAllPerDiemRequest(request);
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

                _logger.LogError($"PerDiemRequest GetAllPerDiemRequest - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add
        /// <summary>
        /// Retrieves the data required for adding a new per diem request like list of Employee,PerDiem.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the data needed for adding a new per diem request.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _perDiemRequestRepo.Add();
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequest Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        /// <summary>
        /// Retrieves details of a specific per diem request by its unique identifier.
        /// </summary>
        /// <param name="perdiemId">The unique identifier of the per diem request.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the per diem request.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="perdiemId"/> is invalid or null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval.
        /// </returns>
        [HttpGet]
        [Route("GetPerDiem")]
        public IActionResult GetPerDiem(Guid perdiemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (perdiemId == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _perDiemRequestRepo.GetPerDiem(perdiemId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemRequest GetPerDiem - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Save & Update
        /// <summary>
        /// Saves a per diem request, either creating a new one or updating an existing record based on the provided request data.
        /// </summary>
        /// <param name="request">The <see cref="PerDiemRequestViewModel"/> containing the details of the per diem request to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="request"/> is null or <paramref name="request.EmployeeId"/> is null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] PerDiemRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.EmployeeId == null)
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
                response = _perDiemRequestRepo.SavePerDiemRequest(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemRequest Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a per diem request for editing by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the per diem request to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the per diem request.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="Id"/> is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _perDiemRequestRepo.GetPerDiemRequsetByID(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemRequest Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a per diem request by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the per diem request to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="Id"/> is null or empty.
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
                response = _perDiemRequestRepo.DeletePerDiemRequest(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemRequestController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the approved or reject status of a per diem request.
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> containing the details of the approval status change, including the reason if rejected.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the approval status change operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="request"/> is null, the <paramref name="request.Id"/> is empty, or if the status is rejected without a rejection reason.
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
                var result = _perDiemRequestRepo.ChangeApprovedStatus(request, userId);
                response = result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region PerDiemRequestEmployeeNameFilter
        /// <summary>
        /// Retrieves a list of employee names for filtering per diem requests.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the filter operation.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the filter retrieval.
        /// </returns>
        [HttpGet]
        [Route("PerDiemRequestEmployeeNameFilter")]
        public IActionResult PerDiemRequestEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _perDiemRequestRepo.PerDiemRequestEmployeeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemRequestController PerDiemRequestEmployeeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region PerDiemRequestNameFilter
        /// <summary>
        /// Retrieves a list of per diem request names for filtering.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the name filter operation.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the filter retrieval.
        /// </returns>
        [HttpGet]
        [Route("PerDiemRequestNameFilter")]
        public IActionResult PerDiemRequestNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _perDiemRequestRepo.PerDiemRequestNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemRequestController PerDiemRequestNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region PerDiemRequestUOMFilter
        /// <summary>
        /// Retrieves a list of units of measurement (UOM) for filtering per diem requests.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the UOM filter operation.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the filter retrieval.
        /// </returns>
        [HttpGet]
        [Route("PerDiemRequestUOMFilter")]
        public IActionResult PerDiemRequestUOMFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _perDiemRequestRepo.PerDiemRequestUOMFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemRequestController PerDiemRequestUOMFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region PerDiemJTFilter
        /// <summary>
        /// Retrieves a list of job ticket (JT) for filtering per diem requests.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the job type filter operation.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the filter retrieval.
        /// </returns>
        [HttpGet]
        [Route("PerDiemJTFilter")]
        public IActionResult PerDiemJTFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _perDiemRequestRepo.PerDiemJTFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerDiemRequestController PerDiemJTFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
