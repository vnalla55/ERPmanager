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
    public class AccountTypeController : Controller
    {
        private readonly ILogger<AccountTypeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public AccountTypeController(ILogger<AccountTypeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves and displays the grid view columns for the "AccountType" grid.
        /// </summary>
        /// <returns>
        /// The view containing the grid view columns for the "AccountType" grid.
        /// <br/>If the retrieval is successful, the view will be populated with the grid columns information.
        /// <br/>If no data is found or an error occurs, the view will be populated with null for the column list.
        /// </returns>
        /// <remarks>
        /// This method validates the user's permission to view the page. It uses the `GetTokenFromClaims` method to retrieve the user's token and sends a request to get grid view column data for "AccountType".
        /// The response is deserialized into a list of `GridViewColumnDynamicViewModel` and assigned to the `ViewBag.CloumnList` for use in the view.
        /// If no data is found or if there's an error in retrieving the data, `ViewBag.CloumnList` is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AccountType", tokenValue);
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
        /// Saves the grid column configurations for the "AccountType" grid.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved.</param>
        /// <returns>
        /// A JSON result containing the API response.
        /// <br/>If the column list is empty, a response with a data value of 0 is returned.
        /// <br/>If the API call is successful, the response from the API is returned.
        /// <br/>If the API call fails, the response from the API is returned.
        /// </returns>
        /// <remarks>
        /// This method validates if the `columnList` is empty and returns an appropriate response if so.
        /// It creates an `AddGirdColumn` object with the provided columns and the grid name "AccountType".
        /// The method serializes this object into JSON and sends it to the API endpoint `Common/SaveGridColumn` using a POST request.
        /// It includes the user's token for authentication.
        /// If an exception occurs during this process, it logs the error and returns the API response.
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

                AddGirdColumn agc = new AddGirdColumn
                {
                    GridColumn = columnList,
                    GridName = "AccountType"
                };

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
                _logger.LogError($"AccountType - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configurations for the "AccountType" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the API response.
        /// <br/>If the API call is successful and data is available, it returns the response with the data.
        /// <br/>If the API call fails or no data is available, it returns the response as is.
        /// </returns>
        /// <remarks>
        /// This method retrieves the user's token from the claims, then sends a GET request to the API endpoint `Common/GetGridViewColumnDynamic` with the grid name "AccountType".
        /// It checks the response status and data. If the response code is 200 (OK) and data is not null, it returns the JSON representation of the response.
        /// If an exception occurs during this process, it logs the error and returns the JSON representation of the response.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AccountType", tokenValue);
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
                _logger.LogError($"AccountType - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of account types based on the specified search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters used for pagination and sorting.</param>
        /// <param name="SearchText">The search text used to filter the account types.</param>
        /// <returns>
        /// A JSON result containing the data source result with the list of account types and the total count.
        /// <br/>If the API call is successful and data is available, it returns the data source result with the list of account types and total count.
        /// <br/>If the API call fails or no data is available, it returns `false`.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the search text and data source request parameters, serializes it to JSON, and sends it to the API endpoint `AccountType/GetAllAccountType`.
        /// It checks the response status and data. If the response code is 200 (OK) and data is available, it deserializes the response data into `AccountTypeViewModelData` and returns a `DataSourceResult` with the data and total count.
        /// If an exception occurs during this process, it logs the error and returns the JSON representation of the response with an internal server error code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllAccountType([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("AccountType/GetAllAccountType", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AccountTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<AccountTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"AccountType - GetAllAccountType  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of child account types based on the specified parent account type ID and data source request parameters.
        /// </summary>
        /// <param name="accountTypeId">The ID of the parent account type for which to retrieve child account types.</param>
        /// <param name="request">The data source request parameters used for pagination and sorting.</param>
        /// <returns>
        /// A JSON result containing the data source result with the list of child account types and the total count.
        /// <br/>If the API call is successful and data is available, it returns the data source result with the list of child account types and total count.
        /// <br/>If the API call fails or no data is available, it returns `false`.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the parent account type ID and data source request parameters, serializes it to JSON, and sends it to the API endpoint `AccountType/GetAllChildAccountType`.
        /// It checks the response status and data. If the response code is 200 (OK) and data is available, it deserializes the response data into `AccountTypeViewModelData` and returns a `DataSourceResult` with the data and total count.
        /// If an exception occurs during this process, it logs the error and returns the JSON representation of the response with an internal server error code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllChildAccountType(Guid accountTypeId, [DataSourceRequest] DataSourceRequest request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    Id = accountTypeId,
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("AccountType/GetAllChildAccountType", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AccountTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<AccountTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"AccountType - GetAllChildAccountType  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the data required to add a new account type and returns the partial view for adding an account type.
        /// </summary>
        /// <returns>
        /// A partial view containing the form for adding a new account type.
        /// <br/>If the API call is successful and data is returned, it returns the partial view with the populated `AccountTypeViewModel`.
        /// <br/>If the API call fails or no data is returned, it still returns the partial view with an empty `AccountTypeViewModel`.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint `AccountType/Add` to retrieve data for adding a new account type.
        /// It uses the token from the claims to authenticate the request. If the response code is 200 (OK) and data is available, it deserializes the data into an `AccountTypeViewModel` and returns the partial view with this model.
        /// If the response is not successful or no data is returned, it returns a partial view with a new instance of `AccountTypeViewModel`.
        /// The `FillIncomeExpenseDdl` method is called to populate dropdown lists with income and expense data before returning the partial view.
        /// If an exception occurs, it logs the error and returns the partial view with a new instance of `AccountTypeViewModel`.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddAccountType()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AccountType/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AccountTypeViewModel accountTypeViewModel = JsonConvert.DeserializeObject<AccountTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    FillIncomeExpenseDdl();
                    return PartialView("_AddAccount", accountTypeViewModel);
                }
                else
                {
                    FillIncomeExpenseDdl();
                    return PartialView("_AddAccount", new AccountTypeViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountType - AddAccountType  {ex.Message}");
                return PartialView("_AddAccount", new AccountTypeViewModel());
            }
        }

        /// <summary>
        /// Saves or updates an account type based on the provided model.
        /// </summary>
        /// <param name="request">The <see cref="AccountTypeViewModel"/> account type view model containing data to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the save or update operation.
        /// <br/>If the operation is successful and data is returned, it returns a JSON response with the status.
        /// <br/>If the operation is unsuccessful or no data is returned, it still returns a JSON response with the status.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided `AccountTypeViewModel` into a JSON string and sends it to the API endpoint `AccountType/Save` for processing.
        /// It uses the token from the claims to authenticate the request. If the API call is successful with a 200 (OK) status code and data, the response is returned as JSON.
        /// If the response is not successful or no data is returned, it still returns the response as JSON.
        /// If an exception occurs during the process, it logs the error and sets the response code to 500 (Internal Server Error) with the exception message.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(AccountTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("AccountType/Save", requestBody, tokenValue);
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

                _logger.LogError($"AccountType - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of an account type for editing based on the provided ID.
        /// </summary>
        /// <param name="accounttypeId">The ID of the account type to be edited.</param>
        /// <returns>
        /// A partial view with the details of the account type for editing.
        /// <br/>If the API call is successful and data is returned, it returns a partial view populated with the `AccountTypeViewModel` data.
        /// <br/>If the API call is unsuccessful or no data is returned, it returns a partial view with a new `AccountTypeViewModel` instance.
        /// </returns>
        /// <remarks>
        /// This method uses the token from the claims to authenticate the request to the API endpoint `AccountType/Edit` with the provided `accounttypeId`.
        /// If the response is successful with a 200 (OK) status code and data, the data is deserialized into an `AccountTypeViewModel` and passed to the partial view `_AddAccount`.
        /// If the response is not successful or no data is returned, a new `AccountTypeViewModel` is passed to the partial view.
        /// If an exception occurs during the process, the error is logged and the response is set to 500 (Internal Server Error) with the exception message.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string accounttypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AccountType/Edit?accountTypeId=" + accounttypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AccountTypeViewModel accountTypeViewModel = JsonConvert.DeserializeObject<AccountTypeViewModel>(response.Data.ToString());
                    FillIncomeExpenseDdl();
                    return PartialView("_AddAccount", accountTypeViewModel);
                }
                return PartialView("_AddAccount", new AccountTypeViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"AccountType - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an account type based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the account type to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation.
        /// <br/>If the API call is successful with a 200 (OK) status code and data, it returns a JSON object with the response data.
        /// <br/>If the API call is unsuccessful or no data is returned, it returns a JSON object with the response data indicating the failure.
        /// </returns>
        /// <remarks>
        /// This method uses the token from the claims to authenticate the request to the API endpoint `AccountType/Delete` with the provided `Id`.
        /// If the response is successful with a 200 (OK) status code and data, the method returns the JSON response received from the API.
        /// If the response is not successful or no data is returned, the method still returns the JSON response received from the API.
        /// If an exception occurs during the process, the error is logged, and the response is set to 500 (Internal Server Error) with the exception message.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("AccountType/Delete?accountTypeId=" + Id, tokenValue);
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
                _logger.LogError($"AccountType - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Populates the `ViewBag` with a list of `SelectListItem` objects representing income and expense types.
        /// </summary>
        /// <remarks>
        /// This method retrieves a list of `SelectListItem` objects from the `CommonHelper.GetEnumLists<IncomeExpenseEnum>()` method.
        /// It then assigns this list to the `ViewBag.IncomeExpenseList` property.
        /// The `ViewBag.IncomeExpenseList` property can be used in the view to populate dropdown lists or other UI elements related to income and expense types.
        /// </remarks>
        public void FillIncomeExpenseDdl()
        {
            List<SelectListItem> selectListItems = Common.CommonHelper.GetEnumLists<IncomeExpenseEnum>();
            ViewBag.IncomeExpenseList = selectListItems;
        }

        /// <summary>
        /// Retrieves a list of parent account types for filtering purposes.
        /// </summary>
        /// <remarks>
        /// This method makes an API call to fetch parent account types. It uses the `_apiHelper.GetAsync` method to send a request to the endpoint `Common/GetAllParentAccountType`.
        /// The response is expected to be a JSON-serialized list of `SelectListItem` objects. If the API call is successful and data is returned, it deserializes the data and returns it as a JSON response.
        /// In case of an error, the method logs the exception and returns an error response with a status code of `InternalServerError`.
        /// </remarks>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects if the API call is successful; otherwise, an error response.
        /// </returns>
        public async Task<IActionResult> AccountTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllParentAccountType", tokenValue);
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
                _logger.LogError($"AccountType - AccountTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of GL types based on the `IncomeExpenseEnum` enum.
        /// </summary>
        /// <remarks>
        /// This method uses the `Common.CommonHelper.GetEnumLists<IncomeExpenseEnum>` to obtain a list of `SelectListItem` objects representing the different values of the `IncomeExpenseEnum` enumeration.
        /// It returns the list as a JSON result. In case of an error, the method logs the exception and returns an error response with a status code of `InternalServerError`.
        /// </remarks>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing the GL types derived from the `IncomeExpenseEnum` enumeration.
        /// </returns>
        public async Task<IActionResult> GLTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> selectListItems = Common.CommonHelper.GetEnumLists<IncomeExpenseEnum>();
                return Json(selectListItems);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"AccountType - GLTypeFilter  {ex.Message}");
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

            response = await _apiHelper.PostAsync("AccountType/GetAllAccountType", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                AccountTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<AccountTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Account Type", typeof(string));
                dataTable.Columns.Add("GL Type", typeof(string));
              

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[2];
                    values[0] = item.AccountTypeName;
                    values[1] = item.IncomeTypeOrExpense;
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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AccountTypes.xlsx");
            }
            else
            {
                return null;
            }
        }

    }
}
