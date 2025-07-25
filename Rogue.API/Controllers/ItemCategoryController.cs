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
    public class ItemCategoryController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ItemCategoryController> _logger;
        private readonly IItemCategoryRepo _itemCategoryRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ItemCategoryController(ILogger<ItemCategoryController> logger, IItemCategoryRepo itemCategoryRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _itemCategoryRepo = itemCategoryRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllItemCategory
        /// <summary>
        /// Retrieves a list of all item categories based on the search request.
        /// </summary>
        /// <param name="request">The <see cref="SearchRequestModel"/> containing search parameters and filters.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of item categories matching the search request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no categories are found based on the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the item categories.
        /// </returns>
        [HttpPost]
        [Route("GetAllItemCategory")]
        public IActionResult GetAllItemCategory([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _itemCategoryRepo.GetAllItemCategory(request);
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

                _logger.LogError($"ItemCategoryController GetAllItemCategory - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or update the item category details. Creates a new category if the ID is not provided, otherwise updates the existing category.
        /// </summary>
        /// <param name="request">The <see cref="ItemCategoryViewModel"/> containing details of the item category to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the outcome of the save operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided request is invalid or missing required values.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if the item category name already exists.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] ItemCategoryViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.ItemCategoryName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                //var isDuplicate = _itemCategoryRepo.IsDuplicateItemCategory(request.ItemCategoryName, request.ItemCategoryId);
                var isDuplicate = _itemCategoryRepo.IsDuplicateItemCategoryHierarchyLevel(request.ItemCategoryName?.Trim(), request.ItemCategoryId, request.IsSubCategory ? request.ParentCategoryId : null);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Item Category Name {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ItemCategoryId > 0)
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
                response = _itemCategoryRepo.SaveItemCategory(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCategoryController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of an item category for editing.
        /// </summary>
        /// <param name="itemCategoryId">The ID of the item category to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the item category.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided item category ID is invalid or not positive.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long itemCategoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (itemCategoryId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCategoryRepo.GetItemCategory(itemCategoryId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCategoryController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes an item category based on the provided ID.
        /// </summary>
        /// <param name="itemCategoryId">The ID of the item category to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided item category ID is invalid or not positive.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(long itemCategoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (itemCategoryId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCategoryRepo.DeleteItemCategory(itemCategoryId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCategoryController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        [HttpPost]
        [Route("AllDelete")]
        public IActionResult AllDelete([FromBody] List<long> ids)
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
                response = _itemCategoryRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCategoryController AllDelete - {ex}");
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
                response = _itemCategoryRepo.GetApproveBy();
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
                response = _itemCategoryRepo.Add();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCategoryController Add - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region FillItemCategoryByGlCode
        /// <summary>
        /// Retrieves a list of item classes associated with a specific category ID.
        /// </summary>
        /// <param name="categoryId">The ID of the category to filter item classes by.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of item classes for the specified category.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="categoryId"/> is less than or equal to zero.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the item classes.
        /// </returns>
        [HttpGet]
        [Route("FillItemCategoryByGlCode")]
        public IActionResult FillItemCategoryByGlCode(Guid glCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (glCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _itemCategoryRepo.FillItemCategoryByGlCode(glCodeId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryController FillItemClassByCategoryId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdsLong == null || request.IdsLong.Count <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _itemCategoryRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("ImportExcelSave")]
        public async Task<IActionResult> ImportExcelSave([FromBody] List<ItemCategoryExcelViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = await _itemCategoryRepo.ImportExcelSave(request, Guid.Parse(userId), changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("GetCategoryHierarchyFlat")]
        public IActionResult GetCategoryHierarchyFlat()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var flatList = _itemCategoryRepo.GetAllCategoriesFlat();
                response.Data = flatList;
                response.Code = (int)HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryController GetCategoryHierarchyFlat - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
    }
}
