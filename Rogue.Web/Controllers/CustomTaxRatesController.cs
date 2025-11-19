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
    public class CustomTaxRatesController : Controller
    {
        private readonly ILogger<CustomTaxRatesController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public CustomTaxRatesController(ILogger<CustomTaxRatesController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the custom tax rates, populating it with dynamic grid column configurations.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="ViewResult"/> representing the index view. The view is populated with dynamic grid column
        /// configurations retrieved from the API. If no columns are retrieved or an error occurs, the <see cref="ViewBag.CloumnList"/>
        /// is set to <c>null</c>.
        /// </returns>
        /// <remarks>
        /// This method retrieves dynamic column configurations for the grid named "CustomTaxRates" from an API. It uses the token
        /// from the user's claims for authentication. The retrieved column configurations are then deserialized and passed to the view
        /// via the <see cref="ViewBag"/> for rendering.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=CustomTaxRates", tokenValue);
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
        /// Saves or updates the dynamic grid column configurations for the "CustomTaxRates" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved or updated.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing the status of the operation. If the <paramref name="columnList"/> is empty,
        /// the response data is set to 0. If the operation is successful, the API response is returned. If an error occurs, the error
        /// message is logged, and the response is returned with the appropriate error code.
        /// </returns>
        /// <remarks>
        /// This method serializes the list of grid columns into a JSON body and sends it to the API to be saved or updated. It uses the
        /// token from the user's claims for authentication. The API endpoint expects a JSON payload with the grid column data and
        /// the grid name "CustomTaxRates". The method handles both successful and unsuccessful responses, logging any errors that
        /// occur during the process.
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
                agc.GridName = "CustomTaxRates";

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
                _logger.LogError($"CustomTaxRates - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configurations for the "CustomTaxRates" grid.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing the grid column configurations. If the API response code is OK and the
        /// response data is not null, the data is returned as part of the JSON result. If the response code is not OK or an error
        /// occurs, the response is returned with the appropriate status code and error message.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to get the dynamic column configurations for the grid named "CustomTaxRates".
        /// It uses the token from the user's claims for authentication. The method handles both successful and unsuccessful responses,
        /// logging any errors that occur during the process.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=CustomTaxRates", tokenValue);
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
                _logger.LogError($"CustomTaxRates - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of custom tax rates based on the search text and data source request.
        /// </summary>
        /// <param name="request">The data source request model containing pagination and sorting information.</param>
        /// <param name="SearchText">The text to search for in the custom tax rates.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing the paginated list of custom tax rates. If the API response is successful,
        /// it returns a <see cref="DataSourceResult"/> with the data and total count. If the response is not successful, it returns 
        /// false. In case of an exception, it returns a <see cref="ApiResponseModel"/> with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to get a list of custom tax rates filtered by the search text. It uses the token from 
        /// the user's claims for authentication. The search request model is built based on the provided search text and data source 
        /// request. The method handles both successful and unsuccessful responses, logging any errors that occur during the process.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllCustomTaxRates([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("CustomTaxRates/GetAllCustomTaxRates", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomTaxRatesViewModelData objDataResponse = JsonConvert.DeserializeObject<CustomTaxRatesViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"CustomTaxRates - GetAllCustomTaxRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the necessary data to display the form for adding a new custom tax rate.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="PartialViewResult"/> for the "_AddCustomTaxRates" view. If the API request is successful and data is 
        /// returned, it provides a <see cref="CustomTaxRatesViewModel"/> populated with the data. If the request fails or an exception
        /// occurs, it returns a <see cref="CustomTaxRatesViewModel"/> with default values. In case of an error, the error is logged.
        /// </returns>
        /// <remarks>
        /// This method checks the user's permissions before attempting to retrieve data for the custom tax rates form. It uses the user's 
        /// authentication token to make a request to the API. If the API call succeeds, it populates a view model with the returned data. 
        /// If the call fails or an exception is caught, it initializes and returns a default view model. The method also sets view-related 
        /// flags to control the state of the form.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddCustomTaxRates()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomTaxRates/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomTaxRatesViewModel customTaxRatesViewModel = JsonConvert.DeserializeObject<CustomTaxRatesViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return PartialView("_AddCustomTaxRates", customTaxRatesViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddCustomTaxRates", new CustomTaxRatesViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomTaxRates - AddCustomTaxRates  {ex.Message}");
                return PartialView("_AddCustomTaxRates", new CustomTaxRatesViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a custom tax rate based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing the details of the custom tax rate to be saved or updated.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> indicating the result of the save or update operation. The response contains 
        /// information about the success or failure of the operation. If successful, the response includes data about the operation. 
        /// In case of an error, the response includes an appropriate error message and status code.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <see cref="CustomTaxRatesViewModel"/> to a JSON string and sends it to the API endpoint
        /// for saving or updating the custom tax rate. The method uses the user's authentication token to authorize the request. It handles
        /// both success and failure scenarios, logging any exceptions that occur during the process.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(CustomTaxRatesViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("CustomTaxRates/Save", requestBody, tokenValue);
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

                _logger.LogError($"CustomTaxRates - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a custom tax rate for editing.
        /// </summary>
        /// <param name="id">The unique identifier of the custom tax rate to be edited.</param>
        /// <returns>
        /// Returns a <see cref="PartialViewResult"/> that contains the view for editing the custom tax rate. If the retrieval 
        /// of data is successful, the view is populated with the details of the custom tax rate. If no data is found or an error occurs, 
        /// an empty view model is returned. In case of an exception, the method logs the error and returns a JSON response with 
        /// error details.
        /// </returns>
        /// <remarks>
        /// This method uses the provided <paramref name="id"/> to fetch the details of the custom tax rate from the API. The response
        /// is deserialized into a <see cref="CustomTaxRatesViewModel"/> and passed to the partial view for editing. The method handles
        /// both successful data retrieval and error scenarios, logging exceptions as needed.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomTaxRates/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomTaxRatesViewModel customTaxRatesViewModel = JsonConvert.DeserializeObject<CustomTaxRatesViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddCustomTaxRates", customTaxRatesViewModel);
                }
                return PartialView("_AddCustomTaxRates", new CustomTaxRatesViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"CustomTaxRates - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a custom tax rate based on the provided identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the custom tax rate to be deleted.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> indicating the success or failure of the delete operation. If the deletion is successful,
        /// the response will contain information about the operation. If the deletion fails, the response will include relevant error details.
        /// In case of an exception, the method logs the error and returns a JSON response with the exception message.
        /// </returns>
        /// <remarks>
        /// This method uses the provided <paramref name="Id"/> to make a delete request to the API. It handles both successful and 
        /// failed delete operations. If an exception occurs during the process, it is logged, and a JSON response with the error details 
        /// is returned.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("CustomTaxRates/Delete?id=" + Id, tokenValue);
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

                _logger.LogError($"CustomTaxRates - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of custom tax names for filtering purposes.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects if the retrieval is successful. 
        /// If the retrieval fails, the response will include the appropriate error details.
        /// In case of an exception, the method logs the error and returns a JSON response with the error message.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the API to fetch a list of custom tax names. The list is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects for use in dropdowns or filters. If the API call fails or an exception occurs, 
        /// the method handles these scenarios by logging the error and returning a JSON response with the error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> CustomTaxNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomTaxRates/CustomTaxNameFilter", tokenValue);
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
                _logger.LogError($"CustomTaxRates - CustomTaxNameFilter {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of state agency names for filtering purposes.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects if the retrieval is successful. 
        /// If the retrieval fails, the response will include the appropriate error details.
        /// In case of an exception, the method logs the error and returns a JSON response with the error message.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the API to fetch a list of state agency names. The list is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects for use in dropdowns or filters. If the API call fails or an exception occurs, 
        /// the method handles these scenarios by logging the error and returning a JSON response with the error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> StateAgencyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomTaxRates/StateAgencyNameFilter", tokenValue);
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
                _logger.LogError($"CustomTaxRates - StateAgencyNameFilter {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of tax department names for filtering purposes.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects if the retrieval is successful. 
        /// If the retrieval fails, the response will include the appropriate error details.
        /// In case of an exception, the method logs the error and returns a JSON response with the error message.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the API to fetch a list of tax department names. The list is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects for use in dropdowns or filters. If the API call fails or an exception occurs, 
        /// the method handles these scenarios by logging the error and returning a JSON response with the error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> TaxDepartmentNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomTaxRates/TaxDepartmentNameFilter", tokenValue);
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
                _logger.LogError($"CustomTaxRates - TaxDepartmentNameFilter {ex}");
                return Json(response);
            }
        }
    }
}
