using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Net;
using System;
using System.Security.Claims;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ItemController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ItemController> _logger;
        private readonly IItemRepo _itemRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ItemController(ILogger<ItemController> logger, IItemRepo itemRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _itemRepo = itemRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllItem
        /// <summary>
        /// Retrieves a list of item based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter item codes.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of item codes that match the search criteria.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no item codes are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetAllItem")]
        public IActionResult GetAllItem([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _itemRepo.GetAllItem(request);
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

                _logger.LogError($"ItemController GetAllItem - {ex}");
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
                var result = _itemRepo.Add();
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
        public IActionResult Save([FromBody] ItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                // Validate request object
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Request cannot be null.";
                    return StatusCode(response.Code, response);
                }

                // Validate required fields
                if (string.IsNullOrEmpty(request.ItemName) ||
                    request.GLCodeIdIncome == Guid.Empty ||
                    request.GLCodeExpenseNonBillable == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Invalid input values.";
                    return StatusCode(response.Code, response);
                }

                // Check for duplicate item name
                //bool isDuplicate = _itemRepo.IsDuplicateItemName(request.ItemName, request.Id);
                //if (isDuplicate)
                //{
                //    response.Code = (int)HttpStatusCode.Conflict;
                //    response.Message = "Item with this name already exists.";
                //    return StatusCode(response.Code, response);
                //}

                // Check for duplicate description
                //bool isDuplicateDesc = _itemRepo.IsDuplicateItemNameDescribation(request.Id, request.itemCategoryId, request.SerialNumber);
                //if (isDuplicateDesc)
                //{
                //    response.Code = (int)HttpStatusCode.Conflict;
                //    response.Message = "Item with this description already exists.";
                //    return StatusCode(response.Code, response);
                //}

                // Get user information from claims
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (string.IsNullOrEmpty(userId))
                {
                    response.Code = (int)HttpStatusCode.Unauthorized;
                    response.Message = "User not authorized.";
                    return StatusCode(response.Code, response);
                }

                request.UpdatedBy = Guid.Parse(userId);
                request.UpdatedDate = DateTime.UtcNow;

                if (request.Id == Guid.Empty)
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }

                // Capture who made the changes
                string firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                string lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeBy = $"{firstName} {lastName}";

                // Call repository method to save the item
                response = _itemRepo.SaveItem(request, userId, changesMadeBy);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "An internal server error occurred.";

                _logger.LogError($"ItemCodeController Save - {ex}");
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
                var result = _itemRepo.GetPriceCostInfo(request);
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

                _logger.LogError($"ItemController GetPriceCostInfo - {ex}");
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
                var result = _itemRepo.GetCustomerPriceSheet(request);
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

                _logger.LogError($"ItemController GetCustomerPriceSheet - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of an item code for editing based on the provided item code ID.
        /// </summary>
        /// <param name="itemId">The unique identifier of the item code to retrieve. Must be a valid GUID.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the item code.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the item code ID is invalid (empty GUID).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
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
                response = _itemRepo.GetItem(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemDetailByName
        /// <summary>
        /// Retrieves item details using ItemName instead of ItemCodeName.
        /// </summary>
        /// <param name="itemId">The unique identifier for the item.</param>
        /// <param name="vendorId">The unique identifier for the vendor.</param>
        /// <returns>An API response containing the item details.</returns>
        [HttpGet]
        [Route("GetItemDetailByName")]
        public IActionResult GetItemDetailByName(Guid itemId, long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0 || itemId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }

                var result = _itemRepo.GetItemDetailByName(vendorId, itemId);
                response.Data = result;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ItemCodeController GetItemDetailByName - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region Delete
        /// <summary>
        /// Deletes a specific item based on the selected itemId.
        /// </summary>
        /// <param name="itemIds">The unique identifiers of the items to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the status of the deletion wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid, or 
        /// <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpDelete]
        [Route("DeleteItems")]
        public IActionResult DeleteItems([FromQuery] string ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var itemIds = JsonConvert.DeserializeObject<List<Guid>>(ids);

                if (itemIds == null || itemIds.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _itemRepo.DeleteItems(itemIds, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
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
                response = _itemRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCodeController AllDelete - {ex}");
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
                response = _itemRepo.ItemPriceConstDuplicateCheck(ItemCodeId, VendorId, UOMforCustomerAndVendorId, PriceCostInfoId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemController ItemPriceConstDuplicateCheck - {ex}");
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
                response = _itemRepo.CustomerPriceCostDuplicateCheck(id, uOMForCustomerAndVendorId, itemCodeId, customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemController CustomerPriceCostDuplicateCheck - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
