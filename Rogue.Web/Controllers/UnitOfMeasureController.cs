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
using System.Threading.Tasks;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class UnitOfMeasureController : Controller
    {
        private readonly ILogger<UnitOfMeasureController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public UnitOfMeasureController(ILogger<UnitOfMeasureController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        [ValidateUserPermission("View")]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetAllUnitOfMeasure([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("UnitOfMeasure/GetAllUnitOfMeasure", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UnitOfMeasureMasterViewModelData objDataResponse = JsonConvert.DeserializeObject<UnitOfMeasureMasterViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"UnitOfMeasure - GetAllUnitOfMeasure  {ex.Message}");
                return Json(response);
            }
        }

        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddUnitOfMeasure()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UnitOfMeasure/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UnitOfMeasureMasterViewModel unitOfMeasureMasterViewModel = JsonConvert.DeserializeObject<UnitOfMeasureMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Add";
                    return PartialView("_AddUnitOfMeasure", unitOfMeasureMasterViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddUnitOfMeasure", new UnitOfMeasureMasterViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasure - AddUnitOfMeasure  {ex.Message}");
                return PartialView("_AddUnitOfMeasure", new UnitOfMeasureMasterViewModel());
            }
        }

        public async Task<IActionResult> SaveOrUpdate(UnitOfMeasureMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("UnitOfMeasure/Save", requestBody, tokenValue);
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

                _logger.LogError($"UnitOfMeasure - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string unitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UnitOfMeasure/Edit?unitOfMeasureId=" + unitOfMeasureId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UnitOfMeasureMasterViewModel baseUnitOfMeasureViewModel = JsonConvert.DeserializeObject<UnitOfMeasureMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddUnitOfMeasure", baseUnitOfMeasureViewModel);
                }
                return PartialView("_AddUnitOfMeasure", new UnitOfMeasureMasterViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"UnitOfMeasure - Edit  {ex.Message}");
                return Json(response);
            }
        }

        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("UnitOfMeasure/Delete?unitOfMeasureId=" + Id, tokenValue);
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

                _logger.LogError($"UnitOfMeasure - Delete  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> FillBaseUnitOfMeasureDdl(Guid measureTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BaseUnitOfMeasure/FillBaseUnitOfMeasure?measureTypeId=" + measureTypeId, tokenValue);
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
                _logger.LogError($"ItemCodes - FillItemClassDdl  {ex.Message}");
                return Json(response);
            }
        }
    }
}
