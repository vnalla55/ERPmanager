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
    public class RolePermissionController : Controller
    {
        private readonly ILogger<RolePermissionController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public RolePermissionController(ILogger<RolePermissionController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves the grid view columns and role list for the index view.
        /// </summary>
        /// <returns>
        /// A view result that includes the grid columns and roles for the index page.<br />
        /// The view will be populated with the necessary data to display grid columns and a list of roles.<br />
        /// If there is an issue retrieving the data, an empty role list is provided to the view.<br />
        /// In case of an exception, it is re-thrown for higher-level handling.
        /// </returns>
        /// <remarks>
        /// This method fetches dynamic grid columns for the "RolePermission" grid and a list of roles for filtering or selection purposes.<br />
        /// If the data retrieval for grid columns or roles fails, appropriate default values are provided to the view.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var responseGrid = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=RolePermission", tokenValue);
                if (responseGrid.Code == (int)HttpStatusCode.OK && responseGrid.Data != null)
                {
                    List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(responseGrid.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    ViewBag.CloumnList = gcdv;
                }
                else
                {
                    ViewBag.CloumnList = null;
                }

                response = await _apiHelper.GetAsync("User/FillRolesForListing", tokenValue);
                var listofrole = new List<SelectListItem>();
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    RoleListModel roleListModel = new RoleListModel();
                    listofrole = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString());
                    ViewBag.Roles = listofrole;
                    return View("Index", roleListModel);
                }
                else
                {
                    RoleListModel roleListModel = new RoleListModel();
                    ViewBag.Roles = listofrole;
                    return View("Index", roleListModel);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the "RolePermission" grid.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save operation.<br />
        /// If the column list is empty, a response with `Data` set to 0 is returned.<br />
        /// If the save operation is successful, the response will contain the result of the operation.<br />
        /// If the save operation fails, the response will contain details of the failure.<br />
        /// In case of an exception, the error is logged, and a response with the exception details is returned.
        /// </returns>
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
                agc.GridName = "RolePermission";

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
                _logger.LogError($"RolePermission - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the "RolePermission" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column configuration.<br />
        /// If the request is successful and data is available, the response will contain the grid column configuration.<br />
        /// If the request fails or data is not available, the response will contain the failure details.<br />
        /// In case of an exception, the error is logged, and a response with the exception details is returned.
        /// </returns>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=RolePermission", tokenValue);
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
                _logger.LogError($"RolePermission - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of user role permissions based on the search text and role ID.
        /// </summary>
        /// <param name="request">The data source request containing paging, sorting, and filtering information.</param>
        /// <param name="SearchText">The text to search for in user role permissions.</param>
        /// <param name="roleId">The role ID to filter the permissions by (optional, defaults to 0).</param>
        /// <returns>
        /// A JSON result containing the list of user role permissions.<br />
        /// If the request is successful and data is available, the response will contain the list of permissions and total count.<br />
        /// If the request fails or data is not available, the response will be `false`.<br />
        /// In case of an exception, the error is logged, and a response with the exception details is returned.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllUserRolePermission([DataSourceRequest] DataSourceRequest request, string SearchText, long roleId = 0)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    roleId = roleId
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("UserRolePermission/GetAllUserRolePermission", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    RoleModelData objDataResponse = JsonConvert.DeserializeObject<RoleModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"RolePermisssion - GetAllUserRolePermission  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding role permissions.
        /// </summary>
        /// <returns>
        /// A view for adding user role permissions.<br />
        /// If the request is successful and data is available, the view is populated with the role model data.<br />
        /// If the request fails or data is not available, an empty role model is provided for adding new data.<br />
        /// In case of an exception, the error is logged, and an empty role model is provided for the view.
        /// </returns>
        /// <remarks>
        /// This method retrieves the initial data for adding user role permissions from the API.<br />
        /// The `ViewBag.IsAddUpdateText` is set to "Add" to indicate that the view is for adding new data.<br />
        /// If the API response is successful, the view is populated with the retrieved data; otherwise, an empty role model is used.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddUpdate()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UserRolePermission/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    RoleModel MenuItemViewModel = JsonConvert.DeserializeObject<RoleModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Add";

                    return View(MenuItemViewModel);
                }
                else
                {
                    ViewBag.IsAddUpdateText = "Add";
                    return View(new RoleModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"RolePermission - AddRole  {ex.Message}");
                return View(new RoleModel());
            }
        }

        /// <summary>
        /// Saves or updates user role permission data.
        /// </summary>
        /// <param name="request">The role model containing the data to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save/update operation.<br />
        /// If the operation is successful, the response contains the relevant data.<br />
        /// If the operation fails, the response will still be returned with relevant error information.<br />
        /// In case of an exception, the error is logged, and the response is set to indicate an internal server error.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided role model data to JSON and sends it to the API for saving or updating.<br />
        /// The `RequestFormLimits` attribute is used to allow a high number of form values in the request.<br />
        /// If the API response code is OK, the response is returned as JSON; otherwise, the response is still returned as JSON with error details.<br />
        /// The method handles exceptions by logging the error and returning an appropriate response with an internal server error code.
        /// </remarks>
        [HttpPost]
        [RequestFormLimits(ValueCountLimit = 50000)]
        public async Task<IActionResult> SaveOrUpdate(RoleModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("UserRolePermission/Save", requestBody, tokenValue);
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

                _logger.LogError($"RolePermission - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves data for editing a user role permission based on the provided role ID.
        /// </summary>
        /// <param name="roleId">The ID of the role to be edited.</param>
        /// <returns>
        /// A view displaying the role data for editing.<br />
        /// If the role data is successfully retrieved and exists, the view is rendered with the role data.<br />
        /// If the role data cannot be found or an error occurs, the method returns a JSON response indicating the error details.<br />
        /// In case of an exception, the error is logged, and a JSON response with an internal server error is returned.
        /// </returns>
        /// <remarks>
        /// This method fetches the role data from the API for the specified role ID.<br />
        /// If the API response is successful and contains data, it is deserialized into a `RoleModel` and passed to the view for editing.<br />
        /// The `ViewBag.IsAddUpdateText` is set to "Update" to indicate the operation type.<br />
        /// If the role data cannot be retrieved or an error occurs, the method returns a JSON response with the error details.<br />
        /// Exceptions are caught, logged, and an internal server error response is returned.<br />
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string roleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UserRolePermission/Edit?roleId=" + roleId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    RoleModel roleViewModel = JsonConvert.DeserializeObject<RoleModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    ViewBag.IsAddUpdateText = "Update";

                    return View("AddUpdate", roleViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"RolePermission - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a user role permission based on the provided role ID.
        /// </summary>
        /// <param name="roleId">The ID of the role for which details are to be viewed.</param>
        /// <returns>
        /// A view displaying the role permission details.<br />
        /// If the role data is successfully retrieved and exists, the view is rendered with the role data.<br />
        /// If the role data cannot be found or an error occurs, the method returns a JSON response indicating the error details.<br />
        /// In case of an exception, the error is logged, and a JSON response with an internal server error is returned.
        /// </returns>
        /// <remarks>
        /// This method fetches role permission details from the API for the specified role ID.<br />
        /// If the API response is successful and contains data, it is deserialized into a `RoleModel` and passed to the view for display.<br />
        /// The view named "Views" is used to show the details.<br />
        /// If the role data cannot be retrieved or an error occurs, the method returns a JSON response with the error details.<br />
        /// Exceptions are caught, logged, and an internal server error response is returned.<br />
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> Views(string roleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UserRolePermission/Edit?roleId=" + roleId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    RoleModel roleViewModel = JsonConvert.DeserializeObject<RoleModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return View("Views", roleViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"RolePermission - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a user role permission based on the provided role ID.
        /// </summary>
        /// <param name="Id">The ID of the role permission to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation.<br />
        /// If the delete operation is successful and the API response is OK, the result is returned as JSON.<br />
        /// If the delete operation fails or the response is not OK, the result is still returned as JSON indicating failure.<br />
        /// In case of an exception, an internal server error is returned as JSON and the exception is logged.<br />
        /// </returns>
        /// <remarks>
        /// This method performs a delete operation for a user role permission based on the specified role ID.<br />
        /// If the API response is successful, it returns a JSON result reflecting the success.<br />
        /// In case of failure or an error, the method returns a JSON response with the appropriate error details.<br />
        /// </remarks>

        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("UserRolePermission/Delete?roleId=" + Id, tokenValue);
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

                _logger.LogError($"Role - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approval filters.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "ItemCategory/GetApproveBy" endpoint to fetch all available approval filters.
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
                response = await _apiHelper.GetAsync("UserRolePermission/GetApproveBy", tokenValue);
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
                _logger.LogError($"Role - ApproveByFilter  {ex.Message}");
                return Json(response);
            }
        }
        public async Task<IActionResult> ChangeApprovedStatus(List<long> ids, int approvedStatus, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdsLong = ids,
                    ApprovedStatus = approvedStatus,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("UserRolePermission/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Roles & Permissions(s): {ApprovedName} status changed to Approved successfully.";
                        }
                        else
                        {
                            response.Message = $"Roles & Permissions(s): {ApprovedName} status changed to Rejected successfully.";
                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Roles & Permissions(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Roles & Permissions(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Roles & Permission (s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Roles & Permissions(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Roles & Permissions(s): {ApprovedName} status changed to Approved successfully.";
                        }
                    }

                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Role - ChangeApprovedStatus  {ex.Message}");
            }
            return Json(response);
        }
    }
}
