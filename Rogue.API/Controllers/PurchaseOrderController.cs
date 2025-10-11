using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class PurchaseOrderController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<PurchaseOrderController> _logger;
        private readonly IPurchaseOrderRepo _purchaseOrderRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IPurchaseOrderInvoiceRepo _purchaseOrderInvoiceRepo;
        private readonly IHostEnvironment _hostEnvironment;
        private readonly ICommonRepo _commonrepo;


        public PurchaseOrderController(ILogger<PurchaseOrderController> logger, IPurchaseOrderRepo purchaseOrderRepo, IClaimsHelper claimsHelper, IPurchaseOrderInvoiceRepo purchaseOrderInvoiceRepo, IHostEnvironment hostEnvironment,ICommonRepo commonRepo)
        {
            _logger = logger;
            _purchaseOrderRepo = purchaseOrderRepo;
            _claimsHelper = claimsHelper;
            _purchaseOrderInvoiceRepo = purchaseOrderInvoiceRepo;
            _hostEnvironment = hostEnvironment;
            _commonrepo = commonRepo;

        }
        #endregion

        #region GetAllPurchaseOrder- According To OLd Design
        /// <summary>
        /// Retrieves all purchase orders based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter purchase orders.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if purchase orders are successfully retrieved.
        /// - A 404 status code if no purchase orders match the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllPurchaseOrder")]
        public IActionResult GetAllPurchaseOrder([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _purchaseOrderRepo.GetAllPurchaseOrder(request);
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

                _logger.LogError($"PurchaseOrderController GetAllPurchaseOrder - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetPurchaseOrderList - According to new Design All Pos
        /// <summary>
        /// Retrieves a list of purchase orders without purchase order status ApproveAndSendToBillDotCom and based on the provided search criteria and the current user's ID.
        /// </summary>
        /// <param name="request">The search criteria used to filter the purchase orders.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the purchase orders are successfully retrieved.
        /// - A 404 status code if no purchase orders match the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetPurchaseOrderList")]
        public IActionResult GetPurchaseOrderList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetPurchaseOrderList(request, userId);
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

                _logger.LogError($"PurchaseOrderController GetPurchaseOrderList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Open PurchaseOrder List
        /// <summary>
        /// Retrieves a list of open purchase orders without purchase order status ApproveAndSendToBillDotCom and Pending and based on the provided search criteria and the current user's ID.
        /// </summary>
        /// <param name="request">The search criteria used to filter the open purchase orders.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the open purchase orders are successfully retrieved.
        /// - A 404 status code if no open purchase orders match the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetOpenPurchaseOrderList")]
        public IActionResult GetOpenPurchaseOrderList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetOpenPurchaseOrderList(request, userId);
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

                _logger.LogError($"PurchaseOrderController GetOpenPurchaseOrderList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Invoices On Hold List
        /// <summary>
        /// Retrieves a list of invoices that are on hold based on the provided search criteria and the current user's ID.
        /// </summary>
        /// <param name="request">The search criteria used to filter the invoices on hold.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the invoices on hold are successfully retrieved.
        /// - A 404 status code if no invoices on hold match the search criteria.
        /// - A 500 status code if an internal error occurs.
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
        /// Retrieves a list of invoices that are ready to be batched based perticular batch and on the provided search criteria and the current user's ID.
        /// </summary>
        /// <param name="request">The search criteria used to filter the invoices ready to be batched.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the invoices ready to batch are successfully retrieved.
        /// - A 404 status code if no invoices match the search criteria.
        /// - A 500 status code if an internal error occurs.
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

        #region Ready To Batch - Purchase Order List
        /// <summary>
        /// Retrieves a list of purchase orders that are ready to be batched and purchase order should not status ApproveAndSendToBillDotCom,rejected and no any criteria error based on the provided search criteria and the current user's ID.
        /// </summary>
        /// <param name="request">The search criteria used to filter the purchase orders ready to be batched.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the purchase orders ready to batch are successfully retrieved.
        /// - A 404 status code if no purchase orders match the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetReadyToBatchPurchaseOrderList")]
        public IActionResult GetReadyToBatchPurchaseOrderList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetReadyToBatchPurchaseOrderList(request, userId);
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

                _logger.LogError($"PurchaseOrderController GetReadyToBatchPurchaseOrderList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region PO - Approve & Send to Bill.com List
        /// <summary>
        /// Retrieves a list of purchase orders that are batched based on the provided search criteria should not status rejected and the current user's ID.
        /// </summary>
        /// <param name="request">The search criteria used to filter the batched purchase orders.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the batched purchase orders are successfully retrieved.
        /// - A 404 status code if no purchase orders match the search criteria.
        /// - A 500 status code if an internal error occurs.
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

        #region PO - Closed
        /// <summary>
        /// Retrieves a list of closed purchase orders should not status rejected and BatchStatus is ApproveAndSendToBillDotCom and based on the provided search criteria and the current user's ID.
        /// </summary>
        /// <param name="request">The search criteria used to filter the closed purchase orders.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the closed purchase orders are successfully retrieved.
        /// - A 404 status code if no closed purchase orders match the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetPurchaseOrderClosedList")]
        public IActionResult GetPurchaseOrderClosedList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetPurchaseOrderClosedList(request, userId);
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

                _logger.LogError($"PurchaseOrderController GetPurchaseOrderClosedList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region POsToAsset List
        /// <summary>
        /// Retrieves a list of purchase orders that need to be converted to assets based on the provided search criteria and the current user's ID.
        /// </summary>
        /// <param name="request">The search criteria used to filter the purchase orders that need to be converted to assets.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the purchase orders are successfully retrieved.
        /// - A 404 status code if no purchase orders match the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetPOsToAssetList")]
        public IActionResult GetPOsToAssetList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.UserId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetPOsToAssetList(request);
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

                _logger.LogError($"PurchaseOrderController GetPOsToAssetList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Convert POsItems To Asset List
        /// <summary>
        /// Retrieves a list of purchase order items that are ready to be converted to assets based on the provided search criteria and the current user's ID.
        /// </summary>
        /// <param name="request">The search criteria used to filter the purchase order items that are ready to be converted to assets.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the purchase order items are successfully retrieved.
        /// - A 404 status code if no purchase order items match the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetConvertPOsItemsToAssetList")]
        public IActionResult GetConvertPOsItemsToAssetList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.UserId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetConvertPOsItemsToAssetList(request);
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

                _logger.LogError($"PurchaseOrderController GetConvertPOsItemsToAssetList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a purchase order based on the provided details in the request model. 
        /// This endpoint consumes multipart/form-data and handles complex data submission.
        /// </summary>
        /// <param name="request">The <see cref="PurchaseOrderViewModel"/> containing purchase order details to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the purchase order is successfully saved or updated.
        /// - A 400 status code if the input data is invalid or if any required fields are missing or incorrect.
        /// - A 208 status code if a purchase order with the same number already exists.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        [Consumes("multipart/form-data")]
        public IActionResult Save([FromForm] PurchaseOrderViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.AsignedToIds = JsonConvert.DeserializeObject<List<Guid>>(request.StrAsignedToIds.ToString());

                if (request == null || string.IsNullOrEmpty(request.PurchaseOrderNo) || request.PORecurringTypeId <= 0 || request.CustomerId <= 0 ||
                    /*request.ItemClassId <= 0 ||*/ request.PaymentMethodId == Guid.Empty || request.BranchLocationId <= 0 || request.BillingTypeId == Guid.Empty ||
                   request.LeaseLocationId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (request.PurchaseOrderDetailViewModels == null || request.PurchaseOrderDetailViewModels.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "Item detail";

                    return StatusCode(response.Code, response);
                }
                if (request.PurchaseOrderDetailViewModels.Where(p => p.ReceivedQty > p.Qty).ToList().Count > 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = $"Received Quantity cannot be more than Original Quantity!";

                    return StatusCode(response.Code, response);
                }
                if (request.PurchaseOrderDetailViewModels.Any(x => x.UOMforCustomerAndVendorId == Guid.Empty))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "UOM is not defined for this vendor so you will not create PO.";
                    return StatusCode(response.Code, response);
                }


                var isDuplicate = _purchaseOrderRepo.IsDuplicatePurchaseOrderNo(request.PurchaseOrderNo, request.PurchaseOrderId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Purchase Order No {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.PurchaseOrderId != Guid.Empty)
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
                response = _purchaseOrderRepo.SavePurchaseOrder(request, changesMadeby);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    #region Check & Update PO Criteria Status

                    //_purchaseOrderInvoiceRepo.CheckOpenPOCriteriaStatus(response.Data);
                    var purchaseOrderId = (Guid)response.Data;
                    BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatus(purchaseOrderId));

                    #endregion
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Checks and updates the criteria status of a purchase order based on its ID.
        /// This method is typically executed as a background job to assess whether the purchase order meets specific criteria.
        /// </summary>
        /// <param name="purchaseOrderId">The <see cref="Guid"/> representing the unique identifier of the purchase order to be checked.</param>
        [ApiExplorerSettings(IgnoreApi = true)]
        public void CheckOpenPoCriteriaStatus(Guid purchaseOrderId)
        {
            _commonrepo.CheckOpenPOCriteriaStatus(purchaseOrderId);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a purchase order for editing purposes.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order as a string.</param>
        /// <param name="isVendorPortal">
        /// Optional. Indicates whether the request is coming from the vendor portal. 
        /// If not provided, the request is assumed to be from the admin portal.
        /// </param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the purchase order details wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the purchase order ID is invalid, or 
        /// <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string purchaseOrderId, string isVendorPortal = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(purchaseOrderId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(isVendorPortal)) // For Admin Portal
                {
                    var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                    response = _purchaseOrderRepo.GetPurchaseOrder(purchaseOrderId, userId);
                }
                else // For Vendor Portal
                {
                    response = _purchaseOrderRepo.GetPurchaseOrder(purchaseOrderId);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete Not IN Use
        /// <summary>
        /// Deletes a purchase order based on the provided purchase order ID.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order as a string.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the status of the deletion wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the purchase order ID is invalid, or 
        /// <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(purchaseOrderId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.DeletePurchaseOrder(purchaseOrderId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete
        /// <summary>
        /// Deletes a specific purchase order detail based on the provided detail ID and item code ID.
        /// </summary>
        /// <param name="purchaseOrderDetailId">The unique identifier of the purchase order detail as a long.</param>
        /// <param name="itemCodeId">The unique identifier of the item code as a <see cref="Guid"/>.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the status of the deletion wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid, or 
        /// <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpDelete]
        [Route("DeletePurchaseOrderDetail")]
        public IActionResult DeletePurchaseOrderDetail(long purchaseOrderDetailId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                if (purchaseOrderDetailId <= 0 || itemCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.DeletePurchaseOrderDetail(purchaseOrderDetailId, itemCodeId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"DepartmentController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        ///  Initializes and returns data needed to create a new purchase order like Get dropdown PurchaseOrderNo,RecurringType list,Customer list,BilingType list etc..
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the initialization data wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no data is found, or 
        /// <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _purchaseOrderRepo.Add();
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
                _logger.LogError($"PurchaseOrderController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        ///  Initializes and returns data needed to create a new purchase order like Get dropdown PurchaseOrderNo,RecurringType list,Customer list,BilingType list etc..
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the initialization data wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no data is found, or 
        /// <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("AddReceipt")]
        public IActionResult AddReceipt(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _purchaseOrderRepo.AddReceipt(purchaseOrderId);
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
                _logger.LogError($"PurchaseOrderController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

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
                response = _purchaseOrderRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete Document
        /// <summary>
        /// Deletes a document associated with a purchase order based on the provided document ID.
        /// </summary>
        /// <param name="documentId">The unique identifier of the document to be deleted, as a long.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the status of the deletion operation wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the document ID is invalid, or 
        /// <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpDelete]
        [Route("DeleteDocument")]
        public IActionResult DeleteDocument(long documentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (documentId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.DeleteDocument(documentId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController DeleteDocument - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddPurchaseOrderDetail
        /// <summary>
        /// Retrieves details necessary for adding a purchase order detail, including item descriptions and units of measure (UOM) for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The unique identifier of the vendor as a long.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the purchase order details wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no records are found for the provided vendor ID, or 
        /// <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("AddPurchaseOrderDetail")]
        public IActionResult AddPurchaseOrderDetail(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _purchaseOrderRepo.AddPurchaseOrderDetail(vendorId);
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
                _logger.LogError($"PurchaseOrderController AddPurchaseOrderDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region AddAssignAssets
        /// <summary>
        /// Retrieves and prepares the details necessary for assigning assets to a purchase order item.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order as a <see cref="Guid"/>.</param>
        /// <param name="purchaseOrderDetailId">The unique identifier of the purchase order detail as a <see cref="long"/>.</param>
        /// <param name="itemCodeId">The unique identifier of the item code as a <see cref="Guid"/>.</param>
        /// <param name="selectedItemCount">The number of items to be assigned as an <see cref="int"/>.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the asset assignment wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if any of the input parameters are invalid, a 
        /// <see cref="HttpStatusCode.NotFound"/> if no records are found, or 
        /// <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("AddAssignAssets")]
        public IActionResult AddAssignAssets(Guid purchaseOrderId, long purchaseOrderDetailId, Guid itemCodeId, int selectedItemCount)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (purchaseOrderId == Guid.Empty || purchaseOrderDetailId <= 0 || itemCodeId == Guid.Empty || selectedItemCount <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var result = _purchaseOrderRepo.AddAssignAssets(purchaseOrderId, purchaseOrderDetailId, itemCodeId, selectedItemCount);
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
                _logger.LogError($"PurchaseOrderController AddAssignAssets - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region SaveAssignAssetsFromPO
        /// <summary>
        /// Saves the assignment of assets from a purchase order based on the provided details.
        /// </summary>
        /// <param name="request">A <see cref="MultipleAssignAssetsViewModel"/> object containing the details of the assets to be assigned.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the asset assignment operation wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("SaveAssignAssetsFromPO")]
        public IActionResult SaveAssignAssetsFromPO([FromBody] MultipleAssignAssetsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _purchaseOrderRepo.SaveAssignAssetsFromPO(request, Guid.Parse(userId),changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController SaveAssignAssetsFromPO - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region SaveAssignAssets
        /// <summary>
        /// Saves or updates asset assignment details based on the provided information.
        /// </summary>
        /// <param name="request">An <see cref="AssignAssetsViewModel"/> object containing the details for the asset assignment.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the asset assignment operation wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request data is invalid, or a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("SaveAssignAssets")]
        public IActionResult SaveAssignAssets([FromBody] AssignAssetsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IsFromNewAsset ? false : request.PurchaseOrderId == Guid.Empty || request.ItemCodeId == Guid.Empty || request.DepartmentId == Guid.Empty ||
                    request.AssignTo == Guid.Empty || string.IsNullOrEmpty(request.BillableAsset))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.AssignAssetId == Guid.Empty)
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _purchaseOrderRepo.SaveAssignAssets(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController SaveAssignAssets - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AssignedAssetList
        /// <summary>
        /// Retrieves a list of all assigned assets based on the provided search criteria.
        /// </summary>
        /// <param name="request">An <see cref="SearchRequestModel"/> object containing the search criteria for retrieving assigned assets.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the asset retrieval operation wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no records are found, or a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("AssignedAssetList")]
        public IActionResult AssignedAssetList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                request.UserId = userId;
                var result = _purchaseOrderRepo.AssignedAssetList(request);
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

                _logger.LogError($"PurchaseOrderController AssignedAssetList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Is Manually Archive PO
        /// <summary>
        /// Make the specified purchase order is manually archived.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order to check.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the archival status check wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the purchase order ID is invalid, or a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("IsManuallyArchive")]
        public IActionResult IsManuallyArchive(Guid purchaseOrderId)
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
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.IsManuallyArchivePO(purchaseOrderId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController IsManuallyArchive - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Purchase Order Item List By POId
        /// <summary>
        /// Retrieves the list of items associated with a specified purchase order.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order whose items are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of items associated with the purchase order, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the purchase order ID is not provided, or a <see cref="HttpStatusCode.NotFound"/> if no items are found.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("GetPurchaseOrderItemListByPOId")]
        public IActionResult GetPurchaseOrderItemListByPOId(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (purchaseOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseProvide + "purchase Order Id";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _purchaseOrderRepo.GetPurchaseOrderItemListByPOId(purchaseOrderId, Guid.Parse(userId));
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

                _logger.LogError($"PurchaseOrderController GetPurchaseOrderItemListByPOId - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #endregion
        /// <summary>
        /// Retrieves the remaining quantity of a specific item within a purchase order.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order containing the item.</param>
        /// <param name="itemCodeId">The unique identifier of the item for which the remaining quantity is to be retrieved.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the remaining quantity of the item, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the purchase order ID is not provided.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no remaining quantity data is found for the specified item.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("GetItemDetailRemainingQty")]
        public IActionResult GetItemDetailRemainingQty(Guid purchaseOrderId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (purchaseOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseProvide + "purchase Order Id";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _purchaseOrderRepo.GetItemDetailRemainingQty(purchaseOrderId, itemCodeId, Guid.Parse(userId));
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

                _logger.LogError($"PurchaseOrderController GetItemDetailRemainingQty - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Get Purchase Order Billed Out Item List By POId
        /// <summary>
        /// Retrieves the list of billed-out items for a specified purchase order.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order for which billed-out items are to be retrieved.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the list of billed-out items for the purchase order, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the purchase order ID is not provided.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no billed-out items are found for the specified purchase order.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("GetBilledOutItemListByPOId")]
        public IActionResult GetBilledOutItemListByPOId(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (purchaseOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseProvide + "purchase Order Id";

                    return StatusCode(response.Code, response);
                }

                var result = _purchaseOrderRepo.GetBilledOutItemListByPOId(purchaseOrderId);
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

                _logger.LogError($"PurchaseOrderController GetBilledOutItemListByPOId - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Purchase Order Billable List By BatchId
        /// <summary>
        /// Retrieves the list of billable purchase orders based on a batch ID.
        /// </summary>
        /// <param name="request">The search request model containing the batch ID and other search parameters.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the list of billable purchase orders, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no billable purchase orders are found for the specified batch ID.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("GetPurchaseOrderBillableListByBatchId")]
        public IActionResult GetPurchaseOrderBillableListByBatchId([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _purchaseOrderRepo.GetPurchaseOrderBillableListByBatchId(request);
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

                _logger.LogError($"PurchaseOrderController GetPurchaseOrderBillableListByBatchId - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeVendorUplodedPOApprovedStatus
        /// <summary>
        /// Updates the approved or reject status of a vendor-uploaded purchase order and checks the criteria status if the update is successful.
        /// </summary>
        /// <param name="request">The view model containing details for approval or rejection, including the purchase order ID, approval status, and rejection reason (if applicable).</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the approval status update, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is invalid, such as missing required values.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("ChangeVendorUplodedPOApprovedStatus")]
        public IActionResult ChangeVendorUplodedPOApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count < 0 || (request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason)))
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
                _logger.LogError($"ProjectController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Download Vendor PO Invoice
        /// <summary>
        /// Downloads the invoice for a vendor's purchase order based on the provided invoice ID.
        /// </summary>
        /// <param name="InvoiceId">The unique identifier of the invoice to be downloaded.</param>
        /// <returns>
        /// An <see cref="ActionResult"/> containing the file path of the downloaded invoice if successful, or an error message if the invoice cannot be found or if an error occurs.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if the invoice cannot be found or an error occurs during processing.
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
                    string filePath = _hostEnvironment.ContentRootPath.ToString() + $"{filepath}";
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
        /// Retrieves comments associated with a specific invoice.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice for which comments are to be retrieved.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the comments for the specified invoice, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the invoice ID is not provided or is invalid.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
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
                response = _purchaseOrderInvoiceRepo.GetInvoiceComments(invoiceId, false);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetInvoiceComments - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add Invoice Comment
        /// <summary>
        /// Adds a comment to a specific invoice.
        /// </summary>
        /// <param name="request">The view model containing the comment details, including the invoice ID and the comment text.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is invalid, such as missing comment text or invoice ID.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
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
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response =await _purchaseOrderInvoiceRepo.AddInvoiceComment(request, changesMadeby, true);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AddInvoiceComment - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region UploadPOInvoice 
        /// <summary>
        /// Uploads a purchase order invoice provided by the vendor.
        /// </summary>
        /// <param name="request">The view model containing the details of the vendor-uploaded invoice, including the file and related data.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the upload operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is null or invalid.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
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
                string firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                string lastName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                string chanesMadebyName = firstName + ' ' + lastName;
                response = _purchaseOrderInvoiceRepo.UploadPOInvoice(request, chanesMadebyName, true);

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

        #endregion


        #region AddPOTransferRequest
        /// <summary>
        /// Initiates a transfer request for a specific purchase order including lists of employees, billing types, and projects.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order for which the transfer request is to be added.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the transfer request operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the purchase order ID is invalid or not provided.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no record is found for the specified purchase order ID.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("AddPOTransferRequest")]
        public IActionResult AddPOTransferRequest(Guid purchaseOrderId)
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
                var result = _purchaseOrderRepo.AddPOTransferRequest(purchaseOrderId);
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
                _logger.LogError($"PurchaseOrderController AddPOTransferRequest - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add PO Transfer
        /// <summary>
        /// Adds a transfer entry for a specific purchase order.
        /// </summary>
        /// <param name="request">The view model containing details for the transfer, including the transfer date, purchase order ID, and employee ID.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the transfer operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is null or any required values are missing or invalid.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("AddPOTransfer")]
        public IActionResult AddPOTransfer([FromBody] POTransferViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.TransferDate == null || request.PurchaseOrderId == Guid.Empty || request.EmployeeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userid = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.AddPOTransfer(request, Guid.Parse(userid));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AddPOTransfer - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
        /// <summary>
        /// Releases a specific purchase order based on the provided purchase order ID.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order to be released.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the release operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the purchase order ID is invalid or not provided.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("ReleasePurchaseOrder")]
        public IActionResult ReleasePurchaseOrder(Guid purchaseOrderId)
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
                response = _purchaseOrderRepo.ReleasePurchaseOrder(purchaseOrderId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ReleasePurchaseOrder - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Saves the release details for a specific purchase order, including hauling and general ledger information.
        /// </summary>
        /// <param name="request">The view model containing details for releasing the purchase order, including hauled by ID, release GL code ID, and a list of item IDs.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the save operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is null or any required values are missing or invalid.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("ReleasePurchaseOrderSave")]
        public IActionResult ReleasePurchaseOrderSave([FromBody] ReleasePurchaseOrderViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.HauledById == Guid.Empty || request.ReleaseGLCodeId == Guid.Empty || request.ItemListIds.Count <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ReleasePurchaseOrderSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ReleasePurchaseOrderSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the all release log for purchase orders based on the specified search criteria.
        /// </summary>
        /// <param name="request">The view model containing search criteria for the purchase order release log.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the release log data if found, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no records match the search criteria.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("POReleaseLog")]
        public IActionResult POReleaseLog([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POReleaseLog(request);
                if (response != null)
                {
                    response.Data = response.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POReleasLog - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the all transfer log for purchase orders based on the specified search criteria.
        /// </summary>
        /// <param name="request">The view model containing search criteria for the purchase order transfer log.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the transfer log data if found, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no records match the search criteria.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("POTransferLog")]
        public IActionResult POTransferLog([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POTransferLog(request);
                if (response != null)
                {
                    response.Data = response.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POTransferLog - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Changes the approved or reject status of a purchase order transfer request based on the provided details.
        /// </summary>
        /// <param name="request">The view model containing details for changing the approval status, including the request ID, approved status, and reject reason if applicable.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the status change operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is null, or required values are missing or invalid.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatusPOTransfer")]
        public IActionResult ChangeApprovedStatusPOTransfer(POTransferApproveRejectViewModel request)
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
                response = _purchaseOrderRepo.ChangeApprovedStatusPOTransfer(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController ChangeApprovedStatusPOTransfer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #region UpdateItemDetailReceivedQty
        /// <summary>
        /// Updates the received quantity for multiple item details in a purchase order.
        /// </summary>
        /// <param name="request">A list of view models containing details for updating the received quantities of items in a purchase order.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the update operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("UpdateItemDetailReceivedQty")]
        public IActionResult UpdateItemDetailReceivedQty([FromBody] List<POItemDetailReceivedQtyViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.UpdateItemDetailReceivedQty(request);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != Guid.Empty)
                {
                    #region Check & Update PO Criteria Status

                    //_purchaseOrderInvoiceRepo.CheckOpenPOCriteriaStatus(response.Data);
                    var purchaseOrderId = (Guid)response.Data;
                    BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatus(purchaseOrderId));

                    #endregion
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController UpdateItemDetailReceivedQty - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Saves the received quantities for multiple purchase item details in a purchase order.
        /// </summary>
        /// <param name="request">A list of view models containing details for saving the received quantities of items in a purchase order.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the save operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("SavePurchaseItemDetailReceivedQty")]
        public IActionResult SavePurchaseItemDetailReceivedQty([FromBody] List<PurchaseItemDetailReceivedQtyViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.SavePurchaseItemDetailReceivedQty(request, Guid.Parse(userId));
                if (response.Code == (int)HttpStatusCode.OK && response.Data != Guid.Empty)
                {
                    #region Check & Update PO Criteria Status

                    //_purchaseOrderInvoiceRepo.CheckOpenPOCriteriaStatus(response.Data);
                    var purchaseOrderId = (Guid)response.Data;
                    BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatus(purchaseOrderId));

                    #endregion
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController SavePurchaseItemDetailReceivedQty - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region GetArchivedPurchaseOrderList
        /// <summary>
        /// Retrieves a list of archived purchase orders based on the specified search criteria.
        /// </summary>
        /// <param name="request">The view model containing search criteria for retrieving archived purchase orders.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the archived purchase order list data if found, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no records match the search criteria.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("GetArchivedPurchaseOrderList")]
        public IActionResult GetArchivedPurchaseOrderList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _purchaseOrderRepo.GetArchivedPurchaseOrderList(request, userId);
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

                _logger.LogError($"PurchaseOrderController GetArchivedPurchaseOrderList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes an archived purchase order by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the archived purchase order to be deleted.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the delete operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the provided identifier is invalid.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpDelete]
        [Route("DeleteArchivedPurchaseOrder")]
        public IActionResult DeleteArchivedPurchaseOrder(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.DeleteArchivedPurchaseOrder(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController DeleteArchivedPurchaseOrder - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        [HttpPost]
        [Route("AllDeleteArchivedPurchaseOrder")]
        public IActionResult AllDeleteArchivedPurchaseOrder([FromBody] List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!ids.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.AllDeleteArchivedPurchaseOrder(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #endregion

        #region View History Detail
        /// <summary>
        /// Retrieves the details of a specific history entry based on its identifier.
        /// </summary>
        /// <param name="historyId">The unique identifier of the history entry to retrieve details for.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the history details if found, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the provided identifier is invalid (less than or equal to zero).
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("ViewHistoryDetail")]
        public IActionResult ViewHistoryDetail(long historyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (historyId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.ViewHistoryDetail(historyId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ViewHistoryDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Retrieves detailed information for a specific invoice based on its identifier.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice to retrieve details for.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the invoice details if found, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the provided identifier is invalid (i.e., Guid.Empty).
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("GetInvoiceDetail")]
        public IActionResult GetInvoiceDetail(Guid invoiceId)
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
                response = _purchaseOrderRepo.GetInvoiceDetail(invoiceId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetInvoiceDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Creates a purchase invoice for a given purchase order based on its unique identifier.
        /// </summary>
        /// <param name="purchaseId">The unique identifier of the purchase order for which the invoice is to be created.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the invoice creation process, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the provided identifier is invalid (i.e., null or Guid.Empty).
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("CreatePurchaseInvoice")]
        public IActionResult CreatePurchaseInvoice(Guid purchaseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (purchaseId == null || purchaseId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userid = new Guid(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                response = _purchaseOrderRepo.CreatePurchaseInvoice(purchaseId, userid);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AddPOTransfer - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Before save multipart form data now commented
        /// <summary>
        /// Saves or updates a purchase order invoice based on the provided data.
        /// </summary>
        /// <param name="request">The <see cref="PurchaseOrderInvoiceViewModel"/> containing the details of the invoice to be saved or updated.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the save or update operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is invalid (e.g., null or with an empty PurchaseOrderId).
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        //[HttpPost]
        //[Route("PurchaseOrderInvoiceSave")]
        //public IActionResult PurchaseOrderInvoiceSave([FromBody] PurchaseOrderInvoiceViewModel request)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        if (request == null || request.PurchaseOrderId == Guid.Empty)
        //        {
        //            response.Code = (int)HttpStatusCode.BadRequest;
        //            response.Message = CommonString.InvalidInputValues;

        //            return StatusCode(response.Code, response);
        //        }

        //        var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
        //        if (request.InvoiceId != Guid.Empty)
        //        {
        //            request.UpdatedBy = Guid.Parse(userId);
        //            request.UpdatedDate = DateTime.UtcNow;
        //        }
        //        else
        //        {
        //            request.CreatedBy = Guid.Parse(userId);
        //            request.CreatedDate = DateTime.UtcNow;
        //        }
        //        var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
        //        var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
        //        string changesMadeby = firstName + ' ' + lastName;
        //        response = _purchaseOrderRepo.PurchaseOrderInvoiceSave(request, changesMadeby);
        //        if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            #region Check & Update PO Criteria Status

        //            //_purchaseOrderInvoiceRepo.CheckOpenPOCriteriaStatus(response.Data);
        //            var purchaseOrderId = (Guid)response.Data;
        //            BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatus(purchaseOrderId));

        //            #endregion
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;

        //        _logger.LogError($"PurchaseOrder PurchaseOrderInvoiceSave - {ex}");
        //    }
        //    return StatusCode(response.Code, response);
        //} 
        #endregion


        /// <summary>
        /// Saves or updates a purchase order invoice based on the provided data.
        /// </summary>
        /// <param name="request">The <see cref="PurchaseOrderInvoiceViewModel"/> containing the details of the invoice to be saved or updated.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the save or update operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is invalid (e.g., null or with an empty PurchaseOrderId).
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("PurchaseOrderInvoiceSave")]
        [Consumes("multipart/form-data")]
        public IActionResult PurchaseOrderInvoiceSave([FromForm] PurchaseOrderInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.PurchaseOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.InvoiceId != Guid.Empty)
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
                response = _purchaseOrderRepo.PurchaseOrderInvoiceSave(request, changesMadeby);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    #region Check & Update PO Criteria Status

                    //_purchaseOrderInvoiceRepo.CheckOpenPOCriteriaStatus(response.Data);
                    var purchaseOrderId = (Guid)response.Data;
                    BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatus(purchaseOrderId));

                    #endregion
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



        [HttpPost]
        [Route("SaveInvoiceAttachement")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveInvoiceAttachement([FromForm] AttachmentRequest request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response =await _purchaseOrderRepo.SaveInvoiceAttachement(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController SaveInvoiceAttachement - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("SavePOInvoiceAttachements")]
        [Consumes("multipart/form-data")]
        public IActionResult SavePOInvoiceAttachements([FromForm] AttachmentRequest request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response =  _purchaseOrderRepo.SavePOInvoiceAttachements(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController SavePOInvoiceAttachements - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the details for editing a specific purchase order invoice.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice to be edited.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the retrieval operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the provided invoiceId is null or empty.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("EditPurchaseOrderInvoice")]
        public IActionResult EditPurchaseOrderInvoice(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (invoiceId == null || invoiceId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userid = new Guid(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                response = _purchaseOrderRepo.EditPurchaseOrderInvoice(invoiceId, userid);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController EditPurchaseOrderInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves and prepares details for items related to a specific purchase order, including item descriptions and unit of measure (UOM) information for the vendor.
        /// </summary>
        /// <param name="purchaseId">The unique identifier of the purchase order to which the new item will be added.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the addition operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the provided purchaseId is null or empty.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("AddNewItemInInvoiceDetail")]
        public IActionResult AddNewItemInInvoiceDetail(Guid purchaseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (purchaseId == null || purchaseId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userid = new Guid(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                response = _purchaseOrderRepo.AddNewItemInInvoiceDetail(purchaseId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AddNewItemInInvoiceDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the tax rate for a specific item associated with a vendor.
        /// </summary>
        /// <param name="vendorId">The unique identifier of the vendor.</param>
        /// <param name="itemCodeId">The unique identifier of the item code.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the tax rate information, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if either the vendorId is less than or equal to zero or the itemCodeId is empty.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("GetItemTaxRate")]
        public IActionResult GetItemTaxRate(long vendorId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0 || itemCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userid = new Guid(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                response = _purchaseOrderRepo.GetItemTaxRate(vendorId, itemCodeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetItemTaxRate - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the batch invoice details based on the provided batch identifier.
        /// </summary>
        /// <param name="batchId">The unique identifier of the batch.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the batch invoice information, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the batchId is empty.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("GetBatchInvoiceByBatchId")]
        public IActionResult GetBatchInvoiceByBatchId(Guid batchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (batchId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userid = new Guid(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                response = _purchaseOrderRepo.GetBatchInvoiceByBatchId(batchId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetBatchInvoiceByBatchId - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region PO Get Invoice Comments
        /// <summary>
        /// Retrieves comments associated with a specific purchase order.
        /// </summary>
        /// <param name="poId">The unique identifier of the purchase order.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the purchase order comments, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the poId is empty.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("GetPOComments")]
        public IActionResult GetPOComments(Guid poId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (poId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.GetPOComments(poId, false);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetPOComments - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region PO Add Invoice Comment
        /// <summary>
        /// Adds a comment to a specific purchase order.
        /// </summary>
        /// <param name="request">The details of the comment to be added, including the comment text and the purchase order ID.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is null, the comment is empty, or the purchase order ID is empty.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("AddPOComment")]
        public IActionResult AddPOComment([FromBody] AddPOCommentRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Comments) || request.PurchaseOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _purchaseOrderRepo.AddPOComment(request, changesMadeby, true);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AddPOComment - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region AddPOReceiveItem
        /// <summary>
        /// Retrieves a list of items associated with a specific purchase order, including their total and remaining quantities.
        /// </summary>
        /// <param name="purchaseOrderId">The ID of the purchase order to which the received item will be added.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the purchase order ID is empty.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("AddPOReceiveItem")]
        public IActionResult AddPOReceiveItem(Guid purchaseOrderId)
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
                response = _purchaseOrderRepo.AddPOReceiveItem(purchaseOrderId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AddPOReceiveItem - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region Save & Update POReceiveItem
        /// <summary>
        /// Saves the details of items received for a specified purchase order.
        /// </summary>
        /// <param name="request">The details of the received items, including the purchase order ID, receipt number, receive date, and the list of received items.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the operation, wrapped in an <see cref="ApiResponseModel"/>.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is invalid, including cases where the purchase order ID is empty, the receipt number is missing, 
        /// the receive date is not provided or invalid, no items are selected, received quantities exceed total quantities, or item codes are not defined.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpPost]
        [Route("SavePOReceiveItem")]
        [Consumes("multipart/form-data")]
        public IActionResult SavePOReceiveItem([FromForm] PurchaseOrderReceiveItemsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.PurchaseOrderId == Guid.Empty || string.IsNullOrEmpty(request.ReceiptNo) || request.ReceiveDate == null || request.ReceiveDate == DateTime.MinValue)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (request.PurchaseOrderReceiveItems == null || request.PurchaseOrderReceiveItems.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseSelectAtLeastOne + "receipt.";

                    return StatusCode(response.Code, response);
                }
                if (request.PurchaseOrderReceiveItems.Where(p => p.ReceiveQty > p.TotalQty).ToList().Count > 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = $"Received Quantity cannot be more than Total Quantity.";

                    return StatusCode(response.Code, response);
                }
                if (request.PurchaseOrderReceiveItems.Any(x => x.ItemCodeId == Guid.Empty))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Item Code not defined. Cannot create a receipt.";
                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _purchaseOrderRepo.SavePOReceiveItem(request);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    #region Check & Update PO Criteria Status

                    //_purchaseOrderInvoiceRepo.CheckOpenPOCriteriaStatus(response.Data);
                    var purchaseOrderId = (Guid)response.Data;
                    BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatus(purchaseOrderId));

                    #endregion
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController SavePOReceiveItem - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get PO Receive Item
        /// <summary>
        /// Retrieves the details of a specific purchase order receive item by its ID.
        /// </summary>
        /// <param name="POReceiveItemId">The unique identifier of the purchase order receive item to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing an <see cref="ApiResponseModel"/> with the details of the purchase order receive item.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the ID is invalid (empty GUID).
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> in case of an exception.
        /// </returns>
        [HttpGet]
        [Route("GetPOReceiveItem")]
        public IActionResult GetPOReceiveItem(Guid POReceiveItemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (POReceiveItemId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.GetPOReceiveItem(POReceiveItemId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetPOReceiveItem - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Download Vendor PO Invoice
        /// <summary>
        /// Downloads a purchase order document by its ID.
        /// </summary>
        /// <param name="documentId">The unique identifier of the document to download.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> with the file path of the downloaded document if successful.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if the document cannot be found or an error occurs.
        /// </returns>
        [HttpGet]
        [Route("DownloadPoDocument")]
        public ActionResult DownloadPoDocument(long documentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string filepath = _purchaseOrderInvoiceRepo.DownloadPoDocument(documentId);
                if (filepath != null)
                {
                    string filePath = _hostEnvironment.ContentRootPath.ToString() + $"{filepath}";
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



        #region Billed Out INV Section

        //TODO:This commented code remove after below method
        ///// <summary>
        ///// Retrieves the billed-out invoice sections for a given purchase order or invoice ID.
        ///// </summary>
        ///// <param name="purchaseOrderId">The purchase order ID to filter the sections. Can be null or empty if <paramref name="InvId"/> is provided.</param>
        ///// <param name="InvId">The invoice ID to filter the sections. Can be null or empty if <paramref name="purchaseOrderId"/> is provided.</param>
        ///// <returns>
        ///// An <see cref="ApiResponseModel"/> containing the billed-out invoice sections if successful.
        ///// Returns a <see cref="HttpStatusCode.BadRequest"/> if both <paramref name="purchaseOrderId"/> and <paramref name="InvId"/> are empty.
        ///// </returns>
        //[HttpGet]
        //[Route("BilledOutInvSection")]
        //public IActionResult BilledOutInvSection(string purchaseOrderId, string InvId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        if (string.IsNullOrEmpty(purchaseOrderId) && string.IsNullOrEmpty(InvId))
        //        {
        //            response.Code = (int)HttpStatusCode.BadRequest;
        //            response.Message = CommonString.InvalidInputValues;

        //            return StatusCode(response.Code, response);
        //        }

        //        var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
        //        response = _purchaseOrderRepo.GetBilledOutPOInvSectinos(purchaseOrderId, InvId, userId);

        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;

        //        _logger.LogError($"PurchaseOrderController BilledOutInvSection - {ex}");
        //    }
        //    return StatusCode(response.Code, response);
        //}


        /// <summary>
        /// Retrieves the billed-out invoice sections for a given purchase order or invoice ID.
        /// </summary>
        /// <param name="purchaseOrderId">The purchase order ID to filter the sections. Can be null or empty if <paramref name="InvId"/> is provided.</param>
        /// <param name="InvId">The invoice ID to filter the sections. Can be null or empty if <paramref name="InvId"/> is provided.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the billed-out invoice sections if successful.
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if both <paramref name="purchaseOrderId"/> and <paramref name="InvId"/> are empty.
        /// </returns>
        [HttpGet]
        [Route("BilledOutInvSection")]
        public IActionResult BilledOutInvSection(string purchaseOrderId, string InvId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(purchaseOrderId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.GetBilledOutPOInvSectinos(purchaseOrderId, InvId, userId);

            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController BilledOutInvSection - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        /// <summary>
        /// Saves the assigned receipt invoices.
        /// </summary>
        /// <param name="ReceiptList">A list of <see cref="SaveAssignReceiptInvoiceViewModel"/> objects representing the receipts and their assigned invoices.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation. 
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if <paramref name="ReceiptList"/> is null or empty.
        /// </returns>
        [HttpPost]
        [Route("SaveAssignReceiptInvoice")]
        public IActionResult SaveAssignReceiptInvoice([FromBody] List<SaveAssignReceiptInvoiceViewModel> ReceiptList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (ReceiptList == null && ReceiptList.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.SaveAssignReceiptInvoice(ReceiptList);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HolidayController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves payment information for invoices, including a list of available payment methods and default dates for payment and due date.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("AddPaymentInfo")]
        public IActionResult AddPaymentInfo()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.AddPaymentInfo();
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder AddPaymentInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of payment information based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search request model containing the criteria for retrieving payment information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetPaymentInfoList")]
        public IActionResult GetPaymentInfoList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                request.UserId = userId;
                var result = _purchaseOrderRepo.GetPaymentInfoList(request);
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

                _logger.LogError($"ManageAssetController GetEditAssetDocumentList - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("GetAllPaymentOfBill")]
        public IActionResult GetAllPaymentOfBill(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.GetAllPaymentOFBill(invoiceId);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController GetAllPaymentOfBill - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Saves or updates payment information for a given purchase order.
        /// </summary>
        /// <param name="request">The payment information view model containing details to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required information.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save or update process.
        /// </returns>
        [HttpPost]
        [Route("SaveOrUpdatePaymentInfo")]
        public IActionResult SaveOrUpdatePaymentInfo([FromBody] POInvoicePaymentInfoViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.PurchaseOrderId == Guid.Empty || request.PaymentMethodId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.PaymentInfoId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _purchaseOrderRepo.SaveOrUpdatePaymentInfo(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrder SaveOrUpdatePaymentInfo - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves payment information for editing based on the provided payment info ID.
        /// </summary>
        /// <param name="paymentInfoId">The unique identifier of the payment information to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the payment info ID is invalid.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("EditPaymentInfo")]
        public IActionResult EditPaymentInfo(Guid paymentInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (paymentInfoId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.GetPaymentInfo(paymentInfoId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrder EditPaymentInfo - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Deletes the payment information associated with the specified payment info ID.
        /// </summary>
        /// <param name="paymentInfoId">The unique identifier of the payment information to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the payment info ID is invalid.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// </returns>
        [HttpDelete]
        [Route("DeletePaymentInfo")]
        public IActionResult DeletePaymentInfo(Guid paymentInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (paymentInfoId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.DeletePaymentInfo(paymentInfoId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrder DeletePaymentInfo - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Changes the approved or reject status of the payment information based on the provided request details.
        /// </summary>
        /// <param name="request">The view model containing details for changing the approval status, including the ID of the payment information, the new status, and optionally a rejection reason.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the request is invalid, such as missing required fields or an empty rejection reason when the status is rejected.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the status change process.
        /// </returns>
        [HttpPost]
        [Route("PaymentInfoChangeApprovedStatus")]
        public IActionResult PaymentInfoChangeApprovedStatus(ApproveRejectViewModel request)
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
                var result = _purchaseOrderRepo.PaymentInfoChangeApprovedStatus(request, userId);
                response = result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder PaymentInfoChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the payment cycles for a specified purchase order.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order for which payment cycles are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the purchase order ID is invalid.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetPaymentCycles")]
        public IActionResult GetPaymentCycles(Guid purchaseOrderId)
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
                response = _purchaseOrderRepo.GetPaymentCycles(purchaseOrderId);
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
        /// Retrieves OCR (Optical Character Recognition) data for invoices associated with a specified vendor.
        /// </summary>
        /// <param name="vendorId">The unique identifier of the vendor for which OCR data is to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the vendor ID is invalid (negative value).
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetInvoiceOcrData")]
        public IActionResult GetInvoiceOcrData(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId < 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.GetInvoiceOcrData(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetPaymentCycles - {ex}");
            }
            return StatusCode(response.Code, response);
        }




        [HttpGet]
        [Route("GetNextGLCodes")]
        public ActionResult GetNextGLCodes(string searchTerm = "", int page = 1, int pageSize = 25, Guid? crntGlCodeId = (Guid?)null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.GetNextGLCodes(searchTerm, page, pageSize, crntGlCodeId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket GetItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }




        #region DropDown Filter
        /// <summary>
        /// Retrieves a list of purchase order numbers for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListPONumberListFilter")]
        public IActionResult POListPONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListPONumberListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListPONumberListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of purchase order types for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListPOTypeListFilter")]
        public IActionResult POListPOTypeListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListPOTypeListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListPOTypeListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of actions for filtering purposes related to purchase orders.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListActionListFilter")]
        public IActionResult POListActionListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListActionListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListActionListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of billable options for filtering purposes related to purchase orders.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListBillableListFilter")]
        public IActionResult POListBillableListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListBillableListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListBillableListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of billed options for filtering purposes related to purchase orders.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListBilledListFilter")]
        public IActionResult POListBilledListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListBilledListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListBilledListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of vendors for filtering purposes related to purchase orders.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListVendorListFilter")]
        public IActionResult POListVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListVendorListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListVendorListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of requestors for filtering purposes related to purchase orders.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListRequestorListFilter")]
        public IActionResult POListRequestorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListRequestorListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListRequestorListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of locations for filtering purposes related to purchase orders.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListLocationListFilter")]
        public IActionResult POListLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListLocationListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of users or entities who have submitted purchase orders for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListSubmmitedByListFilter")]
        public IActionResult POListSubmmitedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListSubmmitedByListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListSubmmitedByListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of users or entities who have approved purchase orders for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListApprovedByListFilter")]
        public IActionResult POListApprovedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListApprovedByListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListApprovedByListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of invoice numbers for purchase orders, useful for filtering purchase orders based on invoice numbers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListInvoiceNumberListFilter")]
        public IActionResult POListInvoiceNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListInvoiceNumberListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListInvoiceNumberListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of batch numbers for purchase orders, which can be used to filter purchase orders based on batch numbers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POListBatchNumberListFilter")]
        public IActionResult POListBatchNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POListBatchNumberListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POListBatchNumberListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of open purchase order numbers, which can be used to filter purchase orders based on their open status.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POOpenPONumberListFilter")]
        public IActionResult POOpenPONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POOpenPONumberListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POOpenPONumberListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of purchase order types for open purchase orders. This can be used to filter open purchase orders based on their type.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POOpenPOTypeListFilter")]
        public IActionResult POOpenPOTypeListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POOpenPOTypeListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POOpenPOTypeListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of billable options for open purchase orders. This can be used to filter open purchase orders based on their billable status.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POOpenBillableListFilter")]
        public IActionResult POOpenBillableListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POOpenBillableListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POOpenBillableListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of vendors for open purchase orders. This can be used to filter open purchase orders based on their associated vendors.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POOpenVendorListFilter")]
        public IActionResult POOpenVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POOpenVendorListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POOpenVendorListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of requestors for open purchase orders. This can be used to filter open purchase orders based on their associated requestors.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POOpenRequestorListFilter")]
        public IActionResult POOpenRequestorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POOpenRequestorListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POOpenRequestorListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of locations for open purchase orders. This can be used to filter open purchase orders based on their associated locations.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POOpenLocationListFilter")]
        public IActionResult POOpenLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POOpenLocationListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POOpenLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of users who have submitted open purchase orders. This can be used to filter open purchase orders based on the submitter's details.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POOpenSubmmitedByListFilter")]
        public IActionResult POOpenSubmmitedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POOpenSubmmitedByListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POOpenSubmmitedByListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of users who have approved open purchase orders. This can be used to filter open purchase orders based on the approver's details.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POOpenApprovedByListFilter")]
        public IActionResult POOpenApprovedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POOpenApprovedByListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POOpenApprovedByListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of invoice numbers for open purchase orders. This can be used to filter open purchase orders based on their invoice numbers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POOpenInvoiceNumberListFilter")]
        public IActionResult POOpenInvoiceNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POOpenInvoiceNumberListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POOpenInvoiceNumberListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of batch numbers for open purchase orders. This can be used to filter open purchase orders based on their batch numbers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POOpenBatchNumberListFilter")]
        public IActionResult POOpenBatchNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POOpenBatchNumberListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POOpenBatchNumberListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of purchase order numbers for closed purchase orders. This can be used to filter closed purchase orders based on their purchase order numbers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POClosePONumberListFilter")]
        public IActionResult POClosePONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POClosePONumberListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POClosePONumberListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of vendors associated with closed purchase orders. This can be used to filter closed purchase orders based on their vendors.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POCloseVendorListFilter")]
        public IActionResult POCloseVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POCloseVendorListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POCloseVendorListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Retrieves the service date for a given receipt based on the receipt ID and term.
        /// </summary>
        /// <param name="receiptId">The unique identifier for the receipt.</param>
        /// <param name="termId">The unique identifier for the paymentTerm.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the receipt ID is empty.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetRecieptServiceDate")]
        public IActionResult GetRecieptServiceDate(Guid receiptId, Guid termId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (receiptId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.GetRecieptServiceDate(receiptId, termId);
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
        /// Retrieves the service date for a given receipt based on the receipt ID and term.
        /// </summary>
        /// <param name="receiptId">The unique identifier for the receipt.</param>
        /// <param name="termId">The unique identifier for the paymentTerm.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.BadRequest"/> if the receipt ID is empty.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetReceiptDetailForPOBillLines")]
        public IActionResult GetReceiptDetailForPOBillLines(Guid receiptId, Guid termId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (receiptId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _purchaseOrderRepo.GetReceiptDetailForPOBillLines(receiptId, termId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetReceiptDetailForPOBillLines - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        /// <summary>
        /// Retrieves a list of all closed bills based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter the closed bills.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.NotFound"/> if no closed bills are found.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetAllBillsClosed")]
        public IActionResult GetAllBillsClosed([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.GetAllBillsClosed(request);
                if (response != null)
                {
                    response.Data = response.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetAllBillsClosed - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of branches for asset transactions based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POtoAssetTransactionBranchListFilter")]
        public IActionResult POtoAssetTransactionBranchListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.POtoAssetTransactionBranchListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POtoAssetTransactionBranchListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of purchase orders for asset transactions based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POtoAssetPOListFilter")]
        public IActionResult POtoAssetPOListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.POtoAssetPOListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POtoAssetPOListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of locations for asset transactions based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POtoAssetLocationListFilter")]
        public IActionResult POtoAssetLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.POtoAssetLocationListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POtoAssetLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of transaction types for asset transactions based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POtoAssetTransactionTypeListFilter")]
        public IActionResult POtoAssetTransactionTypeListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.POtoAssetTransactionTypeListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POtoAssetTransactionTypeListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of item descriptions for asset transactions based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POtoAssetItemDescListFilter")]
        public IActionResult POtoAssetItemDescListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.POtoAssetItemDescListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POtoAssetItemDescListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of archived purchase order numbers based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("ArchivedPONumberListFilter")]
        public IActionResult ArchivedPONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ArchivedPONumberListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ArchivedPONumberListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of archived purchase order types based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("ArchivedPOTypeListFilter")]
        public IActionResult ArchivedPOTypeListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ArchivedPOTypeListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ArchivedPOTypeListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of archived purchase order actions based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("ArchivedPOActionListFilter")]
        public IActionResult ArchivedPOActionListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ArchivedPOActionListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ArchivedPOActionListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of archived purchase orders based on the billable status, filtered by the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("ArchivedPOBillableListFilter")]
        public IActionResult ArchivedPOBillableListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ArchivedPOBillableListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ArchivedPOBillableListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of archived purchase orders filtered by vendor status, based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("ArchivedPOVendorListFilter")]
        public IActionResult ArchivedPOVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ArchivedPOVendorListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ArchivedPOVendorListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of archived purchase orders filtered by requestor status, based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("ArchivedPORequestorListFilter")]
        public IActionResult ArchivedPORequestorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ArchivedPORequestorListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ArchivedPORequestorListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of archived purchase orders filtered by location status, based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("ArchivedPOLocationListFilter")]
        public IActionResult ArchivedPOLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ArchivedPOLocationListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ArchivedPOLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of asset IDs available for assignment, based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("AssignAssetIDSListFilter")]
        public IActionResult AssignAssetIDSListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.AssignAssetIDSListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AssignAssetIDSListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of asset descriptions available for assignment, based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("AssignAssetDescListFilter")]
        public IActionResult AssignAssetDescListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.AssignAssetDescListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AssignAssetDescListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of asset categories available for assignment, based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("AssignAssetCategoryListFilter")]
        public IActionResult AssignAssetCategoryListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.AssignAssetCategoryListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AssignAssetCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of asset departments available for assignment, based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("AssignAssetDepartmentListFilter")]
        public IActionResult AssignAssetDepartmentListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.AssignAssetDepartmentListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AssignAssetDepartmentListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of assignable assets based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("AssignAssetAssignToListFilter")]
        public IActionResult AssignAssetAssignToListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.AssignAssetAssignToListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AssignAssetAssignToListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of current administrators for asset assignment based on the user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation. 
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("AssignAssetCurrentAdminListFilter")]
        public IActionResult AssignAssetCurrentAdminListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.AssignAssetCurrentAdminListFilter(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController AssignAssetCurrentAdminListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("GetItemNameUsingGLCode")]
        public ActionResult GetItemNameUsingGLCode(Guid glCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.GetItemNameByGLCode(glCodeId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController GetItemNameUsingGLCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }
        
        
        [HttpGet]
        [Route("GetItems")]
        public ActionResult GetItems(string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.GetItems(searchTerm, page, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController GetItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }


        [HttpGet]
        [Route("GetNetDueById")]
        public IActionResult GetNetDueById(Guid id)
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
                response = _purchaseOrderRepo.GetNetDueById(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetNetDueById - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region Branch Mapping Data
        /// <summary>
        /// Retrieves the branch mapping data for a specified branch location.
        /// </summary>
        /// <param name="branchLocationId">The unique identifier for the branch location.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no branch mapping data is found for the given branch location ID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the branch mapping data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillBranchMappingData")]
        public IActionResult FillBranchMappingData(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _purchaseOrderRepo.FillBranchMappingData(branchLocationId);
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
                _logger.LogError($"PurchaseOrderController FillBranchMappingData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        [HttpGet]
        [Route("GetPODetailItems")]
        public ActionResult GetPODetailItems(long vendorId,string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.GetPODetailItems(vendorId,searchTerm, page, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController GetPODetailItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }

        [HttpGet]
        [Route("GetPOInvoiceAttachements")]
        public ActionResult GetPOInvoiceAttachements(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.GetPOInvoiceAttachements(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController GetPOInvoiceAttachements - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }


        [HttpGet]
        [Route("GetBilledOutBillDetail")]
        public IActionResult GetBilledOutBillDetail(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (invoiceId==Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.GetBilledOutBillDetail(invoiceId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController GetBilledOutBillDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }



        #region POReleaseNumberFilter
        /// <summary>
        /// Retrieves a filtered list of purchase order release numbers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filtered list of release numbers.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POReleaseNumberFilter")]
        public IActionResult POReleaseNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POReleaseNumberFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POReleaseNumberFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region POReleaseUserNameFilter

        /// <summary>
        /// Retrieves a filtered list of purchase order release usernames.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filtered list of usernames.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POReleaseUserNameFilter")]
        public IActionResult POReleaseUserNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POReleaseUserNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POReleaseUserNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region POReleaseGLCodeNameFilter
        /// <summary>
        /// Retrieves a filtered list of purchase order release GL code names.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filtered list of GL code names.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POReleaseGLCodeNameFilter")]
        public IActionResult POReleaseGLCodeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POReleaseGLCodeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POReleaseGLCodeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region POReleaseHaulerNameFilter
        /// <summary>
        /// Retrieves a filtered list of purchase order release hauler names.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filtered list of hauler names.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POReleaseHaulerNameFilter")]
        public IActionResult POReleaseHaulerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POReleaseHaulerNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POReleaseHaulerNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region POTransferNumberFilter
        /// <summary>
        /// Retrieves a filtered list of purchase order transfer numbers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filtered list of transfer numbers.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POTransferNumberFilter")]
        public IActionResult POTransferNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POTransferNumberFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POTransferNumberFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region POTransferUserNameFilter
        /// <summary>
        /// Retrieves a filtered list of purchase order transfer user names.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filtered list of transfer user names.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POTransferUserNameFilter")]
        public IActionResult POTransferUserNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POTransferUserNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POTransferUserNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region POTransferReceiptNameFilter
        /// <summary>
        /// Retrieves a filtered list of purchase order transfer receipt names.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the filtered list of transfer receipt names.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POTransferReceiptNameFilter")]
        public IActionResult POTransferReceiptNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POTransferReceiptNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POTransferReceiptNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region POTransferBillingTypeFilter
        /// <summary>
        /// Retrieves a filtered list of purchase order transfer billing types.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filtered list of transfer billing types.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POTransferBillingTypeFilter")]
        public IActionResult POTransferBillingTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POTransferBillingTypeFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POTransferBillingTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region POTransferProjectNameFilter
        /// <summary>
        /// Retrieves a filtered list of project names for purchase order transfers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filtered list of project names.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("POTransferProjectNameFilter")]
        public IActionResult POTransferProjectNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _purchaseOrderRepo.POTransferProjectNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController POTransferProjectNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ConvertPOsToAssetsItemDescFilter
        /// <summary>
        /// Retrieves a filtered list of asset item descriptions for converting purchase orders to assets.
        /// </summary>
        /// <param name="itemCodeId">The unique identifier for the item code.</param>
        /// <param name="purchaseOrderId">The unique identifier for the purchase order.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filtered list of asset item descriptions.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("ConvertPOsToAssetsItemDescFilter")]
        public IActionResult ConvertPOsToAssetsItemDescFilter(Guid itemCodeId, Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _purchaseOrderRepo.ConvertPOsToAssetsItemDescFilter(itemCodeId, purchaseOrderId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrderController ConvertPOsToAssetsItemDescFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
