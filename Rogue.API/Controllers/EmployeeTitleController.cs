using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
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
    public class EmployeeTitleController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<EmployeeTitleController> _logger;
        private readonly IEmployeeTitleRepo _employeeTitleRepo;
        private readonly IClaimsHelper _claimsHelper;

        public EmployeeTitleController(ILogger<EmployeeTitleController> logger, IEmployeeTitleRepo employeeTitleRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _employeeTitleRepo = employeeTitleRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllEmployeeTitle

        /// <summary>
        /// Get all employee title from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all employee title if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllEmployeeTitle")]
        public IActionResult GetAllEmployeeTitle([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _employeeTitleRepo.GetAllEmployeeTitle(request);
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

                _logger.LogError($"EmployeeTitleController GetAllUser - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update employee title in database.
        /// </summary>
        /// <param name="request"><see cref="EmployeeTitleViewModel"/>The EmployeeTitle model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update employee title message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// - A 208 status code with an error message if Employee Title Name already exist.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] EmployeeTitleViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.EmployeeTitleName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _employeeTitleRepo.IsDuplicateEmployeeTitle(request.EmployeeTitleName, request.EmployeeTitleId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Employee Title Name {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.EmployeeTitleId != Guid.Empty)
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
                response = _employeeTitleRepo.SaveEmployeeTitle(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeTitleController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get employee title by perticular employee title id from database.
        /// </summary>
        /// <param name="employeeTitleId">The EmployeeTitle identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty or no value.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the employee title data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string employeeTitleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(employeeTitleId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _employeeTitleRepo.GetEmployeeTitle(employeeTitleId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeTitleController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        /// <summary>
        /// Delete employee title by perticular employee title id from database.
        /// </summary>
        /// <param name="employeeTitleId">The EmployeeTitle identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string employeeTitleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(employeeTitleId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _employeeTitleRepo.DeleteEmployeeTitle(employeeTitleId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeTitleController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetApproveBy

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with approveby dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetApproveBy")]
        public IActionResult GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _employeeTitleRepo.GetApproveBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeTitleController GetApproveBy - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeApprovedStatus
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _employeeTitleRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeTitleController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
