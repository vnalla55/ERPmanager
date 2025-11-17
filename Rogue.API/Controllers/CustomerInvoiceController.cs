using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Net;
using System;
using Rogue.API.IRepository;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CustomerInvoiceController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ProjectCustomerApprovalController> _logger;
        private readonly IJobTicketRepo _jobTicketRepo;

        public CustomerInvoiceController(ILogger<ProjectCustomerApprovalController> logger, IJobTicketRepo jobTicketRepo)
        {
            _logger = logger;
            _jobTicketRepo = jobTicketRepo;
        }
        #endregion

        [HttpGet]
        [Route("GetInvoiceSummaryData")]
        public IActionResult GetInvoiceSummaryData(Guid invoiceId)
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
                response = _jobTicketRepo.GetInvoiceSummaryData(invoiceId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController GetQuoteCustomerApprovalData - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("GetSendInvoiceLink")]
        public IActionResult GetSendInvoiceLink(Guid invoiceId)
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
                response = _jobTicketRepo.GetSendInvoiceLink(invoiceId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController GetSendInvoiceLink - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
