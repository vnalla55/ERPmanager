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
    public class ApprovalHistoryController : Controller
    {
        private readonly ILogger<ApprovalHistoryController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public ApprovalHistoryController(ILogger<ApprovalHistoryController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ApprovalHistoryList", tokenValue);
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
        /// Retrieves a list of Approval History List based on the provided search text and data source History.
        /// </summary>
        /// <param name="History">The data source History which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the purchase orders. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing the Approval History data and total count if the operation is successful; otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetApprovalHistoryList([DataSourceRequest] DataSourceRequest History, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchHistory = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(History)
                };

                string HistoryBody = JsonConvert.SerializeObject(searchHistory, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ApprovalsHistorys/GetApprovalsHistorysList", HistoryBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ApprovalsHistoryListViewModelData objDataResponse = JsonConvert.DeserializeObject<ApprovalsHistoryListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"ApprovalHistory - GetApprovalHistoryList  {ex.Message}");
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
                response = await _apiHelper.GetAsync("ApprovalsHistorys/ApprovalTypeFilter", tokenValue);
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
                _logger.LogError($"ApprovalHistory - ApprovalTypeFilter  {ex.Message}");
                return Json(response);
            }
        }
     
    }
}
