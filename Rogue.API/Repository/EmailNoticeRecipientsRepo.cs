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
    public interface IEmailNoticeRecipientsRepo
    {
        /// <summary>
        /// Get all email notice recipients like AFEreview,Databasebackup,ExcessiveHours,FieldTicketReview  etc..
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmailNoticeRecipients();

        /// <summary>
        /// Update email notice recipients in database.
        /// </summary>
        /// <param name="request"><see cref="EmailNoticeRecipientsViewModel"/>The EmailNoticeRecipients model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UpdateEmailNoticeRecipients(EmailNoticeRecipientsViewModel request);

        /// <summary>
        /// Get all email notice recipients like Id,Emails,DisplayName,Action.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmailNoticeRecipientsList();
    }
    public class EmailNoticeRecipientsRepo : IEmailNoticeRecipientsRepo
    {
        private readonly ILogger<EmailNoticeRecipientsRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public EmailNoticeRecipientsRepo(ILogger<EmailNoticeRecipientsRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }
        public ApiResponseModel GetEmailNoticeRecipients()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var emailNoticeRecipientsList = db.EmailNoticeRecipients.ToList();

                var affreview = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "AFEreview").Emails;
                var databasebackup = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "Databasebackup").Emails;
                var excessiveHours = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ExcessiveHours").Emails;
                var fieldTicketReview = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "FieldTicketReview").Emails;
                var poArchived = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "POArchived").Emails;
                var poRequestReview = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "PORequestReview").Emails;
                var poUnbilled = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "POUnbilled").Emails;
                var manageVendors = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ManageVendors").Emails;
                var expenseManagement = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ExpenseManagement").Emails;
                var leaseLocation = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "LeaseLocation").Emails;
                var pOTransferRequests = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "POTransferRequests").Emails;
                var itemCodes = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ItemCodes").Emails;
                var batchBills = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "BatchBills").Emails;
                var pOBills = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "POBills").Emails;
                var timeOffList = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "TimeOffRequest").Emails;
                var clockInClockOut = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ClockInClockOut").Emails;
                var perDiemSetting = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "PerDiemSetting").Emails;
                var perDiemRequest = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "PerDiemRequest").Emails;
                var mileageSetting = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "MileageSetting").Emails;
                var mileageRequest = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "MileageRequest").Emails;
                var userManagement = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "DriverManagement").Emails;
                var unitofMeasure = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "UnitofMeasure").Emails;
                var projectsQuotes = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ProjectsQuotes").Emails;
                var changeOrders = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ChangeOrders").Emails;
                var projectsQuotesCustomer = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ProjectsQuotesCustomer").Emails;
                var changeOrdersCustomer = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ChangeOrdersCustomer").Emails;

                EmailNoticeRecipientsViewModel emailNoticeRecipientsViewModel = new EmailNoticeRecipientsViewModel()
                {
                    AFEreview = affreview,
                    Databasebackup = databasebackup,
                    ExcessiveHours = excessiveHours,
                    FieldTicketReview = fieldTicketReview,
                    POArchived = poArchived,
                    PORequestReview = poRequestReview,
                    POUnbilled = poUnbilled,

                    ManageVendors = manageVendors,
                    ExpenseManagement = expenseManagement,
                    LeaseLocation = leaseLocation,
                    POTransferRequests = pOTransferRequests,
                    ItemCodes = itemCodes,
                    BatchBills = batchBills,
                    POBills = pOBills,
                    TimeOffRequest = timeOffList,
                    ClockInClockOut = clockInClockOut,
                    PerDiemSetting = perDiemSetting,
                    PerDiemRequest = perDiemRequest,
                    MileageSetting = mileageSetting,
                    MileageRequest = mileageRequest,
                    DriverManagement = userManagement,
                    UnitofMeasure = unitofMeasure,
                    ProjectsQuotes = projectsQuotes,
                    ChangeOrders = changeOrders,
                    ProjectsQuotesCustomer = projectsQuotesCustomer,
                    ChangeOrdersCustomer = changeOrdersCustomer
                };
                if (emailNoticeRecipientsViewModel != null)
                {
                    response.Data = emailNoticeRecipientsViewModel;
                }
                else
                {
                    response.Data = new EmailNoticeRecipientsViewModel { Id = 0, Emails = null, DisplayName = null, Action = null };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmailNoticeRecipientsRepo GetEmailNoticeRecipients - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public ApiResponseModel UpdateEmailNoticeRecipients(EmailNoticeRecipientsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var emailNoticeRecipientsList = db.EmailNoticeRecipients.ToList();
                EmailNoticeRecipients emailNoticeRecipients = new EmailNoticeRecipients();
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "AFEreview");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.AFEreview;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "Databasebackup");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.Databasebackup;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ExcessiveHours");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.ExcessiveHours;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "FieldTicketReview");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.FieldTicketReview;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "POArchived");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.POArchived;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "PORequestReview");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.PORequestReview;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "POUnbilled");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.POUnbilled;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }

                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ManageVendors");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.ManageVendors;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ExpenseManagement");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.ExpenseManagement;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "LeaseLocation");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.LeaseLocation;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "POTransferRequests");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.POTransferRequests;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ItemCodes");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.ItemCodes;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "BatchBills");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.BatchBills;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "POBills");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.POBills;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "TimeOffRequest");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.TimeOffRequest;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ClockInClockOut");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.ClockInClockOut;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "PerDiemSetting");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.PerDiemSetting;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "PerDiemRequest");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.PerDiemRequest;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "MileageSetting");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.MileageSetting;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "MileageRequest");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.MileageRequest;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "DriverManagement");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.DriverManagement;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "UnitofMeasure");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.UnitofMeasure;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ProjectsQuotes");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.ProjectsQuotes;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ChangeOrders");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.ChangeOrders;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ProjectsQuotesCustomer");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.ProjectsQuotesCustomer;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                emailNoticeRecipients = emailNoticeRecipientsList.FirstOrDefault(p => p.Action == "ChangeOrdersCustomer");
                if (emailNoticeRecipients != null)
                {
                    emailNoticeRecipients.Emails = request.ChangeOrdersCustomer;
                    db.Entry(emailNoticeRecipients).State = EntityState.Modified;
                }
                db.SaveChanges();


                response.Message = $"Email Notice Recipients { CommonString.UpdatedMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmailNoticeRecipientsRepo UpdateEmailNoticeRecipients - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Email Notice Recipients {CommonString.UpdatedFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetEmailNoticeRecipientsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var emailNoticeRecipientsViewModel = (from ENR in db.EmailNoticeRecipients
                                                      select new EmailNoticeRecipientsViewModel()
                                                      {
                                                          Action = ENR.Action,
                                                          DisplayName = ENR.DisplayName,
                                                          Emails = ENR.Emails,
                                                          Id = ENR.Id
                                                      }).ToList();

                response.Data = emailNoticeRecipientsViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmailNoticeRecipientsRepo GetEmailNoticeRecipients - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

    }
}
