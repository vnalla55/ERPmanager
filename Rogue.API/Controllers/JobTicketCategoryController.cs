using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class JobTicketCategoryController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<JobTicketCategoryController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IJobTicketCategoryRepo _jobTicketCategoryRepo;

        public JobTicketCategoryController(ILogger<JobTicketCategoryController> logger, IJobTicketCategoryRepo jobTicketCategoryRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _jobTicketCategoryRepo = jobTicketCategoryRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllJobTicketCategory

        /// <summary>
        /// Get all afenumbers from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all afenumbers if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllJobTicketCategories")]
        public IActionResult GetAllJobTicketCategories([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketCategoryRepo.GetAllJobTicketCategories(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketCategoryController GetAllJobTicketCategories - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
