using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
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
    public class PurchaseOrderInvoiceController : ControllerBase
    {
        //Vendor Panel Controller 
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<PurchaseOrderInvoiceController> _logger;
        private readonly IVendorClaimHelper _claimsHelper;
        private readonly IPurchaseOrderInvoiceRepo _purchaseOrderInvoiceRepo;
        private readonly IHostEnvironment _hostEnvironment;
        private readonly ICommonRepo _commonRepo;
        public PurchaseOrderInvoiceController(ILogger<PurchaseOrderInvoiceController> logger, IPurchaseOrderInvoiceRepo purchaseOrderInvoice, IVendorClaimHelper claimsHelper, IHostEnvironment hostEnvironment,ICommonRepo commonRepo)
        {
            _logger = logger;
            _purchaseOrderInvoiceRepo = purchaseOrderInvoice;
            _claimsHelper = claimsHelper;
            _hostEnvironment = hostEnvironment;
            _commonRepo = commonRepo;
        }

        #endregion

        #region UploadPOInvoice 
        /// <summary>
        /// Uploads a purchase order invoice provided by the vendor and processes it.
        /// </summary>
        /// <param name="request">The <see cref="VendorUploadedInvoiceViewModel"/> containing the invoice details to be uploaded.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the invoice is successfully uploaded and processed.
        /// - A 400 status code if the request is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("UploadPOInvoice")]
        public IActionResult UploadPOInvoice([FromForm] VendorUploadedInvoiceViewModel request)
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
                var vendorName = _claimsHelper.GetVendorNameFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderInvoiceRepo.UploadPOInvoice(request, vendorName, false);

                #region Check & Update PO Criteria Status
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    //_purchaseOrderInvoiceRepo.CheckOpenPOCriteriaStatus(response.Data.PurchaseOrderId);
                    var purchaseOrderId = (Guid)response.Data.PurchaseOrderId;
                    BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatus(purchaseOrderId));
                }
                #endregion
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderInvoiceController UploadPOInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Checks and updates the status of the open purchase order criteria for the specified purchase order.
        /// </summary>
        [ApiExplorerSettings(IgnoreApi = true)]
        public void CheckOpenPoCriteriaStatus(Guid purchaseOrderId)
        {
            _commonRepo.CheckOpenPOCriteriaStatus(purchaseOrderId);
        }

        #endregion

        #region Download Vendor PO Invoice
        /// <summary>
        /// Downloads the vendor's purchase order invoice based on the provided invoice ID.
        /// </summary>
        /// <param name="InvoiceId">The unique identifier of the invoice to be downloaded.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the file path if the invoice is successfully downloaded.
        /// - A 500 status code if an internal error occurs or if the invoice is not found.
        /// </returns>
        [HttpGet]
        [Route("DownloadVendorPOInvoice")]
        public ActionResult DownloadVendorPOInvoice(Guid InvoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string filepath = _purchaseOrderInvoiceRepo.DownloadVendorPOInvoice(InvoiceId);
                if (filepath != null)
                {
                    string filePath = _hostEnvironment.ContentRootPath.ToString() + $"{ filepath }";
                    response.Data = filePath;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController DownloadVendorPOInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }
        #endregion

        #region Get Invoice Comments
        /// <summary>
        /// Retrieves the comments associated with a specific invoice based on the provided invoice ID.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice whose comments are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the invoice comments if the invoice exists and comments are found.
        /// - A 400 status code if the provided invoice ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetInvoiceComments")]
        public IActionResult GetInvoiceComments(Guid invoiceId)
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
                response = _purchaseOrderInvoiceRepo.GetInvoiceComments(invoiceId, true);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderInvoiceController GetInvoiceComments - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region Add Invoice Comment
        /// <summary>
        /// Adds a comment to a specific invoice based on the provided request data.
        /// </summary>
        /// <param name="request">The data required to add a comment to the invoice, including the invoice ID and the comment text.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the comment is successfully added.
        /// - A 400 status code if the request is invalid (e.g., missing comment text or invalid invoice ID).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("AddInvoiceComment")]
        public async Task<IActionResult> AddInvoiceComment([FromBody] AddInvoiceCommentRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Comments) || request.InvoiceId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var vendorName = _claimsHelper.GetVendorNameFromClaims(User.Identity as ClaimsIdentity);
                response =await _purchaseOrderInvoiceRepo.AddInvoiceComment(request, vendorName, false);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderInvoiceController AddInvoiceComment - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get PurchaseOrder Invoices
        /// <summary>
        /// Retrieves all purchase order invoices associated with a specific purchase order ID.
        /// </summary>
        /// <param name="purchaseOrderId">The ID of the purchase order for which invoices are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if purchase order invoices are successfully retrieved.
        /// - A 400 status code if the provided purchase order ID is invalid (e.g., empty GUID).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetPurchaseOrderInvoices")]
        public IActionResult GetPurchaseOrderInvoices(Guid purchaseOrderId)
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
                response = _purchaseOrderInvoiceRepo.GetPurchaseOrderInvoices(purchaseOrderId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderInvoiceController GetInvoiceComments - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
