using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Claims;

namespace Rogue.Web.Areas.Vendor.Controllers
{
    [Area("Vendor")]
    public class LogInController : Controller
    {
        private readonly ILogger<LogInController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public LogInController(ILogger<LogInController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [Obsolete]
        public async Task<IActionResult> Login(SignInViewModel request)
        {
            string IpAddress = string.Empty;
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    IpAddress = ip.ToString();
                }
            }
            request.IPAddress = IpAddress;
            ApiResponseModel response = new ApiResponseModel();
            //try
            //{
            string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
            response = await _apiHelper.PostAsync("VendorLogin", requestBody, null);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                VendorLoginSuccessResponse loginResponse = JsonConvert.DeserializeObject<VendorLoginSuccessResponse>(response.Data.ToString());
                if (!string.IsNullOrEmpty(loginResponse.Token))
                {
                    //var aa= JsonConvert.DeserializeObject<ApiResponseModel>(loginResponse.UserRepoApiResponseModel.ToString());

                    var claims = new List<Claim>()
                        {
                            new Claim("UserId",loginResponse.Id.ToString()),
                            new Claim("FullName",loginResponse.VendorName),
                            new Claim("Email",loginResponse.Email.ToLower().ToString()),
                            new Claim("Token",loginResponse.Token),
                            new Claim("Role","Vendor")
                        };
                    //var identity = new ClaimsIdentity(claims, DefaultAuthenticationTypes.ApplicationCookie);
                    ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    ClaimsPrincipal principal = new ClaimsPrincipal(identity);

                    #region Session
                    VendorSession.UserID = loginResponse.Id;
                    VendorSession.Email = loginResponse.Email.ToLower().ToString();
                    VendorSession.FullName = loginResponse.VendorName;
                    VendorSession.Token = loginResponse.Token;
                    #endregion

                    HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties { IsPersistent = true });
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            else
            {
                return Json(response);
            }
            //}
            //catch (Exception ex)
            //{
            //    response.Code = (int)HttpStatusCode.InternalServerError;
            //    response.Message = ex.Message;
            //    return Json(response);
            //}
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveOrUpdate(string ForgetEmail)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("VendorForgotPassword/ForgetPassword?ForgetEmail=" + ForgetEmail);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    //response = JsonConvert.DeserializeObject<ApiResponseModel>(response.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"LogIn - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        public IActionResult Unauthorize()
        {
            return View();
        }
        public IActionResult Logout()
        {
            try
            {
                HttpContext.Session.Clear();
                HttpContext.SignOutAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return RedirectToAction("Index");
        }
    }
}
