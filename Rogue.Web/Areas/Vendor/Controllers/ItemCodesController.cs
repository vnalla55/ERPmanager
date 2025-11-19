using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Areas.Vendor.Controllers
{
    [Area("Vendor")]
    [ValidateVendorLogin]
    public class ItemCodesController : Controller
    {
        private readonly ILogger<ItemCodesController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ItemCodesController(ILogger<ItemCodesController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        public async Task<IActionResult> AddItemCode()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("VendorItemCode/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodeViewModel itemCodeViewModel = JsonConvert.DeserializeObject<ItemCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    return View(itemCodeViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    return View(new ItemCodeViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - AddItemCode  {ex.Message}");
                return View(new ItemCodeViewModel());
            }
        }

        public async Task<IActionResult> SaveOrUpdate(ItemCodeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("VendorItemCode/Save", requestBody, tokenValue);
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

                _logger.LogError($"ItemCodes - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> AddPriceCost()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("VendorItemCode/AddItemPriceCostInfo", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemPriceCostInfoViewModel itemPriceCostInfoViewModel = JsonConvert.DeserializeObject<ItemPriceCostInfoViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemPriceCostInfoViewModel.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    return PartialView("_AddPriceCost", itemPriceCostInfoViewModel);
                }
                else
                {
                    return PartialView("_AddPriceCost", new ItemPriceCostInfoViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - AddPriceCost  {ex.Message}");
                return PartialView("_AddPriceCost", new ItemPriceCostInfoViewModel());
            }
        }


        public IActionResult SaveOrUpdatePriceCost(ItemPriceCostInfoViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                return PartialView("_PriceCostInfos", request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemCodes - SaveOrUpdatePriceCost  {ex.Message}");
                return Json(response);
            }
        }


        public async Task<IActionResult> AddVendorTaxRate()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("VendorItemCode/AddItemTaxRateDetail", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemTaxRatesDetailViewModel itemTaxRatesDetailViewModel = JsonConvert.DeserializeObject<ItemTaxRatesDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemTaxRatesDetailViewModel.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    return PartialView("_AddVendorTaxRate", itemTaxRatesDetailViewModel);
                }
                else
                {
                    return PartialView("_AddVendorTaxRate", new ItemTaxRatesDetailViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - AddVendorTaxRate  {ex.Message}");
                return PartialView("_AddVendorTaxRate", new ItemTaxRatesDetailViewModel());
            }
        }

        public IActionResult SaveOrUpdateVendorTaxRate(ItemTaxRatesDetailViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                return PartialView("_VendorTaxRate", request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemCodes - SaveOrUpdateVendorTaxRate  {ex.Message}");
                return Json(response);
            }
        }


    }
}
