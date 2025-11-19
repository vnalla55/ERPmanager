using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ApprovalRequestController : Controller
    {
        private readonly ILogger<ApprovalRequestController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public ApprovalRequestController(ILogger<ApprovalRequestController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ApprovalRequestList", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            return View();
        }


        /// <summary>
        /// Retrieves a list of Approval Request List based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the purchase orders. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing the Approval Request data and total count if the operation is successful; otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetApprovalRequestList([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ApprovalsRequests/GetApprovalsRequestsList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ApprovalsRequestsListViewModelData objDataResponse = JsonConvert.DeserializeObject<ApprovalsRequestsListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
                    return Json(result);
                }
                else
                {
                    return Json(false);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ApprovalRequest - GetApprovalRequestList  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of Approval Type for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of Approval Type as <see cref="SelectListItem"/> objects if the API call is successful.
        /// If the API call fails or no data is returned, the response will reflect this status.
        /// In case of an exception, the method returns a JSON response with status code 500 (Internal Server Error) and logs the error details.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> ApprovalTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ApprovalsRequests/ApprovalTypeFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"ApprovalRequest - ApprovalTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Changes the approve or reject status of a approval request.
        /// </summary>
        /// <param name="Id">The unique identifier of the approval request.</param>
        /// <param name="approvedStatus">The new approval status for the approval request.</param>
        /// <param name="reason">The reason for rejection if the status is set to rejected. Optional.</param>
        /// <returns>A JSON result indicating the outcome of the operation.</returns>
        /// <remarks>
        /// This method sends a request to change the approval status of a approval request. The status can be approved or rejected, with an optional reason for rejection.
        /// The method returns a JSON response with the result of the operation. If an exception occurs, it logs the error and returns an internal server error response.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ChangeApprovedStatus(Guid Id, int approvedStatus, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    Id = Id,
                    ApprovedStatus = approvedStatus,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ApprovalsRequests/ChangeApprovedStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ApprovalRequest - ChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }

        }

     
    }
}
