using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using Rogue.Common.Models;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.Web.Controllers
{
    public class TenantController : Controller
    {
        private readonly ILogger<TenantController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IWebHostEnvironment _env;

        public TenantController(ILogger<TenantController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IWebHostEnvironment env)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _env = env;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            var responseGrid = _apiHelper.GetAsync("MasterCommon/GetGridViewColumnDynamic?gridName=TenantManagement", tokenValue);
            if (responseGrid.Code == (int)HttpStatusCode.OK && responseGrid.Data != null)
            {
                List<MasterGridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<MasterGridViewColumnDynamicViewModel>>(responseGrid.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }

            return View();
        }

        [HttpPost]
        public IActionResult GetAllCompany([DataSourceRequest] DataSourceRequest request, string SearchText, long roleId = 0)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    roleId = roleId
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = _apiHelper.PostAsync("Tenant/GetAllTenant", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TenantModelData userListModel = JsonConvert.DeserializeObject<TenantModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    List<TenantViewModel> objDataResponse = userListModel.Data;
                    var result = new DataSourceResult() { Data = objDataResponse, Total = userListModel.Total };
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

                _logger.LogError($"User - GetAllUsers  {ex.Message}");
                return Json(response);
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TenantController - Add  {ex.Message}");
                return View();
            }
        }

        [HttpGet]
        public IActionResult SelectTenant(List<TenantViewModel> tenants)
        {
            return View(tenants);
        }

        [HttpPost]
        public async Task<IActionResult> SetTenant(Guid tenantId)
        {
            // Add TenantId to claims
            var claims = new List<Claim>(User.Claims)
            {
                new Claim("TenantId", tenantId.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // Save in session
            UserSession.TenantId = tenantId;

            return RedirectToAction("Index", "Dashboard");
        }
    }
}
