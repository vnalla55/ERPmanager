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

    public class StateAgencyTaxReportsController : Controller
    {
        private readonly ILogger<JobTicketController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public StateAgencyTaxReportsController(ILogger<JobTicketController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }


        /// <summary>
        /// Handles the request to render the main view for the State Agency Tax Reports.
        /// Populates the view model with tax status and tax period options, retrieves dynamic grid column configurations from the API, and passes them to the view.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> that renders the view with a populated <see cref="StateAgencyTaxReportsViewModel"/>.
        /// If the API call is successful and data is returned, the grid column configuration is passed to the view.
        /// Otherwise, a null value is passed to the view for the column list.
        /// <br>If error occur during the API call are logged, and the response is returned with the appropriate HTTP status code.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            StateAgencyTaxReportsViewModel stateatax = new StateAgencyTaxReportsViewModel();

            stateatax.FilterTaxStatus = CommonMethods.GetEnumLst<StateAgencyTaxEnum.Status>();
            stateatax.TaxPeriod = CommonMethods.GetEnumLst<StateAgencyTaxEnum.TaxPeriod>();

            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=StateAgencyTaxReports", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }

            return View(stateatax);
        }

        /// <summary>
        /// Saves the dynamic grid column configuration for the State Agency Tax Reports.
        /// Receives a list of grid columns, prepares the request, and sends it to the API for saving.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved for the State Agency Tax Reports grid.</param>
        /// <returns>
        /// A JSON result containing an <see cref="ApiResponseModel"/> that indicates the success or failure of the save operation.<br />
        /// If the column list is empty, a response with data set to 0 is returned.<br />
        /// If an error occurs during the API call, it is logged, and the response is returned with the appropriate HTTP status code.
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
                agc.GridName = "StateAgencyTaxReports";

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
                _logger.LogError($"StateAgencyTaxReports - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the State Agency Tax Reports.
        /// Calls the API to fetch the grid column settings and returns the result as a JSON response.
        /// </summary>
        /// <returns>
        /// A JSON result containing an <see cref="ApiResponseModel"/> with the grid column configuration data if the API call is successful.<br />
        /// If an error occurs during the API call, it is logged, and the response is returned with the appropriate HTTP status code.
        /// </returns>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=StateAgencyTaxReports", tokenValue);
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
                _logger.LogError($"StateAgencyTaxReports - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all State Agency Tax Reports based on the provided search criteria and filters.
        /// Sends the search request to the API and returns the result as a JSON response, including paginated data for the grid.
        /// </summary>
        /// <param name="request">The <see cref="DataSourceRequest"/> containing paging, sorting, and filtering information.</param>
        /// <param name="SearchText">A text string used for searching the tax reports.</param>
        /// <param name="DueDateStart">The start date for filtering tax reports by due date.</param>
        /// <param name="DueDateEnd">The end date for filtering tax reports by due date.</param>
        /// <param name="TaxStatus">The status of the tax reports to filter by. Defaults to 0 (no filter).</param>
        /// <param name="TaxPeriod">The tax period to filter by. Defaults to 0 (no filter).</param>
        /// <returns>
        /// A JSON result containing a <see cref="DataSourceResult"/> with the filtered State Agency Tax Reports data and the total count of records.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllStateAgencyTaxReports([DataSourceRequest] DataSourceRequest request, string SearchText, DateTime DueDateStart, DateTime DueDateEnd, int TaxStatus = 0, int TaxPeriod = 0)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    DueDateStart = DueDateStart,
                    DueDateEnd = DueDateEnd,
                    TaxStatus = TaxStatus,
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("StateAgency/GetStateAgencyTaxReports", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    StateAgencyTaxReportsModelData objDataResponse = JsonConvert.DeserializeObject<StateAgencyTaxReportsModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"StateAgencyTaxReports - GetAllStateAgencyTaxReports  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves a payment record for a State Agency Tax Report.
        /// Creates a payment record with the provided details and sends it to the API for processing.
        /// </summary>
        /// <param name="StateAgencyId">The unique identifier of the state agency associated with the tax report.</param>
        /// <param name="Period">The period associated with the tax report payment.</param>
        /// <param name="totalpaid">The total amount paid for the tax report.</param>
        /// <param name="note">An optional note related to the payment.</param>
        /// <returns>
        /// A JSON result containing an <see cref="ApiResponseModel"/> that indicates the success or failure of the save operation.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Add RecordPayment" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add RecordPayment")]
        public async Task<IActionResult> SaveRecordPayment(Guid StateAgencyId, string Period, int totalpaid, string note)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                StateAgencyTaxRecordPaymentViewModel request = new StateAgencyTaxRecordPaymentViewModel
                {
                    StateAgencyId = StateAgencyId,
                    Period = Period,
                    Note = note,
                    TotalPaidAmount = totalpaid
                };
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("StateAgency/AddRecordPayment", requestBody, tokenValue);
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

                _logger.LogError($"StateAgencyTaxReports - SaveRecordPayment  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the list of tax status options for filtering State Agency Tax Reports.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="EnumModel"/> representing the possible tax statuses.
        /// </returns>
        [HttpGet]
        public IActionResult TaxStatusFilter()
        {
            List<EnumModel> enumTaxDueStatus = CommonMethods.GetEnumLst<StateAgencyTaxEnum.Status>(); ;
            return Json(enumTaxDueStatus);
        }

        /// <summary>
        /// Retrieves a list of state agency names for filtering State Agency Tax Reports.
        /// Sends a request to the API to get the state agency names and returns the result as a JSON response.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> representing the state agency names if the API call is successful.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
        /// </returns>
        public async Task<IActionResult> StateAgencyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("StateAgency/StateAgencyNameFilter", tokenValue);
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
                _logger.LogError($"StateAgencyTaxReports - StateAgencyNameFilter  {ex.Message}");
                return Json(response);
            }
        }


    }
}
