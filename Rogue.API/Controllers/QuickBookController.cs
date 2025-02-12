using Intuit.Ipp.WebhooksService;
using Microsoft.AspNetCore.Mvc;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class QuickBookController : ControllerBase
    {
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly IClaimsHelper _claimsHelper;
        public QuickBookController(IQuickbookRepository quickbookRepository, IClaimsHelper claimsHelper)
        {
            _quickbookRepository = quickbookRepository;
            _claimsHelper = claimsHelper;
        }

        [HttpPost]
        [Route("GetInvoiceData")]
        public IActionResult GetInvoiceData(QuickBookEventNotification request)
        {
            try
            {
                if (request != null)
                {
                    _quickbookRepository.ReceiveWebhook(request);
                }
            }
            catch (Exception)
            {
                throw;
            }
            return Ok();
        }

        [HttpGet("authorize")]
        public IActionResult Authorize()
        {
            var response = _quickbookRepository.GetAuthorizationUrl();
            return StatusCode(response.Code, response);
        }

        [HttpGet("callback")]
        public IActionResult callback(string request, string code)
        {
            if (string.IsNullOrEmpty(request) || string.IsNullOrEmpty(code))
            {
                return BadRequest();
            }
            else
            {
                var resp = _quickbookRepository.HandleAuthCallbackAsync(request, code);
                return StatusCode(resp.Code, resp);
            }
        }

        [HttpGet("SyncQuickBookInvoiceWithUs")]
        public IActionResult SyncQuickBookInvoiceWithUs()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickBookInvoiceWithUs();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("UpdatePaymentwithInvoice")]
        public IActionResult UpdatePaymentwithInvoice()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickPaymentUpdate();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickBookInvoiceWithUsAll")]
        public IActionResult SyncQuickBookInvoiceWithUsAll()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickBookInvoiceWithUsAll();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("UpdateSyncQuickBookInvoiceWithUs")]
        public IActionResult UpdateSyncQuickBookInvoiceWithUs()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.UpdateSyncQuickBookInvoiceWithUs();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickInvoiceAttachmentsWithUs")]
        public IActionResult SyncQuickInvoiceAttachmentsWithUs()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickInvoiceAttachmentsWithUs();
            return StatusCode(apiResponse.Code, apiResponse);
        }


        [HttpGet("SyncQuickBookProduct")]
        public IActionResult SyncQuickBookProduct()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickBookItemUs();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickBookAccount")]
        public IActionResult SyncQuickBookAccount()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            //apiResponse = _quickbookRepository.SyncQuickBookGlCodeUs();
            apiResponse = _quickbookRepository.SyncQuickBookGlCodeUpdateUs();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickBookCustomer")]
        public IActionResult SyncQuickBookCustomer()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickBookCustomerUs();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickBookPayment")]
        public IActionResult SyncQuickBookPayment()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickBookPaymentPeriodically();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("UpdateSyncQuickBookCustomer")]
        public IActionResult UpdateSyncQuickBookCustomer()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.UpdateSyncQuickBookCustomer();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickBookExpense")]
        public IActionResult SyncQuickBookExpense()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickBookExpenseWithUs();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickExpenseBill")]
        public IActionResult SyncQuickExpenseBill()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickExpenseBill();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickBookExpenseBillPayment")]
        public IActionResult SyncQuickBookExpenseBillPayment()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickBookExpenseBillPayment();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickBookVendorUs")]
        public IActionResult SyncQuickBookVendorUs()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickBookVendorUs();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickBookUserUs")]
        public IActionResult SyncQuickBookUserUs()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickBookUserUs();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncQuickBookExpenseAttachmentUs")]
        public IActionResult SyncQuickBookExpenseAttachmentUs()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.SyncQuickBookExpenseAttachmentUs();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("GetSyncSetting")]
        public IActionResult GetSyncSetting()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _quickbookRepository.GetSyncSetting();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        #region Save & Update

        /// <summary>
        /// Insert or update afe number in database.
        /// </summary>
        /// <param name="request"><see cref="AFENumberViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update afe number message.
        /// - A 208 status code if duplicate afenumber.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveSetting")]
        public IActionResult SaveSetting([FromBody] QuickBookSoloToQBEnableViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request != null)
                    response = _quickbookRepository.SaveSetting(request);
                else
                    response.Code = (int)HttpStatusCode.BadRequest;
            }
            catch (Exception)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
