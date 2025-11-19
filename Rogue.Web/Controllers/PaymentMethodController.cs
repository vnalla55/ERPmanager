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
    public class PaymentMethodController : Controller
    {
        private readonly ILogger<ManageEmployeesController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public PaymentMethodController(ILogger<ManageEmployeesController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the payment method grid, including configuration for dynamic columns.
        /// </summary>
        /// <param name="isListlocation">A flag indicating whether to display the list location.</param>
        /// <returns>
        /// The view displaying the payment method grid, configured with dynamic column settings.
        /// </returns>
        /// <remarks>
        /// This method retrieves configuration settings for the grid view columns related to payment methods.
        /// It sends a GET request to the server to obtain the dynamic column settings for the "PaymentMethod" grid.
        /// The server endpoint "Common/GetGridViewColumnDynamic" handles the retrieval of this data.
        /// The response data is deserialized into a list of `GridViewColumnDynamicViewModel` objects and used to populate `ViewBag.CloumnList` for dynamic column configuration.
        /// The `isListlocation` parameter is stored in `TempData` to be used in the view.
        /// If the response is successful, the view is rendered with the retrieved column configuration.
        /// If the response is unsuccessful, `ViewBag.CloumnList` is set to null, and the view is rendered accordingly.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation)
        {
            TempData["IsListLocation"] = isListlocation;
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=PaymentMethod", tokenValue);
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
        /// Saves the dynamic grid column configuration for the payment method grid.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the save operation.
        /// If successful, returns a response with status code 200 (OK).
        /// If unsuccessful, returns a response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method checks if the provided `columnList` is empty. If it is, it returns a response with data set to 0.
        /// If the list contains columns, it creates an `AddGirdColumn` object, sets the `GridColumn` and `GridName` properties, and serializes it to a JSON string.
        /// It then sends a POST request to the server with the serialized data to save the grid column configuration for the "PaymentMethod" grid.
        /// The server endpoint "Common/SaveGridColumn" handles the save operation.
        /// The response from the server is returned as JSON.
        /// In case of an exception, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and the exception message.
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
                agc.GridName = "PaymentMethod";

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
                _logger.LogError($"PaymentMethod - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the payment method grid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the grid column configuration for the payment method grid.
        /// If successful, returns the configuration data.
        /// If unsuccessful, returns a JSON response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve the dynamic grid column configuration for the "PaymentMethod" grid.
        /// The server endpoint "Common/GetGridViewColumnDynamic" handles the retrieval of this configuration data.
        /// The response data is returned as JSON.
        /// In case of an exception, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=PaymentMethod", tokenValue);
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
                _logger.LogError($"PaymentMethod - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the form for adding a new payment method.
        /// </summary>
        /// <param name="isListlocation">A flag indicating whether to display the list location.</param>
        /// <returns>
        /// A partial view for adding a new payment method, populated with data if available.
        /// If successful, returns the partial view with the payment method details.
        /// If unsuccessful, returns a partial view with an empty `EquipmentPaymentMethodViewModel` instance.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve data needed for adding a new payment method.
        /// The server endpoint "EquipmentPaymentMethod/Add" handles the retrieval of this data.
        /// If the response is successful and contains data, it deserializes the data into an `EquipmentPaymentMethodViewModel` object and renders the "AddPaymentMethod" partial view.
        /// The `isListlocation` parameter is stored in `TempData` to be used in the view.
        /// If the response is unsuccessful, it returns a partial view with a new, empty `EquipmentPaymentMethodViewModel` instance.
        /// In case of an exception, the method logs the error, sets `TempData` and `ViewBag` for consistency, and returns the view with an empty `EquipmentPaymentMethodViewModel` instance.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddPaymentMethod(string isListlocation)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentPaymentMethod/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EquipmentPaymentMethodViewModel equipmentPayment = JsonConvert.DeserializeObject<EquipmentPaymentMethodViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    TempData["IsListLocation"] = isListlocation;
                    ViewBag.IsAddUpdateText = "Add";
                    return PartialView("AddPaymentMethod", equipmentPayment);
                }
                else
                {
                    return PartialView("AddPaymentMethod", new EquipmentPaymentMethodViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PaymentMethod - AddPaymentMethod  {ex}");
                TempData["IsListLocation"] = isListlocation;
                ViewBag.IsAddUpdateText = "Add";
                return View(new EquipmentPaymentMethodViewModel());
            }
        }

        /// <summary>
        /// Retrieves and returns all payment methods based on the provided search text and request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters for querying the payment methods.</param>
        /// <param name="SearchText">The search text to filter the payment methods.</param>
        /// <returns>
        /// A JSON response containing the list of payment methods and the total count.
        /// If successful, returns a `DataSourceResult` with the payment method data and total count.
        /// If unsuccessful, returns a JSON response indicating the failure.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model using the provided search text and request parameters.
        /// It serializes this model into a JSON string and sends a POST request to the server to retrieve the payment methods.
        /// The server endpoint "EquipmentPaymentMethod/GetAllEquipmentPaymentMethod" handles the retrieval of the data.
        /// If the response is successful and contains data, it deserializes the data into an `EquipmentPaymentMethodViewModelData` object.
        /// The deserialized data is then used to create a `DataSourceResult` which is returned as JSON.
        /// If an exception occurs, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllPaymentMethod([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("EquipmentPaymentMethod/GetAllEquipmentPaymentMethod", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EquipmentPaymentMethodViewModelData objDataResponse = JsonConvert.DeserializeObject<EquipmentPaymentMethodViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PaymentMethod - GetAllPaymentMethod  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Saves or updates an equipment payment method based on the provided view model.
        /// </summary>
        /// <param name="request">The `EquipmentPaymentMethodViewModel` containing the data to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the save or update operation.
        /// If successful, returns a response with status code 200 (OK).
        /// If unsuccessful, returns a response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided `EquipmentPaymentMethodViewModel` into a JSON string and sends it to the server via a POST request.
        /// The server endpoint "EquipmentPaymentMethod/Save" handles the save or update operation based on the provided data.
        /// The response from the server is returned as JSON.
        /// In case of an exception, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(EquipmentPaymentMethodViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("EquipmentPaymentMethod/Save", requestBody, tokenValue);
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

                _logger.LogError($"PaymentMethod - SaveOrUpdate  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the form for editing an existing equipment payment method.
        /// </summary>
        /// <param name="eqPaymentid">The unique identifier of the equipment payment method to be edited.</param>
        /// <param name="isListlocation">A flag indicating whether to display the list location.</param>
        /// <returns>
        /// The view for editing an equipment payment method, populated with the current data if available.
        /// If successful, returns the view with the equipment payment method details.
        /// If unsuccessful, returns null or a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve the data for the specified equipment payment method.
        /// The server endpoint "EquipmentPaymentMethod/Edit" handles the retrieval of this data.
        /// If the response is successful and contains data, it deserializes the data into an `EquipmentPaymentMethodViewModel` object and renders the "AddPaymentMethod" view with this data.
        /// The `isListlocation` parameter is stored in `TempData` to be used in the view.
        /// If the response is unsuccessful or if an exception occurs, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string eqPaymentid, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentPaymentMethod/Edit?equipmentPaymentId=" + eqPaymentid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EquipmentPaymentMethodViewModel equipmentGLCodeViewModel = JsonConvert.DeserializeObject<EquipmentPaymentMethodViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddPaymentMethod", equipmentGLCodeViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PaymentMethod - Edit  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a specified equipment payment method.
        /// </summary>
        /// <param name="Id">The unique identifier of the equipment payment method to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation.
        /// If successful, returns a response with status code 200 (OK).
        /// If unsuccessful, returns a response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the server to remove the equipment payment method identified by the specified ID.
        /// The server endpoint "EquipmentPaymentMethod/Delete" handles the delete operation.
        /// The response from the server is returned as JSON.
        /// In case of an exception, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("EquipmentPaymentMethod/Delete?equipmentPaymentId=" + Id, tokenValue);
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

                _logger.LogError($"PaymentMethod - Delete  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specified equipment payment method.
        /// </summary>
        /// <param name="eqPaymentid">The unique identifier of the equipment payment method whose details are to be retrieved.</param>
        /// <returns>
        /// The view displaying the details of the equipment payment method, populated with the current data if available.
        /// If successful, returns the view with the equipment payment method details.
        /// If unsuccessful, returns null or a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve the details of the equipment payment method identified by the specified ID.
        /// The server endpoint "EquipmentPaymentMethod/Edit" is used to retrieve the data, even though it is also used for editing.
        /// If the response is successful and contains data, it deserializes the data into an `EquipmentPaymentMethodViewModel` object and renders the "DetailView" view with this data.
        /// If the response is unsuccessful or if an exception occurs, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(Guid eqPaymentid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentPaymentMethod/Edit?equipmentPaymentId=" + eqPaymentid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EquipmentPaymentMethodViewModel equipmentPaymentMethodViewModel = JsonConvert.DeserializeObject<EquipmentPaymentMethodViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("DetailView", equipmentPaymentMethodViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PaymentMethod - DetailView  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of payment method names for use in a filter.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of payment method names as `SelectListItem` objects.
        /// If successful, returns the list of payment method names.
        /// If unsuccessful, returns a JSON response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve a list of payment method names for use in a filter.
        /// The server endpoint "EquipmentPaymentMethod/PaymentMethodNameFilter" handles the retrieval of this data.
        /// If the response is successful and contains data, it deserializes the data into a list of `SelectListItem` objects and returns this list as JSON.
        /// If the response is unsuccessful or if an exception occurs, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and a generic error message.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> PaymentMethodNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentPaymentMethod/PaymentMethodNameFilter", tokenValue);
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
                _logger.LogError($"PaymentMethod - PaymentMethodNameFilter {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of payment location names for use in a filter.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of payment location names as `SelectListItem` objects.
        /// If successful, returns the list of payment location names.
        /// If unsuccessful, returns a JSON response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve a list of payment location names for use in a filter.
        /// The server endpoint "EquipmentPaymentMethod/PaymentLocationNameFilter" handles the retrieval of this data.
        /// If the response is successful and contains data, it deserializes the data into a list of `SelectListItem` objects and returns this list as JSON.
        /// If the response is unsuccessful or if an exception occurs, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and a generic error message.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> PaymentLocationNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentPaymentMethod/PaymentLocationNameFilter", tokenValue);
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
                _logger.LogError($"PaymentMethod - StateAgencyNameFilter {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approval filters.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "EmployeeTitle/GetApproveBy" endpoint to fetch all available approval filters.
        /// It deserializes the response data into a list of `SelectListItem` objects and returns it as a JSON response.
        /// </remarks>
        /// <returns>
        /// A JSON response containing a list of approval filters as `SelectListItem` objects.
        /// If an error occurs, it returns a JSON response with an error code and message.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> ApproveByFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentPaymentMethod/GetApproveBy", tokenValue);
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
                _logger.LogError($"PaymentMethod - ApproveByFilter  {ex.Message}");
                return Json(response);
            }
        }
        public async Task<IActionResult> ChangeApprovedStatus(List<Guid> ids, int approvedStatus, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = ids,
                    ApprovedStatus = approvedStatus,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("EquipmentPaymentMethod/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Payment Methods(s): {ApprovedName} status changed to Approved successfully.";
                        }
                        else
                        {
                            response.Message = $"Payment Methods(s): {ApprovedName} status changed to Rejected successfully.";
                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Payment Methods(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Payment Methods(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Payment Methods(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Payment Methods(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Payment Methods(s): {ApprovedName} status changed to Approved successfully.";
                        }
                    }

                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PaymentMethod - ChangeApprovedStatus  {ex.Message}");
            }
            return Json(response);
        }
    }
}
