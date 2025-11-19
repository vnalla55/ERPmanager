using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class PerformanceReviewController : Controller
    {
        private readonly ILogger<PerformanceReviewController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public PerformanceReviewController(ILogger<PerformanceReviewController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for Performance Review, including dynamic grid view columns.
        /// </summary>
        /// <returns>
        /// The view for the Performance Review index, with the list of grid columns set in the `ViewBag`.
        /// If the API response is successful and contains data, it populates `ViewBag.CloumnList` with the list of dynamic grid columns.
        /// Otherwise, it sets `ViewBag.CloumnList` to null.
        /// </returns>
        /// <remarks>
        /// This method retrieves the dynamic grid view columns for the "PerformanceReview" grid by sending a GET request to the API endpoint
        /// "Common/GetGridViewColumnDynamic". It uses the token obtained from the current user's claims for authentication.
        /// The retrieved data is deserialized into a list of `GridViewColumnDynamicViewModel` objects, which is then stored in the `ViewBag`
        /// to be used in the view.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=PerformanceReview", tokenValue);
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
        /// Saves the dynamic grid column settings for the "PerformanceReview" grid.
        /// </summary>
        /// <param name="columnList">A list of `GridColumn` objects representing the grid columns to be saved.</param>
        /// <returns>
        /// A JSON result containing the status of the save operation. If the provided `columnList` is empty, the response data will be 0.
        /// If the save operation is successful, the response will reflect that success. If not, it will contain the appropriate error details.
        /// </returns>
        /// <remarks>
        /// This method first checks if the `columnList` is empty; if so, it returns a response with data set to 0. Otherwise, it creates an
        /// `AddGirdColumn` object with the provided columns and the grid name set to "PerformanceReview". It then serializes this object into
        /// a JSON string and sends it via a POST request to the API endpoint "Common/SaveGridColumn", using the token from the current user's claims
        /// for authentication. The response from the API is returned as JSON, and any exceptions encountered during the process are logged.
        /// </remarks>
        public async Task<IActionResult> SaveGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "PerformanceReview";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);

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
                _logger.LogError($"PerformanceReview - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column settings for the "PerformanceReview" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column settings. If the API response is successful and contains data, it returns the data.
        /// Otherwise, it returns the response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the grid name set to "PerformanceReview".
        /// It uses the token obtained from the current user's claims for authentication. The method returns the API response as JSON.
        /// If an exception occurs during the process, it logs the error and returns the response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=PerformanceReview", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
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
                _logger.LogError($"PerformanceReview - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all performance review criteria based on the specified data source request and search text.
        /// </summary>
        /// <param name="request">The data source request model used to filter and paginate the results.</param>
        /// <param name="SearchText">The text used to filter the performance review criteria. If null or empty, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing the filtered and paginated performance review criteria. If the API call is successful and contains data,
        /// it returns a `DataSourceResult` with the criteria data and total count. If the API call fails or returns no data, it returns false.
        /// </returns>
        /// <remarks>
        /// This method constructs a `SearchRequestModel` object with the provided search text and data source request model. It serializes this
        /// object into JSON and sends it via a POST request to the API endpoint "PerformanceReview/GetAllPerformanceReviewCriteria", using
        /// the token obtained from the current user's claims for authentication. The response is deserialized into a `PerformanceReviewCriteriaViewModelData`
        /// object, which is then used to create a `DataSourceResult` containing the data and total count. Any exceptions are logged, and the method
        /// returns a JSON response with an internal server error status if an exception occurs.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllPerformanceReview([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PerformanceReview/GetAllPerformanceReviewCriteria", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PerformanceReviewCriteriaViewModelData objDataResponse = JsonConvert.DeserializeObject<PerformanceReviewCriteriaViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"PerformanceReview - GetAllPerformanceReview  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the partial view for adding a new performance review.
        /// </summary>
        /// <returns>
        /// A partial view containing a form for adding a new performance review. If an exception occurs during the process,
        /// it logs the error and returns the partial view with a new `AccountDetailTypeViewModel` instead.
        /// </returns>
        /// <remarks>
        /// This method initializes a new `PerformanceReviewCriteriaViewModel` object and returns it to the partial view "_AddPerformanceReview".
        /// If an exception occurs, it logs the error and returns the partial view with a new `AccountDetailTypeViewModel` object, though
        /// the correct model should be `PerformanceReviewCriteriaViewModel`.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public IActionResult AddPerformanceReview()
        {
            try
            {
                return PartialView("_AddPerformanceReview", new PerformanceReviewCriteriaViewModel());
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerformanceReview - AddPerformanceReview  {ex.Message}");
                return PartialView("_AddPerformanceReview", new AccountDetailTypeViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a performance review criteria record.
        /// </summary>
        /// <param name="request">The performance review criteria data to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. Returns the API response with relevant status code and data.
        /// </returns>
        /// <remarks>
        /// This method serializes the `PerformanceReviewCriteriaViewModel` request object to JSON and sends it to the API endpoint 
        /// "PerformanceReview/Save" using a POST request. If the API call is successful and returns a status code of OK, the response
        /// is returned as JSON. In case of any exceptions, an internal server error response is logged and returned as JSON.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(PerformanceReviewCriteriaViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PerformanceReview/Save", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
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

                _logger.LogError($"PerformanceReview - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific performance review criteria for editing.
        /// </summary>
        /// <param name="id">The unique identifier of the performance review criteria to be edited.</param>
        /// <returns>
        /// A partial view containing the performance review criteria data for editing. If the data is successfully retrieved from the API,
        /// the view is populated with the data. If no data is found or an exception occurs, a new instance of the view model is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PerformanceReview/Edit" with the provided ID. It then deserializes the
        /// response data into a `PerformanceReviewCriteriaViewModel` object and returns a partial view populated with this data. 
        /// In case of an error or if the API call does not return the expected data, the method logs the exception and returns a partial view 
        /// with a new instance of `PerformanceReviewCriteriaViewModel`.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerformanceReview/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PerformanceReviewCriteriaViewModel performanceReviewCriteriaView = JsonConvert.DeserializeObject<PerformanceReviewCriteriaViewModel>(response.Data.ToString());
                    return PartialView("_AddPerformanceReview", performanceReviewCriteriaView);
                }
                return PartialView("_AddPerformanceReview", new PerformanceReviewCriteriaViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PerformanceReview - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a performance review criteria record based on the provided identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the performance review criteria to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the delete operation. Returns the API response with the relevant status code and data.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API endpoint "PerformanceReview/Delete" with the provided ID. If the API call is successful 
        /// and returns a status code of OK, the response is returned as JSON. In case of any exceptions, an internal server error response is logged 
        /// and returned as JSON.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("PerformanceReview/Delete?id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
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
                _logger.LogError($"PerformanceReview - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of selectable titles for filtering performance reviews.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of selectable titles as `SelectListItem` objects. Returns an API response with the relevant status code
        /// and data. If an error occurs, the response contains an internal server error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PerformanceReview/GetTitleFilter" to fetch a list of titles used for filtering 
        /// performance reviews. The response data is deserialized into a list of `SelectListItem` objects and returned as JSON. If the API call fails 
        /// or an exception occurs, an internal server error response is logged and returned as JSON.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> GetTitleFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerformanceReview/GetTitleFilter", tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"PerformanceReview - GetTitleFilter  {ex}");
                return Json(response);
            }
        }
    }
}
