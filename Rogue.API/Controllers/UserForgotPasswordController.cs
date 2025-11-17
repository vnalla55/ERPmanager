using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserForgotPasswordController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<UserForgotPasswordController> _logger;
        private readonly IUserRepo _userRepo;
        private readonly IConfiguration _config;
        private readonly IEmailHelper _emailHelper;

        public UserForgotPasswordController(ILogger<UserForgotPasswordController> logger, IUserRepo userRepo, IConfiguration iConfig, IEmailHelper emailHelper)
        {
            _logger = logger;
            _userRepo = userRepo;
            _config = iConfig;
            _emailHelper = emailHelper;
        }
        #endregion

        /// <summary>
        /// Initiates a password reset process by sending a reset link to the user's email address.
        /// </summary>
        /// <param name="ForgetEmail">The email address associated with the user account for which the password needs to be reset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with a message indicating that the reset link has been sent if successful.
        /// - A 400 status code if the email is invalid or not found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet("ForgotPassword")]
        public IActionResult ForgotPassword(string ForgetEmail)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(ForgetEmail))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                bool isVendorEmailExist = _userRepo.IsUserEmailValid(ForgetEmail);
                if (!isVendorEmailExist)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.NoRecordFound;
                    return StatusCode(response.Code, response);
                }
                string webBaseUrl = _config.GetValue<string>("WebBaseUrl");

                string strValid = ForgetEmail + "`" + DateTime.UtcNow.AddHours(5).ToString();
                string URL = CommonMethods.Encrypt(strValid);

                string body = @"Hello,<br /><br /><b>Please click the following link to reset your password</b>
                        <br/><a href = " + webBaseUrl + "/ForgotPassword/ChangePassword?token=" + URL + "&IsChange=" + true + "> Click here to reset your password.</ a > ";

                string subject = "Recover Password";

                if (_emailHelper.SendEmail(ForgetEmail, subject, body, "Rogue Energy Service"))
                {
                    response.Message = "Mail sent to your registered Email address.";
                    response.Data = URL;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = "Mail Sending failed.";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"UserForgotPasswordController ForgetPassword - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Resets the user password based on the provided encrypted token and new password.
        /// </summary>
        /// <param name="request">An instance of <see cref="ResetPasswordViewModel"/> containing:
        /// - NewPassword: The new password to be set.
        /// - EncryptString: The encrypted string containing email and timestamp for verification.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing:
        /// - A 200 status code with a success message if the password is successfully reset.
        /// - A 400 status code if the new password or encrypted string is invalid.
        /// - A 408 status code if the request is timed out due to the token expiration.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost("ResetPassword")]
        public IActionResult ResetPassword(ResetPasswordViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(request.NewPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(request.EncryptString))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                string MainEncrypt = CommonMethods.Decrypt(request.EncryptString);

                string email = MainEncrypt.Split('`')[0];

                string dtTime = MainEncrypt.Split('`')[1];

                DateTime validDateTime = Convert.ToDateTime(dtTime);

                if (DateTime.UtcNow > validDateTime)
                {
                    response.Code = (int)HttpStatusCode.RequestTimeout;
                    response.Message = "Request Timeout!!";
                    return StatusCode(response.Code, response);
                }
                response = _userRepo.ResetPassword(email, request.NewPassword);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"UserForgotPasswordController ResetPassword - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
