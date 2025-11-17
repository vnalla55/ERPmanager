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
    public class UOMforCustomerAndVendorController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<UOMforCustomerAndVendorController> _logger;
        private readonly IUOMforCustomerAndVendorRepo _uomForCustomerAndVendorRepo;
        private readonly IClaimsHelper _claimsHelper;

        public UOMforCustomerAndVendorController(ILogger<UOMforCustomerAndVendorController> logger, IUOMforCustomerAndVendorRepo uomForCustomerAndVendorRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _uomForCustomerAndVendorRepo = uomForCustomerAndVendorRepo;
            _claimsHelper = claimsHelper;
        }

        #endregion

        #region GetAllUOMforCustomerAndVendor
        /// <summary>
        /// Retrieves a list of Units of Measure (UOM) for customers and vendors based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria for filtering UOM.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of UOM if successful.
        /// - A 404 status code if no UOM records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllUOMforCustomerAndVendor")]
        public IActionResult GetAllUOMforCustomerAndVendor([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _uomForCustomerAndVendorRepo.GetAllUOMforCustomerAndVendor(request);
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

                _logger.LogError($"UOMforCustomerAndVendorController GetAllUOMforCustomerAndVendor - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a Unit of Measure (UOM) for a customer or vendor.
        /// </summary>
        /// <param name="request">The UOM details to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the UOM was saved or updated successfully.
        /// - A 400 status code if the request is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] UOMforCustomerAndVendorViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.CustomerIdOrVendorId == 0) //request.UnitOfMeasureId == Guid.Empty ||
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                }
                response = _uomForCustomerAndVendorRepo.SaveUOMforCustomerAndVendor(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UOMforCustomerAndVendorController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific Unit of Measure (UOM) for a customer or vendor based on the provided ID.
        /// </summary>
        /// <param name="id">The ID of the UOM to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the UOM details if found.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 500 status code if an internal error occurs.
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
                response = _uomForCustomerAndVendorRepo.GetUOMforCustomerAndVendor(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UOMforCustomerAndVendorController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete
        /// <summary>
        /// Deletes a specific Unit of Measure (UOM) for a customer or vendor based on the provided ID.
        /// </summary>
        /// <param name="id">The ID of the UOM to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the UOM was successfully deleted.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 500 status code if an internal error occurs.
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
                response = _uomForCustomerAndVendorRepo.DeleteUOMforCustomerAndVendor(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UOMforCustomerAndVendorController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Retrieves a new Unit of Measure (UOM) for customer and vendor to be added.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the UOM details to be added if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _uomForCustomerAndVendorRepo.Add();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorController Add - {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region FillCustomerOrVendor
        /// <summary>
        /// Retrieves customer or vendor information based on the specified price list ID.
        /// </summary>
        /// <param name="priceListId">The ID of the price list to filter the customer or vendor data.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the customer or vendor details if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("FillCustomerOrVendor")]
        public IActionResult FillCustomerOrVendor(int priceListId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _uomForCustomerAndVendorRepo.FillCustomerOrVendor(priceListId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UOMforCustomerAndVendorController FillCustomerOrVendor - {ex.Message}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Change ApprovedStatus
        /// <summary>
        /// Changes the approved or reject status of a record based on the provided request.
        /// </summary>
        /// <param name="request">An <see cref="ApproveRejectViewModel"/> containing the details for approval or rejection.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing:
        /// - A 400 status code if the request is invalid (e.g., missing required fields or invalid status).
        /// - A 500 status code if an internal error occurs.
        /// - A 200 status code with the result of the approval status change if successful.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.Id == Guid.Empty || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _uomForCustomerAndVendorRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorController ChangeApprovedStatus - {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region UOMNameFilter
        /// <summary>
        /// Retrieves a list of unit of measure names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of unit of measure names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("UOMNameFilter")]
        public IActionResult UOMNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _uomForCustomerAndVendorRepo.UOMNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UOMforCustomerAndVendorController UOMNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region UOMTypeNameFilter
        /// <summary>
        /// Retrieves a list of unit of measure types for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of unit of measure types if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("UOMTypeNameFilter")]
        public IActionResult UOMTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _uomForCustomerAndVendorRepo.UOMTypeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UOMforCustomerAndVendorController UOMTypeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region BaseUOMTypeNameFilter
        /// <summary>
        /// Retrieves a list of base unit of measure types for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of base unit of measure types if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("BaseUOMTypeNameFilter")]
        public IActionResult BaseUOMTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _uomForCustomerAndVendorRepo.BaseUOMTypeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UOMforCustomerAndVendorController BaseUOMTypeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region UOMPriceListTypeNameFilter
        /// <summary>
        /// Retrieves a list of unit of measure price list types for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of unit of measure price list types if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("UOMPriceListTypeNameFilter")]
        public IActionResult UOMPriceListTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _uomForCustomerAndVendorRepo.UOMPriceListTypeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UOMforCustomerAndVendorController UOMPriceListTypeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region UOMCompanyNameFilter
        /// <summary>
        /// Retrieves a list of company names for unit of measure filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of company names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("UOMCompanyNameFilter")]
        public IActionResult UOMCompanyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _uomForCustomerAndVendorRepo.UOMCompanyNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UOMforCustomerAndVendorController UOMCompanyNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
