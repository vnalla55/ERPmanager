using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Rogue.API.Repository
{
    public interface ISchedulingHelper
    {
        /// <summary>
        /// Run cron job in background and update all pay schedule based on current date time.
        /// </summary>
        void RunCronJobs();
    }
    public class SchedulingHelper : ISchedulingHelper
    {
        private readonly ILogger<SchedulingHelper> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _commonRepo;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly IAzureEmailServiceRepo _azureEmailServiceRepo;
        private readonly IConfiguration _configuration;
        private readonly IBillDotComRepository _billDotComRepository;
        public SchedulingHelper(ILogger<SchedulingHelper> logger, RogueDbContext _db, ICommonRepo commonRepo, IQuickbookRepository quickbookRepository, IConfiguration configuration, IBillDotComRepository billDotComRepository, IAzureEmailServiceRepo azureEmailServiceRepo)
        {
            _logger = logger;
            db = _db;
            _commonRepo = commonRepo;
            _quickbookRepository = quickbookRepository;
            _configuration = configuration;
            _billDotComRepository = billDotComRepository;
            _azureEmailServiceRepo = azureEmailServiceRepo;
        }

        public void RunCronJobs()
        {
            try
            {
                RecurringJob.AddOrUpdate<SchedulingHelper>("UpdateAllPaySchedule", i => i.UpdateAllPaySchedule(), Cron.Hourly());
                RecurringJob.RemoveIfExists("RefreshQBApiToken");
                RecurringJob.AddOrUpdate<SchedulingHelper>("RefreshQBApiToken", i => i.RefreshQBApiToken(), Cron.Hourly());
                // Add aggressive cleanup every 5 minutes to fight other competing processes
                //RecurringJob.AddOrUpdate<SchedulingHelper>("CleanupNon2025OpenInvoiceData", i => i.CleanupNon2025OpenInvoiceData(), "*/2 * * * *");
                //var cronExpression = db.Setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureEmailSyncCronExpression")?.Value;
                //RecurringJob.RemoveIfExists("SoloManagerAzureEmailSync");
                //RecurringJob.AddOrUpdate<SchedulingHelper>("SoloManagerAzureEmailSync", i => i.SoloManagerAzureEmailSync(), !string.IsNullOrWhiteSpace(cronExpression) ? cronExpression : "* * * * *");

                //RecurringJob.RemoveIfExists("SoloManagerAzureCustomerInvoiceSync");
                //RecurringJob.AddOrUpdate<SchedulingHelper>("SoloManagerAzureCustomerInvoiceSync", i => i.SoloManagerAzureCustomerInvoiceSync(), !string.IsNullOrWhiteSpace(cronExpression) ? cronExpression : "* * * * *");


                //RecurringJob.RemoveIfExists("UpdateJobTicketInvoiceWithOpenInvoiceLive");
                //RecurringJob.AddOrUpdate<SchedulingHelper>("UpdateJobTicketInvoiceWithOpenInvoiceLive", i => i.UpdateJobTicketInvoiceWithOpenInvoiceLive(), "*/15 * * * *");
                //bool IsSyncQuickBookWebHookEnable = false;
                //IsSyncQuickBookWebHookEnable = !string.IsNullOrEmpty(_configuration.GetSection("SyncQuickBookWebHookEnable").Value) ?
                //bool.Parse(_configuration.GetSection("SyncQuickBookWebHookEnable").Value) : false;
                bool IsSyncQuickBookWebHookEnable = false;
                string IsSyncWithQuickbook = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncQuickBookWebHookEnable")?.Value;
                IsSyncQuickBookWebHookEnable = !string.IsNullOrEmpty(IsSyncWithQuickbook) ?
                                        bool.Parse(IsSyncWithQuickbook) : false;
                if (IsSyncQuickBookWebHookEnable)
                {
                    RecurringJob.RemoveIfExists("QuickBookWebHookSync");
                    RecurringJob.AddOrUpdate<SchedulingHelper>("QuickBookWebHookSync", i => i.QuickBookWebHookSync(), "* * * * *");
                }

                #region QuickBook
                bool IsSyncQuickBookPeriodicallyEnable = false;
                IsSyncQuickBookPeriodicallyEnable = !string.IsNullOrEmpty(_configuration.GetSection("SyncQuickBookPeriodicallyEnable").Value) ?
                bool.Parse(_configuration.GetSection("SyncQuickBookPeriodicallyEnable").Value) : false;
                if (IsSyncQuickBookPeriodicallyEnable)
                {
                    RecurringJob.RemoveIfExists("InsertPeriodicallyCustomer");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyItemCode");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyInvoices");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyInvoicesPayment");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyExpenses");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyItemClass");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyPaymentMathods");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyGLCodes");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyDepartment");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyInvoiceAttachment");

                    RecurringJob.AddOrUpdate<SchedulingHelper>("DoPeriodicallySyncQuickBook", i => i.DoPeriodicallySyncQuickBook(), "*/15 * * * *");
                }
                else
                {
                    RecurringJob.RemoveIfExists("DoPeriodicallySyncQuickBook");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyCustomer");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyItemCode");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyInvoices");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyInvoicesPayment");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyExpenses");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyItemClass");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyPaymentMathods");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyGLCodes");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyDepartment");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyInvoiceAttachment");
                }
                #endregion

                #region Bill.Com

                bool IsSyncBillDotComPeriodicallyEnable = false;
                IsSyncBillDotComPeriodicallyEnable = !string.IsNullOrEmpty(_configuration.GetSection("SyncBillDotComPeriodicallyEnable").Value) ?
                bool.Parse(_configuration.GetSection("SyncBillDotComPeriodicallyEnable").Value) : false;
                if (IsSyncBillDotComPeriodicallyEnable)
                {
                    RecurringJob.RemoveIfExists("SyncPeriodicBillDotComBillPay");
                    RecurringJob.RemoveIfExists("SyncPeriodicBillDotComBillAttachements");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyVendors");
                    RecurringJob.RemoveIfExists("UpdatePeriodicallyVendors");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyBills");
                    RecurringJob.RemoveIfExists("UpdatePeriodicallyBills");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillComChartOfAccountsAdd");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillComChartOfAccountsUpdate");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillDotComAccountingClassAdd");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillDotComAccountingClassUpdate");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillDotComLocationsClassAdd");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillDotComLocationsUpdate");
                    RecurringJob.AddOrUpdate<SchedulingHelper>("DoPeriodicallySyncBillDotCom", i => i.DoPeriodicallySyncBillDotCom(), "*/15 * * * *");

                }
                else
                {
                    RecurringJob.RemoveIfExists("DoPeriodicallySyncBillDotCom");
                    RecurringJob.RemoveIfExists("SyncPeriodicBillDotComBillPay");
                    RecurringJob.RemoveIfExists("SyncPeriodicBillDotComBillAttachements");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyVendors");
                    RecurringJob.RemoveIfExists("UpdatePeriodicallyVendors");
                    RecurringJob.RemoveIfExists("InsertPeriodicallyBills");
                    RecurringJob.RemoveIfExists("UpdatePeriodicallyBills");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillComChartOfAccountsAdd");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillComChartOfAccountsUpdate");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillDotComAccountingClassAdd");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillDotComAccountingClassUpdate");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillDotComLocationsClassAdd");
                    RecurringJob.RemoveIfExists("PeriodicSyncBillDotComLocationsUpdate");
                }

                #endregion

                RecurringJob.AddOrUpdate<SchedulingHelper>("UpdateUplodedAttchementStatusBillDotCom", i => i.UpdateUplodedAttchementStatusBillDotCom(), "*/15 * * * *");
            }
            catch (Exception ex)
            {
                _logger.LogError($"SchedulingHelper RunCronJobs - {ex}");
            }
        }

        public void UpdateAllPaySchedule()
        {
            _commonRepo.UpdateAllPaySchedule();
        }

        public void SoloManagerAzureEmailSync()
        {
            _azureEmailServiceRepo.ReadMailAndAddProcessBill();
        }

        public void SoloManagerAzureCustomerInvoiceSync()
        {
            _azureEmailServiceRepo.UpdateInvoiceWithCustomerSign();
        }

        public void UpdateJobTicketInvoiceWithOpenInvoiceLive()
        {
            RecurringJob.RemoveIfExists("UpdateJobTicketInvoiceWithOpenInvoiceLive");
            try
            {
                db.Database.SetCommandTimeout(600);
               // db.Database.ExecuteSqlRaw("EXEC dbo.SP_UpdateJobTicketInvoiceWithOpenInvoiceLive");
            }
            catch (Exception ex)
            {
                _logger.LogError($"SchedulingHelper UpdateJobTicketInvoiceWithOpenInvoiceLive - {ex}");
            }
            finally {
                RecurringJob.AddOrUpdate<SchedulingHelper>("UpdateJobTicketInvoiceWithOpenInvoiceLive", i => i.UpdateJobTicketInvoiceWithOpenInvoiceLive(), "*/15 * * * *");
            }
        }

        public void QuickBookWebHookSync()
        {
            _logger.LogInformation("Running QuickBookWebHookSync at {time}", DateTime.UtcNow);

            try
            {
                _quickbookRepository.QuickBookWebHookSync();
                _logger.LogInformation("QuickBookWebHookSync completed successfully at {time}", DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBookWebHookSync failed: {ex}");
            }
        }

        public void RefreshQBApiToken()
        {
            _quickbookRepository.RefreshToken();
        }

        #region QuickBook
        public void DoPeriodicallySyncQuickBook()
        {
            RecurringJob.RemoveIfExists("DoPeriodicallySyncQuickBook");
            try
            {
                _quickbookRepository.SyncQuickBookGLCodePeriodically();
                _quickbookRepository.SyncQuickBookCustomerPeriodically();
                //_quickbookRepository.SyncQuickBookVendorPeriodically();
                _quickbookRepository.SyncQuickBookPaymentMethosPeriodically();
                _quickbookRepository.SyncQuickBookDepartmentPeriodically();
                _quickbookRepository.SyncQuickBookItemClassPeriodically();
                _quickbookRepository.SyncQuickBookItemPeriodically();
                _quickbookRepository.SyncQuickBookInvoicePeriodically();
                _quickbookRepository.SyncQuickBookPaymentPeriodically();
                _quickbookRepository.SyncQuickBookExpensePeriodically();
                _quickbookRepository.SyncQuickBookAttachmentPeriodically();
                _quickbookRepository.SyncQuickBookExpenseAttachmentPeriodically();
                _quickbookRepository.SyncQuickBookSalesTaxPeriodically();
            }
            catch (Exception)
            {
            }
            finally
            {
                RecurringJob.AddOrUpdate<SchedulingHelper>("DoPeriodicallySyncQuickBook", i => i.DoPeriodicallySyncQuickBook(), "*/15 * * * *");
            }
        }
        #endregion

        #region Bill.Com
        public async Task DoPeriodicallySyncBillDotCom()
        {
            RecurringJob.RemoveIfExists("DoPeriodicallySyncBillDotCom");
            try
            {
                await _billDotComRepository.PeriodicSyncBillDotComAccountingClassAdd();
                await _billDotComRepository.PeriodicSyncBillDotComAccountingClassUpdate();
                await _billDotComRepository.PeriodicSyncBillComChartOfAccountsAdd();
                await _billDotComRepository.PeriodicSyncBillComChartOfAccountsUpdate();
                await _billDotComRepository.PeriodicSyncBillDotComLocationsAdd();
                await _billDotComRepository.PeriodicSyncBillDotComLocationsUpdate();
                await _billDotComRepository.PeriodicSyncBillDotComPaymentTermsAdd();
                await _billDotComRepository.PeriodicSyncBillDotComPaymentTermsUpdate();
                await _billDotComRepository.PeriodicSyncBillDotComUsersAdd();
                await _billDotComRepository.PeriodicSyncBillDotComUsersUpdate();
                await _billDotComRepository.SyncPeriodicBillDotComCustomers();
                await _billDotComRepository.InsertPeriodicallyVendors();
                await _billDotComRepository.UpdatePeriodicallyVendors();
                await _billDotComRepository.InsertPeriodicallyBills();
                await _billDotComRepository.UpdatePeriodicallyBills();
                await _billDotComRepository.SyncPeriodicBillDotComBillPay();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository DoPeriodicallySyncBillDotCom : {ex}");
            }
            finally
            {
                RecurringJob.AddOrUpdate<SchedulingHelper>("DoPeriodicallySyncBillDotCom", i => i.DoPeriodicallySyncBillDotCom(), "*/15 * * * *");
            }
        }

        #endregion


        public void InsertPeriodicallyInvoices()
        {
            _quickbookRepository.SyncQuickBookInvoicePeriodically();
        }

        public void InsertPeriodicallyInvoicesPayment()
        {
            _quickbookRepository.SyncQuickBookPaymentPeriodically();
        }

        public void InsertPeriodicallyCustomer()
        {
            _quickbookRepository.SyncQuickBookCustomerPeriodically();
        }

        public void InsertPeriodicallyItemCode()
        {
            _quickbookRepository.SyncQuickBookItemPeriodically();
        }

        public void InsertPeriodicallyExpenses()
        {
            _quickbookRepository.SyncQuickBookExpensePeriodically();
        }

        public void InsertPeriodicallyItemClass()
        {
            _quickbookRepository.SyncQuickBookItemClassPeriodically();
        }

        public void InsertPeriodicallyPaymentMathods()
        {
            _quickbookRepository.SyncQuickBookPaymentMethosPeriodically();
        }

        public void InsertPeriodicallyGLCodes()
        {
            _quickbookRepository.SyncQuickBookGLCodePeriodically();
        }

        public void InsertPeriodicallyDepartment()
        {
            _quickbookRepository.SyncQuickBookDepartmentPeriodically();
        }

        public void InsertPeriodicallyInvoiceAttachment()
        {
            _quickbookRepository.SyncQuickBookAttachmentPeriodically();
        }

        public void InsertPeriodicallyExpenseAttachment()
        {
            _quickbookRepository.SyncQuickBookExpenseAttachmentPeriodically();
        }

        public async Task UpdateUplodedAttchementStatusBillDotCom()
        {
            RecurringJob.RemoveIfExists("UpdateUplodedAttchementStatusBillDotCom");
            try
            {
                await _billDotComRepository.UpdateUplodedAttchementStatus();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository UpdateUplodedAttchementStatusBillDotCom : {ex}");
            }
            finally
            {
                RecurringJob.AddOrUpdate<SchedulingHelper>("UpdateUplodedAttchementStatusBillDotCom", i => i.UpdateUplodedAttchementStatusBillDotCom(), "*/15 * * * *");
            }
        }

        public void CleanupNon2025OpenInvoiceData()
        {
            try
            {
                _logger.LogInformation("Starting CleanupNon2025OpenInvoiceData at {time}", DateTime.UtcNow);

                db.Database.SetCommandTimeout(300);

                // Aggressively clear any non-2025 dates in OpenInvoice fields
                var clearedCount = db.Database.ExecuteSqlRaw(@"
            UPDATE SoloManager_Staging.dbo.JobTicketInvoice
            SET 
                EnteredInOI = CASE WHEN YEAR(EnteredInOI) = 2025 THEN EnteredInOI ELSE NULL END,
                ApprovedInOI = CASE WHEN YEAR(ApprovedInOI) = 2025 THEN ApprovedInOI ELSE NULL END,
                EnteredInOT = CASE WHEN YEAR(EnteredInOT) = 2025 THEN EnteredInOT ELSE NULL END,
                ApprovedInOT = CASE WHEN YEAR(ApprovedInOT) = 2025 THEN ApprovedInOT ELSE NULL END
            WHERE (
                (EnteredInOI IS NOT NULL AND YEAR(EnteredInOI) != 2025) OR
                (ApprovedInOI IS NOT NULL AND YEAR(ApprovedInOI) != 2025) OR
                (EnteredInOT IS NOT NULL AND YEAR(EnteredInOT) != 2025) OR
                (ApprovedInOT IS NOT NULL AND YEAR(ApprovedInOT) != 2025)
            )");

                _logger.LogInformation("CleanupNon2025OpenInvoiceData cleared non-2025 dates at {time}", DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError($"CleanupNon2025OpenInvoiceData error: {ex}");
            }
        }

        #region Periodic Sync BillCom
        public void SyncPeriodicBillDotComBillPay()
        {
            _billDotComRepository.SyncPeriodicBillDotComBillPay();
        }

        public void InsertPeriodicallyBills()
        {
            _billDotComRepository.InsertPeriodicallyBills();
        }

        public void UpdatePeriodicallyBills()
        {
            _billDotComRepository.UpdatePeriodicallyBills();
        }

        #endregion

        #region RP - Periodic Sync BillCom ChartOfAccounts [GLCode], AccountingClass [Item Class],Locations [Branch Location]

        public void PeriodicSyncBillComChartOfAccountsAdd()
        {
            _billDotComRepository.PeriodicSyncBillComChartOfAccountsAdd();
        }

        public void PeriodicSyncBillComChartOfAccountsUpdate()
        {
            _billDotComRepository.PeriodicSyncBillComChartOfAccountsUpdate();
        }

        public void PeriodicSyncBillDotComAccountingClassAdd()
        {
            _billDotComRepository.PeriodicSyncBillDotComAccountingClassAdd();
        }

        public void PeriodicSyncBillDotComAccountingClassUpdate()
        {
            _billDotComRepository.PeriodicSyncBillDotComAccountingClassUpdate();
        }

        public void PeriodicSyncBillDotComLocationsClassAdd()
        {
            _billDotComRepository.PeriodicSyncBillDotComLocationsAdd();
        }

        public void PeriodicSyncBillDotComLocationsUpdate()
        {
            _billDotComRepository.PeriodicSyncBillDotComLocationsUpdate();
        }

        #endregion
    }
}
