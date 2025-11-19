using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Net;

namespace Rogue.Web.Areas.Vendor.Controllers
{
    [Area("Vendor")]
    public class ForgotPasswordController : Controller
    {
        private readonly ILogger<ForgotPasswordController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ForgotPasswordController(ILogger<ForgotPasswordController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ChangePassword(string token)
        {
            ResetPasswordViewModel resetPasswordViewModel = new ResetPasswordViewModel();
            resetPasswordViewModel.EncryptString = token;
            return View(resetPasswordViewModel);
        }

        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                //var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("VendorForgotPassword/ResetPassword", requestBody);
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
                _logger.LogError($"ForgotPassword - ResetPassword  {ex.Message}");
                return Json(response);
            }
        }
    }
}
