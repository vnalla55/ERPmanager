using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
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
    public class DepartmentController : Controller
    {

        private readonly ILogger<DepartmentController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public DepartmentController(ILogger<DepartmentController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the Department grid, including dynamic column data.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="ViewResult"/> representing the index view for the Department grid.
        /// The view will be populated with dynamic column data retrieved from the API. If the API request is successful, 
        /// the data will be passed to the view via the <see cref="ViewBag.CloumnList"/> property. If the request fails 
        /// or no data is returned, the <see cref="ViewBag.CloumnList"/> will be set to null.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to fetch dynamic column configurations for the Department grid.
        /// The API response is deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> and assigned 
        /// to the <see cref="ViewBag.CloumnList"/> property. This allows the view to render the grid with the appropriate columns.
        /// In case of an error or if no data is returned, the <see cref="ViewBag.CloumnList"/> property will be set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Department", tokenValue);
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
        /// Saves the dynamic grid column configurations for the Department grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing the result of the save operation.
        /// If the <paramref name="columnList"/> is empty, the response will have a data value of 0.
        /// If the save operation is successful, the response will be returned as-is.
        /// If the save operation fails, the response will also be returned as-is with the failure details.
        /// </returns>
        /// <remarks>
        /// This method serializes the list of <see cref="GridColumn"/> objects into a JSON request body and sends it to the API 
        /// endpoint to save the dynamic grid column configuration for the Department grid. The API response is returned directly 
        /// to the client. In case of an exception, an error message is logged, and the response is returned with error details.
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
                agc.GridName = "Department";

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
                _logger.LogError($"Department - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configurations for the Department grid.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing the dynamic grid column configurations.
        /// If the API response is successful and data is available, the response will include the grid column configurations.
        /// If the API response is unsuccessful or no data is available, the response will still be returned with the same details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch the dynamic grid column configurations for the Department grid.
        /// The API response is returned directly to the client. In case of an exception, an error message is logged, and the response
        /// is returned with error details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Department", tokenValue);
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
                _logger.LogError($"Department - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all department data based on the specified search criteria and pagination request.
        /// </summary>
        /// <param name="request">The data source request model containing pagination and sorting information.</param>
        /// <param name="SearchText">The search text used to filter the department data. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing the department data along with pagination information.
        /// If the API request is successful and data is available, the response will include the department data and total count.
        /// If the API request is unsuccessful or no data is available, the response will be returned with a false value.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint to fetch department data based on the provided search criteria and
        /// pagination information. The response is serialized into a <see cref="DataSourceResult"/> that includes the data and total count.
        /// In case of an exception, an error message is logged, and the response is returned with an internal server error status and error message.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllDepartment([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Department/GetAllDepartment", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    DepartmentViewModelData objDataResponse = JsonConvert.DeserializeObject<DepartmentViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Department - GetAllDepartment  {ex.Message}");
                return Json(response);
            }
        }
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddDepartment()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Department/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    DepartmentViewModel departmentViewModel = JsonConvert.DeserializeObject<DepartmentViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return View(departmentViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return View(new DepartmentViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Department - AddDepartment  {ex.Message}");
                return View(new DepartmentViewModel());
            }
        }

        /// <summary>
        /// Saves or updates the department information based on the provided view model.
        /// </summary>
        /// <param name="request">The department view model containing the information to be saved or updated.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> indicating the result of the save or update operation.
        /// If the API request is successful and the response contains data, the result will be returned as is.
        /// If the API request is unsuccessful or no data is available, the result will still be returned as is.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint to either save a new department or update an existing one based on
        /// the information provided in the <paramref name="request"/> parameter. The request body is serialized to JSON format
        /// before being sent to the API. In case of an exception, an internal server error status and the error message are returned,
        /// and the error is logged for further investigation.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(DepartmentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Department/Save", requestBody, tokenValue);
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

                _logger.LogError($"Department - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the department information for the specified department ID and displays the edit view.
        /// </summary>
        /// <param name="departmentId">The ID of the department to be edited.</param>
        /// <returns>
        /// Returns a <see cref="ViewResult"/> for the "AddDepartment" view if the department information is successfully retrieved.
        /// If the department ID is not found or an error occurs, it returns null.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch the details of the department with the given <paramref name="departmentId"/>.
        /// If the API response is successful and contains data, it deserializes the data into a <see cref="DepartmentViewModel"/> object and
        /// returns the "AddDepartment" view with this model. If the response is unsuccessful or no data is returned, the method returns null.
        /// In case of an exception, an internal server error status is set, and the error message is logged for further investigation.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string departmentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Department/Edit?departmentId=" + departmentId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    DepartmentViewModel departmentViewModel = JsonConvert.DeserializeObject<DepartmentViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddDepartment", departmentViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Department - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves the details of a specific department and displays them in a view.
        /// </summary>
        /// <param name="departmentId">The ID of the department whose details are to be displayed.</param>
        /// <returns>
        /// Returns a <see cref="ViewResult"/> for displaying the details of the department if the information is successfully retrieved.
        /// If the department ID is not found or an error occurs, it returns null.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch the details of the department with the specified <paramref name="departmentId"/>.
        /// If the API response is successful and contains data, it deserializes the data into a <see cref="DepartmentViewModel"/> object and
        /// returns the view with this model. The view is set to display the details of the department, and the view's state is configured
        /// to reflect that it is in "Update" mode. If the response is unsuccessful or no data is returned, the method returns null.
        /// In case of an exception, an internal server error status is set, and the error message is logged for further investigation.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string departmentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Department/Edit?departmentId=" + departmentId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    DepartmentViewModel departmentViewModel = JsonConvert.DeserializeObject<DepartmentViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View(departmentViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Department - DetailView  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of users for a dropdown based on the specified branch location ID.
        /// </summary>
        /// <param name="branchLocationId">The ID of the branch location for which to retrieve the users.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects if the data is successfully retrieved.
        /// The list represents the users available for selection in a dropdown.
        /// If the API response is unsuccessful, or if an exception occurs, it returns the appropriate error response.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch a list of alternate approvers for the specified <paramref name="branchLocationId"/>.
        /// If the API response is successful, the data is deserialized into a list of <see cref="SelectListItem"/> objects, which is then returned as a JSON result.
        /// If the response is unsuccessful or an exception occurs, the method logs the error and returns the error response as JSON.
        /// </remarks>
        public async Task<IActionResult> FillUserDdl(string branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Department/FillAlternateApprover?branchLocationId=" + branchLocationId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    DepartmentViewModel data = JsonConvert.DeserializeObject<DepartmentViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"Department - FillUserDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a department based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the department to be deleted.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> indicating the success or failure of the delete operation.
        /// The result will contain the API response model with status code and message.
        /// If the API request is successful, the response will have a status code of 200 OK.
        /// If the request fails or an exception occurs, the response will include error details.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API endpoint to remove the department with the specified <paramref name="Id"/>.
        /// If the API response is successful, the method returns the response as a JSON result.
        /// In case of an error or an exception, the method logs the error and returns an appropriate error response as JSON.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("Department/Delete?departmentId=" + Id, tokenValue);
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

                _logger.LogError($"Department - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of department names for use in dropdown filters.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects representing department names.
        /// If the API request is successful, the response will include the list of department names.
        /// If the request fails or an exception occurs, the response will include error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch department names that can be used in dropdown lists.
        /// If the API response is successful and contains data, the method returns the department names as a JSON result.
        /// In case of an error or an exception, the method logs the error and returns an appropriate error response as JSON.
        /// </remarks>
        public async Task<IActionResult> DepartmentNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Department/DepartmentNameFilter", tokenValue);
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
                _logger.LogError($"Department - DepartmentNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approval filters.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "Department/GetApproveBy" endpoint to fetch all available approval filters.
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
                response = await _apiHelper.GetAsync("Department/GetApproveBy", tokenValue);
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
                _logger.LogError($"Department - ApproveByFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of status options excluding the "Draft" status.
        /// </summary>
        /// <remarks>
        /// This method constructs a list of `EnumModel` objects representing the possible values of the `ApprovedStatusEnum` enum.
        /// It filters out the "Draft" status from the list before returning it as a JSON response.
        /// </remarks>
        /// <returns>
        /// A JSON response containing a list of status options with their values and names, excluding the "Draft" status.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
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
                response = await _apiHelper.PostAsync("Department/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Departments(s): {ApprovedName} status changed to Approved successfully.";
                        }
                        else
                        {
                            response.Message = $"Departments(s): {ApprovedName} status changed to Rejected successfully.";
                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Departments(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Departments(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Departments(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Departments(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Departments(s): {ApprovedName} status changed to Approved successfully.";
                        }
                    }

                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Department - ChangeApprovedStatus  {ex.Message}");
            }
            return Json(response);
        }
    }
}
