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
    public class EmployeeOnboardingController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ItemClassController> _logger;
        private readonly IEmployeeOnboardingRepo _employeeOnboardingRepo;
        private readonly IClaimsHelper _claimsHelper;

        public EmployeeOnboardingController(ILogger<ItemClassController> logger, IEmployeeOnboardingRepo employeeOnboardingRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _employeeOnboardingRepo = employeeOnboardingRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Get All Records 

        /// <summary>
        /// Get all employee onboarding template from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all employee onboarding template if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllEmployeeOnboarding")]
        public IActionResult GetAllEmployeeOnboarding([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _employeeOnboardingRepo.GetAllEmployeeOnboarding(request);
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

                _logger.LogError($"EmployeeOnboarding GetAllEmployeeOnboarding - {ex}");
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
                response = _employeeOnboardingRepo.Add();
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboarding Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        /// <summary>
        /// Get supervisor list based on user
        /// </summary>
        /// <param name="empId">The Employee identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        [HttpGet]
        [Route("GetSupervisor")]
        public IActionResult GetSupervisor(Guid empId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (empId == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _employeeOnboardingRepo.GetSupervisor(empId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeOnboarding GetSupervisor - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Get employee onboarding template by perticular employee onboarding template id from database.
        /// </summary>
        /// <param name="templateId">The EmployeeAssignOnboarding identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        [HttpGet]
        [Route("GetTemplateOnboardTask")]
        public IActionResult GetTemplateOnboardTask(Guid templateId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (templateId == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _employeeOnboardingRepo.GetTemplateOnboardTask(templateId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeOnboarding GetTemplateOnboardTask - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Save & Update

        /// <summary>
        /// Insert or update employee onboarding in database.
        /// </summary>
        /// <param name="request"><see cref="EmployeeAssignOnboardingTaskViewModel"/>The EmployeeAssignOnboardingTask model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] EmployeeAssignOnboardingTaskViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.EmpId == null)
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
                response = _employeeOnboardingRepo.SaveEmployeeOnboardAsignTask(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeOnboarding Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get employee onboarding task template by perticular employee onboarding template id from database.
        /// </summary>
        /// <param name="Id">The EmployeeAssignOnboardingTemplate identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the employee onboarding task template data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _employeeOnboardingRepo.GetEmpOnboardingTaskTemplate(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeOnboarding Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        /// <summary>
        /// Delete employee onboarding by perticular employee onboarding id from database.
        /// </summary>
        /// <param name="Id">The EmployeeOnboarding identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                response = _employeeOnboardingRepo.Delete(Id, Guid.Parse(userId));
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


        #region EmployeeOnboardingEmployeeNameFilter

        /// <summary>
        /// This is use for grid column employee onboarding employee name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with employee name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("EmployeeOnboardingEmployeeNameFilter")]
        public IActionResult EmployeeOnboardingEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _employeeOnboardingRepo.EmployeeOnboardingEmployeeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeOnboarding EmployeeOnboardingEmployeeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region EmployeeOnboardingSupervisorFilter

        /// <summary>
        /// This is use for grid column employee onboarding supervisor dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with supervisor dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("EmployeeOnboardingSupervisorFilter")]
        public IActionResult EmployeeOnboardingSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _employeeOnboardingRepo.EmployeeOnboardingSupervisorFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeOnboarding EmployeeOnboardingSupervisorFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region EmployeeOnboardingStatusFilter

        /// <summary>
        /// This is use for grid column employee onboarding status dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with onboarding status dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("EmployeeOnboardingStatusFilter")]
        public IActionResult EmployeeOnboardingStatusFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _employeeOnboardingRepo.EmployeeOnboardingStatusFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeOnboarding EmployeeOnboardingStatusFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region EmployeeOnboardingTemplateNameFilter

        /// <summary>
        /// This is use for grid column employee onboarding template name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with template name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("EmployeeOnboardingTemplateNameFilter")]
        public IActionResult EmployeeOnboardingTemplateNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _employeeOnboardingRepo.EmployeeOnboardingTemplateNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeOnboarding EmployeeOnboardingTemplateNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
