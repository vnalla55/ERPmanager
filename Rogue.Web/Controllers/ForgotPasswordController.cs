using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Helpers;
using System;
using System.Net;

namespace Rogue.Web.Controllers
{
    public class ForgotPasswordController : Controller
    {
        private readonly ILogger<ForgotPasswordController> _logger;
        private readonly IApiHelper _apiHelper;

        public ForgotPasswordController(ILogger<ForgotPasswordController> logger, IApiHelper apiHelper)
        {
            _logger = logger;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the main view for the associated controller.
        /// </summary>
        /// <returns>
        /// The view for the default action of the controller. Typically, this returns the default view associated with the controller.
        /// </returns>
        /// <remarks>
        /// This method is typically used to display the initial page or dashboard of the application. It does not perform any data retrieval
        /// or processing; it simply renders the view associated with the `Index` action.
        /// </remarks>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Displays the view for changing or resetting a user's password.
        /// </summary>
        /// <param name="token">A token used to verify the password reset request.</param>
        /// <param name="IsChange">A flag indicating whether the action is for changing an existing password or for resetting a password.</param>
        /// <returns>
        /// The view for changing or resetting the password, populated with a <see cref="ResetPasswordViewModel"/> that includes the token
        /// and the flag indicating the type of action.
        /// </returns>
        /// <remarks>
        /// This method is used to present the password change or reset form to the user. The token is used to verify the password reset
        /// request, and the <paramref name="IsChange"/> parameter determines if the view should be tailored for a password change or reset.
        /// </remarks>
        public IActionResult ChangePassword(string token, bool IsChange = false)
        {
            ResetPasswordViewModel resetPasswordViewModel = new ResetPasswordViewModel
            {
                EncryptString = token,
                IsChangePassword = IsChange
            };
            return View(resetPasswordViewModel);
        }

        /// <summary>
        /// Handles the process of resetting or changing a user's password based on the provided view model.
        /// </summary>
        /// <param name="request">The <see cref="ResetPasswordViewModel"/> containing the information required for resetting or changing the password.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the password reset or change operation. The response includes status code and message.
        /// </returns>
        /// <remarks>
        /// If <paramref name="request.IsChangePassword"/> is true, the method will call the "UserForgotPassword/ResetPassword" endpoint to reset
        /// the password. Otherwise, it will call the "UserSetPassword/SetPassword" endpoint to set a new password. This method does not require
        /// the user to be authenticated as it operates based on the token provided in the request.
        /// </remarks>
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                //var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                if (request.IsChangePassword)
                {
                    response = await _apiHelper.PostAsync("UserForgotPassword/ResetPassword", requestBody);
                }
                else
                {
                    response = await _apiHelper.PostAsync("UserSetPassword/SetPassword", requestBody);
                }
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
