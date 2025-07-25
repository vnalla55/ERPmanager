using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerPriceSheetController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<CustomerPriceSheetController> _logger;
        private readonly ICustomerPriceSheetRepo _customerPriceSheetRepo;
        private readonly IClaimsHelper _claimsHelper;

        public CustomerPriceSheetController(ILogger<CustomerPriceSheetController> logger, ICustomerPriceSheetRepo customerPriceSheetRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _customerPriceSheetRepo = customerPriceSheetRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetCustomerPriceSheetDetails

        /// <summary>
        /// Get all customer price sheet detail from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all customer price sheet detail if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllCustomerPriceSheetDetail")]
        public IActionResult GetAllCustomerPriceSheetDetail([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customerPriceSheetRepo.GetAllCustomerPriceSheetDetail(request);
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

                _logger.LogError($"UOMforCustomerAndVendorController GetAllCustomerPriceSheetDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update customer price sheet in database.
        /// </summary>
        /// <param name="request"><see cref="CustomerPriceSheetViewModel"/>The CustomerPriceSheet model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update customer price sheet message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveCustomerPriceSheet")]
        public IActionResult SaveCustomerPriceSheet([FromBody] CustomerPriceSheetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.MarkUpPercentage > 100 || request.CustomerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.CustomerPriceSheetId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _customerPriceSheetRepo.SaveCustomerPriceSheet(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController SaveCustomerPriceSheet - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save & Update Customer PriceSheet Detail

        /// <summary>
        /// Insert or update customer price sheet detail in database.
        /// </summary>
        /// <param name="request"><see cref="CustomerPriceSheetDetailViewModel"/>The CustomerPriceSheetDetail model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update customer price sheet detail message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// - A 208 status code if record already exist.
        /// </returns>
        [HttpPost]
        [Route("SaveCustomerPriceSheetDetail")]
        public IActionResult SaveCustomerPriceSheetDetail([FromBody] CustomerPriceSheetDetailViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.ItemCategoryId <= 0 || request.ItemClassId <= 0 || request.ItemCodeId == Guid.Empty
                    || request.UOMForCustomerAndVendorId == Guid.Empty || string.IsNullOrEmpty(request.Taxable)) //|| request.ApprovedStatus <= 0
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _customerPriceSheetRepo.SaveCustomerPriceSheetDetail(request, Guid.Parse(userId), changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController SaveCustomerPriceSheetDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get customer price sheet by perticular customer id from database.
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the customerId is less than 0 or 0.
        /// - A 404 status code if the customerId is wrong.
        /// - A 200 status code if the retrieval is successful, with the customer price sheet data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long customerId)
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
                response = _customerPriceSheetRepo.GetCustomerPriceSheet(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetCustomerPriceSheetDetail

        /// <summary>
        /// Get customer price sheet detail by perticular customer price sheet detail id from database.
        /// </summary>
        /// <param name="id">The CustomerPriceSheetDetail identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the id is empty guid.
        /// - A 404 status code if the id is wrong.
        /// - A 200 status code if the retrieval is successful, with the customer price sheet data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetCustomerPriceSheetDetail")]
        public IActionResult GetCustomerPriceSheetDetail(Guid id)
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
                response = _customerPriceSheetRepo.GetCustomerPriceSheetDetail(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController GetCustomerPriceSheetDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetEmployeeRates

        /// <summary>
        /// Get employee rate based on customerId,employeeId etc..
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="employeeId">The Employee identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOM Customer and Vendor identifier.</param>
        /// <param name="qty">Quantity.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Lease location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 404 status code if the id is wrong.
        /// - A 200 status code if the retrieval is successful, with the customer price sheet data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetEmployeeRates")]
        public IActionResult GetEmployeeRates(long customerId, Guid employeeId, Guid UOMForCustomerAndVendorId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0 || employeeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _customerPriceSheetRepo.GetEmployeeRates(customerId, employeeId, UOMForCustomerAndVendorId, qty, jobClassTypeId, leaseLocationId, branchLocationId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController GetEmployeeRates - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemRates

        /// <summary>
        /// Get item rates based on customerId,itemCodeId etc..
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="itemCodeId">The Item Code identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOM Customer and Vendor identifier.</param>
        /// <param name="qty">Quantity.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Lease Location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <param name="purchaseOrderId">The Purchase Order identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 404 status code if data not found based on required parameter.
        /// - A 200 status code if the retrieval is successful, with the item rates data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetItemRates")]
        public IActionResult GetItemRates(long customerId, Guid itemCodeId, Guid rateTypeId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0 || itemCodeId == Guid.Empty || rateTypeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _customerPriceSheetRepo.GetItemRates(customerId, itemCodeId, rateTypeId, qty, jobClassTypeId, leaseLocationId, branchLocationId, purchaseOrderId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController GetItemRates - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemRatesForEmployee

        /// <summary>
        /// Get item rates for employee
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="itemCodeId">The Employee Title identifier.</param>
        /// <param name="rateTypeId">The UOM Customer and Vendor identifier.</param>
        /// <param name="qty">Quantity.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Lease location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <param name="UserId">The User identifier.</param>
        /// <param name="IsProjectMarkup">This is flag for project is markup or not.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 404 status code if data not found based on required parameter.
        /// - A 200 status code if the retrieval is successful, with the item rates data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetItemRatesForEmployee")]
        public IActionResult GetItemRatesForEmployee(long customerId, long? subCustomerId, Guid itemCodeId, Guid rateTypeId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid UserId, bool IsProjectMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0 || itemCodeId == Guid.Empty || rateTypeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _customerPriceSheetRepo.GetItemRatesForEmployee(customerId, subCustomerId, itemCodeId, rateTypeId, qty, jobClassTypeId, leaseLocationId, branchLocationId, UserId, IsProjectMarkup);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController GetItemRates - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Change ApprovedStatus

        /// <summary>
        /// Change customer price sheet detail status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reason and AFENumber identifier</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input response with bad request.
        /// - A 200 status code if the retrieval is successful, with customer price sheet detail status changed  to approve or reject successfully in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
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
                response = _customerPriceSheetRepo.ChangeCustomerPriceSheetDetailApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region DeleteCustomerPriceSheetDetail

        /// <summary>
        /// Delete customer price sheet detail by perticular customer price sheet detail id from database.
        /// </summary>
        /// <param name="id">The CustomerPriceSheetDetail identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the id is empty guid.
        /// - A 404 status code if the ID is wrong.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("DeleteCustomerPriceSheetDetail")]
        public IActionResult DeleteCustomerPriceSheetDetail(Guid id)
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
                response = _customerPriceSheetRepo.DeleteCustomerPriceSheetDetail(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseController DeleteCustomerPriceSheetDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region AddCustomerPriceSheetDetail

        /// <summary>
        /// Get dropdown list data based customer
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 208 status code if invalid input values response with bad request.
        /// - A 200 status code if the retrieval is successful, with dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("AddCustomerPriceSheetDetail")]
        public IActionResult AddCustomerPriceSheetDetail(long customerId)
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
                CustomerPriceSheetDetailViewModel customerPriceSheetDetailViewModel = _customerPriceSheetRepo.AddCustomerPriceSheetDetail(customerId);
                if (customerPriceSheetDetailViewModel != null)
                {
                    response.Data = customerPriceSheetDetailViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"AddCustomerPriceSheetDetail {CommonString.Failed}";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController AddCustomerPriceSheetDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAssetRates

        /// <summary>
        /// Get asset rate based on customerId,assignAssetId etc..
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="rateTypeId">The UOM Customer and Vendor identifier.</param>
        /// <param name="qty">Quontity.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Lease Location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 404 status code if data not found based on required parameter.
        /// - A 200 status code if the retrieval is successful, with the asset rates data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAssetRates")]
        public IActionResult GetAssetRates(long customerId, Guid assignAssetId, Guid rateTypeId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0 || assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _customerPriceSheetRepo.GetAssetRates(customerId, assignAssetId, rateTypeId, qty, jobClassTypeId, leaseLocationId, branchLocationId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController GetAssetRates - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        /// <summary>
        /// Get list Unit Of Measure
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="isEmployeeCategory">This is flag true false for employee category</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the customerId is less than 0 or 0.
        /// - A 200 status code if the retrieval is successful, with  unit of measure dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("FillUnitofMeasure")]
        public IActionResult FillUnitofMeasure(long customerId, bool isEmployeeCategory)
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
                response = _customerPriceSheetRepo.FillUnitofMeasure(customerId, isEmployeeCategory);
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetController FillUnitofMeasure - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for grid column item code dropdown filter
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with item code dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("CPSItemCodeFilter")]
        public IActionResult CPSItemCodeFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customerPriceSheetRepo.CPSItemCodeFilter(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController CPSItemCodeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for grid column item description dropdown filter
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with item description dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("CPSItemDescFilter")]
        public IActionResult CPSItemDescFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customerPriceSheetRepo.CPSItemDescFilter(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController CPSItemDescFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for grid column item category dropdown filter
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with item category dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("CPSItemCategoryFilter")]
        public IActionResult CPSItemCategoryFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customerPriceSheetRepo.CPSItemCategoryFilter(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController CPSItemCategoryFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for grid column item class dropdown filter
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with item class dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("CPSItemClassFilter")]
        public IActionResult CPSItemClassFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customerPriceSheetRepo.CPSItemClassFilter(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController CPSItemClassFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for grid column UOM dropdown filter
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with UOM dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("CPSUOMFilter")]
        public IActionResult CPSUOMFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customerPriceSheetRepo.CPSUOMFilter(customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController CPSUOMFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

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
        public IActionResult ImportExcelSave([FromBody] CustomerPriceSheetImportModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _customerPriceSheetRepo.ImportExcelSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        [HttpGet]
        [Route("GetItems")]
        public ActionResult GetItems(long customerId, string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customerPriceSheetRepo.GetItems(customerId, searchTerm, page, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetController GetItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("GetCustomerPriceSheetHistory")]
        public IActionResult GetCustomerPriceSheetHistory(Guid priceSheetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customerPriceSheetRepo.GetHistoryOfCustomerPriceSheet(priceSheetId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerPriceSheetController GetCustomerPriceSheetHistory - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region Seed: Map Employee Titles to ItemCodes Automatically
        /// <summary>
        /// Seeds the EmployeeTitleItemCodeMap table based on fuzzy matching between 
        /// EmployeeTitleName and ItemCode.ItemDescription.
        /// This allows the system to deterministically fetch correct rates 
        /// for Employee Titles from the CustomerPriceSheet without ambiguity.
        /// 
        /// Usage:
        /// - Run this only once (or when new Employee Titles or ItemCodes are added).
        /// - Accessible via Swagger: POST /CustomerPriceSheet/SeedEmployeeTitleMappings
        ///
        /// 
        /// After seeding:
        /// - GetItemRatesForEmployee will use this mapping for accurate rate fetching
        /// </summary>
        //[AllowAnonymous]
        //[HttpPost]
        //[Route("SeedEmployeeTitleMappings")]
        //public IActionResult SeedEmployeeTitleMappings()
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        response = _customerPriceSheetRepo.SeedEmployeeTitleItemCodeMappings();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"CustomerPriceSheetController SeedEmployeeTitleMappings - {ex}");
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = "Seeding failed due to unexpected error.";
        //    }

        //    return StatusCode(response.Code, response);
        //}
        #endregion

    }
}
