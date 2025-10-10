using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class BillsController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<BillsController> _logger;
        private readonly IPurchaseOrderRepo _purchaseOrderRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IPurchaseOrderInvoiceRepo _purchaseOrderInvoiceRepo;
        private readonly IHostEnvironment _hostEnvironment;
        private readonly ICommonRepo _commonrepo;


        public BillsController(ILogger<BillsController> logger, IPurchaseOrderRepo purchaseOrderRepo, IClaimsHelper claimsHelper, IPurchaseOrderInvoiceRepo purchaseOrderInvoiceRepo, IHostEnvironment hostEnvironment, ICommonRepo commonRepo)
        {
            _logger = logger;
            _purchaseOrderRepo = purchaseOrderRepo;
            _claimsHelper = claimsHelper;
            _purchaseOrderInvoiceRepo = purchaseOrderInvoiceRepo;
            _hostEnvironment = hostEnvironment;
            _commonrepo = commonRepo;

        }
        #endregion

        #region Bill Process List
        [HttpGet]
        [Route("GetAllProcessBillList")]
        public IActionResult GetAllProcessBillList(int pageNumber)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.GetAllProcessBillList(pageNumber);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetPaymentCycles - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Get all process bill list from database
        /// </summary>
        /// <param name="request"> <see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all process bill if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetBillProcessList")]
        public IActionResult GetBillProcessList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetBillProcessList(request);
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

                _logger.LogError($"PurchaseOrderController GetInvoicesOnHoldList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Invoices On Hold List

        /// <summary>
        /// Get invoices on hold list from database
        /// </summary>
        /// <param name="request"> <see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all invoices on hold if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetInvoicesOnHoldList")]
        public IActionResult GetInvoicesOnHoldList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetInvoicesOnHoldList(request, userId);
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

                _logger.LogError($"PurchaseOrderController GetInvoicesOnHoldList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Invoices Ready To Batch List

        /// <summary>
        /// Get invoices ready to batch list from database
        /// </summary>
        /// <param name="request"> <see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all invoices ready to batch if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetInvoicesReadyToBatchList")]
        public IActionResult GetInvoicesReadyToBatchList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetInvoicesReadyToBatchList(request, userId);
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

                _logger.LogError($"PurchaseOrderController GetInvoicesReadyToBatchList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Invoices Waiting for approval

        /// <summary>
        /// Get invoices ready to batch list from database
        /// </summary>
        /// <param name="request"> <see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all invoices ready to batch if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetWaitingforApprovalList")]
        public IActionResult GetWaitingforApprovalList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetWaitingforApprovalList(request, userId);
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

                _logger.LogError($"PurchaseOrderController GetWaitingforApprovalList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region Partially paid invoices List

        /// <summary>
        /// Get partially paid invoices list from database
        /// </summary>
        /// <param name="request"> <see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all partially paid invoices if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetInvoicesPartiallyPaidList")]
        public IActionResult GetInvoicesPartiallyPaidList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetInvoicesPartiallyPaidList(request, userId);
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

                _logger.LogError($"PurchaseOrderController GetInvoicesPartiallyPaidList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region PO - Approve & send to Bill.com List

        /// <summary>
        /// Get PO - batch list from database
        /// </summary>
        /// <param name="request"> <see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all PO - batch list if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetPurchaseOrderBatchList")]
        public IActionResult GetPurchaseOrderBatchList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetPurchaseOrderBatchList(request, userId);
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

                _logger.LogError($"PurchaseOrderController GetPurchaseOrderBatchList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        /// <summary>
        /// Get vendor invoice ocr data from database
        /// </summary>
        /// <param name="request"> <see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with vendor invoice ocr data if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorInvoiceOcrData")]
        public IActionResult GetVendorInvoiceOcrData(string vendorName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrWhiteSpace(vendorName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.GetOcrVendorData(vendorName);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetPaymentCycles - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Add PurchaseOrderInvoiceDetail For Bill

        #region GetBillVendorList

        /// <summary>
        /// Retrieves a list of vendors who are approved and not marked as deleted from the database.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetVendorList")]
        public IActionResult GetVendorList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.GetVendorList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetPaymentCycles - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        /// <summary>
        /// Retrieves item descriptions and unit of measure (UOM) options for a specific vendor and sets default service start and end dates.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which item descriptions and UOM options are to be retrieved.</param>
        /// <param name="termId">The number of days to be added to the service start date to calculate the service end date.</param>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful with data response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("AddPurchaseOrderInvoiceDetailForBill")]
        public IActionResult AddPurchaseOrderInvoiceDetailForBill(long vendorId, double termId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var result = _purchaseOrderRepo.AddPurchaseOrderInvoiceDetailForBill(vendorId, termId);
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
                _logger.LogError($"BillsController AddPurchaseOrderInvoiceDetailForBill - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Saves a list of purchase order invoices to the database within a transaction. This method processes each invoice, including saving associated image files, invoice details, OCR data, and updating receipt records.
        /// </summary>
        /// <param name="request">A list of <see cref="PurchaseOrderInvoiceViewModel"/> objects representing the purchase order invoices to be saved. Each item includes invoice data such as vendor name, invoice number, dates, and details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if request list have no value or no any request.
        /// - A 200 status code and response with insert purchase order invoices message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("MultiplePurchaseOrderInvoiceSave")]
        public IActionResult MultiplePurchaseOrderInvoiceSave([FromBody] List<PurchaseOrderInvoiceViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.MultiplePurchaseOrderInvoiceSave(request, Guid.Parse(userId));
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    //#region Check & Update PO Criteria Status
                    ////_purchaseOrderInvoiceRepo.CheckOpenPOCriteriaStatus(response.Data);
                    //var purchaseOrderId = (Guid)response.Data;
                    //BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatus(purchaseOrderId));
                    //#endregion
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrder PurchaseOrderInvoiceSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Saves or updates a bill record in the database based on the provided request details. This includes handling the invoice image, invoice details, OCR data, and receipt information.
        /// </summary>
        /// <param name="request">A <see cref="PurchaseOrderInvoiceViewModel"/> object containing the details of the invoice to be saved or updated. This includes invoice information, details, OCR data, and associated files.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 208 status and response if invoice No already exist. 
        /// - A 400 status and response with bad request if request identifier have no value
        /// - A 200 status code and response with insert or update bill record message.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("BillSave")]
        public IActionResult BillSave([FromBody] PurchaseOrderInvoiceViewModel request)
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
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _purchaseOrderRepo.BillSave(request, Guid.Parse(userId), changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrder BillSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region  

        /// <summary>
        /// Check for bill dupicate upoaded or not 
        /// </summary>
        /// <param name="request">A list of <see cref="ProcessBillViewModel"/> objects containing the details of the process bills to be saved. Each item includes vendor name, invoice number, invoice date, due date, purchase order number, total amount, and image name.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 1 status code if single bill duplcate.
        /// - A 2 status code mutiple bill duplicate .
        /// - A 0 status code no duplicate.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("CheckDuplicateBills")]
        public IActionResult CheckDuplicateBills([FromBody] List<ProcessBillViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.CheckDuplicateBills(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"Bills CheckDuplicateBills - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        
        #endregion

        #region Process Bill Saves

        /// <summary>
        /// Saves a list of process bills to the database using a bulk insert operation.
        /// </summary>
        /// <param name="request">A list of <see cref="ProcessBillViewModel"/> objects containing the details of the process bills to be saved. Each item includes vendor name, invoice number, invoice date, due date, purchase order number, total amount, and image name.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if request list have no value or no any request.
        /// - A 200 status code and response with insert or update account detail type message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("ProcessBillsSave")]
        public IActionResult ProcessBillsSave([FromBody] List<ProcessBillViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ProcessBillsSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"Bills ProcessBillsSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of receipt items associated with a specified purchase order that have not yet been used in any invoice.
        /// </summary>
        /// <param name="purchaseId">The unique identifier of the purchase order for which receipts are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if purchaseId is empty guid.
        /// - A 200 status code if the retrieval is successful, with dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetRecieptByPo")]
        public IActionResult GetRecieptByPo(Guid purchaseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (purchaseId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var result = _purchaseOrderRepo.GetRecieptByPo(purchaseId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result.Data;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillsController GetRecieptByPo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        /// <summary>
        /// Deletes a bill record from the database based on the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the bill to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("DeleteBill")]
        public IActionResult DeleteBill(Guid id)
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
                response = _purchaseOrderRepo.DeleteBill(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController DeleteBill - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Deletes a bill record from the database based on the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the bill to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("DeleteBills")]
        public IActionResult DeleteBills(DeleteBills deleteBills)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (ModelState.IsValid)
                {
                    response = _purchaseOrderRepo.DeleteBills(deleteBills);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController DeleteBills - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        /// <summary>
        /// This is use for Bill grid column bill no dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with bill no dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BillsNoFilter")]
        public IActionResult BillsNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.BillsNoFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController BillsNoFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for Bill grid column vendor name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with vendor name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BillVendorNameFilter")]
        public IActionResult BillVendorNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.BillVendorNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController BillVendorNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for Bill grid column invoice number dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with vendor name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BillInvoiceNumberFilter")]
        public IActionResult BillInvoiceNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.BillInvoiceNumberFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController BillInvoiceNumberFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for Bill grid column po number dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with po number dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BillsPoNumberFilter")]
        public IActionResult BillsPoNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.BillsPoNumberFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController BillsPoNumberFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        /// <summary>
        /// This is use for Hold Bill grid column item bills no dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with po number dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("HoldBillsNoFilter")]
        public IActionResult HoldBillsNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.HoldBillsNoFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController HoldBillsNoFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for Hold Bill grid column item vendor name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with vendor name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("HoldBillVendorNameFilter")]
        public IActionResult HoldBillVendorNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.HoldBillVendorNameFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController HoldBillVendorNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for Hold Bill grid column item po number dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with po number dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("HoldBillPONumberFilter")]
        public IActionResult HoldBillPONumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.HoldBillPONumberFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController HoldBillPONumberFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        /// <summary>
        /// This is use for UnPaid Bill grid column item bills no dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with  item bills no dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("UnPaidBillsNoFilter")]
        public IActionResult UnPaidBillsNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.UnPaidBillsNoFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController UnPaidBillsNoFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        /// <summary>
        /// This is use for UnPaid Bill grid column vendor name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with  item bills no dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("UnPaidHoldBillVendorNameFilter")]
        public IActionResult UnPaidHoldBillVendorNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.UnPaidHoldBillVendorNameFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController UnPaidHoldBillVendorNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for UnPaid Bill grid column item po number dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with item po number dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("UnPaidHoldBillPONumberFilter")]
        public IActionResult UnPaidHoldBillPONumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.UnPaidHoldBillPONumberFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController UnPaidHoldBillPONumberFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for Batch Bills grid column batch no dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with batch no dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BatchBillsBatchNoFilter")]
        public IActionResult BatchBillsBatchNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.BatchBillsBatchNoFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController BatchBillsBatchNoFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for Batch Bills grid column submitedby name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with batch no dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("BatchBillSubmittedByNameFilter")]
        public IActionResult BatchBillSubmittedByNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.BatchBillSubmittedByNameFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController BatchBillSubmittedByNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for Closed Bill grid column bills no dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with bills no dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ClosedBillsNoFilter")]
        public IActionResult ClosedBillsNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ClosedBillsNoFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController ClosedBillsNoFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for Closed Bill grid column vendor name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with vendor name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("CloseddBillVendorNameFilter")]
        public IActionResult CloseddBillVendorNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.CloseddBillVendorNameFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController CloseddBillVendorNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// This is use for Closed Bill grid column po number dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with po number dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ClosedBillPONumberFilter")]
        public IActionResult ClosedBillPONumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ClosedBillPONumberFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BillsController ClosedBillPONumberFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the approved or reject status of a purchase order based on the provided request details.
        /// </summary>
        /// <param name="request">An <see cref="ApproveRejectViewModel"/> containing the details for changing the approval status, including the ID of the purchase order and the new approval status.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the status of the operation wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid or missing, or 
        /// <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {
                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;

                    var result = _purchaseOrderInvoiceRepo.ChangeVendorUplodedPOApprovedStatus(arvm, Guid.Parse(userId));
                    //response = result;
                    jtmvLst.Add(result.Data);               
                }
                response.Code = (int)HttpStatusCode.OK;
                response.Data = jtmvLst;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillsController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
