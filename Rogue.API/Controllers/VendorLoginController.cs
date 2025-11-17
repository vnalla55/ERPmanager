using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    public class VendorLoginController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<VendorLoginController> _logger;
        private readonly IVendorRepo _vendorRepo;
        private readonly IJwtHelper _jwtHelper;

        public VendorLoginController(ILogger<VendorLoginController> logger, IVendorRepo vendorRepo, IJwtHelper jwtHelper)
        {
            _logger = logger;
            _vendorRepo = vendorRepo;
            _jwtHelper = jwtHelper;
        }
        #endregion

        #region Login
        /// <summary>
        /// Authenticates a vendor from vendor pannel and generates a JWT token.
        /// </summary>
        /// <param name="request">The login request model containing email and password.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with a success message and login details if authentication is successful.
        /// - A 400 status code if the request is invalid.
        /// - A 404 status code if the email or password is incorrect.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [AllowAnonymous]
        [HttpPost]
        public IActionResult Login([FromBody] SignInViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || !request.EmailId.IsValidEmail() || string.IsNullOrEmpty(request.Password))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _vendorRepo.Login(request);
                if (result != null && result.Data != null)
                {
                    var tokenString = _jwtHelper.GenerateJSONWebTokenForVendor(result.Data);

                    VendorLoginSuccessResponse vendorLoginSuccess = new VendorLoginSuccessResponse
                    {
                        Id = result.Data.Id,
                        VendorName = result.Data.VendorName,
                        Email = result.Data.Email,
                        Token = tokenString
                    };

                    response.Data = vendorLoginSuccess;
                    response.Message = "Login Successfully";
                }
                else
                {
                    response.Message = "Email or Password is Wrong.";
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LogInController Login - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
