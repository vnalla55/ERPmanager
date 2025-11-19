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
    public class AccountDetailTypeController : Controller
    {
        private readonly ILogger<AccountDetailTypeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public AccountDetailTypeController(ILogger<AccountDetailTypeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the current controller, with grid view columns dynamically loaded based on the specified grid name.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> that renders the index view, setting the <see cref="ViewBag.CloumnList"/>with grid view columns if the data retrieval is successful.
        /// <br/>If the data retrieval fails, <see cref="ViewBag.CloumnList"/> is set to <c>null</c>.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AccountDetailType", tokenValue);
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
        /// Saves the dynamically defined grid columns for a specific grid type ("AccountDetailType").
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved.</param>
        /// <returns>
        /// A JSON result containing the status of the save operation. 
        /// <br/>If the <paramref name="columnList"/> is empty, returns a response with a data value of 0.
        /// <br/>If the save operation is successful, returns the response from the API call.
        /// <br/>If the save operation fails or an exception occurs, returns the response from the API call.
        /// </returns>
        /// <remarks>
        /// The method serializes the column list into JSON and sends it to an API endpoint for saving.
        /// Requires a valid user token obtained from the claims in the current user’s identity.
        /// Logs any exceptions encountered during the process.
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
                    GridName = "AccountDetailType"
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
                _logger.LogError($"AccountDetailType - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamically defined grid columns for a specific grid type ("AccountDetailType").
        /// </summary>
        /// <returns>
        /// A JSON result containing the dynamic grid columns or an error message. 
        /// <br/>If the API call is successful and data is returned, it returns the response data.
        /// <br/>If the API call fails or no data is returned, it returns the response from the API call.
        /// <br/>If an exception occurs, it logs the exception and returns the response from the API call.
        /// </returns>
        /// <remarks>
        /// The method sends a GET request to an API endpoint to fetch the grid column configuration.
        /// Requires a valid user token obtained from the claims in the current user’s identity.
        /// Logs any exceptions encountered during the process.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AccountDetailType", tokenValue);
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
                _logger.LogError($"AccountDetailType - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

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

                response = await _apiHelper.PostAsync("AccountDetailType/GetAllAccountDetailType", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AccountDetailTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<AccountDetailTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"AccountDetailType - GetAllAccountType  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new account type or preparing to update an existing one.
        /// </summary>
        /// <returns>
        /// A partial view for adding or updating an account type. 
        /// <br/>If the API call to retrieve data is successful and data is returned, it populates the view model with the data and sets flags to indicate that the view is not read-only and that the action is "Add".
        /// <br/>If the API call fails or no data is returned, it still renders the partial view with a new, empty view model and sets the view as not read-only.
        /// <br/>If an exception occurs, it logs the exception and renders the partial view with a new, empty view model.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to an API endpoint to fetch the details required for adding or updating an account type.
        /// Requires a valid user token obtained from the claims in the current user’s identity.
        /// Logs any exceptions encountered during the process.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddAccountType()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AccountDetailType/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AccountDetailTypeViewModel accountDetailTypeViewModel = JsonConvert.DeserializeObject<AccountDetailTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return PartialView("_AddAccount", accountDetailTypeViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddAccount", new AccountDetailTypeViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailType - AddAccountType  {ex.Message}");
                return PartialView("_AddAccount", new AccountDetailTypeViewModel());
            }
        }

        /// <summary>
        /// Saves or updates an account detail type based on the provided view model.
        /// </summary>
        /// <param name="request">The <see cref="AccountDetailTypeViewModel"/> view model containing the account detail type information to be saved or updated.</param>
        /// <returns>
        /// A JSON result containing the API response.
        /// <br/>If the API call to save or update the account detail type is successful and data is returned, the response is returned as JSON.
        /// <br/>If the API call is not successful, the response is still returned as JSON.
        /// <br/>In case of an exception, the response is set to an internal server error with the exception message, and the exception is logged.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided view model to a JSON request body and sends it to an API endpoint to save or update the account detail type.
        /// Requires a valid user token obtained from the claims in the current user’s identity.
        /// Logs any exceptions encountered during the process.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(AccountDetailTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("AccountDetailType/Save", requestBody, tokenValue);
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

                _logger.LogError($"AccountDetailType - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of an account type for editing based on the provided account type ID.
        /// </summary>
        /// <param name="accounttypeId">The ID of the account type to be edited.</param>
        /// <returns>
        /// A partial view containing the details of the account type for editing. 
        /// <br/>If the API call to retrieve the account type details is successful and data is returned, the partial view is populated with the data.
        /// <br/>If the API call fails or no data is found, the partial view is returned with an empty view model.
        /// <br/>In case of an exception, the response is set to an internal server error with the exception message, and the exception is logged.
        /// </returns>
        /// <remarks>
        /// This method sends a request to an API endpoint to retrieve the details of an account type based on the provided ID.
        /// The account type details are then deserialized and passed to the partial view for editing.
        /// If an exception occurs, it logs the error and returns a JSON result with the exception message.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string accounttypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AccountDetailType/Edit?accountDetailTypeId=" + accounttypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AccountDetailTypeViewModel accountDetailTypeViewModel = JsonConvert.DeserializeObject<AccountDetailTypeViewModel>(response.Data.ToString());
                    return PartialView("_AddAccount", accountDetailTypeViewModel);
                }
                return PartialView("_AddAccount", new AccountDetailTypeViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"AccountDetailType - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an account detail type based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the account detail type to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the delete operation.
        /// <br/>If the API call to delete the account detail type is successful, it returns a JSON response with the result.
        /// <br/>If the API call fails or no data is found, it returns a JSON response with the failure details.
        /// <br/>In case of an exception, the response is set to an internal server error with the exception message, and the exception is logged.
        /// </returns>
        /// <remarks>
        /// This method sends a request to an API endpoint to delete an account detail type based on the provided ID.
        /// If the deletion is successful, the result is returned as a JSON response.
        /// If an exception occurs, it logs the error and returns a JSON result with the exception message.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("AccountDetailType/Delete?accountDetailTypeId=" + Id, tokenValue);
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

                _logger.LogError($"AccountDetailType - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of account types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of account types as select list items.
        /// <br/>If the API call is successful and data is available, it returns a JSON response with the list of account types.
        /// <br/>If the API call fails or no data is found, it returns a JSON response with the failure details.
        /// <br/>In case of an exception, the response is set to an internal server error with the exception message, and the exception is logged.
        /// </returns>
        /// <remarks>
        /// This method sends a request to an API endpoint to get a list of account types suitable for use in dropdown filters.
        /// If the retrieval is successful, the list is returned as a JSON response.
        /// If an exception occurs, it logs the error and returns a JSON result with the exception message.
        /// </remarks>
        public async Task<IActionResult> AccountTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AccountDetailType/AccountTypeFilter", tokenValue);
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
                _logger.LogError($"AccountDetailType - AccountTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of account detail types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of account detail types as select list items.
        /// <br/>If the API call is successful and data is available, it returns a JSON response with the list of account detail types.
        /// <br/>If the API call fails or no data is found, it returns a JSON response with the failure details.
        /// <br/>In case of an exception, the response is set to an internal server error with the exception message, and the exception is logged.
        /// </returns>
        /// <remarks>
        /// This method sends a request to an API endpoint to get a list of all account detail types.
        /// If the retrieval is successful, the list is returned as a JSON response.
        /// If an exception occurs, it logs the error and returns a JSON result with the exception message.
        /// </remarks>
        public async Task<IActionResult> AccountDetailTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllAccountDetailType", tokenValue);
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
                _logger.LogError($"AccountDetailType - AccountTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of GL types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of GL types as select list items.
        /// <br/>If the retrieval is successful, it returns a JSON response with the list of GL types.
        /// <br/>If an exception occurs, it returns a JSON result with the internal server error details and the exception message.
        /// </returns>
        /// <remarks>
        /// This method uses the `CommonHelper.GetEnumLists<IncomeExpenseEnum>` to get a list of GL types, which are then returned as a JSON response.
        /// If an exception occurs during the process, it logs the error and returns a JSON result with the exception message.
        /// </remarks>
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
                _logger.LogError($"AccountDetailType - GLTypeFilter  {ex.Message}");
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

            response = await _apiHelper.PostAsync("AccountDetailType/GetAllAccountDetailType", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                AccountDetailTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<AccountDetailTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Account Detail Type", typeof(string));
                dataTable.Columns.Add("Account Type", typeof(string));
                dataTable.Columns.Add("GL Type", typeof(string));


                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[3];
                    values[0] = item.AccountDetailTypeName;
                    values[1] = item.AccountTypeName;
                    values[2] = item.IncomeTypeOrExpenseType;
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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AccountDetailType.xlsx");
            }
            else
            {
                return null;
            }
        }
    }
}
