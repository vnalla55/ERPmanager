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
    public class VendorItemCodeController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ItemCodeController> _logger;
        private readonly IItemCodeRepo _itemCodeRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IVendorClaimHelper _vendorClaimHelper;

        public VendorItemCodeController(ILogger<ItemCodeController> logger, IItemCodeRepo itemCodeRepo, IClaimsHelper claimsHelper, IVendorClaimHelper vendorClaimHelper)
        {
            _logger = logger;
            _itemCodeRepo = itemCodeRepo;
            _claimsHelper = claimsHelper;
            _vendorClaimHelper = vendorClaimHelper;

        }
        #endregion

        #region GetAllItemCode
        /// <summary>
        /// Retrieves all item codes based on the search criteria.
        /// </summary>
        /// <param name="request">The search request model containing search parameters.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the item codes if data is found.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllItemCode")]
        public IActionResult GetAllItemCode([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _itemCodeRepo.GetAllItemCode(request);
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

                _logger.LogError($"ItemCodeController GetAllItemCode - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save
        /// <summary>
        /// Saves an item code. Creates a new item or updates an existing one.
        /// </summary>
        /// <param name="request">The item code view model containing item details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with a success message if the item is saved successfully.
        /// - A 400 status code if the request is invalid or contains duplicate values.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] ItemCodeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.ItemCodeName) || string.IsNullOrEmpty(request.StockedItems) || request.ItemCategoryId <= 0 || request.ItemClassId <= 0 ||
                    request.GLCodeIdIncome == Guid.Empty || request.GLCodeIdExpense == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _itemCodeRepo.IsDuplicateItemCodeName(request.ItemCodeName, request.ItemCodeId, request.ItemDescription);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Item Code {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var isDuplicateDesc = _itemCodeRepo.IsDuplicateItemCodeNameDescribation(request.ItemCodeId, request.ItemCategoryId, request.ItemDescription);
                if (isDuplicateDesc)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Item Category or Item Description {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var vendorId = _vendorClaimHelper.GetVendorIdFromClaims(User.Identity as ClaimsIdentity);
                request.VendorCreatedBy = vendorId;
                request.CreatedDate = DateTime.UtcNow;
                var changesMadeby = _vendorClaimHelper.GetVendorNameFromClaims(User.Identity as ClaimsIdentity);
                response = _itemCodeRepo.VendorSaveItemCode(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorItemCodeController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of an item code for editing.
        /// </summary>
        /// <param name="itemCodeId">The ID of the item code to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the item code details if successful.
        /// - A 400 status code if the provided item code ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (itemCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCodeRepo.GetItemCode(itemCodeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemPriceCostInfo => GetById
        /// <summary>
        /// Retrieves the price and cost information for a specific item based on its ID.
        /// </summary>
        /// <param name="priceCostInfoId">The ID of the price and cost information to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the price and cost information if found.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetItemPriceCostInfo")]
        public IActionResult GetItemPriceCostInfo(long priceCostInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (priceCostInfoId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCodeRepo.GetItemPriceCostInfo(priceCostInfoId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetItemPriceCostInfo - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemTaxRatesDetail => GetById
        /// <summary>
        /// Retrieves the tax rates details for a specific item based on its ID.
        /// </summary>
        /// <param name="id">The ID of the item to retrieve tax rates details for.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the tax rates details if successful.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetItemTaxRatesDetail")]
        public IActionResult GetItemTaxRatesDetail(Guid id)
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
                response = _itemCodeRepo.GetItemTaxRatesDetail(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetItemTaxRatesDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Initiates the process of adding a new item code.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the necessary data to add a new item if successful.
        /// - A 404 status code if no relevant data is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _itemCodeRepo.Add();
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
                _logger.LogError($"ItemCodeController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the status of an item code like approved or reject.
        /// </summary>
        /// <param name="request">The model containing the approval status and related information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the status change is successful.
        /// - A 400 status code if the request is invalid or missing required information.
        /// - A 500 status code if an internal error occurs.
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
                response = _itemCodeRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangePriceCostInfoApprovedStatus
        /// <summary>
        /// Changes the status of an price cost info like approved or reject.
        /// </summary>
        /// <param name="request">The model containing the approval status and related information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the status change is successful.
        /// - A 400 status code if the request is invalid or missing required information.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("ChangePriceCostInfoApprovedStatus")]
        public IActionResult ChangePriceCostInfoApprovedStatus(ApproveRejectWithIdBigIntViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.Id <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _itemCodeRepo.ChangePriceCostInfoApprovedStatus(request, Guid.Parse(userId));
                response = result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeController ChangePriceCostInfoApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeItemTaxRatesDetailApprovedStatus
        /// <summary>
        /// Changes the status of an item tax rates detail like approved or reject.
        /// </summary>
        /// <param name="request">The model containing the approval status and related information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the status change is successful.
        /// - A 400 status code if the request is invalid or missing required information.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("ChangeItemTaxRatesDetailApprovedStatus")]
        public IActionResult ChangeItemTaxRatesDetailApprovedStatus(ApproveRejectViewModel request)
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
                response = _itemCodeRepo.ChangeItemTaxRatesDetailApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeController ChangeItemTaxRatesDetailApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemDetail
        /// <summary>
        /// Retrieves detailed information for a specific item based on the item code and vendor ID.
        /// </summary>
        /// <param name="itemCodeId">The ID of the item code to retrieve details for.</param>
        /// <param name="vendorId">The ID of the vendor associated with the item code.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the item details if successful.
        /// - A 400 status code if the provided item code ID or vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetItemDetail")]
        public IActionResult GetItemDetail(Guid itemCodeId, long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0 || itemCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _itemCodeRepo.GetItemDetail(vendorId, itemCodeId);
                response.Data = result;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetItemDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add ItemPriceCostInfo
        /// <summary>
        /// Initiates the process of adding price and cost information for a specific vendor.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the necessary data to add price and cost information if successful.
        /// - A 404 status code if no relevant data is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddItemPriceCostInfo")]
        public IActionResult AddItemPriceCostInfo()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var vendorId = _vendorClaimHelper.GetVendorIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _itemCodeRepo.AddItemPriceCostInfo(vendorId);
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
                _logger.LogError($"ItemCodeController AddItemPriceCostInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add ItemTaxRateDetail
        /// <summary>
        /// Initiates the process of adding tax rate details for an item.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the necessary data to add tax rate details if successful.
        /// - A 404 status code if no relevant data is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddItemTaxRateDetail")]
        public IActionResult AddItemTaxRateDetail()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _itemCodeRepo.AddItemTaxRateDetail();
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
                _logger.LogError($"ItemCodeController AddItemTaxRateDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete
        /// <summary>
        /// Deletes the specified item code.
        /// </summary>
        /// <param name="itemCodeId">The ID of the item code to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the item code is successfully deleted.
        /// - A 400 status code if the provided item code ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (itemCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCodeRepo.DeleteItemCode(itemCodeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill ItemCode
        /// <summary>
        /// Retrieves item codes associated with a specific item class.
        /// </summary>
        /// <param name="itemClassId">The ID of the item class to filter item codes.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the filtered item codes if successful.
        /// - A 400 status code if the provided item class ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("FillItemCode")]
        public IActionResult FillItemCode(long itemClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (itemClassId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCodeRepo.FillItemCode(itemClassId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController FillItemCode - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetPrice
        /// <summary>
        /// Retrieves the price of an item for a specific vendor and unit of measure.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor to get the price for.</param>
        /// <param name="itemCodeId">The ID of the item code for which the price is being retrieved.</param>
        /// <param name="unitOfMeasureId">The ID of the unit of measure for the item code.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the price information if successful.
        /// - A 400 status code if any of the provided IDs are invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetPrice")]
        public IActionResult GetPrice(long vendorId, Guid itemCodeId, Guid unitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0 || itemCodeId == Guid.Empty || unitOfMeasureId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCodeRepo.GetPrice(vendorId, itemCodeId, unitOfMeasureId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetPrice - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetVendorUnitList
        /// <summary>
        /// Retrieves the list of units associated with a specific item code for a given vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose unit list is to be retrieved.</param>
        /// <param name="itemCodeId">The ID of the item code for which the unit list is being retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the unit list if successful.
        /// - A 400 status code if any of the provided IDs are invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorUnitList")]
        public IActionResult GetVendorUnitList(long vendorId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0 || itemCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCodeRepo.GetVendorUnitList(itemCodeId, vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetVendorUnitList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetVendorItemTaxesList
        /// <summary>
        /// Retrieves the list of item taxes associated with a specific item code for a given vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose item taxes are to be retrieved.</param>
        /// <param name="itemCodeId">The ID of the item code for which the item taxes are being retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the item taxes list if successful.
        /// - A 400 status code if any of the provided IDs are invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorItemTaxesList")]
        public IActionResult GetVendorItemTaxesList(long vendorId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0 || itemCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCodeRepo.GetVendorItemTaxesList(itemCodeId, vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetVendorItemTaxesList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
