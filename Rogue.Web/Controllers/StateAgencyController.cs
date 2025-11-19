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
    public class StateAgencyController : Controller
    {
        private readonly ILogger<StateAgencyController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public StateAgencyController(ILogger<StateAgencyController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Renders the main view for the State Agency grid.
        /// Retrieves dynamic grid column configurations from the API and populates the view with this configuration.
        /// </summary>
        /// <returns>
        /// The view with dynamic grid column configurations. If the API call is successful and data is returned, the grid column configuration is passed to the view.<br />
        /// Otherwise, a null value is assigned to the view for the column list.<br />
        /// </returns>
        /// <remarks>
        /// Requires the user to have "View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=StateAgency", tokenValue);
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
        /// Saves the dynamic grid column configuration for the State Agency grid.
        /// Receives a list of grid columns, prepares the request, and sends it to the API for saving.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result containing an <see cref="ApiResponseModel"/> indicating the success or failure of the save operation.<br />
        /// If the column list is empty, the response data is set to 0.<br />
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
                agc.GridName = "StateAgency";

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
                _logger.LogError($"StateAgency - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the State Agency grid.
        /// Sends a request to the API to fetch the grid column settings and returns the result as a JSON response.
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
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=StateAgency", tokenValue);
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
                _logger.LogError($"StateAgency - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all State Agency records based on the provided search criteria and filters.
        /// Sends the search request to the API and returns the result as a JSON response, including paginated data for the grid.
        /// </summary>
        /// <param name="request">The <see cref="DataSourceRequest"/> containing paging, sorting, and filtering information.</param>
        /// <param name="SearchText">A text string used for searching the state agency records.</param>
        /// <returns>
        /// A JSON result containing a <see cref="DataSourceResult"/> with the filtered State Agency records data and the total count of records.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllStateAgency([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("StateAgency/GetAllStateAgency", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    StateAgencyViewModelData objDataResponse = JsonConvert.DeserializeObject<StateAgencyViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"StateAgency - GetAllStateAgency  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the data required to add a new State Agency and displays the add form.
        /// Calls the API to get the initial data for the State Agency and prepares the view for adding a new record.
        /// </summary>
        /// <returns>
        /// The view for adding a new State Agency, populated with data if the API call is successful.<br />
        /// If the API call fails or an error occurs, a new <see cref="StateAgencyViewModel"/> is passed to the view.<br />
        /// If an error occurs during the API call, it is logged, and the view is returned with an empty <see cref="StateAgencyViewModel"/>.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Add" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddStateAgency()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("StateAgency/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    StateAgencyViewModel stateAgencyViewModel = JsonConvert.DeserializeObject<StateAgencyViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return View(stateAgencyViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return View(new StateAgencyViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"StateAgency - AddStateAgency  {ex.Message}");
                return View(new StateAgencyViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a State Agency record based on the provided data.
        /// Sends the State Agency data to the API to be saved or updated and returns the result as a JSON response.
        /// </summary>
        /// <param name="request">A <see cref="StateAgencyViewModel"/> object containing the State Agency data to be saved or updated.</param>
        /// <returns>
        /// A JSON result containing an <see cref="ApiResponseModel"/> indicating the success or failure of the save or update operation.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdate(StateAgencyViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("StateAgency/Save", requestBody, tokenValue);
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

                _logger.LogError($"StateAgency - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of a specific State Agency for editing.
        /// Fetches the State Agency data from the API based on the provided ID and prepares the view for editing the record.
        /// </summary>
        /// <param name="stateAgencyId">The unique identifier of the State Agency to be edited.</param>
        /// <returns>
        /// The view for editing a State Agency, populated with the data if the API call is successful.<br />
        /// If the API call fails or an error occurs, the view is returned with an empty <see cref="StateAgencyViewModel"/>.<br />
        /// If an error occurs during the API call, it is logged, and a JSON response with the error message and a 500 status code is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string stateAgencyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("StateAgency/Edit?stateAgencyId=" + stateAgencyId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    StateAgencyViewModel stateAgencyViewModel = JsonConvert.DeserializeObject<StateAgencyViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddStateAgency", stateAgencyViewModel);
                    //return PartialView("_AddStateAgency", stateAgencyViewModel);
                }
                return View("AddStateAgency", new StateAgencyViewModel());
                //return PartialView("_AddStateAgency", new StateAgencyViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"StateAgency - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a State Agency record based on the provided identifier.
        /// Sends a request to the API to delete the State Agency and returns the result as a JSON response.
        /// </summary>
        /// <param name="Id">The unique identifier of the State Agency record to be deleted.</param>
        /// <returns>
        /// A JSON result containing an <see cref="ApiResponseModel"/> indicating the success or failure of the delete operation.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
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
                response = await _apiHelper.DeleteAsync("StateAgency/Delete?stateAgencyId=" + Id, tokenValue);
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

                _logger.LogError($"StateAgency - Delete  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of State Agency names for filtering purposes.
        /// Sends a request to the API to fetch the list of State Agency names and returns the data as a JSON response.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing State Agency names.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
        /// </returns>
        /// <remarks>
        /// The response includes a list of items suitable for use in a dropdown or filtering control.
        /// </remarks>
        [HttpGet]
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"StateAgency - StateAgencyNameFilter {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of tax department names for filtering purposes.
        /// Sends a request to the API to fetch the list of tax department names and returns the data as a JSON response.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing tax department names.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
        /// </returns>
        /// <remarks>
        /// The response includes a list of items suitable for use in a dropdown or filtering control.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> TaxDepartmentNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("StateAgency/TaxDepartmentNameFilter", tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"StateAgency - TaxDepartmentNameFilter {ex}");
                return Json(response);
            }
        }

    }
}
