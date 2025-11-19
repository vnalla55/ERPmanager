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
    public class ProjectBidClassController : Controller
    {
        private readonly ILogger<ProjectBidClassController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ProjectBidClassController(ILogger<ProjectBidClassController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves and sets up the grid view columns for the Bid Class grid on the Index page.
        /// </summary>
        /// <returns>
        /// The view for the Index page, with the grid view columns setup in the `ViewBag`.
        /// If the API call is successful (HTTP status 200 OK) and the response contains data, the grid view columns are set in the `ViewBag` under the key `CloumnList`.
        /// If the API call fails or the response data is null, `ViewBag.CloumnList` is set to null.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the query parameter `gridName` set to "BidClassGrid".
        /// The authorization token is included in the request headers.
        /// If the API call is successful and returns a status code of 200 OK, the result is deserialized into a list of `GridViewColumnDynamicViewModel` objects,
        /// which are then assigned to `ViewBag.CloumnList` for use in the view.
        /// If the API call fails or returns no data, `ViewBag.CloumnList` is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation= "No")
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BidClass", tokenValue);
            TempData["IsListLocation"] = isListlocation;
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
                ViewBag.BidClassGridHighlightedColumn = gcdv
                      .Where(p => p.GridName == GridNamesEnum.BidClass.ToString() && p.IsSortApplicable == true)
                      .Select(p => p.ColumnName)
                      .FirstOrDefault();
                ViewBag.BidClassGridColumnSortDirection = gcdv
                         .Where(p => p.GridName == GridNamesEnum.BidClass.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.SortDirection)
                         .FirstOrDefault();
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            return View();
        }

        /// <summary>
        /// Saves the grid column configuration for the Bid Class grid.
        /// </summary>
        /// <param name="columnList">A list of `GridColumn` objects representing the columns to be saved.</param>
        /// <returns>
        /// A JSON response indicating the result of the save operation.
        /// If the `columnList` is empty, the response data is set to 0.
        /// If the `columnList` is not empty, the data is serialized and sent to the API endpoint "Common/SaveGridColumn".
        /// The API response is returned as JSON.
        /// </returns>
        /// <remarks>
        /// This method checks if the provided `columnList` is empty. If it is, the response data is set to 0 and returned.
        /// Otherwise, it creates an `AddGirdColumn` object, sets the `GridColumn` property to the provided `columnList`,
        /// and the `GridName` property to "BidClassGrid". It then serializes this object to JSON and sends it to the API endpoint "Common/SaveGridColumn".
        /// The method returns the API response as JSON. If an exception occurs during processing, it logs the error and returns the response.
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
                agc.GridName = "BidClass";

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
                _logger.LogError($"ProjectBidClass - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the Bid Class grid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the current grid column configuration for the Bid Class grid.
        /// If the API response code is OK and data is present, it returns the JSON data.
        /// Otherwise, it returns the JSON response indicating an issue.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic?gridName=BidClassGrid" to fetch
        /// the grid column configuration for the "BidClassGrid". It uses the token extracted from the user's claims for authorization.
        /// The method returns the API response as JSON. If an exception occurs during processing, it logs the error and returns the response.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BidClass", tokenValue);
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
                _logger.LogError($"ProjectBidClass - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves bid class data based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request model containing pagination and sorting information.</param>
        /// <param name="SearchText">The text used for searching bid classes. If null or whitespace, an empty string is used.</param>
        /// <returns>
        /// A JSON response containing the bid class data and total count if the API request is successful.
        /// If the API response code is OK and data is present, it returns the data as a <see cref="DataSourceResult"/>.
        /// Otherwise, it returns false.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint "BidClass/GetAllBidClass" with the search request model serialized as JSON.
        /// It uses the token extracted from the user's claims for authorization.
        /// The method returns the API response as JSON. If an exception occurs during processing, it logs the error and returns the response.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetProjectBidClass([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("BidClass/GetAllBidClass", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BidClassMasterViewModelData objDataResponse = JsonConvert.DeserializeObject<BidClassMasterViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"ProjectBidClass - GetProjectBidClass  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the view for adding a new project bid class.
        /// </summary>
        /// <returns>
        /// A view for adding a new project bid class with a <see cref="BidClassMasterViewModel"/> model.
        /// </returns>
        /// <remarks>
        /// This method sets the <see cref="ViewBag.IsViewOnly"/> property to false, indicating that the view is not in view-only mode.
        /// The method returns a view with a new instance of <see cref="BidClassMasterViewModel"/> as the model, which allows users to enter details for a new bid class.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public IActionResult AddProjectBidClass(string isListlocation = "No")
        {
            ViewBag.IsViewOnly = false;
            TempData["IsListLocation"] = isListlocation;
            return View(new BidClassMasterViewModel());
        }

        /// <summary>
        /// Saves or updates a project bid class.
        /// </summary>
        /// <param name="request">The <see cref="BidClassMasterViewModel"/> object containing the details of the project bid class to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <paramref name="request"/> object to a JSON string and sends it to the "BidClass/Save" endpoint.
        /// The response from the endpoint is returned as a JSON result. If an exception occurs during the process, an internal server error response is returned,
        /// and the exception is logged.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(BidClassMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("BidClass/Save", requestBody, tokenValue);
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

                _logger.LogError($"ProjectBidClass - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific project bid class for editing.
        /// </summary>
        /// <param name="bidClassId">The identifier of the project bid class to be edited.</param>
        /// <returns>
        /// A view containing the details of the project bid class to be edited, or a JSON result in case of an error.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "BidClass/Edit" endpoint with the provided <paramref name="bidClassId"/> to retrieve the details of the project bid class.
        /// If the request is successful, it deserializes the response data into a <see cref="BidClassMasterViewModel"/> and returns the "AddProjectBidClass" view
        /// populated with this model. If an error occurs during the process, an internal server error response is returned, and the exception is logged.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string bidClassId,string isListlocation= "No")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BidClass/Edit?bidClassId=" + bidClassId, tokenValue);
                TempData["IsListLocation"] = isListlocation;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BidClassMasterViewModel bidClassMasterViewModel = JsonConvert.DeserializeObject<BidClassMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("AddProjectBidClass", bidClassMasterViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectBidClass - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the details of a specific project bid class in a detailed view.
        /// </summary>
        /// <param name="bidClassId">The identifier of the project bid class to be viewed.</param>
        /// <returns>
        /// A view containing the detailed information of the project bid class, or a JSON result in case of an error.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "BidClass/Edit" endpoint with the provided <paramref name="bidClassId"/> to retrieve the details of the project bid class.
        /// If the request is successful, it deserializes the response data into a <see cref="BidClassMasterViewModel"/> and returns a view with this model.
        /// If an error occurs during the process, an internal server error response is returned, and the exception is logged.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string bidClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BidClass/Edit?bidClassId=" + bidClassId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BidClassMasterViewModel bidClassMasterViewModel = JsonConvert.DeserializeObject<BidClassMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(bidClassMasterViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectBidClass - DetailView  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes a project bid class based on the provided identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the project bid class to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the delete operation.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the "BidClass/Delete" endpoint with the provided <paramref name="Id"/>.
        /// If the request is successful and the response is valid, it returns the response as a JSON result.
        /// If an error occurs during the process, an internal server error response is returned, and the exception is logged.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("BidClass/Delete?bidClassId=" + Id, tokenValue);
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

                _logger.LogError($"ProjectBidClass - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of project bid class numbers for use in filtering.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects for filtering project bid class numbers,
        /// or a JSON result with an error message if an exception occurs.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "Common/ProjectBidClassNumberFilter" endpoint to get a list of project bid class numbers.
        /// If the request is successful and the response data is valid, it deserializes the data into a list of <see cref="SelectListItem"/>
        /// and returns it as a JSON result. If an error occurs during the process, an internal server error response is returned,
        /// and the exception is logged.
        /// </remarks>
        public async Task<IActionResult> ProjectBidClassNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectBidClassNumberFilter", tokenValue);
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
                _logger.LogError($"ProjectBidClass - ProjectBidClassNumberFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of project bid class names for use in filtering.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects for filtering project bid class names,
        /// or a JSON result with an error message if an exception occurs.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "Common/ProjectBidClassNameFilter" endpoint to get a list of project bid class names.
        /// If the request is successful and the response data is valid, it deserializes the data into a list of <see cref="SelectListItem"/>
        /// and returns it as a JSON result. If an error occurs during the process, an internal server error response is returned,
        /// and the exception is logged.
        /// </remarks>
        public async Task<IActionResult> ProjectBidClassNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectBidClassNameFilter", tokenValue);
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
                _logger.LogError($"ProjectBidClass - ProjectBidClassNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approval filters.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "ProjectBidClass/GetApproveBy" endpoint to fetch all available approval filters.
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
                response = await _apiHelper.GetAsync("BidClass/GetApproveBy", tokenValue);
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
                _logger.LogError($"ProjectBidClass - ApproveByFilter  {ex.Message}");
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
                response = await _apiHelper.PostAsync("BidClass/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Project Bid Class(s): {ApprovedName} status changed to Approved successfully.";
                        }
                        else
                        {
                            response.Message = $"Project Bid Class(s): {ApprovedName} status changed to Rejected successfully.";
                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Project Bid Class(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Project Bid Class(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Project Bid Class(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Project Bid Class(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Project Bid Class(s): {ApprovedName} status changed to Approved successfully.";
                        }
                    }

                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"EquipmentGLCode - ChangeApprovedStatus  {ex.Message}");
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

            response = await _apiHelper.PostAsync("BidClass/GetAllBidClass", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                BidClassMasterViewModelData objDataResponse = JsonConvert.DeserializeObject<BidClassMasterViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("BidClass No.", typeof(string));
                dataTable.Columns.Add("BidClass Name", typeof(string));
                dataTable.Columns.Add("Date Added", typeof(string));
                dataTable.Columns.Add("Status", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[4];
                    values[0] = item.BidClassNo;
                    values[1] = item.BidClassName;
                    values[2] = item.CreatedDate.ToString("MM-dd-yyyy");
                    values[3] = item.ApprovedStatusText;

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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BidClass.xlsx");
            }
            else
            {
                return null;
            }
        }
    }
}
