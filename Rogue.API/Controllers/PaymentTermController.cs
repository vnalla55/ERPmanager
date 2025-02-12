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
    public class PaymentTermController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<PaymentTermController> _logger;
        private readonly IPaymentTermRepo _paymentTermRepo;
        private readonly IClaimsHelper _claimsHelper;

        public PaymentTermController(ILogger<PaymentTermController> logger, IPaymentTermRepo paymentTermRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _paymentTermRepo = paymentTermRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves a payment term to the database. Updates an existing record or creates a new one based on the provided details.
        /// </summary>
        /// <param name="request">The payment term details to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid (e.g., null or missing required fields).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] PaymentTermViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.PaymentTermName) || request.VendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _paymentTermRepo.SavePaymentTerm(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PaymentTermController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Customer Save & Update
        /// <summary>
        /// Saves a customer-specific payment term to the database. Updates an existing record or creates a new one based on the provided details.
        /// </summary>
        /// <param name="request">The payment term details to be saved for the customer.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid (e.g., null or missing required fields).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("CustomerSave")]
        public IActionResult CustomerSave([FromBody] PaymentTermViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.PaymentTermName) || request.VendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _paymentTermRepo.CustomerSavePaymentTerm(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PaymentTermController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region  Configuration  Payment Term
   
        /// <summary>
        /// Retrieves a list of equipment payment methods based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search request model containing filter criteria for fetching the equipment payment methods.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of equipment payment methods if found.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpPost]
        [Route("GetAllPaymentTerms")]
        public IActionResult GetAllPaymentTerms([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _paymentTermRepo.GetAllPaymentTerms(request);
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

                _logger.LogError($"PaymentTermController GetAllPaymentTerms - {ex}");
            }
            return StatusCode(response.Code, response);
        }

       
        [HttpPost]
        [Route("ConfigSave")]
        public async Task<IActionResult> ConfigSave([FromBody] ConfigPaymentTermViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Name))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response =await _paymentTermRepo.SavePaymentTerm(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PaymentTermController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("GetPaymentTerms")]
        public IActionResult GetPaymentTerms(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id==Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _paymentTermRepo.GetPaymentTermsbyId(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PaymentTermController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpDelete]
        [Route("ConfigDeletePaymentTerm")]
        public async Task<IActionResult> ConfigDeletePaymentTerm(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id ==Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response =await _paymentTermRepo.DeletePaymentTerm(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PaymentTermController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [Route("IsDuplicateName")]
        [HttpGet]
        public IActionResult IsDuplicateName(string name, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
               
                response = _paymentTermRepo.IsDuplicatePaymentTermsName(name,id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PaymentTermController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


    }
}
