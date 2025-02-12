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
    public class InvoiceController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ItemCodeController> _logger;
        private readonly IInvoiceRepo _invoiceRepo;
        private readonly IClaimsHelper _claimsHelper;

        public InvoiceController(ILogger<ItemCodeController> logger, IInvoiceRepo invoiceRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _invoiceRepo = invoiceRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Invoice Tracker List
        /// <summary>
        /// Retrieves a list of invoice trackers based on the search criteria provided.
        /// </summary>
        /// <param name="request">The search request model containing criteria for filtering invoice trackers.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no invoice trackers are found that match the criteria.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("InvoiceTrackerList")]
        public IActionResult InvoiceTrackerList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.UserId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _invoiceRepo.InvoiceTrackerList(request);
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

                _logger.LogError($"InvoiceController InvoiceTrackerList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Combined & Generate Invoice
        /// <summary>
        /// Combines job tickets and generates a single invoice based on the provided request data.
        /// </summary>
        /// <param name="request">The generate invoice request model containing the list of job ticket IDs and other relevant information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the invoice generation operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or if the job ticket ID list is empty or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the invoice generation process.
        /// </returns>
        [HttpPost]
        [Route("CombinedGenerateInvoice")]
        public IActionResult CombinedGenerateInvoice([FromBody] GenerateInvoice request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.JobTicketId == null && request.JobTicketId.Count > 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _invoiceRepo.CombineAndGenerateInvoice(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"InvoiceController CombinedGenerateInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Generate Invoice
        /// <summary>
        /// Generates an invoice based on the provided job ticket IDs in the request.
        /// </summary>
        /// <param name="request">The generate invoice request model containing the list of job ticket IDs and other relevant information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the invoice generation operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or if the job ticket ID list is empty or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the invoice generation process.
        /// </returns>
        [HttpPost]
        [Route("GenerateInvoice")]
        public IActionResult GenerateInvoice([FromBody] GenerateInvoice request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.JobTicketId == null && request.JobTicketId.Count > 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _invoiceRepo.GenerateInvoice(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"InvoiceController GenerateInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region View Invoice
        /// <summary>
        /// Retrieves the details of a specific invoice based on its ID.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice to be viewed.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the invoice details.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the invoice ID is invalid (i.e., an empty GUID).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("ViewInvoice")]
        public IActionResult ViewInvoice(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (invoiceId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _invoiceRepo.ViewInvoice(invoiceId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"InvoiceController ViewInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

    }
}
