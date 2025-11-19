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
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class TimeSheetReportController : Controller
    {
        private readonly ILogger<TimeSheetReportController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public TimeSheetReportController(ILogger<TimeSheetReportController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Renders the TimeSheetReport view with dynamic grid column data.
        /// </summary>
        /// <returns>
        /// The TimeSheetReport view populated with grid column data if successful; otherwise, the view with no column data.
        /// <br/>If an error occurs during the retrieval of grid column data, it logs the error and returns the view with null column data.
        /// </returns>
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=TimeSheetReport", tokenValue);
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
        /// Saves the dynamic grid column configuration for the TimeSheetReport grid.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved.</param>
        /// <returns>
        /// A JsonResult indicating the success or failure of the save operation.
        /// <br/>If the column list is empty, the response will indicate no data saved.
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
                agc.GridName = "TimeSheetReport";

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
                _logger.LogError($"TimeSheetReport - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the TimeSheetReport grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing the grid column configuration.
        /// <br/>If the operation is successful, it returns the column configuration data.
        /// <br/>If an error occurs, it returns a response indicating the failure.
        /// <br/>If an exception occurs, it logs the error and returns a response with an internal server error message.
        /// </returns>
        /// <remarks>
        /// Requires the user to have appropriate permissions as specified by the relevant attributes.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=TimeSheetReport", tokenValue);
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
                _logger.LogError($"TimeSheetReport - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of pay schedule records for the time sheet, filtered by the provided search text.
        /// </summary>
        /// <param name="request">The data source request containing pagination and sorting information.</param>
        /// <param name="SearchText">The search text to filter the pay schedule records. If null or empty, no filtering is applied.</param>
        /// <returns>
        /// A JsonResult containing a DataSourceResult with the filtered pay schedule records and the total count.
        /// <br/>If the operation is successful, it returns the filtered and paginated pay schedule data.
        /// <br/>If an error occurs, it returns a response indicating the failure.
        /// <br/>If an exception occurs, it logs the error and returns a response with an internal server error message.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllPayScheduleTimeSheet([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PaySchedule/GetAllPaySchedule", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PayScheduleViewModelData objDataResponse = JsonConvert.DeserializeObject<PayScheduleViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"TimeSheetReport - GetAllPayScheduleTimeSheet  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a time sheet based on the provided pay schedule information.
        /// </summary>
        /// <param name="PayScheduleName">The name of the pay schedule.</param>
        /// <param name="PayScheduleId">The unique identifier of the pay schedule.</param>
        /// <param name="IsWithPay">Indicates whether the time sheet includes pay information.</param>
        /// <param name="PayrollPId">The optional unique identifier for the payroll period.</param>
        /// <returns>
        /// A View containing the details of the time sheet.
        /// <br/>If the operation is successful, it returns the time sheet details populated with the provided information.
        /// <br/>If the data cannot be retrieved or an error occurs, it returns a view with an empty time sheet model and logs the error.
        /// </returns>
        public async Task<IActionResult> TimeSheetDetail(string PayScheduleName, Guid PayScheduleId, bool IsWithPay, Guid? PayrollPId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();

                ViewBag.PayScheduleId = PayScheduleId;
                ViewBag.PayScheduleName = PayScheduleName;

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TimeSheetReport/Add?payScheduleId=" + PayScheduleId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TimeSheetViewModel timeSheetViewModel = JsonConvert.DeserializeObject<TimeSheetViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    timeSheetViewModel.IsWithPay = IsWithPay;
                    if (PayrollPId != null) // Select DDl Value
                    {
                        timeSheetViewModel.PayRollPeriodId = (Guid)PayrollPId;
                    }
                    return View(timeSheetViewModel);
                }
                else
                {
                    TimeSheetViewModel timeSheetViewModel = new TimeSheetViewModel();
                    timeSheetViewModel.IsWithPay = IsWithPay;
                    return View(timeSheetViewModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeSheetReport - TimeSheetDetail  {ex.Message}");
                TimeSheetViewModel timeSheetViewModel = new TimeSheetViewModel();
                timeSheetViewModel.IsWithPay = IsWithPay;
                ViewBag.PayScheduleName = PayScheduleName;
                return View(timeSheetViewModel);
            }
        }


        /// <summary>
        /// Retrieves a list of time sheet entries with pay details based on the specified search criteria and filters.
        /// </summary>
        /// <param name="request">The data source request containing pagination and sorting information.</param>
        /// <param name="SearchText">The search text to filter time sheet entries.</param>
        /// <param name="PayRollPeriodId">The unique identifier for the payroll period.</param>
        /// <param name="Date">The date to filter time sheet entries.</param>
        /// <param name="UserTypeId">The identifier for the user type to filter time sheet entries.</param>
        /// <returns>
        /// A JsonResult containing a data source result with time sheet entries and their pay details.
        /// <br/>If the operation is successful, it returns the filtered list of time sheet entries with pay details.
        /// <br/>If the operation fails, it returns a response indicating the failure.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllWithPay([DataSourceRequest] DataSourceRequest request, string SearchText, Guid PayRollPeriodId, DateTime Date, int UserTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    PayScheduleDetailId = PayRollPeriodId,
                    TimeSheetDate = Date,
                    UserType = UserTypeId,
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("TimeSheetReport/GetAllWithPay", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TimeSheetDetailViewModelData objDataResponse = JsonConvert.DeserializeObject<TimeSheetDetailViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"TimeSheetReport - GetAllWithPay  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of time sheet entries without pay details based on the specified search criteria and filters.
        /// </summary>
        /// <param name="request">The data source request containing pagination and sorting information.</param>
        /// <param name="SearchText">The search text to filter time sheet entries.</param>
        /// <param name="PayRollPeriodId">The unique identifier for the payroll period.</param>
        /// <param name="Date">The date to filter time sheet entries.</param>
        /// <param name="UserTypeId">The identifier for the user type to filter time sheet entries.</param>
        /// <returns>
        /// A JsonResult containing a data source result with time sheet entries that do not have pay details.
        /// <br/>If the operation is successful, it returns the filtered list of time sheet entries without pay details.
        /// <br/>If the operation fails, it returns a response indicating the failure.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllWithoutPay([DataSourceRequest] DataSourceRequest request, string SearchText, Guid PayRollPeriodId, DateTime Date, int UserTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    PayScheduleDetailId = PayRollPeriodId,
                    TimeSheetDate = Date,
                    UserType = UserTypeId,
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("TimeSheetReport/GetAllWithoutPay", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TimeSheetDetailWithoutPayViewModelData objDataResponse = JsonConvert.DeserializeObject<TimeSheetDetailWithoutPayViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"TimeSheetReport - GetAllWithoutPay  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of payroll types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of select list items representing payroll types.
        /// </returns>
        [HttpGet]
        public IActionResult PayRollTypeFilter()
        {
            List<SelectListItem> billabeList = CommonMethods.PayrollTypeDropDownList();
            return Json(billabeList);
        }

        /// <summary>
        /// Retrieves and displays the details of an employee's timesheet based on provided parameters.
        /// </summary>
        /// <param name="EmpName">The name of the employee whose timesheet details are to be retrieved.</param>
        /// <param name="EmpId">The unique identifier of the employee.</param>
        /// <param name="PayScheduleDetailId">The unique identifier of the payroll schedule detail.</param>
        /// <param name="PayScheduleName">The name of the payroll schedule.</param>
        /// <param name="PayScheduleId">The unique identifier of the payroll schedule.</param>
        /// <param name="IsWithPay">Indicates whether the timesheet includes pay details.</param>
        /// <param name="timeSheetDate">The date of the timesheet.</param>
        /// <returns>
        /// A view displaying the employee's timesheet details. If an error occurs, it logs the error and returns an empty timesheet view model.
        /// </returns>
        public async Task<IActionResult> EmployeeTimeSheetDetail(string EmpName, Guid EmpId, Guid PayScheduleDetailId, string PayScheduleName, Guid PayScheduleId, bool IsWithPay, DateTime timeSheetDate)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();

                if (IsWithPay == true)
                {
                    ViewBag.BackLink = "/TimeSheetReport/TimeSheetDetail?PayScheduleName=" + PayScheduleName + "&PayScheduleId=" + PayScheduleId + "&PayrollPId=" + PayScheduleDetailId + "&IsWithPay=true#parentHorizontalTab1";
                }
                else
                {
                    ViewBag.BackLink = "/TimeSheetReport/TimeSheetDetail?PayScheduleName=" + PayScheduleName + "&PayScheduleId=" + PayScheduleId + "&PayrollPId=" + PayScheduleDetailId + "&IsWithPay=false#parentHorizontalTab2";

                }
                ViewBag.EmpName = EmpName;
                ViewBag.TimeSheetDate = timeSheetDate != DateTime.MinValue ? timeSheetDate.ToString("MMMM dd yyyy") : "";
                ViewBag.IsWithPay = IsWithPay;
                ViewBag.PayScheduleName = PayScheduleName;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TimeSheetReport/EmployeeTimesheetDetail?empId=" + EmpId + "&PayScheduleDetailId=" + PayScheduleDetailId + "&timeSheetDate=" + timeSheetDate, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmpTimesheetList timeSheetViewModel = JsonConvert.DeserializeObject<EmpTimesheetList>(response.Data.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(timeSheetViewModel);
                }
                else
                {
                    EmpTimesheetList timeSheetViewModel = new EmpTimesheetList();
                    return View(timeSheetViewModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeSheetReport - EmployeeTimeSheetDetail  {ex.Message}");
                EmpTimesheetList timeSheetViewModel = new EmpTimesheetList();
                ViewBag.EmpName = string.Empty;
                ViewBag.TimeSheetDate = timeSheetDate != DateTime.MinValue ? timeSheetDate.ToString("MMMM dd yyyy") : "";
                return View(timeSheetViewModel);
            }
        }

        /// <summary>
        /// Retrieves a list of pay schedule names for timesheet reports filter.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of select list items with pay schedule names. 
        /// <br>If an error occurs, the response includes an error message and status code.
        /// </returns>
        public async Task<IActionResult> TimesheetReportPaySchedulerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TimeSheetReport/TimesheetReportPaySchedulerNameFilter", tokenValue);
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
                _logger.LogError($"TimeSheetReportController - TimesheetReportPaySchedulerNameFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
