using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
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
    public class PerDiemSettingController : Controller
    {
        private readonly ILogger<PerDiemSettingController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public PerDiemSettingController(ILogger<PerDiemSettingController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for Per Diem Settings, including dynamically loaded grid view columns.
        /// </summary>
        /// <returns>
        /// The view for the Per Diem Settings index, with grid view columns populated from the API response.
        /// </returns>
        /// <remarks>
        /// This method retrieves a list of grid view columns for the "PerDiemSetting" grid from an API endpoint. 
        /// The columns are dynamically loaded and passed to the view using `ViewBag`. If the API response is successful, 
        /// the columns are serialized into a list of `GridViewColumnDynamicViewModel` objects. If the response is not successful,
        /// `ViewBag.CloumnList` is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=PerDiemSetting", tokenValue);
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
        /// Saves or updates the dynamic grid column settings for the Per Diem Setting grid.
        /// </summary>
        /// <param name="columnList">A list of `GridColumn` objects representing the column settings to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. 
        /// If the `columnList` is empty, the response data will be set to 0. Otherwise, the API response is returned.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided list of columns into a JSON string and sends it to the API endpoint for saving or updating. 
        /// The `GridName` is hardcoded as "PerDiemSetting". The API token is retrieved from the user's claims. If an exception occurs, 
        /// an error message is logged, and the API response is returned.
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
                agc.GridName = "PerDiemSetting";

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
                _logger.LogError($"PerDiemSetting - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column settings for the Per Diem Setting grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column settings retrieved from the API. 
        /// If the API call is successful and data is returned, the response will include the dynamic grid columns. 
        /// If the call is not successful or no data is found, the response will still be returned with the appropriate status.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve dynamic grid column settings for the "PerDiemSetting" grid. 
        /// The API token is obtained from the user's claims. If an exception occurs during the process, an error message is logged, 
        /// and the response is returned. The response is always returned as JSON.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=PerDiemSetting", tokenValue);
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
                _logger.LogError($"PerDiemSetting - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of Per Diem settings based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters, including pagination and sorting information.</param>
        /// <param name="SearchText">The text to filter the Per Diem settings. If null or whitespace, it is treated as an empty string.</param>
        /// <returns>
        /// A JSON result containing a `DataSourceResult` with the filtered and paginated Per Diem settings data. 
        /// If the response is successful and data is returned, it will include the `Data` and `Total` fields. 
        /// If the response is not successful, a boolean `false` is returned.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model from the provided search text and data source request parameters. 
        /// It then serializes this model to a JSON string and sends it to the API for processing. 
        /// The API token is retrieved from the user's claims. If an exception occurs, the method logs the error and returns a JSON response with an error code and message.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllPerDiemSetting([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PerDiemSetting/GetAllPerDiemSetting", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PerDiemSettingViewModelData objDataResponse = JsonConvert.DeserializeObject<PerDiemSettingViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PerDiemSettingController - GetAllPerDiemSetting  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new Per Diem setting.
        /// </summary>
        /// <returns>
        /// The view for adding a new Per Diem setting. 
        /// If the API call is successful and data is returned, it populates the view model with the retrieved data. 
        /// If the call is not successful or no data is found, it returns a new `PerDiemSettingViewModel` instance.
        /// </returns>
        /// <remarks>
        /// This method sets the `ViewBag.IsAddUpdateText` to "Add" to indicate that the view is for adding a new setting. 
        /// It retrieves the data for the new Per Diem setting from the API and deserializes it into a `PerDiemSettingViewModel` object. 
        /// It also populates the `ListOfBillable` property with a dropdown list of billable options using `CommonMethods.YesNoDropDownList()`. 
        /// If an exception occurs, it logs the error and returns a new, empty view model.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddPerDiemSetting()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ViewBag.IsAddUpdateText = "Add";
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemSetting/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PerDiemSettingViewModel perDiemSettingViewModel = JsonConvert.DeserializeObject<PerDiemSettingViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    perDiemSettingViewModel.ListOfBillable = CommonMethods.YesNoDropDownList();
                    return View(perDiemSettingViewModel);
                }
                else
                {
                    return View(new PerDiemSettingViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingController - AddPerDiemSetting  {ex}");
                return View(new PerDiemSettingViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a Per Diem setting based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing the Per Diem setting data to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. 
        /// The response will contain data if the operation was successful; otherwise, it will include an error message.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided `PerDiemSettingViewModel` into a JSON string and sends it to the API for saving or updating the Per Diem setting.
        /// The `HttpPost` attribute indicates that this action will handle HTTP POST requests.
        /// If an exception occurs, it logs the error and returns an `InternalServerError` response with the exception message.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SaveOrUpdate(PerDiemSettingViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PerDiemSetting/Save", requestBody, tokenValue);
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

                _logger.LogError($"PerDiemSettingController - SaveOrUpdate  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a Per Diem setting for editing based on the provided ID.
        /// </summary>
        /// <param name="id">The ID of the Per Diem setting to be edited.</param>
        /// <returns>
        /// A view with the Per Diem setting details if found; otherwise, returns null.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to retrieve the Per Diem setting for the specified ID from the API.
        /// If successful, it deserializes the response into a `PerDiemSettingViewModel` and prepares it for editing.
        /// The view is set to "AddPerDiemSetting" with the model populated and an "Update" flag in the `ViewBag`.
        /// If an exception occurs, it logs the error and returns an `InternalServerError` response with the exception message.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemSetting/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PerDiemSettingViewModel perDiemSettingViewModel = JsonConvert.DeserializeObject<PerDiemSettingViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    perDiemSettingViewModel.ListOfBillable = CommonMethods.YesNoDropDownList();
                    return View("AddPerDiemSetting", perDiemSettingViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PerDiemSettingController - Edit  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the details of a Per Diem setting based on the provided ID.
        /// </summary>
        /// <param name="id">The ID of the Per Diem setting to be viewed in detail.</param>
        /// <returns>
        /// A view with the details of the Per Diem setting if found; otherwise, returns null.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to retrieve the Per Diem setting details for the specified ID from the API.
        /// If successful, it deserializes the response into a `PerDiemSettingViewModel` and populates the `ListOfBillable` property.
        /// The view is returned with the model populated with detailed information.
        /// If an exception occurs, it logs the error and returns an `InternalServerError` response with the exception message.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemSetting/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PerDiemSettingViewModel onboardingTemplateViewModel = JsonConvert.DeserializeObject<PerDiemSettingViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    onboardingTemplateViewModel.ListOfBillable = CommonMethods.YesNoDropDownList();
                    return View(onboardingTemplateViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PerDiemSettingController - DetailView  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a Per Diem setting based on the provided ID.
        /// </summary>
        /// <param name="id">The ID of the Per Diem setting to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the deletion operation.
        /// If successful, it returns the response from the API. Otherwise, it returns the error response.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API to remove the Per Diem setting with the specified ID.
        /// If the deletion is successful, it returns the JSON response from the API.
        /// If an exception occurs, it logs the error and returns an `InternalServerError` response with the exception message.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("PerDiemSetting/Delete?id=" + id, tokenValue);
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

                _logger.LogError($"PerDiemSettingController - Delete  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects a Per Diem setting based on the provided ID and status.
        /// </summary>
        /// <param name="id">The ID of the Per Diem setting to be approved or rejected.</param>
        /// <param name="status">The status to set (e.g., approved or rejected).</param>
        /// <param name="reason">The reason for rejection, if applicable.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the approval/rejection operation.
        /// If successful, it returns the JSON response from the API.
        /// </returns>
        /// <remarks>
        /// This method creates an `ApproveRejectViewModel` instance with the provided ID, status, and reason.
        /// It serializes this view model into a JSON string and sends it to the API for processing.
        /// The method then returns the JSON response from the API.
        /// If an exception occurs, it logs the error and returns the JSON response with the exception message.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> PerDiemSettingApproveReject(Guid id, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    Id = id,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PerDiemSetting/ChangeApprovedStatus", requestBody, tokenValue);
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
                _logger.LogError($"PerDiemSettingController - PerDiemApproveReject  {ex}");
                return Json(response);
            }
        }


        #region GetCustomerUOMOnly
        /// <summary>
        /// Retrieves the unit of measure (UOM) for a customer based on the provided customer ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom to retrieve the unit of measure.</param>
        /// <returns>
        /// A JSON result containing the unit of measure (UOM) options for the specified customer. 
        /// If the customer ID is invalid, it returns a `BadRequest` response with an error message. 
        /// If an error occurs during processing, it returns an `InternalServerError` response with the exception message.
        /// </returns>
        /// <remarks>
        /// This method checks if the provided `customerId` is valid. If it is less than or equal to zero, it returns a `BadRequest` response with an appropriate error message.
        /// Otherwise, it sends a GET request to the API to retrieve the UOM options for the specified customer.
        /// If an exception occurs during this process, it logs the error and returns an `InternalServerError` response with the exception message.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> GetCustomerUOMOnly(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    response.Data = new List<SelectListItem>();
                    return StatusCode(response.Code, response);
                }
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Customer/GetCustomerUOMOnly?customerId=" + customerId, tokenValue);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                response.Data = new List<SelectListItem>();
                _logger.LogError($"PerDiemSettingController GetCustomerUOMOnly - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Retrieves a list of approved statuses for Per Diem settings, excluding the 'Draft' status.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `EnumModel` objects representing the approved statuses.
        /// Each `EnumModel` object contains a value and the name of the approved status.
        /// </returns>
        /// <remarks>
        /// This method enumerates the values of the `ApprovedStatusEnum` enum and creates a list of `EnumModel` objects.
        /// It excludes the 'Draft' status from the list and returns the result as a JSON response.
        /// The `EnumModel` class is used to represent each enum value with its corresponding name.
        /// </remarks>
        [HttpGet]
        public IActionResult PerDiemSettingApprovedStatusFilter()
        {
            List<EnumModel> enumApprovedStatus = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(p => p.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumApprovedStatus);
        }

        /// <summary>
        /// Retrieves a list of billable status options (Yes/No) for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing the billable status options.
        /// </returns>
        /// <remarks>
        /// This method calls the `YesNoDropDownList` method from the `CommonMethods` class to generate a list of `SelectListItem` objects.
        /// These objects represent the "Yes" and "No" options typically used for billable status filtering.
        /// The result is returned as a JSON response.
        /// </remarks>
        [HttpGet]
        public IActionResult BillableStatusFilter()
        {
            List<SelectListItem> billabeList = CommonMethods.YesNoDropDownList();
            return Json(billabeList);
        }

        /// <summary>
        /// Retrieves a list of Per Diem setting names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing the Per Diem setting names.
        /// If the API response is not successful or contains no data, it returns the response as is.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PerDiemSetting/PerDiemSettingNameFilter" to fetch Per Diem setting names.
        /// It deserializes the response into a list of `SelectListItem` objects for use in dropdowns or filters.
        /// If an exception occurs during the process, it logs the error and returns an `InternalServerError` response with the exception message.
        /// </remarks>
        public async Task<IActionResult> PerDiemSettingNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemSetting/PerDiemSettingNameFilter", tokenValue);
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
                _logger.LogError($"PerDiemSetting - PerDiemSettingNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of unit of measure (UOM) options for Per Diem settings.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing the UOM options.
        /// If the API response is not successful or contains no data, it returns the response as is.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PerDiemSetting/PerDiemSettingUOMFilter" to fetch UOM options for Per Diem settings.
        /// It deserializes the response into a list of `SelectListItem` objects for use in dropdowns or filters.
        /// If an exception occurs during the process, it logs the error and returns an `InternalServerError` response with the exception message.
        /// </remarks>
        public async Task<IActionResult> PerDiemSettingUOMFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemSetting/PerDiemSettingUOMFilter", tokenValue);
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
                _logger.LogError($"PerDiemSetting - PerDiemSettingUOMFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customers for filtering Per Diem settings.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing the customer options.
        /// If the API response is not successful or contains no data, it returns the response as is.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PerDiemSetting/PerDiemCustomerFilter" to fetch customer options for filtering Per Diem settings.
        /// It deserializes the response into a list of `SelectListItem` objects for use in dropdowns or filters.
        /// If an exception occurs during the process, it logs the error and returns an `InternalServerError` response with the exception message.
        /// </remarks>
        public async Task<IActionResult> PerDiemCustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemSetting/PerDiemCustomerFilter", tokenValue);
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
                _logger.LogError($"PerDiemSetting - PerDiemCustomerFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
