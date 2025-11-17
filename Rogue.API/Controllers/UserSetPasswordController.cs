using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserSetPasswordController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<UserForgotPasswordController> _logger;
        private readonly IUserRepo _userRepo;

        public UserSetPasswordController(ILogger<UserForgotPasswordController> logger, IUserRepo userRepo)
        {
            _logger = logger;
            _userRepo = userRepo;
        }
        #endregion

        /// <summary>
        /// Sets a new password for a user based on the provided reset password request.
        /// </summary>
        /// <param name="request">An instance of <see cref="ResetPasswordViewModel"/> containing:
        /// - <c>NewPassword</c>: The new password to set.
        /// - <c>EncryptString</c>: An encrypted string used to identify the user.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the password is successfully set.
        /// - A 400 status code if any required input is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost("SetPassword")]
        public IActionResult SetPassword([FromBody] ResetPasswordViewModel request)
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
                string email = CommonMethods.Decrypt(request.EncryptString);
                response = _userRepo.SetPassword(email, request.NewPassword);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"UserSetPasswordController SetPassword - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
