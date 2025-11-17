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
    public class AssetCategoryController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<AssetCategoryController> _logger;
        private readonly IAssetCategoryRepo _assetCategoryRepo;
        private readonly IClaimsHelper _claimsHelper;

        public AssetCategoryController(ILogger<AssetCategoryController> logger, IAssetCategoryRepo assetCategoryRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _assetCategoryRepo = assetCategoryRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllAssetCategory

        /// <summary>
        /// Get all asset category from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all asset category if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllAssetCategory")]
        public IActionResult GetAllAssetCategory([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _assetCategoryRepo.GetAllAssetCategory(request);
                if (response != null)
                {
                    response.Data = response.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AssetCategoryController GetAllAssetCategory - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update asset category in database.
        /// </summary>
        /// <param name="request"><see cref="AssetCategoryViewModel"/>The AssetCategory model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update asset category message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] AssetCategoryViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.AssetCategoryName) || request.ItemCategoryId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.AssetCategoryId != Guid.Empty)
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
                response = _assetCategoryRepo.SaveAssetCategory(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AssetCategoryController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get asset category by perticular assetcategoryid from database.
        /// </summary>
        /// <param name="assetCategoryId">The AssetCategory identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the asset category data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid assetCategoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assetCategoryId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _assetCategoryRepo.GetAssetCategory(assetCategoryId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AssetCategoryController Edit - {ex}");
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
                var result = _assetCategoryRepo.Add();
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
                _logger.LogError($"AssetCategoryController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete

        /// <summary>
        /// Delete asset category by perticular assetcategoryid from database.
        /// </summary>
        /// <param name="assetCategoryId">The AssetCategory identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid assetCategoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assetCategoryId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _assetCategoryRepo.DeleteAssetCategory(assetCategoryId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AssetCategoryController Delete - {ex}");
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
                response = _assetCategoryRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetCategoryController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
