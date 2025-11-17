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
    public class ChangeOrderInvoiceController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ChangeOrderInvoiceController> _logger;
        private readonly IChangeOrderInvoiceRepo _changeOrderInvoiceRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ChangeOrderInvoiceController(ILogger<ChangeOrderInvoiceController> logger, IChangeOrderInvoiceRepo ChangeOrderInvoiceRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _changeOrderInvoiceRepo = ChangeOrderInvoiceRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Add ChangeOrder Invoice

        /// <summary>
        /// This is for get details for add new change order.
        /// </summary>
        /// <param name="request"><see cref="AddChangeOrderInvoiceViewModel"/>All change order details</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code if the retrieval is successful, with get details for add new change order in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpPost]
        [Route("AddChangeOrderInvoice")]
        public IActionResult AddChangeOrderInvoice([FromBody] AddChangeOrderInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //TODO : Add More Validation According to Design
                if (request == null || request.ChangeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _changeOrderInvoiceRepo.AddChangeOrderInvoice(request);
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
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderInvoiceController AddChangeOrderInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save ChangeOrder Invoice

        /// <summary>
        /// Insert change order invoice in database.
        /// </summary>
        /// <param name="request"><see cref="ChangeOrderInvoiceViewModel"/>The ChangeOrderInvoice model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert change order invoice message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveChangeOrderInvoice")]
        public async Task<IActionResult> SaveChangeOrderInvoice([FromBody] ChangeOrderInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.CustomerId <= 0 || request.TermId == Guid.Empty || CommonMethods.ExtractNumbers(request.InvoiceNo) <= 0 || request.InvoiceDate == null || request.InvoiceDate == DateTime.MinValue ||
                    request.DueDate == null || request.DueDate == DateTime.MinValue)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (request.ChangeOrderInvoiceDetailViewModels == null || request.ChangeOrderInvoiceDetailViewModels.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = $"{CommonString.PleaseEnterAtLeastOne} Detail !";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = await _changeOrderInvoiceRepo.SaveChangeOrderInvoice(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderInvoiceController SaveChangeOrderInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddInvoiceDetail

        /// <summary>
        /// Get basic details for create invoice.
        /// </summary>
        /// <param name="request"><see cref="AddChangeOrderInvoiceDetailRequestModel"/>The AddChangeOrderInvoiceDetailRequest model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code if the retrieval is successful, with dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpPost]
        [Route("AddInvoiceDetail")]
        public IActionResult AddInvoiceDetail([FromBody] AddChangeOrderInvoiceDetailRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.ChangeOrderId == Guid.Empty || request.JobTicketIds == null || request.JobTicketIds.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _changeOrderInvoiceRepo.AddInvoiceDetail(request);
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
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderInvoiceController AddInvoiceDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region GetPriceAndTax

        /// <summary>
        /// Get price and tax for invoice
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="bidClassOrItemId">bid class or item id</param>
        /// <param name="noOfJobticketCount">no. of job ticket count</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the changeOrderId is empty guid or bidClassOrItemId have no value.
        /// - A 404 status code if the changeOrderId or bidClassOrItemId one of then is invalid.
        /// - A 200 status code if the retrieval is successful, with price and tax for invoice data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetPriceAndTax")]
        public IActionResult GetPriceAndTax(Guid changeOrderId, Guid bidClassOrItemId, int noOfJobticketCount)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (changeOrderId == Guid.Empty || bidClassOrItemId == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _changeOrderInvoiceRepo.GetPriceAndTax(changeOrderId, bidClassOrItemId, noOfJobticketCount);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectInvoiceController GetPriceAndTax - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        /// <summary>
        /// Retrieves a combined and generated invoice by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the invoice to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the invoice data.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is empty or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the status code of <see cref="HttpStatusCode.OK"/> with the invoice data in the response.
        /// </returns>
        [HttpGet]
        [Route("GetByIdCombineAndGenerateInvoice")]
        public IActionResult GetByIdCombineAndGenerateInvoice(Guid id)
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
                response = _changeOrderInvoiceRepo.GetByIdCombineAndGenerateInvoice(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ChangeOrderController GetByIdCombineAndGenerateInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
