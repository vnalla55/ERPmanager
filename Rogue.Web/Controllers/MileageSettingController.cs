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
    public class MileageSettingController : Controller
    {
        private readonly ILogger<MileageSettingController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public MileageSettingController(ILogger<MileageSettingController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for mileage settings, including dynamic grid columns.
        /// </summary>
        /// <returns>
        /// A view displaying mileage settings with grid columns configured dynamically.
        /// </returns>
        /// <remarks>
        /// This method retrieves dynamic grid column configurations for the "MileageSetting" grid from the API.
        /// The configurations are deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> and assigned to the ViewBag.
        /// If the API request is unsuccessful or returns no data, the ViewBag is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=MileageSetting", tokenValue);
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
        /// Saves or updates the dynamic grid column configuration for the "MileageSetting" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid column configuration to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the save or update operation. The response contains the status code and message.
        /// </returns>
        /// <remarks>
        /// This method processes a list of grid columns and saves or updates the configuration for the "MileageSetting" grid.
        /// If the provided column list is empty, it returns a response with data set to 0.
        /// Otherwise, it serializes the column list into a request body, sends a POST request to the API to save the configuration,
        /// and returns the response from the API. In case of an error, the exception is logged, and the response is returned with the error information.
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
                agc.GridName = "MileageSetting";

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
                _logger.LogError($"MileageSetting - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the "MileageSetting" grid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the current grid column configuration. The response includes the status code and the configuration data.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to retrieve the dynamic grid column configuration for the "MileageSetting" grid.
        /// If the request is successful and the data is available, it returns the configuration data in JSON format.
        /// If an error occurs during the process, the exception is logged, and the response is returned with the error information.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=MileageSetting", tokenValue);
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
                _logger.LogError($"MileageSetting - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of mileage settings based on search criteria and request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters, such as paging, sorting, and filtering information.</param>
        /// <param name="SearchText">The text to search for within the mileage settings. This parameter is optional.</param>
        /// <returns>
        /// A JSON response containing the paginated list of mileage settings. The response includes the data and total count of records.
        /// If an error occurs during the process, the response will include error information and the status code will be set to 500 (Internal Server Error).
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model using the provided search text and data source request parameters.
        /// It sends a POST request to retrieve the mileage settings data. If successful, it returns a paginated list of mileage settings in JSON format.
        /// If an error occurs, it logs the exception and returns an error response with status code 500.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllMileageSetting([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("MileageSetting/GetAllMileageSetting", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    MileageSettingViewModelData objDataResponse = JsonConvert.DeserializeObject<MileageSettingViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"MileageSettingController - GetAllMileageSetting  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new mileage setting.
        /// </summary>
        /// <returns>
        /// A view containing the form to add a new mileage setting. If the retrieval of data fails, an empty view model is provided.
        /// If an exception occurs, it logs the error and returns an empty view model.
        /// </returns>
        /// <remarks>
        /// This method retrieves initial data required for adding a mileage setting, including a dropdown list for billable status.
        /// It sets up the view model for the "Add" operation and returns the view for user input.
        /// If the data retrieval fails or an exception occurs, it logs the error and returns an empty view model.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddMileageSetting()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ViewBag.IsAddUpdateText = "Add";
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("MileageSetting/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    MileageSettingViewModel MileageSettingViewModel = JsonConvert.DeserializeObject<MileageSettingViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    MileageSettingViewModel.ListOfBillable = CommonMethods.YesNoDropDownList();
                    return View(MileageSettingViewModel);
                }
                else
                {
                    return View(new MileageSettingViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageSettingController - AddMileageSetting  {ex}");
                return View(new MileageSettingViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a mileage setting based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing the mileage setting data to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the save or update operation.
        /// If the operation is successful, the response includes the success information.
        /// If an error occurs, the response includes error details and the status code is set to 500 (Internal Server Error).
        /// </returns>
        /// <remarks>
        /// This method serializes the provided mileage setting view model into a JSON string and sends it to the server for processing.
        /// It expects a response indicating the success or failure of the operation and returns this response to the client.
        /// In case of an exception, it logs the error and returns an appropriate error response.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SaveOrUpdate(MileageSettingViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("MileageSetting/Save", requestBody, tokenValue);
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

                _logger.LogError($"MileageSettingController - SaveOrUpdate  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of a specific mileage setting for editing.
        /// </summary>
        /// <param name="id">The identifier of the mileage setting to retrieve.</param>
        /// <returns>
        /// The view with the mileage setting details for editing if the operation is successful.
        /// If the mileage setting is found, it populates the view with the retrieved data.
        /// If an error occurs, returns a JSON response with error details and status code 500 (Internal Server Error).
        /// </returns>
        /// <remarks>
        /// This method fetches the mileage setting details based on the provided ID and prepares the view for editing.
        /// It populates the view model with the details and includes a list of billable options in the view bag.
        /// In case of an exception, it logs the error and returns an appropriate error response.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("MileageSetting/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    MileageSettingViewModel MileageSettingViewModel = JsonConvert.DeserializeObject<MileageSettingViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    MileageSettingViewModel.ListOfBillable = CommonMethods.YesNoDropDownList();
                    return View("AddMileageSetting", MileageSettingViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"MileageSettingController - Edit  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves the details of a specific mileage setting for viewing.
        /// </summary>
        /// <param name="id">The identifier of the mileage setting to retrieve.</param>
        /// <returns>
        /// The view with the mileage setting details if the operation is successful.
        /// If the mileage setting is found, it populates the view model with the retrieved data.
        /// If an error occurs, returns a JSON response with error details and status code 500 (Internal Server Error).
        /// </returns>
        /// <remarks>
        /// This method fetches the mileage setting details based on the provided ID and prepares the view for detailed display.
        /// It populates the view model with the details and includes a list of billable options in the view model.
        /// In case of an exception, it logs the error and returns an appropriate error response.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("MileageSetting/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    MileageSettingViewModel onboardingTemplateViewModel = JsonConvert.DeserializeObject<MileageSettingViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    onboardingTemplateViewModel.ListOfBillable = CommonMethods.YesNoDropDownList();
                    return View(onboardingTemplateViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"MileageSettingController - DetailView  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a mileage setting based on the provided identifier.
        /// </summary>
        /// <param name="id">The identifier of the mileage setting to delete.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the delete operation.
        /// If successful, the response will contain status code 200 (OK).
        /// If the operation fails, the response will include an appropriate error message.
        /// In case of an exception, the response will have status code 500 (Internal Server Error) and the error message.
        /// </returns>
        /// <remarks>
        /// This method sends a delete request to remove the specified mileage setting from the system.
        /// It checks if the operation was successful and returns a JSON response with the result.
        /// If an exception occurs during the process, it logs the error and returns an error response with status code 500.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("MileageSetting/Delete?id=" + id, tokenValue);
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

                _logger.LogError($"MileageSettingController - Delete  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects a mileage setting based on the provided identifier and status.
        /// </summary>
        /// <param name="id">The identifier of the mileage setting to approve or reject.</param>
        /// <param name="status">The status indicating whether to approve (e.g., 1) or reject (e.g., 0) the mileage setting.</param>
        /// <param name="reason">The reason for rejection, if applicable. Defaults to an empty string if not provided.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the approval or rejection operation.
        /// If the operation is successful, the response will contain status code 200 (OK).
        /// If the operation fails, the response will include an appropriate error message.
        /// In case of an exception, the response will have status code 500 (Internal Server Error) and the error message.
        /// </returns>
        /// <remarks>
        /// This method sends a request to update the approval status of a mileage setting based on the provided ID, status, and reason.
        /// It prepares a request body with the approval or rejection details and sends it to the server.
        /// The method returns a JSON response with the result of the operation.
        /// If an exception occurs during the process, it logs the error and returns an error response with status code 500.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> MileageSettingApproveReject(Guid id, int status, string reason = "")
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
                response = await _apiHelper.PostAsync("MileageSetting/ChangeApprovedStatus", requestBody, tokenValue);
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
                _logger.LogError($"MileageSettingController - MileageApproveReject  {ex}");
                return Json(response);
            }
        }

        #region GetCustomerUOMOnly
        /// <summary>
        /// Retrieves the units of measure (UOM) for a specific customer.
        /// </summary>
        /// <param name="customerId">The identifier of the customer for whom to retrieve the units of measure.</param>
        /// <returns>
        /// A JSON response containing the units of measure for the specified customer.
        /// If the customer ID is invalid or less than or equal to zero, the response will include a bad request status code (400) and an error message.
        /// If an error occurs during the retrieval process, the response will include a status code 500 (Internal Server Error) and an appropriate error message.
        /// </returns>
        /// <remarks>
        /// This method fetches the units of measure associated with the specified customer ID.
        /// If the customer ID is invalid (i.e., less than or equal to zero), the method returns a bad request response with an error message.
        /// If the retrieval operation encounters an exception, it logs the error and returns an internal server error response.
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
                _logger.LogError($"MileageSettingController GetCustomerUOMOnly - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Retrieves a list of approved statuses for mileage settings, excluding the draft status.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of approved statuses for mileage settings.
        /// Each status is represented by an enumeration value and its corresponding name.
        /// The draft status is excluded from the list.
        /// </returns>
        /// <remarks>
        /// This method generates a list of approved statuses by converting the `ApprovedStatusEnum` enumeration to a list of `EnumModel` objects.
        /// The draft status is excluded from the list to provide only relevant approved statuses.
        /// The list is returned as a JSON response for use in UI elements such as drop-down lists or filters.
        /// </remarks>
        [HttpGet]
        public IActionResult MileageSettingApprovedStatusFilter()
        {
            List<EnumModel> enumApprovedStatus = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(p => p.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumApprovedStatus);
        }

        /// <summary>
        /// Retrieves a list of billable status options for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of billable status options.
        /// Each option is represented as a `SelectListItem`, typically used in UI elements like drop-down lists.
        /// The options include "Yes" and "No" choices for indicating billable status.
        /// </returns>
        /// <remarks>
        /// This method utilizes the `CommonMethods.YesNoDropDownList()` function to generate a list of `SelectListItem` objects.
        /// This list is commonly used to provide filtering options in user interfaces, allowing users to select between "Yes" and "No" values for billable status.
        /// The list is returned as a JSON response for use in UI elements.
        /// </remarks>
        [HttpGet]
        public IActionResult BillableStatusFilter()
        {
            List<SelectListItem> billabeList = CommonMethods.YesNoDropDownList();
            return Json(billabeList);
        }

        /// <summary>
        /// Retrieves a list of mileage setting names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of mileage setting names.
        /// Each name is represented as a `SelectListItem`, typically used in UI elements like drop-down lists.
        /// If successful, the response will include the list of mileage setting names. If there is an issue, the response will include error details.
        /// </returns>
        /// <remarks>
        /// This method requests a list of mileage setting names from the API endpoint "MileageSetting/MileageSettingNameFilter".
        /// It expects a JSON response containing a list of `SelectListItem` objects, which can be used for filtering options in user interfaces.
        /// In case of a failure or exception, the response will contain an appropriate error message.
        /// </remarks>
        public async Task<IActionResult> MileageSettingNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("MileageSetting/MileageSettingNameFilter", tokenValue);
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
                _logger.LogError($"MileageSetting - MileageSettingNameFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
