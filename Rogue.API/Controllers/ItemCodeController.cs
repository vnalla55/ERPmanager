using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ItemCodeController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ItemCodeController> _logger;
        private readonly IItemCodeRepo _itemCodeRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ItemCodeController(ILogger<ItemCodeController> logger, IItemCodeRepo itemCodeRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _itemCodeRepo = itemCodeRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllItemCode
        /// <summary>
        /// Retrieves a list of item codes based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter item codes.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of item codes that match the search criteria.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no item codes are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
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

        [HttpPost]
        [Route("GetAllItemCodeChild")]
        public IActionResult GetAllItemCodeChild([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _itemCodeRepo.GetAllItemCodeChild(request);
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

                _logger.LogError($"ItemCodeController GetAllItemCodeChild - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or update an item code based on the provided details. It either updates an existing item code or creates a new one.
        /// </summary>
        /// <param name="request">The details of the item code to be saved. Must include ItemCodeName, StockedItems, ItemCategoryId, ItemClassId, GLCodeIdIncome, and GLCodeIdExpense.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the save operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid or missing.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if an item code or description already exists.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] ItemCodeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //if (request == null || string.IsNullOrEmpty(request.ItemCodeName) || string.IsNullOrEmpty(request.StockedItems) || request.ItemCategoryId <= 0 || request.ItemClassId <= 0 ||
                //     request.GLCodeIdIncome == Guid.Empty || request.GLCodeIdExpense == Guid.Empty)
                //{
                //    response.Code = (int)HttpStatusCode.BadRequest;
                //    response.Message = CommonString.InvalidInputValues;

                //    return StatusCode(response.Code, response);
                //}
                //var isDuplicate = _itemCodeRepo.IsDuplicateItemCodeName(request.ItemCodeName, request.ItemCodeId, request.ItemDescription);
                //if (isDuplicate)
                //{
                //    response.Code = (int)HttpStatusCode.AlreadyReported;
                //    response.Message = $"Item already exists.";

                //    return StatusCode(response.Code, response);
                //}
                var isDuplicateDesc = _itemCodeRepo.IsDuplicateItemCodeNameDescribation(request.ItemCodeId, request.ItemCategoryId, request.ItemDescription);
                if (isDuplicateDesc)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Item already exists.";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ItemCodeId != Guid.Empty)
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
                response = _itemCodeRepo.SaveItemCode(request, userId, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of an item code for editing based on the provided item code ID.
        /// </summary>
        /// <param name="itemCodeId">The unique identifier of the item code to retrieve. Must be a valid GUID.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the item code.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the item code ID is invalid (empty GUID).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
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
        /// Retrieves the price and cost information for a specific item based on the provided ID.
        /// </summary>
        /// <param name="priceCostInfoId">The unique identifier of the price and cost information to retrieve. Must be a positive long integer.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the price and cost information for the specified item.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the price cost info ID is invalid (less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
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
        /// Retrieves the tax rates detail for a specific item based on the provided ID.
        /// </summary>
        /// <param name="id">The unique identifier of the item tax rates detail to retrieve. Must be a non-empty <see cref="Guid"/>.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the tax rates detail for the specified item.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is invalid (i.e., <see cref="Guid.Empty"/>).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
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
        /// Retrieves data needed to add a new item code.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the data required for adding a new item code.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no data is found for adding a new item code.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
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
        /// Changes the appri=oved or reject status of an item code based on the provided request.
        /// </summary>
        /// <param name="request">An instance of <see cref="ApproveRejectViewModel"/> containing the details for changing the approval status.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required fields.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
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
        /// Changes the approved or reject status of an item price cost information based on the provided request.
        /// </summary>
        /// <param name="request">An instance of <see cref="ApproveRejectWithIdBigIntViewModel"/> containing the details for changing the approval status.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required fields.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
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
        /// Changes the approved or reject status of an item tax rates detail based on the provided request.
        /// </summary>
        /// <param name="request">An instance of <see cref="ApproveRejectViewModel"/> containing the details for changing the approval status.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required fields.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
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
        /// Retrieves detailed information about an item based on the specified item code and vendor ID.
        /// </summary>
        /// <param name="itemCodeId">The unique identifier for the item code.</param>
        /// <param name="vendorId">The unique identifier for the vendor.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the item details if successful.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="itemCodeId"/> is empty or <paramref name="vendorId"/> is less than or equal to zero.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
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
        /// Adds price and cost information for items based on the specified vendor ID.
        /// </summary>
        /// <param name="vendorId">The unique identifier for the vendor. Can be null.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the addition operation if successful.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found for the specified vendor ID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("AddItemPriceCostInfo")]
        public IActionResult AddItemPriceCostInfo(long? vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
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
        /// Adds tax rate details for items.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the addition operation if successful.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found to add.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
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
        /// Deletes an item code by its unique identifier.
        /// </summary>
        /// <param name="itemCodeId">The unique identifier of the item code to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the deletion operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided <paramref name="itemCodeId"/> is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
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
                response = _itemCodeRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Check Item for Delete
        /// <summary>
        /// Deletes an item code by its unique identifier.
        /// </summary>
        /// <param name="itemCodeId">The unique identifier of the item code to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the deletion operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided <paramref name="itemCodeId"/> is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// </returns>
        [HttpDelete]
        [Route("CheckItemDelete")]
        public IActionResult CheckItemDelete(Guid itemCodeId)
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
                response = _itemCodeRepo.DeleteCheckItemCode(itemCodeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController CheckItemDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill ItemCode
        /// <summary>
        /// Retrieves item codes based on the provided item class ID.
        /// </summary>
        /// <param name="itemClassId">The ID of the item class for which to retrieve item codes.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided <paramref name="itemClassId"/> is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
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
        /// Retrieves the price of an item based on vendor ID, item code ID, and unit of measure ID.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor.</param>
        /// <param name="itemCodeId">The ID of the item code.</param>
        /// <param name="unitOfMeasureId">The ID of the unit of measure.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the price retrieval operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if any of the provided IDs are invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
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
        /// Retrieves a list of units of measure for a specific item and vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor.</param>
        /// <param name="itemCodeId">The ID of the item code.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of units of measure for the specified item and vendor.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if any of the provided IDs are invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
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
        /// Retrieves a list of taxes associated with a specific item and vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor.</param>
        /// <param name="itemCodeId">The ID of the item code.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of taxes associated with the specified item and vendor.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if any of the provided IDs are invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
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

        /// <summary>
        /// Retrieves a list of units associated with a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of units associated with the specified vendor.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided vendor ID is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetUnitForVendor")]
        public IActionResult GetUnitForVendor(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCodeRepo.GetUnitForVendor(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetUnitForVendor - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        /// <summary>
        /// Retrieves a list of units associated with a specific customer.
        /// </summary>
        /// <param name="customerId">The ID of the vendor.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of units associated with the specified vendor.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided vendor ID is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetUnitForCustomer")]
        public IActionResult GetUnitForCustomer(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCodeRepo.GetUnitForCustomer(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetUnitForCustomer - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region DeletePriceCostInfo   - Un Commeted For  Vendor Remove Price Cost 
        /// <summary>
        /// Deletes a price cost information record based on the specified ID.
        /// </summary>
        /// <param name="id">The ID of the price cost information record to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the deletion operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// </returns>
        [HttpDelete]
        [Route("DeletePriceCostInfo")]
        public IActionResult DeletePriceCostInfo(long id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _itemCodeRepo.DeletePriceCostInfo(id, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController DeletePriceCostInfo - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ViewHistoryDetail
        /// <summary>
        /// Retrieves the details of a specific history record based on the provided history ID.
        /// </summary>
        /// <param name="historyId">The ID of the history record to retrieve details for.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the history record.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("ViewHistoryDetail")]
        public IActionResult ViewHistoryDetail(Guid historyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (historyId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCodeRepo.ViewHistoryDetail(historyId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController ViewHistoryDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetItemCategoryFilter
        /// <summary>
        /// Retrieves the item category filter options.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the item category filter options.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("GetItemCategoryFilter")]
        public IActionResult GetItemCategoryFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _itemCodeRepo.GetItemCategoryFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetItemCategoryFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemClassFilter
        /// <summary>
        /// Retrieves the item class filter options.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the item class filter options.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("GetItemClassFilter")]
        public IActionResult GetItemClassFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _itemCodeRepo.GetItemClassFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetItemCategoryFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemDescriptionFilter
        /// <summary>
        /// Retrieves the item description filter options.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the item description filter options.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("GetItemDescriptionFilter")]
        public IActionResult GetItemDescriptionFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _itemCodeRepo.GetItemDescriptionFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetItemDescriptionFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemCodeFilter
        /// <summary>
        /// Retrieves the item code filter options.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the item code filter options.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("GetItemCodeFilter")]
        public IActionResult GetItemCodeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _itemCodeRepo.GetItemCodeFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetItemCodeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetGLCodeIncomeFilter
        /// <summary>
        /// Retrieves the GL code income filter options.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the GL code income filter options.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("GetGLCodeIncomeFilter")]
        public IActionResult GetGLCodeIncomeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _itemCodeRepo.GetGLCodeIncomeFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetGLCodeIncomeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetGLCodeExpenseFilter
        /// <summary>
        /// Retrieves the GL code expense filter options.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the GL code expense filter options.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpGet]
        [Route("GetGLCodeExpenseFilter")]
        public IActionResult GetGLCodeExpenseFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _itemCodeRepo.GetGLCodeExpenseFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController GetGLCodeExpenseFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region AddEditMoreItem
        /// <summary>
        /// Adds or edits an more item's details for a specified Item.
        /// </summary>
        /// <param name="itemId">The unique identifier of the itemcode.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the add or edit operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the itemId is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the add or edit process.
        /// </returns>
        [HttpGet]
        [Route("AddEditMoreItem")]
        public IActionResult AddEditMoreItem(Guid itemId, Guid detailTableId, string itemName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //if (itemId == Guid.Empty)
                //{
                //    response.Code = (int)HttpStatusCode.BadRequest;
                //    response.Message = CommonString.InvalidInputValues;

                //    return StatusCode(response.Code, response);
                //}
                response = _itemCodeRepo.AddEditMoreItem(itemId, detailTableId, itemName);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController AddEditEmployee - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add Customer ItemPriceCostInfo
        /// <summary>
        /// Adds price and cost information for items based on the specified vendor ID.
        /// </summary>
        /// <param name="vendorId">The unique identifier for the vendor. Can be null.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the addition operation if successful.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found for the specified vendor ID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("AddCustomerItemPriceCostInfo")]
        public IActionResult AddCustomerItemPriceCostInfo(long? vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerPriceSheetDetailViewModel customerPriceSheetDetailViewModel = _itemCodeRepo.AddCustomerItemPriceCostInfo(vendorId);
                if (customerPriceSheetDetailViewModel != null)
                {
                    response.Data = customerPriceSheetDetailViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"AddCustomerPriceSheet {CommonString.Failed}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeController AddCustomerItemPriceCostInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        [HttpPost]
        [Route("GetPriceCostInfo")]
        public IActionResult GetPriceCostInfo([FromBody] ItemPriceCostInfoSearchRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _itemCodeRepo.GetPriceCostInfo(request);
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

                _logger.LogError($"ItemCodeController GetPriceCostInfo - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        [HttpPost]
        [Route("GetCustomerPriceSheet")]
        public IActionResult GetCustomerPriceSheet([FromBody] CustomerPriceSheetDetailSearchRequest request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _itemCodeRepo.GetCustomerPriceSheet(request);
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

                _logger.LogError($"ItemCodeController GetCustomerPriceSheet - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("ItemPriceConstDuplicateCheck")]
        public IActionResult ItemPriceConstDuplicateCheck(Guid ItemCodeId, long VendorId, Guid UOMforCustomerAndVendorId, long PriceCostInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _itemCodeRepo.ItemPriceConstDuplicateCheck(ItemCodeId, VendorId, UOMforCustomerAndVendorId, PriceCostInfoId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemPriceConstDuplicateCheck Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("CustomerPriceCostDuplicateCheck")]
        public IActionResult CustomerPriceCostDuplicateCheck(Guid id, Guid uOMForCustomerAndVendorId, Guid itemCodeId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _itemCodeRepo.CustomerPriceCostDuplicateCheck(id, uOMForCustomerAndVendorId, itemCodeId, customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemPriceConstDuplicateCheck Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }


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
        public IActionResult ImportExcelSave([FromBody] List<ItemCodeListViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _itemCodeRepo.ImportExcelSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
