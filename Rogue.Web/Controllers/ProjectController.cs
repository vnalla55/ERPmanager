using ClosedXML.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.Web.CodeGeneration.Contracts.Messaging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using Rotativa.AspNetCore;
using Rotativa.AspNetCore.Options;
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
    public class ProjectController : Controller
    {
        private readonly ILogger<ProjectController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IActionContextAccessor _actionContext;
        public ProjectController(ILogger<ProjectController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IActionContextAccessor actionContext)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _actionContext = actionContext;
        }

        /// <summary>
        /// Returns the main view for the Project Quote page, including dynamic grid view columns and project invoice types.
        /// </summary>
        /// <returns>
        /// A ViewResult representing the Index page view for Project Quotes.
        /// <br/>Populates the ViewBag with project invoice types and dynamic grid view column configurations based on the response from the server.
        /// <br/>If the response from the server for dynamic grid columns is successful and contains data, it is deserialized and assigned to the ViewBag.
        /// <br/>If the response is not successful, the ViewBag is set to null for grid columns.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Project Quote View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Bid Quotes")]
        public async Task<IActionResult> Index()
        {

            List<SelectListItem> projectInvoiceTypeEnum = Common.CommonHelper.GetEnumLists<ProjectInvoiceTypeEnum>();
            ViewBag.projectInvoiceTypeEnum = projectInvoiceTypeEnum;

            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ProjectQuote", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnListProjectQuote = gcdv;
                ViewBag.ProjectQuoteHighlightedColumn = gcdv
                      .Where(p => p.GridName == GridNamesEnum.ProjectQuote.ToString() && p.IsSortApplicable == true)
                      .Select(p => p.ColumnName)
                      .FirstOrDefault();
                ViewBag.ProjectQuoteColumnSortDirection = gcdv
                         .Where(p => p.GridName == GridNamesEnum.ProjectQuote.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.SortDirection)
                         .FirstOrDefault();
            }
            else
            {
                ViewBag.CloumnListProjectQuote = null;
            }

            return View();
        }

        /// <summary>
        /// Saves the dynamic grid column configuration for the Project Quote grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the column configurations to be saved.</param>
        /// <returns>
        /// A JsonResult containing the result of the save operation.
        /// <br/>If the column list is empty, returns a JsonResult with a data value of 0.
        /// <br/>If the save operation is successful, returns a JsonResult with the response from the server.
        /// <br/>If the save operation fails, returns a JsonResult with the response from the server indicating the failure.
        /// <br/>In case of an exception, logs the error and returns a JsonResult with the response, which is not modified in this case.
        /// </returns>
        public async Task<IActionResult> SaveGridColumnDynamicProjectQuote(List<GridColumn> columnList)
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
                agc.GridName = "ProjectQuote";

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
                _logger.LogError($"Project - SaveGridColumnDynamicProjectQuote  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the Project Quote grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing the dynamic grid column configuration for the Project Quote grid.
        /// <br/>If the retrieval is successful, returns a JsonResult with the response containing the grid column configuration data.
        /// <br/>If the retrieval fails or no data is found, returns a JsonResult with the response from the server indicating the failure.
        /// <br/>In case of an exception, logs the error and returns a JsonResult with the response, which is not modified in this case.
        /// </returns>
        public async Task<IActionResult> GetGridColumnDynamicProjectQuote()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ProjectQuote", tokenValue);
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
                _logger.LogError($"Project - GridColumnDynamicProjectQuote  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of projects based on the specified search text and pagination request.
        /// </summary>
        /// <param name="request">The data source request containing pagination and sorting information.</param>
        /// <param name="SearchText">The search text used to filter the projects. If null or empty, no filtering is applied.</param>
        /// <returns>
        /// A JsonResult containing a DataSourceResult with the filtered project data and the total number of projects.
        /// <br/>If the retrieval is successful, returns a JsonResult with the project data and total count.
        /// <br/>If the retrieval fails or no data is found, returns a JsonResult with a boolean false.
        /// <br/>In case of an exception, logs the error and returns a JsonResult with the response, which contains the error details.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllProjects([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Project/GetProjects", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectListViewModelData objDataResponse = JsonConvert.DeserializeObject<ProjectListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Project - GetAllProjects  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Returns the main view for the Projects page with dynamic grid column configuration.
        /// </summary>
        /// <returns>
        /// A ViewResult representing the Projects page view.
        /// <br/>If the grid columns configuration is successfully retrieved, it is set in ViewBag.CloumnListProject.
        /// <br/>If the retrieval fails or no data is found, ViewBag.CloumnListProject is set to null.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Project View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Project View")]
        public async Task<IActionResult> Project()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Project", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnListProject = gcdv;
                ViewBag.ProjectHighlightedColumn = gcdv
                     .Where(p => p.GridName == GridNamesEnum.Project.ToString() && p.IsSortApplicable == true)
                     .Select(p => p.ColumnName)
                     .FirstOrDefault();
                ViewBag.ProjectColumnSortDirection = gcdv
                         .Where(p => p.GridName == GridNamesEnum.Project.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.SortDirection)
                         .FirstOrDefault();
            }
            else
            {
                ViewBag.CloumnListProject = null;
            }
            return View();
        }


        /// <summary>
        /// Saves the dynamic grid column configuration for the Project grid.
        /// </summary>
        /// <param name="columnList">The list of grid columns to be saved.</param>
        /// <returns>
        /// A JsonResult representing the result of the save operation.
        /// <br/>If the column list is empty, the response data is set to 0.
        /// <br/>If the save operation is successful, the response is returned with the result.
        /// <br/>If the save operation fails, the response with failure information is returned.
        /// </returns>
        public async Task<IActionResult> SaveGridColumnDynamicProject(List<GridColumn> columnList)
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
                agc.GridName = "Project";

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
                _logger.LogError($"Project - SaveGridColumnDynamicProject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the Project grid.
        /// </summary>
        /// <returns>
        /// A JsonResult representing the dynamic grid column configuration.
        /// <br/>If the retrieval is successful and data is available, the response is returned with the grid column configuration.
        /// <br/>If the retrieval fails, the response with failure information is returned.
        /// <br/>If an exception occurs during the retrieval process, it is logged, and a response indicating an internal server error is returned.
        /// </returns>
        public async Task<IActionResult> GetGridColumnDynamicProject()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Project", tokenValue);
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
                _logger.LogError($"Project - GetGridColumnDynamicProject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of active projects based on the specified search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters used for paging, sorting, and filtering the project data.</param>
        /// <param name="SearchText">The search text to filter the projects by name or other attributes.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> representing the list of active projects.
        /// <br/>If the retrieval is successful and data is available, the response will contain a <see cref="DataSourceResult"/> with project data and total count.
        /// <br/>If the retrieval fails (e.g., due to an error in the request or no data found), the response will be `false`.
        /// <br/>If an exception occurs during the retrieval process, it is logged, and a response with an internal server error status is returned.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllActiveProjects([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Project/GetActiveProjects", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectListViewModelData objDataResponse = JsonConvert.DeserializeObject<ProjectListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Project - GetAllProjects  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for creating a new project.
        /// </summary>
        /// <param name="location">The location to redirect or use within the view (default is "Index").</param>
        /// <returns>
        /// A <see cref="ViewResult"/> representing the view for creating a project.
        /// <br/>If the API call to get the project data is successful and data is available, the view will be populated with the <see cref="ProjectViewModel"/> data.
        /// <br/>If the API call fails or an exception occurs, an empty <see cref="ProjectViewModel"/> is returned to the view. 
        /// <br/>In case of an exception, an error is logged, and an empty <see cref="ProjectViewModel"/> is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Add" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> CreateProject(string location = "Index")
        {
            TempData["location"] = location;
            List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
            ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectViewModel vendorMasterViewModel = JsonConvert.DeserializeObject<ProjectViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(vendorMasterViewModel);
                }
                else
                {
                    return View(new ProjectViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - CreateProject  {ex.Message}");
                return View(new ProjectViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a project based on the provided <see cref="ProjectViewModel"/>.
        /// </summary>
        /// <param name="request">The <see cref="ProjectViewModel"/> containing the project details to save or update.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> representing the outcome of the save or update operation.
        /// <br/>If the API call is successful and data is available, the response message is stored in <see cref="TempData"/> and returned.
        /// <br/>If the API call fails, the response message is still stored in <see cref="TempData"/> and returned.
        /// <br/>In case of an exception, the response is set to an internal server error, an error message is logged, and the response is returned.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdate(ProjectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Project/Save", requestBody, tokenValue);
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

                _logger.LogError($"Project - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates project job items based on the provided <see cref="ProjectJobItemsViewModel"/>.
        /// </summary>
        /// <param name="request">The <see cref="ProjectJobItemsViewModel"/> containing the job item details to save or update.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> representing the outcome of the save or update operation.
        /// <br/>If the API call is successful and data is available, the response is returned.
        /// <br/>If the API call fails, the response is returned.
        /// <br/>In case of an exception, the response is set to an internal server error, an error message is logged, and the response is returned.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdateJobItem(ProjectJobItemsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Project/SaveProjectJobItems", requestBody, tokenValue);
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

                _logger.LogError($"Project - SaveOrUpdateJobItem  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Adds an employee to a project fleet with the specified hours and reference ID.
        /// </summary>
        /// <param name="employeeId">The unique identifier of the employee to be added to the fleet.</param>
        /// <param name="hours">The number of hours the employee will be assigned to the fleet.</param>
        /// <param name="refId">The reference ID associated with the fleet assignment.</param>
        /// <param name="projectId">The unique identifier of the project to which the employee is being added.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> that represents the view to render with the list of project fleet details.
        /// <br/>If the API call is successful and data is available, a partial view with the project fleet details is returned.
        /// <br/>If an exception occurs, the response is set to an internal server error, an error message is logged, and the exception is thrown.
        /// <br/>If no data is returned from the API, an empty list of job ticket employee details is passed to the partial view.
        /// </returns>
        public async Task<IActionResult> AddEmployeeInToFleet(Guid employeeId, int hours, Guid refId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddAutomaticFleet?projectId=" + projectId + "&employeeId=" + employeeId + "&hours=" + hours + "&refId=" + refId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<ProjectFleetDetailViewModel> jobTicketViewModel = JsonConvert.DeserializeObject<List<ProjectFleetDetailViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEmployeeToFleets", jobTicketViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEmployeeInToFleet  {ex.Message}");
                throw;
            }
            return PartialView("_AddEmployeeToFleet", new List<JobTicketEmployeeDetailViewModel>());
        }

        /// <summary>
        /// Retrieves and displays project bid job details for the specified project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which bid jobs are being retrieved.</param>
        /// <param name="location">The location from which this action is invoked, defaulting to "Index".</param>
        /// <returns>
        /// A <see cref="ViewResult"/> representing the view for adding project bid jobs.
        /// <br/>If the API call is successful and data is available, the view is populated with the project details.
        /// <br/>If no data is returned, or if an exception occurs, an empty project view model is returned.
        /// <br/>If a message is present in <see cref="TempData"/>, it is added to the view using <see cref="ViewBag"/>.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> AddProjectBidJobs(Guid projectId, string location = "Index")
        {
            TempData["location"] = location;
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/ProjectBidItemList?projectId=" + projectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectDetailViewModel projectViewModel = JsonConvert.DeserializeObject<ProjectDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (TempData["Message"] != null)
                        ViewBag.Message = (string)TempData["Message"];
                    return View(projectViewModel);
                }
                else
                {
                    if (TempData["Message"] != null)
                        ViewBag.Message = (string)TempData["Message"];
                    return View(new ProjectDetailViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - AddProjectBidJobs  {ex.Message}");
                return View(new ProjectDetailViewModel());
            }
        }

        /// <summary>
        /// Retrieves and displays project job item details for the specified project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which job items are being retrieved.</param>
        /// <param name="location">The location from which this action is invoked, defaulting to "Index".</param>
        /// <returns>
        /// A <see cref="ViewResult"/> representing the view for adding project job items.
        /// <br/>If the API call is successful and data is available, the view is populated with the project job item details.
        /// <br/>If no data is returned, or if an exception occurs, the view is populated with an empty project job item view model.
        /// <br/>If an exception occurs, an empty <see cref="ProjectViewModel"/> is returned and the error is logged.
        /// </returns>
        public async Task<IActionResult> AddProjectJobItem(Guid projectId, string location = "Index")
        {
            TempData["location"] = location;
            //List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
            //ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ProjectJobItemsViewModel projectJobItemsViewModel = new ProjectJobItemsViewModel
                {
                    ProjectId = projectId
                };
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddProjectJobItems?projectId=" + projectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    projectJobItemsViewModel = JsonConvert.DeserializeObject<ProjectJobItemsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(projectJobItemsViewModel);
                }
                else
                {
                    return View(projectJobItemsViewModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - AddProjectJobItem  {ex.Message}");
                return View(new ProjectViewModel());
            }
        }

        /// <summary>
        /// Retrieves and displays the edit view for a specified project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project to be edited.</param>
        /// <param name="location">The location from which this action is invoked, defaulting to "Index".</param>
        /// <returns>
        /// A <see cref="ViewResult"/> representing the view for editing the project.
        /// <br/>If the API call is successful and data is available, the view is populated with the project details.
        /// <br/>If no data is returned, the method returns <c>null</c>, indicating that the view could not be populated.
        /// <br/>If an exception occurs, the error is logged and a JSON response with error details is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(Guid projectId, string location = "Index")
        {
            TempData["location"] = location;
            ApiResponseModel response = new ApiResponseModel();
            List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
            ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/Edit?projectId=" + projectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectViewModel projectViewModel = JsonConvert.DeserializeObject<ProjectViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("CreateProject", projectViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Project - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approved status enum values, excluding the "Draft" status.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="EnumModel"/> items representing the approved status values.
        /// <br/>Each item in the list includes the value and name of the enum, excluding the "Draft" status.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).ToList();
            enumJobPayType = enumJobPayType.Where(p => p.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves a list of approved status enum values, excluding the "Draft" status, for customer approval.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="EnumModel"/> items representing the approved status values.
        /// <br/>Each item in the list includes the value and name of the enum, excluding the "Draft" status.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilterCustomerApproval()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).ToList();
            enumJobPayType = enumJobPayType.Where(p => p.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Approves or rejects a project based on the provided status and reason.
        /// </summary>
        /// <param name="id">The unique identifier of the project to be approved or rejected.</param>
        /// <param name="status">The status to be set for the project. It should be an approved or rejected status.</param>
        /// <param name="reason">The reason for rejection, if applicable. Optional.</param>
        /// <param name="projectInvoiceType">The type of project invoice. Default is 1.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the response from the API call.
        /// <br/>The response will indicate whether the approval or rejection was successful or if an error occurred.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Approve/Reject" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ProjectApproveReject(List<Guid> PQidS, int status, string reason = "", int projectInvoiceType = 1)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectProjectViewModel approveRejectViewModel = new ApproveRejectProjectViewModel
                {
                    IdSList = PQidS,
                    ApprovedStatus = status,
                    RejectReason = reason,
                    ProjectInvoiceType = projectInvoiceType
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Project/ChangeApprovedStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal != null && jtAmodal.Count > 0)
                    {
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
                                response.Message = $"Bid Quote : \"{ApprovedName}\" status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                            {
                                foreach (var item in jtAmodal)
                                {
                                    finalmessage.AppendLine($"Bid Quote : \"{item.Name}\" status change failed. Reason: {item.Message}");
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
                                            finalmessage.AppendLine($"Bid Quote : \"{item.Name}\" status changed to {statusText} successfully.");
                                        }
                                    }
                                    else if (item.Status == 3) // Failed
                                    {
                                        if (!string.IsNullOrEmpty(FailedName))
                                        {
                                            finalmessage.AppendLine($"Bid Quote : \"{item.Name}\" status change failed. Reason: {item.Message}");
                                        }
                                    }
                                }
                                // Set the final message to the response object
                                response.Message = finalmessage.ToString();
                                response.Code = (int)HttpStatusCode.Ambiguous;  // Or the appropriate status code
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
                _logger.LogError($"Project - ProjectApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects a project from the customer's perspective based on the provided status and reason.
        /// </summary>
        /// <param name="id">The unique identifier of the project to be approved or rejected.</param>
        /// <param name="status">The status to be set for the project. It should be an approved or rejected status.</param>
        /// <param name="reason">The reason for rejection, if applicable. Optional.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the response from the API call.
        /// <br/>The response will indicate whether the approval or rejection was successful or if an error occurred.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Customer Approval/Reject" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Customer Approval/Reject")]
        public async Task<IActionResult> ProjectCustomerApproveReject(Guid id, int status, string reason = "")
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
                response = await _apiHelper.PostAsync("Project/ChangeCustomerApprovedStatus", requestBody, tokenValue);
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
                _logger.LogError($"Project - ProjectCustomerApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        //public IActionResult EmployeeTitleToName(Guid employeeTitleId, string EmployeTitle)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        response = await _apiHelper.GetAsync("User/GetUsersByEmployeeTitleId?employeeTitleId=" + employeeTitleId, tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK)
        //        {
        //            List<EmployeesByEmployeeTitleId> data = JsonConvert.DeserializeObject<List<EmployeesByEmployeeTitleId>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
        //            //response.Data = data;

        //            List<ProjectEmployeeMappingViewModel> employeeMappingViewModels = (from s in data
        //                                                                               select new ProjectEmployeeMappingViewModel
        //                                                                               {
        //                                                                                   EmployeeId = s.EmployeeId,
        //                                                                                   EmployeeName = s.EmployeeName,
        //                                                                               }).ToList();
        //            ViewBag.EmployeTitle = EmployeTitle;
        //            return PartialView("_EmployeeTitleAdd", employeeMappingViewModels);
        //            //return Json("_EmployeeTitleAdd", response);
        //        }
        //        else
        //        {
        //            return PartialView("_EmployeeTitleAdd", new List<EmployeesByEmployeeTitleId>());
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Project - EmployeeTitleToName  {ex.Message}");
        //        return PartialView("_EmployeeTitleAdd", new List<EmployeesByEmployeeTitleId>());
        //    }
        //}

        /// <summary>
        /// Retrieves a list of employees based on their title IDs and returns a partial view with the employee data.
        /// </summary>
        /// <param name="employeeTitleId">A list of GUIDs representing the employee title IDs used to fetch employee data.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> containing the partial view "_EmployeeTitleAdd" populated with the employee data.
        /// <br/>If the API call fails or an exception occurs, an empty list is returned in the partial view.
        /// </returns>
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
                    List<ProjectEmployeeMappingViewModel> data = JsonConvert.DeserializeObject<List<ProjectEmployeeMappingViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //response.Data = data;

                    //List<ProjectEmployeeMappingViewModel> employeeMappingViewModels = (from s in data
                    //                                                                   select new ProjectEmployeeMappingViewModel
                    //                                                                   {
                    //                                                                       EmployeeId = s.EmployeeId,
                    //                                                                       EmployeeName = s.EmployeeName,
                    //                                                                   }).ToList();
                    //ViewBag.EmployeTitle = EmployeTitle;
                    //return PartialView("_EmployeeTitleAdd", employeeMappingViewModels);
                    return PartialView("_EmployeeTitleAdd", data);
                }
                else
                {
                    return PartialView("_EmployeeTitleAdd", new List<ProjectEmployeeMappingViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - EmployeeTitleToName  {ex.Message}");
                return PartialView("_EmployeeTitleAdd", new List<ProjectEmployeeMappingViewModel>());
            }
        }

        /// <summary>
        /// Retrieves customer details for the specified customer ID and returns them in a JSON format.
        /// </summary>
        /// <param name="customerId">The ID of the customer whose details are to be retrieved.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the customer details if the API call is successful.
        /// <br/>If the API call fails or an exception occurs, the response will be returned with the appropriate status code and message.
        /// </returns>
        public async Task<IActionResult> GetCustomerDetails(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                // response = await _apiHelper.GetAsync("Customer/Edit?customerId=" + customerId, tokenValue);
                response = await _apiHelper.GetAsync("Project/GetProjectsCustomerData?customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    ProjectCustomerDetailsViewModel data = JsonConvert.DeserializeObject<ProjectCustomerDetailsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"Project - GetCustomerDetails  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of a customer foreman by their ID.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer foreman.</param>
        /// <returns>
        /// A JSON result containing the customer foreman details if the request is successful.
        /// If the request fails, a JSON result with an error message is returned.
        /// <br>Returns a JSON object with an error code and message if the retrieval fails.
        /// </returns>
        public async Task<IActionResult> GetCustomerFormanDetails(Guid customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerForeman/Edit?customerForemanId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    CustomerForemanViewModel data = JsonConvert.DeserializeObject<CustomerForemanViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"Project - GetCustomerFormanDetails  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays employee details for adding or editing in a project.
        /// </summary>
        /// <param name="id">The unique identifier of the employee detail entry.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="templateProjectId">The unique identifier of the template project.</param>
        /// <returns>
        /// A partial view with employee details if the request is successful.
        /// If the request fails or an exception occurs, a partial view with an empty employee detail model is returned.
        /// </returns>
        public async Task<IActionResult> AddEditEmployee(Guid id, Guid projectId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditEmployee?projectId=" + projectId + "&detailTableId=" + id + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectEmployeeDetailViewModel projectEmployeeDetailViewModel = JsonConvert.DeserializeObject<ProjectEmployeeDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditEmployee", projectEmployeeDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditEmployee  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditEmployee", new ProjectEmployeeDetailViewModel());
        }

        /// <summary>
        /// Retrieves the employee rate details for a specified project and employee.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="employeeId">The unique identifier of the employee.</param>
        /// <param name="itemCodeId">The unique identifier of the item code.</param>
        /// <param name="rateId">The unique identifier for the rate (UOMForCustomerAndVendorId).</param>
        /// <param name="extraMarkup">The extra markup to be applied to the rate.</param>
        /// <returns>
        /// A JSON object containing employee rate details if the request is successful.
        /// If the request fails or an exception occurs, a JSON object with the response code and message is returned.
        /// </returns>
        public async Task<IActionResult> GetEmployeeRates(Guid projectId, Guid employeeId, Guid itemCodeId, Guid rateId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetEmployeeRateForProject?projectId=" + projectId + "&employeeId=" + employeeId + "&itemCodeId=" + itemCodeId + " &UOMForCustomerAndVendorId=" + rateId + "&extraMarkup=" + extraMarkup, tokenValue);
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

                _logger.LogError($"Project - GetEmployeeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the title details for a specified employee.
        /// </summary>
        /// <param name="employeeId">The unique identifier of the employee.</param>
        /// <returns>
        /// A JSON object containing the employee title details if the request is successful.
        /// If the request fails or an exception occurs, a JSON object with the response code and message is returned.
        /// </returns>
        public async Task<IActionResult> GetEmployeeTitle(Guid employeeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetEmployeeTitle?employeeId=" + employeeId, tokenValue);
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

                _logger.LogError($"Project - GetEmployeeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details for adding or editing a contract employee for a specified project.
        /// </summary>
        /// <param name="id">The unique identifier of the contract employee detail.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="templateProjectId">The unique identifier of the template project.</param>
        /// <returns>
        /// A partial view containing the contract employee details if the request is successful.
        /// If the request fails or an exception occurs, a partial view with an empty contract employee detail model is returned.
        /// </returns>
        public async Task<IActionResult> AddEditContractEmployee(Guid id, Guid projectId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditContractEmployee?projectId=" + projectId + "&detailTableId=" + id + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectContractEmployeeDetailViewModel projectContractEmployee = JsonConvert.DeserializeObject<ProjectContractEmployeeDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditContractEmployees", projectContractEmployee);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditContractEmployee  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditContractEmployees", new ProjectContractEmployeeDetailViewModel());
        }

        /// <summary>
        /// Retrieves the rate details for a contract employee for a specified project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="employeeId">The unique identifier of the employee.</param>
        /// <param name="rateId">The unique identifier for the rate (UOMForCustomerAndVendorId).</param>
        /// <returns>
        /// A JSON object containing the employee rate details if the request is successful.
        /// If the request fails or an exception occurs, a JSON object with the response code and message is returned.
        /// </returns>
        public async Task<IActionResult> GetContractEmployeeRates(Guid projectId, Guid employeeId, Guid rateId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                //response = _apiHelper.GetAsync("Project/GetEmployeeRateForProject?projectId=" + projectId + "&detailTableId=" + detailTableId + "&employeeId=" + employeeId, tokenValue);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetEmployeeRateForProject?projectId=" + projectId + "&employeeId=" + employeeId + "&UOMForCustomerAndVendorId=" + rateId, tokenValue);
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

                _logger.LogError($"Project - GetContractEmployeeRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and prepares the details for editing or adding a fleet item for a specified project.
        /// </summary>
        /// <param name="id">The unique identifier of the fleet detail.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="templateProjectId">The unique identifier of the template project.</param>
        /// <returns>
        /// A partial view with the fleet details for editing if the request is successful.
        /// <br>If an exception occurs, a partial view with a new fleet detail view model is returned, and the exception is logged.
        /// </returns>
        public async Task<IActionResult> AddEditFleet(Guid id, Guid projectId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditFleet?projectId=" + projectId + "&detailTableId=" + id + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectFleetDetailViewModel projectContractEmployee = JsonConvert.DeserializeObject<ProjectFleetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //return PartialView("_AddEditFleets", projectContractEmployee);
                    return PartialView("_AddEditFleetNew", projectContractEmployee);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditFleet  {ex.Message}");
                throw;
            }
            //return PartialView("_AddEditFleets", new ProjectFleetDetailViewModel());
            return PartialView("_AddEditFleetNew", new ProjectFleetDetailViewModel());
        }

        /// <summary>
        /// Retrieves and prepares the details for editing or adding an equipment item for a specified project.
        /// </summary>
        /// <param name="id">The unique identifier of the equipment detail.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="templateProjectId">The unique identifier of the template project.</param>
        /// <returns>
        /// A partial view with the equipment details for editing if the request is successful.
        /// If an exception occurs, a partial view with a new equipment detail view model is returned, and the exception is logged.
        /// </returns>
        public async Task<IActionResult> AddEditEquipment(Guid id, Guid projectId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditEquipment?projectId=" + projectId + "&detailTableId=" + id + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectEquipmentDetailViewModel projectContractEmployee = JsonConvert.DeserializeObject<ProjectEquipmentDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditEquipments", projectContractEmployee);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditEquipment  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditEquipments", new ProjectEquipmentDetailViewModel());
        }

        /// <summary>
        /// Retrieves and prepares the details for editing or adding a haul item for a specified project.
        /// </summary>
        /// <param name="id">The unique identifier of the haul detail.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="templateProjectId">The unique identifier of the template project.</param>
        /// <returns>
        /// A partial view with the haul details for editing if the request is successful.
        /// If an exception occurs, a partial view with a new haul detail view model is returned, and the exception is logged.
        /// </returns>
        public async Task<IActionResult> AddEditHaul(Guid id, Guid projectId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditHaul?projectId=" + projectId + "&detailTableId=" + id + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectHaulDetailViewModel projectHaulDetailViewModel = JsonConvert.DeserializeObject<ProjectHaulDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditHauls", projectHaulDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditHaul  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditHauls", new ProjectEquipmentDetailViewModel());
        }

        /// <summary>
        /// Retrieves and prepares the details for editing or adding a service item for a specified project.
        /// </summary>
        /// <param name="id">The unique identifier of the service detail.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="templateProjectId">The unique identifier of the template project.</param>
        /// <returns>
        /// A partial view with the service details for editing if the request is successful.
        /// <br>If an exception occurs, a partial view with a new service detail view model is returned, and the exception is logged.
        /// </returns>
        public async Task<IActionResult> AddEditService(Guid id, Guid projectId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditService?projectId=" + projectId + "&detailTableId=" + id + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectServiceDetailViewModel projectServiceDetailViewModel = JsonConvert.DeserializeObject<ProjectServiceDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEdiServices", projectServiceDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditService  {ex.Message}");
                throw;
            }
            return PartialView("_AddEdiServices", new ProjectServiceDetailViewModel());
        }

        /// <summary>
        /// Retrieves and prepares the details for editing or adding a material item for a specified project.
        /// </summary>
        /// <param name="id">The unique identifier of the material detail.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="templateProjectId">The unique identifier of the template project.</param>
        /// <returns>
        /// A partial view with the material details for editing if the request is successful.
        /// <br>If an exception occurs, a partial view with a new material detail view model is returned, and the exception is logged.
        /// </returns>
        public async Task<IActionResult> AddEditMaterial(Guid id, Guid projectId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditMaterial?projectId=" + projectId + "&detailTableId=" + id + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectMaterialDetailViewModel projectMaterialDetailViewModel = JsonConvert.DeserializeObject<ProjectMaterialDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditMaterials", projectMaterialDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditMaterial  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditMaterials", new ProjectMaterialDetailViewModel());
        }

        /// <summary>
        /// Retrieves a list of vendor unit of measure (UOM) options for a specific vendor and job ticket category.
        /// </summary>
        /// <param name="vendorId">The unique identifier of the vendor.</param>
        /// <param name="jobTicketCateogy">The category of the job ticket.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <returns>
        /// A JSON object containing vendor UOM details if the request is successful.
        /// <br>If the request fails or an exception occurs, a JSON object with the response code and message is returned.
        /// </returns>
        public async Task<IActionResult> FillVendorUOMddl(long vendorId, string jobTicketCateogy, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/FillVendorUOM?vendorId=" + vendorId + "&jobTicketCateogy=" + jobTicketCateogy, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    //List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    VendorItemAndVendorUOM data = JsonConvert.DeserializeObject<VendorItemAndVendorUOM>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"Project - FillItemDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves item rate details for a specific project and vendor.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <param name="rateTypeId">The unique identifier of the rate type.</param>
        /// <param name="vendorId">The unique identifier of the vendor.</param>
        /// <returns>
        /// A JSON object containing item rate details if the request is successful.
        /// <br>If the request fails or an exception occurs, a JSON object with the response code and message is returned.
        /// </returns>
        public async Task<IActionResult> GetRates(Guid projectId, Guid assignAssetId, Guid rateTypeId, long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetItemRateForProject?projectId=" + projectId + "&vendorId=" + vendorId + "&assignAssetId=" + assignAssetId + "&rateTypeId=" + rateTypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectItemRateResponse employeeTitlesRateViewModel = JsonConvert.DeserializeObject<ProjectItemRateResponse>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Project - GetRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the unit price for a specified item, vendor, and unit of measure, including any extra markup for Project
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="vendorId">The unique identifier of the vendor.</param>
        /// <param name="itemId">The unique identifier of the item.</param>
        /// <param name="vendorUOMId">The unique identifier of the vendor's unit of measure.</param>
        /// <param name="customerUOMId">The unique identifier of the customer's unit of measure.</param>
        /// <param name="extraMarkup">The extra markup to be applied to the unit price.</param>
        /// <returns>
        /// A JSON object containing the unit price details if the request is successful.
        /// <br>If the request fails or an exception occurs, a JSON object with the response code and message is returned.
        /// </returns>
        public async Task<IActionResult> GetItemCodeRates(Guid projectId, long vendorId, Guid itemId, Guid vendorUOMId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetUnitPriceForItem?projectId=" + projectId + "&vendorId=" + vendorId + "&itemId=" + itemId + "&vendorUOMId=" + vendorUOMId + "&customerUOMId=" + customerUOMId + "&extraMarkup=" + extraMarkup, tokenValue);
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

                _logger.LogError($"Project - GetItemCodeRates  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates the project details and returns the appropriate response based on the operation's success.
        /// </summary>
        /// <param name="model">The model containing the details of the project to be saved or updated.</param>
        /// <returns>
        /// A JSON object indicating the result of the save or update operation.
        /// <br>If the request is successful, the response includes the redirect location.
        /// <br>If the request fails or an exception occurs, the response includes an error message and a status code of 500.
        /// </returns>
        //public IActionResult SaveOrUpdateProject(Guid projectId,bool isSaveAsDraft)
        [HttpPost]
        public async Task<IActionResult> SaveOrUpdateProject(ProjectDetailViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(model, Formatting.Indented);
                response = await _apiHelper.PostAsync("Project/UpdateProjectStatus", requestBody, tokenValue);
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
                response.Message = ex.Message;

                _logger.LogError($"Project - SaveOrUpdateProject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Edits the job items for a project and returns the view with the add project job items details.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="proTempId">The unique identifier of the project template.</param>
        /// <param name="bidClassId">The unique identifier of the bid class.</param>
        /// <param name="bidItemId">The unique identifier of the bid item.</param>
        /// <param name="location">The location to which the user should be redirected after the edit operation.</param>
        /// <returns>
        /// The view containing the details of the add project job items.
        /// <br>If the request is successful, the view is populated with the job items details and redirect location.
        /// <br>If the request fails or an exception occurs, the view is populated with a new instance of <see cref="ProjectJobItemsViewModel"/>.
        /// </returns>
        public async Task<IActionResult> EditProjectJobItems(Guid projectId, Guid proTempId, Guid bidClassId, Guid bidItemId, string location)
        {
            TempData["location"] = location;
            ApiResponseModel response = new ApiResponseModel();
            List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
            ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/EditProjectJobItems?projectId=" + projectId + "&bidClassId=" + bidClassId + "&bidItemId=" + bidItemId + "&templateProjectId=" + proTempId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectJobItemsViewModel projectJobItemsViewModel = JsonConvert.DeserializeObject<ProjectJobItemsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    projectJobItemsViewModel.RedirectLocation = location;
                    return View("AddProjectJobItem", projectJobItemsViewModel);
                }
                else
                {
                    return View("AddProjectJobItem", new ProjectJobItemsViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Project - EditProjectJobItems  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the project template data based on the provided template ID and project ID, and returns the view for editing project job items.
        /// </summary>
        /// <param name="temlateId">The unique identifier of the project template.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <returns>
        /// The view for editing project job items with the data loaded from the project template.
        /// <br>If the request is successful, the view is populated with the project job items data retrieved from the template.
        /// <br>If the request fails or an exception occurs, the view is populated with a new instance of <see cref="ProjectJobItemsViewModel"/>.
        /// </returns>
        public async Task<IActionResult> GetTemplateData(Guid temlateId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/LoadProjectTemplate?templateId=" + temlateId + "&projectId=" + projectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectJobItemsViewModel projectJobItemsViewModel = JsonConvert.DeserializeObject<ProjectJobItemsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("AddProjectJobItem", projectJobItemsViewModel);
                }
                else
                {
                    return View("AddProjectJobItem", new ProjectJobItemsViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Project - GetTemplateData  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the project template data for bid job items based on the provided template ID and project ID, and returns the view for adding project bid jobs.
        /// </summary>
        /// <param name="temlateId">The unique identifier of the project template.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <returns>
        /// The view for adding project bid jobs with the data loaded from the project template.
        /// <br>If the request is successful, the view is populated with the project details data retrieved from the template.
        /// <br>If the request fails or an exception occurs, the view is populated with a new instance of <see cref="ProjectDetailViewModel"/>.
        /// </returns>
        public async Task<IActionResult> GetTemplateDataForBidJob(Guid temlateId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/LoadProjectTaskTemplate?templateId=" + temlateId + "&projectId=" + projectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectDetailViewModel projectDetailViewModel = JsonConvert.DeserializeObject<ProjectDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("AddProjectBidJobs", projectDetailViewModel);
                }
                else
                {
                    return View("AddProjectBidJobs", new ProjectDetailViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Project - GetTemplateDataForBidJob  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the options for quoting based on the specified project ID.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which the quote options are to be displayed.</param>
        /// <returns>
        /// The view for quote options with the data populated for the specified project.
        /// <br>If an exception occurs, the view is populated with a new instance of <see cref="QuoteFormatViewModel"/>.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Send Quote" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Send Quote")]
        public async Task<IActionResult> QuoteOptions(Guid projectId)
        {
            try
            {
                QuoteFormatViewModel quoteOptionsView = new QuoteFormatViewModel
                {
                    ProjectId = projectId
                };
                return View(quoteOptionsView);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - QuoteOptions  {ex.Message}");
                return View(new QuoteFormatViewModel());
            }
        }

        /// <summary>
        /// Generates a PDF file for the quote options based on the specified view model and sends it to the server.
        /// </summary>
        /// <param name="model">The view model containing information about the quote options, including project ID and whether to include only the subtotal.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the PDF generation and sending process.
        /// <br>If an exception occurs, the view for quote options is returned with a new instance of <see cref="ProjectViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method generates a PDF based on the quote details retrieved for the specified project. 
        /// It uses two different views ("SubTotalOnly" or "WithItemDetails") based on the <see cref="QuoteFormatViewModel.IsSubTotalOnly"/> property.
        /// The generated PDF is then sent to the server via a POST request to "Project/SendQuoteTemplate".
        /// </remarks>
        public async Task<IActionResult> QuoteOptionPdf(QuoteFormatViewModel model)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                QuoteFormatViewModel quoteFormatViewModel = new QuoteFormatViewModel();
                ViewAsPdf pdf = null;
                byte[] data = null;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetQuoteDetail?projectId=" + model.ProjectId + "&isSubTotalOnly=" + model.IsSubTotalOnly, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    quoteFormatViewModel = JsonConvert.DeserializeObject<QuoteFormatViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                }
                if (quoteFormatViewModel != null)
                {
                    if (model.IsSubTotalOnly)
                    {
                        pdf = new ViewAsPdf("SubTotalOnly", quoteFormatViewModel)
                        {
                            FileName = "Quotes.pdf",
                            PageSize = Size.A4,
                            PageMargins = { Left = 0, Right = 0 }
                        };
                        data = await pdf.BuildFile(_actionContext.ActionContext);
                    }
                    else
                    {
                        pdf = new ViewAsPdf("WithItemDetails", quoteFormatViewModel)
                        {
                            FileName = "Quotes.pdf",
                            PageSize = Size.A4,
                            PageMargins = { Left = 0, Right = 0 }
                        };
                        data = await pdf.BuildFile(_actionContext.ActionContext);
                    }
                }
                if (data != null)
                {
                    QuoteOptionsViewModel quoteOptionsViewModel = new QuoteOptionsViewModel
                    {
                        ProjectId = model.ProjectId,
                        IsSubTotalOnly = model.IsSubTotalOnly,
                        PdfFileBytes = data
                    };

                    string requestBody = JsonConvert.SerializeObject(quoteOptionsViewModel, Formatting.Indented);
                    response = await _apiHelper.PostAsync("Project/SendQuoteTemplate", requestBody, tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK)
                    {
                        return Json(response);
                    }
                    else
                    {
                        return Json(response);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - QuoteOptionPdf  {ex.Message}");
                return View("QuoteOptions", new ProjectViewModel());
            }
        }



        public async Task<IActionResult> CreateQuote(Guid projectId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                GetSendQuoteDetailViewModel getSendQuoteDetailViewModel = new GetSendQuoteDetailViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.GetAsync("Project/GetSendQuoteDetail?projectId=" + projectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    getSendQuoteDetailViewModel = JsonConvert.DeserializeObject<GetSendQuoteDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                }
                return View(getSendQuoteDetailViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - QuoteOptions  {ex.Message}");
                return View(new GetSendQuoteDetailViewModel());
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuotePdf(GetSendQuoteDetailViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Project/CreateQuotePdf", requestBody, tokenValue);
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
                _logger.LogError($"Project - CreateQuoteSave  {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return Json(response);
            }
        }


        public IActionResult GetSendQuoteDetail(Guid projectId, string quotePdfUrl, string email)
        {
            try
            {
                var model = new GetSendQuoteViewModel
                {
                    ProjectId = projectId,
                    QuotePdfUrl = quotePdfUrl,
                    CustomerEmail = email
                };
                return View("SendQuote", model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - GetSendQuoteDetail  {ex.Message}");
                return View(new GetSendQuoteDetailViewModel());
            }
        }

        #region Send Quote - this use current

        [HttpPost]
        public async Task<IActionResult> SendQuote(GetSendQuoteViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(model, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Project/SendQuote", requestBody, tokenValue);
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
                _logger.LogError($"Project - SendQuote  {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return Json(response);
            }
        }

        #endregion

        /// <summary>
        /// Retrieves a list of bid items based on the specified bid class ID and returns it as a JSON result.
        /// </summary>
        /// <param name="bidClassId">The ID of the bid class for which to retrieve the list of bid items.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects if the request is successful.
        /// <br>If an exception occurs, the JSON response is returned with the exception details included.
        /// <br> If an error occurs during the process, the exception details are logged, and the JSON response is returned.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the "BidItem/FillBidItemsByBidClassId" endpoint with the provided bid class ID.
        /// The result is deserialized into a list of <see cref="SelectListItem"/> objects, which is then returned as a JSON result.
        /// </remarks>
        public async Task<IActionResult> FillBidItemDdl(Guid bidClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BidItem/FillBidItemsByBidClassId?bidClassId=" + bidClassId, tokenValue);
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
                _logger.LogError($"Project - FillBidItemDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a job bid based on the provided jobBidId.
        /// </summary>
        /// <param name="jobBidId">The ID of the job bid to be deleted.</param>
        /// <returns>
        /// Returns a JSON result indicating the outcome of the delete operation.
        /// <br>If an error occurs during the delete operation, the exception details are logged and the JSON response is returned with an error code and message.
        /// </returns>
        public async Task<IActionResult> DeleteJobBid(string jobBidId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("Project/DeleteJobBid?jobBidId=" + jobBidId, tokenValue);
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

                _logger.LogError($"Project - DeleteJobBid  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the raw unit cost based on provided by specific item code and vendor and unit of measure.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor.</param>
        /// <param name="itemCodeId">The ID of the item code.</param>
        /// <param name="vendorUOMId">The ID of the unit of measure used by the vendor.</param>
        /// <returns>
        /// Returns a JSON object containing the raw unit cost data.
        /// <br>If an error occurs, the response includes an error code and message, and the exception details are logged.
        /// </returns>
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
                    //decimal itemDetailViewModel = JsonConvert.DeserializeObject<decimal>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"Project - GetRawUnitCost  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays details for adding or editing project equipment assets.
        /// </summary>
        /// <param name="id">The ID of the equipment asset to be edited or added.</param>
        /// <param name="projectId">The ID of the project to which the asset belongs.</param>
        /// <param name="tabType">The type of tab or section in the UI where the asset details are displayed.</param>
        /// <param name="templateProjectId">The ID of the project template.</param>
        /// <returns>
        /// Returns a partial view containing the details of the project equipment asset for editing or adding.
        /// <br>If an error occurs, the exception details are logged and an empty view model is returned.
        /// </returns>
        public async Task<IActionResult> AddEditProjectEquipmentAssets(Guid id, Guid projectId, string tabType, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditAsset?projectId=" + projectId + "&detailTableId=" + id + "&tabType=" + tabType + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectAssetDetailViewModel projectAssetDetailViewModel = JsonConvert.DeserializeObject<ProjectAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditProjectEquipmentAssets", projectAssetDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditProjectEquipmentAssets  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditProjectEquipmentAssets", new ProjectAssetDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays details for adding or editing project fleet assets.
        /// </summary>
        /// <param name="id">The ID of the fleet asset to be edited or added.</param>
        /// <param name="projectId">The ID of the project to which the fleet asset belongs.</param>
        /// <param name="tabType">The type of tab or section in the UI where the fleet asset details are displayed.</param>
        /// <param name="templateProjectId">The ID of the project template.</param>
        /// <returns>
        /// Returns a partial view containing the details of the project fleet asset for editing or adding.
        /// <br>If an error occurs, the exception details are logged and an empty view model is returned.
        /// </returns>
        public async Task<IActionResult> AddEditFleetAssets(Guid id, Guid projectId, string tabType, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditAsset?projectId=" + projectId + "&detailTableId=" + id + "&tabType=" + tabType + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectAssetDetailViewModel projectAssetDetailViewModel = JsonConvert.DeserializeObject<ProjectAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditProjectFleetAssets", projectAssetDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditFleetAssets  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditProjectFleetAssets", new ProjectAssetDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays details for adding or editing project haul assets.
        /// </summary>
        /// <param name="id">The ID of the haul asset to be edited or added.</param>
        /// <param name="projectId">The ID of the project to which the haul asset belongs.</param>
        /// <param name="tabType">The type of tab or section in the UI where the haul asset details are displayed.</param>
        /// <param name="templateProjectId">The ID of the project template.</param>
        /// <returns>
        /// Returns a partial view containing the details of the project haul asset for editing or adding.
        /// <br>If an error occurs, the exception details are logged and an empty view model is returned.
        /// </returns>
        public async Task<IActionResult> AddEditHaulAssets(Guid id, Guid projectId, string tabType, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditAsset?projectId=" + projectId + "&detailTableId=" + id + "&tabType=" + tabType + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectAssetDetailViewModel projectAssetDetailViewModel = JsonConvert.DeserializeObject<ProjectAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditProjectHaulAssets", projectAssetDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditHaulAssets  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditProjectHaulAssets", new ProjectAssetDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays details for adding or editing project service assets.
        /// </summary>
        /// <param name="id">The ID of the service asset to be edited or added.</param>
        /// <param name="projectId">The ID of the project to which the service asset belongs.</param>
        /// <param name="tabType">The type of tab or section in the UI where the service asset details are displayed.</param>
        /// <param name="templateProjectId">The ID of the project template.</param>
        /// <returns>
        /// Returns a partial view containing the details of the project service asset for editing or adding.
        /// <br>If an error occurs, the exception details are logged and an empty view model is returned.
        /// </returns>
        public async Task<IActionResult> AddEditServiceAssets(Guid id, Guid projectId, string tabType, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditAsset?projectId=" + projectId + "&detailTableId=" + id + "&tabType=" + tabType + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectAssetDetailViewModel projectAssetDetailViewModel = JsonConvert.DeserializeObject<ProjectAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditProjectServiceAssets", projectAssetDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditServiceAssets  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditProjectServiceAssets", new ProjectAssetDetailViewModel());
        }

        /// <summary>
        /// Retrieves and displays details for adding or editing project material assets.
        /// </summary>
        /// <param name="id">The ID of the material asset to be edited or added.</param>
        /// <param name="projectId">The ID of the project to which the material asset belongs.</param>
        /// <param name="tabType">The type of tab or section in the UI where the material asset details are displayed.</param>
        /// <param name="templateProjectId">The ID of the project template.</param>
        /// <returns>
        /// Returns a partial view containing the details of the project material asset for editing or adding.
        /// <br>If an error occurs, the exception details are logged and an empty view model is returned.
        /// </returns>
        public async Task<IActionResult> AddEditMaterialAssets(Guid id, Guid projectId, string tabType, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/AddEditAsset?projectId=" + projectId + "&detailTableId=" + id + "&tabType=" + tabType + "&templateProjectId=" + templateProjectId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectAssetDetailViewModel projectAssetDetailViewModel = JsonConvert.DeserializeObject<ProjectAssetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditProjectMaterialAssets", projectAssetDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - AddEditMaterialAssets  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditProjectMaterialAssets", new ProjectAssetDetailViewModel());
        }

        /// <summary>
        /// Retrieves the raw unit cost for a specific asset based on the assigned asset ID and customer ID.
        /// </summary>
        /// <param name="assignAssetId">The ID of the assigned asset.</param>
        /// <param name="customerId">The ID of the customer.</param>
        /// <returns>
        /// Returns a JSON object containing the raw unit cost details for the asset.
        /// <br>If an error occurs, the exception details are logged, and an error message is returned.
        /// </returns>
        public async Task<IActionResult> GetRawUnitCostForAsset(Guid assignAssetId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetRawUnitCostForAsset?assignAssetId=" + assignAssetId + "&customerId=" + customerId, tokenValue);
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
                _logger.LogError($"Project - GetRawUnitCostForAsset  {ex}");
                return Json(response);
            }

        }


        /// <summary>
        /// Retrieves the unit price for a specific asset in a project, considering additional markup and unit of measure.
        /// </summary>
        /// <param name="projectId">The ID of the project.</param>
        /// <param name="assignAssetId">The ID of the assigned asset.</param>
        /// <param name="customerUOMId">The unit of measure ID for the customer.</param>
        /// <param name="extraMarkup">The additional markup to apply to the unit price.</param>
        /// <returns>
        /// Returns a JSON object containing the unit price details for the asset.
        /// <br>If an error occurs, the exception details are logged, and an error message is returned.
        /// </returns>
        public async Task<IActionResult> GetUnitPriceForAsset(Guid projectId, Guid assignAssetId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetUnitPriceForAsset?projectId=" + projectId + "&assignAssetId=" + assignAssetId + "&customerUOMId=" + customerUOMId + "&extraMarkup=" + extraMarkup, tokenValue);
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

                _logger.LogError($"Project - GetUnitPriceForAsset  {ex}");
                return Json(response);
            }
        }


        //public IActionResult GetCustomerData(long custId, Guid leaseLocId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        response = await _apiHelper.GetAsync("Project/GetCustomerData?customerId=" + custId + "&leaseLocationId=" + leaseLocId, tokenValue);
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

        //        _logger.LogError($"Project - GetCustomerData  {ex.Message}");
        //        return Json(response);
        //    }
        //}

        /// <summary>
        /// Retrieves customer data based on provided customer and location identifiers.
        /// </summary>
        /// <param name="custId">The ID of the customer.</param>
        /// <param name="jobClassTypeId">The ID of the job class type.</param>
        /// <param name="leaseLocId">The ID of the lease location.</param>
        /// <param name="branchLocationId">The ID of the branch location.</param>
        /// <returns>
        /// Returns a JSON object containing the customer data.
        /// <br>If an error occurs, the exception details are logged, and an error message is returned.
        /// </returns>
        public async Task<IActionResult> GetCustomerData(long custId, Guid jobClassTypeId, Guid leaseLocId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetCustomerData?customerId=" + custId + "&jobClassTypeId=" + jobClassTypeId + "&leaseLocationId=" + leaseLocId + "&branchLocationId=" + branchLocationId, tokenValue);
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

                _logger.LogError($"Project - GetCustomerData  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves employee title, unit, and price details based on the specified per diem ID.
        /// </summary>
        /// <param name="perDiemId">The ID of the per diem setting.</param>
        /// <returns>
        /// Returns a JSON object containing the employee title, unit, and price details.
        /// <br>If an error occurs, the exception details are logged, and an internal server error message is returned.
        /// </returns>
        public async Task<IActionResult> GetEmployeeTitleUnitAndPrice(Guid perDiemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetEmployeeTitleUnitAndPrice?perDiemId=" + perDiemId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    response.Data = JsonConvert.DeserializeObject<PerDiemSettingViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"Project - GetEmployeeTitleUnitAndPrice  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves the unit of measure (UOM) for a customer based on the specified customer ID and item code ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer.</param>
        /// <param name="itemCodeId">The ID of the item code.</param>
        /// <returns>
        /// Returns a JSON object containing the unit of measure details for the customer.
        /// <br>If an error occurs, the exception details are logged and the response is returned with an error code.
        /// </returns>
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
                _logger.LogError($"Project - GetCustomerUOM  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the unit of measure (UOM) for an employee based on the specified customer ID, item code ID, and project ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer.</param>
        /// <param name="itemCodeId">The ID of the item code.</param>
        /// <param name="projectId">The ID of the project.</param>
        /// <returns>
        /// Returns a JSON object containing the unit of measure details for the employee.
        /// <br>If the API call does not return data, the response is returned as-is.
        /// <br>If an error occurs, the exception details are logged and the response is returned with an error code.
        /// </returns>
        public async Task<IActionResult> GetCustomerUOMForEmployee(long customerId, Guid itemCodeId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetCustomerUOMForEmployee?customerId=" + customerId + "&itemCodeId=" + itemCodeId + "&projectId=" + projectId, tokenValue);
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
                _logger.LogError($"Project - GetCustomerUOM  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of a specific history record based on the provided history ID.
        /// </summary>
        /// <param name="id">The ID of the history record to retrieve.</param>
        /// <returns>
        /// Returns a partial view with the history details.
        /// <br>If the API call returns successfully with data, the partial view is populated with the retrieved history details.
        /// <br>If the API call fails or no data is returned, the partial view is populated with an empty history details model.
        /// <br>If an exception occurs during processing, an empty history details model is returned and the exception is logged.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> ViewHistoryDetail(Guid id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/ViewHistoryDetail?historyId=" + id, tokenValue);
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
                _logger.LogError($"Project - ViewHistoryDetail  {ex}");
                return PartialView("_HistoryDetails", new HistoryDetailListViewModel());
            }
        }

        /// <summary>
        /// Retrieves and prepares the grid view column configuration for the Project Billing page.
        /// </summary>
        /// <returns>
        /// Returns a view for the Project Billing page.
        /// <br>The view is populated with the column configuration retrieved from the API if the call is successful and data is available.
        /// <br>If the API call fails or no data is returned, the column configuration is set to null.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Project Billing" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Project Billing")]
        public async Task<IActionResult> ProjectBilling()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ProjectBillingGrid", tokenValue);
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
        /// Saves the dynamic grid column configuration for the Project Billing grid.
        /// </summary>
        /// <param name="columnList">The list of grid columns to be saved.</param>
        /// <returns>
        /// Returns a JSON response indicating the result of the save operation.
        /// <br>If the column list is empty, the response data is set to 0.
        /// <br>If the save operation is successful, the response is returned with the success code.
        /// <br>If the save operation fails, the response is returned with the error code.
        /// <br>If an exception occurs, the response contains error details and the exception is logged.
        /// </returns>
        public async Task<IActionResult> SaveGridColumnProjectBillingDynamic(List<GridColumn> columnList)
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
                agc.GridName = "ProjectBillingGrid";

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
                _logger.LogError($"Project - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the Project Billing grid.
        /// </summary>
        /// <returns>
        /// Returns a JSON response containing the grid column configuration.
        /// <br>If the operation is successful and data is available, the response includes the grid column data.
        /// <br>If the operation fails or no data is found, the response still contains relevant details.
        /// <br>If an exception occurs, the response contains error details and the exception is logged.
        /// </returns>
        public async Task<IActionResult> GetGridColumnProjectBillingDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ProjectBillingGrid", tokenValue);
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
                _logger.LogError($"Project - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the project billing data based on the specified search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request containing parameters for paging, sorting, and filtering.</param>
        /// <param name="SearchText">The text to filter the project billing data.</param>
        /// <returns>
        /// Returns a JSON response containing the project billing data.
        /// <br>If the operation is successful, the response includes the data and total count of records.
        /// <br>If the operation fails, the response returns `false`.
        /// <br>If an exception occurs, the response includes error details and the exception is logged.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetProjectBilling([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Project/GetProjectBilling", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectBillingViewModellData objDataResponse = JsonConvert.DeserializeObject<ProjectBillingViewModellData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Project - GetProjectBilling  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the list of tickets associated with the specified project ID.
        /// </summary>
        /// <param name="id">The ID of the project for which to retrieve tickets.</param>
        /// <returns>
        /// Returns a partial view containing the ticket details.
        /// <br>If the operation is successful, the view is populated with the list of tickets.
        /// <br>If no tickets are found or an error occurs, the view is populated with an empty list of tickets.
        /// <br>If an exception occurs, the exception details are logged, and the view is populated with an empty list of tickets.
        /// </returns>
        public async Task<IActionResult> GetTickets(Guid id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Project/GetTickets?projectId=" + id, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<TicketListVideModel> ticketListVideModels = JsonConvert.DeserializeObject<List<TicketListVideModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return PartialView("_TicketDetail", ticketListVideModels);
                }
                else
                {
                    return PartialView("_TicketDetail", new List<TicketListVideModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - GetTickets  {ex.Message}");
                return PartialView("_TicketDetail", new List<TicketListVideModel>());
            }

        }

        /// <summary>
        /// Retrieves the details for adding a new customer and returns a partial view for the customer addition form.
        /// </summary>
        /// <returns>
        /// Returns a partial view containing the customer addition form.
        /// <br>If the operation is successful, the view is populated with the customer details.
        /// <br>If no details are retrieved or an error occurs, the view is populated with an empty customer view model.
        /// <br>If an exception occurs, the exception details are logged, and the view is populated with an empty customer view model.
        /// </returns>
        public async Task<IActionResult> AddCustomer()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Customer/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerViewModel customerForemanViewModel = JsonConvert.DeserializeObject<CustomerViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    FillCustomerSalesTaxTypeList();
                    return PartialView("_AddCustomer", customerForemanViewModel);

                }
                else
                {
                    return PartialView("_AddCustomer", new CustomerViewModel());

                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - AddCustomer  {ex.Message}");
                return PartialView("_AddCustomer", new CustomerViewModel());

            }
        }

        /// <summary>
        /// Retrieves the details for adding a new customer representative and returns a partial view for the customer representative addition form.
        /// </summary>
        /// <param name="customerId">The optional ID of the customer to associate with the representative.</param>
        /// <returns>
        /// Returns a partial view containing the customer representative addition form.
        /// <br>If the operation is successful, the view is populated with the customer representative details and optionally associated with the provided customer ID.
        /// <br>If no details are retrieved or an error occurs, the view is populated with an empty customer representative view model.
        /// <br>If an exception occurs, the exception details are logged, and the view is populated with an empty customer representative view model.
        /// </returns>
        public async Task<IActionResult> AddCustomerRepresentative(long? customerId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerForeman/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerForemanViewModel customerForemanViewModel = JsonConvert.DeserializeObject<CustomerForemanViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    customerForemanViewModel.CustomerId = customerId.HasValue ? customerId.Value : 0;
                    return PartialView("_AddCustomerForeman", customerForemanViewModel);

                }
                else
                {
                    return PartialView("_AddCustomerForeman", new CustomerForemanViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Project - AddCustomerRepresentative  {ex}");
                return PartialView("_AddCustomerForeman", new CustomerForemanViewModel());
            }
        }

        /// <summary>
        /// Populates the ViewBag with a list of customer sales tax types for use in dropdowns or other UI elements.
        /// </summary>
        /// <remarks>
        /// This method retrieves a list of customer sales tax types from the `CustomerSalesTaxTypeEnum` enumeration
        /// and assigns it to the `ViewBag.CustomerSalesTaxTypeList` property for use in the view.
        /// </remarks>
        public void FillCustomerSalesTaxTypeList()
        {
            List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
            ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
        }

        /// <summary>
        /// Saves the customer information based on the provided <see cref="CustomerViewModel"/>.
        /// </summary>
        /// <param name="request">The customer information to be saved.</param>
        /// <returns>
        /// A JSON result containing the outcome of the save operation. 
        /// If successful, the response will indicate the success status. 
        /// If not successful, the response will include relevant error information.
        /// <br>If an error occurs during the process, the exception message will be logged and returned in the JSON response.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <see cref="CustomerViewModel"/> into JSON and sends it to the API endpoint 
        /// for saving customer details. The response from the API is returned as JSON. 
        /// </remarks>
        public async Task<IActionResult> SaveCutomer(CustomerViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Project/SaveCust", requestBody, tokenValue);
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

                _logger.LogError($"Project - SaveCutomer  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the customer representative information based on the provided <see cref="CustomerViewModel"/>.
        /// </summary>
        /// <param name="request">The customer representative information to be saved.</param>
        /// <returns>
        /// A JSON result containing the outcome of the save operation. 
        /// If successful, the response will indicate the success status. 
        /// If not successful, the response will include relevant error information.
        /// <br>If an error occurs during the process, the exception message will be logged and returned in the JSON response.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <see cref="CustomerViewModel"/> into JSON and sends it to the API endpoint 
        /// for saving customer representative details. The response from the API is returned as JSON.
        /// </remarks>
        public async Task<IActionResult> SaveCutomerRep(CustomerViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Project/SaveCustomerRepresentative", requestBody, tokenValue);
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

                _logger.LogError($"Project SaveCutomerRep - Add  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of project names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of project names as <see cref="SelectListItem"/> objects.
        /// If the retrieval is successful, the response will include the list of project names.
        /// If there is an error, the response will include relevant error information.
        /// <br>If an error occurs during the process, the exception message will be logged and returned in the JSON response.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint to get a list of project names used for filtering.
        /// The response from the API is deserialized into a list of <see cref="SelectListItem"/> and returned as JSON.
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
                _logger.LogError($"Project - ProjectNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of project customer names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of project customer names as <see cref="SelectListItem"/> objects.
        /// If the retrieval is successful, the response will include the list of project customer names.
        /// If there is an error, the response will include relevant error information.
        /// <br>If an error occurs during the process, the exception message will be logged and returned in the JSON response.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint to get a list of project customer names used for filtering.
        /// The response from the API is deserialized into a list of <see cref="SelectListItem"/> and returned as JSON.
        /// </remarks>
        public async Task<IActionResult> ProjectCustomerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectCustomerNameFilter", tokenValue);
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
                _logger.LogError($"Project - ProjectCustomerNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of project contact names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of project contact names as <see cref="SelectListItem"/> objects.
        /// If the retrieval is successful, the response will include the list of project contact names.
        /// If there is an error, the response will include relevant error information.
        /// <br>If an error occurs during the process, the exception message will be logged and returned in the JSON response.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint to get a list of project contact names used for filtering.
        /// The response from the API is deserialized into a list of <see cref="SelectListItem"/> and returned as JSON.
        /// </remarks>
        public async Task<IActionResult> ProjectContactNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectContactNameFilter", tokenValue);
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
                _logger.LogError($"Project - ProjectContactNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of project quote names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of project quote names as <see cref="SelectListItem"/> objects.
        /// If the retrieval is successful, the response will include the list of project quote names.
        /// If there is an error, the response will include relevant error information.
        /// <br>If an error occurs during the process, the exception message will be logged and returned in the JSON response.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint to get a list of project quote names used for filtering.
        /// The response from the API is deserialized into a list of <see cref="SelectListItem"/> and returned as JSON.
        /// </remarks>
        public async Task<IActionResult> ProjectQuoteNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectQuoteNameFilter", tokenValue);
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
                _logger.LogError($"Project - ProjectQuoteNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a predefined list of invoice types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of invoice types as <see cref="SelectListItem"/> objects.
        /// The list includes "Bid Class" and "Bid Item" as selectable options.
        /// <br>If an error occurs during the process, the exception message will be logged and returned in the JSON response.
        /// </returns>
        /// <remarks>
        /// This method provides a static list of invoice types for use in filtering. The list is hardcoded and does not involve an API call.
        /// The response is a JSON representation of the predefined list of <see cref="SelectListItem"/> objects.
        /// </remarks>
        public IActionResult InvoiceTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> data = new List<SelectListItem>
                           {
                               new SelectListItem{ Text="Bid Class" },
                               new SelectListItem{ Text="Bid Item" }
                           };
                return Json(data);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Project - InvoiceTypeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customer names associated with project quotes for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of customer names as <see cref="SelectListItem"/> objects.
        /// If the response is successful and data is available, it will be returned in the JSON format.
        /// <br>If an error occurs during the process, the exception message will be logged and returned in the JSON response.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve a list of customer names associated with project quotes.
        /// The response is a JSON representation of the list of <see cref="SelectListItem"/> objects.
        /// </remarks>
        public async Task<IActionResult> ProjectQuoteCustomerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectQuoteCustomerNameFilter", tokenValue);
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
                _logger.LogError($"Project - ProjectQuoteCustomerNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of contact names associated with project quotes for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of contact names as <see cref="SelectListItem"/> objects.
        /// If the response is successful and data is available, it will be returned in the JSON format.
        /// <br>If an error occurs during the process, the exception message will be logged and returned in the JSON response.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve a list of contact names associated with project quotes.
        /// The response is a JSON representation of the list of <see cref="SelectListItem"/> objects.
        /// </remarks>
        public async Task<IActionResult> ProjectQuoteContactNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectQuoteContactNameFilter", tokenValue);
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
                _logger.LogError($"Project - ProjectQuoteContactNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of project types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of project types as <see cref="SelectListItem"/> objects.
        /// If the response is successful and data is available, it will be returned in the JSON format.
        /// <br>If an error occurs during the process, the exception message will be logged and returned in the JSON response.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve a list of project types.
        /// The response is a JSON representation of the list of <see cref="SelectListItem"/> objects.
        /// </remarks>
        public async Task<IActionResult> ProjectTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ProjectTypeFilter", tokenValue);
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
                _logger.LogError($"Project - ProjectTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the bid tickets billed out for a specified project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which bid tickets are to be retrieved.</param>
        /// <returns>
        /// The view for displaying bid tickets billed out, including project and invoice totals.
        /// <br>The view will be populated with dynamic grid columns for review and invoiced tickets, if available.
        /// <br>If an error occurs or data is not found, default values will be set and returned in the view.
        /// </returns>
        /// <remarks>
        /// This method makes API calls to retrieve bid tickets billed out amount and dynamic grid column settings.
        /// The project ID is used to fetch the relevant data. The response includes project totals, invoice totals, and remaining amounts.
        /// If column settings are not available, default values are used.
        /// <br>If an exception occurs during the process, the exception message is logged.
        /// </remarks>
        public async Task<IActionResult> BidTicketsBilledOut(Guid projectId)
        {
            ViewBag.ProjectId = projectId;
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            response = await _apiHelper.GetAsync("Project/GetBidTicketsBilledOutAmount?projectId=" + projectId, tokenValue);

            var colresponse = await _apiHelper.GetAsync("Common/GetMultiGridViewColumnDynamic?gridNames=ProjectBillingReviewTickets,ProjectBillingInvoicedTickets", tokenValue);
            if (colresponse.Code == (int)HttpStatusCode.OK && colresponse.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(colresponse.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                var projectBillingReviewTickets = gcdv.Where(p => p.GridName == "ProjectBillingReviewTickets").ToList();
                var projectBillingInvoicedTickets = gcdv.Where(p => p.GridName == "ProjectBillingInvoicedTickets").ToList();
                ViewBag.ColumnReviewTickets = projectBillingReviewTickets;
                ViewBag.ColumnInvoicedTickets = projectBillingInvoicedTickets;
            }
            else
            {
                ViewBag.ColumnReviewTickets = null;
                ViewBag.ColumnInvoicedTickets = null;
            }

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
        /// Retrieves bid tickets that have been billed out for a specific project and returns the data in a format suitable for data binding.
        /// </summary>
        /// <param name="request">The data source request containing paging, sorting, and filtering information.</param>
        /// <param name="projectId">The ID of the project for which bid tickets are being retrieved.</param>
        /// <param name="SearchText">An optional search text used to filter the bid tickets.</param>
        /// <returns>
        /// Returns a JSON result containing the bid tickets data along with pagination information.
        /// <br>If the operation is successful, it also sets temporary data for project amount, invoice total, and remaining amount in TempData.
        /// <br>If the operation fails or no data is retrieved, sets default values for the temporary data and returns a JSON result indicating failure.
        /// <br>If an exception occurs, logs the exception details and returns a JSON result with the error information.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetBidTicketsBilledOut([DataSourceRequest] DataSourceRequest request, Guid projectId, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    Id = projectId,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("Project/GetBidTicketsBilledOut", requestBody, tokenValue);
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

                _logger.LogError($"Project - GetBidTicketsBilledOut  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves invoiced tickets for a specific project and returns the data in a format suitable for data binding.
        /// </summary>
        /// <param name="request">The data source request containing paging, sorting, and filtering information.</param>
        /// <param name="projectId">The ID of the project for which invoiced tickets are being retrieved.</param>
        /// <param name="SearchText">An optional search text used to filter the invoiced tickets.</param>
        /// <returns>
        /// Returns a JSON result containing the invoiced tickets data along with pagination information.
        /// <br>If the operation is successful, it returns a JSON result with the invoiced tickets data.
        /// <br>If the operation fails or no data is retrieved, returns a JSON result indicating failure.
        /// <br>If an exception occurs, logs the exception details and returns a JSON result with the error information.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetInvoicedTickets([DataSourceRequest] DataSourceRequest request, Guid projectId, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    Id = projectId,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("Project/GetInvoicedTickets", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BidTicketsBilledOutViewModellData objDataResponse = JsonConvert.DeserializeObject<BidTicketsBilledOutViewModellData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
                    //TempData["ProjectAmoount"] = objDataResponse.ProjectTotal;
                    //TempData["InvoiceTotal"] = objDataResponse.InvoiceTotal;
                    //TempData["RemainigAmount"] = objDataResponse.ProjectTotal - objDataResponse.InvoiceTotal;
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

                _logger.LogError($"Project - GetInvoicedTickets  {ex.Message}");
                return Json(response);
            }
        }

        public byte[] FileContents { get; set; }

        public async Task<ActionResult> ExportBidQuotesAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText)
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

            response = await _apiHelper.PostAsync("Project/GetProjects", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                ProjectListViewModelData objDataResponse = JsonConvert.DeserializeObject<ProjectListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Project Quote Name", typeof(string));
                dataTable.Columns.Add("Customer", typeof(string));
                dataTable.Columns.Add("Total Cost ($)", typeof(string));
                dataTable.Columns.Add("Total Quote ($)", typeof(string));
                dataTable.Columns.Add("Created Date", typeof(string));
                dataTable.Columns.Add("Project Type", typeof(string));
                dataTable.Columns.Add("Status", typeof(string));
                dataTable.Columns.Add("Contact Name", typeof(string));
                dataTable.Columns.Add("Customer Received Date", typeof(string));
                dataTable.Columns.Add("Customer Approval", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[10];
                    values[0] = item.ProjectOrQuoteName;
                    values[1] = item.CustomerName;
                    values[2] = item.TotalCost;
                    values[3] = item.TotalQuote;
                    values[4] = item.CreatedDate.ToString("MM-dd-yyyy");
                    values[5] = item.ProjectType;
                    values[6] = item.ApprovedStatusText;
                    values[7] = item.ContactPersonName;
                    values[8] = item.CustomerReceivedDate == null ? string.Empty : item.CustomerReceivedDate.Value.Date.ToString("MM-dd-yyyy");
                    values[9] = item.CustomerApprovedStatusText;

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
                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BidQuotes.xlsx");
            }
            else
            {
                return null;
            }
        }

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

            response = await _apiHelper.PostAsync("Project/GetActiveProjects", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                ProjectListViewModelData objDataResponse = JsonConvert.DeserializeObject<ProjectListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Project Name", typeof(string));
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
                    var values = new object[11];
                    values[0] = item.ProjectOrQuoteName;
                    values[1] = item.CustomerName;
                    values[2] = item.TotalCost;
                    values[3] = item.TotalQuote;
                    values[4] = item.CreatedDate.ToString("MM-dd-yyyy");
                    values[5] = item.ProjectType;
                    values[6] = item.InvoiceType;
                    values[7] = item.ApprovedStatusText;
                    values[8] = item.ContactPersonName;
                    values[9] = item.CustomerReceivedDate?.ToString("MM-dd-yyyy");
                    values[10] = item.CustomerApprovedStatusText;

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
                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Projects.xlsx");
            }
            else
            {
                return null;
            }
        }
        public async Task<ActionResult> ExportProjBillAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText)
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

            response = await _apiHelper.PostAsync("Project/GetProjectBilling", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                ProjectBillingViewModellData objDataResponse = JsonConvert.DeserializeObject<ProjectBillingViewModellData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Project Name", typeof(string));
                dataTable.Columns.Add("Tickets", typeof(string));
                dataTable.Columns.Add("Total ($)", typeof(string));
                dataTable.Columns.Add("Current Total ($)", typeof(string));
                dataTable.Columns.Add("Total Invoice ($)", typeof(string));
                dataTable.Columns.Add("Cost ($)", typeof(string));
                dataTable.Columns.Add("Current Cost($)", typeof(string));
                dataTable.Columns.Add("Profit Margin (%)", typeof(string));
                dataTable.Columns.Add("Current Profit Margin (%)", typeof(string));
                dataTable.Columns.Add("Remaining Total ($)", typeof(string));
                dataTable.Columns.Add("Remaining Cost ($)", typeof(string));
                dataTable.Columns.Add("Remaining ($)", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[12];
                    values[0] = item.ProjectName;
                    values[1] = item.Tickets;
                    values[2] = item.ProjectTotal;
                    values[3] = item.CurrentProjectTotal;
                    values[4] = item.TotalBilledOut;
                    values[5] = item.ProjectCost;
                    values[6] = item.CurrentProjectCost;
                    values[7] = item.Profitmargin;
                    values[8] = item.CurrentProfitMargin;
                    values[9] = item.RemainingTotal;
                    values[10] = item.RemainingCost;
                    values[11] = item.RemainingBillOut;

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
                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ProjectsBilling.xlsx");
            }
            else
            {
                return null;
            }
        }

    }
}
