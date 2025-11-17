using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Net;
using System;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectOverviewController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ProjectOverviewController> _logger;
        private readonly IProjectOverviewRepo _projectOverViewRepo;

        public ProjectOverviewController(ILogger<ProjectOverviewController> logger, IProjectOverviewRepo projectOverViewRepo)
        {
            _logger = logger;
            _projectOverViewRepo = projectOverViewRepo;
        }
        #endregion

        #region Get Gross Profit By Project

        /// <summary>
        /// Get Gross Profit By Project
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with Gross Profit By Project if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetGrossProfitByProject")]
        public IActionResult GetGrossProfitByProject([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _projectOverViewRepo.GetGrossProfitByProject(request);
                if (response != null)
                {
                    response.Data = response.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectOverviewController GetGrossProfitByProject - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Cost By Project
        /// <summary>
        /// Get Cost By Project
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with Cost By Project if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetCostByProject")]
        public IActionResult GetCostByProject([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _projectOverViewRepo.GetCostByProject(request);
                if (response != null)
                {
                    response.Data = response.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectOverviewController GetCostByProject - {ex}");
            }
            return StatusCode(response.Code, response);
        } 
        #endregion

        #region Get Status By Project

        /// <summary>
        /// Get Status By Project
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with Gross Profit By Project if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetStatusByProject")]
        public IActionResult GetStatusByProject([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _projectOverViewRepo.GetStatusByProject(request);
                if (response != null)
                {
                    response.Data = response.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectOverviewController GetStatusByProject - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
