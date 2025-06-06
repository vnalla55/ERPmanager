using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class LeaseLocationController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<LeaseLocationController> _logger;
        private readonly ILeaseLocationRepo _leaseLocationRepo;
        private readonly IClaimsHelper _claimsHelper;

        public LeaseLocationController(ILogger<LeaseLocationController> logger, ILeaseLocationRepo leaseLocationRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _leaseLocationRepo = leaseLocationRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllLeaseLocation
        /// <summary>
        /// Retrieves all lease locations based on the specified search criteria.
        /// </summary>
        /// <param name="request">The search request model containing criteria for filtering lease locations.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of lease locations in the response data.
        /// </returns>
        [HttpPost]
        [Route("GetAllLeaseLocation")]
        public IActionResult GetAllLeaseLocation([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _leaseLocationRepo.GetAllLeaseLocation(request);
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

                _logger.LogError($"LeaseLocationController GetAllLeaseLocation - {ex}");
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
        public IActionResult Save([FromBody] LeaseLocationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.LeaseLocationName) || request.CustomerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _leaseLocationRepo.IsDuplicateLeaseLocation(request.LeaseLocationName, request.LeaseLocationId,request.CustomerId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Record already exists! Choose Different Customer or Lease Location.";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.LeaseLocationId != Guid.Empty)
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
                response = _leaseLocationRepo.SaveLeaseLocation(request, changesMadeby);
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
        /// Retrieves the details of a lease location for editing based on the provided lease location ID.
        /// </summary>
        /// <param name="leaselocationId">The ID of the lease location to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided lease location ID is invalid or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the lease location details in the response data.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string leaselocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(leaselocationId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _leaseLocationRepo.GetLeaseLocation(leaselocationId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a lease location based on the provided lease location ID.
        /// </summary>
        /// <param name="leaselocationId">The ID of the lease location to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided lease location ID is invalid or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful deletion, returns a status code indicating the result of the deletion operation.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string leaselocationId)
        {
            _logger.LogError($"LeaseLocationAPIController Delete - {leaselocationId}");
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(leaselocationId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _leaseLocationRepo.DeleteLeaseLocation(leaselocationId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("Delete")]
        public IActionResult PostDelete(string leaselocationId)
        {
            _logger.LogError($"LeaseLocationAPIController Delete - {leaselocationId}");
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(leaselocationId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _leaseLocationRepo.DeleteLeaseLocation(leaselocationId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        [HttpPost]
        [Route("AllDelete")]
        public IActionResult AllDelete([FromBody] List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!ids.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response = _leaseLocationRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController All - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Retrieves data required to add a new lease location.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no data is found for adding a new lease location.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval of data, returns the data needed to add a new lease location.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _leaseLocationRepo.Add();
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
                _logger.LogError($"LeaseLocationController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Change ApprovedStatus
        /// <summary>
        /// Updates the approved or reject status of a lease location.
        /// </summary>
        /// <param name="request">The approval or rejection details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid (e.g., missing ID or rejection reason).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful update of the status, returns the result of the operation.
        /// </returns>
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
                response = _leaseLocationRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Fill County
        /// <summary>
        /// Retrieves a list of counties based on the provided state ID.
        /// </summary>
        /// <param name="stateId">The ID of the state for which counties are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the state ID is invalid (i.e., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the list of counties for the given state ID.
        /// </returns>
        [HttpGet]
        [Route("FillCounty")]
        public IActionResult FillCounty(long stateId)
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
                response = _leaseLocationRepo.FillCounty(stateId);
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

        #region Fill City
        /// <summary>
        /// Retrieves a list of cities based on the provided county ID.
        /// </summary>
        /// <param name="countyId">The ID of the county for which cities are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the county ID is invalid (i.e., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the list of cities for the given county ID.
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
                response = _leaseLocationRepo.FillCity(countyId);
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


        #region Fill Lease Location
        /// <summary>
        /// Retrieves a list of lease locations based on the provided customer ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for which lease locations are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the customer ID is invalid (i.e., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the list of lease locations for the given customer ID.
        /// </returns>
        [HttpGet]
        [Route("FillLeaseLocation")]
        public IActionResult FillLeaseLocation(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _leaseLocationRepo.FillLeaseLocation(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController FillLeaseLocation - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ViewHistoryDetail
        /// <summary>
        /// Retrieves detailed information about a specific history record based on the provided history ID.
        /// </summary>
        /// <param name="historyId">The unique identifier of the history record to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided history ID is invalid (i.e., an empty GUID).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the detailed information of the history record for the given ID.
        /// </returns>
        [HttpGet]
        [Route("ViewHistoryDetail")]
        public IActionResult ViewHistoryDetail(Guid historyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (historyId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _leaseLocationRepo.ViewHistoryDetail(historyId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController ViewHistoryDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCity
        /// <summary>
        /// Retrieves a list of all cities.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of cities.
        /// </returns>
        [HttpGet]
        [Route("GetAllCity")]
        public IActionResult GetAllCity()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _leaseLocationRepo.GetAllCity();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController GetAllCity - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllState
        /// <summary>
        /// Retrieves a list of all states.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> that represents the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of states with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetAllState")]
        public IActionResult GetAllState()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _leaseLocationRepo.GetAllState();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController GetAllState - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCountry
        /// <summary>
        /// Retrieves a list of all countries.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> that represents the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of countries with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetAllCountry")]
        public IActionResult GetAllCountry()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _leaseLocationRepo.GetAllCountry();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController GetAllCountry - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllJTAFE
        /// <summary>
        /// Retrieves a list of all JTAFE (Job Ticket Assignment Financial Entities).
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of JTAFE with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTAFE")]
        public IActionResult GetAllJTAFE()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _leaseLocationRepo.GetAllJTAFE();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController GetAllJTAFE - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllLeaseLocsList
        /// <summary>
        /// Retrieves a list of all lease locations.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of lease locations with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetAllLeaseLocsList")]
        public IActionResult GetAllLeaseLocsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _leaseLocationRepo.GetAllLeaseLocsList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController GetAllLeaseLocsList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCustomersList
        /// <summary>
        /// Retrieves a list of all customers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of customers with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetAllCustomersList")]
        public IActionResult GetAllCustomersList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _leaseLocationRepo.GetAllCustomersList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController GetAllCustomersList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetSubCustomersByCustomerId

        /// <summary>
        /// Get subcustomers (child customers) based on parent CustomerId.
        /// </summary>
        /// <param name="customerId">The parent CustomerId.</param>
        /// <returns>
        /// A 200 with list of subcustomers if found.
        /// A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetSubCustomersByCustomerId")]
        public IActionResult GetSubCustomersByCustomerId(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var subCustomers = _leaseLocationRepo.GetSubCustomersByParent(customerId);

                response.Code = (int)HttpStatusCode.OK;
                response.Data = subCustomers;
                response.Message = "SubCustomers loaded successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController GetSubCustomersByCustomerId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Error while fetching subcustomers.";
            }

            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetAllJTOrderBy
        /// <summary>
        /// Retrieves a list of all JT order by options.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of JT order by options with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTOrderBy")]
        public IActionResult GetAllJTOrderBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _leaseLocationRepo.GetAllJTOrderBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController GetAllJTNoList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ImportExcelSave
        /// <summary>
        /// Imports and saves a list of cutomer price from an Excel file.
        /// </summary>
        /// <param name="request">A list of <see cref="CustomerPriceSheetDetailListViewModel"/> representing the holidays to be imported and saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the import operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the import process.
        /// </returns>
        [HttpPost]
        [Route("ImportExcelSave")]
        public IActionResult ImportExcelSave([FromBody] List<LeaseLocationViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _leaseLocationRepo.ImportExcelSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        [HttpGet]
        [Route("GetBranchLocation")]
        public IActionResult GetBranchLocation(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _leaseLocationRepo.GetBranchLocation(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketTaxMasterController GetBranchLocation - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        [HttpGet]
        [Route("FillBranchsLocations")]
        public IActionResult FillBranchsLocations(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _leaseLocationRepo.FillBranchsLocations(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController FillBranchsLocations - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("FillLeaseLocationsBySubCustomer")]
        public IActionResult FillLeaseLocationsBySubCustomer(long subCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (subCustomerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _leaseLocationRepo.FillLeaseLocationsBySubCustomer(subCustomerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"LeaseLocationController FillLeaseLocationsBySubCustomer - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
