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
        [Route("GetAllJobTicketCategory")]
        public IActionResult GetAllJobTicketCategory([FromBody] SearchRequestModel request)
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


        #region Add

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketCategoryRepo.Add();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a lease location based on the provided information.
        /// </summary>
        /// <param name="request">The lease location view model containing details to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided data is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if a duplicate lease location name is detected.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful save or update, returns the result of the save operation in the response data.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] JobTicketCategoryViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Name))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                //var isDuplicate = _leaseLocationRepo.IsDuplicateLeaseLocation(request.LeaseLocationName, request.LeaseLocationId, request.CustomerId);
                //if (isDuplicate)
                //{
                //    response.Code = (int)HttpStatusCode.AlreadyReported;
                //    response.Message = $"Record already exists! Choose Different Customer or Lease Location.";

                //    return StatusCode(response.Code, response);
                //}
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id > 0)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _jobTicketCategoryRepo.SaveJobTicketCategory(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get afenumber by perticular afe number id from database.
        /// </summary>
        /// <param name="jobticketcategoryId">The AFENumber identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the afeNumberId is empty or null.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the AFENumber data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketCategoryRepo.GetJobTicketCategory(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


    }
}
