using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IPOProfitMarginRepo
    {
        /// <summary>
        /// Update profit margin in database based on purchase orders.
        /// </summary>
        /// <param name="request"><see cref="POProfitMarginViewModel"/>The POProfitMargin model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UpdatePOProfitMargin(POProfitMarginViewModel request);

        /// <summary>
        /// Get profit margin from POMinNetProfitMarginMaster table in database
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPOProfitMarginSetting();
    }

    public class POProfitMarginRepo : IPOProfitMarginRepo
    {
        private readonly ILogger<POProfitMarginRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public POProfitMarginRepo(ILogger<POProfitMarginRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetPOProfitMarginSetting()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                POProfitMarginViewModel pOProfitMarginViewModel = (from al in db.POMinNetProfitMarginMaster
                                                                   select new POProfitMarginViewModel()
                                                                   {
                                                                       POProfitMargin = al.POProfitMargin
                                                                   }).FirstOrDefault();
                if (pOProfitMarginViewModel != null)
                {
                    response.Data = pOProfitMarginViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new POProfitMarginViewModel { Id = 1, POProfitMargin = 0 };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"POProfitMarginRepo GetPOProfitMarginSetting - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel UpdatePOProfitMargin(POProfitMarginViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                POMinNetProfitMarginMaster seriesNoMaster = db.POMinNetProfitMarginMaster.FirstOrDefault();

                var POOpenList = db.PurchaseOrder.Where(x => x.ApprovedStatus == (int)ApprovedStatusEnum.Approved && x.POStatus == (int)POStatusEnum.Open && x.PORecurringTypeId != 0).ToList();

                if (request.POProfitMargin > seriesNoMaster.POProfitMargin)
                {
                    foreach (var item in POOpenList.Where(x => x.POCriteriaStatus != 0))
                    {
                        CheckOpenPOCriteriaMarkUp(item.PurchaseOrderId);
                    }
                }
                else if (request.POProfitMargin < seriesNoMaster.POProfitMargin)
                {
                    foreach (var item in POOpenList.Where(x => x.POCriteriaStatus != 0))
                    {
                        CheckOpenPOALLCriteriaStatus(item.PurchaseOrderId);
                    }
                }
                else if (request.POProfitMargin == seriesNoMaster.POProfitMargin)
                {
                    //not Cehck CriteriaStatus
                }

                seriesNoMaster.POProfitMargin = request.POProfitMargin;
                db.Entry(seriesNoMaster).State = EntityState.Modified;
                db.SaveChanges();

                POProfitMarginViewModel seriesNoViewModel = new POProfitMarginViewModel
                {
                    Id = seriesNoMaster.Id,
                    POProfitMargin = seriesNoMaster.POProfitMargin
                };
                response.Message = $"Min Net Profit Margin { CommonString.UpdatedMsg}";
                response.Data = seriesNoViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"POProfitMarginRepo UpdatePOProfitMargin - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Min Net Profit Margin  {CommonString.UpdatedFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel CheckOpenPOCriteriaMarkUp(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                #region 1.MarkUp Error
                //var equpmentPottl = db.JobTicketEquipmentsDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);

                var equpmentPottl = (from jed in db.JobTicketEquipmentsDetail
                                     join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                     where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                     select new { jed.Amount }).Sum(p => p.Amount);

                //var flletPottl = db.JobTicketFleetDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var flletPottl = (from jed in db.JobTicketFleetDetail
                                  join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                  where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                  select new { jed.Amount }).Sum(p => p.Amount);
                //var haulPottl = db.JobTicketHaulDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var haulPottl = (from jed in db.JobTicketHaulDetail
                                 join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                 where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                 select new { jed.Amount }).Sum(p => p.Amount);
                //var servicePottl = db.JobTicketServiceDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var servicePottl = (from jed in db.JobTicketServiceDetail
                                    join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                    where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                    select new { jed.Amount }).Sum(p => p.Amount);
                //var materialPottl = db.JobTicketMaterialDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var materialPottl = (from jed in db.JobTicketMaterialDetail
                                     join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                     where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                     select new { jed.Amount }).Sum(p => p.Amount);

                var cost = db.PurchaseOrderInvoices.Where(p => p.PurchaseOrderId == purchaseOrderId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.GrandTotal);

                var totalSales = equpmentPottl + flletPottl + haulPottl + servicePottl + materialPottl;

                var totalNetProfit = totalSales > 0 ? ((totalSales - cost) / totalSales) * 100 : 0;

                var NetProfitRatio = db.POMinNetProfitMarginMaster.FirstOrDefault().POProfitMargin;

                if (NetProfitRatio > totalNetProfit)
                {
                    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.MarkUpError);
                    if (updatePOCriteriaStatus)
                    {
                        //Updated OCriteriaStatus Succesfully
                        response.Code = (int)POCriteriaStatusEnum.MarkUpError;
                        response.Message = "MarkUp Error.";
                        return response;
                    }
                }

                #endregion

            }
            catch (Exception ex)
            {
                _logger.LogError($"POProfitMarginRepo CheckOpenPOCriteriaStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Check Open PO Criteria Status failed.";
            }
            return response;
        }

        public ApiResponseModel CheckOpenPOALLCriteriaStatus(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                #region 2.Billing Error

                //for billable
                //string BillableName = (from po in db.PurchaseOrder
                //                       join b in db.Billable on po.BillableId equals b.BillableId
                //                       where po.PurchaseOrderId == purchaseOrderId
                //                       select b.BillableName).FirstOrDefault();

                //if (BillableName.ToLower() != "no") //No Billable
                //{
                var equpmentPo = db.JobTicketEquipmentsDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();
                var flletPo = db.JobTicketFleetDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Hours).Sum();
                var haulPo = db.JobTicketHaulDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();
                var servicePo = db.JobTicketServiceDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();
                var materialPo = db.JobTicketMaterialDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();

                decimal ttlUsedPoItem = equpmentPo + flletPo + haulPo + servicePo + materialPo;

                //var ttlPoIte = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderId && p.IsBillable == true).Select(x => x.ReceivedQty).Sum(); //Old Code

                decimal ttlPoItemReceive = (from POR in db.PurchaseOrderReceiveItems
                                            join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
                                            where POR.PurchaseOrderId == purchaseOrderId
                                            select
                                            PORD.ReceiveQty
                                     ).Sum();

                if (ttlUsedPoItem != ttlPoItemReceive)
                {
                    //Billing Error
                    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.BillingError);
                    if (updatePOCriteriaStatus)
                    {
                        //Updated OCriteriaStatus Succesfully
                        response.Code = (int)POCriteriaStatusEnum.BillingError;
                        response.Message = "Billing Error.";
                        return response;
                    }
                }
                //}

                #endregion

                #region 3.Order Not Received

                //int PurchaseOrderDetails = db.PurchaseOrderDetail.Count(p => p.PurchaseOrderId == purchaseOrderId && p.Qty != p.ReceivedQty);

                decimal PurchaseOrderDetailsTotalQty = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderId && p.IsBillable == true).Select(p => p.Qty).Sum();
                if (PurchaseOrderDetailsTotalQty != ttlPoItemReceive)
                {
                    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.OrderNotReceived);
                    if (updatePOCriteriaStatus)
                    {
                        //Updated OCriteriaStatus Succesfully
                        response.Code = (int)POCriteriaStatusEnum.OrderNotReceived;
                        response.Message = "Order Not Received.";
                        return response;
                    }
                }

                #endregion

                #region 4.Missing Invoice

                //bool purchaseOrderInvoice = db.PurchaseOrderInvoice.Any(p => p.PurchaseOrderId == purchaseOrderId); OLD CODE
                bool purchaseOrderInvoice = db.PurchaseOrderInvoices.Any(p => p.PurchaseOrderId == purchaseOrderId /*&& p.ApprovedStatus == (int)ApprovedStatusEnum.Approved*/);
                if (!purchaseOrderInvoice)
                {
                    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.MissingInvoice);
                    if (updatePOCriteriaStatus)
                    {
                        //Updated OCriteriaStatus Succesfully
                        response.Code = (int)POCriteriaStatusEnum.MissingInvoice;
                        response.Message = "Missing Invoice.";
                        return response;
                    }
                }

                #endregion

                #region 5.Pricing Error

                decimal poAmount = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId).GrandTotal;
                decimal invoiceAmount = db.PurchaseOrderInvoices.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId).GrandTotal;
                if (poAmount != invoiceAmount)
                {
                    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.PricingError);
                    if (updatePOCriteriaStatus)
                    {
                        //Updated OCriteriaStatus Succesfully
                        response.Code = (int)POCriteriaStatusEnum.PricingError;
                        response.Message = "Pricing Error.";
                        return response;
                    }
                }
                #endregion

                #region 1.MarkUp Error
                //var equpmentPottl = db.JobTicketEquipmentsDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);

                var equpmentPottl = (from jed in db.JobTicketEquipmentsDetail
                                     join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                     where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                     select new { jed.Amount }).Sum(p => p.Amount);

                //var flletPottl = db.JobTicketFleetDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var flletPottl = (from jed in db.JobTicketFleetDetail
                                  join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                  where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                  select new { jed.Amount }).Sum(p => p.Amount);
                //var haulPottl = db.JobTicketHaulDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var haulPottl = (from jed in db.JobTicketHaulDetail
                                 join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                 where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                 select new { jed.Amount }).Sum(p => p.Amount);
                //var servicePottl = db.JobTicketServiceDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var servicePottl = (from jed in db.JobTicketServiceDetail
                                    join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                    where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                    select new { jed.Amount }).Sum(p => p.Amount);
                //var materialPottl = db.JobTicketMaterialDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var materialPottl = (from jed in db.JobTicketMaterialDetail
                                     join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                     where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                     select new { jed.Amount }).Sum(p => p.Amount);

                var cost = db.PurchaseOrderInvoices.Where(p => p.PurchaseOrderId == purchaseOrderId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.GrandTotal);

                var totalSales = equpmentPottl + flletPottl + haulPottl + servicePottl + materialPottl;

                var totalNetProfit = totalSales > 0 ? ((totalSales - cost) / totalSales) * 100 : 0;

                var NetProfitRatio = db.POMinNetProfitMarginMaster.FirstOrDefault().POProfitMargin;

                if (NetProfitRatio > totalNetProfit)
                {
                    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.MarkUpError);
                    if (updatePOCriteriaStatus)
                    {
                        //Updated OCriteriaStatus Succesfully
                        response.Code = (int)POCriteriaStatusEnum.MarkUpError;
                        response.Message = "MarkUp Error.";
                        return response;
                    }
                }

                #endregion

                #region 0. No Error

                bool noError = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.NoError);
                if (noError)
                {
                    //PO Meet All Criteria
                    response.Code = (int)POCriteriaStatusEnum.NoError;
                    response.Message = "PO Meet All Criteria.";
                    return response;
                }

                #endregion

                #region IF No Error Then Update POStatus TO ReadyToBatch

                PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId);
                if (purchaseOrder != null && purchaseOrder.POStatus == (int)POStatusEnum.ReadyToBatch)
                {
                    purchaseOrder.POStatus = (int)POStatusEnum.ReadyToBatch;
                    db.Entry(purchaseOrder).State = EntityState.Modified;
                    db.SaveChanges();
                }

                #endregion
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderInvoiceRepo CheckOpenPOCriteriaStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Check Open PO Criteria Status failed.";
            }
            return response;
        }

        public bool UpdatePOCriteriaStatus(Guid PurchaseOrderId, int value)
        {
            try
            {
                PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == PurchaseOrderId);
                if (purchaseOrder != null && purchaseOrder.POCriteriaStatus != value)
                {
                    purchaseOrder.POCriteriaStatus = value;
                    db.Entry(purchaseOrder).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"POProfitMarginRepo UpdatePOCriteriaStatus - {ex}");
                return false;
            }
            return true;
        }
    }
}
