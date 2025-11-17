using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Net;
using System.Security.Claims;
using System;
using System.Linq;
using Rogue.Common.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<EmployeeController> _logger;
        private readonly IEmployeeRepo _employeeRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IHostEnvironment _hostEnvironment;

        public EmployeeController(ILogger<EmployeeController> logger, IEmployeeRepo employeeRepo, IClaimsHelper claimsHelper, IHostEnvironment hostEnvironment)
        {
            _logger = logger;
            _employeeRepo = employeeRepo;
            _claimsHelper = claimsHelper;
            _hostEnvironment = hostEnvironment;
        }
        #endregion

        #region GetAllUser 
        /// <summary>
        /// Retrieves a list of users based on the specified search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing search parameters.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of users if the request is successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllEmployee")]
        public IActionResult GetAllEmployee([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _employeeRepo.GetAllEmployees(request);
                if (result != null)
                {
                    response = result;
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

                _logger.LogError($"EmployeeController GetAllEmployees - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        /// <summary>
        /// Retrieves data for adding a new employee based on the currently authenticated user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result data if successful.
        /// - A 404 status code if no record is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _employeeRepo.AddEmployee();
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
                _logger.LogError($"EmployeeController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Saves user information. If the user ID is provided, it updates the existing user; otherwise, it creates a new user.
        /// </summary>
        /// <param name="request">An instance of <see cref="UserModel"/> containing user details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the save operation if successful.
        /// - A 400 status code if the input values are invalid or if the phone number or social security number contain non-numeric characters.
        /// - A 409 status code if the user already exists (duplicate email or username).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] EmployeesViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.FirstName) || string.IsNullOrEmpty(request.LastName) || request.BranchLocationIds.Count == 0)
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
                if (!string.IsNullOrEmpty(request.SocialSecurityNo) && !request.SocialSecurityNo.All(Char.IsDigit))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.SocialSecurityNoOnlyAllowNumberMsg;
                    return StatusCode(response.Code, response);
                }
                if (request.IsEnable == true && string.IsNullOrEmpty(request.EmailId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.EmailIsRequired;

                    return StatusCode(response.Code, response);
                }

                var isDuplicate = _employeeRepo.IsDuplicateRecord(request.EmailId, request.ID);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = "Employee's UserName Or EmailId already exists!";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ID != Guid.Empty)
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
                response = _employeeRepo.SaveEmployee(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Edit => GetById
        /// <summary>
        /// Retrieves user information for editing based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the user information if the request is successful.
        /// - A 400 status code if the user ID is invalid or missing.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(Id))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _employeeRepo.GetEmployee(Guid.Parse(Id));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a user based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the user is successfully deleted.
        /// - A 400 status code if the user ID is invalid or missing.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(Id))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _employeeRepo.DeleteEmployee(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count < 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _employeeRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController ChangeDriverApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #region Branch Mapping Data
        /// <summary>
        /// Retrieves the branch mapping data for a specified branch location.
        /// </summary>
        /// <param name="branchLocationId">The unique identifier for the branch location.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no branch mapping data is found for the given branch location ID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the branch mapping data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillBranchMappingData")]
        public IActionResult FillBranchMappingData(string branchLocationIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _employeeRepo.FillBranchMappingData(Guid.Parse(userId), branchLocationIds);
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
                _logger.LogError($"JobTicketController FillBranchMappingData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ImportExcelSave
        /// <summary>
        /// Imports and saves a list of Employee from an Excel file.
        /// </summary>
        /// <param name="request">A list of <see cref="EmployeeViewModelExcel"/> representing the holidays to be imported and saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the import operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the import process.
        /// </returns>
        [HttpPost]
        [Route("ImportExcelSave")]
        public async Task<IActionResult> ImportExcelSave([FromBody] List<EmployeeViewModelExcel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                //response = await _customerRepo.ImportExcelSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
