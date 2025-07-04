using Hangfire;
using Intuit.Ipp.Core.Configuration;
using Intuit.Ipp.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using Rogue.API.Controllers;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using PurchaseOrder = Rogue.Common.DBModels.PurchaseOrder;
using User = Rogue.Common.DBModels.User;

namespace Rogue.API.Repository
{
    public interface IPurchaseOrderRepo
    {
        /// <summary>
        /// Get all purchase orders from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllPuchaseOrder(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all purchase orders without purchase order status ApproveAndSendToBillDotCom from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPurchaseOrderList(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// Get all Purchase order items and also purchase order status approve and can't ApproveAndSendToBillDotCom and item should be rogue asset.
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPOsToAssetList(SearchRequestModel searchRequest);

        /// <summary>
        /// Retrieves and converts items from a specific purchase order into a list of assets based on user roles and search criteria.
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetConvertPOsItemsToAssetList(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all purchase orders without purchase order status ApproveAndSendToBillDotCom and Pending from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetOpenPurchaseOrderList(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// Get all purchase orders  purchase order should not status ApproveAndSendToBillDotCom,rejected and no any criteria error from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetReadyToBatchPurchaseOrderList(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// Get all purchase orders  purchase order should not status rejected from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPurchaseOrderBatchList(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// Get all purchase orders  purchase order should not status rejected and BatchStatus is ApproveAndSendToBillDotCom from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPurchaseOrderClosedList(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// Get perticular purchase order based on purchase order id with purchase order item details, purchase order document and perticular purchase order generated invoice,
        /// also with drop down list like Customer,BilingType,Projects etc..
        /// </summary>
        /// <param name="purchaseOrderId">The PurchaseOrder identifier.</param>
        /// <param name="createdUserId">The Current login userid identifier.</param>
        /// <returns></returns>
        ApiResponseModel GetPuchaseOrder(string purchaseOrderId, string createdUserId = "");

        /// <summary>
        /// Insert or update purchase order  with purchase order items and documents etc.. in database.
        /// </summary>
        /// <param name="request"><see cref="PurchaseOrderViewModel"/>The PurchaseOrder model.</param>
        /// <param name="changesMadeBy">The Current login user name identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SavePurchaseOrder(PurchaseOrderViewModel request, string changesMadeBy);

        /// <summary>
        /// Check purchase order duplicate exist or not in database
        /// </summary>
        /// <param name="purchaseOrderNo">The customer identifier.</param>
        /// <param name="purchaseOrderId">The purchase order identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicatePurchaseOrderNo(string purchaseOrderNo, Guid purchaseOrderId);

        /// <summary>
        /// Get dropdown list data like PurchaseOrderNo,RecurringType list,Customer list,BilingType list etc..
        /// </summary>
        /// <returns>
        ///The <see cref="PurchaseOrderViewModel"/> object.
        /// </returns>
        PurchaseOrderViewModel Add();

        /// <summary>
        /// Get dropdown list data like PurchaseOrderNo,RecurringType list,Customer list,BilingType list etc..
        /// </summary>
        /// <returns>
        ///The <see cref="PurchaseOrderViewModel"/> object.
        /// </returns>
        PurchaseOrderReceiveItemsViewModel AddReceipt(Guid purchaseOrerId);

        /// <summary>
        /// Change purchase order status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Delete purchase order by perticular purchase order id from database.
        /// </summary>
        /// <param name="purchaseOrderId">The PurchaseOrder identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeletePuchaseOrder(string purchaseOrderId);

        /// <summary>
        /// Delete purchase order document by perticular document id from database.
        /// </summary>
        /// <param name="documentId">The PurchaseOrderDocuments identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteDocument(long documentId);

        /// <summary>
        /// Retrieves details necessary for adding a purchase order detail, including item descriptions and units of measure (UOM) for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which the purchase order details are to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        PurchaseOrderDetailViewModel AddPurchaseOrderDetail(long vendorId);

        /// <summary>
        /// Retrieves and prepares the details necessary for assigning assets to a purchase order item.
        /// </summary>
        /// <param name="purchaseOrderId">The ID of the purchase order to which assets are being assigned.</param>
        /// <param name="purchaseOrderDetailId">The ID of the purchase order detail for which assets are being assigned.</param>
        /// <param name="itemCodeId">The ID of the item code related to the asset assignment.</param>
        /// <param name="selectedItemCount">The number of items selected for assignment.</param>
        /// <returns>
        ///The <see cref="AssignAssetsViewModel"/> object.
        /// </returns>
        AssignAssetsViewModel AddAssignAssets(Guid purchaseOrderId, long purchaseOrderDetailId, Guid itemCodeId, int selectedItemCount);

        /// <summary>
        /// Saves the details of assets assigned from a purchase order and updates the corresponding purchase order detail.
        /// </summary>
        /// <param name="request">An instance of <see cref="MultipleAssignAssetsViewModel"/> containing the list of assets to be assigned.</param>
        /// <param name="currentUserId">The ID of the user performing the assignment.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveAssignAssetsFromPO(MultipleAssignAssetsViewModel request, Guid currentUserId, string changesMadeBy);

        /// <summary>
        /// Saves or updates the details of an asset based on the provided information.
        /// </summary>
        /// <param name="request">An instance of <see cref="AssignAssetsViewModel"/> containing the details of the asset to be saved or updated.</param>
        /// <returns>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveAssignAssets(AssignAssetsViewModel request, string changesMadeBy);

        /// <summary>
        /// Get all assigned asset from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AssignedAssetList(SearchRequestModel searchRequest);

        /// <summary>
        /// Marks a specified purchase order as manually archived and sends a notification email about the archival.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order to be archived.</param>
        /// <param name="currentUserId">The unique identifier of the user performing the archival.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel IsMauallyAchivePO(Guid purchaseOrderId, Guid currentUserId);

        /// <summary>
        /// Get all purchase order for specific vendor and also po should be approved from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorsPurchaseOrders(SearchRequestModel searchRequest, long currentVendorId);

        /// <summary>
        /// Retrieves detailed information for a specific purchase order, including associated invoice details if available.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order to retrieve details for.</param>
        /// <param name="invoiceId">The unique identifier of the invoice associated with the purchase order. If not provided, invoice details are excluded.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorPurchaseOrderDetail(Guid purchaseOrderId, Guid invoiceId);

        /// <summary>
        /// Get all purchase order with invoice details for specific vendor and also po not rejected from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPurchaseOrderPaymentInfos(SearchRequestModel searchRequest, long currentVendorId);

        /// <summary>
        /// Retrieves a list of items for a specified purchase order, including details about received quantities and remaining quantities.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order for which to retrieve item details.</param>
        /// <param name="userId">The unique identifier of the user requesting the details. Used to populate the received by name if necessary.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPurchaseOrderItemListByPOId(Guid purchaseOrderId, Guid userId);

        /// <summary>
        /// Retrieves details of received quantities for a specific item in a purchase order, including information about who received the items.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order containing the item.</param>
        /// <param name="itemCodeId">The unique identifier of the item code to retrieve details for.</param>
        /// <param name="userId">The unique identifier of the user requesting the details. Used to populate the name of the person who received the items if necessary.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemDetailRemainingQty(Guid purchaseOrderId, Guid itemCodeId, Guid userId);

        /// <summary>
        /// Retrieves a list of billed-out items for a specific purchase order using a stored procedure.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order for which billed-out items are to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBilledOutItemListByPOId(Guid purchaseOrderId);

        /// <summary>
        /// Retrieves the view model for adding a purchase order transfer request, including lists of employees, billing types, and projects.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order for which the transfer request is to be created.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        POTransferViewModel AddPOTransferRequest(Guid purchaseOrderId);

        /// <summary>
        /// Adds a transfer request for a purchase order, including logging the transfer and updating the purchase order details.
        /// </summary>
        /// <param name="request">The <see cref="POTransferViewModel"/> object containing the details of the transfer request.</param>
        /// <param name="currentUserId">The unique identifier of the user initiating the transfer request.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddPOTransfer(POTransferViewModel request, Guid currentUserId);

        /// <summary>
        /// Retrieves details for releasing a purchase order, including lists of haulers, GL codes, and items associated with the purchase order.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order to be released.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReleasePurchaseOrder(Guid purchaseOrderId);

        /// <summary>
        /// Saves the release details of a purchase order, including updating the purchase order and its items, and logging the release action.
        /// </summary>
        /// <param name="request">The details of the release request including GL code, release date, hauler ID, and a list of item IDs to be marked as released.</param>
        /// <param name="userId">The unique identifier of the user performing the release action.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReleasePurchaseOrderSave(ReleasePurchaseOrderViewModel request, Guid userId);
        //ApiResponseModel ReleaseAndTransferLog(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all purchase order release log from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POReleaseLog(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all purchase order transfer log from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POTransferLog(SearchRequestModel searchRequest);

        /// <summary>
        /// Change purchase order transfer status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatusPOTransfer(POTransferApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Delete purchase order derail item by perticular prchase order detai id from database.
        /// </summary>
        /// <param name="PrchaseOrderDetaiId">The Purchase Order Detail identifier.</param>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeletePurchaseOrderDetail(long PrchaseOrderDetaiId, Guid itemCodeId, Guid currentUserId);

        /// <summary>
        /// Updates the received quantities of items in purchase order details based on the provided list of item details.
        /// </summary>
        /// <param name="request">A list of <see cref="POItemDetailReceivedQtyViewModel"/> objects containing the purchase order detail IDs and the updated received quantities.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UpdateItemDetailReceivedQty(List<POItemDetailReceivedQtyViewModel> request);

        /// <summary>
        /// Saves received quantities of items for a specific purchase order by updating or adding entries in the database.
        /// </summary>
        /// <param name="request">A list of <see cref="PurchaseItemDetailReceivedQtyViewModel"/> objects, each containing details about the received items including the purchase order ID, item code ID, received date, and the user who received the items.</param>
        /// <param name="userId">The unique identifier of the user performing the update.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SavePurchaseItemDetailReceivedQty(List<PurchaseItemDetailReceivedQtyViewModel> request, Guid userId);

        /// <summary>
        /// Get all archived purchase order from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetArchivedPurchaseOrderList(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// Marks a specified archived purchase order as deleted by updating its status in the database.
        /// </summary>
        /// <param name="Id">The unique identifier of the purchase order to be marked as deleted.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteArchivedPurchaseOrder(Guid Id);
        ApiResponseModel AllDeleteArchivedPurchaseOrder(List<Guid> Id);

        /// <summary>
        /// Get purchase order history like insert,update,delete or approve/reject etc. based on history id
        /// </summary>
        /// <param name="historyId">The ItemCodeHistory identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ViewHistoryDetail(long historyId);

        /// <summary>
        /// Retrieves the details of a specific invoice, including associated purchase order information, invoice lists, comments, and file details.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice to retrieve.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetInvoiceDetail(Guid invoiceId);

        /// <summary>
        /// Creates a view model for a purchase invoice based on the specified purchase order ID.
        /// </summary>
        /// <param name="purchaseId">The unique identifier of the purchase order for which the invoice is being created.</param>
        /// <param name="userId">The unique identifier of the user creating the invoice.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CreatePurchaseInvoice(Guid purchaseId, Guid userId);

        /// <summary>
        /// Saves or updates a purchase order invoice based on the provided request data. 
        /// If an existing invoice is provided (identified by a non-empty <paramref name="request.InvoiceId"/>), 
        /// it updates the existing invoice and related details. Otherwise, it creates a new invoice.
        /// </summary>
        /// <param name="request"><see cref="PurchaseOrderInvoiceViewModel"/>The data required to save or update the purchase order invoice, 
        /// including invoice details, related item details, and file information.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PurchaseOrderInvoiceSave(PurchaseOrderInvoiceViewModel request, string changesMadeBy);

        /// <summary>
        /// Get purchase order invoice by perticular invoice id from database.
        /// </summary>
        /// <param name="invoiceId">The PurchaseOrderInvoices identifier.</param>
        /// <param name="userId">The current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EditPurchaseOrderInvoice(Guid invoiceId, Guid userId);

        /// <summary>
        /// Retrieves and prepares details for items related to a specific purchase order, including item descriptions and unit of measure (UOM) information for the vendor.
        /// </summary>
        /// <param name="purchaseId">The unique identifier of the purchase order for which the item details are to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddNewItemInInvoiceDetail(Guid purchaseId);

        /// <summary>
        /// Retrieves the tax rate and item code name for a specific item and vendor.
        /// </summary>
        /// <param name="vendorId">The unique identifier of the vendor for which the tax rate is to be retrieved.</param>
        /// <param name="itemCodeId">The unique identifier of the item for which the tax rate and name are to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemTaxRate(long vendorId, Guid itemCodeId);
        //Tuple<bool, string> IsPODetailUsed(long PrchaseOrderDetaiId, Guid itemCodeId);

        /// <summary>
        /// Get all invoice on hold from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetInvoicesOnHoldList(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// Get all bill process from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBillProcessList(SearchRequestModel searchRequest);

        ApiResponseModel GetAllProcessBillList(int pageNumber);

        /// <summary>
        /// Get all purchase order invoices based on perticular batch from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPurchaseOrderBillableListByBatchId(SearchRequestModel searchRequest);

        /// <summary>
        /// Retrieves a list of purchase order invoices associated with a specific batch ID.
        /// </summary>
        /// <param name="batchId">The unique identifier of the batch for which the invoices are to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBatchInvoiceByBatchId(Guid batchId);

        /// <summary>
        /// Get all purchase order invoices those ready for batch perticular batch from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetInvoicesReadyToBatchList(SearchRequestModel searchRequest, Guid currentUserId);
        ApiResponseModel GetWaitingforApprovalList(SearchRequestModel searchRequest, Guid currentUserId);


        /// <summary>
        /// Get all purchase order invoices that is partially paid
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetInvoicesPartiallyPaidList(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// Retrieves comments associated with a specific purchase order based on the user's panel type (vendor or admin).
        /// </summary>
        /// <param name="poId">The unique identifier of the purchase order for which comments are to be retrieved.</param>
        /// <param name="IsVendorPanel">A boolean indicating whether the request is coming from the vendor panel (true) or the admin panel (false).</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPOComments(Guid poId, bool IsVendorPanel);

        /// <summary>
        /// Adds a comment to a specific purchase order.
        /// </summary>
        /// <param name="request">An <see cref="AddPOCommentRequestViewModel"/> object containing the details of the comment to be added, including the purchase order ID, comment text, and user type.</param>
        /// <param name="CommentedByName">The name of the user who is adding the comment.</param>
        /// <param name="isCommentFromAdminPanel">A boolean indicating whether the comment is being added from the admin panel (true) or from another source (false).</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddPOComment(AddPOCommentRequestViewModel request, string CommentedByName, bool isCommentFromAdminPanel);

        /// <summary>
        /// Retrieves a list of items associated with a specific purchase order, including their total and remaining quantities.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order for which the items are to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddPOReceiveItem(Guid purchaseOrderId);

        Task<ApiResponseModel> SaveInvoiceAttachement(AttachmentRequest attachmentUploadViewModels);

        ApiResponseModel SavePOInvoiceAttachements(AttachmentRequest attachmentUploadViewModels);

        /// <summary>
        /// Saves or updates the details of a received item for a purchase order, including handling file uploads and updating item details.
        /// </summary>
        /// <param name="request">An <see cref="PurchaseOrderReceiveItemsViewModel"/> object containing the details of the received item, including purchase order ID, invoice number, receipt number, receive date, and item details.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SavePOReceiveItem(PurchaseOrderReceiveItemsViewModel request);

        /// <summary>
        /// Retrieves the details of a specific purchase order receive item, including related items and their quantities.
        /// </summary>
        /// <param name="POReceiveItemId">The unique identifier of the purchase order receive item.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPOReceiveItem(Guid POReceiveItemId);

        /// <summary>
        /// Get perticular purchase order based on purchase order id and invoice id for Billed out purchase order,
        /// also with drop down list like Customer,BilingType,Projects etc..
        /// </summary>
        /// <param name="purchaseOrderId">The PurchaseOrder identifier.</param>
        /// <param name="invId">The PurchaseOrderInvoices identifier.</param>
        /// <param name="createdUserId">The Current login userid identifier.</param>
        /// <returns></returns>
        ApiResponseModel GetBilledOutPOInvSectinos(string purchaseOrderId, string invId, string createdUserId = "");

        /// <summary>
        /// Assigns invoices to receipt items based on the provided list of receipt and invoice mappings.
        /// </summary>
        /// <param name="ReceiptList">A list of <see cref="SaveAssignReceiptInvoiceViewModel"/> objects, each containing a receipt ID and an invoice ID for mapping.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveAssignReceiptInvoice(List<SaveAssignReceiptInvoiceViewModel> ReceiptList);

        /// <summary>
        /// Retrieves payment information for invoices, including a list of available payment methods and default dates for payment and due date.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddPaymentInfo();

        /// <summary>
        /// Saves or updates payment information based on the provided <see cref="POInvoicePaymentInfoViewModel"/> request.
        /// </summary>
        /// <param name="request">The <see cref="POInvoicePaymentInfoViewModel"/> containing payment details to be saved or updated.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveOrUpdatePaymentInfo(POInvoicePaymentInfoViewModel request);

        ApiResponseModel GetAllPaymentOFBill(Guid invoiceId);

        /// <summary>
        /// Retrieves payment information based on the provided payment info ID.
        /// </summary>
        /// <param name="paymentInfoId">The unique identifier of the payment information to retrieve.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPaymentInfo(Guid paymentInfoId);

        /// <summary>
        /// Marks the payment information as deleted based on the provided payment info ID.
        /// </summary>
        /// <param name="paymentInfoId">The unique identifier of the payment information to mark as deleted.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeletePaymentInfo(Guid paymentInfoId);

        /// <summary>
        /// Get all purchase order payment info based on purchase order and invoice payment from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPaymentInfoList(SearchRequestModel searchRequest);

        /// <summary>
        /// Change purchase order payment info status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PaymentInfoChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId);

        /// <summary>
        /// Retrieves payment cycle details associated with a given purchase order ID.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier for the purchase order whose payment cycles are to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPaymentCycles(Guid purchaseOrderId);

        /// <summary>
        /// Retrieves Optical Character Recognition (OCR) data for invoices associated with a specified vendor.
        /// </summary>
        /// <param name="vendorId">The unique identifier of the vendor for whom the invoice OCR data is to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel GetInvoiceOcrData(long vendorId);

        /// <summary>
        /// Retrieves the service start and end dates for a given receipt, as well as associated item codes based on a specified term.
        /// </summary>
        /// <param name="receiptId">The unique identifier of the receipt for which the service dates and item codes are to be retrieved.</param>
        /// <param name="term">The number of days to add to the service start date to calculate the service end date.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetRecieptServiceDate(Guid receiptId, Guid termId);


        /// <summary>
        /// Retrieves the receipt detail.
        /// </summary>
        /// <param name="receiptId">The unique identifier of the receipt for which the service dates and item codes are to be retrieved.</param>
        /// <param name="termId">The unique identifier of payment Terms.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetReceiptDetailForPOBillLines(Guid receiptId, Guid termId);

        /// <summary>
        /// Retrieves the net due.
        /// </summary>
        /// <param name="id">The unique identifier of the Payment terms.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetNetDueById(Guid id);

        #region DropDown Filter

        /// <summary>
        /// This is use for PO List grid column ponumber dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListPONumberListFilter();

        /// <summary>
        /// This is use for PO List grid column potype dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListPOTypeListFilter();

        /// <summary>
        /// This is use for PO List grid column action taken dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListActionListFilter();

        /// <summary>
        /// This is use for PO List grid column billable dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListBillableListFilter();

        /// <summary>
        /// This is use for PO List grid column billed dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListBilledListFilter();

        /// <summary>
        /// This is use for PO List grid column vendor dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListVendorListFilter();

        /// <summary>
        /// This is use for PO List grid column requestor dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListRequestorListFilter();

        /// <summary>
        /// This is use for PO List grid column location dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListLocationListFilter();

        /// <summary>
        /// This is use for PO List grid column submmitedby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListSubmmitedByListFilter();

        /// <summary>
        /// This is use for PO List grid column approvedby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListApprovedByListFilter();

        /// <summary>
        /// This is use for PO List grid column invoice number dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListInvoiceNumberListFilter();

        /// <summary>
        /// This is use for PO List grid column batch number dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POListBatchNumberListFilter();

        /// <summary>
        /// This is use for PO Open grid column ponumber dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POOpenPONumberListFilter();

        /// <summary>
        /// This is use for PO Open grid column potype dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POOpenPOTypeListFilter();

        /// <summary>
        /// This is use for PO Open grid column billable dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POOpenBillableListFilter();

        /// <summary>
        /// This is use for PO Open grid column vendor dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POOpenVendorListFilter();

        /// <summary>
        /// This is use for PO Open grid column requestor dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POOpenRequestorListFilter();

        /// <summary>
        /// This is use for PO Open grid column location dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POOpenLocationListFilter();

        /// <summary>
        /// This is use for PO Open grid column submmitedby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POOpenSubmmitedByListFilter();

        /// <summary>
        /// This is use for PO Open grid column approvedby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POOpenApprovedByListFilter();

        /// <summary>
        /// This is use for PO Open grid column invoice number dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POOpenInvoiceNumberListFilter();

        /// <summary>
        /// This is use for PO Open grid column batch number dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POOpenBatchNumberListFilter();

        /// <summary>
        /// This is use for PO Close grid column ponumber dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POClosePONumberListFilter();

        /// <summary>
        /// This is use for PO Close grid column vendor dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POCloseVendorListFilter();
        #endregion

        /// <summary>
        /// Get all purcha seorder batch invoices those status have ApproveAndSendToBillDotCom from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllBillsClosed(SearchRequestModel searchRequest);

        /// <summary>
        /// Retrieves OCR-related data for a specified vendor, including OCR configuration, payment cycles, purchase orders, and sales tax options.
        /// </summary>
        /// <param name="vendorName">The name of the vendor for which OCR data is to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetOcrVendorData(string vendorName);

        /// <summary>
        /// Retrieves a list of vendors who are approved and not marked as deleted from the database.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorList();

        ApiResponseModel GetItems(string searchTerm = "", int page = 1, int pageSize = 25);
        ApiResponseModel GetItemNameByGLCode(Guid glCodeId);

        /// <summary>
        /// Saves a list of purchase order invoices to the database within a transaction. This method processes each invoice, including saving associated image files, invoice details, OCR data, and updating receipt records.
        /// </summary>
        /// <param name="request">A list of <see cref="PurchaseOrderInvoiceViewModel"/> objects representing the purchase order invoices to be saved. Each item includes invoice data such as vendor name, invoice number, dates, and details.</param>
        /// <param name="currentUserId">The unique identifier of the current user making the request. This value is used to set the creator of the invoice records.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel MultiplePurchaseOrderInvoiceSave(List<PurchaseOrderInvoiceViewModel> request, Guid currentUserId);

        /// <summary>
        /// check For Duplicate Bill Upoads 
        /// </summary>
        /// <param name="request">A list of <see cref="ProcessBillViewModel"/> objects representing the purchase order invoices to be saved. Each item includes invoice data such as vendor name, invoice number, dates, and details.</param>
        /// <param name="currentUserId">The unique identifier of the current user making the request. This value is used to set the creator of the invoice records.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CheckDuplicateBills(List<ProcessBillViewModel> request, Guid currentUserId);

        /// <summary>
        /// Saves a list of process bills to the database using a bulk insert operation.
        /// </summary>
        /// <param name="request">A list of <see cref="ProcessBillViewModel"/> objects containing the details of the process bills to be saved. Each item includes vendor name, invoice number, invoice date, due date, purchase order number, total amount, and image name.</param>
        /// <param name="currentUserId">The unique identifier of the current user making the request. Used to set the creator of the process bill records.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProcessBillsSave(List<ProcessBillViewModel> request, Guid currentUserId);

        /// <summary>
        /// Retrieves item descriptions and unit of measure (UOM) options for a specific vendor and sets default service start and end dates.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which item descriptions and UOM options are to be retrieved.</param>
        /// <param name="term">The number of days to be added to the service start date to calculate the service end date.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        PurchaseOrderInvoiceDetailViewModel AddPurchaseOrderInvoiceDetailForBill(long vendorId, double term);

        /// <summary>
        /// Saves or updates a bill record in the database based on the provided request details. This includes handling the invoice image, invoice details, OCR data, and receipt information.
        /// </summary>
        /// <param name="request">A <see cref="PurchaseOrderInvoiceViewModel"/> object containing the details of the invoice to be saved or updated. This includes invoice information, details, OCR data, and associated files.</param>
        /// <param name="currentUserId">The unique identifier of the current user making the request. Used to set the creator of the invoice record.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BillSave(PurchaseOrderInvoiceViewModel request, Guid currentUserId, string changesMadeby);

        /// <summary>
        /// Retrieves a list of receipt items associated with a specified purchase order that have not yet been used in any invoice.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order for which receipts are to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetRecieptByPo(Guid purchaseOrderId);

        /// <summary>
        /// Deletes a bill record from the database based on the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the bill to be deleted.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteBill(Guid id);

        /// <summary>
        /// Deletes a bill record from the database based on the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the bill to be deleted.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteBills(DeleteBills request);

        /// <summary>
        /// This is use for PO To Asset grid column transaction branch dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POtoAssetTransactionBranchListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO To Asset grid column purchase order dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POtoAssetPOListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO To Asset grid column location dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POtoAssetLocationListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO To Asset grid column transaction type dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POtoAseetTransactionTypeListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO To Asset grid column item description dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POtoAseetItemDescListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO Archived grid column item ponumber dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ArchivedPONumberListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO Archived grid column item potype dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ArchivedPOTypeListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO Archived grid column item Action taken dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ArchivedPOActionListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO Archived grid column item billable dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ArchivedPOBillableListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO Archived grid column item vendor dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ArchivedPOVendorListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO Archived grid column item requestor dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ArchivedPORequestorListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO Archived grid column item location dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ArchivedPOLocationListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Assign Asset grid column item AssetIDs dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AssignAssetIDSListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Assign Asset grid column item assign asset description dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AssignAssetDescListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Assign Asset grid column item category dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AssignAssetCategoryListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Assign Asset grid column item department dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AssignAssetDepartmentListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Assign Asset grid column item assignto dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AssignAssetAssignToListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Assign Asset grid column item current admin dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AssignAssetCurrentAdminListFilter(Guid currentUserId);

        /// <summary>
        /// This is use for PO Release grid column release number dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POReleaseNumberFilter();

        /// <summary>
        /// This is use for PO Release grid column user name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POReleaseUserNameFilter();

        /// <summary>
        /// This is use for PO Release grid column gl code name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POReleaseGLCodeNameFilter();

        /// <summary>
        /// This is use for PO Release grid column hauler name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POReleaseHaulerNameFilter();

        /// <summary>
        /// This is use for PO Transfer grid column transfer number dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POTransferNumberFilter();

        /// <summary>
        /// This is use for PO Transfer grid column user name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POTransferUserNameFilter();

        /// <summary>
        /// This is use for PO Transfer grid column receipt name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POTransferReceiptNameFilter();

        /// <summary>
        /// This is use for PO Transfer grid column billing type dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POTransferBillingTypeFilter();

        /// <summary>
        /// This is use for PO Transfer grid column project name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POTransferProjectNameFilter();

        /// <summary>
        /// This is use for Bill grid column bill no dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BillsNoFilter();

        /// <summary>
        /// This is use for Bill grid column vendor name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BillVendorNameFilter();

        /// <summary>
        /// This is use for Bill grid column invoice number dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BillInvoiceNumberFilter();

        /// <summary>
        /// This is use for Bill grid column po number dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BillsPoNumberFilter();

        /// <summary>
        /// This is use for Hold Bill grid column item bills no dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel HoldBillsNoFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Hold Bill grid column item vendor name dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel HoldBillVendorNameFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Hold Bill grid column item po number dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel HoldBillPONumberFilter(Guid currentUserId);

        /// <summary>
        /// This is use for UnPaid Bill grid column item bills no dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UnPaidBillsNoFilter(Guid currentUserId);

        /// <summary>
        /// This is use for UnPaid Bill grid column item vendor name dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UnPaidHoldBillVendorNameFilter(Guid currentUserId);

        /// <summary>
        /// This is use for UnPaid Bill grid column item po number dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UnPaidHoldBillPONumberFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Batch Bills grid column item batch no dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BatchBillsBatchNoFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Batch Bills grid column item submitedby name dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BatchBillSubmitedByNameFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Closed Bill grid column item bills no dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ClosedBillsNoFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Closed Bill grid column item vendor name dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CloseddBillVendorNameFilter(Guid currentUserId);

        /// <summary>
        /// This is use for Closed Bill grid column item po number dropdown filter
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ClosedBillPONumberFilter(Guid currentUserId);

        /// <summary>
        /// Retrieves a list of item descriptions for assets associated with a specified purchase order and item code, applying filters based on user roles.
        /// </summary>
        /// <param name="itemCodeId">The unique identifier of the item code to filter the asset descriptions by.</param>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order to filter the asset descriptions by.</param>
        /// <param name="currentUserId">The unique identifier of the current user. Used to determine if the user has "Super Admin" role privileges.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ConvertPOsToAssetsItemDescFilter(Guid itemCodeId, Guid purchaseOrderId, Guid currentUserId);


        /// <summary>
        /// Retrieves a list of GL code using lazy loading.
        /// </summary>
        /// <param name="searchTerm">The record search.</param>
        /// <param name="page">The record start with which page .</param>
        /// <param name="pageSize">The page size..</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetNextGLCodes(string searchTerm = "", int page = 1, int pageSize = 25, Guid? crntGlCodeId = (Guid?)null);

        POBranchBasedDropdownData FillBranchMappingData(long branchLocationId);

        ApiResponseModel GetPODetailItems(long vendorId, string searchTerm = "", int page = 1, int pageSize = 25);

        ApiResponseModel GetPOInvoiceAttachements(Guid id);

        ApiResponseModel GetBilledOutBillDetail(Guid invoiceId, Guid currentUserId);
    };

    public class PurchaseOrderRepo : IPurchaseOrderRepo
    {
        private readonly ILogger<PurchaseOrderRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        public IHostEnvironment _hostingEnvironment;
        private readonly IEmailHelper _emailHelper;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailNoticeRecipientsRepo _emailNoticeRecipientsRepo;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly IBillDotComRepository _billDotComRepo;

        public PurchaseOrderRepo(ILogger<PurchaseOrderRepo> logger, RogueDbContext _db, IConfiguration configuration, IHostEnvironment hostingEnvironment, IWebHostEnvironment environment, IEmailNoticeRecipientsRepo emailNoticeRecipientsRepo, IEmailHelper emailHelper, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, IBillDotComRepository billDotComRepo)
        {
            _logger = logger;
            db = _db;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _emailNoticeRecipientsRepo = emailNoticeRecipientsRepo;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _billDotComRepo = billDotComRepo;

        }

        public ApiResponseModel GetAllPuchaseOrder(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                PurchaseOrderListViewModelData purchaseOrderListViewModelData = new PurchaseOrderListViewModelData();
                List<PurchaseOrderListViewModel> model = new List<PurchaseOrderListViewModel>();
                db.LoadStoredProc("dbo.SP_Datatable_PurchaseOrder")
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<PurchaseOrderListViewModel>().ToList();
                   });

                IQueryable<PurchaseOrderListViewModel> purchaseOrderListViewModel = model.AsQueryable<PurchaseOrderListViewModel>();
                string searchText = searchRequest.searchText;
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    purchaseOrderListViewModel = purchaseOrderListViewModel.Where(e => e.PurchaseOrderNo.Contains(searchText, StringComparison.CurrentCultureIgnoreCase) || e.RequestBy.Contains(searchText, StringComparison.CurrentCultureIgnoreCase) ||
                   (e.CustomerName != null && e.CustomerName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)) || (e.BillableName != null && e.BillableName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)) ||
                   (e.JobTicketNo != null && e.JobTicketNo.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)) || (e.GLCode != null && e.GLCode.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)) ||
                   (e.VendorName != null && e.VendorName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)) || (e.SupervisorName != null && e.SupervisorName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)) ||
                   (e.LeaseLocationName != null && e.LeaseLocationName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)) || (e.YardLocationName != null && e.YardLocationName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)) ||
                   (e.POType != null && e.POType.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)));
                }
                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplyFiltering(searchRequest.request.Filters);
                purchaseOrderListViewModelData.Total = purchaseOrderListViewModel.Count();
                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplySorting(searchRequest.request.Sorts);
                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                purchaseOrderListViewModelData.Data = purchaseOrderListViewModel.ToList();
                response.Data = purchaseOrderListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetAllPuchaseOrder - {ex}");
                return null;
            }
        }

        //public ApiResponseModel GetPurchaseOrderList(SearchRequestModel searchRequest, Guid currentUserId)
        //{
        //    try
        //    {
        //        // Load default sort from saved grid state if none provided
        //        var sortInfo = db.GridViewColumnDynamic
        //            .FirstOrDefault(x => x.UserId == currentUserId && x.GridName == GridNamesEnum.POList.ToString() && x.IsSortApplicable == true);

        //        if (sortInfo != null && (searchRequest.request.Sorts?.Count() ?? 0) == 0)
        //        {
        //            searchRequest.request.Sorts = new List<SortDescriptorModel>
        //    {
        //        new SortDescriptorModel
        //        {
        //            Field = sortInfo.ColumnName,
        //            Direction = sortInfo.SortDirection
        //        }
        //    };
        //        }

        //        ApiResponseModel response = new ApiResponseModel();
        //        POListViewModelData poListViewModelData = new POListViewModelData();
        //        List<POListViewModel> model = new List<POListViewModel>();

        //        db.LoadStoredProc("dbo.SP_Datatable_POList")
        //          .WithSqlParam("UserId", currentUserId)
        //          .WithSqlParam("SearchText", searchRequest.searchText ?? string.Empty)
        //          .WithSqlParam("PageNumber", searchRequest.request.Page)
        //          .WithSqlParam("PageSize", searchRequest.request.PageSize)
        //          .ExecuteStoredProc(handler =>
        //          {
        //              model = handler.ReadToList<POListViewModel>().ToList();

        //              if (handler.NextResult())
        //              {
        //                  var totalResult = handler.ReadToList<TotalCountResult>();
        //                  poListViewModelData.Total = totalResult.FirstOrDefault()?.TotalCount ?? 0;
        //              }
        //          });

        //        // Apply Net Profit Margin to each item
        //        decimal netProfit = db.POMinNetProfitMarginMaster.FirstOrDefault()?.POProfitMargin ?? 0;
        //        model.ForEach(p => p.NetProfitMargine = netProfit);

        //        // Apply LINQ filters (searchText, filters, sort, pending-first, paging)
        //        IQueryable<POListViewModel> filteredList = model.AsQueryable();

        //        //Global SearchText Filtering
        //        if (!string.IsNullOrEmpty(searchRequest.searchText))
        //        {
        //            string searchTextLower = searchRequest.searchText.ToLower();

        //            filteredList = filteredList.Where(e =>
        //                (e.PurchaseOrderNo != null && e.PurchaseOrderNo.ToLower().Contains(searchTextLower)) ||
        //                (e.RequestorName != null && e.RequestorName.ToLower().Contains(searchTextLower)) ||
        //                (e.BillableTypeName != null && e.BillableTypeName.ToLower().Contains(searchTextLower)) ||
        //                (e.Billed != null && e.Billed.ToLower().Contains(searchTextLower)) ||
        //                (e.VendorName != null && e.VendorName.ToLower().Contains(searchTextLower)) ||
        //                e.DaysOpened.ToString().Contains(searchTextLower) ||
        //                e.PurchasePrice.ToString().Contains(searchTextLower) ||
        //                (e.SupervisorName != null && e.SupervisorName.ToLower().Contains(searchTextLower)) ||
        //                (e.LeaseLocationName != null && e.LeaseLocationName.ToLower().Contains(searchTextLower)) ||
        //                (e.InvoiceNo != null && e.InvoiceNo.ToLower().Contains(searchTextLower)) ||
        //                (e.BatchNo != null && e.BatchNo.ToLower().Contains(searchTextLower)) ||
        //                (e.POStatusText != null && e.POStatusText.ToLower().Contains(searchTextLower)) ||
        //                e.InvoiceAmount.ToString().Contains(searchTextLower) ||
        //                (e.AssignToName != null && e.AssignToName.ToLower().Contains(searchTextLower)) ||
        //                (e.POName != null && e.POName.ToLower().Contains(searchTextLower))
        //            );
        //        }

        //        //Apply column filters
        //        filteredList = filteredList.ApplyFiltering(searchRequest.request.Filters);


        //        //Sorting
        //        filteredList = filteredList.ApplySorting(searchRequest.request.Sorts);

        //        //Prioritize Pending status
        //        filteredList = filteredList.OrderBy(x => x.ApprovedStatus != (int)ApprovedStatusEnum.Pending);


        //        //Final data assignment
        //        poListViewModelData.Data = filteredList.ToList();

        //        response.Data = poListViewModelData;
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"PurchaseOrderRepo GetPurchaseOrderList - {ex}");
        //        return new ApiResponseModel
        //        {
        //            Code = (int)HttpStatusCode.InternalServerError,
        //            Message = CommonString.InternalServerError
        //        };
        //    }
        //}

        public ApiResponseModel GetPurchaseOrderList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                var sortInfo = db.GridViewColumnDynamic.FirstOrDefault(x => x.UserId == currentUserId && x.GridName == GridNamesEnum.POList.ToString() && x.IsSortApplicable == true);
                if (sortInfo != null && searchRequest.request.Sorts?.Count() == 0)
                {
                    searchRequest.request.Sorts.Add(new SortDescriptorModel
                    {
                        Direction = sortInfo.SortDirection,
                        Field = sortInfo.ColumnName
                    });

                }
                ApiResponseModel response = new ApiResponseModel();
                POListViewModelData poListViewModelData = new POListViewModelData();
                List<POListViewModel> model = new List<POListViewModel>();
                db.LoadStoredProc("dbo.SP_Datatable_POList")
                   .WithSqlParam("UserId", currentUserId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<POListViewModel>().ToList();
                   });

                IQueryable<POListViewModel> purchaseOrderListViewModel = model.AsQueryable<POListViewModel>();
                string searchText = searchRequest.searchText;
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    purchaseOrderListViewModel = purchaseOrderListViewModel.ToList().AsQueryable<POListViewModel>().Where(e => e.PurchaseOrderNo.ToLower().Contains(searchTextLower) ||
                    e.RequestorName.ToLower().Contains(searchTextLower) ||
                    (e.BillableTypeName != null && e.BillableTypeName.ToLower().Contains(searchTextLower)) ||
                    (e.Billed != null && e.Billed.ToLower().Contains(searchTextLower)) ||
                    (e.VendorName != null && e.VendorName.ToLower().Contains(searchTextLower)) ||
                     e.DaysOpened.ToString().Contains(searchTextLower) ||
                     e.PurchasePrice.ToString().Contains(searchTextLower) ||
                    (e.SupervisorName != null && e.SupervisorName.ToLower().Contains(searchTextLower)) ||
                    (e.LeaseLocationName != null && e.LeaseLocationName.ToLower().Contains(searchTextLower)) ||
                    (e.VendorName != null && e.VendorName.ToLower().Contains(searchTextLower)) ||
                    (e.InvoiceNo != null && e.InvoiceNo.ToLower().Contains(searchTextLower)) ||
                    (e.BatchNo != null && e.BatchNo.ToLower().Contains(searchTextLower)) ||
                    (e.POStatusText != null && e.POStatusText.ToLower().Contains(searchTextLower)) ||
                     e.InvoiceAmount.ToString().Contains(searchTextLower) ||
                     (e.AssignToName != null && e.AssignToName.ToLower().Contains(searchTextLower)) ||
                    (e.POName != null && e.POName.ToLower().Contains(searchTextLower))
                    );
                }

                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplyFiltering(searchRequest.request.Filters);
                poListViewModelData.Total = purchaseOrderListViewModel.Count();
                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplySorting(searchRequest.request.Sorts);
                //Maintaining the POs with Approved Status as Pending at the top.
                purchaseOrderListViewModel = purchaseOrderListViewModel
    .OrderBy(order => order.ApprovedStatus != (int)ApprovedStatusEnum.Pending);
                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);

                poListViewModelData.Data = purchaseOrderListViewModel.ToList();

                decimal NetProfit = db.POMinNetProfitMarginMaster.FirstOrDefault().POProfitMargin;
                poListViewModelData.Data.ForEach(p => p.NetProfitMargine = NetProfit);

                response.Data = poListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPurchaseOrderList - {ex}");
                return new ApiResponseModel
                {
                    Code = (int)HttpStatusCode.InternalServerError,
                    Message = CommonString.InternalServerError
                };
            }
        }

        public ApiResponseModel GetPOsToAssetList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                POsToAssetViewModelData posToAssetViewModelData = new POsToAssetViewModelData();
                List<POsToAssetViewModel> model = new List<POsToAssetViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_POsToAsset")
                    .WithSqlParam("UserId", searchRequest.UserId)
                    .WithSqlParam("ApprovedStatus", (int)ApprovedStatusEnum.Approved)
                    .WithSqlParam("PurchaseOrderId", searchRequest.PurchaseOrderId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<POsToAssetViewModel>().ToList();
                   });

                IQueryable<POsToAssetViewModel> posToAssetViewModel = model.AsQueryable<POsToAssetViewModel>().OrderBy(s => s.TransactionBranch);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower();
                    posToAssetViewModel = posToAssetViewModel.Where(e => e.TransactionBranch != null && e.TransactionBranch.ToLower().Contains(searchText) ||
                                    e.PurchaseOrderNo.ToLower().Contains(searchText) || (e.LeaseLocationName != null && e.LeaseLocationName.ToLower().Contains(searchText)) ||
                                   (e.TranscationType != null && e.TranscationType.ToLower().Contains(searchText)) || (e.ItemDescription != null && e.ItemDescription.ToLower().Contains(searchText)) ||
                                   (e.AssetType != null && e.AssetType.ToLower().Contains(searchText)) || (e.UnitOfMeasureName != null && e.UnitOfMeasureName.ToLower().Contains(searchText)) ||
                                   e.OriginalQuantity.ToString().Contains(searchText) || e.OriginalAmount.ToString().Contains(searchText) ||
                                   e.OpenQuantity.ToString().Contains(searchText) || e.OpenAmount.ToString().Contains(searchText)
                    );

                }

                posToAssetViewModel = posToAssetViewModel.ApplyFiltering(searchRequest.request.Filters);
                posToAssetViewModelData.Total = posToAssetViewModel.Count();
                posToAssetViewModel = posToAssetViewModel.ApplySorting(searchRequest.request.Sorts);
                posToAssetViewModel = posToAssetViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);

                posToAssetViewModelData.Data = posToAssetViewModel.ToList();

                response.Data = posToAssetViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPOsToAssetList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetConvertPOsItemsToAssetList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status != (int)StatusEnum.Deleted
                                               && a.ID == searchRequest.UserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == searchRequest.UserId
                                                               select r.RoleName
                                                                                ).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = "No record found";
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                {
                    ConvertPOsItemsToAssetViewModelData convertPOsItemsToAssetViewModelData = new ConvertPOsItemsToAssetViewModelData();
                    List<ConvertPOsItemsToAssetViewModel> model = new List<ConvertPOsItemsToAssetViewModel>();
                    List<ConvertPOsItemsToAssetViewModel> convertPOsItemsToAssetViewModel = (from pod in db.PurchaseOrderDetail
                                                                                             join ic in db.ItemCode on pod.ItemCodeId equals ic.ItemCodeId
                                                                                             where pod.IsRogueAsset == true && pod.PurchaseOrderId == searchRequest.PurchaseOrderId
                                                                                             && pod.ItemCodeId == searchRequest.ItemCodeId
                                                                                             select new ConvertPOsItemsToAssetViewModel()
                                                                                             {
                                                                                                 PurchaseOrderId = pod.PurchaseOrderId,
                                                                                                 PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
                                                                                                 ItemCodeId = pod.ItemCodeId,
                                                                                                 ItemDescription = ic.ItemDescription,
                                                                                                 Cost = pod.UnitPrice,
                                                                                                 ReceiveDate = null,
                                                                                                 Year = "",
                                                                                                 Make = "",
                                                                                                 Model = "",
                                                                                                 Qty = pod.Qty,
                                                                                                 //SerialNumber = ic.SerialNumber,
                                                                                                 Warranty = ""
                                                                                             }).ToList();
                    ConvertPOsItemsToAssetViewModel m1;
                    int srno = 1;
                    foreach (ConvertPOsItemsToAssetViewModel item in convertPOsItemsToAssetViewModel)
                    {
                        int assignAssets = db.AssignAsset.Where(p => p.PurchaseOrderId == item.PurchaseOrderId && p.ItemCodeId == item.ItemCodeId).Sum(p => p.SelectedItemCount);
                        if (assignAssets > 0)
                        {
                            item.Qty -= assignAssets;   //itemQty-assignAssets
                        }
                        for (int i = 0; i < item.Qty; i++)
                        {
                            m1 = new ConvertPOsItemsToAssetViewModel
                            {
                                SrNo = srno,
                                PurchaseOrderId = item.PurchaseOrderId,
                                PurchaseOrderDetailId = item.PurchaseOrderDetailId,
                                ItemCodeId = item.ItemCodeId,
                                ItemDescription = item.ItemDescription,
                                Cost = item.Cost,
                                ReceiveDate = item.ReceiveDate,
                                Year = item.Year,
                                Make = item.Make,
                                Model = item.Model,
                                Qty = 1,
                                //SerialNumber = item.SerialNumber,
                                Warranty = ""
                            };
                            model.Add(m1);
                            srno++;
                        }
                    }

                    IQueryable<ConvertPOsItemsToAssetViewModel> posToAssetViewModel = model.AsQueryable<ConvertPOsItemsToAssetViewModel>();
                    if (!string.IsNullOrEmpty(searchRequest.searchText))
                    {
                        string searchText = searchRequest.searchText.ToLower();
                        posToAssetViewModel = posToAssetViewModel.Where(e => e.ItemDescription.Contains(searchText) ||
                        e.SrNo.ToString().Contains(searchText) ||
                        e.Qty.ToString().Contains(searchText) ||
                        e.Cost.ToString().Contains(searchText) ||
                        e.Year.ToLower().Contains(searchText) ||
                        (e.Make != null && e.Make.ToLower().Contains(searchText)) ||
                        (e.Model != null && e.Model.ToLower().Contains(searchText)) ||
                        // (e.SerialNumber != null && e.SerialNumber.ToLower().Contains(searchText)) ||
                        (e.Warranty != null && e.Warranty.ToLower().Contains(searchText))
                         );
                    }
                    posToAssetViewModel = posToAssetViewModel.ApplyFiltering(searchRequest.request.Filters);
                    convertPOsItemsToAssetViewModelData.Total = posToAssetViewModel.Count();
                    posToAssetViewModel = posToAssetViewModel.ApplySorting(searchRequest.request.Sorts);
                    posToAssetViewModel = posToAssetViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                    convertPOsItemsToAssetViewModelData.Data = posToAssetViewModel.ToList();
                    response.Data = convertPOsItemsToAssetViewModelData;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetConvertPOsItemsToAssetList - {ex}");
                return null;
            }
        }

        //    public ApiResponseModel GetOpenPurchaseOrderList(SearchRequestModel searchRequest, Guid currentUserId)
        //    {
        //        try
        //        {
        //            ApiResponseModel response = new ApiResponseModel();
        //            POOpenListViewModelData poOpenListViewModelData = new POOpenListViewModelData();
        //            List<POOpenListViewModel> model = new List<POOpenListViewModel>();
        //            db.LoadStoredProc("dbo.SP_Datatable_POOpenList")
        //                .WithSqlParam("UserId", currentUserId)
        //                .WithSqlParam("POStatus", (int)POStatusEnum.Open)
        //                .WithSqlParam("PageNumber", searchRequest.request.Page)
        //    .WithSqlParam("PageSize", searchRequest.request.PageSize)
        //   .ExecuteStoredProc((handler) =>
        //               {
        //                   model = handler.ReadToList<POOpenListViewModel>().ToList();
        //                   if (handler.NextResult())
        //                   {
        //                       var totalResult = handler.ReadToList<TotalCountResult>();
        //                       poOpenListViewModelData.Total = totalResult.FirstOrDefault()?.TotalCount ?? 0;

        //	   }
        //               });
        //IQueryable<POOpenListViewModel> purchaseOrderListViewModel = model.AsQueryable<POOpenListViewModel>();
        //string searchText = searchRequest.searchText;
        //            StringComparison letterEqual = StringComparison.CurrentCultureIgnoreCase;
        //            if (!string.IsNullOrEmpty(searchRequest.searchText))
        //            {
        //                purchaseOrderListViewModel = purchaseOrderListViewModel.Where(e => e.PurchaseOrderNo.Contains(searchText, letterEqual) ||
        //                 (e.PORecurringTypeName != null && e.PORecurringTypeName.Contains(searchText, letterEqual)) ||
        //                 (e.Action != null && e.Action.Contains(searchText, letterEqual)) ||
        //                e.RequestorName.Contains(searchText, letterEqual) ||
        //               (e.BillableTypeName != null && e.BillableTypeName.Contains(searchText, letterEqual)) ||
        //               (e.Item != null && e.Item.Contains(searchText, letterEqual)) ||
        //               //(e.ItemClass != null && e.ItemClass.Contains(searchText, letterEqual)) ||
        //               (e.VendorName != null && e.VendorName.Contains(searchText, letterEqual)) ||
        //               (e.SupervisorName != null && e.SupervisorName.Contains(searchText, letterEqual)) ||
        //               (e.AssignedTo != null && e.AssignedTo.Contains(searchText, letterEqual)) ||
        //               (e.LeaseLocationName != null && e.LeaseLocationName.Contains(searchText, letterEqual)) ||
        //               (e.ReceivedItems != null && e.ReceivedItems.Contains(searchText, letterEqual)) ||
        //               (e.TicketsBilledOut.ToString().Contains(searchText, letterEqual)) ||
        //               (e.MarkUpPercentage.ToString().Contains(searchText, letterEqual)) ||
        //               (e.ReceivedStatus != null && e.ReceivedStatus.Contains(searchText, letterEqual)) ||
        //               (e.Reason != null && e.Reason.Contains(searchText, letterEqual)) ||
        //                e.ApprovedStatusText.Contains(searchText, letterEqual) ||
        //               (e.ApprovedBy != null && e.ApprovedBy.Contains(searchText, letterEqual)) ||
        //               (e.RejectReason != null && e.RejectReason.Contains(searchText, letterEqual)) ||
        //               e.InvoiceAmount.ToString().Contains(searchText) ||
        //               (e.POName != null && e.POName.Contains(searchText, letterEqual))
        //               );
        //            }
        //            purchaseOrderListViewModel = purchaseOrderListViewModel.ApplyFiltering(searchRequest.request.Filters);
        //            purchaseOrderListViewModel = purchaseOrderListViewModel.ApplySorting(searchRequest.request.Sorts);
        //            //Maintaining the POs with Approved Status as Pending at the top.
        //            purchaseOrderListViewModel = purchaseOrderListViewModel
        //.OrderBy(order => order.ApprovedStatus != (int)ApprovedStatusEnum.Pending);
        //            poOpenListViewModelData.Data = purchaseOrderListViewModel.ToList();

        //            decimal NetProfit = db.POMinNetProfitMarginMaster.FirstOrDefault().POProfitMargin;
        //            poOpenListViewModelData.Data.ForEach(p => p.NetProfitMargine = NetProfit);

        //            response.Data = poOpenListViewModelData;
        //            return response;
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError($"PurchaseOrderRepo GetOpenPurchaseOrderList - {ex}");
        //            return null;
        //        }
        //    }

        public ApiResponseModel GetOpenPurchaseOrderList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                POOpenListViewModelData poOpenListViewModelData = new POOpenListViewModelData();
                List<POOpenListViewModel> model = new List<POOpenListViewModel>();
                db.LoadStoredProc("dbo.SP_Datatable_POOpenList")
                    .WithSqlParam("UserId", currentUserId)
                    .WithSqlParam("POStatus", (int)POStatusEnum.Open)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<POOpenListViewModel>().ToList();
                   });
                IQueryable<POOpenListViewModel> purchaseOrderListViewModel = model.AsQueryable<POOpenListViewModel>();
                string searchText = searchRequest.searchText;
                StringComparison letterEqual = StringComparison.CurrentCultureIgnoreCase;
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    purchaseOrderListViewModel = purchaseOrderListViewModel.Where(e => e.PurchaseOrderNo.Contains(searchText, letterEqual) ||
                     (e.PORecurringTypeName != null && e.PORecurringTypeName.Contains(searchText, letterEqual)) ||
                     (e.Action != null && e.Action.Contains(searchText, letterEqual)) ||
                    e.RequestorName.Contains(searchText, letterEqual) ||
                   (e.BillableTypeName != null && e.BillableTypeName.Contains(searchText, letterEqual)) ||
                   (e.Item != null && e.Item.Contains(searchText, letterEqual)) ||
                   //(e.ItemClass != null && e.ItemClass.Contains(searchText, letterEqual)) ||
                   (e.VendorName != null && e.VendorName.Contains(searchText, letterEqual)) ||
                   (e.SupervisorName != null && e.SupervisorName.Contains(searchText, letterEqual)) ||
                   (e.AssignedTo != null && e.AssignedTo.Contains(searchText, letterEqual)) ||
                   (e.LeaseLocationName != null && e.LeaseLocationName.Contains(searchText, letterEqual)) ||
                   (e.ReceivedItems != null && e.ReceivedItems.Contains(searchText, letterEqual)) ||
                   (e.TicketsBilledOut.ToString().Contains(searchText, letterEqual)) ||
                   (e.MarkUpPercentage.ToString().Contains(searchText, letterEqual)) ||
                   (e.ReceivedStatus != null && e.ReceivedStatus.Contains(searchText, letterEqual)) ||
                   (e.Reason != null && e.Reason.Contains(searchText, letterEqual)) ||
                    e.ApprovedStatusText.Contains(searchText, letterEqual) ||
                   (e.ApprovedBy != null && e.ApprovedBy.Contains(searchText, letterEqual)) ||
                   (e.RejectReason != null && e.RejectReason.Contains(searchText, letterEqual)) ||
                   e.InvoiceAmount.ToString().Contains(searchText) ||
                   (e.POName != null && e.POName.Contains(searchText, letterEqual))
                   );
                }
                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplyFiltering(searchRequest.request.Filters);
                poOpenListViewModelData.Total = purchaseOrderListViewModel.Count();
                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplySorting(searchRequest.request.Sorts);
                //Maintaining the POs with Approved Status as Pending at the top.
                purchaseOrderListViewModel = purchaseOrderListViewModel
    .OrderBy(order => order.ApprovedStatus != (int)ApprovedStatusEnum.Pending);
                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                poOpenListViewModelData.Data = purchaseOrderListViewModel.ToList();

                decimal NetProfit = db.POMinNetProfitMarginMaster.FirstOrDefault().POProfitMargin;
                poOpenListViewModelData.Data.ForEach(p => p.NetProfitMargine = NetProfit);

                response.Data = poOpenListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetOpenPurchaseOrderList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetArchivedPurchaseOrderList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                POArchivedListViewModelData pOArchivedListViewModelData = new POArchivedListViewModelData();
                List<POArchivedListViewModel> model = new List<POArchivedListViewModel>();
                db.LoadStoredProc("dbo.SP_Datatable_POArchivedList")
                    .WithSqlParam("UserId", currentUserId)
                    .WithSqlParam("POStatus", (int)POStatusEnum.Close)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<POArchivedListViewModel>().ToList();
                   });
                IQueryable<POArchivedListViewModel> pOArchivedListViews = model.AsQueryable<POArchivedListViewModel>();
                string searchText = searchRequest.searchText;
                StringComparison letterEqual = StringComparison.CurrentCultureIgnoreCase;
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    pOArchivedListViews = pOArchivedListViews.ToList().AsQueryable<POArchivedListViewModel>().Where(e => e.PurchaseOrderNo.Contains(searchText, letterEqual) ||
                     (e.PORecurringTypeName != null && e.PORecurringTypeName.Contains(searchText, letterEqual)) ||
                     (e.Action != null && e.Action.Contains(searchText, letterEqual)) ||
                    e.RequestorName.Contains(searchText, letterEqual) ||
                   (e.BillableTypeName != null && e.BillableTypeName.Contains(searchText, letterEqual)) ||
                   (e.Item != null && e.Item.Contains(searchText, letterEqual)) ||
                   //(e.ItemClass != null && e.ItemClass.Contains(searchText, letterEqual)) ||
                   (e.VendorName != null && e.VendorName.Contains(searchText, letterEqual)) ||
                   (e.SupervisorName != null && e.SupervisorName.Contains(searchText, letterEqual)) ||
                   (e.AssignedTo != null && e.AssignedTo.Contains(searchText, letterEqual)) ||
                   (e.LeaseLocationName != null && e.LeaseLocationName.Contains(searchText, letterEqual)) ||
                   (e.ReceivedItems != null && e.ReceivedItems.Contains(searchText, letterEqual)) ||
                   (e.TicketsBilledOut.ToString().Contains(searchText, letterEqual)) ||
                   (e.MarkUpPercentage.ToString().Contains(searchText, letterEqual)) ||
                   (e.ReceivedStatus != null && e.ReceivedStatus.Contains(searchText, letterEqual)) ||
                   (e.Reason != null && e.Reason.Contains(searchText, letterEqual)) ||
                    e.ApprovedStatusText.Contains(searchText, letterEqual) ||
                   (e.ApprovedBy != null && e.ApprovedBy.Contains(searchText, letterEqual)) ||
                   (e.RejectReason != null && e.RejectReason.Contains(searchText, letterEqual)) ||
                   e.InvoiceAmount.ToString().Contains(searchText)
                   );
                }
                pOArchivedListViews = pOArchivedListViews.ApplyFiltering(searchRequest.request.Filters);
                pOArchivedListViewModelData.Total = pOArchivedListViews.Count();
                pOArchivedListViews = pOArchivedListViews.ApplySorting(searchRequest.request.Sorts);
                pOArchivedListViews = pOArchivedListViews.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                pOArchivedListViewModelData.Data = pOArchivedListViews.ToList();
                response.Data = pOArchivedListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetArchivedPurchaseOrderList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetReadyToBatchPurchaseOrderList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                POReadyToBatchListViewModelData pOReadyToBatchListViewModelData = new POReadyToBatchListViewModelData();
                List<POReadyToBatchListViewModel> model = new List<POReadyToBatchListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_POReadyToBatchList")
                    .WithSqlParam("UserId", currentUserId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<POReadyToBatchListViewModel>().ToList();
                   });
                IQueryable<POReadyToBatchListViewModel> pOReadyToBatchListViewModel = model.AsQueryable<POReadyToBatchListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.Where(e => e.PurchaseOrderNo.ToLower().Contains(searchTextLower) ||
                     e.BillableTypeName.ToLower().Contains(searchTextLower) ||
                     e.VendorName.ToLower().Contains(searchTextLower) ||
                     e.SubmittedBy.ToLower().Contains(searchTextLower) ||
                    (e.ApprovedBy != null && e.ApprovedBy.ToLower().Contains(searchTextLower)) ||
                    (e.Item != null && e.Item.Contains(searchTextLower)) ||
                     e.InvoiceAmount.ToString().Contains(searchTextLower) ||
                     e.POStatusText.ToLower().Contains(searchTextLower)
                   );
                }
                pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.ApplyFiltering(searchRequest.request.Filters);
                pOReadyToBatchListViewModelData.Total = pOReadyToBatchListViewModel.Count();
                pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.ApplySorting(searchRequest.request.Sorts);
                pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                pOReadyToBatchListViewModelData.Data = pOReadyToBatchListViewModel.ToList();
                response.Data = pOReadyToBatchListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetReadyToBatchPurchaseOrderList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetPurchaseOrderBatchList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                POBatchListViewModelData pOBatchListViewModelData = new POBatchListViewModelData();
                List<POBatchListViewModel> model = new List<POBatchListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_POBatchList")
                    .WithSqlParam("UserId", currentUserId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<POBatchListViewModel>().ToList();
                   });
                IQueryable<POBatchListViewModel> pOReadyToBatchListViewModel = model.AsQueryable<POBatchListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.Where(e => e.BatchNo.ToLower().Contains(searchTextLower) ||
                     e.SubmittedBy.ToLower().Contains(searchTextLower) ||
                     e.InvoiceQty.ToString().ToLower().Contains(searchTextLower) ||
                     e.TotalBatchCost.ToString().Contains(searchTextLower)
                   );
                }
                pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.ApplyFiltering(searchRequest.request.Filters);
                pOBatchListViewModelData.Total = pOReadyToBatchListViewModel.Count();
                pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.ApplySorting(searchRequest.request.Sorts);
                pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                pOBatchListViewModelData.Data = pOReadyToBatchListViewModel.ToList();
                response.Data = pOBatchListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPurchaseOrderBatchList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetPurchaseOrderClosedList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                POClosedListViewModelData pOClosedListViewModelData = new POClosedListViewModelData();
                List<POClosedListViewModel> model = new List<POClosedListViewModel>();
                db.LoadStoredProc("dbo.SP_Datatable_POClosedList")
                    .WithSqlParam("UserId", currentUserId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<POClosedListViewModel>().ToList();
                   });
                IQueryable<POClosedListViewModel> pOReadyToBatchListViewModel = model.AsQueryable<POClosedListViewModel>();

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.Where(e => e.PurchaseOrderNo.ToLower().Contains(searchTextLower) ||
                     e.Item.ToLower().Contains(searchTextLower) ||
                     //e.ItemClass.ToLower().Contains(searchTextLower) ||
                     e.VendorName.ToLower().Contains(searchTextLower) ||
                     e.TotalPrice.ToString().ToLower().Contains(searchTextLower) ||
                     e.MarkUp.ToString().ToLower().Contains(searchTextLower) ||
                     e.RequestedDate.ToString().Contains(searchTextLower) ||
                     e.InvoiceDate.ToString().Contains(searchTextLower) ||
                     e.ReceivedDate.ToString().Contains(searchTextLower) ||
                     e.InvoiceApprovalDate.ToString().Contains(searchTextLower) ||
                     e.BatchDate.ToString().Contains(searchTextLower) ||
                     e.BatchApprovalDate.ToString().Contains(searchTextLower)
                     ||
                     e.POName.ToString().Contains(searchTextLower)
                   );
                }

                pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.ApplyFiltering(searchRequest.request.Filters);
                pOClosedListViewModelData.Total = pOReadyToBatchListViewModel.Count();
                pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.ApplySorting(searchRequest.request.Sorts);
                pOReadyToBatchListViewModel = pOReadyToBatchListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);

                pOClosedListViewModelData.Data = pOReadyToBatchListViewModel.ToList();

                response.Data = pOClosedListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPurchaseOrderClosedList - {ex}");
                return null;
            }
        }
        public ApiResponseModel GetPuchaseOrder(string purchaseOrderId, string createdUserId = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                PurchaseOrderViewModel purchaseOrderViewModel = (from po in db.PurchaseOrder
                                                                 where po.PurchaseOrderId.ToString() == purchaseOrderId
                                                                 select new PurchaseOrderViewModel()
                                                                 {
                                                                     PurchaseOrderId = po.PurchaseOrderId,
                                                                     PurchaseOrderNo = po.PurchaseOrderNo,
                                                                     RequestDate = po.RequestDate,
                                                                     PORecurringTypeId = po.PORecurringTypeId,
                                                                     CustomerId = po.CustomerId,
                                                                     SubCustomerId = po.SubCustomerId,
                                                                     //BillableId = po.BillableId,
                                                                     //ItemCategoryId = po.ItemCategoryId,
                                                                     //ItemClassId = po.ItemClassId,
                                                                     VendorId = po.VendorId,
                                                                     PaymentMethodId = po.PaymentMethodId,
                                                                     LeaseLocationId = po.LeaseLocationId,
                                                                     BranchLocationId = po.BranchLocationId,
                                                                     Description = po.Description,
                                                                     SubTotal = po.SubTotal,
                                                                     GrandTotal = po.GrandTotal,
                                                                     CustomerForemanId = po.CustomerForemanId,
                                                                     CreatedBy = po.CreatedBy,
                                                                     CreatedDate = po.CreatedDate,
                                                                     UpdatedBy = po.UpdatedBy,
                                                                     UpdatedDate = po.UpdatedDate,
                                                                     ApprovedStatus = po.ApprovedStatus,
                                                                     POStatus = po.POStatus,
                                                                     POName = po.POName,
                                                                     PrinterOverrideName = po.PrinterOverrideName,
                                                                     ProjectId = po.ProjectId,
                                                                     BillingTypeId = po.BillingTypeId,
                                                                     SalesTaxId = po.SalesTaxId,
                                                                     SalesTaxPercentage = po.SalesTaxPercentage,
                                                                     SalesTaxAmount = po.SalesTaxAmount
                                                                     //IsPOGlobalAccessEdit = po.CreatedBy.ToString() == createdUserId   //IsPOGlobalAccessEdit = po.CreatedBy.ToString() == createdUserId ? true : false
                                                                 }).FirstOrDefault();

                var listOfUOM = (from uomcv in db.UOMforCustomerAndVendor
                                 join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                 from uomt in bb.DefaultIfEmpty()
                                 where uomcv.Status == (int)StatusEnum.Active
                                && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                && ((uomcv.VendorId == null && uomcv.CustomerId == null) || uomcv.VendorId == purchaseOrderViewModel.VendorId)
                                 orderby uomcv.CreatedDate
                                 select new SelectCustomeListItem()
                                 {
                                     Text = uomcv.UnitOfMeasureName,
                                     Value = uomcv.Id.ToString(),
                                     UOMType = uomt.MeasureTypeName
                                 }).ToList();

                if (purchaseOrderViewModel != null)
                {
                    purchaseOrderViewModel.PurchaseOrderDetailViewModels = (from podtl in db.PurchaseOrderDetail
                                                                            join ab in db.ItemCode on podtl.ItemCodeId equals ab.ItemCodeId into aa
                                                                            from a in aa.DefaultIfEmpty()
                                                                            where podtl.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                                            select new PurchaseOrderDetailViewModel()
                                                                            {
                                                                                PurchaseOrderDetailId = podtl.PurchaseOrderDetailId,
                                                                                PurchaseOrderId = podtl.PurchaseOrderId,
                                                                                ItemCodeId = podtl.ItemCodeId,
                                                                                IsRogueAsset = podtl.IsRogueAsset,
                                                                                UOMforCustomerAndVendorId = podtl.UOMforCustomerAndVendorId,
                                                                                Qty = podtl.Qty,
                                                                                UnitPrice = podtl.UnitPrice,
                                                                                GLCode = podtl.GLCode,
                                                                                Total = podtl.Total,
                                                                                ReceivedQty = podtl.ReceivedQty,
                                                                                IsBillable = podtl.IsBillable,
                                                                                IsApplyTax = podtl.IsTaxApply,
                                                                                ItemCodeName = a.ItemCodeName,
                                                                                ItemName = a.ItemName,
                                                                                ItemDescription = (from ic in db.ItemCode
                                                                                                   where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                   && ic.Status == (int)StatusEnum.Active && ic.ItemCodeId == podtl.ItemCodeId
                                                                                                   select ic.ItemDescription).FirstOrDefault(),

                                                                                // OLD OLD ListOfUnitOfMeasure = (from pci in db.ItemPriceCostInfo
                                                                                //                       join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId
                                                                                //                       join uom in db.UnitOfMeasureMaster on pci.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                                                //                       where pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                //                       && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                //                       && ic.Status == (int)StatusEnum.Active
                                                                                //                       && pci.ItemCodeId == podtl.ItemCodeId
                                                                                //                       && pci.VendorId == purchaseOrderViewModel.VendorId
                                                                                //                       orderby uom.UnitOfMeasureName
                                                                                //                       select new SelectListItem
                                                                                //                       {
                                                                                //                           Text = uom.UnitOfMeasureName,
                                                                                //                           Value = pci.UnitOfMeasureId.ToString(),
                                                                                //                       }).ToList()

                                                                                ListOfUOMVendor = listOfUOM
                                                                            }).ToList();

                    //var listOfItemCode = (from ic in db.ItemCode
                    //                      join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                    //                      //join a in db.ItemCategory on ic.ItemCategoryId equals a.ItemCategoryId into aa
                    //                      //from cat in aa.DefaultIfEmpty()
                    //                      where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                      && pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                      && (ic.Type.HasValue ? ic.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false)
                    //                      && ic.Status == (int)StatusEnum.Active
                    //                      && pci.VendorId == purchaseOrderViewModel.VendorId
                    //                      select new SelectListItem()
                    //                      {
                    //                          Text = ic.ItemCodeName,
                    //                          Value = ic.ItemCodeId.ToString(),
                    //                          //CategoryId = cat != null ? cat.ItemCategoryId : 0,
                    //                          //CategoryName = cat != null ? cat.ItemCategoryName : string.Empty
                    //                      }).Distinct().ToList();

                    if (purchaseOrderViewModel.PurchaseOrderDetailViewModels != null && purchaseOrderViewModel.PurchaseOrderDetailViewModels.Count > 0)
                    {
                        //purchaseOrderViewModel.PurchaseOrderDetailViewModels.ForEach(p => p.ListOfItemDescription = listOfItemCode);
                        var fullItemList = (from ic in db.ItemCode
                                            where ic.Status == (int)StatusEnum.Active
                                               && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                               && ic.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service
                                               && ic.ParentItemCodeId == null
                                            orderby ic.ItemName
                                            select new ItemCodeSelectListData
                                            {
                                                id = ic.ItemCodeId.ToString(),
                                                text = string.IsNullOrWhiteSpace(ic.ItemCodeName) ? ic.ItemName : ic.ItemCodeName,
                                                ItemName = ic.ItemName
                                            }).ToList();

                        purchaseOrderViewModel.PurchaseOrderDetailViewModels.ForEach(p =>
                        {
                            p.ListOfItemDescription = new List<ItemCodeSelectListData>(fullItemList);


                            if (!p.ListOfItemDescription.Any(x => x.id == p.ItemCodeId.ToString()))
                            {
                                p.ListOfItemDescription.Insert(0, new ItemCodeSelectListData
                                {
                                    id = p.ItemCodeId.ToString(),
                                    text = string.IsNullOrWhiteSpace(p.ItemCodeName) ? p.ItemName : p.ItemCodeName,
                                    ItemName = p.ItemName
                                });
                            }
                        });

                        purchaseOrderViewModel.PurchaseOrderDetailViewModels.ForEach(x => x.IsTaxApply = (from itd in db.ItemTaxRatesDetail
                                                                                                          join itm in db.ItemCode on itd.ItemCodeId equals itm.ItemCodeId
                                                                                                          join tm in db.TaxMaster on itd.TaxId equals tm.TaxId
                                                                                                          where itd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                          && itm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                          && itm.Status == (int)StatusEnum.Active
                                                                                                          && itd.ItemCodeId == x.ItemCodeId
                                                                                                          && itd.VendorId == purchaseOrderViewModel.VendorId
                                                                                                          orderby tm.TaxName
                                                                                                          select tm.TaxId).ToList().Count() > 0 ? "Yes" : "No");
                    }

                    purchaseOrderViewModel.PurchaseOrderDocumentsViewModels = (from pod in db.PurchaseOrderDocuments
                                                                               where pod.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                                               select new PurchaseOrderDocumentsViewModel()
                                                                               {
                                                                                   DocumentId = pod.DocumentId,
                                                                                   PurchaseOrderId = pod.PurchaseOrderId,
                                                                                   FileName = pod.FileName,
                                                                                   ImageFullPath = doc.GetImageURL(pod.FileName, ImageTypeEnum.PurchaseOrderDocument)
                                                                               }).ToList();

                    purchaseOrderViewModel.PurchaseOrderTaxDetailRequests = (from potd in db.PurchaseOrderTaxDetail
                                                                             join tm in db.TaxMaster on potd.TaxId equals tm.TaxId
                                                                             where potd.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                                             orderby tm.TaxName
                                                                             select new PurchaseOrderTaxDetailRequest()
                                                                             {
                                                                                 IsUsed = potd.IsUsed,
                                                                                 TaxId = potd.TaxId,
                                                                                 TaxName = tm.TaxName,
                                                                                 TaxValue = potd.TaxValue,
                                                                             }).ToList();

                    purchaseOrderViewModel.PurchaseOrderEditHistoryViewModels = (from poeh in db.PurchaseOrderEditHistory
                                                                                 where poeh.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                                                 orderby poeh.EditedDate descending
                                                                                 select new PurchaseOrderEditHistoryViewModel()
                                                                                 {
                                                                                     EditHistoryId = poeh.EditHistoryId,
                                                                                     PurchaseOrderId = poeh.PurchaseOrderId,
                                                                                     EditedDate = poeh.EditedDate,
                                                                                     Action = poeh.Action,
                                                                                     ChangesMadeBy = poeh.ChangesMadeBy,
                                                                                     Notes = poeh.Notes
                                                                                 }).ToList();
                    purchaseOrderViewModel.ListOfPORecurringType = (from rt in db.PORecurringType
                                                                    where rt.Status == (int)StatusEnum.Active
                                                                    orderby rt.PORecurringTypeName ascending
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = rt.PORecurringTypeName,
                                                                        Value = rt.PORecurringTypeId.ToString(),
                                                                    }).ToList();

                    //purchaseOrderViewModel.ListOfCustomer = (from cst in db.Customer
                    //                                         where cst.Status == (int)StatusEnum.Active
                    //                                         orderby cst.CustomerName ascending
                    //                                         select new SelectListItem()
                    //                                         {
                    //                                             Text = cst.CustomerName,
                    //                                             Value = cst.CustomerId.ToString(),
                    //                                         }).ToList();
                    //purchaseOrderViewModel.ListOfBilingType = (from bt in db.FieldTicketBilingType
                    //                                           where bt.Status == (int)StatusEnum.Active
                    //                                           orderby bt.BilingTypeName ascending
                    //                                           select new SelectListItem()
                    //                                           {
                    //                                               Text = bt.BilingTypeName,
                    //                                               Value = bt.BilingTypeId.ToString(),
                    //                                           }).ToList();


                    purchaseOrderViewModel.ListOfBilingType = (from bt in db.FieldTicketBilingType
                                                               join btbm in db.BilingTypeBranchMapping on bt.BilingTypeId equals btbm.BilingTypeId
                                                               where bt.Status == (int)StatusEnum.Active && btbm.BranchId == purchaseOrderViewModel.BranchLocationId
                                                               orderby bt.BilingTypeName ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = bt.BilingTypeName,
                                                                   Value = bt.BilingTypeId.ToString(),
                                                               }).ToList();
                    purchaseOrderViewModel.ListOfCustomer = (from c in db.Customer
                                                             join jctbm in db.BranchLocationCustomerMapping on c.CustomerId equals jctbm.CustomerId
                                                             where c.Status == (int)StatusEnum.Active && jctbm.BranchId == purchaseOrderViewModel.BranchLocationId && (c.ISExceptional == true || c.QuickBookId != null) && c.ParentCustomerId == null
                                                             orderby c.CustomerName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = c.CustomerName,
                                                                 Value = c.CustomerId.ToString(),
                                                             }).ToList();
                    purchaseOrderViewModel.ListOfSubCustomer = (from sub in db.Customer
                                                                where sub.Status == (int)StatusEnum.Active
                                                                      && sub.ParentCustomerId == purchaseOrderViewModel.CustomerId
                                                                orderby sub.CustomerName
                                                                select new SelectListItem()
                                                                {
                                                                    Text = sub.CustomerName,
                                                                    Value = sub.CustomerId.ToString()
                                                                }).ToList();
                    purchaseOrderViewModel.ListOfProjects = (from p in db.Project
                                                             where p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved
                                                             && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                             p.CustomerId == purchaseOrderViewModel.CustomerId
                                                             orderby p.ProjectName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = p.ProjectName,
                                                                 Value = p.ProjectId.ToString(),
                                                             }).ToList();

                    purchaseOrderViewModel.ListOfBillable = (from blb in db.Billable
                                                             where blb.Status == (int)StatusEnum.Active
                                                             orderby blb.BillableName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = blb.BillableName,
                                                                 Value = blb.BillableId.ToString(),
                                                             }).ToList();

                    purchaseOrderViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                           where vm.Status == (int)StatusEnum.Active
                                                            && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           orderby vm.VendorName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = vm.VendorName,
                                                               Value = vm.Id.ToString(),
                                                           }).ToList();

                    purchaseOrderViewModel.ListOfPaymentMethod = (from ru in db.EquipmentPaymentMethod
                                                                  join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                                                  where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Purchase Order"
                                                                  orderby ru.PaymentMethodName ascending
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = ru.PaymentMethodName,
                                                                      Value = ru.EquipmentPaymentId.ToString(),
                                                                  }).ToList();

                    purchaseOrderViewModel.ListOfSupervisor = (from u in db.Employee
                                                                   //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                                   //join r in db.Role on ur.RoleId equals r.RoleId
                                                                   //where r.Status == (int)StatusEnum.Active
                                                               where u.Status == (int)StatusEnum.Active
                                                               //&& r.RoleName == "Employee"
                                                               && ("," + u.BranchLocationIds + ",").Contains("," + purchaseOrderViewModel.BranchLocationId.ToString() + ",")
                                                               orderby u.FirstName + ' ' + u.LastName ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = u.FirstName + ' ' + u.LastName,
                                                                   Value = u.ID.ToString(),
                                                               }).ToList();

                    purchaseOrderViewModel.ListOfLeaseLocation = (from r in db.LeaseLocation
                                                                  where r.Status == (int)StatusEnum.Active
                                                                   && r.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                   && r.CustomerId == purchaseOrderViewModel.CustomerId
                                                                  orderby r.LeaseLocationName ascending
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = r.LeaseLocationName,
                                                                      Value = r.LeaseLocationId.ToString(),
                                                                  }).ToList();

                    purchaseOrderViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                                   where bl.Status == (int)StatusEnum.Active
                                                                         && (bl.BranchLocationName.ToLower() == "midland, tx"
                                                                             || bl.BranchLocationName.ToLower() == "haltom city, tx")
                                                                   orderby bl.BranchLocationName ascending
                                                                   select new SelectListItem()
                                                                   {
                                                                       Text = bl.BranchLocationName,
                                                                       Value = bl.BranchId.ToString(),
                                                                   }).ToList();
                    purchaseOrderViewModel.ListOfSalesTax = (from st in db.SalesTax
                                                             where st.Status == (int)StatusEnum.Active
                                                             orderby st.SalesTaxName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = st.SalesTaxName,
                                                                 Value = st.SalesTaxId.ToString(),
                                                             }).ToList();
                    purchaseOrderViewModel.ListOfSalesTax.Insert(0, new SelectListItem { Text = "+ Add New Sales Tax", Value = "-1" });

                    //Not Use So commented
                    //purchaseOrderViewModel.ListOfItemDescription = (from ic in db.ItemCode
                    //                                                join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                    //                                                where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                && ic.Status == (int)StatusEnum.Active && (ic.Type.HasValue ? ic.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false) && pci.VendorId == purchaseOrderViewModel.VendorId
                    //                                                orderby ic.ItemCodeName ascending
                    //                                                select new SelectListItem()
                    //                                                {
                    //                                                    Text = ic.ItemCodeName,
                    //                                                    Value = ic.ItemCodeId.ToString(),
                    //                                                }).Distinct().ToList();

                    purchaseOrderViewModel.ListOfCustomerRepresentative = (from r in db.CustomerForeman
                                                                           where r.Status == (int)StatusEnum.Active
                                                                           && r.CustomerId == purchaseOrderViewModel.CustomerId
                                                                           orderby (r.FirstName + " " + r.LastName) ascending
                                                                           select new SelectListItem()
                                                                           {
                                                                               Text = r.FirstName + " " + r.LastName,
                                                                               Value = r.CustomerForemanId.ToString(),
                                                                           }).ToList();

                    purchaseOrderViewModel.AsignedToIds = (from am in db.PurchaseOrderAssignToMapping
                                                           where am.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                           select am.AssignedToId).ToList();
                    foreach (Guid selectedValue in purchaseOrderViewModel.AsignedToIds)
                    {
                        foreach (SelectListItem item in purchaseOrderViewModel.ListOfSupervisor)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    //if (purchaseOrderViewModel.PORecurringTypeId == 1 && purchaseOrderViewModel.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    if (purchaseOrderViewModel.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    {
                        purchaseOrderViewModel.POInvoice = (from r in db.PurchaseOrderInvoice
                                                            where r.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                            select new VendorUploadedInvoiceViewModel()
                                                            {
                                                                PurchaseOrderId = r.PurchaseOrderId,
                                                                InvoiceAmount = r.InvoiceAmount,
                                                                InvoiceId = r.InvoiceId,
                                                                ImageFullPath = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(r.FileName, ImageTypeEnum.VendorPOInvoice),//_hostingEnvironment.ContentRootPath + "/"+ doc.GetImageURL(r.FileName, ImageTypeEnum.VendorPOInvoice),
                                                                ServiceDate = r.ServiceDate.HasValue ? r.ServiceDate.Value : DateTime.Now,
                                                                InvoiceNo = r.InvoiceNo,
                                                                DisplayName = r.DisplayName,
                                                                FileName = r.FileName,
                                                                ApprovedStatus = r.ApprovedStatus,
                                                                ApprovedBy = r.ApprovedBy,
                                                                RejectReason = r.RejectReason
                                                            }).FirstOrDefault();
                        //if (purchaseOrderViewModel.POInvoice != null)
                        //{
                        //    purchaseOrderViewModel.POInvoiceComments = (from poic in db.PurchaseOrderInvoiceComments
                        //                                                where poic.InvoiceId == purchaseOrderViewModel.POInvoice.InvoiceId
                        //                                                && (poic.UserType == (int)POInvoiceCommentUserTypeEnum.All
                        //                                                || poic.UserType == (int)POInvoiceCommentUserTypeEnum.Employee)
                        //                                                orderby poic.CommentDate descending
                        //                                                select new PurchaseOrderInvoiceCommentsViewModel
                        //                                                {
                        //                                                    Id = poic.Id,
                        //                                                    InvoiceId = poic.InvoiceId,
                        //                                                    CommentDate = poic.CommentDate,
                        //                                                    CommentedBy = poic.CommentedBy,
                        //                                                    Comments = poic.Comments,
                        //                                                    IsCommentFromAdminPanel = poic.IsCommentFromAdminPanel
                        //                                                }).ToList();
                        //}


                        purchaseOrderViewModel.POInvoiceComments = (from poic in db.PurchaseOrderInvoiceComment
                                                                    where poic.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                                    && (poic.UserType == (int)POInvoiceCommentUserTypeEnum.All
                                                                    || poic.UserType == (int)POInvoiceCommentUserTypeEnum.Employee)
                                                                    orderby poic.CommentDate descending
                                                                    select new PurchaseOrderInvoiceCommentsViewModel
                                                                    {
                                                                        Id = poic.Id,
                                                                        //InvoiceId = poic.InvoiceId,
                                                                        CommentDate = poic.CommentDate,
                                                                        CommentedBy = poic.CommentedBy,
                                                                        Comments = poic.Comments,
                                                                        IsCommentFromAdminPanel = poic.IsCommentFromAdminPanel
                                                                    }).ToList();

                        purchaseOrderViewModel.InvoicesLists = (from pi in db.PurchaseOrderInvoices
                                                                join v in db.VendorMaster on pi.VendorId equals v.Id into aa
                                                                from v in aa.DefaultIfEmpty()
                                                                where pi.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                                && pi.Status == (int)StatusEnum.Active
                                                                // let attachName = db.PurchaseOrderInvoiceAttachement.FirstOrDefault(p => p.PurchaseOrderInvoiceId == pi.InvoiceId).UniqueFileName
                                                                select new InvoicesList()
                                                                {
                                                                    InvoiceId = pi.InvoiceId,
                                                                    PurchaseOrderId = pi.PurchaseOrderId.Value,
                                                                    InvoiceNo = pi.InvoiceNo,
                                                                    InvoiceDate = pi.InvoiceDate,
                                                                    DueDate = pi.DueDate,
                                                                    VendorId = pi.VendorId,
                                                                    VendorName = v.VendorName,
                                                                    InvoiceApprovedBy = pi.ApprovedBy,
                                                                    InvoiceAmount = pi.GrandTotal,
                                                                    InvoiceRejectReason = pi.RejectReason,
                                                                    //InvoiceFullPath = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(pi.FileName, ImageTypeEnum.VendorPOInvoice),
                                                                    //InvoiceFullPath = string.IsNullOrEmpty(attachName) ? "" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(attachName, ImageTypeEnum.POInvoiceAttachement),
                                                                    InvoiceApprovedStatus = pi.ApprovedStatus,
                                                                    InvoiceCommentsCount = db.PurchaseOrderInvoiceComments.Where(p => p.InvoiceId == pi.InvoiceId).Count()
                                                                }).ToList();
                    }

                    var UsedInvoiceList = db.PurchaseOrderReceiveItems.Where(p => p.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId).Select(p => p.InvoiceId).ToList();

                    purchaseOrderViewModel.ListOfInvoice = (from pi in db.PurchaseOrderInvoices
                                                            where pi.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                            && pi.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                            select new SelectListItem()
                                                            {
                                                                Text = pi.InvoiceNo,
                                                                Value = pi.InvoiceId.ToString()
                                                            }).ToList();

                    purchaseOrderViewModel.ListOfInvoice = purchaseOrderViewModel.ListOfInvoice.Where(p => !UsedInvoiceList.Contains(Guid.Parse(p.Value))).ToList();

                    purchaseOrderViewModel.PurchaseOrderReceiveItemsListViewModels = (from por in db.PurchaseOrderReceiveItems
                                                                                      join poi in db.PurchaseOrderInvoices on por.InvoiceId equals poi.InvoiceId into aa
                                                                                      from poi in aa.DefaultIfEmpty()
                                                                                          //join b in db.PurchaseOrderInvoices on irm.InvoiceId equals b.InvoiceId into bb
                                                                                          //from poi in bb.DefaultIfEmpty()
                                                                                      where por.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                                                      orderby por.CreatedDate descending
                                                                                      select new PurchaseOrderReceiveItemsListViewModel()
                                                                                      {
                                                                                          POReceiveItemId = por.Id,
                                                                                          PurchaseOrderId = por.PurchaseOrderId,
                                                                                          ReceiptNo = por.ReceiptNo,
                                                                                          ReceiveDate = por.ReceiveDate,
                                                                                          InvoiceNo = poi.InvoiceNo,
                                                                                          //InvoiceNo = string.Join(", ", (from pi in db.PurchaseOrderInvoices
                                                                                          //                               join prm in db.InvoiceReceiptNoMapping on pi.InvoiceId equals prm.InvoiceId
                                                                                          //                               where prm.POReceiveItemId == por.Id
                                                                                          //                               select pi.InvoiceNo))
                                                                                      }).ToList();

                    if (purchaseOrderViewModel.PurchaseOrderReceiveItemsListViewModels != null && purchaseOrderViewModel.PurchaseOrderReceiveItemsListViewModels.Count > 0)
                    {

                        purchaseOrderViewModel.PurchaseOrderReceiveItemsListViewModels.ForEach(p => p.POReceiveItemChildListViewModels = (from porid in db.PurchaseOrderReceiveItemsDetail
                                                                                                                                          join por in db.PurchaseOrderReceiveItems on porid.POReceiveItemId equals por.Id
                                                                                                                                          join ic in db.ItemCode on porid.ItemCodeId equals ic.ItemCodeId
                                                                                                                                          where porid.POReceiveItemId == p.POReceiveItemId
                                                                                                                                          select new POReceiveItemChildListViewModel()
                                                                                                                                          {
                                                                                                                                              Id = porid.Id,
                                                                                                                                              POReceiveItemId = porid.POReceiveItemId,
                                                                                                                                              ItemDescription = ic.ItemName,
                                                                                                                                              ReceiveQty = porid.ReceiveQty,
                                                                                                                                              TotalQty = porid.TotalQty,
                                                                                                                                              POInvoiceItemReceiveTotal = (from pid in db.PurchaseOrderInvoiceDetail
                                                                                                                                                                           join poi in db.PurchaseOrderInvoices on pid.InvoiceId equals poi.InvoiceId
                                                                                                                                                                           where poi.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                                                                                                                                           && pid.ItemCodeId == porid.ItemCodeId && poi.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                                                                                           select pid.UnitPrice * porid.ReceiveQty).FirstOrDefault(),
                                                                                                                                              POItemReceiveTotal = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId && p.ItemCodeId == porid.ItemCodeId)
                                                                                                                                                                   .Select(p => p.UnitPrice * porid.ReceiveQty).FirstOrDefault(),
                                                                                                                                          }).ToList()
                                                                                                               );

                        purchaseOrderViewModel.PurchaseOrderReceiveItemsListViewModels.ForEach(p => p.ReceiveTotal = p.POReceiveItemChildListViewModels.Select(p => p.POItemReceiveTotal).Sum());

                        purchaseOrderViewModel.PurchaseOrderReceiveItemsListViewModels.ForEach(p => p.InvoiceTotal = p.POReceiveItemChildListViewModels.Select(p => p.POInvoiceItemReceiveTotal).Sum());
                    }
                    response.Data = purchaseOrderViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PuchaseOrderRepo GetPuchaseOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SavePurchaseOrder(PurchaseOrderViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    if (request.PurchaseOrderId != Guid.Empty && request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    {
                        var userRequiredInfo = (from a in db.Users
                                                where a.Status == (int)StatusEnum.Active
                                                 && a.ID == request.UpdatedBy
                                                select new UserModel
                                                {
                                                    FullName = a.FirstName + ' ' + a.LastName,
                                                    userRoles = (from ua in db.UserRoleMapping
                                                                 join r in db.Role on ua.RoleId equals r.RoleId
                                                                 where ua.UserId == request.UpdatedBy
                                                                 select r.RoleName
                                                                                  ).ToList(),
                                                }).FirstOrDefault();
                        if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                        {
                            response.Message = CommonString.NoRecordFound;
                            response.Code = (int)HttpStatusCode.NotFound;
                            return response;
                        }
                        if (!userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = $"You cannot edit this PO as it has been already approved.";
                            return response;
                        }
                    }

                    PurchaseOrder purchaseOrder;
                    SaveDoc doc = new SaveDoc();
                    string actionForHistory = "";
                    if (request.PurchaseOrderId != Guid.Empty)//Update
                    {
                        purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == request.PurchaseOrderId);
                        purchaseOrder.UpdatedBy = request.UpdatedBy;
                        purchaseOrder.UpdatedDate = request.UpdatedDate;
                        db.Entry(purchaseOrder).State = EntityState.Modified;

                        #region Delete PurchaseOrderDetail 

                        IQueryable<PurchaseOrderDetail> oldPurchaseOrderDetails = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == request.PurchaseOrderId);
                        List<long> newDetailsIds = request.PurchaseOrderDetailViewModels.Where(x => x.ItemCodeId != Guid.Empty).Select(p => p.PurchaseOrderDetailId).ToList();
                        List<PurchaseOrderDetail> deletePurchaseOrderDetailList = oldPurchaseOrderDetails.Where(p => !newDetailsIds.Any(u => u == p.PurchaseOrderDetailId)).ToList();
                        if (deletePurchaseOrderDetailList != null && deletePurchaseOrderDetailList.Count > 0)
                        {
                            //foreach (var item in deletePurchaseOrderDetailList)
                            //{
                            //    Tuple<bool, string> isPOItemUsed =IsPODetailUsed(item.PurchaseOrderDetailId, item.ItemCodeId);
                            //    if (isPOItemUsed.Item1==true)
                            //    {
                            //        response.Code = (int)HttpStatusCode.Forbidden;
                            //        response.Message = $"Can not delete Purchase Order Item because it is already used in {isPOItemUsed.Item2}";
                            //        return response;
                            //    }
                            //}
                            db.PurchaseOrderDetail.RemoveRange(deletePurchaseOrderDetailList);
                            RemoveItemDraftJobTicketBasedOnPO(deletePurchaseOrderDetailList);
                        }

                        #endregion

                        #region Save & Update PurchaseOrderDetail

                        foreach (PurchaseOrderDetailViewModel item in request.PurchaseOrderDetailViewModels.Where(x => x.ItemCodeId != Guid.Empty))
                        {
                            PurchaseOrderDetail purchaseOrderDetail = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderDetailId == item.PurchaseOrderDetailId).FirstOrDefault();
                            if (purchaseOrderDetail != null)
                            {
                                purchaseOrderDetail.PurchaseOrderId = purchaseOrder.PurchaseOrderId;
                                purchaseOrderDetail.ItemCodeId = item.ItemCodeId;
                                purchaseOrderDetail.IsRogueAsset = item.IsRogueAsset;
                                purchaseOrderDetail.Qty = item.Qty;
                                purchaseOrderDetail.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                                purchaseOrderDetail.UnitPrice = item.UnitPrice;
                                purchaseOrderDetail.GLCode = item.GLCode;
                                purchaseOrderDetail.Total = item.Total;
                                purchaseOrderDetail.ReceivedQty = item.ReceivedQty;
                                purchaseOrderDetail.IsBillable = item.IsBillable;
                                purchaseOrderDetail.IsTaxApply = item.IsApplyTax;
                                purchaseOrderDetail.UpdatedDate = request.UpdatedDate;
                                db.Entry(purchaseOrderDetail).State = EntityState.Modified;
                                UpdateDraftJobTicketBasedOnPO(purchaseOrder, purchaseOrderDetail);
                            }
                            else
                            {
                                PurchaseOrderDetail purchaseOrdersD = new PurchaseOrderDetail();

                                purchaseOrdersD.PurchaseOrderId = purchaseOrder.PurchaseOrderId;
                                purchaseOrdersD.ItemCodeId = item.ItemCodeId;
                                purchaseOrdersD.IsRogueAsset = item.IsRogueAsset;
                                purchaseOrdersD.Qty = item.Qty;
                                purchaseOrdersD.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                                purchaseOrdersD.UnitPrice = item.UnitPrice;
                                purchaseOrdersD.GLCode = item.GLCode;
                                purchaseOrdersD.Total = item.Total;
                                purchaseOrdersD.ReceivedQty = item.ReceivedQty;
                                purchaseOrdersD.IsBillable = item.IsBillable;
                                purchaseOrdersD.IsTaxApply = item.IsApplyTax;
                                purchaseOrdersD.CreatedDate = request.UpdatedDate;
                                db.PurchaseOrderDetail.Add(purchaseOrdersD);
                                db.SaveChanges();
                            }
                        }

                        foreach (var items in request.PurchaseOrderDetailViewModels)
                        {
                            var qty = db.PurchaseItemDetailReceivedQty.Where(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId && p.ItemCodeId == items.ItemCodeId).Count();
                            PurchaseItemDetailReceivedQty purchaseItemDetailReceivedQty = new PurchaseItemDetailReceivedQty();
                            if (qty < items.ReceivedQty)
                            {
                                for (int i = 0; i < items.ReceivedQty - qty; i++)
                                {
                                    purchaseItemDetailReceivedQty.Id = Guid.NewGuid();
                                    purchaseItemDetailReceivedQty.ReceivedDate = DateTime.Now;
                                    purchaseItemDetailReceivedQty.PurchaseOrderId = purchaseOrder.PurchaseOrderId;
                                    purchaseItemDetailReceivedQty.ItemCodeId = items.ItemCodeId.Value;
                                    purchaseItemDetailReceivedQty.ReceivedBy = request.UpdatedBy;
                                    db.PurchaseItemDetailReceivedQty.Add(purchaseItemDetailReceivedQty);
                                    db.SaveChanges();
                                }
                            }
                            else if (qty > items.ReceivedQty)
                            {
                                for (int i = 0; i < qty - items.ReceivedQty; i++)
                                {
                                    PurchaseItemDetailReceivedQty purchaseItemDetailReceived = db.PurchaseItemDetailReceivedQty.Where(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId && p.ItemCodeId == items.ItemCodeId).OrderByDescending(p => p.ReceivedDate).FirstOrDefault();
                                    db.PurchaseItemDetailReceivedQty.Remove(purchaseItemDetailReceived);
                                    db.SaveChanges();
                                }
                            }

                            //PurchaseItemDetailReceivedQty purchaseItemDetailReceivedQty = new PurchaseItemDetailReceivedQty();
                            //purchaseItemDetailReceivedQty.ReceivedDate = DateTime.Now;
                            //purchaseItemDetailReceivedQty.PurchaseOrderId = purchaseOrder.PurchaseOrderId;
                            //purchaseItemDetailReceivedQty.ItemCodeId = item.ItemCodeId;
                            //purchaseItemDetailReceivedQty.ReceivedBy = request.CreatedBy;
                            //db.PurchaseItemDetailReceivedQty.Add(purchaseItemDetailReceivedQty);
                            //}
                        }
                        #endregion

                        #region Delete PurchaseOrderDocuments  --> now Uncommented For History Detail Change

                        var oldPurchaseOrderDocumentList = db.PurchaseOrderDocuments.Where(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId);
                        var newDetailsDocIds = request.PurchaseOrderDocumentsViewModels.Select(p => p.DocumentId).ToList();
                        var deletePurchaseOrderDocumentList = oldPurchaseOrderDocumentList.Where(p => !newDetailsDocIds.Any(u => u == p.DocumentId)).ToList();
                        if (deletePurchaseOrderDocumentList != null && deletePurchaseOrderDocumentList.Count > 0)
                        {
                            #region Remove Images Deleted By User

                            List<string> deletedlist = new List<string>();
                            foreach (var item in deletePurchaseOrderDocumentList)
                            {
                                deletedlist.Add(item.FileName);
                            }
                            doc.DeleteImages(deletedlist, ImageTypeEnum.PurchaseOrderDocument, _hostingEnvironment);

                            #endregion

                            db.PurchaseOrderDocuments.RemoveRange(deletePurchaseOrderDocumentList);
                            db.SaveChanges();
                        }

                        #endregion

                        #region Save & Update PurchaseOrderDocuments

                        foreach (PurchaseOrderDocumentsViewModel item in request.PurchaseOrderDocumentsViewModels)
                        {
                            PurchaseOrderDocuments purchaseOrderDocumentsDetail = db.PurchaseOrderDocuments.Where(p => p.DocumentId == item.DocumentId).FirstOrDefault();
                            if (purchaseOrderDocumentsDetail != null)
                            {
                                #region New Code
                                //if (!string.IsNullOrEmpty(item.ImageBase64))
                                //{
                                //    //Remove old Image
                                //    doc.DeleteImage(purchaseOrderDocumentsDetail.FileName, ImageTypeEnum.PurchaseOrderDocument, _hostingEnvironment);

                                //    //Save new Images
                                //    string name = Guid.NewGuid().ToString();
                                //    string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.PurchaseOrderDocument, name, _hostingEnvironment, ImageSendType.Base64);
                                //    purchaseOrderDocumentsDetail.FileName = savedImageName;
                                //}
                                //purchaseOrderDocumentsDetail.PurchaseOrderId = purchaseOrder.PurchaseOrderId;
                                #endregion
                                purchaseOrderDocumentsDetail.UpdatedDate = request.UpdatedDate;
                            }
                            else
                            {
                                if (item.file != null && item.file.Length > 0)
                                {
                                    MemoryStream ms = new MemoryStream();
                                    item.file.CopyTo(ms);
                                    byte[] fileBytes = ms.ToArray();
                                    string base64 = Convert.ToBase64String(fileBytes);
                                    item.ImageBase64 = base64;
                                    ms.Dispose();

                                    #region Save New Image
                                    string name = Guid.NewGuid().ToString();
                                    string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.PurchaseOrderDocument, name, _hostingEnvironment, ImageSendType.Base64);

                                    #endregion
                                    purchaseOrderDocumentsDetail = new PurchaseOrderDocuments
                                    {
                                        PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                                        FileName = savedImageName,
                                        CreatedDate = request.UpdatedDate
                                    };
                                    db.PurchaseOrderDocuments.Add(purchaseOrderDocumentsDetail);
                                }

                            }
                            db.SaveChanges();
                        }

                        #endregion

                        actionForHistory = CommonString.Edited;
                    }
                    else //Insert
                    {
                        //string PurchaseOrderNo = db.SeriesNoMaster.FirstOrDefault().PurchaseOrderNo;
                        //long orderNo = 0;
                        //orderNo = CommonMethods.ExtractNumbers(PurchaseOrderNo);
                        //request.PurchaseOrderNo= PurchaseOrderNo.Replace(orderNo.ToString(), "") + (orderNo + 1);
                        purchaseOrder = new PurchaseOrder
                        {
                            PurchaseOrderId = Guid.NewGuid(),
                            PurchaseOrderNo = request.PurchaseOrderNo,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            POStatus = (int)POStatusEnum.Pending
                        };
                        db.PurchaseOrder.Add(purchaseOrder);

                        #region  Save PurchaseOrderDocuments

                        foreach (PurchaseOrderDocumentsViewModel item in request.PurchaseOrderDocumentsViewModels)
                        {
                            MemoryStream ms = new MemoryStream();
                            item.file.CopyTo(ms);
                            byte[] fileBytes = ms.ToArray();
                            string base64 = Convert.ToBase64String(fileBytes);
                            item.ImageBase64 = base64;
                            ms.Dispose();

                            string name = Guid.NewGuid().ToString();
                            string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.PurchaseOrderDocument, name, _hostingEnvironment, ImageSendType.Base64);

                            PurchaseOrderDocuments purchaseOrderDocuments = new PurchaseOrderDocuments()
                            {
                                PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                                FileName = savedImageName,
                                CreatedDate = request.CreatedDate
                            };
                            db.PurchaseOrderDocuments.Add(purchaseOrderDocuments);
                        }

                        #endregion



                        actionForHistory = CommonString.Added;
                    }
                    purchaseOrder.RequestDate = request.RequestDate;
                    purchaseOrder.PORecurringTypeId = request.PORecurringTypeId;
                    purchaseOrder.CustomerId = request.CustomerId;
                    purchaseOrder.SubCustomerId = request.SubCustomerId;
                    //purchaseOrder.BillableId = request.BillableId;
                    //purchaseOrder.ItemCategoryId = request.ItemCategoryId;
                    //purchaseOrder.ItemClassId = request.ItemClassId;
                    purchaseOrder.VendorId = request.VendorId;
                    purchaseOrder.PaymentMethodId = request.PaymentMethodId;
                    purchaseOrder.LeaseLocationId = request.LeaseLocationId;
                    purchaseOrder.BranchLocationId = request.BranchLocationId;
                    purchaseOrder.Description = request.Description;
                    purchaseOrder.SubTotal = request.SubTotal;
                    purchaseOrder.GrandTotal = request.GrandTotal;
                    purchaseOrder.CustomerForemanId = request.CustomerForemanId;
                    purchaseOrder.POName = request.POName;
                    purchaseOrder.PrinterOverrideName = request.PrinterOverrideName;
                    purchaseOrder.BillingTypeId = request.BillingTypeId;
                    purchaseOrder.ProjectId = request.ProjectId;
                    purchaseOrder.POStatus = (int)POStatusEnum.Pending;
                    purchaseOrder.Status = (int)StatusEnum.Active;
                    purchaseOrder.SalesTaxId = request.SalesTaxId;
                    purchaseOrder.SalesTaxPercentage = request.SalesTaxPercentage;
                    purchaseOrder.SalesTaxAmount = request.SalesTaxAmount;
                    if (request.IsSaveAsDraft)
                        purchaseOrder.ApprovedStatus = (int)ApprovedStatusEnum.Draft;
                    else
                        purchaseOrder.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    db.SaveChanges();



                    if (request.PurchaseOrderId != Guid.Empty) //Update
                    {
                        List<PurchaseOrderTaxDetail> oldPurchaseOrderTaxDetail = db.PurchaseOrderTaxDetail.Where(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId).ToList();
                        if (oldPurchaseOrderTaxDetail != null && oldPurchaseOrderTaxDetail.Count > 0)
                        {
                            db.PurchaseOrderTaxDetail.RemoveRange(oldPurchaseOrderTaxDetail);
                        }
                        List<PurchaseOrderAssignToMapping> oldPurchaseOrderAssignToMappingList = db.PurchaseOrderAssignToMapping.Where(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId).ToList();
                        if (oldPurchaseOrderAssignToMappingList != null && oldPurchaseOrderAssignToMappingList.Count > 0)
                        {
                            db.PurchaseOrderAssignToMapping.RemoveRange(oldPurchaseOrderAssignToMappingList);
                        }

                        List<PurchaseOrderTaxDetail> purchaseOrderTaxDetails = request.PurchaseOrderTaxDetailRequests.Select(p => new PurchaseOrderTaxDetail
                        {
                            Id = Guid.NewGuid(),
                            PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                            IsUsed = p.IsUsed,
                            TaxId = p.TaxId,
                            TaxValue = p.TaxValue,
                            UpdatedDate = request.UpdatedDate
                        }).ToList();
                        db.PurchaseOrderTaxDetail.AddRange(purchaseOrderTaxDetails);


                        List<PurchaseOrderAssignToMapping> purchaseOrderAssignToMappings = request.AsignedToIds.Select(p => new PurchaseOrderAssignToMapping
                        {
                            Id = Guid.NewGuid(),
                            PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                            AssignedToId = p,
                            UpdatedDate = request.UpdatedDate
                        }).ToList();
                        if (purchaseOrderAssignToMappings != null && purchaseOrderAssignToMappings.Count > 0)
                        {
                            db.PurchaseOrderAssignToMapping.AddRange(purchaseOrderAssignToMappings);
                        }

                    }
                    if (request.PurchaseOrderId == Guid.Empty) //Add Mode
                    {
                        List<PurchaseOrderDetail> purchaseOrderDetails = request.PurchaseOrderDetailViewModels.Where(x => x.ItemCodeId != Guid.Empty).Select(p => new PurchaseOrderDetail
                        {
                            PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                            ItemCodeId = p.ItemCodeId,
                            IsRogueAsset = p.IsRogueAsset,
                            Qty = p.Qty,
                            UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                            UnitPrice = p.UnitPrice,
                            GLCode = p.GLCode,
                            Total = p.Total,
                            ReceivedQty = p.ReceivedQty,
                            IsBillable = p.IsBillable,
                            IsTaxApply = p.IsApplyTax,
                            CreatedDate = request.CreatedDate
                        }).ToList();
                        db.PurchaseOrderDetail.AddRange(purchaseOrderDetails);

                        //List<PurchaseItemDetailReceivedQty> purchaseItemDetailReceivedQties = db.PurchaseItemDetailReceivedQty.Where(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId).ToList();
                        //if (purchaseItemDetailReceivedQties != null)
                        //{
                        //    db.PurchaseItemDetailReceivedQty.RemoveRange(purchaseItemDetailReceivedQties);
                        //    //db.SaveChanges();
                        //}

                        foreach (var item in request.PurchaseOrderDetailViewModels)
                        {
                            for (int i = 0; i < item.ReceivedQty; i++)
                            {
                                PurchaseItemDetailReceivedQty purchaseItemDetailReceivedQty = new PurchaseItemDetailReceivedQty();
                                purchaseItemDetailReceivedQty.Id = Guid.NewGuid();
                                purchaseItemDetailReceivedQty.ReceivedDate = DateTime.Now;
                                purchaseItemDetailReceivedQty.PurchaseOrderId = purchaseOrder.PurchaseOrderId;
                                purchaseItemDetailReceivedQty.ItemCodeId = item.ItemCodeId.Value;
                                purchaseItemDetailReceivedQty.ReceivedBy = request.CreatedBy;
                                db.PurchaseItemDetailReceivedQty.Add(purchaseItemDetailReceivedQty);
                                db.SaveChanges();
                            }
                        }

                        List<PurchaseOrderTaxDetail> purchaseOrderTaxDetails = request.PurchaseOrderTaxDetailRequests.Select(p => new PurchaseOrderTaxDetail
                        {
                            Id = Guid.NewGuid(),
                            PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                            IsUsed = p.IsUsed,
                            TaxId = p.TaxId,
                            TaxValue = p.TaxValue,
                            CreatedDate = request.CreatedDate
                        }).ToList();
                        db.PurchaseOrderTaxDetail.AddRange(purchaseOrderTaxDetails);

                        #region Insert In  PurchaseOrderAssignToMapping
                        List<PurchaseOrderAssignToMapping> purchaseOrderAssignToMappings = request.AsignedToIds.Select(p => new PurchaseOrderAssignToMapping
                        {
                            Id = Guid.NewGuid(),
                            PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                            AssignedToId = p,
                            CreatedDate = request.CreatedDate
                        }).ToList();
                        if (purchaseOrderAssignToMappings != null && purchaseOrderAssignToMappings.Count > 0)
                        {
                            db.PurchaseOrderAssignToMapping.AddRange(purchaseOrderAssignToMappings);
                        }
                        #endregion
                    }


                    #region Update Series No
                    if (request.PurchaseOrderId == Guid.Empty)
                    {
                        SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                        seriesNo.PurchaseOrderNo = purchaseOrder.PurchaseOrderNo;
                        db.Entry(seriesNo).State = EntityState.Modified;
                    }
                    #endregion

                    #region Manage History Table - Inserting Record

                    PurchaseOrderEditHistory editHistory = new PurchaseOrderEditHistory()
                    {
                        PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                        EditedDate = request.UpdatedDate.HasValue ? request.UpdatedDate.Value : request.CreatedDate,
                        Action = actionForHistory,
                        ChangesMadeBy = changesMadeBy,
                        Notes = purchaseOrder.Description,
                    };
                    db.PurchaseOrderEditHistory.Add(editHistory);

                    #endregion

                    db.SaveChanges();

                    transaction.Commit();
                    response.Message = $"Purchase Order {CommonString.SaveMsg}";
                    response.Data = purchaseOrder.PurchaseOrderId;

                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.PurchaseOrderApproval, purchaseOrder.PurchaseOrderId.ToString(), request.PurchaseOrderId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.PurchaseOrderId == Guid.Empty ? false : true);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"PurchaseOrderRepo SavePurchaseOrder - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Purchase Order {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo SavePurchaseOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Purchase Order {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        private void UpdateDraftJobTicketBasedOnPO(PurchaseOrder purchaseOrder, PurchaseOrderDetail purchaseOrderDetail)
        {
            Decimal MarkUpPercentage = 0;
            bool IsCheckInProject = false;

            //For Fleet
            var jtFleetList = (from jf in db.JobTicketFleetDetail
                               join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                               where jf.PurchaseOrderId == purchaseOrder.PurchaseOrderId && jf.FleetId == purchaseOrderDetail.ItemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                               select jf).ToList();
            foreach (var item in jtFleetList)
            {
                if (purchaseOrderDetail.IsBillable)
                {
                    if (item.IsMarkUp)
                    {
                        var jtDetail = db.JobTicket.FirstOrDefault(p => p.JobTicketId == item.JobTicketId);
                        if (jtDetail != null)
                        {
                            CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == jtDetail.CustomerId);
                            if (customerPriceSheet != null)
                            {
                                MarkUpPercentage = customerPriceSheet.MarkUpPercentage;
                            }
                            var vendorId = purchaseOrder.VendorId;//db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId)?.VendorId;
                            var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == purchaseOrderDetail.ItemCodeId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
                            var billingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == jtDetail.BillingTypeId)?.BilingTypeName;
                            if (billingTypeName != null && (billingTypeName.ToLower() == "bid" || billingTypeName.ToLower() == "changeorder"))
                            {
                                IsCheckInProject = true;
                            }
                            item.UOMforCustomerAndVendorId = purchaseOrderDetail.UOMforCustomerAndVendorId;
                            if (jtDetail.ProjectId != null && IsCheckInProject)
                            {
                                var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == jtDetail.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                              && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
                                if (IsRateFromMarkup)
                                {
                                    item.Rate = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                    item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Hours * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Hours * item.Rate);
                                    item.Amount = item.IsTaxApply == true ? item.Hours * item.Rate + item.TaxAmount : item.Hours * item.Rate;
                                    item.MarkUpAmount = item.Rate;
                                }
                                else
                                {
                                    var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                    item.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                    item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Hours * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Hours * item.Rate);
                                    item.Amount = item.IsTaxApply == true ? item.Hours * item.Rate + item.TaxAmount : item.Hours * item.Rate;
                                    item.MarkUpAmount = item.Rate;
                                }
                            }
                            else
                            {
                                var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                item.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Hours * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Hours * item.Rate);
                                item.Amount = item.IsTaxApply == true ? item.Hours * item.Rate + item.TaxAmount : item.Hours * item.Rate;
                                item.MarkUpAmount = item.Rate;
                            }
                        }
                        db.JobTicketFleetDetail.Update(item);
                    }
                }
                else
                {
                    db.JobTicketFleetDetail.Remove(item);
                }
                db.SaveChanges();
                UpdateJobTicketsTotal(item.JobTicketId);
            }

            //For Equipment
            var jtEquipentList = (from jf in db.JobTicketEquipmentsDetail
                                  join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                  where jf.PurchaseOrderId == purchaseOrder.PurchaseOrderId && jf.EquipmentId == purchaseOrderDetail.ItemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                  select jf).ToList();
            foreach (var item in jtEquipentList)
            {
                if (purchaseOrderDetail.IsBillable)
                {
                    if (item.IsMarkUp)
                    {
                        var jtDetail = db.JobTicket.FirstOrDefault(p => p.JobTicketId == item.JobTicketId);
                        if (jtDetail != null)
                        {
                            CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == jtDetail.CustomerId);
                            if (customerPriceSheet != null)
                            {
                                MarkUpPercentage = customerPriceSheet.MarkUpPercentage;
                            }
                            var vendorId = purchaseOrder.VendorId;//db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId)?.VendorId;
                            var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == purchaseOrderDetail.ItemCodeId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
                            var billingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == jtDetail.BillingTypeId)?.BilingTypeName;
                            if (billingTypeName != null && (billingTypeName.ToLower() == "bid" || billingTypeName.ToLower() == "changeorder"))
                            {
                                IsCheckInProject = true;
                            }
                            item.UOMforCustomerAndVendorId = purchaseOrderDetail.UOMforCustomerAndVendorId;
                            if (jtDetail.ProjectId != null && IsCheckInProject)
                            {
                                var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == jtDetail.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                              && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
                                if (IsRateFromMarkup)
                                {
                                    item.Rate = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                    item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                    item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                    item.MarkUpAmount = item.Rate;
                                }
                                else
                                {
                                    var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                    item.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                    item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                    item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                    item.MarkUpAmount = item.Rate;
                                }
                            }
                            else
                            {
                                var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                item.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                item.MarkUpAmount = item.Rate;
                            }
                        }
                        db.JobTicketEquipmentsDetail.Update(item);
                    }
                }
                else
                {
                    db.JobTicketEquipmentsDetail.Remove(item);
                }
                db.SaveChanges();
                UpdateJobTicketsTotal(item.JobTicketId);
            }

            //For Haul
            var jtHaulList = (from jf in db.JobTicketHaulDetail
                              join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                              where jf.PurchaseOrderId == purchaseOrder.PurchaseOrderId && jf.HaulId == purchaseOrderDetail.ItemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                              select jf).ToList();
            foreach (var item in jtHaulList)
            {
                if (purchaseOrderDetail.IsBillable)
                {
                    if (item.IsMarkUp)
                    {
                        var jtDetail = db.JobTicket.FirstOrDefault(p => p.JobTicketId == item.JobTicketId);
                        if (jtDetail != null)
                        {
                            CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == jtDetail.CustomerId);
                            if (customerPriceSheet != null)
                            {
                                MarkUpPercentage = customerPriceSheet.MarkUpPercentage;
                            }
                            var vendorId = purchaseOrder.VendorId;//db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId)?.VendorId;
                            var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == purchaseOrderDetail.ItemCodeId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
                            var billingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == jtDetail.BillingTypeId)?.BilingTypeName;
                            if (billingTypeName != null && (billingTypeName.ToLower() == "bid" || billingTypeName.ToLower() == "changeorder"))
                            {
                                IsCheckInProject = true;
                            }
                            item.UOMforCustomerAndVendorId = purchaseOrderDetail.UOMforCustomerAndVendorId;
                            if (jtDetail.ProjectId != null && IsCheckInProject)
                            {
                                var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == jtDetail.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                              && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
                                if (IsRateFromMarkup)
                                {
                                    item.Rate = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                    item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                    item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                    item.MarkUpAmount = item.Rate;
                                }
                                else
                                {
                                    var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                    item.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                    item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                    item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                    item.MarkUpAmount = item.Rate;
                                }
                            }
                            else
                            {
                                var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                item.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                item.MarkUpAmount = item.Rate;
                            }
                        }
                        db.JobTicketHaulDetail.Update(item);
                    }
                }
                else
                {
                    db.JobTicketHaulDetail.Remove(item);
                }
                db.SaveChanges();
                UpdateJobTicketsTotal(item.JobTicketId);
            }

            //For Service
            var jtServiceList = (from jf in db.JobTicketServiceDetail
                                 join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                 where jf.PurchaseOrderId == purchaseOrder.PurchaseOrderId && jf.ServiceId == purchaseOrderDetail.ItemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                 select jf).ToList();
            foreach (var item in jtServiceList)
            {
                if (purchaseOrderDetail.IsBillable)
                {
                    if (item.IsMarkUp)
                    {
                        var jtDetail = db.JobTicket.FirstOrDefault(p => p.JobTicketId == item.JobTicketId);
                        if (jtDetail != null)
                        {
                            CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == jtDetail.CustomerId);
                            if (customerPriceSheet != null)
                            {
                                MarkUpPercentage = customerPriceSheet.MarkUpPercentage;
                            }
                            var vendorId = purchaseOrder.VendorId;//db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId)?.VendorId;
                            var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == purchaseOrderDetail.ItemCodeId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
                            var billingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == jtDetail.BillingTypeId)?.BilingTypeName;
                            if (billingTypeName != null && (billingTypeName.ToLower() == "bid" || billingTypeName.ToLower() == "changeorder"))
                            {
                                IsCheckInProject = true;
                            }
                            item.UOMforCustomerAndVendorId = purchaseOrderDetail.UOMforCustomerAndVendorId;
                            if (jtDetail.ProjectId != null && IsCheckInProject)
                            {
                                var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == jtDetail.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                              && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
                                if (IsRateFromMarkup)
                                {
                                    item.Rate = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                    item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                    item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                    item.MarkUpAmount = item.Rate;
                                }
                                else
                                {
                                    var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                    item.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                    item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                    item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                    item.MarkUpAmount = item.Rate;
                                }
                            }
                            else
                            {
                                var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                item.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                item.MarkUpAmount = item.Rate;
                            }
                        }
                        db.JobTicketServiceDetail.Update(item);
                    }
                }
                else
                {
                    db.JobTicketServiceDetail.Remove(item);
                }
                db.SaveChanges();
                UpdateJobTicketsTotal(item.JobTicketId);
            }

            //For Material
            var jtMaterialList = (from jf in db.JobTicketMaterialDetail
                                  join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                  where jf.PurchaseOrderId == purchaseOrder.PurchaseOrderId && jf.MaterialId == purchaseOrderDetail.ItemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                  select jf).ToList();
            foreach (var item in jtMaterialList)
            {
                if (purchaseOrderDetail.IsBillable)
                {
                    if (item.IsMarkUp)
                    {
                        var jtDetail = db.JobTicket.FirstOrDefault(p => p.JobTicketId == item.JobTicketId);
                        if (jtDetail != null)
                        {
                            CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == jtDetail.CustomerId);
                            if (customerPriceSheet != null)
                            {
                                MarkUpPercentage = customerPriceSheet.MarkUpPercentage;
                            }
                            var vendorId = purchaseOrder.VendorId;//db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId)?.VendorId;
                            var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == purchaseOrderDetail.ItemCodeId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
                            var billingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == jtDetail.BillingTypeId)?.BilingTypeName;
                            if (billingTypeName != null && (billingTypeName.ToLower() == "bid" || billingTypeName.ToLower() == "changeorder"))
                            {
                                IsCheckInProject = true;
                            }
                            item.UOMforCustomerAndVendorId = purchaseOrderDetail.UOMforCustomerAndVendorId;
                            if (jtDetail.ProjectId != null && IsCheckInProject)
                            {
                                var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == jtDetail.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                              && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
                                if (IsRateFromMarkup)
                                {
                                    item.Rate = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                    item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                    item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                    item.MarkUpAmount = item.Rate;
                                }
                                else
                                {
                                    var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                    item.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                    item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                    item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                    item.MarkUpAmount = item.Rate;
                                }
                            }
                            else
                            {
                                var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                item.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                item.TaxAmount = jtDetail.TaxPercentage > 0 ? ((item.Quantity * item.Rate * jtDetail.TaxPercentage) / 100) : (item.Quantity * item.Rate);
                                item.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
                                item.MarkUpAmount = item.Rate;
                            }
                        }
                        db.JobTicketMaterialDetail.Update(item);
                    }
                }
                else
                {
                    db.JobTicketMaterialDetail.Remove(item);
                }
                db.SaveChanges();
                UpdateJobTicketsTotal(item.JobTicketId);
            }
        }

        public void UpdateJobTicketsTotal(Guid jobTicketId)
        {
            JobTicket updateValue = db.JobTicket.FirstOrDefault(p => p.JobTicketId == jobTicketId);

            #region Update Tax Related Fields
            updateValue.EmployeeTotalTax = db.JobTicketEmployeeDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.ContractEmployeeTotalTax = db.JobTicketContractEmployee.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.FleetTotalTax = db.JobTicketFleetDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.EquipmentTotalTax = db.JobTicketEquipmentsDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.HaulTotalTax = db.JobTicketHaulDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.ServiceTotalTax = db.JobTicketServiceDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.MaterialTotalTax = db.JobTicketMaterialDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            decimal jobTicketTotalAmount = 0, totalJobTicketTax = 0;
            totalJobTicketTax = updateValue.EmployeeTotalTax + updateValue.ContractEmployeeTotalTax + updateValue.FleetTotalTax + updateValue.EquipmentTotalTax +
                               updateValue.HaulTotalTax + updateValue.ServiceTotalTax + updateValue.MaterialTotalTax;
            updateValue.TotalJobTicketTax = totalJobTicketTax;

            #endregion

            updateValue.EmployeeDetailTotalAmount = db.JobTicketEmployeeDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.ContractEmployeeTotalAmount = db.JobTicketContractEmployee.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.FleetDetailTotalAmount = db.JobTicketFleetDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.EquipmentsDetailTotalAmount = db.JobTicketEquipmentsDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.HaulDetailTotalAmount = db.JobTicketHaulDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.ServiceDetailTotalAmount = db.JobTicketServiceDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.MaterialDetailTotalAmount = db.JobTicketMaterialDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);

            updateValue.PerDiemRequestTotalAmount = (from jtpdr in db.JobTicketPerDiemRequestDetail
                                                     join pdr in db.PerDiemRequest on jtpdr.PerDiemRequestId equals pdr.Id
                                                     where pdr.Status == (int)StatusEnum.Active
                                                     where jtpdr.JobTicketId == jobTicketId
                                                     select pdr.BillableRate).Sum();

            updateValue.MileageRequestTotalAmount = (from jtpdr in db.JobTicketEmployeeDetail
                                                     join mlgr in db.MileageRequest on jtpdr.MileageRequestId equals mlgr.Id
                                                     where mlgr.Status == (int)StatusEnum.Active
                                                     where jtpdr.JobTicketId == jobTicketId
                                                     select jtpdr.Amount).Sum();

            jobTicketTotalAmount = updateValue.EmployeeDetailTotalAmount + updateValue.ContractEmployeeTotalAmount + +updateValue.FleetDetailTotalAmount + updateValue.EquipmentsDetailTotalAmount +
                                   updateValue.HaulDetailTotalAmount + updateValue.ServiceDetailTotalAmount + updateValue.MaterialDetailTotalAmount + updateValue.PerDiemRequestTotalAmount;
            updateValue.TotalJobTicketAmount = jobTicketTotalAmount;
            db.JobTicket.Update(updateValue);
            db.SaveChanges();
        }

        private void RemoveItemDraftJobTicketBasedOnPO(List<PurchaseOrderDetail> purchaseOrderDetails)
        {
            foreach (var purchaseOrderDetail in purchaseOrderDetails)
            {
                //For Fleet
                var jtFleetList = (from jf in db.JobTicketFleetDetail
                                   join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                   where jf.PurchaseOrderId == purchaseOrderDetail.PurchaseOrderId && jf.FleetId == purchaseOrderDetail.ItemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                   select jf).ToList();
                if (jtFleetList.Any())
                {
                    db.JobTicketFleetDetail.RemoveRange(jtFleetList);
                    db.SaveChanges();
                    foreach (var item in jtFleetList)
                    {
                        UpdateJobTicketsTotal(item.JobTicketId);
                    }
                }

                //For Equipment
                var jtEquipentList = (from jf in db.JobTicketEquipmentsDetail
                                      join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                      where jf.PurchaseOrderId == purchaseOrderDetail.PurchaseOrderId && jf.EquipmentId == purchaseOrderDetail.ItemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                      select jf).ToList();
                if (jtEquipentList.Any())
                {
                    db.JobTicketEquipmentsDetail.RemoveRange(jtEquipentList);
                }

                //For Haul
                var jtHaulList = (from jf in db.JobTicketHaulDetail
                                  join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                  where jf.PurchaseOrderId == purchaseOrderDetail.PurchaseOrderId && jf.HaulId == purchaseOrderDetail.ItemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                  select jf).ToList();
                if (jtHaulList.Any())
                {
                    db.JobTicketHaulDetail.RemoveRange(jtHaulList);
                    db.SaveChanges();
                    foreach (var item in jtHaulList)
                    {
                        UpdateJobTicketsTotal(item.JobTicketId);
                    }
                }

                //For Service
                var jtServiceList = (from jf in db.JobTicketServiceDetail
                                     join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                     where jf.PurchaseOrderId == purchaseOrderDetail.PurchaseOrderId && jf.ServiceId == purchaseOrderDetail.ItemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                     select jf).ToList();
                if (jtServiceList.Any())
                {
                    db.JobTicketServiceDetail.RemoveRange(jtServiceList);
                    db.SaveChanges();
                    foreach (var item in jtServiceList)
                    {
                        UpdateJobTicketsTotal(item.JobTicketId);
                    }
                }

                //For Material
                var jtMaterialList = (from jf in db.JobTicketMaterialDetail
                                      join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                      where jf.PurchaseOrderId == purchaseOrderDetail.PurchaseOrderId && jf.MaterialId == purchaseOrderDetail.ItemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                      select jf).ToList();
                if (jtMaterialList.Any())
                {
                    db.JobTicketMaterialDetail.RemoveRange(jtMaterialList);
                    db.SaveChanges();
                    foreach (var item in jtMaterialList)
                    {
                        UpdateJobTicketsTotal(item.JobTicketId);
                    }
                }
            }
        }

        public bool IsDuplicatePurchaseOrderNo(string purchaseOrderNo, Guid purchaseOrderId)
        {
            try
            {
                bool Isdup = false;
                if (purchaseOrderId != Guid.Empty)
                    Isdup = db.PurchaseOrder.Any(p => p.PurchaseOrderNo == purchaseOrderNo && p.PurchaseOrderId != purchaseOrderId);
                else
                    Isdup = db.PurchaseOrder.Any(p => p.PurchaseOrderNo == purchaseOrderNo);

                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo IsDuplicatePurchaseOrderNumber - {ex}");
                return false;
            }
        }

        public PurchaseOrderViewModel Add()
        {
            try
            {
                //var lastNo = db.PurchaseOrder.OrderByDescending(p => p.PurchaseOrderNo).FirstOrDefault()?.PurchaseOrderNo; //not working properly
                SeriesNoStringModel model = new SeriesNoStringModel();
                db.LoadStoredProc("dbo.SP_AutoNumber")
                  .WithSqlParam("Action", "PurhaseOrder")
                  .ExecuteStoredProc((handler) =>
                  {
                      model = handler.ReadToList<SeriesNoStringModel>().FirstOrDefault();
                  });
                string lastNo = "1";
                if (model != null)
                {
                    long no = 0;
                    no = CommonMethods.ExtractNumbers(model.SeriesNo);
                    lastNo = model.SeriesNo.Replace(no.ToString(), "") + (no + 1);
                }
                PurchaseOrderViewModel purchaseOrderViewModel = new PurchaseOrderViewModel
                {
                    PurchaseOrderNo = lastNo,
                    ListOfPORecurringType = (from rt in db.PORecurringType
                                             where rt.Status == (int)StatusEnum.Active
                                             orderby rt.PORecurringTypeName ascending
                                             select new SelectListItem()
                                             {
                                                 Text = rt.PORecurringTypeName,
                                                 Value = rt.PORecurringTypeId.ToString(),
                                             }).ToList(),
                    //ListOfCustomer = (from cst in db.Customer
                    //                  where cst.Status == (int)StatusEnum.Active && cst.QuickBookId != null
                    //                  orderby cst.CustomerName ascending
                    //                  select new SelectListItem()
                    //                  {
                    //                      Text = cst.CustomerName,
                    //                      Value = cst.CustomerId.ToString(),
                    //                  }).ToList(),
                    //ListOfBillable = (from blb in db.Billable
                    //                  where blb.Status == (int)StatusEnum.Active
                    //                  orderby blb.BillableName ascending
                    //                  select new SelectListItem()
                    //                  {
                    //                      Text = blb.BillableName,
                    //                      Value = blb.BillableId.ToString(),
                    //                  }).ToList(),


                    //ListOfBilingType = (from bt in db.FieldTicketBilingType
                    //                    where bt.Status == (int)StatusEnum.Active
                    //                    orderby bt.BilingTypeName ascending
                    //                    select new SelectListItem()
                    //                    {
                    //                        Text = bt.BilingTypeName,
                    //                        Value = bt.BilingTypeId.ToString(),
                    //                    }).ToList(),
                    ListOfVendor = (from vm in db.VendorMaster
                                    where vm.Status == (int)StatusEnum.Active
                                     && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    orderby vm.VendorName ascending
                                    select new SelectListItem()
                                    {
                                        Text = vm.VendorName,
                                        Value = vm.Id.ToString(),
                                    }).ToList(),
                    //ListOfPaymentMethod = (from ru in db.EquipmentPaymentMethod
                    //                       where ru.Status == (int)StatusEnum.Active
                    //                       orderby ru.PaymentMethodName ascending
                    //                       select new SelectListItem()
                    //                       {
                    //                           Text = ru.PaymentMethodName,
                    //                           Value = ru.EquipmentPaymentId.ToString(),
                    //                       }).ToList(),
                    ListOfPaymentMethod = (from ru in db.EquipmentPaymentMethod
                                           join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                           where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Purchase Order"
                                           orderby ru.PaymentMethodName ascending
                                           select new SelectListItem()
                                           {
                                               Text = ru.PaymentMethodName,
                                               Value = ru.EquipmentPaymentId.ToString(),
                                           }).ToList(),

                    //ListOfSupervisor = (from u in db.Users
                    //                    join ur in db.UserRoleMapping on u.ID equals ur.UserId
                    //                    join r in db.Role on ur.RoleId equals r.RoleId
                    //                    where r.Status == (int)StatusEnum.Active
                    //                    where u.Status == (int)StatusEnum.Active
                    //                    && r.RoleName == "Employee"
                    //                    orderby u.FirstName + ' ' + u.LastName
                    //                    select new SelectListItem()
                    //                    {
                    //                        Text = u.FirstName + ' ' + u.LastName,
                    //                        Value = u.ID.ToString(),
                    //                    }).ToList(),
                    //ListOfBranchLocation = (from bl in db.BranchLocation
                    //                        where bl.Status == (int)StatusEnum.Active
                    //                        orderby bl.BranchLocationName ascending
                    //                        select new SelectListItem()
                    //                        {
                    //                            Text = bl.BranchLocationName,
                    //                            Value = bl.BranchId.ToString(),
                    //                        }).ToList(),
                    ListOfBranchLocation = (from bl in db.BranchLocation
                                            where bl.Status == (int)StatusEnum.Active
                                                  && (bl.BranchLocationName.ToLower() == "midland, tx"
                                                      || bl.BranchLocationName.ToLower() == "haltom city, tx")
                                            orderby bl.BranchLocationName ascending
                                            select new SelectListItem()
                                            {
                                                Text = bl.BranchLocationName,
                                                Value = bl.BranchId.ToString(),
                                            }).ToList(),
                    ListOfSalesTax = (from st in db.SalesTax
                                      where st.Status == (int)StatusEnum.Active
                                      orderby st.SalesTaxName ascending
                                      select new SelectListItem()
                                      {
                                          Text = st.SalesTaxName,
                                          Value = st.SalesTaxId.ToString(),
                                      }).ToList()
                };
                purchaseOrderViewModel.ListOfVendor.Insert(0, new SelectListItem { Text = "+ Add New Vendor", Value = "-1" });
                purchaseOrderViewModel.ListOfSalesTax.Insert(0, new SelectListItem { Text = "+ Add New Sales Tax", Value = "-1" });
                return purchaseOrderViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo Add - {ex}");
                return null;
            }
        }

        public PurchaseOrderReceiveItemsViewModel AddReceipt(Guid purchaseOrerId)
        {
            try
            {
                PurchaseOrderReceiveItemsViewModel purchaseOrderReceiveItems = new PurchaseOrderReceiveItemsViewModel();
                var UsedInvoiceList = db.PurchaseOrderReceiveItems.Where(p => p.PurchaseOrderId == purchaseOrerId).Select(p => p.InvoiceId).ToList();
                purchaseOrderReceiveItems.ListOfInvoice = (from pi in db.PurchaseOrderInvoices
                                                           where pi.PurchaseOrderId == purchaseOrerId
                                                           && pi.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           select new SelectListItem()
                                                           {
                                                               Text = pi.InvoiceNo,
                                                               Value = pi.InvoiceId.ToString()
                                                           }).ToList();
                purchaseOrderReceiveItems.ListOfInvoice = purchaseOrderReceiveItems.ListOfInvoice.Where(p => !UsedInvoiceList.Contains(Guid.Parse(p.Value))).ToList();

                return purchaseOrderReceiveItems;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo Add - {ex}");
                return null;
            }
        }

        public POTransferViewModel AddPOTransferRequest(Guid purchaseOrderId)
        {
            try
            {
                POTransferViewModel poTransferViewModel = new POTransferViewModel();
                List<Guid> asignedToIds = (from am in db.PurchaseOrderAssignToMapping
                                           where am.PurchaseOrderId == purchaseOrderId
                                           select am.AssignedToId).ToList();
                poTransferViewModel.ListOfEmployee = (from u in db.Employee
                                                          //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                          //join r in db.Role on ur.RoleId equals r.RoleId
                                                          //where r.Status == (int)StatusEnum.Active
                                                      where u.Status == (int)StatusEnum.Active
                                                      //&& r.RoleName == "Employee" 
                                                      && !asignedToIds.Contains(u.ID)
                                                      orderby u.FirstName + ' ' + u.LastName
                                                      select new SelectListItem()
                                                      {
                                                          Text = u.FirstName + ' ' + u.LastName,
                                                          Value = u.ID.ToString(),
                                                      }).ToList();
                poTransferViewModel.ListOfBillingType = (from bt in db.FieldTicketBilingType
                                                         where bt.Status == (int)StatusEnum.Active
                                                         orderby bt.BilingTypeName ascending
                                                         select new SelectListItem()
                                                         {
                                                             Text = bt.BilingTypeName,
                                                             Value = bt.BilingTypeId.ToString(),
                                                         }).ToList();

                long poCustomerId = db.PurchaseOrder.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(p => p.CustomerId).FirstOrDefault();
                if (poCustomerId != 0)
                {
                    poTransferViewModel.ListOfProject = (from p in db.Project
                                                         join bcm in db.Customer on p.CustomerId equals bcm.CustomerId
                                                         where bcm.Status == (int)StatusEnum.Active
                                                         where p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved
                                                         && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                         && p.CustomerId == poCustomerId
                                                         orderby p.ProjectName ascending
                                                         select new SelectListItem
                                                         {
                                                             Text = p.ProjectName,
                                                             Value = p.ProjectId.ToString(),
                                                         }).ToList();
                }
                return poTransferViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AddPOTransferRequest - {ex}");
                return null;
            }
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {
                    PurchaseOrder po = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.PurchaseOrderApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = request.Id;
                    jtmv.Name = po.PurchaseOrderNo;
                    jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                    jtmv.Code = response.Code;
                    jtmv.Message = response.Message;

                    response.Data = jtmv;

                    jtmvLst.Add(response.Data);
                }

                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;
                ////UserModel userRequiredInfo = (from a in db.Users
                ////                              where a.Status == (int)StatusEnum.Active
                ////                               && a.ID == adminUserId
                ////                              select new UserModel
                ////                              {
                ////                                  FullName = a.FirstName + ' ' + a.LastName,
                ////                                  userRoles = (from ua in db.UserRoleMapping
                ////                                               join r in db.Role on ua.RoleId equals r.RoleId
                ////                                               where ua.UserId == adminUserId
                ////                                               select r.RoleName
                ////                                                                ).ToList(),
                ////                              }).FirstOrDefault();
                ////if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////    return response;
                ////}
                //////if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //////{
                ////PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == request.Id);
                ////if (purchaseOrder != null)
                ////{
                ////    purchaseOrder.ApprovedStatus = request.ApprovedStatus;
                ////    if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                ////        purchaseOrder.POStatus = (int)POStatusEnum.Open;
                ////    purchaseOrder.ApprovedBy = userRequiredInfo.FullName;
                ////    purchaseOrder.ApprovedDate = DateTime.Now;
                ////    purchaseOrder.UpdatedBy = adminUserId;
                ////    purchaseOrder.UpdatedDate = DateTime.Now;
                ////    purchaseOrder.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////    db.Entry(purchaseOrder).State = EntityState.Modified;

                ////    #region Manage History Table - Inserting Record
                ////    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////    PurchaseOrderEditHistory editHistory = new PurchaseOrderEditHistory()
                ////    {
                ////        PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                ////        EditedDate = DateTime.Now,
                ////        Action = approvedStatusText,
                ////        ChangesMadeBy = userRequiredInfo.FullName,
                ////        Notes = string.Empty,
                ////    };
                ////    db.PurchaseOrderEditHistory.Add(editHistory);

                ////    #endregion

                ////    db.SaveChanges();
                ////    response.Message = $"Purchase Order status changed to {approvedStatusText} successfully.";

                ////    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\POReview.html";
                ////    string readdata = File.ReadAllText(path);
                ////    var body = "";
                ////    string replaceReason = Regex.Replace(readdata, "@PO_Review", approvedStatusText);
                ////    string customerName = db.Customer.Where(p => p.CustomerId == purchaseOrder.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                ////    string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == purchaseOrder.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();

                ////    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////    {
                ////        var approved = " The Purchase Order No. <b>" + purchaseOrder.PurchaseOrderNo + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b> for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                ////        body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////    }
                ////    else
                ////    {
                ////        string rejectReason = request.RejectReason;
                ////        var rejected = " The Purchase Order No. <b>" + purchaseOrder.PurchaseOrderNo + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b> the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                ////        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////    }

                ////    string subject = "PO Review";
                ////    var review = db.EmailNoticeRecipients.Where(p => p.Action == "PORequestReview").Select(p => p.Emails).FirstOrDefault();
                ////    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");
                ////    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                ////}
                ////else
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////}
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the Purchase Order.";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ApiResponseModel DeletePuchaseOrder(string purchaseOrderId) //Currently not used
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    SaveDoc doc = new SaveDoc();
                    PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId.ToString() == purchaseOrderId);
                    if (purchaseOrder != null)
                    {
                        List<PurchaseOrderDetail> purchaseOrderDetail = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId.ToString() == purchaseOrderId).ToList();
                        if (purchaseOrderDetail != null)
                            db.PurchaseOrderDetail.RemoveRange(purchaseOrderDetail);
                        db.SaveChanges();
                        List<PurchaseOrderDocuments> purchaseOrderDocuments = db.PurchaseOrderDocuments.Where(p => p.PurchaseOrderId.ToString() == purchaseOrderId).ToList();
                        if (purchaseOrderDocuments != null)
                        {
                            #region Remove That Records Images  

                            List<string> deletedlist = new List<string>();
                            foreach (PurchaseOrderDocuments item in purchaseOrderDocuments)
                            {
                                deletedlist.Add(item.FileName);
                            }
                            doc.DeleteImages(deletedlist, ImageTypeEnum.PurchaseOrderDocument, _hostingEnvironment);

                            #endregion

                            db.PurchaseOrderDocuments.RemoveRange(purchaseOrderDocuments);
                        }
                        db.SaveChanges();

                        List<PurchaseOrderEditHistory> purchaseOrderEditHistory = db.PurchaseOrderEditHistory.Where(p => p.PurchaseOrderId.ToString() == purchaseOrderId).ToList();
                        if (purchaseOrderEditHistory != null)
                            db.PurchaseOrderEditHistory.RemoveRange(purchaseOrderEditHistory);
                        db.SaveChanges();

                        db.PurchaseOrder.Remove(purchaseOrder);
                        db.SaveChanges();
                        transaction.Commit();
                        response.Message = $"Purchase Order {CommonString.DeleteMsg}";
                    }
                    else
                    {
                        transaction.Commit();
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"PurchaseOrderRepo DeletePuchaseOrder - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Puchase Order {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo DeletePuchaseOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Puchase Order delete failed!";
            }
            return response;
        }

        public ApiResponseModel DeleteDocument(long documentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                PurchaseOrderDocuments purchaseOrderDocuments = db.PurchaseOrderDocuments.FirstOrDefault(p => p.DocumentId == documentId);
                if (purchaseOrderDocuments != null)
                {
                    doc.DeleteImage(purchaseOrderDocuments.FileName, ImageTypeEnum.PurchaseOrderDocument, _hostingEnvironment);
                    db.PurchaseOrderDocuments.Remove(purchaseOrderDocuments);
                    db.SaveChanges();
                    response.Message = $"Document {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Message = $"No Documents Found.";
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo DeleteDocument - {ex}");
                response.Message = $"Document {CommonString.DeleteFailedMsg}";
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

        public PurchaseOrderDetailViewModel AddPurchaseOrderDetail(long vendorId)
        {
            try
            {
                PurchaseOrderDetailViewModel purchaseOrderDetailViewModel = new PurchaseOrderDetailViewModel();
                //purchaseOrderDetailViewModel.ListOfItemDescription = (from ic in db.ItemCode
                //                                                      join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                //                                                      //join a in db.ItemCategory on ic.ItemCategoryId equals a.ItemCategoryId into aa
                //                                                      //from cat in aa.DefaultIfEmpty()
                //                                                      where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                                      && pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                                      && ic.Status == (int)StatusEnum.Active
                //                                                      && (ic.Type.HasValue ? ic.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false)
                //                                                      && pci.VendorId == vendorId && ic.QuickBookId != null
                //                                                      select new SelectListItem()
                //                                                      {
                //                                                          Text = ic.ItemCodeName,
                //                                                          Value = ic.ItemCodeId.ToString(),
                //                                                          //CategoryId= cat!=null ? cat.ItemCategoryId:0 ,
                //                                                          //CategoryName= cat!=null? cat.ItemCategoryName:string.Empty
                //                                                      }).Distinct().ToList();

                purchaseOrderDetailViewModel.ListOfUOMVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                                    //join a in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals a.UnitOfMeasureId into aa
                                                                    //from uom in aa.DefaultIfEmpty()
                                                                join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                                                from uomt in bb.DefaultIfEmpty()
                                                                where uomcv.Status == (int)StatusEnum.Active
                                                               && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                               && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                               && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                                                orderby uomcv.CreatedDate
                                                                select new SelectCustomeListItem()
                                                                {
                                                                    Text = uomcv.UnitOfMeasureName,
                                                                    Value = uomcv.Id.ToString(),
                                                                    UOMType = uomt.MeasureTypeName
                                                                }).ToList();


                return purchaseOrderDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AddPurchaseOrderDetail - {ex}");
                return null;
            }
        }

        public AssignAssetsViewModel AddAssignAssets(Guid purchaseOrderId, long purchaseOrderDetailId, Guid itemCodeId, int selectedItemCount)
        {
            try
            {
                AssignAssetItemDetailViewModel itemCode = (from pod in db.PurchaseOrderDetail
                                                           join ic in db.ItemCode on pod.ItemCodeId equals ic.ItemCodeId
                                                           join cs in db.ItemClass on ic.ItemClassId equals cs.ItemClassId into aa
                                                           from cls in aa.DefaultIfEmpty()
                                                           where pod.IsRogueAsset == true && pod.PurchaseOrderId == purchaseOrderId
                                                            && pod.PurchaseOrderDetailId == purchaseOrderDetailId
                                                            && ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                            && pod.ItemCodeId == itemCodeId
                                                           select new AssignAssetItemDetailViewModel
                                                           {
                                                               ItemDescription = ic.ItemDescription,
                                                               ItemName = ic.ItemName,
                                                               ItemClassName = cls.ItemClassName,
                                                               Cost = pod.UnitPrice,
                                                               ItemCategoryId = ic.ItemCategoryId.Value,
                                                               ItemClassId = ic.ItemClassId
                                                           }).FirstOrDefault();
                if (itemCode == null)
                    return null;
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                AssignAssetsViewModel assignAssetsViewModel = new AssignAssetsViewModel
                {
                    ItemDescription = itemCode.ItemDescription,
                    ItemName = itemCode.ItemName,
                    ItemClassName = itemCode.ItemClassName,
                    PurchaseOrderId = purchaseOrderId,
                    PurchaseOrderDetailId = purchaseOrderDetailId,
                    ItemCodeId = itemCodeId,
                    ReceivedDate = DateTime.Now,
                    SelectedItemCount = selectedItemCount,
                    //SelectedItemCount = 1,
                    //Cost = selectedItemCount * itemCode.Cost,
                    Cost = itemCode.Cost,
                    AssetCategoryId = (from ac in db.AssetCategory
                                       where ac.Status == (int)StatusEnum.Active
                                       && ac.ItemCategoryId == itemCode.ItemCategoryId
                                       //&& ac.ItemClassId == itemCode.ItemClassId
                                       select
                                          ac.AssetCategoryId
                                                         ).FirstOrDefault(),
                    ListOfAssignmentType = (from at in db.AssignmentType
                                            where at.Status == (int)StatusEnum.Active
                                            orderby at.AssignmentTypeName
                                            select new SelectListItem()
                                            {
                                                Text = at.AssignmentTypeName,
                                                Value = at.AssignmentTypeId.ToString(),
                                            }).ToList(),
                    ListOfDepartment = (from dpt in db.Department
                                        where dpt.Status == (int)StatusEnum.Active
                                        orderby dpt.DepartmentName
                                        select new SelectListItem()
                                        {
                                            Text = dpt.DepartmentName,
                                            Value = dpt.DepartmentId.ToString(),
                                        }).ToList(),
                    ListOfSupervisor = (from m in db.Employee
                                            //join ur in db.UserRoleMapping on m.ID equals ur.UserId
                                            //join r in db.Role on ur.RoleId equals r.RoleId
                                            //where r.Status == (int)StatusEnum.Active
                                        where m.Status == (int)StatusEnum.Active
                                        //&& r.RoleName == "Employee"
                                        orderby m.FirstName + ' ' + m.LastName
                                        select new SelectListItem()
                                        {
                                            Text = m.FirstName + ' ' + m.LastName,
                                            Value = m.ID.ToString(),
                                        }).ToList(),
                    ListOfBranchLocation = (from bl in db.BranchLocation
                                            where bl.Status == (int)StatusEnum.Active
                                            orderby bl.BranchLocationName
                                            select new SelectListItem()
                                            {
                                                Text = bl.BranchLocationName,
                                                Value = bl.BranchId.ToString(),
                                            }).ToList(),
                    ListOfAssetCategory = (from ac in db.AssetCategory
                                           where ac.Status == (int)StatusEnum.Active
                                           && ac.ItemCategoryId == itemCode.ItemCategoryId
                                           //&& ac.ItemClassId == itemCode.ItemClassId
                                           orderby ac.AssetCategoryName
                                           select new SelectListItem()
                                           {
                                               Text = ac.AssetCategoryName,
                                               Value = ac.AssetCategoryId.ToString(),
                                           }).ToList(),
                    ListOfAssetLocation = (from al in db.AssetLocation
                                           where al.Status == (int)StatusEnum.Active
                                           orderby al.AssetLocationName
                                           select new SelectListItem()
                                           {
                                               Text = al.AssetLocationName,
                                               Value = al.AssetLocationId.ToString(),
                                           }).ToList(),
                    ListOfBillableAsset = yesNoList
                };
                return assignAssetsViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AddAssignAssets - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveAssignAssetsFromPO(MultipleAssignAssetsViewModel request, Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == request.AssignAssets.FirstOrDefault().PurchaseOrderId);
                if (request.AssignAssets != null && request.AssignAssets.Count > 0)
                {
                    foreach (var asset in request.AssignAssets)
                    {
                        string newAssetNo = GenerateNewAssignAssetNo();
                        AssignAsset assignAsset = new AssignAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetNo = newAssetNo,
                            CreatedBy = currentUserId,
                            CreatedDate = DateTime.Now,
                            PurchaseOrderId = asset.PurchaseOrderId,
                            ItemCodeId = asset.ItemCodeId,
                            Make = asset.Make,
                            Model = asset.Model,
                            PlacedInServiceDate = null,//this property is remove in latest
                            SelectedItemCount = 1,
                            SerialOrVin = asset.SerialNoOrVin,
                            Warranty = asset.Warranty,
                            AssignmentTypeId = asset.AssignmentTypeId == Guid.Empty ? null : asset.AssignmentTypeId, //this property is remove in latest
                            DepartmentId = asset.DepartmentId,
                            SupervisorId = asset.AssignTo,
                            IsBillableAsset = asset.BillableAsset,
                            ReceiveDate = asset.ReceivedDate,
                            PurchaseOrderDetailId = asset.PurchaseOrderDetailId,
                            Cost = asset.Cost,
                            PurchasedFrom = asset.PurchasedFrom,
                            BranchLocationId = asset.BranchLocationId,
                            AssetCategoryId = asset.AssetCategoryId,
                            AssetLocationId = asset.AssetLocationId,
                            PurchaseDate = purchaseOrder.CreatedDate,
                            IsAssetLocation = asset.IsAssetLocation
                        };
                        db.AssignAsset.Add(assignAsset);
                        db.SaveChanges();
                        _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.AssetApproval, assignAsset.Id.ToString(), asset.AssignAssetId != Guid.Empty ? asset.UpdatedBy.Value : asset.CreatedBy, changesMadeBy, asset.AssignAssetId == Guid.Empty ? false : true);

                    }

                    #region Update ConvertedItemCount In PO Detail
                    PurchaseOrderDetail purchaseOrderDetail = db.PurchaseOrderDetail.FirstOrDefault(p => p.PurchaseOrderDetailId == request.AssignAssets.FirstOrDefault().PurchaseOrderDetailId);
                    if (purchaseOrderDetail != null)
                    {
                        purchaseOrderDetail.ConvertedItemCount = request.AssignAssets.Count();
                        db.Entry(purchaseOrderDetail).State = EntityState.Modified;
                    }
                    #endregion
                }
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Assigned Assets successfully.";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"PurchaseOrderRepo SaveAssignAssets - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Assigned Assets failed.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo SaveAssignAssets - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Assigned Assets failed.";
            }
            return response;
        }

        public ApiResponseModel SaveAssignAssets(AssignAssetsViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //TODO: Remove Commented Code in this Method
                #region Now new method Introduce for Mutiple Saving Asset  
                //if (request.IsFromNewAsset == false)  //Create Asset From PO
                //{
                //    request.AssignAssetNo = GenerateNewAssignAssetNo();
                //    AssignAsset assignAsset = new AssignAsset
                //    {
                //        Id = Guid.NewGuid(),
                //        CreatedBy = request.CreatedBy,
                //        CreatedDate = request.CreatedDate,
                //        PurchaseOrderId = request.PurchaseOrderId,
                //        ItemCodeId = request.ItemCodeId,
                //        Make = request.Make,
                //        Model = request.Model,
                //        PlacedInServiceDate = null,//this property is remove in latest
                //        SelectedItemCount = request.SelectedItemCount,
                //        SerialOrVin = request.SerialNoOrVin,
                //        Warranty = request.Warranty,
                //        AssignmentTypeId = request.AssignmentTypeId == Guid.Empty ? null : request.AssignmentTypeId, //this property is remove in latest
                //        DepartmentId = request.DepartmentId,
                //        SupervisorId = request.AssignTo,
                //        IsBillableAsset = request.BillableAsset,
                //        ReceiveDate = request.ReceivedDate,
                //        PurchaseOrderDetailId = request.PurchaseOrderDetailId,
                //        Cost = request.Cost,
                //        PurchasedFrom = request.PurchasedFrom,
                //        BranchLocationId = request.BranchLocationId,
                //        AssetCategoryId = request.AssetCategoryId,
                //        AssetLocationId = request.AssetLocationId,
                //        AssignAssetNo = request.AssignAssetNo
                //    };
                //    db.AssignAsset.Add(assignAsset);
                //    db.SaveChanges();
                //    response.Data = assignAsset.Id;
                //    response.Message = $"Assigned Assets Successfully.";
                //}
                //else   // For Add/Update New Asset
                //{ 
                #endregion
                string action = "";
                AssignAsset assignAssetNew;
                if (request.AssignAssetId != Guid.Empty) // Update
                {
                    assignAssetNew = db.AssignAsset.FirstOrDefault(p => p.Id == request.AssignAssetId);
                    assignAssetNew.UpdatedBy = request.UpdatedBy;
                    assignAssetNew.UpdatedDate = request.UpdatedDate;
                    db.Entry(assignAssetNew).State = EntityState.Modified;
                    action = "updated";
                }
                else  //Insert
                {
                    request.AssignAssetNo = GenerateNewAssignAssetNo();
                    assignAssetNew = new AssignAsset
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        AssignAssetNo = request.AssignAssetNo,
                        PurchaseOrderId = null,
                    };
                    db.AssignAsset.Add(assignAssetNew);
                    action = "created";
                }
                assignAssetNew.ItemCodeId = request.ItemCodeId;
                assignAssetNew.ItemClassId = request.ItemClassId;
                assignAssetNew.Make = request.Make;
                assignAssetNew.Model = request.Model;
                assignAssetNew.PlacedInServiceDate = null;//this property is remove in latest
                assignAssetNew.SelectedItemCount = 1; //Default 1 Insert
                assignAssetNew.SerialOrVin = request.SerialNoOrVin;
                assignAssetNew.Warranty = request.Warranty;
                assignAssetNew.AssignmentTypeId = request.AssignmentTypeId == Guid.Empty ? null : request.AssignmentTypeId; //this property is remove in latest
                assignAssetNew.DepartmentId = request.DepartmentId != Guid.Empty ? request.DepartmentId : null;
                assignAssetNew.SupervisorId = request.AssignTo;
                assignAssetNew.IsBillableAsset = request.BillableAsset;
                assignAssetNew.ReceiveDate = request.ReceivedDate;
                assignAssetNew.PurchaseOrderDetailId = null;
                assignAssetNew.Cost = request.Cost;
                assignAssetNew.PurchasedFrom = request.PurchasedFrom;
                assignAssetNew.BranchLocationId = request.BranchLocationId;
                assignAssetNew.AssetCategoryId = request.AssetCategoryId;
                assignAssetNew.AssetLocationId = request.AssetLocationId;
                assignAssetNew.PurchaseDate = request.PurchaseDate.HasValue ? request.PurchaseDate : DateTime.Now;
                assignAssetNew.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                db.SaveChanges();

                response.Data = assignAssetNew.Id;
                response.Message = $"New Asset {action} successfully.";

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.AssetApproval, assignAssetNew.Id.ToString(), request.AssignAssetId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.AssignAssetId == Guid.Empty ? false : true);

                //}
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo SaveAssignAssets - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Assigned Assets failed.";
            }
            return response;
        }

        public string GenerateNewAssignAssetNo()
        {
            try
            {
                AutoNumberModel model = new AutoNumberModel();
                db.LoadStoredProc("dbo.SP_AutoNumber")
                  .WithSqlParam("Action", "AssignAssetNo")
                  .ExecuteStoredProc((handler) =>
                  {
                      model = handler.ReadToList<AutoNumberModel>().FirstOrDefault();
                  });
                return model.AutoNo;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GenerateNewAssignAssetNo - {ex}");
                return null;
            }
        }

        public ApiResponseModel AssignedAssetList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                AssignedAssetListViewModelData assignedAssetListViewModelData = new AssignedAssetListViewModelData();
                List<AssignedAssetListViewModel> model = new List<AssignedAssetListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_AssignedAssetList")
                    .WithSqlParam("UserId", searchRequest.UserId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<AssignedAssetListViewModel>().ToList();
                   });
                IQueryable<AssignedAssetListViewModel> assignedAssetListViewModel = model.AsQueryable<AssignedAssetListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower();
                    assignedAssetListViewModel = assignedAssetListViewModel.Where(e => e.AssignAssetNo.ToLower().Contains(searchText) || e.PurchaseOrderNo.ToLower().Contains(searchText) || e.ItemDescription.ToLower().Contains(searchText) ||
                                                     e.AssetCategory.ToLower().Contains(searchText) || e.AssignmentTypeName.ToLower().Contains(searchText) || e.AssignedTo.ToLower().Contains(searchText)
                                                     || e.CurrentAdmin.ToLower().Contains(searchText) || e.IsBillableAsset.ToLower().Contains(searchText) || e.DepartmentName.ToLower().Contains(searchText)
                                                 );

                }
                assignedAssetListViewModel = assignedAssetListViewModel.ApplyFiltering(searchRequest.request.Filters);
                assignedAssetListViewModelData.Total = assignedAssetListViewModel.Count();
                assignedAssetListViewModel = assignedAssetListViewModel.ApplySorting(searchRequest.request.Sorts);
                assignedAssetListViewModel = assignedAssetListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                assignedAssetListViewModelData.Data = assignedAssetListViewModel.ToList();
                response.Data = assignedAssetListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AssignedAssetList - {ex}");
                return null;
            }
        }

        public ApiResponseModel IsMauallyAchivePO(Guid purchaseOrderId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId);
                if (purchaseOrder != null)
                {
                    purchaseOrder.IsManualyAchive = true;
                    purchaseOrder.POStatus = (int)POStatusEnum.Close;
                    purchaseOrder.ApprovedStatus = 2;
                    purchaseOrder.UpdatedBy = currentUserId;
                    purchaseOrder.UpdatedDate = DateTime.Now;
                    db.Entry(purchaseOrder).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Purchase Order No:{purchaseOrder.PurchaseOrderNo} Manualy Archived.";

                    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\POAchivedReview.html";
                    string readdata = File.ReadAllText(path);
                    var body = "";
                    string replaceReason = Regex.Replace(readdata, "@POAchive_Review", "Achived");
                    string customerName = db.Customer.Where(p => p.CustomerId == purchaseOrder.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                    string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == purchaseOrder.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();

                    var achived = " The Purchase Order No. <b>" + purchaseOrder.PurchaseOrderNo + "</b> is Achived .";
                    body = Regex.Replace(replaceReason, "@STATUS", achived);

                    string subject = "PO Achived Review";
                    var review = db.EmailNoticeRecipients.Where(p => p.Action == "POArchived").Select(p => p.Emails).FirstOrDefault();
                    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");
                    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo IsMauallyAchivePO - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error Occurred While Updating PO's IsManualyAchive Status.";
            }
            return response;
        }

        public ApiResponseModel GetVendorsPurchaseOrders(SearchRequestModel searchRequest, long currentVendorId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                VendorPurchaseOrdersData vendorPurchaseOrdersData = new VendorPurchaseOrdersData();
                List<VendorPurchaseOrders> model = new List<VendorPurchaseOrders>();
                db.LoadStoredProc("dbo.SP_DataTable_VendorPurchaseOrder")
                   .WithSqlParam("VendorId", currentVendorId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<VendorPurchaseOrders>().ToList();
                   });
                IQueryable<VendorPurchaseOrders> VendorPurchaseOrders = model.AsQueryable<VendorPurchaseOrders>();
                string searchText = searchRequest.searchText;
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    VendorPurchaseOrders = VendorPurchaseOrders.Where(e => e.PurchaseOrderNo.ToLower().Contains(searchTextLower) ||
                    e.PORecurringTypeName.ToLower().Contains(searchTextLower) ||
                    e.CreadtedByName.ToLower().Contains(searchTextLower) ||
                    (e.PaymentMethodName != null && e.PaymentMethodName.ToLower().Contains(searchTextLower)) ||
                    (e.LeaseLocationName != null && e.LeaseLocationName.ToLower().Contains(searchTextLower)) ||
                    (e.BranchLocationName != null && e.BranchLocationName.ToLower().Contains(searchTextLower)) ||
                     e.GrandTotal.ToString().Contains(searchTextLower) ||
                    (e.InvoiceNo != null && e.InvoiceNo.ToLower().Contains(searchTextLower)) ||
                     e.InvoiceAmount.ToString().Contains(searchTextLower) ||
                    (e.POStatusText != null && e.POStatusText.ToString().Contains(searchTextLower)) ||
                    (e.ApprovedStatusText != null && e.ApprovedStatusText.ToString().Contains(searchTextLower)) ||
                    (e.ApprovedBy != null && e.ApprovedBy.ToString().Contains(searchTextLower)) ||
                    (e.RejectReason != null && e.RejectReason.ToString().Contains(searchTextLower))

                    );
                }
                VendorPurchaseOrders = VendorPurchaseOrders.ApplyFiltering(searchRequest.request.Filters);
                vendorPurchaseOrdersData.Total = VendorPurchaseOrders.Count();
                VendorPurchaseOrders = VendorPurchaseOrders.ApplySorting(searchRequest.request.Sorts);
                VendorPurchaseOrders = VendorPurchaseOrders.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                vendorPurchaseOrdersData.Data = VendorPurchaseOrders.ToList();
                response.Data = vendorPurchaseOrdersData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetVendorsPurchaseOrders - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetPurchaseOrderPaymentInfos(SearchRequestModel searchRequest, long currentVendorId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                PurchaseOrderPaymentInfoData purchaseOrderPaymentInfoData = new PurchaseOrderPaymentInfoData();
                List<PurchaseOrderPaymentInfo> model = new List<PurchaseOrderPaymentInfo>();
                db.LoadStoredProc("dbo.SP_DataTable_POPaymentInfo")
                   .WithSqlParam("VendorId", currentVendorId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<PurchaseOrderPaymentInfo>().ToList();
                   });
                IQueryable<PurchaseOrderPaymentInfo> purchaseOrderPaymentInfo = model.AsQueryable<PurchaseOrderPaymentInfo>();
                string searchText = searchRequest.searchText;
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    purchaseOrderPaymentInfo = purchaseOrderPaymentInfo.Where(e => e.PurchaseOrderNo.ToLower().Contains(searchTextLower) ||
                     (e.PaymentTermNote != null && e.PaymentTermNote.ToLower().Contains(searchTextLower)) ||
                    (e.PaymentMethodName != null && e.PaymentMethodName.ToLower().Contains(searchTextLower)) ||
                    (e.PaidStatusText != null && e.PaidStatusText.ToString().Contains(searchTextLower)) ||
                    (e.POStatusText != null && e.POStatusText.ToString().Contains(searchTextLower)) ||
                    (e.ApprovedStatusText != null && e.ApprovedStatusText.ToString().Contains(searchTextLower)) ||
                    (e.ApprovedBy != null && e.ApprovedBy.ToString().Contains(searchTextLower)) ||
                    (e.RejectReason != null && e.RejectReason.ToString().Contains(searchTextLower))
                    );
                }
                purchaseOrderPaymentInfo = purchaseOrderPaymentInfo.ApplyFiltering(searchRequest.request.Filters);
                purchaseOrderPaymentInfoData.Total = purchaseOrderPaymentInfo.Count();
                purchaseOrderPaymentInfo = purchaseOrderPaymentInfo.ApplySorting(searchRequest.request.Sorts);
                purchaseOrderPaymentInfo = purchaseOrderPaymentInfo.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                purchaseOrderPaymentInfoData.Data = purchaseOrderPaymentInfo.ToList();
                response.Data = purchaseOrderPaymentInfoData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPurchaseOrderPaymentInfos - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetPurchaseOrderItemListByPOId(Guid purchaseOrderId, Guid userId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                List<PurchaseOrderItemListViewModel> purchaseOrderItemList = (from pod in db.PurchaseOrderDetail
                                                                              join ic in db.ItemCode on pod.ItemCodeId equals ic.ItemCodeId into aa
                                                                              from ic in aa.DefaultIfEmpty()
                                                                              join itc in db.ItemClass on ic.ItemClassId equals itc.ItemClassId into bb
                                                                              from itc in bb.DefaultIfEmpty()
                                                                              join icat in db.ItemCategory on ic.ItemCategoryId equals icat.ItemCategoryId into cc
                                                                              from icat in cc.DefaultIfEmpty()
                                                                              where pod.PurchaseOrderId == purchaseOrderId
                                                                              select new PurchaseOrderItemListViewModel()
                                                                              {
                                                                                  ItemCodeId = ic.ItemCodeId,
                                                                                  ItemCodeName = ic.ItemCodeName,
                                                                                  ItemName = ic.ItemName,
                                                                                  ItemDescription = ic.ItemDescription,
                                                                                  GLCode = pod.GLCode,
                                                                                  ItemClassName = itc.ItemClassName,
                                                                                  ItemCategoryName = icat.ItemCategoryName,
                                                                                  ReceivedQty = pod.ReceivedQty,
                                                                                  PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
                                                                                  Qty = pod.Qty,
                                                                                  //RemainingQty = pod.Qty - pod.ReceivedQty,
                                                                                  //RemainingQty = porid.Id != null ? porid.TotalQty - porid.ReceiveQty : pod.Qty,
                                                                                  PurchaseOrderId = purchaseOrderId,
                                                                                  //PurchaseItemDetailReceivedQtyViewModels = (from pid in db.PurchaseItemDetailReceivedQty
                                                                                  //                                           join us in db.Users on pid.ReceivedBy equals us.ID
                                                                                  //                                           where pid.PurchaseOrderId == purchaseOrderId && pid.ItemCodeId == ic.ItemCodeId
                                                                                  //                                           orderby pid.ReceivedDate ascending
                                                                                  //                                           select new PurchaseItemDetailReceivedQtyViewModel()
                                                                                  //                                           {
                                                                                  //                                               PurchaseOrderId = purchaseOrderId,
                                                                                  //                                               Id = pid.Id,
                                                                                  //                                               ReceivedBy = pid.ReceivedBy,
                                                                                  //                                               ReceivedDate = pid.ReceivedDate,
                                                                                  //                                               ItemCodeId = pid.ItemCodeId,
                                                                                  //                                               ReceivedByName = us.FirstName + " " + us.LastName,
                                                                                  //                                           }).ToList()
                                                                                  PurchaseItemDetailReceivedQtyViewModels = (from POR in db.PurchaseOrderReceiveItems
                                                                                                                             join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
                                                                                                                             join us in db.Users on POR.CreatedBy equals us.ID into aa
                                                                                                                             from us in aa.DefaultIfEmpty()
                                                                                                                             join usu in db.Users on POR.UpdatedBy equals usu.ID into bb
                                                                                                                             from usu in bb.DefaultIfEmpty()
                                                                                                                             where POR.PurchaseOrderId == purchaseOrderId && PORD.ItemCodeId == ic.ItemCodeId
                                                                                                                             orderby POR.ReceiveDate ascending
                                                                                                                             select new PurchaseItemDetailReceivedQtyViewModel()
                                                                                                                             {
                                                                                                                                 PurchaseOrderId = purchaseOrderId,
                                                                                                                                 Id = POR.Id,
                                                                                                                                 ReceivedBy = POR.UpdatedBy.HasValue ? POR.UpdatedBy : POR.CreatedBy,
                                                                                                                                 ItemCodeId = PORD.ItemCodeId,
                                                                                                                                 ReceivedDate = POR.ReceiveDate,
                                                                                                                                 ReceivedByName = POR.UpdatedBy.HasValue ? usu.FirstName + " " + usu.LastName : us.FirstName + " " + us.LastName,
                                                                                                                                 ReceiptNumber = POR.ReceiptNo,
                                                                                                                                 ReceivedQty = PORD.ReceiveQty
                                                                                                                             }).ToList()

                                                                              }).ToList();

                foreach (var item in purchaseOrderItemList)
                {
                    var purchaseOrderReceiveItems = (from POR in db.PurchaseOrderReceiveItems
                                                     join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
                                                     where POR.PurchaseOrderId == purchaseOrderId && PORD.ItemCodeId == item.ItemCodeId
                                                     select new
                                                     {
                                                         TotalQty = PORD.TotalQty,
                                                         ReceivedQty = PORD.ReceiveQty
                                                     }).ToList();
                    if (purchaseOrderReceiveItems != null && purchaseOrderReceiveItems.Count > 0)
                    {
                        decimal ReceivedQty = purchaseOrderReceiveItems.Sum(p => p.ReceivedQty);
                        item.RemainingQty = purchaseOrderReceiveItems.FirstOrDefault().TotalQty - ReceivedQty;
                    }
                    else
                    {
                        item.RemainingQty = item.Qty;
                    }

                }


                //foreach (var item in purchaseOrderItemList)
                //{
                //    decimal qty = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderId && p.ItemCodeId == item.ItemCodeId).Select(p => p.Qty).FirstOrDefault();
                //    var count = qty - item.PurchaseItemDetailReceivedQtyViewModels.Count;
                //    User user = db.Users.Where(p => p.ID == userId).FirstOrDefault();
                //    if (qty > item.PurchaseItemDetailReceivedQtyViewModels.Count)
                //    {
                //        for (int i = 0; i < count; i++)
                //        {
                //            PurchaseItemDetailReceivedQtyViewModel purchaseItemDetailReceivedQtyViewModel = new PurchaseItemDetailReceivedQtyViewModel();
                //            purchaseItemDetailReceivedQtyViewModel.PurchaseOrderId = purchaseOrderId;
                //            purchaseItemDetailReceivedQtyViewModel.ItemCodeId = item.ItemCodeId;
                //            purchaseItemDetailReceivedQtyViewModel.ReceivedByName = user.FirstName + " " + user.LastName;
                //            item.PurchaseItemDetailReceivedQtyViewModels.Add(purchaseItemDetailReceivedQtyViewModel);
                //        }
                //    }
                //}

                response.Data = purchaseOrderItemList;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPurchaseOrderItemListByPOId - {ex}");
                return null;
            }
        }
        public ApiResponseModel GetItemDetailRemainingQty(Guid purchaseOrderId, Guid itemCodeId, Guid userId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                List<PurchaseItemDetailReceivedQtyViewModel> purchaseOrderItemList = (from pid in db.PurchaseItemDetailReceivedQty
                                                                                      join us in db.Users on pid.ReceivedBy equals us.ID
                                                                                      where pid.PurchaseOrderId == purchaseOrderId && pid.ItemCodeId == itemCodeId
                                                                                      orderby pid.ReceivedDate ascending
                                                                                      select new PurchaseItemDetailReceivedQtyViewModel()
                                                                                      {
                                                                                          PurchaseOrderId = purchaseOrderId,
                                                                                          Id = pid.Id,
                                                                                          ReceivedBy = pid.ReceivedBy,
                                                                                          ReceivedDate = pid.ReceivedDate,
                                                                                          ItemCodeId = pid.ItemCodeId,
                                                                                          ReceivedByName = us.FirstName + " " + us.LastName,
                                                                                      }).ToList();
                decimal qty = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderId && p.ItemCodeId == itemCodeId).Select(p => p.Qty).FirstOrDefault();
                var count = qty - purchaseOrderItemList.Count;
                Common.DBModels.User user = db.Users.Where(p => p.ID == userId).FirstOrDefault();
                if (qty > purchaseOrderItemList.Count)
                {
                    for (int i = 0; i < count; i++)
                    {
                        PurchaseItemDetailReceivedQtyViewModel purchaseItemDetailReceivedQtyViewModel = new PurchaseItemDetailReceivedQtyViewModel();
                        purchaseItemDetailReceivedQtyViewModel.PurchaseOrderId = purchaseOrderId;
                        purchaseItemDetailReceivedQtyViewModel.ItemCodeId = itemCodeId;
                        purchaseItemDetailReceivedQtyViewModel.ReceivedByName = user.FirstName + " " + user.LastName;
                        purchaseOrderItemList.Add(purchaseItemDetailReceivedQtyViewModel);
                    }
                }
                response.Data = purchaseOrderItemList;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetItemDetailRemainingQty - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetBilledOutItemListByPOId(Guid purchaseOrderId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                List<PurchaseOrderBilledOutItemListViewModel> model = new List<PurchaseOrderBilledOutItemListViewModel>();
                db.LoadStoredProc("dbo.SP_Datatable_BilledOutItemListByPO")
                    .WithSqlParam("purchaseOrderId", purchaseOrderId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<PurchaseOrderBilledOutItemListViewModel>().ToList();
                   });

                response.Data = model;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetBilledOutItemListByPOId - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetPurchaseOrderBillableListByBatchId(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();

                POBatchInvoicesListViewModelData poBatchInvoicesListViewModelData = new POBatchInvoicesListViewModelData();
                SaveDoc doc = new SaveDoc();

                IQueryable<POBatchInvoiceListViewModel> purchaseOrderListViewModel = (from poi in db.PurchaseOrderInvoices
                                                                                      join bim in db.BatchInvoiceMappping on poi.InvoiceId equals bim.InvoiceId
                                                                                      join vm in db.VendorMaster on poi.VendorId equals vm.Id
                                                                                      where bim.BatchId == searchRequest.BatchId && poi.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                                                                                      select new POBatchInvoiceListViewModel()
                                                                                      {
                                                                                          InvoiceId = poi.InvoiceId,
                                                                                          InvoiceNo = poi.InvoiceNo,
                                                                                          PONo = poi.PurchaseOrderNo,
                                                                                          PurchaseId = poi.PurchaseOrderId.Value,
                                                                                          InvoiceDate = poi.InvoiceDate,
                                                                                          DueDate = poi.DueDate,
                                                                                          InvoiceAmount = poi.GrandTotal,
                                                                                          VendorName = vm.VendorName,
                                                                                          InvoiceFullPath = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(poi.FileName, ImageTypeEnum.VendorPOInvoice),
                                                                                          InvoiceApprovedStatus = poi.ApprovedStatus,
                                                                                          InvoiceApprovedBy = poi.ApprovedBy,
                                                                                          InvoiceRejectReason = poi.RejectReason
                                                                                      });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    purchaseOrderListViewModel = purchaseOrderListViewModel.Where(e => e.InvoiceNo.ToLower().Contains(searchTextLower) || (e.VendorName != null && e.VendorName.ToLower().Contains(searchTextLower)) || (e.PONo != null && e.PONo.ToLower().Contains(searchTextLower)));
                }

                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplyFiltering(searchRequest.request.Filters);
                poBatchInvoicesListViewModelData.Total = purchaseOrderListViewModel.Count();
                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplySorting(searchRequest.request.Sorts);
                purchaseOrderListViewModel = purchaseOrderListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                poBatchInvoicesListViewModelData.Data = purchaseOrderListViewModel.ToList();
                response.Data = poBatchInvoicesListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPurchaseOrderBillableListByBatchId - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetBatchInvoiceByBatchId(Guid batchId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();

                //POBatchInvoiceListViewModel poBatchInvoicesListViewModelData = new POBatchInvoiceListViewModel();
                POBatchInvoicesListViewModelData poBatchInvoicesListViewModelData = new POBatchInvoicesListViewModelData();

                SaveDoc doc = new SaveDoc();

                poBatchInvoicesListViewModelData.Data = (from poi in db.PurchaseOrderInvoices
                                                         join bim in db.BatchInvoiceMappping on poi.InvoiceId equals bim.InvoiceId
                                                         join vm in db.VendorMaster on poi.VendorId equals vm.Id
                                                         where bim.BatchId == batchId && poi.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                                                         select new POBatchInvoiceListViewModel()
                                                         {
                                                             InvoiceId = poi.InvoiceId,
                                                             InvoiceNo = poi.InvoiceNo,
                                                             InvoiceDate = poi.InvoiceDate,
                                                             DueDate = poi.DueDate,
                                                             InvoiceAmount = poi.GrandTotal,
                                                             VendorName = vm.VendorName,
                                                             InvoiceFullPath = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(poi.FileName, ImageTypeEnum.VendorPOInvoice),
                                                             InvoiceApprovedStatus = poi.ApprovedStatus,
                                                             InvoiceApprovedBy = poi.ApprovedBy,
                                                             InvoiceRejectReason = poi.RejectReason
                                                         }).ToList();

                //List<PurchaseOrderInvoiceCommentsViewModel> poic = new List<PurchaseOrderInvoiceCommentsViewModel>();

                //foreach (var item in poBatchInvoicesListViewModelData.Data)
                //{
                //    var cmtlist = (from p in db.PurchaseOrderInvoiceComments
                //                   where p.InvoiceId == item.InvoiceId
                //                   select new PurchaseOrderInvoiceCommentsViewModel
                //                   {
                //                       Id = p.Id,
                //                       InvoiceId = p.InvoiceId,
                //                       CommentDate = p.CommentDate,
                //                       CommentedBy = p.CommentedBy,
                //                       Comments = p.Comments,
                //                       IsCommentFromAdminPanel = p.IsCommentFromAdminPanel,
                //                   }).ToList();
                //    poic.AddRange(cmtlist);
                //}

                //poBatchInvoicesListViewModelData.InvocieCommentsList = poic;
                response.Data = poBatchInvoicesListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPurchaseOrderBillableListByBatchId - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetVendorPurchaseOrderDetail(Guid purchaseOrderId, Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string invoiceNo = "";
                string invoiceApprovedStatusText = "";
                decimal invoiceAmount = 0;
                string invoiceRejectReason = "";
                string invoiceApprovedBy = "";
                int invoiceApprovedStatus = 0;
                Guid InvoiceIdVar = Guid.Empty;
                if (invoiceId != Guid.Empty)
                {
                    PurchaseOrderInvoice purchaseOrderInvoice = db.PurchaseOrderInvoice.FirstOrDefault(p => p.InvoiceId == invoiceId);
                    if (purchaseOrderInvoice != null)
                    {
                        InvoiceIdVar = purchaseOrderInvoice.InvoiceId;
                        invoiceNo = purchaseOrderInvoice.InvoiceNo;
                        invoiceAmount = purchaseOrderInvoice.InvoiceAmount;
                        invoiceApprovedStatusText = purchaseOrderInvoice.ApprovedStatus == (int)ApprovedStatusEnum.Pending ? CommonString.Pending :
                                                purchaseOrderInvoice.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved :
                                                purchaseOrderInvoice.ApprovedStatus == (int)ApprovedStatusEnum.Rejected ? CommonString.Rejected :
                                                "";
                        invoiceApprovedBy = purchaseOrderInvoice.ApprovedBy;
                        invoiceRejectReason = purchaseOrderInvoice.RejectReason;
                        invoiceApprovedStatus = purchaseOrderInvoice.ApprovedStatus;
                    }
                }
                VendorPODetailViewModel vendorPODetailViewModel = (from po in db.PurchaseOrder
                                                                   join usr in db.Users on po.CreatedBy equals usr.CreatedBy
                                                                   join a in db.EquipmentPaymentMethod on po.PaymentMethodId equals a.EquipmentPaymentId into aa
                                                                   from epm in aa.DefaultIfEmpty()
                                                                   join b in db.LeaseLocation on po.LeaseLocationId equals b.LeaseLocationId into bb
                                                                   from ll in bb.DefaultIfEmpty()
                                                                   join c in db.BranchLocation on po.BranchLocationId equals c.BranchId into cc
                                                                   from bl in cc.DefaultIfEmpty()
                                                                   where po.PurchaseOrderId == purchaseOrderId
                                                                   select new VendorPODetailViewModel()
                                                                   {
                                                                       PurchaseOrderId = po.PurchaseOrderId,
                                                                       PurchaseOrderNo = po.PurchaseOrderNo,
                                                                       RequestDate = po.RequestDate,
                                                                       RequestName = usr.FirstName + ' ' + usr.LastName,
                                                                       PaymentMethodName = epm.PaymentMethodName,
                                                                       LeaseLocationName = ll.LeaseLocationName,
                                                                       BranchLocationName = bl.BranchLocationName,
                                                                       InvoiceNo = invoiceNo,
                                                                       InvoiceAmount = invoiceAmount,
                                                                       InvoiceApprovedStatusText = invoiceApprovedStatusText,
                                                                       InvoiceApprovedBy = invoiceApprovedBy,
                                                                       InvoiceRejectReason = invoiceRejectReason,
                                                                       InvoiceId = InvoiceIdVar,
                                                                       Note = po.Description,
                                                                       SubTotal = po.SubTotal,
                                                                       GrandTotal = po.GrandTotal,
                                                                       InvoiceApprovedStatus = invoiceApprovedStatus
                                                                   }).FirstOrDefault();
                if (vendorPODetailViewModel != null)
                {
                    vendorPODetailViewModel.VendorPOItemsDetailsViewModels = (from podtl in db.PurchaseOrderDetail
                                                                              join ic in db.ItemCode on podtl.ItemCodeId equals ic.ItemCodeId
                                                                              where podtl.PurchaseOrderId == vendorPODetailViewModel.PurchaseOrderId
                                                                              select new VendorPOItemsDetailsViewModel()
                                                                              {
                                                                                  ItemDescription = ic.ItemDescription,
                                                                                  Qty = podtl.Qty,
                                                                                  UnitPrice = podtl.UnitPrice,
                                                                                  Total = podtl.Total
                                                                              }).ToList();
                    vendorPODetailViewModel.PurchaseOrderTaxDetailRequests = (from potd in db.PurchaseOrderTaxDetail
                                                                              join tm in db.TaxMaster on potd.TaxId equals tm.TaxId
                                                                              where potd.PurchaseOrderId == vendorPODetailViewModel.PurchaseOrderId
                                                                              && potd.IsUsed == true
                                                                              orderby tm.TaxName
                                                                              select new PurchaseOrderTaxDetailRequest()
                                                                              {
                                                                                  IsUsed = potd.IsUsed,
                                                                                  TaxId = potd.TaxId,
                                                                                  TaxName = tm.TaxName,
                                                                                  TaxValue = potd.TaxValue,
                                                                              }).ToList();
                    response.Data = vendorPODetailViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PuchaseOrderRepo GetVendorPurchaseOrderDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel AddPOTransfer(POTransferViewModel request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName
                                                                                ).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                if (userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Count() > 0 && userRequiredInfo.userRoles.Contains("Employee")) //Check that the Current User have Employee Role
                {
                    PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == request.PurchaseOrderId);
                    if (purchaseOrder != null && purchaseOrder.POStatus == (int)POStatusEnum.Open && purchaseOrder.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    {
                        PurchaseOrderReleaseTransferLogHistory potransferlog = db.PurchaseOrderReleaseTransferLogHistory.FirstOrDefault(x => x.PurchaseOrderId == request.PurchaseOrderId && x.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                        if (potransferlog == null)
                        {
                            #region Transfer Log 
                            PurchaseOrderReleaseTransferLogHistory purchaseOrderReleaseTransferLog = new PurchaseOrderReleaseTransferLogHistory
                            {
                                LogId = Guid.NewGuid(),
                                LogBy = currentUserId,
                                LogDate = DateTime.Now,
                                PurchaseOrderId = request.PurchaseOrderId,
                                ReleaseTransferDate = request.TransferDate,
                                ReleasedTransferredType = "Transfer",
                                RecipientId = request.EmployeeId,
                                ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                                BillingTypeId = request.BillingTypeId,
                                ProjectId = request.ProjectId
                            };
                            db.PurchaseOrderReleaseTransferLogHistory.Add(purchaseOrderReleaseTransferLog);
                            #endregion

                            purchaseOrder.TransferDate = request.TransferDate;
                            purchaseOrder.UpdatedBy = currentUserId;
                            purchaseOrder.UpdatedDate = DateTime.Now;

                            db.SaveChanges();
                            response.Message = $"PO Transfer Successfully.";
                        }
                        else
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = "PO Transfer request already exists. So can't Transfer!";
                        }
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = "PO not found or PO not in Open Status. So can't Transfer!";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = "Current User does't have Employee Role.So can't perform this action.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PuchaseOrderRepo AddPOTransfer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel ReleasePurchaseOrder(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrder purchaseOrder = db.PurchaseOrder.Where(p => p.PurchaseOrderId == purchaseOrderId).FirstOrDefault();
                if (purchaseOrder != null)
                {


                    ReleasePurchaseOrderViewModel releasePurchaseOrderViewModel = new ReleasePurchaseOrderViewModel();
                    releasePurchaseOrderViewModel.ListOfHauled = (from r in db.Hauler
                                                                  where r.Status == (int)StatusEnum.Active
                                                                  orderby r.HaulerName ascending
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = r.HaulerName,
                                                                      Value = r.Id.ToString(),
                                                                  }).ToList();

                    releasePurchaseOrderViewModel.ListOfGLCodes = (from r in db.EquipmentGLCode
                                                                   where r.Status == (int)StatusEnum.Active && r.IsReleaseOption == true
                                                                   orderby r.GLName ascending
                                                                   select new SelectListItem()
                                                                   {
                                                                       Text = r.GLCode + " - " + r.GLName,
                                                                       Value = r.EquipmentGLCodeId.ToString(),
                                                                   }).ToList();
                    releasePurchaseOrderViewModel.ListOfItems = (from r in db.PurchaseOrderDetail
                                                                 join i in db.ItemCode on r.ItemCodeId equals i.ItemCodeId
                                                                 where r.PurchaseOrderId == purchaseOrderId && i.Status == (int)StatusEnum.Active
                                                                 && r.IsRelease == false
                                                                 orderby i.ItemName ascending
                                                                 select new SelectListItem()
                                                                 {
                                                                     Text = i.ItemName,
                                                                     Value = r.PurchaseOrderDetailId.ToString(),
                                                                 }).ToList();
                    releasePurchaseOrderViewModel.PurchaseOrderId = purchaseOrderId;
                    releasePurchaseOrderViewModel.ReleaseDate = purchaseOrder.ReleaseDate;
                    releasePurchaseOrderViewModel.ReleaseGLCodeId = purchaseOrder.ReleaseGLCodeId;
                    releasePurchaseOrderViewModel.HauledById = purchaseOrder.HauledById;

                    response.Data = releasePurchaseOrderViewModel;
                }


            }
            catch (Exception ex)
            {
                _logger.LogError($"PuchaseOrderRepo ReleasePurchaseOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel ReleasePurchaseOrderSave(ReleasePurchaseOrderViewModel request, Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == request.PurchaseOrderId);
                if (purchaseOrder != null)
                {
                    purchaseOrder.ReleaseGLCodeId = request.ReleaseGLCodeId;
                    purchaseOrder.ReleaseDate = request.ReleaseDate;
                    purchaseOrder.HauledById = request.HauledById;
                    db.Entry(purchaseOrder).State = EntityState.Modified;

                    if (request.ItemListIds.Count > 0)
                    {
                        foreach (var item in request.ItemListIds)
                        {
                            PurchaseOrderDetail purchaseOrderDetail = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderDetailId == item).FirstOrDefault();
                            if (purchaseOrderDetail != null)
                            {
                                purchaseOrderDetail.IsRelease = true;
                                db.Entry(purchaseOrderDetail).State = EntityState.Modified;
                            }
                        }
                    }

                    #region PO Release Log
                    PurchaseOrderReleaseTransferLogHistory purchaseOrderReleaseTransferLog = new PurchaseOrderReleaseTransferLogHistory
                    {
                        LogBy = userId,
                        LogDate = DateTime.Now,
                        PurchaseOrderId = request.PurchaseOrderId,
                        ReleaseTransferDate = request.ReleaseDate,
                        ReleasedTransferredType = "Release",
                        GLCodeId = request.ReleaseGLCodeId,
                        HaulerId = request.HauledById,
                        LogId = Guid.NewGuid()
                    };
                    db.PurchaseOrderReleaseTransferLogHistory.Add(purchaseOrderReleaseTransferLog);
                    #endregion

                    db.SaveChanges();
                    response.Message = "PurchaseOrder Release successfully";
                }
            }
            catch (Exception)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Release PurchaseOrder {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel POReleaseLog(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ReleaseAndTransferLogViewModelData releaseAndTransferLogViewModelData = new ReleaseAndTransferLogViewModelData();
                IQueryable<ReleaseAndTransferLogViewModel> releaseAndTransferLogViewModels = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                                                                              join po in db.PurchaseOrder on pr.PurchaseOrderId equals po.PurchaseOrderId
                                                                                              join us in db.Users on pr.LogBy equals us.ID
                                                                                              join gl in db.EquipmentGLCode on pr.GLCodeId equals gl.EquipmentGLCodeId into aa
                                                                                              from gl in aa.DefaultIfEmpty()
                                                                                              join hl in db.Hauler on pr.HaulerId equals hl.Id into bb
                                                                                              from hl in bb.DefaultIfEmpty()
                                                                                              where pr.ReleasedTransferredType == "Release"
                                                                                              orderby pr.LogDate descending
                                                                                              select new ReleaseAndTransferLogViewModel()
                                                                                              {
                                                                                                  LogDate = pr.LogDate,
                                                                                                  ReleaseTransferDate = pr.ReleaseTransferDate,
                                                                                                  PoNumber = po.PurchaseOrderNo,
                                                                                                  CreatedByName = us.FirstName + " " + us.LastName,
                                                                                                  GLCode = gl.GLCode,
                                                                                                  ReleasedTransferredType = pr.ReleasedTransferredType,
                                                                                                  HaulerName = hl.HaulerName
                                                                                              });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    releaseAndTransferLogViewModels = releaseAndTransferLogViewModels.Where(e => e.PoNumber.ToLower().Contains(searchTextLower) ||
                    (e.CreatedByName != null && e.CreatedByName.ToLower().Contains(searchTextLower)) ||
                    (e.GLCode != null && e.GLCode.ToLower().Contains(searchTextLower)) ||
                    //(e.ReleasedTransferredType != null && e.ReleasedTransferredType.ToLower().Contains(searchTextLower)) ||
                    (e.HaulerName != null && e.HaulerName.ToLower().Contains(searchTextLower))
                                        );
                }
                releaseAndTransferLogViewModels = releaseAndTransferLogViewModels.ApplyFiltering(searchRequest.request.Filters);
                releaseAndTransferLogViewModelData.Total = releaseAndTransferLogViewModels.Count();
                releaseAndTransferLogViewModels = releaseAndTransferLogViewModels.ApplySorting(searchRequest.request.Sorts);
                releaseAndTransferLogViewModels = releaseAndTransferLogViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                releaseAndTransferLogViewModelData.Data = releaseAndTransferLogViewModels.ToList();
                response.Data = releaseAndTransferLogViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PuchaseOrderRepo POReleaseLog - {ex}");
                return null;
            }
        }

        public ApiResponseModel POTransferLog(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ReleaseAndTransferLogViewModelData releaseAndTransferLogViewModelData = new ReleaseAndTransferLogViewModelData();
                IQueryable<ReleaseAndTransferLogViewModel> releaseAndTransferLogViewModels = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                                                                              join po in db.PurchaseOrder on pr.PurchaseOrderId equals po.PurchaseOrderId
                                                                                              join us in db.Users on pr.LogBy equals us.ID
                                                                                              join sp in db.Users on pr.RecipientId equals sp.ID into cc
                                                                                              from sup in cc.DefaultIfEmpty()
                                                                                              where pr.ReleasedTransferredType == "Transfer"
                                                                                              orderby pr.LogDate descending
                                                                                              select new ReleaseAndTransferLogViewModel()
                                                                                              {
                                                                                                  LogDate = pr.LogDate,
                                                                                                  ReleaseTransferDate = pr.ReleaseTransferDate,
                                                                                                  PoNumber = po.PurchaseOrderNo,
                                                                                                  CreatedByName = us.FirstName + " " + us.LastName,
                                                                                                  ReleasedTransferredType = pr.ReleasedTransferredType,
                                                                                                  RecipientName = sup.FirstName + " " + sup.LastName,
                                                                                                  id = pr.LogId,
                                                                                                  ApprovedStatus = pr.ApprovedStatus,
                                                                                                  ApprovedBy = pr.ApprovedBy,
                                                                                                  RejectReason = pr.RejectReason,
                                                                                                  BillingTypeId = pr.BillingTypeId,
                                                                                                  BillingType = db.FieldTicketBilingType.Where(p => p.BilingTypeId == pr.BillingTypeId).Select(p => p.BilingTypeName).FirstOrDefault(),
                                                                                                  ProjectId = pr.ProjectId,
                                                                                                  ProjectName = db.Project.Where(p => p.ProjectId == pr.ProjectId).Select(p => p.ProjectName).FirstOrDefault()
                                                                                              }).OrderBy(s => s.LogDate);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    releaseAndTransferLogViewModels = releaseAndTransferLogViewModels.Where(e => e.PoNumber.ToLower().Contains(searchTextLower) ||
                    (e.CreatedByName != null && e.CreatedByName.ToLower().Contains(searchTextLower)) ||
                    (e.RecipientName != null && e.RecipientName.ToLower().Contains(searchTextLower)) ||
                     (e.BillingType != null && e.BillingType.ToLower().Contains(searchTextLower)) ||
                     (e.ProjectName != null && e.ProjectName.ToLower().Contains(searchTextLower))
                    );
                }
                releaseAndTransferLogViewModels = releaseAndTransferLogViewModels.ApplyFiltering(searchRequest.request.Filters);
                releaseAndTransferLogViewModelData.Total = releaseAndTransferLogViewModels.Count();
                releaseAndTransferLogViewModels = releaseAndTransferLogViewModels.ApplySorting(searchRequest.request.Sorts);
                releaseAndTransferLogViewModels = releaseAndTransferLogViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                releaseAndTransferLogViewModelData.Data = releaseAndTransferLogViewModels.ToList();
                response.Data = releaseAndTransferLogViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PuchaseOrderRepo POTransferLog - {ex}");
                return null;
            }
        }

        public ApiResponseModel ChangeApprovedStatusPOTransfer(POTransferApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == adminUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == adminUserId
                                                               select r.RoleName
                                                                                ).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                //if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //{
                #region Update PurchaseOrderAssignToMapping

                PurchaseOrderReleaseTransferLogHistory purchaseOrderReleaseTransfer = db.PurchaseOrderReleaseTransferLogHistory.FirstOrDefault(p => p.LogId == request.Id);
                if (purchaseOrderReleaseTransfer != null)
                {
                    purchaseOrderReleaseTransfer.ApprovedStatus = request.ApprovedStatus;
                    purchaseOrderReleaseTransfer.ApprovedBy = userRequiredInfo.FullName;
                    purchaseOrderReleaseTransfer.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                    db.Entry(purchaseOrderReleaseTransfer).State = EntityState.Modified;

                    //PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderReleaseTransfer.PurchaseOrderId);
                    if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    {

                        PurchaseOrderAssignToMapping deleteCurrentEmployeeFromMapping = db.PurchaseOrderAssignToMapping.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderReleaseTransfer.PurchaseOrderId && p.AssignedToId == purchaseOrderReleaseTransfer.LogBy);
                        if (deleteCurrentEmployeeFromMapping != null)
                        {
                            db.PurchaseOrderAssignToMapping.Remove(deleteCurrentEmployeeFromMapping);
                        }

                        PurchaseOrderAssignToMapping addTransferEmployeeToMapping = new PurchaseOrderAssignToMapping()
                        {
                            Id = Guid.NewGuid(),
                            PurchaseOrderId = purchaseOrderReleaseTransfer.PurchaseOrderId,
                            AssignedToId = purchaseOrderReleaseTransfer.RecipientId.HasValue ? purchaseOrderReleaseTransfer.RecipientId.Value : Guid.Empty
                        };
                        db.PurchaseOrderAssignToMapping.Add(addTransferEmployeeToMapping);

                        PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderReleaseTransfer.PurchaseOrderId);
                        if (purchaseOrder != null)
                        {
                            purchaseOrder.ProjectId = purchaseOrderReleaseTransfer.ProjectId;
                            purchaseOrder.BillingTypeId = purchaseOrderReleaseTransfer.BillingTypeId;
                            db.Entry(purchaseOrder).State = EntityState.Modified;
                        }
                    }

                    db.SaveChanges();
                    #endregion
                    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                    response.Message = $"PO Transfer status changed to {approvedStatusText} successfully.";


                    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\POTransferRequests.html";
                    string readdata = File.ReadAllText(path);
                    var body = "";
                    string replaceReason = Regex.Replace(readdata, "@POTransferRequests_Review", approvedStatusText);

                    var poData = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                  join po in db.PurchaseOrder on pr.PurchaseOrderId equals po.PurchaseOrderId
                                  join us in db.Users on pr.LogBy equals us.ID
                                  join sp in db.Users on pr.RecipientId equals sp.ID into cc
                                  from sup in cc.DefaultIfEmpty()
                                  where pr.ReleasedTransferredType == "Transfer" && pr.PurchaseOrderId == purchaseOrderReleaseTransfer.PurchaseOrderId
                                  select new ReleaseAndTransferLogViewModel()
                                  {
                                      PoNumber = po.PurchaseOrderNo,
                                      CreatedByName = us.FirstName + " " + us.LastName,
                                      ReleasedTransferredType = pr.ReleasedTransferredType,
                                      RecipientName = sup.FirstName + " " + sup.LastName,
                                  }).FirstOrDefault();

                    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                    {
                        var approved = " The Purchase Order No. <b>" + poData.PoNumber + "</b> is is transfer from <b>" + poData.CreatedByName + "</b> to <b>" + poData.RecipientName + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);
                    }
                    else
                    {
                        string rejectReason = request.RejectReason;
                        var rejected = " The Purchase Order No. <b>" + poData.PoNumber + "</b> is is transfer from <b>" + poData.CreatedByName + "</b> to <b>" + poData.RecipientName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                    }

                    string subject = "PO Transfer";
                    var review = db.EmailNoticeRecipients.Where(p => p.Action == "POTransferRequests").Select(p => p.Emails).FirstOrDefault();
                    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                    //SendEmail(review, subject, body, "Rogue Energy Service");
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }

                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the PO Transfer.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PuchaseOrderRepo ChangeApprovedStatusPOTransfer - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public ApiResponseModel DeletePurchaseOrderDetail(long PrchaseOrderDetaiId, Guid itemCodeId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.AssignAsset.Count(p => p.PurchaseOrderDetailId == PrchaseOrderDetaiId && p.ItemCodeId == itemCodeId);
                if (usedCount > 0)
                {
                    message = "POs To Asset Convert";
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Purchase Order Item because it is already used in {message}.";
                    return response;
                }
                PurchaseOrderDetail POItemDetail = db.PurchaseOrderDetail.FirstOrDefault(p => p.IsBillable == true && p.PurchaseOrderDetailId == PrchaseOrderDetaiId && p.ItemCodeId == itemCodeId);
                if (POItemDetail != null)
                {
                    PurchaseOrder po = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId);
                    if (po.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    {
                        var userRequiredInfo = (from a in db.Users
                                                where a.Status == (int)StatusEnum.Active
                                                 && a.ID == currentUserId
                                                select new UserModel
                                                {
                                                    FullName = a.FirstName + ' ' + a.LastName,
                                                    userRoles = (from ua in db.UserRoleMapping
                                                                 join r in db.Role on ua.RoleId equals r.RoleId
                                                                 where ua.UserId == currentUserId
                                                                 select r.RoleName
                                                                                  ).ToList(),
                                                }).FirstOrDefault();
                        if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                        {
                            response.Message = CommonString.NoRecordFound;
                            response.Code = (int)HttpStatusCode.NotFound;
                            return response;
                        }
                        if (!userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = $"You cannot edit this PO as it has been already approved.";
                            return response;
                        }
                    }
                    usedCount += db.JobTicketFleetDetail.Count(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId && p.FleetId == itemCodeId);
                    usedCount += db.JobTicketEquipmentsDetail.Count(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId && p.EquipmentId == itemCodeId);
                    usedCount += db.JobTicketHaulDetail.Count(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId && p.HaulId == itemCodeId);
                    usedCount += db.JobTicketServiceDetail.Count(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId && p.ServiceId == itemCodeId);
                    usedCount += db.JobTicketMaterialDetail.Count(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId && p.MaterialId == itemCodeId);
                    if (usedCount > 0)
                    {
                        message = "Job Ticket";
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not delete Purchase Order Item because it is already used in {message}.";
                        return response;
                    }
                }

                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    var POId = db.PurchaseOrderDetail.FirstOrDefault(p => p.PurchaseOrderDetailId == PrchaseOrderDetaiId).PurchaseOrderId;
                    int PoItemDetailCount = db.PurchaseOrderDetail.Count(p => p.PurchaseOrderId == POId);
                    if (PoItemDetailCount == 1)
                    {
                        PurchaseOrderDetail getPurchaseOrderDetail = db.PurchaseOrderDetail.FirstOrDefault(p => p.PurchaseOrderDetailId == PrchaseOrderDetaiId);
                        PurchaseOrder updatePurchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == getPurchaseOrderDetail.PurchaseOrderId);
                        updatePurchaseOrder.SubTotal = 0;
                        updatePurchaseOrder.GrandTotal = 0;
                        List<PurchaseOrderTaxDetail> purchaseOrderTaxDetail = db.PurchaseOrderTaxDetail.Where(p => p.PurchaseOrderId == getPurchaseOrderDetail.PurchaseOrderId).ToList();
                        if (purchaseOrderTaxDetail != null && purchaseOrderTaxDetail.Count > 0)
                        {
                            db.PurchaseOrderTaxDetail.RemoveRange(purchaseOrderTaxDetail);
                        }
                        db.PurchaseOrderDetail.Remove(getPurchaseOrderDetail);
                        db.SaveChanges();
                        response.Message = $"Purchase Order Item {CommonString.DeleteMsg}";
                    }
                    else
                    {
                        PurchaseOrderDetail purchaseOrderDetail = db.PurchaseOrderDetail.FirstOrDefault(p => p.PurchaseOrderDetailId == PrchaseOrderDetaiId);
                        if (purchaseOrderDetail != null)
                        {
                            #region Update Tax Detail & SubTotal & Grand Total 
                            PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderDetail.PurchaseOrderId);
                            if (purchaseOrder != null)
                            {
                                purchaseOrder.SubTotal = purchaseOrder.SubTotal - purchaseOrderDetail.Total;
                                decimal totalTaxAmount = 0;
                                List<ItemTaxRatesDetail> vendorTaxRates = db.ItemTaxRatesDetail.Where(p => p.VendorId == purchaseOrder.VendorId && p.ItemCodeId == itemCodeId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).ToList();
                                if (vendorTaxRates != null && vendorTaxRates.Count > 0)
                                {
                                    foreach (var tax in vendorTaxRates)
                                    {
                                        decimal taxAmount = (purchaseOrderDetail.Qty * purchaseOrderDetail.UnitPrice * tax.TaxRatePercentage) / 100;
                                        var purchaseOrderTaxDetail = db.PurchaseOrderTaxDetail.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId && p.TaxId == tax.TaxId);
                                        if (purchaseOrderTaxDetail != null)
                                        {
                                            purchaseOrderTaxDetail.TaxValue = purchaseOrderTaxDetail.TaxValue - taxAmount;
                                            if (purchaseOrderTaxDetail.TaxValue == 0)
                                                db.PurchaseOrderTaxDetail.Remove(purchaseOrderTaxDetail);
                                            if (purchaseOrderTaxDetail.IsUsed == true)
                                                totalTaxAmount += taxAmount;
                                        }
                                    }
                                }
                                purchaseOrder.GrandTotal = purchaseOrder.GrandTotal - purchaseOrderDetail.Total - totalTaxAmount;
                            }

                            #endregion

                            db.PurchaseOrderDetail.Remove(purchaseOrderDetail);

                            db.SaveChanges();
                            response.Message = $"Purchase Order Item {CommonString.DeleteMsg}";
                        }
                        else
                        {
                            response.Code = (int)HttpStatusCode.NotFound;
                            response.Message = CommonString.NoRecordFound;
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"PurchaseOrderRepo DeletePurchaseOrderDetail - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Purchase Order Item {CommonString.DeleteFailedMsg}";
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo DeletePurchaseOrderDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Purchase Order Item {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel UpdateItemDetailReceivedQty(List<POItemDetailReceivedQtyViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var purchaseorderid = Guid.Empty;

                foreach (var item in request)
                {
                    PurchaseOrderDetail purchaseOrderDetail = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderDetailId == item.PurchaseOrderDetailId).FirstOrDefault();
                    purchaseorderid = purchaseOrderDetail.PurchaseOrderId;
                    if (item.ReceivedQty <= purchaseOrderDetail.Qty)
                    {
                        purchaseOrderDetail.ReceivedQty = item.ReceivedQty;
                        db.PurchaseOrderDetail.Update(purchaseOrderDetail);
                        db.SaveChanges();
                    }
                }
                response.Message = $"Received Qty Updated successfully.";
                response.Data = purchaseorderid;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo UpdateItemDetailReceivedQty - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ReceivedQty Updated failed.";
            }
            return response;
        }

        public ApiResponseModel SavePurchaseItemDetailReceivedQty(List<PurchaseItemDetailReceivedQtyViewModel> request, Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var purchaseorderid = Guid.Empty;

                List<PurchaseItemDetailReceivedQty> purchaseItemDetailReceivedQty = db.PurchaseItemDetailReceivedQty.Where(p => p.PurchaseOrderId == request.FirstOrDefault().PurchaseOrderId).ToList();
                db.PurchaseItemDetailReceivedQty.RemoveRange(purchaseItemDetailReceivedQty);
                db.SaveChanges();
                foreach (var item in request)
                {
                    if (item.ReceivedDate != null)
                    {
                        //PurchaseItemDetailReceivedQty purchaseItemDetailReceivedQty = db.PurchaseItemDetailReceivedQty.Where(p => p.Id == item.Id).FirstOrDefault();
                        //if (purchaseItemDetailReceivedQty != null)
                        //{
                        //    //purchaseItemDetailReceivedQty.Id = item.Id;
                        //    purchaseItemDetailReceivedQty.PurchaseOrderId = item.PurchaseOrderId;
                        //    purchaseItemDetailReceivedQty.ReceivedDate = item.ReceivedDate;
                        //    purchaseItemDetailReceivedQty.ItemCodeId = item.ItemCodeId;
                        //    purchaseItemDetailReceivedQty.ReceivedBy = item.ReceivedBy;
                        //    db.PurchaseItemDetailReceivedQty.Update(purchaseItemDetailReceivedQty);
                        //}
                        //else
                        //{
                        //    purchaseItemDetailReceivedQty = new PurchaseItemDetailReceivedQty();
                        //    purchaseItemDetailReceivedQty.Id = Guid.NewGuid();
                        //    purchaseItemDetailReceivedQty.PurchaseOrderId = item.PurchaseOrderId;
                        //    purchaseItemDetailReceivedQty.ReceivedDate = item.ReceivedDate;
                        //    purchaseItemDetailReceivedQty.ItemCodeId = item.ItemCodeId;
                        //    purchaseItemDetailReceivedQty.ReceivedBy = userId;
                        //    db.PurchaseItemDetailReceivedQty.Add(purchaseItemDetailReceivedQty);
                        //}
                        PurchaseItemDetailReceivedQty purchaseItemDetailReceived = new PurchaseItemDetailReceivedQty();
                        purchaseItemDetailReceived.Id = Guid.NewGuid();
                        purchaseItemDetailReceived.PurchaseOrderId = item.PurchaseOrderId;
                        purchaseItemDetailReceived.ReceivedDate = item.ReceivedDate;
                        purchaseItemDetailReceived.ItemCodeId = item.ItemCodeId;
                        purchaseItemDetailReceived.ReceivedBy = userId;
                        db.PurchaseItemDetailReceivedQty.Add(purchaseItemDetailReceived);

                        var receivedQty = request.Where(p => p.ReceivedDate != null && item.ItemCodeId == p.ItemCodeId).Count();
                        //PurchaseOrderDetail purchaseOrderDetail = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == request.FirstOrDefault().PurchaseOrderId && p.ItemCodeId == item.ItemCodeId).FirstOrDefault();
                        PurchaseOrderDetail purchaseOrderDetail = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == item.PurchaseOrderId && p.ItemCodeId == item.ItemCodeId).FirstOrDefault();
                        if (receivedQty != purchaseOrderDetail.ReceivedQty)
                        {
                            purchaseOrderDetail.ReceivedQty = receivedQty;
                            db.PurchaseOrderDetail.Update(purchaseOrderDetail);
                            //db.SaveChanges();
                        }
                        db.SaveChanges();
                    }
                }
                response.Message = $"Received Qty Updated successfully.";
                response.Data = request.FirstOrDefault().PurchaseOrderId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo UpdateItemDetailReceivedQty - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ReceivedQty Updated failed.";
            }
            return response;
        }


        public ApiResponseModel DeleteArchivedPurchaseOrder(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == Id);
                if (purchaseOrder != null)
                {
                    purchaseOrder.Status = (int)StatusEnum.Deleted;
                    db.Entry(purchaseOrder).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Delete PurchaseOrder {CommonString.DeleteMsg}";
                    response.Data = purchaseOrder.PurchaseOrderId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo DeleteArchivedPurchaseOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DeleteArchivedPurchaseOrder {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel AllDeleteArchivedPurchaseOrder(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                foreach (var Id in ids)
                {


                    PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == Id);
                    if (purchaseOrder != null)
                    {
                        purchaseOrder.Status = (int)StatusEnum.Deleted;
                        db.Entry(purchaseOrder).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Message = $"Delete PurchaseOrder {CommonString.DeleteMsg}";
                        response.Data = purchaseOrder.PurchaseOrderId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"Delete PurchaseOrder {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo DeleteArchivedPurchaseOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AllDeleteArchivedPurchaseOrder {CommonString.DeleteFailedMsg}";
            }
            return response;
        }


        public ApiResponseModel ViewHistoryDetail(long historyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DateTime? effectDate = db.PurchaseOrderEditHistory.FirstOrDefault(p => p.EditHistoryId == historyId).EditedDate;
                HistoryDetailListViewModel historyDetailListViewModel = new HistoryDetailListViewModel();
                List<PurchaseOrder_Audit> purchaseOrder_Audit = db.PurchaseOrder_Audit.Where(p => p.UpdatedDate == effectDate).Take(2).ToList();
                if (purchaseOrder_Audit != null && purchaseOrder_Audit.Count > 0)
                {
                    PurchaseOrder_Audit oldHistory = purchaseOrder_Audit.Where(p => p.Flag == "OLD").FirstOrDefault();
                    PurchaseOrder_Audit newHistory = purchaseOrder_Audit.Where(p => p.Flag == "NEW").FirstOrDefault();

                    HistoryDetailViewModel historyDetail;
                    if (oldHistory.POName != newHistory.POName)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "PO Name";
                        historyDetail.OldValue = oldHistory.POName;
                        historyDetail.NewValue = newHistory.POName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.PrinterOverrideName != newHistory.PrinterOverrideName)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Printer Override Name";
                        historyDetail.OldValue = oldHistory.PrinterOverrideName;
                        historyDetail.NewValue = newHistory.PrinterOverrideName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.RequestDate != newHistory.RequestDate)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Request Date";
                        historyDetail.OldValue = oldHistory.RequestDate.ToString("MM/dd/yyyy");
                        historyDetail.NewValue = newHistory.RequestDate.ToString("MM/dd/yyyy");
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.PORecurringTypeId != newHistory.PORecurringTypeId)
                    {
                        string oldPORecurringTypeName = db.PORecurringType.FirstOrDefault(p => p.PORecurringTypeId == oldHistory.PORecurringTypeId)?.PORecurringTypeName;
                        string newPORecurringTypeName = db.PORecurringType.FirstOrDefault(p => p.PORecurringTypeId == newHistory.PORecurringTypeId)?.PORecurringTypeName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "PO Recurring Type";
                        historyDetail.OldValue = oldPORecurringTypeName;
                        historyDetail.NewValue = newPORecurringTypeName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.CustomerId != newHistory.CustomerId)
                    {
                        string oldCustomerName = db.Customer.FirstOrDefault(p => p.CustomerId == oldHistory.CustomerId)?.CustomerName;
                        string newCustomerName = db.Customer.FirstOrDefault(p => p.CustomerId == newHistory.CustomerId)?.CustomerName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Customer";
                        historyDetail.OldValue = oldCustomerName;
                        historyDetail.NewValue = newCustomerName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.BillingTypeId != newHistory.BillingTypeId)
                    {
                        string oldBilingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == oldHistory.BillingTypeId)?.BilingTypeName;
                        string newBilingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == newHistory.BillingTypeId)?.BilingTypeName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Billing Type";
                        historyDetail.OldValue = oldBilingTypeName;
                        historyDetail.NewValue = newBilingTypeName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                        List<string> billingTypeArray = new List<string>()
                        {
                            "bid",
                            "changeorder"
                        };
                        if (billingTypeArray.Contains(oldBilingTypeName.ToLower()) || billingTypeArray.Contains(newBilingTypeName.ToLower()))
                        {
                            string oldProjectName = db.Project.FirstOrDefault(p => p.ProjectId == oldHistory.ProjectId)?.ProjectName;
                            string newProjectName = db.Project.FirstOrDefault(p => p.ProjectId == newHistory.ProjectId)?.ProjectName;
                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "Project";
                            historyDetail.OldValue = string.IsNullOrEmpty(oldProjectName) ? "" : oldProjectName;
                            historyDetail.NewValue = string.IsNullOrEmpty(newProjectName) ? "" : newProjectName;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                        }
                    }
                    if (oldHistory.BillingTypeId == newHistory.BillingTypeId)
                    {
                        string oldBilingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == oldHistory.BillingTypeId)?.BilingTypeName;
                        string newBilingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == newHistory.BillingTypeId)?.BilingTypeName;
                        List<string> billingTypeArray = new List<string>()
                        {
                            "bid",
                            "changeorder"
                        };
                        if (billingTypeArray.Contains(oldBilingTypeName.ToLower()) || billingTypeArray.Contains(newBilingTypeName.ToLower()))
                        {
                            string oldProjectName = db.Project.FirstOrDefault(p => p.ProjectId == oldHistory.ProjectId)?.ProjectName;
                            string newProjectName = db.Project.FirstOrDefault(p => p.ProjectId == newHistory.ProjectId)?.ProjectName;
                            if (oldProjectName != newProjectName)
                            {
                                historyDetail = new HistoryDetailViewModel();
                                historyDetail.ColumnName = "Project";
                                historyDetail.OldValue = string.IsNullOrEmpty(oldProjectName) ? "" : oldProjectName;
                                historyDetail.NewValue = string.IsNullOrEmpty(newProjectName) ? "" : newProjectName;
                                historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                            }
                        }
                    }

                    if (oldHistory.CustomerForemanId != newHistory.CustomerForemanId)
                    {
                        CustomerForeman oldCustomerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == oldHistory.CustomerForemanId);
                        CustomerForeman newCustomerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == newHistory.CustomerForemanId);
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Customer Representative";
                        historyDetail.OldValue = oldCustomerForeman.FirstName + ' ' + oldCustomerForeman.LastName;
                        historyDetail.NewValue = newCustomerForeman.FirstName + ' ' + newCustomerForeman.LastName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }

                    if (oldHistory.VendorId != newHistory.VendorId)
                    {
                        string oldVendorName = db.VendorMaster.FirstOrDefault(p => p.Id == oldHistory.VendorId)?.VendorName;
                        string newVendorName = db.VendorMaster.FirstOrDefault(p => p.Id == newHistory.VendorId)?.VendorName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Vendor";
                        historyDetail.OldValue = oldVendorName;
                        historyDetail.NewValue = newVendorName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.PaymentMethodId != newHistory.PaymentMethodId)
                    {
                        string oldPaymentMethodName = db.EquipmentPaymentMethod.FirstOrDefault(p => p.EquipmentPaymentId == oldHistory.PaymentMethodId)?.PaymentMethodName;
                        string newPaymentMethodName = db.EquipmentPaymentMethod.FirstOrDefault(p => p.EquipmentPaymentId == newHistory.PaymentMethodId)?.PaymentMethodName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Payment Method";
                        historyDetail.OldValue = oldPaymentMethodName;
                        historyDetail.NewValue = newPaymentMethodName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.LeaseLocationId != newHistory.LeaseLocationId)
                    {
                        string oldLeaseLocationName = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == oldHistory.LeaseLocationId)?.LeaseLocationName;
                        string newLeaseLocationName = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == newHistory.LeaseLocationId)?.LeaseLocationName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Lease Location";
                        historyDetail.OldValue = oldLeaseLocationName;
                        historyDetail.NewValue = newLeaseLocationName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.BranchLocationId != newHistory.BranchLocationId)
                    {
                        string oldBranchLocationName = db.BranchLocation.FirstOrDefault(p => p.BranchId == oldHistory.BranchLocationId)?.BranchLocationName;
                        string newBranchLocationName = db.BranchLocation.FirstOrDefault(p => p.BranchId == newHistory.BranchLocationId)?.BranchLocationName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Branch Location";
                        historyDetail.OldValue = oldBranchLocationName;
                        historyDetail.NewValue = newBranchLocationName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.Description != newHistory.Description)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Description / Note";
                        historyDetail.OldValue = oldHistory.Description;
                        historyDetail.NewValue = newHistory.Description;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.SubTotal != newHistory.SubTotal)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Sub Total";
                        historyDetail.OldValue = oldHistory.SubTotal.ToString("N2");
                        historyDetail.NewValue = newHistory.SubTotal.ToString("N2");
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.GrandTotal != newHistory.GrandTotal)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Grand Total";
                        historyDetail.OldValue = oldHistory.GrandTotal.ToString("N2");
                        historyDetail.NewValue = newHistory.GrandTotal.ToString("N2");
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                }

                List<PurchaseOrderDocuments_Audit> auditPurchaseOrderDocumentsList = new List<PurchaseOrderDocuments_Audit>();
                List<PurchaseOrderDetail_Audit> auditPurchaseOrderDetailList = new List<PurchaseOrderDetail_Audit>();
                List<PurchaseOrderTaxDetail_Audit> auditPOTaxDetailList = new List<PurchaseOrderTaxDetail_Audit>();
                List<PurchaseOrderAssignToMapping_Audit> auditPOAssignTOList = new List<PurchaseOrderAssignToMapping_Audit>();
                db.LoadStoredProc("dbo.SP_PurchaseOrderHistoryDetail")
                    .WithSqlParam("@historyId", historyId)
                   .ExecuteStoredProc((handler) =>
                   {
                       auditPurchaseOrderDocumentsList = handler.ReadToList<PurchaseOrderDocuments_Audit>().ToList();
                       handler.NextResult();
                       auditPurchaseOrderDetailList = handler.ReadToList<PurchaseOrderDetail_Audit>().ToList();
                       handler.NextResult();
                       auditPOTaxDetailList = handler.ReadToList<PurchaseOrderTaxDetail_Audit>().ToList();
                       handler.NextResult();
                       auditPOAssignTOList = handler.ReadToList<PurchaseOrderAssignToMapping_Audit>().ToList();
                   });

                if (auditPOAssignTOList != null && auditPOAssignTOList.Count > 0)
                {
                    var auditPOAssignToGroupList = from element in auditPOAssignTOList
                                                   group element by element.AssignedToId
                                                       into groups
                                                   select groups.OrderByDescending(p => p.UpdatedDate).ToList();
                    string oldAssignToValue = "", newAssignToValue = "";
                    foreach (var item in auditPOAssignToGroupList)
                    {
                        PurchaseOrderAssignToMapping_Audit newPOAssignToHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
                        PurchaseOrderAssignToMapping_Audit oldPOAssignToHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
                        if (oldPOAssignToHistory == null && newPOAssignToHistory != null)
                        {
                            Rogue.Common.DBModels.Employee newEmployee = db.Employee.FirstOrDefault(p => p.ID == newPOAssignToHistory.AssignedToId);
                            newAssignToValue += newEmployee.FirstName + ' ' + newEmployee.LastName + ",";
                        }
                        else if (oldPOAssignToHistory != null && newPOAssignToHistory == null)
                        {
                            Rogue.Common.DBModels.Employee oldEmployee = db.Employee.FirstOrDefault(p => p.ID == oldPOAssignToHistory.AssignedToId);
                            oldAssignToValue += oldEmployee.FirstName + ' ' + oldEmployee.LastName + ",";
                        }
                        else if (oldPOAssignToHistory != null && newPOAssignToHistory != null)
                        {
                            Rogue.Common.DBModels.Employee newEmployee = db.Employee.FirstOrDefault(p => p.ID == newPOAssignToHistory.AssignedToId);
                            Rogue.Common.DBModels.Employee oldEmployee = db.Employee.FirstOrDefault(p => p.ID == oldPOAssignToHistory.AssignedToId);
                            newAssignToValue += newEmployee.FirstName + ' ' + newEmployee.LastName + ",";
                            oldAssignToValue += oldEmployee.FirstName + ' ' + oldEmployee.LastName + ",";
                        }
                    }
                    if (oldAssignToValue != newAssignToValue)
                    {
                        HistoryDetailViewModel historyDetailAssignTo = new HistoryDetailViewModel();
                        historyDetailAssignTo.ColumnName = "Assigned to <img src='/images/modified.png' class='img-fluid' style='height: 21px;'>";
                        newAssignToValue = newAssignToValue.Remove(newAssignToValue.Length - 1, 1);
                        historyDetailAssignTo.NewValue = newAssignToValue;
                        oldAssignToValue = oldAssignToValue.Remove(oldAssignToValue.Length - 1, 1);
                        historyDetailAssignTo.OldValue = oldAssignToValue;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetailAssignTo);
                    }
                }

                if (auditPurchaseOrderDocumentsList != null && auditPurchaseOrderDocumentsList.Count > 0)
                {
                    List<PurchaseOrderDocuments_Audit> newPurchaseOrderDocumentsHistory = auditPurchaseOrderDocumentsList.Where(p => p.Flag == "NEW").ToList();
                    HistoryDetailViewModel historyDetailPODOcs;
                    foreach (var item in newPurchaseOrderDocumentsHistory)
                    {
                        string newFileName = db.PurchaseOrderDocuments_Audit.FirstOrDefault(p => p.DocumentId == item.DocumentId)?.FileName;
                        historyDetailPODOcs = new HistoryDetailViewModel();
                        historyDetailPODOcs.ColumnName = "Purchase Order Documents <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
                        historyDetailPODOcs.OldValue = string.Empty;
                        historyDetailPODOcs.NewValue = "File Name: " + newFileName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetailPODOcs);
                    }
                    List<PurchaseOrderDocuments_Audit> oldPurchaseOrderDocumentsHistory = auditPurchaseOrderDocumentsList.Where(p => p.Flag == "OLD").ToList();
                    foreach (var item in oldPurchaseOrderDocumentsHistory)
                    {
                        string oldFileName = db.PurchaseOrderDocuments_Audit.FirstOrDefault(p => p.DocumentId == item.DocumentId)?.FileName;
                        historyDetailPODOcs = new HistoryDetailViewModel();
                        historyDetailPODOcs.ColumnName = "Purchase Order Documents <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
                        historyDetailPODOcs.OldValue = "File Name: " + oldFileName;
                        historyDetailPODOcs.NewValue = string.Empty;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetailPODOcs);
                    }

                }

                if (auditPurchaseOrderDetailList != null && auditPurchaseOrderDetailList.Count > 0)
                {
                    var auditPurchaseOrderDetailGroupList = from element in auditPurchaseOrderDetailList
                                                            group element by element.AuditId
                                                       into groups
                                                            select groups.OrderByDescending(p => p.UpdatedDate).ToList();
                    foreach (var item in auditPurchaseOrderDetailGroupList)
                    {
                        PurchaseOrderDetail_Audit newPODetailHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
                        PurchaseOrderDetail_Audit oldPODetailHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
                        HistoryDetailViewModel historyDetailPriceCostInfo;
                        if (oldPODetailHistory == null && newPODetailHistory != null)
                        {
                            ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newPODetailHistory.ItemCodeId);
                            string newBillable = newPODetailHistory.IsBillable == true ? "Yes" : "No";
                            string newAssets = newPODetailHistory.IsRogueAsset == true ? "Yes" : "No";
                            string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
                                                       where uomcv.Id == newPODetailHistory.UOMforCustomerAndVendorId
                                                       select uomcv.UnitOfMeasureName).FirstOrDefault();
                            historyDetailPriceCostInfo = new HistoryDetailViewModel();
                            historyDetailPriceCostInfo.ColumnName = "Item Details <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
                            historyDetailPriceCostInfo.OldValue = string.Empty;
                            historyDetailPriceCostInfo.NewValue = "Item Description: " + newItemCode.ItemDescription + " | " + "Billable: " + newBillable + " | " + "Assets: " + newAssets + " | " + "Unit Of Measure:" + newUnitOfMeasure + " | " + "Quantity:" + newPODetailHistory.Qty + " | " + "GL Code:" + newPODetailHistory.GLCode + " | " + "Received Quantity:" + newPODetailHistory.ReceivedQty + " | " + "Unit Price ($):" + newPODetailHistory.UnitPrice + " | " + "Total ($):" + newPODetailHistory.Total;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetailPriceCostInfo);
                        }
                        else if (oldPODetailHistory != null && newPODetailHistory == null)
                        {
                            ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldPODetailHistory.ItemCodeId);
                            string oldBillable = oldPODetailHistory.IsBillable == true ? "Yes" : "No";
                            string oldAssets = oldPODetailHistory.IsRogueAsset == true ? "Yes" : "No";
                            string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
                                                       where uomcv.Id == oldPODetailHistory.UOMforCustomerAndVendorId
                                                       select uomcv.UnitOfMeasureName).FirstOrDefault();
                            historyDetailPriceCostInfo = new HistoryDetailViewModel();
                            historyDetailPriceCostInfo.ColumnName = "Item Details <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
                            historyDetailPriceCostInfo.OldValue = "Item Description: " + oldItemCode.ItemDescription + " | " + "Billable: " + oldBillable + " | " + "Assets: " + oldAssets + " | " + "Unit Of Measure:" + oldUnitOfMeasure + " | " + "Quantity:" + oldPODetailHistory.Qty + " | " + "GL Code:" + oldPODetailHistory.GLCode + " | " + "Received Quantity:" + oldPODetailHistory.ReceivedQty + " | " + "Unit Price ($):" + oldPODetailHistory.UnitPrice + " | " + "Total ($):" + oldPODetailHistory.Total;
                            historyDetailPriceCostInfo.NewValue = string.Empty;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetailPriceCostInfo);
                        }
                        else if (oldPODetailHistory != null && newPODetailHistory != null)
                        {
                            ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newPODetailHistory.ItemCodeId);
                            string newBillable = newPODetailHistory.IsBillable == true ? "Yes" : "No";
                            string newAssets = newPODetailHistory.IsRogueAsset == true ? "Yes" : "No";
                            string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
                                                       where uomcv.Id == newPODetailHistory.UOMforCustomerAndVendorId
                                                       select uomcv.UnitOfMeasureName).FirstOrDefault();
                            ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldPODetailHistory.ItemCodeId);
                            string oldBillable = oldPODetailHistory.IsBillable == true ? "Yes" : "No";
                            string oldAssets = oldPODetailHistory.IsRogueAsset == true ? "Yes" : "No";
                            string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
                                                       where uomcv.Id == oldPODetailHistory.UOMforCustomerAndVendorId
                                                       select uomcv.UnitOfMeasureName).FirstOrDefault();
                            if (newItemCode.ItemDescription != oldItemCode.ItemDescription || newBillable != oldBillable || newAssets != oldAssets || newUnitOfMeasure != oldUnitOfMeasure || newPODetailHistory.Qty != oldPODetailHistory.Qty || newPODetailHistory.GLCode != oldPODetailHistory.GLCode || newPODetailHistory.ReceivedQty != oldPODetailHistory.ReceivedQty || newPODetailHistory.UnitPrice != oldPODetailHistory.UnitPrice || newPODetailHistory.Total != oldPODetailHistory.Total)
                            {
                                historyDetailPriceCostInfo = new HistoryDetailViewModel();
                                historyDetailPriceCostInfo.ColumnName = "Item Details <img src='/images/modified.png' class='img-fluid' style='height: 21px;'>";
                                historyDetailPriceCostInfo.NewValue = "Item Description: " + newItemCode.ItemDescription + " | " + "Billable: " + newBillable + " | " + "Assets: " + newAssets + " | " + "Unit Of Measure:" + newUnitOfMeasure + " | " + "Quantity:" + newPODetailHistory.Qty + " | " + "GL Code:" + newPODetailHistory.GLCode + " | " + "Received Quantity:" + newPODetailHistory.ReceivedQty + " | " + "Unit Price ($):" + newPODetailHistory.UnitPrice + " | " + "Total ($):" + newPODetailHistory.Total;
                                historyDetailPriceCostInfo.OldValue = "Item Description: " + oldItemCode.ItemDescription + " | " + "Billable: " + oldBillable + " | " + "Assets: " + oldAssets + " | " + "Unit Of Measure:" + oldUnitOfMeasure + " | " + "Quantity:" + oldPODetailHistory.Qty + " | " + "GL Code:" + oldPODetailHistory.GLCode + " | " + "Received Quantity:" + oldPODetailHistory.ReceivedQty + " | " + "Unit Price ($):" + oldPODetailHistory.UnitPrice + " | " + "Total ($):" + oldPODetailHistory.Total;
                                historyDetailListViewModel.HistoryDetails.Add(historyDetailPriceCostInfo);
                            }
                        }
                    }
                }


                if (auditPOTaxDetailList != null && auditPOTaxDetailList.Count > 0)
                {
                    var auditPOTaxDetailGroupList = from element in auditPOTaxDetailList
                                                    group element by element.AuditId
                                                       into groups
                                                    select groups.OrderByDescending(p => p.UpdatedDate).ToList();
                    foreach (var item in auditPOTaxDetailGroupList)
                    {
                        PurchaseOrderTaxDetail_Audit newPOTaxDetailHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
                        PurchaseOrderTaxDetail_Audit oldPOTaxDetailHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
                        HistoryDetailViewModel historyDetailPOTaxes;
                        if (oldPOTaxDetailHistory == null && newPOTaxDetailHistory != null)
                        {
                            string newTaxName = db.TaxMaster.FirstOrDefault(p => p.TaxId == newPOTaxDetailHistory.TaxId)?.TaxName;
                            string newIsUsed = newPOTaxDetailHistory.IsUsed == true ? "Yes" : "No";
                            historyDetailPOTaxes = new HistoryDetailViewModel();
                            historyDetailPOTaxes.ColumnName = "Tax Section <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
                            historyDetailPOTaxes.OldValue = string.Empty;
                            historyDetailPOTaxes.NewValue = "Tax Name:" + newTaxName + " | " + newPOTaxDetailHistory.TaxValue + " | " + "Is Applied:" + newIsUsed;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetailPOTaxes);
                        }
                        else if (oldPOTaxDetailHistory != null && newPOTaxDetailHistory == null)
                        {
                            string oldTaxName = db.TaxMaster.FirstOrDefault(p => p.TaxId == oldPOTaxDetailHistory.TaxId)?.TaxName;
                            string oldIsUsed = oldPOTaxDetailHistory.IsUsed == true ? "Yes" : "No";
                            historyDetailPOTaxes = new HistoryDetailViewModel();
                            historyDetailPOTaxes.ColumnName = "Tax Section <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
                            historyDetailPOTaxes.OldValue = "Tax Name: " + oldTaxName + " | " + oldPOTaxDetailHistory.TaxValue + " | " + "Is Applied:" + oldIsUsed;
                            historyDetailPOTaxes.NewValue = string.Empty;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetailPOTaxes);
                        }
                        else if (oldPOTaxDetailHistory != null && newPOTaxDetailHistory != null)
                        {
                            string newTaxName = db.TaxMaster.FirstOrDefault(p => p.TaxId == newPOTaxDetailHistory.TaxId)?.TaxName;
                            string newIsUsed = newPOTaxDetailHistory.IsUsed == true ? "Yes" : "No";
                            string oldTaxName = db.TaxMaster.FirstOrDefault(p => p.TaxId == oldPOTaxDetailHistory.TaxId)?.TaxName;
                            string oldIsUsed = oldPOTaxDetailHistory.IsUsed == true ? "Yes" : "No";
                            if (newTaxName != oldTaxName || newIsUsed != oldIsUsed || newPOTaxDetailHistory.TaxValue != oldPOTaxDetailHistory.TaxValue)
                            {
                                historyDetailPOTaxes = new HistoryDetailViewModel();
                                historyDetailPOTaxes.ColumnName = "Item Details <img src='/images/modified.png' class='img-fluid' style='height: 21px;'>";
                                historyDetailPOTaxes.OldValue = "Tax Name: " + oldTaxName + " | " + oldPOTaxDetailHistory.TaxValue + " | " + "Is Applied:" + oldIsUsed;
                                historyDetailPOTaxes.NewValue = "Tax Name:" + newTaxName + " | " + newPOTaxDetailHistory.TaxValue + " | " + "Is Applied:" + newIsUsed;
                                historyDetailListViewModel.HistoryDetails.Add(historyDetailPOTaxes);
                            }
                        }
                    }
                }

                response.Data = historyDetailListViewModel;
                response.Message = $"{CommonString.Success}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo ViewHistoryDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"View History Detail {CommonString.Failed}";
            }
            return response;
        }

        public ApiResponseModel GetInvoiceDetail(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            PurchaseOrderViewModel purchaseOrderViewModel = new PurchaseOrderViewModel();
            SaveDoc doc = new SaveDoc();
            try
            {
                PurchaseOrderInvoice purchaseOrderInvoice = db.PurchaseOrderInvoice.Where(p => p.InvoiceId == invoiceId).FirstOrDefault();
                if (purchaseOrderInvoice != null)
                {
                    purchaseOrderViewModel.PurchaseOrderId = purchaseOrderInvoice.PurchaseOrderId;
                    purchaseOrderViewModel.ApprovedStatus = purchaseOrderInvoice.ApprovedStatus;
                    purchaseOrderViewModel.ApprovedBy = purchaseOrderInvoice.ApprovedBy;
                    purchaseOrderViewModel.RejectReason = purchaseOrderInvoice.RejectReason;
                    //purchaseOrderViewModel.InvoicesLists = (from p in db.PurchaseOrderInvoice
                    //                                        join v in db.VendorMaster on p.VendorId equals v.Id
                    //                                        where p.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId
                    //                                        select new InvoicesList
                    //                                        {
                    //                                            InvoiceDate = p.CreatedDate,
                    //                                            PurchaseOrderId = p.PurchaseOrderId,
                    //                                            InvoiceId = p.InvoiceId,
                    //                                            InvoiceNo = p.InvoiceNo,
                    //                                            InvoiceAmount = p.InvoiceAmount,
                    //                                            InvoiceApprovedBy = p.ApprovedBy,
                    //                                            InvoiceApprovedStatus = p.ApprovedStatus,
                    //                                            VendorId = p.VendorId,
                    //                                            VendorName = v.VendorName,
                    //                                            InvoiceCommentsCount = db.PurchaseOrderInvoiceComments.Where(p => p.InvoiceId == p.InvoiceId).Count()
                    //                                        }).ToList();

                    purchaseOrderViewModel.InvoicesLists = (from pi in db.PurchaseOrderInvoice
                                                            join v in db.VendorMaster on pi.VendorId equals v.Id
                                                            where pi.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId
                                                            select new InvoicesList()
                                                            {
                                                                InvoiceId = pi.InvoiceId,
                                                                PurchaseOrderId = pi.PurchaseOrderId,
                                                                InvoiceNo = pi.InvoiceNo,
                                                                InvoiceAmount = pi.InvoiceAmount,
                                                                DueDate = pi.InvoiceDate,
                                                                InvoiceDate = pi.InvoiceDate,
                                                                VendorId = pi.VendorId,
                                                                VendorName = v.VendorName,
                                                                InvoiceApprovedBy = pi.ApprovedBy,
                                                                InvoiceRejectReason = pi.RejectReason,
                                                                InvoiceApprovedStatus = pi.ApprovedStatus,
                                                                InvoiceCommentsCount = db.PurchaseOrderInvoiceComments.Where(p => p.InvoiceId == pi.InvoiceId).Count()
                                                            }).ToList();
                    purchaseOrderViewModel.POInvoiceComments = (from p in db.PurchaseOrderInvoiceComments
                                                                where p.InvoiceId == invoiceId
                                                                select new PurchaseOrderInvoiceCommentsViewModel
                                                                {
                                                                    Id = p.Id,
                                                                    InvoiceId = p.InvoiceId,
                                                                    CommentDate = p.CommentDate,
                                                                    CommentedBy = p.CommentedBy,
                                                                    Comments = p.Comments,
                                                                    IsCommentFromAdminPanel = p.IsCommentFromAdminPanel,
                                                                }).ToList();
                    purchaseOrderViewModel.POInvoice = (from r in db.PurchaseOrderInvoice
                                                        where r.InvoiceId == invoiceId
                                                        select new VendorUploadedInvoiceViewModel()
                                                        {
                                                            PurchaseOrderId = r.PurchaseOrderId,
                                                            InvoiceAmount = r.InvoiceAmount,
                                                            InvoiceId = r.InvoiceId,
                                                            ImageFullPath = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(r.FileName, ImageTypeEnum.VendorPOInvoice),//_hostingEnvironment.ContentRootPath + "/"+ doc.GetImageURL(r.FileName, ImageTypeEnum.VendorPOInvoice),
                                                            ServiceDate = r.ServiceDate.HasValue ? r.ServiceDate.Value : DateTime.Now,
                                                            InvoiceNo = r.InvoiceNo,
                                                            DisplayName = r.DisplayName,
                                                            FileName = r.FileName,
                                                            ApprovedStatus = r.ApprovedStatus,
                                                            ApprovedBy = r.ApprovedBy,
                                                            RejectReason = r.RejectReason,
                                                            Description = r.Description,
                                                        }).FirstOrDefault();
                    response.Data = purchaseOrderViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetInvoiceDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetInvoiceDetail {CommonString.Failed}";
            }
            return response;
        }

        //public Tuple<bool,string> IsPODetailUsed(long PrchaseOrderDetaiId, Guid itemCodeId)
        //{
        //    int usedCount = 0;
        //    string message = "";
        //    usedCount = db.AssignAsset.Count(p => p.PurchaseOrderDetailId == PrchaseOrderDetaiId && p.ItemCodeId == itemCodeId);
        //    if (usedCount > 0)
        //    {
        //        message = "POs To Asset Convert";
        //        return Tuple.Create(true, message);
        //    }
        //    PurchaseOrderDetail POItemDetail = db.PurchaseOrderDetail.FirstOrDefault(p => p.IsBillable == true && p.PurchaseOrderDetailId == PrchaseOrderDetaiId && p.ItemCodeId == itemCodeId);
        //    if (POItemDetail != null)
        //    {
        //        usedCount += db.JobTicketFleetDetail.Count(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId && p.FleetId == itemCodeId);
        //        usedCount += db.JobTicketEquipmentsDetail.Count(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId && p.EquipmentId == itemCodeId);
        //        usedCount += db.JobTicketHaulDetail.Count(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId && p.HaulId == itemCodeId);
        //        usedCount += db.JobTicketServiceDetail.Count(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId && p.ServiceId == itemCodeId);
        //        usedCount += db.JobTicketMaterialDetail.Count(p => p.PurchaseOrderId == POItemDetail.PurchaseOrderId && p.MaterialId == itemCodeId);
        //        if (usedCount > 0)
        //        {
        //            message = "Job Ticket";
        //            return Tuple.Create(true, message);
        //        }
        //    }
        //    return Tuple.Create(false, message);
        //}

        public ApiResponseModel CreatePurchaseInvoice(Guid purchaseId, Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = (from p in db.PurchaseOrder
                                                                               join v in db.VendorMaster on p.VendorId equals v.Id into aa
                                                                               from v in aa.DefaultIfEmpty()
                                                                               where p.PurchaseOrderId == purchaseId
                                                                               select new PurchaseOrderInvoiceViewModel()
                                                                               {
                                                                                   PurchaseOrderId = p.PurchaseOrderId,
                                                                                   VendorId = p.VendorId.Value,
                                                                                   VendorName = v.VendorName,
                                                                                   PhoneNo = v.Phone1,
                                                                                   Website = v.Web,
                                                                                   Email = v.Email,
                                                                                   PaymentCycleId = v.PaymentCycleId.Value,
                                                                                   PurchaseOrderNo = p.PurchaseOrderNo,
                                                                                   BillingAddress = v.BillingAddress,
                                                                                   InvoiceDate = DateTime.Now,
                                                                                   DueDate = DateTime.Now,
                                                                                   SubTotal = p.SubTotal,
                                                                                   SalesTaxId = p.SalesTaxId,
                                                                                   TaxTotal = db.PurchaseOrderTaxDetail
                                                                                       .Where(m => m.PurchaseOrderId == p.PurchaseOrderId)
                                                                                       .Sum(m => m.TaxValue),
                                                                                   AFE = db.AFENumber
                                                                                       .Where(a => a.CustomerId == p.CustomerId
                                                                                               && a.LeaseLocationIds != null
                                                                                               && a.LeaseLocationIds
                                                                                                   .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                                                                   .Contains(p.LeaseLocationId.ToString()))
                                                                                       .Select(a => a.AFENumberOrAFEProperty)
                                                                                       .FirstOrDefault(),

                                                                                   LeaseLocation = db.LeaseLocation
                                                                                       .Where(a => a.LeaseLocationId == p.LeaseLocationId)
                                                                                       .Select(a => a.LeaseLocationName)
                                                                                       .FirstOrDefault(),
                                                                               }).FirstOrDefault();

                if (purchaseOrderInvoiceViewModel != null)
                {

                    //purchaseOrderInvoiceViewModel.ReceiptNo = (from r in db.PurchaseOrderReceiveItems
                    //                                           where r.Status == (int)StatusEnum.Active && r.PurchaseOrderId == r.PurchaseOrderId
                    //                                           orderby r.ReceiptNo ascending
                    //                                           select new SelectListItem()
                    //                                           {
                    //                                               Text = r.ReceiptNo,
                    //                                               Value = r.Id.ToString(),
                    //                                           }).ToList();
                    //purchaseOrderInvoiceViewModel.ListOfPaymentCycle = (from p in db.PaymentCycle
                    //                                                    where p.VendorId == purchaseOrderInvoiceViewModel.VendorId && p.Status == (int)StatusEnum.Active
                    //                                                    orderby p.PaymentCycleName ascending
                    //                                                    select new SelectListItem()
                    //                                                    {
                    //                                                        Text = p.PaymentCycleName,
                    //                                                        Value = p.PaymentCycleId.ToString(),
                    //                                                    }).ToList();

                    purchaseOrderInvoiceViewModel.ListOfPaymentCycle = (from p in db.PaymentTerms
                                                                        where p.Status == (int)StatusEnum.Active
                                                                        && !string.IsNullOrEmpty(p.billComId)
                                                                        orderby p.name ascending
                                                                        select new SelectListItem()
                                                                        {
                                                                            Text = p.name,
                                                                            Value = p.id.ToString(),
                                                                        }).ToList();


                    purchaseOrderInvoiceViewModel.ListOfSalesTax = (from st in db.SalesTax
                                                                    where st.Status == (int)StatusEnum.Active
                                                                    orderby st.SalesTaxName ascending
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = st.SalesTaxName,
                                                                        Value = st.SalesTaxId.ToString(),
                                                                    }).ToList();


                    //var lstOfrecieptUsed = db.PurchaseOrderInvoices.Where(p => p.PurchaseOrderId == purchaseId).Select(p => p.ReceiptId).ToList();

                    purchaseOrderInvoiceViewModel.ListOfReceipt = (from pr in db.PurchaseOrderReceiveItems
                                                                       //join pi in db.PurchaseOrderInvoices on pr.Id equals pi.ReceiptId into aa
                                                                       //from pi in aa.DefaultIfEmpty()
                                                                   where pr.Status == (int)StatusEnum.Active && pr.PurchaseOrderId == purchaseId && pr.InvoiceId == null
                                                                   orderby pr.ReceiptNo ascending
                                                                   select new SelectListItem()
                                                                   {
                                                                       Text = pr.ReceiptNo,
                                                                       Value = pr.Id.ToString(),
                                                                   }).ToList();

                    //purchaseOrderInvoiceViewModel.ListOfReceipt = purchaseOrderInvoiceViewModel.ListOfReceipt.Where(p => !lstOfrecieptUsed.Contains(Guid.Parse(p.Value))).ToList();

                    purchaseOrderInvoiceViewModel.ListOfSalesTax.Insert(0, new SelectListItem { Text = "+ Add New Sales Tax", Value = "-1" });
                    purchaseOrderInvoiceViewModel.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>(); //Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();

                    purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels = (from pd in db.PurchaseOrderDetail
                                                                                          join i in db.ItemCode on pd.ItemCodeId equals i.ItemCodeId into aa
                                                                                          from i in aa.DefaultIfEmpty()
                                                                                          join uomcv in db.UOMforCustomerAndVendor on pd.UOMforCustomerAndVendorId equals uomcv.Id into cc
                                                                                          from uomcv in cc.DefaultIfEmpty()
                                                                                          join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                                                                          from uomt in bb.DefaultIfEmpty()
                                                                                          where pd.PurchaseOrderId == purchaseOrderInvoiceViewModel.PurchaseOrderId
                                                                                          select new PurchaseOrderInvoiceDetailViewModel()
                                                                                          {
                                                                                              ItemCodeId = pd.ItemCodeId.Value,
                                                                                              ItemCodeName = i.ItemCodeName,
                                                                                              ItemCode = i.ItemCodeName,
                                                                                              PurchaseOrderDetailId = pd.PurchaseOrderDetailId,
                                                                                              Quantity = pd.Qty,
                                                                                              UnitPrice = pd.UnitPrice,
                                                                                              Total = pd.Total,
                                                                                              ServiceEndDate = null,
                                                                                              ServiceStartDate = null,
                                                                                              Tax = pd.IsTaxApply ? (pd.Total * db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == pd.ItemCodeId && p.VendorId == purchaseOrderInvoiceViewModel.VendorId).Sum(p => p.TaxRatePercentage)) / 100 : 0,
                                                                                              UOMforCustomerAndVendorId = pd.UOMforCustomerAndVendorId,
                                                                                              UOMName = uomcv.UnitOfMeasureName,
                                                                                              PurchaseItemDetailQtyViewModel = (from pid in db.PurchaseInvoiceItemDetailQty
                                                                                                                                join us in db.Users on pid.ReceivedBy equals us.ID
                                                                                                                                where pid.PurchaseOrderId == purchaseOrderInvoiceViewModel.PurchaseOrderId && pid.ItemCodeId == i.ItemCodeId
                                                                                                                                orderby pid.ServiceStartDate ascending
                                                                                                                                select new PurchaseItemDetailQtyViewModel()
                                                                                                                                {
                                                                                                                                    PurchaseOrderId = purchaseOrderInvoiceViewModel.PurchaseOrderId,
                                                                                                                                    Id = pid.Id,
                                                                                                                                    ReceivedBy = pid.ReceivedBy,
                                                                                                                                    ServiceStartDate = pid.ServiceStartDate,
                                                                                                                                    ServiceEndDate = pid.ServiceEndDate,
                                                                                                                                    ReceivedDate = pid.ReceivedDate,
                                                                                                                                    ItemCodeId = pid.ItemCodeId,
                                                                                                                                    ReceivedByName = us.FirstName + " " + us.LastName,
                                                                                                                                }).ToList()
                                                                                          }).ToList();

                    foreach (var recieveQty in purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels)
                    {
                        if (recieveQty.PurchaseItemDetailQtyViewModel == null || recieveQty.PurchaseItemDetailQtyViewModel.Count == 0)
                        {
                            recieveQty.PurchaseItemDetailQtyViewModel = (from pid in db.PurchaseItemDetailReceivedQty
                                                                         join us in db.Users on pid.ReceivedBy equals us.ID
                                                                         where pid.PurchaseOrderId == purchaseOrderInvoiceViewModel.PurchaseOrderId && pid.ItemCodeId == recieveQty.ItemCodeId
                                                                         orderby pid.ReceivedDate ascending
                                                                         select new PurchaseItemDetailQtyViewModel()
                                                                         {
                                                                             PurchaseOrderId = purchaseOrderInvoiceViewModel.PurchaseOrderId,
                                                                             Id = pid.Id,
                                                                             ServiceStartDate = pid.ReceivedDate,
                                                                             ReceivedBy = pid.ReceivedBy,
                                                                             ReceivedDate = pid.ReceivedDate,
                                                                             ItemCodeId = pid.ItemCodeId,
                                                                             ReceivedByName = us.FirstName + " " + us.LastName,
                                                                         }).ToList();
                        }
                    }

                    if (purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels != null && purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels.Count > 0)
                    {
                        var customerList = (from c in db.Customer
                                            where c.Status == (int)StatusEnum.Active
                                            && !string.IsNullOrEmpty(c.BillComId)
                                            orderby c.CustomerName ascending
                                            select new SelectListItem()
                                            {
                                                Text = c.CustomerName,
                                                Value = c.CustomerId.ToString(),
                                            }).ToList();
                        var branchLocationList = (from bl in db.BranchLocation
                                                  where bl.Status == (int)StatusEnum.Active
                                                  && !string.IsNullOrEmpty(bl.BillComId)
                                                  orderby bl.BranchLocationName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = bl.BranchLocationName,
                                                      Value = bl.BranchId.ToString(),
                                                  }).ToList();
                        var itemClassList = (from ic in db.ItemClass
                                             where ic.Status == (int)StatusEnum.Active
                                             && !string.IsNullOrEmpty(ic.BillComId)
                                             orderby ic.ItemClassName ascending
                                             select new SelectListItem()
                                             {
                                                 Text = ic.ItemClassName,
                                                 Value = ic.ItemClassId.ToString(),
                                             }).ToList();
                        purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfLocation = branchLocationList);
                        purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfCustomer = customerList);
                        purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfItemClass = itemClassList);
                    }

                    int page = 1;
                    int pageSize = 25;
                    var items = db.ItemCode.Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false));

                    var ListOfItemDescription = items.OrderBy(dt => dt.ItemCodeName)
                                                       .Skip((page - 1) * pageSize)
                                                       .Take(pageSize)
                                                       .Select(dt => new ItemCodeSelectListData
                                                       {
                                                           id = dt.ItemCodeId.ToString(), // Convert GUID to string
                                                           text = dt.ItemCodeName,
                                                           ItemName = dt.ItemName
                                                       }).ToList();

                    purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfItemDescription = ListOfItemDescription);

                    var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
                    if (vendorId != null)
                    {
                        ////var ListOfItemDescription = (from ic in db.ItemCode
                        ////                             join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                        ////                             where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                        ////                             && pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                        ////                             && ic.Status == (int)StatusEnum.Active
                        ////                             && pci.VendorId == vendorId
                        ////                             select new SelectListItem()
                        ////                             {
                        ////                                 Text = ic.ItemDescription,
                        ////                                 Value = ic.ItemCodeId.ToString(),
                        ////                             }).Distinct().ToList();

                        var ListOfUOMVendor = (from uomcv in db.UOMforCustomerAndVendor
                                               join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                               from uomt in bb.DefaultIfEmpty()
                                               where uomcv.Status == (int)StatusEnum.Active
                                              && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                              && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                              && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                               orderby uomcv.CreatedDate
                                               select new SelectListItem()
                                               {
                                                   Text = uomcv.UnitOfMeasureName,
                                                   Value = uomcv.Id.ToString(),
                                               }).ToList();
                        if (purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels != null && purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels.Count > 0)
                        {
                            ////purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfItemDescription = ListOfItemDescription);
                            purchaseOrderInvoiceViewModel.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfUOMVendor = ListOfUOMVendor);
                        }
                    }


                }
                response.Data = purchaseOrderInvoiceViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo CreatePurchaseInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetInvoiceDetail {CommonString.Failed}";
            }
            return response;
        }

        public ApiResponseModel PurchaseOrderInvoiceSave(PurchaseOrderInvoiceViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            using IDbContextTransaction transaction = db.Database.BeginTransaction();
            try
            {
                SaveDoc doc = new SaveDoc();
                PurchaseOrderInvoices invoice;
                if (request.InvoiceId != Guid.Empty)//Update
                {
                    var purchaseOrderItem = db.PurchaseOrderReceiveItems.FirstOrDefault(p => p.Id == request.ReceiptId);
                    if (purchaseOrderItem != null)
                    {
                        purchaseOrderItem.InvoiceId = request.InvoiceId;
                        db.PurchaseOrderReceiveItems.Update(purchaseOrderItem);
                    }
                    else
                    {
                        purchaseOrderItem = db.PurchaseOrderReceiveItems.FirstOrDefault(p => p.InvoiceId == request.InvoiceId);
                        if (purchaseOrderItem != null)
                        {
                            purchaseOrderItem.InvoiceId = null;
                            db.PurchaseOrderReceiveItems.Update(purchaseOrderItem);
                        }
                    }

                    string savedImageName = string.Empty;
                    invoice = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == request.InvoiceId);
                    var ItemdetailQty = db.PurchaseInvoiceItemDetailQty.Where(p => p.InvoiceId == request.InvoiceId).ToList();
                    if (ItemdetailQty != null && ItemdetailQty.Count > 0)
                    {
                        db.PurchaseInvoiceItemDetailQty.RemoveRange(ItemdetailQty);
                    }
                    var poRecuring = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == request.PurchaseOrderId).PORecurringTypeId;
                    if (poRecuring == 1)
                    {
                        doc.DeleteImage(invoice.FileName, ImageTypeEnum.VendorPOInvoice, _hostingEnvironment);

                        //if (request.Invoice != null && request.Invoice.Length > 0)
                        if (request.InvoiceFile != null && request.InvoiceFile.Length != 0)
                        {
                            byte[] invoicefileBytes;
                            using (var memoryStream = new MemoryStream())
                            {
                                request.InvoiceFile.CopyTo(memoryStream); // Copy file data to memory stream
                                invoicefileBytes = memoryStream.ToArray(); // Convert memory stream to byte array
                            }
                            if (invoicefileBytes != null && invoicefileBytes.Length > 0)
                            {
                                MemoryStream ms = new MemoryStream();
                                //  string base64 = Convert.ToBase64String(request.Invoice);
                                string base64 = Convert.ToBase64String(invoicefileBytes);
                                ms.Dispose();

                                #region Save New Image
                                string name = Guid.NewGuid().ToString();
                                savedImageName = doc.SaveImage(base64, ImageTypeEnum.VendorPOInvoice, name, _hostingEnvironment, ImageSendType.Base64);
                                #endregion
                            }
                        }

                    }
                    invoice.UpdatedBy = request.UpdatedBy;
                    invoice.UpdatedDate = request.UpdatedDate.Value;
                    invoice.FileName = savedImageName;
                    db.Entry(invoice).State = EntityState.Modified;

                    #region Save & Update PurchaseOrderDetail


                    List<PurchaseInvoiceItemDetailQty> purchaseInvoiceItemDetailQties = new List<PurchaseInvoiceItemDetailQty>();

                    #region Delete Old deleted records in PurchaseOrderReceiveItemsDetail
                    List<PurchaseOrderInvoiceDetail> oldPurchaseOrderInvoiceDetail = db.PurchaseOrderInvoiceDetail.Where(p => p.InvoiceId == request.InvoiceId).ToList();
                    List<Guid> newPORecDetailIds = request.PurchaseOrderInvoiceDetailViewModels.Select(p => p.InvoiceDetailId).ToList();
                    List<PurchaseOrderInvoiceDetail> deletePurchaseOrderInvoiceDetailList = oldPurchaseOrderInvoiceDetail.Where(p => !newPORecDetailIds.Any(u => u == p.InvoiceDetailId)).ToList();
                    if (deletePurchaseOrderInvoiceDetailList != null && deletePurchaseOrderInvoiceDetailList.Count > 0)
                    {
                        db.PurchaseOrderInvoiceDetail.RemoveRange(deletePurchaseOrderInvoiceDetailList);
                    }

                    #endregion

                    #region Update Record in PurchaseOrderReceiveItemsDetail

                    List<Guid> oldPORecDetailIds = oldPurchaseOrderInvoiceDetail.Select(p => p.InvoiceDetailId).ToList();
                    List<PurchaseOrderInvoiceDetailViewModel> updatePOReceiveItemsDetail = request.PurchaseOrderInvoiceDetailViewModels.Where(p => p.InvoiceDetailId != Guid.Empty && oldPORecDetailIds.Contains(p.InvoiceDetailId)).ToList();
                    foreach (var item in updatePOReceiveItemsDetail)
                    {
                        PurchaseOrderInvoiceDetail purchaseOrderDetail = db.PurchaseOrderInvoiceDetail.Where(p => p.InvoiceDetailId == item.InvoiceDetailId).FirstOrDefault();
                        if (purchaseOrderDetail != null)
                        {
                            purchaseOrderDetail.ItemCodeId = item.ItemCodeId;
                            purchaseOrderDetail.PurchaseOrderDetailId = item.PurchaseOrderDetailId;
                            purchaseOrderDetail.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                            purchaseOrderDetail.UOMName = item.UOMName;
                            purchaseOrderDetail.ServiceStartDate = item.ServiceStartDate;
                            purchaseOrderDetail.ServiceEndDate = item.ServiceEndDate;
                            purchaseOrderDetail.Quantity = item.Quantity;
                            purchaseOrderDetail.UnitPrice = item.UnitPrice;
                            purchaseOrderDetail.Total = item.Total;
                            purchaseOrderDetail.Tax = item.Tax;
                            purchaseOrderDetail.Note = item.Note;
                            purchaseOrderDetail.CustomerId = item.CustomerId;
                            purchaseOrderDetail.ItemClassId = item.ItemClassId;
                            purchaseOrderDetail.LocationId = item.LocationId;
                            purchaseOrderDetail.GLCodeId = item.GLCodeId;
                            purchaseOrderDetail.JobBillable = item.IsBillable;
                            db.Entry(purchaseOrderDetail).State = EntityState.Modified;
                        }
                        else
                        {
                            purchaseOrderDetail = new PurchaseOrderInvoiceDetail();
                            purchaseOrderDetail.InvoiceDetailId = Guid.NewGuid();
                            purchaseOrderDetail.InvoiceId = invoice.InvoiceId;
                            purchaseOrderDetail.ItemCodeId = item.ItemCodeId;
                            purchaseOrderDetail.PurchaseOrderDetailId = item.PurchaseOrderDetailId;
                            purchaseOrderDetail.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                            purchaseOrderDetail.UOMName = item.UOMName;
                            purchaseOrderDetail.ServiceStartDate = item.ServiceStartDate;
                            purchaseOrderDetail.ServiceEndDate = item.ServiceEndDate;
                            purchaseOrderDetail.Quantity = item.Quantity;
                            purchaseOrderDetail.UnitPrice = item.UnitPrice;
                            purchaseOrderDetail.Total = item.Total;
                            purchaseOrderDetail.Tax = item.Tax;
                            purchaseOrderDetail.Note = item.Note;
                            purchaseOrderDetail.CustomerId = item.CustomerId;
                            purchaseOrderDetail.ItemClassId = item.ItemClassId;
                            purchaseOrderDetail.LocationId = item.LocationId;
                            purchaseOrderDetail.GLCodeId = item.GLCodeId;
                            purchaseOrderDetail.JobBillable = item.IsBillable;
                            db.PurchaseOrderInvoiceDetail.Add(purchaseOrderDetail);
                            db.SaveChanges();
                        }

                        foreach (PurchaseItemDetailQtyViewModel PurchaseItemDetailQtyViewModel in request.PurchaseItemDetailQtyViewModel.Where(p => p.ItemCodeId == purchaseOrderDetail.ItemCodeId))
                        {
                            if (PurchaseItemDetailQtyViewModel.ServiceStartDate != null && PurchaseItemDetailQtyViewModel.ServiceEndDate != null)
                            {
                                PurchaseInvoiceItemDetailQty purchaseInvoiceItemDetailQty = new PurchaseInvoiceItemDetailQty();
                                purchaseInvoiceItemDetailQty.Id = Guid.NewGuid();
                                purchaseInvoiceItemDetailQty.PurchaseOrderId = invoice.PurchaseOrderId.Value;
                                purchaseInvoiceItemDetailQty.ItemCodeId = purchaseOrderDetail.ItemCodeId.Value;
                                purchaseInvoiceItemDetailQty.InvoiceId = purchaseOrderDetail.InvoiceId;
                                purchaseInvoiceItemDetailQty.ServiceStartDate = PurchaseItemDetailQtyViewModel.ServiceStartDate;
                                purchaseInvoiceItemDetailQty.ServiceEndDate = PurchaseItemDetailQtyViewModel.ServiceEndDate;
                                purchaseInvoiceItemDetailQty.ReceivedDate = DateTime.Now;
                                purchaseInvoiceItemDetailQty.ReceivedBy = invoice.UpdatedBy.Value;
                                purchaseInvoiceItemDetailQties.Add(purchaseInvoiceItemDetailQty);
                            }
                            //db.PurchaseInvoiceItemDetailQty.Add(purchaseInvoiceItemDetailQty);
                        }
                    }

                    #endregion


                    #region OLD CODE
                    //foreach (PurchaseOrderInvoiceDetailViewModel item in request.PurchaseOrderInvoiceDetailViewModels.Where(x => x.InvoiceDetailId != Guid.Empty))
                    //{
                    //    PurchaseOrderInvoiceDetail purchaseOrderDetail = db.PurchaseOrderInvoiceDetail.Where(p => p.InvoiceDetailId == item.InvoiceDetailId).FirstOrDefault();
                    //    if (purchaseOrderDetail != null)
                    //    {
                    //        purchaseOrderDetail.ItemCodeId = item.ItemCodeId;
                    //        purchaseOrderDetail.PurchaseOrderDetailId = item.PurchaseOrderDetailId;
                    //        purchaseOrderDetail.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                    //        purchaseOrderDetail.UOMName = item.UOMName;
                    //        purchaseOrderDetail.ServiceStartDate = DateTime.Now;
                    //        purchaseOrderDetail.ServiceEndDate = DateTime.Now;
                    //        purchaseOrderDetail.Quantity = item.Quantity;
                    //        purchaseOrderDetail.UnitPrice = item.UnitPrice;
                    //        purchaseOrderDetail.Total = item.Total;
                    //        purchaseOrderDetail.Tax = item.Tax;
                    //        db.Entry(purchaseOrderDetail).State = EntityState.Modified;
                    //    }
                    //    else
                    //    {
                    //        purchaseOrderDetail = new PurchaseOrderInvoiceDetail();
                    //        purchaseOrderDetail.InvoiceDetailId = Guid.NewGuid();
                    //        purchaseOrderDetail.InvoiceId = invoice.InvoiceId;
                    //        purchaseOrderDetail.ItemCodeId = item.ItemCodeId;
                    //        purchaseOrderDetail.PurchaseOrderDetailId = item.PurchaseOrderDetailId;
                    //        purchaseOrderDetail.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                    //        purchaseOrderDetail.UOMName = item.UOMName;
                    //        purchaseOrderDetail.ServiceStartDate = DateTime.Now;
                    //        purchaseOrderDetail.ServiceEndDate = DateTime.Now;
                    //        purchaseOrderDetail.Quantity = item.Quantity;
                    //        purchaseOrderDetail.UnitPrice = item.UnitPrice;
                    //        purchaseOrderDetail.Total = item.Total;
                    //        purchaseOrderDetail.Tax = item.Tax;
                    //        db.PurchaseOrderInvoiceDetail.Add(purchaseOrderDetail);
                    //        db.SaveChanges();
                    //    }

                    //    foreach (PurchaseItemDetailQtyViewModel PurchaseItemDetailQtyViewModel in request.PurchaseItemDetailQtyViewModel.Where(p => p.ItemCodeId == purchaseOrderDetail.ItemCodeId))
                    //    {
                    //        if (PurchaseItemDetailQtyViewModel.ServiceStartDate != null && PurchaseItemDetailQtyViewModel.ServiceEndDate != null)
                    //        {
                    //            PurchaseInvoiceItemDetailQty purchaseInvoiceItemDetailQty = new PurchaseInvoiceItemDetailQty();
                    //            purchaseInvoiceItemDetailQty.Id = Guid.NewGuid();
                    //            purchaseInvoiceItemDetailQty.PurchaseOrderId = invoice.PurchaseOrderId;
                    //            purchaseInvoiceItemDetailQty.ItemCodeId = purchaseOrderDetail.ItemCodeId;
                    //            purchaseInvoiceItemDetailQty.InvoiceId = purchaseOrderDetail.InvoiceId;
                    //            purchaseInvoiceItemDetailQty.ServiceStartDate = PurchaseItemDetailQtyViewModel.ServiceStartDate;
                    //            purchaseInvoiceItemDetailQty.ServiceEndDate = PurchaseItemDetailQtyViewModel.ServiceEndDate;
                    //            purchaseInvoiceItemDetailQty.ReceivedDate = DateTime.Now;
                    //            purchaseInvoiceItemDetailQty.ReceivedBy = invoice.UpdatedBy.Value;
                    //            purchaseInvoiceItemDetailQties.Add(purchaseInvoiceItemDetailQty);
                    //        }
                    //        //db.PurchaseInvoiceItemDetailQty.Add(purchaseInvoiceItemDetailQty);
                    //    }

                    //} 
                    #endregion

                    //List<PurchaseOrderInvoiceDetail> purchaseOrderInvoiceDetails = request.PurchaseOrderInvoiceDetailViewModels.Where(x => x.InvoiceDetailId == Guid.Empty && x.ItemCodeId != Guid.Empty).Select(p => new PurchaseOrderInvoiceDetail
                    List<PurchaseOrderInvoiceDetail> purchaseOrderInvoiceDetails = request.PurchaseOrderInvoiceDetailViewModels.Where(x => x.InvoiceDetailId == Guid.Empty).Select(p => new PurchaseOrderInvoiceDetail
                    {
                        InvoiceDetailId = Guid.NewGuid(),
                        InvoiceId = invoice.InvoiceId,
                        ItemCodeId = p.ItemCodeId,
                        PurchaseOrderDetailId = p.PurchaseOrderDetailId,
                        UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                        UOMName = p.UOMName,
                        //ServiceStartDate = DateTime.Now,
                        //ServiceEndDate = DateTime.Now,
                        ServiceStartDate = p.ServiceStartDate,
                        ServiceEndDate = p.ServiceEndDate,
                        Quantity = p.Quantity,
                        UnitPrice = p.UnitPrice,
                        Total = p.Total,
                        Tax = p.Tax,
                        LocationId = p.LocationId,
                        CustomerId = p.CustomerId,
                        ItemClassId = p.ItemClassId,
                        GLCodeId = p.GLCodeId,
                        JobBillable = p.IsBillable
                    }).ToList();
                    db.PurchaseOrderInvoiceDetail.AddRange(purchaseOrderInvoiceDetails);
                    foreach (var items in purchaseOrderInvoiceDetails)
                    {
                        foreach (PurchaseItemDetailQtyViewModel PurchaseItemDetailQtyViewModel in request.PurchaseItemDetailQtyViewModel.Where(p => p.ItemCodeId == items.ItemCodeId))
                        {
                            if (PurchaseItemDetailQtyViewModel.ServiceStartDate != null && PurchaseItemDetailQtyViewModel.ServiceEndDate != null)
                            {
                                PurchaseInvoiceItemDetailQty purchaseInvoiceItemDetailQty = new PurchaseInvoiceItemDetailQty();
                                purchaseInvoiceItemDetailQty.Id = Guid.NewGuid();
                                purchaseInvoiceItemDetailQty.PurchaseOrderId = invoice.PurchaseOrderId.Value;
                                purchaseInvoiceItemDetailQty.ItemCodeId = items.ItemCodeId.Value;
                                purchaseInvoiceItemDetailQty.InvoiceId = items.InvoiceId;
                                purchaseInvoiceItemDetailQty.ServiceStartDate = PurchaseItemDetailQtyViewModel.ServiceStartDate;
                                purchaseInvoiceItemDetailQty.ServiceEndDate = PurchaseItemDetailQtyViewModel.ServiceEndDate;
                                purchaseInvoiceItemDetailQty.ReceivedDate = DateTime.Now;
                                purchaseInvoiceItemDetailQty.ReceivedBy = invoice.CreatedBy;
                                //db.PurchaseInvoiceItemDetailQty.Add(purchaseInvoiceItemDetailQty);
                                purchaseInvoiceItemDetailQties.Add(purchaseInvoiceItemDetailQty);
                            }
                        }
                    }
                    db.PurchaseInvoiceItemDetailQty.AddRange(purchaseInvoiceItemDetailQties);
                    #endregion

                }
                else //Insert
                {
                    string savedImageName = string.Empty;
                    //if (request.Invoice != null && request.Invoice.Length > 0)
                    //{
                    //    MemoryStream ms = new MemoryStream();
                    //    string base64 = Convert.ToBase64String(request.Invoice);
                    //    ms.Dispose();

                    //    #region Save New Image
                    //    string name = Guid.NewGuid().ToString();
                    //    savedImageName = doc.SaveImage(base64, ImageTypeEnum.VendorPOInvoice, name, _hostingEnvironment, ImageSendType.Base64);
                    //    #endregion
                    //}
                    if (request.InvoiceFile != null && request.InvoiceFile.Length != 0)
                    {
                        byte[] invoicefileBytes;
                        using (var memoryStream = new MemoryStream())
                        {
                            request.InvoiceFile.CopyTo(memoryStream); // Copy file data to memory stream
                            invoicefileBytes = memoryStream.ToArray(); // Convert memory stream to byte array
                        }
                        if (invoicefileBytes != null && invoicefileBytes.Length > 0)
                        {
                            MemoryStream ms = new MemoryStream();
                            //  string base64 = Convert.ToBase64String(request.Invoice);
                            string base64 = Convert.ToBase64String(invoicefileBytes);
                            ms.Dispose();

                            #region Save New Image
                            string name = Guid.NewGuid().ToString();
                            savedImageName = doc.SaveImage(base64, ImageTypeEnum.VendorPOInvoice, name, _hostingEnvironment, ImageSendType.Base64);
                            #endregion
                        }
                    }

                    invoice = new PurchaseOrderInvoices
                    {
                        InvoiceId = Guid.NewGuid(),
                        PurchaseOrderNo = request.PurchaseOrderNo,
                        FileName = savedImageName,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.PurchaseOrderInvoices.Add(invoice);

                }
                invoice.VendorId = request.VendorId;
                invoice.PurchaseOrderId = request.PurchaseOrderId;
                invoice.VendorName = request.VendorName;
                invoice.PaymentCycleId = request.PaymentCycleId;
                invoice.PurchaseOrderNo = request.PurchaseOrderNo;
                invoice.BillingAddress = request.BillingAddress;
                invoice.InvoiceDate = request.InvoiceDate;
                invoice.InvoiceNo = request.InvoiceNo;
                invoice.DueDate = request.DueDate;
                invoice.Description = request.Description;
                invoice.SubTotal = request.SubTotal;
                invoice.SalesTaxId = request.SalesTaxId;
                invoice.SalesTaxAmount = request.SalesTaxAmount;
                invoice.SalesTaxPercentage = request.SalesTaxPercentage;
                invoice.TaxTotal = request.TaxTotal;
                invoice.Total = request.Total;
                invoice.GrandTotal = request.GrandTotal;
                invoice.DiscountType = request.DiscountType;
                invoice.Discount = request.Discount;
                invoice.ReceiptId = request.ReceiptId;
                invoice.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                invoice.BillDescription = request.BillDescription;
                invoice.IsUseThisExpenseDescription = request.IsUseThisExpenseDescription;
                invoice.BillPaymentStatus = (int)BillPaidStatusEnum.Pending;
                db.SaveChanges();

                if (request.InvoiceId == Guid.Empty) //Add Mode
                {
                    int lineOrderCounter = 0;
                    //List<PurchaseOrderInvoiceDetail> purchaseOrderInvoiceDetails = request.PurchaseOrderInvoiceDetailViewModels.Where(x => x.ItemCodeId != Guid.Empty).Select(p => new PurchaseOrderInvoiceDetail
                    List<PurchaseOrderInvoiceDetail> purchaseOrderInvoiceDetails = request.PurchaseOrderInvoiceDetailViewModels.Select(p => new PurchaseOrderInvoiceDetail
                    {
                        InvoiceDetailId = Guid.NewGuid(),
                        InvoiceId = invoice.InvoiceId,
                        ItemCodeId = p.ItemCodeId,
                        PurchaseOrderDetailId = p.PurchaseOrderDetailId,
                        UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                        UOMName = p.UOMName,
                        ServiceStartDate = p.ServiceStartDate,
                        ServiceEndDate = p.ServiceEndDate,
                        Quantity = p.Quantity,
                        UnitPrice = p.UnitPrice,
                        Total = p.Total,
                        Tax = p.Tax,
                        Note = p.Note,
                        LocationId = p.LocationId,
                        CustomerId = p.CustomerId,
                        ItemClassId = p.ItemClassId,
                        GLCodeId = p.GLCodeId,
                        JobBillable = p.IsBillable,
                        LineOrder = lineOrderCounter++
                    }).ToList();
                    db.PurchaseOrderInvoiceDetail.AddRange(purchaseOrderInvoiceDetails);
                    List<PurchaseInvoiceItemDetailQty> purchaseInvoiceItemDetailQties = new List<PurchaseInvoiceItemDetailQty>();
                    foreach (var items in purchaseOrderInvoiceDetails)
                    {
                        foreach (PurchaseItemDetailQtyViewModel PurchaseItemDetailQtyViewModel in request.PurchaseItemDetailQtyViewModel.Where(p => p.ItemCodeId == items.ItemCodeId))
                        {
                            if (PurchaseItemDetailQtyViewModel.ServiceStartDate != null && PurchaseItemDetailQtyViewModel.ServiceEndDate != null)
                            {
                                PurchaseInvoiceItemDetailQty purchaseInvoiceItemDetailQty = new PurchaseInvoiceItemDetailQty();
                                purchaseInvoiceItemDetailQty.Id = Guid.NewGuid();
                                purchaseInvoiceItemDetailQty.PurchaseOrderId = invoice.PurchaseOrderId.Value;
                                purchaseInvoiceItemDetailQty.ItemCodeId = items.ItemCodeId.Value;
                                purchaseInvoiceItemDetailQty.InvoiceId = items.InvoiceId;
                                purchaseInvoiceItemDetailQty.ServiceStartDate = PurchaseItemDetailQtyViewModel.ServiceStartDate;
                                purchaseInvoiceItemDetailQty.ServiceEndDate = PurchaseItemDetailQtyViewModel.ServiceEndDate;
                                purchaseInvoiceItemDetailQty.ReceivedDate = DateTime.Now;
                                purchaseInvoiceItemDetailQty.ReceivedBy = invoice.CreatedBy;
                                //db.PurchaseInvoiceItemDetailQty.Add(purchaseInvoiceItemDetailQty);
                                purchaseInvoiceItemDetailQties.Add(purchaseInvoiceItemDetailQty);
                            }
                        }
                    }
                    db.PurchaseInvoiceItemDetailQty.AddRange(purchaseInvoiceItemDetailQties);


                    if (!string.IsNullOrEmpty(request.Description))
                    {
                        PurchaseOrderInvoiceComments POComment = new PurchaseOrderInvoiceComments()
                        {
                            Id = Guid.NewGuid(),
                            CommentDate = DateTime.Now,
                            Comments = request.Description,
                            CommentedBy = changesMadeBy,
                            InvoiceId = invoice.InvoiceId,
                            IsCommentFromAdminPanel = true,
                            UserType = (int)POInvoiceCommentUserTypeEnum.All
                        };
                        db.PurchaseOrderInvoiceComments.Add(POComment);
                    }
                }

                //List<InvoiceReceiptNoMapping> oldInvoiceReceiptNoMapping = db.InvoiceReceiptNoMapping.Where(p => p.InvoiceId == request.InvoiceId).ToList();
                //if (oldInvoiceReceiptNoMapping != null && oldInvoiceReceiptNoMapping.Count > 0)
                //{
                //    db.InvoiceReceiptNoMapping.RemoveRange(oldInvoiceReceiptNoMapping);
                //}
                //if (request.ReceiptNumbers != null && request.ReceiptNumbers.Count > 0)
                //{
                //    foreach (var item in request.ReceiptNumbers)
                //    {
                //        InvoiceReceiptNoMapping invoiceReceipt = new InvoiceReceiptNoMapping()
                //        {
                //            Id = Guid.NewGuid(),
                //            InvoiceId = request.InvoiceId == Guid.Empty ? invoice.InvoiceId : request.InvoiceId,
                //            POReceiveItemId = Guid.Parse(item)
                //        };
                //        db.InvoiceReceiptNoMapping.Add(invoiceReceipt);
                //    }
                //}

                //var ocrMainDelele = db.MainInvoiceOcr.Where(p => p.VendorId == request.VendorId).ToList();

                //foreach (var item in ocrMainDelele)
                //{
                //    var ocrChildDelete = db.ChildInvoiceOcr.Where(p => p.MainInvoiceOcrId == item.Id).ToList();
                //    db.ChildInvoiceOcr.RemoveRange(ocrChildDelete);
                //    db.MainInvoiceOcr.Remove(item);
                //}

                foreach (var item in request.MainInvoiceOcrViewModels)
                {
                    var OcrMain = db.MainInvoiceOcr.Where(p => p.VendorId == request.VendorId && p.DestinationField.ToLower() == item.DestinationField.ToLower()).FirstOrDefault();
                    if (OcrMain != null)
                    {
                        var ocrChildDelete = db.ChildInvoiceOcr.Where(p => p.MainInvoiceOcrId == OcrMain.Id).ToList();
                        db.ChildInvoiceOcr.RemoveRange(ocrChildDelete);
                        db.MainInvoiceOcr.Remove(OcrMain);
                    }
                    MainInvoiceOcr mainInvoice = new MainInvoiceOcr();
                    mainInvoice.VendorId = request.VendorId;
                    mainInvoice.DestinationField = item.DestinationField;
                    mainInvoice.CreatedDate = DateTime.Now;
                    mainInvoice.CreatedBy = request.CreatedBy;
                    db.MainInvoiceOcr.Add(mainInvoice);
                    db.SaveChanges();

                    List<ChildInvoiceOcr> ChildInvoiceOcr = item.ChildInvoiceOcr.Select(p => new ChildInvoiceOcr()
                    {
                        MainInvoiceOcrId = mainInvoice.Id,
                        Left = p.Left,
                        Top = p.Top
                    }).ToList();

                    db.ChildInvoiceOcr.AddRange(ChildInvoiceOcr);
                }


                if (request.ReceiptId != null && request.ReceiptId != Guid.Empty)
                {
                    var Reci = db.PurchaseOrderReceiveItems.FirstOrDefault(p => p.Id == request.ReceiptId);
                    if (Reci != null)
                    {
                        Reci.InvoiceId = invoice.InvoiceId;
                        db.PurchaseOrderReceiveItems.Update(Reci);
                    }
                }
                db.SaveChanges();


                foreach (var attchment in request.Attachements)
                {
                    PurchaseOrderInvoiceAttachement purchaseOrderInvoiceAttachement = new PurchaseOrderInvoiceAttachement();

                    MemoryStream ms = new MemoryStream();
                    attchment.File.CopyTo(ms);
                    byte[] fileBytes = ms.ToArray();
                    string base64 = Convert.ToBase64String(fileBytes);
                    string imageBase64 = base64;
                    ms.Dispose();

                    // Extract file name without extension and the file extension
                    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(attchment.FileName);
                    string fileExtension = Path.GetExtension(attchment.FileName);

                    // Append current DateTime ticks
                    //string newFileName = $"{fileNameWithoutExtension}_{DateTime.Now.Ticks}{fileExtension}";
                    string newFileName = $"{fileNameWithoutExtension}_{DateTime.Now.Ticks}";

                    string savedImageName = doc.SaveImage(imageBase64, ImageTypeEnum.POInvoiceAttachement, newFileName, _hostingEnvironment, ImageSendType.Base64);

                    purchaseOrderInvoiceAttachement.Id = Guid.NewGuid();
                    purchaseOrderInvoiceAttachement.UniqueFileName = savedImageName;
                    purchaseOrderInvoiceAttachement.PurchaseOrderInvoiceId = invoice.InvoiceId;
                    purchaseOrderInvoiceAttachement.FileName = attchment.File.FileName;
                    purchaseOrderInvoiceAttachement.CreatedDate = DateTime.Now;
                    db.PurchaseOrderInvoiceAttachement.Add(purchaseOrderInvoiceAttachement);
                }

                #region Save Attachement From Populate file

                if (!string.IsNullOrEmpty(request.AttchementBase64))
                {
                    PurchaseOrderInvoiceAttachement purchaseOrderInvoiceAttachement = new PurchaseOrderInvoiceAttachement();
                    string imageBase64 = request.AttchementBase64;

                    // Extract file name without extension and the file extension
                    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(request.AttchedFileName);
                    string fileExtension = Path.GetExtension(request.AttchedFileName);

                    // Append current DateTime ticks
                    //string name = $"{fileNameWithoutExtension}_{DateTime.Now.Ticks}{fileExtension}";
                    string name = $"{fileNameWithoutExtension}_{DateTime.Now.Ticks}";

                    string savedImageNameAttchment = doc.SaveImage(imageBase64, ImageTypeEnum.POInvoiceAttachement, name, _hostingEnvironment, ImageSendType.Base64);

                    purchaseOrderInvoiceAttachement.Id = Guid.NewGuid();
                    purchaseOrderInvoiceAttachement.UniqueFileName = savedImageNameAttchment;
                    purchaseOrderInvoiceAttachement.PurchaseOrderInvoiceId = invoice.InvoiceId;
                    purchaseOrderInvoiceAttachement.FileName = request.AttchedFileName;
                    purchaseOrderInvoiceAttachement.CreatedDate = DateTime.Now;
                    db.PurchaseOrderInvoiceAttachement.Add(purchaseOrderInvoiceAttachement);

                }
                #endregion




                db.SaveChanges();

                transaction.Commit();
                response.Message = $"Purchase Order Invoice {CommonString.SaveMsg}";
                response.Data = invoice.PurchaseOrderId;

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.BillsApproval, invoice.InvoiceId.ToString(), request.InvoiceId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.InvoiceId == Guid.Empty ? false : true);

                // When Bills Approved then SYNC in Bill.Com //

                ////bool IsSyncWithBill = false;
                ////string Syncbill = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCBill")?.Value;
                ////IsSyncWithBill = !string.IsNullOrEmpty(Syncbill) ?
                ////                        bool.Parse(Syncbill) : false;
                ////if (IsSyncWithBill)
                ////{
                ////    _billDotComRepo.CreateOrUpdateBillSoloToBilCom(request, invoice.BillComId, invoice.InvoiceId).GetAwaiter().GetResult();
                ////}

            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError($"PurchaseOrderRepo PurchaseOrderInvoiceSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Purchase Order Invoice {CommonString.SaveFailedMsg}";
            }
            return response;
        }



        public ApiResponseModel EditPurchaseOrderInvoice(Guid invoiceId, Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                var purchaseOrderInvoice = (from i in db.PurchaseOrderInvoices
                                            join p in db.PurchaseOrder on i.PurchaseOrderId equals p.PurchaseOrderId into aa
                                            from p in aa.DefaultIfEmpty()
                                            join pr in db.PurchaseOrderReceiveItems on i.InvoiceId equals pr.InvoiceId into cc
                                            from pr in cc.DefaultIfEmpty()
                                            join v in db.VendorMaster on p.VendorId equals v.Id into bb
                                            from v in bb.DefaultIfEmpty()
                                            where i.InvoiceId == invoiceId
                                            select new PurchaseOrderInvoiceViewModel()
                                            {
                                                InvoiceId = i.InvoiceId,
                                                VendorId = i.VendorId,
                                                PurchaseOrderId = i.PurchaseOrderId.Value,
                                                VendorName = i.VendorName,
                                                PhoneNo = v.Phone1,
                                                Website = v.Web,
                                                Email = v.Email,
                                                PaymentCycleId = i.PaymentCycleId,
                                                PurchaseOrderNo = i.PurchaseOrderNo,
                                                BillingAddress = i.BillingAddress,
                                                InvoiceDate = i.InvoiceDate,
                                                InvoiceNo = i.InvoiceNo,
                                                DueDate = i.DueDate,
                                                Description = i.Description,
                                                SubTotal = i.SubTotal,
                                                SalesTaxId = i.SalesTaxId,
                                                SalesTaxAmount = i.SalesTaxAmount,
                                                SalesTaxPercentage = i.SalesTaxPercentage,
                                                TaxTotal = i.TaxTotal,
                                                GrandTotal = i.GrandTotal,
                                                DiscountType = i.DiscountType,
                                                ReceiptId = pr.Id,
                                                Discount = i.Discount,
                                                OrderBy = db.Users.FirstOrDefault(u => u.ID == userId).FirstName + " " + db.Users.FirstOrDefault(u => u.ID == userId).LastName,
                                                AFE = db.AFENumber
                                                    .Where(a => a.CustomerId == p.CustomerId
                                                            && a.LeaseLocationIds != null
                                                            && a.LeaseLocationIds
                                                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                                .Contains(p.LeaseLocationId.ToString()))
                                                    .Select(a => a.AFENumberOrAFEProperty)
                                                    .FirstOrDefault(),

                                                LeaseLocation = db.LeaseLocation
                                                    .Where(a => a.LeaseLocationId == p.LeaseLocationId)
                                                    .Select(a => a.LeaseLocationName)
                                                    .FirstOrDefault(),

                                                Terms = db.PaymentCycle
                                                    .Where(pc => pc.PaymentCycleId == i.PaymentCycleId)
                                                    .Select(pc => pc.PaymentCycleName)
                                                    .FirstOrDefault(),

                                                BillDescription = i.BillDescription,
                                                IsUseThisExpenseDescription = i.IsUseThisExpenseDescription.Value,
                                                AttachmentViewModels = (from atm in db.PurchaseOrderInvoiceAttachement
                                                                        where atm.PurchaseOrderInvoiceId == i.InvoiceId
                                                                        select new AttachmentViewModel
                                                                        {
                                                                            AttachementUrl = !string.IsNullOrWhiteSpace(atm.UniqueFileName)
                                                                                ? _configuration.GetSection("BaseAPIURL").Value + doc.GetImageURL(atm.UniqueFileName, ImageTypeEnum.POInvoiceAttachement)
                                                                                : "",
                                                                            OriginalAttchementName = atm.FileName
                                                                        }).ToList()
                                            }).FirstOrDefault();


                if (purchaseOrderInvoice != null)
                {
                    //purchaseOrderInvoice.ReceiptNo = (from r in db.PurchaseOrderReceiveItems
                    //                                  where r.Status == (int)StatusEnum.Active && r.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId
                    //                                  orderby r.ReceiptNo ascending
                    //                                  select new SelectListItem()
                    //                                  {
                    //                                      Text = r.ReceiptNo,
                    //                                      Value = r.Id.ToString(),
                    //                                  }).ToList();
                    //purchaseOrderInvoice.ReceiptNumbers = (from ir in db.InvoiceReceiptNoMapping
                    //                                       where ir.InvoiceId == purchaseOrderInvoice.InvoiceId
                    //                                       select ir.POReceiveItemId.ToString()).ToList();

                    //foreach (string selectedValue in purchaseOrderInvoice.ReceiptNumbers)
                    //{
                    //    foreach (SelectListItem item in purchaseOrderInvoice.ReceiptNo)
                    //    {
                    //        if (selectedValue == item.Value)
                    //            item.Selected = true;
                    //    }
                    //}

                    var lstOfrecieptUsed = db.PurchaseOrderReceiveItems.Where(p => p.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId && p.InvoiceId != null && p.InvoiceId != purchaseOrderInvoice.InvoiceId).Select(p => p.Id).ToList();

                    purchaseOrderInvoice.ListOfReceipt = (from pr in db.PurchaseOrderReceiveItems
                                                              //join pi in db.PurchaseOrderInvoices on pr.Id equals pi.ReceiptId into aa
                                                              //from pi in aa.DefaultIfEmpty()
                                                          where pr.Status == (int)StatusEnum.Active && pr.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId /*&& pi.ReceiptId == null */
                                                          orderby pr.ReceiptNo ascending
                                                          select new SelectListItem()
                                                          {
                                                              Text = pr.ReceiptNo,
                                                              Value = pr.Id.ToString(),
                                                          }).ToList();

                    purchaseOrderInvoice.ListOfReceipt = purchaseOrderInvoice.ListOfReceipt.Where(p => !lstOfrecieptUsed.Contains(Guid.Parse(p.Value))).ToList();

                    purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels = (from ind in db.PurchaseOrderInvoiceDetail
                                                                                 join i in db.ItemCode on ind.ItemCodeId equals i.ItemCodeId into aa
                                                                                 from i in aa.DefaultIfEmpty()
                                                                                 join gl in db.EquipmentGLCode on ind.GLCodeId equals gl.EquipmentGLCodeId into bb
                                                                                 from gl in bb.DefaultIfEmpty()
                                                                                 where ind.InvoiceId == purchaseOrderInvoice.InvoiceId
                                                                                 orderby ind.LineOrder
                                                                                 select new PurchaseOrderInvoiceDetailViewModel()
                                                                                 {
                                                                                     InvoiceDetailId = ind.InvoiceDetailId,
                                                                                     InvoiceId = ind.InvoiceId,
                                                                                     GLCodeId = ind.GLCodeId,
                                                                                     GLCode = gl.GLCode,
                                                                                     GLName = gl.GLName,
                                                                                     PurchaseOrderDetailId = ind.PurchaseOrderDetailId.Value,
                                                                                     ItemCodeId = ind.ItemCodeId.Value,
                                                                                     ItemCodeName = i.ItemCodeName,
                                                                                     ItemCode = i.ItemCodeName,
                                                                                     UOMforCustomerAndVendorId = ind.UOMforCustomerAndVendorId.Value,
                                                                                     UOMName = ind.UOMName,
                                                                                     ServiceStartDate = ind.ServiceStartDate,
                                                                                     ServiceEndDate = ind.ServiceEndDate,
                                                                                     Quantity = ind.Quantity,
                                                                                     UnitPrice = ind.UnitPrice,
                                                                                     Total = ind.Total,
                                                                                     TaxPercentage = 0,
                                                                                     Tax = ind.Tax,
                                                                                     Note = ind.Note,
                                                                                     ItemClassId = ind.ItemClassId,
                                                                                     LocationId = ind.LocationId,
                                                                                     CustomerId = ind.CustomerId,
                                                                                     LineOrder = ind.LineOrder,
                                                                                     BillComLineItemId = ind.BillComLineItemId,
                                                                                     PurchaseItemDetailQtyViewModel = (from pid in db.PurchaseInvoiceItemDetailQty
                                                                                                                       join us in db.Users on pid.ReceivedBy equals us.ID into aa
                                                                                                                       from us in aa.DefaultIfEmpty()
                                                                                                                       where pid.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId && pid.ItemCodeId == i.ItemCodeId
                                                                                                                       orderby pid.ReceivedDate ascending
                                                                                                                       select new PurchaseItemDetailQtyViewModel()
                                                                                                                       {
                                                                                                                           PurchaseOrderId = purchaseOrderInvoice.PurchaseOrderId,
                                                                                                                           Id = pid.Id,
                                                                                                                           ReceivedBy = pid.ReceivedBy,
                                                                                                                           ServiceStartDate = pid.ServiceStartDate,
                                                                                                                           ServiceEndDate = pid.ServiceEndDate,
                                                                                                                           ReceivedDate = pid.ReceivedDate,
                                                                                                                           ItemCodeId = pid.ItemCodeId,
                                                                                                                           ReceivedByName = us.FirstName + " " + us.LastName,
                                                                                                                       }).ToList(),
                                                                                     IsBillable = ind.JobBillable ?? false
                                                                                 }).ToList();

                    //int page = 1;
                    //int pageSize = 25;

                    //var items = db.ItemCode.Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false));
                    //var ListOfItemDescription = items.OrderBy(dt => dt.ItemDescription)
                    //                                   .Skip((page - 1) * pageSize)
                    //                                   .Take(pageSize)
                    //                                   .Select(dt => new ItemCodeSelectListData
                    //                                   {
                    //                                       id = dt.ItemCodeId.ToString(), // Convert GUID to string
                    //                                       text = dt.ItemDescription,
                    //                                       category = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == dt.ItemCategoryId).ItemCategoryName
                    //                                   }).ToList();

                    //foreach (var glcId in purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels)
                    //{
                    //    if (glcId.GLCodeId != Guid.Empty && glcId.GLCodeId != null)
                    //    {
                    //        var glName = db.EquipmentGLCode.Where(r => r.EquipmentGLCodeId == glcId.GLCodeId).FirstOrDefault();
                    //        if (glName != null)
                    //        {
                    //            var itemCode = db.ItemCode.Where(r => r.ItemCodeName == glName.GLName).FirstOrDefault();
                    //            if (itemCode != null)
                    //            {
                    //                glcId.ItemCode = itemCode.ItemCodeName;
                    //                glcId.ItemCodeId = itemCode.ItemCodeId;
                    //                glcId.ItemCodeName = itemCode.ItemDescription;

                    //                // If not Found Item then Add itemCode
                    //                if (ListOfItemDescription.Where(r => r.id == glcId.ItemCodeId.ToString()).Count() <= 0)
                    //                {
                    //                    ItemCodeSelectListData iclst = new ItemCodeSelectListData();
                    //                    iclst.id = itemCode.ItemCodeId.ToString();
                    //                    iclst.text = itemCode.ItemDescription;
                    //                    iclst.category = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == itemCode.ItemCategoryId).ItemCategoryName;

                    //                    ListOfItemDescription.Add(iclst);
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    foreach (var recieveQty in purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels)
                    {
                        if (recieveQty.PurchaseItemDetailQtyViewModel == null || recieveQty.PurchaseItemDetailQtyViewModel.Count == 0)
                        {
                            recieveQty.PurchaseItemDetailQtyViewModel = (from pid in db.PurchaseItemDetailReceivedQty
                                                                         join us in db.Users on pid.ReceivedBy equals us.ID
                                                                         where pid.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId && pid.ItemCodeId == recieveQty.ItemCodeId
                                                                         orderby pid.ReceivedDate ascending
                                                                         select new PurchaseItemDetailQtyViewModel()
                                                                         {
                                                                             PurchaseOrderId = purchaseOrderInvoice.PurchaseOrderId,
                                                                             Id = pid.Id,
                                                                             ServiceStartDate = pid.ReceivedDate,
                                                                             ReceivedBy = pid.ReceivedBy,
                                                                             ReceivedDate = pid.ReceivedDate,
                                                                             ItemCodeId = pid.ItemCodeId,
                                                                             ReceivedByName = us.FirstName + " " + us.LastName,
                                                                         }).ToList();
                        }
                    }

                    //purchaseOrderInvoice.ListOfPaymentCycle = (from p in db.PaymentCycle
                    //                                           where p.VendorId == purchaseOrderInvoice.VendorId && p.Status == (int)StatusEnum.Active
                    //                                           orderby p.PaymentCycleName ascending
                    //                                           select new SelectListItem()
                    //                                           {
                    //                                               Text = p.PaymentCycleName,
                    //                                               Value = p.PaymentCycleId.ToString(),
                    //                                           }).ToList();

                    purchaseOrderInvoice.ListOfPaymentCycle = (from p in db.PaymentTerms
                                                               where p.Status == (int)StatusEnum.Active
                                                               && !string.IsNullOrEmpty(p.billComId)
                                                               orderby p.name ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = p.name,
                                                                   Value = p.id.ToString(),
                                                               }).ToList();

                    purchaseOrderInvoice.ListOfSalesTax = (from st in db.SalesTax
                                                           where st.Status == (int)StatusEnum.Active
                                                           orderby st.SalesTaxName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = st.SalesTaxName,
                                                               Value = st.SalesTaxId.ToString(),
                                                           }).ToList();
                    purchaseOrderInvoice.ListOfSalesTax.Insert(0, new SelectListItem { Text = "+ Add New Sales Tax", Value = "-1" });
                    purchaseOrderInvoice.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>();


                    var customerList = (from c in db.Customer
                                        where c.Status == (int)StatusEnum.Active
                                        && !string.IsNullOrEmpty(c.BillComId)
                                        orderby c.CustomerName ascending
                                        select new SelectListItem()
                                        {
                                            Text = c.CustomerName,
                                            Value = c.CustomerId.ToString(),
                                        }).ToList();
                    var branchLocationList = (from bl in db.BranchLocation
                                              where bl.Status == (int)StatusEnum.Active
                                              && !string.IsNullOrEmpty(bl.BillComId)
                                              orderby bl.BranchLocationName ascending
                                              select new SelectListItem()
                                              {
                                                  Text = bl.BranchLocationName,
                                                  Value = bl.BranchId.ToString(),
                                              }).ToList();
                    var itemClassList = (from ic in db.ItemClass
                                         where ic.Status == (int)StatusEnum.Active
                                         && !string.IsNullOrEmpty(ic.BillComId)
                                         orderby ic.ItemClassName ascending
                                         select new SelectListItem()
                                         {
                                             Text = ic.ItemClassName,
                                             Value = ic.ItemClassId.ToString(),
                                         }).ToList();

                    //var validAccountTypeIds = db.AccountTypeMaster
                    //                            .Where(at => new[] { "Cost of Goods Sold", "Expenses", "Other Expense" }
                    //                            .Contains(at.AccountTypeName))
                    //                            .Select(at => at.AccountTypeId).ToList();

                    //var GlCodelist = (from g in db.EquipmentGLCode
                    //                  join a in db.AccountTypeMaster on g.AccountTypeId equals a.AccountTypeId into bb
                    //                  from at in bb.DefaultIfEmpty()
                    //                  where g.Status == (int)StatusEnum.Active
                    //                  && validAccountTypeIds.Contains(g.AccountTypeId.Value)
                    //                  orderby g.GLCode ascending
                    //                  select new GlCodeSelectListItem()
                    //                  {
                    //                      GLCode = g.GLCode + " - " + g.GLName,
                    //                      Id = g.EquipmentGLCodeId,
                    //                      ParentId = g.ParentGLCodeId,
                    //                      AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(at.IncomeTypeOrExpenseType)
                    //                  })
                    //                  .Skip((page - 1) * pageSize)
                    //                  .Take(pageSize)
                    //                  .ToList();

                    if (purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels != null && purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.Count > 0)
                    {
                        purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfLocation = branchLocationList);
                        purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfCustomer = customerList);
                        purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfItemClass = itemClassList);
                        //purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfChartOfAccount = GlCodelist);
                        //purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfItemDescription = ListOfItemDescription);
                    }

                    var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId)?.VendorId;
                    if (vendorId != null)
                    {
                        ////var ListOfItemDescription = (from ic in db.ItemCode
                        ////                             join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                        ////                             where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                        ////                             && pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                        ////                             && ic.Status == (int)StatusEnum.Active
                        ////                             && pci.VendorId == vendorId
                        ////                             select new SelectListItem()
                        ////                             {
                        ////                                 Text = ic.ItemDescription,
                        ////                                 Value = ic.ItemCodeId.ToString(),
                        ////                             }).Distinct().ToList();

                        var ListOfUOMVendor = (from uomcv in db.UOMforCustomerAndVendor
                                               join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                               from uomt in bb.DefaultIfEmpty()
                                               where uomcv.Status == (int)StatusEnum.Active
                                              && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                              && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                              && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                               orderby uomcv.CreatedDate
                                               select new SelectListItem()
                                               {
                                                   Text = uomcv.UnitOfMeasureName,
                                                   Value = uomcv.Id.ToString(),
                                               }).ToList();
                        if (purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels != null && purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.Count > 0)
                        {
                            ////purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfItemDescription = ListOfItemDescription);
                            purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfUOMVendor = ListOfUOMVendor);
                        }
                    }


                    #region Disply Notes Count & List 
                    purchaseOrderInvoice.BillNotesList = (from poic in db.PurchaseOrderInvoiceComments
                                                          where poic.InvoiceId == invoiceId
                                                          && (poic.UserType == (int)POInvoiceCommentUserTypeEnum.All || poic.UserType == (int)POInvoiceCommentUserTypeEnum.Employee)
                                                          orderby poic.CommentDate descending
                                                          select new PurchaseOrderInvoiceCommentsViewModel
                                                          {
                                                              Id = poic.Id,
                                                              InvoiceId = poic.InvoiceId,
                                                              CommentDate = poic.CommentDate,
                                                              CommentedBy = poic.CommentedBy,
                                                              Comments = poic.Comments,
                                                              IsCommentFromAdminPanel = poic.IsCommentFromAdminPanel,
                                                              BillComId = poic.BillComId
                                                          }).ToList();
                    if (purchaseOrderInvoice.BillNotesList != null && purchaseOrderInvoice.BillNotesList.Count > 0)
                    {
                        purchaseOrderInvoice.BillNotesCount = purchaseOrderInvoice.BillNotesList.Count;
                    }

                    purchaseOrderInvoice.BillApproverList = (from ia in db.PurchaseOrderInvoiceApprovers
                                                             join bcusr in db.BillDotComUser on ia.BillcomUserId equals bcusr.BillComId into aa
                                                             from bcusr in aa.DefaultIfEmpty()
                                                             where ia.POInvoiceId == invoiceId
                                                             orderby ia.BillcomStatusChangeDate descending
                                                             select new PurchaseOrderInvoiceApproversViewModel
                                                             {
                                                                 Id = ia.Id,
                                                                 POInvoiceId = ia.POInvoiceId,
                                                                 BillComId = ia.BillComId,
                                                                 BillcomEntity = ia.BillcomEntity,
                                                                 BillcomBillid = ia.BillcomBillid,
                                                                 BillcomActionUsersId = ia.BillcomActionUsersId,
                                                                 BillcomStatusChangeDate = ia.BillcomStatusChangeDate,
                                                                 BillcomSortOrder = ia.BillcomSortOrder,
                                                                 BillcomApproverSource = ia.BillcomApproverSource,
                                                                 BillcomDenyMessage = ia.BillcomDenyMessage,
                                                                 BillcomDenyReason = ia.BillcomDenyReason,
                                                                 BillcomUserId = ia.BillcomUserId,
                                                                 BillcomUsersIdType = ia.BillcomUsersIdType,
                                                                 BillcomUpdatedBy = ia.BillcomUpdatedBy,
                                                                 BillcomLastReminderDate = ia.BillcomLastReminderDate,
                                                                 BillcomReplacedUsersId = ia.BillcomReplacedUsersId,
                                                                 BillcomIsActive = ia.BillcomIsActive,
                                                                 BillcomStatus = ia.BillcomStatus,
                                                                 UserName = bcusr.BillComFirstName + " " + bcusr.BillComLastName
                                                             }).ToList();
                    if (purchaseOrderInvoice.BillApproverList != null && purchaseOrderInvoice.BillApproverList.Count > 0)
                    {
                        var distinctApproverCount = purchaseOrderInvoice.BillApproverList
                                                    .Select(ia => ia.BillcomActionUsersId)
                                                    .Distinct()
                                                    .Count();
                        purchaseOrderInvoice.BillApproverCount = distinctApproverCount;
                    }
                    #endregion
                }
                response.Data = purchaseOrderInvoice;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo EditPurchaseOrderInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Purchase Order {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel AddNewItemInInvoiceDetail(Guid purchaseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var customerList = (from c in db.Customer
                                    where c.Status == (int)StatusEnum.Active
                                    && !string.IsNullOrEmpty(c.BillComId)
                                    orderby c.CustomerName ascending
                                    select new SelectListItem()
                                    {
                                        Text = c.CustomerName,
                                        Value = c.CustomerId.ToString(),
                                    }).ToList();
                var branchLocationList = (from bl in db.BranchLocation
                                          where bl.Status == (int)StatusEnum.Active
                                           && !string.IsNullOrEmpty(bl.BillComId)
                                          orderby bl.BranchLocationName ascending
                                          select new SelectListItem()
                                          {
                                              Text = bl.BranchLocationName,
                                              Value = bl.BranchId.ToString(),
                                          }).ToList();
                var itemClassList = (from ic in db.ItemClass
                                     where ic.Status == (int)StatusEnum.Active
                                      && !string.IsNullOrEmpty(ic.BillComId)
                                     orderby ic.ItemClassName ascending
                                     select new SelectListItem()
                                     {
                                         Text = ic.ItemClassName,
                                         Value = ic.ItemClassId.ToString(),
                                     }).ToList();
                PurchaseOrderInvoiceDetailViewModel purchaseOrderInvoiceDetailViewModel = new PurchaseOrderInvoiceDetailViewModel();
                purchaseOrderInvoiceDetailViewModel.ListOfCustomer = customerList;
                purchaseOrderInvoiceDetailViewModel.ListOfLocation = branchLocationList;
                purchaseOrderInvoiceDetailViewModel.ListOfItemClass = itemClassList;

                int page = 1;
                int pageSize = 25;
                var items = db.ItemCode.Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false));

                purchaseOrderInvoiceDetailViewModel.ListOfItemDescription = items.OrderBy(dt => dt.ItemCodeName)
                                                   .Skip((page - 1) * pageSize)
                                                   .Take(pageSize)
                                                   .Select(dt => new ItemCodeSelectListData
                                                   {
                                                       id = dt.ItemCodeId.ToString(), // Convert GUID to string
                                                       text = dt.ItemCodeName,
                                                       ItemName = dt.ItemName
                                                   }).ToList();

                var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
                if (vendorId != null)
                {
                    ////purchaseOrderInvoiceDetailViewModel.ListOfItemDescription = (from ic in db.ItemCode
                    ////                                                             join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                    ////                                                             where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    ////                                                             && pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    ////                                                             && ic.Status == (int)StatusEnum.Active
                    ////                                                             && pci.VendorId == vendorId
                    ////                                                             select new SelectListItem()
                    ////                                                             {
                    ////                                                                 Text = ic.ItemDescription,
                    ////                                                                 Value = ic.ItemCodeId.ToString(),
                    ////                                                             }).Distinct().ToList();

                    purchaseOrderInvoiceDetailViewModel.ListOfUOMVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                                           join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                                                           from uomt in bb.DefaultIfEmpty()
                                                                           where uomcv.Status == (int)StatusEnum.Active
                                                                          && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                          && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                                          && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                                                           orderby uomcv.CreatedDate
                                                                           select new SelectListItem()
                                                                           {
                                                                               Text = uomcv.UnitOfMeasureName,
                                                                               Value = uomcv.Id.ToString(),
                                                                           }).ToList();
                    purchaseOrderInvoiceDetailViewModel.ServiceStartDate = DateTime.Now;
                    purchaseOrderInvoiceDetailViewModel.ServiceEndDate = DateTime.Now;

                }
                response.Data = purchaseOrderInvoiceDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo CreatePurchaseInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetInvoiceDetail {CommonString.Failed}";
            }
            return response;
        }

        public ApiResponseModel GetItemTaxRate(long vendorId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrderInvoiceItemDetail purchaseOrderInvoiceItemDetail = new PurchaseOrderInvoiceItemDetail();
                purchaseOrderInvoiceItemDetail.ItemTax = db.ItemTaxRatesDetail.Where(p => p.VendorId == vendorId && p.ItemCodeId == itemCodeId).Sum(p => p.TaxRatePercentage);
                purchaseOrderInvoiceItemDetail.ItemCodeName = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == itemCodeId).ItemCodeName;
                purchaseOrderInvoiceItemDetail.GlCodeId = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == itemCodeId).GLCodeIdExpense.Value;
                response.Data = purchaseOrderInvoiceItemDetail;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetItemTaxRate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetInvoiceDetail {CommonString.Failed}";
            }
            return response;

        }

        public ApiResponseModel GetInvoicesOnHoldList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                InvoicesOnHoldListViewModelData invoicesOnHoldListViewModelData = new InvoicesOnHoldListViewModelData();
                List<InvoicesOnHoldListViewModel> model = new List<InvoicesOnHoldListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_InvoicesOnHold")
                    .WithSqlParam("UserId", currentUserId)
                    .WithSqlParam("RejectStatus", (int)ApprovedStatusEnum.Rejected)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<InvoicesOnHoldListViewModel>().ToList();
                   });
                IQueryable<InvoicesOnHoldListViewModel> invoicesOnHoldListViewModel = model.AsQueryable<InvoicesOnHoldListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower();
                    invoicesOnHoldListViewModel = invoicesOnHoldListViewModel.Where(e => e.PurchaseOrderNo.Contains(searchText) ||
                    (e.InvoiceNo != null && e.InvoiceNo.ToLower().Contains(searchText)) ||
                    (e.InvoiceStatus != null && e.InvoiceStatus.ToLower().Contains(searchText)) ||
                    (e.VendorName != null && e.VendorName.ToLower().Contains(searchText)) ||
                     e.InvoiceAmount.ToString().Contains(searchText)
                     );
                }
                invoicesOnHoldListViewModel = invoicesOnHoldListViewModel.ApplyFiltering(searchRequest.request.Filters);
                invoicesOnHoldListViewModelData.Total = invoicesOnHoldListViewModel.Count();
                invoicesOnHoldListViewModel = invoicesOnHoldListViewModel.ApplySorting(searchRequest.request.Sorts);
                invoicesOnHoldListViewModel = invoicesOnHoldListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                invoicesOnHoldListViewModelData.Data = invoicesOnHoldListViewModel.ToList();
                response.Data = invoicesOnHoldListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetInvoicesOnHoldList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetBillProcessList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ProcessBillViewModelData processBillViewModelData = new ProcessBillViewModelData();
                IQueryable<ProcessBillViewModel> processBillViewModel = (from e in db.ProcessBill
                                                                         where e.Status != (int)StatusEnum.Deleted
                                                                         orderby e.BillNo
                                                                         select new ProcessBillViewModel()
                                                                         {
                                                                             ProcessBillId = e.ProcessBillId,
                                                                             BillNo = e.BillNo,
                                                                             VendorName = e.VendorName,
                                                                             InvoiceNo = e.InvoiceNo,
                                                                             InvoiceDate = e.InvoiceDate,
                                                                             DueDate = e.DueDate,
                                                                             PoNo = e.PoNo,
                                                                             Total = e.Total,
                                                                             ImageName = e.ImageName
                                                                         });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    processBillViewModel = processBillViewModel.Where(e => e.PoNo.ToLower().Contains(searchRequest.searchText.ToLower()) || e.VendorName.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                processBillViewModel = processBillViewModel.ApplyFiltering(searchRequest.request.Filters);
                processBillViewModelData.Total = processBillViewModel.Count();
                processBillViewModel = processBillViewModel.ApplySorting(searchRequest.request.Sorts);
                processBillViewModel = processBillViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                processBillViewModelData.Data = processBillViewModel.ToList();
                response.Data = processBillViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetBillProcessList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAllProcessBillList(int pageNumber)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ProcessBillViewModelData processBillViewModelData = new ProcessBillViewModelData();


                var processBills = db.ProcessBill.Where(p => p.Status != (int)StatusEnum.Deleted).ToList();

                //var duplicateProcessBills = processBills
                //            .GroupBy(r => new { r.VendorName, r.Total, r.DueDate })  // Group by fields that define uniqueness
                //            .SelectMany(g =>
                //                g.OrderBy(r => r.ProcessBillId)  // Ensure ordering by ProcessBillId (like ORDER BY ProcessBillId)
                //                .Select((r, index) => new ProcessBillDuplicateViewModel
                //                {
                //                    ProcessBillId = r.ProcessBillId,
                //                    IsDuplicate = index > 0 ? true : false  // Mark as duplicate if it's not the first in the group
                //                }))
                //            //.ToList();

                var duplicateIds = processBills
                                .GroupBy(r => new { r.VendorName, r.Total, r.DueDate })
                                .Where(g => g.Count() > 1)
                                .SelectMany(g => g.OrderBy(r => r.CreatedDate).Skip(1).Select(r => r.ProcessBillId))
                                .ToHashSet(); // Materialize as a HashSet for faster lookups

                var processBillViewModel = (from e in db.ProcessBill
                                            join u in db.Users on e.CreatedBy equals u.ID
                                            where e.Status != (int)StatusEnum.Deleted
                                            orderby e.CreatedDate descending
                                            select new ProcessBillViewModel
                                            {
                                                ProcessBillId = e.ProcessBillId,
                                                BillNo = e.BillNo,
                                                VendorName = e.VendorName,
                                                InvoiceNo = e.InvoiceNo,
                                                InvoiceDate = e.InvoiceDate,
                                                DueDate = e.DueDate,
                                                PoNo = e.PoNo,
                                                Total = e.Total,
                                                ImageName = e.ImageName,
                                                OriginalFileName = e.OriginalFileName,
                                                UploadedBy = u.FirstName + " " + u.LastName,
                                                UploadedDate = e.CreatedDate,
                                                // IsDuplicate = duplicateProcessBills.Any() && duplicateProcessBills.Any(p => p.ProcessBillId == e.ProcessBillId) ? duplicateProcessBills.FirstOrDefault(p => p.ProcessBillId == e.ProcessBillId).IsDuplicate : false
                                                IsDuplicate = duplicateIds.Contains(e.ProcessBillId)
                                            }).ToList();

                processBillViewModelData.Total = processBillViewModel.Count();
                int billsItemPerPage = !string.IsNullOrEmpty(_configuration.GetSection("BillsItemPerPage").Value) ? Convert.ToInt32(_configuration.GetSection("BillsItemPerPage").Value) : 5;
                processBillViewModelData.Data = processBillViewModel.Skip((pageNumber - 1) * billsItemPerPage).Take(billsItemPerPage).ToList();

                response.Data = processBillViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetAllProcessBillList - {ex}");
                return null;
            }
        }

        #region Below SP Used in two Grid
        public ApiResponseModel GetInvoicesReadyToBatchList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                InvoicesReadyToBatchListViewModelData invoicesReadyToBatchListViewModelData = new InvoicesReadyToBatchListViewModelData();
                List<InvoicesReadyToBatchListViewModel> model = new List<InvoicesReadyToBatchListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_InvoicesReadyToBatch")
                    .WithSqlParam("UserId", currentUserId)
                    .WithSqlParam("ApprovedStatus", (int)ApprovedStatusEnum.Approved)
                    .WithSqlParam("ApprovedPendingStatus", (int)ApprovedStatusEnum.Approved)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<InvoicesReadyToBatchListViewModel>().ToList();
                   });
                IQueryable<InvoicesReadyToBatchListViewModel> invoicesReadyToBatchListViewModel = model.AsQueryable<InvoicesReadyToBatchListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower();
                    invoicesReadyToBatchListViewModel = invoicesReadyToBatchListViewModel.Where(e => e.PurchaseOrderNo.Contains(searchText) ||
                    (e.InvoiceNo != null && e.InvoiceNo.ToLower().Contains(searchText)) ||
                    (e.VendorName != null && e.VendorName.ToLower().Contains(searchText)) ||
                     e.InvoiceAmount.ToString().Contains(searchText)
                     );
                }
                invoicesReadyToBatchListViewModel = invoicesReadyToBatchListViewModel.ApplyFiltering(searchRequest.request.Filters);
                invoicesReadyToBatchListViewModelData.Total = invoicesReadyToBatchListViewModel.Count();
                invoicesReadyToBatchListViewModel = invoicesReadyToBatchListViewModel.ApplySorting(searchRequest.request.Sorts);
                invoicesReadyToBatchListViewModel = invoicesReadyToBatchListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                invoicesReadyToBatchListViewModelData.Data = invoicesReadyToBatchListViewModel.ToList();
                response.Data = invoicesReadyToBatchListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetInvoicesReadyToBatchList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetWaitingforApprovalList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                InvoicesReadyToBatchListViewModelData invoicesReadyToBatchListViewModelData = new InvoicesReadyToBatchListViewModelData();
                List<InvoicesReadyToBatchListViewModel> model = new List<InvoicesReadyToBatchListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_InvoicesReadyToBatch")
                    .WithSqlParam("UserId", currentUserId)
                    .WithSqlParam("ApprovedStatus", (int)ApprovedStatusEnum.Pending)
                    .WithSqlParam("ApprovedPendingStatus", (int)ApprovedStatusEnum.Pending)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<InvoicesReadyToBatchListViewModel>().ToList();
                   });
                IQueryable<InvoicesReadyToBatchListViewModel> invoicesReadyToBatchListViewModel = model.AsQueryable<InvoicesReadyToBatchListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower();
                    invoicesReadyToBatchListViewModel = invoicesReadyToBatchListViewModel.Where(e => e.PurchaseOrderNo.Contains(searchText) ||
                    (e.InvoiceNo != null && e.InvoiceNo.ToLower().Contains(searchText)) ||
                    (e.VendorName != null && e.VendorName.ToLower().Contains(searchText)) ||
                     e.InvoiceAmount.ToString().Contains(searchText)
                     );
                }
                invoicesReadyToBatchListViewModel = invoicesReadyToBatchListViewModel.ApplyFiltering(searchRequest.request.Filters);
                invoicesReadyToBatchListViewModelData.Total = invoicesReadyToBatchListViewModel.Count();
                invoicesReadyToBatchListViewModel = invoicesReadyToBatchListViewModel.ApplySorting(searchRequest.request.Sorts);
                invoicesReadyToBatchListViewModel = invoicesReadyToBatchListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                invoicesReadyToBatchListViewModelData.Data = invoicesReadyToBatchListViewModel.ToList();
                response.Data = invoicesReadyToBatchListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetWaitingforApprovalList - {ex}");
                return null;
            }
        }
        #endregion

        public ApiResponseModel GetInvoicesPartiallyPaidList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                InvoicesPartiallyPaidListViewModelData invoicesPartiallyPaidData = new InvoicesPartiallyPaidListViewModelData();
                List<InvoicesPartiallyPaidListViewModel> model = new List<InvoicesPartiallyPaidListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_InvoicesPartiallyPaid")
                    .WithSqlParam("UserId", currentUserId)
                    .WithSqlParam("ApprovedStatus", (int)ApprovedStatusEnum.Approved)
                    .WithSqlParam("ApprovedPendingStatus", (int)ApprovedStatusEnum.Pending)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<InvoicesPartiallyPaidListViewModel>().ToList();
                   });
                IQueryable<InvoicesPartiallyPaidListViewModel> invoicesPartiallyPaid = model.AsQueryable<InvoicesPartiallyPaidListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower();
                    invoicesPartiallyPaid = invoicesPartiallyPaid.Where(e => e.PurchaseOrderNo.Contains(searchText) ||
                    (e.InvoiceNo != null && e.InvoiceNo.ToLower().Contains(searchText)) ||
                    (e.VendorName != null && e.VendorName.ToLower().Contains(searchText)) ||
                     e.InvoiceAmount.ToString().Contains(searchText)
                     );
                }
                invoicesPartiallyPaid = invoicesPartiallyPaid.ApplyFiltering(searchRequest.request.Filters);
                invoicesPartiallyPaidData.Total = invoicesPartiallyPaid.Count();
                invoicesPartiallyPaid = invoicesPartiallyPaid.ApplySorting(searchRequest.request.Sorts);
                invoicesPartiallyPaid = invoicesPartiallyPaid.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                invoicesPartiallyPaidData.Data = invoicesPartiallyPaid.ToList();
                response.Data = invoicesPartiallyPaidData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetInvoicesPartiallyPaidList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetPOComments(Guid poId, bool IsVendorPanel)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<POCommentsViewModel> poCommentsViewModels;
                if (IsVendorPanel)
                {
                    poCommentsViewModels = (from poc in db.PurchaseOrderComments
                                            where poc.PurchaseOrderId == poId
                                            && (poc.UserType == (int)POInvoiceCommentUserTypeEnum.All || poc.UserType == (int)POInvoiceCommentUserTypeEnum.Vendor)
                                            orderby poc.CommentDate descending
                                            select new POCommentsViewModel
                                            {
                                                Id = poc.Id,
                                                PurchaseOrderId = poc.PurchaseOrderId,
                                                CommentDate = poc.CommentDate,
                                                CommentedBy = poc.CommentedBy,
                                                Comments = poc.Comments,
                                                //IsCommentFromAdminPanel = poc.IsCommentFromAdminPanel,
                                            }).ToList();
                }
                else //Admin Panel
                {
                    poCommentsViewModels = (from poc in db.PurchaseOrderComments
                                            where poc.PurchaseOrderId == poId
                                            //&& (poc.UserType == (int)POInvoiceCommentUserTypeEnum.All || poc.UserType == (int)POInvoiceCommentUserTypeEnum.Vendor)
                                            orderby poc.CommentDate descending
                                            select new POCommentsViewModel
                                            {
                                                Id = poc.Id,
                                                PurchaseOrderId = poc.PurchaseOrderId,
                                                CommentDate = poc.CommentDate,
                                                CommentedBy = poc.CommentedBy,
                                                Comments = poc.Comments,
                                                //IsCommentFromAdminPanel = poc.IsCommentFromAdminPanel,
                                            }).ToList();
                }
                if (poCommentsViewModels != null && poCommentsViewModels.Count > 0)
                {
                    response.Data = poCommentsViewModels;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderInvoiceRepo GetPOComments - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel AddPOComment(AddPOCommentRequestViewModel request, string CommentedByName, bool isCommentFromAdminPanel)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //PurchaseOrderInvoice purchaseOrderInvoice = db.PurchaseOrderInvoice.FirstOrDefault(p => p.InvoiceId == request.InvoiceId);
                //if (purchaseOrderInvoice != null)
                //{
                PurchaseOrderComments purchaseOrderComments = new PurchaseOrderComments
                {
                    Id = Guid.NewGuid(),
                    PurchaseOrderId = request.PurchaseOrderId,
                    CommentDate = DateTime.UtcNow,
                    CommentedBy = CommentedByName,
                    Comments = request.Comments,
                    UserType = request.UserType,
                    //IsCommentFromAdminPanel = isCommentFromAdminPanel
                };
                db.PurchaseOrderComments.Add(purchaseOrderComments);
                db.SaveChanges();
                response.Message = $"Add Comment Successfully.";
                response.Data = purchaseOrderComments.Id;
                //}
                //else
                //{
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //    response.Message = "Vendor Invoice not found.So can't add Comment!";
                //}
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderInvoiceRepo AddPOComment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetBilledOutPOInvSectinos(string purchaseOrderId, string invId, string createdUserId = "")
        {
            BilledOutPOInvSectionViewModel bopoinv = new BilledOutPOInvSectionViewModel();
            bopoinv.InvoicePaymentId = invId;
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                POViewModel purchaseOrderViewModel = (from po in db.PurchaseOrder
                                                      where po.PurchaseOrderId.ToString() == purchaseOrderId
                                                      select new POViewModel()
                                                      {
                                                          PurchaseOrderId = po.PurchaseOrderId,
                                                          PurchaseOrderNo = po.PurchaseOrderNo,
                                                          RequestDate = po.RequestDate,
                                                          PORecurringTypeId = po.PORecurringTypeId,
                                                          CustomerId = po.CustomerId,
                                                          CustomerName = db.Customer.Where(x => x.CustomerId == po.CustomerId).Select(x => x.CustomerName).FirstOrDefault(),
                                                          VendorId = po.VendorId,
                                                          VendorName = db.VendorMaster.Where(x => x.Id == po.VendorId).Select(x => x.VendorName).FirstOrDefault(),
                                                          PaymentMethodId = po.PaymentMethodId,
                                                          LeaseLocationId = po.LeaseLocationId,
                                                          BranchLocationId = po.BranchLocationId,
                                                          Description = po.Description,
                                                          SubTotal = po.SubTotal,
                                                          GrandTotal = po.GrandTotal,
                                                          CustomerForemanId = po.CustomerForemanId,
                                                          POName = po.POName,
                                                          PrinterOverrideName = po.PrinterOverrideName,
                                                          ProjectId = po.ProjectId,
                                                          BillingTypeId = po.BillingTypeId,
                                                          SalesTaxId = po.SalesTaxId,
                                                          SalesTaxPercentage = po.SalesTaxPercentage,
                                                          SalesTaxAmount = po.SalesTaxAmount,
                                                          BillingTypeName = db.FieldTicketBilingType.Where(x => x.BilingTypeId == po.BillingTypeId).Select(x => x.BilingTypeName).FirstOrDefault(),
                                                          PORecurringTypeName = db.PORecurringType.Where(x => x.PORecurringTypeId == po.PORecurringTypeId).Select(x => x.PORecurringTypeName).FirstOrDefault(),
                                                          ProjectName = db.Project.Where(x => x.ProjectId == po.ProjectId).Select(x => x.ProjectName).FirstOrDefault(),
                                                          CustomerForeman = db.CustomerForeman.Where(x => x.CustomerForemanId == po.CustomerForemanId).Select(x => x.FirstName + " " + x.LastName).FirstOrDefault(),
                                                          PaymentMethod = db.EquipmentPaymentMethod.Where(x => x.EquipmentPaymentId == po.PaymentMethodId).Select(x => x.PaymentMethodName).FirstOrDefault(),
                                                          LeaseLocation = db.LeaseLocation.Where(x => x.LeaseLocationId == po.LeaseLocationId).Select(x => x.LeaseLocationName).FirstOrDefault(),
                                                          BranchLocation = db.BranchLocation.Where(x => x.BranchId == po.BranchLocationId).Select(x => x.BranchLocationName).FirstOrDefault(),
                                                          SalesTaxName = db.SalesTax.Where(x => x.SalesTaxId == po.SalesTaxId).Select(x => x.SalesTaxName).FirstOrDefault(),
                                                      }).FirstOrDefault();
                if (purchaseOrderViewModel != null)
                {
                    purchaseOrderViewModel.PurchaseOrderDetailViewModels = (from podtl in db.PurchaseOrderDetail
                                                                            join a in db.ItemCode on podtl.ItemCodeId equals a.ItemCodeId
                                                                            join cat in db.ItemCategory on a.ItemCategoryId equals cat.ItemCategoryId into itemCategoryJoin
                                                                            from cat in itemCategoryJoin.DefaultIfEmpty()
                                                                            join uom in db.UOMforCustomerAndVendor on podtl.UOMforCustomerAndVendorId equals uom.Id into uomJoin
                                                                            from uom in uomJoin.DefaultIfEmpty()
                                                                            where podtl.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                                            select new PODetailViewModel()
                                                                            {
                                                                                PurchaseOrderDetailId = podtl.PurchaseOrderDetailId,
                                                                                PurchaseOrderId = podtl.PurchaseOrderId,
                                                                                ItemCodeId = podtl.ItemCodeId.Value,
                                                                                IsRogueAsset = podtl.IsRogueAsset,
                                                                                UOMforCustomerAndVendorId = podtl.UOMforCustomerAndVendorId,
                                                                                UOMName = uom != null ? uom.UnitOfMeasureName : string.Empty,
                                                                                Qty = podtl.Qty,
                                                                                UnitPrice = podtl.UnitPrice,
                                                                                GLCode = podtl.GLCode,
                                                                                Total = podtl.Total,
                                                                                IsBillable = podtl.IsBillable,
                                                                                IsApplyTax = podtl.IsTaxApply,
                                                                                ItemCodeName = a.ItemCodeName,
                                                                                FullyQualifiedCategoryName = cat != null ? cat.FullyQualifiedCategoryName : string.Empty
                                                                            }).ToList();
                    if (purchaseOrderViewModel.PurchaseOrderDetailViewModels != null && purchaseOrderViewModel.PurchaseOrderDetailViewModels.Count > 0)
                    {
                        purchaseOrderViewModel.PurchaseOrderDetailViewModels.ForEach(x => x.IsTaxApply = (from itd in db.ItemTaxRatesDetail
                                                                                                          join itm in db.ItemCode on itd.ItemCodeId equals itm.ItemCodeId
                                                                                                          join tm in db.TaxMaster on itd.TaxId equals tm.TaxId
                                                                                                          where itd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                          && itm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                          && itm.Status == (int)StatusEnum.Active
                                                                                                          && itd.ItemCodeId == x.ItemCodeId
                                                                                                          && itd.VendorId == purchaseOrderViewModel.VendorId
                                                                                                          orderby tm.TaxName
                                                                                                          select tm.TaxId).ToList().Count() > 0 ? "Yes" : "No");
                    }

                    purchaseOrderViewModel.PurchaseOrderTaxDetailRequests = (from potd in db.PurchaseOrderTaxDetail
                                                                             join tm in db.TaxMaster on potd.TaxId equals tm.TaxId
                                                                             where potd.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                                                             orderby tm.TaxName
                                                                             select new PurchaseOrderTaxDetailRequest()
                                                                             {
                                                                                 IsUsed = potd.IsUsed,
                                                                                 TaxId = potd.TaxId,
                                                                                 TaxName = tm.TaxName,
                                                                                 TaxValue = potd.TaxValue,
                                                                             }).ToList();

                    var AsignedToIds = (from am in db.PurchaseOrderAssignToMapping
                                        where am.PurchaseOrderId == purchaseOrderViewModel.PurchaseOrderId
                                        select am.AssignedToId).ToList();
                    string SupervisorsName = "";
                    foreach (Guid selectedValue in AsignedToIds)
                    {
                        var Name = db.Users.Where(x => x.ID == selectedValue).Select(x => x.FirstName + ' ' + x.LastName).FirstOrDefault();
                        SupervisorsName = Name + ", " + SupervisorsName;
                    }

                    purchaseOrderViewModel.SupervisorsName = SupervisorsName;

                    bopoinv.POViewModel = purchaseOrderViewModel;
                    // End PO Details

                    // Start Invoice Details
                    PurchaseOrderInvoiceViewModel purchaseOrderInvoice = (from i in db.PurchaseOrderInvoices
                                                                          join p in db.PurchaseOrder on i.PurchaseOrderId equals p.PurchaseOrderId into aa
                                                                          from p in aa.DefaultIfEmpty()
                                                                          join v in db.VendorMaster on p.VendorId equals v.Id into bb
                                                                          from v in bb.DefaultIfEmpty()
                                                                          where i.InvoiceId.ToString() == invId
                                                                          select new PurchaseOrderInvoiceViewModel()
                                                                          {
                                                                              InvoiceId = i.InvoiceId,
                                                                              VendorId = i.VendorId,
                                                                              PurchaseOrderId = i.PurchaseOrderId.Value,
                                                                              VendorName = i.VendorName,
                                                                              PhoneNo = v.Phone1,
                                                                              Website = v.Web,
                                                                              Email = v.Email,
                                                                              PaymentCycleId = i.PaymentCycleId,
                                                                              PurchaseOrderNo = i.PurchaseOrderNo,
                                                                              BillingAddress = i.BillingAddress,
                                                                              InvoiceDate = i.InvoiceDate,
                                                                              InvoiceNo = i.InvoiceNo,
                                                                              DueDate = i.DueDate,
                                                                              Description = i.Description,
                                                                              SubTotal = i.SubTotal,
                                                                              SalesTaxId = i.SalesTaxId,
                                                                              SalesTaxAmount = i.SalesTaxAmount,
                                                                              SalesTaxPercentage = i.SalesTaxPercentage,
                                                                              TaxTotal = i.TaxTotal,
                                                                              GrandTotal = i.GrandTotal,
                                                                              DiscountType = i.DiscountType,
                                                                              Discount = i.Discount,
                                                                              OrderBy = db.Users.FirstOrDefault(u => u.ID.ToString() == createdUserId).FirstName + " "
                                                                                      + db.Users.FirstOrDefault(u => u.ID.ToString() == createdUserId).LastName,
                                                                              AFE = db.AFENumber
                                                                                  .Where(a => a.CustomerId == p.CustomerId
                                                                                          && a.LeaseLocationIds != null
                                                                                          && a.LeaseLocationIds
                                                                                              .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                                                              .Contains(p.LeaseLocationId.ToString()))
                                                                                  .Select(a => a.AFENumberOrAFEProperty)
                                                                                  .FirstOrDefault(),

                                                                              LeaseLocation = db.LeaseLocation
                                                                                  .Where(a => a.LeaseLocationId == p.LeaseLocationId)
                                                                                  .Select(a => a.LeaseLocationName)
                                                                                  .FirstOrDefault(),

                                                                              Terms = db.PaymentTerms
                                                                                  .Where(pt => pt.id == i.PaymentCycleId)
                                                                                  .Select(pt => pt.name)
                                                                                  .FirstOrDefault(),

                                                                              SalesTaxName = db.SalesTax
                                                                                  .Where(x => x.SalesTaxId == i.SalesTaxId)
                                                                                  .Select(x => x.SalesTaxName)
                                                                                  .FirstOrDefault(),
                                                                          }).FirstOrDefault();


                    if (purchaseOrderInvoice != null)
                    {
                        purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels = (from ind in db.PurchaseOrderInvoiceDetail
                                                                                     join i in db.ItemCode on ind.ItemCodeId equals i.ItemCodeId into aa
                                                                                     from i in aa.DefaultIfEmpty()
                                                                                     join gl in db.EquipmentGLCode on ind.GLCodeId equals gl.EquipmentGLCodeId into bb
                                                                                     from gl in bb.DefaultIfEmpty()
                                                                                     join c in db.Customer on ind.CustomerId equals c.CustomerId into cc
                                                                                     from cst in cc.DefaultIfEmpty()
                                                                                     join d in db.BranchLocation on ind.LocationId equals d.BranchId into dd
                                                                                     from bl in dd.DefaultIfEmpty()
                                                                                     join f in db.ItemClass on ind.ItemClassId equals f.ItemClassId into ff
                                                                                     from ic in ff.DefaultIfEmpty()
                                                                                     join g in db.ItemCategory on i.ItemCategoryId equals g.ItemCategoryId into gg
                                                                                     from cat in gg.DefaultIfEmpty()
                                                                                     where ind.InvoiceId == purchaseOrderInvoice.InvoiceId
                                                                                     orderby ind.LineOrder
                                                                                     select new PurchaseOrderInvoiceDetailViewModel()
                                                                                     {
                                                                                         InvoiceDetailId = ind.InvoiceDetailId,
                                                                                         InvoiceId = ind.InvoiceId,
                                                                                         GLCodeId = ind.GLCodeId,
                                                                                         GLCode = gl.GLCode,
                                                                                         GLName = gl.GLName,
                                                                                         PurchaseOrderDetailId = ind.PurchaseOrderDetailId.Value,
                                                                                         ItemCodeId = ind.ItemCodeId.Value,
                                                                                         ItemCodeName = cat != null ? i.ItemCodeName + "(" + cat.FullyQualifiedCategoryName + ")" : i.ItemCodeName,
                                                                                         ItemCode = i.ItemCodeName,
                                                                                         UOMforCustomerAndVendorId = ind.UOMforCustomerAndVendorId.Value,
                                                                                         UOMName = ind.UOMName,
                                                                                         ServiceStartDate = ind.ServiceStartDate,
                                                                                         ServiceEndDate = ind.ServiceEndDate,
                                                                                         Quantity = ind.Quantity,
                                                                                         UnitPrice = ind.UnitPrice,
                                                                                         Total = ind.Total,
                                                                                         TaxPercentage = 0,
                                                                                         Tax = ind.Tax,
                                                                                         Note = ind.Note,
                                                                                         ItemClassId = ind.ItemClassId,
                                                                                         LocationId = ind.LocationId,
                                                                                         CustomerId = ind.CustomerId,
                                                                                         LineOrder = ind.LineOrder,
                                                                                         BillComLineItemId = ind.BillComLineItemId,
                                                                                         LocationName = bl != null ? bl.BranchLocationName : string.Empty,
                                                                                         CustomerName = cst != null ? cst.CustomerName : string.Empty,
                                                                                         ItemClassName = ic != null ? ic.ItemClassName : string.Empty,
                                                                                         //commented because not found use in view currently
                                                                                         //PurchaseItemDetailQtyViewModel = (from pid in db.PurchaseInvoiceItemDetailQty
                                                                                         //                                  join us in db.Users on pid.ReceivedBy equals us.ID into aa
                                                                                         //                                  from us in aa.DefaultIfEmpty()
                                                                                         //                                  where pid.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId && pid.ItemCodeId == i.ItemCodeId
                                                                                         //                                  orderby pid.ReceivedDate ascending
                                                                                         //                                  select new PurchaseItemDetailQtyViewModel()
                                                                                         //                                  {
                                                                                         //                                      PurchaseOrderId = purchaseOrderInvoice.PurchaseOrderId,
                                                                                         //                                      Id = pid.Id,
                                                                                         //                                      ReceivedBy = pid.ReceivedBy,
                                                                                         //                                      ServiceStartDate = pid.ServiceStartDate,
                                                                                         //                                      ServiceEndDate = pid.ServiceEndDate,
                                                                                         //                                      ReceivedDate = pid.ReceivedDate,
                                                                                         //                                      ItemCodeId = pid.ItemCodeId,
                                                                                         //                                      ReceivedByName = us.FirstName + " " + us.LastName,
                                                                                         //                                  }).ToList(),
                                                                                         IsBillable = ind.JobBillable ?? false
                                                                                     }).ToList();

                        //commented because not found use in view currently
                        //foreach (var recieveQty in purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels)
                        //{
                        //    if (recieveQty.PurchaseItemDetailQtyViewModel == null || recieveQty.PurchaseItemDetailQtyViewModel.Count == 0)
                        //    {
                        //        recieveQty.PurchaseItemDetailQtyViewModel = (from pid in db.PurchaseItemDetailReceivedQty
                        //                                                     join us in db.Users on pid.ReceivedBy equals us.ID
                        //                                                     where pid.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId && pid.ItemCodeId == recieveQty.ItemCodeId
                        //                                                     orderby pid.ReceivedDate ascending
                        //                                                     select new PurchaseItemDetailQtyViewModel()
                        //                                                     {
                        //                                                         PurchaseOrderId = purchaseOrderInvoice.PurchaseOrderId,
                        //                                                         Id = pid.Id,
                        //                                                         ServiceStartDate = pid.ReceivedDate,
                        //                                                         ReceivedBy = pid.ReceivedBy,
                        //                                                         ReceivedDate = pid.ReceivedDate,
                        //                                                         ItemCodeId = pid.ItemCodeId,
                        //                                                         ReceivedByName = us.FirstName + " " + us.LastName,
                        //                                                     }).ToList();
                        //    }
                        //}


                        purchaseOrderInvoice.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>();


                        //this three dorpdown now have its  name so , fill above
                        //var customerList = (from c in db.Customer
                        //                    where c.Status == (int)StatusEnum.Active
                        //                    && !string.IsNullOrEmpty(c.BillComId)
                        //                    orderby c.CustomerName ascending
                        //                    select new SelectListItem()
                        //                    {
                        //                        Text = c.CustomerName,
                        //                        Value = c.CustomerId.ToString(),
                        //                    }).ToList();
                        //var branchLocationList = (from bl in db.BranchLocation
                        //                          where bl.Status == (int)StatusEnum.Active
                        //                          && !string.IsNullOrEmpty(bl.BillComId)
                        //                          orderby bl.BranchLocationName ascending
                        //                          select new SelectListItem()
                        //                          {
                        //                              Text = bl.BranchLocationName,
                        //                              Value = bl.BranchId.ToString(),
                        //                          }).ToList();
                        //var itemClassList = (from ic in db.ItemClass
                        //                     where ic.Status == (int)StatusEnum.Active
                        //                     && !string.IsNullOrEmpty(ic.BillComId)
                        //                     orderby ic.ItemClassName ascending
                        //                     select new SelectListItem()
                        //                     {
                        //                         Text = ic.ItemClassName,
                        //                         Value = ic.ItemClassId.ToString(),
                        //                     }).ToList();
                        //if (purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels != null && purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.Count > 0)
                        //{
                        //    purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfLocation = branchLocationList);
                        //    purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfCustomer = customerList);
                        //    purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfItemClass = itemClassList);
                        //}

                        //int page = 1;
                        //int pageSize = 25;
                        //var items = db.ItemCode.Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false));

                        //var ListOfItemDescription = items
                        //      .OrderBy(dt => dt.ItemDescription)
                        //      .Skip((page - 1) * pageSize)
                        //      .Take(pageSize)
                        //      .Select(dt => new ItemCodeSelectListData
                        //      {
                        //          id = dt.ItemCodeId.ToString(), // Convert GUID to string
                        //          text = dt.ItemDescription
                        //      }).ToList();

                        //purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfItemDescription = ListOfItemDescription);



                        var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId).VendorId;
                        if (vendorId != null)
                        {
                            ////var ListOfItemDescription = (from ic in db.ItemCode
                            ////                             join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                            ////                             where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                            ////                             && pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                            ////                             && ic.Status == (int)StatusEnum.Active
                            ////                             && pci.VendorId == vendorId
                            ////                             select new SelectListItem()
                            ////                             {
                            ////                                 Text = ic.ItemDescription,
                            ////                                 Value = ic.ItemCodeId.ToString(),
                            ////                             }).Distinct().ToList();

                            var ListOfUOMVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                   join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                                   from uomt in bb.DefaultIfEmpty()
                                                   where uomcv.Status == (int)StatusEnum.Active
                                                  && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                  && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                  && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                                   orderby uomcv.CreatedDate
                                                   select new SelectListItem()
                                                   {
                                                       Text = uomcv.UnitOfMeasureName,
                                                       Value = uomcv.Id.ToString(),
                                                   }).ToList();
                            if (purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels != null && purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.Count > 0)
                            {
                                ////purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfItemDescription = ListOfItemDescription);
                                purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfUOMVendor = ListOfUOMVendor);
                            }
                        }
                    }

                    bopoinv.INVViewModel = purchaseOrderInvoice;

                    // End Invoice Details

                    // Start Billed Out

                    // One Invoice Multiple Items.
                    var POInv = db.PurchaseOrderInvoiceDetail.Where(x => x.InvoiceId.ToString() == invId).ToList();

                    List<BilledOutTicket> bot = new List<BilledOutTicket>();

                    if (POInv != null && POInv.Count > 0)
                    {
                        foreach (var item in POInv)
                        {
                            var JTFleet = (from jf in db.JobTicketFleetDetail
                                           join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                           join ic in db.ItemCode on jf.FleetId equals ic.ItemCodeId
                                           where jf.PurchaseOrderId.ToString() == purchaseOrderId && jf.FleetId == item.ItemCodeId
                                           select new BilledOutTicket
                                           {
                                               TicketDate = jt.JobDate,
                                               TicketNo = jt.JobTicketNo,
                                               JobTicketId = jt.JobTicketId,
                                               Item = ic.ItemCodeName,
                                               InvoiceTotal = item.Total,
                                               ItemBillaleTotal = jf.Amount,
                                               ItemTax = item.Tax
                                           }).ToList();

                            var JTEQuip = (from jf in db.JobTicketEquipmentsDetail
                                           join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                           join ic in db.ItemCode on jf.EquipmentId equals ic.ItemCodeId
                                           where jf.PurchaseOrderId.ToString() == purchaseOrderId && jf.EquipmentId == item.ItemCodeId
                                           select new BilledOutTicket
                                           {
                                               TicketDate = jt.JobDate,
                                               TicketNo = jt.JobTicketNo,
                                               JobTicketId = jt.JobTicketId,
                                               Item = ic.ItemCodeName,
                                               InvoiceTotal = item.Total,
                                               ItemBillaleTotal = jf.Amount,
                                               ItemTax = item.Tax

                                           }).ToList();

                            var JTHaul = (from jf in db.JobTicketHaulDetail
                                          join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                          join ic in db.ItemCode on jf.HaulId equals ic.ItemCodeId
                                          where jf.PurchaseOrderId.ToString() == purchaseOrderId && jf.HaulId == item.ItemCodeId
                                          select new BilledOutTicket
                                          {
                                              TicketDate = jt.JobDate,
                                              TicketNo = jt.JobTicketNo,
                                              JobTicketId = jt.JobTicketId,
                                              Item = ic.ItemCodeName,
                                              InvoiceTotal = item.Total,
                                              ItemBillaleTotal = jf.Amount,
                                              ItemTax = item.Tax

                                          }).ToList();

                            var JTMaterial = (from jf in db.JobTicketMaterialDetail
                                              join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                              join ic in db.ItemCode on jf.MaterialId equals ic.ItemCodeId
                                              where jf.PurchaseOrderId.ToString() == purchaseOrderId && jf.MaterialId == item.ItemCodeId
                                              select new BilledOutTicket
                                              {
                                                  TicketDate = jt.JobDate,
                                                  TicketNo = jt.JobTicketNo,
                                                  JobTicketId = jt.JobTicketId,
                                                  Item = ic.ItemCodeName,
                                                  InvoiceTotal = item.Total,
                                                  ItemBillaleTotal = jf.Amount,
                                                  ItemTax = item.Tax

                                              }).ToList();

                            var JTService = (from jf in db.JobTicketServiceDetail
                                             join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                             join ic in db.ItemCode on jf.ServiceId equals ic.ItemCodeId
                                             where jf.PurchaseOrderId.ToString() == purchaseOrderId && jf.ServiceId == item.ItemCodeId
                                             select new BilledOutTicket
                                             {
                                                 TicketDate = jt.JobDate,
                                                 TicketNo = jt.JobTicketNo,
                                                 JobTicketId = jt.JobTicketId,
                                                 Item = ic.ItemCodeName,
                                                 InvoiceTotal = item.Total,
                                                 ItemBillaleTotal = jf.Amount,
                                                 ItemTax = item.Tax

                                             }).ToList();

                            var FinalList = JTFleet.Concat(JTEQuip).Concat(JTHaul).Concat(JTMaterial).Concat(JTService).ToList();

                            bot.AddRange(FinalList);
                        }
                    }
                    else
                    {
                        decimal zeroval = 0;
                        var JTFleet = (from jf in db.JobTicketFleetDetail
                                       join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                       join ic in db.ItemCode on jf.FleetId equals ic.ItemCodeId
                                       where jf.PurchaseOrderId.ToString() == purchaseOrderId
                                       select new BilledOutTicket
                                       {
                                           TicketDate = jt.JobDate,
                                           TicketNo = jt.JobTicketNo,
                                           JobTicketId = jt.JobTicketId,
                                           Item = ic.ItemCodeName,
                                           InvoiceTotal = zeroval,
                                           ItemBillaleTotal = jf.Amount,
                                           ItemTax = zeroval
                                       }).ToList();

                        var JTEQuip = (from jf in db.JobTicketEquipmentsDetail
                                       join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                       join ic in db.ItemCode on jf.EquipmentId equals ic.ItemCodeId
                                       where jf.PurchaseOrderId.ToString() == purchaseOrderId
                                       select new BilledOutTicket
                                       {
                                           TicketDate = jt.JobDate,
                                           TicketNo = jt.JobTicketNo,
                                           JobTicketId = jt.JobTicketId,
                                           Item = ic.ItemCodeName,
                                           InvoiceTotal = zeroval,
                                           ItemBillaleTotal = jf.Amount,
                                           ItemTax = zeroval

                                       }).ToList();

                        var JTHaul = (from jf in db.JobTicketHaulDetail
                                      join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                      join ic in db.ItemCode on jf.HaulId equals ic.ItemCodeId
                                      where jf.PurchaseOrderId.ToString() == purchaseOrderId
                                      select new BilledOutTicket
                                      {
                                          TicketDate = jt.JobDate,
                                          TicketNo = jt.JobTicketNo,
                                          JobTicketId = jt.JobTicketId,
                                          Item = ic.ItemCodeName,
                                          InvoiceTotal = zeroval,
                                          ItemBillaleTotal = jf.Amount,
                                          ItemTax = zeroval

                                      }).ToList();

                        var JTMaterial = (from jf in db.JobTicketMaterialDetail
                                          join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                          join ic in db.ItemCode on jf.MaterialId equals ic.ItemCodeId
                                          where jf.PurchaseOrderId.ToString() == purchaseOrderId
                                          select new BilledOutTicket
                                          {
                                              TicketDate = jt.JobDate,
                                              TicketNo = jt.JobTicketNo,
                                              JobTicketId = jt.JobTicketId,
                                              Item = ic.ItemCodeName,
                                              InvoiceTotal = zeroval,
                                              ItemBillaleTotal = jf.Amount,
                                              ItemTax = zeroval

                                          }).ToList();

                        var JTService = (from jf in db.JobTicketServiceDetail
                                         join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                         join ic in db.ItemCode on jf.ServiceId equals ic.ItemCodeId
                                         where jf.PurchaseOrderId.ToString() == purchaseOrderId
                                         select new BilledOutTicket
                                         {
                                             TicketDate = jt.JobDate,
                                             TicketNo = jt.JobTicketNo,
                                             JobTicketId = jt.JobTicketId,
                                             Item = ic.ItemCodeName,
                                             InvoiceTotal = zeroval,
                                             ItemBillaleTotal = jf.Amount,
                                             ItemTax = zeroval

                                         }).ToList();

                        var FinalList = JTFleet.Concat(JTEQuip).Concat(JTHaul).Concat(JTMaterial).Concat(JTService).ToList();

                        bot.AddRange(FinalList);
                    }

                    if (bot.Count() > 0)
                    {
                        var invoiceSum = bot.GroupBy(s => new { s.Item })
                                             .Select(g => new
                                             {
                                                 item = g.Key.Item,
                                                 //TicketNo = g.Key.TicketNo,
                                                 TicketTotal = g.Count(),
                                                 InvTotal = g.FirstOrDefault().InvoiceTotal,
                                                 //InvTotal = g.Sum(x => x.InvoiceTotal),
                                             }).ToList();

                        foreach (var item in invoiceSum)
                        {
                            foreach (var subitem in bot)
                            {
                                if (subitem.Item == item.item) //subitem.TicketNo == item.TicketNo && 
                                {
                                    if (item.InvTotal == 0 || item.TicketTotal == 0)
                                    {
                                        subitem.ItemCost = 0;
                                    }
                                    else
                                    {
                                        subitem.ItemCost = item.InvTotal / item.TicketTotal;
                                    }
                                    if (subitem.ItemBillaleTotal == 0 || subitem.ItemCost == 0)
                                    {
                                        subitem.ProfitMargin = 0;
                                        subitem.Markup = 0;
                                    }
                                    else
                                    {
                                        subitem.ProfitMargin = ((subitem.ItemBillaleTotal - subitem.ItemCost) / subitem.ItemBillaleTotal) * 100;
                                        subitem.Markup = ((subitem.ItemBillaleTotal - subitem.ItemCost) / subitem.ItemCost) * 100;
                                    }
                                }
                            }
                        }
                    }

                    bopoinv.BilledOutViewModel = bot;

                    // End Billed Out

                    // Start Summary Tabs 

                    BilledOutSummary bos = new BilledOutSummary();

                    if (bot.Count() > 0)
                    {
                        var TotalJTBilledout = bot.Sum(x => x.ItemBillaleTotal);
                        var InvoiceTotal = purchaseOrderInvoice != null ? purchaseOrderInvoice.GrandTotal : 0;

                        bos.TotalTicketBilledOut = TotalJTBilledout;
                        bos.InvoiceTotal = InvoiceTotal;

                        if (TotalJTBilledout == 0 || InvoiceTotal == 0)
                        {
                            bos.ProfitMargin = 0;
                            bos.MarkUp = 0;
                        }
                        else
                        {
                            bos.ProfitMargin = ((TotalJTBilledout - bos.InvoiceTotal) / TotalJTBilledout) * 100;
                            bos.MarkUp = ((TotalJTBilledout - bos.InvoiceTotal) / bos.InvoiceTotal) * 100;
                        }

                        bos.TicketTotal = (from jtpom in db.JobTicketsPOMapping
                                           join jt in db.JobTicket on jtpom.JobTicketId equals jt.JobTicketId
                                           join po in db.PurchaseOrder on jtpom.PurchaseOrderId equals po.PurchaseOrderId
                                           where po.PurchaseOrderId.ToString() == purchaseOrderId
                                           select jt.JobTicketNo).Distinct().Count();
                    }
                    else
                    {
                        bos.TotalTicketBilledOut = 0;
                        bos.InvoiceTotal = 0;
                        bos.ProfitMargin = 0;
                        bos.MarkUp = 0;
                        bos.TicketTotal = 0;
                    }

                    bopoinv.SummaryModel = bos;

                    // End Summary Tabs

                    //bopoinv.POInvoicePaymentInfoViewModel = (from b in db.POInvoicePaymentInfo
                    //                                         where b.PurchaseOrderId.ToString() == purchaseOrderId && b.InvoiceDetailId.ToString() == invId
                    //                                         && b.Status != (int)StatusEnum.Deleted
                    //                                         orderby b.CreatedDate descending
                    //                                         select new POInvoicePaymentInfoViewModel
                    //                                         {
                    //                                             PaymentInfoId = b.PaymentInfoId,
                    //                                             InvoiceDetailId = b.InvoiceDetailId,
                    //                                             PurchaseOrderId = b.PurchaseOrderId,
                    //                                             Amount = b.Amount,
                    //                                             ApprovedBy = b.ApprovedBy,
                    //                                             ApprovedStatus = b.ApprovedStatus,
                    //                                             ConfirmationNo = b.ConfirmationNo,
                    //                                             CreatedBy = b.CreatedBy,
                    //                                             CreatedDate = b.CreatedDate,
                    //                                             DueDate = b.DueDate,
                    //                                             PaymentDate = b.PaymentDate,
                    //                                             PaymentMethodId = b.PaymentMethodId,
                    //                                             ReferenceNumber = b.ReferenceNumber,
                    //                                             RejectReason = b.RejectReason,
                    //                                             Status = b.Status,
                    //                                             UpdatedBy = b.UpdatedBy,
                    //                                             UpdatedDate = b.UpdatedDate,
                    //                                             PaymentMethod = (from ru in db.EquipmentPaymentMethod
                    //                                                              join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                    //                                                              where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Invoice" && ru.EquipmentPaymentId == b.PaymentMethodId
                    //                                                              select ru.PaymentMethodName).FirstOrDefault()
                    //                                         }).ToList();
                    response.Data = bopoinv;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PuchaseOrderRepo GetBilledOutPOInvSectinos - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel AddPOReceiveItem(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId);
                if (purchaseOrder != null)
                {
                    List<CustomPOItemListViewModel> customPOItemListViewModels = (from pod in db.PurchaseOrderDetail
                                                                                  join ic in db.ItemCode on pod.ItemCodeId equals ic.ItemCodeId
                                                                                  where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.Status == (int)StatusEnum.Active
                                                                                  where pod.PurchaseOrderId == purchaseOrder.PurchaseOrderId
                                                                                  select new CustomPOItemListViewModel()
                                                                                  {
                                                                                      ItemDescription = ic.ItemName,
                                                                                      ItemCodeId = ic.ItemCodeId,
                                                                                      TotalQty = pod.Qty,
                                                                                      RemainingQty = pod.Qty - (from pods in db.PurchaseOrderReceiveItemsDetail
                                                                                                                join pord in db.PurchaseOrderReceiveItems on pods.POReceiveItemId equals pord.Id
                                                                                                                where (pord.PurchaseOrderId == pod.PurchaseOrderId && pods.ItemCodeId == ic.ItemCodeId || pods == null || pord == null)
                                                                                                                select new
                                                                                                                {
                                                                                                                    qty = pods != null ? pods.ReceiveQty : 0
                                                                                                                })
                                                                                                                 .DefaultIfEmpty().Sum(p => p.qty),
                                                                                      QtyRemaining = pod.Qty - (from pods in db.PurchaseOrderReceiveItemsDetail
                                                                                                                join pord in db.PurchaseOrderReceiveItems on pods.POReceiveItemId equals pord.Id
                                                                                                                where
                                                                                                                //pods.POReceiveItemId != POReceiveItemId &&
                                                                                                                (pord.PurchaseOrderId == pod.PurchaseOrderId && pods.ItemCodeId == ic.ItemCodeId || pods == null || pord == null)
                                                                                                                select new
                                                                                                                {
                                                                                                                    qty = pods != null ? pods.ReceiveQty : 0
                                                                                                                })
                                                                                                                 .DefaultIfEmpty().Sum(p => p.qty),

                                                                                  }).ToList();
                    response.Data = customPOItemListViewModels;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AddPOReceiveItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public async Task<ApiResponseModel> SaveInvoiceAttachement(AttachmentRequest attachmentUploadViewModels)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();

                bool IsSyncWithbillCom = false;
                string SyncbillAttach = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCBillAttachements")?.Value;
                IsSyncWithbillCom = !string.IsNullOrEmpty(SyncbillAttach) ?
                                        bool.Parse(SyncbillAttach) : false;

                var billComId = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == attachmentUploadViewModels.InvoiceId)?.BillComId;

                foreach (var item in attachmentUploadViewModels.AttachmentUpload)
                {
                    PurchaseOrderInvoiceAttachement purchaseOrderInvoiceAttachement = new PurchaseOrderInvoiceAttachement();
                    purchaseOrderInvoiceAttachement.BillComId = billComId;

                    MemoryStream ms = new MemoryStream();
                    item.File.CopyTo(ms);
                    byte[] fileBytes = ms.ToArray();
                    string base64 = Convert.ToBase64String(fileBytes);
                    string imageBase64 = base64;
                    ms.Dispose();

                    if (IsSyncWithbillCom) // solo to bill com 
                    {
                        var billcomattcres = await _billDotComRepo.CreateOrUpdateAttachementSoloToBillCom(attachmentUploadViewModels.InvoiceId, item);
                        if (billcomattcres != null)
                        {
                            purchaseOrderInvoiceAttachement.BillComUploadedId = billcomattcres.uploadId != null ? billcomattcres.uploadId : null;
                            //purchaseOrderInvoiceAttachement.CreatedDate = billcomattcres.CreatedTime != null && billcomattcres.CreatedTime != DateTime.MinValue ? billcomattcres.CreatedTime.ToUniversalTime() : DateTime.Now;
                        }
                        purchaseOrderInvoiceAttachement.BillComUploadedStatus = "IN_PROGRESS";
                    }

                    //string name = billcomattcres!=null && billcomattcres.Name!=null? billcomattcres.Name: Guid.NewGuid().ToString();

                    string name = Guid.NewGuid().ToString();
                    string savedImageName = doc.SaveImage(imageBase64, ImageTypeEnum.POInvoiceAttachement, name, _hostingEnvironment, ImageSendType.Base64);

                    purchaseOrderInvoiceAttachement.UniqueFileName = savedImageName;
                    purchaseOrderInvoiceAttachement.Id = Guid.NewGuid();
                    purchaseOrderInvoiceAttachement.PurchaseOrderInvoiceId = attachmentUploadViewModels.InvoiceId;
                    purchaseOrderInvoiceAttachement.FileName = item.File.FileName;
                    purchaseOrderInvoiceAttachement.CreatedDate = DateTime.Now;
                    db.PurchaseOrderInvoiceAttachement.Add(purchaseOrderInvoiceAttachement);
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo SaveInvoiceAttachement - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bill Attachement {CommonString.SaveFailedMsg}";
            }
            return response;
        }


        public ApiResponseModel SavePOInvoiceAttachements(AttachmentRequest attachmentUploadViewModels)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();

                foreach (var item in attachmentUploadViewModels.AttachmentUpload)
                {
                    PurchaseOrderInvoiceAttachement purchaseOrderInvoiceAttachement = new PurchaseOrderInvoiceAttachement();
                    MemoryStream ms = new MemoryStream();
                    item.File.CopyTo(ms);
                    byte[] fileBytes = ms.ToArray();
                    string base64 = Convert.ToBase64String(fileBytes);
                    string imageBase64 = base64;
                    ms.Dispose();

                    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item.File.FileName);

                    string name = $"{fileNameWithoutExtension}_{DateTime.Now.Ticks}";

                    string savedImageName = doc.SaveImage(imageBase64, ImageTypeEnum.POInvoiceAttachement, name, _hostingEnvironment, ImageSendType.Base64);

                    purchaseOrderInvoiceAttachement.UniqueFileName = savedImageName;
                    purchaseOrderInvoiceAttachement.Id = Guid.NewGuid();
                    purchaseOrderInvoiceAttachement.PurchaseOrderInvoiceId = attachmentUploadViewModels.InvoiceId;
                    purchaseOrderInvoiceAttachement.FileName = item.File.FileName;
                    purchaseOrderInvoiceAttachement.CreatedDate = DateTime.Now;
                    db.PurchaseOrderInvoiceAttachement.Add(purchaseOrderInvoiceAttachement);
                }
                db.SaveChanges();
                response.Message = $"Bill Attachements {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo SaveInvoiceAttachement - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bill Attachement {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel SavePOReceiveItem(PurchaseOrderReceiveItemsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    PurchaseOrderReceiveItems purchaseOrderReceiveItems;
                    purchaseOrderReceiveItems = db.PurchaseOrderReceiveItems.FirstOrDefault(p => p.Id == request.Id);
                    if (purchaseOrderReceiveItems != null)
                    {
                        purchaseOrderReceiveItems.PurchaseOrderId = request.PurchaseOrderId;
                        purchaseOrderReceiveItems.InvoiceId = request.InvoiceId;
                        purchaseOrderReceiveItems.ReceiptNo = request.ReceiptNo;
                        purchaseOrderReceiveItems.ReceiveDate = request.ReceiveDate;
                        purchaseOrderReceiveItems.Status = (int)StatusEnum.Active;
                        purchaseOrderReceiveItems.UpdatedBy = request.UpdatedBy;
                        purchaseOrderReceiveItems.UpdatedDate = request.UpdatedDate;

                        if (request.File != null && purchaseOrderReceiveItems.FileName.Length > 0)
                        {
                            //Delete old Image
                            doc.DeleteImage(purchaseOrderReceiveItems.FileName, ImageTypeEnum.POReceiveItemDocument, _hostingEnvironment);

                            //Insert New Image
                            MemoryStream ms = new MemoryStream();
                            request.File.CopyTo(ms);
                            byte[] fileBytes = ms.ToArray();
                            string base64 = Convert.ToBase64String(fileBytes);
                            string imageBase64 = base64;
                            ms.Dispose();

                            string name = Guid.NewGuid().ToString();
                            string savedImageName = doc.SaveImage(imageBase64, ImageTypeEnum.POReceiveItemDocument, name, _hostingEnvironment, ImageSendType.Base64);

                            purchaseOrderReceiveItems.FileName = savedImageName;
                            purchaseOrderReceiveItems.DisplayName = request.DisplayName;
                        }
                        db.SaveChanges();

                        #region Delete Old deleted records in PurchaseOrderReceiveItemsDetail
                        List<PurchaseOrderReceiveItemsDetail> oldPurchaseOrderReceiveItemsDetails = db.PurchaseOrderReceiveItemsDetail.Where(p => p.POReceiveItemId == purchaseOrderReceiveItems.Id).ToList();
                        List<Guid> newPORecDetailIds = request.PurchaseOrderReceiveItems.Select(p => p.Id).ToList();
                        List<PurchaseOrderReceiveItemsDetail> deletePurchaseOrderReceiveItemsDetailList = oldPurchaseOrderReceiveItemsDetails.Where(p => !newPORecDetailIds.Any(u => u == p.Id)).ToList();
                        if (deletePurchaseOrderReceiveItemsDetailList != null && deletePurchaseOrderReceiveItemsDetailList.Count > 0)
                        {
                            db.PurchaseOrderReceiveItemsDetail.RemoveRange(deletePurchaseOrderReceiveItemsDetailList);
                        }

                        #endregion

                        #region Update Record in PurchaseOrderReceiveItemsDetail

                        List<Guid> oldPORecDetailIds = oldPurchaseOrderReceiveItemsDetails.Select(p => p.Id).ToList();
                        List<PurchaseOrderReceiveItemsDetailViewModel> updatePOReceiveItemsDetail = request.PurchaseOrderReceiveItems.Where(p => p.Id != Guid.Empty && oldPORecDetailIds.Contains(p.Id)).ToList();
                        foreach (var item in updatePOReceiveItemsDetail)
                        {
                            //var ttlQty = (from pid in db.PurchaseOrderReceiveItemsDetail
                            //              join pi in db.PurchaseOrderReceiveItems on pid.POReceiveItemId equals pi.Id
                            //              where pid.ItemCodeId == item.ItemCodeId && pi.PurchaseOrderId == request.PurchaseOrderId && pid.Id != item.Id
                            //              select new
                            //              {
                            //                  TotalQty = pid.TotalQty,
                            //                  ReceiveQty = pid.ReceiveQty
                            //              }).ToList();
                            //if (ttlQty != null && ttlQty.Count > 0)
                            //{
                            //    if (item.ReceiveQty > (ttlQty.FirstOrDefault().TotalQty - ttlQty.Sum(p => p.ReceiveQty)))
                            //    {
                            //        var ItemName = db.ItemCode.Where(p => p.ItemCodeId == item.ItemCodeId).FirstOrDefault().ItemDescription;
                            //        transaction.Rollback();
                            //        response.Code = (int)HttpStatusCode.BadRequest;
                            //        response.Message = $"Total received quantity should be less than or equal to total quantity for {ItemName}.";
                            //        return response;
                            //    }
                            //}
                            var totalQty = (from pod in db.PurchaseOrderDetail
                                            join ic in db.ItemCode on pod.ItemCodeId equals ic.ItemCodeId
                                            where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.Status == (int)StatusEnum.Active
                                            where pod.ItemCodeId == item.ItemCodeId && pod.PurchaseOrderId == request.PurchaseOrderId
                                            select new CustomPOItemListViewModel()
                                            {
                                                ItemDescription = ic.ItemName,
                                                ItemCodeId = ic.ItemCodeId,
                                                TotalQty = pod.Qty,
                                                RemainingQty = pod.Qty - (from pods in db.PurchaseOrderReceiveItemsDetail
                                                                          join pord in db.PurchaseOrderReceiveItems on pods.POReceiveItemId equals pord.Id
                                                                          where (pods.Id != item.Id && pord.PurchaseOrderId == pod.PurchaseOrderId && pods.ItemCodeId == ic.ItemCodeId || pods == null || pord == null)
                                                                          select new
                                                                          {
                                                                              qty = pods != null ? pods.ReceiveQty : 0
                                                                          })
                                                                           .DefaultIfEmpty().Sum(p => p.qty)
                                            }).FirstOrDefault();

                            //var ttlQty = (from pid in db.PurchaseOrderReceiveItemsDetail
                            //              join pi in db.PurchaseOrderReceiveItems on pid.POReceiveItemId equals pi.Id
                            //              where pid.ItemCodeId == item.ItemCodeId && pi.PurchaseOrderId == request.PurchaseOrderId
                            //              select new
                            //              {
                            //                  TotalQty = pid.TotalQty,
                            //                  ReceiveQty = pid.ReceiveQty
                            //              }).ToList();
                            if (totalQty != null/* && ttlQty.Count > 0*/)
                            {
                                if (item.ReceiveQty > (totalQty.RemainingQty))
                                {
                                    var ItemName = db.ItemCode.Where(p => p.ItemCodeId == item.ItemCodeId).FirstOrDefault().ItemDescription;
                                    transaction.Rollback();
                                    response.Code = (int)HttpStatusCode.BadRequest;
                                    response.Message = $"Total received quantity should be less than or equal to total quantity for {ItemName}.";
                                    return response;
                                }
                            }

                            var updatePOReceiveItem = db.PurchaseOrderReceiveItemsDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updatePOReceiveItem != null)
                            {
                                //updatePOReceiveItem.Id = Guid.NewGuid();
                                updatePOReceiveItem.ItemCodeId = item.ItemCodeId;
                                updatePOReceiveItem.ReceiveQty = item.ReceiveQty;
                                updatePOReceiveItem.TotalQty = item.TotalQty;
                            }
                        }

                        #endregion

                        #region New Record Insert in PurchaseOrderReceiveItemsDetail
                        List<PurchaseOrderReceiveItemsDetail> PurchaseOrderReceiveItemsDetails = new List<PurchaseOrderReceiveItemsDetail>();
                        List<PurchaseOrderReceiveItemsDetailViewModel> insertPOReceiveItemsDetail = request.PurchaseOrderReceiveItems.Where(p => p.Id == Guid.Empty).ToList();

                        foreach (var item in insertPOReceiveItemsDetail)
                        {
                            var totalQty = (from pod in db.PurchaseOrderDetail
                                            join ic in db.ItemCode on pod.ItemCodeId equals ic.ItemCodeId
                                            where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.Status == (int)StatusEnum.Active
                                            where pod.ItemCodeId == item.ItemCodeId && pod.PurchaseOrderId == request.PurchaseOrderId
                                            select new CustomPOItemListViewModel()
                                            {
                                                ItemDescription = ic.ItemName,
                                                ItemCodeId = ic.ItemCodeId,
                                                TotalQty = pod.Qty,
                                                RemainingQty = pod.Qty - (from pods in db.PurchaseOrderReceiveItemsDetail
                                                                          join pord in db.PurchaseOrderReceiveItems on pods.POReceiveItemId equals pord.Id
                                                                          where (pord.PurchaseOrderId == pod.PurchaseOrderId && pods.ItemCodeId == ic.ItemCodeId || pods == null || pord == null)
                                                                          select new
                                                                          {
                                                                              qty = pods != null ? pods.ReceiveQty : 0
                                                                          })
                                                                           .DefaultIfEmpty().Sum(p => p.qty)
                                            }).FirstOrDefault();

                            //var ttlQty = (from pid in db.PurchaseOrderReceiveItemsDetail
                            //              join pi in db.PurchaseOrderReceiveItems on pid.POReceiveItemId equals pi.Id
                            //              where pid.ItemCodeId == item.ItemCodeId && pi.PurchaseOrderId == request.PurchaseOrderId
                            //              select new
                            //              {
                            //                  TotalQty = pid.TotalQty,
                            //                  ReceiveQty = pid.ReceiveQty
                            //              }).ToList();
                            if (totalQty != null/* && ttlQty.Count > 0*/)
                            {
                                if (item.ReceiveQty > (totalQty.RemainingQty))
                                {
                                    var ItemName = db.ItemCode.Where(p => p.ItemCodeId == item.ItemCodeId).FirstOrDefault().ItemDescription;
                                    transaction.Rollback();
                                    response.Code = (int)HttpStatusCode.BadRequest;
                                    response.Message = $"Total received quantity should be less than or equal to total quantity for {ItemName}.";
                                    return response;
                                }
                            }
                            PurchaseOrderReceiveItemsDetail purchaseOrderReceiveItemsDetail = new PurchaseOrderReceiveItemsDetail();
                            purchaseOrderReceiveItemsDetail.Id = Guid.NewGuid();
                            purchaseOrderReceiveItemsDetail.ItemCodeId = item.ItemCodeId;
                            purchaseOrderReceiveItemsDetail.POReceiveItemId = purchaseOrderReceiveItems.Id;
                            purchaseOrderReceiveItemsDetail.ReceiveQty = item.ReceiveQty;
                            purchaseOrderReceiveItemsDetail.TotalQty = item.TotalQty;
                            PurchaseOrderReceiveItemsDetails.Add(purchaseOrderReceiveItemsDetail);
                        }
                        //List<PurchaseOrderReceiveItemsDetail> PurchaseOrderReceiveItemsDetails = request.PurchaseOrderReceiveItems.Select(p => new PurchaseOrderReceiveItemsDetail
                        //{
                        //    Id = Guid.NewGuid(),
                        //    ItemCodeId = p.ItemCodeId,
                        //    POReceiveItemId = purchaseOrderReceiveItems.Id,
                        //    ReceiveQty = p.ReceiveQty,
                        //    TotalQty = p.TotalQty
                        //}).ToList();
                        if (PurchaseOrderReceiveItemsDetails != null && PurchaseOrderReceiveItemsDetails.Count > 0)
                        {
                            db.PurchaseOrderReceiveItemsDetail.AddRange(PurchaseOrderReceiveItemsDetails);
                        }
                        db.SaveChanges();

                        #endregion

                    }
                    else
                    {
                        purchaseOrderReceiveItems = new PurchaseOrderReceiveItems();
                        purchaseOrderReceiveItems.PurchaseOrderId = request.PurchaseOrderId;
                        purchaseOrderReceiveItems.InvoiceId = request.InvoiceId;
                        purchaseOrderReceiveItems.ReceiptNo = request.ReceiptNo;
                        purchaseOrderReceiveItems.ReceiveDate = request.ReceiveDate;
                        purchaseOrderReceiveItems.Status = (int)StatusEnum.Active;
                        purchaseOrderReceiveItems.CreatedBy = request.CreatedBy;
                        purchaseOrderReceiveItems.CreatedDate = request.CreatedDate;

                        if (request.File != null && request.File.FileName.Length > 0)
                        {
                            MemoryStream ms = new MemoryStream();
                            request.File.CopyTo(ms);
                            byte[] fileBytes = ms.ToArray();
                            string base64 = Convert.ToBase64String(fileBytes);
                            string imageBase64 = base64;
                            ms.Dispose();

                            string name = Guid.NewGuid().ToString();
                            string savedImageName = doc.SaveImage(imageBase64, ImageTypeEnum.POReceiveItemDocument, name, _hostingEnvironment, ImageSendType.Base64);

                            purchaseOrderReceiveItems.FileName = savedImageName;
                            purchaseOrderReceiveItems.DisplayName = request.DisplayName;
                        }
                        db.PurchaseOrderReceiveItems.Add(purchaseOrderReceiveItems);
                        db.SaveChanges();
                        List<PurchaseOrderReceiveItemsDetail> PurchaseOrderReceiveItemsDetails = new List<PurchaseOrderReceiveItemsDetail>();
                        foreach (var item in request.PurchaseOrderReceiveItems)
                        {
                            //var ttlQty = (from pid in db.PurchaseOrderReceiveItemsDetail
                            //              join pi in db.PurchaseOrderReceiveItems on pid.POReceiveItemId equals pi.Id
                            //              where pid.ItemCodeId == item.ItemCodeId && pi.PurchaseOrderId == request.PurchaseOrderId
                            //              select new
                            //              {
                            //                  TotalQty = pid.TotalQty,
                            //                  ReceiveQty = pid.ReceiveQty
                            //              }).ToList();
                            //if (ttlQty != null && ttlQty.Count > 0)
                            //{
                            //    if (item.ReceiveQty > (ttlQty.FirstOrDefault().TotalQty - ttlQty.Sum(p => p.ReceiveQty)))
                            //    {
                            //        var ItemName = db.ItemCode.Where(p => p.ItemCodeId == item.ItemCodeId).FirstOrDefault().ItemDescription;
                            //        transaction.Rollback();
                            //        response.Code = (int)HttpStatusCode.BadRequest;
                            //        response.Message = $"Total received quantity should be less than or equal to total quantity for {ItemName}.";
                            //        return response;
                            //    }
                            //}
                            var totalQty = (from pod in db.PurchaseOrderDetail
                                            join ic in db.ItemCode on pod.ItemCodeId equals ic.ItemCodeId
                                            where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.Status == (int)StatusEnum.Active
                                            where pod.ItemCodeId == item.ItemCodeId && pod.PurchaseOrderId == request.PurchaseOrderId
                                            select new CustomPOItemListViewModel()
                                            {
                                                ItemDescription = ic.ItemName,
                                                ItemCodeId = ic.ItemCodeId,
                                                TotalQty = pod.Qty,
                                                RemainingQty = pod.Qty - (from pods in db.PurchaseOrderReceiveItemsDetail
                                                                          join pord in db.PurchaseOrderReceiveItems on pods.POReceiveItemId equals pord.Id
                                                                          where (pord.PurchaseOrderId == pod.PurchaseOrderId && pods.ItemCodeId == ic.ItemCodeId || pods == null || pord == null)
                                                                          select new
                                                                          {
                                                                              qty = pods != null ? pods.ReceiveQty : 0
                                                                          })
                                                                           .DefaultIfEmpty().Sum(p => p.qty)
                                            }).FirstOrDefault();

                            //var ttlQty = (from pid in db.PurchaseOrderReceiveItemsDetail
                            //              join pi in db.PurchaseOrderReceiveItems on pid.POReceiveItemId equals pi.Id
                            //              where pid.ItemCodeId == item.ItemCodeId && pi.PurchaseOrderId == request.PurchaseOrderId
                            //              select new
                            //              {
                            //                  TotalQty = pid.TotalQty,
                            //                  ReceiveQty = pid.ReceiveQty
                            //              }).ToList();
                            if (totalQty != null/* && ttlQty.Count > 0*/)
                            {
                                if (item.ReceiveQty > (totalQty.RemainingQty))
                                {
                                    var ItemName = db.ItemCode.Where(p => p.ItemCodeId == item.ItemCodeId).FirstOrDefault().ItemDescription;
                                    transaction.Rollback();
                                    response.Code = (int)HttpStatusCode.BadRequest;
                                    response.Message = $"Total received quantity should be less than or equal to total quantity for {ItemName}.";
                                    return response;
                                }
                            }
                            PurchaseOrderReceiveItemsDetail purchaseOrderReceiveItemsDetail = new PurchaseOrderReceiveItemsDetail();
                            purchaseOrderReceiveItemsDetail.Id = Guid.NewGuid();
                            purchaseOrderReceiveItemsDetail.ItemCodeId = item.ItemCodeId;
                            purchaseOrderReceiveItemsDetail.POReceiveItemId = purchaseOrderReceiveItems.Id;
                            purchaseOrderReceiveItemsDetail.ReceiveQty = item.ReceiveQty;
                            purchaseOrderReceiveItemsDetail.TotalQty = item.TotalQty;
                            PurchaseOrderReceiveItemsDetails.Add(purchaseOrderReceiveItemsDetail);
                        }
                        //List<PurchaseOrderReceiveItemsDetail> PurchaseOrderReceiveItemsDetails = request.PurchaseOrderReceiveItems.Select(p => new PurchaseOrderReceiveItemsDetail
                        //{
                        //    Id = Guid.NewGuid(),
                        //    ItemCodeId = p.ItemCodeId,
                        //    POReceiveItemId = purchaseOrderReceiveItems.Id,
                        //    ReceiveQty = p.ReceiveQty,
                        //    TotalQty = p.TotalQty
                        //}).ToList();
                        if (PurchaseOrderReceiveItemsDetails != null && PurchaseOrderReceiveItemsDetails.Count > 0)
                        {
                            db.PurchaseOrderReceiveItemsDetail.AddRange(PurchaseOrderReceiveItemsDetails);
                            db.SaveChanges();
                        }
                    }

                    transaction.Commit();
                    response.Message = $"Purchase Order Receipt {CommonString.SaveMsg}";
                    response.Data = purchaseOrderReceiveItems.PurchaseOrderId;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"PurchaseOrderRepo SavePOReceiveItem - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Purchase Order Receive Item {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo SavePOReceiveItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Purchase Order Receive Item {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetPOReceiveItem(Guid POReceiveItemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                PurchaseOrderReceiveItemsViewModel purchaseOrderReceiveItemsViewModel = (from por in db.PurchaseOrderReceiveItems
                                                                                         join poi in db.PurchaseOrderInvoices on por.InvoiceId equals poi.InvoiceId into aa
                                                                                         from poi in aa.DefaultIfEmpty()
                                                                                         join po in db.PurchaseOrder on por.PurchaseOrderId equals po.PurchaseOrderId
                                                                                         where por.Id == POReceiveItemId
                                                                                         select new PurchaseOrderReceiveItemsViewModel()
                                                                                         {
                                                                                             Id = por.Id,
                                                                                             PurchaseOrderId = por.PurchaseOrderId,
                                                                                             PurchaseOrderNo = po.PurchaseOrderNo,
                                                                                             InvoiceNo = poi.InvoiceNo,
                                                                                             InvoiceId = poi.InvoiceId,
                                                                                             //InvoiceNo = string.Join(", ", (from pi in db.PurchaseOrderInvoices
                                                                                             //                               join prm in db.InvoiceReceiptNoMapping on pi.InvoiceId equals prm.InvoiceId
                                                                                             //                               where prm.POReceiveItemId == por.Id
                                                                                             //                               select pi.InvoiceNo)),
                                                                                             ReceiptNo = por.ReceiptNo,
                                                                                             ReceiveDate = por.ReceiveDate,
                                                                                             FileName = por.FileName,
                                                                                             DisplayName = por.DisplayName,
                                                                                             FullFilePath = doc.GetImageURL(por.FileName, ImageTypeEnum.POReceiveItemDocument),
                                                                                             CreatedBy = por.CreatedBy,
                                                                                             CreatedDate = por.CreatedDate,
                                                                                             UpdatedBy = por.UpdatedBy,
                                                                                             UpdatedDate = por.UpdatedDate,
                                                                                             Status = por.Status
                                                                                         }).FirstOrDefault();
                if (purchaseOrderReceiveItemsViewModel != null)
                {
                    List<CustomPOItemListViewModel> customPOItemListViewModels = (from pod in db.PurchaseOrderDetail
                                                                                  join ic in db.ItemCode on pod.ItemCodeId equals ic.ItemCodeId
                                                                                  where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.Status == (int)StatusEnum.Active
                                                                                  where pod.PurchaseOrderId == purchaseOrderReceiveItemsViewModel.PurchaseOrderId
                                                                                  select new CustomPOItemListViewModel()
                                                                                  {
                                                                                      ItemDescription = ic.ItemName,
                                                                                      ItemCodeId = ic.ItemCodeId,
                                                                                      TotalQty = pod.Qty,
                                                                                      RemainingQty = pod.Qty - (from pods in db.PurchaseOrderReceiveItemsDetail
                                                                                                                join pord in db.PurchaseOrderReceiveItems on pods.POReceiveItemId equals pord.Id
                                                                                                                where
                                                                                                                //pods.POReceiveItemId != POReceiveItemId &&
                                                                                                                (pord.PurchaseOrderId == pod.PurchaseOrderId && pods.ItemCodeId == ic.ItemCodeId || pods == null || pord == null)
                                                                                                                select new
                                                                                                                {
                                                                                                                    qty = pods != null ? pods.ReceiveQty : 0
                                                                                                                })
                                                                                                                 .DefaultIfEmpty().Sum(p => p.qty),
                                                                                      QtyRemaining = pod.Qty - (from pods in db.PurchaseOrderReceiveItemsDetail
                                                                                                                join pord in db.PurchaseOrderReceiveItems on pods.POReceiveItemId equals pord.Id
                                                                                                                where pods.POReceiveItemId != POReceiveItemId &&
                                                                                                                (pord.PurchaseOrderId == pod.PurchaseOrderId && pods.ItemCodeId == ic.ItemCodeId || pods == null || pord == null)
                                                                                                                select new
                                                                                                                {
                                                                                                                    qty = pods != null ? pods.ReceiveQty : 0
                                                                                                                })
                                                                                                                 .DefaultIfEmpty().Sum(p => p.qty),
                                                                                  }).ToList();
                    purchaseOrderReceiveItemsViewModel.PurchaseOrderReceiveItems = (from por in db.PurchaseOrderReceiveItemsDetail
                                                                                    join pr in db.PurchaseOrderReceiveItems on por.POReceiveItemId equals pr.Id into aa
                                                                                    from pr in aa.DefaultIfEmpty()
                                                                                    join pord in db.PurchaseOrderDetail on pr.PurchaseOrderId equals pord.PurchaseOrderId into bb
                                                                                    from pord in bb.DefaultIfEmpty()
                                                                                    where pord.ItemCodeId == por.ItemCodeId && por.POReceiveItemId == POReceiveItemId
                                                                                    select new PurchaseOrderReceiveItemsDetailViewModel()
                                                                                    {
                                                                                        Id = por.Id,
                                                                                        ItemCodeId = por.ItemCodeId,
                                                                                        POReceiveItemId = por.POReceiveItemId,
                                                                                        ReceiveQty = por.ReceiveQty,
                                                                                        TotalQty = pord.Qty,
                                                                                        RemainingQty = pord.Qty - (from pods in db.PurchaseOrderReceiveItemsDetail
                                                                                                                   join pords in db.PurchaseOrderReceiveItems on pods.POReceiveItemId equals pords.Id
                                                                                                                   where
                                                                                                                   //pods.POReceiveItemId != POReceiveItemId &&
                                                                                                                   (pords.PurchaseOrderId == pr.PurchaseOrderId && pods.ItemCodeId == por.ItemCodeId || pods == null || pord == null)
                                                                                                                   select new
                                                                                                                   {
                                                                                                                       qty = pods != null ? pods.ReceiveQty : 0
                                                                                                                   })
                                                                                                                 .DefaultIfEmpty().Sum(p => p.qty),
                                                                                        QtyRemaining = pord.Qty - (from pods in db.PurchaseOrderReceiveItemsDetail
                                                                                                                   join pords in db.PurchaseOrderReceiveItems on pods.POReceiveItemId equals pords.Id
                                                                                                                   where pods.POReceiveItemId != POReceiveItemId &&
                                                                                                                   (pords.PurchaseOrderId == pr.PurchaseOrderId && pods.ItemCodeId == por.ItemCodeId || pods == null || pord == null)
                                                                                                                   select new
                                                                                                                   {
                                                                                                                       qty = pods != null ? pods.ReceiveQty : 0
                                                                                                                   })
                                                                                                                 .DefaultIfEmpty().Sum(p => p.qty),
                                                                                        ListOfItem = customPOItemListViewModels
                                                                                    }).ToList();

                    var UsedInvoiceList = db.PurchaseOrderReceiveItems.Where(p => p.PurchaseOrderId == purchaseOrderReceiveItemsViewModel.PurchaseOrderId && p.Id != purchaseOrderReceiveItemsViewModel.Id).Select(p => p.InvoiceId).ToList();
                    purchaseOrderReceiveItemsViewModel.ListOfInvoice = (from pi in db.PurchaseOrderInvoices
                                                                        where pi.PurchaseOrderId == purchaseOrderReceiveItemsViewModel.PurchaseOrderId
                                                                        && pi.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                        select new SelectListItem()
                                                                        {
                                                                            Text = pi.InvoiceNo,
                                                                            Value = pi.InvoiceId.ToString()
                                                                        }).ToList();
                    purchaseOrderReceiveItemsViewModel.ListOfInvoice = purchaseOrderReceiveItemsViewModel.ListOfInvoice.Where(p => !UsedInvoiceList.Contains(Guid.Parse(p.Value))).ToList();
                    response.Data = purchaseOrderReceiveItemsViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPOReceiveItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveAssignReceiptInvoice(List<SaveAssignReceiptInvoiceViewModel> ReceiptList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                foreach (var item in ReceiptList)
                {

                    var purchaseOrderReceiveItems = db.PurchaseOrderReceiveItems.FirstOrDefault(p => p.Id == item.ReceiptId);
                    if (purchaseOrderReceiveItems != null)
                    {
                        purchaseOrderReceiveItems.InvoiceId = item.InvoiceId;
                        db.Entry(purchaseOrderReceiveItems).State = EntityState.Modified;
                    }

                    var RecieptInvoice = db.PurchaseOrderInvoices.FirstOrDefault(p => p.ReceiptId == item.ReceiptId);
                    if (RecieptInvoice != null)
                    {
                        RecieptInvoice.ReceiptId = null;
                        db.Entry(RecieptInvoice).State = EntityState.Modified;
                    }

                    var invoice = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == item.InvoiceId);
                    if (invoice != null)
                    {
                        invoice.ReceiptId = item.ReceiptId;
                        db.Entry(invoice).State = EntityState.Modified;
                    }
                    db.SaveChanges();
                    //List<InvoiceReceiptNoMapping> invoiceReceiptNoMappings = db.InvoiceReceiptNoMapping.Where(p => p.POReceiveItemId == item.ReceiptId).ToList();
                    //if (invoiceReceiptNoMappings != null && invoiceReceiptNoMappings.Count > 0)
                    //{
                    //    //foreach (var i in invoiceReceiptNoMappings)
                    //    //{
                    //    //    //InvoiceReceiptNoMapping receiptNoMapping = db.InvoiceReceiptNoMapping.FirstOrDefault(p => p.POReceiveItemId == i.POReceiveItemId);
                    //    //    //if (receiptNoMapping != null)
                    //    //    //{
                    //    //    i.InvoiceId = item.InvoiceId;
                    //    //    db.Entry(i).State = EntityState.Modified;
                    //    //    db.SaveChanges();
                    //    //    //}
                    //    //}
                    //    db.InvoiceReceiptNoMapping.RemoveRange(invoiceReceiptNoMappings);
                    //    db.SaveChanges();
                    //    InvoiceReceiptNoMapping receiptNoMapping = new InvoiceReceiptNoMapping();
                    //    receiptNoMapping.InvoiceId = item.InvoiceId;
                    //    receiptNoMapping.POReceiveItemId = item.ReceiptId;
                    //    db.InvoiceReceiptNoMapping.Add(receiptNoMapping);
                    //    db.SaveChanges();
                    //}
                    //else
                    //{
                    //    InvoiceReceiptNoMapping receiptNoMapping = new InvoiceReceiptNoMapping();
                    //    receiptNoMapping.InvoiceId = item.InvoiceId;
                    //    receiptNoMapping.POReceiveItemId = item.ReceiptId;
                    //    db.InvoiceReceiptNoMapping.Add(receiptNoMapping);
                    //    db.SaveChanges();
                    //}
                }
                response.Message = $"Invoice Receipt linked successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo SaveAssignReceiptInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Invoice Receipt linked failed.";
            }
            return response;
        }

        public ApiResponseModel AddPaymentInfo()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                POInvoicePaymentInfoViewModel paymentInfoViewModel = new POInvoicePaymentInfoViewModel();

                paymentInfoViewModel.ListOfPaymentType = (from ru in db.EquipmentPaymentMethod
                                                          join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                                          where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Invoice"
                                                          orderby ru.PaymentMethodName ascending
                                                          select new SelectListItem()
                                                          {
                                                              Text = ru.PaymentMethodName,
                                                              Value = ru.EquipmentPaymentId.ToString(),
                                                          }).ToList();
                paymentInfoViewModel.DueDate = DateTime.Now;
                paymentInfoViewModel.PaymentDate = DateTime.Now;

                response.Data = paymentInfoViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AddPaymentInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error occurred getting Add Vendor";
            }
            return response;
        }

        public ApiResponseModel GetPaymentInfoList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                POInvoicePaymentInfoViewModelData pOInvoicePaymentInfoViewModelData = new POInvoicePaymentInfoViewModelData();
                IQueryable<POInvoicePaymentInfoViewModel> pOInvoicePaymentInfoViews = (from b in db.POInvoicePaymentInfo
                                                                                       where b.PurchaseOrderId == searchRequest.PurchaseOrderId && b.InvoiceDetailId == searchRequest.InvoicePaymentId
                                                                                       && b.Status != (int)StatusEnum.Deleted
                                                                                       orderby b.CreatedDate descending
                                                                                       select new POInvoicePaymentInfoViewModel
                                                                                       {
                                                                                           PaymentInfoId = b.PaymentInfoId,
                                                                                           InvoiceDetailId = b.InvoiceDetailId,
                                                                                           PurchaseOrderId = b.PurchaseOrderId.HasValue ? b.PurchaseOrderId.Value : (Guid?)null,
                                                                                           Amount = b.Amount,
                                                                                           ApprovedBy = b.ApprovedBy,
                                                                                           ApprovedStatus = b.ApprovedStatus,
                                                                                           ConfirmationNo = b.ConfirmationNo,
                                                                                           CreatedBy = b.CreatedBy,
                                                                                           CreatedDate = b.CreatedDate,
                                                                                           DueDate = b.DueDate,
                                                                                           PaymentDate = b.PaymentDate,
                                                                                           PaymentMethodId = b.PaymentMethodId,
                                                                                           ReferenceNumber = b.ReferenceNumber,
                                                                                           RejectReason = b.RejectReason,
                                                                                           Status = b.Status,
                                                                                           UpdatedBy = b.UpdatedBy,
                                                                                           UpdatedDate = b.UpdatedDate,
                                                                                           PaymentMethod = (from ru in db.EquipmentPaymentMethod
                                                                                                            join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                                                                                            where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Invoice" && ru.EquipmentPaymentId == b.PaymentMethodId
                                                                                                            select ru.PaymentMethodName).FirstOrDefault()
                                                                                       });
                //List<POInvoicePaymentInfoViewModel> pOInvoicePaymentInfos = pOInvoicePaymentInfoViews.ToList();
                //pOInvoicePaymentInfoViews = pOInvoicePaymentInfos.AsQueryable<POInvoicePaymentInfoViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    pOInvoicePaymentInfoViews = pOInvoicePaymentInfoViews.Where(e => e.ConfirmationNo.ToLower().Contains(searchTextLower) ||
                                                        e.Amount.ToString().ToLower().Contains(searchTextLower) ||
                                                        e.PaymentMethod.ToLower().Contains(searchTextLower) ||
                                                        e.ReferenceNumber.ToLower().Contains(searchTextLower)
                                                        );
                }
                pOInvoicePaymentInfoViews = pOInvoicePaymentInfoViews.ApplyFiltering(searchRequest.request.Filters);
                pOInvoicePaymentInfoViewModelData.Total = pOInvoicePaymentInfoViews.Count();
                pOInvoicePaymentInfoViews = pOInvoicePaymentInfoViews.ApplySorting(searchRequest.request.Sorts);
                pOInvoicePaymentInfoViews = pOInvoicePaymentInfoViews.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                pOInvoicePaymentInfoViewModelData.Data = pOInvoicePaymentInfoViews.ToList();
                response.Data = pOInvoicePaymentInfoViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo GetEditAssetExpenseList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAllPaymentOFBill(Guid invoiceId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var payments = (from pi in db.POInvoicePaymentInfo
                                join a in db.PurchaseOrder on pi.PurchaseOrderId equals a.PurchaseOrderId into aa
                                from p in aa.DefaultIfEmpty()
                                join i in db.PurchaseOrderInvoices on pi.InvoiceDetailId equals i.InvoiceId
                                join b in db.EquipmentPaymentMethod on pi.PaymentMethodId equals b.EquipmentPaymentId into bb
                                from pm in bb.DefaultIfEmpty()
                                where pi.InvoiceDetailId == invoiceId
                                orderby pi.CreatedDate descending
                                select new POInvoicePaymentInfoViewModel
                                {
                                    PaymentInfoId = pi.PaymentInfoId,
                                    PurchaseOrderId = pi.PurchaseOrderId.HasValue ? pi.PurchaseOrderId.Value : (Guid?)null,
                                    InvoiceDetailId = pi.InvoiceDetailId,
                                    PaymentDate = pi.PaymentDate,
                                    PaymentMethod = pm.PaymentMethodName,
                                    Amount = pi.Amount,
                                    ConfirmationNo = pi.ConfirmationNo,
                                    DueDate = pi.DueDate,
                                    ApprovedStatus = pi.ApprovedStatus,
                                    BillNo = i.InvoiceNo,
                                    PONo = pi.BillComPaymentId != null ? i.PONumberBillCom : p.PurchaseOrderNo
                                }).ToList();
                response.Data = payments;
                return response;

            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetAllPaymentOFBill - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveOrUpdatePaymentInfo(POInvoicePaymentInfoViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                POInvoicePaymentInfo pOInvoicePaymentInfo;
                if (request.PaymentInfoId != Guid.Empty)//Update
                {
                    pOInvoicePaymentInfo = db.POInvoicePaymentInfo.FirstOrDefault(p => p.PaymentInfoId == request.PaymentInfoId);
                    pOInvoicePaymentInfo.UpdatedBy = request.UpdatedBy;
                    pOInvoicePaymentInfo.UpdatedDate = request.UpdatedDate;
                    db.Entry(pOInvoicePaymentInfo).State = EntityState.Modified;
                }
                else //Insert
                {
                    pOInvoicePaymentInfo = new POInvoicePaymentInfo
                    {
                        PaymentInfoId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.POInvoicePaymentInfo.Add(pOInvoicePaymentInfo);
                }
                pOInvoicePaymentInfo.PurchaseOrderId = request.PurchaseOrderId;
                pOInvoicePaymentInfo.InvoiceDetailId = request.InvoiceDetailId;
                pOInvoicePaymentInfo.PaymentDate = request.PaymentDate;
                pOInvoicePaymentInfo.PaymentMethodId = request.PaymentMethodId;
                pOInvoicePaymentInfo.Amount = request.Amount;
                pOInvoicePaymentInfo.ConfirmationNo = request.ConfirmationNo;
                pOInvoicePaymentInfo.DueDate = request.DueDate;
                pOInvoicePaymentInfo.ReferenceNumber = request.ReferenceNumber;
                pOInvoicePaymentInfo.InvoiceDetailId = request.InvoiceDetailId;
                pOInvoicePaymentInfo.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                db.SaveChanges();


                var bill = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == request.InvoiceDetailId);
                var billPaymentTotal = db.POInvoicePaymentInfo.Where(p => p.InvoiceDetailId == request.InvoiceDetailId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.Amount);

                if (bill != null && billPaymentTotal != null)
                {
                    if (billPaymentTotal == 0)
                    {
                        bill.BillPaymentStatus = (int)BillPaidStatusEnum.Pending;
                    }
                    else if (bill.GrandTotal > billPaymentTotal)
                    {
                        bill.BillPaymentStatus = (int)BillPaidStatusEnum.PartiallyPaid;
                    }
                    else if (billPaymentTotal >= bill.GrandTotal)
                    {
                        bill.BillPaymentStatus = (int)BillPaidStatusEnum.Paid;
                    }
                    db.SaveChanges();
                }

                response.Message = $"Payment Information {CommonString.SaveMsg}";
                response.Data = pOInvoicePaymentInfo.PaymentInfoId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo SaveOrUpdatePaymentInfo - {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Payment Information {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        public ApiResponseModel GetPaymentInfo(Guid paymentInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                POInvoicePaymentInfoViewModel pOInvoicePaymentInfoViewModel = (from b in db.POInvoicePaymentInfo
                                                                               where b.PaymentInfoId == paymentInfoId
                                                                               where b.Status != (int)StatusEnum.Deleted
                                                                               select new POInvoicePaymentInfoViewModel
                                                                               {
                                                                                   PaymentInfoId = b.PaymentInfoId,
                                                                                   InvoiceDetailId = b.InvoiceDetailId,
                                                                                   PurchaseOrderId = b.PurchaseOrderId,
                                                                                   Amount = b.Amount,
                                                                                   ApprovedBy = b.ApprovedBy,
                                                                                   ApprovedStatus = b.ApprovedStatus,
                                                                                   ConfirmationNo = b.ConfirmationNo,
                                                                                   CreatedBy = b.CreatedBy,
                                                                                   CreatedDate = b.CreatedDate,
                                                                                   DueDate = b.DueDate,
                                                                                   PaymentDate = b.PaymentDate,
                                                                                   PaymentMethodId = b.PaymentMethodId,
                                                                                   ReferenceNumber = b.ReferenceNumber,
                                                                                   RejectReason = b.RejectReason,
                                                                                   Status = b.Status,
                                                                                   UpdatedBy = b.UpdatedBy,
                                                                                   UpdatedDate = b.UpdatedDate
                                                                               }).FirstOrDefault();
                if (pOInvoicePaymentInfoViewModel != null)
                {
                    pOInvoicePaymentInfoViewModel.ListOfPaymentType = (from ru in db.EquipmentPaymentMethod
                                                                       join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                                                       where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Invoice"
                                                                       orderby ru.PaymentMethodName ascending
                                                                       select new SelectListItem()
                                                                       {
                                                                           Text = ru.PaymentMethodName,
                                                                           Value = ru.EquipmentPaymentId.ToString(),
                                                                       }).ToList();
                    response.Data = pOInvoicePaymentInfoViewModel;
                    response.Message = "Get Payment information Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPaymentInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetPaymentInfo failed.";
            }
            return response;
        }
        public ApiResponseModel DeletePaymentInfo(Guid paymentInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                POInvoicePaymentInfo paymentInfo = db.POInvoicePaymentInfo.FirstOrDefault(p => p.PaymentInfoId == paymentInfoId);
                if (paymentInfo != null)
                {
                    paymentInfo.Status = (int)StatusEnum.Deleted;
                    db.Entry(paymentInfo).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Payment information {CommonString.DeleteMsg}";
                    response.Data = paymentInfo.PaymentInfoId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo DeletePaymentInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Payment information {CommonString.DeleteFailedMsg}";
            }
            return response;
        }
        public ApiResponseModel PaymentInfoChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID.ToString() == adminUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId.ToString() == adminUserId
                                                               select r.RoleName
                                                                                ).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                //if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //{
                string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                POInvoicePaymentInfo pOInvoicePaymentInfo = db.POInvoicePaymentInfo.FirstOrDefault(p => p.PaymentInfoId == request.Id);

                if (pOInvoicePaymentInfo != null)
                {
                    pOInvoicePaymentInfo.ApprovedStatus = request.ApprovedStatus;
                    pOInvoicePaymentInfo.ApprovedBy = userRequiredInfo.FullName;
                    pOInvoicePaymentInfo.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                    db.Entry(pOInvoicePaymentInfo).State = EntityState.Modified;
                    db.SaveChanges();
                    var bill = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == pOInvoicePaymentInfo.InvoiceDetailId);
                    var billPaymentTotal = db.POInvoicePaymentInfo.Where(p => p.InvoiceDetailId == pOInvoicePaymentInfo.InvoiceDetailId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.Amount);

                    if (bill != null && billPaymentTotal != null)
                    {
                        if (billPaymentTotal == 0)
                        {
                            bill.BillPaymentStatus = (int)BillPaidStatusEnum.Pending;
                        }
                        else if (bill.GrandTotal > billPaymentTotal)
                        {
                            bill.BillPaymentStatus = (int)BillPaidStatusEnum.PartiallyPaid;
                        }
                        else if (billPaymentTotal >= bill.GrandTotal)
                        {
                            bill.BillPaymentStatus = (int)BillPaidStatusEnum.Paid;
                        }
                        db.SaveChanges();
                    }

                    response.Message = $"Payment information status changed  to {approvedStatusText} successfully.";
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the Payment information.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo PaymentInfoChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public ApiResponseModel GetPaymentCycles(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = new PurchaseOrderInvoiceViewModel();
                purchaseOrderInvoiceViewModel.ListOfPaymentCycle = (from pc in db.PaymentCycle
                                                                    join po in db.PurchaseOrder on pc.VendorId equals po.VendorId
                                                                    where po.PurchaseOrderId == purchaseOrderId && pc.Status == (int)StatusEnum.Active
                                                                    orderby pc.PaymentCycleName
                                                                    select new SelectListItem
                                                                    {
                                                                        Text = pc.PaymentCycleName,
                                                                        Value = Convert.ToString(pc.PaymentCycleId),
                                                                    }).ToList();
                purchaseOrderInvoiceViewModel.ListOfSalesTax = (from st in db.SalesTax
                                                                where st.Status == (int)StatusEnum.Active
                                                                orderby st.SalesTaxName ascending
                                                                select new SelectListItem()
                                                                {
                                                                    Text = st.SalesTaxName,
                                                                    Value = st.SalesTaxId.ToString(),
                                                                }).ToList();
                var lstOfrecieptUsed = db.PurchaseOrderInvoices.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(p => p.ReceiptId).ToList();

                purchaseOrderInvoiceViewModel.ListOfReceipt = (from pr in db.PurchaseOrderReceiveItems
                                                                   //join pi in db.PurchaseOrderInvoices on pr.Id equals pi.ReceiptId into aa
                                                                   //from pi in aa.DefaultIfEmpty()
                                                               where pr.Status == (int)StatusEnum.Active && pr.PurchaseOrderId == purchaseOrderId /*&& pi.ReceiptId == null */
                                                               orderby pr.ReceiptNo ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = pr.ReceiptNo,
                                                                   Value = pr.Id.ToString(),
                                                               }).ToList();

                purchaseOrderInvoiceViewModel.ListOfReceipt = purchaseOrderInvoiceViewModel.ListOfReceipt.Where(p => !lstOfrecieptUsed.Contains(Guid.Parse(p.Value))).ToList();

                purchaseOrderInvoiceViewModel.ListOfSalesTax.Insert(0, new SelectListItem { Text = "+ Add New Sales Tax", Value = "-1" });
                purchaseOrderInvoiceViewModel.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>(); //Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();

                response.Data = purchaseOrderInvoiceViewModel;
                response.Message = "GetPaymentCycles Success.";
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPaymentCycles - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetPaymentCycles failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel GetInvoiceOcrData(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<MainInvoiceOcrViewModel> mainInvoiceOcrViewModel = new List<MainInvoiceOcrViewModel>();
                mainInvoiceOcrViewModel = (from mi in db.MainInvoiceOcr
                                           where mi.VendorId == vendorId
                                           select new MainInvoiceOcrViewModel()
                                           {
                                               Id = mi.Id,
                                               VendorId = mi.VendorId,
                                               DestinationField = mi.DestinationField,
                                               CreatedBy = mi.CreatedBy,
                                               CreatedDate = mi.CreatedDate,
                                               ChildInvoiceOcr = (from ci in db.ChildInvoiceOcr
                                                                  where ci.MainInvoiceOcrId == mi.Id
                                                                  orderby ci.Left ascending
                                                                  select new ChildInvoiceOcrViewModel()
                                                                  {
                                                                      Id = ci.Id,
                                                                      MainInvoiceOcrId = ci.MainInvoiceOcrId,
                                                                      Left = ci.Left,
                                                                      Top = ci.Top
                                                                  }).ToList()
                                           }).ToList();
                response.Data = mainInvoiceOcrViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetInvoiceOcrData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetInvoiceOcrData failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel GetRecieptServiceDate(Guid receiptId, Guid termId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int term = 0;
                var paymentTerms = db.PaymentTerms.FirstOrDefault(p => p.id == termId && p.Status == (int)StatusEnum.Active);
                if (paymentTerms != null)
                {
                    term = paymentTerms.netDue.HasValue ? paymentTerms.netDue.Value : 0;
                }

                var purchaseOrderInvoiceReceiptViewModels = (from pr in db.PurchaseOrderReceiveItems
                                                                 //join prd in db.PurchaseOrderReceiveItemsDetail on pr.Id equals prd.POReceiveItemId
                                                             where pr.Id == receiptId
                                                             select new PurchaseOrderInvoiceReceiptViewModel()
                                                             {
                                                                 ServiceStartDate = pr.ReceiveDate,
                                                                 ServiceEndDate = pr.ReceiveDate.AddDays(term),
                                                                 ItemCodeIds = db.PurchaseOrderReceiveItemsDetail.Where(p => p.POReceiveItemId == pr.Id).Select(p => p.ItemCodeId).ToList()
                                                             }).ToList();
                response.Data = purchaseOrderInvoiceReceiptViewModels;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetRecieptServiceDate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetInvoiceOcrData failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel GetReceiptDetailForPOBillLines(Guid receiptId, Guid termId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                GetPOBillLineItemsData pOBillLineItemsData = new GetPOBillLineItemsData();
                //now setting servicestartdate & end date below
                //pOBillLineItemsData.POReceiptItemServiceDateData = (from pr in db.PurchaseOrderReceiveItems
                //                                                        //join prd in db.PurchaseOrderReceiveItemsDetail on pr.Id equals prd.POReceiveItemId
                //                                                    where pr.Id == receiptId
                //                                                    select new PurchaseOrderInvoiceReceiptViewModel()
                //                                                    {
                //                                                        ServiceStartDate = pr.ReceiveDate,
                //                                                        ServiceEndDate = pr.ReceiveDate.AddDays(term),
                //                                                        ItemCodeIds = db.PurchaseOrderReceiveItemsDetail.Where(p => p.POReceiveItemId == pr.Id).Select(p => p.ItemCodeId).ToList()
                //                                                    }).ToList();
                var term = 0;
                var paymentTerms = db.PaymentTerms.FirstOrDefault(p => p.id == termId && p.Status == (int)StatusEnum.Active);
                if (paymentTerms != null)
                {
                    term = paymentTerms.netDue.HasValue ? paymentTerms.netDue.Value : 0;
                }


                pOBillLineItemsData.POReceiptItemDetails = (from pord in db.PurchaseOrderReceiveItemsDetail
                                                            join pori in db.PurchaseOrderReceiveItems on pord.POReceiveItemId equals pori.Id into gg
                                                            from pori in gg.DefaultIfEmpty()
                                                            where pori.Status == (int)StatusEnum.Active
                                                            join a in db.ItemCode on pord.ItemCodeId equals a.ItemCodeId into aa
                                                            from itm in aa.DefaultIfEmpty()
                                                            join po in db.PurchaseOrder on pori.PurchaseOrderId equals po.PurchaseOrderId
                                                            join pd in db.PurchaseOrderDetail on po.PurchaseOrderId equals pd.PurchaseOrderId into dd
                                                            from pd in dd.DefaultIfEmpty()
                                                            where pd.ItemCodeId == pord.ItemCodeId
                                                            join gl in db.EquipmentGLCode on (pd.GLCode) equals (gl.GLCode + " - " + gl.GLName) into ee
                                                            from gl in ee.DefaultIfEmpty()
                                                                //join gl in db.EquipmentGLCode on itm.GLCodeIdExpense equals gl.EquipmentGLCodeId  into ee
                                                                //from gl in ee.DefaultIfEmpty()
                                                            join uomcv in db.UOMforCustomerAndVendor on pd.UOMforCustomerAndVendorId equals uomcv.Id into cc
                                                            from uomcv in cc.DefaultIfEmpty()
                                                                //join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                                                //from uomt in bb.DefaultIfEmpty()
                                                            where pord.POReceiveItemId == receiptId
                                                             && ((gl.Status == 1 && !string.IsNullOrEmpty(gl.BillComId)) || gl == null)
                                                            select new PurchaseOrderInvoiceDetailViewModel
                                                            {
                                                                ItemCodeId = pord.ItemCodeId,
                                                                ItemCodeName = itm.ItemCodeName,
                                                                ServiceStartDate = pori.ReceiveDate,
                                                                ServiceEndDate = pori.ReceiveDate.AddDays(term),
                                                                UOMforCustomerAndVendorId = pd.UOMforCustomerAndVendorId,
                                                                UOMName = uomcv.UnitOfMeasureName,
                                                                Quantity = pord.ReceiveQty,
                                                                UnitPrice = pd.UnitPrice,
                                                                Total = pord.ReceiveQty * pd.UnitPrice,
                                                                GLCodeId = gl.EquipmentGLCodeId,
                                                                GLCode = gl.GLCode,
                                                                GLName = gl.GLName,
                                                                PurchaseOrderDetailId = pd.PurchaseOrderDetailId,
                                                                IsBillable = pd.IsBillable
                                                            }).ToList();
                if (pOBillLineItemsData.POReceiptItemDetails != null && pOBillLineItemsData.POReceiptItemDetails.Count > 0)
                {
                    var customerList = (from c in db.Customer
                                        where c.Status == (int)StatusEnum.Active
                                         && !string.IsNullOrEmpty(c.BillComId)
                                        orderby c.CustomerName ascending
                                        select new SelectListItem()
                                        {
                                            Text = c.CustomerName,
                                            Value = c.CustomerId.ToString(),
                                        }).ToList();
                    var branchLocationList = (from bl in db.BranchLocation
                                              where bl.Status == (int)StatusEnum.Active
                                               && !string.IsNullOrEmpty(bl.BillComId)
                                              orderby bl.BranchLocationName ascending
                                              select new SelectListItem()
                                              {
                                                  Text = bl.BranchLocationName,
                                                  Value = bl.BranchId.ToString(),
                                              }).ToList();
                    var itemClassList = (from ic in db.ItemClass
                                         where ic.Status == (int)StatusEnum.Active
                                          && !string.IsNullOrEmpty(ic.BillComId)
                                         orderby ic.ItemClassName ascending
                                         select new SelectListItem()
                                         {
                                             Text = ic.ItemClassName,
                                             Value = ic.ItemClassId.ToString(),
                                         }).ToList();
                    pOBillLineItemsData.ListOfCustomer = customerList;
                    pOBillLineItemsData.ListOfBranch = branchLocationList;
                    pOBillLineItemsData.ListOfItemClass = itemClassList;
                }
                response.Data = pOBillLineItemsData;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetReceiptDetailForPOBillLines - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetAllBillsClosed(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                BillsClosedViewModelData billsClosedViewModelData = new BillsClosedViewModelData();
                IQueryable<BillsClosedViewModel> billsClosedViewModels = (from
                                                                          //PBI in db.PurchaseOrderBatchInvoices
                                                                          //join BIM in db.BatchInvoiceMappping on PBI.BatchId equals BIM.BatchId
                                                                          //join
                                                                          POI in db.PurchaseOrderInvoices
                                                                          join a in db.PurchaseOrder on POI.PurchaseOrderId equals a.PurchaseOrderId into aa
                                                                          from PO in aa.DefaultIfEmpty()
                                                                          join b in db.VendorMaster on POI.VendorId equals b.Id into bb
                                                                          from vm in bb.DefaultIfEmpty()
                                                                              //where POI.BatchStatus == (int)BatchStatusEnum.ApproveAndSendToBillDotCom
                                                                          where POI.BillPaymentStatus == (int)BillPaidStatusEnum.Paid
                                                                          && POI.Status == (int)StatusEnum.Active
                                                                          orderby POI.CreatedDate descending
                                                                          select new BillsClosedViewModel()
                                                                          {
                                                                              InvoiceId = POI.InvoiceId,
                                                                              PurchaseId = PO.PurchaseOrderId,
                                                                              PONo = !string.IsNullOrEmpty(POI.BillComId) ? POI.PONumberBillCom : PO.PurchaseOrderNo,
                                                                              InvoiceNo = POI.InvoiceNo,
                                                                              InvoiceDate = POI.InvoiceDate,
                                                                              DueDate = POI.DueDate,
                                                                              InvoiceAmount = POI.GrandTotal,
                                                                              VendorName = vm.VendorName,
                                                                              InvoiceApprovedStatus = POI.ApprovedStatus,
                                                                              InvoiceApprovedBy = POI.ApprovedBy,
                                                                              InvoiceRejectReason = POI.RejectReason,
                                                                              BillPaymentStatus = POI.BillPaymentStatus,
                                                                              PaidAmount = !string.IsNullOrEmpty(POI.BillComId) ? POI.PaidAmount :
                                                                                            db.POInvoicePaymentInfo.Where(p => p.InvoiceDetailId == POI.InvoiceId).Sum(p => p.Amount)
                                                                          });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    billsClosedViewModels = billsClosedViewModels.Where(e => e.PONo.ToLower().Contains(searchTextLower) || e.InvoiceNo.ToLower().Contains(searchTextLower) ||
                     e.InvoiceAmount.ToString().Contains(searchTextLower) || (e.VendorName != null && e.VendorName.ToLower().Contains(searchTextLower)));
                }
                billsClosedViewModels = billsClosedViewModels.ApplyFiltering(searchRequest.request.Filters);
                billsClosedViewModelData.Total = billsClosedViewModels.Count();
                billsClosedViewModels = billsClosedViewModels.ApplySorting(searchRequest.request.Sorts);
                billsClosedViewModels = billsClosedViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                billsClosedViewModelData.Data = billsClosedViewModels.ToList();
                response.Data = billsClosedViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetAllBillsClosed - {ex.Message}");
                return null;
            }
        }

        public ApiResponseModel GetOcrVendorData(string vendorName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //var vendor = db.VendorMaster.FirstOrDefault(p => p.VendorName.ToLower() == vendorName.ToLower());
                var vendor = (from v in db.VendorMaster
                              join bs in db.StateMaster on v.BillingAddressStateId equals bs.StateId into aa
                              from vbs in aa.DefaultIfEmpty()
                              join bc in db.CityMaster on v.BillingAddressCityId equals bc.CityId into bb
                              from vbc in bb.DefaultIfEmpty()
                              where v.VendorName.ToLower() == vendorName.ToLower()
                              select new
                              {
                                  Id = v.Id,
                                  State = vbs.StateName,
                                  City = vbc.CityName,
                                  BillingAddress = v.BillingAddress,
                                  ZipCode = v.BillingAddressZipCode
                              }).FirstOrDefault();
                PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = new PurchaseOrderInvoiceViewModel();
                if (vendor != null && vendor.Id > 0)
                {
                    purchaseOrderInvoiceViewModel.VendorId = vendor.Id;
                    purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels = (from mi in db.MainInvoiceOcr
                                                                              where mi.VendorId == vendor.Id
                                                                              select new MainInvoiceOcrViewModel()
                                                                              {
                                                                                  Id = mi.Id,
                                                                                  VendorId = mi.VendorId,
                                                                                  DestinationField = mi.DestinationField,
                                                                                  CreatedBy = mi.CreatedBy,
                                                                                  CreatedDate = mi.CreatedDate,
                                                                                  ChildInvoiceOcr = (from ci in db.ChildInvoiceOcr
                                                                                                     where ci.MainInvoiceOcrId == mi.Id
                                                                                                     orderby ci.Left ascending
                                                                                                     select new ChildInvoiceOcrViewModel()
                                                                                                     {
                                                                                                         Id = ci.Id,
                                                                                                         MainInvoiceOcrId = ci.MainInvoiceOcrId,
                                                                                                         Left = ci.Left,
                                                                                                         Top = ci.Top
                                                                                                     }).ToList()
                                                                              }).ToList();

                    //purchaseOrderInvoiceViewModel.ListOfPaymentCycle = (from pc in db.PaymentCycle
                    //                                                    where pc.VendorId == vendor.Id && pc.Status == (int)StatusEnum.Active
                    //                                                    orderby pc.PaymentCycleName
                    //                                                    select new SelectListItem
                    //                                                    {
                    //                                                        Text = pc.PaymentCycleName,
                    //                                                        Value = Convert.ToString(pc.PaymentCycleId),
                    //                                                    }).ToList();

                    purchaseOrderInvoiceViewModel.ListOfPaymentCycle = (from p in db.PaymentTerms
                                                                        where p.Status == (int)StatusEnum.Active
                                                                        && !string.IsNullOrEmpty(p.billComId)
                                                                        orderby p.name ascending
                                                                        select new SelectListItem()
                                                                        {
                                                                            Text = p.name,
                                                                            Value = p.id.ToString(),
                                                                        }).ToList();

                    purchaseOrderInvoiceViewModel.ListOfPurchaseNo = (from pc in db.PurchaseOrder
                                                                      where pc.VendorId == vendor.Id && pc.Status == (int)StatusEnum.Active && pc.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                      orderby pc.POName
                                                                      select new SelectListItem
                                                                      {
                                                                          Text = pc.POName,
                                                                          Value = Convert.ToString(pc.PurchaseOrderId),
                                                                      }).ToList();

                    purchaseOrderInvoiceViewModel.ListOfSalesTax = (from st in db.SalesTax
                                                                    where st.Status == (int)StatusEnum.Active
                                                                    orderby st.SalesTaxName ascending
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = st.SalesTaxName,
                                                                        Value = st.SalesTaxId.ToString(),
                                                                    }).ToList();
                    purchaseOrderInvoiceViewModel.BillingAddress = $"{vendor.BillingAddress} {vendor.State} {vendor.City} {vendor.ZipCode}";
                    purchaseOrderInvoiceViewModel.ListOfSalesTax.Insert(0, new SelectListItem { Text = "+ Add New Sales Tax", Value = "-1" });
                    //purchaseOrderInvoiceViewModel.ListOfPaymentCycle.Insert(0, new SelectListItem { Text = "+ Add New Terms", Value = "-1" }); // now Payment term is global like bill com so ...
                    purchaseOrderInvoiceViewModel.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>(); //Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
                    response.Data = purchaseOrderInvoiceViewModel;
                }
                else
                {
                    response.Data = null;
                }

                response.Message = "Data get Successfull.";
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPaymentCycles - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Data get failed.";
                response.Data = new PurchaseOrderInvoiceViewModel();
            }
            return response;
        }

        public ApiResponseModel GetVendorList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var vendorList = (from v in db.VendorMaster
                                  where v.Status != (int)StatusEnum.Deleted && v.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                  select new BillsVendorList()
                                  {
                                      VendorId = v.Id,
                                      VendorName = v.VendorName
                                  }).ToList();
                if (vendorList != null && vendorList.Count > 0)
                    response.Data = vendorList;
                else
                    response.Data = null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetVendorList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error occurred getting Vendor list";
            }
            return response;
        }

        public ApiResponseModel GetItemNameByGLCode(Guid glCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemCodeSelectListData ItemCodeId = new ItemCodeSelectListData();

                var glName = db.EquipmentGLCode.Where(r => r.EquipmentGLCodeId == glCodeId).FirstOrDefault();
                if (glName != null)
                {
                    ItemCodeId = db.ItemCode.Where(r => r.ItemCodeName == glName.GLName)
                                 .Select(dt => new ItemCodeSelectListData
                                 {
                                     id = dt.ItemCodeId.ToString(),
                                     text = dt.ItemCodeName,
                                     category = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == dt.ItemCategoryId).ItemCategoryName
                                 }).FirstOrDefault();
                }
                response.Data = ItemCodeId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetItemNameByGLCode - {ex}");
                response.Data = new ItemCodeSelectListData();
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItemNameByGLCode failed.";
            }
            return response;
        }

        public ApiResponseModel GetItems(string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var query = db.ItemCode
                          .Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false));

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(dt => dt.ItemCodeName.Contains(searchTerm));
                }

                var totalRecords = query.Count();
                var itemClasses = query
                                  .OrderBy(dt => dt.ItemCodeName)
                                  .Skip((page - 1) * pageSize)
                                  .Take(pageSize)
                                  .Select(dt => new ItemCodeSelectListData
                                  {
                                      id = dt.ItemCodeId.ToString(),
                                      text = dt.ItemCodeName,
                                      category = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == dt.ItemCategoryId).ItemCategoryName
                                  }).ToList();

                ItemCodePaginationModel itemCodePagination = new ItemCodePaginationModel();
                itemCodePagination.results = itemClasses;
                itemCodePagination.pagination = new { more = (page * pageSize) < totalRecords };
                response.Data = itemCodePagination;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetItems - {ex}");
                response.Data = new List<ItemCodeSelectListData>();
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItems failed.";
            }
            return response;
        }

        #region DropDown Filter
        public ApiResponseModel POListPONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.PurchaseOrder
                                    where AA.Status != (int)StatusEnum.Deleted
                                    orderby AA.PurchaseOrderNo
                                    select new SelectListItem()
                                    {
                                        Text = AA.PurchaseOrderNo,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListPONumberListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListPONumberListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListPONumberListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListPOTypeListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.PurchaseOrder
                                    join PRT in db.PORecurringType on AA.PORecurringTypeId equals PRT.PORecurringTypeId
                                    where AA.Status != (int)StatusEnum.Deleted
                                    orderby PRT.PORecurringTypeName
                                    select new SelectListItem()
                                    {
                                        Text = PRT.PORecurringTypeName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListPOTypeListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListPOTypeListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListPOTypeListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListActionListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //var ListOfFilter = (from PO in db.PurchaseOrder
                //                    where PO.Status != (int)StatusEnum.Deleted
                //                    orderby PO.PurchaseOrderNo
                //                    select new SelectListItem()
                //                    {
                //                        Text = PO.IsManualyAchive == true ? "Archived" : "Not Archived",
                //                        //Value = AA.Id.ToString(),
                //                    }).Distinct().ToList();

                var ListOfFilter = new List<SelectListItem>
                                   {
                                       new SelectListItem{ Text="Archived"},
                                       new SelectListItem{ Text="Not Archived"},
                                   };
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListActionListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListActionListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListActionListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListBillableListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join FTB in db.FieldTicketBilingType on PO.BillingTypeId equals FTB.BilingTypeId into aa
                                    from FTB in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted
                                    orderby FTB.BilingTypeName
                                    select new SelectListItem()
                                    {
                                        Text = FTB.BilingTypeName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListBillableListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListBillableListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListBillableListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListBilledListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //var ListOfFilter = (from PO in db.PurchaseOrder
                //                    join INV in db.PurchaseOrderInvoices on PO.PurchaseOrderId equals INV.PurchaseOrderId into aa
                //                    from INV in aa.DefaultIfEmpty()
                //                    where PO.Status != (int)StatusEnum.Deleted
                //                    orderby INV.InvoiceNo
                //                    select new SelectListItem()
                //                    {
                //                        Text = INV.InvoiceNo != null ? "Yes" : "No",
                //                        //Value = AA.Id.ToString(),
                //                    }).Distinct().ToList();

                var ListOfFilter = new List<SelectListItem>
                                   {
                                       new SelectListItem{ Text="Yes"},
                                       new SelectListItem{ Text="No"},
                                   };
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListBilledListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListBilledListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListBilledListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join VDR in db.VendorMaster on PO.VendorId equals VDR.Id into aa
                                    from VDR in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted
                                    orderby VDR.VendorName
                                    select new SelectListItem()
                                    {
                                        Text = VDR.VendorName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListVendorListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListVendorListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListVendorListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListRequestorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join USR in db.Users on PO.CreatedBy equals USR.ID into aa
                                    from USR in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted
                                    orderby USR.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = USR.FirstName + " " + USR.LastName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListRequestorListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListRequestorListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListRequestorListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join LL in db.LeaseLocation on PO.LeaseLocationId equals LL.LeaseLocationId into aa
                                    from LL in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted
                                    orderby LL.LeaseLocationName
                                    select new SelectListItem()
                                    {
                                        Text = LL.LeaseLocationName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListLocationListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListLocationListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListLocationListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListSubmmitedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join USR in db.Users on PO.CreatedBy equals USR.ID into aa
                                    from USR in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted
                                    orderby USR.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = USR.FirstName + " " + USR.LastName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListSubmmitedByListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListSubmmitedByListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListSubmmitedByListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListApprovedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    where PO.Status != (int)StatusEnum.Deleted
                                    orderby PO.ApprovedBy
                                    select new SelectListItem()
                                    {
                                        Text = PO.ApprovedBy,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListApprovedByListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListApprovedByListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListApprovedByListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListInvoiceNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join INV in db.PurchaseOrderInvoices on PO.PurchaseOrderId equals INV.PurchaseOrderId into aa
                                    from INV in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted
                                    orderby INV.InvoiceNo
                                    select new SelectListItem()
                                    {
                                        Text = INV.InvoiceNo,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListInvoiceNumberListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListInvoiceNumberListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListInvoiceNumberListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POListBatchNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    where PO.Status != (int)StatusEnum.Deleted
                                    orderby PO.POName
                                    select new SelectListItem()
                                    {
                                        Text = (from BIM in db.BatchInvoiceMappping
                                                join POBI in db.PurchaseOrderBatchInvoices on BIM.BatchId equals POBI.BatchId
                                                where BIM.PurchaseOrderId == PO.PurchaseOrderId
                                                select POBI.BatchNo).FirstOrDefault(),
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POListBatchNumberListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POListBatchNumberListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POListBatchNumberListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }


        public ApiResponseModel POOpenPONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.PurchaseOrder
                                    where AA.Status != (int)StatusEnum.Deleted && AA.ApprovedStatus == (int)ApprovedStatusEnum.Approved && AA.POStatus == (int)POStatusEnum.Open && AA.POCriteriaStatus != 0
                                    orderby AA.PurchaseOrderNo
                                    select new SelectListItem()
                                    {
                                        Text = AA.PurchaseOrderNo,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POOpenPONumberListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POOpenPONumberListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POOpenPONumberListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POOpenPOTypeListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.PurchaseOrder
                                    join PRT in db.PORecurringType on AA.PORecurringTypeId equals PRT.PORecurringTypeId
                                    where AA.Status != (int)StatusEnum.Deleted && AA.ApprovedStatus == (int)ApprovedStatusEnum.Approved && AA.POStatus == (int)POStatusEnum.Open && AA.POCriteriaStatus != 0
                                    orderby PRT.PORecurringTypeName
                                    select new SelectListItem()
                                    {
                                        Text = PRT.PORecurringTypeName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POOpenPOTypeListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POOpenPOTypeListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POOpenPOTypeListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POOpenBillableListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join FTB in db.FieldTicketBilingType on PO.BillingTypeId equals FTB.BilingTypeId into aa
                                    from FTB in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted && PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved && PO.POStatus == (int)POStatusEnum.Open && PO.POCriteriaStatus != 0
                                    orderby FTB.BilingTypeName
                                    select new SelectListItem()
                                    {
                                        Text = FTB.BilingTypeName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POOpenBillableListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POOpenBillableListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POOpenBillableListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POOpenVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join VDR in db.VendorMaster on PO.VendorId equals VDR.Id into aa
                                    from VDR in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted && PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved && PO.POStatus == (int)POStatusEnum.Open && PO.POCriteriaStatus != 0
                                    orderby VDR.VendorName
                                    select new SelectListItem()
                                    {
                                        Text = VDR.VendorName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POOpenVendorListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POOpenVendorListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POOpenVendorListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POOpenRequestorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join USR in db.Users on PO.CreatedBy equals USR.ID into aa
                                    from USR in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted && PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved && PO.POStatus == (int)POStatusEnum.Open && PO.POCriteriaStatus != 0
                                    orderby USR.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = USR.FirstName + " " + USR.LastName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POOpenRequestorListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POOpenRequestorListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POOpenRequestorListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POOpenLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join LL in db.LeaseLocation on PO.LeaseLocationId equals LL.LeaseLocationId into aa
                                    from LL in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted && PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved && PO.POStatus == (int)POStatusEnum.Open && PO.POCriteriaStatus != 0
                                    orderby LL.LeaseLocationName
                                    select new SelectListItem()
                                    {
                                        Text = LL.LeaseLocationName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POOpenLocationListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POOpenLocationListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POOpenLocationListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POOpenSubmmitedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join USR in db.Users on PO.CreatedBy equals USR.ID into aa
                                    from USR in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted && PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved && PO.POStatus == (int)POStatusEnum.Open && PO.POCriteriaStatus != 0
                                    orderby USR.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = USR.FirstName + " " + USR.LastName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POOpenSubmmitedByListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POOpenSubmmitedByListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POOpenSubmmitedByListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POOpenApprovedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    where PO.Status != (int)StatusEnum.Deleted && PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved && PO.POStatus == (int)POStatusEnum.Open && PO.POCriteriaStatus != 0
                                    orderby PO.ApprovedBy
                                    select new SelectListItem()
                                    {
                                        Text = PO.ApprovedBy,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POOpenApprovedByListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POOpenApprovedByListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POOpenApprovedByListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POOpenInvoiceNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join INV in db.PurchaseOrderInvoices on PO.PurchaseOrderId equals INV.PurchaseOrderId into aa
                                    from INV in aa.DefaultIfEmpty()
                                    where PO.Status != (int)StatusEnum.Deleted && PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved && PO.POStatus == (int)POStatusEnum.Open && PO.POCriteriaStatus != 0 && INV.InvoiceId == db.PurchaseOrderInvoices.Where(p => p.PurchaseOrderId == PO.PurchaseOrderId).Select(p => p.InvoiceId).FirstOrDefault()
                                    orderby INV.InvoiceNo
                                    select new SelectListItem()
                                    {
                                        Text = INV.InvoiceNo,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POOpenInvoiceNumberListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POOpenInvoiceNumberListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POOpenInvoiceNumberListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POOpenBatchNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    where PO.Status != (int)StatusEnum.Deleted && PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved && PO.POStatus == (int)POStatusEnum.Open && PO.POCriteriaStatus != 0
                                    orderby PO.POName
                                    select new SelectListItem()
                                    {
                                        Text = (from BIM in db.BatchInvoiceMappping
                                                join POBI in db.PurchaseOrderBatchInvoices on BIM.BatchId equals POBI.BatchId
                                                where BIM.PurchaseOrderId == PO.PurchaseOrderId
                                                select POBI.BatchNo).FirstOrDefault(),
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POOpenBatchNumberListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POOpenBatchNumberListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POOpenBatchNumberListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }


        public ApiResponseModel POClosePONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from POBI in db.PurchaseOrderBatchInvoices
                                    join BIM in db.BatchInvoiceMappping on POBI.BatchId equals BIM.BatchId
                                    join PO in db.PurchaseOrder on BIM.PurchaseOrderId equals PO.PurchaseOrderId
                                    where PO.Status != (int)StatusEnum.Deleted && POBI.BatchStatus == 4
                                    orderby PO.PurchaseOrderNo
                                    select new SelectListItem()
                                    {
                                        Text = PO.PurchaseOrderNo,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POClosePONumberListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POClosePONumberListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POClosePONumberListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POCloseVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from POBI in db.PurchaseOrderBatchInvoices
                                    join BIM in db.BatchInvoiceMappping on POBI.BatchId equals BIM.BatchId
                                    join PO in db.PurchaseOrder on BIM.PurchaseOrderId equals PO.PurchaseOrderId
                                    join VDR in db.VendorMaster on PO.VendorId equals VDR.Id
                                    where PO.Status != (int)StatusEnum.Deleted && POBI.BatchStatus == 4
                                    orderby PO.PurchaseOrderNo
                                    select new SelectListItem()
                                    {
                                        Text = VDR.VendorName,
                                        //Value = AA.Id.ToString(),
                                    }).Distinct().ToList();

                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POCloseVendorListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POCloseVendorListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POCloseVendorListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        #endregion

        public ApiResponseModel MultiplePurchaseOrderInvoiceSave(List<PurchaseOrderInvoiceViewModel> request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            using IDbContextTransaction transaction = db.Database.BeginTransaction();
            try
            {
                SaveDoc doc = new SaveDoc();
                foreach (var item in request)
                {
                    string savedImageName = string.Empty;
                    if (item != null && item.Invoice.Length > 0)
                    {
                        MemoryStream ms = new MemoryStream();
                        string base64 = Convert.ToBase64String(item.Invoice);
                        ms.Dispose();

                        #region Save New Image
                        string name = Guid.NewGuid().ToString();
                        savedImageName = doc.SaveImage(base64, ImageTypeEnum.VendorPOInvoice, name, _hostingEnvironment, ImageSendType.Base64);
                        #endregion
                    }
                    //var purchaseOrderId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderNo == item.PurchaseOrderNo).PurchaseOrderId;
                    string billNo = GeneratePurchaseOrderBillNo();
                    PurchaseOrderInvoices invoice = new PurchaseOrderInvoices
                    {
                        InvoiceId = Guid.NewGuid(),
                        FileName = savedImageName,
                        CreatedBy = currentUserId,
                        CreatedDate = DateTime.Now,
                        VendorId = item.VendorId,
                        PurchaseOrderId = item.PurchaseOrderId,
                        VendorName = item.VendorName,
                        PaymentCycleId = item.PaymentCycleId,
                        PurchaseOrderNo = item.PurchaseOrderNo,
                        BillingAddress = item.BillingAddress,
                        InvoiceDate = item.InvoiceDate,
                        BillNo = billNo,
                        DueDate = item.DueDate,
                        Description = item.Description,
                        SubTotal = item.SubTotal,
                        SalesTaxId = item.SalesTaxId,
                        SalesTaxAmount = item.SalesTaxAmount,
                        SalesTaxPercentage = item.SalesTaxPercentage,
                        TaxTotal = item.TaxTotal,
                        Total = item.Total,
                        GrandTotal = item.GrandTotal,
                        DiscountType = item.DiscountType,
                        Discount = item.Discount,
                        ReceiptId = item.ReceiptId,
                        ApprovedStatus = (int)ApprovedStatusEnum.Pending
                    };
                    db.PurchaseOrderInvoices.Add(invoice);
                    db.SaveChanges();
                    SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                    seriesNo.BillNo = billNo;
                    db.Entry(seriesNo).State = EntityState.Modified;
                    if (item.InvoiceId == Guid.Empty) //Add Mode
                    {
                        List<PurchaseOrderInvoiceDetail> purchaseOrderInvoiceDetails = item.PurchaseOrderInvoiceDetailViewModels.Where(x => x.ItemCodeId != Guid.Empty).Select(p => new PurchaseOrderInvoiceDetail
                        {
                            InvoiceDetailId = Guid.NewGuid(),
                            InvoiceId = invoice.InvoiceId,
                            ItemCodeId = p.ItemCodeId,
                            PurchaseOrderDetailId = p.PurchaseOrderDetailId,
                            UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                            UOMName = p.UOMName,
                            ServiceStartDate = p.ServiceStartDate,
                            ServiceEndDate = p.ServiceEndDate,
                            Quantity = p.Quantity,
                            UnitPrice = p.UnitPrice,
                            Total = p.Total,
                            Tax = p.Tax,
                            Note = p.Note
                        }).ToList();
                        db.PurchaseOrderInvoiceDetail.AddRange(purchaseOrderInvoiceDetails);
                        List<PurchaseInvoiceItemDetailQty> purchaseInvoiceItemDetailQties = new List<PurchaseInvoiceItemDetailQty>();
                        foreach (var items in purchaseOrderInvoiceDetails)
                        {
                            foreach (PurchaseItemDetailQtyViewModel PurchaseItemDetailQtyViewModel in item.PurchaseItemDetailQtyViewModel.Where(p => p.ItemCodeId == items.ItemCodeId))
                            {
                                if (PurchaseItemDetailQtyViewModel.ServiceStartDate != null && PurchaseItemDetailQtyViewModel.ServiceEndDate != null)
                                {
                                    PurchaseInvoiceItemDetailQty purchaseInvoiceItemDetailQty = new PurchaseInvoiceItemDetailQty();
                                    purchaseInvoiceItemDetailQty.Id = Guid.NewGuid();
                                    purchaseInvoiceItemDetailQty.PurchaseOrderId = invoice.PurchaseOrderId.Value;
                                    purchaseInvoiceItemDetailQty.ItemCodeId = items.ItemCodeId.Value;
                                    purchaseInvoiceItemDetailQty.InvoiceId = items.InvoiceId;
                                    purchaseInvoiceItemDetailQty.ServiceStartDate = PurchaseItemDetailQtyViewModel.ServiceStartDate;
                                    purchaseInvoiceItemDetailQty.ServiceEndDate = PurchaseItemDetailQtyViewModel.ServiceEndDate;
                                    purchaseInvoiceItemDetailQty.ReceivedDate = DateTime.Now;
                                    purchaseInvoiceItemDetailQty.ReceivedBy = invoice.CreatedBy;
                                    purchaseInvoiceItemDetailQties.Add(purchaseInvoiceItemDetailQty);
                                }
                            }
                        }
                        db.PurchaseInvoiceItemDetailQty.AddRange(purchaseInvoiceItemDetailQties);
                    }

                    foreach (var itemInvoiceOCR in item.MainInvoiceOcrViewModels)
                    {
                        var OcrMain = db.MainInvoiceOcr.Where(p => p.VendorId == itemInvoiceOCR.VendorId && p.DestinationField.ToLower() == itemInvoiceOCR.DestinationField.ToLower()).FirstOrDefault();
                        if (OcrMain != null)
                        {
                            var ocrChildDelete = db.ChildInvoiceOcr.Where(p => p.MainInvoiceOcrId == OcrMain.Id).ToList();
                            db.ChildInvoiceOcr.RemoveRange(ocrChildDelete);
                            db.MainInvoiceOcr.Remove(OcrMain);
                        }
                        MainInvoiceOcr mainInvoice = new MainInvoiceOcr();
                        mainInvoice.VendorId = itemInvoiceOCR.VendorId;
                        mainInvoice.DestinationField = itemInvoiceOCR.DestinationField;
                        mainInvoice.CreatedDate = DateTime.Now;
                        mainInvoice.CreatedBy = itemInvoiceOCR.CreatedBy;
                        db.MainInvoiceOcr.Add(mainInvoice);
                        db.SaveChanges();

                        List<ChildInvoiceOcr> ChildInvoiceOcr = itemInvoiceOCR.ChildInvoiceOcr.Select(p => new ChildInvoiceOcr()
                        {
                            MainInvoiceOcrId = mainInvoice.Id,
                            Left = p.Left,
                            Top = p.Top
                        }).ToList();

                        db.ChildInvoiceOcr.AddRange(ChildInvoiceOcr);
                    }

                    if (item.ReceiptId != null && item.ReceiptId != Guid.Empty)
                    {
                        var Reci = db.PurchaseOrderReceiveItems.FirstOrDefault(p => p.Id == item.ReceiptId);
                        if (Reci != null)
                        {
                            Reci.InvoiceId = invoice.InvoiceId;
                            db.PurchaseOrderReceiveItems.Update(Reci);
                        }
                    }
                    db.SaveChanges();
                }
                transaction.Commit();
                response.Message = $"Purchase Order Invoices {CommonString.SaveMsg}";
                //response.Data = invoice.;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError($"PurchaseOrderRepo PurchaseOrderInvoiceSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Purchase Order Invoices {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel ProcessBillsSave(List<ProcessBillViewModel> request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var lastBillNo = db.ProcessBill
                       .OrderByDescending(b => b.BillNo)
                       .Select(b => (int?)b.BillNo) // Assuming BillNo is of type int
                       .FirstOrDefault() ?? 0;
                DataTable processBillsTable = ToDataTable(request.Select(p => new
                {
                    p.VendorName,
                    p.InvoiceNo,
                    p.InvoiceDate,
                    p.DueDate,
                    p.PoNo,
                    p.Total,
                    p.ImageName,
                    p.OriginalFileName
                }).ToList());
                using (var sqlConnection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    using (var sqlCommand = new SqlCommand("BulkInsertProcessBills", sqlConnection))
                    {
                        sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                        sqlCommand.Parameters.Add("@currentUserId", SqlDbType.UniqueIdentifier).Value = currentUserId;
                        sqlCommand.Parameters.AddWithValue("@request", processBillsTable);

                        sqlConnection.Open();
                        sqlCommand.ExecuteNonQuery();
                        sqlConnection.Close();
                    }
                }

                //foreach (var item in request)
                //{
                //    ProcessBill processBill = new ProcessBill();
                //    processBill.ProcessBillId = Guid.NewGuid();
                //    processBill.BillNo = GenerateProcessBillNo();
                //    processBill.VendorName = item.VendorName;
                //    processBill.InvoiceNo = item.InvoiceNo;
                //    processBill.InvoiceDate = item.InvoiceDate;
                //    processBill.DueDate = item.DueDate;
                //    processBill.PoNo = item.PoNo;
                //    processBill.Total = item.Total;
                //    processBill.ImageName = item.ImageName;
                //    processBill.CreatedBy = currentUserId;
                //    processBill.CreatedDate = DateTime.Now;
                //    processBill.Status = (int)StatusEnum.Active;
                //    db.ProcessBill.Add(processBill);
                //    db.SaveChanges();
                //}
                response.Data = lastBillNo;
                response.Message = $"Bills {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ProcessBillsSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bills {CommonString.SaveFailedMsg}";
            }
            return response;
        }


        public ApiResponseModel CheckDuplicateBills(List<ProcessBillViewModel> request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var uplodedData = request
                               .Select(p => new { p.OriginalFileName, p.VendorName, p.Total, p.DueDate })
                               .ToList();

                var duplicates = db.ProcessBill
                                    .Where(p => p.Status != (int)StatusEnum.Deleted)
                                    .AsEnumerable() // Switch to in-memory evaluation here
                                    .SelectMany(p => uplodedData
                                        .Where(v =>
                                            v.VendorName == p.VendorName &&
                                            v.Total == p.Total &&
                                            v.DueDate == p.DueDate)
                                            .Select(v => new ProcessBillViewModel
                                            {
                                                OriginalFileName = v.OriginalFileName,
                                                VendorName = p.VendorName
                                                // From uploaded data
                                            }))
                                     .GroupBy(x => new { x.OriginalFileName, x.VendorName })
                                    .Select(g => g.First()) // Take the first unique entry from each group
                                    .ToList();

                // Prepare response based on results
                if (duplicates.Any())
                {
                    response.Code = duplicates.Count == 1 ? 1 : 2; // 1 for one duplicate, 2 for multiple
                    response.Message = duplicates.Count == 1
                        ? "Duplicate bill found."
                        : "Multiple duplicate bills found.";
                    response.Data = duplicates;
                }
                else
                {
                    response.Code = 0; // No duplicates
                    response.Message = "No duplicate bills found.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo CheckDuplicateBills - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }

        public string GeneratePurchaseOrderBillNo()
        {
            string billNo = db.SeriesNoMaster.FirstOrDefault().BillNo;
            long bill = 0;
            bill = CommonMethods.ExtractNumbers(billNo);
            return billNo.Replace(bill.ToString(), "") + (bill + 1);

            //var billNo = db.PurchaseOrderInvoices.OrderByDescending(p => p.BillNo).Select(p => p.BillNo)?.FirstOrDefault();
            //if (billNo == null)
            //{
            //    return 1;
            //}
            //else
            //{
            //    return billNo.Value + 1;
            //}
        }

        public long GenerateProcessBillNo()
        {
            var billNo = db.ProcessBill.OrderByDescending(p => p.BillNo).Select(p => p.BillNo)?.FirstOrDefault();
            if (billNo == null)
            {
                return 1;
            }
            else
            {
                return billNo.Value + 1;
            }
        }

        public PurchaseOrderInvoiceDetailViewModel AddPurchaseOrderInvoiceDetailForBill(long vendorId, double term)
        {
            try
            {
                var customerList = (from c in db.Customer
                                    where c.Status == (int)StatusEnum.Active
                                     && !string.IsNullOrEmpty(c.BillComId)
                                    orderby c.CustomerName ascending
                                    select new SelectListItem()
                                    {
                                        Text = c.CustomerName,
                                        Value = c.CustomerId.ToString(),
                                    }).ToList();
                var branchLocationList = (from bl in db.BranchLocation
                                          where bl.Status == (int)StatusEnum.Active
                                           && !string.IsNullOrEmpty(bl.BillComId)
                                          orderby bl.BranchLocationName ascending
                                          select new SelectListItem()
                                          {
                                              Text = bl.BranchLocationName,
                                              Value = bl.BranchId.ToString(),
                                          }).ToList();
                var itemClassList = (from ic in db.ItemClass
                                     where ic.Status == (int)StatusEnum.Active
                                      && !string.IsNullOrEmpty(ic.BillComId)
                                     orderby ic.ItemClassName ascending
                                     select new SelectListItem()
                                     {
                                         Text = ic.ItemClassName,
                                         Value = ic.ItemClassId.ToString(),
                                     }).ToList();

                int page = 1;
                int pageSize = 25;
                var items = db.ItemCode.Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false));

                PurchaseOrderInvoiceDetailViewModel purchaseOrderInvoiceDetailViewModel = new PurchaseOrderInvoiceDetailViewModel();
                purchaseOrderInvoiceDetailViewModel.ListOfCustomer = customerList;
                purchaseOrderInvoiceDetailViewModel.ListOfLocation = branchLocationList;
                purchaseOrderInvoiceDetailViewModel.ListOfItemClass = itemClassList;
                purchaseOrderInvoiceDetailViewModel.ListOfItemDescription = items.OrderBy(dt => dt.ItemCodeName)
                                                                          .Skip((page - 1) * pageSize)
                                                                          .Take(pageSize)
                                                                          .Select(dt => new ItemCodeSelectListData
                                                                          {
                                                                              id = dt.ItemCodeId.ToString(), // Convert GUID to string
                                                                              text = dt.ItemCodeName,
                                                                              ItemName = dt.ItemName
                                                                          }).ToList();
                purchaseOrderInvoiceDetailViewModel.ListOfUOMVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                                           //join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                                                           //from uomt in bb.DefaultIfEmpty()
                                                                       where uomcv.Status == (int)StatusEnum.Active
                                                                      && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                      && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                                      && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                                                       orderby uomcv.CreatedDate
                                                                       select new SelectListItem()
                                                                       {
                                                                           Text = uomcv.UnitOfMeasureName,
                                                                           Value = uomcv.Id.ToString(),
                                                                           //UOMType = uomt.MeasureTypeName
                                                                       }).ToList();
                //purchaseOrderInvoiceDetailViewModel.ListOfGLCode = (from gl in db.EquipmentGLCode
                //                                                    where gl.Status == (int)StatusEnum.Active
                //                                                    && !string.IsNullOrEmpty(gl.BillComId)
                //                                                    select new SelectListItem()
                //                                                    {
                //                                                        Text = gl.GLName,
                //                                                        Value = gl.EquipmentGLCodeId.ToString()
                //                                                    }).ToList();
                // purchaseOrderInvoiceDetailViewModel.ListOfGLCode.Insert(0, new SelectListItem { Text = "+ Add New GLCode", Value = "-1" });

                // Pending // purchaseOrderInvoiceDetailViewModel.ListOfItemDescription.Insert(0, new SelectListItem { Text = "+ Add New Item Code", Value = "-1" });
                purchaseOrderInvoiceDetailViewModel.ServiceStartDate = DateTime.Now;
                purchaseOrderInvoiceDetailViewModel.ServiceEndDate = DateTime.Now.AddDays(term);
                return purchaseOrderInvoiceDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo AddEditFleet - {ex}");
                return null;
            }
        }

        public ApiResponseModel BillSave(PurchaseOrderInvoiceViewModel request, Guid currentUserId, string changesMadeby)
        {
            ApiResponseModel response = new ApiResponseModel();
            using IDbContextTransaction transaction = db.Database.BeginTransaction();
            try
            {
                bool Isdup = false;
                if (request.InvoiceId != Guid.Empty)
                    Isdup = db.PurchaseOrderInvoices.Any(p => (p.InvoiceNo.ToLower() == request.InvoiceNo.ToLower() && p.VendorId == request.VendorId) && p.InvoiceId != request.InvoiceId);
                else
                    Isdup = db.PurchaseOrderInvoices.Any(p => (p.InvoiceNo.ToLower() == request.InvoiceNo.ToLower() && p.VendorId == request.VendorId));

                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Invoice No {CommonString.AlreadyExist}!";
                    return response;
                }

                SaveDoc doc = new SaveDoc();

                string savedImageName = string.Empty;
                if (request.Invoice != null)
                {
                    MemoryStream ms = new MemoryStream();
                    string base64 = Convert.ToBase64String(request.Invoice);
                    ms.Dispose();

                    #region Save New Image
                    string name = Guid.NewGuid().ToString();
                    savedImageName = doc.SaveImage(base64, ImageTypeEnum.VendorPOInvoice, name, _hostingEnvironment, ImageSendType.Base64);
                    #endregion
                }
                var PoNo = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == request.PurchaseOrderId).PurchaseOrderNo;
                string billNo = GeneratePurchaseOrderBillNo();
                PurchaseOrderInvoices invoice = new PurchaseOrderInvoices
                {
                    InvoiceId = Guid.NewGuid(),
                    FileName = savedImageName,
                    CreatedBy = currentUserId,
                    CreatedDate = DateTime.Now,
                    VendorId = request.VendorId,
                    PurchaseOrderId = request.PurchaseOrderId,
                    VendorName = request.VendorName,
                    PaymentCycleId = request.PaymentCycleId,
                    PurchaseOrderNo = PoNo,
                    BillingAddress = request.BillingAddress,
                    InvoiceDate = request.InvoiceDate,
                    BillNo = billNo,
                    InvoiceNo = request.InvoiceNo,
                    DueDate = request.DueDate,
                    Description = request.Description,
                    SubTotal = request.SubTotal,
                    SalesTaxId = request.SalesTaxId,
                    SalesTaxAmount = request.SalesTaxAmount,
                    SalesTaxPercentage = request.SalesTaxPercentage,
                    TaxTotal = request.TaxTotal,
                    Total = request.Total,
                    GrandTotal = request.GrandTotal,
                    DiscountType = request.DiscountType,
                    Discount = request.Discount,
                    ReceiptId = request.ReceiptId,
                    ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                    BillDescription = request.BillDescription,
                    IsUseThisExpenseDescription = request.IsUseThisExpenseDescription,
                    BillPaymentStatus = (int)BillPaidStatusEnum.Pending,
                    Status = (int)StatusEnum.Active
                };
                db.PurchaseOrderInvoices.Add(invoice);
                db.SaveChanges();
                SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                seriesNo.BillNo = billNo;
                db.Entry(seriesNo).State = EntityState.Modified;
                if (request.InvoiceId == Guid.Empty) //Add Mode
                {
                    int lineOrderCounter = 0;
                    List<PurchaseOrderInvoiceDetail> purchaseOrderInvoiceDetails = request.PurchaseOrderInvoiceDetailViewModels.Where(x => x.ItemCodeId != Guid.Empty).Select(p => new PurchaseOrderInvoiceDetail
                    {
                        InvoiceDetailId = Guid.NewGuid(),
                        InvoiceId = invoice.InvoiceId,
                        ItemCodeId = p.ItemCodeId,
                        PurchaseOrderDetailId = p.PurchaseOrderDetailId,
                        UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                        UOMName = p.UOMName == null ? string.Empty : p.UOMName,
                        ServiceStartDate = p.ServiceStartDate,
                        ServiceEndDate = p.ServiceEndDate,
                        Quantity = p.Quantity,
                        UnitPrice = p.UnitPrice,
                        Total = p.Total,
                        Tax = p.Tax,
                        Note = p.Note,
                        GLCodeId = p.GLCodeId.HasValue ? p.GLCodeId.Value : (Guid?)null,
                        ItemClassId = p.ItemClassId,
                        LocationId = p.LocationId,
                        CustomerId = p.CustomerId,
                        JobBillable = p.IsBillable,
                        LineOrder = lineOrderCounter++
                    }).ToList();
                    db.PurchaseOrderInvoiceDetail.AddRange(purchaseOrderInvoiceDetails);
                    List<PurchaseInvoiceItemDetailQty> purchaseInvoiceItemDetailQties = new List<PurchaseInvoiceItemDetailQty>();
                    foreach (var items in purchaseOrderInvoiceDetails)
                    {
                        foreach (PurchaseItemDetailQtyViewModel PurchaseItemDetailQtyViewModel in request.PurchaseItemDetailQtyViewModel.Where(p => p.ItemCodeId == items.ItemCodeId))
                        {
                            if (PurchaseItemDetailQtyViewModel.ServiceStartDate != null && PurchaseItemDetailQtyViewModel.ServiceEndDate != null)
                            {
                                PurchaseInvoiceItemDetailQty purchaseInvoiceItemDetailQty = new PurchaseInvoiceItemDetailQty();
                                purchaseInvoiceItemDetailQty.Id = Guid.NewGuid();
                                purchaseInvoiceItemDetailQty.PurchaseOrderId = invoice.PurchaseOrderId.Value;
                                purchaseInvoiceItemDetailQty.ItemCodeId = items.ItemCodeId.Value;
                                purchaseInvoiceItemDetailQty.InvoiceId = items.InvoiceId;
                                purchaseInvoiceItemDetailQty.ServiceStartDate = PurchaseItemDetailQtyViewModel.ServiceStartDate;
                                purchaseInvoiceItemDetailQty.ServiceEndDate = PurchaseItemDetailQtyViewModel.ServiceEndDate;
                                purchaseInvoiceItemDetailQty.ReceivedDate = DateTime.Now;
                                purchaseInvoiceItemDetailQty.ReceivedBy = invoice.CreatedBy;
                                purchaseInvoiceItemDetailQties.Add(purchaseInvoiceItemDetailQty);
                            }
                        }
                    }
                    db.PurchaseInvoiceItemDetailQty.AddRange(purchaseInvoiceItemDetailQties);

                    #region New code for add time comment add

                    if (!string.IsNullOrEmpty(request.Description))
                    {
                        PurchaseOrderInvoiceComments POComment = new PurchaseOrderInvoiceComments()
                        {
                            Id = Guid.NewGuid(),
                            CommentDate = DateTime.Now,
                            Comments = request.Description,
                            CommentedBy = changesMadeby,
                            InvoiceId = invoice.InvoiceId,
                            IsCommentFromAdminPanel = true,
                            UserType = (int)POInvoiceCommentUserTypeEnum.All
                        };
                        db.PurchaseOrderInvoiceComments.Add(POComment);
                    }
                    #endregion
                }

                foreach (var itemInvoiceOCR in request.MainInvoiceOcrViewModels)
                {
                    var OcrMain = db.MainInvoiceOcr.Where(p => p.VendorId == request.VendorId && p.DestinationField.ToLower() == itemInvoiceOCR.DestinationField.ToLower()).FirstOrDefault();
                    if (OcrMain != null)
                    {
                        var ocrChildDelete = db.ChildInvoiceOcr.Where(p => p.MainInvoiceOcrId == OcrMain.Id).ToList();
                        db.ChildInvoiceOcr.RemoveRange(ocrChildDelete);
                        db.SaveChanges();
                        db.MainInvoiceOcr.Remove(OcrMain);
                    }
                    MainInvoiceOcr mainInvoice = new MainInvoiceOcr();
                    mainInvoice.VendorId = request.VendorId;
                    mainInvoice.DestinationField = itemInvoiceOCR.DestinationField;
                    mainInvoice.CreatedDate = DateTime.Now;
                    mainInvoice.CreatedBy = itemInvoiceOCR.CreatedBy;
                    db.MainInvoiceOcr.Add(mainInvoice);
                    db.SaveChanges();

                    List<ChildInvoiceOcr> ChildInvoiceOcr = itemInvoiceOCR.ChildInvoiceOcr.Select(p => new ChildInvoiceOcr()
                    {
                        MainInvoiceOcrId = mainInvoice.Id,
                        Left = p.Left,
                        Top = p.Top
                    }).ToList();

                    db.ChildInvoiceOcr.AddRange(ChildInvoiceOcr);
                }

                if (request.ReceiptId != null && request.ReceiptId != Guid.Empty)
                {
                    var Reci = db.PurchaseOrderReceiveItems.FirstOrDefault(p => p.Id == request.ReceiptId);
                    if (Reci != null)
                    {
                        Reci.InvoiceId = invoice.InvoiceId;
                        db.PurchaseOrderReceiveItems.Update(Reci);
                    }
                }



                var ProcessedBill = db.ProcessBill.FirstOrDefault(p => p.ImageName == request.InvoiceFileName);
                if (ProcessedBill != null)
                {

                    #region New Code For Save Atatchement

                    if (!string.IsNullOrEmpty(request.AttchementBase64))
                    {
                        PurchaseOrderInvoiceAttachement purchaseOrderInvoiceAttachement = new PurchaseOrderInvoiceAttachement();
                        string imageBase64 = request.AttchementBase64;

                        //string name = ProcessedBill.ImageName; // this code will generate as database 

                        // Extract file name without extension and the file extension
                        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(ProcessedBill.OriginalFileName);
                        string fileExtension = Path.GetExtension(ProcessedBill.OriginalFileName);

                        // Append current DateTime ticks
                        //string name = $"{fileNameWithoutExtension}_{DateTime.Now.Ticks}{fileExtension}";
                        string name = $"{fileNameWithoutExtension}_{DateTime.Now.Ticks}";

                        string savedImageNameAttchment = doc.SaveImage(imageBase64, ImageTypeEnum.POInvoiceAttachement, name, _hostingEnvironment, ImageSendType.Base64);

                        purchaseOrderInvoiceAttachement.Id = Guid.NewGuid();
                        purchaseOrderInvoiceAttachement.UniqueFileName = savedImageNameAttchment;
                        purchaseOrderInvoiceAttachement.PurchaseOrderInvoiceId = invoice.InvoiceId;
                        purchaseOrderInvoiceAttachement.FileName = ProcessedBill.OriginalFileName;
                        purchaseOrderInvoiceAttachement.CreatedDate = DateTime.Now;
                        db.PurchaseOrderInvoiceAttachement.Add(purchaseOrderInvoiceAttachement);

                    }
                    #endregion

                    ProcessedBill.Status = (int)StatusEnum.Deleted;
                    db.Entry(ProcessedBill).State = EntityState.Modified;

                }
                db.SaveChanges();

                transaction.Commit();
                response.Message = $"Bill {CommonString.SaveMsg}";
                response.Data = request.InvoiceFileName;

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.BillsApproval, invoice.InvoiceId.ToString(), request.InvoiceId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeby, request.InvoiceId == Guid.Empty ? false : true);

                ////bool IsSyncWithBill = false;
                ////string Syncbill = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCBill")?.Value;
                ////IsSyncWithBill = !string.IsNullOrEmpty(Syncbill) ?
                ////                        bool.Parse(Syncbill) : false;
                ////if (IsSyncWithBill)
                ////{
                ////    _billDotComRepo.CreateOrUpdateBillSoloToBilCom(request, invoice.BillComId, invoice.InvoiceId).GetAwaiter().GetResult();
                ////}
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError($"PurchaseOrderRepo BillSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bill {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetRecieptByPo(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var lstOfrecieptUsed = db.PurchaseOrderInvoices.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(p => p.ReceiptId).ToList();

                var ListOfReceipt = (from pr in db.PurchaseOrderReceiveItems
                                         //join pi in db.PurchaseOrderInvoices on pr.Id equals pi.ReceiptId into aa
                                         //from pi in aa.DefaultIfEmpty()
                                     where pr.Status == (int)StatusEnum.Active && pr.PurchaseOrderId == purchaseOrderId /*&& pi.ReceiptId == null */
                                     orderby pr.ReceiptNo ascending
                                     select new SelectListItem()
                                     {
                                         Text = pr.ReceiptNo,
                                         Value = pr.Id.ToString(),
                                     }).ToList();
                response.Data = ListOfReceipt.Where(p => !lstOfrecieptUsed.Contains(Guid.Parse(p.Value))).ToList();
                response.Message = "Get receipt Success.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetRecieptByPo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetRecieptByPo failed.";
            }
            return response;
        }

        public ApiResponseModel DeleteBill(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ProcessBill processBill = db.ProcessBill.FirstOrDefault(p => p.ProcessBillId == id);
                if (processBill != null)
                {
                    db.ProcessBill.Remove(processBill);
                    db.SaveChanges();
                    response.Message = $"Bill {CommonString.DeleteMsg}";
                    response.Data = processBill.ImageName;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo DeleteBill - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel DeleteBills(DeleteBills request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<ProcessBill> processBills = db.ProcessBill.Where(p => request.BillIds.Contains(p.ProcessBillId)).ToList();
                if (processBills != null)
                {
                    response.Data = processBills.Select(p => p.ImageName).ToList();
                    db.SaveChanges();
                    db.ProcessBill.RemoveRange(processBills);
                    db.SaveChanges();
                    response.Message = $"Bills {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo DeleteExpensies - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Expensies delete failed!";
            }
            return response;
        }

        public ApiResponseModel POtoAssetTransactionBranchListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    ListOfFilter = (from po in db.PurchaseOrder
                                    join bl in db.BranchLocation on po.BranchLocationId equals bl.BranchId into blGroup
                                    from bl in blGroup.DefaultIfEmpty()
                                    join pod in db.PurchaseOrderDetail on po.PurchaseOrderId equals pod.PurchaseOrderId into podGroup
                                    from pod in podGroup.DefaultIfEmpty()
                                    where po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                          && pod.IsRogueAsset == true
                                          && po.Status != 3
                                          && pod.Qty != pod.ConvertedItemCount
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = bl.BranchLocationName,
                                    }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                }
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POtoAssetTransactionBranchListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POtoAssetTransactionBranchListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POtoAssetTransactionBranchListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POtoAssetPOListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    ListOfFilter = (from po in db.PurchaseOrder
                                    join pod in db.PurchaseOrderDetail on po.PurchaseOrderId equals pod.PurchaseOrderId into podGroup
                                    from pod in podGroup.DefaultIfEmpty()
                                    where po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                          && pod.IsRogueAsset == true
                                          && po.Status != 3
                                          && pod.Qty != pod.ConvertedItemCount
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = po.PurchaseOrderNo,
                                    }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                }
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POtoAssetPOListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POtoAssetPOListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POtoAssetPOListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POtoAssetLocationListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    ListOfFilter = (from po in db.PurchaseOrder
                                    join ll in db.LeaseLocation on po.LeaseLocationId equals ll.LeaseLocationId into llGroup
                                    from ll in llGroup.DefaultIfEmpty()
                                    join pod in db.PurchaseOrderDetail on po.PurchaseOrderId equals pod.PurchaseOrderId into podGroup
                                    from pod in podGroup.DefaultIfEmpty()
                                    where po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                          && pod.IsRogueAsset == true
                                          && po.Status != 3
                                          && pod.Qty != pod.ConvertedItemCount
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = ll.LeaseLocationName,
                                    }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                }
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POtoAssetLocationListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POtoAssetLocationListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POtoAssetLocationListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POtoAseetTransactionTypeListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = new List<SelectListItem>
                    {
                        new SelectListItem{ Text="Purchase"},
                    };
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POtoAseetTransactionTypeListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POtoAseetTransactionTypeListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POtoAseetTransactionTypeListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POtoAseetItemDescListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    ListOfFilter = (from po in db.PurchaseOrder
                                    join pod in db.PurchaseOrderDetail on po.PurchaseOrderId equals pod.PurchaseOrderId into podGroup
                                    from pod in podGroup.DefaultIfEmpty()
                                    join ic in db.ItemCode on pod.ItemCodeId equals ic.ItemCodeId into icGroup
                                    from ic in icGroup.DefaultIfEmpty()
                                    where po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                          && pod.IsRogueAsset == true
                                          && po.Status != 3
                                          && pod.Qty != pod.ConvertedItemCount
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = ic.ItemCodeName,
                                    }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                }
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POtoAseetItemDescListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POtoAseetItemDescListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POtoAseetItemDescListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ArchivedPONumberListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from po in db.PurchaseOrder
                                    where po.ApprovedStatus == 2 && po.POStatus == (int)POStatusEnum.Close && po.Status != 3 &&
                                          ((po.PORecurringTypeId == 1 && db.JobTicketsPOMapping.Count(jpm => jpm.PurchaseOrderId == po.PurchaseOrderId) > 0) || po.IsManualyAchive == true) &&
                                          (po.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(p => p.PurchaseOrderId == po.PurchaseOrderId && (currentUserId != Guid.Empty ? p.AssignedToId == currentUserId : true)))
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = po.PurchaseOrderNo,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ArchivedPONumberListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ArchivedPONumberListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ArchivedPONumberListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ArchivedPOTypeListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from po in db.PurchaseOrder
                                    join prt in db.PORecurringType on po.PORecurringTypeId equals prt.PORecurringTypeId
                                    where po.ApprovedStatus == 2 && po.POStatus == (int)POStatusEnum.Close && po.Status != 3 &&
                                          ((po.PORecurringTypeId == 1 && db.JobTicketsPOMapping.Count(jpm => jpm.PurchaseOrderId == po.PurchaseOrderId) > 0) || po.IsManualyAchive == true) &&
                                          (po.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(p => p.PurchaseOrderId == po.PurchaseOrderId && (currentUserId != Guid.Empty ? p.AssignedToId == currentUserId : true)))
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = prt.PORecurringTypeName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ArchivedPOTypeListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ArchivedPOTypeListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ArchivedPOTypeListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ArchivedPOActionListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from po in db.PurchaseOrder
                                    where po.ApprovedStatus == 2 && po.POStatus == (int)POStatusEnum.Close && po.Status != 3 &&
                                          ((po.PORecurringTypeId == 1 && db.JobTicketsPOMapping.Count(jpm => jpm.PurchaseOrderId == po.PurchaseOrderId) > 0) || po.IsManualyAchive == true) &&
                                          (po.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(p => p.PurchaseOrderId == po.PurchaseOrderId && (currentUserId != Guid.Empty ? p.AssignedToId == currentUserId : true)))
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = (po.PORecurringTypeId == 1 && db.JobTicketsPOMapping.Count(jpm => jpm.PurchaseOrderId == po.PurchaseOrderId) > 0) || po.IsManualyAchive == true ? "Archived" : "Not Archived",
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ArchivedPOActionListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ArchivedPOActionListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ArchivedPOActionListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ArchivedPOBillableListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from po in db.PurchaseOrder
                                    join ftb in db.FieldTicketBilingType on po.BillingTypeId equals ftb.BilingTypeId into ftbGroup
                                    from ftb in ftbGroup.DefaultIfEmpty()
                                    where po.ApprovedStatus == 2 && po.POStatus == (int)POStatusEnum.Close && po.Status != 3 &&
                                          ((po.PORecurringTypeId == 1 && db.JobTicketsPOMapping.Count(jpm => jpm.PurchaseOrderId == po.PurchaseOrderId) > 0) || po.IsManualyAchive == true) &&
                                          (po.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(p => p.PurchaseOrderId == po.PurchaseOrderId && (currentUserId != Guid.Empty ? p.AssignedToId == currentUserId : true)))
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = ftb.BilingTypeName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ArchivedPOBillableListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ArchivedPOBillableListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ArchivedPOBillableListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ArchivedPOVendorListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from po in db.PurchaseOrder
                                    join vdr in db.VendorMaster on po.VendorId equals vdr.Id
                                    where po.ApprovedStatus == 2 && po.POStatus == (int)POStatusEnum.Close && po.Status != 3 &&
                                          ((po.PORecurringTypeId == 1 && db.JobTicketsPOMapping.Count(jpm => jpm.PurchaseOrderId == po.PurchaseOrderId) > 0) || po.IsManualyAchive == true) &&
                                          (po.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(p => p.PurchaseOrderId == po.PurchaseOrderId && (currentUserId != Guid.Empty ? p.AssignedToId == currentUserId : true)))
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = vdr.VendorName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ArchivedPOVendorListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ArchivedPOVendorListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ArchivedPOVendorListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ArchivedPORequestorListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from po in db.PurchaseOrder
                                    join usr in db.Users on po.CreatedBy equals usr.ID
                                    where po.ApprovedStatus == 2 && po.POStatus == (int)POStatusEnum.Close && po.Status != 3 &&
                                          ((po.PORecurringTypeId == 1 && db.JobTicketsPOMapping.Count(jpm => jpm.PurchaseOrderId == po.PurchaseOrderId) > 0) || po.IsManualyAchive == true) &&
                                         (po.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(p => p.PurchaseOrderId == po.PurchaseOrderId && (currentUserId != Guid.Empty ? p.AssignedToId == currentUserId : true)))
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = usr.FirstName + " " + usr.LastName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ArchivedPORequestorListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ArchivedPORequestorListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ArchivedPORequestorListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ArchivedPOLocationListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from po in db.PurchaseOrder
                                    join ll in db.LeaseLocation on po.LeaseLocationId equals ll.LeaseLocationId into llGroup
                                    from ll in llGroup.DefaultIfEmpty()
                                    where po.ApprovedStatus == 2 && po.POStatus == (int)POStatusEnum.Close && po.Status != 3 &&
                                          ((po.PORecurringTypeId == 1 && db.JobTicketsPOMapping.Count(jpm => jpm.PurchaseOrderId == po.PurchaseOrderId) > 0) || po.IsManualyAchive == true) &&
                                          (po.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(p => p.PurchaseOrderId == po.PurchaseOrderId && (currentUserId != Guid.Empty ? p.AssignedToId == currentUserId : true)))
                                    orderby po.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = ll.LeaseLocationName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ArchivedPOLocationListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ArchivedPOLocationListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ArchivedPOLocationListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }


        public ApiResponseModel AssignAssetIDSListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    ListOfFilter = (from aa in db.AssignAsset
                                    join ic in db.ItemCode on aa.ItemCodeId equals ic.ItemCodeId
                                    join po in db.PurchaseOrder on aa.PurchaseOrderId equals po.PurchaseOrderId
                                    select new SelectListItem()
                                    {
                                        Text = aa.AssignAssetNo,
                                    }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                }
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " AssignAssetIDSListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AssignAssetIDSListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AssignAssetIDSListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel AssignAssetDescListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    ListOfFilter = (from aa in db.AssignAsset
                                    join ic in db.ItemCode on aa.ItemCodeId equals ic.ItemCodeId
                                    join po in db.PurchaseOrder on aa.PurchaseOrderId equals po.PurchaseOrderId
                                    select new SelectListItem()
                                    {
                                        Text = ic.ItemCodeName,
                                    }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                }
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " AssignAssetDescListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AssignAssetDescListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AssignAssetDescListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel AssignAssetCategoryListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    ListOfFilter = (from aa in db.AssignAsset
                                    join ic in db.ItemCode on aa.ItemCodeId equals ic.ItemCodeId
                                    join po in db.PurchaseOrder on aa.PurchaseOrderId equals po.PurchaseOrderId
                                    join ac in db.AssetCategory on aa.AssetCategoryId equals ac.AssetCategoryId
                                    select new SelectListItem()
                                    {
                                        Text = ac.AssetCategoryName,
                                    }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                }
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " AssignAssetCategoryListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AssignAssetCategoryListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AssignAssetCategoryListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel AssignAssetDepartmentListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    ListOfFilter = (from aa in db.AssignAsset
                                    join ic in db.ItemCode on aa.ItemCodeId equals ic.ItemCodeId
                                    join po in db.PurchaseOrder on aa.PurchaseOrderId equals po.PurchaseOrderId
                                    join dpt in db.Department on aa.DepartmentId equals dpt.DepartmentId into dptJoin
                                    from dpt in dptJoin.DefaultIfEmpty()
                                    select new SelectListItem()
                                    {
                                        Text = dpt.DepartmentName,
                                    }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                }
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " AssignAssetAssignToListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AssignAssetDepartmentListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AssignAssetDepartmentListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel AssignAssetAssignToListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    ListOfFilter = (from aa in db.AssignAsset
                                    join ic in db.ItemCode on aa.ItemCodeId equals ic.ItemCodeId
                                    join po in db.PurchaseOrder on aa.PurchaseOrderId equals po.PurchaseOrderId
                                    join usr in db.Users on aa.SupervisorId equals usr.ID into usrJoin
                                    from usr in usrJoin.DefaultIfEmpty()
                                    select new SelectListItem()
                                    {
                                        Text = usr.FirstName + " " + usr.LastName,
                                    }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                }
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " AssignAssetAssignToListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AssignAssetAssignToListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AssignAssetAssignToListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel AssignAssetCurrentAdminListFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    ListOfFilter = (from aa in db.AssignAsset
                                    join ic in db.ItemCode on aa.ItemCodeId equals ic.ItemCodeId
                                    join po in db.PurchaseOrder on aa.PurchaseOrderId equals po.PurchaseOrderId
                                    join crb in db.Users on aa.CreatedBy equals crb.ID into crbJoin
                                    from crb in crbJoin.DefaultIfEmpty()
                                    select new SelectListItem()
                                    {
                                        Text = crb.FirstName + " " + crb.LastName,
                                    }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                }
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " AssignAssetAssignToListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AssignAssetCurrentAdminListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AssignAssetCurrentAdminListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel POReleaseNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                    join po in db.PurchaseOrder on pr.PurchaseOrderId equals po.PurchaseOrderId
                                    where pr.ReleasedTransferredType == "Release"
                                    orderby po.PurchaseOrderNo
                                    select new SelectListItem()
                                    {
                                        Text = po.PurchaseOrderNo,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POReleaseNumberFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POReleaseNumberFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POReleaseNumberFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POReleaseUserNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                    join us in db.Users on pr.LogBy equals us.ID
                                    where pr.ReleasedTransferredType == "Release"
                                    orderby us.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = us.FirstName + " " + us.LastName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POReleaseUserNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POReleaseUserNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POReleaseUserNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POReleaseGLCodeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                    join gl in db.EquipmentGLCode on pr.GLCodeId equals gl.EquipmentGLCodeId into aa
                                    from gl in aa.DefaultIfEmpty()
                                    where pr.ReleasedTransferredType == "Release"
                                    orderby gl.GLCode
                                    select new SelectListItem()
                                    {
                                        Text = gl.GLCode,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POReleaseGLCodeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POReleaseGLCodeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POReleaseGLCodeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POReleaseHaulerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                    join hl in db.Hauler on pr.HaulerId equals hl.Id into bb
                                    from hl in bb.DefaultIfEmpty()
                                    where pr.ReleasedTransferredType == "Release"
                                    orderby hl.HaulerName
                                    select new SelectListItem()
                                    {
                                        Text = hl.HaulerName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POReleaseHaulerNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POReleaseHaulerNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POReleaseHaulerNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel POTransferNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                    join po in db.PurchaseOrder on pr.PurchaseOrderId equals po.PurchaseOrderId
                                    where pr.ReleasedTransferredType == "Transfer"
                                    orderby po.PurchaseOrderNo
                                    select new SelectListItem()
                                    {
                                        Text = po.PurchaseOrderNo,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POTransferNumberFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POTransferNumberFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POTransferNumberFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POTransferUserNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                    join us in db.Users on pr.LogBy equals us.ID
                                    where pr.ReleasedTransferredType == "Transfer"
                                    orderby us.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = us.FirstName + " " + us.LastName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POTransferUserNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POTransferUserNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POTransferUserNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POTransferReceiptNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                    join sp in db.Users on pr.RecipientId equals sp.ID into cc
                                    from sup in cc.DefaultIfEmpty()
                                    where pr.ReleasedTransferredType == "Transfer"
                                    orderby sup.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = sup.FirstName + " " + sup.LastName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POTransferReceiptNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POTransferReceiptNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POTransferReceiptNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POTransferBillingTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                    where pr.ReleasedTransferredType == "Transfer"
                                    orderby pr.LogDate descending
                                    select new SelectListItem()
                                    {
                                        Text = db.FieldTicketBilingType.Where(p => p.BilingTypeId == pr.BillingTypeId).Select(p => p.BilingTypeName).FirstOrDefault(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POTransferBillingTypeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POTransferBillingTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POTransferBillingTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel POTransferProjectNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pr in db.PurchaseOrderReleaseTransferLogHistory
                                    where pr.ReleasedTransferredType == "Transfer"
                                    orderby pr.LogDate descending
                                    select new SelectListItem()
                                    {
                                        Text = db.Project.Where(p => p.ProjectId == pr.ProjectId).Select(p => p.ProjectName).FirstOrDefault(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " POTransferProjectNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo POTransferProjectNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"POTransferProjectNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }


        public ApiResponseModel BillsNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.ProcessBill
                                    where e.Status != (int)StatusEnum.Deleted
                                    select new SelectListItem()
                                    {
                                        Text = Convert.ToString(e.BillNo),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "BillsNoFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo BillsNoFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BillsNoFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel BillVendorNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.ProcessBill
                                    where e.Status != (int)StatusEnum.Deleted
                                    select new SelectListItem()
                                    {
                                        Text = e.VendorName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "BillVendorNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo BillVendorNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BillVendorNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel BillInvoiceNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.ProcessBill
                                    where e.Status != (int)StatusEnum.Deleted
                                    select new SelectListItem()
                                    {
                                        Text = e.InvoiceNo,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "BillInvoiceNumberFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo BillInvoiceNumberFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BillInvoiceNumberFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel BillsPoNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.ProcessBill
                                    where e.Status != (int)StatusEnum.Deleted
                                    select new SelectListItem()
                                    {
                                        Text = e.PoNo,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "BillsPoNumberFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo BillsPoNumberFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BillsPoNumberFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel HoldBillsNoFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join POI in db.PurchaseOrderInvoices on new { PO.PurchaseOrderId, ApprovedStatus = (int)ApprovedStatusEnum.Rejected } equals new { PurchaseOrderId = POI.PurchaseOrderId.HasValue ? POI.PurchaseOrderId.Value : Guid.Empty, POI.ApprovedStatus }
                                    where (PO.CreatedBy == currentUserId ||
                                    db.PurchaseOrderAssignToMapping.Any(pm => pm.PurchaseOrderId == PO.PurchaseOrderId && (currentUserId != Guid.Empty ? pm.AssignedToId == currentUserId : true)))
                                    select new SelectListItem()
                                    {
                                        Text = POI.InvoiceNo,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "HoldBillsNoFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo HoldBillsNoFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"HoldBillsNoFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel HoldBillVendorNameFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join POI in db.PurchaseOrderInvoices on new { PO.PurchaseOrderId, ApprovedStatus = (int)ApprovedStatusEnum.Rejected } equals new { PurchaseOrderId = POI.PurchaseOrderId.HasValue ? POI.PurchaseOrderId.Value : Guid.Empty, POI.ApprovedStatus }
                                    where (PO.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(pm => pm.PurchaseOrderId == PO.PurchaseOrderId && (currentUserId != Guid.Empty ? pm.AssignedToId == currentUserId : true)))
                                    select new SelectListItem()
                                    {
                                        Text = POI.VendorName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "HoldBillsNoFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo HoldBillVendorNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"HoldBillVendorNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel HoldBillPONumberFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join POI in db.PurchaseOrderInvoices on new { PO.PurchaseOrderId, ApprovedStatus = (int)ApprovedStatusEnum.Rejected } equals new { PurchaseOrderId = POI.PurchaseOrderId.HasValue ? POI.PurchaseOrderId.Value : Guid.Empty, POI.ApprovedStatus }
                                    where (PO.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(pm => pm.PurchaseOrderId == PO.PurchaseOrderId && (currentUserId != Guid.Empty ? pm.AssignedToId == currentUserId : true)))
                                    select new SelectListItem()
                                    {
                                        Text = PO.PurchaseOrderNo,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "HoldBillPONumberFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo HoldBillPONumberFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"HoldBillPONumberFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel UnPaidBillsNoFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }

                //var ListOfFilter = (from PO in db.PurchaseOrder
                //                    join POI in db.PurchaseOrderInvoices on new { PO.PurchaseOrderId, ApprovedStatus = (int)ApprovedStatusEnum.Approved } equals new { POI.PurchaseOrderId, ApprovedStatus = (int)ApprovedStatusEnum.Pending } into temp
                //                    from poi in temp.DefaultIfEmpty()
                //                    where PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                //                          db.PurchaseOrderAssignToMapping.Any(pm => pm.PurchaseOrderId == PO.PurchaseOrderId && (currentUserId != Guid.Empty ? pm.AssignedToId == currentUserId : true))
                //                    select new SelectListItem()
                //                    {
                //                        Text = poi.InvoiceNo,
                //                    }).Distinct().ToList();

                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join POI in db.PurchaseOrderInvoices on PO.PurchaseOrderId equals POI.PurchaseOrderId
                                    where POI.ApprovedStatus == (int)ApprovedStatusEnum.Approved || POI.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                    where PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                          (PO.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(pm => pm.PurchaseOrderId == PO.PurchaseOrderId && (currentUserId != Guid.Empty ? pm.AssignedToId == currentUserId : true)))
                                    select new SelectListItem()
                                    {
                                        Text = POI.InvoiceNo,
                                    }).Distinct().ToList();

                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "UnPaidBillsNoFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo UnPaidBillsNoFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"UnPaidBillsNoFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel UnPaidHoldBillVendorNameFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join POI in db.PurchaseOrderInvoices on PO.PurchaseOrderId equals POI.PurchaseOrderId
                                    where POI.ApprovedStatus == (int)ApprovedStatusEnum.Approved || POI.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                    where PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                          (PO.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(pm => pm.PurchaseOrderId == PO.PurchaseOrderId && (currentUserId != Guid.Empty ? pm.AssignedToId == currentUserId : true)))
                                    select new SelectListItem()
                                    {
                                        Text = POI.VendorName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "UnPaidHoldBillVendorNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo UnPaidHoldBillVendorNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"UnPaidHoldBillVendorNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel UnPaidHoldBillPONumberFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from PO in db.PurchaseOrder
                                    join POI in db.PurchaseOrderInvoices on PO.PurchaseOrderId equals POI.PurchaseOrderId
                                    where POI.ApprovedStatus == (int)ApprovedStatusEnum.Approved || POI.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                    where PO.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                          (PO.CreatedBy == currentUserId || db.PurchaseOrderAssignToMapping.Any(pm => pm.PurchaseOrderId == PO.PurchaseOrderId && (currentUserId != Guid.Empty ? pm.AssignedToId == currentUserId : true)))
                                    select new SelectListItem()
                                    {
                                        Text = PO.PurchaseOrderNo,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "UnPaidHoldBillPONumberFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo UnPaidHoldBillPONumberFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"UnPaidHoldBillPONumberFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel BatchBillsBatchNoFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from POBI in db.PurchaseOrderBatchInvoices
                                    where db.PurchaseOrderAssignToMapping
                                          .Any(pm => db.BatchInvoiceMappping
                                                      .Any(bim => pm.PurchaseOrderId == bim.PurchaseOrderId && (currentUserId != Guid.Empty ? pm.AssignedToId == currentUserId : true)))
                                    select new SelectListItem()
                                    {
                                        Text = POBI.BatchNo,
                                    }).Distinct().ToList();


                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "BatchBillsBatchNoFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo BatchBillsBatchNoFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BatchBillsBatchNoFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel BatchBillSubmitedByNameFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from POBI in db.PurchaseOrderBatchInvoices
                                    join USR in db.Users on POBI.CreatedBy equals USR.ID
                                    where db.PurchaseOrderAssignToMapping
                                          .Any(pm => db.BatchInvoiceMappping
                                                      .Any(bim => pm.PurchaseOrderId == bim.PurchaseOrderId && (currentUserId != Guid.Empty ? pm.AssignedToId == currentUserId : true)))
                                    select new SelectListItem()
                                    {
                                        Text = USR.FirstName + " " + USR.LastName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "BatchBillSubmitedByNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo BatchBillSubmitedByNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BatchBillSubmitedByNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ClosedBillsNoFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from PBI in db.PurchaseOrderBatchInvoices
                                    join BIM in db.BatchInvoiceMappping on PBI.BatchId equals BIM.BatchId
                                    join POI in db.PurchaseOrderInvoices on BIM.InvoiceId equals POI.InvoiceId
                                    where PBI.BatchStatus == (int)BatchStatusEnum.ApproveAndSendToBillDotCom
                                    select new SelectListItem()
                                    {
                                        Text = POI.InvoiceNo,
                                    }).Distinct().ToList();

                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "ClosedBillsNoFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ClosedBillsNoFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClosedBillsNoFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel CloseddBillVendorNameFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from PBI in db.PurchaseOrderBatchInvoices
                                    join BIM in db.BatchInvoiceMappping on PBI.BatchId equals BIM.BatchId
                                    join POI in db.PurchaseOrderInvoices on BIM.InvoiceId equals POI.InvoiceId
                                    join vm in db.VendorMaster on POI.VendorId equals vm.Id
                                    where PBI.BatchStatus == (int)BatchStatusEnum.ApproveAndSendToBillDotCom
                                    select new SelectListItem()
                                    {
                                        Text = vm.VendorName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "CloseddBillVendorNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo CloseddBillVendorNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CloseddBillVendorNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ClosedBillPONumberFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from PBI in db.PurchaseOrderBatchInvoices
                                    join BIM in db.BatchInvoiceMappping on PBI.BatchId equals BIM.BatchId
                                    join POI in db.PurchaseOrderInvoices on BIM.InvoiceId equals POI.InvoiceId
                                    join PO in db.PurchaseOrder on POI.PurchaseOrderId equals PO.PurchaseOrderId
                                    where PBI.BatchStatus == (int)BatchStatusEnum.ApproveAndSendToBillDotCom
                                    select new SelectListItem()
                                    {
                                        Text = PO.PurchaseOrderNo,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "ClosedBillPONumberFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ClosedBillPONumberFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClosedBillPONumberFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }


        public ApiResponseModel ConvertPOsToAssetsItemDescFilter(Guid itemCodeId, Guid purchaseOrderId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from pod in db.PurchaseOrderDetail
                                    join ic in db.ItemCode on pod.ItemCodeId equals ic.ItemCodeId
                                    where pod.IsRogueAsset == true && pod.PurchaseOrderId == purchaseOrderId
                                    && pod.ItemCodeId == itemCodeId
                                    select new SelectListItem()
                                    {
                                        Text = ic.ItemCodeName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ConvertPOsToAssetsItemDescFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo ConvertPOsToAssetsItemDescFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ConvertPOsToAssetsItemDescFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }


        public ApiResponseModel GetNextGLCodes(string searchTerm = "", int page = 1, int pageSize = 25, Guid? crntGlCodeId = (Guid?)null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var validAccountTypeIds = db.AccountTypeMaster
                                              .Where(at => new[] { "Cost of Goods Sold", "Expenses", "Other Expense" }
                                              .Contains(at.AccountTypeName))
                                              .Select(at => at.AccountTypeId).ToList();

                var GlCodelist = (from x in db.EquipmentGLCode
                                  where x.Status == (int)StatusEnum.Active
                                  && !string.IsNullOrEmpty(x.BillComId)
                                  && validAccountTypeIds.Contains(x.AccountTypeId.Value)
                                  && (string.IsNullOrEmpty(searchTerm) ? true : x.GLCode.Contains(searchTerm))
                                  orderby x.GLCode ascending
                                  select new GlCodeViewModel
                                  {
                                      Id = x.EquipmentGLCodeId,
                                      GLCode = x.GLCode,
                                      GLName = x.GLName,
                                      AccountType = "",
                                      AccountTypeId = x.AccountTypeId,
                                      // AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(db.AccountTypeMaster.FirstOrDefault(p => p.AccountTypeId == x.AccountTypeId).IncomeTypeOrExpenseType),
                                      ParentId = x.ParentGLCodeId,
                                      ParentGLCode = "",
                                      // ParentGLCode = db.EquipmentGLCode.Where(p => p.EquipmentGLCodeId == x.ParentGLCodeId).Select(p => p.GLCode).FirstOrDefault(),
                                      ParentGLName = "",
                                      // ParentGLName = db.EquipmentGLCode.Where(p => p.EquipmentGLCodeId == x.ParentGLCodeId).Select(p => p.GLName).FirstOrDefault()
                                  }).AsQueryable();



                //if (!string.IsNullOrEmpty(searchTerm))
                //{
                //    GlCodelist = GlCodelist.Where(dt => dt.GLCode.Contains(searchTerm));
                //}

                var totalRecords = GlCodelist.Count();
                var resultlist = GlCodelist
                                  .OrderBy(dt => dt.GLCode)
                                  .Skip((page) * pageSize)
                                  .Take(pageSize)
                                  .Select(p => p).ToList();

                if (resultlist.Any())
                {
                    // Extract unique ParentIds and AccountTypeIds from resultlist
                    var parentGLCodeIds = resultlist
                        .Where(s => s.ParentId.HasValue)
                        .Select(s => s.ParentId)
                        .Distinct()
                        .ToList();

                    var accountTypeIds = resultlist
                        .Where(s => s.AccountTypeId.HasValue)
                        .Select(s => s.AccountTypeId)
                        .Distinct()
                        .ToList();

                    // Fetch related data from database
                    var accountTypeList = db.AccountTypeMaster
                        .Where(s => accountTypeIds.Contains(s.AccountTypeId))
                        .ToList();

                    var equipmentGLCodeList = db.EquipmentGLCode
                        .Where(s => parentGLCodeIds.Contains(s.EquipmentGLCodeId))
                        .ToList();

                    // Convert lists to dictionaries for faster lookups
                    var accountTypeDict = accountTypeList
                        .ToDictionary(x => x.AccountTypeId, x => x);

                    var equipmentGLCodeDict = equipmentGLCodeList
                        .ToDictionary(x => x.EquipmentGLCodeId, x => x);

                    // Update resultlist with the fetched and mapped data
                    foreach (var item in resultlist)
                    {

                        if (item.AccountTypeId.HasValue)
                        {
                            if (accountTypeDict.TryGetValue(item.AccountTypeId.Value, out var account))
                            {
                                item.AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(account.IncomeTypeOrExpenseType);
                            }
                        }
                        if (item.ParentId.HasValue)
                        {
                            // Map ParentGLCode and ParentGLName
                            if (equipmentGLCodeDict.TryGetValue(item.ParentId.Value, out var gLCodeData))
                            {
                                item.ParentGLCode = gLCodeData.GLCode;
                                item.ParentGLName = gLCodeData.GLName;
                            }
                        }
                    }

                }
                if (crntGlCodeId != null)
                {
                    if (!resultlist.Any(p => p.Id == crntGlCodeId || p.ParentId == crntGlCodeId))
                    {
                        var item = db.EquipmentGLCode.Where(p => p.EquipmentGLCodeId == crntGlCodeId).Select(x => new GlCodeViewModel
                        {
                            Id = x.EquipmentGLCodeId,
                            GLCode = x.GLCode,
                            GLName = x.GLName,
                            AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(db.AccountTypeMaster.FirstOrDefault(p => p.AccountTypeId == x.AccountTypeId).IncomeTypeOrExpenseType),
                            ParentId = x.ParentGLCodeId,
                            ParentGLCode = db.EquipmentGLCode.Where(p => p.EquipmentGLCodeId == x.ParentGLCodeId).Select(p => p.GLCode).FirstOrDefault()
                        }).FirstOrDefault();
                        resultlist.Insert(0, item);
                    }
                }

                GLCodePaginationModel itemCodePagination = new GLCodePaginationModel();
                itemCodePagination.results = resultlist;
                itemCodePagination.pagination = new { more = (page * pageSize) < totalRecords };
                response.Data = itemCodePagination;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetNextGLCodeItems - {ex}");
                response.Data = new List<ItemCodeSelectListData>();
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetNextGLCodeItems failed.";
            }
            return response;
        }

        public ApiResponseModel GetNetDueById(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var paymentTerms = db.PaymentTerms.FirstOrDefault(p => p.id == id && p.Status == (int)StatusEnum.Active);
                if (paymentTerms != null)
                {
                    response.Data = paymentTerms.netDue.HasValue ? paymentTerms.netDue.Value : 0;
                }
                else
                {
                    response.Data = 0;
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPaymentTermsbyId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                response.Data = 0;
            }
            return response;
        }


        public POBranchBasedDropdownData FillBranchMappingData(long branchLocationId)
        {
            try
            {
                POBranchBasedDropdownData jobTicketViewModel = new POBranchBasedDropdownData
                {
                    ListOfBilingType = (from bt in db.FieldTicketBilingType
                                        join btbm in db.BilingTypeBranchMapping on bt.BilingTypeId equals btbm.BilingTypeId
                                        where bt.Status == (int)StatusEnum.Active && btbm.BranchId == branchLocationId
                                        orderby bt.BilingTypeName ascending
                                        select new SelectListItem()
                                        {
                                            Text = bt.BilingTypeName,
                                            Value = bt.BilingTypeId.ToString(),
                                        }).ToList(),
                    ListOfSupervisor = (from u in db.Employee
                                        join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                        join rp in db.RolePermission on ur.RoleId equals rp.RoleId
                                        join mi in db.MenuItem on rp.MenuItemId equals mi.MenuItemId
                                        join miv in db.MenuItemAction on mi.MenuItemId equals miv.MenuItemId
                                        //where r.Status == (int)StatusEnum.Active
                                        where u.Status == (int)StatusEnum.Active/* && mi.MenuItemName == "Purchase Orders" && miv.ActionName == "View"*/
                                        //&& r.RoleName == "Employee"
                                        //&& u.BranchLocationId == branchLocationId
                                        orderby u.FirstName + ' ' + u.LastName
                                        select new SelectListItem()
                                        {
                                            Text = u.FirstName + ' ' + u.LastName,
                                            Value = u.ID.ToString(),
                                        }).Distinct().ToList(),
                    ListOfCustomer = (from c in db.Customer
                                      join jctbm in db.BranchLocationCustomerMapping on c.CustomerId equals jctbm.CustomerId
                                      where c.Status == (int)StatusEnum.Active && jctbm.BranchId == branchLocationId && (c.ISExceptional == true || c.QuickBookId != null)
                                      && c.ParentCustomerId == null
                                      orderby c.CustomerName ascending
                                      select new SelectListItem()
                                      {
                                          Text = c.CustomerName,
                                          Value = c.CustomerId.ToString(),
                                      }).ToList(),

                };
                return jobTicketViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo FillBranchMappingData - {ex}");
                return null;
            }
        }


        public ApiResponseModel GetPODetailItems(long vendorId, string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var baseQuery = db.ItemCode
                    .AsNoTracking()
                    .Where(ic => ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                              && ic.Status == (int)StatusEnum.Active
                              && ic.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service
                              //&& ic.QuickBookId != null
                              && ic.ParentItemCodeId == null)
                    .Select(ic => new
                    {
                        ic.ItemCodeId,
                        ic.ItemName,
                        ic.ItemCodeName
                    });

                // Apply search filtering using EF.Functions.Like (optimized for SQL)
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    string searchPattern = $"%{searchTerm}%";
                    baseQuery = baseQuery.Where(ic => EF.Functions.Like(ic.ItemName, searchPattern));
                }

                // Fetch filtered and paginated items
                var itemCodes = baseQuery
                    .OrderBy(ic => ic.ItemName)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Extract item IDs for batch fetching vendor-specific pricing info
                var itemCodeIds = itemCodes.Select(ic => ic.ItemCodeId).ToList();

                // Fetch vendor-specific price info in a single query (efficient join)
                var priceInfoDict = db.ItemPriceCostInfo
                    .AsNoTracking()
                    .Where(pci => pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                               && pci.VendorId == vendorId
                               && itemCodeIds.Contains(pci.ItemCodeId))
                    .ToDictionary(pci => pci.ItemCodeId);

                // Map results with price info
                var results = itemCodes.Select(ic => new ItemCodeSelectListData
                {
                    id = ic.ItemCodeId.ToString(),
                    text = string.IsNullOrWhiteSpace(ic.ItemCodeName) ? ic.ItemName : ic.ItemCodeName,
                    ItemName = ic.ItemName,
                    isbundle = false
                }).ToList();

                // Check if more pages exist
                bool hasMore = baseQuery.Skip(page * pageSize).Any();
                if (page == 1)
                {
                    results.Insert(0, new ItemCodeSelectListData { ItemName = "+ Add New Item", id = "-1" });

                }
                response.Data = new ItemCodePaginationModel
                {
                    results = results,
                    pagination = new { more = hasMore }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPODetailItems - {ex}");
                response.Data = new List<ItemCodeSelectListData>();
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetPODetailItems failed.";
            }
            return response;
        }
        public ApiResponseModel GetPOInvoiceAttachements(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                var attachements = (from atm in db.PurchaseOrderInvoiceAttachement
                                    where atm.PurchaseOrderInvoiceId == id
                                    select new AttachmentViewModel
                                    {
                                        AttachementUrl = !string.IsNullOrWhiteSpace(atm.UniqueFileName) ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(atm.UniqueFileName, ImageTypeEnum.POInvoiceAttachement) : "",
                                        OriginalAttchementName = atm.FileName
                                    }).ToList();
                if (attachements != null)
                {
                    response.Data = attachements;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetPOInvoiceAttachements - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public ApiResponseModel GetBilledOutBillDetail(Guid invoiceId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrderInvoiceViewModel purchaseOrderInvoice = (from i in db.PurchaseOrderInvoices
                                                                      join p in db.PurchaseOrder on i.PurchaseOrderId equals p.PurchaseOrderId into aa
                                                                      from p in aa.DefaultIfEmpty()
                                                                      join v in db.VendorMaster on p.VendorId equals v.Id into bb
                                                                      from v in bb.DefaultIfEmpty()
                                                                      where i.InvoiceId == invoiceId
                                                                      select new PurchaseOrderInvoiceViewModel()
                                                                      {
                                                                          InvoiceId = i.InvoiceId,
                                                                          VendorId = i.VendorId,
                                                                          PurchaseOrderId = i.PurchaseOrderId.Value,
                                                                          VendorName = i.VendorName,
                                                                          PhoneNo = v.Phone1,
                                                                          Website = v.Web,
                                                                          Email = v.Email,
                                                                          PaymentCycleId = i.PaymentCycleId,
                                                                          PurchaseOrderNo = i.PurchaseOrderNo,
                                                                          BillingAddress = i.BillingAddress,
                                                                          InvoiceDate = i.InvoiceDate,
                                                                          InvoiceNo = i.InvoiceNo,
                                                                          DueDate = i.DueDate,
                                                                          Description = i.Description,
                                                                          SubTotal = i.SubTotal,
                                                                          SalesTaxId = i.SalesTaxId,
                                                                          SalesTaxAmount = i.SalesTaxAmount,
                                                                          SalesTaxPercentage = i.SalesTaxPercentage,
                                                                          TaxTotal = i.TaxTotal,
                                                                          // Total = i.Total,
                                                                          GrandTotal = i.GrandTotal,
                                                                          DiscountType = i.DiscountType,
                                                                          Discount = i.Discount,
                                                                          OrderBy = db.Users.FirstOrDefault(p => p.ID == currentUserId).FirstName + " " + db.Users.FirstOrDefault(p => p.ID == currentUserId).LastName,
                                                                          AFE = db.AFENumber.FirstOrDefault(a => a.CustomerId == p.CustomerId && a.LeaseLocationIds
                                                                                              .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                                                              .Contains(p.LeaseLocationId.ToString())).AFENumberOrAFEProperty,
                                                                          LeaseLocation = db.LeaseLocation.FirstOrDefault(a => a.LeaseLocationId == p.LeaseLocationId).LeaseLocationName,
                                                                          Terms = db.PaymentTerms.FirstOrDefault(p => p.id == i.PaymentCycleId).name,
                                                                          SalesTaxName = db.SalesTax.FirstOrDefault(x => x.SalesTaxId == i.SalesTaxId).SalesTaxName,
                                                                      }).FirstOrDefault();

                if (purchaseOrderInvoice != null)
                {
                    purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels = (from ind in db.PurchaseOrderInvoiceDetail
                                                                                 join i in db.ItemCode on ind.ItemCodeId equals i.ItemCodeId into aa
                                                                                 from i in aa.DefaultIfEmpty()
                                                                                 join gl in db.EquipmentGLCode on ind.GLCodeId equals gl.EquipmentGLCodeId into bb
                                                                                 from gl in bb.DefaultIfEmpty()
                                                                                 where ind.InvoiceId == purchaseOrderInvoice.InvoiceId
                                                                                 orderby ind.LineOrder
                                                                                 select new PurchaseOrderInvoiceDetailViewModel()
                                                                                 {
                                                                                     InvoiceDetailId = ind.InvoiceDetailId,
                                                                                     InvoiceId = ind.InvoiceId,
                                                                                     GLCodeId = ind.GLCodeId,
                                                                                     GLCode = gl.GLCode,
                                                                                     GLName = gl.GLName,
                                                                                     PurchaseOrderDetailId = ind.PurchaseOrderDetailId.Value,
                                                                                     ItemCodeId = ind.ItemCodeId.Value,
                                                                                     ItemCodeName = i.ItemCodeName,
                                                                                     ItemCode = i.ItemCodeName,
                                                                                     UOMforCustomerAndVendorId = ind.UOMforCustomerAndVendorId.Value,
                                                                                     UOMName = ind.UOMName,
                                                                                     ServiceStartDate = ind.ServiceStartDate,
                                                                                     ServiceEndDate = ind.ServiceEndDate,
                                                                                     Quantity = ind.Quantity,
                                                                                     UnitPrice = ind.UnitPrice,
                                                                                     Total = ind.Total,
                                                                                     TaxPercentage = 0,
                                                                                     Tax = ind.Tax,
                                                                                     Note = ind.Note,
                                                                                     ItemClassId = ind.ItemClassId,
                                                                                     LocationId = ind.LocationId,
                                                                                     CustomerId = ind.CustomerId,
                                                                                     LineOrder = ind.LineOrder,
                                                                                     BillComLineItemId = ind.BillComLineItemId,
                                                                                     PurchaseItemDetailQtyViewModel = (from pid in db.PurchaseInvoiceItemDetailQty
                                                                                                                       join us in db.Users on pid.ReceivedBy equals us.ID into aa
                                                                                                                       from us in aa.DefaultIfEmpty()
                                                                                                                       where pid.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId && pid.ItemCodeId == i.ItemCodeId
                                                                                                                       orderby pid.ReceivedDate ascending
                                                                                                                       select new PurchaseItemDetailQtyViewModel()
                                                                                                                       {
                                                                                                                           PurchaseOrderId = purchaseOrderInvoice.PurchaseOrderId,
                                                                                                                           Id = pid.Id,
                                                                                                                           ReceivedBy = pid.ReceivedBy,
                                                                                                                           ServiceStartDate = pid.ServiceStartDate,
                                                                                                                           ServiceEndDate = pid.ServiceEndDate,
                                                                                                                           ReceivedDate = pid.ReceivedDate,
                                                                                                                           ItemCodeId = pid.ItemCodeId,
                                                                                                                           ReceivedByName = us.FirstName + " " + us.LastName,
                                                                                                                       }).ToList(),
                                                                                     IsBillable = ind.JobBillable ?? false
                                                                                 }).ToList();

                    foreach (var recieveQty in purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels)
                    {
                        if (recieveQty.PurchaseItemDetailQtyViewModel == null || recieveQty.PurchaseItemDetailQtyViewModel.Count == 0)
                        {
                            recieveQty.PurchaseItemDetailQtyViewModel = (from pid in db.PurchaseItemDetailReceivedQty
                                                                         join us in db.Users on pid.ReceivedBy equals us.ID
                                                                         where pid.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId && pid.ItemCodeId == recieveQty.ItemCodeId
                                                                         orderby pid.ReceivedDate ascending
                                                                         select new PurchaseItemDetailQtyViewModel()
                                                                         {
                                                                             PurchaseOrderId = purchaseOrderInvoice.PurchaseOrderId,
                                                                             Id = pid.Id,
                                                                             ServiceStartDate = pid.ReceivedDate,
                                                                             ReceivedBy = pid.ReceivedBy,
                                                                             ReceivedDate = pid.ReceivedDate,
                                                                             ItemCodeId = pid.ItemCodeId,
                                                                             ReceivedByName = us.FirstName + " " + us.LastName,
                                                                         }).ToList();
                        }
                    }

                    purchaseOrderInvoice.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>();

                    var customerList = (from c in db.Customer
                                        where c.Status == (int)StatusEnum.Active
                                        && !string.IsNullOrEmpty(c.BillComId)
                                        orderby c.CustomerName ascending
                                        select new SelectListItem()
                                        {
                                            Text = c.CustomerName,
                                            Value = c.CustomerId.ToString(),
                                        }).ToList();
                    var branchLocationList = (from bl in db.BranchLocation
                                              where bl.Status == (int)StatusEnum.Active
                                              && !string.IsNullOrEmpty(bl.BillComId)
                                              orderby bl.BranchLocationName ascending
                                              select new SelectListItem()
                                              {
                                                  Text = bl.BranchLocationName,
                                                  Value = bl.BranchId.ToString(),
                                              }).ToList();
                    var itemClassList = (from ic in db.ItemClass
                                         where ic.Status == (int)StatusEnum.Active
                                         && !string.IsNullOrEmpty(ic.BillComId)
                                         orderby ic.ItemClassName ascending
                                         select new SelectListItem()
                                         {
                                             Text = ic.ItemClassName,
                                             Value = ic.ItemClassId.ToString(),
                                         }).ToList();
                    if (purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels != null && purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.Count > 0)
                    {
                        purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfLocation = branchLocationList);
                        purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfCustomer = customerList);
                        purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfItemClass = itemClassList);
                    }

                    var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId).VendorId;
                    if (vendorId != null)
                    {
                        var ListOfUOMVendor = (from uomcv in db.UOMforCustomerAndVendor
                                               join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                               from uomt in bb.DefaultIfEmpty()
                                               where uomcv.Status == (int)StatusEnum.Active
                                              && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                              && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                              && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                               orderby uomcv.CreatedDate
                                               select new SelectListItem()
                                               {
                                                   Text = uomcv.UnitOfMeasureName,
                                                   Value = uomcv.Id.ToString(),
                                               }).ToList();
                        if (purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels != null && purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.Count > 0)
                        {
                            purchaseOrderInvoice.PurchaseOrderInvoiceDetailViewModels.ForEach(p => p.ListOfUOMVendor = ListOfUOMVendor);
                        }
                    }
                }

                response.Data = purchaseOrderInvoice;

            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetBilledOutBillDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
    }
}
