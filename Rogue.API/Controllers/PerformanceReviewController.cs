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
    [ApiController]
    [Authorize]
    public class PerformanceReviewController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<PerformanceReviewController> _logger;
        private readonly IPerformanceReviewCriteriaRepo _performanceReviewCriteriaRepo;
        private readonly IClaimsHelper _claimsHelper;

        public PerformanceReviewController(ILogger<PerformanceReviewController> logger, IPerformanceReviewCriteriaRepo performanceReviewCriteriaRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _performanceReviewCriteriaRepo = performanceReviewCriteriaRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Get All Performance Review Criteria
        /// <summary>
        /// Retrieves all performance review criteria based on the specified search parameters.
        /// </summary>
        /// <param name="request">The search parameters for retrieving performance review criteria.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the performance review criteria based on the search request.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the criteria.
        /// </returns>
        [HttpPost]
        [Route("GetAllPerformanceReviewCriteria")]
        public IActionResult GetAllPerformanceReviewCriteria([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _performanceReviewCriteriaRepo.GetAllPerformanceReviewCriteria(request);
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

                _logger.LogError($"PerformanceReviewController GetAllPerformanceReviewCriteria - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves the performance review criteria based on the provided data.
        /// </summary>
        /// <param name="request">The data for the performance review criteria to be saved.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required data.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while saving the data.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] PerformanceReviewCriteriaViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Title))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _performanceReviewCriteriaRepo.SavePerformanceReviewCriteria(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerformanceReviewController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a performance review criteria for editing based on the provided identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the performance review criteria to be retrieved.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the details of the performance review criteria.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided identifier is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the details.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _performanceReviewCriteriaRepo.GetPerformanceReviewCriteria(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerformanceReviewController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a performance review criteria based on the provided identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the performance review criteria to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided identifier is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while deleting the criteria.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _performanceReviewCriteriaRepo.DeletePerformanceReviewCriteria(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerformanceReviewController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetTitleFilter
        /// <summary>
        /// Retrieves a list of title filters for performance review criteria.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the response with the list of title filters.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the data.
        /// </returns>
        [HttpGet]
        [Route("GetTitleFilter")]
        public IActionResult GetTitleFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _performanceReviewCriteriaRepo.GetTitleFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PerformanceReviewController GetTitleFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
