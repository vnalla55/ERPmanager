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
    public class EquipmentPaymentMethodController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<EquipmentPaymentMethodController> _logger;
        private readonly IEquipmentPaymentMethodRepo _equipmentPaymentMethodRepo;
        private readonly IClaimsHelper _claimsHelper;

        public EquipmentPaymentMethodController(ILogger<EquipmentPaymentMethodController> logger, IEquipmentPaymentMethodRepo equipmentPaymentMethodRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _equipmentPaymentMethodRepo = equipmentPaymentMethodRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllEquipmentPaymentMethod
        /// <summary>
        /// Retrieves a list of equipment payment methods based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search request model containing filter criteria for fetching the equipment payment methods.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of equipment payment methods if found.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpPost]
        [Route("GetAllEquipmentPaymentMethod")]
        public IActionResult GetAllEquipmentPaymentMethod([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _equipmentPaymentMethodRepo.GetAllEquipmentPaymentMethod(request);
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

                _logger.LogError($"EquipmentPaymentMethodController GetAllEquipmentPaymentMethod - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves the equipment payment method details. If the payment method ID is provided, it updates the existing record; otherwise, it creates a new record.
        /// </summary>
        /// <param name="request">The equipment payment method view model containing the details to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the save operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or invalid input values are provided.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if the payment method name already exists.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] EquipmentPaymentMethodViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.PaymentMethodName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _equipmentPaymentMethodRepo.IsDuplicateEquipmentPaymentMethod(request.PaymentMethodName, request.EquipmentPaymentId, request.PaymentLocationId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Payment Method {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.EquipmentPaymentId != Guid.Empty)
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
                response = _equipmentPaymentMethodRepo.SaveEquipmentPaymentMethod(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentPaymentMethodController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of an equipment payment method based on the provided ID.
        /// </summary>
        /// <param name="equipmentPaymentId">The ID of the equipment payment method to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the equipment payment ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string equipmentPaymentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(equipmentPaymentId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _equipmentPaymentMethodRepo.GetEquipmentPaymentMethod(equipmentPaymentId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentPaymentMethodController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes an equipment payment method based on the provided ID.
        /// </summary>
        /// <param name="equipmentPaymentId">The ID of the equipment payment method to be deleted.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the deletion operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="equipmentPaymentId"/> is an empty GUID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid equipmentPaymentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (equipmentPaymentId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _equipmentPaymentMethodRepo.DeleteEquipmentPaymentMethod(equipmentPaymentId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentPaymentMethodController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add
        /// <summary>
        /// Retrieves the initial data required for adding a new equipment payment method.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the retrieval operation.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no record is found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _equipmentPaymentMethodRepo.Add();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentPaymentMethodController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region PaymentMethodNameFilter
        /// <summary>
        /// Retrieves a list of equipment payment method names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the retrieval operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("PaymentMethodNameFilter")]
        public IActionResult PaymentMethodNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _equipmentPaymentMethodRepo.PaymentMethodNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentPaymentMethodController PaymentMethodNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region PaymentLocationNameFilter
        /// <summary>
        /// Retrieves a list of equipment payment location names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the retrieval operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("PaymentLocationNameFilter")]
        public IActionResult PaymentLocationNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _equipmentPaymentMethodRepo.PaymentLocationNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EquipmentPaymentMethodController PaymentLocationNameFilter - {ex}");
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
                response = _equipmentPaymentMethodRepo.GetApproveBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCategoryController GetApproveBy - {ex}");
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
                response = _equipmentPaymentMethodRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
