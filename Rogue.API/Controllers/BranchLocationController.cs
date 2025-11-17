using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class BranchLocationController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<BranchLocationController> _logger;
        private readonly IBranchLocationRepo _branchLocationRepo;
        private readonly IClaimsHelper _claimsHelper;

        public BranchLocationController(ILogger<BranchLocationController> logger, IBranchLocationRepo branchLocationRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _branchLocationRepo = branchLocationRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllBranchLocation

        /// <summary>
        /// Get all branch location from database
        /// </summary>
        /// <param name="request"> <see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all branch location if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllBranchLocation")]
        public IActionResult GetAllBranchLocation([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _branchLocationRepo.GetAllBranchLocation(request);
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

                _logger.LogError($"BranchLocationController GetAllBranchLocation - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Branch Users

        /// <summary>
        /// Get all branch user from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all branch user if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetBranchUsers")]
        public IActionResult GetBranchUsers([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _branchLocationRepo.GetBranchUsers(request);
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

                _logger.LogError($"BranchLocationController GetAllBranchLocation - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update branch location  in database.
        /// </summary>
        /// <param name="request"><see cref="BranchLocationViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code and response with bad request if input not valid  
        /// - A 200 status code and response with insert or update branch location message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// - A 208 status code if branch location already exist
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public async Task<IActionResult> Save([FromBody] BranchLocationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.BranchProfileName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (!string.IsNullOrEmpty(request.PhoneNumber) && !request.PhoneNumber.All(Char.IsDigit))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PhoneNumberOnlyAllowNumberMsg;
                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _branchLocationRepo.IsDuplicateBranchLocation(request.BranchProfileName, request.BranchId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Branch Location {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.BranchId > 0)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response =await _branchLocationRepo.SaveBranchLocation(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BranchLocationController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get branch location by perticular branch location id from database.
        /// </summary>
        /// <param name="branchId">The BranchLocation identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the branchId is less than or zero.
        /// - A 404 status code if the branchId is invalid.
        /// - A 200 status code if the retrieval is successful, with the account detail type data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long branchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (branchId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _branchLocationRepo.GetBranchLocation(branchId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BranchLocationController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        /// <summary>
        /// Delete branch location  by perticular base branch location  id from database.
        /// </summary>
        /// <param name="branchId">The BranchLocation identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the branchId is less than or zero.
        /// - A 404 status code if the branchId is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public async Task<IActionResult> Delete(long branchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (branchId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response =await _branchLocationRepo.DeleteBranchLocation(branchId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BranchLocationController Delete - {ex}");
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
                var result = _branchLocationRepo.Add();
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
                _logger.LogError($"BranchLocationController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region BranchLocationBrnachNameFilter

        /// <summary>
        /// This is use for grid column branch location name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with branch location name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BranchLocationBrnachNameFilter")]
        public IActionResult BranchLocationBrnachNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _branchLocationRepo.BranchLocationBrnachNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BranchLocationController BranchLocationBrnachNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region BranchLocationCityFilter

        /// <summary>
        /// This is use for grid column city dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with city dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BranchLocationCityFilter")]
        public IActionResult BranchLocationCityFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _branchLocationRepo.BranchLocationCityFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BranchLocationController BranchLocationCityFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region BranchUserNameFilter

        /// <summary>
        /// This is use for grid column user name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with user name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BranchUserNameFilter")]
        public IActionResult BranchUserNameFilter(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _branchLocationRepo.BranchUserNameFilter(branchLocationId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BranchLocationController BranchUserNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region BranchUserDepartmentNameFilter

        /// <summary>
        /// This is use for grid column department name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with department name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BranchUserDepartmentNameFilter")]
        public IActionResult BranchUserDepartmentNameFilter(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _branchLocationRepo.BranchUserDepartmentNameFilter(branchLocationId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BranchLocationController BranchUserDepartmentNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region BranchUserBranchNameFilter

        /// <summary>
        /// This is use for grid column user branch name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with user branch name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BranchUserBranchNameFilter")]
        public IActionResult BranchUserBranchNameFilter(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _branchLocationRepo.BranchUserBranchNameFilter(branchLocationId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BranchLocationController BranchUserBranchNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion 

        [HttpPost]
        [Route("AssignEmployeesToBranch")]
        public IActionResult AssignEmployeesToBranch([FromBody] AssignBranchUsersRequest request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _branchLocationRepo.AssignEmployeesToBranch(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"BranchLocationController AssignEmployeesToBranch - {ex}");
            }

            return StatusCode(response.Code, response);
        }

    }
}
