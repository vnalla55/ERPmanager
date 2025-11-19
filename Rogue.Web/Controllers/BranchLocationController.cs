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
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class BranchLocationController : Controller
    {

        private readonly ILogger<BranchLocationController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public BranchLocationController(ILogger<BranchLocationController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves dynamic grid view columns for the "BranchLocation" grid and sets them in the view.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> that returns the view with grid column settings.</returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves a token value from the current user's claims to authenticate the request.</item>
        ///     <item>Sends an HTTP GET request to an API endpoint to fetch the dynamic column settings for the "BranchLocation" grid.</item>
        ///     <item>Deserializes the API response data into a list of <see cref="GridViewColumnDynamicViewModel"/> objects.</item>
        ///     <item>Sets the retrieved column list into the <see cref="ViewBag"/> to be used in the view.</item>
        /// </list>
        /// <para>
        /// If the API call fails or returns no data, the <see cref="ViewBag"/> is set to null for the column list.
        /// </para>
        /// <exception cref="Exception">Thrown if there is an issue with retrieving the API response or deserializing the data.</exception>
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BranchLocation", tokenValue);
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
        /// Saves the grid column configuration for the "BranchLocation" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved for the grid.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> indicating the outcome of the save operation.
        /// If the <paramref name="columnList"/> is empty, returns a response with <c>Data</c> set to 0.
        /// If the save operation is successful, returns the response from the API call.
        /// Otherwise, returns the response from the API call indicating failure.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Checks if the <paramref name="columnList"/> is empty. If so, sets <see cref="ApiResponseModel.Data"/> to 0 and returns this response.</item>
        ///     <item>Creates an instance of <see cref="AddGirdColumn"/> and assigns the <paramref name="columnList"/> to its <see cref="AddGirdColumn.GridColumn"/> property.</item>
        ///     <item>Sets the <see cref="AddGirdColumn.GridName"/> property to "BranchLocation".</item>
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Serializes the <see cref="AddGirdColumn"/> instance to JSON format.</item>
        ///     <item>Sends a POST request to the "Common/SaveGridColumn" endpoint with the JSON request body and the token value.</item>
        ///     <item>Returns the API response as a JSON result, regardless of whether the operation is successful or not.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error message and returns the API response.
        /// </para>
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
                agc.GridName = "BranchLocation";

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
                _logger.LogError($"BranchLocation - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the "BranchLocation" grid.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the dynamic grid column configuration.
        /// If the API call is successful and returns data, this data is included in the response.
        /// If the API call fails or returns no data, the response will still include the result from the API call, even if it indicates failure.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Sends a GET request to the "Common/GetGridViewColumnDynamic" endpoint with the "BranchLocation" grid name and the token value.</item>
        ///     <item>Checks the response code. If the response code is OK (200) and data is returned, it returns this data as a JSON result.</item>
        ///     <item>If the response code is not OK or no data is returned, it still returns the response as a JSON result.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error message and returns the API response with the error details.
        /// </para>
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BranchLocation", tokenValue);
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
                _logger.LogError($"BranchLocation - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of branch locations based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request that includes pagination and sorting information.</param>
        /// <param name="SearchText">The search text to filter branch locations.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the filtered list of branch locations.
        /// If the API call is successful and data is returned, it returns this data as a <see cref="DataSourceResult"/> containing the data and total count.
        /// If the API call fails or no data is returned, it returns a boolean value indicating failure.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Creates a <see cref="Rogue.Common.Models.SearchRequestModel"/> object with the provided search text and data source request information.</item>
        ///     <item>Serializes the search request object into a JSON string.</item>
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Sends a POST request to the "BranchLocation/GetAllBranchLocation" endpoint with the serialized search request and token value.</item>
        ///     <item>Checks the response code. If the response code is OK (200) and data is returned, deserializes the data into a <see cref="BranchLocationViewModelData"/> object and returns it as a <see cref="DataSourceResult"/>.</item>
        ///     <item>If the response code is not OK or no data is returned, returns a boolean value indicating failure.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error message and returns the API response with the error details.
        /// </para>
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllBranchLocation([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("BranchLocation/GetAllBranchLocation", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BranchLocationViewModelData objDataResponse = JsonConvert.DeserializeObject<BranchLocationViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"BranchLocation - GetAllBranchLocation  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays a view for adding a new branch location.
        /// </summary>
        /// <returns>
        /// A <see cref="ViewResult"/> that represents the view for adding a new branch location.
        /// If the API call is successful and data is returned, it returns the view with a <see cref="BranchLocationViewModel"/> model populated with the data.
        /// If the API call fails or no data is returned, it returns the view with a new, empty <see cref="BranchLocationViewModel"/> model.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Sends a GET request to the "BranchLocation/Add" endpoint with the token value.</item>
        ///     <item>Checks the response code. If the response code is OK (200) and data is returned, deserializes the data into a <see cref="BranchLocationViewModel"/> object.</item>
        ///     <item>Sets the `ViewBag.IsViewOnly` property to `false` to indicate that the view is editable.</item>
        ///     <item>Returns the view with the deserialized <see cref="BranchLocationViewModel"/> model if data is returned; otherwise, returns the view with a new, empty <see cref="BranchLocationViewModel"/> model.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error message and returns the view with a new, empty <see cref="EmployeeTitleViewModel"/> model.
        /// </para>
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddBranchLocation()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BranchLocation/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BranchLocationViewModel branchLocationViewModel = JsonConvert.DeserializeObject<BranchLocationViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    return View(branchLocationViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return View(new BranchLocationViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocation - AddBranchLocation  {ex.Message}");
                return View(new EmployeeTitleViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a branch location based on the provided <see cref="BranchLocationViewModel"/> request.
        /// </summary>
        /// <param name="request">
        /// The <see cref="BranchLocationViewModel"/> object that contains the details of the branch location to be saved or updated.
        /// </param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the response from the API call. The response will include the status code and data indicating the success or failure of the operation.
        /// If the API call is successful and data is returned, it returns the <see cref="JsonResult"/> with the API response.
        /// If the API call fails, it returns the <see cref="JsonResult"/> with the error response.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Serializes the <see cref="BranchLocationViewModel"/> request object to a JSON string.</item>
        ///     <item>Sends a POST request to the "BranchLocation/Save" endpoint with the serialized JSON string and token value.</item>
        ///     <item>Checks the response code. If the response code is OK (200) and data is returned, it returns the JSON response.</item>
        ///     <item>If the response code is not OK or data is not returned, it also returns the JSON response indicating failure.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error message and returns the JSON response with an internal server error status code (500).
        /// </para>
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(BranchLocationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("BranchLocation/Save", requestBody, tokenValue);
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

                _logger.LogError($"BranchLocation - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of a branch location for editing based on the provided branch ID.
        /// </summary>
        /// <param name="branchid">
        /// The ID of the branch location to be edited.
        /// </param>
        /// <returns>
        /// A <see cref="IActionResult"/> that represents the result of the operation:
        /// <list type="bullet">
        ///     <item>
        ///         If the API call is successful and data is returned, it returns a view named "AddBranchLocation" populated with the <see cref="BranchLocationViewModel"/> object.
        ///     </item>
        ///     <item>
        ///         If the API call fails or no data is returned, it returns <c>null</c>, indicating that no view is rendered.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Requests the branch location details from the "BranchLocation/Edit" endpoint using the provided branch ID and token value.</item>
        ///     <item>Deserializes the response data into a <see cref="BranchLocationViewModel"/> object if the response code is OK (200) and data is returned.</item>
        ///     <item>Returns the "AddBranchLocation" view with the <see cref="BranchLocationViewModel"/> object if successful.</item>
        ///     <item>Returns <c>null</c> if the response code is not OK or no data is returned, indicating that no view will be rendered.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error message and returns a JSON response with an internal server error status code (500).
        /// </para>
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string branchid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BranchLocation/Edit?branchId=" + branchid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BranchLocationViewModel branchLocationViewModel = JsonConvert.DeserializeObject<BranchLocationViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("AddBranchLocation", branchLocationViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"BranchLocation - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves the details of a branch location for viewing based on the provided branch ID.
        /// </summary>
        /// <param name="branchid">
        /// The ID of the branch location to be viewed.
        /// </param>
        /// <returns>
        /// A <see cref="IActionResult"/> that represents the result of the operation:
        /// <list type="bullet">
        ///     <item>
        ///         If the API call is successful and data is returned, it returns a view populated with the <see cref="BranchLocationViewModel"/> object.
        ///     </item>
        ///     <item>
        ///         If the API call fails or no data is returned, it returns <c>null</c>, indicating that no view is rendered.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Requests the branch location details from the "BranchLocation/Edit" endpoint using the provided branch ID and token value.</item>
        ///     <item>Deserializes the response data into a <see cref="BranchLocationViewModel"/> object if the response code is OK (200) and data is returned.</item>
        ///     <item>Returns the view populated with the <see cref="BranchLocationViewModel"/> object if successful.</item>
        ///     <item>Returns <c>null</c> if the response code is not OK or no data is returned, indicating that no view will be rendered.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error message and returns a JSON response with an internal server error status code (500).
        /// </para>
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string branchid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BranchLocation/Edit?branchId=" + branchid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BranchLocationViewModel branchLocationViewModel = JsonConvert.DeserializeObject<BranchLocationViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return View(branchLocationViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"BranchLocation - DetailView  {ex.Message}");
                return Json(response);
            }

        }

        //public IActionResult FillUserDetail(Guid userId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        response = await _apiHelper.GetAsync("BranchLocation/GetBranchAdmin?userId=" + userId, tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK)
        //        {
        //            BranchAdminViewModel data = JsonConvert.DeserializeObject<BranchAdminViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
        //            response.Data = data;
        //            return Json(response);
        //        }
        //        else
        //        {
        //            return Json(response);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"BranchLocation - FillUserDetail  {ex.Message}");
        //        return Json(response);
        //    }
        //}
        /// <summary>
        /// Deletes a branch location based on the provided ID.
        /// </summary>
        /// <param name="Id">
        /// The ID of the branch location to be deleted.
        /// </param>
        /// <returns>
        /// A <see cref="IActionResult"/> that represents the result of the operation:
        /// <list type="bullet">
        ///     <item>
        ///         If the API call is successful and data is returned, it returns a JSON response with the result of the deletion.
        ///     </item>
        ///     <item>
        ///         If the API call is not successful or no data is returned, it also returns a JSON response indicating the failure.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Requests the deletion of the branch location from the "BranchLocation/Delete" endpoint using the provided ID and token value.</item>
        ///     <item>Returns a JSON response with the result of the deletion operation if the response code is OK (200) and data is returned.</item>
        ///     <item>Returns a JSON response indicating failure if the response code is not OK or no data is returned.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error message and returns a JSON response with an internal server error status code (500).
        /// </para>
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("BranchLocation/Delete?branchId=" + Id, tokenValue);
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

                _logger.LogError($"BranchLocation - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays a list of users associated with a specific branch.
        /// </summary>
        /// <param name="BranchID">
        /// The ID of the branch for which to retrieve the user list.
        /// </param>
        /// <returns>
        /// An <see cref="IActionResult"/> that represents the result of the operation:
        /// <list type="bullet">
        ///     <item>
        ///         If the API call is successful and data is returned, it sets the <see cref="ViewBag.CloumnListBranchUser"/> with the list of grid view columns and <see cref="ViewBag.BranchId"/> with the provided branch ID. Returns the view with this data.
        ///     </item>
        ///     <item>
        ///         If the API call is not successful or no data is returned, it sets <see cref="ViewBag.CloumnListBranchUser"/> to null and returns the view with this data.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Requests the dynamic grid view column configuration for the "BranchUserList" grid from the "Common/GetGridViewColumnDynamic" endpoint using the provided branch ID and token value.</item>
        ///     <item>Sets the <see cref="ViewBag.CloumnListBranchUser"/> with the grid view column configuration and <see cref="ViewBag.BranchId"/> with the branch ID.</item>
        ///     <item>Returns the view for displaying the branch user list.</item>
        /// </list>
        /// <para>
        /// If the API call fails or returns no data, it will handle it by setting the respective <see cref="ViewBag"/> properties and rendering the view with the available data.
        /// </para>
        /// </remarks>
        [ValidateUserPermission("Branch User")]
        public async Task<IActionResult> BranchUserList(long BranchID)
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BranchUserList", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnListBranchUser = gcdv;
            }
            else
            {
                ViewBag.CloumnListBranchUser = null;
            }

            ViewBag.BranchId = BranchID;
            return View();
        }

        /// <summary>
        /// Saves the grid column configuration for the Branch User List grid.
        /// </summary>
        /// <param name="columnList">
        /// A list of <see cref="GridColumn"/> objects representing the column configuration to be saved.
        /// </param>
        /// <returns>
        /// An <see cref="IActionResult"/> that represents the result of the operation:
        /// <list type="bullet">
        ///     <item>
        ///         If the <paramref name="columnList"/> is empty, it returns a response with <see cref="ApiResponseModel.Data"/> set to 0.
        ///     </item>
        ///     <item>
        ///         If the column list is not empty, it serializes the list and sends it to the "Common/SaveGridColumn" endpoint to save the configuration. Returns the result of the operation as a JSON response.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Checks if the provided <paramref name="columnList"/> is empty. If so, sets the response data to 0 and returns it.</item>
        ///     <item>Creates an instance of <see cref="AddGirdColumn"/> with the column list and a grid name of "BranchUserList".</item>
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Serializes the <see cref="AddGirdColumn"/> object to JSON and sends it to the "Common/SaveGridColumn" endpoint using a POST request with the provided token value.</item>
        ///     <item>Handles the response based on the HTTP status code, returning the result as a JSON response.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error and returns a JSON response with the error information.
        /// </para>
        /// </remarks>
        public async Task<IActionResult> SaveGridColumnDynamicBranchUser(List<GridColumn> columnList)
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
                agc.GridName = "BranchUserList";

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
                _logger.LogError($"BranchLocation - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the Branch User List grid.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> that represents the result of the operation:
        /// <list type="bullet">
        ///     <item>
        ///         If the request to retrieve the grid column configuration is successful and data is available, returns the data as a JSON response.
        ///     </item>
        ///     <item>
        ///         If the request is not successful or no data is available, returns the response as a JSON result indicating the issue.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Calls the "Common/GetGridViewColumnDynamic" endpoint with a grid name of "BranchUserList" to retrieve the column configuration for the Branch User List grid.</item>
        ///     <item>Handles the response based on the HTTP status code, returning the result as a JSON response.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error and returns a JSON response with the error information.
        /// </para>
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamicBranchUser()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BranchUserList", tokenValue);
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
                _logger.LogError($"BranchLocation - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of branch users based on the specified search text and branch ID.
        /// </summary>
        /// <param name="request">The data source request model containing pagination and sorting information.</param>
        /// <param name="SearchText">The text to search for within the branch users. If null or whitespace, no search filter is applied.</param>
        /// <param name="BranchId">The ID of the branch for which users are being retrieved.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> that represents the result of the operation:
        /// <list type="bullet">
        ///     <item>
        ///         If the request to retrieve branch users is successful and data is available, returns a JSON response containing the data and total count.
        ///     </item>
        ///     <item>
        ///         If the request is not successful or no data is available, returns a JSON response indicating failure.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Creates a <see cref="Rogue.Common.Models.SearchRequestModel"/> instance with the provided search text, branch ID, and data source request model.</item>
        ///     <item>Serializes the search request model to JSON format.</item>
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Sends a POST request to the "BranchLocation/GetBranchUsers" endpoint to get branch users based on the search criteria.</item>
        ///     <item>Handles the response based on the HTTP status code, returning the result as a JSON response with data and total count if successful.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error and returns a JSON response with error information.
        /// </para>
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllBranchUser([DataSourceRequest] DataSourceRequest request, string SearchText, long BranchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    BranchId = BranchId,
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("BranchLocation/GetBranchUsers", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BranchUsersViewModelData objDataResponse = JsonConvert.DeserializeObject<BranchUsersViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"BranchLocation - GetAllBranchUser  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of counties based on the specified state ID and returns it as a JSON response.
        /// </summary>
        /// <param name="stateId">The ID of the state for which counties are being retrieved.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> that represents the result of the operation:
        /// <list type="bullet">
        ///     <item>
        ///         If the request to retrieve counties is successful, returns a JSON response containing the list of counties as <see cref="SelectListItem"/> objects.
        ///     </item>
        ///     <item>
        ///         If the request is not successful, returns a JSON response with the error information.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Sends a GET request to the "JobTicketTaxMaster/FillCountyByStateId" endpoint with the specified state ID.</item>
        ///     <item>Deserializes the response data into a list of <see cref="SelectListItem"/> objects if the response is successful.</item>
        ///     <item>Returns the list of counties as a JSON response.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error and returns a JSON response with error information.
        /// </para>
        /// </remarks>
        public async Task<IActionResult> FillCountyDdl(long stateId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/FillCountyByStateId?stateId=" + stateId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    response.Data = data;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocation - FillCountyDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of cities based on the specified county ID and returns it as a JSON response.
        /// </summary>
        /// <param name="countyId">The ID of the county for which cities are being retrieved.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> that represents the result of the operation:
        /// <list type="bullet">
        ///     <item>
        ///         If the request to retrieve cities is successful, returns a JSON response containing the list of cities as <see cref="SelectListItem"/> objects.
        ///     </item>
        ///     <item>
        ///         If the request is not successful, returns a JSON response with the error information.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the authentication token for the current user from claims.</item>
        ///     <item>Sends a GET request to the "JobTicketTaxMaster/FillCity" endpoint with the specified county ID.</item>
        ///     <item>Deserializes the response data into a list of <see cref="SelectListItem"/> objects if the response is successful.</item>
        ///     <item>Returns the list of cities as a JSON response.</item>
        /// </list>
        /// <para>
        /// In case of an exception, logs the error and returns a JSON response with error information.
        /// </para>
        /// </remarks>
        public async Task<IActionResult> FillCityDdl(long countyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/FillCity?countyId=" + countyId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    response.Data = data;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocation - FillCityDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of branch location brnach name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "BranchLocation/BranchLocationBrnachNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> BranchLocationBrnachNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BranchLocation/BranchLocationBrnachNameFilter", tokenValue);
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
                _logger.LogError($"BranchLocationController - BranchLocationBrnachNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of branch location city for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "BranchLocation/BranchLocationCityFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> BranchLocationCityFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BranchLocation/BranchLocationCityFilter", tokenValue);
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
                _logger.LogError($"BranchLocationController - BranchLocationCityFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of branch user name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "BranchLocation/BranchUserNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> BranchUserNameFilter(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BranchLocation/BranchUserNameFilter?branchLocationId=" + branchLocationId, tokenValue);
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
                _logger.LogError($"BranchLocationController - BranchUserNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of branch user department name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "BranchLocation/BranchUserDepartmentNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> BranchUserDepartmentNameFilter(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BranchLocation/BranchUserDepartmentNameFilter?branchLocationId=" + branchLocationId, tokenValue);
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
                _logger.LogError($"BranchLocationController - BranchUserDepartmentNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of branch user branch name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "BranchLocation/BranchUserBranchNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> BranchUserBranchNameFilter(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BranchLocation/BranchUserBranchNameFilter?branchLocationId=" + branchLocationId, tokenValue);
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
                _logger.LogError($"BranchLocationController - BranchUserBranchNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        //[HttpPost]
        //public IActionResult AssignEmployeesToBranch(long branchId, List<Guid> employeeIds)
        //{
        //    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //    var payload = JsonConvert.SerializeObject(new
        //    {
        //        BranchId = branchId,
        //        EmployeeIds = employeeIds
        //    });

        //    var response = await _apiHelper.PostAsync("BranchLocation/AssignEmployeesToBranch", payload, tokenValue);
        //    return Json(response);
        //}
        [HttpPost]
        public async Task<IActionResult> AssignEmployeesToBranch([FromBody] AssignBranchUsersRequest request)
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var payload = JsonConvert.SerializeObject(request);

            var response = await _apiHelper.PostAsync("BranchLocation/AssignEmployeesToBranch", payload, tokenValue);
            return Json(response);
        }


    }
}
