using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace Rogue.API.Repository
{
    public interface IPurchaseOrderBatchInvoicesRepo
    {
        /// <summary>
        /// Generate new Batch No.
        /// </summary>
        /// <returns>Return batch no as long</returns>
        string GenerateNewBatchNo();

        /// <summary>
        /// Generates a batch of purchase order (PO) invoices based on the provided request, and updates the corresponding PO status.
        /// </summary>
        /// <param name="request">The <see cref="POBatchInvoicesCreationRequest"/> containing the list of invoice IDs to be batched.</param>
        /// <param name="currentUserId">The unique identifier of the user creating the batch.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GenerateBatchesFromPOInvoices(POBatchInvoicesCreationRequest request, Guid currentUserId);

        /// <summary>
        /// Sends specified purchase order (PO) batches to Bill.com and updates the corresponding batch, PO, and invoice statuses.
        /// </summary>
        /// <param name="request">The <see cref="POBatchesSendToBillDotComRequest"/> containing the list of batch IDs to be sent to Bill.com.</param>
        /// <param name="currentUserId">The unique identifier of the user performing the operation.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel POBatchesSendToBillDotCom(POBatchesSendToBillDotComRequest request, Guid currentUserId);

        /// <summary>
        /// Change batch invoice status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

    }

    public class PurchaseOrderBatchInvoicesRepo : IPurchaseOrderBatchInvoicesRepo
    {
        private readonly ILogger<PurchaseOrderBatchInvoicesRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public PurchaseOrderBatchInvoicesRepo(ILogger<PurchaseOrderBatchInvoicesRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public string GenerateNewBatchNo()
        {
            try
            {
                AutoNumberModel model = new AutoNumberModel();
                db.LoadStoredProc("dbo.SP_AutoNumber")
                  .WithSqlParam("Action", "POInvoicesBatchNo")
                  .ExecuteStoredProc((handler) =>
                  {
                      model = handler.ReadToList<AutoNumberModel>().FirstOrDefault();
                  });
                return model.AutoNo;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderBatchInvoicesRepo GenerateNewBatchNo - {ex}");
                return null;
            }
        }

        public ApiResponseModel GenerateBatchesFromPOInvoices(POBatchInvoicesCreationRequest request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string BatchNo = GenerateNewBatchNo();
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    PurchaseOrderBatchInvoices batchInvoices;
                    PurchaseOrderInvoices poInvoiceData = db.PurchaseOrderInvoices.Where(p => request.InvoiceIds.Contains(p.InvoiceId)).FirstOrDefault();
                    batchInvoices = new PurchaseOrderBatchInvoices
                    {
                        CreatedBy = currentUserId,
                        CreatedDate = DateTime.UtcNow,
                        BatchId = Guid.NewGuid(),
                        BatchNo = BatchNo,
                        VendorId = poInvoiceData.VendorId,
                        BatchStatus = 1//pending
                    };
                    db.PurchaseOrderBatchInvoices.Add(batchInvoices);
                    db.SaveChanges();
                    decimal invoicetotals = db.PurchaseOrderInvoices.Where(p => request.InvoiceIds.Contains(p.InvoiceId)).Select(p => p.GrandTotal).Sum();
                    BatchInvoiceMappping batchInvoiceMappping;
                    foreach (Guid invoiceId in request.InvoiceIds)
                    {
                        PurchaseOrderInvoices purchaseOrderInvoice = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == invoiceId);
                        if (purchaseOrderInvoice != null)
                        {
                            batchInvoiceMappping = new BatchInvoiceMappping
                            {
                                Id = Guid.NewGuid(),
                                BatchId = batchInvoices.BatchId,
                                InvoiceId = invoiceId,
                                PurchaseOrderId = purchaseOrderInvoice.PurchaseOrderId.Value,
                                VendorId = purchaseOrderInvoice.VendorId
                            };
                            db.BatchInvoiceMappping.Add(batchInvoiceMappping);

                            #region Update => PO Status - ApproveAndSendToBillDotCom
                            PurchaseOrder POStatusChanges = db.PurchaseOrder.Where(p => p.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId).FirstOrDefault();
                            if (POStatusChanges != null)
                            {
                                POStatusChanges.POStatus = (int)POStatusEnum.ApproveAndSendToBillDotCom;
                                POStatusChanges.UpdatedDate = DateTime.UtcNow;
                                POStatusChanges.UpdatedBy = currentUserId;
                                db.Entry(POStatusChanges).State = EntityState.Modified;
                            }
                            #endregion
                        }
                    }
                    batchInvoices.BatchAmount = invoicetotals;
                    db.SaveChanges();
                    response.Message = "Batch Created Successfully.";
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"PurchaseOrderRepo GenarateBatchesFromPOInvoices - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = "Batch Creation failed.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderBatchInvoicesRepo GenarateBatchesFromPOInvoices - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Batch Creation failed.";
            }
            return response;
        }

        public ApiResponseModel POBatchesSendToBillDotCom(POBatchesSendToBillDotComRequest request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //TODO : *****In This Method Send to Bill.Com Third Api Calling Remaining and Passing that required request******
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    List<PurchaseOrderBatchInvoices> purchaseOrderBatchInvoices = db.PurchaseOrderBatchInvoices.Where(p => request.BatchIds.Contains(p.BatchId)).ToList();
                    if (purchaseOrderBatchInvoices == null || purchaseOrderBatchInvoices.Count == 0)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        return response;
                    }
                    #region Update => BatchStatus To Approved&SendToBill.Com  

                    foreach (PurchaseOrderBatchInvoices batch in purchaseOrderBatchInvoices)
                    {
                        batch.BatchStatus = (int)BatchStatusEnum.ApproveAndSendToBillDotCom;
                        batch.UpdatedBy = currentUserId;
                        batch.UpdatedDate = DateTime.UtcNow;
                        batch.BatchApprovalDate = DateTime.UtcNow;   // As Discussed For Now Cosider SendToBll.com Sended Date
                        db.Entry(batch).State = EntityState.Modified;
                    }
                    db.SaveChanges();

                    #endregion

                    foreach (PurchaseOrderBatchInvoices item in purchaseOrderBatchInvoices)
                    {
                        List<BatchInvoiceMappping> batchInvoiceMappping = db.BatchInvoiceMappping.Where(p => p.BatchId == item.BatchId).ToList();

                        #region Update => PO Status - To Close &  Invoice Status - To Close
                        foreach (BatchInvoiceMappping po in batchInvoiceMappping)
                        {
                            #region Update => PO Status - To Close
                            PurchaseOrder POStatusChanges = db.PurchaseOrder.Where(p => p.PurchaseOrderId == po.PurchaseOrderId).FirstOrDefault();
                            if (POStatusChanges != null)
                            {
                                POStatusChanges.POStatus = (int)POStatusEnum.Close;
                                POStatusChanges.UpdatedDate = DateTime.UtcNow;
                                POStatusChanges.UpdatedBy = currentUserId;
                                db.Entry(POStatusChanges).State = EntityState.Modified;
                            }
                            #endregion

                            #region Update => Invoice Status - To Close
                            User user = db.Users.FirstOrDefault(p => p.ID == currentUserId && p.Status == (int)StatusEnum.Active);

                            PurchaseOrderInvoices purchaseOrderInvoices = db.PurchaseOrderInvoices.Where(p => p.InvoiceId == po.InvoiceId).FirstOrDefault();
                            if (purchaseOrderInvoices != null)
                            {
                                purchaseOrderInvoices.ApprovedStatus = (int)POInvoiceApprovedStatus.Closed;
                                purchaseOrderInvoices.ApprovedBy = user == null ? string.Empty : user.FirstName + ' ' + user.LastName;
                                purchaseOrderInvoices.UpdatedDate = DateTime.UtcNow;
                                purchaseOrderInvoices.UpdatedBy = currentUserId;
                                db.Entry(purchaseOrderInvoices).State = EntityState.Modified;
                            }

                            #endregion
                        }

                        #endregion


                    }
                    db.SaveChanges();
                    response.Message = "Purchase Order Batches Send To Bill.Com Successfully.";
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"PurchaseOrderRepo POBatchesSendToBillDotCom - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = "Purchase Order Batches Send To Bill.Com failed.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderBatchInvoicesRepo POBatchesSendToBillDotCom - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Purchase Order Batches Send To Bill.Com failed.";
            }
            return response;
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userRequiredInfo = (from a in db.Users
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
                PurchaseOrderBatchInvoices purchaseOrderBatchInvoices = db.PurchaseOrderBatchInvoices.FirstOrDefault(p => p.BatchId == request.Id);
                if (purchaseOrderBatchInvoices != null)
                {
                    purchaseOrderBatchInvoices.BatchStatus = request.ApprovedStatus;
                    purchaseOrderBatchInvoices.ApprovedBy = userRequiredInfo.FullName;
                    purchaseOrderBatchInvoices.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                    db.Entry(purchaseOrderBatchInvoices).State = EntityState.Modified;


                    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;

                    db.SaveChanges();
                    response.Message = $"Batch Invoice status changed  to {approvedStatusText} successfully.";

                    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\BatchBills.html";
                    string readdata = File.ReadAllText(path);
                    var body = "";
                    string replaceReason = Regex.Replace(readdata, "@BatchBills_Review", approvedStatusText);

                    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                    {
                        var approved = " The Batch Bill No. <b>" + purchaseOrderBatchInvoices.BatchNo + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);
                    }
                    else
                    {
                        string rejectReason = request.RejectReason;
                        var rejected = " The Batch Bill No. <b>" + purchaseOrderBatchInvoices.BatchNo + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                    }

                    string subject = "Batch Bill Review";
                    var review = db.EmailNoticeRecipients.Where(p => p.Action == "BatchBills").Select(p => p.Emails).FirstOrDefault();
                    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                    //SendEmail(review, subject, body, "Rogue Energy Service");
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the Batch Invoice.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderBatchInvoicesRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
    }
}
