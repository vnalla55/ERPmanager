using ClosedXML.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ChangeOrderRequestController : Controller
    {
        private readonly ILogger<AccountTypeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IActionContextAccessor _actionContext;

        public ChangeOrderRequestController(ILogger<AccountTypeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IActionContextAccessor actionContext)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _actionContext = actionContext;
        }

        /// <summary>
        /// Renders the Index view for managing change order invoices.
        /// </summary>
        /// <remarks>
        /// This method sets up the necessary data and configurations for the Index view, including:
        /// - Retrieving a list of available change order invoice types and storing them in the `ViewBag`.
        /// - Handling any messages passed through `TempData` and storing them in the `ViewBag`.
        /// - Fetching dynamic grid view columns for the change order request grid and storing them in the `ViewBag`.
        /// </remarks>
        /// <returns>
        /// The `IActionResult` that renders the Index view.
        /// </returns>
        /// <example>
        /// Example usage:
        /// <code>
        /// public IActionResult Index()
        /// {
        ///     // Sets up view data and renders the Index view.
        ///     return View();
        /// }
        /// </code>
        /// </example>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string projectname = "", string approvedStatus = "-1")
        {
            ViewData["ProjectNameValue"] = projectname;
            ViewData["ApprovedStatusValue"] = approvedStatus;
            List<SelectListItem> changeOrderInvoiceTypeEnum = Common.CommonHelper.GetEnumLists<ProjectInvoiceTypeEnum>();
            ViewBag.ChangeOrderInvoiceTypeEnum = changeOrderInvoiceTypeEnum;
            if (TempData["Message"] != null)
                ViewBag.Message = (string)TempData["Message"];
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ChangeOrderRequest", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
                ViewBag.ChangeOrderListHighlightedColumn = gcdv
                        .Where(p => p.GridName == GridNamesEnum.ChangeOrderRequest.ToString() && p.IsSortApplicable == true)
                        .Select(p => p.ColumnName)
                        .FirstOrDefault();
                ViewBag.ChangeOrderListColumnSortDirection = gcdv
                         .Where(p => p.GridName == GridNamesEnum.ChangeOrderRequest.ToString() && p.IsSortApplicable == true)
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
        /// Saves the dynamic grid column configuration for the ChangeOrderRequestGrid.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the save operation.
        /// If the `columnList` is empty, a JSON response with `Data` set to 0 is returned.
        /// </returns>
        /// <remarks>
        /// This method is responsible for saving the dynamic grid column settings for the ChangeOrderRequestGrid. 
        /// It validates the input, constructs the request payload, and calls an API to save the configuration.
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
                agc.GridName = "ChangeOrderRequest";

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
                _logger.LogError($"ChangeOrderRequest - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the ChangeOrderRequestGrid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the grid column configuration data if successful, 
        /// or an error message in case of failure.
        /// </returns>
        /// <remarks>
        /// This method is responsible for fetching the dynamic grid column settings 
        /// for the ChangeOrderRequestGrid from an external API. It uses a token extracted 
        /// from the user's claims to authenticate the API request.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ChangeOrderRequest", tokenValue);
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
                _logger.LogError($"ChangeOrderRequest - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of ChangeOrderRequests based on the specified search criteria and paging options.
        /// </summary>
        /// <param name="request">The DataSourceRequest object containing pagination and sorting information.</param>
        /// <param name="SearchText">The search text to filter the results.</param>
        /// <returns>
        /// A JSON response containing a DataSourceResult object with the filtered list of ChangeOrderRequests 
        /// and the total count if successful, or an error message in case of failure.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to retrieve ChangeOrderRequests based on the provided search text 
        /// and pagination options. The results are returned in a format compatible with Kendo UI Grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetChangeOrderRequests([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("ChangeOrderRequest/GetChangeOrderRequests", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderRequestListViewModelData objDataResponse = JsonConvert.DeserializeObject<ChangeOrderRequestListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrder - GetChangeOrderRequests  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Loads and displays the view for adding a new ChangeOrderRequestItem based on the specified ChangeOrderId.
        /// </summary>
        /// <param name="changeOrderId">The unique identifier for the change order.</param>
        /// <param name="location">Optional parameter indicating the location from which the request originated (default is "Index").</param>
        /// <returns>
        /// A view containing the details of the ChangeOrderRequestItem if successful, 
        /// or an empty ChangeOrderRequestItemViewModel in case of failure or no data.
        /// </returns>
        /// <remarks>
        /// This method retrieves the details of a specific ChangeOrderRequestItem using the provided ChangeOrderId.
        /// It populates the ChangeOrderRequestItemViewModel and returns the view to display the details for editing or adding.
        /// In case of an error, an empty ChangeOrderRequestItemViewModel is returned to the view.
        /// </remarks>
        public async Task<IActionResult> AddChangeOrderRequestItem(Guid changeOrderId, string location = "Index")
        {
            try
            {
                TempData["location"] = location;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddChangeOrderRequestItem?changeOrderId=" + changeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderRequestItemViewModel changeOrderRequestViewModel = JsonConvert.DeserializeObject<ChangeOrderRequestItemViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(changeOrderRequestViewModel);
                }
                else
                {
                    return View(new ChangeOrderRequestItemViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequest - AddChangeOrderRequestItem  {ex.Message}");
                return View(new ChangeOrderRequestItemViewModel());
            }
        }

        /// <summary>
        /// Retrieves and displays the view for adding or editing an employee detail in a change order request.
        /// </summary>
        /// <param name="id">The unique identifier for the employee detail.</param>
        /// <param name="changeOrderId">The unique identifier for the change order.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view containing the employee detail information if successful, 
        /// or a new ChangeOrderEmployeeDetailViewModel in case of failure or no data.
        /// </returns>
        /// <remarks>
        /// This method fetches the details of an employee related to a specific change order request 
        /// using the provided identifiers. It populates the ChangeOrderEmployeeDetailViewModel 
        /// and returns a partial view to either add or edit the employee details.
        /// In case of an error, an empty ChangeOrderEmployeeDetailViewModel is returned to the partial view.
        /// </remarks>
        public async Task<IActionResult> AddEditEmployee(Guid id, Guid changeOrderId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditEmployee?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderEmployeeDetailViewModel changeEmployeeDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderEmployeeDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditEmployee", changeEmployeeDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"ChangeOrderRequest - AddEditEmployee  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditEmployee", new ChangeOrderEmployeeDetailViewModel());
        }

        /// <summary>
        /// Displays the view for creating a new change order request.
        /// </summary>
        /// <param name="location">The location or view context from which this action was invoked, default is "Index".</param>
        /// <returns>
        /// A view containing a populated ChangeOrderRequestViewModel if successful, 
        /// or a new ChangeOrderRequestViewModel in case of failure or no data.
        /// </returns>
        /// <remarks>
        /// This method initializes the view for creating a new change order request. 
        /// It retrieves necessary data such as customer sales tax types and other related information. 
        /// If the data retrieval is successful, it populates the ChangeOrderRequestViewModel and returns the view.
        /// In case of an error, an empty ChangeOrderRequestViewModel is returned to the view.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> CreateChangeOrderRequest(string location = "Index")
        {
            TempData["location"] = location;
            List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
            ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddChangeOrderRequest", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderRequestViewModel changeOrderRequestViewModel = JsonConvert.DeserializeObject<ChangeOrderRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(changeOrderRequestViewModel);
                }
                else
                {
                    return View(new ChangeOrderRequestViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrder - CreateChangeOrderRequest  {ex.Message}");
                return View(new ChangeOrderRequestViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a change order request based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing change order request details to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the save or update operation. 
        /// If successful, a message is stored in TempData for feedback. 
        /// The response includes status code and message details.
        /// </returns>
        /// <remarks>
        /// This method serializes the ChangeOrderRequestViewModel to JSON and sends it to the API for processing.
        /// It updates the status and message based on the API response and provides feedback via TempData. 
        /// In case of an exception, an internal server error response is returned along with the exception message.
        /// </remarks>

        public async Task<IActionResult> SaveOrUpdate(ChangeOrderRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ChangeOrderRequest/SaveChangeOrderRequest", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TempData["Message"] = response.Message;
                    return Json(response);
                }
                else
                {
                    TempData["Message"] = response.Message;
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ChangeOrder - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a change order request for editing.
        /// </summary>
        /// <param name="changeOrderId">The unique identifier of the change order request to be edited.</param>
        /// <param name="location">The location or page from which the edit request originated, defaulting to "Index".</param>
        /// <returns>
        /// The view for editing a change order request, populated with data from the API.
        /// If successful, it returns the view with the populated ChangeOrderRequestViewModel.
        /// If the data is not found or an error occurs, it returns null or an error response respectively.
        /// </returns>
        /// <remarks>
        /// This method fetches the change order request details from the API using the provided ID.
        /// It then deserializes the data into a ChangeOrderRequestViewModel and returns the appropriate view.
        /// If an exception occurs, an internal server error response is returned with an error message.
        /// The method also sets up the ViewBag with customer sales tax types for use in the view.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(Guid changeOrderId, string location = "Index")
        {
            TempData["location"] = location;
            ApiResponseModel response = new ApiResponseModel();
            List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
            ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/EditChangeOrderRequest?changeOrderId=" + changeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderRequestViewModel changeOrderRequestViewModel = JsonConvert.DeserializeObject<ChangeOrderRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("CreateChangeOrderRequest", changeOrderRequestViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequest - Edit  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays a list of employees based on their title IDs.
        /// </summary>
        /// <param name="employeeTitleId">A list of unique identifiers for employee titles.</param>
        /// <returns>
        /// A partial view containing the list of employees corresponding to the provided title IDs.
        /// If the API call is successful and data is returned, it renders the partial view with the employee data.
        /// If no data is found or an error occurs, it renders the partial view with an empty list.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API with a list of employee title IDs.
        /// It deserializes the response data into a list of ChangeOrderEmployeeMappingViewModel objects
        /// and returns a partial view populated with this data. 
        /// In case of an exception or if the API response is not successful, it logs the error and returns an empty list.
        /// </remarks>
        public async Task<IActionResult> EmployeeTitleToName(List<Guid> employeeTitleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string requestBody = JsonConvert.SerializeObject(employeeTitleId, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("User/GetUsersByEmployeeTitleId?employeeTitleId", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    List<ChangeOrderEmployeeMappingViewModel> data = JsonConvert.DeserializeObject<List<ChangeOrderEmployeeMappingViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_EmployeeTitleAdd", data);
                }
                else
                {
                    return PartialView("_EmployeeTitleAdd", new List<ChangeOrderEmployeeMappingViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequest - EmployeeTitleToName  {ex.Message}");
                return PartialView("_EmployeeTitleAdd", new List<ChangeOrderEmployeeMappingViewModel>());
            }
        }

        /// <summary>
        /// Retrieves and displays the details for bid jobs associated with a specific change order.
        /// </summary>
        /// <param name="changeOrderId">The unique identifier for the change order whose bid jobs are to be retrieved.</param>
        /// <param name="location">An optional parameter specifying the location to redirect to after the operation (default is "Index").</param>
        /// <returns>
        /// The view "AddChangeOrderBidJobs" populated with details of the bid jobs for the specified change order.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve bid job details for a given change order ID.
        /// The retrieved data is deserialized into a ChangeOrderRequestDetailViewModel object.
        /// In case of a successful response, the method will return the "AddChangeOrderBidJobs" view with the populated model.
        /// If no data is found or an exception occurs, the view will be returned with an empty ChangeOrderRequestDetailViewModel.
        /// The method also handles error logging and displays a message from TempData if available.
        /// </remarks>
        public async Task<IActionResult> EditChangeOrderBidJobs(Guid changeOrderId, string location = "Index")
        {
            TempData["location"] = location;
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/ChangeOrderBidItemList?changeOrderId=" + changeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderRequestDetailViewModel changeOrderRequestDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderRequestDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (TempData["Message"] != null)
                        ViewBag.Message = (string)TempData["Message"];
                    return View("AddChangeOrderBidJobs", changeOrderRequestDetailViewModel);
                }
                else
                {
                    if (TempData["Message"] != null)
                        ViewBag.Message = (string)TempData["Message"];
                    return View("AddChangeOrderBidJobs", new ChangeOrderRequestDetailViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrder - AddProjectBidJobs  {ex.Message}");
                return View(new ChangeOrderRequestDetailViewModel());
            }
        }

        /// <summary>
        /// Retrieves and displays the details for editing a fleet associated with a specific change order.
        /// </summary>
        /// <param name="id">The unique identifier for the fleet detail to be edited.</param>
        /// <param name="changeOrderId">The unique identifier for the change order associated with the fleet.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view "_AddEditFleet" populated with the details of the fleet to be edited.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve fleet details for editing based on the provided identifiers.
        /// The retrieved data is deserialized into a ChangeOrderFleetDetailViewModel object.
        /// In case of a successful response, the method will return the "_AddEditFleet" partial view with the populated model.
        /// If no data is found or an exception occurs, the partial view will be returned with an empty ProjectFleetDetailViewModel.
        /// The method also handles error logging and sets a generic internal server error message if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> AddEditFleet(Guid id, Guid changeOrderId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditFleet?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderFleetDetailViewModel projectContractEmployee = JsonConvert.DeserializeObject<ChangeOrderFleetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditFleet", projectContractEmployee);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrder - AddEditFleet  {ex}");
                throw;
            }
            return PartialView("_AddEditFleet", new ProjectFleetDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays the details for editing equipment associated with a specific change order.
        /// </summary>
        /// <param name="id">The unique identifier for the equipment detail to be edited.</param>
        /// <param name="changeOrderId">The unique identifier for the change order associated with the equipment.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view "_AddEditEquipment" populated with the details of the equipment to be edited.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve equipment details for editing based on the provided identifiers.
        /// The retrieved data is deserialized into a ChangeOrderEquipmentDetailViewModel object.
        /// In case of a successful response, the method will return the "_AddEditEquipment" partial view with the populated model.
        /// If no data is found or an exception occurs, the partial view will be returned with an empty ProjectEquipmentDetailViewModel.
        /// The method also handles error logging and sets a generic internal server error message if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> AddEditEquipment(Guid id, Guid changeOrderId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditEquipment?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderEquipmentDetailViewModel changeOrderEquipmentDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderEquipmentDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditEquipment", changeOrderEquipmentDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrder - AddEditEquipment  {ex}");
                throw;
            }
            return PartialView("_AddEditEquipments", new ProjectEquipmentDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays the details for editing haul items associated with a specific change order.
        /// </summary>
        /// <param name="id">The unique identifier for the haul detail to be edited.</param>
        /// <param name="changeOrderId">The unique identifier for the change order associated with the haul.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view "_AddEditHaul" populated with the details of the haul to be edited.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve haul details for editing based on the provided identifiers.
        /// The retrieved data is deserialized into a ChangeOrderHaulDetailViewModel object.
        /// In case of a successful response, the method will return the "_AddEditHaul" partial view with the populated model.
        /// If no data is found or an exception occurs, the partial view will be returned with an empty ProjectEquipmentDetailViewModel.
        /// The method also handles error logging and sets a generic internal server error message if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> AddEditHaul(Guid id, Guid changeOrderId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditHaul?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderHaulDetailViewModel changeOrderHaulDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderHaulDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditHaul", changeOrderHaulDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrder - AddEditHaul  {ex}");
                throw;
            }
            return PartialView("_AddEditHauls", new ProjectEquipmentDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays the details for editing service items associated with a specific change order.
        /// </summary>
        /// <param name="id">The unique identifier for the service detail to be edited.</param>
        /// <param name="changeOrderId">The unique identifier for the change order associated with the service.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view "_AddEditService" populated with the details of the service to be edited.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve service details for editing based on the provided identifiers.
        /// The retrieved data is deserialized into a ChangeOrderServiceDetailViewModel object.
        /// In case of a successful response, the method will return the "_AddEditService" partial view with the populated model.
        /// If no data is found or an exception occurs, the partial view will be returned with an empty ProjectServiceDetailViewModel.
        /// The method also handles error logging and sets a generic internal server error message if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> AddEditService(Guid id, Guid changeOrderId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditService?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderServiceDetailViewModel changeOrderServiceDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderServiceDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditService", changeOrderServiceDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrder - AddEditService  {ex}");
                throw;
            }
            return PartialView("_AddEditServices", new ProjectServiceDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays the details for editing material items associated with a specific change order.
        /// </summary>
        /// <param name="id">The unique identifier for the material detail to be edited.</param>
        /// <param name="changeOrderId">The unique identifier for the change order associated with the material.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view "_AddEditMaterial" populated with the details of the material to be edited.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve material details for editing based on the provided identifiers.
        /// The retrieved data is deserialized into a ChangeOrderMaterialDetailViewModel object.
        /// In case of a successful response, the method will return the "_AddEditMaterial" partial view with the populated model.
        /// If no data is found or an exception occurs, the partial view will be returned with an empty ChangeOrderMaterialDetailViewModel.
        /// The method also handles error logging and sets a generic internal server error message if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> AddEditMaterial(Guid id, Guid changeOrderId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditMaterial?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderMaterialDetailViewModel changeOrderMaterialDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderMaterialDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditMaterial", changeOrderMaterialDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrder - AddEditMaterial  {ex}");
                throw;
            }
            return PartialView("_AddEditMaterial", new ChangeOrderMaterialDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays the details for editing equipment asset items associated with a specific change order.
        /// </summary>
        /// <param name="id">The unique identifier for the asset detail to be edited.</param>
        /// <param name="changeOrderId">The unique identifier for the change order associated with the asset.</param>
        /// <param name="tabType">The type of tab indicating which section of the UI is being edited.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view "_AddEditEquipmentAsset" populated with the details of the asset to be edited.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve asset details for editing based on the provided identifiers.
        /// The retrieved data is deserialized into a ChangeOrderAssetDetailViewModel object.
        /// In case of a successful response, the method will return the "_AddEditEquipmentAsset" partial view with the populated model.
        /// If no data is found or an exception occurs, the partial view will be returned with an empty ChangeOrderAssetDetailViewModel.
        /// The method also handles error logging and sets a generic internal server error message if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> AddEditEquipmentAsset(Guid id, Guid changeOrderId, string tabType, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditAsset?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&tabType=" + tabType + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderAssetDetailViewModel changeOrderAssetDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditEquipmentAsset", changeOrderAssetDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrderRequest - AddEditEquipmentAsset  {ex}");
                throw;
            }
            return PartialView("_AddEditEquipmentAsset", new ChangeOrderAssetDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays the details for editing fleet asset items associated with a specific change order.
        /// </summary>
        /// <param name="id">The unique identifier for the asset detail to be edited.</param>
        /// <param name="changeOrderId">The unique identifier for the change order associated with the asset.</param>
        /// <param name="tabType">The type of tab indicating which section of the UI is being edited.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view "_AddEditFleetAsset" populated with the details of the asset to be edited.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve asset details for editing based on the provided identifiers.
        /// The retrieved data is deserialized into a ChangeOrderAssetDetailViewModel object.
        /// In case of a successful response, the method will return the "_AddEditFleetAsset" partial view with the populated model.
        /// If no data is found or an exception occurs, the partial view will be returned with an empty ChangeOrderAssetDetailViewModel.
        /// The method also handles error logging and sets a generic internal server error message if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> AddEditFleetAsset(Guid id, Guid changeOrderId, string tabType, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditAsset?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&tabType=" + tabType + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderAssetDetailViewModel changeOrderAssetDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditFleetAsset", changeOrderAssetDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrderRequest - AddEditFleetAsset  {ex}");
                throw;
            }
            return PartialView("_AddEditFleetAsset", new ChangeOrderAssetDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays the details for editing haul asset items associated with a specific change order.
        /// </summary>
        /// <param name="id">The unique identifier for the asset detail to be edited.</param>
        /// <param name="changeOrderId">The unique identifier for the change order associated with the asset.</param>
        /// <param name="tabType">The type of tab indicating which section of the UI is being edited.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view "_AddEditHaulAsset" populated with the details of the asset to be edited.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve asset details for editing based on the provided identifiers.
        /// The retrieved data is deserialized into a ChangeOrderAssetDetailViewModel object.
        /// In case of a successful response, the method will return the "_AddEditHaulAsset" partial view with the populated model.
        /// If no data is found or an exception occurs, the partial view will be returned with an empty ChangeOrderAssetDetailViewModel.
        /// The method also handles error logging and sets a generic internal server error message if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> AddEditHaulAsset(Guid id, Guid changeOrderId, string tabType, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditAsset?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&tabType=" + tabType + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderAssetDetailViewModel changeOrderAssetDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditHaulAsset", changeOrderAssetDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrderRequest - AddEditHaulAsset  {ex}");
                throw;
            }
            return PartialView("_AddEditHaulAsset", new ChangeOrderAssetDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays the details for editing service asset items associated with a specific change order.
        /// </summary>
        /// <param name="id">The unique identifier for the asset detail to be edited.</param>
        /// <param name="changeOrderId">The unique identifier for the change order associated with the asset.</param>
        /// <param name="tabType">The type of tab indicating which section of the UI is being edited.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view "_AddEditServiceAsset" populated with the details of the asset to be edited.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve asset details for editing based on the provided identifiers.
        /// The retrieved data is deserialized into a ChangeOrderAssetDetailViewModel object.
        /// In case of a successful response, the method will return the "_AddEditServiceAsset" partial view with the populated model.
        /// If no data is found or an exception occurs, the partial view will be returned with an empty ChangeOrderAssetDetailViewModel.
        /// The method also handles error logging and sets a generic internal server error message if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> AddEditServiceAsset(Guid id, Guid changeOrderId, string tabType, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditAsset?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&tabType=" + tabType + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderAssetDetailViewModel changeOrderAssetDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditServiceAsset", changeOrderAssetDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrderRequest - AddEditServiceAsset  {ex}");
                throw;
            }
            return PartialView("_AddEditServiceAsset", new ChangeOrderAssetDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays the details for editing material asset items associated with a specific change order.
        /// </summary>
        /// <param name="id">The unique identifier for the asset detail to be edited.</param>
        /// <param name="changeOrderId">The unique identifier for the change order associated with the asset.</param>
        /// <param name="tabType">The type of tab indicating which section of the UI is being edited.</param>
        /// <param name="templatechangeOrderId">The unique identifier for the template change order.</param>
        /// <returns>
        /// A partial view "_AddEditMaterialAsset" populated with the details of the asset to be edited.
        /// If the API call is successful and data is returned, the view will be populated with the retrieved details.
        /// If no data is found or an error occurs, an empty view model will be used.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve asset details for editing based on the provided identifiers.
        /// The retrieved data is deserialized into a ChangeOrderAssetDetailViewModel object.
        /// In case of a successful response, the method will return the "_AddEditMaterialAsset" partial view with the populated model.
        /// If no data is found or an exception occurs, the partial view will be returned with an empty ChangeOrderAssetDetailViewModel.
        /// The method also handles error logging and sets a generic internal server error message if an exception occurs.
        /// </remarks>
        public async Task<IActionResult> AddEditMaterialAsset(Guid id, Guid changeOrderId, string tabType, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/AddEditAsset?changeOrderId=" + changeOrderId + "&detailTableId=" + id + "&tabType=" + tabType + "&templatechangeOrderId=" + templatechangeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderAssetDetailViewModel changeOrderAssetDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditMaterialAsset", changeOrderAssetDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"ChangeOrderRequest - AddEditMaterialAsset  {ex}");
                throw;
            }
            return PartialView("_AddEditMaterialAsset", new ChangeOrderAssetDetailViewModel());
        }

        /// <summary>
        /// Saves or updates a job item associated with a change order request.
        /// </summary>
        /// <param name="request">The view model containing the details of the job item to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the operation.
        /// If the operation is successful, the response will contain the updated data.
        /// In case of an error, the response will include an error code and message.
        /// </returns>
        /// <remarks>
        /// This method serializes the job item details into a JSON request body and sends it to the API for saving or updating.
        /// The response from the API is then returned as a JSON object.
        /// If an exception occurs during the process, an internal server error is logged, and the response will indicate a server error.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateJobItem(ChangeOrderRequestItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ChangeOrderRequest/SaveChangeOrderRequestJobItems", requestBody, tokenValue);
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

                _logger.LogError($"ChangeOrderRequest - SaveOrUpdateJobItem  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Edits a specific bid job associated with a change order request.
        /// </summary>
        /// <param name="changeOrderId">The unique identifier of the change order.</param>
        /// <param name="proTempId">The unique identifier of the template project.</param>
        /// <param name="bidClassId">The unique identifier of the bid class.</param>
        /// <param name="bidItemId">The unique identifier of the bid item.</param>
        /// <param name="location">The location from which the request was made, used for redirection.</param>
        /// <returns>
        /// A view of the change order request item with pre-filled data if the operation is successful.
        /// If the operation fails, a new view model with empty data is returned.
        /// In case of an error, the method logs the error and returns a JSON response with the error message.
        /// </returns>
        /// <remarks>
        /// This method retrieves the details of a specific bid job from the API and populates the view model with the data.
        /// The view model is then passed to the view for editing. If the data retrieval fails, an empty view model is returned.
        /// Any exceptions are caught, logged, and a JSON response is returned with an internal server error message.
        /// </remarks>
        public async Task<IActionResult> EditChangeOrderBidJob(Guid changeOrderId, Guid proTempId, Guid bidClassId, Guid bidItemId, string location)
        {
            TempData["location"] = location;
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/EditChangeOrderJobItems?changeOrderId=" + changeOrderId + "&bidClassId=" + bidClassId + "&bidItemId=" + bidItemId + "&templateProjectId=" + proTempId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderRequestItemViewModel changeOrderRequestItemViewModel = JsonConvert.DeserializeObject<ChangeOrderRequestItemViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    changeOrderRequestItemViewModel.RedirectLocation = location;
                    return View("AddChangeOrderRequestItem", changeOrderRequestItemViewModel);
                }
                else
                {
                    return View("AddChangeOrderRequestItem", new ChangeOrderRequestItemViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ChangeOrderRequest - EditChangeOrderBidJob  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a bid job associated with a change order request.
        /// </summary>
        /// <param name="jobBidId">The unique identifier of the job bid to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the delete operation.
        /// </returns>
        /// <remarks>
        /// This method sends a delete request to the API to remove a specific job bid identified by the provided jobBidId.
        /// If the operation is successful, a JSON response with a success status is returned.
        /// In case of an error, the exception is caught, logged, and a JSON response with an internal server error message is returned.
        /// </remarks>
        public async Task<IActionResult> DeleteBidJob(string jobBidId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ChangeOrderRequest/DeleteChangeOrderJobBid?jobBidId=" + jobBidId, tokenValue);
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

                _logger.LogError($"ChangeOrder - DeleteJobBid  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the unit of measurement (UOM) for a customer associated with a specific item code and change order.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer.</param>
        /// <param name="itemCodeId">The unique identifier of the item code.</param>
        /// <param name="changeOrderId">The unique identifier of the change order.</param>
        /// <returns>
        /// A JSON response containing the UOM data for the specified customer, item code, and change order.
        /// If the operation is successful, the data is deserialized and included in the response.
        /// In case of an error, the exception is caught, logged, and a JSON response with the relevant status is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve the UOM for an employee based on the customerId, itemCodeId, and changeOrderId.
        /// If the operation is successful, the data is deserialized and returned in the response.
        /// </remarks>
        public async Task<IActionResult> GetCustomerUOMForEmployee(long customerId, Guid itemCodeId, Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/GetCustomerUOMForEmployee?customerId=" + customerId + "&itemCodeId=" + itemCodeId + "&changeOrderId=" + changeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    ApiResponseModel data = JsonConvert.DeserializeObject<ApiResponseModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"ChangeOrder - GetCustomerUOM  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the unit of measurement (UOM) for a customer associated with a specific item code.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer.</param>
        /// <param name="itemCodeId">The unique identifier of the item code.</param>
        /// <returns>
        /// A JSON response containing the UOM data for the specified customer and item code.
        /// If the operation is successful, the data is deserialized and included in the response.
        /// In case of an error, the exception is caught, logged, and a JSON response with the relevant status is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve the UOM based on the customerId and itemCodeId.
        /// If the operation is successful, the data is deserialized and returned in the response.
        /// </remarks>
        public async Task<IActionResult> GetCustomerUOM(long customerId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetCustomerUOM?customerId=" + customerId + "&itemCodeId=" + itemCodeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    ApiResponseModel data = JsonConvert.DeserializeObject<ApiResponseModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"ChangeOrder - GetCustomerUOM  {ex.Message}");
                return Json(response);
            }
        }

        #region Rate Getting Actions
        /// <summary>
        /// Retrieves the rate details for a specific employee associated with a change order.
        /// </summary>
        /// <param name="changeOrderId">The unique identifier of the change order.</param>
        /// <param name="employeeId">The unique identifier of the employee.</param>
        /// <param name="itemCodeId">The unique identifier of the item code.</param>
        /// <param name="rateId">The unique identifier of the rate.</param>
        /// <param name="extraMarkup">The additional markup to be applied.</param>
        /// <returns>
        /// A JSON response containing the rate details for the specified employee and associated parameters.
        /// If the operation is successful, the data is deserialized and returned in the response.
        /// In case of an error, the exception is caught, logged, and a JSON response with the relevant status is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve the rate details based on the provided parameters.
        /// The response is then deserialized into a <see cref="ProjectEmployeeRateViewModel"/> and returned as JSON.
        /// </remarks>
        public async Task<IActionResult> GetEmployeeRates(Guid changeOrderId, Guid employeeId, Guid itemCodeId, Guid rateId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/GetEmployeeRateForChangeOrder?changeOrderId=" + changeOrderId + "&employeeId=" + employeeId + "&itemCodeId=" + itemCodeId + " &UOMForCustomerAndVendorId=" + rateId + "&extraMarkup=" + extraMarkup, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectEmployeeRateViewModel employeeTitlesRateViewModel = JsonConvert.DeserializeObject<ProjectEmployeeRateViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = employeeTitlesRateViewModel, Code = 200 });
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

                _logger.LogError($"ChangeOrder - GetEmployeeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the raw unit cost for a specific item based on the vendor, item code, and unit of measure.
        /// </summary>
        /// <param name="vendorId">The unique identifier of the vendor.</param>
        /// <param name="itemCodeId">The unique identifier of the item code as a string.</param>
        /// <param name="vendorUOMId">The unique identifier of the unit of measure used by the vendor.</param>
        /// <returns>
        /// A JSON response containing the raw unit cost details.
        /// If the operation is successful, the data is deserialized into a <see cref="ProjectQuoteUOMTypeModel"/> object.
        /// If the response is unsuccessful or no data is returned, a JSON response with a default value of 0 is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve the raw unit cost based on the provided parameters.
        /// The response is then deserialized into a <see cref="ProjectQuoteUOMTypeModel"/> object and returned as JSON.
        /// If an exception occurs, it is caught, logged, and an error response is returned.
        /// </remarks>
        public async Task<IActionResult> GetRawUnitCost(long vendorId, string itemCodeId, string vendorUOMId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetPrice?vendorId=" + vendorId + "&itemCodeId=" + itemCodeId + "&unitOfMeasureId=" + vendorUOMId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectQuoteUOMTypeModel itemDetailViewModel = JsonConvert.DeserializeObject<ProjectQuoteUOMTypeModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { Data = itemDetailViewModel });
                }
                else
                {
                    return Json(new { Data = 0 });
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrderRequest - GetRawUnitCost  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves the unit price for a specific item code based on the change order, vendor, item, vendor unit of measure (UOM),
        /// customer UOM, and additional markup.
        /// </summary>
        /// <param name="changeOrderId">The unique identifier of the change order.</param>
        /// <param name="vendorId">The unique identifier of the vendor.</param>
        /// <param name="itemId">The unique identifier of the item.</param>
        /// <param name="vendorUOMId">The unique identifier of the vendor's unit of measure.</param>
        /// <param name="customerUOMId">The unique identifier of the customer's unit of measure.</param>
        /// <param name="extraMarkup">The additional markup to be applied to the unit price.</param>
        /// <returns>
        /// A JSON response containing the unit price details serialized into a <see cref="ProjectQuoteUOMTypeModel"/> object.
        /// If the response is successful, the unit price is returned as part of the JSON response.
        /// If the response is unsuccessful, the original API response is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve the unit price based on the provided parameters.
        /// The response is then deserialized into a <see cref="ProjectQuoteUOMTypeModel"/> object and returned as JSON.
        /// If an exception occurs, it is caught, logged, and an error response is returned.
        /// </remarks>
        public async Task<IActionResult> GetItemCodeRates(Guid changeOrderId, long vendorId, Guid itemId, Guid vendorUOMId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/GetUnitPriceForItem?changeOrderId=" + changeOrderId + "&vendorId=" + vendorId + "&itemId=" + itemId + "&vendorUOMId=" + vendorUOMId + "&customerUOMId=" + customerUOMId + "&extraMarkup=" + extraMarkup, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectQuoteUOMTypeModel unitPrice = JsonConvert.DeserializeObject<ProjectQuoteUOMTypeModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //decimal unitPrice = JsonConvert.DeserializeObject<decimal>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = unitPrice, Code = 200 });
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

                _logger.LogError($"ChangeOrder - GetItemCodeRates  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the raw unit cost for a specific assigned asset based on the asset's assignment ID and customer ID.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <param name="customerId">The unique identifier of the customer.</param>
        /// <returns>
        /// A JSON response containing the asset details serialized into a <see cref="ProjectAssetDetailViewModel"/> object.
        /// If the response is successful, the asset details are returned as part of the JSON response.
        /// If the response is unsuccessful, a JSON object with Data set to 0 is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve the raw unit cost for the specified assigned asset.
        /// The response is then deserialized into a <see cref="ProjectAssetDetailViewModel"/> object and returned as JSON.
        /// If an exception occurs, it is caught, logged, and an error response is returned.
        /// </remarks>
        public async Task<IActionResult> GetRawUnitCostForAsset(Guid assignAssetId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/GetRawUnitCostForAsset?assignAssetId=" + assignAssetId + "&customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectAssetDetailViewModel model = JsonConvert.DeserializeObject<ProjectAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { Data = model });
                }
                else
                {
                    return Json(new { Data = 0 });
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrderRequest - GetRawUnitCostForAsset  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves the unit price for a specified asset within a change order, based on the asset's assignment ID, customer unit of measure (UOM), and an additional markup.
        /// </summary>
        /// <param name="changeOrderId">The unique identifier of the change order.</param>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <param name="customerUOMId">The unique identifier of the customer unit of measure.</param>
        /// <param name="extraMarkup">The additional markup percentage to be applied to the unit price.</param>
        /// <returns>
        /// A JSON response containing the unit price details serialized into a <see cref="ProjectQuoteUOMTypeModel"/> object.
        /// If the response is successful, the unit price details are returned as part of the JSON response with a status code of 200.
        /// If the response is unsuccessful, the original API response is returned as JSON.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve the unit price for the specified asset, including any extra markup.
        /// The response is deserialized into a <see cref="ProjectQuoteUOMTypeModel"/> object and returned as JSON.
        /// If an exception occurs, it is caught, logged, and an error response is returned.
        /// </remarks>
        public async Task<IActionResult> GetUnitPriceForAsset(Guid changeOrderId, Guid assignAssetId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/GetUnitPriceForAsset?changeOrderId=" + changeOrderId + "&assignAssetId=" + assignAssetId + "&customerUOMId=" + customerUOMId + "&extraMarkup=" + extraMarkup, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectQuoteUOMTypeModel unitPrice = JsonConvert.DeserializeObject<ProjectQuoteUOMTypeModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = unitPrice, Code = 200 });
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

                _logger.LogError($"ChangeOrderRequest - GetUnitPriceForAsset  {ex}");
                return Json(response);
            }
        }
        #endregion

        /// <summary>
        /// Approves or rejects a change order request based on the specified status and optional reason.
        /// </summary>
        /// <param name="id">The unique identifier of the change order request.</param>
        /// <param name="status">The approval status of the change order request. A value indicating whether the request is approved or rejected.</param>
        /// <param name="reason">Optional. The reason for rejecting the change order request. Ignored if the status indicates approval.</param>
        /// <param name="changeOrderInvoiceType">Optional. The type of invoice associated with the change order request. Defaults to 1 if not provided.</param>
        /// <returns>
        /// A JSON response indicating the result of the approval or rejection process.
        /// If the response is successful (HTTP status code 200 OK), it contains the response data from the API.
        /// If the response is unsuccessful, it contains the original API response.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API to update the approval status of a change order request.
        /// The request body is serialized into a <see cref="ApproveRejectProjectViewModel"/> object.
        /// The API response is returned as JSON. If an exception occurs, it is logged and an error response is returned.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ChangeOrderRequestApproveReject(List<Guid> coidS, int status, string reason = "", int changeOrderInvoiceType = 1)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectProjectViewModel approveRejectViewModel = new ApproveRejectProjectViewModel
                {
                    IdSList = coidS,
                    ApprovedStatus = status,
                    RejectReason = reason,
                    ProjectInvoiceType = changeOrderInvoiceType,
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ChangeOrderRequest/ChangeOrderRequestApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    // Create a single message
                    StringBuilder finalmessage = new StringBuilder();

                    // Single Grid Approve / Reject
                    if (jtAmodal.Count == 1)
                    {
                        response.Code = jtAmodal.FirstOrDefault().Code;
                        response.Message = jtAmodal.FirstOrDefault().Message;
                        return Json(response);
                    }
                    else // Multiple Approve / Reject 
                    {
                        if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                        {
                            var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                            response.Code = (int)HttpStatusCode.OK;
                            response.Message = $"Change Order(s): \"{ApprovedName}\" status changed to {statusText} successfully.";
                        }
                        else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                        {
                            foreach (var item in jtAmodal)
                            {
                                finalmessage.AppendLine($"Change Order : \"{item.Name}\" status change failed. Reason: {item.Message}");
                            }
                            response.Code = (int)HttpStatusCode.FailedDependency;
                            response.Message = finalmessage.ToString();
                        }
                        else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                        {
                            var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                            var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));

                            foreach (var item in jtAmodal)
                            {
                                if (item.Status == 1) // Approved
                                {
                                    if (!string.IsNullOrEmpty(ApprovedName))
                                    {
                                        finalmessage.AppendLine($"Change Order : \"{item.Name}\" status changed to {statusText} successfully.");
                                    }
                                }
                                else if (item.Status == 3) // Failed
                                {
                                    if (!string.IsNullOrEmpty(FailedName))
                                    {
                                        finalmessage.AppendLine($"Change Order : \"{item.Name}\" status change failed. Reason: {item.Message}");
                                    }
                                }
                            }
                            // Set the final message to the response object
                            response.Message = finalmessage.ToString();
                            response.Code = (int)HttpStatusCode.Ambiguous;  // Or the appropriate status code
                        }
                    }
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrder - ProjectApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects a customer request based on the specified status and optional reason.
        /// </summary>
        /// <param name="id">The unique identifier of the customer request.</param>
        /// <param name="status">The approval status of the customer request. A value indicating whether the request is approved or rejected.</param>
        /// <param name="reason">Optional. The reason for rejecting the customer request. Ignored if the status indicates approval.</param>
        /// <returns>
        /// A JSON response indicating the result of the approval or rejection process.
        /// If the response is successful (HTTP status code 200 OK), it contains the response data from the API.
        /// If the response is unsuccessful, it contains the original API response.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API to update the approval status of a customer request.
        /// The request body is serialized into a <see cref="ApproveRejectViewModel"/> object.
        /// The API response is returned as JSON. If an exception occurs, it is logged and an error response is returned.
        /// </remarks>
        [ValidateUserPermission("Customer Approval/Reject")]
        public async Task<IActionResult> CustomerApproveReject(Guid id, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    Id = id,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ChangeOrderRequest/ChangeOrderRequestCustomerApprovedStatus", requestBody, tokenValue);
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
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ChangeOrderRequest - CustomerApproveReject  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Updates the status of a change order request based on the provided details.
        /// </summary>
        /// <param name="model">The model containing details for updating the change order request status.</param>
        /// <returns>
        /// A JSON response indicating the result of the status update.
        /// If the update is successful (HTTP status code 200 OK), the response contains the redirect location from the model.
        /// If the update is unsuccessful, the response contains the original API response.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API to update the status of a change order request.
        /// The request body is serialized into a <see cref="ChangeOrderRequestDetailViewModel"/> object.
        /// The API response is returned as JSON. If an exception occurs, it is logged and an error response is returned.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> UpdateChangeOrderRequestStatus(ChangeOrderRequestDetailViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(model, Formatting.Indented);
                response = await _apiHelper.PostAsync("ChangeOrderRequest/UpdateChangeOrderRequestStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    response.Data = model.RedirectLocation;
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

                _logger.LogError($"ChangeOrderRequest - UpdateChangeOrderRequestStatus  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the quote options view for a given change order.
        /// </summary>
        /// <param name="changeOrderId">The unique identifier of the change order.</param>
        /// <returns>
        /// A view that allows users to choose quote options for the specified change order.
        /// If an exception occurs, a new instance of <see cref="ChangeOrderQuoteFormatViewModel"/> is returned to the view.
        /// </returns>
        /// <remarks>
        /// This method initializes a <see cref="ChangeOrderQuoteFormatViewModel"/> with the provided <paramref name="changeOrderId"/> and returns the view.
        /// If an exception occurs, it is logged and a new, empty view model is passed to the view.
        /// </remarks>
        [ValidateUserPermission("Send Quote")]
        public async Task<IActionResult> QuoteOptions(Guid changeOrderId)
        {
            try
            {
                ChangeOrderQuoteFormatViewModel quoteOptionsView = new ChangeOrderQuoteFormatViewModel
                {
                    ChangeOrderId = changeOrderId
                };
                return View(quoteOptionsView);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequest - QuoteOptions  {ex}");
                return View(new ChangeOrderQuoteFormatViewModel());
            }
        }

        /// <summary>
        /// Generates a PDF quote based on the provided model and sends it to the server for further processing.
        /// </summary>
        /// <param name="model">The view model containing information for generating the quote PDF.</param>
        /// <returns>
        /// A JSON response indicating the result of the operation. If the PDF is successfully generated and sent,
        /// it returns a JSON response with the result from the server. If an error occurs, it logs the error and returns
        /// the "QuoteOptions" view with a new <see cref="ChangeOrderQuoteFormatViewModel"/> instance.
        /// </returns>
        /// <remarks>
        /// This method uses Rotativa to generate a PDF file from a view based on the provided model.
        /// It checks if the quote is for subtotal only or includes item details and generates the PDF accordingly.
        /// The generated PDF is sent to the server for processing through an API call. The response from the server is
        /// used to update TempData and return a JSON response.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception and returns the "QuoteOptions" view if an error occurs.</exception>
        public async Task<IActionResult> QuoteOptionPdf(ChangeOrderQuoteFormatViewModel model)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ChangeOrderQuoteFormatViewModel quoteFormatViewModel = new ChangeOrderQuoteFormatViewModel();
                ViewAsPdf pdf = null;
                byte[] data = null;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/GetQuoteDetail?changeOrderId=" + model.ChangeOrderId + "&isSubTotalOnly=" + model.IsSubTotalOnly, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    quoteFormatViewModel = JsonConvert.DeserializeObject<ChangeOrderQuoteFormatViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                }
                if (quoteFormatViewModel != null)
                {
                    if (model.IsSubTotalOnly)
                    {
                        pdf = new ViewAsPdf("SubTotalOnly", quoteFormatViewModel)
                        {
                            FileName = "Quotes.pdf",
                            PageSize = Rotativa.AspNetCore.Options.Size.A4,
                            PageMargins = { Left = 0, Right = 0 }
                        };
                        data = await pdf.BuildFile(_actionContext.ActionContext);
                    }
                    else
                    {
                        pdf = new ViewAsPdf("WithItemDetails", quoteFormatViewModel)
                        {
                            FileName = "Quotes.pdf",
                            PageSize = Rotativa.AspNetCore.Options.Size.A4,
                            PageMargins = { Left = 0, Right = 0 }
                        };
                        data = await pdf.BuildFile(_actionContext.ActionContext);
                    }
                }
                if (data != null)
                {
                    ChangeOrderQuoteOptionsViewModel quoteOptionsViewModel = new ChangeOrderQuoteOptionsViewModel
                    {
                        ChangeOrderId = model.ChangeOrderId,
                        IsSubTotalOnly = model.IsSubTotalOnly,
                        PdfFileBytes = data
                    };

                    string requestBody = JsonConvert.SerializeObject(quoteOptionsViewModel, Formatting.Indented);
                    response = await _apiHelper.PostAsync("ChangeOrderRequest/SendQuoteTemplate", requestBody, tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK)
                    {
                        TempData["Message"] = response.Message;
                        return Json(response);
                    }
                    else
                    {
                        TempData["Message"] = response.Message;
                        return Json(response);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequest - QuoteOptionPdf  {ex}");
                return View("QuoteOptions", new ChangeOrderQuoteFormatViewModel());
            }
        }

        #region Loading Templates Action 
        /// <summary>
        /// Retrieves and displays the template data for a specified change order and template ID.
        /// </summary>
        /// <param name="temlateId">The ID of the template to retrieve data for.</param>
        /// <param name="changeOrderId">The ID of the change order associated with the template.</param>
        /// <returns>
        /// A view containing the details of the change order request item based on the retrieved template data.
        /// If the data retrieval is successful, it returns a view with the populated <see cref="ChangeOrderRequestItemViewModel"/>.
        /// If the data is not found or an error occurs, it returns the view with a new instance of <see cref="ChangeOrderRequestItemViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to load the change order template data based on the provided template and change order IDs.
        /// If successful, it deserializes the response data into a <see cref="ChangeOrderRequestItemViewModel"/> and displays it in the "AddChangeOrderRequestItem" view.
        /// If an error occurs or the data is not found, it logs the error and returns the view with a default <see cref="ChangeOrderRequestItemViewModel"/>.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception and returns a JSON response with an internal server error if an error occurs.</exception>
        public async Task<IActionResult> GetTemplateData(Guid temlateId, Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/LoadChangeOrderTemplate?templateId=" + temlateId + "&changeOrderId=" + changeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderRequestItemViewModel changeOrderRequestItemViewModel = JsonConvert.DeserializeObject<ChangeOrderRequestItemViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("AddChangeOrderRequestItem", changeOrderRequestItemViewModel);
                }
                else
                {
                    return View("AddChangeOrderRequestItem", new ChangeOrderRequestItemViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequest - GetTemplateData  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the template data for a specified change order and template ID related to bid jobs.
        /// </summary>
        /// <param name="temlateId">The ID of the template to retrieve data for.</param>
        /// <param name="changeOrderId">The ID of the change order associated with the template.</param>
        /// <returns>
        /// A view containing the details of the change order request for bid jobs based on the retrieved template data.
        /// If the data retrieval is successful, it returns a view with the populated <see cref="ChangeOrderRequestDetailViewModel"/>.
        /// If the data is not found or an error occurs, it returns the view with a new instance of <see cref="ChangeOrderRequestDetailViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to load the change order template data for bid jobs based on the provided template and change order IDs.
        /// If successful, it deserializes the response data into a <see cref="ChangeOrderRequestDetailViewModel"/> and displays it in the "AddChangeOrderBidJobs" view.
        /// If an error occurs or the data is not found, it logs the error and returns the view with a default <see cref="ChangeOrderRequestDetailViewModel"/>.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception and returns a JSON response with an internal server error if an error occurs.</exception>
        public async Task<IActionResult> GetTemplateDataForBidJob(Guid temlateId, Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/LoadChangeOrderTaskTemplate?templateId=" + temlateId + "&changeOrderId=" + changeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderRequestDetailViewModel changeOrderRequestItemViewModel = JsonConvert.DeserializeObject<ChangeOrderRequestDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("AddChangeOrderBidJobs", changeOrderRequestItemViewModel);
                }
                else
                {
                    return View("AddChangeOrderBidJobs", new ChangeOrderRequestDetailViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderRequest - GetTemplateDataForBidJob  {ex}");
                return Json(response);
            }
        }

        #endregion
        /// <summary>
        /// Retrieves the details of a project based on the provided project ID.
        /// </summary>
        /// <param name="projectId">The ID of the project to retrieve details for.</param>
        /// <returns>
        /// A JSON response containing the project details.
        /// If the data retrieval is successful, it returns a JSON response with a <see cref="ChangeOrderRequestViewModel"/> containing the project details.
        /// If the data retrieval fails or an error occurs, it returns a JSON response with the failure status.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to fetch the details of the project associated with the specified project ID.
        /// If successful, it deserializes the response data into a <see cref="ChangeOrderRequestViewModel"/> and includes it in the JSON response.
        /// If an error occurs during the process, it logs the exception and returns a JSON response indicating the failure.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception and returns a JSON response with an error message if an error occurs.</exception>
        public async Task<IActionResult> GetProjectDetail(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/GetProjectDetail?projectId=" + projectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    ChangeOrderRequestViewModel data = JsonConvert.DeserializeObject<ChangeOrderRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"ChangeOrderRequestController - GetCustomerDetails  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the Change Order Billing view with dynamic grid columns based on user permissions.
        /// </summary>
        /// <returns>
        /// The view for Change Order Billing with dynamic grid columns.
        /// If the grid columns are successfully retrieved, they are set in the `ViewBag` to be used in the view.
        /// If the retrieval fails, the `ViewBag` is set to `null`.
        /// </returns>
        /// <remarks>
        /// This method fetches the dynamic grid column configuration for the Change Order Billing grid using an API call.
        /// The column configuration is then stored in the `ViewBag.CloumnList` to be used in the view for rendering grid columns.
        /// If the API call fails or no data is returned, `ViewBag.CloumnList` is set to `null`.
        /// The method is protected by the `ValidateUserPermission` attribute to ensure that only users with the "ChangeOrder Billing" permission can access it.
        /// </remarks>
        /// <exception cref="Exception">Does not explicitly handle exceptions, but will propagate them if they occur.</exception>
        [ValidateUserPermission("ChangeOrder Billing")]
        public async Task<IActionResult> ChangeOrderBilling()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ChangeOrderBillingGrid", tokenValue);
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
        /// Saves the dynamic grid column configuration for the Change Order Billing grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation.
        /// If the column list is empty, a response with data set to `0` is returned.
        /// Otherwise, a response from the API call is returned.
        /// </returns>
        /// <remarks>
        /// This method creates an instance of <see cref="AddGirdColumn"/> to hold the grid column configuration and the grid name.
        /// It then serializes this instance into a JSON request body and sends it to the API to save the grid configuration.
        /// The response from the API call is returned as JSON.
        /// If an exception occurs during the process, it is logged, and a JSON response with the exception details is returned.
        /// </remarks>
        /// <exception cref="Exception">Logs and returns the exception details if an error occurs.</exception>
        public async Task<IActionResult> SaveGridColumnChangeOrderBillingDynamic(List<GridColumn> columnList)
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
                agc.GridName = "ChangeOrderBillingGrid";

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
                _logger.LogError($"ChangeOrderRequest - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the Change Order Billing grid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the grid column configuration.
        /// If the API call is successful and data is available, it returns the configuration.
        /// Otherwise, it returns the response from the API call, even if no data is found.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to get the grid column configuration for the specified grid name.
        /// The grid name used in the request is "ChangeOrderBillingGrid".
        /// The response from the API call is returned as JSON.
        /// If an exception occurs during the process, it is logged, and a JSON response with the exception details is returned.
        /// </remarks>
        /// <exception cref="Exception">Logs and returns the exception details if an error occurs.</exception>
        public async Task<IActionResult> GetGridColumnChangeOrderBillingDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ChangeOrderBillingGrid", tokenValue);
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
                _logger.LogError($"ChangeOrderRequest - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves data for Change Order Billing based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters for pagination, sorting, and filtering.</param>
        /// <param name="SearchText">The search text used to filter the billing data.</param>
        /// <returns>
        /// A JSON response containing the filtered and paginated Change Order Billing data.
        /// If the API call is successful, it returns a <see cref="DataSourceResult"/> object with the data and total count.
        /// If the API call fails or no data is found, it returns <c>false</c>.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the search text and data source request parameters,
        /// serializes it to JSON, and sends it to the API for processing.
        /// The response from the API is then deserialized into a <see cref="ChangeOrderBillingViewModellData"/> object.
        /// If successful, it returns the data as a <see cref="DataSourceResult"/> object, including pagination information.
        /// If an exception occurs during the process, it logs the error and returns a JSON response with the exception details.
        /// </remarks>
        /// <exception cref="Exception">Logs and returns the exception details if an error occurs during the process.</exception>
        [HttpPost]
        public async Task<IActionResult> GetChangeOrderBilling([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("ChangeOrderRequest/GetChangeOrderBilling", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderBillingViewModellData objDataResponse = JsonConvert.DeserializeObject<ChangeOrderBillingViewModellData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"ChangeOrderRequest - GetChangeOrderBilling  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves data for bid tickets billed out based on the provided change order ID and search text.
        /// </summary>
        /// <param name="request">The data source request parameters for pagination, sorting, and filtering.</param>
        /// <param name="changeOrderId">The unique identifier for the change order.</param>
        /// <param name="SearchText">The search text used to filter the bid tickets data.</param>
        /// <returns>
        /// A JSON response containing the filtered and paginated bid tickets data.
        /// If the API call is successful, it returns a <see cref="DataSourceResult"/> object with the data and total count.
        /// It also stores the project amount, invoice total, and remaining amount in <see cref="TempData"/>.
        /// If the API call fails or no data is found, it returns <c>false</c>.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the change order ID, search text, and data source request parameters,
        /// serializes it to JSON, and sends it to the API for processing.
        /// The response from the API is then deserialized into a <see cref="BidTicketsBilledOutViewModellData"/> object.
        /// If successful, it returns the data as a <see cref="DataSourceResult"/> object, including pagination information.
        /// It also updates <see cref="TempData"/> with the project amount, invoice total, and remaining amount.
        /// If an exception occurs during the process, it logs the error and returns a JSON response with the exception details.
        /// </remarks>
        /// <exception cref="Exception">Logs and returns the exception details if an error occurs during the process.</exception>
        [HttpPost]
        public async Task<IActionResult> GetBidTicketsBilledOut([DataSourceRequest] DataSourceRequest request, Guid changeOrderId, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    Id = changeOrderId,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ChangeOrderRequest/GetBidTicketsBilledOut", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BidTicketsBilledOutViewModellData objDataResponse = JsonConvert.DeserializeObject<BidTicketsBilledOutViewModellData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
                    TempData["ProjectAmoount"] = objDataResponse.ProjectTotal;
                    TempData["InvoiceTotal"] = objDataResponse.InvoiceTotal;
                    TempData["RemainigAmount"] = objDataResponse.ProjectTotal - objDataResponse.InvoiceTotal;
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

                _logger.LogError($"ChangeOrder - GetBidTicketsBilledOut  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Loads the bid tickets billed out view for a specific change order ID.
        /// </summary>
        /// <param name="changeOrderId">The unique identifier for the change order.</param>
        /// <returns>
        /// The view for bid tickets billed out, with data from the API.
        /// If the API call is successful, it populates <see cref="ViewBag"/> with column configurations for review and invoiced tickets,
        /// and <see cref="TempData"/> with project and invoice totals, as well as the remaining amount and invoice type.
        /// If the API call fails or no data is found, it sets default values in <see cref="TempData"/> and returns the view with these defaults.
        /// </returns>
        /// <remarks>
        /// This method performs two API calls:
        /// 1. Retrieves grid view column configurations for review and invoiced tickets and sets them in <see cref="ViewBag"/>.
        /// 2. Retrieves bid tickets billed out amounts and sets them in <see cref="TempData"/>.
        /// The view will use these values to display the relevant information to the user.
        /// If an exception occurs or the data is not found, it ensures that default values are set in <see cref="TempData"/>.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API calls.</exception
        public async Task<IActionResult> BidTicketsBilledOut(Guid changeOrderId)
        {
            ViewBag.ChangeOrderId = changeOrderId;
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            var colresponse = await _apiHelper.GetAsync("Common/GetMultiGridViewColumnDynamic?gridNames=ChangeOrderBillingReviewTickets,ChangeOrderBillingInvoicedTickets", tokenValue);
            if (colresponse.Code == (int)HttpStatusCode.OK && colresponse.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(colresponse.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                var reviewTickets = gcdv.Where(p => p.GridName == "ChangeOrderBillingReviewTickets").ToList();
                var billingInvoicedTickets = gcdv.Where(p => p.GridName == "ChangeOrderBillingInvoicedTickets").ToList();
                ViewBag.ColumnReviewTickets = reviewTickets;
                ViewBag.ColumnInvoicedTickets = billingInvoicedTickets;
            }
            else
            {
                ViewBag.ColumnReviewTickets = null;
                ViewBag.ColumnInvoicedTickets = null;
            }

            response = await _apiHelper.GetAsync("ChangeOrderRequest/GetBidTicketsBilledOutAmount?changeOrderId=" + changeOrderId, tokenValue);

            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                BidTicketsBilledOutAmount bidTicketsBilledOutAmount = JsonConvert.DeserializeObject<BidTicketsBilledOutAmount>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                TempData["ProjectAmoount"] = bidTicketsBilledOutAmount.ProjectTotal.ToString("0.00");
                TempData["InvoiceTotal"] = bidTicketsBilledOutAmount.InvoiceTotal.ToString("0.00");
                TempData["RemainigAmount"] = (bidTicketsBilledOutAmount.ProjectTotal - bidTicketsBilledOutAmount.InvoiceTotal).ToString("0.00");
                TempData["InvoiceType"] = bidTicketsBilledOutAmount.InvoiceType;
                return View();
            }
            else
            {
                TempData["ProjectAmoount"] = 0.00;
                TempData["InvoiceTotal"] = 0.00;
                TempData["RemainigAmount"] = 0.00;
                TempData["InvoiceType"] = null;
                return View();
            }
        }

        /// <summary>
        /// Retrieves a list of project name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of project name as select list items.
        /// If the operation is successful, the response will include the project names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of project name from the "Common/ProjectNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> ProjectNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectNameFilter", tokenValue);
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
                _logger.LogError($"ChangeOrder - ProjectNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of change order name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of change order name as select list items.
        /// If the operation is successful, the response will include the change order names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of change order names from the "ChangeOrderRequest/ChangeOrderNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> ChangeOrderNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/ChangeOrderNameFilter", tokenValue);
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
                _logger.LogError($"ChangeOrderRequest - ChangeOrderNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of change order project name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of change order project name as select list items.
        /// If the operation is successful, the response will include the change order project names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of change order project names from the "ChangeOrderRequest/ChangeOrderProjectNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> ChangeOrderProjectNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/ChangeOrderProjectNameFilter", tokenValue);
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
                _logger.LogError($"ChangeOrderRequest - ChangeOrderProjectNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of change order customer name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of change order customer names as select list items.
        /// If the operation is successful, the response will include the change order customer names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of change order customer names from the "ChangeOrderRequest/ChangeOrderCustomerNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> ChangeOrderCustomerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/ChangeOrderCustomerNameFilter", tokenValue);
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
                _logger.LogError($"ChangeOrderRequest - ChangeOrderCustomerNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of change order contact name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of change order contact names as select list items.
        /// If the operation is successful, the response will include the hange order contact names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of change order contact names from the "ChangeOrderRequest/ChangeOrderContactNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> ChangeOrderContactNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderRequest/ChangeOrderContactNameFilter", tokenValue);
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
                _logger.LogError($"ChangeOrderRequest - ChangeOrderContactNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetInvoiceTicketList([DataSourceRequest] DataSourceRequest request, Guid changeOrderId, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    Id = changeOrderId,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ChangeOrderRequest/GetInvoiceTicketList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BidTicketsBilledOutViewModellData objDataResponse = JsonConvert.DeserializeObject<BidTicketsBilledOutViewModellData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
                    TempData["ProjectAmoount"] = objDataResponse.ProjectTotal.ToString("0.00");
                    TempData["InvoiceTotal"] = objDataResponse.InvoiceTotal.ToString("0.00");
                    TempData["RemainigAmount"] = (objDataResponse.ProjectTotal - objDataResponse.InvoiceTotal).ToString("0.00");
                    return Json(result);
                }
                else
                {
                    TempData["ProjectAmoount"] = 0.00;
                    TempData["InvoiceTotal"] = 0.00;
                    TempData["RemainigAmount"] = 0.00;
                    TempData["InvoiceType"] = null;
                    return Json(false);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ChangeOrderRequest - GetInvoiceTicketList  {ex.Message}");
                return Json(response);
            }
        }

        public byte[] FileContents { get; set; }

        public async Task<ActionResult> ExportProjectsAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText)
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

            response = await _apiHelper.PostAsync("ChangeOrderRequest/GetChangeOrderRequests", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                ChangeOrderRequestListViewModelData objDataResponse = JsonConvert.DeserializeObject<ChangeOrderRequestListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Project Name", typeof(string));
                dataTable.Columns.Add("Change Order Name", typeof(string));
                dataTable.Columns.Add("Customer", typeof(string));
                dataTable.Columns.Add("Total Cost ($)", typeof(string));
                dataTable.Columns.Add("Total Quote ($)", typeof(string));
                dataTable.Columns.Add("Created Date", typeof(string));
                dataTable.Columns.Add("Project Type", typeof(string));
                dataTable.Columns.Add("Invoice Billing Type", typeof(string));
                dataTable.Columns.Add("Status", typeof(string));
                dataTable.Columns.Add("Contact Name", typeof(string));
                dataTable.Columns.Add("Customer Received Date", typeof(string));
                dataTable.Columns.Add("Customer Approval", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[12];
                    values[0] = item.ProjectName;
                    values[1] = item.ChangeOrderName;
                    values[2] = item.CustomerName;
                    values[3] = item.TotalCost;
                    values[4] = item.TotalQuote;
                    values[5] = item.CreatedDate.ToString("MM-dd-yyyy");
                    values[6] = item.ProjectType;
                    values[7] = item.InvoiceType;
                    values[8] = item.ApprovedStatusText;
                    values[9] = item.ContactPersonName;
                    values[10] = item.CustomerReceivedDate?.ToString("MM-dd-yyyy");
                    values[11] = item.CustomerApprovedStatusText;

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
                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ChangeOrder.xlsx");
            }
            else
            {
                return null;
            }
        }


        public async Task<ActionResult> ExportCOBillAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText)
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

            response = await _apiHelper.PostAsync("ChangeOrderRequest/GetChangeOrderBilling", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                ChangeOrderBillingViewModellData objDataResponse = JsonConvert.DeserializeObject<ChangeOrderBillingViewModellData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("ChangeOrder Name", typeof(string));
                dataTable.Columns.Add("Project Name", typeof(string));
                dataTable.Columns.Add("Tickets", typeof(string));
                dataTable.Columns.Add("Total ($)", typeof(string));
                dataTable.Columns.Add("Cost ($)", typeof(string));
                dataTable.Columns.Add("Margin (%)", typeof(string));
                dataTable.Columns.Add("Current Total ($)", typeof(string));
                dataTable.Columns.Add("Current Cost ($)", typeof(string));
                dataTable.Columns.Add("Current Profit Margin (%)", typeof(string));
                dataTable.Columns.Add("Remaining Total ($)", typeof(string));
                dataTable.Columns.Add("Remaining Cost ($)", typeof(string));
                dataTable.Columns.Add("Total Billed Out ($)", typeof(string));
                dataTable.Columns.Add("Remaining Bill Out ($)", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[13];
                    values[0] = item.ChangeOrderName;
                    values[1] = item.ProjectName;
                    values[2] = item.Tickets;
                    values[3] = item.ProjectTotal;
                    values[4] = item.ProjectCost;
                    values[5] = item.Profitmargin;
                    values[6] = item.CurrentProjectTotal;
                    values[7] = item.CurrentProjectCost;
                    values[8] = item.CurrentProfitMargin;
                    values[9] = item.RemainingTotal;
                    values[10] = item.RemainingCost;
                    values[11] = item.TotalBilledOut;
                    values[12] = item.RemainingBillOut;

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
                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ChangeOrderBilling.xlsx");
            }
            else
            {
                return null;
            }
        }

    }
}
