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
    public class ReceivePaymentController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ReceivePaymentController> _logger;
        private readonly IReceivePaymentRepo _receivePaymentRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ReceivePaymentController(ILogger<ReceivePaymentController> logger, IReceivePaymentRepo receivePaymentRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _receivePaymentRepo = receivePaymentRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a payment record based on the provided payment details.
        /// </summary>
        /// <param name="request">The payment details including customer ID, amount, payment date, invoice ID, and optionally payment method ID.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the payment record is successfully saved or updated.
        /// - A 400 status code if the input values are invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] ReceivePaymentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.CustomerId <= 0 || request.Amount < 0 || request.PaymentDate == null || request.InvoiceId == Guid.Empty || (request.PaymentMethodId.HasValue ? request.PaymentMethodId.Value == Guid.Empty : false))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ReceivePaymentId != Guid.Empty)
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
                response = _receivePaymentRepo.SaveReceivePayment(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ReceivePaymentController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific payment record based on the provided invoice ID.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice whose payment details are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the payment details if the record is found.
        /// - A 400 status code if the provided invoice ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //if (invoiceId == Guid.Empty)
                //{
                //    response.Code = (int)HttpStatusCode.BadRequest;
                //    response.Message = CommonString.InvalidInputValues;

                //    return StatusCode(response.Code, response);
                //}
                var result = _receivePaymentRepo.GetReceivePayment(invoiceId);
                response.Data = result;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ReceivePaymentController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific payment record based on the provided invoice ID.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice whose payment details are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the payment details if the record is found.
        /// - A 400 status code if the provided invoice ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add(Guid invoiceId, Guid paymentid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _receivePaymentRepo.Add(invoiceId,paymentid);
                response.Data = result.Data;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ReceivePaymentController Add - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of all job tickets based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria to filter job tickets.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of job tickets that match the search criteria.
        /// <br/>If no records are found, returns a <see cref="HttpStatusCode.NotFound"/> status code with a message indicating that no records were found.
        /// </returns>
        [HttpPost]
        [Route("GetAllInvoiceForPayment")]
        public IActionResult GetAllInvoiceForPayment([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.UserId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _receivePaymentRepo.GetAllInvoiceForPayment(request);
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

                _logger.LogError($"ReceivePaymentController GetAllInvoiceForPayment - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        [HttpGet]
        [Route("GetInvoicePaymentList")]
        public IActionResult GetInvoicePaymentList(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _receivePaymentRepo.GetInvoicePaymentList(invoiceId);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController GetAllPaymentOfBill - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Delete payment type by perticular  id from database.
        /// </summary>
        /// <param name="accountDetailTypeId">The AccountDetailType identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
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
                response = _receivePaymentRepo.DeleteReceivePayment(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ReceivePaymentController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
