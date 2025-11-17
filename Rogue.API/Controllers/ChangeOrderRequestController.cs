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
    public class ChangeOrderRequestController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ChangeOrderRequestController> _logger;
        private readonly IChangeOrderRequestRepo _changeOrderRequestRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ChangeOrderRequestController(ILogger<ChangeOrderRequestController> logger, IChangeOrderRequestRepo changeOrderRequestRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _changeOrderRequestRepo = changeOrderRequestRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region AddChangeOrderRequestItem

        /// <summary>
        /// Get basic details for add new change order request
        /// </summary>
        /// <param name="changeOrderId">Change order id</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with basic details for add new change order in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("AddChangeOrderRequestItem")]
        public IActionResult AddChangeOrderRequestItem(Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _changeOrderRequestRepo.AddChangeOrderRequestItem(changeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController AddChangeOrderRequestItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddEditEmployee

        /// <summary>
        /// Add or edit employee detail in employee section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">template change order id</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the change order id is empty guid.
        /// - A 200 status code if the retrieval is successful, with add or edit employee detail data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("AddEditEmployee")]
        public IActionResult AddEditEmployee(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.AddEditEmployee(changeOrderId, detailTableId, templatechangeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController AddEditEmployee - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddEditFleet

        /// <summary>
        /// Add or edit fleet detail in fleet section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">template change order id</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the change order id is empty guid.
        /// - A 200 status code if the retrieval is successful, with the Add or edit fleet detail data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("AddEditFleet")]
        public IActionResult AddEditFleet(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.AddEditFleet(changeOrderId, detailTableId, templatechangeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController AddEditFleet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddEditEquipment

        /// <summary>
        /// Add or edit equipment detail in equipment section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the change order id is empty guid.
        /// - A 200 status code if the retrieval is successful, with the Add or edit equipment detail data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("AddEditEquipment")]
        public IActionResult AddEditEquipment(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.AddEditEquipment(changeOrderId, detailTableId, templatechangeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController AddEditEquipment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddEditHaul

        /// <summary>
        /// Add or edit haul detail in haul section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the change order id is empty guid.
        /// - A 200 status code if the retrieval is successful, with the Add or edit haul detail data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("AddEditHaul")]
        public IActionResult AddEditHaul(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.AddEditHaul(changeOrderId, detailTableId, templatechangeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController AddEditHaul - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddEditService

        /// <summary>
        /// Add or edit service detail in service section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the change order id is empty guid.
        /// - A 200 status code if the retrieval is successful, with the Add or edit service detail data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("AddEditService")]
        public IActionResult AddEditService(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.AddEditService(changeOrderId, detailTableId, templatechangeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController AddEditService - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddEditMaterial

        /// <summary>
        /// Add or edit material detail in material section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the change order id is empty guid.
        /// - A 200 status code if the retrieval is successful, with the Add or edit material detail data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("AddEditMaterial")]
        public IActionResult AddEditMaterial(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.AddEditMaterial(changeOrderId, detailTableId, templatechangeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController AddEditMaterial - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddEditAsset

        /// <summary>
        /// Add or edit asset detail in asset section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="tabType">tab type like hauler,equipment,materialmservice etc..</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the change order id is empty guid or tabtype have no value or empty.
        /// - A 200 status code if the retrieval is successful, with the Add or edit material detail data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("AddEditAsset")]
        public IActionResult AddEditAsset(Guid changeOrderId, Guid detailTableId, string tabType, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty || string.IsNullOrEmpty(tabType))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.AddEditAsset(changeOrderId, detailTableId, tabType, templatechangeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController AddEditFleet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetCustomerUOMForEmployee

        /// <summary>
        /// Get customer UOM for employee
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the Customer identifier is less then or zero Or ItemCode identifier is empty guid.
        /// - A 200 status code if the retrieval is successful, with customer UOM dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetCustomerUOMForEmployee")]
        public IActionResult GetCustomerUOMForEmployee(long customerId, Guid itemCodeId, Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0 || itemCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.GetCustomerUOMForEmployee(customerId, itemCodeId, changeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController GetCustomerUOMForEmployee - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetEmployeeRateForChangeOrder

        /// <summary>
        /// Get employee rate for change order based on change order id,employee id,item code id,UOM customer and vendor id.
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="employeeId">The Employee identifier.</param>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOMCustomerVendor identifier.</param>
        /// <param name="extraMarkup">change order extra markup.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the Change Order identifier is empty guid or Employee identifier is empty guid.
        /// - A 200 status code if the retrieval is successful, with employee rate in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetEmployeeRateForChangeOrder")]
        public IActionResult GetEmployeeRateForChangeOrder(Guid changeOrderId, Guid employeeId, Guid itemCodeId, Guid UOMForCustomerAndVendorId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty || employeeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.GetEmployeeRateForChangeOrder(changeOrderId, employeeId, itemCodeId, UOMForCustomerAndVendorId, extraMarkup);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController changeOrderId - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetItemRateForChangeOrder

        /// <summary>
        /// Get item rate for change order
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOM identifier for customer and vendor.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values.
        /// - A 200 status code if the retrieval is successful, with item rate for change order in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetItemRateForChangeOrder")]
        public IActionResult GetItemRateForChangeOrder(Guid changeOrderId, long vendorId, Guid assignAssetId, Guid rateTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty || vendorId <= 0 || assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.GetItemRateForChangeOrder(changeOrderId, vendorId, assignAssetId, rateTypeId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController GetItemRateForChangeOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetUnitPriceForItem

        /// <summary>
        /// Get unit price for item
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <param name="itemId">The Item Code identifier.</param>
        /// <param name="vendorUOMId">The Vendor UOM identifier.</param>
        /// <param name="customerUOMId">The Customer UOM identifier.</param>
        /// <param name="extraMarkup">The extra markup.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values.
        /// - A 200 status code if the retrieval is successful, with unit price for item in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetUnitPriceForItem")]
        public IActionResult GetUnitPriceForItem(Guid changeOrderId, long vendorId, Guid itemId, Guid vendorUOMId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty || vendorId <= 0 || itemId == Guid.Empty /*|| vendorUOMId == Guid.Empty*/)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.GetUnitPriceForItem(changeOrderId, vendorId, itemId, vendorUOMId, customerUOMId, extraMarkup);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController GetUnitPriceForItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetRawUnitCostForAsset

        /// <summary>
        /// Get raw unit cost for asset
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values.
        /// - A 200 status code if the retrieval is successful, with raw unit cost for asset in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetRawUnitCostForAsset")]
        public IActionResult GetRawUnitCostForAsset(Guid assignAssetId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.GetRawUnitCostForAsset(assignAssetId, customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController GetRawUnitCostForAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetUnitPriceForAsset

        /// <summary>
        /// Get unit price for asset
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="customerUOMId">The Customer UOM identifier.</param>
        /// <param name="extraMarkup">Extra markup</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values.
        /// - A 200 status code if the retrieval is successful, with unit price for asset in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        /// </returns>
        [HttpGet]
        [Route("GetUnitPriceForAsset")]
        public IActionResult GetUnitPriceForAsset(Guid changeOrderId, Guid assignAssetId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty || assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.GetUnitPriceForAsset(changeOrderId, assignAssetId, customerUOMId, extraMarkup);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController GetUnitPriceForAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddChangeOrderRequest

        /// <summary>
        /// Get basic details for add new change order
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with basic details for add new change order in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("AddChangeOrderRequest")]
        public IActionResult AddChangeOrderRequest()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _changeOrderRequestRepo.AddChangeOrderRequest();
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
                _logger.LogError($"ChangeOrderRequestController AddChangeOrderRequest - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update chane order in database.
        /// </summary>
        /// <param name="request"><see cref="ChangeOrderRequestViewModel"/>The ChangeOrderRequest model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with insert or update chane order message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveChangeOrderRequest")]
        public IActionResult SaveChangeOrderRequest([FromBody] ChangeOrderRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ChangeOrderId != Guid.Empty)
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
                response = _changeOrderRequestRepo.SaveChangeOrderRequest(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController SaveChangeOrderRequest - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetChangeOrderRequests

        /// <summary>
        /// Get all change order request from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all change order request if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetChangeOrderRequests")]
        public IActionResult GetChangeOrderRequests([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _changeOrderRequestRepo.GetChangeOrderRequests(request);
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

                _logger.LogError($"ChangeOrderRequestController GetProjects - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region UpdateChangeOrderRequestStatus

        /// <summary>
        /// Update change order request to it's status
        /// </summary>
        /// <param name="request"><see cref="ChangeOrderRequestDetailViewModel"/>The ChangeOrderRequestDetail model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if bad request.
        /// - A 200 status code and response with Change Order Request Updated Successfully message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("UpdateChangeOrderRequestStatus")]
        public IActionResult UpdateChangeOrderRequestStatus([FromBody] ChangeOrderRequestDetailViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request.ChangeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _changeOrderRequestRepo.UpdateChangeOrderRequestStatus(request, Guid.Parse(userId), changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController UpdateChangeOrderRequestStatus - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region EditChangeOrderRequest

        /// <summary>
        /// Get change order request based on perticular change order request id.
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if bad request.
        /// - A 200 status code if the retrieval is successful, with the change order request data in the response.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("EditChangeOrderRequest")]
        public IActionResult EditChangeOrderRequest(Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.GetChangeOrderRequest(changeOrderId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController EditChangeOrderRequest - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeOrderBidItemList

        /// <summary>
        /// Get all bid items based on perticular change order request id.
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the Change Order identifier is empty guid.
        /// - A 200 status code if the retrieval is successful, with all bid items dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ChangeOrderBidItemList")]
        public IActionResult ChangeOrderBidItemList(Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.ChangeOrderBidItemList(changeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController ChangeOrderBidItemList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeApprovedStatus

        /// <summary>
        /// Change change order status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectProjectViewModel"/> object in status, reject reason and AFENumber identifier</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input response with bad request.
        /// - A 200 status code if the retrieval is successful, with Change order status changed  to approve or reject successfully in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpPost]
        [Route("ChangeOrderRequestApprovedStatus")]
        public IActionResult ChangeOrderRequestApprovedStatus(ApproveRejectProjectViewModel request)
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
                response = _changeOrderRequestRepo.ChangeOrderRequestApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController ChangeOrderRequestApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeOrderRequestCustomerApprovedStatus

        /// <summary>
        /// Change change request customer status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input response with bad request.
        /// - A 200 status code if the retrieval is successful, with Change order status changed  to approve or reject successfully in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpPost]
        [Route("ChangeOrderRequestCustomerApprovedStatus")]
        public IActionResult ChangeOrderRequestCustomerApprovedStatus(ApproveRejectViewModel request)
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
                response = _changeOrderRequestRepo.ChangeOrderRequestCustomerApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController ChangeOrderRequestCustomerApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region SaveChangeOrderRequestJobItems

        /// <summary>
        /// Insert change order items in database.
        /// </summary>
        /// <param name="request"><see cref="ChangeOrderRequestItemViewModel"/>The ChangeOrderRequestItem model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input with bad request response.
        /// - A 200 status code and response with Insert change order items message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveChangeOrderRequestJobItems")]
        public IActionResult SaveChangeOrderRequestJobItems([FromBody] ChangeOrderRequestItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                request.UpdatedBy = Guid.Parse(userId);
                request.UpdatedDate = DateTime.UtcNow;
                response = _changeOrderRequestRepo.SaveChangeOrderRequestJobItems(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController SaveChangeOrderRequestJobItems - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region EditChangeOrderJobItems

        /// <summary>
        /// Get change order job items based on change order id, bid class id and bid item id.
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="bidClassId">The Bid Class identifier.</param>
        /// <param name="bidItemId">The Bid Item identifier.</param>
        /// <param name="templatechangeOrderId">The Change Order Template identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 404 status code if invalid data pass.
        /// - A 200 status code if the retrieval is successful, with the change order job items data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("EditChangeOrderJobItems")]
        public IActionResult EditChangeOrderJobItems(Guid changeOrderId, Guid bidClassId, Guid bidItemId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty || bidClassId == Guid.Empty || bidItemId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.EditChangeOrderJobItems(changeOrderId, bidClassId, bidItemId, templatechangeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController EditChangeOrderJobItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DeleteJobBid

        /// <summary>
        /// Delete change order job bid
        /// </summary>
        /// <param name="jobBidId">The Change Order Bid Item identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is wrong.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("DeleteChangeOrderJobBid")]
        public IActionResult DeleteChangeOrderJobBid(Guid jobBidId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (jobBidId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _changeOrderRequestRepo.DeleteChangeOrderJobBid(jobBidId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController DeleteChangeOrderJobBid - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Quote Detail

        /// <summary>
        /// Get quote detail by change order id,
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="isSubTotalOnly">Pass flag for with subtotal or without subtotal</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is wrong.
        /// - A 200 status code if the retrieval is successful, with the quote detail data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetQuoteDetail")]
        public IActionResult GetQuoteDetail(Guid changeOrderId, bool isSubTotalOnly)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string currentUserName = firstName + ' ' + lastName;
                response = _changeOrderRequestRepo.GetQuoteDetail(changeOrderId, isSubTotalOnly, currentUserName);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController GetQuoteDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Send Quote Template

        /// <summary>
        /// Change Order Quotation send to the customer email 
        /// </summary>
        /// <param name="request">The <see cref="ChangeOrderQuoteOptionsViewModel"/> object of ChangeOrderQuoteOptions model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the input invalid response with bad request.
        /// - A 404 status code if the ChangeOrderId is invalid.
        /// - A 200 status code if the retrieval is successful, then send email to customer with change Order Quotation attached file.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("SendQuoteTemplate")]
        public IActionResult SendQuoteTemplate(ChangeOrderQuoteOptionsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.ChangeOrderId == Guid.Empty || request.PdfFileBytes == null || request.PdfFileBytes.Length < 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.SendQuoteTemplate(request);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController SendQuoteTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region LoadChangeOrderTemplate

        /// <summary>
        /// Get existing change order template based template id.
        /// </summary>
        /// <param name="templateId">The Change Order Template identifier.</param>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the invalid input response with bad request.
        /// - A 404 status code if the templateId is wrong.
        /// - A 200 status code if the retrieval is successful, with existing change order templates data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("LoadChangeOrderTemplate")]
        public IActionResult LoadChangeOrderTemplate(Guid templateId, Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (templateId == Guid.Empty || changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.LoadChangeOrderTemplate(templateId, changeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController LoadChangeOrderTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region LoadChangeOrderTaskTemplate

        /// <summary>
        /// Get existing change order template based template id.
        /// </summary>
        /// <param name="templateId">The Change Order Template identifier.</param>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the invalid input response with bad request.
        /// - A 404 status code if the templateId is wrong.
        /// - A 200 status code if the retrieval is successful, with existing change order templates data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("LoadChangeOrderTaskTemplate")]
        public IActionResult LoadChangeOrderTaskTemplate(Guid templateId, Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (templateId == Guid.Empty || changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.LoadChangeOrderTaskTemplate(templateId, changeOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestController LoadChangeOrderTaskTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        /// <summary>
        /// Get project details based on project id
        /// </summary>
        /// <param name="projectId">The Project identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the account detail type data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetProjectDetail")]
        public IActionResult GetProjectDetail(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderRequestRepo.GetProjectDetail(projectId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController GetProjectDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region ChangeOrderNameFilter

        /// <summary>
        /// This is use for grid column change order name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with order name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ChangeOrderNameFilter")]
        public IActionResult ChangeOrderNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _changeOrderRequestRepo.ChangeOrderNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController ChangeOrderNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeOrderProjectNameFilter

        /// <summary>
        /// This is use for grid column change order project name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with change order project name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ChangeOrderProjectNameFilter")]
        public IActionResult ChangeOrderProjectNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _changeOrderRequestRepo.ChangeOrderProjectNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController ChangeOrderProjectNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeOrderCustomerNameFilter

        /// <summary>
        /// This is use for grid column customer name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with customer name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ChangeOrderCustomerNameFilter")]
        public IActionResult ChangeOrderCustomerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _changeOrderRequestRepo.ChangeOrderCustomerNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController ChangeOrderCustomerNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeOrderContactNameFilter

        /// <summary>
        /// This is use for grid column contact name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with contact name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ChangeOrderContactNameFilter")]
        public IActionResult OnboardingTemplateNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _changeOrderRequestRepo.ChangeOrderContactNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequestController ChangeOrderContactNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Get all change order billing from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all change order billing if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetChangeOrderBilling")]
        public IActionResult GetChangeOrderBilling([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _changeOrderRequestRepo.GetChangeOrderBilling(request);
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

                _logger.LogError($"ChangeOrderRequestController GetChangeOrderBilling - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Get all bid tickets billed out from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all bid tickets billed out if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetBidTicketsBilledOut")]
        public IActionResult GetBidTicketsBilledOut([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _changeOrderRequestRepo.GetBidTicketsBilledOut(request);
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

                _logger.LogError($"ChangeOrderRequestController GetProjectBilling - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Get bid tickets billed out amount based on change order id
        /// </summary>
        /// <param name="changeOrderId">The ChangeOrderRequest identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the changeOrderId is empty guid.
        /// - A 404 status code if the changeOrderId is invalid.
        /// - A 200 status code if the retrieval is successful, with the bid tickets billed out amount data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetBidTicketsBilledOutAmount")]
        public IActionResult GetBidTicketsBilledOutAmount(Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseProvide + "Change Order Id";

                    return StatusCode(response.Code, response);
                }

                var result = _changeOrderRequestRepo.GetBidTicketsBilledOutAmount(changeOrderId);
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

                _logger.LogError($"ChangeOrderRequestController GetBidTicketsBilledOutAmount - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Get all invoice ticket from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all invoice ticket if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetInvoiceTicketList")]
        public IActionResult GetInvoiceTicketList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _changeOrderRequestRepo.GetInvoiceTicketList(request);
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

                _logger.LogError($"ChangeOrderRequestController GetInvoiceTicketList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
