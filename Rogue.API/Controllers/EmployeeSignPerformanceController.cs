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
    public class EmployeeSignPerformanceController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<EmployeeSignPerformanceController> _logger;
        private readonly IUserRepo _userRepo;

        public EmployeeSignPerformanceController(ILogger<EmployeeSignPerformanceController> logger, IUserRepo userRepo)
        {
            _logger = logger;
            _userRepo = userRepo;
        }
        #endregion


        /// <summary>
        /// Get employee peformance data by perticular user id in database.
        /// </summary>
        /// <param name="prId">The Users identifier(encrypted string).</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the prId is empty or no value.
        /// - A 404 status code if the prId is invalid.
        /// - A 200 status code if the retrieval is successful, with the employee peformance data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet("GetUserPerformanceReview")]
        public IActionResult GetUserPerformanceReview(string prId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(prId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                string decryptId = CommonMethods.Decrypt(prId);
                response = _userRepo.GetUserPerformanceReview(Guid.Parse(decryptId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"UserForgotPasswordController ForgetPassword - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region SaveUserPerformanceReview

        /// <summary>
        /// Insert or update performance review detail in database.
        /// </summary>
        /// <param name="request"> <see cref="UserPerformanceReviewViewModel"/>The UserPerformanceReview model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update performance review detail message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveUserPerformanceReview")]
        public IActionResult SaveUserPerformanceReview([FromBody] UserPerformanceReviewViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.StartsFromDate == null || request.EndToDate == null || request.SupervisorSignDate == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _userRepo.SaveUserPerformanceReview(request, true);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController SaveUserPerformanceReview - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

    }
}
