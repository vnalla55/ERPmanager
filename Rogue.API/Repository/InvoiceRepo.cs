using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using SkiaSharp;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IInvoiceRepo
    {
        /// <summary>
        /// Get all invoice from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel InvoiceTrackerList(SearchRequestModel searchRequest);

        /// <summary>
        /// Insert or update invoice in database.
        /// </summary>
        /// <param name="request"><see cref="AFENumberViewModel"/>The AccountDetailType model.</param>
        /// <param name="currentUserId">The current user login userid.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CombineAndGenerateInvoice(GenerateInvoice generateInvoice, Guid currentUserId);

        /// <summary>
        /// Insert or update invoice in database.
        /// </summary>
        /// <param name="request"><see cref="AFENumberViewModel"/>The AccountDetailType model.</param>
        /// <param name="currentUserId">The current user login userid.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GenerateInvoice(GenerateInvoice generateInvoice, Guid currentUserId);

        /// <summary>
        /// Generate new invoice no
        /// </summary>
        /// <returns>retiurn invoice no 1,2..</returns>
        string GenerateInvoiceNo();

        /// <summary>
        /// Get invoice details based on invoice
        /// </summary>
        /// <param name="invoiceId">The invoice identifier.</param>
        /// <returns></returns>
        ApiResponseModel ViewInvoice(Guid invoiceId);
    }

    public class InvoiceRepo : IInvoiceRepo
    {
        private readonly ILogger<InvoiceRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public InvoiceRepo(ILogger<InvoiceRepo> logger, RogueDbContext _db, IConfiguration configuration, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _configuration = configuration;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }
        private string ExtractTicketNumber(string fileName)
        {
            int hashIndex = fileName.IndexOf("#");
            if (hashIndex == -1)
                return null;

            int spaceIndex = fileName.IndexOf(" ", hashIndex + 1);
            if (spaceIndex == -1)
                spaceIndex = fileName.Length;

            return fileName.Substring(hashIndex + 1, spaceIndex - hashIndex - 1);
        }
        public ApiResponseModel InvoiceTrackerList(SearchRequestModel searchRequest)
        {
            try
            {
                ////var query = db.JobTicketInvoiceDocuments
                ////  .AsEnumerable() // Converts query to in-memory processing
                ////  .Select(doc1 => new
                ////  {
                ////      TicketNumber = !string.IsNullOrEmpty(doc1.OriginalFileName) && doc1.OriginalFileName.Contains("#")
                ////          ? ExtractTicketNumber(doc1.OriginalFileName) // Calls helper method
                ////          : null
                ////  }).Where(p=>p.TicketNumber != null).ToList();

                ApiResponseModel response = new ApiResponseModel();
                SaveDoc doc = new SaveDoc();

                JobTicketInvoiceListViewModelData invoiceTrackerListViewModelData = new JobTicketInvoiceListViewModelData();
                IQueryable<JobTicketInvoiceListViewModel> invoiceTrackerListViewModels;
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
                DateTime searchDate;
                bool isDateSearch = DateTime.TryParse(searchRequest.searchText, out searchDate);

                //var isTruckBillingAccess = db.Users.Where(u => u.ID == searchRequest.UserId)
                //                             .Select(u => u.TicketBillingAccess ?? "")
                //                             .FirstOrDefault();
                var isTruckBillingAccess = db.Employee.Where(u => u.EmailId == db.Users.FirstOrDefault(p=>p.ID == searchRequest.UserId).EmailId)
                                             .Select(u => u.TicketBillingAccess ?? "")
                                             .FirstOrDefault();

                if (userRequiredInfo.userRoles.Contains("Super Admin") || isTruckBillingAccess=="Yes")
                {
                    invoiceTrackerListViewModels = (from i in db.JobTicketInvoice
                                                    join c in db.Customer on i.CustomerId equals c.CustomerId
                                                    where (string.IsNullOrEmpty(searchRequest.searchText) ||
                                         (
                                           i.InvoiceNo.ToString().Contains(searchRequest.searchText.ToLower()) ||
                                           i.DocNumber.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                           c.CustomerName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                            i.Total.ToString().ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                           (searchDate != DateTime.MinValue &&(i.CreatedDate.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue &&(i.DueDate.HasValue && i.DueDate.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue &&(i.EnteredInOT.HasValue && i.EnteredInOT.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue &&(i.EnteredInOI.HasValue && i.EnteredInOI.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue &&(i.ApprovedInOT.HasValue && i.ApprovedInOT.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue &&(i.ApprovedInOI.HasValue && i.ApprovedInOI.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue &&(i.EmailedToCustomer.HasValue && i.EmailedToCustomer.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue &&(i.EmailedToAP.HasValue && i.EmailedToAP.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue &&(i.InvoiceDate.Date == searchDate.Date))
                                          ))
                                                  orderby i.CreatedDate descending
                                                    let jtNo = (from pi in db.JobTicket
                                                                join prm in db.JobTicketInvoiceDetail on pi.JobTicketId equals prm.JobTicketId
                                                                where prm.JobTicketInvoiceId == i.Id
                                                                orderby pi.CreatedDate
                                                                select pi.JobTicketNo).Distinct().ToList()
                                                    select new JobTicketInvoiceListViewModel()
                                                    {
                                                        Id = i.Id,
                                                        InvoiceNo = i.IsQuickBookInvoice.Value ? i.DocNumber : Convert.ToString(i.InvoiceNo),
                                                        InvoiceDate = i.InvoiceDate,
                                                        CustomerId = i.CustomerId,
                                                        JobTicketNo = string.Join(", ", jtNo.Distinct()),
                                                        CreatedDate = i.CreatedDate,
                                                        CustomerName = c.CustomerName,
                                                        Total = i.Total,
                                                        DueDate = i.DueDate,
                                                        PrintFileName = i.PrintFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintFileName, ImageTypeEnum.FTInvoicePDF) : "",
                                                        PrintWithTicketFileName = i.PrintWithTicketFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintWithTicketFileName, ImageTypeEnum.FTInvoicePDF) : "",
                                                        IsStandalone = i.IsStandalone,
                                                        //ReceivePaymentId = rp != null ? rp.ReceivePaymentId : Guid.Empty,
                                                        EnteredInOT = i.EnteredInOT,
                                                        EnteredInOI = i.EnteredInOI,
                                                        EmailedToCustomer = i.EmailSendDate,
                                                        ApprovedInOI = i.ApprovedInOI,
                                                        ApprovedInOT = i.ApprovedInOT,
                                                        EmailedToAP = i.EmailedToAP,
                                                        ApprovedBy = i.ApprovedBy,
                                                        ApprovedStatus = i.ApprovedStatus,
                                                        RejectReason = i.RejectReason,
                                                        PaymentStatus = i.PaymentStatus,
                                                        IsCustomerSigned = i.IsCustomerSigned
                                                    });
                }
                else
                {
                    invoiceTrackerListViewModels = (from i in db.JobTicketInvoice
                                                    join c in db.Customer on i.CustomerId equals c.CustomerId
                                                    //join a in db.ReceivePayment on i.Id equals a.InvoiceId into aa
                                                    //from rp in aa.DefaultIfEmpty()
                                                    where i.CreatedBy == searchRequest.UserId
                                             && (string.IsNullOrEmpty(searchRequest.searchText) ||
                                         (
                                           i.InvoiceNo.ToString().Contains(searchRequest.searchText.ToLower()) ||
                                           i.DocNumber.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                           c.CustomerName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                            i.Total.ToString().ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                           (searchDate != DateTime.MinValue && (i.CreatedDate.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue && (i.DueDate.HasValue && i.DueDate.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue && (i.EnteredInOT.HasValue && i.EnteredInOT.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue && (i.EnteredInOI.HasValue && i.EnteredInOI.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue && (i.ApprovedInOT.HasValue && i.ApprovedInOT.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue && (i.ApprovedInOI.HasValue && i.ApprovedInOI.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue && (i.EmailedToCustomer.HasValue && i.EmailedToCustomer.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue && (i.EmailedToAP.HasValue && i.EmailedToAP.Value.Date == searchDate.Date)) ||
                                           (searchDate != DateTime.MinValue && (i.InvoiceDate.Date == searchDate.Date))
                                          ))
                                                    orderby i.CreatedDate descending
                                                    let jtNo = (from pi in db.JobTicket
                                                                join prm in db.JobTicketInvoiceDetail on pi.JobTicketId equals prm.JobTicketId
                                                                where prm.JobTicketInvoiceId == i.Id
                                                                orderby pi.CreatedDate
                                                                select pi.JobTicketNo).Distinct().ToList()

                                                    select new JobTicketInvoiceListViewModel()
                                                    {
                                                        Id = i.Id,
                                                        InvoiceNo = i.IsQuickBookInvoice.Value ? i.DocNumber : Convert.ToString(i.InvoiceNo),
                                                        InvoiceDate = i.InvoiceDate,
                                                        CustomerId = i.CustomerId,
                                                        JobTicketNo = string.Join(", ", jtNo.Distinct()),
                                                        CreatedDate = i.CreatedDate,
                                                        CustomerName = c.CustomerName,
                                                        Total = i.Total,
                                                        DueDate = i.DueDate,
                                                        PrintFileName = i.PrintFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintFileName, ImageTypeEnum.FTInvoicePDF) : "",
                                                        PrintWithTicketFileName = i.PrintWithTicketFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintWithTicketFileName, ImageTypeEnum.FTInvoicePDF) : "",
                                                        IsStandalone = i.IsStandalone,
                                                        //ReceivePaymentId = rp != null ? rp.ReceivePaymentId : Guid.Empty,
                                                        EnteredInOT = i.EnteredInOT,
                                                        EnteredInOI = i.EnteredInOI,
                                                        EmailedToCustomer = i.EmailSendDate,
                                                        ApprovedInOI = i.ApprovedInOI,
                                                        ApprovedInOT = i.ApprovedInOT,
                                                        EmailedToAP = i.EmailedToAP,
                                                        ApprovedBy = i.ApprovedBy,
                                                        ApprovedStatus = i.ApprovedStatus,
                                                        RejectReason = i.RejectReason,
                                                        IsCustomerSigned = i.IsCustomerSigned
                                                    });
                }

                //var qbInvoiceList = (from i in db.JobTicketInvoiceQB
                //                     join c in db.Customer on i.CustomerId equals c.CustomerId into bb
                //                     from cmr in bb.DefaultIfEmpty()
                //                     join a in db.ReceivePayment on i.Id equals a.InvoiceId into aa
                //                     from rp in aa.DefaultIfEmpty()
                //                         //where i.CreatedBy == searchRequest.UserId
                //                     orderby i.InvoiceNo descending
                //                     let jtNo = (from pi in db.JobTicket
                //                                 join prm in db.JobTicketInvoiceDetail on pi.JobTicketId equals prm.JobTicketId
                //                                 where prm.JobTicketInvoiceId == i.Id
                //                                 orderby pi.CreatedDate
                //                                 select pi.JobTicketNo).Distinct().ToList()
                //                     select new JobTicketInvoiceListViewModel()
                //                     {
                //                         Id = i.Id,
                //                         InvoiceNo = Convert.ToString(i.InvoiceNo),
                //                         InvoiceDate = i.InvoiceDate.Value,
                //                         CustomerId = i.CustomerId.Value,
                //                         JobTicketNo = string.Join(", ", jtNo.Distinct()),
                //                         CreatedDate = i.CreatedDate.Value,
                //                         CustomerName = cmr.CustomerName,
                //                         Total = i.Total.Value,
                //                         DueDate = i.DueDate,
                //                         PrintFileName = i.PrintFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintFileName, ImageTypeEnum.FTInvoicePDF) : "",
                //                         PrintWithTicketFileName = i.PrintWithTicketFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintWithTicketFileName, ImageTypeEnum.FTInvoicePDF) : "",
                //                         ReceivePaymentId = rp != null ? rp.ReceivePaymentId : Guid.Empty
                //                     });
                //List<JobTicketInvoiceListViewModel> invoicesLst = new List<JobTicketInvoiceListViewModel>();
                //List<JobTicketInvoiceListViewModel> qbInvoicesLst = new List<JobTicketInvoiceListViewModel>();
                //if (qbInvoiceList.Any())
                //{
                //    qbInvoicesLst = qbInvoiceList.OrderByDescending(p => p.CreatedDate).ToList();
                //}

                //if (invoiceTrackerListViewModels.Any())
                //{
                //    invoicesLst = invoiceTrackerListViewModels.OrderByDescending(p => p.CreatedDate).ToList();
                //}
                //var invoiceTrackerList = invoicesLst.Union(qbInvoicesLst).OrderByDescending(p => p.CreatedDate).ToList();
                //invoiceTrackerListViewModels = invoiceTrackerList.AsQueryable<JobTicketInvoiceListViewModel>();
                //if (!string.IsNullOrEmpty(searchRequest.searchText))
                //{
                //    string searchTextLower = searchRequest.searchText.ToLower();
                //    invoiceTrackerListViewModels = invoiceTrackerListViewModels.Where(p => p.CustomerName.ToLower().Contains(searchTextLower) ||
                //                                                                    p.InvoiceNo.ToString().ToLower().Contains(searchTextLower) ||
                //                                                                    (!string.IsNullOrEmpty(p.JobTicketNo) && p.JobTicketNo.ToString().ToLower().Contains(searchTextLower)) ||
                //                                                                    p.Total.ToString().Contains(searchTextLower)
                //                                                                    );
                //}
                invoiceTrackerListViewModels = invoiceTrackerListViewModels.ApplyFiltering(searchRequest.request.Filters);
                invoiceTrackerListViewModelData.Total = invoiceTrackerListViewModels.Count();
                invoiceTrackerListViewModels = invoiceTrackerListViewModels.ApplySorting(searchRequest.request.Sorts);
                invoiceTrackerListViewModels = invoiceTrackerListViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                invoiceTrackerListViewModelData.Data = invoiceTrackerListViewModels.ToList();

                //TODO:NEED TO REMOVE COMMENT 
                foreach (var item in invoiceTrackerListViewModelData.Data)
                {

                    var existingTickets = new HashSet<string>(
                       item.JobTicketNo?.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries) ?? new string[0]
                   );
                    var query = db.JobTicketInvoiceDocuments
                     .Where(p => p.InvoiceId == item.Id)
                     .AsEnumerable()
                     .Select(doc1 => ExtractTicketNumber(doc1.OriginalFileName)) // Directly extract ticket number
                     .Where(ticket => !string.IsNullOrEmpty(ticket) && !existingTickets.Contains(ticket)) // Remove null/empty values
                     .Distinct() // Ensure unique TicketNumbers
                     .ToList();

                    var jtNo = query.Any() ? string.Join(", ", query) : "";

                    if (!string.IsNullOrWhiteSpace(jtNo))
                    {
                        item.JobTicketNo = !string.IsNullOrWhiteSpace(item.JobTicketNo)
                            ? item.JobTicketNo + ", " + jtNo
                            : jtNo;
                    }
                }

                response.Data = invoiceTrackerListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"InvoiceRepo InvoiceTrackerList - {ex}");
                return null;
            }
        }

        //public ApiResponseModel InvoiceTrackerList(SearchRequestModel searchRequest)
        //{
        //    try
        //    {
        //        ApiResponseModel response = new ApiResponseModel();
        //        SaveDoc doc = new SaveDoc();

        //        JobTicketInvoiceListViewModelData invoiceTrackerListViewModelData = new JobTicketInvoiceListViewModelData();

        //        List<JobTicketInvoiceListViewModel> model = new List<JobTicketInvoiceListViewModel>();
        //        db.LoadStoredProc("dbo.SP_GetInvoiceTrackerList")
        //            .WithSqlParam("UserId", searchRequest.UserId)
        //            .WithSqlParam("searchTextLower", searchRequest.searchText)
        //           .ExecuteStoredProc((handler) =>
        //           {
        //               model = handler.ReadToList<JobTicketInvoiceListViewModel>().ToList();
        //           });
        //        IQueryable<JobTicketInvoiceListViewModel> invoiceTrackerListViewModels = model.AsQueryable<JobTicketInvoiceListViewModel>();

        //        ////if (!string.IsNullOrEmpty(searchRequest.searchText))
        //        ////{
        //        ////    string searchTextLower = searchRequest.searchText.ToLower();
        //        ////    invoiceTrackerListViewModels = invoiceTrackerListViewModels.Where(p => p.CustomerName.ToLower().Contains(searchTextLower) ||
        //        ////                                                                    p.InvoiceNo.ToString().ToLower().Contains(searchTextLower) ||
        //        ////                                                                    (!string.IsNullOrEmpty(p.JobTicketNo) && p.JobTicketNo.ToString().ToLower().Contains(searchTextLower)) ||
        //        ////                                                                    p.Total.ToString().Contains(searchTextLower)
        //        ////                                                                    || p.InvoiceDate.Date.ToString("MM-dd-yyyy") == searchTextLower
        //        ////                                                                    || p.CreatedDate.Date.ToString("MM-dd-yyyy") == searchTextLower
        //        ////                                                                    );
        //        ////}
        //        invoiceTrackerListViewModels = invoiceTrackerListViewModels.ApplyFiltering(searchRequest.request.Filters);
        //        invoiceTrackerListViewModelData.Total = invoiceTrackerListViewModels.Count();
        //        invoiceTrackerListViewModels = invoiceTrackerListViewModels.ApplySorting(searchRequest.request.Sorts);
        //        invoiceTrackerListViewModels = invoiceTrackerListViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
        //        invoiceTrackerListViewModelData.Data = invoiceTrackerListViewModels.ToList();

        //        foreach (var item in invoiceTrackerListViewModelData.Data)
        //        {
        //            item.PrintFileName = item.PrintFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(item.PrintFileName, ImageTypeEnum.FTInvoicePDF) : "";
        //            item.PrintWithTicketFileName = item.PrintWithTicketFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(item.PrintWithTicketFileName, ImageTypeEnum.FTInvoicePDF) : "";
        //        }
        //        response.Data = invoiceTrackerListViewModelData;
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"InvoiceRepo InvoiceTrackerList - {ex}");
        //        return null;
        //    }
        //}

        // ------- OLD LINQ Method -------//

        ////public ApiResponseModel InvoiceTrackerList(SearchRequestModel searchRequest)
        ////{
        ////    try
        ////    {
        ////        ApiResponseModel response = new ApiResponseModel();
        ////        SaveDoc doc = new SaveDoc();

        ////        JobTicketInvoiceListViewModelData invoiceTrackerListViewModelData = new JobTicketInvoiceListViewModelData();
        ////        IQueryable<JobTicketInvoiceListViewModel> invoiceTrackerListViewModels;
        ////        UserModel userRequiredInfo = (from a in db.Users
        ////                                      where a.Status != (int)StatusEnum.Deleted
        ////                                       && a.ID == searchRequest.UserId
        ////                                      select new UserModel
        ////                                      {
        ////                                          FullName = a.FirstName + ' ' + a.LastName,
        ////                                          userRoles = (from ua in db.UserRoleMapping
        ////                                                       join r in db.Role on ua.RoleId equals r.RoleId
        ////                                                       where ua.UserId == searchRequest.UserId
        ////                                                       select r.RoleName
        ////                                                                        ).ToList(),
        ////                                      }).FirstOrDefault();
        ////        if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
        ////        {
        ////            response.Message = "No record found";
        ////            response.Code = (int)HttpStatusCode.NotFound;
        ////            return response;
        ////        }
        ////        if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
        ////        {
        ////            invoiceTrackerListViewModels = (from i in db.JobTicketInvoice
        ////                                            join c in db.Customer on i.CustomerId equals c.CustomerId
        ////                                            join a in db.ReceivePayment on i.Id equals a.InvoiceId into aa
        ////                                            from rp in aa.DefaultIfEmpty()
        ////                                            orderby i.CreatedDate descending
        ////                                            let jtNo = (from pi in db.JobTicket
        ////                                                        join prm in db.JobTicketInvoiceDetail on pi.JobTicketId equals prm.JobTicketId
        ////                                                        where prm.JobTicketInvoiceId == i.Id
        ////                                                        orderby pi.CreatedDate
        ////                                                        select pi.JobTicketNo).Distinct().ToList()
        ////                                            select new JobTicketInvoiceListViewModel()
        ////                                            {
        ////                                                Id = i.Id,
        ////                                                InvoiceNo = i.IsQuickBookInvoice.Value ? i.DocNumber : Convert.ToString(i.InvoiceNo),
        ////                                                InvoiceDate = i.InvoiceDate,
        ////                                                CustomerId = i.CustomerId,
        ////                                                JobTicketNo = string.Join(", ", jtNo.Distinct()),
        ////                                                CreatedDate = i.CreatedDate,
        ////                                                CustomerName = c.CustomerName,
        ////                                                Total = i.Total,
        ////                                                DueDate = i.DueDate,
        ////                                                PrintFileName = i.PrintFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintFileName, ImageTypeEnum.FTInvoicePDF) : "",
        ////                                                PrintWithTicketFileName = i.PrintWithTicketFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintWithTicketFileName, ImageTypeEnum.FTInvoicePDF) : "",
        ////                                                IsStandalone = i.IsStandalone,
        ////                                                ReceivePaymentId = rp != null ? rp.ReceivePaymentId : Guid.Empty,
        ////                                                EnteredInOT=i.EnteredInOT,
        ////                                                EnteredInOI = i.EnteredInOI,
        ////                                                EmailedToCustomer = i.EmailedToCustomer,
        ////                                                ApprovedInOI = i.ApprovedInOI,
        ////                                                ApprovedInOT = i.ApprovedInOT,
        ////                                                EmailedToAP = i.EmailedToAP,
        ////                                                ApprovedBy=i.ApprovedBy,
        ////                                                ApprovedStatus=i.ApprovedStatus,
        ////                                                RejectReason=i.RejectReason
        ////                                            });
        ////        }
        ////        else
        ////        {
        ////            invoiceTrackerListViewModels = (from i in db.JobTicketInvoice
        ////                                            join c in db.Customer on i.CustomerId equals c.CustomerId
        ////                                            join a in db.ReceivePayment on i.Id equals a.InvoiceId into aa
        ////                                            from rp in aa.DefaultIfEmpty()
        ////                                            where i.CreatedBy == searchRequest.UserId
        ////                                            orderby i.CreatedDate descending
        ////                                            let jtNo = (from pi in db.JobTicket
        ////                                                        join prm in db.JobTicketInvoiceDetail on pi.JobTicketId equals prm.JobTicketId
        ////                                                        where prm.JobTicketInvoiceId == i.Id
        ////                                                        orderby pi.CreatedDate
        ////                                                        select pi.JobTicketNo).Distinct().ToList()

        ////                                            select new JobTicketInvoiceListViewModel()
        ////                                            {
        ////                                                Id = i.Id,
        ////                                                InvoiceNo = i.IsQuickBookInvoice.Value ? i.DocNumber : Convert.ToString(i.InvoiceNo),
        ////                                                InvoiceDate = i.InvoiceDate,
        ////                                                CustomerId = i.CustomerId,
        ////                                                JobTicketNo = string.Join(", ", jtNo.Distinct()),
        ////                                                CreatedDate = i.CreatedDate,
        ////                                                CustomerName = c.CustomerName,
        ////                                                Total = i.Total,
        ////                                                DueDate = i.DueDate,
        ////                                                PrintFileName = i.PrintFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintFileName, ImageTypeEnum.FTInvoicePDF) : "",
        ////                                                PrintWithTicketFileName = i.PrintWithTicketFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintWithTicketFileName, ImageTypeEnum.FTInvoicePDF) : "",
        ////                                                IsStandalone = i.IsStandalone,
        ////                                                ReceivePaymentId = rp != null ? rp.ReceivePaymentId : Guid.Empty,
        ////                                                EnteredInOT = i.EnteredInOT,
        ////                                                EnteredInOI = i.EnteredInOI,
        ////                                                EmailedToCustomer = i.EmailedToCustomer,
        ////                                                ApprovedInOI = i.ApprovedInOI,
        ////                                                ApprovedInOT = i.ApprovedInOT,
        ////                                                EmailedToAP = i.EmailedToAP,
        ////                                                ApprovedBy = i.ApprovedBy,
        ////                                                ApprovedStatus = i.ApprovedStatus,
        ////                                                RejectReason = i.RejectReason
        ////                                            });
        ////        }

        ////        //var qbInvoiceList = (from i in db.JobTicketInvoiceQB
        ////        //                     join c in db.Customer on i.CustomerId equals c.CustomerId into bb
        ////        //                     from cmr in bb.DefaultIfEmpty()
        ////        //                     join a in db.ReceivePayment on i.Id equals a.InvoiceId into aa
        ////        //                     from rp in aa.DefaultIfEmpty()
        ////        //                         //where i.CreatedBy == searchRequest.UserId
        ////        //                     orderby i.InvoiceNo descending
        ////        //                     let jtNo = (from pi in db.JobTicket
        ////        //                                 join prm in db.JobTicketInvoiceDetail on pi.JobTicketId equals prm.JobTicketId
        ////        //                                 where prm.JobTicketInvoiceId == i.Id
        ////        //                                 orderby pi.CreatedDate
        ////        //                                 select pi.JobTicketNo).Distinct().ToList()
        ////        //                     select new JobTicketInvoiceListViewModel()
        ////        //                     {
        ////        //                         Id = i.Id,
        ////        //                         InvoiceNo = Convert.ToString(i.InvoiceNo),
        ////        //                         InvoiceDate = i.InvoiceDate.Value,
        ////        //                         CustomerId = i.CustomerId.Value,
        ////        //                         JobTicketNo = string.Join(", ", jtNo.Distinct()),
        ////        //                         CreatedDate = i.CreatedDate.Value,
        ////        //                         CustomerName = cmr.CustomerName,
        ////        //                         Total = i.Total.Value,
        ////        //                         DueDate = i.DueDate,
        ////        //                         PrintFileName = i.PrintFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintFileName, ImageTypeEnum.FTInvoicePDF) : "",
        ////        //                         PrintWithTicketFileName = i.PrintWithTicketFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(i.PrintWithTicketFileName, ImageTypeEnum.FTInvoicePDF) : "",
        ////        //                         ReceivePaymentId = rp != null ? rp.ReceivePaymentId : Guid.Empty
        ////        //                     });
        ////        //List<JobTicketInvoiceListViewModel> invoicesLst = new List<JobTicketInvoiceListViewModel>();
        ////        //List<JobTicketInvoiceListViewModel> qbInvoicesLst = new List<JobTicketInvoiceListViewModel>();
        ////        //if (qbInvoiceList.Any())
        ////        //{
        ////        //    qbInvoicesLst = qbInvoiceList.OrderByDescending(p => p.CreatedDate).ToList();
        ////        //}

        ////        //if (invoiceTrackerListViewModels.Any())
        ////        //{
        ////        //    invoicesLst = invoiceTrackerListViewModels.OrderByDescending(p => p.CreatedDate).ToList();
        ////        //}
        ////        //var invoiceTrackerList = invoicesLst.Union(qbInvoicesLst).OrderByDescending(p => p.CreatedDate).ToList();
        ////        //invoiceTrackerListViewModels = invoiceTrackerList.AsQueryable<JobTicketInvoiceListViewModel>();
        ////        if (!string.IsNullOrEmpty(searchRequest.searchText))
        ////        {
        ////            string searchTextLower = searchRequest.searchText.ToLower();
        ////            invoiceTrackerListViewModels = invoiceTrackerListViewModels.Where(p => p.CustomerName.ToLower().Contains(searchTextLower) ||
        ////                                                                            p.InvoiceNo.ToString().ToLower().Contains(searchTextLower) ||
        ////                                                                            (!string.IsNullOrEmpty(p.JobTicketNo) && p.JobTicketNo.ToString().ToLower().Contains(searchTextLower)) ||
        ////                                                                            p.Total.ToString().Contains(searchTextLower)
        ////                                                                            );
        ////        }
        ////        invoiceTrackerListViewModels = invoiceTrackerListViewModels.ApplyFiltering(searchRequest.request.Filters);
        ////        invoiceTrackerListViewModelData.Total = invoiceTrackerListViewModels.Count();
        ////        invoiceTrackerListViewModels = invoiceTrackerListViewModels.ApplySorting(searchRequest.request.Sorts);
        ////        invoiceTrackerListViewModels = invoiceTrackerListViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
        ////        invoiceTrackerListViewModelData.Data = invoiceTrackerListViewModels.ToList();
        ////        response.Data = invoiceTrackerListViewModelData;
        ////        return response;
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        _logger.LogError($"InvoiceRepo InvoiceTrackerList - {ex}");
        ////        return null;
        ////    }
        ////}

        public ApiResponseModel CombineAndGenerateInvoice(GenerateInvoice generateInvoice, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    List<JobTicket> approvedjobTicket = db.JobTicket.Where(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                   && generateInvoice.JobTicketId.Any(u => u == p.JobTicketId)).ToList();
                    if (approvedjobTicket == null || approvedjobTicket.Count <= 0)
                    {
                        response.Code = (int)HttpStatusCode.BadRequest;
                        response.Message = CommonString.InvalidInputValues;
                        return response;
                    }
                    List<long> customerIds = approvedjobTicket.Select(p => p.CustomerId).ToList();
                    long customerIdsFirstVal = customerIds.First();
                    bool IsEqual = customerIds.All(x => x == customerIdsFirstVal);
                    if (!IsEqual)
                    {
                        response.Code = (int)HttpStatusCode.BadRequest;
                        response.Message = $"Customer should be same on combine & Generate Invoice.";
                        return response;
                    }
                    Invoice invoice;
                    InvoiceDetail mappings = db.InvoiceDetail.FirstOrDefault(p => generateInvoice.JobTicketId.Any(u => u == p.JobTicketId.Value));
                    if (mappings != null)
                    {
                        invoice = db.Invoice.FirstOrDefault(p => p.InvoiceId == mappings.InvoiceId);
                        invoice.UpdatedBy = currentUserId;
                        invoice.UpdatedDate = DateTime.Now;
                    }
                    else
                    {
                        string invoiceNo = GenerateInvoiceNo();
                        invoice = new Invoice
                        {
                            InvoiceNo = invoiceNo.ToString(),
                            InvoiceId = Guid.NewGuid(),
                            CreatedBy = currentUserId,
                            CreatedDate = DateTime.Now,
                            PaidStatus = (int)PaidStatusEnum.Unpaid,
                            PaymentDate = DateTime.Now
                        };
                        db.Invoice.Add(invoice);

                        SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                        seriesNo.CustomerInvoiceNo = invoiceNo;
                        db.Entry(seriesNo).State = EntityState.Modified;
                    }
                    invoice.InvoiceDate = DateTime.Now;
                    invoice.CustomerId = customerIdsFirstVal;
                    invoice.OpenInvoiceDate = null;//TODO: Value Not Known Default Value Inserted
                    invoice.OpenTicketDate = null;//TODO: Value Not Known Default Value Inserted
                    invoice.DueDate = null;//TODO: Value Not Known Default Value Inserted
                    invoice.Terms = "";//TODO: Value Not Known Default Value Inserted
                    db.SaveChanges();

                    #region Remove Old Invoice Details

                    List<InvoiceDetail> oldInvoicedetail = db.InvoiceDetail.Where(p => p.InvoiceId == invoice.InvoiceId).ToList();
                    if (oldInvoicedetail != null && oldInvoicedetail.Count > 0)
                    {
                        db.InvoiceDetail.RemoveRange(oldInvoicedetail);
                    }

                    //List<InvoiceJobTicketMapping> oldInvoieJobTicketMappings = db.InvoiceJobTicketMapping.Where(p => p.InvoiceId == invoice.InvoiceId).ToList();
                    //if (oldInvoieJobTicketMappings != null && oldInvoieJobTicketMappings.Count > 0)
                    //{
                    //    db.InvoiceJobTicketMapping.RemoveRange(oldInvoieJobTicketMappings);
                    //}

                    #endregion

                    #region Insert in Invoice Details 

                    InvoiceDetail invoiceDetail;
                    //InvoiceJobTicketMapping invoiceJobTicketMapping;
                    foreach (Guid jobTicketId in generateInvoice.JobTicketId)
                    {
                        JobTicket jobTicket = db.JobTicket.FirstOrDefault(p => p.JobTicketId == jobTicketId);
                        decimal employeeAmount = (from jted in db.JobTicketEmployeeDetail
                                                  join uomcv in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uomcv.Id
                                                  where uomcv.Status == (int)StatusEnum.Active
                                                     && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                     && uomcv.CustomerId == jobTicket.CustomerId
                                                  //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                  where
                                                       jted.JobTicketId == jobTicket.JobTicketId
                                                       && uomcv.UnitOfMeasureName != null && uomcv.UnitOfMeasureName.ToLower() == "yard"
                                                  select jted.Amount)
                                                                 .Sum();
                        invoiceDetail = new InvoiceDetail
                        {
                            InvoiceDetailId = Guid.NewGuid(),
                            InvoiceId = invoice.InvoiceId,
                            Item = "General:MISC"//TODO: Value Not Known Default Value Inserted => General Is job tickets Item Category Misc value not known
                        };
                        invoiceDetail.Description = invoiceDetail.Item + jobTicket.Description;
                        invoiceDetail.ServiceDate = jobTicket.JobDate; //TODO: Value Not Known Default Value Inserted
                        invoiceDetail.Qty = 1;
                        invoiceDetail.Rate = jobTicket.TotalJobTicketAmount - employeeAmount; //-contractEmployeeAmount
                        invoiceDetail.Amount = invoiceDetail.Qty * invoiceDetail.Rate;
                        invoiceDetail.JobTicketId = jobTicketId;
                        db.InvoiceDetail.Add(invoiceDetail);

                    }
                    db.SaveChanges();

                    #endregion

                    #region Update Invoice Table Calculation Field 

                    invoice.SubTotal = db.InvoiceDetail.Where(p => p.InvoiceId == invoice.InvoiceId).Sum(p => p.Amount);
                    invoice.TotalTax = 0; //TODO: Value Not Known Default Value Inserted
                    invoice.GrandTotal = invoice.SubTotal + invoice.TotalTax;
                    invoice.AmountDueTotal = invoice.SubTotal + invoice.TotalTax; //TODO:Here Processing Rem. After Receive Payment

                    db.SaveChanges();

                    #endregion

                    response.Message = $"Invoice Generated Successfully. Invoice No is {invoice.InvoiceNo}.";
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"InvoiceRepo CombineAndGenerateInvoice - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Invoice Generation failed!";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"InvoiceRepo CombineAndGenerateInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Invoice Generation failed!";
            }
            return response;
        }

        public ApiResponseModel GenerateInvoice(GenerateInvoice generateInvoice, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    List<string> responseData = new List<string>();
                    foreach (Guid jobTicketId in generateInvoice.JobTicketId)
                    {
                        JobTicket jobTicket = db.JobTicket.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.JobTicketId == jobTicketId);
                        if (jobTicket != null)
                        {
                            decimal employeeAmount = (from jted in db.JobTicketEmployeeDetail
                                                      join uomcv in db.UOMforCustomerAndVendor on jted.UOMforCustomerAndVendorId equals uomcv.Id
                                                      where uomcv.Status == (int)StatusEnum.Active
                                                       && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                       && uomcv.CustomerId == jobTicket.CustomerId
                                                      //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                      where
                                                           jted.JobTicketId == jobTicket.JobTicketId
                                                           && uomcv.UnitOfMeasureName != null && uomcv.UnitOfMeasureName.ToLower() == "yard"
                                                      select jted.Amount)
                                                                 .Sum();

                            Invoice invoice;
                            //var mappings = db.InvoiceJobTicketMapping.FirstOrDefault(p => generateInvoice.JobTicketId.Any(u => u == p.JobTicketId));
                            //if (mappings != null)
                            //{
                            //    invoice = db.Invoice.FirstOrDefault(p => p.InvoiceId == mappings.InvoiceId);
                            //    invoice.UpdatedBy = currentUserId;
                            //    invoice.UpdatedDate = DateTime.Now;
                            //}
                            //else
                            //{
                            string invoiceNo = GenerateInvoiceNo();
                            invoice = new Invoice
                            {
                                InvoiceNo = invoiceNo,
                                InvoiceId = Guid.NewGuid(),
                                CreatedBy = currentUserId,
                                CreatedDate = DateTime.Now,
                                PaidStatus = (int)PaidStatusEnum.Unpaid,
                                PaymentDate = null
                            };
                            db.Invoice.Add(invoice);

                            SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                            seriesNo.CustomerInvoiceNo = invoiceNo;
                            db.Entry(seriesNo).State = EntityState.Modified;
                            //}
                            invoice.InvoiceDate = DateTime.Now;
                            invoice.CustomerId = jobTicket.CustomerId;
                            invoice.OpenInvoiceDate = null;//TODO: Value Not Known Default Value Inserted
                            invoice.OpenTicketDate = null;//TODO: Value Not Known Default Value Inserted
                            invoice.DueDate = null;//TODO: Value Not Known Default Value Inserted
                            invoice.Terms = "";//TODO: Value Not Known Default Value Inserted

                            invoice.SubTotal = jobTicket.TotalJobTicketAmount - employeeAmount;  //- contractEmployeeAmount
                            invoice.TotalTax = jobTicket.TotalJobTicketTax;
                            invoice.GrandTotal = invoice.SubTotal + invoice.TotalTax;
                            invoice.AmountDueTotal = invoice.GrandTotal; //TODO:Here Processing Rem. After Receive Payment

                            db.SaveChanges();

                            #region Remove Old Invoice Details

                            List<InvoiceDetail> oldInvoiceDetail = db.InvoiceDetail.Where(p => p.InvoiceId == invoice.InvoiceId).ToList();
                            if (oldInvoiceDetail != null && oldInvoiceDetail.Count > 0)
                            {
                                db.InvoiceDetail.RemoveRange(oldInvoiceDetail);
                            }

                            //List<InvoiceJobTicketMapping> oldInvoiceJobTicketMappingDetails = db.InvoiceJobTicketMapping.Where(p => p.InvoiceId == invoice.InvoiceId).ToList();
                            //if (oldInvoiceJobTicketMappingDetails != null && oldInvoiceJobTicketMappingDetails.Count > 0)
                            //{
                            //    db.InvoiceJobTicketMapping.RemoveRange(oldInvoiceJobTicketMappingDetails);
                            //}

                            #endregion

                            #region Insert in Invoice Details 

                            InvoiceDetail invoiceDetail = new InvoiceDetail
                            {
                                InvoiceDetailId = Guid.NewGuid(),
                                InvoiceId = invoice.InvoiceId,
                                Item = "General:MISC"//TODO: Value Not Known Default Value Inserted => General Is job tickets Item Category Misc value not known
                            };
                            invoiceDetail.Description = invoiceDetail.Item + jobTicket.Description;
                            invoiceDetail.ServiceDate = jobTicket.JobDate;
                            invoiceDetail.Qty = 1; //TODO: Value Not Known Default Value Inserted
                            invoiceDetail.Rate = jobTicket.TotalJobTicketAmount;
                            invoiceDetail.Amount = invoiceDetail.Qty * invoiceDetail.Rate;
                            invoiceDetail.JobTicketId = jobTicket.JobTicketId;
                            db.InvoiceDetail.Add(invoiceDetail);

                            //InvoiceJobTicketMapping invoiceJobTicketMapping = new InvoiceJobTicketMapping
                            //{
                            //    MappingId = Guid.NewGuid(),
                            //    InvoiceId = invoice.InvoiceId,
                            //    JobTicketId = jobTicket.JobTicketId
                            //};
                            //db.InvoiceJobTicketMapping.Add(invoiceJobTicketMapping);
                            db.SaveChanges();

                            #endregion

                            responseData.Add($"JobTicketNo:{jobTicket.JobTicketNo} Invoice Generated Successfully. Invoice No is {invoice.InvoiceNo}.");

                        }
                        else
                        {
                            responseData.Add($"Invoice Generated failed. Job Ticket not approved yet Or No Job Ticket record found.");
                        }
                    }
                    response.Data = responseData;
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"InvoiceRepo GenerateInvoice - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Invoice Generation failed!";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"InvoiceRepo GenerateInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Invoice Generation failed!";
            }
            return response;
        }

        public string GenerateInvoiceNo()
        {
            string invoiceNo = db.SeriesNoMaster.FirstOrDefault().CustomerInvoiceNo;
            long invoice = 0;
            invoice = CommonMethods.ExtractNumbers(invoiceNo);
            return invoiceNo.Replace(invoice.ToString(), "") + (invoice + 1);
        }


        public ApiResponseModel ViewInvoice(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                decimal totaltax = 0;
                InvoiceViewModel invoiceViewModel = (from i in db.Invoice
                                                     join usr in db.Users on i.CreatedBy equals usr.ID into aa
                                                     from obn in aa.DefaultIfEmpty()
                                                     where i.InvoiceId == invoiceId
                                                     select new InvoiceViewModel
                                                     {
                                                         InvoiceId = i.InvoiceId,
                                                         InvoiceNo = i.InvoiceNo,
                                                         InvoiceDate = i.InvoiceDate,
                                                         CustomerId = i.CustomerId,
                                                         DueDate = i.DueDate,
                                                         Terms = i.Terms,
                                                         SubTotal = i.SubTotal,
                                                         TotalTax = i.TotalTax,
                                                         GrandTotal = i.GrandTotal,
                                                         AmountDueTotal = i.AmountDueTotal,
                                                         OpenInvoiceDate = i.OpenInvoiceDate,
                                                         OpenTicketDate = i.OpenTicketDate,
                                                         PaidStatus = i.PaidStatus,
                                                         PaymentDate = i.PaymentDate,
                                                         CreatedBy = i.CreatedBy,
                                                         CreatedDate = i.CreatedDate,
                                                         UpdatedBy = i.UpdatedBy,
                                                         UpdatedDate = i.UpdatedDate,
                                                         OrderedByName = obn.FirstName + ' ' + obn.LastName
                                                     }).FirstOrDefault();
                if (invoiceViewModel == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    invoiceViewModel.CompanyViewModel = (from c in db.Company
                                                         select new CompanyViewModel()
                                                         {
                                                             CompanyId = c.CompanyId,
                                                             CompanyName = c.CompanyName,
                                                             Address = c.Address,
                                                             PhoneNo = c.PhoneNo,
                                                             Email = c.Email,
                                                             Website = c.Website,
                                                             LogoImageUrl = c.LogoImageUrl
                                                         }).FirstOrDefault();
                    List<InvoiceDetail> invoiceJobTicketMappings = db.InvoiceDetail.Where(p => p.InvoiceId == invoiceViewModel.InvoiceId).ToList();
                    if (invoiceJobTicketMappings != null)
                    {
                        JobTicket jobTicket = db.JobTicket.FirstOrDefault(p => p.JobTicketId == invoiceJobTicketMappings.FirstOrDefault().JobTicketId);
                        if (jobTicket != null)
                        {
                            invoiceViewModel.LeaseLocationName = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == jobTicket.LeaseLocationId).LeaseLocationName;
                            invoiceViewModel.BilingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == jobTicket.BillingTypeId).BilingTypeName;
                        }
                        invoiceViewModel.CustomerViewModel = (from cst in db.Customer
                                                              join a in db.StateMaster on cst.StateId equals a.StateId into aa
                                                              from sm in aa.DefaultIfEmpty()
                                                              join b in db.CountyMaster on cst.StateId equals b.CountyId into bb
                                                              from counm in bb.DefaultIfEmpty()
                                                              join c in db.CityMaster on cst.CityId equals c.CityId into cc
                                                              from cm in cc.DefaultIfEmpty()
                                                              where cst.CustomerId == invoiceViewModel.CustomerId
                                                              select new CustomerViewModel()
                                                              {
                                                                  CustomerId = cst.CustomerId,
                                                                  CustomerName = cst.CustomerName,
                                                                  Phone = cst.Phone,
                                                                  City = cm.CityName,
                                                                  State = sm.StateName,
                                                                  County = counm.CountyName,
                                                                  ZipCode = cst.ZipCode,
                                                                  Address = cst.Address,
                                                                  Email = cst.Email,
                                                                  OvertimeRateEnabled = cst.OvertimeRateEnabled,
                                                                  OvertimeRate = cst.OvertimeRate,
                                                                  Status = cst.Status
                                                              }).FirstOrDefault();
                        invoiceViewModel.InvoiceDetailViewModels = (from id in db.InvoiceDetail
                                                                    where id.InvoiceId == invoiceViewModel.InvoiceId
                                                                    select new InvoiceDetailViewModel
                                                                    {
                                                                        InvoiceDetailId = id.InvoiceDetailId,
                                                                        InvoiceId = id.InvoiceId,
                                                                        Item = id.Item,
                                                                        Description = id.Description,
                                                                        ServiceDate = id.ServiceDate,
                                                                        Qty = id.Qty,
                                                                        Rate = id.Rate,
                                                                        Amount = id.Amount
                                                                    }).ToList();
                        foreach (InvoiceDetail item in invoiceJobTicketMappings)
                        {

                            ViewJobTicketDetail viewJobTicketDetail = (from jt in db.JobTicket
                                                                       join sup in db.Employee on jt.SupervisorId equals sup.ID
                                                                       join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                                                       join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                                                       join bl in db.BranchLocation on jt.BranchLocationId equals bl.BranchId
                                                                       join usr in db.Users on jt.CreatedBy equals usr.ID
                                                                       join a in db.JobClassType on jt.JobClassTypeId equals a.JobClassTypeId into aa
                                                                       from jtc in aa.DefaultIfEmpty()
                                                                       join b in db.FieldTicketBilingType on jt.BillingTypeId equals b.BilingTypeId into bb
                                                                       from blt in bb.DefaultIfEmpty()
                                                                       where jt.JobTicketId == item.JobTicketId
                                                                       select new ViewJobTicketDetail()
                                                                       {
                                                                           JobTicketId = jt.JobTicketId,
                                                                           JobTicketNo = jt.JobTicketNo,
                                                                           CreatedDate = jt.CreatedDate,
                                                                           UpdatedDate = jt.UpdatedDate,
                                                                           JobDate = jt.JobDate,
                                                                           ClassName = jtc.JobClassTypeName,
                                                                           Description = jt.Description,
                                                                           AFENumber = jt.AFENumber,
                                                                           CustomerName = cst.CustomerName,
                                                                           LaborTotal = jt.EmployeeDetailTotalAmount + jt.ContractEmployeeTotalAmount,
                                                                           PerDiemRequestsTotal = jt.PerDiemRequestTotalAmount,
                                                                           EquipmentTotal = jt.EquipmentsDetailTotalAmount,
                                                                           FleetTotal = jt.FleetDetailTotalAmount,
                                                                           HaulTotal = jt.HaulDetailTotalAmount,
                                                                           MaterialTotal = jt.MaterialDetailTotalAmount,
                                                                           ServiceTotal = jt.ServiceDetailTotalAmount,
                                                                           Gen = string.Empty, //TODO: Default value not known so
                                                                           BilingType = blt.BilingTypeName,
                                                                           InvoiceTotal = jt.TotalJobTicketAmount,
                                                                           InvoiceNumber = invoiceViewModel.InvoiceNo,
                                                                           SupervisorName = sup.FirstName + ' ' + sup.LastName,
                                                                           LeaseLocationName = ll.LeaseLocationName,
                                                                           BranchLocation = bl.BranchLocationName,
                                                                           OrderedBy = usr.FirstName + ' ' + usr.LastName,
                                                                           LaborTotalTax = jt.EmployeeTotalTax + jt.ContractEmployeeTotalTax,
                                                                           FleetTotalTax = jt.FleetTotalTax,
                                                                           EquipmentTotalTax = jt.EquipmentTotalTax,
                                                                           HaulTotalTax = jt.HaulTotalTax,
                                                                           ServiceTotalTax = jt.ServiceTotalTax,
                                                                           MaterialTotalTax = jt.MaterialTotalTax,
                                                                           JobTicketTotalTax = jt.TotalJobTicketTax,
                                                                       }).FirstOrDefault();
                            if (viewJobTicketDetail != null)
                            {
                                totaltax += viewJobTicketDetail.JobTicketTotalTax;
                                List<ViewJobTicketLabour> permenantEmployees = (from jte in db.JobTicketEmployeeDetail
                                                                                join usr in db.Employee on jte.EmployeeId equals usr.ID into aa
                                                                                from emp in aa.DefaultIfEmpty()
                                                                                join d in db.EmployeeTitle on jte.EmployeeTitleId equals d.EmployeeTitleId into dd
                                                                                from title in dd.DefaultIfEmpty()
                                                                                where jte.JobTicketId == item.JobTicketId
                                                                                select new ViewJobTicketLabour
                                                                                {
                                                                                    EmployeeName = emp.FirstName + ' ' + emp.LastName,
                                                                                    EmployeeTitleName = title.EmployeeTitleName,
                                                                                    Hours = jte.Hours,
                                                                                    Rate = jte.Rate,
                                                                                    TaxAmount = jte.TaxAmount,
                                                                                    TotalAmount = jte.Amount
                                                                                }).ToList();
                                List<ViewJobTicketLabour> contractEmployees = (from jtc in db.JobTicketContractEmployee
                                                                               join usr in db.Employee on jtc.EmployeeId equals usr.ID into aa
                                                                               from emp in aa.DefaultIfEmpty()
                                                                               join d in db.EmployeeTitle on jtc.EmployeeTitleId equals d.EmployeeTitleId into dd
                                                                               from title in dd.DefaultIfEmpty()
                                                                               where jtc.JobTicketId == item.JobTicketId
                                                                               select new ViewJobTicketLabour()
                                                                               {
                                                                                   EmployeeName = emp.FirstName + ' ' + emp.LastName,
                                                                                   EmployeeTitleName = title.EmployeeTitleName,
                                                                                   Hours = jtc.Hours,
                                                                                   Rate = jtc.Rate,
                                                                                   TaxAmount = jtc.TaxAmount,
                                                                                   TotalAmount = jtc.Amount
                                                                               }).ToList();
                                viewJobTicketDetail.ViewJobTicketLabours.AddRange(permenantEmployees);
                                viewJobTicketDetail.ViewJobTicketLabours.AddRange(contractEmployees);
                                #region  Only Billable=Yes Records are Considered In Invoice
                                viewJobTicketDetail.ViewJobTicketPerDiemRequests = (from jpdr in db.JobTicketPerDiemRequestDetail
                                                                                    join emp in db.Employee on jpdr.EmployeeId equals emp.ID
                                                                                    join pdr in db.PerDiemRequest on jpdr.PerDiemRequestId equals pdr.Id
                                                                                    //where pdr.Billable == "Yes"
                                                                                    join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id
                                                                                    join uomcv in db.UOMforCustomerAndVendor on pdr.UOMId equals uomcv.Id
                                                                                    where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                    //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                                                    where jpdr.JobTicketId == item.JobTicketId
                                                                                    select new ViewJobTicketPerDiemRequest()
                                                                                    {
                                                                                        EmployeeName = emp.FirstName + ' ' + emp.LastName,
                                                                                        Date = pdr.Date.ToString("MM-dd-yyyy"),
                                                                                        PerDiemRate = pdr.PayDiemRate,
                                                                                        BillableRate = pdr.BillableRate,
                                                                                        UOMName = uomcv.UnitOfMeasureName,
                                                                                        PerDiemName = pds.Name,
                                                                                    }).ToList();
                                #endregion
                                viewJobTicketDetail.ViewJobTicketFleets = (from jtf in db.JobTicketFleetDetail
                                                                           join ic in db.ItemCode on jtf.FleetId equals ic.ItemCodeId into aa
                                                                           from icn in aa.DefaultIfEmpty()
                                                                           join uomcv in db.UOMforCustomerAndVendor on jtf.UOMforCustomerAndVendorId equals uomcv.Id
                                                                           where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                           //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                                           where jtf.JobTicketId == item.JobTicketId
                                                                           select new ViewJobTicketFleet()
                                                                           {
                                                                               Name = icn.ItemDescription,
                                                                               RateTypeName = uomcv.UnitOfMeasureName,
                                                                               Quantity = jtf.Hours,
                                                                               Rate = jtf.Rate,
                                                                               TaxAmount = jtf.TaxAmount,
                                                                               TotalAmount = jtf.Amount
                                                                           }).ToList();
                                viewJobTicketDetail.ViewJobTicketEquipments = (from jte in db.JobTicketEquipmentsDetail
                                                                               join ic in db.ItemCode on jte.EquipmentId equals ic.ItemCodeId into aa
                                                                               from icn in aa.DefaultIfEmpty()
                                                                               join uomcv in db.UOMforCustomerAndVendor on jte.UOMforCustomerAndVendorId equals uomcv.Id
                                                                               where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                               //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                                               where jte.JobTicketId == item.JobTicketId
                                                                               select new ViewJobTicketEquipment()
                                                                               {
                                                                                   Name = icn.ItemDescription,
                                                                                   Quantity = jte.Quantity,
                                                                                   RateTypeName = uomcv.UnitOfMeasureName,
                                                                                   Rate = jte.Rate,
                                                                                   TaxAmount = jte.TaxAmount,
                                                                                   TotalAmount = jte.Amount
                                                                               }).ToList();
                                viewJobTicketDetail.ViewJobTicketHauls = (from jth in db.JobTicketHaulDetail
                                                                          join ic in db.ItemCode on jth.HaulId equals ic.ItemCodeId into aa
                                                                          from icn in aa.DefaultIfEmpty()
                                                                          join uomcv in db.UOMforCustomerAndVendor on jth.UOMforCustomerAndVendorId equals uomcv.Id
                                                                          where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                          where jth.JobTicketId == item.JobTicketId
                                                                          select new ViewJobTicketHaul()
                                                                          {
                                                                              Name = icn.ItemDescription,
                                                                              Quantity = jth.Quantity,
                                                                              RateTypeName = uomcv.UnitOfMeasureName,
                                                                              Rate = jth.Rate,
                                                                              TaxAmount = jth.TaxAmount,
                                                                              TotalAmount = jth.Amount
                                                                          }).ToList();
                                viewJobTicketDetail.ViewJobTicketServicies = (from jts in db.JobTicketServiceDetail
                                                                              join ic in db.ItemCode on jts.ServiceId equals ic.ItemCodeId into aa
                                                                              from icn in aa.DefaultIfEmpty()
                                                                              join uomcv in db.UOMforCustomerAndVendor on jts.UOMforCustomerAndVendorId equals uomcv.Id
                                                                              where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                              where jts.JobTicketId == item.JobTicketId
                                                                              select new ViewJobTicketService()
                                                                              {
                                                                                  Name = icn.ItemDescription,
                                                                                  Quantity = jts.Quantity,
                                                                                  RateTypeName = uomcv.UnitOfMeasureName,
                                                                                  Rate = jts.Rate,
                                                                                  TaxAmount = jts.TaxAmount,
                                                                                  TotalAmount = jts.Amount
                                                                              }).ToList();
                                viewJobTicketDetail.ViewJobTicketMaterials = (from jtm in db.JobTicketMaterialDetail
                                                                              join ic in db.ItemCode on jtm.MaterialId equals ic.ItemCodeId into aa
                                                                              from icn in aa.DefaultIfEmpty()
                                                                              join uomcv in db.UOMforCustomerAndVendor on jtm.UOMforCustomerAndVendorId equals uomcv.Id
                                                                              where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                              where jtm.JobTicketId == item.JobTicketId
                                                                              select new ViewJobTicketMaterial()
                                                                              {
                                                                                  Name = icn.ItemDescription,
                                                                                  Quantity = jtm.Quantity,
                                                                                  RateTypeName = uomcv.UnitOfMeasureName,
                                                                                  Rate = jtm.Rate,
                                                                                  TaxAmount = jtm.TaxAmount,
                                                                                  TotalAmount = jtm.Amount
                                                                              }).ToList();
                                invoiceViewModel.ViewJobTicketDetails.Add(viewJobTicketDetail);
                            }

                        }
                        invoiceViewModel.TotalTax = totaltax;
                    }
                }
                response.Data = invoiceViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"InvoiceRepo View Invoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"View Invoice failed!";
            }
            return response;
        }
    }
}
