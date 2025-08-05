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
        //public IActionResult Login([FromBody] SignInViewModel request)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        if (request == null || string.IsNullOrEmpty(request.Password))
        //        {
        //            response.Code = (int)HttpStatusCode.BadRequest;
        //            response.Message = CommonString.InvalidInputValues;

        //            return StatusCode(response.Code, response);
        //        }
        //        if (string.IsNullOrEmpty(request.EmailId))
        //        {
        //            response.Code = (int)HttpStatusCode.BadRequest;
        //            response.Message = "Please provide EmailId Or UserName.";

        //            return StatusCode(response.Code, response);
        //        }
        //        var result = _userRepo.Login(request);
        //        if (result != null && result.Data != null)
        //        {
        //            var tokenString = _jwtHelper.GenerateJSONWebToken(result.Data);
        //            response.Data = new LoginSuccessResponse { Token = tokenString, UserRepoApiResponseModel = result };
        //            response.Message = "Login Successfully";
        //        }
        //        else
        //        {
        //            response.Code = (int)HttpStatusCode.BadRequest;
        //            response.Message = "Email or Password is Wrong.";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;

        //        _logger.LogError($"LogInController Login - {ex}");
        //    }
        //    return StatusCode(response.Code, response);
        //}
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

                    
                    var tenants = _masterUserRepo.GetTenantsForUser(((UserModel)result.Data).ID);

                    response.Data = new
                    {
                        Token = tokenString,
                        User = result.Data,
                        Tenants = tenants
                    };
                    response.Message = "Login Successful";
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

        [Authorize]
        [HttpPost("LoadTenantUserData")]
        public IActionResult LoadTenantUserData([FromBody] Guid tenantId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                // Master user id comes from MasterDB login
                var masterUserId = Guid.Parse(User.FindFirst("UserId").Value);

                // Load tenant-specific data
                var tenantUser = _userRepo.LoadTenantUserData(masterUserId, tenantId);

                if (tenantUser == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "User not found in tenant database.";
                    return StatusCode(response.Code, response);
                }

                // Generate JWT with TenantId + Roles + Menu
                var tokenString = _jwtHelper.GenerateJSONWebToken(tenantUser);

                response.Data = new
                {
                    Token = tokenString,
                    User = tenantUser,
                    TenantId = tenantId
                };
                response.Message = "Tenant data loaded successfully";
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Error while loading tenant data";
                _logger.LogError($"LogInController LoadTenantUserData - {ex}");
            }

            return StatusCode(response.Code, response);
        }
    }
}
