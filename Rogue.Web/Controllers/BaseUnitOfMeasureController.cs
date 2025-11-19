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
    public class BaseUnitOfMeasureController : Controller
    {
        private readonly ILogger<BaseUnitOfMeasureController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public BaseUnitOfMeasureController(ILogger<BaseUnitOfMeasureController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the "BaseUnitOfMeasure" grid.
        /// </summary>
        /// <returns>
        /// The index view with the dynamic grid columns for "BaseUnitOfMeasure".
        /// If the grid column data is successfully retrieved, it is added to the ViewBag.
        /// If the operation fails or the data is null, the ViewBag column list is set to null.
        /// </returns>
        /// <remarks>
        /// This method retrieves dynamic grid columns for the "BaseUnitOfMeasure" grid by making a GET request.
        /// In case of failure, the grid column data is set to null in the ViewBag.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BaseUnitOfMeasure", tokenValue);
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
        /// Saves or updates the dynamic grid columns for the "BaseUnitOfMeasure" grid.
        /// </summary>
        /// <param name="columnList">The list of grid columns to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation.
        /// If the column list is empty, the response data is set to 0.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to save or update the grid columns for the "BaseUnitOfMeasure" grid.
        /// The method serializes the column list into JSON and includes it in the request.
        /// In case of an exception, the method logs the error and returns an API response with error details.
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
                agc.GridName = "BaseUnitOfMeasure";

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
                _logger.LogError($"BaseUnitOfMeasure - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid columns for the "BaseUnitOfMeasure" grid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the grid column information.
        /// If the operation is successful, the response will include the grid columns for "BaseUnitOfMeasure".
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch dynamic grid columns based on the grid name "BaseUnitOfMeasure".
        /// In case of an exception, the method logs the error and returns the API response with error details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BaseUnitOfMeasure", tokenValue);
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
                _logger.LogError($"BaseUnitOfMeasure - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all base units of measure based on the specified search criteria and data source request.
        /// </summary>
        /// <param name="request">The data source request containing filtering, sorting, and paging options.</param>
        /// <param name="SearchText">Optional search text to filter base units of measure.</param>
        /// <returns>
        /// A JSON response containing a data source result with the filtered list of base units of measure.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to retrieve a list of base units of measure from the "BaseUnitOfMeasure" API endpoint.
        /// The request includes search criteria and data source request parameters.
        /// In case of an exception, the method logs the error and returns an API response with error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllBaseUnitOfMeasure([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("BaseUnitOfMeasure/GetAllBaseUnitOfMeasure", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BaseUnitOfMeasureViewModelData objDataResponse = JsonConvert.DeserializeObject<BaseUnitOfMeasureViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"BaseUnitOfMeasure - GetAllBaseUnitOfMeasure  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Initiates the process of adding a new base unit of measure.
        /// </summary>
        /// <returns>
        /// A partial view for adding a new base unit of measure.
        /// If the operation fails, returns a partial view with an empty view model.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to retrieve the necessary data for adding a new base unit of measure from the "BaseUnitOfMeasure" API endpoint.
        /// If the API response is successful and contains data, it populates the view model and returns the partial view.
        /// In case of an exception, the method logs the error and returns a partial view with an empty view model.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddBaseUnitOfMeasure()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BaseUnitOfMeasure/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BaseUnitOfMeasureViewModel baseUnitOfMeasureViewModel = JsonConvert.DeserializeObject<BaseUnitOfMeasureViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return PartialView("_AddBaseUnitOfMeasure", baseUnitOfMeasureViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddBaseUnitOfMeasure", new BaseUnitOfMeasureViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BaseUnitOfMeasure - AddBaseUnitOfMeasure  {ex.Message}");
                return PartialView("_AddBaseUnitOfMeasure", new PriceSheetMasterViewModel());
            }
        }

        /// <summary>
        /// Saves or updates the provided base unit of measure.
        /// </summary>
        /// <param name="request">The view model containing the base unit of measure details to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the save or update operation.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request with the base unit of measure data to the "BaseUnitOfMeasure/Save" API endpoint.
        /// If the API response is successful, the method returns the response as JSON.
        /// In case of an exception, the method logs the error and returns a JSON response with the error details.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(BaseUnitOfMeasureViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("BaseUnitOfMeasure/Save", requestBody, tokenValue);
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

                _logger.LogError($"BaseUnitOfMeasure - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the base unit of measure for editing based on the specified ID.
        /// </summary>
        /// <param name="baseUnitOfMeasureId">The ID of the base unit of measure to be edited.</param>
        /// <returns>
        /// A partial view containing the base unit of measure details for editing.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to retrieve the base unit of measure details from the "BaseUnitOfMeasure/Edit" API endpoint.
        /// The request includes the ID of the base unit of measure to be edited.
        /// If the API response is successful, the method returns a partial view with the retrieved details for editing.
        /// In case of an exception, the method logs the error and returns a JSON response with the error details.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string baseUnitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BaseUnitOfMeasure/Edit?baseUnitOfMeasureId=" + baseUnitOfMeasureId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BaseUnitOfMeasureViewModel baseUnitOfMeasureViewModel = JsonConvert.DeserializeObject<BaseUnitOfMeasureViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddBaseUnitOfMeasure", baseUnitOfMeasureViewModel);
                }
                return PartialView("_AddBaseUnitOfMeasure", new BaseUnitOfMeasureViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"BaseUnitOfMeasure - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes the base unit of measure with the specified ID.
        /// </summary>
        /// <param name="Id">The ID of the base unit of measure to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the deletion operation.
        /// If the deletion is successful, the response will include the result of the operation.
        /// If the operation fails, the response will contain an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to remove the base unit of measure from the "BaseUnitOfMeasure/Delete" API endpoint.
        /// The request includes the ID of the base unit of measure to be deleted.
        /// If the API response is successful, the method returns a JSON response indicating the result of the deletion.
        /// In case of an exception, the method logs the error and returns a JSON response with the error details.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("BaseUnitOfMeasure/Delete?baseUnitOfMeasureId=" + Id, tokenValue);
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

                _logger.LogError($"BaseUnitOfMeasure - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of base unit names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "BaseUnitOfMeasure/BaseUnitNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> BaseUnitNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BaseUnitOfMeasure/BaseUnitNameFilter", tokenValue);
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
                _logger.LogError($"BaseUnitOfMeasure - BaseUnitNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of measure types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of measure types as select list items.
        /// If the operation is successful, the response will include the measure types for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of measure types from the "BaseUnitOfMeasure/MeasureTypeNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> MeasureTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BaseUnitOfMeasure/MeasureTypeNameFilter", tokenValue);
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
                _logger.LogError($"BaseUnitOfMeasure - MeasureTypeNameFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
