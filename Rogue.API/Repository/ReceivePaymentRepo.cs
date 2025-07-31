using Intuit.Ipp.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{

    public interface IReceivePaymentRepo
    {
        /// <summary>
        /// Saves or updates a payment record for an invoice.
        /// </summary>
        /// <param name="request">The <see cref="ReceivePaymentViewModel"/> object containing payment details to be saved or updated.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveReceivePayment(ReceivePaymentViewModel request);

        /// <summary>
        /// Retrieves payment details for a specified invoice, including payment method options and invoice-related information.
        /// </summary>
        /// <param name="receivePaymentId">The unique identifier of the invoice for which payment details are to be retrieved.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ReceivePaymentViewModel GetReceivePayment(Guid receivePaymentId);

        ApiResponseModel GetInvoicePaymentList(Guid invoiceId);

        ApiResponseModel DeleteReceivePayment(Guid id);
        ApiResponseModel Add(Guid invoiceId, Guid paymentid);
        ApiResponseModel GetAllInvoiceForPayment(SearchRequestModel searchRequest);
    }

    public class ReceivePaymentRepo : IReceivePaymentRepo
    {
        private readonly ILogger<ReceivePaymentRepo> _logger;
        public RogueDbContext db;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public ReceivePaymentRepo(ILogger<ReceivePaymentRepo> logger, RogueDbContext _db, IQuickbookRepository quickbookRepository, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _quickbookRepository = quickbookRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ReceivePaymentViewModel GetReceivePayment(Guid invoiceId)
        {
            try
            {
                ReceivePaymentViewModel receivePaymentViewModel = (from rp in db.ReceivePayment
                                                                   where rp.ReceivePaymentId == invoiceId
                                                                   select new ReceivePaymentViewModel()
                                                                   {
                                                                       ReceivePaymentId = rp.ReceivePaymentId,
                                                                       InvoiceId = rp.InvoiceId,
                                                                       CustomerId = rp.CustomerId,
                                                                       PaymentDate = rp.PaymentDate,
                                                                       PaymentMethodId = rp.PaymentMethodId,
                                                                       CreatedBy = rp.CreatedBy,
                                                                       CreatedDate = rp.CreatedDate,
                                                                       UpdatedBy = rp.UpdatedBy,
                                                                       UpdatedDate = rp.UpdatedDate,
                                                                       AFENumberOrRefNo = rp.AFENumberOrRefNo,
                                                                       ConfirmationNo = rp.ConfirmationNo,
                                                                       DueDate = rp.DueDate,
                                                                       Amount = rp.Amount
                                                                   }).FirstOrDefault();
                if (receivePaymentViewModel == null)
                {
                    receivePaymentViewModel = new ReceivePaymentViewModel();
                }

                receivePaymentViewModel.ListOfPaymentMethod = (from ru in db.EquipmentPaymentMethod
                                                               join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                                               where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "JobTicket Invoice Payment"
                                                               orderby ru.PaymentMethodName ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = ru.PaymentMethodName,
                                                                   Value = ru.EquipmentPaymentId.ToString(),
                                                               }).ToList();

                JobTicketInvoice invoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == invoiceId);
                if (invoice != null)
                {
                    receivePaymentViewModel.CustomerId = invoice.CustomerId;
                    receivePaymentViewModel.InvoiceNo = invoice.InvoiceNo;
                    if (receivePaymentViewModel.ReceivePaymentId == Guid.Empty)
                        receivePaymentViewModel.Amount = invoice.Total;
                }
                return receivePaymentViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ReceivePaymentRepo GetReceivePayment - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveReceivePayment(ReceivePaymentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    ReceivePayment receivePayment;
                    if (request.ReceivePaymentId != Guid.Empty)//Update
                    {
                        receivePayment = db.ReceivePayment.FirstOrDefault(p => p.ReceivePaymentId == request.ReceivePaymentId);
                        receivePayment.UpdatedBy = request.UpdatedBy;
                        receivePayment.UpdatedDate = request.UpdatedDate;
                        db.Entry(receivePayment).State = EntityState.Modified;
                    }
                    else //Insert
                    {
                        receivePayment = new ReceivePayment
                        {
                            ReceivePaymentId = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            CustomerId = request.CustomerId //cannot update CustomerId
                        };
                        db.ReceivePayment.Add(receivePayment);
                    }
                    receivePayment.AFENumberOrRefNo = request.AFENumberOrRefNo;
                    receivePayment.PaymentDate = request.PaymentDate;
                    receivePayment.DueDate = request.DueDate;
                    receivePayment.PaymentMethodId = request.PaymentMethodId;
                    receivePayment.InvoiceId = request.InvoiceId;
                    receivePayment.ConfirmationNo = request.ConfirmationNo;
                    receivePayment.Amount = request.Amount;

                    foreach (var item in request.ReceivePaymentDetailViewModels)
                    {
                        ReceivePaymentDetail receivePaymentDetail = new ReceivePaymentDetail();
                        receivePaymentDetail.ReceivePaymentId = receivePayment.ReceivePaymentId;
                        receivePaymentDetail.OpenAmount = item.OpenAmount;
                        receivePaymentDetail.AmountPaid = item.AmountPaid;
                        receivePaymentDetail.InvoiceId = item.InvoiceId;
                        db.ReceivePaymentDetail.Add(receivePaymentDetail);

                        var ttlPayment = db.ReceivePaymentDetail.Where(p => p.InvoiceId == item.InvoiceId).Sum(p => p.AmountPaid) ?? 0;
                        ttlPayment = ttlPayment + item.AmountPaid.Value;
                        if (ttlPayment != null && ttlPayment > 0)
                        {
                            var jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == item.InvoiceId);
                            if (jobTicketInvoice != null)
                            {
                                jobTicketInvoice.Balance = jobTicketInvoice.Balance - item.AmountPaid;
                                if (jobTicketInvoice.GrandTotal > ttlPayment)
                                {
                                    jobTicketInvoice.PaymentStatus = (int)InvoicePaidStatusEnum.PartiallyPaid;
                                }
                                else if (jobTicketInvoice.GrandTotal <= ttlPayment)
                                {
                                    jobTicketInvoice.PaymentStatus = (int)InvoicePaidStatusEnum.Paid;
                                }
                                db.Entry(jobTicketInvoice).State = EntityState.Modified;
                            }
                        }

                    }

                    db.SaveChanges();
                    transaction.Commit();
                    bool IsSyncWithQuickbook = false;
                    string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbInvoicePayment")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
                                            bool.Parse(SyncInvoice) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.InvoiceReceivePayment(receivePayment.ReceivePaymentId);
                    }
                    response.Message = $"Invoice Payment {CommonString.SaveMsg}";
                    response.Data = receivePayment.ReceivePaymentId;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ReceivePaymentRepo SaveReceivePayment - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Invoice Payment {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ReceivePaymentRepo SaveReceivePayment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Receive Payment {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetInvoicePaymentList(Guid invoiceId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var invoiceDetail = (from ji in db.JobTicketInvoice
                                     join c in db.Customer on ji.CustomerId equals c.CustomerId into bb
                                     from c in bb.DefaultIfEmpty()
                                     where ji.Id == invoiceId
                                     orderby ji.CreatedDate descending
                                     select new ReceivePaymentViewModelData
                                     {
                                         InvoiceNo = ji.IsQuickBookInvoice.Value ? Convert.ToString(ji.DocNumber) : Convert.ToString(ji.InvoiceNo),
                                         CustomerName = c.CustomerName,
                                         InvoiceId = ji.Id,
                                         CustomerId = ji.CustomerId,
                                         Balance = ji.Balance != null ? ji.Balance : Convert.ToDecimal("0.00"),
                                     }).FirstOrDefault();

                if (invoiceDetail != null)
                {
                    invoiceDetail.ReceivePayments = (from rpd in db.ReceivePaymentDetail
                                                     join rp in db.ReceivePayment on rpd.ReceivePaymentId equals rp.ReceivePaymentId into xx
                                                     from rp in xx.DefaultIfEmpty()
                                                     join ji in db.JobTicketInvoice on rp.InvoiceId equals ji.Id into aa
                                                     from ji in aa.DefaultIfEmpty()
                                                     join c in db.Customer on rp.CustomerId equals c.CustomerId into bb
                                                     from c in bb.DefaultIfEmpty()
                                                     join pm in db.EquipmentPaymentMethod on rp.PaymentMethodId equals pm.EquipmentPaymentId into cc
                                                     from pm in cc.DefaultIfEmpty()
                                                     where rpd.InvoiceId == invoiceId && ((ji.IsQuickBookInvoice == null || ji.IsQuickBookInvoice == false) || (ji.IsQuickBookInvoice == true && rp.QuickInvoicePaymentId != null))
                                                     orderby rp.CreatedDate descending
                                                     select new ReceivePaymentViewModel
                                                     {
                                                         InvoiceNo = ji.IsQuickBookInvoice.Value ? ji.DocNumber :ji.InvoiceNo,
                                                         ReceivePaymentId = rp.ReceivePaymentId,
                                                         InvoiceId = rp.InvoiceId,
                                                         CustomerId = rp.CustomerId,
                                                         PaymentMethodId = rp.PaymentMethodId,
                                                         PaymentDate = rp.PaymentDate,
                                                         AFENumberOrRefNo = rp.AFENumberOrRefNo,
                                                         Amount = rpd.AmountPaid ?? 0,
                                                         DueDate = ji.DueDate.HasValue ? ji.DueDate.Value : DateTime.Now,
                                                         ConfirmationNo = rp.ConfirmationNo,
                                                         PaymentMethodName = pm.PaymentMethodName,
                                                         CustomerName = c.CustomerName
                                                     }).ToList();
                }
                response.Data = invoiceDetail;
                return response;

            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetAllPaymentOFBill - {ex}");
                return null;
            }
        }

        public ApiResponseModel DeleteReceivePayment(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ReceivePayment receivePayment = db.ReceivePayment.FirstOrDefault(p => p.ReceivePaymentId == id);
                if (receivePayment != null)
                {
                    db.ReceivePayment.Remove(receivePayment);
                    db.SaveChanges();
                    response.Message = $"Payment {CommonString.DeleteMsg}";
                    response.Data = receivePayment.ReceivePaymentId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ReceivePaymentRepo DeleteReceivePayment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Account Detail Type {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel Add(Guid invoiceId, Guid paymentid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ReceivePaymentViewModel receivePaymentViewModel = new ReceivePaymentViewModel();
                receivePaymentViewModel.CustomerId = Convert.ToInt64(db.JobTicketInvoice.FirstOrDefault(p => p.Id == invoiceId)?.CustomerId);
                receivePaymentViewModel.InvoiceId = invoiceId;
                receivePaymentViewModel.ReceivePaymentId = paymentid;
                receivePaymentViewModel.PaymentDate = DateTime.Now;
                receivePaymentViewModel.ListOfCustomer = (from c in db.Customer
                                                          where c.Status == (int)StatusEnum.Active && c.QuickBookId != null
                                                          orderby c.CustomerName ascending
                                                          select new SelectListItem()
                                                          {
                                                              Text = c.CustomerName,
                                                              Value = c.CustomerId.ToString(),
                                                          }).ToList();
                receivePaymentViewModel.ListOfPaymentMethod = (from ru in db.EquipmentPaymentMethod
                                                               join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                                               where ru.Status == (int)StatusEnum.Active && ru.QuickBookId != null && pm.PaymentLocationName == "JobTicket Invoice Payment"
                                                               orderby ru.PaymentMethodName ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = ru.PaymentMethodName,
                                                                   Value = ru.EquipmentPaymentId.ToString(),
                                                               }).ToList();
                receivePaymentViewModel.ListDepositAccount = (from a in db.EquipmentGLCode
                                                              join at in db.AccountTypeMaster on a.AccountTypeId equals at.AccountTypeId
                                                              where a.Status == (int)StatusEnum.Active && a.QuickBookId != null && (at.AccountSystemName == "Bank" || at.AccountSystemName == "Other Current Asset")
                                                              orderby a.GLName ascending
                                                              select new GlCodeSelectListItem()
                                                              {
                                                                  GLCode = a.GLCode + " - " + a.GLName,
                                                                  Id = a.EquipmentGLCodeId,
                                                                  ParentId = a.ParentGLCodeId,
                                                                  AccountType = at.AccountSystemName
                                                              }).ToList();
                response.Data = receivePaymentViewModel;

            }
            catch (Exception ex)
            {
                _logger.LogError($"ReceivePaymentRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetAllInvoiceForPayment(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ReceivePaymentDetailViewModelData receivePaymentDetailViewModelData = new ReceivePaymentDetailViewModelData();
                List<ReceivePaymentDetailViewModel> model = new List<ReceivePaymentDetailViewModel>();
                db.LoadStoredProc("dbo.SP_Datatable_JobTicketInvoiceForPayment")
                     .WithSqlParam("InvoiceId", searchRequest.Id)
                    .WithSqlParam("CustomerId", searchRequest.CustomerId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<ReceivePaymentDetailViewModel>().ToList();
                   });
                IQueryable<ReceivePaymentDetailViewModel> receivePaymentDetailViewModels = model.AsQueryable<ReceivePaymentDetailViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    receivePaymentDetailViewModels = receivePaymentDetailViewModels.Where(e => e.InvoiceNo.ToLower().Contains(searchTextLower) || (e.GrandTotal != null && e.GrandTotal.Value.ToString().Contains(searchTextLower)) ||
                   (e.OpenAmount != null && e.OpenAmount.Value.ToString().Contains(searchTextLower)) || (e.AmountPaid != null && e.AmountPaid.Value.ToString().Contains(searchTextLower)));
                }
                receivePaymentDetailViewModels = receivePaymentDetailViewModels.ApplyFiltering(searchRequest.request.Filters);
                receivePaymentDetailViewModelData.Total = receivePaymentDetailViewModels.Count();
                receivePaymentDetailViewModels = receivePaymentDetailViewModels.ApplySorting(searchRequest.request.Sorts);
                receivePaymentDetailViewModels = receivePaymentDetailViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                receivePaymentDetailViewModelData.Data = receivePaymentDetailViewModels.ToList();
                response.Data = receivePaymentDetailViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ReceivePaymentRepo GetAllInvoiceForPayment - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetPaymentDetail()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

            }
            catch (Exception ex)
            {
                _logger.LogError($"ReceivePaymentRepo GetPaymentDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

    }
}
