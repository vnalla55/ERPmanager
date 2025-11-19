using ClosedXML.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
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
    public class ItemCategoryController : Controller
    {

        private readonly ILogger<ItemCategoryController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ItemCategoryController(ILogger<ItemCategoryController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Loads the index view with grid column configuration for the ItemCategory grid.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> that returns the view with the grid column configuration data.
        /// </returns>
        /// <remarks>
        /// This method retrieves dynamic grid column configuration for the ItemCategory grid using the API helper.
        /// The retrieved column configuration is deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> objects.
        /// This list is then assigned to the <see cref="ViewBag.CloumnList"/> property, which is used in the view to render
        /// the grid with the appropriate columns. If the API response is not successful or no data is found, the <see cref="ViewBag.CloumnList"/>
        /// is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation = "No")
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ItemCategory", tokenValue);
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
        /// Saves the dynamic grid column configuration for the ItemCategory grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved.</param>
        /// <returns>
        /// A JSON response indicating the result of the save operation. If the column list is empty, a response with data set to 0 is returned.
        /// </returns>
        /// <remarks>
        /// This method creates an instance of <see cref="AddGirdColumn"/> and sets its properties to the provided list of columns and the grid name "ItemCategory".
        /// It then serializes this object to JSON and sends it to the API for saving the grid column configuration. The API response is checked for success and returned as JSON.
        /// If an exception occurs, it logs the error and returns a JSON response indicating the failure.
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
                agc.GridName = "ItemCategory";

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
                _logger.LogError($"ItemCategory - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the ItemCategory grid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the dynamic grid column configuration. The response includes the status code and any data received from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to fetch the grid column configuration for the "ItemCategory" grid. 
        /// It uses the token obtained from the user's claims to authenticate the request. 
        /// If the API call is successful and data is returned, it is returned as JSON.
        /// If an exception occurs, the error is logged and the method returns a JSON response with the exception details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ItemCategory", tokenValue);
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
                _logger.LogError($"ItemCategory - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item categories based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request containing pagination and sorting information.</param>
        /// <param name="SearchText">The text used to filter item categories.</param>
        /// <returns>
        /// A JSON response containing the filtered list of item categories and the total count. 
        /// The response includes the status code and data formatted as a DataSourceResult object.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the provided search text and data source request details. 
        /// It sends this model to the API to retrieve the item categories.
        /// If the API call is successful and data is returned, it is deserialized into an ItemCategoryViewModelData object. 
        /// The result is then returned as a DataSourceResult object containing the data and total count.
        /// If an exception occurs, the error is logged, and the method returns a JSON response with the exception details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllItemCategory([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("ItemCategory/GetAllItemCategory", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCategoryViewModelData objDataResponse = JsonConvert.DeserializeObject<ItemCategoryViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"ItemCategory - GetAllItemCategory  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Returns the view for adding a new item category.
        /// </summary>
        /// <returns>
        /// The view for adding a new item category, with default settings for a new entry.
        /// </returns>
        /// <remarks>
        /// This method sets the `ViewBag.IsViewOnly` property to `false` to enable editing,
        /// and sets the `ViewBag.IsAddUpdateText` property to "Add" to indicate the operation is for adding a new item category.
        /// It then returns the view with a new instance of `ItemCategoryViewModel`, ready for user input.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddItemCategory(string isListlocation = "No")
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCategory/Add", tokenValue);
                TempData["IsListLocation"] = isListlocation;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCategoryViewModel itemCategoryViewModel = JsonConvert.DeserializeObject<ItemCategoryViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Add";
                    return View(itemCategoryViewModel);
                }
                else
                {
                    return View(new EquipmentGLCodeViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategory - AddItemCategory  {ex.Message}");
                return View(new EquipmentGLCodeViewModel());
            }
        }

        /// <summary>
        /// Saves or updates an item category based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing the item category details to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save or update operation.
        /// </returns>
        /// <remarks>
        /// This method serializes the `ItemCategoryViewModel` object into a JSON string and sends it to the `ItemCategory/Save` endpoint
        /// using a POST request. It includes a token retrieved from the user’s claims for authentication.
        /// The response from the API is returned as a JSON result. If an exception occurs, an internal server error response is returned,
        /// and the exception details are logged.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(ItemCategoryViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ItemCategory/Save", requestBody, tokenValue);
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

                _logger.LogError($"ItemCategory - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of an item category for editing based on the provided category ID.
        /// </summary>
        /// <param name="categoryId">The ID of the item category to be edited.</param>
        /// <returns>
        /// The view for editing the item category, populated with the existing category details.
        /// If an error occurs or the category cannot be found, it returns a null result.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the `ItemCategory/Edit` endpoint with the provided `categoryId` to retrieve the
        /// details of the item category. It deserializes the response data into an `ItemCategoryViewModel` and passes it to
        /// the `AddItemCategory` view for editing. The view's `ViewBag.IsAddUpdateText` property is set to "Update" to indicate
        /// that the user is editing an existing category. If the response code is not `HttpStatusCode.OK` or if an exception occurs,
        /// the method returns a null result and logs the error.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string categoryId, string isListlocation = "No")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCategory/Edit?itemCategoryId=" + categoryId, tokenValue);
                TempData["IsListLocation"] = isListlocation;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCategoryViewModel itemCategoryViewModel = JsonConvert.DeserializeObject<ItemCategoryViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddItemCategory", itemCategoryViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemCategory - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of an item category based on the provided category ID.
        /// </summary>
        /// <param name="categoryId">The ID of the item category to be viewed in detail.</param>
        /// <returns>
        /// The view displaying the detailed information of the item category. If an error occurs or the category cannot be found,
        /// it returns a null result.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the `ItemCategory/Edit` endpoint with the provided `categoryId` to retrieve
        /// the details of the item category. It deserializes the response data into an `ItemCategoryViewModel` and passes it to
        /// the `DetailView` view for display. If the response code is not `HttpStatusCode.OK` or if an exception occurs, the
        /// method returns a null result and logs the error.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string categoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCategory/Edit?itemCategoryId=" + categoryId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCategoryViewModel itemCategoryViewModel = JsonConvert.DeserializeObject<ItemCategoryViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("DetailView", itemCategoryViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemCategory - DetailView  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an item category based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the item category to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the delete operation. If successful, it returns the API response. If
        /// the deletion fails or an error occurs, it also returns the API response with the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the `ItemCategory/Delete` endpoint with the provided `Id` to delete the
        /// specified item category. It checks if the response code is `HttpStatusCode.OK` and includes data. If the response
        /// is successful, it returns the response data. In case of failure or error, it returns the response and logs the error
        /// message for further investigation.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ItemCategory/Delete?itemCategoryId=" + Id, tokenValue);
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

                _logger.LogError($"ItemCategory - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item categories for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of item categories. If the request is successful and data is available, it returns
        /// a list of `SelectListItem` objects. If the request fails or an error occurs, it returns an appropriate error response.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the `Common/GetAllItemCat` endpoint to retrieve all available item categories. 
        /// It parses the response into a list of `SelectListItem` objects, which can be used for dropdowns or filters in the UI.
        /// If the response code is `HttpStatusCode.OK` and data is present, the method returns this data in JSON format. 
        /// In case of failure or an exception, it logs the error and returns the error response in JSON format.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ItemCatFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllItemCat", tokenValue);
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
                _logger.LogError($"ItemCategory - ItemCatFilter  {ex.Message}");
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
                response = await _apiHelper.GetAsync("ItemCategory/GetApproveBy", tokenValue);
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
                _logger.LogError($"ItemCategory - ApproveByFilter  {ex.Message}");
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
                response = await _apiHelper.PostAsync("ItemCategory/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Item Category(s): {ApprovedName} status changed to Approved successfully.";
                        }
                        else
                        {
                            response.Message = $"Item Category(s): {ApprovedName} status changed to Rejected successfully.";
                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Item Category(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Item Category(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Item Category(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Item Category(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Item Category(s): {ApprovedName} status changed to Approved successfully.";
                        }
                    }

                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemCategory - ChangeApprovedStatus  {ex.Message}");
            }
            return Json(response);
        }

        public byte[] FileContents { get; set; }
        public async Task<ActionResult> ExportAllItemCategory([DataSourceRequest] DataSourceRequest request, string SearchText)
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

            response = await _apiHelper.PostAsync("ItemCategory/GetAllItemCategory", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                ItemCategoryViewModelData objDataResponse = JsonConvert.DeserializeObject<ItemCategoryViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Category Name", typeof(string));
                dataTable.Columns.Add("Make this as Sub Category", typeof(string));
                dataTable.Columns.Add("Parent Category", typeof(string));
                dataTable.Columns.Add("Description", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[4];
                    values[0] = item.ItemCategoryName;
                    values[1] = item.IsSubCategory?"Yes":"No";
                    values[2] = item.ParentCategoryName;
                    values[3] = item.CategoryDescription;
                 
                    dataTable.Rows.Add(values);
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add(dataTable, "Data");
                    worksheet.Columns().AdjustToContents();
                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        FileContents = stream.ToArray();
                    }
                }

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ItemCategory.xlsx");
            }
            else
            {
                return null;
            }
        }

        [HttpPost]
        public async Task<IActionResult> ItemCategoryUploadExcel(IFormFile files)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (files != null)
                {
                    var expectedColumns = new List<string> { "Category Name", "Make this as Sub Category", "Parent Category", "Description"};
                    var actualColumns = new List<string>();

                    IWorkbook workbook;
                    var supportedTypes = new[] { "xls", "xlsx" };
                    var fileExt = Path.GetExtension(files.FileName);
                    fileExt = fileExt.Replace(".", "");
                    if (!supportedTypes.Contains(fileExt))
                    {
                        return Json(new { StatusCode = 400, Message = "Please Select valid file." });
                    }
                    else
                    {
                        if (fileExt.Equals("-xls"))
                        {
                            workbook = new HSSFWorkbook(files.OpenReadStream(), true);
                        }
                        else
                        {
                            workbook = new XSSFWorkbook(files.OpenReadStream());
                        }

                        ISheet sheet = workbook.GetSheetAt(0);

                        try
                        {
                            IRow HeaderRow = sheet.GetRow(0);
                            var headerNames = new Dictionary<string, int>();

                            // Extract column names and store their index positions
                            for (int col = 0; col < HeaderRow.Cells.Count; col++)
                            {
                                string headerName = HeaderRow.GetCell(col).ToString();
                                headerNames[headerName] = col;
                                actualColumns.Add(headerName.Trim());
                            }

                            // Validate columns and get the differences
                            var columnValidationResult = ValidateColumnNames(expectedColumns, actualColumns);

                            if (!string.IsNullOrEmpty(columnValidationResult))
                            {
                                response.Code = (int)HttpStatusCode.InternalServerError;
                                response.Message = columnValidationResult; //"Column names in the Excel file do not match the expected columns.";
                                return Json(response);
                            }

                            List<ItemCategoryExcelViewModel> list = new List<ItemCategoryExcelViewModel>();
                            
                            for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                            {
                                IRow row = sheet.GetRow(rowNo);
                                list.Add(new ItemCategoryExcelViewModel
                                {
                                    CategoryName = row.GetCell(headerNames["Category Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Category Name"])) : null,
                                    IsSubCategory = row.GetCell(headerNames["Make this as Sub Category"]) != null ? Convert.ToString(row.GetCell(headerNames["Make this as Sub Category"])) : null,
                                    ParentCategoryName = row.GetCell(headerNames["Parent Category"]) != null ? Convert.ToString(row.GetCell(headerNames["Parent Category"])) : null,
                                    Description = row.GetCell(headerNames["Description"]) != null ? Convert.ToString(row.GetCell(headerNames["Description"])) : null,
                                   
                                });

                            }

                            if (list.Count() > 0)
                            {

                                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                                string requestBody = JsonConvert.SerializeObject(list, Formatting.Indented);
                                response = await _apiHelper.PostAsync("ItemCategory/ImportExcelSave", requestBody, tokenValue);
                                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                                {
                                    return Json(response);
                                }
                                else
                                {
                                    return Json(response);
                                }
                            }
                            else if (true)
                            {
                                response.Code = (int)HttpStatusCode.BadRequest;
                                response.Message = "Please Insert Record";
                            }
                            return Json(response);
                        }
                        catch (Exception ex)
                        {
                            response.Code = (int)HttpStatusCode.InternalServerError;
                            response.Message = ex.Message;
                        }
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please select File";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"ItemCategory - ItemCategoryUploadExcel  {ex}");
                return Json(response);

            }
            return Json(response);
        }


        private string ValidateColumnNames(List<string> expectedColumns, List<string> actualColumns)
        {
            var missingColumns = expectedColumns.Except(actualColumns).ToList();
            var extraColumns = actualColumns.Except(expectedColumns).ToList();

            var errorMessages = new List<string>();

            if (missingColumns.Any())
            {
                errorMessages.Add($"Excel File Missing columns: {string.Join(", ", missingColumns)}");
            }

            if (extraColumns.Any())
            {
                errorMessages.Add($"Excel File Extra columns: {string.Join(", ", extraColumns)}");
            }

            return errorMessages.Any() ? string.Join(". ", errorMessages) : string.Empty;
        }
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> AllDelete(List<long> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                string requestBody = JsonConvert.SerializeObject(ids, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ItemCategory/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"ItemCategory - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCategoryHierarchy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCategory/GetCategoryHierarchyFlat", tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var flatList = JsonConvert.DeserializeObject<List<ItemCategoryFlatModel>>(response.Data.ToString());
                    return Json(flatList);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategory - GetCategoryHierarchy: {ex.Message}");
            }

            return Json(new List<ItemCategoryFlatModel>());
        }

    }
}

