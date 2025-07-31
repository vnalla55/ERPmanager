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
    public class LogInController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<LogInController> _logger;
        private readonly IUserRepo _userRepo;
        private readonly IMasterUserRepo _masterUserRepo;
        private readonly IJwtHelper _jwtHelper;

        public LogInController(ILogger<LogInController> logger, IUserRepo userRepo, IMasterUserRepo masterUserRepo, IJwtHelper jwtHelper)
        {
            _logger = logger;
            _userRepo = userRepo;
            _masterUserRepo = masterUserRepo;
            _jwtHelper = jwtHelper;
        }
        #endregion

        #region Login
        /// <summary>
        /// Authenticates a user based on the provided sign-in credentials and generates a JWT token if the login is successful.
        /// </summary>
        /// <param name="request">The sign-in credentials provided by the user, including EmailId and Password.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the login attempt.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid or authentication fails.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful login, returns a <see cref="LoginSuccessResponse"/> containing the JWT token and user details.
        /// </returns>
        [AllowAnonymous]
        [HttpPost]
        public IActionResult Login([FromBody] SignInViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Password))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(request.EmailId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please provide EmailId Or UserName.";

                    return StatusCode(response.Code, response);
                }
                var result = _userRepo.Login(request);
                if (result != null && result.Data != null)
                {
                    var tokenString = _jwtHelper.GenerateJSONWebToken(result.Data);
                    response.Data = new LoginSuccessResponse { Token = tokenString, UserRepoApiResponseModel = result };
                    response.Message = "Login Successfully";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Email or Password is Wrong.";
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

        //#region Login
        ///// <summary>
        ///// Authenticates a user based on the provided sign-in credentials and generates a JWT token if the login is successful.
        ///// </summary>
        ///// <param name="request">The sign-in credentials provided by the user, including EmailId and Password.</param>
        ///// <returns>
        ///// An <see cref="ApiResponseModel"/> representing the outcome of the login attempt.
        ///// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid or authentication fails.
        ///// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        ///// <br/>On successful login, returns a <see cref="LoginSuccessResponse"/> containing the JWT token and user details.
        ///// </returns>
        //[AllowAnonymous]
        //[HttpPost]
        //public IActionResult Login([FromBody] SignInViewModel request)
        //{
        //    var response = new ApiResponseModel();

        //    var result = _masterUserRepo.Login(request);
        //    if (result.Code == 200)
        //    {
        //        var token = _jwtHelper.GenerateJSONWebToken(result.Data);
        //        response.Data = new
        //        {
        //            Token = token,
        //            User = result.Data.User,
        //            Tenants = result.Data.Tenants  // send back list of tenants
        //        };
        //        response.Message = "Login successful";
        //    }
        //    else
        //    {
        //        response.Code = 400;
        //        response.Message = "Invalid login.";
        //    }

        //    return StatusCode(response.Code, response);
        //}
        //#endregion

    }
}
