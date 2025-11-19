using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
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
    public class TaxController : Controller
    {
        private readonly ILogger<TaxController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public TaxController(ILogger<TaxController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Handles the request to render the main view for the tax grid. 
        /// Retrieves dynamic grid column configurations from the API and passes them to the view.
        /// </summary>
        /// <returns>
        /// A view displaying the grid with the configured columns.  
        /// If the API call is successful and data is returned, the grid column configuration is passed to the view.
        /// Otherwise, a null value is passed to the view for the column list.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Tax", tokenValue);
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
        /// Saves or updates the grid column configuration for the tax grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved or updated.</param>
        /// <returns>
        /// A JsonResult containing the result of the save or update operation. 
        /// <br>If no columns are provided, returns a response with data set to 0.
        /// <br>If an exception occurs, logs the error and returns a JsonResult with the error details.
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
                agc.GridName = "Tax";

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
                _logger.LogError($"Tax - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the tax grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing the grid column configuration data.
        /// <br>If the operation fails, it returns an API response indicating the failure.
        /// <br>If an exception occurs, it will log the error and return a response with an internal server error message.
        /// </returns>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Tax", tokenValue);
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
                _logger.LogError($"Tax - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of tax based on the provided search criteria and data source request.
        /// </summary>
        /// <param name="request">The data source request containing filtering, sorting, and paging information.</param>
        /// <param name="SearchText">The search text used to filter taxes.</param>
        /// <returns>
        /// A JsonResult containing a DataSourceResult with the filtered list of tax and the total count.
        /// <br>If an error occurs, a JsonResult with error details will be returned.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllTax([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Tax/GetAllTax", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TaxMasterViewModelData objDataResponse = JsonConvert.DeserializeObject<TaxMasterViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Tax - GetAllTax  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Prepares the view for adding a new tax.
        /// </summary>
        /// <returns>
        /// A PartialViewResult that renders the view for adding a tax with an empty <see cref="TaxMasterViewModel"/> model.
        /// <br>If an error occurs, the method logs the error and returns the view with an empty model.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Add" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public IActionResult AddTax()
        {
            try
            {
                ViewBag.IsAddUpdateText = "Add";
                return PartialView("_AddTax", new TaxMasterViewModel());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Tax - AddTax  {ex.Message}");
                return PartialView("_AddTax", new TaxMasterViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a tax using the provided model.
        /// </summary>
        /// <param name="request">The <see cref="TaxMasterViewModel"/> containing the data to save or update.</param>
        /// <returns>
        /// A JsonResult containing the API response. 
        /// If the operation is successful, the response will indicate success; otherwise, it will contain error details.
        /// <br/>If an exception occurs, it will log the error and return a response with an internal server error message.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdate(TaxMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Tax/Save", requestBody, tokenValue);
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

                _logger.LogError($"Tax - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the tax details for editing based on the provided tax Id.
        /// </summary>
        /// <param name="taxId">The unique identifier for the Unit of Measure type to be edited.</param>
        /// <returns>
        /// A PartialViewResult displaying the tax details for editing. If the operation fails, it returns a response with error details.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string taxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Tax/Edit?taxId=" + taxId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TaxMasterViewModel taxMasterViewModel = JsonConvert.DeserializeObject<TaxMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddTax", taxMasterViewModel);
                }
                return PartialView("_AddTax", new TaxMasterViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Tax - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes the Unit of Measure type based on the provided measure type ID.
        /// </summary>
        /// <param name="Id">The unique identifier for the Unit of Measure type to be deleted.</param>
        /// <returns>
        /// A JsonResult containing the API response after attempting to delete the tax. 
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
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
                response = await _apiHelper.DeleteAsync("Tax/Delete?taxId=" + Id, tokenValue);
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

                _logger.LogError($"UnitOfMeasureType - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of tax name.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered tax names.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> TaxNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Tax/TaxNameFilter", tokenValue);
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
                _logger.LogError($"Tax - TaxNameFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
