using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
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
    public class DashboardController : Controller
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public DashboardController(ILogger<DashboardController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        public async Task<IActionResult> Index()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("VendorDashBoard/GetVendorDashboardData", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorDashboardViewModel vendorDashboardViewModel = JsonConvert.DeserializeObject<VendorDashboardViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(vendorDashboardViewModel);
                }
                else
                {
                    return View(new VendorDashboardViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Dashboard - Index  {ex.Message}");
                return View(new VendorDashboardViewModel());
            }
        }

    }
}
