using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using SixLabors.ImageSharp.ColorSpaces.Conversion;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        public HomeController(ILogger<HomeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }

        /// <summary>
        /// Displays the login page or redirects to the dashboard if the user is already authenticated.
        /// </summary>
        /// <param name="returnUrl">Optional. A URL to redirect to after a successful login.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that renders the login view if the user is not authenticated. 
        /// If the user is already authenticated, they are redirected to the dashboard.
        /// </returns>
        /// <remarks>
        /// This method checks if the user is already logged in by verifying session and claims information. 
        /// If the user is authenticated, they are redirected to the dashboard. If a return URL is provided, 
        /// it sets it in the <see cref="SignInViewModel"/>. 
        /// If login credentials are stored in cookies, it decrypts and populates them into the view model. 
        /// If no credentials or return URL are provided, it returns an empty login view model.
        /// </remarks>
        public IActionResult Index(string returnUrl = "")
        {
            //working code
            //string imageUrl = "/images/NoImage103x52.png"; //default value set
            //ApiResponseModel response = _apiHelper.GetAsync("CompanyLogo/GetLogoImageUrl", null);
            //if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            //{
            //    imageUrl = response.Data.ToString();
            //}
            //else
            //{
            //    imageUrl = "/images/NoImage103x52.png";  //default value set
            //}
            //UserSession.CompanyProfile = imageUrl;

            if (TempData["SignOutMessage"] != null)
                ViewBag.SignOutMessage = (string)TempData["SignOutMessage"];
            if (UserSession.UserID != null && UserSession.UserID != Guid.Empty && !string.IsNullOrWhiteSpace(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity)))
            {
                return RedirectToAction("Index", "Dashboard");
            }
            if (!string.IsNullOrWhiteSpace(returnUrl))
            {
                SignInViewModel signInViewModel = new SignInViewModel();
                signInViewModel.ReturnUrl = returnUrl;
            }

            if (Request.Cookies["UserName"] != null && Request.Cookies["Password"] != null)
            {
                SignInViewModel signInViewModel = new SignInViewModel
                {
                    EmailId = CommonMethods.Decrypt(Request.Cookies["UserName"].ToString()),
                    Password = CommonMethods.Decrypt(Request.Cookies["Password"].ToString()),
                    IsRemember = true
                };
                return View(signInViewModel);
            }



            return View(new SignInViewModel());
        }

        /// <summary>
        /// Handles user login by validating credentials and establishing authentication.
        /// </summary>
        /// <param name="request">The sign-in view model containing user credentials and optional parameters.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON response indicating the result of the login attempt. 
        /// On successful login, it returns a JSON response with a redirection URL if provided. 
        /// Otherwise, it returns the JSON response from the login API call.
        /// </returns>
        /// <remarks>
        /// This method retrieves the user's IP address, serializes the login request, and sends it to the login API. 
        /// If the login is successful, it creates claims based on the user information and sets up authentication cookies. 
        /// The method also handles cookie persistence based on the user's "Remember Me" option. 
        /// If a return URL is specified, it returns that URL as part of the JSON response.
        /// This method is marked as obsolete and may be subject to deprecation in future versions.
        /// </remarks>
        //[HttpPost]
        //[Obsolete]
        //public async Task<IActionResult> Login(SignInViewModel request)
        //{
        //    string IpAddress = string.Empty;
        //    var host = Dns.GetHostEntry(Dns.GetHostName());
        //    foreach (var ip in host.AddressList)
        //    {
        //        if (ip.AddressFamily == AddressFamily.InterNetwork)
        //        {
        //            IpAddress = ip.ToString();
        //        }
        //    }
        //    request.IPAddress = IpAddress;
        //    _ = new ApiResponseModel();
        //    //try
        //    //{
        //    string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
        //    ApiResponseModel response = _apiHelper.PostAsync("Login", requestBody, null);
        //    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //    {
        //        LoginSuccessResponse loginResponse = JsonConvert.DeserializeObject<LoginSuccessResponse>(response.Data.ToString());
        //        if (!string.IsNullOrEmpty(loginResponse.Token))
        //        {
        //            //var aa= JsonConvert.DeserializeObject<ApiResponseModel>(loginResponse.UserRepoApiResponseModel.ToString());
        //            UserModel usermodel = JsonConvert.DeserializeObject<UserModel>(loginResponse.UserRepoApiResponseModel.Data.ToString());

        //            var claims = new List<Claim>()
        //            {
        //                new Claim("UserId",usermodel.ID.ToString()),
        //                new Claim("FullName",usermodel.FirstName+" "+usermodel.LastName),
        //                new Claim("Email",usermodel.EmailId.ToLower().ToString()),
        //                new Claim("Token",loginResponse.Token),
        //                new Claim("Profile",usermodel.ProfilePhoto),
        //                new Claim("Role","RogueUser")
        //            };

        //            if (request.IsRemember)
        //            {
        //                CookieOptions cookie = new CookieOptions
        //                {
        //                    Expires = DateTimeOffset.UtcNow.AddMonths(1),
        //                    HttpOnly = true,
        //                    Secure = true
        //                };
        //                Response.Cookies.Append("UserName", CommonMethods.Encrypt(usermodel.EmailId), cookie);
        //                Response.Cookies.Append("Password", CommonMethods.Encrypt(request.Password), cookie);
        //            }
        //            else
        //            {
        //                Response.Cookies.Delete("UserName");
        //                Response.Cookies.Delete("Password");
        //            }
        //            #region Session
        //            UserSession.UserID = usermodel.ID;
        //            UserSession.Email = usermodel.EmailId.ToLower().ToString();
        //            UserSession.Token = loginResponse.Token;
        //            UserSession.FullName = usermodel.FirstName + " " + usermodel.LastName;
        //            UserSession.Profile = usermodel.ProfilePhoto;
        //            UserSession.MenuPermissions = usermodel.MenuPermissions;
        //            UserSession.UserRoles = usermodel.userRoles;
        //            UserSession.CompanyProfile = usermodel.AppConfigLogo;
        //            UserSession.ThemeColor = usermodel.AppConfigThemeColor;
        //            #endregion
        //            //var identity = new ClaimsIdentity(claims, DefaultAuthenticationTypes.ApplicationCookie);
        //            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        //            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

        //            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties { IsPersistent = true });

        //            if (!string.IsNullOrWhiteSpace(request.ReturnUrl))
        //            {
        //                response.Code = 2000;
        //                response.Data = request.ReturnUrl;
        //            }

        //            return Json(response);
        //        }
        //        else
        //        {
        //            return Json(response);
        //        }
        //    }
        //    else
        //    {
        //        return Json(response);
        //    }
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    response.Code = (int)HttpStatusCode.InternalServerError;
        //    //    response.Message = ex.Message;
        //    //    return Json(response);
        //    //}
        //}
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

            string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
            ApiResponseModel response = _apiHelper.PostAsync("Login", requestBody, null);

            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                var loginResponse = JsonConvert.DeserializeObject<LoginSuccessResponse>(response.Data.ToString());

                if (!string.IsNullOrEmpty(loginResponse.Token))
                {
                    UserModel usermodel = loginResponse.User;

                    // Claims
                    var claims = new List<Claim>
            {
                new Claim("UserId", usermodel.ID.ToString()),
                new Claim("FullName", usermodel.FirstName + " " + usermodel.LastName),
                new Claim("Email", usermodel.EmailId.ToLower()),
                new Claim("Token", loginResponse.Token),
                new Claim("Profile", usermodel.ProfilePhoto),
                new Claim("Role", "RogueUser")
            };

                    // Remember Me cookies
                    if (request.IsRemember)
                    {
                        CookieOptions cookie = new CookieOptions
                        {
                            Expires = DateTimeOffset.UtcNow.AddMonths(1),
                            HttpOnly = true,
                            Secure = true
                        };
                        Response.Cookies.Append("UserName", CommonMethods.Encrypt(usermodel.EmailId), cookie);
                        Response.Cookies.Append("Password", CommonMethods.Encrypt(request.Password), cookie);
                    }
                    else
                    {
                        Response.Cookies.Delete("UserName");
                        Response.Cookies.Delete("Password");
                    }

                    // User session (tenant not set yet)
                    UserSession.UserID = usermodel.ID;
                    UserSession.Email = usermodel.EmailId.ToLower();
                    UserSession.Token = loginResponse.Token;
                    UserSession.FullName = usermodel.FirstName + " " + usermodel.LastName;
                    UserSession.Profile = usermodel.ProfilePhoto;
                    UserSession.MenuPermissions = usermodel.MenuPermissions;
                    UserSession.UserRoles = usermodel.userRoles;
                    UserSession.CompanyProfile = usermodel.AppConfigLogo;
                    UserSession.ThemeColor = usermodel.AppConfigThemeColor;

                    // Sign-in user
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                        new AuthenticationProperties { IsPersistent = true });

                    // Store tenants in TempData for TenantController
                    TempData["Tenants"] = JsonConvert.SerializeObject(loginResponse.Tenants);

                    return Json(new
                    {
                        Code = 200,
                        Message = "Login Successful",
                        RedirectUrl = Url.Action("SelectTenant", "Tenant")
                    });
                }
            }

            return Json(response);
        }

        /// <summary>
        /// Displays the view for users to initiate a password recovery process.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that renders the "ForgotPassword" view.
        /// </returns>
        /// <remarks>
        /// This method is used to present a user interface where users can enter their email address or username 
        /// to request a password reset. It does not perform any actions or validations itself but simply returns 
        /// the view that allows users to start the password recovery process.
        /// </remarks>
        public IActionResult ForgotPassword()
        {
            return View();
        }

        /// <summary>
        /// Handles the process of requesting a password reset for a given email address.
        /// </summary>
        /// <param name="ForgetEmail">The email address associated with the account for which a password reset is requested.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON response indicating the result of the password reset request.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the "UserForgotPassword/ForgotPassword" endpoint with the provided email address.
        /// If the request is successful and the response is valid, it returns the response as JSON. If there are any errors,
        /// the method handles exceptions and returns an error response. The method does not include the token value for authentication
        /// as it uses an unauthenticated endpoint for processing password reset requests.
        /// </remarks>
        [HttpPost]
        public IActionResult SaveOrUpdate(string ForgetEmail)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.GetAsync("UserForgotPassword/ForgotPassword?ForgetEmail=" + ForgetEmail);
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

        /// <summary>
        /// Displays the unauthorized access view.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> that returns the view for unauthorized access.
        /// </returns>
        /// <remarks>
        /// This method is used to present a view to the user when they attempt to access a resource or perform an action
        /// for which they do not have the necessary permissions. It typically displays a message indicating that the user
        /// is not authorized to view the requested content.
        /// </remarks>
        public IActionResult Unauthorize()
        {
            return View();
        }

        /// <summary>
        /// Logs the user out by clearing the session and signing out of authentication.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> that redirects the user to the <c>Index</c> action of the current controller.
        /// </returns>
        /// <remarks>
        /// This method clears the user's session and signs them out of the authentication scheme. After logging out,
        /// the user is redirected to the <c>Index</c> action, which is usually the login or home page.
        /// If an exception occurs during the logout process, it is logged, but the user will still be redirected
        /// to the <c>Index</c> action.
        /// </remarks>
        public IActionResult Logout()
        {
            try
            {
                var companyProfile = UserSession.CompanyProfile;
                HttpContext.Session.Clear();
                HttpContext.SignOutAsync();
                UserSession.CompanyProfile = companyProfile;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return RedirectToAction("Index");
        }

        public IActionResult GetSessionTimeout()
        {
            //var sessionTimeout = _configuration.GetValue<int>("SessionTimeOut");
            var sessionTimeout = !string.IsNullOrEmpty(_configuration.GetSection("SessionTimeOut").Value) ?
               (_configuration.GetSection("SessionTimeOut").Value) : "1440";
            //var sessionTimeoutWarning = _configuration.GetValue<int>("SessionTimeOutWarning");
            var sessionTimeoutWarning = !string.IsNullOrEmpty(_configuration.GetSection("SessionTimeOutWarning").Value) ?
               (_configuration.GetSection("SessionTimeOutWarning").Value) : "3";
            return Ok(new { sessionTimeout = sessionTimeout, sessionTimeoutWarning = sessionTimeoutWarning });
        }

    }
}
