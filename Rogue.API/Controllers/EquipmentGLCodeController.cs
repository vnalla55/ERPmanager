using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class EquipmentGLCodeController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<EquipmentGLCodeController> _logger;
        private readonly IEquipmentGLCodeRepo _equipmentGLCodeRepo;
        private readonly IClaimsHelper _claimsHelper;

        public EquipmentGLCodeController(ILogger<EquipmentGLCodeController> logger, IEquipmentGLCodeRepo equipmentGLCodeRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _equipmentGLCodeRepo = equipmentGLCodeRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllEquipmentGLCode

        /// <summary>
        /// Get all equipment gl code from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all equipment gl code if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllEquipmentGLCode")]
        public IActionResult GetAllEquipmentGLCode([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _equipmentGLCodeRepo.GetAllEquipmentGLCode(request);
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

                _logger.LogError($"EquipmentGLCodeController GetAllEquipmentGLCode - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update equipment gl code in database.
        /// </summary>
        /// <param name="request"><see cref="EquipmentGLCodeViewModel"/>The EquipmentGLCode model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update equipment gl code message.
        /// - A 500 status code with an error message if an exception occurs.
        /// - A 208 status code and response with Equipment GL Code already exist.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public async Task<IActionResult> Save([FromBody] EquipmentGLCodeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.GLCode) || string.IsNullOrEmpty(request.GLName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _equipmentGLCodeRepo.IsDuplicateEquipmentGLCode(request.GLCode, request.GLName, request.EquipmentGLCodeId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Equipment GL Code {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.EquipmentGLCodeId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = await _equipmentGLCodeRepo.SaveEquipmentGLCode(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentGLCodeController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Get equipment gl code by perticular equipment gl code id from database.
        /// </summary>
        /// <param name="equipmentGLCodeId">The EquipmentGLCode identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the account detail type data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string equipmentGLCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(equipmentGLCodeId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _equipmentGLCodeRepo.GetEquipmentGLCode(equipmentGLCodeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentGLCodeController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        /// <summary>
        /// Delete equipment gl code by perticular equipment gl code id from database.
        /// </summary>
        /// <param name="equipmentGLCodeId">The EquipmentGLCode identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty or no value.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public async Task<IActionResult> Delete(string equipmentGLCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(equipmentGLCodeId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = await _equipmentGLCodeRepo.DeleteEquipmentGLCode(equipmentGLCodeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentGLCodeController Delete - {ex}");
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
                response = _equipmentGLCodeRepo.Add();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentGLCodeController Add - {ex}");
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
        [Route("AddGLcodeForBill")]
        public IActionResult AddGLcodeForBill()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _equipmentGLCodeRepo.AddGLcodeForBill();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentGLCodeController Add - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllAccountType

        /// <summary>
        /// Get all account type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with account type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllAccountType")]
        public IActionResult GetAllAccountType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _equipmentGLCodeRepo.GetAllAccountType();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentGLCodeController GetAllAccountType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllAccountSubType

        /// <summary>
        /// Get all sub account type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with account type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllAccountSubType")]
        public IActionResult GetAllAccountSubType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _equipmentGLCodeRepo.GetAllAccountSubType();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentGLCodeController GetAllSubType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllAccountDetailType

        /// <summary>
        /// Get all account detail type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with account detail type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllAccountDetailType")]
        public IActionResult GetAllAccountDetailType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _equipmentGLCodeRepo.GetAllAccountDetailType();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentGLCodeController GetAllAccountDetailType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region GetApproveBy

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with approveby dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetApproveBy")]
        public IActionResult GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _equipmentGLCodeRepo.GetApproveBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentGLCodeController GetApproveBy - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeApprovedStatus
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _equipmentGLCodeRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ImportExcelSave
        /// <summary>
        /// Imports and saves a list of cutomer price from an Excel file.
        /// </summary>
        /// <param name="request">A list of <see cref="CustomerPriceSheetDetailListViewModel"/> representing the holidays to be imported and saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the import operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the import process.
        /// </returns>
        [HttpPost]
        [Route("ImportExcelSave")]
        public IActionResult ImportExcelSave([FromBody] List<EquipmentGLCodeImportViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _equipmentGLCodeRepo.ImportExcelSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        [HttpPost]
        [Route("AllDelete")]
        public async Task<IActionResult> AllDelete([FromBody] List<Guid> GlIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!GlIds.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response =await _equipmentGLCodeRepo.AllDeleteEquipmentGLCode(GlIds);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentGLCodeController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
