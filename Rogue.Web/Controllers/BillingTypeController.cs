using ClosedXML.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Helper;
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
    public class BillingTypeController : Controller
    {
        private readonly ILogger<BillingTypeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public BillingTypeController(ILogger<BillingTypeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the view for managing billing types with dynamic grid columns.
        /// </summary>
        /// <returns>
        /// A view displaying the billing types with dynamically retrieved grid columns.
        /// If the operation is successful, the view will be populated with the grid columns for "BillingType".
        /// If the response code is not OK or the data is null, the view will be provided with no grid column data.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch the grid view column configuration from the "Common/GetGridViewColumnDynamic" API endpoint,
        /// specifically for the grid name "BillingType".
        /// In case of an issue with the API request, the method sets the ViewBag property "CloumnList" to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BillingType", tokenValue);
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
        /// Saves or updates the grid column configuration for the "BillingType" grid.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the operation.
        /// If the column list is empty, the response data is set to 0.
        /// If the operation is successful, the response contains the API response.
        /// If the operation fails, the response contains the API response with failure details.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the "Common/SaveGridColumn" API endpoint with the grid column data.
        /// The grid name is specified as "BillingType".
        /// In case of an exception, the method logs the error and returns a JSON response indicating the failure.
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
                agc.GridName = "BillingType";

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
                _logger.LogError($"BillingType - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the "BillingType" grid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the grid column configuration.
        /// If the operation fails, the response contains the API response with failure details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "Common/GetGridViewColumnDynamic" API endpoint with the grid name specified as "BillingType".
        /// In case of an exception, the method logs the error and returns a JSON response indicating the failure.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BillingType", tokenValue);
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
                _logger.LogError($"BillingType - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of field ticket billing types based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request model used for pagination and sorting.</param>
        /// <param name="SearchText">The text used for filtering the results.</param>
        /// <returns>
        /// A JSON response containing the filtered list of field ticket billing types and total count.
        /// If the operation fails or there is an error, the response contains the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the "FieldTicketBillingType/GetAllFieldTicketBillingType" API endpoint with a serialized search request model.
        /// The search text is trimmed and used to filter the results. In case of an exception, the method logs the error and returns a JSON response indicating the failure.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllFieldTicketBillingTypes([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("FieldTicketBillingType/GetAllFieldTicketBillingType", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    FieldTicketBillingTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<FieldTicketBillingTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"BillingType - GetAllFieldTicketBillingTypes  {ex.Message}");
                return Json(response);
            }

        }

        //public IActionResult AddFieldTicketBillingTypes()
        //{
        //    ViewBag.IsViewOnly = false;
        //    return View(new FieldTicketBillingTypeViewModel());
        //}
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddFieldTicketBillingTypes()
        {
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            response = await _apiHelper.GetAsync("FieldTicketBillingType/Add", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                FieldTicketBillingTypeViewModel jobClassTypeViewModel = JsonConvert.DeserializeObject<FieldTicketBillingTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                return View(jobClassTypeViewModel);
            }
            else
            {
                return View(new FieldTicketBillingTypeViewModel());
            }

        }

        /// <summary>
        /// Saves or updates a field ticket billing type.
        /// </summary>
        /// <param name="request">
        /// A <see cref="FieldTicketBillingTypeViewModel"/> object containing the data to be saved or updated.
        /// </param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation.
        /// If the operation is successful, the response will contain the relevant data.
        /// If the operation fails, an error message will be included in the response.
        /// </returns>
        /// <remarks>
        /// This method serializes the <paramref name="request"/> object to a JSON string and sends it as a POST request to the "FieldTicketBillingType/Save" API endpoint.
        /// The method retrieves the authentication token from the current user's claims and includes it in the API request.
        /// If the API response is successful and contains data, it returns the response as JSON. Otherwise, it logs the error and returns the response with an internal server error code.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(FieldTicketBillingTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("FieldTicketBillingType/Save", requestBody, tokenValue);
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

                _logger.LogError($"BillingType - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Edits an existing field ticket billing type.
        /// </summary>
        /// <param name="billingid">
        /// The unique identifier of the field ticket billing type to be edited.
        /// </param>
        /// <returns>
        /// If the operation is successful, returns a view populated with the data of the field ticket billing type to be edited.
        /// If the operation fails, logs the error and returns a JSON response with an internal server error code.
        /// </returns>
        /// <remarks>
        /// This method retrieves the field ticket billing type data from the API by sending a GET request to the "FieldTicketBillingType/Edit" endpoint with the provided <paramref name="billingid"/>.
        /// The method retrieves the authentication token from the current user's claims and includes it in the API request.
        /// If the API response is successful and contains data, the method deserializes the data into a <see cref="FieldTicketBillingTypeViewModel"/> object and returns the "AddFieldTicketBillingTypes" view populated with this data.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string billingid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("FieldTicketBillingType/Edit?fieldTicketBillingTypeId=" + billingid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    FieldTicketBillingTypeViewModel fieldTicketBillingTypeViewModel = JsonConvert.DeserializeObject<FieldTicketBillingTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("AddFieldTicketBillingTypes", fieldTicketBillingTypeViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"BillingType - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Renders the detail view of a specified field ticket billing type.
        /// </summary>
        /// <param name="billingid">The ID of the billing type to view.</param>
        /// <returns>Returns the detail view of the specified field ticket billing type.</returns>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string billingid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("FieldTicketBillingType/Edit?fieldTicketBillingTypeId=" + billingid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    FieldTicketBillingTypeViewModel fieldTicketBillingTypeViewModel = JsonConvert.DeserializeObject<FieldTicketBillingTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(fieldTicketBillingTypeViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"BillingType - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a specified billing type.
        /// </summary>
        /// <param name="BillingTypeId">
        /// A string representing the ID of the billing type to be deleted.
        /// </param>
        /// <returns>
        /// A JSON response indicating the success or failure of the delete operation.
        /// If the operation is successful, the response will contain the relevant data.
        /// If the operation fails, an internal server error code and message will be included in the response.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the "FieldTicketBillingType/Delete" API endpoint with the specified billing type ID.
        /// The authentication token is retrieved from the current user's claims and included in the API request.
        /// If the API response is successful and contains data, the method returns the response as JSON. Otherwise, it logs the error and returns the response with an internal server error code.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> DeleteBillingType(string BillingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("FieldTicketBillingType/Delete?fieldTicketBillingTypeId=" + BillingTypeId, tokenValue);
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
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobClassTypes - DeleteJobClassTypes  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of billing type name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of billing type names as select list items.
        /// If the operation is successful, the response will include the billing type names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of billing type names from the "FieldTicketBillingType/BillingTypeNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> BillingTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("FieldTicketBillingType/BillingTypeNameFilter", tokenValue);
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
                _logger.LogError($"BillingType - BillingTypeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of billing type code name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of billing type code names as select list items.
        /// If the operation is successful, the response will include the billing type code names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of billing type code names from the "FieldTicketBillingType/BillingTypeCodeNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> BillingTypeCodeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("FieldTicketBillingType/BillingTypeCodeNameFilter", tokenValue);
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
                _logger.LogError($"BillingType - BillingTypeCodeNameFilter  {ex.Message}");
                return Json(response);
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
                response = await _apiHelper.PostAsync("FieldTicketBillingType/AllDelete", requestBody, tokenValue);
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

            response = await _apiHelper.PostAsync("FieldTicketBillingType/GetAllFieldTicketBillingType", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                FieldTicketBillingTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<FieldTicketBillingTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Billing Type Name", typeof(string));
                dataTable.Columns.Add("Code Name", typeof(string));
                dataTable.Columns.Add("Branches Name", typeof(string));
                dataTable.Columns.Add("Date Added", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[4];
                    values[0] = item.BillingTypeName;
                    values[1] = item.CodeName;
                    values[2] = item.BranchesName.Replace("@","");
                    values[3] = item.CreatedDate.ToString("MM-dd-yyyy");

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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BillingTypes.xlsx");
            }
            else
            {
                return null;
            }
        }
    }
}
