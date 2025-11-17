using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Net;
using System.Security.Claims;
using System;
using Rogue.API.Helpers;
using Microsoft.AspNetCore.Authorization;
using Rogue.Common.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class BundleController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<BundleController> _logger;
        private readonly IBundleRepo _bundleRepo;
        private readonly IClaimsHelper _claimsHelper;

        public BundleController(ILogger<BundleController> logger, IBundleRepo bundleRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _bundleRepo = bundleRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllBundle
        /// <summary>
        /// Retrieves a list of bundles based on the specified search criteria.
        /// </summary>
        /// <param name="request">The search criteria for filtering the bundles.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of bundles.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetAllBundle")]
        public IActionResult GetAllBundle([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _bundleRepo.GetAllBundle(request);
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

                _logger.LogError($"BundleController GetAllBundle - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves a new or existing bundle based on the provided request data.
        /// </summary>
        /// <param name="request">
        /// A <see cref="BundleViewModel"/> containing the details of the bundle to be saved.
        /// </param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the save operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request data is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if a duplicate bundle name is found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save process.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] BundleViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.BundleName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _bundleRepo.IsDuplicateBundle(request.BundleName, request.Id);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Bundle Name {CommonString.AlreadyExist}";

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
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _bundleRepo.SaveBundle(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BundleController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific bundle for editing based on the provided ID.
        /// </summary>
        /// <param name="id">
        /// A string representing the unique ID of the bundle to be edited.
        /// </param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the bundle details.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid id)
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
                response = _bundleRepo.GetBundle(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BundleController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a specific bundle based on the provided ID.
        /// </summary>
        /// <param name="id">
        /// A string representing the unique ID of the bundle to be deleted.
        /// </param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the success or failure of the deletion process.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id==Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _bundleRepo.DeleteBundle(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BundleController Delete - {ex}");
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
                response = _bundleRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BundleController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        [HttpGet]
        [Route("GetItems")]
        public ActionResult GetItems(string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _bundleRepo.GetItems(searchTerm, page, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Bundle GetItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }

        #region BundleNameFilter
        /// <summary>
        /// Retrieves a list of available billing type names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of billing type names.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("BundleNameFilter")]
        public IActionResult BundleNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _bundleRepo.BundleNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BundleController BundleNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region BundleSkuFilter
        /// <summary>
        /// Retrieves a list of available billing type codes and names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of billing type codes and names.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("BundleSkuFilter")]
        public IActionResult BundleSkuFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _bundleRepo.BundleSkuFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BundleController BundleSkuFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the appri=oved or reject status of an bundle based on the provided request.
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
                response = _bundleRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"BundleCodeController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion


    }
}
