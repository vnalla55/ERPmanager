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
    public class PurchaseOrderBatchInvoicesController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<PurchaseOrderBatchInvoicesController> _logger;
        private readonly IPurchaseOrderBatchInvoicesRepo _purchaseOrderBatchInvoicesRepo;
        private readonly IClaimsHelper _claimsHelper;

        public PurchaseOrderBatchInvoicesController(ILogger<PurchaseOrderBatchInvoicesController> logger, IPurchaseOrderBatchInvoicesRepo purchaseOrderBatchInvoicesRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _purchaseOrderBatchInvoicesRepo = purchaseOrderBatchInvoicesRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion
        /// <summary>
        /// Creates batches from purchase order invoices based on the provided request data.
        /// </summary>
        /// <param name="request">An object containing the details required to generate batches from purchase order invoices.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the batch creation process.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during batch creation.
        /// </returns>
        [HttpPost]
        [Route("CreateBatchesFromPOInvoices")]
        public IActionResult GenerateBatchesFromPOInvoices([FromBody] POBatchInvoicesCreationRequest request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderBatchInvoicesRepo.GenerateBatchesFromPOInvoices(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderBatchInvoicesController GenerateBatchesFromPOInvoices - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Sends purchase order batches to Bill.com based on the provided request data.
        /// </summary>
        /// <param name="request">An object containing the details required to send purchase order batches to Bill.com.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the sending process.
        /// </returns>
        [HttpPost]
        [Route("POBatchesSendToBillDotCom")]
        public IActionResult POBatchesSendToBillDotCom([FromBody] POBatchesSendToBillDotComRequest request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderBatchInvoicesRepo.POBatchesSendToBillDotCom(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderBatchInvoicesController GenerateBatchesFromPOInvoices - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Changes the approved or reject status of a purchase order batch invoice based on the provided request data.
        /// </summary>
        /// <param name="request">An object containing the details required to change the approval status, including the ID of the batch invoice, the new approval status, and the rejection reason (if applicable).</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null, the ID is empty, or the status is rejected without a rejection reason.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the status change process.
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
                response = _purchaseOrderBatchInvoicesRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderBatchInvoicesController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
    }
}
