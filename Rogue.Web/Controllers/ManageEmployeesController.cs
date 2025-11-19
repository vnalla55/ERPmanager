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
    public class ManageEmployeesController : Controller
    {
        private readonly ILogger<ManageEmployeesController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ManageEmployeesController(ILogger<ManageEmployeesController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves and prepares the view for displaying a grid with dynamically managed columns.
        /// </summary>
        /// <returns>
        /// A view representing the index page. The view is populated with a list of grid view columns fetched from the API.
        /// If the API request is successful and data is available, the list of columns is stored in the <see cref="ViewBag.CloumnList"/>.
        /// Otherwise, <see cref="ViewBag.CloumnList"/> is set to null.
        /// </returns>
        /// <remarks>
        /// This action method retrieves a dynamic list of grid view columns for the "ManageEmployees" grid by making a GET request to the "Common/GetGridViewColumnDynamic" API endpoint.
        /// The API response is deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> objects. If the request is successful and the data is not null,
        /// it is assigned to the <see cref="ViewBag.CloumnList"/> property to be used in the view. If the request fails or no data is returned, <see cref="ViewBag.CloumnList"/> is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation = "No")
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ManageEmployees", tokenValue);
            TempData["IsListLocation"] = isListlocation;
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
        /// Saves the dynamic grid column configuration for the "ManageEmployees" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the column configuration to be saved.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the operation. If the <paramref name="columnList"/> is empty, the response data will be 0.
        /// If the list contains columns, the method attempts to save the configuration by sending a POST request to the "Common/SaveGridColumn" API endpoint.
        /// The response from the API call is returned as JSON. If the API request is successful, the response will contain the API response data.
        /// If the request fails or an exception is thrown, the response will reflect the error status.
        /// </returns>
        /// <remarks>
        /// This action method constructs an <see cref="AddGirdColumn"/> object with the provided <paramref name="columnList"/> and a fixed grid name "ManageEmployees".
        /// The method serializes this object into JSON and sends it in a POST request to the "Common/SaveGridColumn" API endpoint.
        /// The result of the API call is then returned to the client. In case of an exception, the error is logged, and the method returns the API response as JSON.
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
                agc.GridName = "ManageEmployees";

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
                _logger.LogError($"ManageEmployees - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the "ManageEmployees" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the dynamic grid column configuration. The response includes the configuration data if the API call is successful.
        /// If the API response code is not OK or if an exception occurs, the method returns the response data reflecting the error status.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to the "Common/GetGridViewColumnDynamic" API endpoint with a query parameter specifying the grid name as "ManageEmployees".
        /// It retrieves the column configuration for the specified grid and returns it as a JSON result. If an error occurs during the API call, it logs the error and returns the response.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ManageEmployees", tokenValue);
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
                _logger.LogError($"ManageEmployees - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new employee title.
        /// </summary>
        /// <returns>
        /// The view for adding a new employee title. The view is initialized with a new instance of <see cref="EmployeeTitleViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This action method sets the `ViewBag.IsViewOnly` property to `false` to indicate that the view is not in read-only mode.
        /// It also sets the `ViewBag.IsAddUpdateText` property to "Add" to indicate that the current operation is to add a new employee title.
        /// In case of an exception, it logs the error and still returns the view with an empty <see cref="EmployeeTitleViewModel"/> object.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public IActionResult AddEmployeesTitle(string isListlocation = "No")
        {
            try
            {
                ViewBag.IsViewOnly = false;
                ViewBag.IsAddUpdateText = "Add";
                TempData["IsListLocation"] = isListlocation;
                return View(new EmployeeTitleViewModel());
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageEmployees - AddEmployeesTitle  {ex.Message}");
                return View(new EmployeeTitleViewModel());
            }
        }

        /// <summary>
        /// Retrieves a list of all employee titles based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request model containing paging and sorting information.</param>
        /// <param name="SearchText">The search text used to filter the employee titles.</param>
        /// <returns>
        /// A JSON result containing the data source result with employee titles and total count, or `false` if the operation fails.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the trimmed search text and data source request details.
        /// It sends the request to the API to retrieve employee titles and returns the results in a `DataSourceResult` format.
        /// In case of an exception, it logs the error and returns a JSON response indicating an internal server error.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllEmployeesTitle([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("EmployeeTitle/GetAllEmployeeTitle", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeeTitleViewModelData objDataResponse = JsonConvert.DeserializeObject<EmployeeTitleViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"ManageEmployees - GetAllEmployeesTitle  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates an employee title based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing the employee title details to be saved or updated.</param>
        /// <returns>
        /// A JSON result containing the response from the API, which indicates the success or failure of the operation.
        /// </returns>
        /// <remarks>
        /// This method determines whether to update or create a new employee title based on the presence of an `EmployeeTitleId`.
        /// It sets the appropriate `CreatedBy`, `CreatedDate`, `UpdatedBy`, and `UpdatedDate` fields based on the action being performed.
        /// The request is sent to the API for processing, and the result is returned as a JSON response.
        /// In case of an exception, it logs the error and returns a JSON response indicating an internal server error.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(EmployeeTitleViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var currentId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.EmployeeTitleId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(currentId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(currentId);
                    request.CreatedDate = DateTime.UtcNow;
                }

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("EmployeeTitle/Save", requestBody, tokenValue);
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

                _logger.LogError($"ManageEmployees - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of an employee title for editing based on the provided employee title ID.
        /// </summary>
        /// <param name="eqEmpid">The ID of the employee title to be edited.</param>
        /// <param name="IsViewOnly">A boolean indicating whether the view should be read-only.</param>
        /// <returns>
        /// A view of the employee title details for editing, or `null` if the employee title cannot be retrieved.
        /// If an exception occurs, a JSON response indicating an internal server error is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to retrieve the details of the employee title with the specified ID.
        /// It deserializes the response into an `EmployeeTitleViewModel` and sets the `ViewBag` properties to control
        /// whether the view is read-only and whether the operation is an update. It then returns the view for editing.
        /// If the retrieval fails or an exception occurs, it logs the error and returns a JSON response indicating the failure.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string eqEmpid, bool IsViewOnly = false, string isListlocation= "No")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeTitle/Edit?employeeTitleId=" + eqEmpid, tokenValue);
                TempData["IsListLocation"] = isListlocation;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeeTitleViewModel employeeTitleViewModel = JsonConvert.DeserializeObject<EmployeeTitleViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (IsViewOnly)
                        ViewBag.IsViewOnly = true;
                    else
                        ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddEmployeesTitle", employeeTitleViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageEmployees - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the details of an employee title based on the provided employee title ID.
        /// </summary>
        /// <param name="eqEmpid">The ID of the employee title to be viewed.</param>
        /// <returns>
        /// A view displaying the details of the employee title. If the employee title cannot be retrieved, returns `null`.
        /// In case of an exception, a JSON response indicating an internal server error is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to retrieve the details of the employee title with the specified ID.
        /// It deserializes the response into an `EmployeeTitleViewModel` and returns the view for displaying the details.
        /// If the retrieval fails or an exception occurs, it logs the error and returns a JSON response indicating the failure.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> Views(string eqEmpid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmployeeTitle/Edit?employeeTitleId=" + eqEmpid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeeTitleViewModel employeeTitleViewModel = JsonConvert.DeserializeObject<EmployeeTitleViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return View("Views", employeeTitleViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageEmployees - Views  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes an employee title based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the employee title to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the delete operation.
        /// If the operation fails or an exception occurs, a JSON response with the error details is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to delete the employee title with the specified ID.
        /// It returns the response from the API as a JSON result. If the deletion fails or an exception occurs,
        /// it logs the error and returns a JSON response indicating an internal server error.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("EmployeeTitle/Delete?employeeTitleId=" + Id, tokenValue);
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

                _logger.LogError($"ManageEmployees - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of employee titles for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects for employee titles.
        /// If the retrieval fails or an exception occurs, a JSON response with error details is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to get a list of all employee titles that can be used for filtering.
        /// It deserializes the response into a list of `SelectListItem` and returns this list as a JSON result.
        /// If the retrieval fails or an exception occurs, it logs the error and returns a JSON response indicating an internal server error.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> EmployeeTitleFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllEmployeeTitleFilterList", tokenValue);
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
                _logger.LogError($"ManageEmployees - EmployeeTitleFilter  {ex.Message}");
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
                response = await _apiHelper.GetAsync("EmployeeTitle/GetApproveBy", tokenValue);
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
                _logger.LogError($"ManageEmployees - ApproveByFilter  {ex.Message}");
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
                response = await _apiHelper.PostAsync("EmployeeTitle/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Employees Titles(s): {ApprovedName} status changed to Approved successfully.";
                        }
                        else
                        {
                            response.Message = $"Employees Titles(s): {ApprovedName} status changed to Rejected successfully.";
                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Employees Titles(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Employees Titles(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Employees Titles(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Employees Titles(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Employees Titles(s): {ApprovedName} status changed to Approved successfully.";
                        }
                    }

                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageEmployees - ChangeApprovedStatus  {ex.Message}");
            }
            return Json(response);
        }
    }
}
