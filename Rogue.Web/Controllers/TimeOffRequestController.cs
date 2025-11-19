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
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class TimeOffRequestController : Controller
    {
        private readonly ILogger<TimeOffRequestController> _logger;
        private readonly IApiHelper _apiHelper;
        private readonly IClaimsHelper _claimsHelper;

        public TimeOffRequestController(ILogger<TimeOffRequestController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _apiHelper = apiHelper;
            _claimsHelper = claimsHelper;
        }

        /// <summary>
        /// Retrieves and displays the grid view columns for the "TimeOffRequest" grid.
        /// </summary>
        /// <returns>
        /// The view displaying the grid columns, which are dynamically retrieved based on the "TimeOffRequest" grid name.
        /// If no columns are found, the view is still returned with an empty column list.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=TimeOffRequest", tokenValue);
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
        /// Saves the grid column configuration for the "TimeOffRequest" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation. If no columns are provided, a response with a value of 0 is returned.
        /// <br/>If an exception occurs, it logs the error and returns an internal server error response.
        /// </returns>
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
                agc.GridName = "TimeOffRequest";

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
                _logger.LogError($"TimeOffRequest - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the "TimeOffRequest" grid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the grid column configuration if successful, or a response indicating failure if not.
        /// <br/>If an exception occurs, it logs the error and returns an internal server error response.
        /// </returns>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=TimeOffRequest", tokenValue);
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
                _logger.LogError($"TimeOffRequest - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of time off requests based on the provided search criteria and date range.
        /// </summary>
        /// <param name="request">The data source request containing paging and sorting information.</param>
        /// <param name="SearchText">The text to search for in the time off requests.</param>
        /// <param name="FromTime">The start date and time for filtering time off requests.</param>
        /// <param name="ToTime">The end date and time for filtering time off requests.</param>
        /// <returns>
        /// A JSON response containing the time off requests if successful, or false if no data is found.
        /// <br/>If an exception occurs, it logs the error and returns an internal server error response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetTimeOffRequests([DataSourceRequest] DataSourceRequest request, string SearchText, string FromTime, string ToTime)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    FromTime = FromTime,
                    ToTime = ToTime,
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("TimeOffRequest/GetTimeOffRequests", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TimeOffRequestListViewModelData objDataResponse = JsonConvert.DeserializeObject<TimeOffRequestListViewModelData>(response.Data.ToString());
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

                _logger.LogError($"TimeOffRequest - GetTimeOffRequests  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Handles the request to add a new time off request.
        /// The method retrieves the necessary data, initializes the model, and prepares the view for adding a new time off request.
        /// Exceptions that occur during the process are logged, and the response is returned.
        /// </summary>
        /// <returns>
        /// The view to add a new time off request, populated with default data.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddTimeOffRequest()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TimeOffRequest/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TimeOffRequestViewModel timeOffRequestViewModel = JsonConvert.DeserializeObject<TimeOffRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Save";
                    timeOffRequestViewModel.StartDate = DateTime.Now;
                    timeOffRequestViewModel.EndDate = DateTime.Now;

                    TimeSpan defaultSpan = new TimeSpan(8, 0, 0);

                    TimeOffRequestDetailViewModel timeOffRequestDetailViewModel = new TimeOffRequestDetailViewModel();
                    timeOffRequestDetailViewModel.TimeOfDay = DateTime.Now;
                    timeOffRequestDetailViewModel.SubTotal = defaultSpan;

                    timeOffRequestViewModel.TimeOffRequestDetailViewModels.Add(timeOffRequestDetailViewModel);
                    return View(timeOffRequestViewModel);
                }
                else
                {
                    ViewBag.IsAddUpdateText = "Save";
                    return View(new TimeOffRequestViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequest - AddTimeOffRequest  {ex}");
                return View(new TimeOffRequestViewModel());
            }
        }


        /// <summary>
        /// Saves or updates a time off request.
        /// The method serializes the request data, sends it to the appropriate API endpoint, and returns the API response.
        /// </summary>
        /// <param name="request">The time off request data to be saved or updated.</param>
        /// <returns>
        /// A JSON response containing the result of the save or update operation.
        /// Exceptions that occur during the process are logged, and an error response is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have appropriate permissions to save or update a time off request, as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(TimeOffRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("TimeOffRequest/Save", requestBody, tokenValue);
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

                _logger.LogError($"TimeOffRequest - SaveOrUpdate  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and prepares a time off request for editing.
        /// The method fetches the time off request data based on the provided ID, initializes the view model, and returns the view for editing the request.
        /// </summary>
        /// <param name="id">The ID of the time off request to be edited.</param>
        /// <returns>The view to edit the time off request, or a JSON response in case of an error.
        ///  Exceptions that occur during the process are logged, and an error response is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TimeOffRequest/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TimeOffRequestViewModel timeOffRequestViewModel = JsonConvert.DeserializeObject<TimeOffRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";

                    return View("AddTimeOffRequest", timeOffRequestViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TimeOffRequest - Edit  {ex}");
                return Json(response);
            }
        }

        //[ValidateUserPermission("DetailView")]
        //public IActionResult DetailView(string id)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        EmployeeAssignOnboardingTaskViewModel empobViewModel = new EmployeeAssignOnboardingTaskViewModel();

        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        response = await _apiHelper.GetAsync("TimeOffRequest/Edit?id=" + id, tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            empobViewModel = JsonConvert.DeserializeObject<EmployeeAssignOnboardingTaskViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

        //            return View("DetailView", empobViewModel);
        //        }
        //        return View("DetailView", empobViewModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;

        //        _logger.LogError($"EmployeeOnboarding - Views  {ex}");
        //        return Json(response);
        //    }
        //}

        /// <summary>
        /// Deletes a time off request based on the provided ID.
        /// The method sends a delete request to the API and returns the API response.
        /// </summary>
        /// <returns>
        /// A JSON response containing the result of the delete operation.
        /// if exceptions that occur during the process are logged, and an error response is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Delete" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("TimeOffRequest/Delete?id=" + Id, tokenValue);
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

                _logger.LogError($"EmployeeOnboarding - Delete  {ex}");
                return Json(response);
            }
        }


        /// <summary>
        /// Approves or rejects a time off request based on the provided status and reason.
        /// The method sends the approval or rejection data to the API and returns the API response.
        /// </summary>
        /// <returns>
        /// A JSON response containing the result of the approval or rejection operation.
        /// if error that occur during the process are logged, and an error response is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Approve/Reject" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> TimeOffRequestApproveReject(List<Guid> tIds, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = tIds,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("TimeOffRequest/ChangeApprovedStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? "Approved" : status == 3 ? "Rejected" : "Pending";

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
                                response.Message = $"Time Off Request(s): {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"Time Off Request(s): {ApprovedName} status change failed. Reason: {jtAmodal.FirstOrDefault().Message}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Some approved, some failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Time Off Request(s): {ApprovedName} status changed to {statusText} successfully. And Time Off Request(s): {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Time Off Request(s): {FailedName} status change failed.";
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
                _logger.LogError($"PerDiemRequestControlller - PerDiemRequestApproveReject  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of approved status options for time off requests.
        /// The method returns a list of status values, excluding the "Draft" status.
        /// </summary>
        /// <returns>A JSON response containing a list of approved status options, excluding "Draft".</returns>
        [HttpGet]
        public IActionResult TimeOffRequestApprovedStatusFilter()
        {
            List<EnumModel> enumApprovedStatus = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(p => p.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumApprovedStatus);
        }

        /// <summary>
        /// Generates a list of dates between the provided start and end dates.
        /// The method creates time off request details for each date in the range and returns a partial view displaying these details.
        /// </summary>
        /// <param name="startDate">The start date of the range.</param>
        /// <param name="endDate">The end date of the range.</param>
        /// <returns>
        /// A partial view containing a list of time off request details for each date in the range, or an empty list if no dates are found.
        /// If error that occur during the process are logged, and an empty view model is returned.
        /// </returns>
        public IActionResult GetStartDateAndEndDateDates(DateTime startDate, DateTime endDate)
        {
            try
            {
                List<DateTime> allDateBeweenStartAndEndDate = new List<DateTime>();
                for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
                    allDateBeweenStartAndEndDate.Add(date);

                List<TimeOffRequestDetailViewModel> TimeOffRequestDetailViewModels = new List<TimeOffRequestDetailViewModel>();
                if (allDateBeweenStartAndEndDate != null && allDateBeweenStartAndEndDate.Count > 0)
                {
                    TimeOffRequestDetailViewModel timeOffRequestDetailViewModel;
                    TimeSpan defaultSpan = new TimeSpan(8, 0, 0);
                    foreach (DateTime timeOfday in allDateBeweenStartAndEndDate)
                    {
                        timeOffRequestDetailViewModel = new TimeOffRequestDetailViewModel()
                        {
                            TimeOfDay = timeOfday,
                            SubTotal = defaultSpan

                        };
                        TimeOffRequestDetailViewModels.Add(timeOffRequestDetailViewModel);
                    }
                    return PartialView("_AddTimeOffRequestDetailList", TimeOffRequestDetailViewModels);
                }
                else
                {
                    return PartialView("_AddTimeOffRequestDetailList", TimeOffRequestDetailViewModels);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequest - GetStartDateAndEndDateDates  {ex}");
                return View(new TimeOffRequestViewModel());
            }
        }

        /// <summary>
        /// Retrieves a list of reasons for time off requests associated with a specific employee.
        /// The method sends a request to the API to fetch the reasons based on the provided employee ID and returns the API response.
        /// </summary>
        /// <param name="employeeId">The ID of the employee for whom the reasons are to be retrieved.</param>
        /// <returns>
        /// A JSON response containing the list of reasons for time off requests associated with the specified employee.
        /// Exceptions that occur during the process are logged, and an error response is returned.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> GetReasonsByEmployeeId(Guid employeeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TimeOffRequest/GetReasonsByEmployeeId?employeeId=" + employeeId, tokenValue);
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
                _logger.LogError($"TimeOffRequest - GetReasonsByEmployeeId  {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return Json(response);
            }
        }


        /// <summary>
        /// Retrieves a list of employee names for filtering time off requests.
        /// The method sends a request to the API to fetch employee names and returns the data as a JSON response.
        /// Exceptions that occur during the process are logged, and an error response is returned.
        /// </summary>
        /// <returns>A JSON response containing a list of employee names for filtering time off requests.</returns>
        public async Task<IActionResult> TimeOffRequestEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TimeOffRequest/TimeOffRequestEmployeeNameFilter", tokenValue);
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
                _logger.LogError($"TimeOffRequest - TimeOffRequestEmployeeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of time off types for filtering time off requests.
        /// The method sends a request to the API to fetch time off types and returns the data as a JSON response.
        /// Exceptions that occur during the process are logged, and an error response is returned.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of time off types for filtering time off requests.
        /// </returns>
        public async Task<IActionResult> TimeOffRequestTimeOffTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TimeOffRequest/TimeOffRequestTimeOffTypeFilter", tokenValue);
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
                _logger.LogError($"TimeOffRequest - TimeOffRequestTimeOffTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

    }
}
