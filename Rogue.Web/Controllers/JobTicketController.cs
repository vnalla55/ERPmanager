using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class JobTicketController : Controller
    {
        private readonly ILogger<JobTicketController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IMemoryCache _memoryCache;

        public JobTicketController(ILogger<JobTicketController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, HttpClient httpClient, IWebHostEnvironment webHostEnvironment, IMemoryCache memoryCache)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _httpClient = httpClient;
            _webHostEnvironment = webHostEnvironment;
            _memoryCache = memoryCache;
        }

        /// <summary>
        /// Displays the index page for job tickets, invoice trackers, and approved job tickets with dynamic grid columns based on user permissions and filter parameters.
        /// </summary>
        /// <param name="isListlocation">A string indicating the location for list display. This parameter is stored in TempData for use in the view.</param>
        /// <param name="isApprovedTickets">An integer indicating the approval status of tickets. Default is -1. This parameter is stored in TempData for use in the view.</param>
        /// <param name="tab">A string representing the current tab to be displayed. Default is "p1". This parameter is stored in TempData for use in the view.</param>
        /// <returns>
        /// The view for the index page, populated with dynamic grid columns and other parameters. It retrieves grid column data from the API for various grid names and
        /// stores them in ViewBag for rendering. If the API call is successful, the data is converted into a list of `GridViewColumnDynamicViewModel` and stored in
        /// ViewBag. If the API call fails or returns no data, the ViewBag is set to null. The ViewBag properties are used in the view to dynamically render the grids.
        /// </returns>
        /// <remarks>
        /// This method performs multiple GET requests to the API to fetch dynamic grid column configurations for different grids: "JobTicket", "InvoiceTracker", and
        /// "JobTicketApproved". Each response is processed and stored in ViewBag properties to be used for rendering the grid columns in the view. The method also
        /// stores additional parameters in TempData for use in the view. It handles scenarios where API responses may be null or fail and ensures proper error handling.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation, int isApprovedTickets = -1, string tab = "p1")
        {
            TempData["IsListLocation"] = isListlocation;
            TempData["TabLocation"] = tab;
            TempData["IsApprovedTickets"] = isApprovedTickets;
            //ViewBag.IsApprovefilterShow = isApprovedTickets == 2 ? 2 : 1;

            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=JobTicket", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
                ViewBag.JobTicketHighlightedColumn = gcdv
                     .Where(p => p.GridName == GridNamesEnum.JobTicket.ToString() && p.IsSortApplicable == true)
                     .Select(p => p.ColumnName)
                     .FirstOrDefault();
                ViewBag.JobTicketSortDirection = gcdv
                         .Where(p => p.GridName == GridNamesEnum.JobTicket.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.SortDirection)
                         .FirstOrDefault();
            }
            else
            {
                ViewBag.CloumnList = null;
            }

            var response1 = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=InvoiceTracker", tokenValue);
            if (response1.Code == (int)HttpStatusCode.OK && response1.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response1.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnListInvoiceTracker = gcdv;
                ViewBag.InvoiceTrackerHighlightedColumn = gcdv
                   .Where(p => p.GridName == GridNamesEnum.InvoiceTracker.ToString() && p.IsSortApplicable == true)
                   .Select(p => p.ColumnName)
                   .FirstOrDefault();
                ViewBag.InvoiceTrackerSortDirection = gcdv
                         .Where(p => p.GridName == GridNamesEnum.InvoiceTracker.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.SortDirection)
                         .FirstOrDefault();
            }
            else
            {
                ViewBag.CloumnListInvoiceTracker = null;
            }

            var response2 = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=JobTicketApproved", tokenValue);
            if (response2.Code == (int)HttpStatusCode.OK && response2.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response2.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnListApproved = gcdv;
                ViewBag.JobTicketApprovedHighlightedColumn = gcdv
                   .Where(p => p.GridName == GridNamesEnum.JobTicketApproved.ToString() && p.IsSortApplicable == true)
                   .Select(p => p.ColumnName)
                   .FirstOrDefault();
                ViewBag.JobTicketApprovedSortDirection = gcdv
                         .Where(p => p.GridName == GridNamesEnum.JobTicketApproved.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.SortDirection)
                         .FirstOrDefault();
            }
            else
            {
                ViewBag.CloumnListApproved = null;
            }

            return View();
        }

        /// <summary>
        /// Retrieves a list of job tickets based on search text and approval status, and returns it in a data source format suitable for Kendo UI grids.
        /// </summary>
        /// <param name="request">A `DataSourceRequest` object containing the request parameters for filtering, paging, and sorting the job tickets.</param>
        /// <param name="SearchText">A string used to filter the job tickets by text search. If empty or null, no filtering is applied based on text search.</param>
        /// <param name="IsApprovedTickets">An integer indicating whether to filter the tickets based on their approval status. Default is 0. A value of 0 indicates no specific filter for approval status.</param>
        /// <returns>
        /// A JSON result containing the data source format for the Kendo UI grid, which includes the filtered, paged, and sorted job ticket data. The response will include:
        /// - `Data`: A list of job tickets.
        /// - `Total`: The total count of job tickets matching the filters.
        /// If the API call fails or returns no data, a JSON result indicating failure (false) is returned.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the provided search text and approval status. It serializes this model to JSON and sends it to the API endpoint
        /// for retrieving job tickets. It updates `TempData` with the current approval status to maintain state across requests. The API response is then deserialized and
        /// returned in a format compatible with Kendo UI grids. Error handling is implemented to log any exceptions that occur during the process.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllJobTicket([DataSourceRequest] DataSourceRequest request, string SearchText, int IsApprovedTickets = 0)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //if (request.Filters.Count > 0)
                //{
                //    int status = (Convert.ToInt32(((Kendo.Mvc.FilterDescriptor)request.Filters[0]).Value));
                //}
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    //IsApprovedTickets = TempData["IsApprovedTickets"] != null && Convert.ToBoolean(TempData["IsApprovedTickets"].ToString()) == true ? true : false,
                    IsApprovedTickets = IsApprovedTickets //Convert.ToInt32(TempData["IsApprovedTickets"]) == 0 ? Convert.ToInt32(((Kendo.Mvc.FilterDescriptor)request.Filters[0]).Value) : Convert.ToInt32(TempData["IsApprovedTickets"]),
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                TempData["IsApprovedTickets"] = IsApprovedTickets;
                response = await _apiHelper.PostAsync("JobTicket/GetAllJobTicket", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketListViewModelData objDataResponse = JsonConvert.DeserializeObject<JobTicketListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    foreach (var jobTicket in objDataResponse.Data)
                    {
                        var fileName = jobTicket.JobTicketFile;
                        if (!string.IsNullOrEmpty(fileName))
                        {
                            var path = Path.Combine(_webHostEnvironment.ContentRootPath, "Resources", "JobTicketFile", fileName);
                            jobTicket.IsJobTicketFileAvailable = System.IO.File.Exists(path);
                        }
                        else
                        {
                            jobTicket.IsJobTicketFileAvailable = false;
                        }
                    }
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

                _logger.LogError($"JobTicket - GetAllJobTicket  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of approved job tickets based on search text and returns it in a data source format suitable for Kendo UI grids.
        /// </summary>
        /// <param name="request">A `DataSourceRequest` object containing the request parameters for filtering, paging, and sorting the approved job tickets.</param>
        /// <param name="SearchText">A string used to filter the job tickets by text search. If empty or null, no filtering is applied based on text search.</param>
        /// <returns>
        /// A JSON result containing the data source format for the Kendo UI grid, which includes the filtered, paged, and sorted job ticket data. The response will include:
        /// - `Data`: A list of approved job tickets.
        /// - `Total`: The total count of approved job tickets matching the filters.
        /// If the API call fails or returns no data, a JSON result indicating failure (false) is returned.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the provided search text. It serializes this model to JSON and sends it to the API endpoint
        /// for retrieving approved job tickets. The API response is then deserialized and returned in a format compatible with Kendo UI grids. Error handling
        /// is implemented to log any exceptions that occur during the process.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllApprovedJobTicket([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //if (request.Filters.Count > 0)
                //{
                //    int status = (Convert.ToInt32(((Kendo.Mvc.FilterDescriptor)request.Filters[0]).Value));
                //}
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    //IsApprovedTickets = TempData["IsApprovedTickets"] != null && Convert.ToBoolean(TempData["IsApprovedTickets"].ToString()) == true ? true : false,
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("JobTicket/GetAllApprovedJobTicket", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketListViewModelData objDataResponse = JsonConvert.DeserializeObject<JobTicketListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"JobTicket - GetAllApprovedJobTicket  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Initializes the creation of a new job ticket by retrieving necessary data and returning the view for ticket creation.
        /// </summary>
        /// <param name="isListlocation">A string parameter indicating the location of the list. This value is stored in TempData for use in the view.</param>
        /// <returns>
        /// A view containing a `JobTicketViewModel` for creating a new job ticket. If successful, it returns the view with the initialized view model, 
        /// including the current date set for the job ticket. If the API call fails or returns no data, it returns a view with a new, empty `JobTicketViewModel`.
        /// The `CustomerSalesTaxTypeList` is also passed to the view via `ViewBag` to populate relevant dropdowns or selections.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to retrieve data required for initializing a new job ticket. It sets the job date to the current date and 
        /// provides the `CustomerSalesTaxTypeList` from the enum for tax type selection. Error handling is included to log any exceptions and return 
        /// a view with an empty job ticket model if an error occurs.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> CreateNewTicket(string isListlocation)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/Add", tokenValue);
                List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
                ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    jobTicketViewModel.JobDate = DateTime.Now;
                    ViewBag.IsViewOnly = false;
                    return View(jobTicketViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return View(new JobTicketViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - CreateNewTicket  {ex.Message}");
                ViewBag.IsViewOnly = false;
                return View(new JobTicketViewModel());
            }
        }

        /// <summary>
        /// Retrieves and initializes the data required to edit an existing job ticket and returns the view for editing.
        /// </summary>
        /// <param name="jobTicketId">The unique identifier of the job ticket to be edited.</param>
        /// <param name="isListlocation">A string parameter indicating the location of the list. This value is stored in TempData for use in the view.</param>
        /// <param name="IsViewOnly">A boolean flag indicating whether the view should be read-only. Defaults to false, allowing for editing.</param>
        /// <returns>
        /// A view containing a `JobTicketViewModel` for editing the specified job ticket. If the API call is successful and data is retrieved, 
        /// it returns the view initialized with the job ticket data. If the API call fails or no data is retrieved, it returns null. The 
        /// `CustomerSalesTaxTypeList` is passed to the view via `ViewBag` to populate relevant dropdowns or selections. 
        /// The `IsViewOnly` flag is also set in the `ViewBag` to control the read-only state of the view.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to retrieve data for a specific job ticket based on the provided `jobTicketId`. It sets the `CustomerSalesTaxTypeList` 
        /// from the enum and includes the `IsViewOnly` flag in the `ViewBag` to control the view's editability. The `TempData["IsApprovedTickets"]` 
        /// is preserved for further use. Error handling is included to log any exceptions and return a JSON response if an error occurs.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string jobTicketId, string isListlocation, bool IsViewOnly = false, int isApprovedTickets = 0)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/Edit?jobTicketId=" + jobTicketId, tokenValue);
                List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
                ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (IsViewOnly)
                        ViewBag.IsViewOnly = true;
                    else
                        ViewBag.IsViewOnly = false;
                    TempData["IsApprovedTickets"] = isApprovedTickets;
                    return View("CreateNewTicket", jobTicketViewModel);
                }
                else
                {
                    TempData["Error"] = response.Message ?? "Unable to load Job Ticket";
                    return RedirectToAction("Index", "JobTicket");
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a job ticket in a view-only mode.
        /// </summary>
        /// <param name="jobTicketId">The unique identifier of the job ticket to be viewed.</param>
        /// <param name="isListlocation">A string parameter indicating the location of the list. This value is stored in TempData for use in the view.</param>
        /// <returns>
        /// A view containing a `JobTicketViewModel` for displaying the details of the specified job ticket in a view-only mode. 
        /// If the API call is successful and data is retrieved, it returns the view initialized with the job ticket data. 
        /// If the API call fails or no data is retrieved, it returns null. The `CustomerSalesTaxTypeList` is passed to the view via 
        /// `ViewBag` to populate relevant dropdowns or selections.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to retrieve data for a specific job ticket based on the provided `jobTicketId`. 
        /// It sets the `CustomerSalesTaxTypeList` from the enum and includes it in the `ViewBag` for the view. The view is configured 
        /// to be read-only, as indicated by the `Views` method name. The `TempData["IsListLocation"]` is preserved for further use. 
        /// Error handling is included to log any exceptions and return a JSON response if an error occurs.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> Views(string jobTicketId, string isListlocation, int isApprovedTickets = -1, string tab = "p1")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                TempData["IsApprovedTickets"] = isApprovedTickets;
                TempData["TabLocation"] = tab;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
                ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
                response = await _apiHelper.GetAsync("JobTicket/Edit?jobTicketId=" + jobTicketId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return View("Views", jobTicketViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for editing a ticket.
        /// </summary>
        /// <returns>
        /// The view for editing a ticket. This method renders the default view for the `EditTicket` action, which typically 
        /// includes a form or interface for modifying ticket details.
        /// </returns>
        /// <remarks>
        /// This method does not take any parameters and returns a view directly. It is designed to present a user interface 
        /// for editing ticket information, but no specific data or functionality is included in this method itself.
        /// </remarks>
        public IActionResult EditTicket()
        {
            return View();
        }

        /// <summary>
        /// Saves or updates a job ticket based on the provided data.
        /// </summary>
        /// <param name="request">The job ticket view model containing the details to be saved or updated.</param>
        /// <returns>A JSON result indicating the outcome of the save or update operation. The result includes a status code and a message if applicable.</returns>
        /// <remarks>
        /// This method serializes the job ticket view model to JSON and sends it to the server for processing. It handles any exceptions that may occur during the operation and logs errors. 
        /// If the request is successful, the method returns a JSON response with the server's response data. If not, it returns the error details.
        /// </remarks>
        public IActionResult SaveOrUpdate(JobTicketViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            //if (request.JobTicketEmployeeDetailViewModels.Any(p => p.EmployeeId == Guid.Empty))
            //{
            //    response.Code = (int)HttpStatusCode.BadRequest;
            //    response.Message = "Please Select Employee.";
            //    return Json(response);
            //}

            //#region Uom not defiend
            //if ((request.JobTicketEquipmentsDetailViewModels.Count > 0) && (request.JobTicketEquipmentsDetailViewModels.Any(x => x.UOMforCustomerAndVendorId == Guid.Empty)))
            //{
            //    response.Code = (int)HttpStatusCode.BadRequest;
            //    response.Message = "UOM is not defined for this customer in Equipment so you will not create Job Ticket.";
            //    return Json(response);
            //}
            //if ((request.JobTicketHaulDetailViewModels.Count > 0) && (request.JobTicketHaulDetailViewModels.Any(x => x.UOMforCustomerAndVendorId == Guid.Empty)))
            //{
            //    response.Code = (int)HttpStatusCode.BadRequest;
            //    response.Message = "UOM is not defined for this customer in Haul so you will not create Job Ticket.";
            //    return Json(response);
            //}
            //if ((request.JobTicketServiceDetailViewModels.Count > 0) && (request.JobTicketServiceDetailViewModels.Any(x => x.UOMforCustomerAndVendorId == Guid.Empty)))
            //{
            //    response.Code = (int)HttpStatusCode.BadRequest;
            //    response.Message = "UOM is not defined for this customer in Service so you will not create Job Ticket.";
            //    return Json(response);
            //}
            //if ((request.JobTicketMaterialDetailViewModels.Count > 0) && (request.JobTicketMaterialDetailViewModels.Any(x => x.UOMforCustomerAndVendorId == Guid.Empty)))
            //{
            //    response.Code = (int)HttpStatusCode.BadRequest;
            //    response.Message = "UOM is not defined for this customer in Material so you will not create Job Ticket.";
            //    return Json(response);
            //}
            //#endregion

            try
            {
                //var categoryArray = request.ItemCategoryIds.ToArray();
                //var jsoncategoryArray = JsonConvert.SerializeObject(categoryArray);
                //if (request.ItemCategoryIds != null)
                //{
                //    //multiContent.Add(new StringContent(jsoncategoryArray), "AsignedToIds");
                //    multiContent.Add(new StringContent(jsoncategoryArray), "StrAsignedToIds");
                //}

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent();
                multiContent.Add(new StringContent(request.AFENumber ?? ""), "AFENumber");
                multiContent.Add(new StringContent(request.TotalJobTicketAmount.ToString()), "TotalJobTicketAmount");
                multiContent.Add(new StringContent(request.ApprovedBy ?? ""), "ApprovedBy");
                multiContent.Add(new StringContent(request.ApprovedStatus.ToString()), "ApprovedStatus");
                multiContent.Add(new StringContent(request.BillingTypeId?.ToString() ?? ""), "BillingTypeId");
                multiContent.Add(new StringContent(request.BranchLocationId.ToString()), "BranchLocationId");
                multiContent.Add(new StringContent(request.ChangeOrderId?.ToString() ?? ""), "ChangeOrderId");
                multiContent.Add(new StringContent(request.ContractEmployeeTotalAmount.ToString()), "ContractEmployeeTotalAmount");
                multiContent.Add(new StringContent(request.CreatedBy.ToString()), "CreatedBy");
                multiContent.Add(new StringContent(request.CreatedDate.ToString("yyyy-MM-dd")), "CreatedDate");
                multiContent.Add(new StringContent(request.CustomTaxRatesId?.ToString() ?? ""), "CustomTaxRatesId");
                multiContent.Add(new StringContent(request.CustomerForemanId != null ? request.CustomerForemanId.ToString() : ""), "CustomerForemanId");
                multiContent.Add(new StringContent(request.CustomerId.ToString()), "CustomerId");
                multiContent.Add(new StringContent(request.SubCustomerId.ToString()), "SubCustomerId");
                multiContent.Add(new StringContent(request.CustomerSalesTaxTypeId?.ToString() ?? ""), "CustomerSalesTaxTypeId");
                multiContent.Add(new StringContent(request.Description ?? ""), "Description");
                multiContent.Add(new StringContent(request.EmployeeDetailTotalAmount.ToString()), "EmployeeDetailTotalAmount");
                multiContent.Add(new StringContent(request.EquipmentsDetailTotalAmount.ToString()), "EquipmentsDetailTotalAmount");
                multiContent.Add(new StringContent(request.FleetDetailTotalAmount.ToString()), "FleetDetailTotalAmount");
                multiContent.Add(new StringContent(request.HaulDetailTotalAmount.ToString()), "HaulDetailTotalAmount");
                multiContent.Add(new StringContent(request.IsSaveAsDraft.ToString()), "IsSaveAsDraft");
                multiContent.Add(new StringContent(request.IsViewOnly ?? ""), "IsViewOnly");
                multiContent.Add(new StringContent(request.ItemClassId.ToString()), "ItemClassId");
                multiContent.Add(new StringContent(string.Join(",", request.ItemClassIds)), "ItemClassIdsHeader");
                multiContent.Add(new StringContent(request.JobClassTypeId?.ToString() ?? ""), "JobClassTypeId");
                multiContent.Add(new StringContent(request.JobDate.ToString("yyyy-MM-dd")), "JobDate");
                multiContent.Add(new StringContent(request.JobTicketId.ToString()), "JobTicketId");
                multiContent.Add(new StringContent(request.JobTicketNo ?? ""), "JobTicketNo");
                multiContent.Add(new StringContent(request.LeaseLocationId != null ? request.LeaseLocationId.ToString() : ""), "LeaseLocationId");
                multiContent.Add(new StringContent(request.MaterialDetailTotalAmount.ToString()), "MaterialDetailTotalAmount");
                multiContent.Add(new StringContent(request.TaxPercentage.ToString()), "TaxPercentage");
                multiContent.Add(new StringContent(request.TotalJobTicketAmount.ToString()), "TotalJobTicketAmount");

                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.EquipmentsPOListIds ?? new List<string>())), "EquipmentsPOListIds");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.FleetPOListIds ?? new List<string>())), "FleetPOListIds");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.HaulPOListIds ?? new List<string>())), "HaulPOListIds");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.MaterialPOListIds ?? new List<string>())), "MaterialPOListIds");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ServicesPOListIds ?? new List<string>())), "ServicesPOListIds");

                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.FillPurchaseOrderNo ?? new object())), "FillPurchaseOrderNo");

                if (request.JobTicketDocumentsViewModels != null && request.JobTicketDocumentsViewModels.Count > 0)
                {
                    for (int m = 0; m < request.JobTicketDocumentsViewModels.Count; m++)
                    {
                        if (request.JobTicketDocumentsViewModels[m].file != null)
                        {
                            var fileContent = new ByteArrayContent(GetFileBytes(request.JobTicketDocumentsViewModels[m].file));
                            fileContent.Headers.ContentType =
                                MediaTypeHeaderValue.Parse("multipart/form-data");
                            multiContent.Add(fileContent, "JobTicketDocumentsViewModels[" + m + "].file", request.JobTicketDocumentsViewModels[m].file.FileName);
                            multiContent.Add(new StringContent(""), "JobTicketDocumentsViewModels[" + m + "].FileName");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].Latitude.ToString()), "JobTicketDocumentsViewModels[" + m + "].Latitude");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].Longitude.ToString()), "JobTicketDocumentsViewModels[" + m + "].Longitude");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].DisplayName.ToString()), "JobTicketDocumentsViewModels[" + m + "].DisplayName");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].Country ?? string.Empty), "JobTicketDocumentsViewModels[" + m + "].Country");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].CityStateZip ?? string.Empty), "JobTicketDocumentsViewModels[" + m + "].CityStateZip");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].FormattedDate ?? string.Empty), "JobTicketDocumentsViewModels[" + m + "].FormattedDate");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].Street ?? string.Empty), "JobTicketDocumentsViewModels[" + m + "].Street");
                        }
                        else
                        {
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].DocumentId.ToString()), "JobTicketDocumentsViewModels[" + m + "].DocumentId");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].FileName.ToString()), "JobTicketDocumentsViewModels[" + m + "].FileName");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].Latitude.ToString()), "JobTicketDocumentsViewModels[" + m + "].Latitude");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].Longitude.ToString()), "JobTicketDocumentsViewModels[" + m + "].Longitude");
                            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].DisplayName.ToString()), "JobTicketDocumentsViewModels[" + m + "].DisplayName");
                        }
                    }
                }

                // Build a mapping from Form keys like: JobTicketServiceDetailViewModels[guid].UploadedImages[0].file
                var serviceKeys = request.JobTicketServiceDetailViewModels
                .Select((x, i) => i.ToString())
                .ToList();

                foreach (var key in serviceKeys)
                {
                    var matchingModel = request.JobTicketServiceDetailViewModels.ElementAtOrDefault(int.Parse(key));
                    if (matchingModel == null) continue;

                    var uploadedImages = new List<JobTicketDocumentsViewModel>();

                    // Group files by index
                    var fileDict = Request.Form.Files
                        .Where(f => f.Name.StartsWith($"JobTicketServiceDetailViewModels[{key}].UploadedImages"))
                        .GroupBy(f =>
                        {
                            var match = Regex.Match(f.Name, @"UploadedImages\[(\d+)\]");
                            return match.Success ? int.Parse(match.Groups[1].Value) : -1;
                        })
                        .ToDictionary(g => g.Key, g => g.First()); // assume one file per index

                    // Get all indices from form (both with and without file)
                    var imageIndices = Request.Form.Keys
                        .Where(k => k.StartsWith($"JobTicketServiceDetailViewModels[{key}].UploadedImages[") &&
                            (k.Contains(".DisplayName") || k.Contains(".Latitude") || k.Contains(".Longitude") ||
                             k.Contains(".ItemCodeId") || k.Contains(".PurchaseOrderId") ||
                             k.Contains(".RowId") || k.Contains(".FileName") || k.Contains(".DocumentId") ||
                             k.Contains(".CityStateZip") || k.Contains(".Country") ||
                             k.Contains(".FormattedDate") || k.Contains(".Street")))
                        .Select(k =>
                        {
                            var match = Regex.Match(k, @"UploadedImages\[(\d+)\]");
                            return match.Success ? int.Parse(match.Groups[1].Value) : (int?)null;
                        })
                        .Where(i => i.HasValue)
                        .Select(i => i.Value)
                        .Distinct()
                        .OrderBy(i => i)
                        .ToList();



                    foreach (var idx in imageIndices)
                    {
                        var prefix = $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{idx}]";
                        var hasFile = fileDict.TryGetValue(idx, out var file);

                        var model = new JobTicketDocumentsViewModel
                        {
                            file = hasFile ? file : null,
                            DisplayName = Request.Form[$"{prefix}.DisplayName"],
                            Latitude = double.TryParse(Request.Form[$"{prefix}.Latitude"], out var lat) ? lat : (double?)null,
                            Longitude = double.TryParse(Request.Form[$"{prefix}.Longitude"], out var lng) ? lng : (double?)null,
                            ItemCodeId = Guid.TryParse(Request.Form[$"{prefix}.ItemCodeId"], out var icid) ? (Guid?)icid : null,
                            PurchaseOrderId = Guid.TryParse(Request.Form[$"{prefix}.PurchaseOrderId"], out var poid) ? poid : Guid.Empty,
                            RowId = long.TryParse(Request.Form[$"{prefix}.RowId"], out var rid) ? rid : 0,
                            FileName = Request.Form[$"{prefix}.FileName"],
                            DocumentId = long.TryParse(Request.Form[$"{prefix}.DocumentId"], out var did) ? did : 0,
                            CityStateZip = Request.Form[$"{prefix}.CityStreetZip"],
                            Country = Request.Form[$"{prefix}.Country"],
                            FormattedDate = Request.Form[$"{prefix}.FormattedDate"],
                            Street = Request.Form[$"{prefix}.Street"],
                            IsTimestamp = Request.Form[$"{prefix}.IsTimestamp"]
                        };

                        uploadedImages.Add(model);
                    }

                    matchingModel.UploadedImages = uploadedImages;

                    // Build multipart content for only those that include a file
                    for (int imgIdx = 0; imgIdx < uploadedImages.Count; imgIdx++)
                    {
                        var image = uploadedImages[imgIdx];
                        if (image.file != null)
                        {
                            var fileContent = new ByteArrayContent(GetFileBytes(image.file));
                            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data");

                            multiContent.Add(fileContent, $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].file", image.file.FileName);
                        }

                        // Add all other fields regardless of file
                        multiContent.Add(new StringContent(image.DisplayName ?? ""), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].DisplayName");
                        multiContent.Add(new StringContent(image.Latitude?.ToString() ?? ""), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].Latitude");
                        multiContent.Add(new StringContent(image.Longitude?.ToString() ?? ""), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].Longitude");
                        multiContent.Add(new StringContent(image.ItemCodeId?.ToString() ?? ""), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].ItemCodeId");
                        multiContent.Add(new StringContent(image.PurchaseOrderId.ToString()), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].PurchaseOrderId");
                        multiContent.Add(new StringContent(image.RowId.ToString()), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].RowId");
                        multiContent.Add(
                            new StringContent(image.IsTimestamp?.ToString() ?? ""),
                            $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].IsTimestamp"
                        );
                        multiContent.Add(new StringContent(image.FileName ?? ""), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].FileName");
                        multiContent.Add(new StringContent(image.DocumentId.ToString()), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].DocumentId");

                        multiContent.Add(new StringContent(image.CityStateZip ?? ""), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].CityStateZip");
                        multiContent.Add(new StringContent(image.Country ?? ""), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].Country");
                        multiContent.Add(new StringContent(image.FormattedDate ?? ""), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].FormattedDate");
                        multiContent.Add(new StringContent(image.Street ?? ""), $"JobTicketServiceDetailViewModels[{key}].UploadedImages[{imgIdx}].Street");

                    }
                }

                // multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.JobTicketDocumentsViewModels ?? new List<JobTicketDocumentsViewModel>())), "JobTicketDocumentsViewModels");

                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.JobTicketEmployeeDetailViewModels ?? new List<JobTicketEmployeeDetailViewModel>())), "JobTicketEmployeeDetailViewModels");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.JobTicketEquipmentsDetailViewModels ?? new List<JobTicketEquipmentsDetailViewModel>())), "JobTicketEquipmentsDetailViewModels");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.JobTicketFleetDetailViewModels ?? new List<JobTicketFleetDetailViewModel>())), "JobTicketFleetDetailViewModels");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.JobTicketHaulDetailViewModels ?? new List<JobTicketHaulDetailViewModel>())), "JobTicketHaulDetailViewModels");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.JobTicketHistoryViewModels ?? new List<JobTicketHistoryViewModel>())), "JobTicketHistoryViewModels");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.JobTicketMaterialDetailViewModels ?? new List<JobTicketMaterialDetailViewModel>())), "JobTicketMaterialDetailViewModels");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.JobTicketServiceDetailViewModels ?? new List<JobTicketServiceDetailViewModel>())), "JobTicketServiceDetailViewModels");

                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListChangeOrderRequest ?? new List<SelectListItem>())), "ListChangeOrderRequest");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfBillingType ?? new List<SelectListItem>())), "ListOfBillingType");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfBranchLocation ?? new List<SelectListItem>())), "ListOfBranchLocation");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfClass ?? new List<SelectListItem>())), "ListOfClass");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfCustomTaxRates ?? new List<CustomTaxRatesListViewModel>())), "ListOfCustomTaxRates");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfCustomer ?? new List<SelectListItem>())), "ListOfCustomer");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfCustomerForeman ?? new List<SelectListItem>())), "ListOfCustomerForeman");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfJobClassType ?? new List<SelectListJTItemOption>())), "ListOfJobClassType");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfLeaselocations ?? new List<SelectListItem>())), "ListOfLeaselocations");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfPONumbers ?? new List<SelectListItem>())), "ListOfPONumbers");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfProjectBidClass ?? new List<SelectListItem>())), "ListOfProjectBidClass");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfProjectBidItems ?? new List<SelectListItem>())), "ListOfProjectBidItems");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfProjects ?? new List<SelectListItem>())), "ListOfProjects");
                multiContent.Add(new StringContent(JsonConvert.SerializeObject(request.ListOfSupervisor ?? new List<SelectListItem>())), "ListOfSupervisor");

                multiContent.Add(new StringContent(request.PreviousRecordId?.ToString() ?? ""), "PreviousRecordId");
                multiContent.Add(new StringContent(request.NextRecordId?.ToString() ?? ""), "NextRecordId");
                multiContent.Add(new StringContent(request.ProjectBidClassId?.ToString() ?? ""), "ProjectBidClassId");
                multiContent.Add(new StringContent(request.ProjectBidItemId?.ToString() ?? ""), "ProjectBidItemId");
                multiContent.Add(new StringContent(request.ProjectId?.ToString() ?? ""), "ProjectId");
                multiContent.Add(new StringContent(request.SupervisorId?.ToString() ?? ""), "SupervisorId");
                multiContent.Add(new StringContent(request.UpdatedBy?.ToString() ?? ""), "UpdatedBy");
                multiContent.Add(new StringContent(request.UpdatedDate?.ToString("yyyy-MM-dd") ?? ""), "UpdatedDate");


                //string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = _apiHelper.PostFormDataAsync(multiContent, "JobTicket/Save", tokenValue).Result;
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
                _logger.LogError($"JobTicket - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        #region Employee
        /// <summary>
        /// Retrieves the details for adding an employee to a job ticket and returns a partial view for editing the employee details.
        /// </summary>
        /// <param name="jobTicketDetailId">The ID of the job ticket detail to which the employee will be added.</param>
        /// <param name="customerId">The ID of the customer associated with the job ticket.</param>
        /// <returns>A partial view containing the employee details for editing. If the data retrieval fails, returns an empty view model.</returns>
        /// <remarks>
        /// This method calls an API endpoint to get the details of the employee based on the provided job ticket detail ID and customer ID.
        /// It then deserializes the response into a <see cref="JobTicketEmployeeDetailViewModel"/> and returns a partial view for editing the employee details.
        /// In case of an error or if no data is returned, it logs the error and returns a partial view with an empty view model.
        /// </remarks>
        public async Task<IActionResult> AddEmployee(long jobTicketDetailId, long customerId, Guid supervisorId, long branchId, List<long> itemCategories, bool isMobileUI = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                // Get item classes by branch
                var itemClassResponse = await _apiHelper.GetAsync($"Common/GetItemClassByBranch?branchId={branchId}", tokenValue);

                List<SelectListItem> itemClassList = new List<SelectListItem>();
                if (itemClassResponse.Code == (int)HttpStatusCode.OK && itemClassResponse.Data != null)
                {
                    var serialized = JsonConvert.SerializeObject(itemClassResponse.Data);
                    itemClassList = JsonConvert.DeserializeObject<List<SelectListItem>>(serialized);
                }

                // Apply item category filter
                var filteredItemClasses = itemClassList
                    .Where(ic => itemCategories.Contains(Convert.ToInt64(ic.Value)))
                    .ToList();

                // Get employee data
                response = await _apiHelper.GetAsync($"JobTicket/AddEmployee?customerId={customerId}&id={jobTicketDetailId}&supervisorId={supervisorId}&branchId={branchId}", tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketEmployeeDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketEmployeeDetailViewModel>(
                        response.Data.ToString(),
                        new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All }
                    );

                    jobTicketViewModel.ListOfItemClass = filteredItemClasses;

                    return isMobileUI
                        ? PartialView("_AddEmployeeMobileUI", jobTicketViewModel)
                        : PartialView("_AddEditEmployee", jobTicketViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEmployee  {ex.Message}");
                throw;
            }

            return PartialView("_AddEditEmployee", new JobTicketEmployeeDetailViewModel());
        }

        /// <summary>
        /// Retrieves all the Employees based on the selected Employee Title.
        /// This method calls an API endpoint to get all the Employees belonging to the specific Employee Title.
        /// </summary>
        /// <param name="employeeTitleId">The ID of the Employee Title</param>
        /// <returns>Return List of Employees containing Employee Names and their respective IDs</returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeesByTitleId(Guid employeeTitleId, Guid supervisorId, long branchId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                // Updated API call with new parameters
                string apiUrl = $"JobTicket/GetEmployeesByTitleId?employeTitleId={employeeTitleId}&supervisorId={supervisorId}&branchId={branchId}";
                response = await _apiHelper.GetAsync(apiUrl, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> employees = JsonConvert.DeserializeObject<List<SelectListItem>>(
                        response.Data.ToString(),
                        new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All }
                    );
                    return Json(employees);
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - GetEmployeesByTitleId - EmployeeTitleId: {employeeTitleId}  {ex.Message}");
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GefstEffectiveImageCount(Guid itemCodeId, string afeNumber)
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync($"JobTicket/GetEffectiveImageCount?itemCodeId={itemCodeId}&afeNumber={afeNumber}", tokenValue);

                if (response.Code == (int)HttpStatusCode.OK)
                    return Json(response.Data);
                else
                    return Json(new { Required = 0, Uploaded = 0, Remaining = 0 });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Web JobTicketController GetEffectiveImageCount - {ex}");
                return Json(new { Required = 0, Uploaded = 0, Remaining = 0 });
            }
        }

        /// <summary>
        /// Retrieves and prepares the details for adding employee overtime to a job ticket and returns a partial view for editing the employee overtime details.
        /// </summary>
        /// <param name="model">The model containing the employee details to be updated or added, including overtime information.</param>
        /// <param name="jobTicketDetailId">The ID of the job ticket detail to which the employee overtime will be added.</param>
        /// <param name="customerId">The ID of the customer associated with the job ticket.</param>
        /// <param name="isProjectMarkup">A boolean indicating whether the overtime is for project markup.</param>
        /// <param name="isDaily">A boolean indicating whether the overtime is calculated on a daily basis. Defaults to false.</param>
        /// <returns>A partial view containing the updated employee overtime details for editing. If the data retrieval fails, returns an empty view model.</returns>
        /// <remarks>
        /// This method calls an API endpoint to get the details of the employee overtime based on the provided parameters.
        /// It then deserializes the response into a <see cref="JobTicketEmployeeDetailViewModel"/> and prepares it for editing by setting various properties.
        /// If the overtime is daily, it adjusts the employee charge types accordingly. In case of an error or if no data is returned, it logs the error and returns a partial view with an empty view model.
        /// </remarks>
        public async Task<IActionResult> AddEmployeeOverTime(JobTicketEmployeeDetailViewModel model, long jobTicketDetailId, long customerId, bool isProjectMarkup, bool isDaily = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/AddEmployeeOverTime?customerId=" + customerId + "&employeeId=" + model.EmployeeId + "&id=" + jobTicketDetailId + "&isProjectMarkup=" + isProjectMarkup + "&isDaily=" + isDaily, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketEmployeeDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketEmployeeDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    jobTicketViewModel.EmployeeId = model.EmployeeId;
                    jobTicketViewModel.EmployeeTitleId = model.EmployeeTitleId;
                    //jobTicketViewModel.UOMforCustomerAndVendorId = model.UOMforCustomerAndVendorId;
                    jobTicketViewModel.Starttime = model.Starttime;
                    jobTicketViewModel.Endtime = model.Endtime;
                    jobTicketViewModel.Hours = model.Hours;
                    //jobTicketViewModel.Rate = model.Rate;
                    jobTicketViewModel.IsOverTime = true;
                    jobTicketViewModel.Amount = model.Amount;
                    if (isDaily)
                    {
                        jobTicketViewModel.IsOverTime = false;
                        jobTicketViewModel.ListOfEmployeeChargesType = new List<SelectListItem>
                    {
                        new SelectListItem { Text = "Hourly", Value = jobTicketViewModel.UOMforCustomerAndVendorId.ToString() }
                    };
                    }
                    else
                    {
                        jobTicketViewModel.ListOfEmployeeChargesType = new List<SelectListItem>
                    {
                        new SelectListItem { Text = "Hourly-Overtime", Value = model.UOMforCustomerAndVendorId.ToString() }
                    };
                    }

                    //jobTicketViewModel.IsPrediem = false;
                    return PartialView("_AddEditEmployee", jobTicketViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEmployee  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditEmployee", new JobTicketEmployeeDetailViewModel());
        }


        // OLD Code
        //public IActionResult AddEmployeeInToFleet(Guid employeeId, int hours, Guid refId, long customerId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        response = await _apiHelper.GetAsync("JobTicket/AddAutomaticFleet?employeeId=" + employeeId + "&hours=" + hours + "&refId=" + refId + "&customerId=" + customerId, tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            List<JobTicketFleetDetailViewModel> jobTicketViewModel = JsonConvert.DeserializeObject<List<JobTicketFleetDetailViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
        //            return PartialView("_AddEmployeeToFleet", jobTicketViewModel);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = ex.Message;
        //        _logger.LogError($"JobTicket - AddEmployeeInToFleet  {ex.Message}");
        //        throw;
        //    }
        //    return PartialView("_AddEmployeeToFleet", new List<JobTicketEmployeeDetailViewModel>());
        //}
        /// <summary>
        /// Retrieves and prepares the details for adding a contract employee to a job ticket and returns a partial view for editing the contract employee details.
        /// </summary>
        /// <param name="supervisorId">The ID of the supervisor associated with the contract employee.</param>
        /// <param name="jobTicketDetailId">The ID of the job ticket detail to which the contract employee will be added.</param>
        /// <param name="customerId">The ID of the customer associated with the job ticket.</param>
        /// <returns>A partial view containing the contract employee details for editing. If the data retrieval fails, returns an empty view model.</returns>
        /// <remarks>
        /// This method calls an API endpoint to get the details of the contract employee based on the provided parameters.
        /// It then deserializes the response into a <see cref="JobTicketContractEmployeeViewModel"/> and prepares it for editing.
        /// In case of an error or if no data is returned, it logs the error and returns a partial view with an empty view model.
        /// </remarks>
        public async Task<IActionResult> AddContractEmployee(Guid supervisorId, long jobTicketDetailId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/AddContactEmployee?supervisorId=" + supervisorId + "&customerId=" + customerId + "&id=" + jobTicketDetailId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketContractEmployeeViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketContractEmployeeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditContractEmployee", jobTicketViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddContractEmployee  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditContractEmployee", new JobTicketContractEmployeeViewModel());
        }

        #endregion

        #region Fleet
        /// <summary>
        /// Retrieves and prepares the details for adding or editing fleet information related to a job ticket and returns a partial view for editing the fleet details.
        /// </summary>
        /// <param name="jobTicketDetailId">The ID of the job ticket detail to which the fleet information will be added or edited.</param>
        /// <param name="EmployeeIds">A list of fleet employees associated with the job ticket detail.</param>
        /// <param name="customerId">The ID of the customer associated with the job ticket.</param>
        /// <returns>A partial view containing the fleet details for editing. If the data retrieval fails, returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method creates a model containing the job ticket detail ID and customer ID, then sends it to an API endpoint to retrieve the fleet details.
        /// It deserializes the response into a <see cref="JobTicketFleetDetailViewModel"/> and prepares it for editing.
        /// In case of an error or if no data is returned, it logs the error and returns a JSON response with the error details.
        /// </remarks>
        public async Task<IActionResult> AddEditFleet(long jobTicketDetailId, List<FleetEmployeeViewModel> EmployeeIds, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AddFleetInJobTicketModel fleetInJobTicketModel = new AddFleetInJobTicketModel
                {
                    Id = jobTicketDetailId,
                    CustomerId = customerId
                };
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(fleetInJobTicketModel, Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddFleet", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketFleetDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketFleetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditFleet", jobTicketViewModel);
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
                _logger.LogError($"JobTicket - AddEditFleet  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Retrieves the fleet purchase order item details based on the provided parameters and returns the details in JSON format.
        /// </summary>
        /// <param name="equipmentId">The ID of the equipment associated with the fleet.</param>
        /// <param name="purchaseId">The ID of the purchase order related to the fleet.</param>
        /// <param name="ProjectId">The optional ID of the project related to the fleet. Can be null if not applicable.</param>
        /// <param name="custId">The ID of the customer associated with the fleet.</param>
        /// <param name="isAsset">A boolean flag indicating whether the fleet item is an asset.</param>
        /// <param name="IsCheckInProject">A boolean flag indicating whether the fleet item is checked in to a project.</param>
        /// <returns>A JSON object containing the fleet purchase order item details. If the data retrieval fails, returns a JSON object with an empty model.</returns>
        /// <remarks>
        /// This method constructs a request to an API endpoint with the provided parameters to fetch fleet purchase order item details.
        /// If the API call is successful and returns data, it returns the data as JSON. If an error occurs or no data is returned,
        /// it logs the error and returns an empty JSON object with a <see cref="JobTicketEquipmentsDetailViewModel"/>.
        /// </remarks>
        public async Task<IActionResult> GetFleetPOItemDetails(Guid equipmentId, Guid purchaseId, Guid? ProjectId, long custId, bool isAsset, bool IsCheckInProject)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetJobticketFleets?equipmentId=" + equipmentId + "&purchaseId=" + purchaseId + "&projectId=" + ProjectId + "&custId=" + custId + "&isAsset=" + isAsset + "&IsCheckInProject=" + IsCheckInProject, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    //JobTicketEquipmentsDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketEquipmentsDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(response.Data);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - GetFleetPOItemDetails  {ex.Message}");
                throw;
            }
            return Json(new JobTicketEquipmentsDetailViewModel());
        }

        /// <summary>
        /// Adds or edits fleet details based on the provided model and returns the updated fleet details in a partial view.
        /// </summary>
        /// <param name="model">The model containing fleet details to be added or edited.</param>
        /// <returns>A partial view containing the updated fleet details. If no data is returned, an empty result is returned.</returns>
        /// <remarks>
        /// This method sends a request to an API endpoint with the provided fleet details model to add or edit fleet information.
        /// If the API call is successful and returns data, it processes the returned data to determine whether to remove a purchase order
        /// and returns the updated fleet details as a partial view. If no data is returned or an error occurs, it logs the error and 
        /// returns a partial view with an empty model.
        /// </remarks>
        public async Task<IActionResult> AddEditFleetList_old(PoToItemViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddNewFleets", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketFleetDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketFleetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketViewModel.ListOfEquipment.Count() > 0)
                    {
                        if (jobTicketViewModel.RemovePurchaseOrderId != null && jobTicketViewModel.RemovePurchaseOrderId != Guid.Empty)
                            jobTicketViewModel.IsPoRemove = true;
                        else
                        {
                            jobTicketViewModel.IsPoRemove = false;
                        }
                        return PartialView("_AddFleets", jobTicketViewModel);
                    }
                    else
                        return new EmptyResult();
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditFleetList  {ex.Message}");
                throw;
            }
            return PartialView("_AddFleets", new JobTicketEquipmentsDetailViewModel());
        }

        /// <summary>
        /// Adds or edits fleet details based on the provided model and returns the updated fleet details in JSON format.
        /// </summary>
        /// <param name="model">The model containing fleet details to be added or edited.</param>
        /// <returns>A JSON response containing the updated fleet details or an error message if the operation fails.</returns>
        /// <remarks>
        /// This method sends a request to an API endpoint with the provided fleet details model to add or edit fleet information.
        /// If the API call is successful and returns data, it processes the returned data to determine whether to remove a purchase order
        /// and returns the updated fleet details as a JSON response. If no data is returned or an error occurs, it logs the error and 
        /// returns a JSON response with the error details.
        /// </remarks>
        public async Task<IActionResult> AddEditFleetList(PoToItemViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddNewFleets", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketFleetDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketFleetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketViewModel.ListOfEquipment.Count() > 0)
                    {
                        if (jobTicketViewModel.RemovePurchaseOrderId != null && jobTicketViewModel.RemovePurchaseOrderId != Guid.Empty)
                            jobTicketViewModel.IsPoRemove = true;
                        else
                        {
                            jobTicketViewModel.IsPoRemove = false;
                        }
                        response.Data = jobTicketViewModel;
                        return Json(response);
                    }
                    else
                        return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditFleetList  {ex.Message}");
                throw;
            }
            return Json(response);
        }

        /// <summary>
        /// Returns a partial view for adding fleet details with an empty model.
        /// </summary>
        /// <returns>A partial view containing an empty <see cref="JobTicketFleetDetailViewModel"/> for adding fleet details.</returns>
        /// <remarks>
        /// This method returns a partial view with an instance of <see cref="JobTicketFleetDetailViewModel"/> that is initialized with default values.
        /// This is used to render an empty form or interface for adding new fleet details.
        /// </remarks>
        public async Task<IActionResult> AddBlankFleetList(long custId, long branchId, Guid projectId, List<long> itemCategories, Guid jobTypeId, bool isMobileUI = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                // Fetch item class list
                var itemClassResponse = await _apiHelper.GetAsync($"Common/GetItemClassByBranch?branchId={branchId}", tokenValue);

                List<SelectListItem> itemClassList = new List<SelectListItem>();
                if (itemClassResponse.Code == (int)HttpStatusCode.OK && itemClassResponse.Data != null)
                {
                    var serialized = JsonConvert.SerializeObject(itemClassResponse.Data);
                    itemClassList = JsonConvert.DeserializeObject<List<SelectListItem>>(serialized);
                }

                // Filter item classes using itemCategories
                var filteredItemClasses = itemClassList
                    .Where(ic => itemCategories.Contains(Convert.ToInt64(ic.Value)))
                    .ToList();

                // Prepare ViewModel
                JobTicketFleetDetailViewModel jobTicketFleetDetailViewModel = new JobTicketFleetDetailViewModel
                {
                    ListOfItemClass = filteredItemClasses
                };

                return isMobileUI
                    ? PartialView("_AddFleetMobileUI", jobTicketFleetDetailViewModel)
                    : PartialView("_AddFleets", jobTicketFleetDetailViewModel);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - AddBlankFleetList {ex.Message}");
                return PartialView("_AddFleets", new JobTicketFleetDetailViewModel());
            }
        }

        #endregion

        /// <summary>
        /// Retrieves the asset details for a given asset ID and customer ID.
        /// </summary>
        /// <param name="assignAseetId">The ID of the assigned asset.</param>
        /// <param name="customerId">The ID of the customer.</param>
        /// <returns>A JSON result containing the asset details or an error response if the operation fails.</returns>
        /// <remarks>
        /// This method sends a GET request to retrieve asset details based on the provided asset ID and customer ID.
        /// The response is expected to be an instance of <see cref="AssignAssetJobTicketResponseModel"/>.
        /// If the request is successful, the method returns a JSON response with the asset details.
        /// If the request fails or returns an error, the method returns a JSON response with the error information.
        /// </remarks>
        public async Task<IActionResult> GetAssetIdToItem(Guid assignAseetId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            response = await _apiHelper.GetAsync("JobTicket/GetAssetIdToItem?assignAssetId=" + assignAseetId + "&customerId=" + customerId, tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                AssignAssetJobTicketResponseModel assignAsset = JsonConvert.DeserializeObject<AssignAssetJobTicketResponseModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                response.Data = assignAsset;
                return Json(response);
            }
            return Json(response);
        }

        #region Equipment
        /// <summary>
        /// Adds or edits equipment details for a job ticket based on the provided job ticket detail ID and purchase order IDs.
        /// </summary>
        /// <param name="jobTicketDetailId">The ID of the job ticket detail to which the equipment will be added or edited.</param>
        /// <param name="purchaseId">A list of purchase order IDs associated with the equipment.</param>
        /// <returns>A partial view containing the updated equipment details or an empty view in case of an error.</returns>
        /// <remarks>
        /// This method creates a <see cref="PoToItemViewModel"/> instance with the provided job ticket detail ID and purchase order IDs.
        /// It then sends a POST request to add or edit equipment details for the specified job ticket.
        /// The response is expected to be an instance of <see cref="JobTicketEquipmentsDetailViewModel"/>.
        /// If the request is successful, the method returns a partial view with the updated equipment details.
        /// If the request fails or an exception occurs, the method returns a partial view with an empty <see cref="JobTicketEquipmentsDetailViewModel"/>.
        /// </remarks>
        public async Task<IActionResult> AddEditEquipment(long jobTicketDetailId, List<Guid> purchaseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    JobTicketDetailId = jobTicketDetailId,
                    PurchaseOrderId = purchaseId
                };
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddEquipments", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketEquipmentsDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketEquipmentsDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditEquipment", jobTicketViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditEquipment  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditEquipment", new JobTicketEquipmentsDetailViewModel());
        }

        public async Task<IActionResult> AddEditEquipmentList_old(PoToItemViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddNewEquipments", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketEquipmentsDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketEquipmentsDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketViewModel.ListOfEquipment.Count() > 0)
                    {
                        if (jobTicketViewModel.RemovePurchaseOrderId != null && jobTicketViewModel.RemovePurchaseOrderId != Guid.Empty)
                            jobTicketViewModel.IsPoRemove = true;
                        else
                        {
                            jobTicketViewModel.IsPoRemove = false;
                        }
                        return PartialView("_AddEquipments", jobTicketViewModel);
                    }
                    else
                        return new EmptyResult();
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditEquipment  {ex.Message}");
                throw;
            }
            return PartialView("_AddEquipments", new JobTicketEquipmentsDetailViewModel());
        }

        /// <summary>
        /// Adds or edits a list of equipment details for a job ticket based on the provided model.
        /// </summary>
        /// <param name="model">The model containing details of the equipment to be added or edited, including purchase order IDs.</param>
        /// <returns>A JSON response containing the updated equipment details or an empty response in case of an error.</returns>
        /// <remarks>
        /// This method sends a POST request with the provided <see cref="PoToItemViewModel"/> model to add or edit equipment details.
        /// The response is expected to be an instance of <see cref="JobTicketEquipmentsDetailViewModel"/>.
        /// If the request is successful and equipment details are returned, the method sets a flag to indicate if a purchase order should be removed.
        /// The method then returns a JSON response with the updated equipment details.
        /// If the request fails or an exception occurs, the method returns a JSON response with an error code and message.
        /// </remarks>
        public async Task<IActionResult> AddEditEquipmentList(PoToItemViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddNewEquipments", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketEquipmentsDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketEquipmentsDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketViewModel.ListOfEquipment.Count() > 0)
                    {
                        if (jobTicketViewModel.RemovePurchaseOrderId != null && jobTicketViewModel.RemovePurchaseOrderId != Guid.Empty)
                            jobTicketViewModel.IsPoRemove = true;
                        else
                        {
                            jobTicketViewModel.IsPoRemove = false;
                        }
                        response.Data = jobTicketViewModel;
                        return Json(response);
                    }
                    else
                        return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditEquipment  {ex.Message}");
                throw;
            }
            return Json(response);
        }

        /// <summary>
        /// Returns a partial view for adding blank equipment details to a job ticket.
        /// </summary>
        /// <returns>A partial view containing a blank <see cref="JobTicketEquipmentsDetailViewModel"/> for equipment details.</returns>
        /// <remarks>
        /// This method initializes a new instance of <see cref="JobTicketEquipmentsDetailViewModel"/> with default values 
        /// and returns a partial view named "_AddEquipments" with this empty model. This is typically used to provide a form 
        /// for users to add new equipment details to a job ticket.
        /// </remarks>
        public async Task<IActionResult> AddBlankEquipmentList(long custId, long branchId, Guid projectId, List<long> itemCategories, Guid jobTypeId, bool isMobileUI = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    ProjectId = projectId,
                    CustomerId = custId,
                    BranchLocationId = branchId,
                    Categories = itemCategories,
                    JobClassTypeId = jobTypeId
                };

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                var itemClassResponse = await _apiHelper.GetAsync("Common/GetItemClassByBranch?branchId=" + branchId, tokenValue);


                List<SelectListItem> itemClassList = new List<SelectListItem>();
                if (itemClassResponse.Code == (int)HttpStatusCode.OK && itemClassResponse.Data != null)
                {
                    var serialized = JsonConvert.SerializeObject(itemClassResponse.Data);
                    itemClassList = JsonConvert.DeserializeObject<List<SelectListItem>>(serialized);
                }
                var filteredItemClasses = itemClassList
                .Where(ic => itemCategories.Contains(Convert.ToInt64(ic.Value)))
                .ToList();
                JobTicketEquipmentsDetailViewModel jobTicketEquipmentsDetailViewModel = new JobTicketEquipmentsDetailViewModel();
                jobTicketEquipmentsDetailViewModel.ListOfItemClass = filteredItemClasses;

                if (isMobileUI)
                {
                    return PartialView("_AddEquipmentsMobileUI", jobTicketEquipmentsDetailViewModel);
                }
                else
                {
                    return PartialView("_AddEquipments", jobTicketEquipmentsDetailViewModel);
                }
                //}
                //else
                //{
                //    if (isMobileUI)
                //    {
                //        return PartialView("_AddEquipmentsMobileUI", new JobTicketEquipmentsDetailViewModel());
                //    }
                //    else
                //    {
                //        return PartialView("_AddEquipments", new JobTicketEquipmentsDetailViewModel());
                //    }
                //}
                //return PartialView("_AddEquipments", jobTicketEquipmentsDetailViewModel);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - AddBlankEquipmentList  {ex.Message}");
                return PartialView("_AddEquipments", new JobTicketEquipmentsDetailViewModel());
            }
        }

        /// <summary>
        /// Retrieves the details of equipment purchase order items based on the provided parameters.
        /// </summary>
        /// <param name="equipmentId">The unique identifier of the equipment.</param>
        /// <param name="purchaseId">The unique identifier of the purchase order.</param>
        /// <param name="ProjectId">The optional unique identifier of the project.</param>
        /// <param name="custId">The unique identifier of the customer.</param>
        /// <param name="isAsset">A flag indicating whether the item is an asset.</param>
        /// <param name="IsCheckInProject">A flag indicating whether the item is checked into the project.</param>
        /// <returns>A JSON result containing the details of the equipment purchase order item, or an empty model if no data is found.</returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve details of equipment related to a purchase order. The parameters 
        /// are used to filter the request and obtain specific details. If successful, it returns the data as JSON. If an error occurs, 
        /// or no data is found, it returns an empty <see cref="JobTicketEquipmentsDetailViewModel"/> object as JSON.
        /// </remarks>
        public async Task<IActionResult> GetEquipmentPOItemDetails(Guid equipmentId, Guid purchaseId, Guid? ProjectId, long custId, bool isAsset, bool IsCheckInProject)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetJobticketEquipments?equipmentId=" + equipmentId + "&purchaseId=" + purchaseId + "&projectId=" + ProjectId + "&custId=" + custId + "&isAsset=" + isAsset + "&IsCheckInProject=" + IsCheckInProject, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    //JobTicketEquipmentsDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketEquipmentsDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(response.Data);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - GetEquipmentPOItemDetails  {ex.Message}");
                throw;
            }
            return Json(new JobTicketEquipmentsDetailViewModel());
        }

        #endregion

        #region Haul

        public async Task<IActionResult> AddEditHaulList_old(PoToItemViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddNewHauls", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketHaulDetailViewModel jobTicketHaulDetailViewModels = JsonConvert.DeserializeObject<JobTicketHaulDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketHaulDetailViewModels.ListOfHaul.Count() > 0)
                    {
                        if (jobTicketHaulDetailViewModels.RemovePurchaseOrderId != null && jobTicketHaulDetailViewModels.RemovePurchaseOrderId != Guid.Empty)
                            jobTicketHaulDetailViewModels.IsPoRemove = true;
                        else
                            jobTicketHaulDetailViewModels.IsPoRemove = false;
                        return PartialView("_AddHaul", jobTicketHaulDetailViewModels);
                    }
                    else
                        return new EmptyResult();
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditHaulList  {ex.Message}");
                throw;
            }
            return PartialView("_AddHaul", new JobTicketEquipmentsDetailViewModel());
        }

        /// <summary>
        /// Adds or edits a list of hauls for a job ticket based on the provided model.
        /// </summary>
        /// <param name="model">The model containing details of the hauls to be added or edited.</param>
        /// <returns>A JSON result containing the updated list of hauls or an error message if the operation fails.</returns>
        /// <remarks>
        /// This method sends a POST request to the API to add or edit hauls related to a job ticket. It serializes the provided model
        /// into a JSON string and includes it in the request body. If the request is successful and hauls are returned, the method
        /// returns a JSON response with the updated hauls. If no hauls are present or the request fails, it returns a JSON response
        /// with the appropriate status and message. In case of an error, the method logs the error and returns a JSON response with
        /// the error information.
        /// </remarks>
        public async Task<IActionResult> AddEditHaulList(PoToItemViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddNewHauls", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketHaulDetailViewModel jobTicketHaulDetailViewModels = JsonConvert.DeserializeObject<JobTicketHaulDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketHaulDetailViewModels.ListOfHaul.Count() > 0)
                    {
                        if (jobTicketHaulDetailViewModels.RemovePurchaseOrderId != null && jobTicketHaulDetailViewModels.RemovePurchaseOrderId != Guid.Empty)
                            jobTicketHaulDetailViewModels.IsPoRemove = true;
                        else
                            jobTicketHaulDetailViewModels.IsPoRemove = false;
                        response.Data = jobTicketHaulDetailViewModels;
                        return Json(response);
                    }
                    else
                        return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditHaulList  {ex.Message}");
                throw;
            }
            return Json(response);
        }

        /// <summary>
        /// Retrieves details for a specific haul item based on the provided parameters.
        /// </summary>
        /// <param name="haulId">The unique identifier of the haul item.</param>
        /// <param name="purchaseId">The unique identifier of the purchase order associated with the haul item.</param>
        /// <param name="ProjectId">The unique identifier of the project associated with the haul item (optional).</param>
        /// <param name="custId">The unique identifier of the customer associated with the haul item.</param>
        /// <param name="isAsset">A flag indicating whether the haul item is an asset.</param>
        /// <param name="IsCheckInProject">A flag indicating whether the haul item is checked into a project.</param>
        /// <returns>A JSON result containing the details of the haul item or an empty model if the operation fails.</returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve details about a specific haul item. It constructs the request URL
        /// with the provided parameters and includes the authentication token. If the request is successful and the data is returned,
        /// the method returns a JSON response with the haul item details. In case of an error or if no data is found, the method
        /// logs the error and returns a JSON response with an empty model and error information.
        /// </remarks>
        public async Task<IActionResult> GetHaulPOItemDetails(Guid haulId, Guid purchaseId, Guid? ProjectId, long custId, bool isAsset, bool IsCheckInProject)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetJobticketHaul?haulId=" + haulId + "&purchaseId=" + purchaseId + "&projectId=" + ProjectId + "&custId=" + custId + "&isAsset=" + isAsset + "&IsCheckInProject=" + IsCheckInProject, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response.Data);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - GetHaulPOItemDetails  {ex.Message}");
                throw;
            }
            return Json(new JobTicketHaulDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays the haul details for a specified job ticket and purchase orders.
        /// </summary>
        /// <param name="jobTicketDetailId">The unique identifier of the job ticket detail.</param>
        /// <param name="purchaseId">A list of unique identifiers for the purchase orders associated with the haul.</param>
        /// <returns>A partial view containing the haul details or an empty view model if the operation fails.</returns>
        /// <remarks>
        /// This method sends a POST request to the API to retrieve haul details based on the provided job ticket detail ID and
        /// purchase order IDs. It constructs a request body with these parameters, serializes it to JSON, and includes the 
        /// authentication token. If the request is successful and the data is returned, the method deserializes the response into
        /// a `JobTicketHaulDetailViewModel` and returns a partial view with the haul details. In case of an error, the method
        /// logs the error and returns a partial view with an empty `JobTicketHaulDetailViewModel` to handle the failure gracefully.
        /// </remarks>
        public async Task<IActionResult> AddEditHaul(long jobTicketDetailId, List<Guid> purchaseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    JobTicketDetailId = jobTicketDetailId,
                    PurchaseOrderId = purchaseId
                };
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddHaul", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketHaulDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketHaulDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditHaul", jobTicketViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditHaul  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditHaul", new JobTicketHaulDetailViewModel());
        }

        /// <summary>
        /// Returns an empty view model for adding new haul details.
        /// </summary>
        /// <returns>A partial view with an empty <see cref="JobTicketHaulDetailViewModel"/> instance.</returns>
        /// <remarks>
        /// This method is used to provide an empty `JobTicketHaulDetailViewModel` to the partial view, allowing users to add
        /// new haul details. It initializes a new instance of the view model and returns it in the partial view named "_AddHaul".
        /// This is typically used when starting a new haul entry process.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> AddBlankHaulList(long custId, long branchId, Guid projectId, List<long> itemCategories, Guid jobTypeId, bool isMobileUI = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    ProjectId = projectId,
                    CustomerId = custId,
                    BranchLocationId = branchId,
                    Categories = itemCategories,
                    JobClassTypeId = jobTypeId
                };

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                var itemClassResponse = await _apiHelper.GetAsync("Common/GetItemClassByBranch?branchId=" + branchId, tokenValue);

                List<SelectListItem> itemClassList = new List<SelectListItem>();
                if (itemClassResponse.Code == (int)HttpStatusCode.OK && itemClassResponse.Data != null)
                {
                    var serialized = JsonConvert.SerializeObject(itemClassResponse.Data);
                    itemClassList = JsonConvert.DeserializeObject<List<SelectListItem>>(serialized);
                }
                var filteredItemClasses = itemClassList
                .Where(ic => itemCategories.Contains(Convert.ToInt64(ic.Value)))
                .ToList();
                response = await _apiHelper.PostAsync("JobTicket/FillHaulPurchaseOrderNo", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketHaulDetailViewModel jobTicketHaulDetailViewModel = new JobTicketHaulDetailViewModel();
                    FillPurchaseOrderNo fillPurchaseOrderNo = JsonConvert.DeserializeObject<FillPurchaseOrderNo>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    jobTicketHaulDetailViewModel.ListOfHaulPurchaseOrder = fillPurchaseOrderNo.ListOfHaulPurchaseOrder;
                    jobTicketHaulDetailViewModel.ListOfItemClass = filteredItemClasses;

                    if (isMobileUI)
                    {
                        return PartialView("_AddHaulMobileUI", jobTicketHaulDetailViewModel);
                    }
                    else
                    {
                        return PartialView("_AddHaul", jobTicketHaulDetailViewModel);
                    }
                }
                else
                {
                    if (isMobileUI)
                    {
                        return PartialView("_AddHaulMobileUI", new JobTicketHaulDetailViewModel());
                    }
                    else
                    {
                        return PartialView("_AddHaul", new JobTicketHaulDetailViewModel());
                    }
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - AddBlankHaulList  {ex.Message}");
                return PartialView("_AddHaul", new JobTicketHaulDetailViewModel());
            }
            //return PartialView("_AddHaul", new JobTicketHaulDetailViewModel());
        }
        #endregion

        #region Service
        public async Task<IActionResult> AddEditServiceList_Old(PoToItemViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddNewServices", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketServiceDetailViewModel jobTicketServiceDetailViewModels = JsonConvert.DeserializeObject<JobTicketServiceDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketServiceDetailViewModels.ListOfService.Count() > 0)
                    {
                        if (jobTicketServiceDetailViewModels.RemovePurchaseOrderId != null && jobTicketServiceDetailViewModels.RemovePurchaseOrderId != Guid.Empty)
                            jobTicketServiceDetailViewModels.IsPoRemove = true;
                        else
                            jobTicketServiceDetailViewModels.IsPoRemove = false;
                        return PartialView("_AddService", jobTicketServiceDetailViewModels);

                    }
                    else
                        return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditServiceList  {ex.Message}");
                throw;
            }
            return Json(response);
        }

        /// <summary>
        /// Handles the addition or editing of service items in a job ticket.
        /// </summary>
        /// <param name="model">The model containing service items and related information.</param>
        /// <returns>A JSON result containing the updated service details or an empty result if no services are available.</returns>
        /// <remarks>
        /// This method receives a <see cref="PoToItemViewModel"/> model that includes service details. It sends this data to an API
        /// endpoint to add or edit service items associated with a job ticket. The response from the API is deserialized into a
        /// <see cref="JobTicketServiceDetailViewModel"/>. If the response contains service details, it checks if any purchase orders 
        /// should be removed and updates the view model accordingly. It returns a JSON result with the updated data or an empty JSON 
        /// result if no services are found.
        /// </remarks>
        public async Task<IActionResult> AddEditServiceList(PoToItemViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddNewServices", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketServiceDetailViewModel jobTicketServiceDetailViewModels = JsonConvert.DeserializeObject<JobTicketServiceDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketServiceDetailViewModels.ListOfService.Count() > 0)
                    {
                        if (jobTicketServiceDetailViewModels.RemovePurchaseOrderId != null && jobTicketServiceDetailViewModels.RemovePurchaseOrderId != Guid.Empty)
                            jobTicketServiceDetailViewModels.IsPoRemove = true;
                        else
                            jobTicketServiceDetailViewModels.IsPoRemove = false;
                        response.Data = jobTicketServiceDetailViewModels;
                        return Json(response);
                    }
                    else
                        return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditServiceList  {ex.Message}");
                throw;
            }
            return Json(response);
        }

        /// <summary>
        /// Handles the addition or editing of service items in a job ticket.
        /// </summary>
        /// <param name="jobTicketDetailId">The ID of the job ticket detail to which services are being added or edited.</param>
        /// <param name="purchaseId">A list of purchase order IDs associated with the services.</param>
        /// <returns>A partial view containing the details of the service items or an empty view model if no data is available.</returns>
        /// <remarks>
        /// This method constructs a <see cref="PoToItemViewModel"/> with the specified job ticket detail ID and purchase order IDs,
        /// and sends this data to an API endpoint to add or edit service items in the job ticket. The response from the API is 
        /// deserialized into a <see cref="JobTicketServiceDetailViewModel"/>. If the response is successful and contains data, 
        /// the method returns a partial view with the updated service details. If an error occurs or no data is returned, an 
        /// empty view model is provided in the returned partial view.
        /// </remarks>
        public async Task<IActionResult> AddEditService(long jobTicketDetailId, List<Guid> purchaseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    JobTicketDetailId = jobTicketDetailId,
                    PurchaseOrderId = purchaseId
                };
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddService", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketServiceDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketServiceDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditService", jobTicketViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditService  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditService", new JobTicketServiceDetailViewModel());
        }

        /// <summary>
        /// Retrieves service item details for a job ticket based on the provided parameters.
        /// </summary>
        /// <param name="serviceId">The ID of the service item to retrieve details for.</param>
        /// <param name="purchaseId">The ID of the associated purchase order.</param>
        /// <param name="ProjectId">The optional ID of the project associated with the service.</param>
        /// <param name="custId">The ID of the customer.</param>
        /// <param name="isAsset">Indicates whether the item is an asset.</param>
        /// <param name="IsCheckInProject">Indicates whether the service is checked into a project.</param>
        /// <returns>A JSON result containing the service item details or an empty view model if no data is available.</returns>
        /// <remarks>
        /// This method sends a GET request to an API endpoint to fetch the details of a service item based on the provided parameters.
        /// If the response from the API is successful and contains data, the method returns the data as a JSON result. 
        /// If an error occurs during the API call or no data is found, an empty <see cref="JobTicketServiceDetailViewModel"/> is returned.
        /// </remarks>
        public async Task<IActionResult> GetServicePOItemDetails(Guid serviceId, Guid purchaseId, Guid? ProjectId, long custId, long? subCustomerId, bool isAsset, bool IsCheckInProject, string afeNumber)
        {
            var cacheKey = $"service_item_{serviceId}_{purchaseId}_{custId}_{subCustomerId ?? 0}_{afeNumber ?? "null"}_{isAsset}_{IsCheckInProject}_{ProjectId?.ToString() ?? "null"}";

            if (_memoryCache.TryGetValue(cacheKey, out object cachedData))
            {
                _logger.LogInformation($"JobTicket - GetServicePOItemDetails cache hit for key: {cacheKey}");
                return Json(cachedData);
            }

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetJobticketService?serviceId=" + serviceId + "&purchaseId=" + purchaseId + "&projectId=" + ProjectId + "&custId=" + custId + "&subCustomerId=" + subCustomerId + "&isAsset=" + isAsset + "&IsCheckInProject=" + IsCheckInProject + "&afeNumber=" + afeNumber, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var cacheOptions = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15),
                        SlidingExpiration = TimeSpan.FromMinutes(5),
                        Priority = CacheItemPriority.Normal
                    };

                    _memoryCache.Set(cacheKey, (object)response.Data, cacheOptions);
                    _logger.LogInformation($"JobTicket - GetServicePOItemDetails cached response for key: {cacheKey}");

                    return Json(response.Data);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - GetServicePOItemDetails  {ex.Message}");
                throw;
            }
            return Json(new JobTicketServiceDetailViewModel());
        }

        /// <summary>
        /// Pre-loads ALL service items for a given AFE to optimize Service tab performance.
        /// </summary>
        /// <param name="customerId">Customer ID</param>
        /// <param name="subCustomerId">Sub-customer ID (optional)</param>
        /// <param name="branchId">Branch location ID</param>
        /// <param name="jobTypeId">Job class type ID</param>
        /// <param name="afeNumber">AFE number</param>
        /// <returns>JSON response containing all services grouped by Item Class with compatibility metadata</returns>
        /// <remarks>
        /// This method pre-loads all available service items for an AFE to eliminate the 3-5 second delay
        /// when users select Item Class in the Service tab. Services are returned with Item Class compatibility
        /// information to support intelligent auto-population rules.
        /// </remarks>
        public async Task<IActionResult> PreloadServiceItems(long customerId, long? subCustomerId, long branchId, Guid jobTypeId, string afeNumber)
        {
            var cacheKey = $"preload_services_{customerId}_{subCustomerId ?? 0}_{branchId}_{jobTypeId}_{afeNumber ?? "null"}";

            if (_memoryCache.TryGetValue(cacheKey, out object cachedData))
            {
                _logger.LogInformation($"JobTicket - PreloadServiceItems cache hit for key: {cacheKey}");
                return Json(cachedData);
            }

            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                // Get Item Classes first
                var itemClassResponse = await _apiHelper.GetAsync($"Common/GetItemClassByBranch?branchId={branchId}", tokenValue);
                var itemClassList = new List<SelectListItem>();

                if (itemClassResponse.Code == (int)HttpStatusCode.OK && itemClassResponse.Data != null)
                {
                    var itemClasses = JsonConvert.DeserializeObject<List<SelectListItem>>(itemClassResponse.Data.ToString());
                    itemClassList = itemClasses;
                }

                // Get Service Purchase Orders for the AFE
                var serviceRequest = new
                {
                    CustomerId = customerId,
                    SubCustomerId = subCustomerId,
                    BranchLocationId = branchId,
                    JobClassTypeId = jobTypeId,
                    AFENumber = afeNumber,
                    Categories = itemClassList.Select(ic => long.Parse(ic.Value)).ToList()
                };

                var serviceResponse = await _apiHelper.PostAsync("JobTicket/FillServicePurchaseOrderNo", JsonConvert.SerializeObject(serviceRequest), tokenValue);

                if (serviceResponse.Code == (int)HttpStatusCode.OK && serviceResponse.Data != null)
                {
                    var serviceData = JsonConvert.DeserializeObject<dynamic>(serviceResponse.Data.ToString());
                    var services = serviceData.ListOfServicePurchaseOrder;

                    // Group services by Item Class with metadata
                    var groupedServices = new
                    {
                        ItemClasses = itemClassList.Select(ic => new
                        {
                            Value = ic.Value,
                            Text = ic.Text,
                            Services = FilterServicesByItemClass(services, ic.Value)
                        }).ToList(),
                        AllServices = services,
                        AFEMetadata = new
                        {
                            AFENumber = afeNumber,
                            EnableServiceItems = serviceData.AFE?.EnableServiceItems ?? false,
                            CustomerId = customerId,
                            SubCustomerId = subCustomerId
                        }
                    };

                    // Cache for 15 minutes
                    var cacheOptions = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15),
                        SlidingExpiration = TimeSpan.FromMinutes(5),
                        Priority = CacheItemPriority.Normal
                    };

                    _memoryCache.Set(cacheKey, (object)groupedServices, cacheOptions);
                    _logger.LogInformation($"JobTicket - PreloadServiceItems cached response for key: {cacheKey}");

                    return Json(groupedServices);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - PreloadServiceItems error: {ex.Message}");
            }

            // Return empty structure on error
            return Json(new
            {
                ItemClasses = new List<object>(),
                AllServices = new List<object>(),
                AFEMetadata = new { AFENumber = afeNumber, EnableServiceItems = false }
            });
        }

        private List<object> FilterServicesByItemClass(dynamic services, string itemClassValue)
        {
            if (services == null) return new List<object>();

            var filteredServices = new List<object>();

            foreach (var service in services)
            {
                try
                {
                    var itemClassId = service?.ItemClassId?.ToString();
                    if (itemClassId == itemClassValue)
                    {
                        filteredServices.Add(service);
                    }
                }
                catch
                {
                    // Skip services that can't be processed
                    continue;
                }
            }

            return filteredServices;
        }

        /// <summary>
        /// Returns a partial view for adding a new service list, initialized with a blank <see cref="JobTicketServiceDetailViewModel"/>.
        /// </summary>
        /// <returns>A partial view containing a blank <see cref="JobTicketServiceDetailViewModel"/>.</returns>
        /// <remarks>
        /// This method is used to render a blank form for adding new services to a job ticket.
        /// It initializes the view model with default values and returns it as a partial view.
        /// </remarks>
        public async Task<IActionResult> AddBlankServiceList(long custId, long branchId, Guid projectId, List<long> itemCategories, Guid jobTypeId, string afeNumber, int index, bool isMobileUI = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ViewData["Index"] = index;

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                var itemClassResponse = await _apiHelper.GetAsync("Common/GetItemClassByBranch?branchId=" + branchId, tokenValue);

                List<SelectListItem> itemClassList = new List<SelectListItem>();
                if (itemClassResponse.Code == (int)HttpStatusCode.OK && itemClassResponse.Data != null)
                {
                    var serialized = JsonConvert.SerializeObject(itemClassResponse.Data);
                    itemClassList = JsonConvert.DeserializeObject<List<SelectListItem>>(serialized);
                }

                JobTicketServiceDetailViewModel jobTicketServiceDetailViewModel = new JobTicketServiceDetailViewModel();

                jobTicketServiceDetailViewModel.ListOfItemClass = itemClassList
                    .Where(ic => itemCategories.Contains(Convert.ToInt64(ic.Value)))
                    .ToList();

                //ADD THIS: Preload Service PO Items ONLY for Mobile
                if (isMobileUI)
                {
                    // Serialize request body manually
                    var requestBody = JsonConvert.SerializeObject(new
                    {
                        custId = custId,
                        branchId = branchId,
                        projectId = projectId,
                        jobClassTypeId = jobTypeId,
                        itemClassId = itemCategories.FirstOrDefault(),
                        afeNumber = afeNumber
                    });

                    var poResponse = await _apiHelper.PostAsync("JobTicket/FillServicePurchaseOrderNo", requestBody, tokenValue);

                    if (poResponse.Code == (int)HttpStatusCode.OK && poResponse.Data != null)
                    {
                        // Instead of deserializing to ViewModel, just pick ListOfServicePurchaseOrder
                        var poDataSerialized = JsonConvert.SerializeObject(poResponse.Data);
                        dynamic poData = JsonConvert.DeserializeObject<dynamic>(poDataSerialized);

                        var servicePurchaseOrdersJson = Convert.ToString(poData.ListOfServicePurchaseOrder);

                        if (!string.IsNullOrEmpty(servicePurchaseOrdersJson))
                        {
                            jobTicketServiceDetailViewModel.ListOfServicePurchaseOrder = JsonConvert.DeserializeObject<List<SelectListItemCustome>>(servicePurchaseOrdersJson);
                        }
                        else
                        {
                            jobTicketServiceDetailViewModel.ListOfServicePurchaseOrder = new List<SelectListItemCustome>();
                        }
                    }
                    else
                    {
                        jobTicketServiceDetailViewModel.ListOfServicePurchaseOrder = new List<SelectListItemCustome>();
                    }
                }

                if (isMobileUI)
                {
                    return PartialView("_AddServiceMobileUI", jobTicketServiceDetailViewModel);
                }
                else
                {
                    return PartialView("_AddService", jobTicketServiceDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - AddBlankServiceList  {ex.Message}");
                return PartialView("_AddService", new JobTicketServiceDetailViewModel());
            }
        }
        #endregion

        #region Material
        public async Task<IActionResult> AddEditMaterialList_old(PoToItemViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddNewMaterials", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketMaterialDetailViewModel jobTicketMaterialDetailViewModels = JsonConvert.DeserializeObject<JobTicketMaterialDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketMaterialDetailViewModels.ListOfMaterial.Count() > 0)
                    {
                        if (jobTicketMaterialDetailViewModels.RemovePurchaseOrderId != null && jobTicketMaterialDetailViewModels.RemovePurchaseOrderId != Guid.Empty)
                            jobTicketMaterialDetailViewModels.IsPoRemove = true;
                        else
                            jobTicketMaterialDetailViewModels.IsPoRemove = false;
                        return PartialView("_AddMaterial", jobTicketMaterialDetailViewModels);
                    }
                    else
                        return new EmptyResult();
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditMaterialList  {ex.Message}");
                throw;
            }
            return PartialView("_AddMaterial", new List<JobTicketMaterialDetailViewModel>());
        }

        /// <summary>
        /// Adds or edits a list of materials for a job ticket.
        /// </summary>
        /// <param name="model">The view model containing details about the materials to add or edit.</param>
        /// <returns>A JSON result containing the updated material details or an error response if the operation fails.</returns>
        /// <remarks>
        /// This method serializes the provided <see cref="PoToItemViewModel"/> to JSON and sends it to the server via a POST request.
        /// The response is deserialized into a <see cref="JobTicketMaterialDetailViewModel"/> and returned as JSON.
        /// If the operation is successful and materials are returned, the `IsPoRemove` property is set based on whether a purchase order needs to be removed.
        /// </remarks>
        public async Task<IActionResult> AddEditMaterialList(PoToItemViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddNewMaterials", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketMaterialDetailViewModel jobTicketMaterialDetailViewModels = JsonConvert.DeserializeObject<JobTicketMaterialDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketMaterialDetailViewModels.ListOfMaterial.Count() > 0)
                    {
                        if (jobTicketMaterialDetailViewModels.RemovePurchaseOrderId != null && jobTicketMaterialDetailViewModels.RemovePurchaseOrderId != Guid.Empty)
                            jobTicketMaterialDetailViewModels.IsPoRemove = true;
                        else
                            jobTicketMaterialDetailViewModels.IsPoRemove = false;
                        response.Data = jobTicketMaterialDetailViewModels;
                        return Json(response);
                    }
                    else
                        return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditMaterialList  {ex.Message}");
                throw;
            }
            return Json(response);
        }

        /// <summary>
        /// Adds or edits material details for a job ticket.
        /// </summary>
        /// <param name="jobTicketDetailId">The ID of the job ticket detail to which materials are being added or edited.</param>
        /// <param name="purchaseId">A list of purchase order IDs associated with the materials.</param>
        /// <returns>A partial view containing the updated material details or a new view model if the operation fails.</returns>
        /// <remarks>
        /// This method serializes the provided <see cref="PoToItemViewModel"/> to JSON and sends it to the server via a POST request.
        /// The response is deserialized into a <see cref="JobTicketMaterialDetailViewModel"/> and rendered as a partial view.
        /// If the operation fails or no data is returned, a new <see cref="JobTicketMaterialDetailViewModel"/> is used for the view.
        /// </remarks>
        public async Task<IActionResult> AddEditMaterial(long jobTicketDetailId, List<Guid> purchaseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    JobTicketDetailId = jobTicketDetailId,
                    PurchaseOrderId = purchaseId
                };
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddMaterial", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketMaterialDetailViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketMaterialDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditMaterial", jobTicketViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddEditMaterial  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditMaterial", new JobTicketMaterialDetailViewModel());
        }

        /// <summary>
        /// Retrieves material details based on various parameters.
        /// </summary>
        /// <param name="materialId">The ID of the material to retrieve details for.</param>
        /// <param name="purchaseId">The purchase order ID associated with the material.</param>
        /// <param name="ProjectId">Optional project ID related to the material.</param>
        /// <param name="custId">The customer ID associated with the material.</param>
        /// <param name="isAsset">A boolean indicating if the material is an asset.</param>
        /// <param name="IsCheckInProject">A boolean indicating if the material is checked into the project.</param>
        /// <returns>A JSON object containing the material details or an empty view model if the operation fails.</returns>
        /// <remarks>
        /// This method sends a GET request to the server with the specified parameters to retrieve material details.
        /// The response is returned as a JSON object. If the operation fails or no data is returned, a new <see cref="JobTicketMaterialDetailViewModel"/> is returned as JSON.
        /// </remarks>
        public async Task<IActionResult> GetMaterialPOItemDetails(Guid materialId, Guid purchaseId, Guid? ProjectId, long custId, bool isAsset, bool IsCheckInProject)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetJobticketMaterial?materialId=" + materialId + "&purchaseId=" + purchaseId + "&projectId=" + ProjectId + "&custId=" + custId + "&isAsset=" + isAsset + "&IsCheckInProject=" + IsCheckInProject, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response.Data);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - GetMaterialPOItemDetails  {ex.Message}");
                throw;
            }
            return Json(new JobTicketMaterialDetailViewModel());
        }

        /// <summary>
        /// Returns a blank view for adding materials.
        /// </summary>
        /// <returns>A partial view with an empty <see cref="JobTicketMaterialDetailViewModel"/>.</returns>
        /// <remarks>
        /// This method is used to render a partial view for adding new materials. The view is initialized with an empty <see cref="JobTicketMaterialDetailViewModel"/>.
        /// </remarks>
        public async Task<IActionResult> AddBlankMaterialList(long custId, long branchId, Guid projectId, List<long> itemCategories, Guid jobTypeId, bool isMobileUI = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    ProjectId = projectId,
                    CustomerId = custId,
                    BranchLocationId = branchId,
                    Categories = itemCategories,
                    JobClassTypeId = jobTypeId
                };

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                var itemClassResponse = await _apiHelper.GetAsync("Common/GetItemClassByBranch?branchId=" + branchId, tokenValue);

                List<SelectListItem> itemClassList = new List<SelectListItem>();
                if (itemClassResponse.Code == (int)HttpStatusCode.OK && itemClassResponse.Data != null)
                {
                    var serialized = JsonConvert.SerializeObject(itemClassResponse.Data);
                    itemClassList = JsonConvert.DeserializeObject<List<SelectListItem>>(serialized);
                }
                var filteredItemClasses = itemClassList
                .Where(ic => itemCategories.Contains(Convert.ToInt64(ic.Value)))
                .ToList();
                response = await _apiHelper.PostAsync("JobTicket/FillMaterialPurchaseOrderNo", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketMaterialDetailViewModel jobTicketMaterialDetailViewModel = new JobTicketMaterialDetailViewModel();
                    FillPurchaseOrderNo fillPurchaseOrderNo = JsonConvert.DeserializeObject<FillPurchaseOrderNo>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    jobTicketMaterialDetailViewModel.ListOfMaterialPurchaseOrder = fillPurchaseOrderNo.ListOfMaterialPurchaseOrder;
                    jobTicketMaterialDetailViewModel.ListOfItemClass = filteredItemClasses;

                    if (isMobileUI)
                    {
                        return PartialView("_AddMaterialMobileUI", jobTicketMaterialDetailViewModel);
                    }
                    else
                    {
                        return PartialView("_AddMaterial", jobTicketMaterialDetailViewModel);
                    }
                }
                else
                {
                    if (isMobileUI)
                    {
                        return PartialView("_AddMaterialMobileUI", new JobTicketMaterialDetailViewModel());
                    }
                    else
                    {
                        return PartialView("_AddMaterial", new JobTicketMaterialDetailViewModel());
                    }
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - FillEquipmentPurchaseOrderNo  {ex.Message}");
                return PartialView("_AddMaterial", new JobTicketMaterialDetailViewModel());
            }
        }

        #endregion
        /// <summary>
        /// Changes the approve or reject status of a job ticket.
        /// </summary>
        /// <param name="jobTicketId">The unique identifier of the job ticket.</param>
        /// <param name="approvedStatus">The new approval status for the job ticket.</param>
        /// <param name="reason">The reason for rejection if the status is set to rejected. Optional.</param>
        /// <returns>A JSON result indicating the outcome of the operation.</returns>
        /// <remarks>
        /// This method sends a request to change the approval status of a job ticket. The status can be approved or rejected, with an optional reason for rejection.
        /// The method returns a JSON response with the result of the operation. If an exception occurs, it logs the error and returns an internal server error response.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ChangeApprovedStatus(List<Guid> jobTicketIdS, int approvedStatus, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = jobTicketIdS,
                    ApprovedStatus = approvedStatus,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("JobTicket/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = approvedStatus == 2 ? "Approved" : approvedStatus == 3 ? "Rejected" : "Pending";

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal != null && jtAmodal.Count > 0)
                    {
                        // Handling the case of single JobTicket
                        if (jtAmodal.Count == 1)
                        {
                            response.Code = jtAmodal.FirstOrDefault().Code;
                            response.Message = jtAmodal.FirstOrDefault().Message;
                            return Json(response);
                        }
                        else
                        {
                            // Handling multiple JobTickets
                            if (jtAmodal.All(r => r.Status == 1)) // All approved
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.OK;
                                response.Message = $"JobTicket No: {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"JobTicket No: {ApprovedName} status change failed. Reason: {jtAmodal.FirstOrDefault().Message}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Some approved, some failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"JobTicket No: {ApprovedName} status changed to {statusText} successfully. And JobTicket No: {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"JobTicket No: {FailedName} status change failed.";
                                }
                            }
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
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - ChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }

        }

        public async Task<IActionResult> InvoiceChangeApprovedStatus(List<Guid> invIdS, int approvedStatus, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = invIdS,
                    ApprovedStatus = approvedStatus,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("JobTicket/InvoiceChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = approvedStatus == 2 ? "Approved" : approvedStatus == 3 ? "Rejected" : "Pending";

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal != null && jtAmodal.Count > 0)
                    {
                        // Handling the case of single Invoice
                        if (jtAmodal.Count == 1)
                        {
                            response.Code = jtAmodal.FirstOrDefault().Code;
                            response.Message = jtAmodal.FirstOrDefault().Message;
                            return Json(response);
                        }
                        else
                        {
                            // Handling multiple Invoices
                            if (jtAmodal.All(r => r.Status == 1)) // All approved
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.OK;
                                response.Message = $"Invoice No: {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"Invoice No: {ApprovedName} status change failed. Reason: {jtAmodal.FirstOrDefault().Message}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Some approved, some failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Invoice No: {ApprovedName} status changed to {statusText} successfully. And Invoice No: {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Invoice No: {FailedName} status change failed.";
                                }
                            }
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
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - InvoiceChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }

        }


        /// <summary>
        /// Generates invoices for the specified job tickets.
        /// </summary>
        /// <param name="IdList">A list of unique identifiers for the job tickets for which invoices are to be generated.</param>
        /// <returns>A JSON result indicating the outcome of the invoice generation operation.</returns>
        /// <remarks>
        /// This method sends a request to generate invoices for the specified job tickets. The method accepts a list of job ticket IDs, creates a request body from this list,
        /// and sends it to the API to generate invoices. The response from the API is returned as a JSON result. If an exception occurs during the process, the error is logged,
        /// and an internal server error response is returned.
        /// </remarks>
        [ValidateUserPermission("Generate Invoice")]
        public async Task<IActionResult> GenerateInvoice(List<Guid> IdList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                GenerateInvoice generateInvoice = new GenerateInvoice();
                generateInvoice.JobTicketId.AddRange(IdList);

                string requestBody = JsonConvert.SerializeObject(generateInvoice, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Invoice/GenerateInvoice", requestBody, tokenValue);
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
                response.Message = ex.Message;

                _logger.LogError($"JobBinds - GenerateInvoice  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the invoice tracker view with dynamically configured columns.
        /// </summary>
        /// <param name="location">The location filter to apply when retrieving invoice tracker data.</param>
        /// <param name="isApprovedTickets">Indicates whether to filter the invoice tracker data to show only approved tickets.</param>
        /// <returns>The view displaying the invoice tracker, configured with dynamically determined columns.</returns>
        /// <remarks>
        /// This method sets temporary data to be used in the view, such as location and approval status filters. It retrieves column configuration information from an API
        /// to dynamically adjust the view's columns. The column configuration data is deserialized and assigned to a `ViewBag` property to be used in the view.
        /// If the API response is not successful or contains no data, the `ViewBag` property is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> InvoiceTracker(string location, int isApprovedTickets = -1)
        {
            TempData["location"] = location;
            TempData["isApprovedTickets"] = isApprovedTickets;

            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=InvoiceTracker", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnListInvoiceTracker = gcdv;
                ViewBag.InvoiceTrackerHighlightedColumn = gcdv
                    .Where(p => p.GridName == GridNamesEnum.InvoiceTracker.ToString() && p.IsSortApplicable == true)
                    .Select(p => p.ColumnName)
                    .FirstOrDefault();
                ViewBag.InvoiceTrackerSortDirection = gcdv
                         .Where(p => p.GridName == GridNamesEnum.InvoiceTracker.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.SortDirection)
                         .FirstOrDefault();
            }
            else
            {
                ViewBag.CloumnListInvoiceTracker = null;
            }

            return View();
        }

        /// <summary>
        /// Saves the dynamically configured grid columns for the Invoice Tracker grid.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved for the Invoice Tracker. Each column includes details such as name, visibility, and order.</param>
        /// <returns>A JSON response indicating the result of the save operation. If successful, the response contains a positive integer value. If no columns are provided, the response data is set to 0.</returns>
        /// <remarks>
        /// This method handles saving the dynamic grid column configuration for the Invoice Tracker. If the provided list of columns is empty, the method immediately returns a response
        /// with data set to 0. Otherwise, it creates an `AddGirdColumn` object with the provided column list and a predefined grid name. The method then serializes this object to JSON
        /// and sends it to the server using a POST request. The response from the server is returned as JSON. If an exception occurs, the method logs the error and returns the response
        /// with an appropriate status.
        /// </remarks>
        public async Task<IActionResult> SaveGridColumnDynamicInvoiceTracker(List<GridColumn> columnList)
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
                agc.GridName = "InvoiceTracker";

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
                _logger.LogError($"JobTicket - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamically configured grid columns for the Invoice Tracker grid.
        /// </summary>
        /// <returns>A JSON response containing the grid column configuration for the Invoice Tracker. The response includes column details such as names, visibility, and order.</returns>
        /// <remarks>
        /// This method sends a GET request to retrieve the current grid column configuration for the Invoice Tracker. The method first retrieves the token from the claims in the user
        /// identity for authentication. It then sends a request to the server with the grid name "InvoiceTracker". If the server responds with a successful status code and data,
        /// the method returns this data as a JSON response. If the response is unsuccessful, it returns the response as JSON as well. In case of an exception, the method logs the
        /// error and returns the response with an appropriate status.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamicInvoiceTracker()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=InvoiceTracker", tokenValue);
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
                _logger.LogError($"JobTicket - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of invoices based on the provided search text and paging information.
        /// </summary>
        /// <param name="request">The data source request object containing paging and sorting information.</param>
        /// <param name="SearchText">The text to search for in the invoice list.</param>
        /// <returns>A JSON response containing the list of invoices matching the search criteria, along with pagination details. If an error occurs, the response includes error details.</returns>
        /// <remarks>
        /// This method handles a POST request to fetch invoice data based on search criteria and paging information. It first creates a search request model containing the search text and
        /// data source request information. This model is serialized into a JSON string and sent to the server via a POST request. Upon receiving the server response, it checks for a
        /// successful status code and data. If successful, it deserializes the response into a data model and returns it as a `DataSourceResult` object with the data and total count.
        /// If the response is unsuccessful, it returns `false`. In case of an exception, the method logs the error and returns the response with the error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllInvoice([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Invoice/InvoiceTrackerList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketInvoiceListViewModelData objDataResponse = JsonConvert.DeserializeObject<JobTicketInvoiceListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"JobTicket - GetAllInvoice  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the payment information for a specified invoice, allowing the user to process the payment.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice for which the payment details are to be retrieved.</param>
        /// <param name="location">The location associated with the payment processing.</param>
        /// <param name="isApprovedTickets">An optional flag indicating whether the tickets are approved (default is 0).</param>
        /// <returns>A view displaying the payment information for the specified invoice. If the invoice is not found or an error occurs, a new `ReceivePaymentViewModel` is returned.</returns>
        /// <remarks>
        /// This method handles the retrieval of payment information for a specified invoice. It uses the invoice ID to fetch payment details from the server. Upon a successful response,
        /// it deserializes the data into a `ReceivePaymentViewModel` and sets the payment date to the current date and time. The view is then returned with this data. If the response is 
        /// unsuccessful, it returns a new `ReceivePaymentViewModel`. In case of an exception, the error is logged, and the view is returned with a `JobTicketViewModel` (which seems like an error fallback).
        /// The method also sets `TempData` to pass the location and approval status to the view.
        /// </remarks>
        public async Task<IActionResult> RecievePayment(Guid invoiceId, string location, int isApprovedTickets = 0)
        {
            try
            {
                TempData["location"] = location;
                TempData["isApprovedTickets"] = isApprovedTickets;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ReceivePayment/Edit?invoiceId=" + invoiceId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ReceivePaymentViewModel receivePaymentViewModel = JsonConvert.DeserializeObject<ReceivePaymentViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    receivePaymentViewModel.PaymentDate = DateTime.Now;
                    return View(receivePaymentViewModel);
                }
                else
                {
                    return View(new ReceivePaymentViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - RecievePayment  {ex.Message}");
                ViewBag.IsViewOnly = false;
                return View(new JobTicketViewModel());
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specified invoice for printing purposes.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice to be retrieved and displayed.</param>
        /// <param name="location">The location associated with the invoice printing process.</param>
        /// <param name="isApprovedTickets">An optional flag indicating whether the tickets are approved (default is 0).</param>
        /// <returns>A view displaying the details of the specified invoice. If the invoice is not found or an error occurs, a new `InvoiceViewModel` is returned.</returns>
        /// <remarks>
        /// This method fetches invoice details based on the provided invoice ID. It sets `TempData` to pass the location and approval status to the view. Upon a successful response,
        /// it deserializes the data into an `InvoiceViewModel` and returns this view model to the view. If the response is unsuccessful or an exception occurs, it returns a new 
        /// `InvoiceViewModel`. The method also handles error logging in case of an exception and sets `ViewBag.IsViewOnly` to false, which might be used in the view for conditional display logic.
        /// </remarks
        public async Task<IActionResult> InvoicePrint(Guid invoiceId, string location, int isApprovedTickets = 0)
        {
            try
            {
                TempData["location"] = location;
                TempData["isApprovedTickets"] = isApprovedTickets;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Invoice/ViewInvoice?invoiceId=" + invoiceId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    InvoiceViewModel invoiceViewModel = JsonConvert.DeserializeObject<InvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(invoiceViewModel);
                }
                else
                {
                    return View(new InvoiceViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - InvoicePrint  {ex.Message}");
                ViewBag.IsViewOnly = false;
                return View(new InvoiceViewModel());
            }
        }

        /// <summary>
        /// Saves or updates the payment information based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing the payment details to be saved or updated.</param>
        /// <returns>A JSON result indicating the outcome of the save or update operation. The response will contain status codes and messages based on the operation's success or failure.</returns>
        /// <remarks>
        /// This method serializes the provided `ReceivePaymentViewModel` into a JSON string and sends it to the server for processing. It then checks the response code to determine
        /// if the operation was successful. If successful, it returns the response data in JSON format. If the operation fails or an exception occurs, it logs the error and returns
        /// a JSON response with an internal server error status. The method handles errors by catching exceptions, logging them, and returning a response with a status code of 500.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateRecievePayment(ReceivePaymentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("ReceivePayment/Save", requestBody, tokenValue);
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
                _logger.LogError($"JobTicket - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves customer data based on the specified customer ID and lease location ID.
        /// </summary>
        /// <param name="custId">The ID of the customer whose data is to be retrieved.</param>
        /// <param name="leaseLocId">The ID of the lease location associated with the customer.</param>
        /// <returns>A JSON result containing the customer data or an error response. The response will include status codes and messages indicating the success or failure of the data retrieval.</returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve customer data. It constructs the request URL using the provided `custId` and `leaseLocId` parameters. Upon receiving
        /// the response, it checks if the response code indicates success (HTTP 200 OK). If successful, it returns the customer data in JSON format. If the response indicates failure or
        /// if an exception occurs, it logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by catching
        /// exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> GetAfeNumber(long branchId, long custId, Guid leaseLocId, long? subcustomer, Guid? jobClassTypeId, Guid? billingTypeId, string currentAFENumber = null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetCustomerData?branchId=" + branchId + "&customerId=" + custId + "&leaseLocationId=" + leaseLocId + "&subcustomer=" + subcustomer + "&jobClassTypeId=" + jobClassTypeId + "&billingTypeId=" + billingTypeId + "&currentAFENumber=" + currentAFENumber, tokenValue);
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

                _logger.LogError($"JobTicket - GetAfeNumber  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves tax information based on the specified parameters, including customer ID, job class type ID, lease location ID, and branch location ID.
        /// </summary>
        /// <param name="custId">The ID of the customer for whom tax information is being retrieved.</param>
        /// <param name="jobClassTypeId">The ID of the job class type related to the tax information.</param>
        /// <param name="leaseLocId">The ID of the lease location associated with the tax information.</param>
        /// <param name="branchLocationId">The ID of the branch location related to the tax information.</param>
        /// <returns>A JSON result containing the tax information or an error response. The response includes status codes and messages indicating the success or failure of the data retrieval.</returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve tax information. It constructs the request URL using the provided parameters: `custId`, `jobClassTypeId`, `leaseLocId`, 
        /// and `branchLocationId`. Upon receiving the response, it checks if the response code indicates success (HTTP 200 OK). If successful, it returns the tax information in JSON format.
        /// If the response indicates failure or if an exception occurs, it logs the error and returns a JSON response with an internal server error status. The method is designed to handle 
        /// potential errors by catching exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> GetTaxes(long custId, Guid jobClassTypeId, Guid leaseLocId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetCustomerData?customerId=" + custId + "&jobClassTypeId=" + jobClassTypeId + "&leaseLocationId=" + leaseLocId + "&branchLocationId=" + branchLocationId, tokenValue);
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

                _logger.LogError($"JobTicket - GetAfeNumber  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves tax percentage information based on the specified parameters, including customer ID, customer sales tax type ID, lease location ID, and branch location ID.
        /// </summary>
        /// <param name="custId">The ID of the customer for whom the tax percentage information is being retrieved.</param>
        /// <param name="CustomerSalesTaxTypeId">The ID of the customer sales tax type related to the tax percentage information.</param>
        /// <param name="leaseLocId">The ID of the lease location associated with the tax information.</param>
        /// <param name="branchLocationId">The ID of the branch location related to the tax information.</param>
        /// <returns>A JSON result containing the tax percentage information or an error response. The response includes status codes and messages indicating the success or failure of the data retrieval.</returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve tax percentage information. It constructs the request URL using the provided parameters: `custId`, `CustomerSalesTaxTypeId`, 
        /// `leaseLocId`, and `branchLocationId`. Upon receiving the response, it checks if the response code indicates success (HTTP 200 OK). If successful, it returns the tax percentage 
        /// information in JSON format. If the response indicates failure or if an exception occurs, it logs the error and returns a JSON response with an internal server error status. 
        /// The method is designed to handle potential errors by catching exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> GetTaxesByCustomerSalesTaxType(long custId, int CustomerSalesTaxTypeId, Guid leaseLocId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetTaxPercentageForJobTicket?customerId=" + custId + "&CustomerSalesTaxTypeId=" + CustomerSalesTaxTypeId + "&leaseLocationId=" + leaseLocId + "&branchLocationId=" + branchLocationId, tokenValue);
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

                _logger.LogError($"JobTicket - GetTaxesByCustomerSalesTaxType  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of purchase orders based on the provided customer ID, lease location ID, and purchase order IDs.
        /// </summary>
        /// <param name="custId">The ID of the customer for whom the purchase orders are being retrieved.</param>
        /// <param name="leaseLocId">The ID of the lease location associated with the purchase orders.</param>
        /// <param name="purchaseId">A list of purchase order IDs to be used for retrieving the purchase orders.</param>
        /// <returns>A JSON result containing the list of purchase orders or an error response. The response includes status codes and messages indicating the success or failure of the data retrieval.</returns>
        /// <remarks>
        /// This method sends a POST request to the server to retrieve a list of purchase orders. It constructs a request payload using the provided parameters: `custId`, `leaseLocId`, and 
        /// `purchaseId`. The request payload is serialized into a JSON format before being sent to the server. Upon receiving the response, it checks if the response code indicates success 
        /// (HTTP 200 OK). If successful, it returns the list of purchase orders in JSON format along with a success code (200). If the response indicates failure or if an exception occurs, 
        /// it logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by catching exceptions and providing 
        /// appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> FillPOList(long custId, Guid leaseLocId, List<Guid> purchaseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    PurchaseOrderId = purchaseId,
                    CustomerId = custId
                };

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/FillPurchaseOrder", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    FillPurchaseOrderNo fillPurchaseOrderNo = JsonConvert.DeserializeObject<FillPurchaseOrderNo>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { Data = fillPurchaseOrderNo, Code = 200 });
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

                _logger.LogError($"JobTicket - FillPOList  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of equipment purchase order numbers based on the provided customer ID, lease location ID, and project ID.
        /// </summary>
        /// <param name="custId">The ID of the customer for whom the equipment purchase orders are being retrieved.</param>
        /// <param name="leaseLocId">The ID of the lease location associated with the equipment purchase orders. This parameter is not used in the current implementation but is included in case it's needed for future extensions.</param>
        /// <param name="projectId">The ID of the project associated with the equipment purchase orders.</param>
        /// <returns>A JSON result containing the list of equipment purchase order numbers or an error response. The response includes status codes and messages indicating the success or failure of the data retrieval.</returns>
        /// <remarks>
        /// This method sends a POST request to the server to retrieve a list of equipment purchase order numbers. It constructs a request payload using the provided parameters: `custId` and 
        /// `projectId`. The request payload is serialized into a JSON format before being sent to the server. Upon receiving the response, it checks if the response code indicates success 
        /// (HTTP 200 OK). If successful, it returns the list of equipment purchase order numbers in JSON format along with a success code (200). If the response indicates failure or if 
        /// an exception occurs, it logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by catching exceptions 
        /// and providing appropriate feedback.
        /// </remarks
        public async Task<IActionResult> FillEquipmentPurchaseOrderNo(long custId, long branchId, Guid leaseLocId, Guid projectId, long? itemClassId, Guid jobClassTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    ProjectId = projectId,
                    CustomerId = custId,
                    BranchLocationId = branchId,
                    JobClassTypeId = jobClassTypeId,
                    Categories = itemClassId.HasValue ? new List<long> { itemClassId.Value } : new List<long>()
                };

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/FillEquipmentPurchaseOrderNo", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    FillPurchaseOrderNo fillPurchaseOrderNo = JsonConvert.DeserializeObject<FillPurchaseOrderNo>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { Data = fillPurchaseOrderNo, Code = 200 });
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

                _logger.LogError($"JobTicket - FillEquipmentPurchaseOrderNo  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of haul purchase order numbers based on the provided customer ID, lease location ID, and project ID.
        /// </summary>
        /// <param name="custId">The ID of the customer for whom the haul purchase orders are being retrieved.</param>
        /// <param name="leaseLocId">The ID of the lease location associated with the haul purchase orders. This parameter is included for consistency but is not used in the current implementation.</param>
        /// <param name="projectId">The ID of the project associated with the haul purchase orders.</param>
        /// <returns>A JSON result containing the list of haul purchase order numbers or an error response. The response includes status codes and messages indicating the success or failure of the data retrieval.</returns>
        /// <remarks>
        /// This method sends a POST request to the server to retrieve a list of haul purchase order numbers. It constructs a request payload using the provided parameters: `custId` and 
        /// `projectId`. The request payload is serialized into JSON format before being sent to the server. Upon receiving the response, it checks if the response code indicates success 
        /// (HTTP 200 OK). If successful, it returns the list of haul purchase order numbers in JSON format along with a success code (200). If the response indicates failure or if 
        /// an exception occurs, it logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by catching exceptions 
        /// and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> FillHaulPurchaseOrderNo(long custId, long branchId, Guid leaseLocId, Guid projectId, long? itemClassId, Guid jobClassTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    ProjectId = projectId,
                    CustomerId = custId,
                    BranchLocationId = branchId,
                    JobClassTypeId = jobClassTypeId,
                    Categories = itemClassId.HasValue ? new List<long> { itemClassId.Value } : new List<long>()
                };

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/FillHaulPurchaseOrderNo", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    FillPurchaseOrderNo fillPurchaseOrderNo = JsonConvert.DeserializeObject<FillPurchaseOrderNo>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { Data = fillPurchaseOrderNo, Code = 200 });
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

                _logger.LogError($"JobTicket - FillHaulPurchaseOrderNo  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of service purchase order numbers based on the provided customer ID, lease location ID, and project ID.
        /// </summary>
        /// <param name="custId">The ID of the customer for whom the service purchase orders are being retrieved.</param>
        /// <param name="leaseLocId">The ID of the lease location associated with the service purchase orders. This parameter is included for consistency but is not used in the current implementation.</param>
        /// <param name="projectId">The ID of the project associated with the service purchase orders.</param>
        /// <returns>A JSON result containing the list of service purchase order numbers or an error response. The response includes status codes and messages indicating the success or failure of the data retrieval.</returns>
        /// <remarks>
        /// This method sends a POST request to the server to retrieve a list of service purchase order numbers. It constructs a request payload using the provided parameters: `custId` and 
        /// `projectId`. The request payload is serialized into JSON format before being sent to the server. Upon receiving the response, it checks if the response code indicates success 
        /// (HTTP 200 OK). If successful, it returns the list of service purchase order numbers in JSON format along with a success code (200). If the response indicates failure or if 
        /// an exception occurs, it logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by catching exceptions 
        /// and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> FillServicePurchaseOrderNo(long custId, long branchId, Guid? leaseLocationId, Guid projectId, long? itemClassId, Guid jobClassTypeId, long? subCustomerId, string afeNumber)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    ProjectId = projectId,
                    CustomerId = custId,
                    BranchLocationId = branchId,
                    JobClassTypeId = jobClassTypeId,
                    SubCustomerId = subCustomerId,
                    Categories = itemClassId.HasValue ? new List<long> { itemClassId.Value } : new List<long>(),
                    AFENumber = afeNumber,
                    LeaseLocationId = leaseLocationId
                };

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/FillServicePurchaseOrderNo", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    FillPurchaseOrderNo fillPurchaseOrderNo = JsonConvert.DeserializeObject<FillPurchaseOrderNo>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { Data = fillPurchaseOrderNo, Code = 200 });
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

                _logger.LogError($"JobTicket - FillServicePurchaseOrderNo  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of fleet purchase order numbers based on the provided customer ID and project ID.
        /// </summary>
        /// <param name="custId">The ID of the customer for whom the fleet purchase orders are being retrieved.</param>
        /// <param name="projectId">The ID of the project associated with the fleet purchase orders.</param>
        /// <returns>A JSON result containing the list of fleet purchase order numbers or an error response. The response includes status codes and messages indicating the success or failure of the data retrieval.</returns>
        /// <remarks>
        /// This method sends a POST request to the server to retrieve a list of fleet purchase order numbers. It constructs a request payload using the provided parameters: `custId` and 
        /// `projectId`. The request payload is serialized into JSON format before being sent to the server. Upon receiving the response, it checks if the response code indicates success 
        /// (HTTP 200 OK). If successful, it returns the list of fleet purchase order numbers in JSON format along with a success code (200). If the response indicates failure or if 
        /// an exception occurs, it logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by catching exceptions 
        /// and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> FillFleetPurchaseOrderNo(long custId, long branchId, Guid projectId, long? itemClassId, Guid jobClassTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    ProjectId = projectId,
                    CustomerId = custId,
                    BranchLocationId = branchId,
                    JobClassTypeId = jobClassTypeId,
                    Categories = itemClassId.HasValue ? new List<long> { itemClassId.Value } : new List<long>()
                };

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/FillFleetPurchaseOrderNo", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    FillPurchaseOrderNo fillPurchaseOrderNo = JsonConvert.DeserializeObject<FillPurchaseOrderNo>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { Data = fillPurchaseOrderNo, Code = 200 });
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

                _logger.LogError($"JobTicket - FillEquipmentPurchaseOrderNo  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of material purchase order numbers based on the provided customer ID, lease location ID, and project ID.
        /// </summary>
        /// <param name="custId">The ID of the customer for whom the material purchase orders are being retrieved.</param>
        /// <param name="leaseLocId">The ID of the lease location associated with the material purchase orders.</param>
        /// <param name="projectId">The ID of the project associated with the material purchase orders.</param>
        /// <returns>A JSON result containing the list of material purchase order numbers or an error response. The response includes status codes and messages indicating the success or failure of the data retrieval.</returns>
        /// <remarks>
        /// This method sends a POST request to the server to retrieve a list of material purchase order numbers. It constructs a request payload using the provided parameters: `custId`, 
        /// `leaseLocId`, and `projectId`. The request payload is serialized into JSON format before being sent to the server. Upon receiving the response, it checks if the response code 
        /// indicates success (HTTP 200 OK). If successful, it returns the list of material purchase order numbers in JSON format along with a success code (200). If the response indicates 
        /// failure or if an exception occurs, it logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by 
        /// catching exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> FillMaterialPurchaseOrderNo(long custId, long branchId, Guid leaseLocId, Guid projectId, long? itemClassId, Guid jobClassTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PoToItemViewModel poToItemViewModel = new PoToItemViewModel
                {
                    ProjectId = projectId,
                    CustomerId = custId,
                    BranchLocationId = branchId,
                    JobClassTypeId = jobClassTypeId,
                    Categories = itemClassId.HasValue ? new List<long> { itemClassId.Value } : new List<long>()
                };

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(poToItemViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/FillMaterialPurchaseOrderNo", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    FillPurchaseOrderNo fillPurchaseOrderNo = JsonConvert.DeserializeObject<FillPurchaseOrderNo>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { Data = fillPurchaseOrderNo, Code = 200 });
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

                _logger.LogError($"JobTicket - FillEquipmentPurchaseOrderNo  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves employee rates based on various parameters including customer ID, employee ID, rate ID, quantity, job class type, lease location, branch location, user ID, and project markup flag.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom the employee rates are being retrieved.</param>
        /// <param name="employeeId">The ID of the employee whose rates are being queried.</param>
        /// <param name="rateId">The ID of the rate type being used.</param>
        /// <param name="qty">The quantity for which the rates are being calculated.</param>
        /// <param name="jobClassTypeId">The ID of the job class type associated with the rate.</param>
        /// <param name="leaseLocationId">The ID of the lease location related to the rate.</param>
        /// <param name="branchLocationId">The ID of the branch location where the rate is applied.</param>
        /// <param name="UserId">The ID of the user requesting the rate information.</param>
        /// <param name="IsProjectMarkup">A boolean flag indicating whether the rate includes project markup.</param>
        /// <returns>A JSON result containing the employee rate information or an error response. The result includes the data and a status code indicating the success or failure of the request.</returns>
        /// <remarks>
        /// This method constructs a query string using the provided parameters and sends a GET request to the server to retrieve employee rate information. It deserializes the response 
        /// into an `EmployeeTitlesRateViewModel` object and returns it in JSON format along with a success code (200) if the request is successful. If the response code indicates failure or 
        /// if an exception occurs, the method logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by 
        /// catching exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> GetEmployeeRates(long customerId, long? subCustomerId, Guid employeeId, Guid rateId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid UserId, bool IsProjectMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                if (subCustomerId == null)
                {
                    subCustomerId = 0;
                }
                response = await _apiHelper.GetAsync("CustomerPriceSheet/GetItemRatesForEmployee?customerId=" + customerId + "&subCustomerId=" + subCustomerId + "&itemCodeId=" + employeeId + "&rateTypeId=" + rateId + "&qty=" + qty + "&jobClassTypeId=" + jobClassTypeId + "&leaseLocationId=" + leaseLocationId + "&branchLocationId=" + branchLocationId + "&UserId=" + UserId + "&IsProjectMarkup=" + IsProjectMarkup, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeeTitlesRateViewModel employeeTitlesRateViewModel = JsonConvert.DeserializeObject<EmployeeTitlesRateViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"JobTicket - GetEmployeeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves equipment item code rates based on various parameters including customer ID, item code ID, rate ID, quantity, job class type, lease location, branch location, and purchase order ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom the equipment item code rates are being retrieved.</param>
        /// <param name="itemCodeId">The ID of the equipment item code for which rates are being queried.</param>
        /// <param name="rateId">The ID of the rate type being used.</param>
        /// <param name="qty">The quantity for which the rates are being calculated.</param>
        /// <param name="jobClassTypeId">The ID of the job class type associated with the rate.</param>
        /// <param name="leaseLocationId">The ID of the lease location related to the rate.</param>
        /// <param name="branchLocationId">The ID of the branch location where the rate is applied.</param>
        /// <param name="purchaseOrderId">The ID of the purchase order related to the equipment item code rate.</param>
        /// <returns>A JSON result containing the equipment item code rate information or an error response. The result includes the data and a status code indicating the success or failure of the request.</returns>
        /// <remarks>
        /// This method constructs a query string using the provided parameters and sends a GET request to the server to retrieve equipment item code rate information. It deserializes the response 
        /// into an `ItemClassRateViewModel` object and returns it in JSON format along with a success code (200) if the request is successful. If the response code indicates failure or 
        /// if an exception occurs, the method logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by 
        /// catching exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> GetEquipmentItemCodeRates(long customerId, Guid itemCodeId, Guid rateId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/GetItemRates?customerId=" + customerId + "&itemCodeId=" + itemCodeId + "&rateTypeId=" + rateId + "&qty=" + qty + "&jobClassTypeId=" + jobClassTypeId + "&leaseLocationId=" + leaseLocationId + "&branchLocationId=" + branchLocationId + "&purchaseOrderId=" + purchaseOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemClassRateViewModel equipmentRateViewModel = JsonConvert.DeserializeObject<ItemClassRateViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = equipmentRateViewModel, Code = 200 });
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

                _logger.LogError($"JobTicket - GetEquipmentItemCodeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves haul item code rates based on various parameters including customer ID, item code ID, rate ID, quantity, job class type, lease location, branch location, and purchase order ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom the haul item code rates are being retrieved.</param>
        /// <param name="itemCodeId">The ID of the haul item code for which rates are being queried.</param>
        /// <param name="rateId">The ID of the rate type being used.</param>
        /// <param name="qty">The quantity for which the rates are being calculated.</param>
        /// <param name="jobClassTypeId">The ID of the job class type associated with the rate.</param>
        /// <param name="leaseLocationId">The ID of the lease location related to the rate.</param>
        /// <param name="branchLocationId">The ID of the branch location where the rate is applied.</param>
        /// <param name="purchaseOrderId">The ID of the purchase order related to the haul item code rate.</param>
        /// <returns>A JSON result containing the haul item code rate information or an error response. The result includes the data and a status code indicating the success or failure of the request.</returns>
        /// <remarks>
        /// This method constructs a query string using the provided parameters and sends a GET request to the server to retrieve haul item code rate information. It deserializes the response 
        /// into an `ItemClassRateViewModel` object and returns it in JSON format along with a success code (200) if the request is successful. If the response code indicates failure or 
        /// if an exception occurs, the method logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by 
        /// catching exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> GetHaulItemCodeRates(long customerId, Guid itemCodeId, Guid rateId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/GetItemRates?customerId=" + customerId + "&itemCodeId=" + itemCodeId + "&rateTypeId=" + rateId + "&qty=" + qty + "&jobClassTypeId=" + jobClassTypeId + "&leaseLocationId=" + leaseLocationId + "&branchLocationId=" + branchLocationId + "&purchaseOrderId=" + purchaseOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemClassRateViewModel haulRateViewModel = JsonConvert.DeserializeObject<ItemClassRateViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = haulRateViewModel, Code = 200 });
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

                _logger.LogError($"JobTicket - GetHaulItemCodeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves service item code rates based on various parameters including customer ID, item code ID, rate ID, quantity, job class type, lease location, branch location, and purchase order ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom the service item code rates are being retrieved.</param>
        /// <param name="itemCodeId">The ID of the service item code for which rates are being queried.</param>
        /// <param name="rateId">The ID of the rate type being used.</param>
        /// <param name="qty">The quantity for which the rates are being calculated.</param>
        /// <param name="jobClassTypeId">The ID of the job class type associated with the rate.</param>
        /// <param name="leaseLocationId">The ID of the lease location related to the rate.</param>
        /// <param name="branchLocationId">The ID of the branch location where the rate is applied.</param>
        /// <param name="purchaseOrderId">The ID of the purchase order related to the service item code rate.</param>
        /// <returns>A JSON result containing the service item code rate information or an error response. The result includes the data and a status code indicating the success or failure of the request.</returns>
        /// <remarks>
        /// This method constructs a query string using the provided parameters and sends a GET request to the server to retrieve service item code rate information. It deserializes the response 
        /// into an `ItemClassRateViewModel` object and returns it in JSON format along with a success code (200) if the request is successful. If the response code indicates failure or 
        /// if an exception occurs, the method logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by 
        /// catching exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> GetServiceItemCodeRates(long customerId, Guid itemCodeId, Guid rateId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/GetItemRates?customerId=" + customerId + "&itemCodeId=" + itemCodeId + "&rateTypeId=" + rateId + "&qty=" + qty + "&jobClassTypeId=" + jobClassTypeId + "&leaseLocationId=" + leaseLocationId + "&branchLocationId=" + branchLocationId + "&purchaseOrderId=" + purchaseOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemClassRateViewModel serviceRateViewModel = JsonConvert.DeserializeObject<ItemClassRateViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = serviceRateViewModel, Code = 200 });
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

                _logger.LogError($"JobTicket - GetServiceItemCodeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves material item code rates based on various parameters including customer ID, item code ID, rate ID, quantity, job class type, lease location, branch location, and purchase order ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom the material item code rates are being retrieved.</param>
        /// <param name="itemCodeId">The ID of the material item code for which rates are being queried.</param>
        /// <param name="rateId">The ID of the rate type being used.</param>
        /// <param name="qty">The quantity for which the rates are being calculated.</param>
        /// <param name="jobClassTypeId">The ID of the job class type associated with the rate.</param>
        /// <param name="leaseLocationId">The ID of the lease location related to the rate.</param>
        /// <param name="branchLocationId">The ID of the branch location where the rate is applied.</param>
        /// <param name="purchaseOrderId">The ID of the purchase order related to the material item code rate.</param>
        /// <returns>A JSON result containing the material item code rate information or an error response. The result includes the data and a status code indicating the success or failure of the request.</returns>
        /// <remarks>
        /// This method constructs a query string using the provided parameters and sends a GET request to the server to retrieve material item code rate information. It deserializes the response 
        /// into an `ItemClassRateViewModel` object and returns it in JSON format along with a success code (200) if the request is successful. If the response code indicates failure or 
        /// if an exception occurs, the method logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by 
        /// catching exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> GetMaterialItemCodeRates(long customerId, Guid itemCodeId, Guid rateId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/GetItemRates?customerId=" + customerId + "&itemCodeId=" + itemCodeId + "&rateTypeId=" + rateId + "&qty=" + qty + "&jobClassTypeId=" + jobClassTypeId + "&leaseLocationId=" + leaseLocationId + "&branchLocationId=" + branchLocationId + "&purchaseOrderId=" + purchaseOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemClassRateViewModel materialRateViewModel = JsonConvert.DeserializeObject<ItemClassRateViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = materialRateViewModel, Code = 200 });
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

                _logger.LogError($"JobTicket - GetMaterialItemCodeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves fleet asset rates based on various parameters including customer ID, fleet asset ID, rate ID, quantity, job class type, lease location, and branch location.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom the fleet rates are being retrieved.</param>
        /// <param name="fleetId">The ID of the fleet asset for which rates are being queried.</param>
        /// <param name="rateId">The ID of the rate type being used.</param>
        /// <param name="qty">The quantity for which the rates are being calculated.</param>
        /// <param name="jobClassTypeId">The ID of the job class type associated with the rate.</param>
        /// <param name="leaseLocationId">The ID of the lease location related to the rate.</param>
        /// <param name="branchLocationId">The ID of the branch location where the rate is applied.</param>
        /// <returns>A JSON result containing the fleet asset rate information or an error response. The result includes the data and a status code indicating the success or failure of the request.</returns>
        /// <remarks>
        /// This method constructs a query string using the provided parameters and sends a GET request to the server to retrieve fleet asset rate information. It deserializes the response 
        /// into an `ItemClassRateViewModel` object and returns it in JSON format along with a success code (200) if the request is successful. If the response code indicates failure or 
        /// if an exception occurs, the method logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by 
        /// catching exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> GetFleetRate(long customerId, Guid fleetId, Guid rateId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/GetAssetRates?customerId=" + customerId + "&assignAssetId=" + fleetId + "&rateTypeId=" + rateId + "&qty=" + qty + "&jobClassTypeId=" + jobClassTypeId + "&leaseLocationId=" + leaseLocationId + "&branchLocationId=" + branchLocationId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemClassRateViewModel fleetRateViewModel = JsonConvert.DeserializeObject<ItemClassRateViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = fleetRateViewModel, Code = 200 });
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

                _logger.LogError($"JobTicket - GetMaterialItemCodeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Generates invoices for a list of job ticket IDs in a combined operation.
        /// </summary>
        /// <param name="IdList">A list of GUIDs representing the job ticket IDs for which invoices are to be generated.</param>
        /// <returns>A JSON result containing the response from the server, including the status code and any relevant data. 
        /// If the request is successful, it returns the server's response with a success code (200). In case of failure or an error, 
        /// it returns the server's response or an internal server error status code (500) with the error message.</returns>
        /// <remarks>
        /// This method handles a POST request to generate invoices for multiple job tickets in one operation. It constructs a 
        /// `GenerateInvoice` object, populates it with the provided job ticket IDs, and sends it as a JSON payload in a POST request 
        /// to the server. The method processes the server's response, returning it in JSON format. In case of an exception, it logs 
        /// the error and returns an internal server error response. The method is protected by a user permission attribute to ensure 
        /// only authorized users can access it.
        /// </remarks>
        [HttpPost]
        [ValidateUserPermission("Combine GenerateInvoice")]
        public async Task<IActionResult> CombinedGenerateInvoice(List<Guid> IdList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                GenerateInvoice generateInvoice = new GenerateInvoice();
                generateInvoice.JobTicketId.AddRange(IdList);
                string requestBody = JsonConvert.SerializeObject(generateInvoice, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Invoice/CombinedGenerateInvoice", requestBody, tokenValue);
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
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - CombinedGenerateInvoice  {ex.Message}");
                return Json(response);
            }
        }

        #region Grid DDl Filter

        /// <summary>
        /// Retrieves a list of job ticket status options as an enumerable.
        /// </summary>
        /// <returns>A JSON result containing a list of `EnumModel` objects representing the available job ticket status options.
        /// Each `EnumModel` contains a numeric value and the corresponding name of the status.</returns>
        /// <remarks>
        /// This method handles a GET request to provide a list of job ticket statuses based on the `ApprovedStatusEnum` enum. 
        /// It converts the enum values into a list of `EnumModel` objects, where each object contains the numeric value and 
        /// the name of the status. The result is returned in JSON format. This can be useful for populating dropdowns or 
        /// filters in a user interface where users need to select from predefined job ticket status options.
        /// </remarks>
        [HttpGet]
        public IActionResult JobTicketStatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves a list of job ticket status options as an enumerable.
        /// </summary>
        /// <returns>A JSON result containing a list of `EnumModel` objects representing the available job ticket status options.
        /// Each `EnumModel` contains a numeric value and the corresponding name of the status.</returns>
        /// <remarks>
        /// This method handles a GET request to provide a list of job ticket statuses based on the `ApprovedStatusEnum` enum. 
        /// It converts the enum values into a list of `EnumModel` objects, where each object contains the numeric value and 
        /// the name of the status. The result is returned in JSON format. This can be useful for populating dropdowns or 
        /// filters in a user interface where users need to select from predefined job ticket status options.
        /// </remarks>
        [HttpGet]
        public IActionResult InvoiceStatusFilter()
        {
            List<EnumModel> enumJobPayType = ((InvoicePaidStatusEnum[])Enum.GetValues(typeof(InvoicePaidStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).ToList();
            //enumJobPayType.Add(((InvoicePaidStatusEnum[])Enum.GetValues(typeof(InvoicePaidStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).FirstOrDefault(p=>p.Value == (int)InvoicePaidStatusEnum.));
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves a list of all customers for job ticket filtering.
        /// </summary>
        /// <returns>A JSON result containing a list of `SelectListItem` objects representing the available customers.
        /// Each `SelectListItem` includes the value and text for customer selection in a filter or dropdown.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of all customers from the API. It uses the token value from 
        /// the user's claims to authenticate the request. If the API call is successful and returns data, the response 
        /// data is deserialized into a list of `SelectListItem` objects, which are then returned as a JSON result. 
        /// This can be used in user interfaces to populate dropdowns or filters where users need to select from a list of customers.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> JobTicketCustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetAllCustomersList", tokenValue);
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
                _logger.LogError($"JobTicket - JobTicketCustomerFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all supervisors for job ticket filtering.
        /// </summary>
        /// <returns>A JSON result containing a list of `SelectListItem` objects representing the available supervisors.
        /// Each `SelectListItem` includes the value and text for supervisor selection in a filter or dropdown.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of all supervisors from the API. It uses the token value from 
        /// the user's claims to authenticate the request. If the API call is successful and returns data, the response 
        /// data is deserialized into a list of `SelectListItem` objects, which are then returned as a JSON result. 
        /// This can be used in user interfaces to populate dropdowns or filters where users need to select from a list of supervisors.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> JobTicketSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetAllSupervisorsList", tokenValue);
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
                _logger.LogError($"JobTicket - JobTicketSupervisorFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all lease locations for job ticket filtering.
        /// </summary>
        /// <returns>A JSON result containing a list of `SelectListItem` objects representing the available lease locations.
        /// Each `SelectListItem` includes the value and text for lease location selection in a filter or dropdown.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of all lease locations from the API. It uses the token value from 
        /// the user's claims to authenticate the request. If the API call is successful and returns data, the response 
        /// data is deserialized into a list of `SelectListItem` objects, which are then returned as a JSON result. 
        /// This can be used in user interfaces to populate dropdowns or filters where users need to select from a list of lease locations.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> JobTicketLeaseLocFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetAllLeaseLocsList", tokenValue);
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
                _logger.LogError($"JobTicket - JobTicketLeaseLocFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all billing types for job ticket filtering.
        /// </summary>
        /// <returns>A JSON result containing a list of `SelectListItem` objects representing the available billing types.
        /// Each `SelectListItem` includes the value and text for billing type selection in a filter or dropdown.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of all billing types from the API. It uses the token value from 
        /// the user's claims to authenticate the request. If the API call is successful and returns data, the response 
        /// data is deserialized into a list of `SelectListItem` objects, which are then returned as a JSON result. 
        /// This can be used in user interfaces to populate dropdowns or filters where users need to select from a list of billing types.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> JobTicketBillTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetAllBillTypesList", tokenValue);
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
                _logger.LogError($"JobTicket - JobTicketBillTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all class types for job ticket filtering.
        /// </summary>
        /// <returns>A JSON result containing a list of `SelectListItem` objects representing the available class types.
        /// Each `SelectListItem` includes the value and text for class type selection in a filter or dropdown.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of all class types from the API. It uses the token value from 
        /// the user's claims to authenticate the request. If the API call is successful and returns data, the response 
        /// data is deserialized into a list of `SelectListItem` objects, which are then returned as a JSON result. 
        /// This can be used in user interfaces to populate dropdowns or filters where users need to select from a list of class types.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> JobTicketClassTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetAllClassTypesList", tokenValue);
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
                _logger.LogError($"JobTicket - JobTicketClassTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of job ticket numbers for filtering purposes.
        /// </summary>
        /// <returns>A JSON result containing a list of `SelectListItem` objects representing the available job ticket numbers.
        /// Each `SelectListItem` includes the value and text for job ticket number selection in a filter or dropdown.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of job ticket numbers from the API. It uses the token value from 
        /// the user's claims to authenticate the request. If the API call is successful and returns data, the response 
        /// data is deserialized into a list of `SelectListItem` objects, which are then returned as a JSON result. 
        /// This can be used in user interfaces to populate dropdowns or filters where users need to select from a list of job ticket numbers.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> JobTicketNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllJTNoList", tokenValue);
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
                _logger.LogError($"JobTicket - JobTicketNoFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of options for ordering job tickets.
        /// </summary>
        /// <returns>A JSON result containing a list of `SelectListItem` objects representing the available order-by options for job tickets.
        /// Each `SelectListItem` includes the value and text for selecting the order criterion in a filter or sorting control.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of available order-by options for job tickets from the API. 
        /// It uses the token value from the user's claims for authentication. If the API call is successful and returns data, 
        /// the response data is deserialized into a list of `SelectListItem` objects, which are then returned as a JSON result. 
        /// This list can be used in user interfaces to provide sorting options for job tickets, allowing users to order the list 
        /// based on different criteria (e.g., date, priority, etc.).
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> JTOrderByFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetAllJTOrderBy", tokenValue);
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
                _logger.LogError($"JobTicket - JTOrderByFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of available options for the "AFE" (Authorization for Expenditure) filter in job tickets.
        /// </summary>
        /// <returns>A JSON result containing a list of `SelectListItem` objects representing the available AFE options for job tickets.
        /// Each `SelectListItem` includes the value and text for selecting an AFE option in a filter control.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of available AFE options from the API. 
        /// It uses the token value from the user's claims for authentication. If the API call is successful and returns data, 
        /// the response data is deserialized into a list of `SelectListItem` objects, which are then returned as a JSON result. 
        /// This list can be used in user interfaces to provide filtering options based on AFE, allowing users to filter job tickets 
        /// by specific authorization for expenditure criteria.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> JTAFEFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetAllJTAFE", tokenValue);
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
                _logger.LogError($"JobTicket - JTAFEFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of available job ticket invoices for filtering purposes.
        /// </summary>
        /// <returns>A JSON result containing a list of `SelectListItem` objects representing the available job ticket invoices.
        /// Each `SelectListItem` includes the value and text for selecting an invoice option in a filter control.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of available job ticket invoices from the API. 
        /// It uses the token value from the user's claims for authentication. If the API call is successful and returns data, 
        /// the response data is deserialized into a list of `SelectListItem` objects, which are then returned as a JSON result. 
        /// This list can be used in user interfaces to provide filtering options based on job ticket invoices, allowing users to 
        /// filter job tickets by specific invoice criteria.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> JTInvoiceFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetAllJTInvoice", tokenValue);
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
                _logger.LogError($"JobTicket - JTInvoiceFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customer foremen for filtering purposes.
        /// </summary>
        /// <returns>A JSON result containing a list of `SelectListItem` objects representing the available customer foremen.
        /// Each `SelectListItem` includes the value and text for selecting a foreman option in a filter control.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of customer foremen from the API. 
        /// It uses the token value from the user's claims for authentication. If the API call is successful and returns data, 
        /// the response data is deserialized into a list of `SelectListItem` objects, which are then returned as a JSON result. 
        /// This list can be used in user interfaces to provide filtering options based on customer foremen, allowing users to 
        /// filter job tickets or other records by specific foreman criteria.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> CustomerForemanFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetAllCustomerForemanList", tokenValue);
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
        /// Retrieves a list of status options for filtering purposes.
        /// </summary>
        /// <returns>A JSON result containing a list of `EnumModel` objects representing the available status options.
        /// Each `EnumModel` includes the value and name of the status for selection in a filter control.</returns>
        /// <remarks>
        /// This method handles a GET request to fetch a list of statuses based on the `PaidStatusEnum` enumeration.
        /// It converts the enumeration values to a list of `EnumModel` objects, where each object contains a numeric value 
        /// and the string representation of the enumeration name. The resulting list is returned as a JSON result, which can be used 
        /// in user interfaces to provide filtering options based on different status values, allowing users to filter records by 
        /// specific statuses.
        /// </remarks>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((PaidStatusEnum[])Enum.GetValues(typeof(PaidStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).ToList();
            return Json(enumJobPayType);
        }

        #endregion
        /// <summary>
        /// Retrieves the sales tax percentage based on various parameters.
        /// </summary>
        /// <param name="customerId">The ID of the customer for which the tax percentage is being requested.</param>
        /// <param name="jobClassTypeId">The ID of the job class type to determine the applicable tax rate.</param>
        /// <param name="leaseLocationId">The ID of the lease location related to the tax calculation.</param>
        /// <param name="branchLocationId">The ID of the branch location to consider for tax rate determination.</param>
        /// <param name="employeeId">The ID of the employee related to the tax calculation.</param>
        /// <param name="UOMForCustomerAndVendorId">The unit of measure ID used for the customer and vendor tax calculation.</param>
        /// <returns>A JSON result containing the sales tax information for the specified parameters. The result includes 
        /// a `SalesTaxInfoViewModel` object that holds details about the applicable sales tax percentage.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch the sales tax percentage based on the provided parameters. 
        /// It constructs a request to the "JobTicketTaxMaster/GetTaxPercentage" API endpoint with the necessary query parameters 
        /// to retrieve tax information. The response is deserialized into a `SalesTaxInfoViewModel` object, which is then 
        /// returned as a JSON result. This method is useful for obtaining tax rates that vary by customer, job class, location, 
        /// and other criteria, allowing for accurate tax calculations in the application.
        /// </remarks>
        public async Task<IActionResult> GetTaxPercentage(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid employeeId, Guid UOMForCustomerAndVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/GetTaxPercentage?customerId=" + customerId + "&jobClassTypeId=" + jobClassTypeId + "&leaseLocationId=" + leaseLocationId + "&branchLocationId=" + branchLocationId + "&employeeId=" + employeeId + "&UOMForCustomerAndVendorId=" + UOMForCustomerAndVendorId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    SalesTaxInfoViewModel salesTaxInfoViewModel = JsonConvert.DeserializeObject<SalesTaxInfoViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = salesTaxInfoViewModel, Code = 200 });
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

                _logger.LogError($"JobTicket - GetEmployeeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the sales tax percentage based on various parameters.
        /// </summary>
        /// <param name="customerId">The ID of the customer for which the tax percentage is being requested.</param>
        /// <param name="jobClassTypeId">The ID of the job class type to determine the applicable tax rate.</param>
        /// <param name="leaseLocationId">The ID of the lease location related to the tax calculation.</param>
        /// <param name="branchLocationId">The ID of the branch location to consider for tax rate determination.</param>
        /// <param name="employeeId">The ID of the employee related to the tax calculation.</param>
        /// <param name="UOMForCustomerAndVendorId">The unit of measure ID used for the customer and vendor tax calculation.</param>
        /// <returns>A JSON result containing the sales tax information for the specified parameters. The result includes 
        /// a `SalesTaxInfoViewModel` object that holds details about the applicable sales tax percentage.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch the sales tax percentage based on the provided parameters. 
        /// It constructs a request to the "JobTicketTaxMaster/GetTaxPercentage" API endpoint with the necessary query parameters 
        /// to retrieve tax information. The response is deserialized into a `SalesTaxInfoViewModel` object, which is then 
        /// returned as a JSON result. This method is useful for obtaining tax rates that vary by customer, job class, location, 
        /// and other criteria, allowing for accurate tax calculations in the application.
        /// </remarks>
        public async Task<IActionResult> GetTaxPercentageForAsset(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid assignAssetId, Guid UOMForCustomerAndVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/GetTaxPercentageForAsset?customerId=" + customerId + "&jobClassTypeId=" + jobClassTypeId + "&leaseLocationId=" + leaseLocationId + "&branchLocationId=" + branchLocationId + "&assignAssetId=" + assignAssetId + "&UOMForCustomerAndVendorId=" + UOMForCustomerAndVendorId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    SalesTaxInfoViewModel salesTaxInfoViewModel = JsonConvert.DeserializeObject<SalesTaxInfoViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = salesTaxInfoViewModel, Code = 200 });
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

                _logger.LogError($"JobTicket - GetEmployeeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the per diem request details for a specific job ticket.
        /// </summary>
        /// <param name="id">The ID of the job ticket for which the per diem request details are to be retrieved.</param>
        /// <returns>A partial view containing the per diem request details for the specified job ticket. 
        /// If the details are successfully retrieved, the view is populated with the `JobTicketPerDiemRequestViewModel` data. 
        /// If an error occurs or the data cannot be retrieved, an empty view model is returned.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch the per diem request details for a specific job ticket identified by the provided ID.
        /// It constructs a request to the "JobTicket/AddPerDiemRequest" API endpoint with the necessary query parameter to retrieve the data.
        /// If the response is successful and contains data, the method deserializes it into a `JobTicketPerDiemRequestViewModel` object and 
        /// returns a partial view named "_AddEditPerDiemRequest" populated with this data. 
        /// In the event of an error, the method logs the exception and returns an empty view model.
        /// </remarks>
        public async Task<IActionResult> AddPerDiemRequest(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/AddPerDiemRequest?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketPerDiemRequestViewModel jobTicketPerDiemRequestViewModel = JsonConvert.DeserializeObject<JobTicketPerDiemRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditPerDiemRequest", jobTicketPerDiemRequestViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddPerDiemRequest  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditPerDiemRequest", new JobTicketPerDiemRequestViewModel());
        }

        /// <summary>
        /// Retrieves a list of per diem request dates for a specific employee.
        /// </summary>
        /// <param name="employeeId">The ID of the employee for whom the per diem request dates are to be retrieved.</param>
        /// <returns>A JSON response containing a list of per diem request dates for the specified employee. 
        /// If the request is successful and data is retrieved, it returns a JSON object with the data.
        /// If an error occurs, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch the list of per diem request dates associated with the specified employee ID.
        /// It constructs a request to the "JobTicket/GetPerDiemRequestDateList" API endpoint with the employee ID as a query parameter.
        /// If the response is successful and contains data, the method returns this data as a JSON object.
        /// In the event of an error, the method logs the exception and returns a JSON response with the error details.
        /// </remarks>
        public async Task<IActionResult> GetPerDiemRequestDateList(Guid employeeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetPerDiemRequestDateList?employeeId=" + employeeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - GetPerDiemRequestDateList  {ex.Message}");
            }
            return Json(response);
        }

        /// <summary>
        /// Retrieves detailed information about a specific per diem request for a given employee.
        /// </summary>
        /// <param name="perDiemRequestId">The ID of the per diem request to retrieve data for.</param>
        /// <param name="employeeId">The ID of the employee associated with the per diem request.</param>
        /// <returns>A JSON response containing detailed information about the specified per diem request. 
        /// If the request is successful and data is retrieved, it returns a JSON object with the data.
        /// If an error occurs, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch detailed data for a specific per diem request associated with an employee.
        /// It constructs a request to the "JobTicket/GetPerDiemRequestData" API endpoint with the per diem request ID and employee ID as query parameters.
        /// If the response is successful and contains data, the method returns this data as a JSON object.
        /// In the event of an error, the method logs the exception and returns a JSON response with the error details.
        /// </remarks>
        public async Task<IActionResult> GetPerDiemRequestData(Guid perDiemRequestId, Guid employeeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetPerDiemRequestData?employeeId=" + employeeId + "&perDiemRequestId=" + perDiemRequestId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - GetPerDiemRequestData  {ex.Message}");
            }
            return Json(response);
        }

        /// <summary>
        /// Retrieves a list of projects for a specified customer and type.
        /// </summary>
        /// <param name="custId">The ID of the customer for whom the projects are to be retrieved.</param>
        /// <param name="type">The type of projects to retrieve (e.g., bid class, project type, etc.).</param>
        /// <returns>A JSON response containing the list of projects for the specified customer and type. 
        /// If the request is successful, it returns the project data in JSON format.
        /// If an error occurs, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch a list of projects related to a customer based on the specified type.
        /// It constructs a request to the "JobTicket/FillCustomerProjects" API endpoint with customer ID and type as query parameters.
        /// If the response code indicates success (HTTP 200 OK), it returns the data in JSON format.
        /// If an error occurs during the API call, the method logs the exception and returns the response with error details.
        /// </remarks>
        public async Task<IActionResult> FillProject(long custId, string type)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/FillCustomerProjects?custId=" + custId + "&type=" + type, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    //FillBidClassViewModel data = JsonConvert.DeserializeObject<FillBidClassViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //response.Data = data;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - FillProjectBidClassDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of bid classes for a specified project.
        /// </summary>
        /// <param name="projectId">The ID of the project for which the bid classes are to be retrieved.</param>
        /// <returns>A JSON response containing the list of bid classes for the specified project. 
        /// If the request is successful, it returns the bid class data in JSON format.
        /// If an error occurs, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch a list of bid classes related to a project based on the specified project ID.
        /// It constructs a request to the "JobTicket/FillBidClass" API endpoint with the project ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK), it deserializes the response data into a <see cref="FillBidClassViewModel"/> object 
        /// and returns it in JSON format.
        /// If an error occurs during the API call, the method logs the exception and returns the response with error details.
        /// </remarks>
        public async Task<IActionResult> FillProjectBidClassDdl(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/FillBidClass?projectId=" + projectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    FillBidClassViewModel data = JsonConvert.DeserializeObject<FillBidClassViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //response.Data = data;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - FillProjectBidClassDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of bid classes for a specified change order.
        /// </summary>
        /// <param name="changeOrderId">The ID of the change order for which the bid classes are to be retrieved.</param>
        /// <returns>A JSON response containing the list of bid classes for the specified change order. 
        /// If the request is successful, it returns the bid class data in JSON format.
        /// If an error occurs, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch a list of bid classes related to a change order based on the specified change order ID.
        /// It constructs a request to the "JobTicket/FillChangeOrderBidClass" API endpoint with the change order ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK), it deserializes the response data into a <see cref="FillBidClassViewModel"/> object 
        /// and returns it in JSON format.
        /// If an error occurs during the API call, the method logs the exception and returns the response with error details.
        /// </remarks>
        public async Task<IActionResult> FillChangeOrderBidClassDdl(Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/FillChangeOrderBidClass?ChangeOrderId=" + changeOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    FillBidClassViewModel data = JsonConvert.DeserializeObject<FillBidClassViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //response.Data = data;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - FillProjectBidClassDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of change orders for a specified project.
        /// </summary>
        /// <param name="projectId">The ID of the project for which the change orders are to be retrieved.</param>
        /// <returns>A JSON response containing the list of change orders for the specified project. 
        /// If the request is successful, it returns the change order data in JSON format.
        /// If an error occurs, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch a list of change orders related to a project based on the specified project ID.
        /// It constructs a request to the "JobTicket/FillChangeOrder" API endpoint with the project ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK), it deserializes the response data into a <see cref="FillChangeOrderViewModel"/> object 
        /// and returns it in JSON format.
        /// If an error occurs during the API call, the method logs the exception and returns the response with error details.
        /// </remarks>
        public async Task<IActionResult> FillChangeOrderDdl(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/FillChangeOrder?projectId=" + projectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    FillChangeOrderViewModel data = JsonConvert.DeserializeObject<FillChangeOrderViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //response.Data = data;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - FillProjectBidClassDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of bid items for a specified project and bid class.
        /// </summary>
        /// <param name="projectId">The ID of the project for which the bid items are to be retrieved.</param>
        /// <param name="projectBidClassId">The ID of the bid class for which the bid items are to be retrieved.</param>
        /// <returns>A JSON response containing the list of bid items for the specified project and bid class. 
        /// If the request is successful, it returns the bid item data in JSON format.
        /// If an error occurs, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch a list of bid items related to a project and bid class based on the specified IDs.
        /// It constructs a request to the "JobTicket/FillBidItem" API endpoint with the project ID and bid class ID as query parameters.
        /// If the response code indicates success (HTTP 200 OK), it deserializes the response data into a list of <see cref="SelectListItem"/> objects 
        /// and returns it in JSON format.
        /// If an error occurs during the API call, the method logs the exception and returns the response with error details.
        /// </remarks>
        public async Task<IActionResult> FillProjectBidItemDdl(Guid projectId, Guid projectBidClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/FillBidItem?projectId=" + projectId + "&bidClassId=" + projectBidClassId, tokenValue);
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
                _logger.LogError($"JobTicket - FillProjectBidItemDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of bid items for a specified change order and bid class.
        /// </summary>
        /// <param name="changeOrderId">The ID of the change order for which the bid items are to be retrieved.</param>
        /// <param name="changeOrderBidClassId">The ID of the bid class for which the bid items are to be retrieved.</param>
        /// <returns>A JSON response containing the list of bid items for the specified change order and bid class. 
        /// If the request is successful, it returns the bid item data in JSON format.
        /// If an error occurs, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch a list of bid items related to a change order and bid class based on the specified IDs.
        /// It constructs a request to the "JobTicket/FillChangeOrderBidItem" API endpoint with the change order ID and bid class ID as query parameters.
        /// If the response code indicates success (HTTP 200 OK), it deserializes the response data into a list of <see cref="SelectListItem"/> objects 
        /// and returns it in JSON format.
        /// If an error occurs during the API call, the method logs the exception and returns the response with error details.
        /// </remarks>
        public async Task<IActionResult> FillChangeOrderBidItemDdl(Guid changeOrderId, Guid changeOrderBidClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/FillChangeOrderBidItem?ChangeOrderId=" + changeOrderId + "&bidClassId=" + changeOrderBidClassId, tokenValue);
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
                _logger.LogError($"JobTicket - FillProjectBidItemDdl  {ex.Message}");
                return Json(response);
            }




        }

        /// <summary>
        /// Retrieves the purchase order (PO) name for a specified PO ID.
        /// </summary>
        /// <param name="poId">The ID of the purchase order for which the name is to be retrieved.</param>
        /// <returns>A JSON response containing the name of the purchase order associated with the specified PO ID. 
        /// If the request is successful, it returns the PO name as a <see cref="SelectListItem"/> object in JSON format.
        /// If an error occurs or if the response code indicates failure, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch the name of a purchase order based on the specified PO ID.
        /// It constructs a request to the "JobTicket/GetPONameById" API endpoint with the PO ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK), it deserializes the response data into a <see cref="SelectListItem"/> object
        /// and returns it in JSON format.
        /// If an error occurs during the API call, the method logs the exception and returns the response with error details.
        /// </remarks>
        public async Task<IActionResult> GetPONameById(Guid poId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetPONameById?poId=" + poId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    SelectListItem data = JsonConvert.DeserializeObject<SelectListItem>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"JobTicket - GetPONameById  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the per diem information for a specified employee based on job ticket date, customer ID, and project ID.
        /// </summary>
        /// <param name="employeeId">The ID of the employee for whom the per diem information is to be retrieved.</param>
        /// <param name="jobTicketDate">The date of the job ticket for which the per diem information is being requested.</param>
        /// <param name="customerId">The ID of the customer associated with the job ticket.</param>
        /// <param name="projectId">The ID of the project associated with the job ticket.</param>
        /// <returns>A JSON response containing the per diem information for the specified employee.
        /// If the request is successful, it returns the per diem information as an <see cref="EmployeePrediemResponseModel"/> object in JSON format.
        /// If an error occurs or if the response code indicates failure, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch per diem information for an employee.
        /// It constructs a request to the "JobTicket/GetEmployeePrediem" API endpoint with the employee ID, job ticket date, customer ID,
        /// and project ID as query parameters.
        /// If the response code indicates success (HTTP 200 OK), it deserializes the response data into an <see cref="EmployeePrediemResponseModel"/>
        /// and returns it in JSON format.
        /// If an error occurs during the API call, the method logs the exception and returns the response with error details.
        /// </remarks>
        public async Task<IActionResult> GetEmployeePrediem(Guid employeeId, DateTime jobTicketDate, long customerId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetEmployeePrediem?employeeId=" + employeeId + "&jobTicketDate=" + jobTicketDate + "&customerId=" + customerId + "&projectId=" + projectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    EmployeePrediemResponseModel data = JsonConvert.DeserializeObject<EmployeePrediemResponseModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - GetEmployeePrediem  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the received quantity for a specified item and purchase order (PO) based on the provided type.
        /// </summary>
        /// <param name="itemId">The ID of the item for which the received quantity is being matched.</param>
        /// <param name="poId">The ID of the purchase order associated with the item.</param>
        /// <param name="type">An integer representing the type of the request, which could affect how the quantity is matched or retrieved.</param>
        /// <returns>A JSON response containing the matched received quantity for the specified item and PO.
        /// If the request is successful, it returns a <see cref="MatchPOReceiveQuantityViewModel"/> object in JSON format.
        /// If the item ID and PO ID are both empty, it returns a default value of 0.
        /// If an error occurs or if the response code indicates failure, it returns a JSON response with the error details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch the matched received quantity for an item and PO.
        /// It constructs a request to the "JobTicket/MatchPOReceiveQuantity" API endpoint with the item ID, PO ID, and type as query parameters.
        /// If both item ID and PO ID are empty, the method returns a JSON response with a default data value of 0.
        /// If the response code indicates success (HTTP 200 OK), it deserializes the response data into a <see cref="MatchPOReceiveQuantityViewModel"/>
        /// and returns it in JSON format.
        /// If an error occurs during the API call, the method logs the exception and returns the response with error details.
        /// </remarks>
        public async Task<IActionResult> MatchPOReceiveQuantity(Guid itemId, Guid poId, int type, int detailId, Guid uomTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (itemId == Guid.Empty && poId == Guid.Empty)
                {
                    response.Data = 0;
                    return Json(response);
                }
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/MatchPOReceiveQuantity?itemId=" + itemId + "&poId=" + poId + "&type=" + type + "&detailId=" + detailId + "&uomTypeId=" + uomTypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    MatchPOReceiveQuantityViewModel data = JsonConvert.DeserializeObject<MatchPOReceiveQuantityViewModel>(response.Data.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"JobTicket - MatchPOReceiveQuantity  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves branch mapping data based on the specified branch location ID.
        /// </summary>
        /// <param name="branchLocationId">The ID of the branch location for which the mapping data is to be retrieved.</param>
        /// <returns>A JSON response containing the branch mapping data for the specified branch location ID.
        /// If the request is successful, it returns the raw JSON response from the API endpoint.
        /// If the response code indicates failure, it returns the JSON response with the failure details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch branch mapping data for a given branch location ID.
        /// It constructs a request to the "JobTicket/FillBranchMappingData" API endpoint with the branch location ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK), it returns the raw JSON response from the API endpoint.
        /// If an error occurs during the API call, the method logs the exception and returns the JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> GetBranchMappingData(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/FillBranchMappingData?branchLocationId=" + branchLocationId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    //JobTicketViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - GetBranchMappingData  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves branch mapping data based on the specified branch location ID.
        /// </summary>
        /// <param name="itemClassIds">The ID of the branch location for which the mapping data is to be retrieved.</param>
        /// <returns>A JSON response containing the branch mapping data for the specified branch location ID.
        /// If the request is successful, it returns the raw JSON response from the API endpoint.
        /// If the response code indicates failure, it returns the JSON response with the failure details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch branch mapping data for a given branch location ID.
        /// It constructs a request to the "JobTicket/FillBranchMappingData" API endpoint with the branch location ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK), it returns the raw JSON response from the API endpoint.
        /// If an error occurs during the API call, the method logs the exception and returns the JSON response with error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetJobClassTypesByItemClass(List<long> itemClassIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var payload = JsonConvert.SerializeObject(itemClassIds); // since it's a list

                response = await _apiHelper.PostAsync("JobTicket/GetJobClassTypesByItemClass", payload, tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - GetJobClassTypesByItemClass {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves branch mapping data based on the specified branch location ID.
        /// </summary>
        /// <param name="parentCustomerId">The ID of the branch location for which the mapping data is to be retrieved.</param>
        /// <returns>A JSON response containing the branch mapping data for the specified branch location ID.
        /// If the request is successful, it returns the raw JSON response from the API endpoint.
        /// If the response code indicates failure, it returns the JSON response with the failure details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch branch mapping data for a given branch location ID.
        /// It constructs a request to the "JobTicket/FillBranchMappingData" API endpoint with the branch location ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK), it returns the raw JSON response from the API endpoint.
        /// If an error occurs during the API call, the method logs the exception and returns the JSON response with error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetSubCustomersByParent(long parentCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var payload = JsonConvert.SerializeObject(parentCustomerId); // since it's a list

                response = await _apiHelper.PostAsync("JobTicket/GetSubCustomersByParent", payload, tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - GetJobClassTypesByItemClass {ex.Message}");
                return Json(response);
            }
        }


        public async Task<IActionResult> FillBillingTypeBasedOnJobType(Guid jobClassTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/FillBillingTypeBasedOnJobType?jobClassTypeId=" + jobClassTypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    //JobTicketViewModel jobTicketViewModel = JsonConvert.DeserializeObject<JobTicketViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - FillBillingTypeBasedOnJobType  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific history entry based on the provided ID.
        /// </summary>
        /// <param name="id">The ID of the history entry to retrieve details for.</param>
        /// <returns>A PartialView containing the history details for the specified ID.
        /// If the request is successful and data is returned, it provides the history details view.
        /// If the response code indicates failure or if an exception occurs, it returns an empty history details view.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch details of a specific history entry identified by the provided ID.
        /// It constructs a request to the "JobTicket/ViewHistoryDetail" API endpoint with the history ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK) and data is available, the method deserializes the response data into a 
        /// <see cref="HistoryDetailListViewModel"/> object and returns it in a partial view named "_HistoryDetails".
        /// If an error occurs during the API call or if the response indicates failure, the method logs the exception and returns
        /// an empty <see cref="HistoryDetailListViewModel"/> in the partial view.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ViewHistoryDetail(long id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/ViewHistoryDetail?historyId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    HistoryDetailListViewModel historyDetailListViewModel = JsonConvert.DeserializeObject<HistoryDetailListViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_HistoryDetails", historyDetailListViewModel);
                }
                else
                {
                    return PartialView("_HistoryDetails", new HistoryDetailListViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - ViewHistoryDetail  {ex}");
                return PartialView("_HistoryDetails", new HistoryDetailListViewModel());
            }
        }

        /// <summary>
        /// Retrieves the unit of measure (UOM) for an employee based on their title, project, and customer ID.
        /// </summary>
        /// <param name="employeeTitleId">The ID representing the employee's title.</param>
        /// <param name="projectId">The ID of the project associated with the employee.</param>
        /// <param name="custId">The ID of the customer related to the employee.</param>
        /// <returns>A JSON response containing the unit of measure (UOM) data for the specified employee.
        /// If the request is successful and data is available, it returns the UOM data.
        /// If an error occurs during the API call, it logs the exception and returns an empty <see cref="JobTicketMaterialDetailViewModel"/> object.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch the unit of measure (UOM) for an employee, identified by the provided title ID, project ID, and customer ID.
        /// It constructs a request to the "JobTicket/GetEmployeeUOM" API endpoint with the relevant parameters.
        /// If the response code indicates success (HTTP 200 OK) and data is available, the method returns the response data as JSON.
        /// If an exception occurs during the API call, the method logs the exception and returns an empty <see cref="JobTicketMaterialDetailViewModel"/> object as JSON.
        /// </remarks>
        public async Task<IActionResult> GetEmployeeUOM(Guid employeeTitleId, Guid projectId, long custId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetEmployeeUOM?employeeTitleId=" + employeeTitleId + "&projectId=" + projectId + "&custId=" + custId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response.Data);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - GetMaterialPOItemDetails  {ex.Message}");
                throw;
            }
            return Json(new JobTicketMaterialDetailViewModel());
        }

        /// <summary>
        /// Retrieves the mileage request data for a specific mileage request ID.
        /// </summary>
        /// <param name="mileageRequestId">The ID of the mileage request for which data is to be retrieved.</param>
        /// <returns>A JSON response containing the mileage request data associated with the specified ID.
        /// If the request is successful and data is available, it returns the data as JSON.
        /// If an error occurs during the API call, it logs the exception and returns the error response as JSON.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch the mileage request data using the provided mileage request ID.
        /// It constructs a request to the "JobTicket/GetMileageRequestData" API endpoint with the relevant mileage request ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK) and data is available, the method returns the response data as JSON.
        /// If an exception occurs during the API call, the method logs the exception and returns the error response as JSON.
        /// </remarks>
        public async Task<IActionResult> GetMileageRequestData(Guid mileageRequestId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetMileageRequestData?mileageRequestId=" + mileageRequestId, tokenValue);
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
                _logger.LogError($"JobTicket - GetMileageRequestData  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves dynamic grid column configurations for the "JobTicket" grid view.
        /// </summary>
        /// <returns>A JSON response containing the dynamic column configurations for the "JobTicket" grid view.
        /// If the request is successful and data is available, it returns the column configurations as JSON.
        /// If an error occurs during the API call, it logs the exception and returns the error response as JSON.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch dynamic grid column configurations using the provided grid name ("JobTicket") as a query parameter.
        /// It constructs a request to the "Common/GetGridViewColumnDynamic" API endpoint with the grid name as a query parameter.
        /// If the response code indicates success (HTTP 200 OK) and data is available, the method returns the response data as JSON.
        /// If an exception occurs during the API call, the method logs the exception and returns the error response as JSON.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=JobTicket", tokenValue);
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
                _logger.LogError($"JobTicket - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the dynamic grid column configurations for the "JobTicket" grid view.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid column configurations to be saved.</param>
        /// <returns>A JSON response indicating the success or failure of the save operation.
        /// If the list of columns is empty, it returns a response with a data value of 0.
        /// If the save operation is successful, it returns the API response as JSON.
        /// If an error occurs during the API call, it logs the exception and returns the error response as JSON.</returns>
        /// <remarks>
        /// This method processes a POST request to save dynamic grid column configurations for the "JobTicket" grid view.
        /// It constructs a request to the "Common/SaveGridColumn" API endpoint with the serialized grid column configurations and a grid name ("JobTicket") as part of the request body.
        /// If the provided column list is empty, the method returns a JSON response with a data value of 0.
        /// If the response code indicates success (HTTP 200 OK), the method returns the response data as JSON.
        /// If an exception occurs during the API call, the method logs the exception and returns the error response as JSON.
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
                agc.GridName = "JobTicket";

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
                _logger.LogError($"JobTicket - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configurations for the "JobTicketApproved" grid view.
        /// </summary>
        /// <returns>A JSON response containing the grid column configurations for the "JobTicketApproved" grid view.
        /// If the retrieval is successful (HTTP 200 OK), it returns the API response as JSON.
        /// If an error occurs during the API call, it logs the exception and returns the error response as JSON.</returns>
        /// <remarks>
        /// This method processes a GET request to retrieve dynamic grid column configurations for the "JobTicketApproved" grid view.
        /// It sends a request to the "Common/GetGridViewColumnDynamic" API endpoint with the grid name parameter set to "JobTicketApproved".
        /// If the API response code indicates success (HTTP 200 OK) and data is returned, the method returns the response data as JSON.
        /// If an exception occurs during the API call, the method logs the exception and returns the error response as JSON.
        /// </remarks>
        public async Task<IActionResult> GridLoadHideColumnApproved()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=JobTicketApproved", tokenValue);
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
                _logger.LogError($"JobTicket - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the dynamic grid column configurations for the "JobTicketApproved" grid view.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved.</param>
        /// <returns>A JSON response indicating the result of the save operation.
        /// If the save operation is successful (HTTP 200 OK), it returns the API response as JSON.
        /// If an error occurs during the API call, it logs the exception and returns the error response as JSON.</returns>
        /// <remarks>
        /// This method processes a POST request to save dynamic grid column configurations for the "JobTicketApproved" grid view.
        /// It creates an <see cref="AddGirdColumn"/> object with the provided column list and the grid name set to "JobTicketApproved".
        /// The method serializes this object to JSON and sends it in a POST request to the "Common/SaveGridColumn" API endpoint.
        /// If the API response code indicates success (HTTP 200 OK), the method returns the response data as JSON.
        /// If an exception occurs during the API call, the method logs the exception and returns the error response as JSON.
        /// </remarks>
        public async Task<IActionResult> GridSaveColumnApproved(List<GridColumn> columnList)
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
                agc.GridName = "JobTicketApproved";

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
                _logger.LogError($"JobTicket - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the comments associated with a specific job ticket and renders them in a partial view.
        /// </summary>
        /// <param name="id">The unique identifier of the job ticket for which comments are being retrieved.</param>
        /// <param name="jobTicketNo">The job ticket number to be displayed in the view.</param>
        /// <returns>A partial view containing a list of job ticket comments.
        /// If the API call is successful and data is available, the partial view is populated with the retrieved comments.
        /// If no data is found or an error occurs, an empty list of comments is passed to the partial view.</returns>
        /// <remarks>
        /// This method requires the "View Comment" permission to access.
        /// It sends a GET request to the "JobTicket/GetJobTicketComments" API endpoint with the job ticket ID to retrieve comments.
        /// The retrieved comments are deserialized into a list of <see cref="JobTicketCommentsViewModel"/> objects.
        /// If successful, the comments are displayed in the "_CommentDetail" partial view, with the job ticket number set in the ViewBag.
        /// If an error occurs, the exception is logged, and an empty list of comments is passed to the partial view.
        /// </remarks>
        [ValidateUserPermission("View Comment")]
        public async Task<IActionResult> GetCommentDetails(Guid id, string jobTicketNo)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetJobTicketComments?jobTicketId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JobTicketCommentsViewModel> purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<List<JobTicketCommentsViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.JobTicketNo = jobTicketNo;
                    return PartialView("_CommentDetail", purchaseOrderItemListViewModels);
                }
                else
                {
                    ViewBag.JobTicketNo = jobTicketNo;
                    return PartialView("_CommentDetail", new List<JobTicketCommentsViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - GetCommentDetails  {ex}");
                ViewBag.JobTicketNo = jobTicketNo;
                return PartialView("_CommentDetail", new List<JobTicketCommentsViewModel>());
            }
        }

        /// <summary>
        /// Saves a comment for a specific job ticket.
        /// </summary>
        /// <param name="JobTicketId">The unique identifier of the job ticket to which the comment is being added.</param>
        /// <param name="Comment">The text of the comment to be added.</param>
        /// <param name="UserViewType">The type of user viewing the comment (e.g., admin, regular user).</param>
        /// <returns>A JSON response indicating the result of the operation.
        /// If the comment is successfully saved, the response will reflect the success.
        /// If there is an error or the comment could not be saved, the response will include error details.</returns>
        /// <remarks>
        /// This method requires the "Add Comment" permission to access.
        /// It sends a POST request to the "JobTicket/AddJobTicketComment" API endpoint with the job ticket ID, comment, and user view type.
        /// The request data is serialized into JSON format before being sent.
        /// If successful, the response from the API is returned as JSON.
        /// If an exception occurs, it is logged, and an internal server error response is returned.
        /// </remarks>
        [ValidateUserPermission("Add Comment")]
        public async Task<IActionResult> SaveComment(Guid JobTicketId, string Comment, int UserViewType)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                AddJobTicketCommentRequestViewModel request = new AddJobTicketCommentRequestViewModel
                {
                    JobTicketId = JobTicketId,
                    Comments = Comment,
                    UserType = UserViewType
                };
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicket/AddJobTicketComment", requestBody, tokenValue);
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

                _logger.LogError($"JobTicket - SaveComment  {ex}");
                return Json(response);
            }
        }

        #region JobTicketInvoice


        public async Task<IActionResult> GetCustInvType(string idcustname)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetCustInvType?idcustname=" + idcustname, tokenValue);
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
                _logger.LogError($"JobTicket - GetCustInvType  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Generates an invoice based on the provided list of job ticket IDs.
        /// </summary>
        /// <param name="IdList">A list of unique identifiers for the job tickets for which the invoice needs to be generated.</param>
        /// <returns>A view containing the generated invoice details.
        /// If the invoice is successfully generated, the view will display the details of the generated invoice.
        /// If the generation fails or an error occurs, the view will display an empty invoice model.</returns>
        /// <remarks>
        /// This method sends a POST request to the "JobTicket/CombineAndGenerateInvoice" API endpoint with the job ticket IDs.
        /// The request data is serialized into JSON format before being sent.
        /// If the API call is successful and a valid response is received, the response data is deserialized into a JobTicketInvoiceViewModel
        /// and passed to the view for display.
        /// If the API call fails or an exception occurs, an internal server error response is returned and logged, and the view is populated
        /// with an empty JobTicketInvoiceViewModel.
        /// </remarks>
        public async Task<IActionResult> GenertaeInvoice(List<Guid> IdList, int InvType)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                GenerateInvoice generateInvoice = new GenerateInvoice();
                generateInvoice.JobTicketId.AddRange(IdList);
                generateInvoice.InvType = InvType;

                string requestBody = JsonConvert.SerializeObject(generateInvoice, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("JobTicket/CombineAndGenerateInvoice", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    JobTicketInvoiceViewModelData purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<JobTicketInvoiceViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (purchaseOrderItemListViewModels.JobTicket != null)
                    {
                        purchaseOrderItemListViewModels.JobTicket.JobTicketInvoiceDetailViewModels.Clear();
                        purchaseOrderItemListViewModels.JobTicket.JobTicketInvoiceDetailViewModels.AddRange(purchaseOrderItemListViewModels.EquipmentDetails.Where(x => x.JobClassTypeId == purchaseOrderItemListViewModels.JobTicket.JobClassTypeId).ToList());
                    }
                    return View(purchaseOrderItemListViewModels.JobTicket);
                }
                else
                {
                    return View(new JobTicketInvoiceViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobBinds - CombineAndGenerateInvoice  {ex.Message}");
                return Json(new JobTicketInvoiceViewModel());
            }
        }

        /// <summary>
        /// Generates Multiple an invoice based on the provided list of job ticket IDs.
        /// </summary>
        /// <param name="IdList">A list of unique identifiers for the job tickets for which the invoice needs to be generated.</param>
        /// <returns>A view containing the generated invoice details.
        /// If the invoice is successfully generated, the view will display the details of the generated invoice.
        /// If the generation fails or an error occurs, the view will display an empty invoice model.</returns>
        /// <remarks>
        /// This method sends a POST request to the "JobTicket/CombineAndGenerateInvoice" API endpoint with the job ticket IDs.
        /// The request data is serialized into JSON format before being sent.
        /// If the API call is successful and a valid response is received, the response data is deserialized into a JobTicketInvoiceViewModel
        /// and passed to the view for display.
        /// If the API call fails or an exception occurs, an internal server error response is returned and logged, and the view is populated
        /// with an empty JobTicketInvoiceViewModel.
        /// </remarks>
        public async Task<IActionResult> GenerateMultipleInvoices(List<Guid> IdList, int InvType)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                GenerateInvoice generateInvoice = new GenerateInvoice();
                generateInvoice.JobTicketId.AddRange(IdList);
                generateInvoice.InvType = InvType;
                MultiplJobTicketInvoiceViewModel multiplJobTicketInvoiceViewModel = new MultiplJobTicketInvoiceViewModel();
                string requestBody = JsonConvert.SerializeObject(generateInvoice, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("JobTicket/CombineAndGenerateMultiInvoice", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    JobTicketInvoiceViewModelData purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<JobTicketInvoiceViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    foreach (var item in purchaseOrderItemListViewModels.JobTickets)
                    {
                        item.JobTicketInvoiceDetailViewModels.Clear();
                        item.JobTicketInvoiceDetailViewModels.AddRange(purchaseOrderItemListViewModels.EquipmentDetails.Where(x => x.JobClassTypeId == item.JobClassTypeId).ToList());
                        multiplJobTicketInvoiceViewModel.JobTicketInvoiceViewModels.Add(item);
                    }
                    return View(multiplJobTicketInvoiceViewModel);
                }
                else
                {
                    return View(new MultiplJobTicketInvoiceViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobBinds - CombineAndGenerateInvoice  {ex.Message}");
                return Json(new MultiplJobTicketInvoiceViewModel());
            }
        }


        #endregion
        /// <summary>
        /// Saves the generated invoice based on the provided invoice view model.
        /// </summary>
        /// <param name="request">The view model containing the details of the invoice to be saved.</param>
        /// <returns>A JSON result containing the response from the API.
        /// If the save operation is successful, the response will include the result from the "JobTicket/CombineAndGenerateInvoiceSave" API endpoint.
        /// If the save operation fails or an error occurs, the response will include an error message and status code.</returns>
        /// <remarks>
        /// This method sends a POST request to the "JobTicket/CombineAndGenerateInvoiceSave" API endpoint with the invoice details.
        /// The request data is serialized into JSON format before being sent.
        /// If the API call is successful and a valid response is received, it is returned as JSON.
        /// If the API call fails or an exception occurs, an internal server error response is returned and logged, including the exception message.
        /// </remarks>
        //public IActionResult JobTicketInvoiceSave(JobTicketInvoiceViewModel request)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

        //        string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
        //        response = await _apiHelper.PostAsync("JobTicket/CombineAndGenerateInvoiceSave", requestBody, tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            return Json(response);
        //        }
        //        else
        //        {
        //            return Json(response);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = ex.Message;
        //        _logger.LogError($"JobTicket - JobTicketInvoiceSave  {ex.Message}");
        //        return Json(response);
        //    }
        //}
        public IActionResult JobTicketInvoiceSave(JobTicketInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                var multiContent = new MultipartFormDataContent();
                if (request.Id != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.Id)), "Id");
                if (request.InvoiceNo != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.InvoiceNo)), "InvoiceNo");
                if (request.CustomerId != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.CustomerId)), "CustomerId");
                if (request.CustomerEmail != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.CustomerEmail)), "CustomerEmail");
                if (request.BillingAddress != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.BillingAddress)), "BillingAddress");
                if (request.PaymentCycleId != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.PaymentCycleId)), "PaymentCycleId");
                if (request.InvoiceDate != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDate)), "InvoiceDate");
                if (request.DueDate != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.DueDate)), "DueDate");
                if (request.Description != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.Description)), "Description");
                if (request.CustomerNote != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.CustomerNote)), "CustomerNote");
                if (request.SubTotal != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.SubTotal)), "SubTotal");
                if (request.TaxTotal != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.TaxTotal)), "TaxTotal");
                if (request.Total != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.Total)), "Total");
                if (request.GrandTotal != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.GrandTotal)), "GrandTotal");
                if (request.DiscountType != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.DiscountType)), "DiscountType");
                if (request.Discount != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.Discount)), "Discount");
                if (request.InvoiceFileType != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.InvoiceFileType)), "InvoiceFileType");
                if (request.PrintFileName != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.PrintFileName)), "PrintFileName");
                if (request.IsStandalone != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.IsStandalone)), "IsStandalone");
                if (request.PrintWithTicketFileName != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.PrintWithTicketFileName)), "PrintWithTicketFileName");
                if (request.SalesTaxId != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.SalesTaxId)), "SalesTaxId");
                if (request.SalesTaxName != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.SalesTaxName)), "SalesTaxName");
                if (request.SalesTaxPercentage != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.SalesTaxPercentage)), "SalesTaxPercentage");
                if (request.SalesTaxAmount != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.SalesTaxAmount)), "SalesTaxAmount");
                if (request.OrderBy != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.OrderBy)), "OrderBy");
                if (request.Lease != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.Lease)), "Lease");
                if (request.AFE != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.AFE)), "AFE");
                if (request.DepertmentId != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.DepertmentId)), "DepertmentId");
                if (request.EnteredInOT != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.EnteredInOT)), "EnteredInOT");
                if (request.EnteredInOI != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.EnteredInOI)), "EnteredInOI");
                if (request.EmailedToCustomer != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.EmailedToCustomer)), "EmailedToCustomer");
                if (request.ApprovedInOI != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.ApprovedInOI)), "ApprovedInOI");
                if (request.ApprovedInOT != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.ApprovedInOT)), "ApprovedInOT");
                if (request.EmailedToAP != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.EmailedToAP)), "EmailedToAP");
                if (request.OrderByLableText != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.OrderByLableText)), "OrderByLableText");
                if (request.LeaseLableText != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.LeaseLableText)), "LeaseLableText");
                if (request.AFELableText != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.AFELableText)), "AFELableText");
                if (request.IsSaveAndSend != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.IsSaveAndSend)), "IsSaveAndSend");
                if (request.BillingTypeId != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.BillingTypeId)), "BillingTypeId");
                if (request.JobTicketNos != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.JobTicketNos)), "JobTicketNos");
                if (request.Factored != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.Factored)), "Factored");
                if (request.JobClassTypeId != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.JobClassTypeId)), "JobClassTypeId");
                if (request.DocNumber != null)
                    multiContent.Add(new StringContent(Convert.ToString(request.DocNumber)), "DocNumber");

                if (request.JobTicketInvoiceDetailViewModels != null && request.JobTicketInvoiceDetailViewModels.Count > 0)
                {
                    for (int i = 0; i < request.JobTicketInvoiceDetailViewModels.Count; i++)
                    {
                        var detail = request.JobTicketInvoiceDetailViewModels[i];
                        if (detail.Id != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.Id)), $"JobTicketInvoiceDetailViewModels[{i}].Id");
                        if (detail.JobTicketInvoiceId != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.JobTicketInvoiceId)), $"JobTicketInvoiceDetailViewModels[{i}].JobTicketInvoiceId");
                        if (detail.ItemId != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.ItemId)), $"JobTicketInvoiceDetailViewModels[{i}].ItemId");
                        if (detail.ItemName != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.ItemName)), $"JobTicketInvoiceDetailViewModels[{i}].ItemName");
                        if (detail.ItemDescription != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.ItemDescription)), $"JobTicketInvoiceDetailViewModels[{i}].ItemDescription");
                        if (detail.SeviceDate != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.SeviceDate)), $"JobTicketInvoiceDetailViewModels[{i}].SeviceDate");
                        if (detail.JobTicketId != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.JobTicketId)), $"JobTicketInvoiceDetailViewModels[{i}].JobTicketId");
                        if (detail.TicketNo != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.TicketNo)), $"JobTicketInvoiceDetailViewModels[{i}].TicketNo");
                        if (detail.UOMId != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.UOMId)), $"JobTicketInvoiceDetailViewModels[{i}].UOMId");
                        if (detail.UOMName != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.UOMName)), $"JobTicketInvoiceDetailViewModels[{i}].UOMName");
                        if (detail.Quantity != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.Quantity)), $"JobTicketInvoiceDetailViewModels[{i}].Quantity");
                        if (detail.UnitPrice != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.UnitPrice)), $"JobTicketInvoiceDetailViewModels[{i}].UnitPrice");
                        if (detail.Total != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.Total)), $"JobTicketInvoiceDetailViewModels[{i}].Total");
                        if (detail.Tax != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.Tax)), $"JobTicketInvoiceDetailViewModels[{i}].Tax");
                        if (detail.IsTaxApply != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.IsTaxApply)), $"JobTicketInvoiceDetailViewModels[{i}].IsTaxApply");
                        if (detail.IsStandalone != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.IsStandalone)), $"JobTicketInvoiceDetailViewModels[{i}].IsStandalone");
                        if (detail.SKU != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.SKU)), $"JobTicketInvoiceDetailViewModels[{i}].SKU");
                        if (detail.ItemClass != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.ItemClass)), $"JobTicketInvoiceDetailViewModels[{i}].ItemClass");
                        if (detail.ItemClassId != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.ItemClassId)), $"JobTicketInvoiceDetailViewModels[{i}].ItemClassId");
                        if (detail.IsBundleItem != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.IsBundleItem)), $"JobTicketInvoiceDetailViewModels[{i}].IsBundleItem");
                        if (detail.BundleId != null)
                            multiContent.Add(new StringContent(Convert.ToString(detail.BundleId)), $"JobTicketInvoiceDetailViewModels[{i}].BundleId");
                    }
                }


                if (request.InvoiceDocument != null && request.InvoiceDocument.Count > 0)
                {
                    for (int m = 0; m < request.InvoiceDocument.Count; m++)
                    {
                        if (request.InvoiceDocument[m].file != null)
                        {
                            var fileContent = new ByteArrayContent(GetFileBytes(request.InvoiceDocument[m].file));
                            fileContent.Headers.ContentType =
                                MediaTypeHeaderValue.Parse("multipart/form-data");
                            // multiContent.Add(fileContent, "PurchaseOrderDocumentsViewModels[" + m + "].file", request.PurchaseOrderDocumentsViewModels[m].file.Name);
                            multiContent.Add(fileContent, "InvoiceDocument[" + m + "].file", request.InvoiceDocument[m].file.FileName);
                            multiContent.Add(new StringContent(""), "InvoiceDocument[" + m + "].FileName");
                            multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].IsAttachToEmail)), "InvoiceDocument[" + m + "].IsAttachToEmail");
                            if (request.InvoiceDocument[m].OriginalFileName != null)
                                multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].OriginalFileName)), "InvoiceDocument[" + m + "].OriginalFileName");
                        }
                        else
                        {
                            if (request.InvoiceDocument[m].DocumentId != null)
                                multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].DocumentId)), "InvoiceDocument[" + m + "].DocumentId");
                            if (request.InvoiceDocument[m].FileName != null)
                                multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].FileName)), "InvoiceDocument[" + m + "].FileName");
                            if (request.InvoiceDocument[m].IsAttachToEmail != null)
                                multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].IsAttachToEmail)), "InvoiceDocument[" + m + "].IsAttachToEmail");
                            if (request.InvoiceDocument[m].OriginalFileName != null)
                                multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].OriginalFileName)), "InvoiceDocument[" + m + "].OriginalFileName");
                        }
                    }
                }

                response = _apiHelper.PostFormDataAsync(multiContent, "JobTicket/CombineAndGenerateInvoiceSave", tokenValue).Result;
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

                _logger.LogError($"JobTicket - JobTicketInvoiceSave  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> JobTicketMultiInvoiceSave(MultiplJobTicketInvoiceViewModel model, int mainCurrentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var multiContent = new MultipartFormDataContent();
                if (model.JobTicketInvoiceViewModels.Any())
                {
                    int x = 0;
                    foreach (var request in model.JobTicketInvoiceViewModels.Where(p => p.TabIndex == mainCurrentId))
                    {
                        if (request.Id != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.Id)), "JobTicketInvoiceViewModels[" + x + "].Id");
                        if (request.InvoiceNo != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.InvoiceNo)), "JobTicketInvoiceViewModels[" + x + "].InvoiceNo");
                        if (request.CustomerId != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.CustomerId)), "JobTicketInvoiceViewModels[" + x + "].CustomerId");
                        if (request.CustomerEmail != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.CustomerEmail)), "JobTicketInvoiceViewModels[" + x + "].CustomerEmail");
                        if (request.BillingAddress != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.BillingAddress)), "JobTicketInvoiceViewModels[" + x + "].BillingAddress");
                        if (request.PaymentCycleId != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.PaymentCycleId)), "JobTicketInvoiceViewModels[" + x + "].PaymentCycleId");
                        if (request.InvoiceDate != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDate)), "JobTicketInvoiceViewModels[" + x + "].InvoiceDate");
                        if (request.DueDate != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.DueDate)), "JobTicketInvoiceViewModels[" + x + "].DueDate");
                        if (request.Description != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.Description)), "JobTicketInvoiceViewModels[" + x + "].Description");
                        if (request.CustomerNote != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.CustomerNote)), "JobTicketInvoiceViewModels[" + x + "].CustomerNote");
                        if (request.SubTotal != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.SubTotal)), "JobTicketInvoiceViewModels[" + x + "].SubTotal");
                        if (request.TaxTotal != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.TaxTotal)), "JobTicketInvoiceViewModels[" + x + "].TaxTotal");
                        if (request.Total != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.Total)), "JobTicketInvoiceViewModels[" + x + "].Total");
                        if (request.GrandTotal != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.GrandTotal)), "JobTicketInvoiceViewModels[" + x + "].GrandTotal");
                        if (request.DiscountType != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.DiscountType)), "JobTicketInvoiceViewModels[" + x + "].DiscountType");
                        if (request.Discount != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.Discount)), "JobTicketInvoiceViewModels[" + x + "].Discount");
                        if (request.InvoiceFileType != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.InvoiceFileType)), "JobTicketInvoiceViewModels[" + x + "].InvoiceFileType");
                        if (request.PrintFileName != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.PrintFileName)), "JobTicketInvoiceViewModels[" + x + "].PrintFileName");
                        if (request.IsStandalone != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.IsStandalone)), "JobTicketInvoiceViewModels[" + x + "].IsStandalone");
                        if (request.PrintWithTicketFileName != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.PrintWithTicketFileName)), "JobTicketInvoiceViewModels[" + x + "].PrintWithTicketFileName");
                        if (request.SalesTaxId != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.SalesTaxId)), "JobTicketInvoiceViewModels[" + x + "].SalesTaxId");
                        if (request.SalesTaxName != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.SalesTaxName)), "JobTicketInvoiceViewModels[" + x + "].SalesTaxName");
                        if (request.SalesTaxPercentage != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.SalesTaxPercentage)), "JobTicketInvoiceViewModels[" + x + "].SalesTaxPercentage");
                        if (request.SalesTaxAmount != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.SalesTaxAmount)), "JobTicketInvoiceViewModels[" + x + "].SalesTaxAmount");
                        if (request.OrderBy != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.OrderBy)), "JobTicketInvoiceViewModels[" + x + "].OrderBy");
                        if (request.Lease != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.Lease)), "JobTicketInvoiceViewModels[" + x + "].Lease");
                        if (request.AFE != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.AFE)), "JobTicketInvoiceViewModels[" + x + "].AFE");
                        if (request.DepertmentId != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.DepertmentId)), "JobTicketInvoiceViewModels[" + x + "].DepertmentId");
                        if (request.EnteredInOT != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.EnteredInOT)), "JobTicketInvoiceViewModels[" + x + "].EnteredInOT");
                        if (request.EnteredInOI != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.EnteredInOI)), "JobTicketInvoiceViewModels[" + x + "].EnteredInOI");
                        if (request.EmailedToCustomer != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.EmailedToCustomer)), "JobTicketInvoiceViewModels[" + x + "].EmailedToCustomer");
                        if (request.ApprovedInOI != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.ApprovedInOI)), "JobTicketInvoiceViewModels[" + x + "].ApprovedInOI");
                        if (request.ApprovedInOT != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.ApprovedInOT)), "JobTicketInvoiceViewModels[" + x + "].ApprovedInOT");
                        if (request.EmailedToAP != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.EmailedToAP)), "JobTicketInvoiceViewModels[" + x + "].EmailedToAP");
                        if (request.OrderByLableText != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.OrderByLableText)), "JobTicketInvoiceViewModels[" + x + "].OrderByLableText");
                        if (request.LeaseLableText != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.LeaseLableText)), "JobTicketInvoiceViewModels[" + x + "].LeaseLableText");
                        if (request.AFELableText != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.AFELableText)), "JobTicketInvoiceViewModels[" + x + "].AFELableText");
                        if (request.IsSaveAndSend != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.IsSaveAndSend)), "JobTicketInvoiceViewModels[" + x + "].IsSaveAndSend");
                        if (request.BillingTypeId != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.BillingTypeId)), "JobTicketInvoiceViewModels[" + x + "].BillingTypeId");
                        if (request.JobTicketNos != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.JobTicketNos)), "JobTicketInvoiceViewModels[" + x + "].JobTicketNos");
                        if (request.Factored != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.Factored)), "JobTicketInvoiceViewModels[" + x + "].Factored");
                        if (request.JobClassTypeId != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.JobClassTypeId)), "JobTicketInvoiceViewModels[" + x + "].JobClassTypeId");
                        if (request.DocNumber != null)
                            multiContent.Add(new StringContent(Convert.ToString(request.DocNumber)), "JobTicketInvoiceViewModels[" + x + "].DocNumber");

                        if (request.JobTicketInvoiceDetailViewModels != null && request.JobTicketInvoiceDetailViewModels.Count > 0)
                        {
                            for (int i = 0; i < request.JobTicketInvoiceDetailViewModels.Count; i++)
                            {
                                var detail = request.JobTicketInvoiceDetailViewModels[i];
                                if (detail.Id != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.Id)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].Id");
                                if (detail.JobTicketInvoiceId != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.JobTicketInvoiceId)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].JobTicketInvoiceId");
                                if (detail.ItemId != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.ItemId)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].ItemId");
                                if (detail.ItemName != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.ItemName)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].ItemName");
                                if (detail.ItemDescription != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.ItemDescription)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].ItemDescription");
                                if (detail.SeviceDate != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.SeviceDate)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].SeviceDate");
                                if (detail.JobTicketId != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.JobTicketId)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].JobTicketId");
                                if (detail.TicketNo != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.TicketNo)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].TicketNo");
                                if (detail.UOMId != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.UOMId)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].UOMId");
                                if (detail.UOMName != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.UOMName)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].UOMName");
                                if (detail.Quantity != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.Quantity)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].Quantity");
                                if (detail.UnitPrice != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.UnitPrice)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].UnitPrice");
                                if (detail.Total != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.Total)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].Total");
                                if (detail.Tax != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.Tax)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].Tax");
                                if (detail.IsTaxApply != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.IsTaxApply)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].IsTaxApply");
                                if (detail.IsStandalone != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.IsStandalone)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].IsStandalone");
                                if (detail.SKU != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.SKU)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].SKU");
                                if (detail.ItemClass != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.ItemClass)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].ItemClass");
                                if (detail.ItemClassId != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.ItemClassId)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].ItemClassId");
                                if (detail.IsBundleItem != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.IsBundleItem)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].IsBundleItem");
                                if (detail.BundleId != null)
                                    multiContent.Add(new StringContent(Convert.ToString(detail.BundleId)), $"JobTicketInvoiceViewModels[{x}].JobTicketInvoiceDetailViewModels[{i}].BundleId");
                            }
                        }


                        if (request.InvoiceDocument != null && request.InvoiceDocument.Count > 0)
                        {
                            for (int m = 0; m < request.InvoiceDocument.Count; m++)
                            {
                                if (request.InvoiceDocument[m].file != null)
                                {
                                    var fileContent = new ByteArrayContent(GetFileBytes(request.InvoiceDocument[m].file));
                                    fileContent.Headers.ContentType =
                                        MediaTypeHeaderValue.Parse("multipart/form-data");
                                    // multiContent.Add(fileContent, "PurchaseOrderDocumentsViewModels[" + m + "].file", request.PurchaseOrderDocumentsViewModels[m].file.Name);
                                    multiContent.Add(fileContent, "JobTicketInvoiceViewModels[" + x + "].InvoiceDocument[" + m + "].file", request.InvoiceDocument[m].file.FileName);
                                    multiContent.Add(new StringContent(""), "JobTicketInvoiceViewModels[" + x + "].InvoiceDocument[" + m + "].FileName");
                                    multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].IsAttachToEmail)), "JobTicketInvoiceViewModels[" + x + "].InvoiceDocument[" + m + "].IsAttachToEmail");
                                    multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].OriginalFileName)), "JobTicketInvoiceViewModels[" + x + "].InvoiceDocument[" + m + "].OriginalFileName");
                                }
                                else
                                {
                                    multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].DocumentId)), "JobTicketInvoiceViewModels[" + x + "].InvoiceDocument[" + m + "].DocumentId");
                                    multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].FileName)), "JobTicketInvoiceViewModels[" + x + "].InvoiceDocument[" + m + "].FileName");
                                    multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].IsAttachToEmail)), "JobTicketInvoiceViewModels[" + x + "].InvoiceDocument[" + m + "].IsAttachToEmail");
                                    multiContent.Add(new StringContent(Convert.ToString(request.InvoiceDocument[m].OriginalFileName)), "JobTicketInvoiceViewModels[" + x + "].InvoiceDocument[" + m + "].OriginalFileName");
                                }
                            }
                        }
                        x++;
                    }
                }

                response = _apiHelper.PostFormDataAsync(multiContent, "JobTicket/CombineAndGenerateMultiInvoiceSave", tokenValue).Result;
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

                _logger.LogError($"JobTicket - JobTicketInvoiceSave  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Downloads a purchase order document based on the specified document ID.
        /// </summary>
        /// <param name="documentId">The unique identifier of the document to be downloaded.</param>
        /// <returns>
        /// A file result if the document is successfully retrieved and the content is available.
        /// <br>Returns <see cref="NoContentResult"/> if the document is not found or an error occurs.</br>
        /// </returns>
        /// <remarks>
        /// This method retrieves a document from the server using the provided document ID. If the document is successfully retrieved,
        /// it reads the file's byte content and returns it as a file download response with the appropriate content type and file name.
        /// If the document cannot be found, or if an exception occurs, it logs the error and returns a <see cref="NoContentResult"/>.
        /// </remarks>
        public async Task<ActionResult> DownloadInvoiceDocument(long documentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/DownloadInvoiceDocument?documentId=" + documentId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(response.Data);
                    return File(bytes, GetContentType(response.Data), Path.GetFileName(response.Data));
                }
                //return View("Index");
                return NoContent();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrderInvoice - DownloadDocument  {ex.Message}");
                //return View("Index");
                return NoContent();
            }
        }

        /// <summary>
        /// Determines the content type for a file based on its file extension.
        /// </summary>
        /// <param name="path">The file path or name used to determine the content type.</param>
        /// <returns>
        /// The content type of the file. If the content type cannot be determined, "application/octet-stream" is returned.
        /// </returns>
        private string GetContentType(string path)
        {
            var provider = new FileExtensionContentTypeProvider();

            if (!provider.TryGetContentType(path, out string contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }

        /// <summary>
        /// Converts the content of an uploaded file to a byte array.
        /// </summary>
        /// <param name="file">The file to be converted to a byte array.</param>
        /// <returns>
        /// A byte array containing the contents of the file.
        /// <br>If the file cannot be read, an empty byte array is returned.
        /// </returns>
        private byte[] GetFileBytes(IFormFile file)
        {
            Stream sr = file.OpenReadStream();
            BinaryReader br = new BinaryReader(sr);
            return br.ReadBytes((Int32)sr.Length);
        }

        /// <summary>
        /// Retrieves the details of a job ticket invoice for editing based on the provided invoice ID.
        /// </summary>
        /// <param name="id">The ID of the job ticket invoice to be retrieved.</param>
        /// <returns>
        /// If the retrieval is successful and the invoice data is found:
        /// - Returns a view based on whether the invoice is standalone or not. 
        ///   - For standalone invoices, it returns the "AddStandaloneInvoice" view.
        ///   - For non-standalone invoices, it returns the "EditGenerateInvoice" view.
        /// 
        /// If the retrieval is unsuccessful or an error occurs:
        /// - Returns null if the data is not found.
        /// - Returns a JSON response with an error message and status code in case of an exception.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "JobTicket/GetByIdCombineAndGenerateInvoice" API endpoint to fetch the details of the invoice.
        /// The request is authenticated using a token retrieved from the user's claims.
        /// The response is deserialized into a <see cref="JobTicketInvoiceViewModel"/> object.
        /// Depending on the `IsStandalone` property of the view model, it selects the appropriate view for the invoice.
        /// If an exception occurs, an internal server error response is logged and returned.
        /// </remarks>
        public async Task<IActionResult> EditJobTicketInvoice(Guid id, int isApprovedTickets = -1, bool isDuplicate = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsApprovedTickets"] = isApprovedTickets;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetByIdCombineAndGenerateInvoice?id=" + id + "&isDuplicate=" + isDuplicate, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketInvoiceViewModel jobTicketInvoiceViewModel = JsonConvert.DeserializeObject<JobTicketInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (jobTicketInvoiceViewModel.IsStandalone)
                    {
                        return View("AddStandaloneInvoice", jobTicketInvoiceViewModel);
                    }
                    else
                    {
                        return View("EditGenertaeInvoice", jobTicketInvoiceViewModel);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - EditJobTicketInvoice  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves payment information for a job ticket invoice, allowing for either adding or editing payment details.
        /// </summary>
        /// <param name="receivePaymentId">The ID of the payment to be edited. This parameter is used to identify the specific payment record.</param>
        /// <param name="invoiceId">The ID of the invoice associated with the payment.</param>
        /// <param name="customerId">The ID of the customer related to the payment.</param>
        /// <returns>
        /// If the payment information is successfully retrieved and exists:
        /// - Returns a partial view ("_AddEditJobTicketPaymentInfo") for editing payment details, with the `IsAddUpdateText` set to "Update".
        /// 
        /// If the payment information is not found or the retrieval is unsuccessful:
        /// - Returns a partial view ("_AddEditJobTicketPaymentInfo") for adding new payment details, with the `IsAddUpdateText` set to "Add". 
        /// 
        /// If an exception occurs:
        /// - Returns a partial view ("_AddEditJobTicketPaymentInfo") for adding new payment details, with the `IsAddUpdateText` set to "Add". An error is logged.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "ReceivePayment/Edit" API endpoint to fetch the payment details for a given invoice.
        /// The request is authenticated using a token retrieved from the user's claims.
        /// If the payment details are found, the view is populated with those details for editing.
        /// If no details are found or an exception occurs, a new payment view model is created with default values.
        /// The `PaymentDate` is set to the current date, and the `ReceivePaymentId` is used to track the payment record.
        /// If an exception is thrown during processing, it is logged, and the view is returned with default values.
        /// </remarks>
        public async Task<IActionResult> AddEditJobTicketInvoicePaymentInfo(Guid receivePaymentId, Guid invoiceId, long customerId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ReceivePayment/Edit?invoiceId=" + receivePaymentId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ReceivePaymentViewModel receivePaymentViewModel = JsonConvert.DeserializeObject<ReceivePaymentViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (receivePaymentViewModel != null && receivePaymentViewModel.ReceivePaymentId != Guid.Empty)
                    {
                        ViewBag.IsAddUpdateText = "Update";
                        receivePaymentViewModel.InvoiceId = invoiceId;
                        receivePaymentViewModel.CustomerId = customerId;
                        return PartialView("_AddEditJobTicketPaymentInfo", receivePaymentViewModel);
                    }
                    else
                    {
                        ViewBag.IsAddUpdateText = "Add";
                        receivePaymentViewModel.InvoiceId = invoiceId;
                        receivePaymentViewModel.CustomerId = customerId;
                        receivePaymentViewModel.PaymentDate = DateTime.Now;
                        receivePaymentViewModel.ReceivePaymentId = receivePaymentId;
                        return PartialView("_AddEditJobTicketPaymentInfo", receivePaymentViewModel);
                    }
                }
                else
                {
                    ReceivePaymentViewModel receivePaymentViewModel = new ReceivePaymentViewModel();
                    ViewBag.IsAddUpdateText = "Add";
                    receivePaymentViewModel.InvoiceId = invoiceId;
                    receivePaymentViewModel.PaymentDate = DateTime.Now;
                    receivePaymentViewModel.CustomerId = customerId;
                    receivePaymentViewModel.ReceivePaymentId = receivePaymentId;
                    return PartialView("_AddEditJobTicketPaymentInfo", receivePaymentViewModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - AddEditJobTicketPaymentInfo  {ex}");
                ReceivePaymentViewModel receivePaymentViewModel = new ReceivePaymentViewModel();
                ViewBag.IsAddUpdateText = "Add";
                receivePaymentViewModel.InvoiceId = invoiceId;
                receivePaymentViewModel.PaymentDate = DateTime.Now;
                return PartialView("_AddEditJobTicketPaymentInfo", receivePaymentViewModel);
            }
        }

        /// <summary>
        /// Saves or updates payment information for a job ticket invoice.
        /// </summary>
        /// <param name="request">The payment details to be saved or updated. This includes properties such as invoice ID, customer ID, payment amount, etc.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the save or update operation.
        /// If the operation is successful and data is returned, it will be included in the response.
        /// If the operation fails or no data is returned, the response will still be returned with the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the "ReceivePayment/Save" API endpoint with the payment details.
        /// The request is authenticated using a token retrieved from the user's claims.
        /// If the API call succeeds and returns a successful response code (200 OK), the response is returned as JSON.
        /// If the API call fails or the response does not contain data, the response is still returned with the appropriate status code and message.
        /// In case of an exception during the process, the exception message is logged, and an error response with a status code of 500 (Internal Server Error) is returned.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateJobTicketInvoicePayment(ReceivePaymentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ReceivePayment/Save", requestBody, tokenValue);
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

                _logger.LogError($"JobTicket - SaveOrUpdateJobTicketInvoicePayment  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Calculates the due date of an invoice based on the invoice date and payment term.
        /// </summary>
        /// <param name="invoiceDate">The date on which the invoice was issued.</param>
        /// <param name="Term">The number of days after the invoice date by which payment is due.</param>
        /// <returns>
        /// A JSON object containing the calculated due date for the invoice.
        /// The due date is computed by adding the payment term (in days) to the invoice date.
        /// </returns>
        /// <remarks>
        /// This method calculates the invoice due date by adding the specified term (in days) to the invoice date.
        /// The result is returned in a JSON format with a property named "data" holding the computed due date.
        /// </remarks>
        public IActionResult GetInvoiceDueDate(DateTime invoiceDate, double Term)
        {
            var DueDate = invoiceDate.AddDays(Term);
            return Json(new { data = DueDate });
        }

        /// <summary>
        /// Retrieves and prepares the details for adding a job ticket invoice based on the specified customer ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom the invoice detail is to be added.</param>
        /// <param name="index">The index position of the invoice detail in the list of details.</param>
        /// <param name="IsStandalone">Indicates whether the invoice detail is standalone.</param>
        /// <returns>
        /// A partial view containing the details for adding the job ticket invoice.
        /// The details are retrieved based on the customer ID and are returned in a view model.
        /// If the response from the API is successful, it will include the invoice detail view model.
        /// If the API response is not successful, an empty view model is returned.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve the job ticket invoice detail for a given customer ID.
        /// The retrieved details are used to populate a partial view for adding the invoice.
        /// The view model includes a flag indicating whether the invoice is standalone.
        /// If an error occurs during the API call, the method logs the error and rethrows the exception.
        /// </remarks>
        public async Task<IActionResult> AddJobTocketInvoiceDetail(long customerId, int index, bool IsStandalone, Guid ItemId, Guid BundleId, string BundleName, bool IsBundleItem, string mainID = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!string.IsNullOrEmpty(mainID))
                {
                    TempData["UniqueId"] = mainID;
                }
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/AddJobTocketInvoiceDetail?customerId=" + customerId + "&itemId=" + ItemId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ViewBag.Index = index + 1;
                    JobTicketInvoiceDetailViewModel jobTicket = JsonConvert.DeserializeObject<JobTicketInvoiceDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    jobTicket.IsStandalone = IsStandalone;
                    if (IsStandalone)
                    {
                        jobTicket.BundleId = BundleId;
                        jobTicket.ItemId = ItemId;
                        jobTicket.BundleName = BundleName;
                    }
                    jobTicket.IsBundleItem = IsBundleItem;

                    return PartialView("_AddJobTocketInvoiceDetail", jobTicket);
                }
                else
                {
                    ViewBag.Index = index + 1;
                    JobTicketInvoiceDetailViewModel jobTicket = new JobTicketInvoiceDetailViewModel();
                    return PartialView("_AddJobTocketInvoiceDetail", jobTicket);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - AddJobTocketInvoiceDetail  {ex.Message}");
                throw;
            }
        }

        public async Task<IActionResult> AddBundleItemJTInvoiceDetail(Guid itemid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/AddBundleItemJTInvoiceDetail?itemid=" + itemid, tokenValue);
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
                _logger.LogError($"JobTicket - AddBundleItemJTInvoiceDetail  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Retrieves the rate for a specific item code, unit of measure (UOM), and customer.
        /// </summary>
        /// <param name="itemCodeId">The unique identifier for the item code.</param>
        /// <param name="uomId">The unique identifier for the unit of measure (UOM).</param>
        /// <param name="customerId">The unique identifier for the customer.</param>
        /// <returns>
        /// A JSON object containing the rate for the specified item code, UOM, and customer.
        /// The response includes the rate as a decimal value and an HTTP status code indicating the result of the operation.
        /// If the API response is successful and data is returned, the rate is included in the response with a 200 status code.
        /// If the API response is not successful or if an error occurs, the response will reflect the error status and message.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve the rate for a given item code, UOM, and customer.
        /// The rate is returned as a decimal value within a JSON object.
        /// In case of an error during the API call, the method logs the error and returns an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetRates(Guid itemCodeId, Guid uomId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetRates?itemCodeId=" + itemCodeId + "&uomId=" + uomId + "&customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    decimal rate = JsonConvert.DeserializeObject<decimal>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = rate, Code = 200 });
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

                _logger.LogError($"JobTicket - GetRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Initializes and displays a standalone invoice view.
        /// </summary>
        /// <param name="isListlocation">An optional string parameter indicating the location of the list. Defaults to "Index".</param>
        /// <returns>
        /// A view displaying a standalone invoice based on the data retrieved from the API.
        /// If the API call is successful, it returns a view populated with the <see cref="JobTicketInvoiceViewModel"/> data.
        /// If the API call fails or an error occurs, it returns an empty <see cref="JobTicketInvoiceViewModel"/> view.
        /// </returns>
        /// <remarks>
        /// This method sets a TempData value to indicate the location of the list. It then makes an API call to retrieve the data for the standalone invoice.
        /// The response is deserialized into a <see cref="JobTicketInvoiceViewModel"/> and used to populate the view.
        /// In case of an exception, the error is logged, and an internal server error status is returned.
        /// </remarks>
        public async Task<IActionResult> AddStandaloneInvoice(string isListlocation = "Index", int isApprovedTickets = -1)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                TempData["IsApprovedTickets"] = isApprovedTickets;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/AddStandaloneInvoice", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    JobTicketInvoiceViewModel purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<JobTicketInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(purchaseOrderItemListViewModels);
                }
                else
                {
                    return View(new JobTicketInvoiceViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - AddStandaloneInvoice  {ex.Message}");
                return Json(new JobTicketInvoiceViewModel());
            }
        }

        [HttpGet]
        public async Task<IActionResult> SendInvoiceToCustomer(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/SendInvoiceToCustomer?invoiceId=" + invoiceId, tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - SendInvoiceToCustomer  {ex.Message}");
                return Json(response);
            }
        }

        [HttpGet]
        public async Task<IActionResult> SendInvoiceSummaryToCustomer(Guid invoiceId, string summaryUrl)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/SendInvoiceSummaryToCustomer?invoiceId=" + invoiceId + "&summaryUrl=" + summaryUrl, tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - SendInvoiceToCustomer  {ex.Message}");
                return Json(response);
            }
        }

        //[ValidateUserPermission("Delete")]
        /// <summary>
        /// Deletes a job ticket invoice based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the job ticket invoice to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation.
        /// If the operation is successful, it returns a JSON object with the API response data.
        /// If the operation fails or an error occurs, it returns a JSON object with the error details.
        /// </returns>
        /// <remarks>
        /// This method uses an API call to delete the job ticket invoice with the specified ID. It handles successful and unsuccessful responses
        /// from the API call. In case of an exception, it logs the error and returns an internal server error status.
        /// </remarks>
        public async Task<IActionResult> DeleteJobTicketInvoice(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("JobTicket/DeleteJobTicketInvoice?Id=" + Id, tokenValue);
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

                _logger.LogError($"JobTicket - DeleteJobTicketInvoice  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Void a job ticket invoice based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the job ticket invoice to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation.
        /// If the operation is successful, it returns a JSON object with the API response data.
        /// If the operation fails or an error occurs, it returns a JSON object with the error details.
        /// </returns>
        /// <remarks>
        /// This method uses an API call to delete the job ticket invoice with the specified ID. It handles successful and unsuccessful responses
        /// from the API call. In case of an exception, it logs the error and returns an internal server error status.
        /// </remarks>
        public async Task<IActionResult> VoidJobTicketInvoice(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("JobTicket/VoidJobTicketInvoice?Id=" + Id, tokenValue);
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

                _logger.LogError($"JobTicket - DeleteJobTicketInvoice  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the payment cycle details for a specified customer.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer whose payment cycle details are to be retrieved.</param>
        /// <returns>
        /// A JSON response containing the customer payment cycle details if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the payment cycle details for the customer identified by <paramref name="customerId"/>.
        /// It handles successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        public async Task<IActionResult> FillICustomerPaymentCycle(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/FillICustomerPaymentCycle?customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    CustomerDetailInvoice data = JsonConvert.DeserializeObject<CustomerDetailInvoice>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"JobTicket - FillICustomerPaymentCycle  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of invoice numbers for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of invoice numbers as <see cref="SelectListItem"/> objects if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the list of invoice numbers that can be used for filtering.
        /// It handles successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        public async Task<IActionResult> InvoiceNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/InvoiceNumberListFilter", tokenValue);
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
                _logger.LogError($"JobTicket - InvoiceNumberListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customer names for filtering purposes related to invoices.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of customer names as <see cref="SelectListItem"/> objects if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the list of customer names that can be used for filtering invoices.
        /// It handles both successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        public async Task<IActionResult> InvoiceCustomerNameListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/InvoiceCustomerNameListFilter", tokenValue);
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
                _logger.LogError($"JobTicket - InvoiceCustomerNameListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of job ticket numbers that are ready to be invoiced.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of job ticket numbers as <see cref="SelectListItem"/> objects if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the list of job ticket numbers that are ready to be invoiced.
        /// It handles both successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ReadyToInvoiceJobTicketNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/ReadyToInvoiceJobTicketNoFilter", tokenValue);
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
                _logger.LogError($"JobTicket - ReadyToInvoiceJobTicketNoFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customers associated with job tickets that are ready to be invoiced.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of customers as <see cref="SelectListItem"/> objects if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the list of customers related to job tickets that are ready to be invoiced.
        /// It handles both successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ReadyToInvoiceJobTicketCustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/ReadyToInvoiceJobTicketCustomerFilter", tokenValue);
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
                _logger.LogError($"JobTicket - ReadyToInvoiceJobTicketCustomerFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of sorting options for job tickets that are ready to be invoiced.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of sorting options as <see cref="SelectListItem"/> objects if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the available sorting options for job tickets that are ready to be invoiced.
        /// It handles both successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ReadyToInvoiceJTOrderByFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/ReadyToInvoiceJTOrderByFilter", tokenValue);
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
                _logger.LogError($"JobTicket - ReadyToInvoiceJTOrderByFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of supervisors associated with job tickets that are ready to be invoiced.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of supervisors as <see cref="SelectListItem"/> objects if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the available supervisors for job tickets that are ready to be invoiced.
        /// It handles both successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ReadyToInvoiceJobTicketSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/ReadyToInvoiceJobTicketSupervisorFilter", tokenValue);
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
                _logger.LogError($"JobTicket - ReadyToInvoiceJobTicketSupervisorFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of lease locations associated with job tickets that are ready to be invoiced.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of lease locations as <see cref="SelectListItem"/> objects if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the available lease locations for job tickets that are ready to be invoiced.
        /// It handles both successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ReadyToInvoiceJobTicketLeaseLocFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/ReadyToInvoiceJobTicketLeaseLocFilter", tokenValue);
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
                _logger.LogError($"JobTicket - ReadyToInvoiceJobTicketLeaseLocFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of AFE values associated with job tickets that are ready to be invoiced.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of AFE values as <see cref="SelectListItem"/> objects if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the available AFE values for job tickets that are ready to be invoiced.
        /// It handles both successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ReadyToInvoiceJTAFEFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/ReadyToInvoiceJTAFEFilter", tokenValue);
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
                _logger.LogError($"JobTicket - ReadyToInvoiceJTAFEFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of billing types associated with job tickets that are ready to be invoiced.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of billing types as <see cref="SelectListItem"/> objects if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the available billing types for job tickets that are ready to be invoiced.
        /// It handles both successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ReadyToInvoiceJobTicketBillTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/ReadyToInvoiceJobTicketBillTypeFilter", tokenValue);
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
                _logger.LogError($"JobTicket - ReadyToInvoiceJobTicketBillTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of class types associated with job tickets that are ready to be invoiced.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of class types as <see cref="SelectListItem"/> objects if the operation is successful.
        /// If the operation fails or if an error occurs, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to fetch the available class types for job tickets that are ready to be invoiced.
        /// It handles both successful and unsuccessful responses from the API call. In case of an exception, it logs the error and returns an appropriate JSON response.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ReadyToInvoiceJobTicketClassTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/ReadyToInvoiceJobTicketClassTypeFilter", tokenValue);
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
                _logger.LogError($"JobTicket - ReadyToInvoiceJobTicketClassTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> GetInvoicePaymentList(Guid id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ReceivePayment/GetInvoicePaymentList?invoiceId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ReceivePaymentViewModelData receivePaymentViewModels = JsonConvert.DeserializeObject<ReceivePaymentViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_InvoicePaymentHistory", receivePaymentViewModels);
                }
                else
                {
                    return PartialView("_InvoicePaymentHistory", new ReceivePaymentViewModelData());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket - GetBillPaymentList  {ex.Message}");
                return PartialView("_InvoicePaymentHistory", new ReceivePaymentViewModelData());
            }

        }

        /// <summary>
        /// Deletes a job ticket invoice payment based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the job ticket invoice to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation.
        /// If the operation is successful, it returns a JSON object with the API response data.
        /// If the operation fails or an error occurs, it returns a JSON object with the error details.
        /// </returns>
        /// <remarks>
        /// This method uses an API call to delete the job ticket invoice with the specified ID. It handles successful and unsuccessful responses
        /// from the API call. In case of an exception, it logs the error and returns an internal server error status.
        /// </remarks>
        public async Task<IActionResult> DeletePayment(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ReceivePayment/Delete?id=" + Id, tokenValue);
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

                _logger.LogError($"JobTicket - DeleteJobTicketInvoice  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> GenerateInvoicePdf(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GenerateInvoicePdf?jobTicketId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketInvoiceFileViewModel jobTicketInvoiceFileViewModel = JsonConvert.DeserializeObject<JobTicketInvoiceFileViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(jobTicketInvoiceFileViewModel);
                }
                else
                {
                    return Json(new JobTicketInvoiceFileViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - GenerateInvoicePdf  {ex.Message}");
                return Json(response);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GenerateJobTicketPdf(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GenerateJobTicketPdf?jobTicketId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketInvoiceFileViewModel jobTicketInvoiceFileViewModel = JsonConvert.DeserializeObject<JobTicketInvoiceFileViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(jobTicketInvoiceFileViewModel);
                }
                else
                {
                    return Json(new JobTicketInvoiceFileViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - GenerateInvoicePdf  {ex.Message}");
                return Json(response);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPdfFile(string filePath, string invoiceNo)
        {
            var fileName = "Invoice_" + invoiceNo + ".pdf";
            var response = await _httpClient.GetAsync(filePath);

            if (!response.IsSuccessStatusCode)
            {
                return NotFound("File could not be retrieved.");
            }

            var fileBytes = await response.Content.ReadAsByteArrayAsync();

            // Add Content-Disposition header to ensure the PDF opens inline (in the browser tab)
            Response.Headers.Add("Content-Disposition", "inline; filename=" + fileName);

            return File(fileBytes, "application/pdf");
        }


        public async Task<IActionResult> GetItems(string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetItems?searchTerm=" + searchTerm + "&page=" + page + "&pageSize=" + pageSize, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodePaginationModel jobTicketInvoiceFileViewModel = JsonConvert.DeserializeObject<ItemCodePaginationModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(jobTicketInvoiceFileViewModel);
                }
                else
                {
                    return Json(new ItemCodePaginationModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - GenerateInvoicePdf  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> ReceivePayment(Guid invoiceId, Guid paymentid, string IsListLocation = "Yes")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = IsListLocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ReceivePayment/Add?invoiceId=" + invoiceId + "&paymentid=" + paymentid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ReceivePaymentViewModel receivePaymentViewModel = JsonConvert.DeserializeObject<ReceivePaymentViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(receivePaymentViewModel);
                }
                return View(new ReceivePaymentViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - ReceivePayment  {ex.Message}");
                return View(new ReceivePaymentViewModel());
            }
        }

        /// <summary>
        /// Retrieves a list of job tickets based on search text and approval status, and returns it in a data source format suitable for Kendo UI grids.
        /// </summary>
        /// <param name="request">A `DataSourceRequest` object containing the request parameters for filtering, paging, and sorting the job tickets.</param>
        /// <param name="SearchText">A string used to filter the job tickets by text search. If empty or null, no filtering is applied based on text search.</param>
        /// <param name="IsApprovedTickets">An integer indicating whether to filter the tickets based on their approval status. Default is 0. A value of 0 indicates no specific filter for approval status.</param>
        /// <returns>
        /// A JSON result containing the data source format for the Kendo UI grid, which includes the filtered, paged, and sorted job ticket data. The response will include:
        /// - `Data`: A list of job tickets.
        /// - `Total`: The total count of job tickets matching the filters.
        /// If the API call fails or returns no data, a JSON result indicating failure (false) is returned.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the provided search text and approval status. It serializes this model to JSON and sends it to the API endpoint
        /// for retrieving job tickets. It updates `TempData` with the current approval status to maintain state across requests. The API response is then deserialized and
        /// returned in a format compatible with Kendo UI grids. Error handling is implemented to log any exceptions that occur during the process.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllInvoiceForPayment([DataSourceRequest] DataSourceRequest request, string SearchText, long customerId, Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    Id = invoiceId,
                    CustomerId = customerId
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ReceivePayment/GetAllInvoiceForPayment", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ReceivePaymentDetailViewModelData objDataResponse = JsonConvert.DeserializeObject<ReceivePaymentDetailViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"JobTicket - GetAllInvoiceForPayment  {ex.Message}");
                return Json(response);
            }

        }



        //[ValidateUserPermission("View")]
        public async Task<IActionResult> RejectedTickets()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=RejectedFieldTickets", tokenValue);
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
        /// Retrieves a list of rejected job tickets based on search text and approval status, and returns it in a data source format suitable for Kendo UI grids.
        /// </summary>
        /// <param name="request">A `DataSourceRequest` object containing the request parameters for filtering, paging, and sorting the job tickets.</param>
        /// <param name="SearchText">A string used to filter the job tickets by text search. If empty or null, no filtering is applied based on text search.</param>
        /// <returns>
        /// A JSON result containing the data source format for the Kendo UI grid, which includes the filtered, paged, and sorted job ticket data. The response will include:
        /// - `Data`: A list of rejected job tickets.
        /// - `Total`: The total count of job tickets matching the filters.
        /// If the API call fails or returns no data, a JSON result indicating failure (false) is returned.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllRejectedTicket([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    IsApprovedTickets = (int)ApprovedStatusEnum.Rejected
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("JobTicket/GetAllJobTicket", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketListViewModelData objDataResponse = JsonConvert.DeserializeObject<JobTicketListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"JobTicket - GetAllRejectedTicket  {ex}");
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
                response = await _apiHelper.PostAsync("JobTicket/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"JobTicket - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> GetAFEs(string afeName, long customerId, long subcustomerId, long branchLocationId, Guid jobClassTypeId, Guid billingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/GetAFEs?afeName=" + afeName + "&customerId=" + customerId + "&subcustomerId=" + subcustomerId + "&branchLocationId=" + branchLocationId + "&jobClassTypeId=" + jobClassTypeId + "&billingTypeId=" + billingTypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListAFENumber> data = JsonConvert.DeserializeObject<List<SelectListAFENumber>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"JobTicketController - GetAFEs  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> TranslateDescription(string description, string targetLanguage = null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrWhiteSpace(description))
                {
                    return Json(new { success = false, message = "Description cannot be empty." });
                }

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.GetAsync(
                    $"JobTicket/TranslateDescription?description={Uri.EscapeDataString(description)}&targetLanguage={targetLanguage}",
                    tokenValue
                );

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string translatedText = response.Data.ToString();
                    return Json(new { success = true, translatedText });
                }
                else
                {
                    return Json(new { success = false, message = response.Message });
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicketController - TranslateDescription {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> RephraseDescription(string description)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                if (string.IsNullOrWhiteSpace(description))
                    return Json(new { success = false, message = "Description cannot be empty." });

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.GetAsync(
                    $"JobTicket/RephraseDescription?description={Uri.EscapeDataString(description)}", tokenValue
                );

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string rephrasedText = response.Data.ToString();
                    return Json(new { success = true, rephrasedText });
                }
                else
                {
                    return Json(new { success = false, message = response.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController - RephraseDescription {ex.Message}");
                return Json(new { success = false, message = "Internal server error." });
            }
        }

        public async Task<IActionResult> FetchServiceImagesForModal(string afeNo, string serviceId)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                if (string.IsNullOrWhiteSpace(afeNo))
                    return Json(new { success = false, message = "AfeNo cannot be empty." });  
                
                if (string.IsNullOrWhiteSpace(serviceId))
                    return Json(new { success = false, message = "ServiceId cannot be empty." });

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.GetAsync(
                    $"JobTicket/FetchServiceImagesForModal?afeNo={afeNo}&serviceId={serviceId}", tokenValue
                );

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string imageData = response.Data.ToString();
                    return Json(new { success = true, imageData });
                }
                else
                {
                    return Json(new { success = false, message = response.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController - FetchServiceImagesForModal {ex.Message}");
                return Json(new { success = false, message = "Internal server error." });
            }
        }
    }
}

