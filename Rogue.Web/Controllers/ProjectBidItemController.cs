using ClosedXML.Excel;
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
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ProjectBidItemController : Controller
    {
        private readonly ILogger<ProjectBidItemController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public ProjectBidItemController(ILogger<ProjectBidItemController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves and displays the grid view columns for the "ProjectBidItem" grid.
        /// </summary>
        /// <returns>
        /// The view for displaying project bid items with dynamically retrieved grid columns.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "Common/GetGridViewColumnDynamic" endpoint with the grid name "ProjectBidItem" to retrieve
        /// the dynamic grid column settings. If the request is successful and the response data is valid, it deserializes the data into
        /// a list of <see cref="GridViewColumnDynamicViewModel"/> objects and assigns it to the <c>ViewBag.CloumnList</c> property for use
        /// in the view. If the request fails or no data is returned, <c>ViewBag.CloumnList</c> is set to null. The view is then returned.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation = "No")
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ProjectBidItem", tokenValue);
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
        /// Saves or updates the grid column configuration for the "ProjectBidItem" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the column configurations to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. If no columns are provided, returns a JSON response with zero data.
        /// </returns>
        /// <remarks>
        /// This method checks if the provided <paramref name="columnList"/> is empty. If it is, it sets the response data to zero and returns it.
        /// Otherwise, it creates an <see cref="AddGirdColumn"/> object with the provided columns and the grid name "ProjectBidItem".
        /// It then sends a POST request to the "Common/SaveGridColumn" endpoint with the serialized column configuration.
        /// If the request is successful and the response code is OK, it returns the response as JSON.
        /// If an exception occurs during the process, it logs the error and returns the response with an internal server error code.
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
                agc.GridName = "ProjectBidItem";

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
                _logger.LogError($"ProjectBidItem - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the "ProjectBidItem" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the dynamic grid column configuration for the "ProjectBidItem" grid,
        /// or a JSON result with an error message if an exception occurs.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "Common/GetGridViewColumnDynamic" endpoint with the grid name "ProjectBidItem"
        /// to retrieve the current dynamic grid column configuration. If the request is successful and the response data is valid,
        /// it returns the response data as a JSON result. If an error occurs during the process, an internal server error response is returned,
        /// and the exception is logged.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ProjectBidItem", tokenValue);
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
                _logger.LogError($"ProjectBidItem - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of all project bid items based on the provided search criteria.
        /// </summary>
        /// <param name="request">The <see cref="DataSourceRequest"/> object containing pagination and sorting information.</param>
        /// <param name="SearchText">An optional search text to filter the project bid items.</param>
        /// <returns>
        /// A JSON result containing a <see cref="DataSourceResult"/> object with the filtered project bid items and the total count,
        /// or a JSON result with an error message if an exception occurs.
        /// </returns>
        /// <remarks>
        /// This method creates a <see cref="SearchRequestModel"/> with the provided <paramref name="SearchText"/> and the pagination and sorting information
        /// from the <paramref name="request"/> parameter. It serializes this model to a JSON string and sends a POST request to the "BidItem/GetAllBidItem" endpoint.
        /// If the request is successful and the response data is valid, it deserializes the data into a <see cref="BidItemViewModelData"/> object and
        /// returns a <see cref="DataSourceResult"/> containing the data and total count. If an error occurs during the process, an internal server error response is returned,
        /// and the exception is logged.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllProjectBidItem([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("BidItem/GetAllBidItem", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BidItemViewModelData objDataResponse = JsonConvert.DeserializeObject<BidItemViewModelData>(response.Data.ToString());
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

                _logger.LogError($"ProjectBidItem - GetAllProjectBidItem  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the view for adding a new project bid item or initializing an edit view if data is retrieved successfully.
        /// </summary>
        /// <returns>
        /// The view for adding or editing a project bid item, with the appropriate view settings.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "BidItem/Add" endpoint to retrieve the initial data for a new or existing project bid item.
        /// If the request is successful and the response data is valid, it deserializes the data into a <see cref="BidItemViewModel"/> object,
        /// sets <c>ViewBag.IsViewOnly</c> to <c>false</c>, and <c>ViewBag.IsAddUpdateText</c> to "Save", and returns the view with this model.
        /// If the request fails or no data is returned, it initializes a new <see cref="BidItemViewModel"/> and returns the view with default settings.
        /// If an exception occurs during the process, it logs the error and returns a view with a new <see cref="ItemClassViewModel"/>.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddProjectBidItem(string isListlocation = "No")
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BidItem/Add", tokenValue);
                TempData["IsListLocation"] = isListlocation;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BidItemViewModel bidItemViewModel = JsonConvert.DeserializeObject<BidItemViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    return View(bidItemViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    return View(new BidItemViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectBidItem - AddProjectBidItem  {ex.Message}");
                return View(new ItemClassViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a project bid item based on the provided view model.
        /// </summary>
        /// <param name="request">The <see cref="BidItemViewModel"/> object containing the details of the project bid item to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <paramref name="request"/> object into a JSON string and sends a POST request to the "BidItem/Save" endpoint.
        /// It uses the token retrieved from the user's claims to authenticate the request. If the request is successful and the response is valid,
        /// it returns the response as JSON. If an exception occurs during the process, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(BidItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("BidItem/Save", requestBody, tokenValue);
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

                _logger.LogError($"ProjectBidItem - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for editing an existing project bid item based on the provided ID.
        /// </summary>
        /// <param name="bidItemId">The unique identifier of the project bid item to be edited.</param>
        /// <param name="IsViewOnly">A flag indicating whether the view should be read-only. Defaults to <c>false</c>.</param>
        /// <returns>
        /// The view for editing a project bid item, with the appropriate settings based on the <paramref name="IsViewOnly"/> flag.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "BidItem/Edit" endpoint with the provided <paramref name="bidItemId"/> to retrieve the details of the item.
        /// If the request is successful and the response data is valid, it deserializes the data into a <see cref="BidItemViewModel"/> object.
        /// It then sets <c>ViewBag.IsViewOnly</c> based on the <paramref name="IsViewOnly"/> flag and sets <c>ViewBag.IsAddUpdateText</c> to "Update".
        /// The view "AddProjectBidItem" is returned with the populated model. If the request fails or no data is returned, the method returns null.
        /// If an exception occurs during the process, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string bidItemId, bool IsViewOnly = false,string isListlocation = "No")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BidItem/Edit?bidItemId=" + bidItemId, tokenValue);
                TempData["IsListLocation"] = isListlocation;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BidItemViewModel bidItemViewModel = JsonConvert.DeserializeObject<BidItemViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (IsViewOnly)
                        ViewBag.IsViewOnly = true;
                    else
                        ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddProjectBidItem", bidItemViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectBidItem - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the detailed view of a project bid item based on the provided ID.
        /// </summary>
        /// <param name="bidItemId">The unique identifier of the project bid item to be viewed in detail.</param>
        /// <returns>
        /// The view displaying the details of the project bid item, or null if the item could not be retrieved.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "BidItem/Edit" endpoint with the provided <paramref name="bidItemId"/> to retrieve the details of the item.
        /// If the request is successful and the response data is valid, it deserializes the data into a <see cref="BidItemViewModel"/> object
        /// and returns the view with this model. If the request fails or no data is returned, the method returns null.
        /// If an exception occurs during the process, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string bidItemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BidItem/Edit?bidItemId=" + bidItemId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BidItemViewModel bidItemViewModel = JsonConvert.DeserializeObject<BidItemViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(bidItemViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectBidItem - DetailView  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes a project bid item based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the project bid item to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the delete operation. If the deletion is successful, it returns the response from the API.
        /// If an error occurs, it returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the "BidItem/Delete" endpoint with the provided <paramref name="Id"/> to delete the project bid item.
        /// It uses the token retrieved from the user's claims to authenticate the request. If the request is successful and the response is valid,
        /// it returns the response as JSON. If an exception occurs during the process, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("BidItem/Delete?bidItemId=" + Id, tokenValue);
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

                _logger.LogError($"ProjectBidItem - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of project bid item numbers for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects for filtering project bid items, or a JSON response with an error message if an exception occurs.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "Common/ProjectBidItemNumberFilter" endpoint to retrieve a list of item numbers that can be used for filtering project bid items.
        /// It uses the token retrieved from the user's claims to authenticate the request. If the request is successful and the response data is valid,
        /// it deserializes the data into a list of <see cref="SelectListItem"/> objects and returns it as JSON. If an error occurs during the process,
        /// it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        public async Task<IActionResult> ProjectBidItemNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectBidItemNumberFilter", tokenValue);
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
                _logger.LogError($"ProjectBidItem - ProjectBidItemNumberFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of project bid item names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects for filtering project bid items by name, or a JSON response with an error message if an exception occurs.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "Common/ProjectBidItemNameFilter" endpoint to retrieve a list of item names that can be used for filtering project bid items.
        /// It uses the token retrieved from the user's claims to authenticate the request. If the request is successful and the response data is valid,
        /// it deserializes the data into a list of <see cref="SelectListItem"/> objects and returns it as JSON. If an error occurs during the process,
        /// it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        public async Task<IActionResult> ProjectBidItemNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectBidItemNameFilter", tokenValue);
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
                _logger.LogError($"ProjectBidItem - ProjectBidItemNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of project bid classes for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects for filtering project bid items by class, or a JSON response with an error message if an exception occurs.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "Common/ProjectBidClassFilter" endpoint to retrieve a list of bid classes that can be used for filtering project bid items.
        /// It uses the token retrieved from the user's claims to authenticate the request. If the request is successful and the response data is valid,
        /// it deserializes the data into a list of <see cref="SelectListItem"/> objects and returns it as JSON. If an error occurs during the process,
        /// it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        public async Task<IActionResult> ProjectBidClassFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectBidClassFilter", tokenValue);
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
                _logger.LogError($"ProjectBidItem - ProjectBidClassFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approval filters.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "ProjectBidItem/GetApproveBy" endpoint to fetch all available approval filters.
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
                response = await _apiHelper.GetAsync("BidItem/GetApproveBy", tokenValue);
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
                _logger.LogError($"ProjectBidItem - ApproveByFilter  {ex.Message}");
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
                response = await _apiHelper.PostAsync("BidItem/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Project Bid Item(s): {ApprovedName} status changed to Approved successfully.";
                        }
                        else
                        {
                            response.Message = $"Project Bid Item(s): {ApprovedName} status changed to Rejected successfully.";
                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Project Bid Item(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Project Bid Item(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Project Bid Item(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Project Bid Item(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Project Bid Item(s): {ApprovedName} status changed to Approved successfully.";
                        }
                    }

                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectBidItem - ChangeApprovedStatus  {ex.Message}");
            }
            return Json(response);
        }

        public byte[] FileContents { get; set; }

        public async Task<ActionResult> ExportAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();

            request.PageSize = int.MaxValue;
            request.Page = 1;

            Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
            {
                searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
            };

            string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            response = await _apiHelper.PostAsync("BidItem/GetAllBidItem", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                BidItemViewModelData objDataResponse = JsonConvert.DeserializeObject<BidItemViewModelData>(response.Data.ToString());
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("BidItem No.", typeof(string));
                dataTable.Columns.Add("BidItem Name", typeof(string));
                dataTable.Columns.Add("BidItem Class Name", typeof(string));
                dataTable.Columns.Add("Date Added", typeof(string));
                dataTable.Columns.Add("Status", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[5];
                    values[0] = item.BidItemNo;
                    values[1] = item.BidItemName;
                    values[2] = item.BidClassName;
                    values[3] = item.CreatedDate.ToString("MM-dd-yyyy");
                    values[4] = item.ApprovedStatusText;

                    dataTable.Rows.Add(values);
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add(dataTable, "Data");

                    // Automatically adjust column width based on content
                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        FileContents = stream.ToArray();
                    }
                }

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BidItem.xlsx");
            }
            else
            {
                return null;
            }
        }
    }
}
