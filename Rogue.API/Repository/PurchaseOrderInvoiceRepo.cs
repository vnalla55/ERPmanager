using Hangfire;
using Intuit.Ipp.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Rogue.API.Repository
{
    public interface IPurchaseOrderInvoiceRepo
    {
        /// <summary>
        /// Uploads or updates a vendor purchase order (PO) invoice and handles associated actions such as saving the invoice file, checking for duplicate invoice numbers, and updating the invoice status.
        /// </summary>
        /// <param name="request">The <see cref="VendorUploadedInvoiceViewModel"/> containing the details of the invoice to be uploaded or updated.</param>
        /// <param name="changesMadebyName">The name of the user making the changes.</param>
        /// <param name="isCommentFromAdminPanel">Indicates whether the comment is from the admin panel.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UploadPOInvoice(VendorUploadedInvoiceViewModel request, string changesMadebyName, bool isCommentFromAdminPanel);

        /////// <summary>
        /////// Checks the criteria status of an open purchase order (PO) based on various conditions such as billing errors, order not received, pricing errors, and markup errors.
        /////// </summary>
        /////// <param name="purchaseOrderId">The unique identifier of the purchase order to check.</param>
        /////// <returns>
        ///////The <see cref="ApiResponseModel"/> object.
        /////// </returns>
        ////ApiResponseModel CheckOpenPOCriteriaStatus(Guid purchaseOrderId);

        /////// <summary>
        /////// Updates the criteria status of a specified purchase order.
        /////// </summary>
        /////// <param name="PurchaseOrderId">The unique identifier of the purchase order to update.</param>
        /////// <param name="value">The new criteria status value to be assigned to the purchase order.</param>
        /////// <returns>
        ///////The <see cref="ApiResponseModel"/> object.
        /////// </returns>
        ////bool UpdatePOCriteriaStatus(Guid PurchaseOrderId, int value);

        /// <summary>
        /// Changes the approval status of a vendor-uploaded purchase order invoice.
        /// </summary>
        /// <param name="request">The request containing the approval status and invoice ID.</param>
        /// <param name="adminUserId">The ID of the admin user making the change.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeVendorUplodedPOApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Retrieves the URL of a vendor purchase order invoice file based on the provided invoice ID.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice.</param>
        /// <returns>
        /// A <see cref="string"/> containing the URL of the vendor purchase order invoice file.
        /// If an error occurs, <c>null</c> is returned.
        /// </returns>
        /// <exception cref="Exception">Thrown if an error occurs while retrieving the invoice file URL.</exception>
        /// <remarks>
        /// The method performs the following steps:
        /// <list type="number">
        ///     <item>
        ///         <description>Retrieves the file name of the invoice from the database using the provided invoice ID.</description>
        ///     </item>
        ///     <item>
        ///         <description>Uses the <see cref="SaveDoc.GetImageURL"/> method to construct the full URL of the invoice file.</description>
        ///     </item>
        ///     <item>
        ///         <description>Returns the constructed URL of the invoice file.</description>
        ///     </item>
        /// </list>
        /// If an error occurs during the process, the method logs the error and returns <c>null</c>.
        /// </remarks>
        string DownloadVendorPOInvoice(Guid invoiceId);

        /// <summary>
        /// Retrieves the URL of a purchase order document file based on the provided document ID.
        /// </summary>
        /// <param name="documentId">The unique identifier of the document.</param>
        /// <returns>
        /// A <see cref="string"/> containing the URL of the purchase order document file.
        /// If an error occurs, <c>null</c> is returned.
        /// </returns>
        /// <exception cref="Exception">Thrown if an error occurs while retrieving the document file URL.</exception>
        /// <remarks>
        /// The method performs the following steps:
        /// <list type="number">
        ///     <item>
        ///         <description>Retrieves the file name of the document from the database using the provided document ID.</description>
        ///     </item>
        ///     <item>
        ///         <description>Uses the <see cref="SaveDoc.GetImageURL"/> method to construct the full URL of the document file.</description>
        ///     </item>
        ///     <item>
        ///         <description>Returns the constructed URL of the document file.</description>
        ///     </item>
        /// </list>
        /// If an error occurs during the process, the method logs the error and returns <c>null</c>.
        /// </remarks>
        string DownloadPoDocument(long documentId);

        /// <summary>
        /// Retrieves comments for a specific invoice based on the provided invoice ID and user panel type.
        /// </summary>
        /// <param name="invoiceId">The unique identifier of the invoice.</param>
        /// <param name="IsVendorPanel">Indicates whether the request is from the vendor panel (true) or admin panel (false).</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetInvoiceComments(Guid invoiceId, bool IsVendorPanel);

        /// <summary>
        /// Adds a comment to a specific invoice based on the provided request data.
        /// </summary>
        /// <param name="request">The <see cref="AddInvoiceCommentRequestViewModel"/> containing the details of the comment to be added.</param>
        /// <param name="CommentedByName">The name of the user who is adding the comment.</param>
        /// <param name="isCommentFromAdminPanel">Indicates whether the comment is from the admin panel (true) or not (false).</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> AddInvoiceComment(AddInvoiceCommentRequestViewModel request, string CommentedByName, bool isCommentFromAdminPanel);

        /// <summary>
        /// Retrieves a list of invoices associated with a specific purchase order.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order for which to retrieve the invoices.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPurchaseOrderInvoices(Guid purchaseOrderId);
    }

    public class PurchaseOrderInvoiceRepo : IPurchaseOrderInvoiceRepo
    {
        private readonly ILogger<PurchaseOrderInvoiceRepo> _logger;
        public RogueDbContext db;
        public readonly IHostEnvironment _hostingEnvironment;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly IBillDotComRepository _billDotComRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public PurchaseOrderInvoiceRepo(ILogger<PurchaseOrderInvoiceRepo> logger, RogueDbContext _db, IHostEnvironment hostingEnvironment, IWebHostEnvironment environment, IEmailHelper emailHelper, IApprovalsRequestsRepo approvalsRequests, IBillDotComRepository billDotComRepository, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _ApprovalsRequests = approvalsRequests;
            _billDotComRepository = billDotComRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel UploadPOInvoice(VendorUploadedInvoiceViewModel request, string changesMadebyName, bool isCommentFromAdminPanel)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    #region Invoice Edit Permission Checking
                    if (request.InvoiceId != null && request.InvoiceId != Guid.Empty)
                    {
                        bool isInvoiceEditPermission = db.PurchaseOrderInvoice.Any(p => p.InvoiceId == request.InvoiceId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved);
                        if (isInvoiceEditPermission)
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = "Can not edit record because Vendor Invoice is Approved.";
                            return response;
                        }
                    }
                    #endregion

                    SaveDoc doc = new SaveDoc();
                    PurchaseOrderInvoice purchaseOrderInvoice;
                    Common.DBModels.PurchaseOrder PurchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.PurchaseOrderId == request.PurchaseOrderId);
                    long vendorId = PurchaseOrder.VendorId ?? 0;  //long vendorId = PurchaseOrder.VendorId.HasValue ? PurchaseOrder.VendorId.Value : 0;
                    #region Check & Return If InvoiceNo Duplication Found
                    bool IsDuplicateInvoiceNo = false;
                    if (request.InvoiceId != null && request.InvoiceId != Guid.Empty)
                        IsDuplicateInvoiceNo = db.PurchaseOrderInvoice.Any(p => p.VendorId == vendorId && p.InvoiceNo == request.InvoiceNo && p.InvoiceId != request.InvoiceId);
                    else
                        IsDuplicateInvoiceNo = db.PurchaseOrderInvoice.Any(p => p.VendorId == vendorId && p.InvoiceNo == request.InvoiceNo);
                    if (IsDuplicateInvoiceNo)
                    {
                        response.Code = (int)HttpStatusCode.AlreadyReported;
                        response.Message = $"Invoice No {CommonString.AlreadyExist}";
                        return response;
                    }
                    #endregion

                    string actionForHistory = "";
                    if (request.InvoiceId != null && request.InvoiceId != Guid.Empty)
                    {
                        //Update 
                        purchaseOrderInvoice = db.PurchaseOrderInvoice.FirstOrDefault(p => p.InvoiceId == request.InvoiceId);
                        purchaseOrderInvoice.UpdatedBy = changesMadebyName;
                        purchaseOrderInvoice.UpdatedDate = DateTime.UtcNow;
                        purchaseOrderInvoice.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        db.Entry(purchaseOrderInvoice).State = EntityState.Modified;

                        if (request.DocumentFile != null && request.DocumentFile.Length > 0)
                        {
                            //Remove old Image
                            doc.DeleteImage(purchaseOrderInvoice.FileName, ImageTypeEnum.VendorPOInvoice, _hostingEnvironment);

                            //Save new Images
                            MemoryStream ms = new MemoryStream();
                            request.DocumentFile.CopyTo(ms);
                            byte[] fileBytes = ms.ToArray();
                            string base64 = Convert.ToBase64String(fileBytes);
                            ms.Dispose();

                            string name = Guid.NewGuid().ToString();
                            string savedImageName = doc.SaveImage(base64, ImageTypeEnum.VendorPOInvoice, name, _hostingEnvironment, ImageSendType.Base64);
                            purchaseOrderInvoice.FileName = savedImageName;
                            purchaseOrderInvoice.DisplayName = request.DisplayName;//request.DocumentFile.FileName
                        }
                        actionForHistory = CommonString.Edited;
                    }
                    else
                    {
                        // Invoice
                        purchaseOrderInvoice = new PurchaseOrderInvoice
                        {
                            InvoiceId = Guid.NewGuid(),
                            PurchaseOrderId = request.PurchaseOrderId,
                            InvoiceDate = DateTime.UtcNow,
                            VendorId = vendorId,
                            CreatedBy = changesMadebyName,
                            CreatedDate = DateTime.UtcNow,
                            ApprovedStatus = (int)ApprovedStatusEnum.Pending
                        };

                        #region Save New Image

                        MemoryStream ms = new MemoryStream();
                        request.DocumentFile.CopyTo(ms);
                        byte[] fileBytes = ms.ToArray();
                        string base64 = Convert.ToBase64String(fileBytes);
                        ms.Dispose();

                        string name = Guid.NewGuid().ToString();
                        string savedImageName = doc.SaveImage(base64, ImageTypeEnum.VendorPOInvoice, name, _hostingEnvironment, ImageSendType.Base64);

                        #endregion

                        purchaseOrderInvoice.FileName = savedImageName;
                        purchaseOrderInvoice.DisplayName = request.DisplayName;//request.DocumentFile.FileName

                        db.PurchaseOrderInvoice.Add(purchaseOrderInvoice);

                        actionForHistory = CommonString.Added;
                    }
                    purchaseOrderInvoice.InvoiceNo = request.InvoiceNo;
                    purchaseOrderInvoice.InvoiceAmount = request.InvoiceAmount;
                    purchaseOrderInvoice.ServiceDate = request.ServiceDate;
                    purchaseOrderInvoice.Description = request.Description;
                    db.SaveChanges();
                    if (!string.IsNullOrEmpty(request.Comments))
                    {
                        PurchaseOrderInvoiceComments purchaseOrderInvoiceComments = new PurchaseOrderInvoiceComments
                        {
                            Id = Guid.NewGuid(),
                            InvoiceId = purchaseOrderInvoice.InvoiceId,
                            UserType = request.UserType,
                            CommentDate = DateTime.UtcNow,
                            CommentedBy = changesMadebyName,
                            Comments = request.Comments,
                            IsCommentFromAdminPanel = isCommentFromAdminPanel
                        };
                        db.PurchaseOrderInvoiceComments.Add(purchaseOrderInvoiceComments);
                    }

                    #region Manage History Table - Inserting Record

                    PurchaseOrderInvoiceHistory editHistory = new PurchaseOrderInvoiceHistory()
                    {
                        Id = Guid.NewGuid(),
                        InvoiceId = purchaseOrderInvoice.InvoiceId,
                        Action = actionForHistory,
                        EffectDate = DateTime.Now,
                        ChangesMadeBy = changesMadebyName,
                        Notes = string.Empty,
                    };
                    db.PurchaseOrderInvoiceHistory.Add(editHistory);
                    db.SaveChanges();

                    #endregion

                    transaction.Commit();
                    response.Message = $"Vendor Purchase Order Invoice uploaded successfully.";
                    response.Data = new VendorUploadedInvoiceResponse() { InvoiceId = purchaseOrderInvoice.InvoiceId, PurchaseOrderId = purchaseOrderInvoice.PurchaseOrderId };
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"PurchaseOrderInvoiceRepo UploadPOInvoice - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Vendor Purchase Order Invoice Uploading failed.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderInvoiceRepo UploadPOInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Vendor Purchase Order Invoice Uploading failed.";
            }
            return response;
        }

        #region Check Common Repo code
        ////public ApiResponseModel CheckOpenPOCriteriaStatus(Guid purchaseOrderId)
        ////{
        ////    ApiResponseModel response = new ApiResponseModel();
        ////    try
        ////    {

        ////        #region 2.Billing Error

        ////        //for billable
        ////        //string BillableName = (from po in db.PurchaseOrder
        ////        //                       join b in db.Billable on po.BillableId equals b.BillableId
        ////        //                       where po.PurchaseOrderId == purchaseOrderId
        ////        //                       select b.BillableName).FirstOrDefault();

        ////        //if (BillableName.ToLower() != "no") //No Billable
        ////        //{
        ////        var equpmentPo = db.JobTicketEquipmentsDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();
        ////        var flletPo = db.JobTicketFleetDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Hours).Sum();
        ////        var haulPo = db.JobTicketHaulDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();
        ////        var servicePo = db.JobTicketServiceDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();
        ////        var materialPo = db.JobTicketMaterialDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();

        ////        decimal ttlUsedPoItem = equpmentPo + flletPo + haulPo + servicePo + materialPo;

        ////        //var ttlPoIte = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderId && p.IsBillable == true).Select(x => x.ReceivedQty).Sum();

        ////        decimal ttlPoItemReceive = (from POR in db.PurchaseOrderReceiveItems
        ////                                    join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
        ////                                    where POR.PurchaseOrderId == purchaseOrderId
        ////                                    select
        ////                                    PORD.ReceiveQty
        ////                            ).Sum();

        ////        if (ttlUsedPoItem != ttlPoItemReceive)
        ////        {
        ////            //Billing Error
        ////            bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.BillingError);
        ////            if (updatePOCriteriaStatus)
        ////            {
        ////                //Updated OCriteriaStatus Succesfully
        ////                response.Code = (int)POCriteriaStatusEnum.BillingError;
        ////                response.Message = "Billing Error.";
        ////                return response;
        ////            }
        ////        }
        ////        //}

        ////        #endregion

        ////        #region 3.Order Not Received

        ////        // int PurchaseOrderDetails = db.PurchaseOrderDetail.Count(p => p.PurchaseOrderId == purchaseOrderId && p.Qty != p.ReceivedQty);

        ////        decimal PurchaseOrderDetailsTotalQty = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderId && p.IsBillable == true).Select(p => p.Qty).Sum();
        ////        if (PurchaseOrderDetailsTotalQty != ttlPoItemReceive)
        ////        {
        ////            bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.OrderNotReceived);
        ////            if (updatePOCriteriaStatus)
        ////            {
        ////                //Updated OCriteriaStatus Succesfully
        ////                response.Code = (int)POCriteriaStatusEnum.OrderNotReceived;
        ////                response.Message = "Order Not Received.";
        ////                return response;
        ////            }
        ////        }

        ////        #endregion

        ////        #region 4.Missing Invoice  -> Now Commented For New Changes

        ////        //bool purchaseOrderInvoice = db.PurchaseOrderInvoices.Any(p => p.PurchaseOrderId == purchaseOrderId /*&& p.ApprovedStatus == (int)ApprovedStatusEnum.Approved*/);
        ////        //if (!purchaseOrderInvoice)
        ////        //{
        ////        //    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.MissingInvoice);
        ////        //    if (updatePOCriteriaStatus)
        ////        //    {
        ////        //        //Updated OCriteriaStatus Succesfully
        ////        //        response.Code = (int)POCriteriaStatusEnum.MissingInvoice;
        ////        //        response.Message = "Missing Invoice.";
        ////        //        return response;
        ////        //    }
        ////        //}

        ////        #endregion

        ////        #region 5.Pricing Error  -> Old Commented Code Before Multiple PO Invoices

        ////        //decimal poAmount = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId).GrandTotal;
        ////        //decimal invoiceAmount = db.PurchaseOrderInvoices.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId).GrandTotal;
        ////        //if (poAmount != invoiceAmount)
        ////        //{
        ////        //    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.PricingError);
        ////        //    if (updatePOCriteriaStatus)
        ////        //    {
        ////        //        //Updated OCriteriaStatus Succesfully
        ////        //        response.Code = (int)POCriteriaStatusEnum.PricingError;
        ////        //        response.Message = "Pricing Error.";
        ////        //        return response;
        ////        //    }
        ////        //}

        ////        #endregion

        ////        #region 5.Pricing Error

        ////        decimal poAllBillableItemAmount = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderId && p.IsBillable == true).Sum(p => p.Total);
        ////        decimal allInvoiceItemAmount = (from poid in db.PurchaseOrderInvoiceDetail
        ////                                        join poi in db.PurchaseOrderInvoices on poid.InvoiceId equals poi.InvoiceId
        ////                                        where poi.PurchaseOrderId == purchaseOrderId
        ////                                        select poid.Total
        ////                                        ).Sum();
        ////        if (poAllBillableItemAmount != allInvoiceItemAmount)
        ////        {
        ////            bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.PricingError);
        ////            if (updatePOCriteriaStatus)
        ////            {
        ////                //Updated OCriteriaStatus Succesfully
        ////                response.Code = (int)POCriteriaStatusEnum.PricingError;
        ////                response.Message = "Pricing Error.";
        ////                return response;
        ////            }
        ////        }

        ////        #endregion


        ////        #region 1.MarkUp Error
        ////        //var equpmentPottl = db.JobTicketEquipmentsDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);

        ////        var equpmentPottl = (from jed in db.JobTicketEquipmentsDetail
        ////                             join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
        ////                             where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
        ////                             select new { jed.Amount }).Sum(p => p.Amount);

        ////        //var flletPottl = db.JobTicketFleetDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
        ////        var flletPottl = (from jed in db.JobTicketFleetDetail
        ////                          join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
        ////                          where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
        ////                          select new { jed.Amount }).Sum(p => p.Amount);
        ////        //var haulPottl = db.JobTicketHaulDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
        ////        var haulPottl = (from jed in db.JobTicketHaulDetail
        ////                         join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
        ////                         where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
        ////                         select new { jed.Amount }).Sum(p => p.Amount);
        ////        //var servicePottl = db.JobTicketServiceDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
        ////        var servicePottl = (from jed in db.JobTicketServiceDetail
        ////                            join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
        ////                            where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
        ////                            select new { jed.Amount }).Sum(p => p.Amount);
        ////        //var materialPottl = db.JobTicketMaterialDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
        ////        var materialPottl = (from jed in db.JobTicketMaterialDetail
        ////                             join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
        ////                             where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
        ////                             select new { jed.Amount }).Sum(p => p.Amount);

        ////        var cost = db.PurchaseOrderInvoices.Where(p => p.PurchaseOrderId == purchaseOrderId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.GrandTotal);

        ////        var totalSales = equpmentPottl + flletPottl + haulPottl + servicePottl + materialPottl;

        ////        var totalNetProfit = totalSales > 0 ? ((totalSales - cost) / totalSales) * 100 : 0;

        ////        var NetProfitRatio = db.POMinNetProfitMarginMaster.FirstOrDefault().POProfitMargin;

        ////        if (NetProfitRatio > totalNetProfit)
        ////        {
        ////            bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.MarkUpError);
        ////            if (updatePOCriteriaStatus)
        ////            {
        ////                //Updated OCriteriaStatus Succesfully
        ////                response.Code = (int)POCriteriaStatusEnum.MarkUpError;
        ////                response.Message = "MarkUp Error.";
        ////                return response;
        ////            }
        ////        }

        ////        #endregion

        ////        #region 0. No Error

        ////        bool noError = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.NoError);
        ////        if (noError)
        ////        {
        ////            //PO Meet All Criteria
        ////            response.Code = (int)POCriteriaStatusEnum.NoError;
        ////            response.Message = "PO Meet All Criteria.";
        ////            return response;
        ////        }

        ////        #endregion

        ////        #region IF No Error Then Update POStatus TO ReadyToBatch

        ////        PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId);
        ////        if (purchaseOrder != null && purchaseOrder.POStatus == (int)POStatusEnum.ReadyToBatch)
        ////        {
        ////            purchaseOrder.POStatus = (int)POStatusEnum.ReadyToBatch;
        ////            db.Entry(purchaseOrder).State = EntityState.Modified;
        ////            db.SaveChanges();
        ////        }

        ////        #endregion
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        _logger.LogError($"PurchaseOrderInvoiceRepo CheckOpenPOCriteriaStatus - {ex}");
        ////        response.Code = (int)HttpStatusCode.InternalServerError;
        ////        response.Message = $"Check Open PO Criteria Status failed.";
        ////    }
        ////    return response;
        ////}

        ////public bool UpdatePOCriteriaStatus(Guid PurchaseOrderId, int value)
        ////{
        ////    try
        ////    {
        ////        PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == PurchaseOrderId);
        ////        if (purchaseOrder != null && purchaseOrder.POCriteriaStatus != value)
        ////        {
        ////            purchaseOrder.POCriteriaStatus = value;
        ////            db.Entry(purchaseOrder).State = EntityState.Modified;
        ////            db.SaveChanges();
        ////        }
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        _logger.LogError($"PurchaseOrderInvoiceRepo UpdatePOCriteriaStatus - {ex}");
        ////        return false;
        ////    }
        ////    return true;
        ////}
        #endregion

        public ApiResponseModel ChangeVendorUplodedPOApprovedStatus_old(ApproveRejectViewModel request, Guid adminUserId)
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
                PurchaseOrderInvoice purchaseOrderInvoice = db.PurchaseOrderInvoice.FirstOrDefault(p => p.InvoiceId == request.Id);
                if (purchaseOrderInvoice != null)
                {
                    purchaseOrderInvoice.ApprovedStatus = request.ApprovedStatus;
                    purchaseOrderInvoice.ApprovedBy = userRequiredInfo.FullName;
                    purchaseOrderInvoice.RejectReason = request.RejectReason ?? string.Empty;
                    db.Entry(purchaseOrderInvoice).State = EntityState.Modified;

                    #region Manage History Table - Inserting Record

                    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                    PurchaseOrderInvoiceHistory editHistory = new PurchaseOrderInvoiceHistory()
                    {
                        Id = Guid.NewGuid(),
                        InvoiceId = purchaseOrderInvoice.InvoiceId,
                        EffectDate = DateTime.Now,
                        Action = approvedStatusText,
                        ChangesMadeBy = userRequiredInfo.FullName,
                        Notes = string.Empty,
                    };
                    db.PurchaseOrderInvoiceHistory.Add(editHistory);

                    #endregion

                    db.SaveChanges();

                    response.Message = $"Vendor Uploded Invoice status changed to {approvedStatusText} successfully.";
                    response.Data = purchaseOrderInvoice.PurchaseOrderId;
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the Vendor Uploded Invoice.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ApiResponseModel ChangeVendorUplodedPOApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrderInvoices purchaseOrderInvoice = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == request.Id);

                JTApprovedModel jtmv = new JTApprovedModel();

                response = _ApprovalsRequests.ChangeApprovedStatus(request, adminUserId, CommonString.BillsApproval, true);
                jtmv.Id = request.Id;
                jtmv.Name = purchaseOrderInvoice.InvoiceNo;
                jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                jtmv.Code = response.Code;
                jtmv.Message = response.Message;

                response.Data = jtmv;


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
                ////if (purchaseOrderInvoice != null)
                ////{
                ////    purchaseOrderInvoice.ApprovedStatus = request.ApprovedStatus;
                ////    purchaseOrderInvoice.ApprovedBy = userRequiredInfo.FullName;
                ////    purchaseOrderInvoice.RejectReason = request.RejectReason ?? string.Empty;
                ////    db.Entry(purchaseOrderInvoice).State = EntityState.Modified;

                ////    db.SaveChanges();

                ////    #region Manage History Table - Inserting Record

                ////    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////    //PurchaseOrderInvoiceHistory editHistory = new PurchaseOrderInvoiceHistory()
                ////    //{
                ////    //    Id = Guid.NewGuid(),
                ////    //    InvoiceId = purchaseOrderInvoice.InvoiceId,
                ////    //    EffectDate = DateTime.Now,
                ////    //    Action = approvedStatusText,
                ////    //    ChangesMadeBy = userRequiredInfo.FullName,
                ////    //    Notes = string.Empty,
                ////    //};
                ////    //db.PurchaseOrderInvoiceHistory.Add(editHistory);

                ////    #endregion

                ////    if (request.ApprovedStatus == 3) // Reject / On hold then remove in batch
                ////    {
                ////        var batchId = db.BatchInvoiceMappping.FirstOrDefault(x => x.InvoiceId == request.Id)?.BatchId;

                ////        var batchinvlist = db.BatchInvoiceMappping.Where(x => x.BatchId == batchId).ToList();

                ////        if (batchinvlist != null)
                ////        {
                ////            if (batchinvlist.Count() == 1)
                ////            {
                ////                PurchaseOrderBatchInvoices purchaseOrderBatchInvoices = db.PurchaseOrderBatchInvoices.FirstOrDefault(p => p.BatchId == batchinvlist.FirstOrDefault().BatchId);

                ////                db.BatchInvoiceMappping.RemoveRange(batchinvlist);
                ////                db.PurchaseOrderBatchInvoices.Remove(purchaseOrderBatchInvoices);
                ////                db.SaveChanges();

                ////            }
                ////            else if (batchinvlist.Count() > 1)
                ////            {
                ////                var oldbatchrecordremove = db.BatchInvoiceMappping.FirstOrDefault(x => x.InvoiceId == request.Id);

                ////                if (oldbatchrecordremove != null)
                ////                {
                ////                    db.BatchInvoiceMappping.Remove(oldbatchrecordremove);
                ////                    db.SaveChanges();


                ////                    decimal invoicetotal = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == request.Id).GrandTotal;

                ////                    PurchaseOrderBatchInvoices purchaseOrderBatchInvoices = db.PurchaseOrderBatchInvoices.FirstOrDefault(p => p.BatchId == batchinvlist.FirstOrDefault().BatchId);


                ////                    if (purchaseOrderBatchInvoices != null)
                ////                    {
                ////                        purchaseOrderBatchInvoices.BatchAmount = purchaseOrderBatchInvoices.BatchAmount - invoicetotal;
                ////                        purchaseOrderBatchInvoices.UpdatedBy = adminUserId;
                ////                        purchaseOrderBatchInvoices.UpdatedDate = DateTime.UtcNow;
                ////                        db.Entry(purchaseOrderBatchInvoices).State = EntityState.Modified;
                ////                    }

                ////                    db.SaveChanges();

                ////                }
                ////            }
                ////        }
                ////    }

                ////    response.Message = $"Vendor Uploded Invoice status changed to {approvedStatusText} successfully.";
                ////    response.Data = purchaseOrderInvoice.PurchaseOrderId;

                ////    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\POBills.html";
                ////    string readdata = File.ReadAllText(path);
                ////    var body = "";
                ////    string replaceReason = Regex.Replace(readdata, "@POBills_Review", approvedStatusText);
                ////    var pONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId).PurchaseOrderNo;
                ////    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////    {
                ////        var approved = " The Bill No. <b>" + purchaseOrderInvoice.InvoiceNo + "</b> of PO # <b>" + pONumber + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////    }
                ////    else
                ////    {
                ////        string rejectReason = request.RejectReason;
                ////        var rejected = " The Bill No. <b>" + purchaseOrderInvoice.InvoiceNo + "</b> of PO # <b>" + pONumber + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////    }

                ////    string subject = "PO Bill Review";
                ////    var review = db.EmailNoticeRecipients.Where(p => p.Action == "POBills").Select(p => p.Emails).FirstOrDefault();
                ////    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                ////    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                ////    //SendEmail(review, subject, body, "Rogue Energy Service");
                ////}
                ////else
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////}
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the Vendor Uploded Invoice.";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public string DownloadVendorPOInvoice(Guid invoiceId)
        {
            try
            {
                SaveDoc doc = new SaveDoc();
                string fileName = (from usm in db.PurchaseOrderInvoice
                                   where usm.InvoiceId == invoiceId
                                   select usm.FileName
                                                        ).FirstOrDefault();
                fileName = doc.GetImageURL(fileName, ImageTypeEnum.VendorPOInvoice);
                return fileName;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderInvoiceRepo DownloadVendorPOInvoice - {ex}");
                return null;
            }
        }

        public string DownloadPoDocument(long documentId)
        {
            try
            {
                SaveDoc doc = new SaveDoc();
                string fileName = (from pd in db.PurchaseOrderDocuments
                                   where pd.DocumentId == documentId
                                   select pd.FileName
                                                        ).FirstOrDefault();
                fileName = doc.GetImageURL(fileName, ImageTypeEnum.PurchaseOrderDocument);
                return fileName;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderInvoiceRepo DownloadVendorPOInvoice - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetInvoiceComments(Guid invoiceId, bool IsVendorPanel)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<PurchaseOrderInvoiceCommentsViewModel> purchaseOrderInvoiceCommentsViewModels;
                if (IsVendorPanel)
                {
                    purchaseOrderInvoiceCommentsViewModels = (from poic in db.PurchaseOrderInvoiceComments
                                                              where poic.InvoiceId == invoiceId
                                                              && (poic.UserType == (int)POInvoiceCommentUserTypeEnum.All || poic.UserType == (int)POInvoiceCommentUserTypeEnum.Vendor)
                                                              orderby poic.CommentDate descending
                                                              select new PurchaseOrderInvoiceCommentsViewModel
                                                              {
                                                                  Id = poic.Id,
                                                                  InvoiceId = poic.InvoiceId,
                                                                  CommentDate = poic.CommentDate,
                                                                  CommentedBy = poic.CommentedBy,
                                                                  Comments = poic.Comments,
                                                                  IsCommentFromAdminPanel = poic.IsCommentFromAdminPanel,
                                                              }).ToList();
                }
                else //Admin Panel
                {
                    purchaseOrderInvoiceCommentsViewModels = (from poic in db.PurchaseOrderInvoiceComments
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
                                                              }).ToList();
                }
                if (purchaseOrderInvoiceCommentsViewModels != null && purchaseOrderInvoiceCommentsViewModels.Count > 0)
                {
                    response.Data = purchaseOrderInvoiceCommentsViewModels;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderInvoiceRepo GetInvoiceComments - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public async Task<ApiResponseModel> AddInvoiceComment(AddInvoiceCommentRequestViewModel request, string CommentedByName, bool isCommentFromAdminPanel)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrderInvoiceComments purchaseOrderInvoiceComments = new PurchaseOrderInvoiceComments
                {
                    Id = Guid.NewGuid(),
                    InvoiceId = request.InvoiceId,
                    CommentDate = DateTime.UtcNow,
                    CommentedBy = CommentedByName,
                    Comments = request.Comments,
                    UserType = request.UserType,
                    IsCommentFromAdminPanel = isCommentFromAdminPanel
                };

                //bool IsSyncWithbillCom = false;
                //string SyncbillNote = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCBillNotes")?.Value;
                //IsSyncWithbillCom = !string.IsNullOrEmpty(SyncbillNote) ?
                //                        bool.Parse(SyncbillNote) : false;
                //if (IsSyncWithbillCom)
                //{
                //    var billComResponse = await _billDotComRepository.CreateOrUpdateBillNotesSoloToBilCom(request);
                //    if (billComResponse != null && billComResponse.response_status == 0 && billComResponse.response_data != null)
                //    {
                //        purchaseOrderInvoiceComments.BillComId = billComResponse.response_data.id;
                //        purchaseOrderInvoiceComments.CommentDate = billComResponse.response_data.createdDate.ToUniversalTime();
                //    }
                //}

                db.PurchaseOrderInvoiceComments.Add(purchaseOrderInvoiceComments);

                await db.SaveChangesAsync();
                response.Message = $"Add Comment Successfully.";
                // response.Data = purchaseOrderInvoiceComments.Id;

                PurchaseOrderInvoiceCommentsViewModel model = new PurchaseOrderInvoiceCommentsViewModel()
                {
                    Id = purchaseOrderInvoiceComments.Id,
                    InvoiceId = request.InvoiceId,
                    CommentDate = purchaseOrderInvoiceComments.CommentDate,
                    CommentedBy = purchaseOrderInvoiceComments.CommentedBy,
                    Comments = purchaseOrderInvoiceComments.Comments,
                    IsCommentFromAdminPanel = purchaseOrderInvoiceComments.IsCommentFromAdminPanel,
                };
                response.Data = model;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderInvoiceRepo AddInvoiceComment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        public ApiResponseModel GetPurchaseOrderInvoices(Guid purchaseOrderId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                List<PurchaseOrderInvoiceListViewModel> purchaseOrderInvoiceLists = (from pi in db.PurchaseOrderInvoice
                                                                                     join v in db.VendorMaster on pi.VendorId equals v.Id
                                                                                     where pi.PurchaseOrderId == purchaseOrderId
                                                                                     select new PurchaseOrderInvoiceListViewModel()
                                                                                     {
                                                                                         InvoiceId = pi.InvoiceId,
                                                                                         PurchaseOrderId = pi.PurchaseOrderId,
                                                                                         InvoiceNo = pi.InvoiceNo,
                                                                                         InvoiceAmount = pi.InvoiceAmount,
                                                                                         InvoiceDate = pi.InvoiceDate,
                                                                                         VendorId = pi.VendorId,
                                                                                         VendorName = v.VendorName,
                                                                                         InvoiceApprovedBy = pi.ApprovedBy,
                                                                                         InvoiceRejectReason = pi.RejectReason,
                                                                                         InvoiceApprovedStatus = pi.ApprovedStatus,
                                                                                         InvoiceCommentsCount = db.PurchaseOrderInvoiceComments.Where(p => p.InvoiceId == pi.InvoiceId).Count()
                                                                                     }).ToList();
                response.Data = purchaseOrderInvoiceLists;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderInvoiceRepo GetPurchaseOrderInvoices - {ex}");
                return null;
            }
        }
    }
}
