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
    public class StateAgencyController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<StateAgencyController> _logger;
        private readonly IStateAgencyRepo _stateAgencyRepo;
        private readonly IClaimsHelper _claimsHelper;

        public StateAgencyController(ILogger<StateAgencyController> logger, IStateAgencyRepo stateAgencyRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _stateAgencyRepo = stateAgencyRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllStateAgency
        /// <summary>
        /// Retrieves all state agencies based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter state agencies.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if state agencies are found.
        /// - A 404 status code if no state agencies match the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllStateAgency")]
        public IActionResult GetAllStateAgency([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _stateAgencyRepo.GetAllStateAgency(request);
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

                _logger.LogError($"StateAgencyController GetAllStateAgency - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves a state agency based on the provided details.
        /// </summary>
        /// <param name="request">The details of the state agency to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the state agency is successfully saved.
        /// - A 400 status code if the input values are invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] StateAgencyViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.StateId <= 0 || string.IsNullOrEmpty(request.TaxDepartmentName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.StateAgencyId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _stateAgencyRepo.SaveStateAgency(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"StateAgencyController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific state agency based on its ID.
        /// </summary>
        /// <param name="stateAgencyId">The unique identifier of the state agency to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the state agency details are found.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid stateAgencyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (stateAgencyId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _stateAgencyRepo.GetStateAgency(stateAgencyId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"StateAgencyController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add
        /// <summary>
        /// Retrieves the initial data required for adding a new state agency.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the initial data if available.
        /// - A 404 status code if no initial data is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _stateAgencyRepo.Add();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete
        /// <summary>
        /// Deletes a state agency identified by the specified ID.
        /// </summary>
        /// <param name="stateAgencyId">The unique identifier of the state agency to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the deletion is successful.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 404 status code if the state agency with the specified ID is not found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid stateAgencyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (stateAgencyId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _stateAgencyRepo.DeleteStateAgency(stateAgencyId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"StateAgencyController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
        /// <summary>
        /// Retrieves all state agency tax reports based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter state agency tax reports.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the state agency tax reports if they are found.
        /// - A 404 status code if no state agency tax reports match the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetStateAgencyTaxReports")]
        public IActionResult GetStateAgencyTaxReports([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _stateAgencyRepo.GetStateAgencyTaxReports(request);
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

                _logger.LogError($"StateAgencyController GetStateAgencyTaxReports - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Adds a record of payment for a state agency tax report.
        /// </summary>
        /// <param name="request">The details of the payment to be recorded, including the state agency ID and total paid amount.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the payment recording if successful.
        /// - A 400 status code if the request is invalid (e.g., missing required fields or invalid values).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("AddRecordPayment")]
        public IActionResult AddRecordPayment([FromBody] StateAgencyTaxRecordPaymentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.StateAgencyId == Guid.Empty || request.TotalPaidAmount <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.CreatedBy = Guid.Parse(userId);
                response = _stateAgencyRepo.AddRecordPayment(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"StateAgencyController AddRecordPayment - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region StateAgencyNameFilter
        /// <summary>
        /// Retrieves a list of state agency names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of state agency names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("StateAgencyNameFilter")]
        public IActionResult StateAgencyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _stateAgencyRepo.StateAgencyNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"StateAgencyController StateAgencyNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region TaxDepartmentNameFilter
        /// <summary>
        /// Retrieves a list of tax department names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of tax department names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("TaxDepartmentNameFilter")]
        public IActionResult TaxDepartmentNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _stateAgencyRepo.TaxDepartmentNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"StateAgencyController TaxDepartmentNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
