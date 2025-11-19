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
    public class PayScheduleController : Controller
    {
        private readonly ILogger<PayScheduleController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public PayScheduleController(ILogger<PayScheduleController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the PaySchedule grid with dynamic columns.
        /// </summary>
        /// <returns>
        /// The view displaying the PaySchedule grid with dynamic columns.
        /// If successful, sets the `ViewBag.CloumnList` with the list of grid columns.
        /// If unsuccessful, sets the `ViewBag.CloumnList` to null.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve the dynamic grid view columns for the PaySchedule grid.
        /// The server endpoint "Common/GetGridViewColumnDynamic" is used to get this data.
        /// If the response is successful and contains data, it deserializes the data into a list of `GridViewColumnDynamicViewModel` objects and assigns this list to `ViewBag.CloumnList`.
        /// If the response is unsuccessful or if no data is returned, `ViewBag.CloumnList` is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=PaySchedule", tokenValue);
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
        /// Saves the dynamic columns configuration for the PaySchedule grid.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// If the column list is empty, sets the `Data` property of the response to 0 and returns it.
        /// If the save operation is successful, returns the response from the API.
        /// If the save operation fails, returns the response from the API.
        /// </returns>
        /// <remarks>
        /// This method processes a list of grid columns, serializes it into a JSON request body, and sends it to the server to save the configuration for the PaySchedule grid.
        /// The server endpoint "Common/SaveGridColumn" is used for this operation.
        /// If the column list is empty, the response's `Data` property is set to 0 to indicate no columns to save.
        /// The method logs any exceptions that occur during the process and returns the response with appropriate status.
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
                agc.GridName = "PaySchedule";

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
                _logger.LogError($"PaySchedule - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic column configuration for the PaySchedule grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the dynamic column configuration for the PaySchedule grid.
        /// If the API response is successful (HTTP status code 200 OK) and contains data, it returns the JSON data.
        /// If the response is unsuccessful or contains no data, it returns the JSON result as is.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server endpoint "Common/GetGridViewColumnDynamic" with the grid name "PaySchedule".
        /// It retrieves the current dynamic column configuration for the specified grid and returns it as a JSON result.
        /// The method logs any exceptions that occur during the process and returns the response with appropriate status.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=PaySchedule", tokenValue);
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
                _logger.LogError($"PaySchedule - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all pay schedules based on the specified search criteria and data source request.
        /// </summary>
        /// <param name="request">The data source request model containing paging, sorting, and filtering information.</param>
        /// <param name="SearchText">The text used for searching pay schedules. If null or whitespace, no search is applied.</param>
        /// <returns>
        /// A JSON result containing the data source result with the list of pay schedules and the total count.
        /// If the API response is successful (HTTP status code 200 OK) and contains data, it returns the data source result as JSON.
        /// If the response is unsuccessful or contains no data, it returns a JSON false.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the server endpoint "PaySchedule/GetAllPaySchedule" with the search request model.
        /// It retrieves all pay schedules based on the specified search text and data source request parameters,
        /// and returns the result as a JSON object containing the data and total count.
        /// The method logs any exceptions that occur during the process and returns the response with appropriate status.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllPaySchedule([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PaySchedule/GetAllPaySchedule", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PayScheduleViewModelData objDataResponse = JsonConvert.DeserializeObject<PayScheduleViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PaySchedule - GetAllHauler  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the view for adding a new pay schedule.
        /// </summary>
        /// <returns>
        /// A view containing a new <see cref="PayScheduleViewModel"/> instance with pre-configured data.
        /// If an exception occurs during the process, it logs the error and returns the view with an empty <see cref="PayScheduleViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method initializes a new instance of <see cref="PayScheduleViewModel"/> and sets up its properties:
        /// - `FrequencyTypes` is populated with a list of pay frequency types using the <see cref="CommonMethods.GetEnumLst{T}"/> method.
        /// - `BeginningNextPayPeriodDate` is set to the current date and time.
        /// The view is then returned with this model.
        /// If an exception occurs, it logs the error and returns the view with an empty model.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public IActionResult Add()
        {
            ViewBag.IsAddUpdateText = "Add";
            try
            {
                PayScheduleViewModel payScheduleViewModel = new PayScheduleViewModel();
                payScheduleViewModel.FrequencyTypes = CommonMethods.GetEnumLst<PayrollEnums.PaySchedulePayFrequency>();
                payScheduleViewModel.BeginningNextPayPeriodDate = DateTime.Now;
                return View(payScheduleViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PaySchedule - Add  {ex.Message}");
                return View(new PayScheduleViewModel());
            }
        }

        /// <summary>
        /// Retrieves a list of selectable items for default status filter.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> representing the default status options.
        /// </returns>
        /// <remarks>
        /// This method generates a list of options for a default status filter using the <see cref="CommonMethods.YesNoDropDownList"/> method.
        /// The generated list is returned as a JSON result.
        /// This filter typically includes options for 'Yes' and 'No', or similar boolean choices.
        /// </remarks>
        [HttpGet]
        public IActionResult DefaultStatusFilter()
        {
            List<SelectListItem> billabeList = CommonMethods.YesNoDropDownList();
            return Json(billabeList);
        }

        /// <summary>
        /// Retrieves a list of selectable items for frequency status filter.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> representing the frequency status options.
        /// </returns>
        /// <remarks>
        /// This method generates a list of options for a frequency status filter using the <see cref="CommonMethods.WeeklyBiWeeklyDropDownList"/> method.
        /// The generated list typically includes options such as 'Weekly' and 'Bi-Weekly', or other frequency-related choices.
        /// </remarks>
        [HttpGet]
        public IActionResult FrequencyStatusFilter()
        {
            List<SelectListItem> billabeList = CommonMethods.WeeklyBiWeeklyDropDownList();
            return Json(billabeList);
        }

        /// <summary>
        /// Saves or updates a pay schedule based on the provided <see cref="PayScheduleViewModel"/> request.
        /// </summary>
        /// <param name="request">The <see cref="PayScheduleViewModel"/> containing the details of the pay schedule to be saved or updated.</param>
        /// <returns>
        /// A JSON result containing the <see cref="ApiResponseModel"/> that indicates the success or failure of the save or update operation.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <see cref="PayScheduleViewModel"/> into a JSON string and sends it to the server using a POST request.
        /// It handles both save and update operations depending on whether the provided data represents a new or existing pay schedule.
        /// In case of an error, it returns an internal server error response with the exception message.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(PayScheduleViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PaySchedule/Save", requestBody, tokenValue);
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

                _logger.LogError($"PaySchedule - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a pay schedule for editing based on the provided <paramref name="Id"/>.
        /// </summary>
        /// <param name="Id">The unique identifier of the pay schedule to be edited.</param>
        /// <returns>
        /// The view to edit the pay schedule, populated with data from the server. If the retrieval fails, it returns an empty view model.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to fetch the details of the specified pay schedule.
        /// It populates the <see cref="PayScheduleViewModel"/> with the retrieved data and sets the `FrequencyTypes` property.
        /// In case of an error or if no data is found, it returns a view with an empty <see cref="PayScheduleViewModel"/>.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            ViewBag.IsAddUpdateText = "Update";
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PaySchedule/Edit?payScheduleId=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PayScheduleViewModel payScheduleViewModel = JsonConvert.DeserializeObject<PayScheduleViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    payScheduleViewModel.FrequencyTypes = CommonMethods.GetEnumLst<PayrollEnums.PaySchedulePayFrequency>();
                    return View("Add", payScheduleViewModel);
                }
                return View("Add", new PayScheduleViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PaySchedule - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the details of a pay schedule based on the provided <paramref name="Id"/>.
        /// </summary>
        /// <param name="Id">The unique identifier of the pay schedule to view details for.</param>
        /// <returns>
        /// The view displaying the details of the pay schedule. If the retrieval fails or no data is found, it returns a view with an empty <see cref="PayScheduleViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to fetch the details of the specified pay schedule.
        /// It populates the <see cref="PayScheduleViewModel"/> with the retrieved data and sets the `FrequencyTypes` property.
        /// In case of an error or if no data is found, it returns a view with an empty <see cref="PayScheduleViewModel"/>.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PaySchedule/Edit?payScheduleId=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PayScheduleViewModel payScheduleViewModel = JsonConvert.DeserializeObject<PayScheduleViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    payScheduleViewModel.FrequencyTypes = CommonMethods.GetEnumLst<PayrollEnums.PaySchedulePayFrequency>();
                    return View(payScheduleViewModel);
                }
                return View(new PayScheduleViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PaySchedule - DetailView  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes a pay schedule identified by the specified <paramref name="Id"/>.
        /// </summary>
        /// <param name="Id">The unique identifier of the pay schedule to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the deletion operation.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the server to remove the specified pay schedule.
        /// It returns a JSON response containing the result of the operation.
        /// In case of an error, it logs the exception and returns a JSON response with an error code and message.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("PaySchedule/Delete?payScheduleId=" + Id, tokenValue);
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

                _logger.LogError($"PaySchedule - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the list of employees assigned to a specific pay schedule identified by the given <paramref name="id"/>.
        /// </summary>
        /// <param name="id">The unique identifier of the pay schedule for which to retrieve the assigned employees.</param>
        /// <returns>
        /// A partial view containing the list of employees assigned to the specified pay schedule.
        /// If the request fails or no data is found, an empty list is returned in the partial view.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to fetch the list of assigned employees for a given pay schedule.
        /// It returns a partial view with the data if the request is successful, otherwise, it returns an empty list.
        /// In case of an exception, it logs the error and returns an empty list in the partial view.
        /// </remarks>
        public async Task<IActionResult> GetEmployeeAssigend(Guid id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PaySchedule/GetEmployeeAssignedList?payScheduleId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<PayScheduleAssignedEmployeeListViewModel> purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<List<PayScheduleAssignedEmployeeListViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return PartialView("_EmployeeAssigend", purchaseOrderItemListViewModels);
                }
                else
                {
                    return PartialView("_EmployeeAssigend", new List<PayScheduleAssignedEmployeeListViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PaySchedule - GetEmployeeAssigend  {ex.Message}");
                return PartialView("_EmployeeAssigend", new List<PayScheduleAssignedEmployeeListViewModel>());
            }

        }
    }
}
