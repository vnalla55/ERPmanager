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
    public class CustomerRepresentativeController : Controller
    {
        private readonly ILogger<CustomerRepresentativeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public CustomerRepresentativeController(ILogger<CustomerRepresentativeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the Job Commissioner, with dynamic grid columns based on the user's permissions and preferences.
        /// </summary>
        /// <param name="isListlocation">An optional parameter indicating whether the view should display as a list location.</param>
        /// <returns>
        /// The view for the Job Commissioner, which is populated with dynamic grid column settings retrieved from the API.
        /// </returns>
        /// <remarks>
        /// This method uses the <see cref="_claimsHelper"/> to extract the token from the user's claims and then makes an asynchronous GET request
        /// to retrieve dynamic grid column settings from the "Common/GetGridViewColumnDynamic" endpoint. The grid columns are deserialized into
        /// <see cref="List{GridViewColumnDynamicViewModel}"/> and stored in <see cref="ViewBag.CloumnList"/>. The value of <paramref name="isListlocation"/>
        /// is stored in <see cref="TempData"/> for use in the view.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation)
        {
            TempData["IsListLocation"] = isListlocation;
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=JobCommissioner", tokenValue);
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
        /// Saves the dynamic grid column settings for the Job Commissioner.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save operation. If the <paramref name="columnList"/> is empty, the response contains a data value of 0.
        /// </returns>
        /// <remarks>
        /// This method checks if the <paramref name="columnList"/> is empty and returns a response with a data value of 0 if so. Otherwise, it creates an 
        /// <see cref="AddGirdColumn"/> object with the provided columns and the grid name "JobCommissioner". The method then serializes this object into a JSON 
        /// string and sends it via a POST request to the "Common/SaveGridColumn" endpoint. The response from the API is returned as JSON. If an exception occurs, 
        /// it is logged, and a JSON response is returned indicating the failure.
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
                agc.GridName = "JobCommissioner";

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
                _logger.LogError($"JobCommissioner - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column settings for the Job Commissioner.
        /// </summary>
        /// <returns>
        /// A JSON result containing the dynamic grid column settings. If the API call is successful and data is returned, it will be included in the JSON result.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "Common/GetGridViewColumnDynamic" endpoint with the grid name "JobCommissioner" to retrieve the dynamic column
        /// settings for the specified grid. If the API call is successful and data is returned, the method returns this data as a JSON result. In case of an 
        /// exception, an error message is logged, and a JSON response is returned. The response will include any error details if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=JobCommissioner", tokenValue);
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
                _logger.LogError($"JobCommissioner - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of job commissioners based on the search text and data source request.
        /// </summary>
        /// <param name="request">The data source request containing paging and sorting information.</param>
        /// <param name="SearchText">The search text used to filter the job commissioners. If empty or null, no filtering will be applied.</param>
        /// <returns>
        /// A JSON result containing a <see cref="DataSourceResult"/> with the filtered and paginated job commissioners data.
        /// If the API call is successful and data is returned, it will be included in the JSON result. If an error occurs or no data is returned,
        /// the JSON result will reflect the failure or absence of data.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the provided search text and data source request parameters. It sends a POST request
        /// to the "CustomerForeman/GetAllCustomerForeman" endpoint to retrieve job commissioners data. If the API call is successful and data is returned,
        /// the method returns the data wrapped in a <see cref="DataSourceResult"/>. In case of an exception, an error message is logged and a JSON 
        /// response containing the error details is returned.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllJobCommissioner([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("CustomerForeman/GetAllCustomerForeman", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerForemanViewModelData objDataResponse = JsonConvert.DeserializeObject<CustomerForemanViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"JobCommissioner - GetAllJobCommissioner  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new job commissioner. Retrieves the necessary data for creating a new job commissioner entry.
        /// </summary>
        /// <param name="isListlocation">A string parameter indicating if the view is a list location. This parameter is used to set a value in TempData.</param>
        /// <returns>
        /// A view containing a <see cref="CustomerForemanViewModel"/> instance. If the API call is successful and data is returned, the view model will be populated
        /// with the data. If the API call fails or returns no data, a new instance of <see cref="CustomerForemanViewModel"/> is returned. In case of an exception,
        /// an error message is logged and a default view model is returned.
        /// </returns>
        /// <remarks>
        /// This method sets a TempData value to indicate if the view is a list location. It sends a GET request to the "CustomerForeman/Add" endpoint to retrieve
        /// data necessary for adding a new job commissioner. If the API call is successful and data is returned, it populates the view model and sets
        /// view-specific properties such as `IsViewOnly` and `IsAddUpdateText`. If the API call fails, a new view model is created and passed to the view.
        /// In case of an exception, an error message is logged and a new `CustomerForemanViewModel` instance is returned to the view.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddCustomerRepresentative(string isListlocation)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerForeman/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerForemanViewModel customerForemanView = JsonConvert.DeserializeObject<CustomerForemanViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return View(customerForemanView);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return View(new CustomerForemanViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobCommissioner - AddJobCommissioner  {ex.Message}");
                return View(new EmployeeTitleViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a job commissioner record based on the provided view model.
        /// </summary>
        /// <param name="request">An instance of <see cref="CustomerForemanViewModel"/> containing the data to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save or update operation. If the API call is successful and data is returned, the JSON result will
        /// contain the response data. If the API call fails, the JSON result will contain the response with the error details. In case of an exception, the JSON
        /// result will contain an internal server error code and the exception message.
        /// </returns>
        /// <remarks>
        /// This method serializes the <see cref="CustomerForemanViewModel"/> instance into a JSON string and sends it to the "CustomerForeman/Save" endpoint
        /// using a POST request. It includes an authorization token retrieved from the claims. The method checks the response code and data, returning a JSON
        /// result accordingly. In case of an exception, the method logs the error message and returns a JSON response with an internal server error code and
        /// the exception message.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(CustomerForemanViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("CustomerForeman/Save", requestBody, tokenValue);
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

                _logger.LogError($"JobCommissioner - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific customer foreman for editing purposes.
        /// </summary>
        /// <param name="cusFiremanid">The unique identifier of the customer foreman to be edited.</param>
        /// <param name="isListlocation">A flag indicating whether the location is part of a list or not. Used for setting TempData.</param>
        /// <param name="IsViewOnly">A boolean flag indicating whether the view is for viewing only. Defaults to false.</param>
        /// <returns>
        /// A view displaying the details of the specified customer foreman for editing. If the API call is successful and data is returned, the view is populated
        /// with the <see cref="CustomerForemanViewModel"/>. If the API call fails or no data is found, the method returns null. In case of an exception, a JSON
        /// response with an internal server error code and the exception message is returned.
        /// </returns>
        /// <remarks>
        /// This method retrieves the details of a customer foreman based on the provided identifier by calling the "CustomerForeman/Edit" endpoint with a GET request.
        /// It includes an authorization token retrieved from the claims. If the operation is successful and data is returned, the view is populated with the 
        /// <see cref="CustomerForemanViewModel"/>. It also sets flags in the ViewBag to control the view's edit mode and text. In case of an exception, the method
        /// logs the error message and returns a JSON response with an internal server error code and the exception message.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string cusFiremanid, string isListlocation, bool IsViewOnly = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerForeman/Edit?customerForemanId=" + cusFiremanid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerForemanViewModel customerForemanViewModel = JsonConvert.DeserializeObject<CustomerForemanViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (IsViewOnly)
                        ViewBag.IsViewOnly = true;
                    else
                        ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddCustomerRepresentative", customerForemanViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"AddJobCommissioner - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the details of a specific customer foreman for viewing purposes.
        /// </summary>
        /// <param name="cusFiremanid">The unique identifier of the customer foreman to be viewed.</param>
        /// <param name="isListlocation">A flag indicating whether the location is part of a list or not. Used for setting TempData.</param>
        /// <returns>
        /// A view displaying the details of the specified customer foreman. If the API call is successful and data is returned, the view is populated
        /// with the <see cref="CustomerForemanViewModel"/>. If the API call fails or no data is found, the method returns null. In case of an exception, a JSON
        /// response with an internal server error code and the exception message is returned.
        /// </returns>
        /// <remarks>
        /// This method retrieves the details of a customer foreman based on the provided identifier by calling the "CustomerForeman/Edit" endpoint with a GET request.
        /// It includes an authorization token retrieved from the claims. If the operation is successful and data is returned, the view is populated with the
        /// <see cref="CustomerForemanViewModel"/>. It also sets a flag in TempData to manage the view's location context. In case of an exception, the method
        /// logs the error message and returns a JSON response with an internal server error code and the exception message.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> Views(string cusFiremanid, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerForeman/Edit?customerForemanId=" + cusFiremanid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerForemanViewModel customerForemanViewModel = JsonConvert.DeserializeObject<CustomerForemanViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return View("Views", customerForemanViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"AddJobCommissioner - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes a specific customer foreman record based on the provided identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the customer foreman to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation. If the API call is successful and data is returned, the response is returned as JSON.
        /// If the API call fails or no data is returned, the response is still returned as JSON. In case of an exception, a JSON response with an internal
        /// server error code and the exception message is returned.
        /// </returns>
        /// <remarks>
        /// This method performs a delete operation by calling the "CustomerForeman/Delete" endpoint with a DELETE request. It includes an authorization token
        /// retrieved from the claims. If the operation is successful and data is returned, the JSON response contains the result. If the operation fails, 
        /// the method still returns the JSON response with the result of the failed operation. In case of an exception, the method logs the error message
        /// and returns a JSON response with an internal server error code and the exception message.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("CustomerForeman/Delete?customerForemanId=" + Id, tokenValue);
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
        /// Retrieves a list of customer filter options.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of customer filter options as select list items. If the API call is successful and data is returned, the response
        /// contains a JSON array of select list items. If the API call fails or no data is returned, the response contains the API error information. In case
        /// of an exception, a JSON response with an internal server error code and the exception message is returned.
        /// </returns>
        /// <remarks>
        /// This method performs a GET request to the "CustomerForeman/CustomerFilter" endpoint to retrieve a list of customer filter options. The authorization
        /// token is obtained from the claims and included in the request. If the operation is successful and data is returned, the JSON response contains
        /// a list of select list items. If the operation fails or no data is returned, the method returns the JSON response with the failure information.
        /// In case of an exception, the method logs the error message and returns a JSON response with an internal server error code and the exception message.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> CustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerForeman/CustomerFilter", tokenValue);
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
                _logger.LogError($"JobCommission - CustomerFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customer foreman filter options.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of customer foreman filter options as select list items. If the API call is successful and data is returned, the
        /// response contains a JSON array of select list items. If the API call fails or no data is returned, the response contains the API error information.
        /// In case of an exception, a JSON response with an internal server error code and the exception message is returned.
        /// </returns>
        /// <remarks>
        /// This method performs a GET request to the "Common/GetAllCustomerForemanList" endpoint to retrieve a list of customer foreman filter options. The
        /// authorization token is obtained from the claims and included in the request. If the operation is successful and data is returned, the JSON response
        /// contains a list of select list items. If the operation fails or no data is returned, the method returns the JSON response with the failure information.
        /// In case of an exception, the method logs the error message and returns a JSON response with an internal server error code and the exception message.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> CustomerForemanFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllCustomerForemanList", tokenValue);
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
                _logger.LogError($"JobCommission - CustomerForemanFilter  {ex.Message}");
                return Json(response);
            }
        }



        /// <summary>
        /// Retrieves a list of approval filters.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "CustomerForeman/GetApproveBy" endpoint to fetch all available approval filters.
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
                response = await _apiHelper.GetAsync("CustomerForeman/GetApproveBy", tokenValue);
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
                _logger.LogError($"JobCommission - ApproveByFilter  {ex.Message}");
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
                response = await _apiHelper.PostAsync("CustomerForeman/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Customer Representative(s): {ApprovedName} status changed to Approved successfully.";

                        }
                        else 
                        {
                            response.Message = $"Customer Representative(s): {ApprovedName} status changed to Rejected successfully.";

                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Customer Representative(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Customer Representative(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Customer Representative(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Customer Representative(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Customer Representative(s): {ApprovedName} status changed to Approved successfully.";
                        }
                    }

                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobCommission - ChangeApprovedStatus  {ex.Message}");
            }
            return Json(response);
        }
        public byte[] FileContents { get; set; }
        public async Task<ActionResult> ExportAllCustomerRepresentative([DataSourceRequest] DataSourceRequest request, string SearchText)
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

            response = await _apiHelper.PostAsync("CustomerForeman/GetAllCustomerForeman", requestBody, tokenValue);

            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                CustomerForemanViewModelData objDataResponse = JsonConvert.DeserializeObject<CustomerForemanViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Customer", typeof(string));
                dataTable.Columns.Add("First Name", typeof(string));
                dataTable.Columns.Add("Last Name", typeof(string));
                dataTable.Columns.Add("Phone", typeof(string));
                dataTable.Columns.Add("Email", typeof(string));
                dataTable.Columns.Add("Description / Note", typeof(string));
                dataTable.Columns.Add("Address", typeof(string));
                dataTable.Columns.Add("State", typeof(string));
                dataTable.Columns.Add("County", typeof(string));
                dataTable.Columns.Add("City", typeof(string));
                dataTable.Columns.Add("Zip Code", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[11];
                    values[0] = item.CustomerName;
                    values[1] = item.FirstName;
                    values[2] = item.LastName;
                    values[3] = item.Phone;
                    values[4] = item.Email;
                    values[5] = item.Description;
                    values[6] = item.Address;
                    values[7] = item.State;
                    values[8] = item.County;
                    values[9] = item.City;
                    values[10] = item.ZipCode;
                    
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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CustomerRepresentative.xlsx");
            }
            else
            {
                return null;
            }
        }

        [HttpPost]
        public async Task<IActionResult> CustomerRepresentativeUploadExcel(IFormFile files)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (files != null)
                {
                    var expectedColumns = new List<string> { "Customer", "First Name", "Last Name", "Phone", "Email", "Description / Note", "Address", "State", "County", "City", "Zip Code"};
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

                            List<CustomerForemanExcelViewModel> customerList = new List<CustomerForemanExcelViewModel>();


                            for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                            {
                                IRow row = sheet.GetRow(rowNo);
                                customerList.Add(new CustomerForemanExcelViewModel
                                {
                                    CustomerName = row.GetCell(headerNames["Customer"]) != null ? Convert.ToString(row.GetCell(headerNames["Customer"])) : null,
                                    FirstName = row.GetCell(headerNames["First Name"]) != null ? Convert.ToString(row.GetCell(headerNames["First Name"])) : null,
                                    LastName = row.GetCell(headerNames["Last Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Last Name"])) : null,
                                    Phone = row.GetCell(headerNames["Phone"]) != null ? Convert.ToString(row.GetCell(headerNames["Phone"])) : null,
                                    Email = row.GetCell(headerNames["Email"]) != null ? Convert.ToString(row.GetCell(headerNames["Email"])) : null,
                                    Description = row.GetCell(headerNames["Description / Note"]) != null ? Convert.ToString(row.GetCell(headerNames["Description / Note"])) : null,
                                    Address = row.GetCell(headerNames["Address"]) != null ? Convert.ToString(row.GetCell(headerNames["Address"])) : null,
                                    State = row.GetCell(headerNames["State"]) != null ? Convert.ToString(row.GetCell(headerNames["State"])) : null,
                                    County = row.GetCell(headerNames["County"]) != null ? Convert.ToString(row.GetCell(headerNames["County"])) : null,
                                    City = row.GetCell(headerNames["City"]) != null ? Convert.ToString(row.GetCell(headerNames["City"])) : null,
                                    ZipCode = row.GetCell(headerNames["Zip Code"]) != null ? Convert.ToString(row.GetCell(headerNames["Zip Code"])) : null,
                                });

                            }

                            if (customerList.Count() > 0)
                            {

                                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                                string requestBody = JsonConvert.SerializeObject(customerList, Formatting.Indented);
                                response = await _apiHelper.PostAsync("CustomerForeman/ImportExcelSave", requestBody, tokenValue);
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
                _logger.LogError($"AddJobCommissioner - CustomerUploadExcel  {ex}");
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

        public async Task<IActionResult> FillCustBranchs(long custId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerForeman/FillCustBranch?custId=" + custId, tokenValue);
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
                _logger.LogError($"CustomerRepr - FillCustBranchs  {ex.Message}");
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
                response = await _apiHelper.PostAsync("CustomerForeman/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"AddJobCommissioner - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSubCustomers(long parentCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync($"CustomerForeman/GetSubCustomers?parentCustomerId={parentCustomerId}", tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var subCustomers = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString());
                    return Json(subCustomers);
                }
                else
                {
                    return Json(new List<SelectListItem>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepresentativeController GetSubCustomers - {ex.Message}");
                return Json(new List<SelectListItem>());
            }
        }
    }
}
