using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface ISeriesNoRepo
    {
        /// <summary>
        /// Updates the series numbers for purchase orders, customer invoices, and expense references.
        /// </summary>
        /// <param name="request">The <see cref="SeriesNoViewModel"/> object containing the new series numbers to be updated.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UpdateSeriesNo(SeriesNoViewModel request);

        /// <summary>
        /// Retrieves the current series numbers for purchase orders, customer invoices, and expense references.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetSeriesNo();
    }

    public class SeriesNoRepo : ISeriesNoRepo
    {
        private readonly ILogger<SeriesNoRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public SeriesNoRepo(ILogger<SeriesNoRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetSeriesNo()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SeriesNoViewModel seriesNoViewModel = (from al in db.SeriesNoMaster
                                                       select new SeriesNoViewModel()
                                                       {
                                                           PurchaseOrderNo = al.PurchaseOrderNo,
                                                           CustomerInvoiceNo = al.CustomerInvoiceNo,
                                                           ExpanseReferenceNo = al.ExpanseReferenceNo,
                                                           JobTicketNo = al.JobTicketNo,
                                                           BillNo = al.BillNo
                                                       }).FirstOrDefault();
                if (seriesNoViewModel != null)
                {
                    response.Data = seriesNoViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new SeriesNoViewModel { Id = 1, CustomerInvoiceNo = "1", PurchaseOrderNo = "1", ExpanseReferenceNo = "1", BillNo = "1",JobTicketNo="1" };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"SeriesNoRepo GetSeriesNo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel UpdateSeriesNo(SeriesNoViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var jtNo = db.JobTicket.AsEnumerable().OrderByDescending(i => CommonMethods.ExtractNumbers(i.JobTicketNo)).FirstOrDefault()?.JobTicketNo;
                if (CommonMethods.ExtractNumbers(request.JobTicketNo) < CommonMethods.ExtractNumbers(jtNo))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please enter a Field Ticket No. greater than the existing one.";
                    return response;
                }
                var poNo = db.PurchaseOrder.AsEnumerable().OrderByDescending(i => CommonMethods.ExtractNumbers(i.PurchaseOrderNo)).FirstOrDefault()?.PurchaseOrderNo;
                if (CommonMethods.ExtractNumbers(request.PurchaseOrderNo) < CommonMethods.ExtractNumbers(poNo))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please enter a Purchase Order No. greater than the existing one.";
                    return response;
                }
                var jtInvoiceNo = db.JobTicketInvoice.AsEnumerable().OrderByDescending(i => CommonMethods.ExtractNumbers(i.InvoiceNo)).FirstOrDefault()?.InvoiceNo;
                if (CommonMethods.ExtractNumbers(request.CustomerInvoiceNo) < CommonMethods.ExtractNumbers(jtInvoiceNo))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please enter a Customer Invoice No. greater than the existing one.";
                    return response;
                }
                var billNo = db.PurchaseOrderInvoices.AsEnumerable().OrderByDescending(i => CommonMethods.ExtractNumbers(i.BillNo)).FirstOrDefault()?.BillNo;
                if (CommonMethods.ExtractNumbers(request.BillNo) < CommonMethods.ExtractNumbers(billNo))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please enter a Bill No. greater than the existing one.";
                    return response;
                }
                SeriesNoMaster seriesNoMaster = db.SeriesNoMaster.FirstOrDefault();
                seriesNoMaster.PurchaseOrderNo = request.PurchaseOrderNo;
                seriesNoMaster.CustomerInvoiceNo = request.CustomerInvoiceNo;
                seriesNoMaster.ExpanseReferenceNo = request.ExpanseReferenceNo;
                seriesNoMaster.JobTicketNo = request.JobTicketNo;
                seriesNoMaster.BillNo = request.BillNo;
                db.Entry(seriesNoMaster).State = EntityState.Modified;
                db.SaveChanges();
                SeriesNoViewModel seriesNoViewModel = new SeriesNoViewModel
                {
                    Id = seriesNoMaster.Id,
                    PurchaseOrderNo = seriesNoMaster.PurchaseOrderNo,
                    CustomerInvoiceNo = seriesNoMaster.CustomerInvoiceNo,
                    ExpanseReferenceNo = seriesNoMaster.ExpanseReferenceNo,
                    JobTicketNo = seriesNoMaster.JobTicketNo,
                    BillNo = seriesNoMaster.BillNo
                };
                response.Message = $"Series No {CommonString.UpdatedMsg}";
                response.Data = seriesNoViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"SeriesNoRepo UpdateSeriesNo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Series No {CommonString.UpdatedFailedMsg}";
            }
            return response;
        }

    }
}
