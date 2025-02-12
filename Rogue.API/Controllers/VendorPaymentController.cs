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
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class VendorPaymentController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<VendorPaymentController> _logger;
        private readonly IVendorPaymentRepo _vendorPaymentRepo;
        private readonly IClaimsHelper _claimsHelper;

        public VendorPaymentController(ILogger<VendorPaymentController> logger, IVendorPaymentRepo vendorPaymentRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _vendorPaymentRepo = vendorPaymentRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        [HttpGet]
        [Route("GetPaymentInformation")]
        public IActionResult GetPaymentInformation(Guid invoiceId, Guid paymentid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _vendorPaymentRepo.Add(invoiceId, paymentid);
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
        
        [HttpPost]
        [Route("Save")]
        public async Task<IActionResult> Save([FromBody] PaymentInformationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.VendorId <= 0 || request.Amount < 0 || request.PaymentDate == null || request.InvoiceId == Guid.Empty || (request.PaymentMethodId.HasValue ? request.PaymentMethodId.Value == Guid.Empty : false))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.VendorPaymentId != Guid.Empty)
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
                response = await _vendorPaymentRepo.SaveVendorPayment(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ReceivePaymentController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        [HttpPost]
        [Route("GetAllInvoiceForPayment")]
        public IActionResult GetAllInvoiceForPayment([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.UserId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _vendorPaymentRepo.GetAllInvoiceForPayment(request);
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

      

    }
}
