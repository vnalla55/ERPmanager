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
using Rogue.Common.DBModels;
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
    public class EquipmentGLCodeController : Controller
    {
        private readonly ILogger<EquipmentGLCodeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public EquipmentGLCodeController(ILogger<EquipmentGLCodeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the GL Codes grid with dynamic columns.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that renders the index view.
        /// </returns>
        /// <remarks>
        /// This method retrieves the configuration for grid columns from the API endpoint "Common/GetGridViewColumnDynamic".
        /// It uses the grid name "GLCodes" to get the column configuration. If the API call is successful and returns data,
        /// the method deserializes the response into a list of <see cref="GridViewColumnDynamicViewModel"/> and assigns it to
        /// the <see cref="ViewBag.CloumnList"/> property for use in the view. If the response is unsuccessful or contains no data,
        /// the <see cref="ViewBag.CloumnList"/> is set to null.
        /// The method also requires the user to have the "View" permission.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation = "No")
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=GLCodes", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            TempData["IsListLocation"] = isListlocation;
            return View();
        }

        /// <summary>
        /// Saves the dynamic grid column configuration for the GL Codes grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> indicating the success or failure of the operation. If the <paramref name="columnList"/> is empty, 
        /// the response data is set to 0. Otherwise, it returns the API response status. 
        /// </returns>
        /// <remarks>
        /// This method checks if the <paramref name="columnList"/> is empty. If it is, it returns a response with data set to 0. 
        /// If the list is not empty, it creates an instance of <see cref="AddGirdColumn"/> with the grid columns and grid name "GLCodes".
        /// It then serializes this object to JSON and sends it to the API endpoint "Common/SaveGridColumn" using a POST request.
        /// The API response is returned as JSON. In case of an exception, the error is logged, and the method returns the response object.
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
                agc.GridName = "GLCodes";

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
                _logger.LogError($"EquipmentGL - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the GL Codes grid.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the dynamic grid column configuration. If the API request is successful and data is returned,
        /// it will be included in the response. If the request is not successful or if no data is found, the response will reflect this accordingly.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the grid name "GLCodes".
        /// It includes the authentication token in the request. The response from the API is returned as JSON.
        /// In case of an exception, the error is logged, and the method returns the response object, which may contain error details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=GLCodes", tokenValue);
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
                _logger.LogError($"EquipmentGL - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all Equipment GL Codes with optional filtering and pagination.
        /// </summary>
        /// <param name="request">The <see cref="DataSourceRequest"/> object containing pagination and sorting information.</param>
        /// <param name="SearchText">An optional search term used to filter the Equipment GL Codes.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a <see cref="DataSourceResult"/> with the filtered and paginated list of Equipment GL Codes.
        /// If the API request is successful and data is returned, it will be included in the result. If the request fails or no data is found, it returns false.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model including the search text and data source request details. It then sends a POST request to the API endpoint
        /// "EquipmentGLCode/GetAllEquipmentGLCode" with the search request model serialized in the body. The response is expected to contain a list of Equipment GL Codes
        /// and the total count. In case of an exception, the error is logged, and the method returns an error response with the appropriate status code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllEquipmentGLCode([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("EquipmentGLCode/GetAllEquipmentGLCode", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EquipmentGLCodeViewModelData objDataResponse = JsonConvert.DeserializeObject<EquipmentGLCodeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"EquipmentGLCode - GetAllEquipmentGLCode  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new Equipment GL Code.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a view for adding a new Equipment GL Code.
        /// If the API request is successful and data is retrieved, the view will be populated with the <see cref="EquipmentGLCodeViewModel"/> data.
        /// If the request fails or no data is retrieved, an empty <see cref="EquipmentGLCodeViewModel"/> will be passed to the view.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "EquipmentGLCode/Add" to retrieve any necessary data for the addition process.
        /// If the API response is successful and contains data, it is deserialized into an <see cref="EquipmentGLCodeViewModel"/> and passed to the view.
        /// The view's `ViewBag.IsAddUpdateText` property is set to "Add" to indicate the purpose of the view.
        /// In case of an exception, the error is logged, and the view is returned with an empty <see cref="EquipmentGLCodeViewModel"/>.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddEquipmentGLCode(string isListlocation = "No")
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentGLCode/Add", tokenValue);
                TempData["IsListLocation"] = isListlocation;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EquipmentGLCodeViewModel accountDetailTypeViewModel = JsonConvert.DeserializeObject<EquipmentGLCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Add";
                    return View(accountDetailTypeViewModel);
                }
                else
                {
                    return View(new EquipmentGLCodeViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCode - Add  {ex.Message}");
                return View(new EquipmentGLCodeViewModel());
            }
        }

        /// <summary>
        /// Saves or updates an Equipment GL Code.
        /// </summary>
        /// <param name="request">The <see cref="EquipmentGLCodeViewModel"/> containing the details of the Equipment GL Code to be saved or updated.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> indicating the result of the save or update operation.
        /// The result will contain the <see cref="ApiResponseModel"/> with status and message information.
        /// If the operation is successful, the response code will be set to OK (200).
        /// If the operation fails, the response will include the error information.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <see cref="EquipmentGLCodeViewModel"/> into a JSON string and sends it in a POST request to the "EquipmentGLCode/Save" API endpoint.
        /// The API response is then returned as a JSON result. If the response code is OK and data is present, the response is returned as is.
        /// In case of an exception, the response code is set to InternalServerError (500), and the error message is logged.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(EquipmentGLCodeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("EquipmentGLCode/Save", requestBody, tokenValue);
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

                _logger.LogError($"EquipmentGLCode - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of an Equipment GL Code for editing.
        /// </summary>
        /// <param name="eqid">The unique identifier of the Equipment GL Code to be edited.</param>
        /// <returns>
        /// A <see cref="ViewResult"/> displaying the edit view for the Equipment GL Code.
        /// If the retrieval is successful, the view will be populated with the <see cref="EquipmentGLCodeViewModel"/> containing the details.
        /// If an error occurs or no data is found, the method will return null and log an error.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "EquipmentGLCode/Edit" API endpoint with the provided `eqid`.
        /// The response is deserialized into an <see cref="EquipmentGLCodeViewModel"/> and passed to the "AddEquipmentGLCode" view.
        /// The view is set up for updating an existing Equipment GL Code.
        /// In case of an exception, the response code is set to InternalServerError (500), and the error message is logged.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string eqid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentGLCode/Edit?equipmentGLCodeId=" + eqid, tokenValue);
                TempData["IsListLocation"] = "Yes";
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EquipmentGLCodeViewModel equipmentGLCodeViewModel = JsonConvert.DeserializeObject<EquipmentGLCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddEquipmentGLCode", equipmentGLCodeViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"EquipmentGLCode - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an Equipment GL Code based on the provided identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the Equipment GL Code to be deleted.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> indicating the result of the delete operation.
        /// If successful, the response contains information about the successful deletion.
        /// In case of failure or an error, the response will contain the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the "EquipmentGLCode/Delete" API endpoint with the provided `Id`.
        /// The response is processed to return a JSON result indicating the status of the delete operation.
        /// In case of an exception, the response code is set to InternalServerError (500), and the error message is logged.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("EquipmentGLCode/Delete?equipmentGLCodeId=" + Id, tokenValue);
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

                _logger.LogError($"Customer - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of account details based on the provided account type identifier.
        /// </summary>
        /// <param name="accountTypeId">The unique identifier for the account type whose details are to be retrieved.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> representing the account details.
        /// If the retrieval is successful, the response data will include the list of account details.
        /// In case of failure or an error, the response will contain the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "AccountDetailType/FillAccountDetailType" API endpoint with the provided `accountTypeId`.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> and returned as JSON.
        /// In case of an exception, the response will indicate an InternalServerError (500), and the error message will be logged.
        /// </remarks>
        public async Task<IActionResult> AccountDetailDdl(Guid accountTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AccountDetailType/FillAccountDetailType?accountTypeId=" + accountTypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"EquipmentGLCode - AccountDetailDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of account types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> representing the available account types.
        /// If the retrieval is successful, the response data will include the list of account types.
        /// In case of failure or an error, the response will contain the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "EquipmentGLCode/GetAllAccountType" API endpoint to retrieve the list of account types.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> and returned as JSON.
        /// In case of an exception, the response will indicate an InternalServerError (500), and the error message will be logged.
        /// </remarks>
        public async Task<IActionResult> AccountTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentGLCode/GetAllAccountType", tokenValue);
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
                _logger.LogError($"EquipmentGLCode - AccountTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of account subtypes for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> representing the available account subtypes.
        /// If the retrieval is successful, the response data will include the list of account subtypes.
        /// In case of failure or an error, the response will contain the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "EquipmentGLCode/GetAllAccountSubType" API endpoint to retrieve the list of account subtypes.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> and returned as JSON.
        /// In case of an exception, the response will indicate an InternalServerError (500), and the error message will be logged.
        /// </remarks>
        public async Task<IActionResult> SubTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentGLCode/GetAllAccountSubType", tokenValue);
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
                _logger.LogError($"EquipmentGLCode - AccountSubTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of account detail types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> representing the available account detail types.
        /// If the retrieval is successful, the response data will include the list of account detail types.
        /// In case of failure or an error, the response will contain the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "EquipmentGLCode/GetAllAccountDetailType" API endpoint to retrieve the list of account detail types.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> and returned as JSON.
        /// In case of an exception, the response will indicate an InternalServerError (500), and the error message will be logged.
        /// </remarks>
        public async Task<IActionResult> AccountDetailTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentGLCode/GetAllAccountDetailType", tokenValue);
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
                _logger.LogError($"EquipmentGLCode - AccountTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of GL types from an enum for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> representing the GL types derived from the <see cref="IncomeExpenseEnum"/> enum.
        /// If successful, the response will include the list of GL types.
        /// In case of failure or an error, the response will contain the error details.
        /// </returns>
        /// <remarks>
        /// This method uses the <see cref="Common.CommonHelper.GetEnumLists{TEnum}"/> method to get a list of <see cref="SelectListItem"/> from the <see cref="IncomeExpenseEnum"/> enum.
        /// The response data is returned as JSON.
        /// If an exception occurs, the response will indicate an InternalServerError (500), and the error message will be logged.
        /// </remarks>
        public IActionResult GLTypeFilter()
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
                _logger.LogError($"EquipmentGLCode - GLTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of GL names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> representing the GL names.
        /// If successful, the response will include the list of GL names.
        /// In case of failure or an error, the response will contain the error details.
        /// </returns>
        /// <remarks>
        /// This method fetches a list of GL names from an external API endpoint ("Common/GetAllGLName") using the provided authentication token.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> and returned as JSON.
        /// If an exception occurs, the response will indicate an InternalServerError (500), and the error message will be logged.
        /// </remarks>
        public async Task<IActionResult> GLNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllGLName", tokenValue);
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
                _logger.LogError($"EquipmentGLCode - GLNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of GL codes for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> representing the GL codes.
        /// If successful, the response will include the list of GL codes.
        /// In case of failure or an error, the response will contain the error details.
        /// </returns>
        /// <remarks>
        /// This method fetches a list of GL codes from an external API endpoint ("Common/GetAllGLCode") using the provided authentication token.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> and returned as JSON.
        /// If an exception occurs, the response will indicate an InternalServerError (500), and the error message will be logged.
        /// </remarks>
        public async Task<IActionResult> GLCodeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllGLCode", tokenValue);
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
                _logger.LogError($"EquipmentGLCode - GLCodeFilter  {ex.Message}");
                return Json(response);
            }
        }


        /// <summary>
        /// Retrieves a list of approval filters.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "EquipmentGLCode/GetApproveBy" endpoint to fetch all available approval filters.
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
                response = await _apiHelper.GetAsync("EquipmentGLCode/GetApproveBy", tokenValue);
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
                _logger.LogError($"EquipmentGLCode - ApproveByFilter  {ex.Message}");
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
                response = await _apiHelper.PostAsync("EquipmentGLCode/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"GL Code(s): {ApprovedName} status changed to Approved successfully.";
                        }
                        else
                        {
                            response.Message = $"GL Code(s): {ApprovedName} status changed to Rejected successfully.";
                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"GL Code(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"GL Code(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"GL Code(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"GL Code(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"GL Code(s): {ApprovedName} status changed to Approved successfully.";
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

        /// <summary>
        /// Handles the upload and processing of an Excel file to import GL Code data.
        /// </summary>
        /// <param name="files">The Excel file to be uploaded.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> indicating the status of the operation.
        /// Returns a success response if the file is processed and data is saved successfully,
        /// or an error response if the file type is invalid or if an exception occurs during processing.
        /// </returns>
        /// <remarks>
        /// This method checks the file type to ensure it is either an "xls" or "xlsx" format.
        /// It then reads the file and extracts data from the first sheet, converting each row into a 
        /// <see cref="EquipmentGLCodeViewModel"/> object. The extracted data is then sent to an API for saving.
        /// If the file is valid and the data is successfully saved, a success response is returned.
        /// Otherwise, appropriate error messages are returned for invalid file types or missing files.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> UploadExcel(IFormFile files)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (files != null)
                {
                    var expectedColumns = new List<string> { "GL Code", "GL Name", "Account Type", "Detail Type", "IsSubGLCode", "Parent GLCode", "IsBillable", "IsEquipment Release Option", "IsRental Tracking", "IsTruck Code", "Description" }; // Expected column names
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

                            List<EquipmentGLCodeImportViewModel> custpriceViewModels = new List<EquipmentGLCodeImportViewModel>();

                            string GLCode = string.Empty;
                            string GLName = string.Empty;
                            string AccountType = string.Empty;
                            string DetailType = string.Empty;
                            string IsSubGlCode = string.Empty;
                            string ParentGLCode = string.Empty;
                            string Isbillable = string.Empty;
                            string IsEquipmentRelease = string.Empty;
                            string IsRentalTracking = string.Empty;
                            string IsTruckCode = string.Empty;
                            string Description = string.Empty;


                            for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                            {
                                IRow row = sheet.GetRow(rowNo);

                                GLCode = row.GetCell(headerNames["GL Code"]) != null ? Convert.ToString(row.GetCell(headerNames["GL Code"])) : null;
                                GLName = row.GetCell(headerNames["GL Name"]) != null ? Convert.ToString(row.GetCell(headerNames["GL Name"])) : null;
                                AccountType = row.GetCell(headerNames["Account Type"]) != null ? Convert.ToString(row.GetCell(headerNames["Account Type"])) : null;
                                DetailType = row.GetCell(headerNames["Detail Type"]) != null ? Convert.ToString(row.GetCell(headerNames["Detail Type"])) : null;
                                IsSubGlCode = row.GetCell(headerNames["IsSubGLCode"]) != null ? Convert.ToString(row.GetCell(headerNames["IsSubGLCode"])) : null;
                                ParentGLCode = row.GetCell(headerNames["Parent GLCode"]) != null ? Convert.ToString(row.GetCell(headerNames["Parent GLCode"])) : null;
                                Isbillable = row.GetCell(headerNames["IsBillable"]) != null ? Convert.ToString(row.GetCell(headerNames["IsBillable"])) : null;
                                IsEquipmentRelease = row.GetCell(headerNames["IsEquipment Release Option"]) != null ? Convert.ToString(row.GetCell(headerNames["IsEquipment Release Option"])) : null;
                                IsRentalTracking = row.GetCell(headerNames["IsRental Tracking"]) != null ? Convert.ToString(row.GetCell(headerNames["IsRental Tracking"])) : null;
                                IsTruckCode = row.GetCell(headerNames["IsTruck Code"]) != null ? Convert.ToString(row.GetCell(headerNames["IsTruck Code"])) : null;
                                Description = row.GetCell(headerNames["Description"]) != null ? Convert.ToString(row.GetCell(headerNames["Description"])) : null;


                                EquipmentGLCodeImportViewModel cpsd = new EquipmentGLCodeImportViewModel();
                                cpsd.GLCode = GLCode;
                                cpsd.GLName = GLName;
                                cpsd.AccountTypeName = AccountType;
                                cpsd.AccountDetailTypeName = DetailType;
                                cpsd.IsSubGLCode = IsSubGlCode;
                                cpsd.ParentGLCodeName = ParentGLCode;
                                cpsd.IsBillable = Isbillable;
                                cpsd.IsReleaseOption = IsEquipmentRelease;
                                cpsd.IsRentalTracking = IsRentalTracking;
                                cpsd.IsTruckCode = IsTruckCode;
                                cpsd.Note = Description;

                                custpriceViewModels.Add(cpsd);
                            }

                            if (custpriceViewModels.Count() > 0)
                            {

                                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                                string requestBody = JsonConvert.SerializeObject(custpriceViewModels, Formatting.Indented);
                                response = await _apiHelper.PostAsync("EquipmentGLCode/ImportExcelSave", requestBody, tokenValue);
                                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                                {
                                    return Json(response);
                                }
                                else
                                {
                                    return Json(response);
                                }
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
                _logger.LogError($"EquipmentGLCode - UploadExcel  {ex}");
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

            response = await _apiHelper.PostAsync("EquipmentGLCode/GetAllEquipmentGLCode", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                EquipmentGLCodeViewModelData objDataResponse = JsonConvert.DeserializeObject<EquipmentGLCodeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("GL Code", typeof(string));
                dataTable.Columns.Add("GL Name", typeof(string));
                dataTable.Columns.Add("Account Type", typeof(string));
                dataTable.Columns.Add("Detail Type", typeof(string));
                dataTable.Columns.Add("IsSubGLCode", typeof(string));
                dataTable.Columns.Add("Parent GLCode", typeof(string));
                dataTable.Columns.Add("IsBillable", typeof(string));
                dataTable.Columns.Add("IsEquipment Release Option", typeof(string));
                dataTable.Columns.Add("IsRental Tracking", typeof(string));
                dataTable.Columns.Add("IsTruck Code", typeof(string));
                dataTable.Columns.Add("Description", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[11];
                    values[0] = item.GLCode;
                    values[1] = item.GLName;
                    values[2] = item.AccountTypeName;
                    values[3] = item.AccountDetailTypeName;
                    values[4] = item.IsSubGLCode == true ? "Yes" : "No";
                    values[5] = item.ParentGLCodeName;
                    values[6] = item.IsBillable == true ? "Yes" : "No";
                    values[7] = item.IsReleaseOption == true ? "Yes" : "No";
                    values[8] = item.IsRentalTracking == true ? "Yes" : "No";
                    values[9] = item.IsTruckCode == true ? "Yes" : "No";
                    values[10] = item.Note;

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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "GLCode.xlsx");
            }
            else
            {
                return null;
            }
        }


        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> AllDelete(List<Guid> GlIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                string requestBody = JsonConvert.SerializeObject(GlIds, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("EquipmentGLCode/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"EquipmentGLCode - AllDeleteExpense  {ex.Message}");
                return Json(response);
            }
        }

    }

}
