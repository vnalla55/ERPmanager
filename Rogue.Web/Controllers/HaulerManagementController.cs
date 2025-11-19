using ClosedXML.Excel;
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
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class HaulerManagementController : Controller
    {
        private readonly ILogger<HaulerManagementController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public HaulerManagementController(ILogger<HaulerManagementController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the main view for the Hauler Management page, including dynamic grid columns based on user permissions.
        /// </summary>
        /// <returns>
        /// The view for the Hauler Management page. It sets up the ViewBag with a list of dynamic grid columns if available.
        /// </returns>
        /// <remarks>
        /// This action method retrieves dynamic grid view column settings from the server based on the specified grid name ("HaulerManagement") 
        /// using the authenticated user's token. It deserializes the response and populates the `ViewBag.CloumnList` with the grid columns 
        /// to be used in the view. If the response indicates an error or no data, it sets the `ViewBag.CloumnList` to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=HaulerManagement", tokenValue);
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
        /// Saves the grid column settings dynamically for the Hauler Management grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save operation. If the column list is empty, it returns a response with zero data. 
        /// If the operation is successful, it returns the response from the API call. If an error occurs, it logs the error and returns the response.
        /// </returns>
        /// <remarks>
        /// This action method processes the list of grid columns and sends them to the server for saving. It includes:
        /// - Checking if the column list is empty and returning a response with zero data if so.
        /// - Creating an <see cref="AddGirdColumn"/> object to encapsulate the grid column list and grid name.
        /// - Serializing the data to JSON and sending it to the server using a POST request.
        /// - Handling responses based on the success or failure of the API call and logging any exceptions encountered.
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
                agc.GridName = "HaulerManagement";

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
                _logger.LogError($"HaulerManagement - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column settings for the Hauler Management grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the dynamic grid column settings. If the API call is successful and returns data, it returns this data. 
        /// If there is no data or an error occurs, it returns the response with appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This action method fetches the grid column settings for the Hauler Management grid from the server. It performs the following actions:
        /// - Retrieves the authentication token from the claims.
        /// - Sends a GET request to the API to fetch the dynamic grid column settings for the specified grid.
        /// - Returns the response as JSON if the API call is successful. 
        /// - Returns the response as JSON if the API call fails or if no data is available.
        /// - Logs any exceptions encountered during the process.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=HaulerManagement", tokenValue);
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
                _logger.LogError($"HaulerManagement - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of haulers based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters including pagination, sorting, and filtering information.</param>
        /// <param name="SearchText">The search text used to filter the hauler list.</param>
        /// <returns>
        /// A JSON result containing the list of haulers and the total count of records. If the API call is successful, it returns a DataSourceResult with the hauler data and total count. 
        /// If the API call fails or no data is available, it returns false.
        /// </returns>
        /// <remarks>
        /// This action method performs the following:
        /// - Creates a search request model with the provided search text and data source request parameters.
        /// - Serializes the search request model to JSON format.
        /// - Retrieves the authentication token from the claims.
        /// - Sends a POST request to the API to get the hauler data.
        /// - Returns the hauler data as JSON if the API call is successful, including pagination and total count.
        /// - Returns false if the API call fails or if no data is available.
        /// - Logs any exceptions encountered during the process.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllHauler([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("HaulerManagement/GetAllHauler", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    HaulerViewModelData objDataResponse = JsonConvert.DeserializeObject<HaulerViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"HaulerManagement - GetAllHauler  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the partial view for adding a new hauler management entry.
        /// </summary>
        /// <returns>
        /// A partial view containing an empty <see cref="HaulerViewModel"/> for adding a new hauler. 
        /// In case of an exception, the partial view is still returned with an empty <see cref="HaulerViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This action method initializes a new instance of <see cref="HaulerViewModel"/> and returns it to the partial view for adding hauler management details.
        /// If an exception occurs during this process, it logs the error and returns the partial view with a new, empty <see cref="HaulerViewModel"/>.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public IActionResult Add()
        {
            try
            {
                HaulerViewModel haulerManagementViewModel = new HaulerViewModel();
                return PartialView("_AddHaulerManagement", haulerManagementViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"HaulerManagement - Add  {ex.Message}");
                return PartialView("_AddHaulerManagement", new HaulerViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a hauler management entry based on the provided <see cref="HaulerViewModel"/>.
        /// </summary>
        /// <param name="request">The <see cref="HaulerViewModel"/> object containing the hauler details to be saved or updated.</param>
        /// <returns>
        /// A JSON response containing the result of the save or update operation. 
        /// If the operation is successful and data is returned, it is included in the response. 
        /// In case of an error, an appropriate error response is returned.
        /// </returns>
        /// <remarks>
        /// This method serializes the <see cref="HaulerViewModel"/> into JSON and sends it to the "HaulerManagement/Save" endpoint via a POST request.
        /// It uses the user's token for authentication. 
        /// If an exception occurs, it logs the error and returns an internal server error response with the exception message.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(HaulerViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("HaulerManagement/Save", requestBody, tokenValue);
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

                _logger.LogError($"HaulerManagement - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of a specific hauler for editing based on the provided hauler ID.
        /// </summary>
        /// <param name="Id">The ID of the hauler to be edited.</param>
        /// <returns>
        /// A PartialView containing the hauler details to be edited. If the hauler is found, it is populated with the retrieved data.
        /// If the hauler is not found or an error occurs, a new <see cref="HaulerViewModel"/> is returned to the view.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "HaulerManagement/Edit" endpoint with the hauler ID to retrieve the hauler details.
        /// It uses the user's token for authentication. 
        /// In case of an exception, it logs the error and returns an internal server error response with the exception message.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("HaulerManagement/Edit?haulerId=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    HaulerViewModel haulerManagementViewModel = JsonConvert.DeserializeObject<HaulerViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddHaulerManagement", haulerManagementViewModel);
                }
                return PartialView("_AddHaulerManagement", new HaulerViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"HaulerManagement - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves the details of a specific hauler for viewing based on the provided hauler ID.
        /// </summary>
        /// <param name="Id">The ID of the hauler to be viewed.</param>
        /// <returns>
        /// A PartialView containing the hauler details to be viewed. If the hauler is found, it is populated with the retrieved data.
        /// If the hauler is not found or an error occurs, a new <see cref="HaulerViewModel"/> is returned to the view.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "HaulerManagement/Edit" endpoint with the hauler ID to retrieve the hauler details.
        /// It uses the user's token for authentication.
        /// In case of an exception, it logs the error and returns an internal server error response with the exception message.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("HaulerManagement/Edit?haulerId=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    HaulerViewModel haulerManagementViewModel = JsonConvert.DeserializeObject<HaulerViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_DetailHaulerManagement", haulerManagementViewModel);
                }
                return PartialView("_DetailHaulerManagement", new HaulerViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"HaulerManagement - DetailView  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes a hauler based on the provided hauler ID.
        /// </summary>
        /// <param name="Id">The ID of the hauler to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation. If the hauler is successfully deleted, the response will contain
        /// status information indicating success. If the hauler cannot be deleted or an error occurs, the response will contain relevant error details.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the "HaulerManagement/Delete" endpoint with the hauler ID to perform the deletion.
        /// It uses the user's token for authentication.
        /// In case of an exception, it logs the error and returns an internal server error response with the exception message.
        /// </remarks
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("HaulerManagement/Delete?haulerId=" + Id, tokenValue);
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

                _logger.LogError($"HaulerManagement - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of hauler names for use in dropdown filters.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of hauler names as <see cref="SelectListItem"/> objects. If the hauler names are successfully retrieved, 
        /// the response will include this list. If there is an issue retrieving the data or an error occurs, the response will contain error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "Common/GetAllHaulerName" endpoint to fetch the list of hauler names.
        /// It uses the user's token for authentication. In case of an exception, it logs the error and returns an internal server error response with the exception message.
        /// </remarks>
        public async Task<IActionResult> HaulerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllHaulerName", tokenValue);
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
                _logger.LogError($"HaulerManagement - HaulerNameFilter  {ex.Message}");
                return Json(response);
            }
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

            string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            response = await _apiHelper.PostAsync("HaulerManagement/GetAllHauler", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                HaulerViewModelData objDataResponse = JsonConvert.DeserializeObject<HaulerViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Hauler Name", typeof(string));
                dataTable.Columns.Add("Date Added", typeof(string));
              
                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[2];
                    values[0] = item.HaulerName;
                    values[1] = item.CreatedDate.ToString("MM-dd-yyyy");
                   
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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Hauler.xlsx");
            }
            else
            {
                return null;
            }
        }
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> AllDelete(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                string requestBody = JsonConvert.SerializeObject(ids, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("HaulerManagement/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"HaulerManagement - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

    }
}
