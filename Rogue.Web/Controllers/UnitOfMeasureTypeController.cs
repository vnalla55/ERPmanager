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
    public class UnitOfMeasureTypeController : Controller
    {
        private readonly ILogger<UnitOfMeasureTypeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public UnitOfMeasureTypeController(ILogger<UnitOfMeasureTypeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves and displays grid view columns for the Unit of Measure Type grid.
        /// <br>This method fetches dynamic grid view column configurations from the API and populates the ViewBag with the result.
        /// </summary>
        /// <returns>
        /// A view displaying the grid with the configured columns. 
        /// <br/>If the API call is successful and data is returned, the ViewBag will be populated with the grid column configurations.
        /// <br/>If the API call fails or returns no data, the ViewBag will be set to null.
        /// </returns>
        /// <remarks>
        /// Requires the "View" permission as specified by the <see cref="ValidateUserPermissionAttribute"/>.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=UnitOfMeasureType", tokenValue);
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
        /// Saves or updates the grid column configuration for the Unit of Measure type grid.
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
                agc.GridName = "UnitOfMeasureType";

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
                _logger.LogError($"UnitOfMeasureType - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the Unit of Measure type grid.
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
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=UnitOfMeasureType", tokenValue);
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
                _logger.LogError($"UnitOfMeasureType - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of Unit of Measure types based on the provided search criteria and data source request.
        /// </summary>
        /// <param name="request">The data source request containing filtering, sorting, and paging information.</param>
        /// <param name="SearchText">The search text used to filter Unit of Measure types.</param>
        /// <returns>
        /// A JsonResult containing a DataSourceResult with the filtered list of Unit of Measure types and the total count.
        /// <br>If an error occurs, a JsonResult with error details will be returned.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllUnitOfMeasureType([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("UnitOfMeasureType/GetAllUnitOfMeasureType", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UnitOfMeasureTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<UnitOfMeasureTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"UnitOfMeasureType - GetAllUnitOfMeasureType  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Prepares the view for adding a new Unit of Measure type.
        /// </summary>
        /// <returns>
        /// A PartialViewResult that renders the view for adding a Unit of Measure type with an empty <see cref="UnitOfMeasureTypeViewModel"/> model.
        /// <br>If an error occurs, the method logs the error and returns the view with an empty model.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Add" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public IActionResult AddUnitOfMeasureType()
        {
            try
            {
                ViewBag.IsAddUpdateText = "Add";
                return PartialView("_AddUnitOfMeasureType", new UnitOfMeasureTypeViewModel());
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureType - AddUnitOfMeasureType  {ex.Message}");
                return PartialView("_AddUnitOfMeasureType", new UnitOfMeasureTypeViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a Unit of Measure type using the provided model.
        /// </summary>
        /// <param name="request">The <see cref="UnitOfMeasureTypeViewModel"/> containing the data to save or update.</param>
        /// <returns>
        /// A JsonResult containing the API response. 
        /// If the operation is successful, the response will indicate success; otherwise, it will contain error details.
        /// <br/>If an exception occurs, it will log the error and return a response with an internal server error message.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdate(UnitOfMeasureTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("UnitOfMeasureType/Save", requestBody, tokenValue);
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

                _logger.LogError($"UnitOfMeasureType - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }


        /// <summary>
        /// Retrieves the Unit of Measure type details for editing based on the provided measure type ID.
        /// </summary>
        /// <param name="measureTypeId">The unique identifier for the Unit of Measure type to be edited.</param>
        /// <returns>
        /// A PartialViewResult displaying the Unit of Measure type details for editing. If the operation fails, it returns a response with error details.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string measureTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UnitOfMeasureType/Edit?measureTypeId=" + measureTypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UnitOfMeasureTypeViewModel unitOfMeasureTypeView = JsonConvert.DeserializeObject<UnitOfMeasureTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddUnitOfMeasureType", unitOfMeasureTypeView);
                }
                return PartialView("_AddUnitOfMeasureType", new UnitOfMeasureTypeViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"UnitOfMeasureType - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes the Unit of Measure type based on the provided measure type ID.
        /// </summary>
        /// <param name="Id">The unique identifier for the Unit of Measure type to be deleted.</param>
        /// <returns>
        /// A JsonResult containing the API response after attempting to delete the Unit of Measure type. 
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
                response = await _apiHelper.DeleteAsync("UnitOfMeasureType/Delete?measureTypeId=" + Id, tokenValue);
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
        /// Retrieves a filtered list of Unit of Measure (UOM) type names.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered UOM type names.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> UnitOfMeasureTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UnitOfMeasureType/UnitOfMeasureTypeNameFilter", tokenValue);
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
                _logger.LogError($"UnitOfMeasureType - UnitOfMeasureTypeNameFilter  {ex}");
                return Json(response);
            }
        }

    }
}
