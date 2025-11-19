using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("api/login")]   // Modern standard (industry best practice)
    [Route("Login")]       // Legacy route (backward compatibility with production)
    [ApiController]
    public class LogInController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<LogInController> _logger;
        private readonly IUserRepo _userRepo;
        private readonly IJwtHelper _jwtHelper;

        public LogInController(ILogger<LogInController> logger, IUserRepo userRepo, IJwtHelper jwtHelper)
        {
            _logger = logger;
            _userRepo = userRepo;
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
        public async Task<IActionResult> Login([FromBody] SignInViewModel request)
        {
            _logger.LogInformation("[DEBUGGER:] API Login endpoint hit");
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                _logger.LogInformation("[DEBUGGER:] Request EmailId: {EmailId}, Has Password: {HasPassword}",
                    request?.EmailId, !string.IsNullOrEmpty(request?.Password));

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

                _logger.LogInformation("[DEBUGGER:] Calling UserRepo.LoginAsync");
                var result = await _userRepo.LoginAsync(request);

                // Fix CS1973 error: Split ternary operator to avoid dynamic type
                string isNullText = result == null ? "NULL" : "NOT NULL";
                bool hasData = result?.Data != null;
                _logger.LogInformation("[DEBUGGER:] UserRepo result: {IsNull}, Has Data: {HasData}",
                    isNullText, hasData);

                if (result != null && result.Data != null)
                {
                    _logger.LogInformation("[DEBUGGER:] Generating JWT token");
                    var tokenString = _jwtHelper.GenerateJSONWebToken(result.Data);
                    response.Data = new LoginSuccessResponse { Token = tokenString, UserRepoApiResponseModel = result };
                    response.Message = "Login Successfully";
                    _logger.LogInformation("[DEBUGGER:] Login successful, token generated");
                }
                else
                {
                    _logger.LogWarning("[DEBUGGER:] Login failed - Email or Password is wrong");
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Email or Password is Wrong.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DEBUGGER:] Login exception: {Message}", ex.Message);
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }

            _logger.LogInformation("[DEBUGGER:] Returning response with Code: {Code}, Message: {Message}",
                response.Code, response.Message);
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
