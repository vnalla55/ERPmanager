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
    public class SalesTaxController : Controller
    {
        private readonly ILogger<SalesTaxController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public SalesTaxController(ILogger<SalesTaxController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves the grid view columns configuration for the Sales Tax grid and prepares the view for display.
        /// Fetches the column configuration from the API based on the grid name "SalesTax" and sets it to the ViewBag for use in the view.
        /// </summary>
        /// <returns>
        /// The view for displaying the Sales Tax grid with the column configuration.<br />
        /// If the API call is unsuccessful or no data is returned, the ViewBag.CloumnList is set to null, and the view is still rendered with this configuration.<br />
        /// If an error occurs during the API call, it is logged, and a response with an appropriate status code is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=SalesTax", tokenValue);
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
        /// Saves the grid column configuration for the Sales Tax grid.
        /// Processes the list of columns and sends it to the API to save the configuration for the grid named "SalesTax".
        /// </summary>
        /// <param name="columnList">The list of grid columns to be saved.</param>
        /// <returns>
        /// A JSON result containing an <see cref="ApiResponseModel"/> indicating the success or failure of the save operation.<br />
        /// If no columns are provided, the response data will be set to 0.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
        /// </returns>
        /// <remarks>
        /// The method saves the grid column configuration for the "SalesTax" grid and handles the API response accordingly.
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
                agc.GridName = "SalesTax";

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
                _logger.LogError($"SalesTax - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the Sales Tax grid.
        /// Sends a request to the API to fetch the column configuration based on the grid name "SalesTax" and returns the data as a JSON response.
        /// </summary>
        /// <returns>
        /// A JSON result containing an <see cref="ApiResponseModel"/> with the grid column configuration.<br />
        /// If the API call is unsuccessful or no data is returned, the response will still be returned as a JSON result.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
        /// </returns>
        /// <remarks>
        /// This method retrieves the grid column configuration for the "SalesTax" grid, suitable for rendering or further processing in the client-side application.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=SalesTax", tokenValue);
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
                _logger.LogError($"SalesTax - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all sales tax records based on the provided search criteria and pagination information.
        /// Sends a request to the API to fetch sales tax records with the specified search text and data source request parameters, and returns the data as a JSON response.
        /// </summary>
        /// <param name="request">The data source request parameters for pagination and sorting.</param>
        /// <param name="SearchText">The search text to filter sales tax records. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing a <see cref="DataSourceResult"/> with the filtered sales tax records and the total count.<br />
        /// If the API call is unsuccessful or no data is returned, a false value is returned as a JSON result.<br />
        /// If an error occurs during the API call, it is logged, and a response with the error message and a 500 status code is returned.
        /// </returns>
        /// <remarks>
        /// This method performs a search and retrieves sales tax records with pagination and sorting based on the provided request parameters. The response includes the filtered data and the total count of records.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllSalesTax([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("SalesTax/GetAllSalesTax", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    SalesRViewModelData objDataResponse = JsonConvert.DeserializeObject<SalesRViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"SalesTax - GetAllSalesTax  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the partial view for adding a new sales tax record.
        /// Initializes a new <see cref="SalesTaxViewModel"/> instance and sets the view-related flag for adding a new record.
        /// </summary>
        /// <returns>
        /// A <see cref="PartialViewResult"/> containing the partial view for adding a new sales tax record. The view is populated with a new instance of <see cref="SalesTaxViewModel"/>.<br />
        /// If an error occurs during the initialization, it is logged, and the view is returned with a new instance of <see cref="SalesTaxViewModel"/> to ensure the view is properly displayed even in the event of an exception.
        /// </returns>
        /// <remarks>
        /// This method provides a partial view for creating a new sales tax record, initializing the view model and setting a flag to indicate the view mode.
        /// Any exceptions encountered during the process are logged for troubleshooting.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public IActionResult AddSalesTax()
        {
            try
            {
                SalesTaxViewModel salesTaxViewModel = new SalesTaxViewModel();
                ViewBag.IsAddUpdateText = "Add";
                return PartialView("_AddSalesTax", salesTaxViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"SalesTax - AddSalesTax  {ex.Message}");
                return PartialView("_AddSalesTax", new SalesTaxViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a sales tax record based on the provided <see cref="SalesTaxViewModel"/> instance.
        /// </summary>
        /// <param name="request">The <see cref="SalesTaxViewModel"/> instance containing the sales tax record data to be saved or updated.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the result of the save or update operation. 
        /// If the operation is successful, the response will have a status code of 200 (OK) and include the relevant data.<br />
        /// In case of failure, the response will include the error details. 
        /// If an exception occurs, the exception message is logged, and an internal server error response is returned with status code 500.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdate(SalesTaxViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("SalesTax/Save", requestBody, tokenValue);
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

                _logger.LogError($"SalesTax - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the sales tax record for editing based on the provided sales tax ID.
        /// </summary>
        /// <param name="salesTaxId">The ID of the sales tax record to be retrieved for editing.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> that renders the partial view "_AddSalesTax" with the sales tax record data for editing.<br />
        /// If the record is found, it will be passed to the view. If no record is found, a new instance of <see cref="SalesTaxViewModel"/> is passed to the view.<br />
        /// In case of an error, the exception message is logged, and a JSON result containing the error details is returned with an internal server error status code (500).
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string salesTaxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("SalesTax/Edit?salesTaxId=" + salesTaxId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    SalesTaxViewModel salesTaxViewModel = JsonConvert.DeserializeObject<SalesTaxViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddSalesTax", salesTaxViewModel);
                }
                return PartialView("_AddSalesTax", new SalesTaxViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"SalesTax - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes the sales tax record with the specified ID.
        /// </summary>
        /// <param name="Id">The ID of the sales tax record to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the delete operation.<br />
        /// If the deletion is successful, the response will contain the result of the operation.<br />
        /// If the deletion fails or if the ID is invalid, the response will reflect the failure.<br />
        /// In case of an error, the exception message is logged, and a JSON result with an internal server error status code (500) is returned.
        /// </returns>
        /// <remarks>
        /// <br />Requires the user to have "Delete" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("SalesTax/Delete?salesTaxId=" + Id, tokenValue);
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

                _logger.LogError($"SalesTax - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of sales tax names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing sales tax names.<br />
        /// If the retrieval is successful, the response will contain the data required for filtering.<br />
        /// If the retrieval fails or if the data is not available, the response will reflect the failure.<br />
        /// In case of an error, the exception message is logged, and a JSON result with an internal server error status code (500) is returned.
        /// </returns>
        public async Task<IActionResult> SalesTaxNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("SalesTax/SalesTaxNameFilter", tokenValue);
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
                _logger.LogError($"SalesTax - SalesTaxNameFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
