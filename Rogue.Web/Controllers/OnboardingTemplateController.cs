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
    public class OnboardingTemplateController : Controller
    {
        private readonly ILogger<OnboardingTemplateController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public OnboardingTemplateController(ILogger<OnboardingTemplateController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves and displays the grid view columns for the "OnboardingTemplate" grid.
        /// </summary>
        /// <returns>
        /// The view displaying the grid with dynamic columns based on the "OnboardingTemplate" configuration.
        /// The columns are fetched from the server and provided via the `ViewBag` for dynamic rendering.
        /// </returns>
        /// <remarks>
        /// This method uses the `_claimsHelper` to get the authentication token and sends a GET request to the server to retrieve the
        /// column configuration for the "OnboardingTemplate" grid. The column configuration is then deserialized and stored in the `ViewBag`
        /// for use in the view. If the response indicates success and contains data, the columns are passed to the view; otherwise, an empty 
        /// set of columns is provided.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=OnboardingTemplate", tokenValue);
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
        /// Saves the dynamic column configuration for the "OnboardingTemplate" grid.
        /// </summary>
        /// <param name="columnList">The list of columns to be saved or updated for the grid.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation.
        /// If successful, the response contains status information regarding the saved columns.
        /// If unsuccessful, the response contains error details.
        /// </returns>
        /// <remarks>
        /// This method checks if the provided `columnList` is empty and returns a response with a data value of 0 if so.
        /// Otherwise, it creates an `AddGirdColumn` object with the grid columns and the grid name "OnboardingTemplate".
        /// The method then serializes the object into a JSON string and sends it to the server via a POST request.
        /// The server processes the request and returns a response indicating whether the save or update operation was successful.
        /// In case of an exception, the method logs the error and returns a JSON response with the error details.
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
                agc.GridName = "OnboardingTemplate";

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
                _logger.LogError($"OnboardingTemplate - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic column configuration for the "OnboardingTemplate" grid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the grid column configuration for the "OnboardingTemplate" grid.
        /// If successful, the response includes the dynamic columns data.
        /// If unsuccessful, the response contains error details.
        /// </returns>
        /// <remarks>
        /// This method uses the `_claimsHelper` to get the authentication token and sends a GET request to the server to retrieve the
        /// column configuration for the "OnboardingTemplate" grid. The server's response is returned as a JSON object containing the column data.
        /// In case of any errors during the process, the method logs the exception and returns a JSON response containing the error details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=OnboardingTemplate", tokenValue);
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
                _logger.LogError($"OnboardingTemplate - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all onboarding templates based on the search criteria and data request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters, such as pagination and sorting information.</param>
        /// <param name="SearchText">The text used for filtering the onboarding templates.</param>
        /// <returns>
        /// A JSON response containing the list of onboarding templates and the total count.
        /// If successful, the response includes the data and total count wrapped in a `DataSourceResult`.
        /// If unsuccessful, the response contains a boolean indicating failure or error details.
        /// </returns>
        /// <remarks>
        /// This method creates a `SearchRequestModel` with the provided search text and data source request parameters.
        /// It serializes the model into a JSON string and sends it to the server via a POST request.
        /// The server's response is then deserialized into an `OnboardingTemplateViewModelData` object.
        /// The result is wrapped in a `DataSourceResult` object, which is returned as a JSON response.
        /// In case of any errors during the process, the method logs the exception and returns a JSON response containing the error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllOnboardingTemplate([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("OnboardingTemplate/GetAllOnboardingTemplate", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    OnboardingTemplateViewModelData objDataResponse = JsonConvert.DeserializeObject<OnboardingTemplateViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"OnboardingTemplateController - GetAllOnboardingTemplate  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the onboarding template view for adding a new onboarding template.
        /// </summary>
        /// <returns>
        /// The view for adding a new onboarding template.
        /// If successful, the view is populated with the onboarding template data and employee list.
        /// If unsuccessful, the view is populated with an empty onboarding template and an empty employee list.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve data needed for adding a new onboarding template.
        /// The data includes information for the onboarding template and a list of employees.
        /// The response is deserialized into an `OnboardingTemplateViewModel`, which is then used to populate the view.
        /// The `ViewBag` is used to pass additional data to the view, such as the action text ("Add") and the employee list.
        /// In case of any errors, the method logs the exception and returns an empty `OnboardingTemplateViewModel` to the view.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddOnboardingTemplate()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("OnboardingTemplate/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    OnboardingTemplateViewModel onboardingTemplateViewModel = JsonConvert.DeserializeObject<OnboardingTemplateViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Add";
                    ViewBag.EmployeeList = JsonConvert.SerializeObject(onboardingTemplateViewModel.ListOfEmployee);
                    return View(onboardingTemplateViewModel);
                }
                else
                {
                    OnboardingTemplateViewModel onboardingTemplateViewModel = new OnboardingTemplateViewModel();
                    ViewBag.IsAddUpdateText = "Add";
                    ViewBag.EmployeeList = JsonConvert.SerializeObject(new List<SelectListItem>());
                    return View(onboardingTemplateViewModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplateController - AddOnboardingTemplate  {ex}");
                return View(new OnboardingTemplateViewModel());
            }
        }

        /// <summary>
        /// Saves or updates an onboarding template based on the provided view model.
        /// </summary>
        /// <param name="request">The onboarding template view model containing the data to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the save or update operation.
        /// If successful, returns a response with status code 200 (OK).
        /// If unsuccessful, returns a response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided `OnboardingTemplateViewModel` into a JSON string and sends it to the server via a POST request.
        /// The server endpoint "OnboardingTemplate/Save" handles the save or update operation based on the provided data.
        /// The response from the server is returned as JSON.
        /// In case of an exception, the method logs the error and returns a response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SaveOrUpdate(OnboardingTemplateViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("OnboardingTemplate/Save", requestBody, tokenValue);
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

                _logger.LogError($"OnboardingTemplateController - SaveOrUpdate  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of an onboarding template for editing.
        /// </summary>
        /// <param name="id">The unique identifier of the onboarding template to be edited.</param>
        /// <returns>
        /// A view displaying the onboarding template details for editing, or a JSON response indicating an error.
        /// If successful, returns the view "AddOnboardingTemplate" populated with the template details.
        /// If unsuccessful, returns a JSON response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server with the provided template ID to retrieve the details for editing.
        /// The server endpoint "OnboardingTemplate/Edit" handles the retrieval of the onboarding template data.
        /// The response data is deserialized into an `OnboardingTemplateViewModel` and used to populate the view for editing.
        /// The view is configured with `ViewBag` properties to provide additional data, such as the employee list.
        /// In case of an exception, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("OnboardingTemplate/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    OnboardingTemplateViewModel onboardingTemplateViewModel = JsonConvert.DeserializeObject<OnboardingTemplateViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    ViewBag.EmployeeList = JsonConvert.SerializeObject(onboardingTemplateViewModel.ListOfEmployee);
                    return View("AddOnboardingTemplate", onboardingTemplateViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"OnboardingTemplateController - Edit  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the details of an onboarding template.
        /// </summary>
        /// <param name="id">The unique identifier of the onboarding template to be viewed.</param>
        /// <returns>
        /// A view displaying the details of the onboarding template.
        /// If successful, returns the view populated with the template details.
        /// If unsuccessful, returns a JSON response indicating an error or null if no data is found.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server with the provided template ID to retrieve the details.
        /// The server endpoint "OnboardingTemplate/Edit" handles the retrieval of the onboarding template data.
        /// The response data is deserialized into an `OnboardingTemplateViewModel` and used to populate the view for detailed viewing.
        /// In case of an exception, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("OnboardingTemplate/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    OnboardingTemplateViewModel onboardingTemplateViewModel = JsonConvert.DeserializeObject<OnboardingTemplateViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(onboardingTemplateViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"OnboardingTemplateController - DetailView  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an onboarding template based on the provided ID.
        /// </summary>
        /// <param name="id">The unique identifier of the onboarding template to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation.
        /// If successful, returns a response with status code 200 (OK).
        /// If unsuccessful, returns a response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the server with the provided template ID to perform the delete operation.
        /// The server endpoint "OnboardingTemplate/Delete" handles the deletion of the onboarding template data.
        /// The response from the server is returned as JSON.
        /// In case of an exception, the method logs the error and returns a response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("OnboardingTemplate/Delete?id=" + id, tokenValue);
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

                _logger.LogError($"OnboardingTemplateController - Delete  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of onboarding template names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of `SelectListItem` objects for filtering onboarding templates.
        /// If successful, returns the list of items.
        /// If unsuccessful, returns a JSON response with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve a list of onboarding template names.
        /// The server endpoint "OnboardingTemplate/OnboardingTemplateNameFilter" handles the retrieval of this data.
        /// The response data is deserialized into a list of `SelectListItem` objects, which are used for populating filter options in the UI.
        /// In case of an exception, the method logs the error and returns a JSON response with a status code of 500 (Internal Server Error) and the exception message.
        /// </remarks>
        public async Task<IActionResult> OnboardingTemplateNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("OnboardingTemplate/OnboardingTemplateNameFilter", tokenValue);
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
                _logger.LogError($"OnboardingTemplate - OnboardingTemplateNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approval filters.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "OnboardingTemplate/GetApproveBy" endpoint to fetch all available approval filters.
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
                response = await _apiHelper.GetAsync("OnboardingTemplate/GetApproveBy", tokenValue);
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
                _logger.LogError($"OnboardingTemplateController - ApproveByFilter  {ex.Message}");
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
                response = await _apiHelper.PostAsync("OnboardingTemplate/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Onboarding Template(s): {ApprovedName} status changed to Approved successfully.";
                        }
                        else
                        {
                            response.Message = $"Onboarding Template(s): {ApprovedName} status changed to Rejected successfully.";
                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Onboarding Template(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Onboarding Template(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Onboarding Template(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Onboarding Template(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Onboarding Template(s): {ApprovedName} status changed to Approved successfully.";
                        }
                    }

                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"OnboardingTemplateController - ChangeApprovedStatus  {ex.Message}");
            }
            return Json(response);
        }
    }
}
