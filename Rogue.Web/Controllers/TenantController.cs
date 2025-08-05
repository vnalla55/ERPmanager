using DocumentFormat.OpenXml.Office2016.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Operations;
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
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TenantController - Add  {ex.Message}");
                return View();
            }
        }

        [HttpPost]
        public IActionResult Create(TenantViewModel Request)
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string assignPayload = JsonConvert.SerializeObject(Request);

                var assignResponse = _apiHelper.PostAsync("Tenant/Save", assignPayload, tokenValue);

                if (assignResponse.Code == (int)HttpStatusCode.OK)
                {
                    return RedirectToAction("Index");
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TenantController - Add  {ex.Message}");
                return View();
            }
        }

        [HttpGet]
        public IActionResult Update(string Id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.GetAsync("Tenant/GetByTenantId?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TenantViewModel tenantData = JsonConvert.DeserializeObject<TenantViewModel>(response.Data.ToString());

                    return View("Update", tenantData);
                }
                else
                {
                    return View("Update", new TenantViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TenantController - Add  {ex.Message}");
                return View("Update", new TenantViewModel());
            }
        }

        [HttpPost]
        public IActionResult Update(TenantViewModel Request)
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string assignPayload = JsonConvert.SerializeObject(Request);

                var assignResponse = _apiHelper.PostAsync("Tenant/Save", assignPayload, tokenValue);

                if (assignResponse.Code == (int)HttpStatusCode.OK)
                {
                    return RedirectToAction("Index");
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TenantController - Add  {ex.Message}");
                return View();
            }
        }

        [HttpGet]
        public IActionResult Delete(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.DeleteAsync("Tenant/Delete?Id=" + Id, tokenValue);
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

                _logger.LogError($"UserController - Delete  {ex.Message}");
                return Json(response);
            }
        }

        [HttpGet]
        public IActionResult SelectTenant()
        {
            if (TempData["Tenants"] != null)
            {
                var tenants = JsonConvert.DeserializeObject<List<TenantViewModel>>(TempData["Tenants"].ToString());
                return View(tenants);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        //public async Task<IActionResult> SetTenant(Guid tenantId)
        //{
        //    var claims = new List<Claim>(User.Claims)
        //    {
        //        new Claim("TenantId", tenantId.ToString())
        //    };

        //    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        //    var principal = new ClaimsPrincipal(identity);

        //    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        //    // Save in session
        //    UserSession.TenantId = tenantId;

        //    return RedirectToAction("Index", "Dashboard");
        //}
        [HttpPost]
        public async Task<IActionResult> SetTenant(Guid tenantId)
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            // Call API to load tenant-specific user data
            var response = _apiHelper.PostAsync("Login/LoadTenantUserData", JsonConvert.SerializeObject(tenantId), tokenValue);

            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                var result = JsonConvert.DeserializeObject<dynamic>(response.Data.ToString());

                var user = JsonConvert.DeserializeObject<UserModel>(result.User.ToString());
                string tenantToken = result.Token;

                // Build NEW claims list (include both master claims + tenant claims)
                var claims = new List<Claim>
        {
            new Claim("UserId", user.ID.ToString()),
            new Claim("FullName", $"{user.FirstName} {user.LastName}"),
            new Claim("Email", user.EmailId?.ToLower() ?? string.Empty),
            new Claim("Profile", user.ProfilePhoto ?? string.Empty),
            new Claim("Token", tenantToken),
            new Claim("TenantId", tenantId.ToString()),
            new Claim("TenantName", user.TenantName ?? string.Empty)
        };

                // Add roles as claims
                if (user.userRoles != null)
                {
                    foreach (var role in user.userRoles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }
                }

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // Save session values for UI
                UserSession.TenantId = tenantId;
                UserSession.MenuPermissions = user.MenuPermissions;
                UserSession.UserRoles = user.userRoles;
                UserSession.CompanyProfile = user.AppConfigLogo;
                UserSession.ThemeColor = user.AppConfigThemeColor;

                return RedirectToAction("Index", "Dashboard");
            }

            TempData["Error"] = "Unable to load tenant data";
            return RedirectToAction("SelectTenant");
        }
    }
}
