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
    public class ItemClassController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ItemClassController> _logger;
        private readonly IItemClassRepo _itemClassRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ItemClassController(ILogger<ItemClassController> logger, IItemClassRepo itemClassRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _itemClassRepo = itemClassRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllItemClass
        /// <summary>
        /// Retrieves a list of all item classes based on the specified search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter the item classes.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of item classes that match the search criteria.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpPost]
        [Route("GetAllItemClass")]
        public IActionResult GetAllItemClass([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _itemClassRepo.GetAllItemClass(request);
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

                _logger.LogError($"ItemClassController GetAllItemClass - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or update an item class. Updates an existing item class or creates a new one based on the provided information.
        /// </summary>
        /// <param name="request">The item class information to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required fields.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if the item class name already exists.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public async Task<IActionResult> Save([FromBody] ItemClassViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.ItemClassName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _itemClassRepo.IsDuplicateItemClass(request.ItemClassName, request.ItemClassId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Item Class Name {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ItemClassId > 0)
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
                response =await _itemClassRepo.SaveItemClass(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemClassController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of an item class based on its ID.
        /// </summary>
        /// <param name="itemClassId">The ID of the item class to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the item class details if found.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid (i.e., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the item class.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long itemClassId)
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
                response = _itemClassRepo.GetItemClass(itemClassId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemClassController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes an item class based on its ID.
        /// </summary>
        /// <param name="itemClassId">The ID of the item class to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid (i.e., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while deleting the item class.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public async Task<IActionResult> Delete(long itemClassId)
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
                response =await _itemClassRepo.DeleteItemClass(itemClassId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemClassController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        [HttpPost]
        [Route("AllDelete")]
        public async Task<IActionResult> AllDelete([FromBody] List<long> ids)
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
                response = await _itemClassRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemClassController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Adds a new item class.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the add operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while adding the item class.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _itemClassRepo.Add();
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClassController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region FillItemClassByCategoryId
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
        [Route("FillItemClassByCategoryId")]
        public IActionResult FillItemClassByCategoryId()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _itemClassRepo.FillItemClassByCategoryId();
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClassController FillItemClassByCategoryId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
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
                response = _itemClassRepo.GetApproveBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemClassController GetApproveBy - {ex}");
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
                response = _itemClassRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClassController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
    }
}
