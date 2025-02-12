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
    public class VendorForgotPasswordController : ControllerBase
    {
        //Vendor Portal/Panel Controller 
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<VendorForgotPasswordController> _logger;
        private readonly IVendorRepo _vendorRepo;
        private readonly IConfiguration _config;
        private readonly IEmailHelper _emailHelper;


        public VendorForgotPasswordController(ILogger<VendorForgotPasswordController> logger, IVendorRepo vendorRepo, IConfiguration iConfig, IEmailHelper emailHelper)
        {
            _logger = logger;
            _vendorRepo = vendorRepo;

            _config = iConfig;
            _emailHelper = emailHelper;
        }
        #endregion

        /// <summary>
        /// Initiates the password reset process by sending a password recovery email to the specified address.
        /// </summary>
        /// <param name="ForgetEmail">The email address of the vendor requesting a password reset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with a success message and URL if the email is valid and the mail is sent successfully.
        /// - A 400 status code if the email is invalid or not found.
        /// - A 403 status code if sending the email fails.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet("ForgetPassword")]
        public IActionResult ForgetPassword(string ForgetEmail)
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
                bool isVendorEmailExist = _vendorRepo.IsVendorEmailValid(ForgetEmail);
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
                        <br/><a href = " + webBaseUrl + "/Vendor/ForgotPassword/ChangePassword?token=" + URL + "> Click here to reset your password.</a>";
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
                _logger.LogError($"VendorForgotPasswordController ForgetPassword - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        /// <summary>
        /// Resets the password for a vendor based on the provided encrypted string and new password.
        /// </summary>
        /// <param name="request">The reset password request containing the new password and the encrypted string.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the password is reset successfully.
        /// - A 400 status code if the request parameters are invalid.
        /// - A 408 status code if the request has timed out.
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
                response = _vendorRepo.ResetPassword(email, request.NewPassword);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"VendorForgotPasswordController ResetPassword - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
