using Intuit.Ipp.Data;
using Microsoft.AspNetCore.Components.Forms;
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
using System.Threading.Tasks;

namespace Rogue.API.Repository
{

    public interface IVendorPaymentRepo
    {
        Task<ApiResponseModel> SaveVendorPayment(PaymentInformationViewModel request);
        ApiResponseModel Add(Guid invoiceId, Guid paymentId);
        ApiResponseModel GetAllInvoiceForPayment(SearchRequestModel searchRequest);
    }

    public class VendorPaymentRepo : IVendorPaymentRepo
    {
        private readonly ILogger<ReceivePaymentRepo> _logger;
        public RogueDbContext db;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly IBillDotComRepository _billDotComRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public VendorPaymentRepo(ILogger<ReceivePaymentRepo> logger, RogueDbContext _db, IQuickbookRepository quickbookRepository, IBillDotComRepository billDotComRepository, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _quickbookRepository = quickbookRepository;
            _billDotComRepository = billDotComRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public async Task<ApiResponseModel> SaveVendorPayment(PaymentInformationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    POInvoicePaymentInfo pOInvoicePaymentInfo;
                    if (request.PaymentInfoId != Guid.Empty)//Update
                    {
                        pOInvoicePaymentInfo = await db.POInvoicePaymentInfo.FirstOrDefaultAsync(p => p.PaymentInfoId == request.PaymentInfoId);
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
                    pOInvoicePaymentInfo.InvoiceDetailId = request.InvoiceId;
                    pOInvoicePaymentInfo.PaymentDate = request.PaymentDate;
                    pOInvoicePaymentInfo.PaymentMethodId = request.PaymentMethodId;
                    pOInvoicePaymentInfo.Amount = request.Amount;
                    pOInvoicePaymentInfo.ConfirmationNo = request.ConfirmationNo;
                    pOInvoicePaymentInfo.DueDate = request.DueDate;
                    pOInvoicePaymentInfo.ReferenceNumber = request.ReferenceNumber;
                    pOInvoicePaymentInfo.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                    db.SaveChanges();

                    List<VendorPaymentDetails> vendorPayments = new List<VendorPaymentDetails>();
                    VendorPaymentBillComViewModel vendorPaymentBillCom = new VendorPaymentBillComViewModel();
                    foreach (var item in request.VendorPayments)
                    {
                        vendorPayments.Add(new VendorPaymentDetails
                        {
                            AmountPaid = item.AmountPaid.HasValue ? item.AmountPaid.Value : 0,
                            OpenAmount = item.OpenAmount.HasValue ? item.OpenAmount.Value : 0,
                            PaymentInfoId = pOInvoicePaymentInfo.PaymentInfoId,
                            VendorPaymentId = Guid.NewGuid(),
                            InvoiceId = request.InvoiceId
                        });
                    }
                    db.VendorPaymentDetails.AddRange(vendorPayments);
                    db.SaveChanges();
                    List<PaymentInformationViewModel> temppaymentInformationViewModels = new List<PaymentInformationViewModel>();

                    foreach (var item in request.VendorPayments)
                    {
                        var vendorPaymentDetailslist = await db.VendorPaymentDetails.Where(s => s.PaymentInfoId == item.PaymentInfoId).ToListAsync();
                        var bill = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == item.InvoiceId);
                        var billPaymentTotal = await db.VendorPaymentDetails.Where(p => p.InvoiceId == item.InvoiceId).SumAsync(p => p.AmountPaid);
                        if (bill != null)
                        {
                            if (!string.IsNullOrEmpty(bill.BillComId))
                            {
                                temppaymentInformationViewModels.Add(new PaymentInformationViewModel
                                {
                                    InvoiceBillId = bill.BillComId,
                                    InvoiceId = bill.InvoiceId,
                                });
                                vendorPaymentBillCom.billPays.Add(new VendorPaymentBillPays
                                {
                                    billId = bill.BillComId,
                                    amount = item.AmountPaid.HasValue ? item.AmountPaid.Value : 0
                                });
                            }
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

                    }


                    if (vendorPaymentBillCom.billPays.Count > 0)
                    {
                        var vender = db.VendorMaster.FirstOrDefault(s => s.Id == request.VendorId);
                        if (vender != null)
                        {
                            vendorPaymentBillCom.description = request.Note;
                            vendorPaymentBillCom.processDate = request.PaymentDate.ToString("yyyy-MM-dd");
                            vendorPaymentBillCom.syncReference = request.ReferenceNumber;
                            vendorPaymentBillCom.vendorId = vender.BillcomVendorId;
                            vendorPaymentBillCom.toPrintCheck = true;
                            var apiResponse = await _billDotComRepository.VendorPaymentBillComSave(vendorPaymentBillCom);
                            if (apiResponse?.response_message == "Success")
                            {
                                var billPays = apiResponse.response_data?.billPays;
                                if (billPays != null)
                                {

                                    foreach (var item in billPays)
                                    {
                                        var invoice = temppaymentInformationViewModels.FirstOrDefault(s => s.InvoiceBillId == item.billId);
                                        if (invoice != null)
                                        {
                                            var vendorPayment = vendorPayments.FirstOrDefault(s => s.InvoiceId == invoice.InvoiceId);
                                            if (vendorPayment != null)
                                            {
                                                int paymentStatus = 0;
                                                int.TryParse(item.paymentStatus, out paymentStatus);

                                                int paymentType = 0;
                                                int.TryParse(item.paymentType, out paymentType);
                                                vendorPayment.BillComId = item.id;
                                                vendorPayment.PaymentStatus = paymentStatus;
                                                vendorPayment.PaymentType = paymentType;
                                                vendorPayment.SentPayId = item.sentPayId;
                                                vendorPayment.CreatedTime = item.createdTime;
                                                vendorPayment.UpdatedTime = item.updatedTime;
                                            }
                                        }
                                    }
                                    db.SaveChanges();
                                }
                            }
                        }
                    }
                    transaction.Commit();

                    response.Message = $"Payment Information {CommonString.SaveMsg}";
                    response.Data = pOInvoicePaymentInfo.PaymentInfoId;

                }
                catch (Exception ex)
                {
                    _logger.LogError($"VendorPayment SaveVendorPayment - {ex.Message}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Payment Information {CommonString.SaveFailedMsg}";
                    transaction.Rollback();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorPayment Add - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Vendor Payment {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel Add(Guid invoiceId, Guid paymentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PaymentInformationViewModel poInvoicePaymentInfo = new PaymentInformationViewModel();
                var purchaseOrderInvoices = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == invoiceId);
                poInvoicePaymentInfo.VendorId = purchaseOrderInvoices.VendorId;
                poInvoicePaymentInfo.DueDate = purchaseOrderInvoices.DueDate;
                poInvoicePaymentInfo.PurchaseOrderId = purchaseOrderInvoices.PurchaseOrderId.HasValue ? purchaseOrderInvoices.PurchaseOrderId.Value : Guid.Empty;
                poInvoicePaymentInfo.InvoiceId = invoiceId;
                poInvoicePaymentInfo.VendorPaymentId = paymentId;
                poInvoicePaymentInfo.PaymentDate = DateTime.Now;
                poInvoicePaymentInfo.ListOfVendor = (from c in db.VendorMaster
                                                     where c.Status == (int)StatusEnum.Active && c.BillcomVendorId != null
                                                     orderby c.VendorName ascending
                                                     select new SelectListItem()
                                                     {
                                                         Text = c.VendorName,
                                                         Value = c.Id.ToString(),
                                                     }).ToList();
                poInvoicePaymentInfo.ListOfPaymentMethod = (from ru in db.EquipmentPaymentMethod
                                                            join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                                            where ru.Status == (int)StatusEnum.Active && ru.BillComId != null && pm.PaymentLocationName == "Vendor"
                                                            orderby ru.PaymentMethodName ascending
                                                            select new SelectListItem()
                                                            {
                                                                Text = ru.PaymentMethodName,
                                                                Value = ru.EquipmentPaymentId.ToString(),
                                                            }).ToList();
                response.Data = poInvoicePaymentInfo;

            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorPayment Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetAllInvoiceForPayment(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                VendorPaymentViewModelViewModelData vendorPaymentDetailViewModelData = new VendorPaymentViewModelViewModelData();
                List<VendorPaymentViewModel> model = new List<VendorPaymentViewModel>();
                db.LoadStoredProc("dbo.SP_Datatable_VendorInvoiceForPayment")
                     .WithSqlParam("InvoiceId", searchRequest.Id)
                    .WithSqlParam("VendorId", searchRequest.VendorId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<VendorPaymentViewModel>().ToList();
                   });
                IQueryable<VendorPaymentViewModel> vendorPaymentDetailViewModels = model.AsQueryable<VendorPaymentViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    vendorPaymentDetailViewModels = vendorPaymentDetailViewModels.Where(e => e.InvoiceNo.ToLower().Contains(searchTextLower) || (e.GrandTotal != null && e.GrandTotal.Value.ToString().Contains(searchTextLower)) ||
                   (e.OpenAmount != null && e.OpenAmount.Value.ToString().Contains(searchTextLower)) || (e.AmountPaid != null && e.AmountPaid.Value.ToString().Contains(searchTextLower)));
                }
                vendorPaymentDetailViewModels = vendorPaymentDetailViewModels.ApplyFiltering(searchRequest.request.Filters);
                vendorPaymentDetailViewModelData.Total = vendorPaymentDetailViewModels.Count();
                vendorPaymentDetailViewModels = vendorPaymentDetailViewModels.ApplySorting(searchRequest.request.Sorts);
                vendorPaymentDetailViewModels = vendorPaymentDetailViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                vendorPaymentDetailViewModelData.Data = vendorPaymentDetailViewModels.ToList();
                response.Data = vendorPaymentDetailViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorPayment GetAllInvoiceForPayment - {ex}");
                return null;
            }
        }

    }
}
