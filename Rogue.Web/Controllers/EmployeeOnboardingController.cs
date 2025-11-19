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
    public class EmployeeOnboarding : Controller
    {
        private readonly ILogger<EmployeeOnboarding> _logger;
        private readonly IApiHelper _apiHelper;
        private readonly IClaimsHelper _claimsHelper;

        public EmployeeOnboarding(ILogger<EmployeeOnboarding> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _apiHelper = apiHelper;
            _claimsHelper = claimsHelper;

        }

        /// <summary>
        /// Retrieves and displays the dynamic grid view columns for the Employee Onboarding page.
        /// </summary>
        /// <returns>
        /// A view displaying the grid with dynamic columns for employee onboarding. The grid columns are determined based on the configuration retrieved
        /// from the "Common/GetGridViewColumnDynamic" endpoint using the grid name "EmployeeOnboarding".
        /// </returns>
        /// <remarks>
        /// This action method retrieves the configuration for dynamic grid view columns by making an asynchronous GET request to the specified endpoint.
        /// The grid columns are then deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> objects and stored in the <see cref="ViewBag"/> 
        /// for use in the view. If the response does not contain data or an error occurs, the <see cref="ViewBag"/> is set to null, and the view is displayed accordingly.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=EmployeeOnboarding", tokenValue);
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
        /// Saves the dynamic grid view column configuration for the Employee Onboarding page.
        /// </summary>
        /// <param name="columnList">The list of <see cref="GridColumn"/> objects representing the dynamic grid view columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save operation. If the column list is empty, the response data is set to 0. If the save operation
        /// succeeds, the response is returned with the appropriate status code. If an error occurs, the response is also returned with the error details.
        /// </returns>
        /// <remarks>
        /// This action method processes the list of <see cref="GridColumn"/> objects provided as input, serializes it into a request body, and sends it to
        /// the "Common/SaveGridColumn" endpoint for saving. The grid name "EmployeeOnboarding" is used to identify the specific grid configuration being updated.
        /// In case of any exceptions during the process, an error message is logged and returned in the response.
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
                agc.GridName = "EmployeeOnboarding";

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
                _logger.LogError($"EmployeeOnboarding - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid view column configuration for the Employee Onboarding page.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column configuration. If the request is successful and data is returned, it will be included in the response. 
        /// If the request fails or no data is found, the response will still be returned but with an appropriate status code. 
        /// In case of an error during the process, the error details will be logged, and the response will reflect the failure.
        /// </returns>
        /// <remarks>
        /// This action method fetches the grid column configuration from the "Common/GetGridViewColumnDynamic" endpoint using the grid name 
        /// "EmployeeOnboarding". The method handles any exceptions that occur during the process, logs the error, and returns the response.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=EmployeeOnboarding", tokenValue);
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
                _logger.LogError($"EmployeeOnboarding - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of employee onboarding records based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters for pagination, sorting, and filtering.</param>
        /// <param name="SearchText">The search text to filter the employee onboarding records.</param>
        /// <returns>
        /// A JSON result containing the list of employee onboarding records and the total count. The result is formatted as a DataSourceResult
        /// object which includes the filtered data and total record count. If the request fails or there is an issue with retrieving the data,
        /// the method returns false or an error response. 
        /// </returns>
        /// <remarks>
        /// This action method sends a POST request to the "EmployeeOnboarding/GetAllEmployeeOnboarding" endpoint with the search text and 
        /// data source request parameters. It handles any exceptions, logs errors, and returns the appropriate JSON response based on the 
        /// success or failure of the request.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllEmployeeOnboarding([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("EmployeeOnboarding/GetAllEmployeeOnboarding", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeeOnboardingListViewModelData objDataResponse = JsonConvert.DeserializeObject<EmployeeOnboardingListViewModelData>(response.Data.ToString());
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

                _logger.LogError($"EmployeeOnboarding - GetAllEmployeeOnboarding  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the view for adding or assigning an employee onboarding task. 
        /// This action retrieves the necessary data for the view and prepares a new or existing employee onboarding task model for display.
        /// </summary>
        /// <returns>
        /// A ViewResult containing the employee onboarding task view model. If data retrieval is successful, it returns the view with
        /// the model populated with the data. If data retrieval fails or an exception occurs, it returns an empty model to the view.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to the "EmployeeOnboarding/Add" endpoint to retrieve the necessary data for creating or
        /// assigning an employee onboarding task. It handles exceptions, logs errors, and ensures the view is rendered with the appropriate
        /// model, whether it’s a new instance or an existing one.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddAssignEmployeeOnboarding()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeOnboarding/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeeAssignOnboardingTaskViewModel itemClassViewModel = JsonConvert.DeserializeObject<EmployeeAssignOnboardingTaskViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Save";
                    return View(itemClassViewModel);
                }
                else
                {
                    ViewBag.IsAddUpdateText = "Save";
                    return View(new EmployeeAssignOnboardingTaskViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboarding - AddAssignEmployeeOnboarding  {ex.Message}");
                return View(new EmployeeAssignOnboardingTaskViewModel());
            }
        }

        /// <summary>
        /// Retrieves the supervisor information for a specified employee.
        /// </summary>
        /// <param name="empId">The unique identifier of the employee for whom the supervisor information is to be retrieved.</param>
        /// <returns>
        /// A JSON result containing the supervisor information if the request is successful. If the request fails or if an exception
        /// occurs, it returns an empty JSON result or null.
        /// </returns>
        /// <remarks>
        /// This POST action method sends a GET request to the "EmployeeOnboarding/GetSupervisor" endpoint with the specified employee ID
        /// to fetch the supervisor details. It handles exceptions, logs errors, and returns the appropriate JSON response based on the
        /// success or failure of the API call.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetSupervisor(Guid empId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeOnboarding/GetSupervisor?empId=" + empId, tokenValue);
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
                _logger.LogError($"EmployeeOnboarding - GetSupervisor  {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Retrieves and returns a partial view containing the onboarding task details for a specified template ID.
        /// </summary>
        /// <param name="templateId">The unique identifier of the onboarding template for which the task details are to be retrieved.</param>
        /// <returns>
        /// A partial view containing the onboarding task details if the request is successful. If the request fails or if an exception
        /// occurs, it returns the partial view with an empty or default model.
        /// </returns>
        /// <remarks>
        /// This GET action method sends a request to the "EmployeeOnboarding/GetTemplateOnboardTask" endpoint with the specified template ID
        /// to fetch the onboarding task details. The response is deserialized into an `EmployeeAssignOnboardingTaskViewModel` object and
        /// passed to the partial view. In case of an error, the method logs the exception and returns the partial view with an empty model.
        /// </remarks>
        [HttpGet]
        public async Task<PartialViewResult> AddOnboardingTaskPartial(Guid templateId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                EmployeeAssignOnboardingTaskViewModel templateViewModel = new EmployeeAssignOnboardingTaskViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeOnboarding/GetTemplateOnboardTask?templateId=" + templateId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    templateViewModel = JsonConvert.DeserializeObject<EmployeeAssignOnboardingTaskViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("AddOnboardingTaskPartial", templateViewModel);
                }
                else
                {
                    return PartialView("AddOnboardingTaskPartial", templateViewModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboarding - GetTemplateOnboardTask  {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Saves or updates the employee onboarding task details.
        /// </summary>
        /// <param name="request">An instance of <see cref="EmployeeAssignOnboardingTaskViewModel"/> containing the details to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. Returns a response with status code 200 if successful, 
        /// or an error message and status code 500 in case of an exception.
        /// </returns>
        /// <remarks>
        /// This POST action method serializes the provided <paramref name="request"/> object into a JSON string and sends it to the
        /// "EmployeeOnboarding/Save" endpoint. It includes authentication via a token obtained from the user's claims. The method
        /// returns a JSON response indicating success or failure based on the API response. In case of an exception, the method logs the
        /// error and returns a JSON response with an internal server error status code.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(EmployeeAssignOnboardingTaskViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("EmployeeOnboarding/Save", requestBody, tokenValue);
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

                _logger.LogError($"EmployeeOnboarding - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of an employee onboarding task for editing.
        /// </summary>
        /// <param name="Id">The unique identifier of the employee onboarding task to be edited.</param>
        /// <returns>
        /// A view with the employee onboarding task details populated for editing if successful.
        /// Returns <c>null</c> if the task cannot be found or if there is an error in processing.
        /// </returns>
        /// <remarks>
        /// This action method retrieves the details of an employee onboarding task using the provided <paramref name="Id"/>. 
        /// It sends a request to the "EmployeeOnboarding/Edit" endpoint with the authentication token. If the task is found,
        /// the method populates the <see cref="EmployeeAssignOnboardingTaskViewModel"/> and returns the "UpdateAssignTask" view.
        /// If the task is not found or if an error occurs, it logs the error and returns a JSON response with an internal server error status code.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeOnboarding/Edit?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeeAssignOnboardingTaskViewModel empobViewModel = JsonConvert.DeserializeObject<EmployeeAssignOnboardingTaskViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    ViewBag.IsAddUpdateText = "Update";

                    return View("UpdateAssignTask", empobViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"EmployeeOnboarding - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of an employee onboarding task in a view-only format.
        /// </summary>
        /// <param name="Id">The unique identifier of the employee onboarding task to be viewed.</param>
        /// <returns>
        /// A view populated with the details of the employee onboarding task if found.
        /// Returns the same view with an empty model if the task is not found or if there is an error in processing.
        /// </returns>
        /// <remarks>
        /// This action method retrieves the details of an employee onboarding task using the provided <paramref name="Id"/>. 
        /// It sends a request to the "EmployeeOnboarding/Edit" endpoint with the authentication token. If the task is found,
        /// the method populates the <see cref="EmployeeAssignOnboardingTaskViewModel"/> and returns the "Views" view.
        /// If the task is not found or if an error occurs, it logs the error and returns the same view with an empty model.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> Views(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EmployeeAssignOnboardingTaskViewModel empobViewModel = new EmployeeAssignOnboardingTaskViewModel();

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeOnboarding/Edit?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    empobViewModel = JsonConvert.DeserializeObject<EmployeeAssignOnboardingTaskViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return View("Views", empobViewModel);
                }
                return View("Views", empobViewModel);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"EmployeeOnboarding - Views  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an employee onboarding task based on the provided identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the employee onboarding task to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the deletion operation. If the deletion is successful,
        /// the response will contain the success status. If the deletion fails or an error occurs, the response
        /// will contain error information.
        /// </returns>
        /// <remarks>
        /// This action method sends a DELETE request to the "EmployeeOnboarding/Delete" endpoint with the provided
        /// <paramref name="Id"/> and an authentication token. If the deletion is successful, it returns a JSON response
        /// with the success status. If the deletion fails or an exception is caught, it logs the error and returns a JSON
        /// response with error information.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("EmployeeOnboarding/Delete?Id=" + Id, tokenValue);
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



                _logger.LogError($"EmployeeOnboarding - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of employee names for use in a filter.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of employee names formatted as <see cref="SelectListItem"/> objects.
        /// If the request is successful, the response will contain the list of employee names. If there is an issue
        /// with the request or an exception occurs, the response will contain error information.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to the "EmployeeOnboarding/EmployeeOnboardingEmployeeNameFilter" endpoint
        /// with an authentication token. It expects a list of employee names in the response, which is deserialized into
        /// a list of <see cref="SelectListItem"/> objects. If the request fails or an exception is caught, the error
        /// information is logged, and a JSON response with the error details is returned.
        /// </remarks>
        public async Task<IActionResult> EmployeeOnboardingEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeOnboarding/EmployeeOnboardingEmployeeNameFilter", tokenValue);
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
                _logger.LogError($"EmployeeOnboarding - EmployeeOnboardingEmployeeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of supervisors for use in a filter.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of supervisors formatted as <see cref="SelectListItem"/> objects.
        /// If the request is successful, the response will contain the list of supervisors. If there is an issue
        /// with the request or an exception occurs, the response will contain error information.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to the "EmployeeOnboarding/EmployeeOnboardingSupervisorFilter" endpoint
        /// with an authentication token. It expects a list of supervisors in the response, which is deserialized into
        /// a list of <see cref="SelectListItem"/> objects. If the request fails or an exception is caught, the error
        /// information is logged, and a JSON response with the error details is returned.
        /// </remarks>
        public async Task<IActionResult> EmployeeOnboardingSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeOnboarding/EmployeeOnboardingSupervisorFilter", tokenValue);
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
                _logger.LogError($"EmployeeOnboarding - EmployeeOnboardingSupervisorFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of employee onboarding statuses for use in a filter.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of onboarding statuses formatted as <see cref="SelectListItem"/> objects.
        /// If the request is successful, the response will contain the list of statuses. If there is an issue
        /// with the request or an exception occurs, the response will contain error information.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to the "EmployeeOnboarding/EmployeeOnboardingStatusFilter" endpoint
        /// with an authentication token. It expects a list of onboarding statuses in the response, which is deserialized into
        /// a list of <see cref="SelectListItem"/> objects. If the request fails or an exception is caught, the error
        /// information is logged, and a JSON response with the error details is returned.
        /// </remarks>
        public async Task<IActionResult> EmployeeOnboardingStatusFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeOnboarding/EmployeeOnboardingStatusFilter", tokenValue);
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
                _logger.LogError($"EmployeeOnboarding - EmployeeOnboardingStatusFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of employee onboarding templates for use in a filter.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of onboarding templates formatted as <see cref="SelectListItem"/> objects.
        /// If the request is successful, the response will contain the list of templates. If there is an issue
        /// with the request or an exception occurs, the response will contain error information.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to the "EmployeeOnboarding/EmployeeOnboardingTemplateNameFilter" endpoint
        /// with an authentication token. It expects a list of onboarding templates in the response, which is deserialized into
        /// a list of <see cref="SelectListItem"/> objects. If the request fails or an exception is caught, the error
        /// information is logged, and a JSON response with the error details is returned.
        /// </remarks>
        public async Task<IActionResult> EmployeeOnboardingTemplateNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeOnboarding/EmployeeOnboardingTemplateNameFilter", tokenValue);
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
                _logger.LogError($"EmployeeOnboarding - EmployeeOnboardingTemplateNameFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
