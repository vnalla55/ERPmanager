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
    public class JobTicketTaxMasterController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<JobTicketTaxMasterController> _logger;
        private readonly IJobTicketTaxMaster _jobTicketTaxMasterRepo;
        private readonly IClaimsHelper _claimsHelper;

        public JobTicketTaxMasterController(ILogger<JobTicketTaxMasterController> logger, IJobTicketTaxMaster jobTicketTaxMasterRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _jobTicketTaxMasterRepo = jobTicketTaxMasterRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllJobTicketTax
        /// <summary>
        /// Retrieves a list of job ticket tax records based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter job ticket tax records.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of job ticket tax records with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// </returns>
        [HttpPost]
        [Route("GetAllJobTicketTax")]
        public IActionResult GetAllJobTicketTax([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketTaxMasterRepo.GetAllJobTicketTax(request);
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

                _logger.LogError($"JobTicketTaxMasterController GetAllJobTicketTax - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add
        /// <summary>
        /// Retrieves a list of job ticket tax records for addition or initial setup.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of job ticket tax records with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketTaxMasterRepo.Add();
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
                _logger.LogError($"JobTicketTaxMasterController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a job ticket tax record for editing based on the provided identifier.
        /// </summary>
        /// <param name="jobTicketTaxId">The unique identifier of the job ticket tax record.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided identifier is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the job ticket tax record details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid jobTicketTaxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (jobTicketTaxId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketTaxMasterRepo.GetJobTicketTax(jobTicketTaxId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves a job ticket tax record. Creates a new record if the identifier is not provided, or updates an existing record if the identifier is provided.
        /// </summary>
        /// <param name="request">The job ticket tax record to be saved, including details such as StateAgencyId, CountyId, and CityId.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided data is invalid, such as missing required fields or invalid identifiers.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful save, returns the result of the save operation with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] JobTicketTaxMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.StateAgencyId == Guid.Empty || request.CountyId <= 0 || request.CityId <= 0)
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
                response = _jobTicketTaxMasterRepo.SaveJobTicketTax(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a job ticket tax record identified by the specified ID.
        /// </summary>
        /// <param name="jobTicketTaxId">The unique identifier of the job ticket tax record to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid (i.e., Guid.Empty).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful deletion, returns the result of the delete operation with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid jobTicketTaxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (jobTicketTaxId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketTaxMasterRepo.DeleteJobTicketTax(jobTicketTaxId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"DocumentTypeController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Fill County
        /// <summary>
        /// Retrieves a list of counties associated with the specified state agency ID.
        /// </summary>
        /// <param name="stateAgenecyId">The unique identifier of the state agency for which counties are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid (i.e., Guid.Empty).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of counties associated with the specified state agency ID with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillCounty")]
        public IActionResult FillCounty(Guid stateAgenecyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (stateAgenecyId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketTaxMasterRepo.FillCounty(stateAgenecyId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController FillCounty - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region FillCountyByStateId
        /// <summary>
        /// Retrieves a list of counties associated with the specified state ID.
        /// </summary>
        /// <param name="stateId">The ID of the state for which counties are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided state ID is invalid (i.e., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of counties associated with the specified state ID with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillCountyByStateId")]
        public IActionResult FillCountyByStateId(long stateId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (stateId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketTaxMasterRepo.FillCountyByStateId(stateId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController FillCountyByStateId - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill City
        /// <summary>
        /// Retrieves a list of cities associated with the specified county ID.
        /// </summary>
        /// <param name="countyId">The ID of the county for which cities are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided county ID is invalid (i.e., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of cities associated with the specified county ID with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillCity")]
        public IActionResult FillCity(long countyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (countyId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketTaxMasterRepo.FillCity(countyId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController FillCity - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetTaxPercentage - For Employee
        /// <summary>
        /// Retrieves the tax percentage based on the provided parameters.
        /// </summary>
        /// <param name="customerId">The ID of the customer for which the tax percentage is to be retrieved.</param>
        /// <param name="jobClassTypeId">The ID of the job class type for which the tax percentage is to be determined.</param>
        /// <param name="leaseLocationId">The ID of the lease location relevant to the tax calculation.</param>
        /// <param name="branchLocationId">The ID of the branch location relevant to the tax calculation.</param>
        /// <param name="employeeId">The ID of the employee associated with the tax calculation.</param>
        /// <param name="UOMForCustomerAndVendorId">The ID of the unit of measurement (UOM) for the customer and vendor.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if any of the provided parameters are invalid (i.e., less than or equal to zero, or empty GUIDs).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the tax percentage with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetTaxPercentage")]
        public IActionResult GetTaxPercentage(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid employeeId, Guid UOMForCustomerAndVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0 || jobClassTypeId == Guid.Empty || leaseLocationId == Guid.Empty || branchLocationId <= 0 || employeeId == Guid.Empty || UOMForCustomerAndVendorId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketTaxMasterRepo.GetTaxPercentage(customerId, jobClassTypeId, leaseLocationId, branchLocationId, employeeId, UOMForCustomerAndVendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController GetTaxPercentage - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetTaxPercentageForAsset
        /// <summary>
        /// Retrieves the tax percentage for a specified asset based on various parameters.
        /// </summary>
        /// <param name="customerId">The ID of the customer for which the tax percentage is to be retrieved.</param>
        /// <param name="jobClassTypeId">The ID of the job class type relevant to the tax calculation.</param>
        /// <param name="leaseLocationId">The ID of the lease location relevant to the tax calculation.</param>
        /// <param name="branchLocationId">The ID of the branch location relevant to the tax calculation.</param>
        /// <param name="assignAssetId">The ID of the asset for which the tax percentage is to be determined.</param>
        /// <param name="UOMForCustomerAndVendorId">The ID of the unit of measurement (UOM) for the customer and vendor.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if any of the provided parameters are invalid (i.e., less than or equal to zero, or empty GUIDs).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the tax percentage associated with the specified asset, with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetTaxPercentageForAsset")]
        public IActionResult GetTaxPercentageForAsset(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid assignAssetId, Guid UOMForCustomerAndVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0 || jobClassTypeId == Guid.Empty || leaseLocationId == Guid.Empty || branchLocationId <= 0 || assignAssetId == Guid.Empty || UOMForCustomerAndVendorId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketTaxMasterRepo.GetTaxPercentageForAsset(customerId, jobClassTypeId, leaseLocationId, branchLocationId, assignAssetId, UOMForCustomerAndVendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController GetTaxPercentageForAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region JobTicketStateAgencyNameFilter
        /// <summary>
        /// Retrieves a list of state agencies for job tickets that can be used as a filter.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of state agencies that can be used as a filter for job tickets, with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("JobTicketStateAgencyNameFilter")]
        public IActionResult JobTicketStateAgencyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketTaxMasterRepo.JobTicketStateAgencyNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController JobTicketStateAgencyNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region JobTicketTaxMasterCountyNameFilter
        /// <summary>
        /// Retrieves a list of counties for job ticket tax master records that can be used as a filter.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of counties that can be used as a filter for job ticket tax master records, with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("JobTicketTaxMasterCountyNameFilter")]
        public IActionResult JobTicketTaxMasterCountyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketTaxMasterRepo.JobTicketTaxMasterCountyNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController JobTicketTaxMasterCountyNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region JobTicketTaxMasterCityNameFilter
        /// <summary>
        /// Retrieves a list of cities for job ticket tax master records that can be used as a filter.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of cities that can be used as a filter for job ticket tax master records, with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("JobTicketTaxMasterCityNameFilter")]
        public IActionResult JobTicketTaxMasterCityNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketTaxMasterRepo.JobTicketTaxMasterCityNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController JobTicketTaxMasterCityNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
