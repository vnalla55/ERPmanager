using ClosedXML.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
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
    public class JobClassTypesController : Controller
    {
        private readonly ILogger<JobClassTypesController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public JobClassTypesController(ILogger<JobClassTypesController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the main page for the Job Class Types grid view with dynamic column configuration.
        /// </summary>
        /// <returns>
        /// Returns a view with a list of dynamic columns configured for the Job Class Types grid.
        /// The list of columns is retrieved from the API and set in the <see cref="ViewBag.CloumnList"/>.
        /// If the retrieval fails or the response is null, <see cref="ViewBag.CloumnList"/> is set to null.
        /// </returns>
        /// <exception cref="Exception">
        /// This method does not explicitly handle exceptions. Any exceptions are logged in the application.
        /// </exception>
        [ValidateUserPermission("View")]
        [Route("JobTypes/Index")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=JobClassTypes", tokenValue);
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
        /// Saves the dynamic grid column configuration for the Job Class Types grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> representing the columns to be saved.</param>
        /// <returns>
        /// Returns a JSON result indicating the success or failure of the operation. 
        /// If <paramref name="columnList"/> is empty, the response data is set to 0. 
        /// If the API call is successful, the response from the API is returned as JSON.
        /// In case of an error, the method logs the exception and returns the response as JSON with an error code.
        /// </returns>
        /// <exception cref="Exception">
        /// This method does not explicitly handle exceptions. Any exceptions are logged in the application.
        /// </exception>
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
                agc.GridName = "JobClassTypes";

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
                _logger.LogError($"JobClassTypes - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the Job Class Types grid.
        /// </summary>
        /// <returns>
        /// Returns a JSON result containing the grid column configuration retrieved from the API.
        /// If the API call is successful and returns data, it will be included in the response. 
        /// In case of an error or if the data is not available, the method will return the response as JSON.
        /// If an exception occurs, it will be logged, and the response will be returned as JSON with an error code.
        /// </returns>
        /// <exception cref="Exception">
        /// This method does not explicitly handle exceptions. Any exceptions are logged in the application.
        /// </exception>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=JobClassTypes", tokenValue);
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
                _logger.LogError($"JobClassTypes - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of job class types with optional search text and paging support.
        /// </summary>
        /// <param name="request">The data source request model used for pagination and sorting.</param>
        /// <param name="SearchText">The text to search for within job class types. If not provided or empty, no search filter is applied.</param>
        /// <returns>
        /// Returns a JSON result containing a DataSourceResult with job class type data and total count if the API call is successful.
        /// If the API response is not successful or if no data is found, it returns a JSON result indicating failure.
        /// If an exception occurs, it is logged, and a JSON result with an internal server error code is returned.
        /// </returns>
        /// <exception cref="Exception">
        /// This method does not explicitly handle exceptions. Any exceptions are logged in the application.
        /// </exception>
        [HttpPost]
        public async Task<IActionResult> GetAllJobClassTypes([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("JobClassType/GetAllJobClassType", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobClassTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<JobClassTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"JobClassTypes - GetAllJobClassTypes  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the view for adding a new job class type.
        /// </summary>
        /// <returns>
        /// Returns a view containing a JobClassTypeViewModel if the API call is successful and data is available.
        /// If the API response is not successful or if no data is found, it returns a view with a new instance of JobClassTypeViewModel.
        /// The ViewBag property `TaxApplicable` is set with the results of the `FillTaxApplicable` method.
        /// The ViewBag property `IsViewOnly` is set to `false` in case of an unsuccessful API call or when no data is found.
        /// </returns>
        /// <exception cref="Exception">
        /// This method does not explicitly handle exceptions. Any exceptions are logged in the application.
        /// </exception>
        [ValidateUserPermission("Add")]
        [Route("JobTypes/Add")]
        public async Task<IActionResult> AddJobClassTypes()
        {
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            response = await _apiHelper.GetAsync("JobClassType/Add", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                JobClassTypeViewModel jobClassTypeViewModel = JsonConvert.DeserializeObject<JobClassTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                ViewBag.TaxApplicable = FillTaxApplicable();
                return View(jobClassTypeViewModel);
            }
            else
            {
                ViewBag.IsViewOnly = false;
                return View(new JobClassTypeViewModel());
            }

        }

        /// <summary>
        /// Saves or updates a job class type based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing job class type information to be saved or updated.</param>
        /// <returns>
        /// Returns a JSON response indicating the result of the save or update operation.
        /// The response is based on the API call's success or failure.
        /// If successful, the response contains the data from the API.
        /// In case of failure, the response will include error details.
        /// </returns>
        /// <exception cref="Exception">
        /// This method does not explicitly handle exceptions. Any exceptions are logged in the application.
        /// </exception>
        public async Task<IActionResult> SaveOrUpdate(JobClassTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("JobClassType/Save", requestBody, tokenValue);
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

                _logger.LogError($"JobClassTypes - SaveOrUpdate  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of a specific job class type for editing based on the provided ID.
        /// </summary>
        /// <param name="jobClassId">The unique identifier of the job class type to be edited.</param>
        /// <returns>
        /// Returns a view for editing the job class type. 
        /// If the job class type is found and successfully retrieved, the view is populated with its details.
        /// If the job class type is not found or an error occurs, it returns null or an error response.
        /// </returns>
        /// <exception cref="Exception">
        /// This method does not explicitly handle exceptions. Any exceptions are logged in the application.
        /// </exception>
        [ValidateUserPermission("Update")]
        [Route("JobTypes/Edit/{id?}")]
        public async Task<IActionResult> Edit(Guid jobClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobClassType/Edit?jobClassTypeId=" + jobClassId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobClassTypeViewModel jobClassTypeViewModel = JsonConvert.DeserializeObject<JobClassTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.TaxApplicable = FillTaxApplicable();
                    return View("AddJobClassTypes", jobClassTypeViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobClassTypes - Edit  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes a job class type based on the provided ID.
        /// </summary>
        /// <param name="jobClassId">The unique identifier of the job class type to be deleted.</param>
        /// <returns>
        /// Returns a JSON response indicating the success or failure of the delete operation.
        /// If the delete operation is successful, the response will contain status information.
        /// If the delete operation fails or an error occurs, the response will reflect the failure or error details.
        /// </returns>
        /// <exception cref="Exception">
        /// This method does not explicitly handle exceptions. Any exceptions are logged in the application.
        /// </exception
        [ValidateUserPermission("Delete")]
        [Route("JobTypes/Delete/{id?}")]
        public async Task<IActionResult> DeleteJobClassTypes(Guid jobClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("JobClassType/Delete?jobClassTypeId=" + jobClassId, tokenValue);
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
        /// Retrieves and displays the details of a specific job class type based on the provided ID.
        /// </summary>
        /// <param name="jobClassId">The unique identifier of the job class type whose details are to be retrieved.</param>
        /// <returns>
        /// Returns a view with the details of the specified job class type.
        /// If the retrieval is successful, the view will be populated with the job class type details.
        /// If the retrieval fails or no data is found, the method returns null, and an appropriate error message is logged.
        /// </returns>
        /// <exception cref="Exception">
        /// This method does not explicitly handle exceptions. Any exceptions are logged in the application.
        /// </exception>
        [ValidateUserPermission("DetailView")]
        [Route("JobTypes/DetailView/{id?}")]
        public async Task<IActionResult> DetailView(string jobClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobClassType/Edit?jobClassTypeId=" + jobClassId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ViewBag.TaxApplicable = FillTaxApplicable();
                    JobClassTypeViewModel jobClassTypeViewModel = JsonConvert.DeserializeObject<JobClassTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(jobClassTypeViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobClassTypes - DetailView  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Generates a list of items for a dropdown that indicates whether tax is applicable.
        /// </summary>
        /// <returns>
        /// A list of <see cref="SelectListItem"/> objects representing the "Yes" and "No" options for tax applicability.
        /// </returns>
        /// <remarks>
        /// This method utilizes a helper method, <see cref="CommonMethods.YesNoDropDownList"/>, to obtain the dropdown items.
        /// </remarks>
        public List<SelectListItem> FillTaxApplicable()
        {
            List<SelectListItem> taxApplicable = CommonMethods.YesNoDropDownList();
            return taxApplicable;
        }

        /// <summary>
        /// Retrieves a list of items for a dropdown to indicate taxability options ("Yes" or "No").
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects for taxability filter options.
        /// </returns>
        /// <remarks>
        /// This method uses the <see cref="CommonMethods.YesNoDropDownList"/> method to generate the list of options.
        /// </remarks>
        [HttpGet]
        public IActionResult TaxableFilter()
        {
            List<SelectListItem> taxableFilterList = CommonMethods.YesNoDropDownList();
            return Json(taxableFilterList);
        }

        /// <summary>
        /// Retrieves a list of job class type names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects for job class type names.
        /// </returns>
        /// <remarks>
        /// This method sends an asynchronous GET request to the "JobClassType/JobClassTypeNameFilter" endpoint to retrieve the data.
        /// If the request is successful, it deserializes the response data into a list of <see cref="SelectListItem"/> objects.
        /// In case of an error, it returns an error response with an internal server error code.
        /// </remarks>
        public async Task<IActionResult> JobClassTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobClassType/JobClassTypeNameFilter", tokenValue);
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
                _logger.LogError($"JobClassTypes - JobClassTypeNameFilter  {ex.Message}");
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
                response = await _apiHelper.GetAsync("JobClassType/GetApproveBy", tokenValue);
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
                _logger.LogError($"JobClassType - ApproveByFilter  {ex.Message}");
                return Json(response);
            }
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
                response = await _apiHelper.PostAsync("JobClassType/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Job Types(s): {ApprovedName} status changed to Approved successfully.";

                        }
                        else
                        {
                            response.Message = $"Job Types(s): {ApprovedName} status changed to Rejected successfully.";

                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Job Types(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Job Types(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Job Types(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Job Types(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Job Types(s): {ApprovedName} status changed to Approved successfully.";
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

            response = await _apiHelper.PostAsync("JobClassType/GetAllJobClassType", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                JobClassTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<JobClassTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Job Type Name", typeof(string));
                dataTable.Columns.Add("Branches Name", typeof(string));
                dataTable.Columns.Add("Tax Applicable", typeof(string));
                dataTable.Columns.Add("Date Added", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[4];
                    values[0] = item.JobClassTypeName;
                    values[1] = item.BranchesName.Replace("@", "");
                    values[2] = item.TaxApplicable;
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
                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "JobTypes.xlsx");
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
                response = await _apiHelper.PostAsync("JobClassType/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"JobType - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> FillBillingTypeBasedOnBranch(List<long> branchIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                string requestBody = JsonConvert.SerializeObject(branchIds, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("JobClassType/FillBillingTypeBasedOnBranch", requestBody, tokenValue);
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
                _logger.LogError($"JobType - FillBillingTypeBasedOnBranch  {ex.Message}");
                return Json(response);
            }
        }
    }
}
