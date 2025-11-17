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
    public class VendorPurchaseOrderController : ControllerBase
    {
        //Vendor Portal/Panel Controller 
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<VendorPurchaseOrderController> _logger;
        private readonly IPurchaseOrderRepo _purchaseOrderRepo;
        private readonly IVendorClaimHelper _vendorclaimsHelper;

        public VendorPurchaseOrderController(ILogger<VendorPurchaseOrderController> logger, IPurchaseOrderRepo purchaseOrderRepo, IVendorClaimHelper vendorclaimsHelper)
        {
            _logger = logger;
            _purchaseOrderRepo = purchaseOrderRepo;
            _vendorclaimsHelper = vendorclaimsHelper;
        }
        #endregion

        #region Vendor Purchase Order List
        /// <summary>
        /// Retrieves the purchase orders for a specific vendor based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria for retrieving purchase orders.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the purchase orders if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetVendorsPurchaseOrders")]
        public IActionResult GetVendorsPurchaseOrders([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var vendorId = _vendorclaimsHelper.GetVendorIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _purchaseOrderRepo.GetVendorsPurchaseOrders(request, vendorId);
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

                _logger.LogError($"VendorPurchaseOrderController GetVendorsPurchaseOrders - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Vendor Purchase Orders PaymentInfos List
        /// <summary>
        /// Retrieves payment information based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria for retrieving payment information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the payment information if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetPaymentInfos")]
        public IActionResult GetPaymentInfos([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var vendorId = _vendorclaimsHelper.GetVendorIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _purchaseOrderRepo.GetPurchaseOrderPaymentInfos(request, vendorId);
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

                _logger.LogError($"VendorPurchaseOrderController GetPaymentInfos - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get VendorPurchaseOrderDetail
        /// <summary>
        /// Retrieves detailed information for a specific vendor purchase order and optional invoice.
        /// </summary>
        /// <param name="purchaseOrderId">The ID of the purchase order to retrieve details for.</param>
        /// <param name="invoiceId">The optional ID of the invoice to include in the details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the purchase order details if successful.
        /// - A 400 status code if the purchase order ID is invalid.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorPurchaseOrderDetail")]
        public IActionResult GetVendorPurchaseOrderDetail(Guid purchaseOrderId, Nullable<Guid> invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (purchaseOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.GetVendorPurchaseOrderDetail(purchaseOrderId, invoiceId.HasValue ? invoiceId.Value : Guid.Empty);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorPurchaseOrderController GetVendorPurchaseOrderDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
