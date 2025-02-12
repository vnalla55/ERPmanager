using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController] //Vendor Panel Controller 
    [Authorize]
    public class VendorProfileController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<UserController> _logger;
        private readonly IVendorRepo _vendorRepo;
        private readonly IVendorClaimHelper _vendorClaimsHelper;


        public VendorProfileController(ILogger<UserController> logger, IVendorRepo vendorRepo, IVendorClaimHelper vendorClaimsHelper)
        {
            _logger = logger;
            _vendorRepo = vendorRepo;
            _vendorClaimsHelper = vendorClaimsHelper;
        }
        #endregion

        #region Change Password
        /// <summary>
        /// Changes the password for the current vendor.
        /// </summary>
        /// <param name="request">The request model containing the old and new passwords.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with a success message if the password is changed successfully.
        /// - A 400 status code if validation fails.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("ChangePassword")]
        public IActionResult ChangePassword(ChangePasswordViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var vendorId = _vendorClaimsHelper.GetVendorIdFromClaims(User.Identity as ClaimsIdentity);
                if (request == null || vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(request.OldPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please Enter Old Password.";

                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(request.NewPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please Enter New Password.";

                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(request.ConfirmPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please Enter Confirm Password.";

                    return StatusCode(response.Code, response);
                }
                if (request.NewPassword != request.ConfirmPassword)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = $"New password and confirm password do not match.";

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.ChangePassword(request, vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorProfileController ChangePassword - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
