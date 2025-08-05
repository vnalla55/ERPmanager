using Intuit.Ipp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace Rogue.API.Repository
{
    public interface IBillDotComRepository
    {

        ApiResponseModel GetWriteToBillComSetting();

        ApiResponseModel SaveSetting(SoloToBillDotComEnableViewModel model);

        Task<ApiResponseModel> LoginToBillDotComV2();

        Task<ApiResponseModel> LoginToBillDotComV3();

        Task<ApiResponseModel> SyncBillDotComVendor(Guid currentUserId, string changesMadeBy);
        Task<ApiResponseModel> PeriodicSyncBillDotComUsersAdd();
        Task<ApiResponseModel> PeriodicSyncBillDotComUsersUpdate();

        Task<ApiResponseModel> SyncBillDotComPaymentTerms(Guid currentUserId, string changesMadeBy);
        Task<ApiResponseModel> PeriodicSyncBillDotComPaymentTermsAdd();
        Task<ApiResponseModel> PeriodicSyncBillDotComPaymentTermsUpdate();

        Task<ApiResponseModel> SyncBillDotComLocations(Guid currentUserId, string changesMadeBy);
        Task<ApiResponseModel> PeriodicSyncBillDotComLocationsAdd();
        Task<ApiResponseModel> PeriodicSyncBillDotComLocationsUpdate();

        Task<ApiResponseModel> SyncBillDotComChartOfAccounts(Guid currentUserId, string changesMadeBy);
        Task<ApiResponseModel> PeriodicSyncBillComChartOfAccountsAdd();
        Task<ApiResponseModel> PeriodicSyncBillComChartOfAccountsUpdate();


        Task<ApiResponseModel> SyncBillDotComBills(Guid currentUserId, string changesMadeBy);

        Task<ApiResponseModel> SyncBillDotComBillPay(Guid currentUserId, string changesMadeBy);
        Task<ApiResponseModel> SyncPeriodicBillDotComBillPay();

        Task<ApiResponseModel> SyncBillDotComBillAttachements(Guid currentUserId, string changesMadeBy);

        Task<ApiResponseModel> SyncBillDotComBillNotes(Guid currentUserId, string changesMadeBy);

        Task<ApiResponseModel> SyncBillDotComAccountingClass(Guid currentUserId, string changesMadeBy);
        Task<ApiResponseModel> PeriodicSyncBillDotComAccountingClassAdd();
        Task<ApiResponseModel> PeriodicSyncBillDotComAccountingClassUpdate();

        Task<ApiResponseModel> SyncBillDotComCustomers(Guid currentUserId, string changesMadeBy);
        Task<bool> SyncPeriodicBillDotComCustomers();
        Task<ApiResponseModel> SyncBillDotComBillApprovers(Guid currentUserId, string changesMadeBy);

        Task<bool> InsertPeriodicallyBills();

        Task<bool> UpdatePeriodicallyBills();

        Task<ApiResponseModel> InsertPeriodicallyVendors();
        Task<ApiResponseModel> UpdatePeriodicallyVendors();

        Task<VendorBillComV2BillRepsponse> VendorsSaveBillCom(VendorMaster model);
        Task<VendorBillComV2BillRepsponse> VendorsDeleteBillCom(string billComId);


        Task<ApiResponseModel> UpdateBillsIdsData();

        Task<ApiResponseModel> CreateOrUpdateBillSoloToBilCom(PurchaseOrderInvoices request, string billComId, Guid? invoiceId);

        Task<BillComAttachementUploadResponseV3> CreateOrUpdateAttachementSoloToBillCom(Guid invoiceId, AttachmentUploadViewModel attachmentUpload);

        Task<BillComBillAddNoteResponse> CreateOrUpdateBillNotesSoloToBilCom(AddInvoiceCommentRequestViewModel model);

        Task<BillComCustomerAddUpdateResponse> CreateOrUpdateCustomerSoloToBillCom(CustomerViewModel request, string billComId, long? customerId);

        Task<BillComCustomerDeleteResponse> DeleteCustomerSoloToBillCom(string billComId);

        System.Threading.Tasks.Task UpdateUplodedAttchementStatus();

        Task<BillComApiResponse> GLCodesSaveBillCom(EquipmentGLCode request, string billComId);
        Task<BillComApiResponse> GLCodesDeleteBillCom(string billComId);

        Task<ActgClassResponseViewModel> ItemClassesSaveBillCom(ItemClass request, string billComId);
        Task<ActgClassResponseViewModel> ItemClassesDeleteBillCom(string billComId);

        Task<LocationsBillResponseViewModel> LocationsSaveBillCom(BranchLocationViewModel model, string billComId);
        Task<LocationsBillResponseViewModel> LocationsDeleteBillCom(string billComId);
        Task<PaymentTermResponseViewModel> PaymentTermsSaveBillCom(ConfigPaymentTermViewModel model, string billComId);

        Task<BillComGetSessionAPIResponse> GetBillComApiSessionDetail(BillDotComSettingModel bcSetting, string sessionId);
        Task<VendorPaymentApiResponse> VendorPaymentBillComSave(VendorPaymentBillComViewModel model);

    }

    public class BillDotComRepository : IBillDotComRepository
    {
        private readonly ILogger<BillDotComRepository> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        public IHostEnvironment _hostingEnvironment;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public BillDotComRepository(ILogger<BillDotComRepository> logger, RogueDbContext _db, IConfiguration configuration, IHostEnvironment hostingEnvironment, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        private BillDotComSettingModel GetBillDotComSettings()
        {
            using var db = _tenantDbContextFactory.Create();
            BillDotComSettingModel billDotComSettingModel = new BillDotComSettingModel();
            var setting = db.Setting.ToList();

            billDotComSettingModel.AppEnvironment = setting.FirstOrDefault(x => x.SettingOption == "BDCEnvironment")?.Value;
            billDotComSettingModel.Username = setting.FirstOrDefault(x => x.SettingOption == "BDCUsername")?.Value;
            billDotComSettingModel.Password = setting.FirstOrDefault(x => x.SettingOption == "BDCPassword")?.Value;
            billDotComSettingModel.OrganizationId = setting.FirstOrDefault(x => x.SettingOption == "BDCOrganizationId")?.Value;
            billDotComSettingModel.DeveloperKey = setting.FirstOrDefault(x => x.SettingOption == "BDCDeveloperKey")?.Value;
            billDotComSettingModel.BaseApiUrlSandBox = setting.FirstOrDefault(x => x.SettingOption == "BDCBaseUrlSandbox")?.Value;
            billDotComSettingModel.BaseApiUrlProduction = setting.FirstOrDefault(x => x.SettingOption == "BDCBaseUrlProduction")?.Value;
            billDotComSettingModel.BaseApiUrlSandBoxV3 = setting.FirstOrDefault(x => x.SettingOption == "BDCBaseUrlSandboxV3")?.Value;
            billDotComSettingModel.BaseApiUrlProductionV3 = setting.FirstOrDefault(x => x.SettingOption == "BDCBaseUrlProductionV3")?.Value;
            billDotComSettingModel.SessionId = setting.FirstOrDefault(x => x.SettingOption == "BDCSessionId")?.Value;
            return billDotComSettingModel;

        }


        #region Get Sync Setting
        public ApiResponseModel GetWriteToBillComSetting()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel apiResponse = new ApiResponseModel();
            try
            {
                SoloToBillDotComEnableViewModel settingEnableModel = new SoloToBillDotComEnableViewModel();
                var setting = db.Setting.ToList();
                settingEnableModel.SoloToBDCBillEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCBill")?.Value);
                settingEnableModel.SoloToBDCBillAttachementsEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCBillAttachements")?.Value);
                settingEnableModel.SoloToBDCPaymentTermsEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCPaymentTerms")?.Value);
                settingEnableModel.SoloToBDCLocationEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCLocation")?.Value);
                settingEnableModel.SoloToBDCItemClassEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCItemClass")?.Value);
                settingEnableModel.SoloToBDCGlCodeEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCGlCode")?.Value);
                settingEnableModel.SoloToBDCBillNotesEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCBillNotes")?.Value);
                settingEnableModel.SoloToBDCCustomerEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCCustomer")?.Value);
                settingEnableModel.SoloToBDVendorEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToVendors")?.Value);
                settingEnableModel.SyncVendorPaymentBillEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncVendorPaymentBill")?.Value);
                apiResponse.Data = settingEnableModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository GetWriteToBillComSetting - {ex}");
            }
            return apiResponse;
        }
        #endregion

        public ApiResponseModel SaveSetting(SoloToBillDotComEnableViewModel model)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel apiResponse = new ApiResponseModel();
            try
            {
                SoloToBillDotComEnableViewModel quickBookSetttingModel = new SoloToBillDotComEnableViewModel();
                var settings = db.Setting.ToList();
                if (settings.Any())
                {
                    settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToBDCBill").Value = Convert.ToString(model.SoloToBDCBillEnable);
                    settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToBDCBillAttachements").Value = Convert.ToString(model.SoloToBDCBillAttachementsEnable);
                    settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToBDCPaymentTerms").Value = Convert.ToString(model.SoloToBDCPaymentTermsEnable);
                    settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToBDCLocation").Value = Convert.ToString(model.SoloToBDCLocationEnable);
                    settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToBDCItemClass").Value = Convert.ToString(model.SoloToBDCItemClassEnable);
                    settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToBDCGlCode").Value = Convert.ToString(model.SoloToBDCGlCodeEnable);
                    settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToBDCBillNotes").Value = Convert.ToString(model.SoloToBDCBillNotesEnable);
                    settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToBDCCustomer").Value = Convert.ToString(model.SoloToBDCCustomerEnable);
                    settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToVendors").Value = Convert.ToString(model.SoloToBDVendorEnable);
                    settings.FirstOrDefault(p => p.SettingOption == "SyncVendorPaymentBill").Value = Convert.ToString(model.SyncVendorPaymentBillEnable);
                    db.SaveChanges();
                    apiResponse.Message = "Setting save successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SaveSetting - {ex}");
                apiResponse.Message = "Setting save failed.";
            }
            return apiResponse;
        }

        public async Task<ApiResponseModel> LoginToBillDotComV2()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var billDotComSetting = GetBillDotComSettings();
                using (HttpClient client = new HttpClient())
                {
                    // Setting headers
                    client.DefaultRequestHeaders.Add("accept", "application/json");

                    var payload = new Dictionary<string, string>
                    {
                       { "userName", billDotComSetting.Username },
                       { "password", billDotComSetting.Password },
                       { "orgId", billDotComSetting.OrganizationId },
                       { "devKey", billDotComSetting.DeveloperKey }
                    };

                    var content = new FormUrlEncodedContent(payload);

                    //for v3
                    var url = billDotComSetting.AppEnvironment == "Sandbox" ? billDotComSetting.BaseApiUrlSandBox + "Login.json" : billDotComSetting.BaseApiUrlProduction + "Login.json";

                    // Sending POST request
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    // Handling response
                    if (response.IsSuccessStatusCode)
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        //var resdata = JsonConvert.DeserializeObject<BillDotComLoginResponse>(responseBody.ToString());
                        var resdata = JsonConvert.DeserializeObject<BillDotComLoginResponseV2>(responseBody.ToString());
                        var sessionIdv2 = await db.Setting.FirstOrDefaultAsync(x => x.SettingOption == "BDCSessionId");
                        if (sessionIdv2 != null)
                        {
                            sessionIdv2.Value = resdata.response_data.sessionId;
                            await db.SaveChangesAsync();
                        }
                        res.Data = resdata;
                        res.Message = CommonString.Success;
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                        res.Code = (int)HttpStatusCode.InternalServerError;
                        res.Data = "Error occurred in bill.com api calling.";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository LoginToBillDotCom - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        public async Task<ApiResponseModel> LoginToBillDotComV3()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var billDotComSetting = GetBillDotComSettings();
                using (HttpClient client = new HttpClient())
                {
                    // Setting headers
                    client.DefaultRequestHeaders.Add("accept", "application/json");

                    var payload = new
                    {
                        username = billDotComSetting.Username,
                        password = billDotComSetting.Password,
                        organizationId = billDotComSetting.OrganizationId,
                        devKey = billDotComSetting.DeveloperKey
                    };
                    // Convert payload to JSON
                    string jsonPayload = System.Text.Json.JsonSerializer.Serialize(payload);
                    // Create the request content
                    var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");


                    var url = billDotComSetting.AppEnvironment == "Sandbox" ? billDotComSetting.BaseApiUrlSandBoxV3 + "/v3/login" : billDotComSetting.BaseApiUrlProductionV3 + "/v3/login";

                    // Sending POST request
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    // Handling response
                    if (response.IsSuccessStatusCode)
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        var resdata = JsonConvert.DeserializeObject<BillDotComLoginResponse>(responseBody.ToString());
                        //var sessionIdv3 = await db.Setting.FirstOrDefaultAsync(x => x.SettingOption == "BDCSessionIdV3");
                        var sessionIdv3 = await db.Setting.FirstOrDefaultAsync(x => x.SettingOption == "BDCSessionId");
                        if (sessionIdv3 != null)
                        {
                            sessionIdv3.Value = resdata.sessionId;
                            await db.SaveChangesAsync();
                        }
                        res.Data = resdata;
                        res.Message = CommonString.Success;
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                        _logger.LogError($"BillDotComRepository LoginToBillDotCom - {errorContent.ToString()}");

                        res.Code = (int)HttpStatusCode.InternalServerError;
                        res.Data = "Error occurred in bill.com api calling.";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository LoginToBillDotCom - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        #region Sync Bill Dot Com Vendor  - V3
        public async Task<ApiResponseModel> SyncBillDotComVendor(Guid currentUserId, string changesMadeBy)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    if (string.IsNullOrEmpty(bcSetting.SessionId))
                    {
                        await LoginToBillDotComV3();
                        bcSetting = GetBillDotComSettings();
                    }

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100;
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";

                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}/v3/vendors?sort=createdTime:desc&max={maxRecord}"
                                    : $"{bcSetting.BaseApiUrlProduction}/v3/vendors?sort=createdTime:desc&max={maxRecord}";
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}/v3/vendors?page={nextPageValue}&max={maxRecord}"
                                        : $"{bcSetting.BaseApiUrlProduction}/v3/vendors?page={nextPageValue}&max={maxRecord}";
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            client.DefaultRequestHeaders.Clear(); // Clear headers to ensure no conflicts

                            // Setting headers
                            client.DefaultRequestHeaders.Add("sessionId", bcSetting.SessionId);
                            client.DefaultRequestHeaders.Add("devKey", bcSetting.DeveloperKey);

                            //Sending POST request
                            HttpResponseMessage response = await client.GetAsync(url);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallvendor = JsonConvert.DeserializeObject<VendorListBillDotComResponse>(responseBody.ToString());
                                if (respaginatedallvendor != null && respaginatedallvendor.results.Any())
                                {
                                    nextPageValue = respaginatedallvendor.nextPage;
                                    SaveBulkVendorData(respaginatedallvendor, currentUserId, changesMadeBy);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                res.Code = (int)HttpStatusCode.InternalServerError;
                                res.Message = "Error occurred in bill.com api calling.";
                                hasMoreRecords = false;
                            }
                        }
                        res.Message = $"Vendor Sync from Bill.com {CommonString.Success}";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComVendor - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void SaveBulkVendorData(VendorListBillDotComResponse vendorList, Guid currentUserId, string changesMadeBy)
        {
            //using (var transaction = db.Database.BeginTransaction())
            //{
            try
            {
                using var db = _tenantDbContextFactory.Create();
                foreach (var vendor in vendorList.results)
                {
                    try
                    {
                        #region vendor bill com - insert commented 
                        //var vendorBillCom = new VendorBillCom
                        //{
                        //    id = Guid.NewGuid(),
                        //    billcomVendorId = vendor.id,
                        //    archived = vendor.archived,
                        //    name = vendor.name,
                        //    accountType = vendor.accountType,
                        //    email = vendor.email,
                        //    phone = vendor.phone,

                        //    line1 = vendor.address.line1,
                        //    city = vendor.address.city,
                        //    stateOrProvince = vendor.address.stateOrProvince,
                        //    zipOrPostalCode = vendor.address.zipOrPostalCode,
                        //    country = vendor.address.country,

                        //    taxId = vendor.additionalInfo.taxId,
                        //    track1099 = vendor.additionalInfo.track1099,
                        //    combinePayments = vendor.additionalInfo.combinePayments,
                        //    paymentTermId = vendor.additionalInfo.paymentTermId,

                        //    autoPayEnabled = vendor.autoPay.enabled,
                        //    autoPayBankAccountId = vendor.autoPay.bankAccountId,
                        //    autoPayCreatedBy = vendor.autoPay.createdBy,
                        //    autoPayMaxAmount = vendor.autoPay.maxAmount,
                        //    autoPayDaysBeforeDueDate = vendor.autoPay.daysBeforeDueDate,

                        //    balanceAmount = vendor.balance.amount,
                        //    balancelastUpdatedDate = vendor.balance.lastUpdatedDate,

                        //    payeeName=vendor.paymentInformation.payeeName,
                        //    payeeEmail = vendor.paymentInformation.email,
                        //    lastPaymentDate=vendor.paymentInformation.lastPaymentDate,
                        //    payByType=vendor.paymentInformation.payByType,
                        //    payBySubType=vendor.paymentInformation.payBySubType,
                        //    paymentinfovirtualcardstatus=vendor.paymentInformation.virtualCard.status,

                        //    billCurrency = vendor.billCurrency,
                        //    createdTime = vendor.createdTime,
                        //    updatedTime=vendor.updatedTime,
                        //    networkStatus=vendor.networkStatus
                        //};

                        //db.VendorBillCom.Add(vendorBillCom); 
                        #endregion

                        var IsExist = db.VendorMaster.Any(p => !string.IsNullOrEmpty(p.VendorName) && p.VendorName.ToLower() == vendor.name.ToLower());
                        if (!IsExist)
                        {
                            var vendorBillCom = new VendorMaster
                            {
                                BillcomVendorId = vendor.id,
                                Archived = vendor.archived,
                                VendorName = vendor.name,
                                AccountType = vendor.accountType,
                                Email = vendor.email,
                                Phone1 = vendor.phone,

                                BillingAddress = vendor.address.line1,
                                BillComCity = vendor.address.city,
                                BillingAddressCityId = !string.IsNullOrEmpty(vendor.address.city) ? GetCityIdByName(vendor.address.city) : null,
                                BillComStateOrProvince = vendor.address.stateOrProvince,
                                BillingAddressStateId = !string.IsNullOrEmpty(vendor.address.stateOrProvince) ? GetStateIdByName(vendor.address.stateOrProvince) : null,
                                BillingAddressZipCode = vendor.address.zipOrPostalCode,
                                BillComCountry = vendor.address.country,

                                TaxId = vendor.additionalInfo.taxId,
                                Track1099 = vendor.additionalInfo.track1099,
                                CombinePayments = vendor.additionalInfo.combinePayments,
                                BillComPaymentTermId = vendor.additionalInfo.paymentTermId,

                                AutopayEnabled = vendor.autoPay.enabled,
                                AutoPayBankAccountId = vendor.autoPay.bankAccountId,
                                AutoPayCreatedBy = vendor.autoPay.createdBy,
                                AutoPayMaxAmount = vendor.autoPay.maxAmount,
                                AutoPayDaysBeforeDueDate = vendor.autoPay.daysBeforeDueDate,

                                TotalBalance = vendor.balance.amount,
                                BalanceLastUpdatedDate = vendor.balance.lastUpdatedDate,

                                PayeeName = vendor.paymentInformation.payeeName,
                                PayeeEmail = vendor.paymentInformation.email,
                                LastPaymentDate = vendor.paymentInformation.lastPaymentDate,
                                BillComPayByType = vendor.paymentInformation.payByType,
                                PaymentTypeId = !string.IsNullOrEmpty(vendor.paymentInformation.payByType) ? GetPaymentMethodIdByName(vendor.paymentInformation.payByType, "Vendor", currentUserId, changesMadeBy) : null,
                                //payBySubType = vendor.paymentInformation.payBySubType,
                                PaymentInfovirtualcardstatus = vendor.paymentInformation.virtualCard.status,

                                BillCurrency = vendor.billCurrency,
                                CreatedDate = vendor.createdTime.Value.ToUniversalTime(),
                                UpdatedDate = vendor.updatedTime.Value.ToUniversalTime(),
                                NetworkStatus = vendor.networkStatus,

                                CreatedBy = currentUserId,
                                VendorID = string.Empty,  //default value set
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                ApprovedBy = changesMadeBy,
                                Status = (int)StatusEnum.Active
                            };

                            db.VendorMaster.Add(vendorBillCom);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SaveBulkVendorData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }

                db.SaveChanges();

                //    transaction.Commit();
            }
            catch (Exception ex)
            {
                //transaction.Rollback();
                _logger.LogError($"BillDotComRepository SaveBulkVendorData: {ex}");
                throw;
            }
            //}
        }
        #endregion

        #region Sync Bill Dot Com Users  - V2
        public async Task<ApiResponseModel> PeriodicSyncBillDotComUsersAdd()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var lastSyncsRecordsCreatedDate = db.BillDotComUser.Where(p => !string.IsNullOrEmpty(p.BillComId)).OrderByDescending(p => p.BillComCreatedTime).Select(p => p.BillComCreatedTime).FirstOrDefault();
                    if (lastSyncsRecordsCreatedDate == null)
                    {
                        lastSyncsRecordsCreatedDate = DateTime.MinValue;
                    }
                    var fomattedCreatedDate = lastSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/User.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/User.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/User.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/User.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallusers = JsonConvert.DeserializeObject<BillComUsersListResponse>(responseBody.ToString());
                                if (respaginatedallusers != null && respaginatedallusers.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    SaveBulkUserData(respaginatedallusers);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                res.Code = (int)HttpStatusCode.InternalServerError;
                                res.Message = "Error occurred in bill.com api calling.";
                                hasMoreRecords = false;
                            }
                        }
                        res.Message = $"Payment term Sync from Bill.com {CommonString.Success}";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComUsers - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void SaveBulkUserData(BillComUsersListResponse userList)
        {
            using var db = _tenantDbContextFactory.Create();
            try
            {
                foreach (var bcuser in userList.response_data)
                {
                    try
                    {
                        var IsExist = db.BillDotComUser.Any(p => !string.IsNullOrEmpty(p.BillComEmail) && p.BillComEmail.ToLower() == bcuser.email.ToLower());
                        if (!IsExist)
                        {
                            var userBillCom = new BillDotComUser
                            {
                                BillComId = bcuser.id,
                                BillComCreatedTime = bcuser.createdTime.ToUniversalTime(),
                                BillComUpdatedTime = bcuser.updatedTime.ToUniversalTime(),
                                BillComIsActive = bcuser.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive,
                                BillComEmail = bcuser.email,
                                BillComEntity = bcuser.entity,
                                BillComFirstName = bcuser.firstName,
                                BillComLastName = bcuser.lastName,
                                BillComLoginId = bcuser.loginId,
                                BillComPartnerUserGroupType = bcuser.partnerUserGroupType,
                                BillComProfileId = bcuser.profileId,
                                BillComTimezoneId = bcuser.timezoneId
                            };
                            db.BillDotComUser.Add(userBillCom);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SaveBulkUserData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SaveBulkUserData: {ex}");
                throw;
            }
        }

        public async Task<ApiResponseModel> PeriodicSyncBillDotComUsersUpdate()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var updatedSyncsRecordsCreatedDate = db.BillDotComUser.Where(p => !string.IsNullOrEmpty(p.BillComId)).Select(p => p.BillComCreatedTime).Max();
                    if (updatedSyncsRecordsCreatedDate == null)
                    {
                        updatedSyncsRecordsCreatedDate = DateTime.MinValue;
                    }
                    var fomattedCreatedDate = updatedSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/User.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/User.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate }, new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/User.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/User.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate }, new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallusers = JsonConvert.DeserializeObject<BillComUsersListResponse>(responseBody.ToString());
                                if (respaginatedallusers != null && respaginatedallusers.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    UpdateBulkUserData(respaginatedallusers);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                res.Code = (int)HttpStatusCode.InternalServerError;
                                res.Message = "Error occurred in bill.com api calling.";
                                hasMoreRecords = false;
                            }
                        }
                        res.Message = $"Payment term Sync from Bill.com {CommonString.Success}";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComUsers - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void UpdateBulkUserData(BillComUsersListResponse userList)
        {
            try
            {
                foreach (var bcuser in userList.response_data)
                {
                    try
                    {
                        var billcomuser = db.BillDotComUser.FirstOrDefault(r => r.BillComId == bcuser.id);
                        if (billcomuser != null)
                        {
                            billcomuser.BillComEmail = bcuser.email;
                            billcomuser.BillComEntity = bcuser.entity;
                            billcomuser.BillComFirstName = bcuser.firstName;
                            billcomuser.BillComLastName = bcuser.lastName;
                            billcomuser.BillComLoginId = bcuser.loginId;
                            billcomuser.BillComPartnerUserGroupType = bcuser.partnerUserGroupType;
                            billcomuser.BillComProfileId = bcuser.profileId;
                            billcomuser.BillComTimezoneId = bcuser.timezoneId;
                            billcomuser.BillComCreatedTime = bcuser.createdTime.ToUniversalTime();
                            billcomuser.BillComUpdatedTime = bcuser.updatedTime.ToUniversalTime();
                            billcomuser.BillComIsActive = bcuser.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive;
                            db.Entry(billcomuser).State = EntityState.Modified;

                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository UpdateBulkUserData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                //transaction.Rollback();
                _logger.LogError($"BillDotComRepository UpdateBulkUserData: {ex}");
                throw;
            }
        }
        #endregion

        #region Sync Bill Dot Com Payment Terms (Payment Cycle) - V2
        public async Task<ApiResponseModel> SyncBillDotComPaymentTerms(Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/PaymentTerm.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/PaymentTerm.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "false"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/PaymentTerm.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/PaymentTerm.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "false"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallpaymentterms = JsonConvert.DeserializeObject<BillComPaymentTermListResponse>(responseBody.ToString());
                                if (respaginatedallpaymentterms != null && respaginatedallpaymentterms.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    SaveBulkPaymentTermData(respaginatedallpaymentterms, currentUserId, changesMadeBy);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                res.Code = (int)HttpStatusCode.InternalServerError;
                                res.Message = "Error occurred in bill.com api calling.";
                                hasMoreRecords = false;
                            }
                        }
                        res.Message = $"Payment term Sync from Bill.com {CommonString.Success}";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComPaymentTerms - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void SaveBulkPaymentTermData(BillComPaymentTermListResponse paymentTermList, Guid currentUserId, string changesMadeBy)
        {

            try
            {
                foreach (var paymentTermBC in paymentTermList.response_data)
                {
                    try
                    {
                        var IsExist = db.PaymentTerms.Any(p => !string.IsNullOrEmpty(p.name) && p.name.ToLower() == paymentTermBC.name.ToLower());
                        if (!IsExist)
                        {
                            PaymentTerms paymentTermBillCom = new PaymentTerms
                            {
                                billComId = paymentTermBC.id,
                                name = paymentTermBC.name,
                                netDue = paymentTermBC.netDue,
                                createdTime = paymentTermBC.createdTime.ToUniversalTime(),
                                updatedTime = paymentTermBC.updatedTime.ToUniversalTime()
                            };
                            db.PaymentTerms.Add(paymentTermBillCom);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SaveBulkPaymentTermData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }

                db.SaveChanges();

            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SaveBulkPaymentTermData: {ex}");
                throw;
            }
        }
        #endregion

        #region Periodic Sync Bill Dot Com Payment Terms - V2 Create,Update,Delete
        public async Task<ApiResponseModel> PeriodicSyncBillDotComPaymentTermsAdd()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var lastSyncsRecordsCreatedDate = db.PaymentTerms.Where(p => !string.IsNullOrEmpty(p.billComId)).OrderByDescending(p => p.createdTime).Select(p => p.createdTime).FirstOrDefault();
                    if (lastSyncsRecordsCreatedDate == null)
                    {
                        lastSyncsRecordsCreatedDate = DateTime.MinValue;
                    }

                    var fomattedCreatedDate = lastSyncsRecordsCreatedDate.Value.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/PaymentTerm.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/PaymentTerm.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/PaymentTerm.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/PaymentTerm.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallpaymentterms = JsonConvert.DeserializeObject<BillComPaymentTermListResponse>(responseBody.ToString());
                                if (respaginatedallpaymentterms != null && respaginatedallpaymentterms.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    AddBulkPaymentTermData(respaginatedallpaymentterms);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                res.Code = (int)HttpStatusCode.InternalServerError;
                                res.Message = "Error occurred in bill.com api calling.";
                                hasMoreRecords = false;
                            }
                        }
                        res.Message = $"Payment term Sync from Bill.com {CommonString.Success}";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository PeriodicSyncBillDotComPaymentTermsAdd - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void AddBulkPaymentTermData(BillComPaymentTermListResponse paymentTermList)
        {
            try
            {
                foreach (var paymentTermBC in paymentTermList.response_data)
                {
                    try
                    {
                        var IsExist = db.PaymentTerms.Any(p => !string.IsNullOrEmpty(p.name) && p.name.ToLower() == paymentTermBC.name.ToLower());
                        if (!IsExist)
                        {
                            PaymentTerms paymentTermBillCom = new PaymentTerms
                            {
                                billComId = paymentTermBC.id,
                                name = paymentTermBC.name,
                                netDue = paymentTermBC.netDue,
                                createdTime = paymentTermBC.createdTime.ToUniversalTime(),
                                updatedTime = paymentTermBC.updatedTime.ToUniversalTime()
                            };
                            db.PaymentTerms.Add(paymentTermBillCom);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository AddBulkPaymentTermData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }

                db.SaveChanges();

            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository AddBulkPaymentTermData: {ex}");
                throw;
            }
        }

        public async Task<ApiResponseModel> PeriodicSyncBillDotComPaymentTermsUpdate()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var updatedSyncsRecordsCreatedDate = db.PaymentTerms.Where(p => !string.IsNullOrEmpty(p.billComId)).Select(p => p.createdTime).Max();
                    if (updatedSyncsRecordsCreatedDate == null)
                    {
                        updatedSyncsRecordsCreatedDate = DateTime.MinValue;
                    }

                    var fomattedCreatedDate = updatedSyncsRecordsCreatedDate.Value.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/PaymentTerm.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/PaymentTerm.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate }, new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/PaymentTerm.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/PaymentTerm.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate }, new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallpaymentterms = JsonConvert.DeserializeObject<BillComPaymentTermListResponse>(responseBody.ToString());
                                if (respaginatedallpaymentterms != null && respaginatedallpaymentterms.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    UpdatePaymentTermData(respaginatedallpaymentterms);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                res.Code = (int)HttpStatusCode.InternalServerError;
                                res.Message = "Error occurred in bill.com api calling.";
                                hasMoreRecords = false;
                            }
                        }
                        res.Message = $"Payment term Sync from Bill.com {CommonString.Success}";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository PeriodicSyncBillDotComPaymentTermsUpdate - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void UpdatePaymentTermData(BillComPaymentTermListResponse locationList)
        {
            //using (var transaction = db.Database.BeginTransaction())
            //{
            try
            {
                foreach (var location in locationList.response_data)
                {
                    try
                    {
                        PaymentTerms payt = db.PaymentTerms.FirstOrDefault(p => p.billComId == location.id);
                        if (payt != null)
                        {
                            payt.name = location.name;
                            payt.netDue = location.netDue;
                            payt.createdTime = location.createdTime.ToUniversalTime();
                            payt.updatedTime = location.updatedTime.ToUniversalTime();
                            db.Entry(payt).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository AddBulkPaymentTermData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }

                //transaction.Commit();
            }
            catch (Exception ex)
            {
                //transaction.Rollback();
                _logger.LogError($"BillDotComRepository UpdatePaymentTermData: {ex.Message}");
                throw;
            }
            //}
        }

        #endregion

        #region Sync Bill Dot Com Location - V2
        public async Task<ApiResponseModel> SyncBillDotComLocations(Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        bool isErrorOccure = false;
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/Location.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/Location.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "false"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/Location.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/Location.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "false"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallllocation = JsonConvert.DeserializeObject<BillComLocationListResponse>(responseBody.ToString());
                                if (respaginatedallllocation != null && respaginatedallllocation.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    SaveBulkLocationData(respaginatedallllocation, currentUserId);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccure = true;
                                hasMoreRecords = false;
                            }
                        }

                        if (isErrorOccure)
                        {
                            res.Message = "Error occurred in bill.com api calling.";
                            res.Code = (int)HttpStatusCode.InternalServerError;
                        }
                        else
                        {
                            res.Message = $"Locations Sync from Bill.com {CommonString.Success}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComVendor - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void SaveBulkLocationData(BillComLocationListResponse locationList, Guid currentUserId)
        {
            //using (var transaction = db.Database.BeginTransaction())
            //{
            try
            {
                foreach (var location in locationList.response_data)
                {
                    try
                    {
                        BranchLocation branchLocation = db.BranchLocation.FirstOrDefault(p => p.BranchLocationName.ToLower() == location.name.ToLower());
                        if (branchLocation != null)
                        {
                            branchLocation.BillComId = location.id;
                            branchLocation.UpdatedBy = currentUserId;
                            branchLocation.UpdatedDate = location.updatedTime.ToUniversalTime();
                            db.Entry(branchLocation).State = EntityState.Modified;
                        }
                        else
                        {     // Insert new method

                            BranchLocation billComloc = new BranchLocation
                            {
                                CreatedBy = currentUserId,
                                CreatedDate = location.createdTime.ToUniversalTime(),
                                UpdatedDate = location.updatedTime.ToUniversalTime(),
                                Status = location.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive,
                                BranchLocationName = location.name,
                                BillComId = location.id
                            };
                            db.BranchLocation.Add(billComloc);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SaveBulkLocationData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.SaveChanges();

                //transaction.Commit();
            }
            catch (Exception ex)
            {
                //transaction.Rollback();
                _logger.LogError($"BillDotComRepository SaveBulkLocationData: {ex.Message}");
                throw;
            }
            //}
        }
        #endregion

        #region Periodic Sync Bill Dot Com Locations (Branch Location) - V2 Create,Update,Delete

        public async Task<ApiResponseModel> PeriodicSyncBillDotComLocationsAdd()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var isSyncEnabledSetting = db.Setting.FirstOrDefault(x => x.SettingOption == "EnableBillComLocationSync");
                if (isSyncEnabledSetting == null || !bool.TryParse(isSyncEnabledSetting.Value, out bool isSyncEnabled) || !isSyncEnabled)
                {
                    res.Code = 200;
                    res.Message = "Bill.com Location Sync is disabled via settings.";
                    return res;
                }

                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {

                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();


                    var lastSyncsRecordsCreatedDate = db.BranchLocation.Where(p => !string.IsNullOrEmpty(p.BillComId)).OrderByDescending(p => p.CreatedDate).Select(p => p.CreatedDate).FirstOrDefault();
                    if (lastSyncsRecordsCreatedDate == null)
                    {
                        lastSyncsRecordsCreatedDate = DateTime.MinValue;
                    }

                    var superadminuser = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a).FirstOrDefault();

                    var fomattedCreatedDate = lastSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/Location.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/Location.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/Location.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/Location.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallllocation = JsonConvert.DeserializeObject<BillComLocationListResponse>(responseBody.ToString());
                                if (respaginatedallllocation != null && respaginatedallllocation.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    AddBulkLocationData(respaginatedallllocation, superadminuser.ID);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccurred = true;
                                hasMoreRecords = false;
                            }
                        }
                        if (isErrorOccurred)
                        {
                            res.Code = (int)HttpStatusCode.InternalServerError;
                            res.Message = "Error occurred in bill.com api calling.";
                        }
                        else
                        {
                            res.Message = $"Location periodic sycned from Bill.com successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository PeriodicSyncBillDotComLocationsAdd - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void AddBulkLocationData(BillComLocationListResponse locationList, Guid currentUserId)
        {
            //using (var transaction = db.Database.BeginTransaction())
            //{
            try
            {
                foreach (var location in locationList.response_data)
                {
                    try
                    {
                        BranchLocation branchLocation = db.BranchLocation.FirstOrDefault(p => p.BranchLocationName.ToLower() == location.name.ToLower());
                        if (branchLocation != null)
                        {
                            branchLocation.BillComId = location.id;
                            branchLocation.UpdatedBy = currentUserId;
                            branchLocation.UpdatedDate = location.updatedTime.ToUniversalTime();
                            branchLocation.Status = location.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive;
                            db.Entry(branchLocation).State = EntityState.Modified;
                        }
                        else
                        {     // Insert new method

                            BranchLocation billComloc = new BranchLocation
                            {
                                CreatedBy = currentUserId,
                                CreatedDate = location.createdTime.ToUniversalTime(),
                                UpdatedDate = location.updatedTime.ToUniversalTime(),
                                Status = location.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive,
                                BranchLocationName = location.name,
                                BillComId = location.id
                            };
                            db.BranchLocation.Add(billComloc);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository AddBulkLocationData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.SaveChanges();

                //transaction.Commit();
            }
            catch (Exception ex)
            {
                //transaction.Rollback();
                _logger.LogError($"BillDotComRepository AddBulkLocationData: {ex.Message}");
                throw;
            }
            //}
        }

        public async Task<ApiResponseModel> PeriodicSyncBillDotComLocationsUpdate()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var isSyncEnabledSetting = db.Setting.FirstOrDefault(x => x.SettingOption == "EnableBillComLocationSync");
                if (isSyncEnabledSetting == null || !bool.TryParse(isSyncEnabledSetting.Value, out bool isSyncEnabled) || !isSyncEnabled)
                {
                    res.Code = 200;
                    res.Message = "Bill.com Location Sync is disabled via settings.";
                    return res;
                }

                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var updatedSyncsRecordsCreatedDate = db.BranchLocation.Where(p => !string.IsNullOrEmpty(p.BillComId)).Select(p => p.CreatedDate).Max();
                    if (updatedSyncsRecordsCreatedDate == null)
                    {
                        updatedSyncsRecordsCreatedDate = DateTime.MinValue;
                    }

                    var superadminuser = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a).FirstOrDefault();

                    var fomattedCreatedDate = updatedSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/Location.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/Location.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate }, new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/Location.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/Location.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate }, new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallllocation = JsonConvert.DeserializeObject<BillComLocationListResponse>(responseBody.ToString());
                                if (respaginatedallllocation != null && respaginatedallllocation.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    UpdateBulkLocationData(respaginatedallllocation, superadminuser.ID);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccurred = true;
                                hasMoreRecords = false;
                            }
                        }
                        if (isErrorOccurred)
                        {
                            res.Code = (int)HttpStatusCode.InternalServerError;
                            res.Message = "Error occurred in bill.com api calling.";
                        }
                        else
                        {
                            res.Message = $"Locations periodic sycned from Bill.com successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository PeriodicSyncBillDotComLocationsUpdate - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void UpdateBulkLocationData(BillComLocationListResponse locationList, Guid currentUserId)
        {
            //using (var transaction = db.Database.BeginTransaction())
            //{
            try
            {
                foreach (var location in locationList.response_data)
                {
                    try
                    {
                        BranchLocation branchLocation = db.BranchLocation.FirstOrDefault(p => p.BillComId == location.id);
                        if (branchLocation != null)
                        {
                            branchLocation.BranchLocationName = location.name;
                            branchLocation.UpdatedBy = currentUserId;
                            branchLocation.CreatedDate = location.createdTime.ToUniversalTime();
                            branchLocation.UpdatedDate = location.updatedTime.ToUniversalTime();
                            branchLocation.Status = location.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive;
                            db.Entry(branchLocation).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository UpdateBulkLocationData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }

                //transaction.Commit();
            }
            catch (Exception ex)
            {
                //transaction.Rollback();
                _logger.LogError($"BillDotComRepository UpdateBulkLocationData: {ex.Message}");
                throw;
            }
            //}
        }

        #endregion

        #region Sync Bill Dot Com ChartOfAccount (GL Code) - V2
        public async Task<ApiResponseModel> SyncBillDotComChartOfAccounts(Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/ChartOfAccount.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/ChartOfAccount.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/ChartOfAccount.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/ChartOfAccount.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedlist = JsonConvert.DeserializeObject<BillComChartOfAccountListResponse>(responseBody.ToString());
                                if (respaginatedlist != null && respaginatedlist.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    SaveBulkGLCodeData(respaginatedlist, currentUserId, changesMadeBy);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccurred = true;
                                hasMoreRecords = false;
                            }
                        }
                        if (isErrorOccurred)
                        {
                            res.Code = (int)HttpStatusCode.InternalServerError;
                            res.Message = "Error occurred in bill.com api calling.";
                        }
                        else
                        {
                            res.Message = $"Chart of accounts sycned from Bill.com successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComChartOfAccounts - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void SaveBulkGLCodeData(BillComChartOfAccountListResponse list, Guid currentUserId, string changesMadeBy)
        {
            //using (var transaction = db.Database.BeginTransaction())
            //{
            try
            {
                // Fetch all active GL codes in advance
                var activeGLCodes = db.EquipmentGLCode
                    .Where(p => p.Status == (int)StatusEnum.Active)
                    .Select(p => new { p.GLCode, p.GLName }) // Only select required columns
                    .ToList();

                // Use HashSet for quick lookups
                var glCodeSet = new HashSet<string>(activeGLCodes.Select(p => p.GLCode.ToLower()));
                var glNameSet = new HashSet<string>(activeGLCodes.Select(p => p.GLName.ToLower()));


                foreach (var chartOfAccount in list.response_data)
                {
                    try
                    {
                        // Convert once to lower case for consistency
                        var accountNumberLower = chartOfAccount.accountNumber != null ? chartOfAccount.accountNumber.ToLower() : string.Empty;
                        var nameLower = chartOfAccount.name.ToLower();

                        if (glCodeSet.Contains(accountNumberLower) && glNameSet.Contains(nameLower))
                        {
                            //not insert
                            var glCodeUpdate = db.EquipmentGLCode.FirstOrDefault(p => p.GLCode.ToLower() == accountNumberLower && p.GLName.ToLower() == nameLower);
                            if (glCodeUpdate != null)
                            {
                                // Update fields with new data
                                glCodeUpdate.BillComId = chartOfAccount.id;
                                glCodeUpdate.ParentBillComId = chartOfAccount.parentChartOfAccountId;
                                glCodeUpdate.ParentGLCodeId = !string.IsNullOrEmpty(chartOfAccount.parentChartOfAccountId) && chartOfAccount.parentChartOfAccountId != "00000000000000000000" ? GetGlCodeIdByBillComId(chartOfAccount.parentChartOfAccountId) : (Guid?)null;
                                db.Entry(glCodeUpdate).State = EntityState.Modified; // Mark as modified
                                db.SaveChanges();
                            }
                        }
                        else   //insert
                        {
                            //GLCodeBillCom glcodeBillCom = new GLCodeBillCom
                            //{
                            //    id = Guid.NewGuid(),
                            //    accountNumber = chartOfAccount.accountNumber,
                            //    accountType = chartOfAccount.accountType,
                            //    parentChartOfAccountId = chartOfAccount.parentChartOfAccountId,
                            //    description = chartOfAccount.description,
                            //    ca1099FormType = chartOfAccount.ca1099FormType,
                            //    ca1099Type = chartOfAccount.ca1099Type,
                            //    isActive = chartOfAccount.isActive,
                            //    billComId = chartOfAccount.id,
                            //    name = chartOfAccount.name,
                            //    createdTime = chartOfAccount.createdTime.ToUniversalTime(),
                            //    updatedTime = chartOfAccount.updatedTime.ToUniversalTime(),
                            //    mergedIntoId = chartOfAccount.mergedIntoId
                            //};
                            //newGLCodeBillComList.Add(glcodeBillCom);

                            EquipmentGLCode newGlCode = new EquipmentGLCode()
                            {
                                EquipmentGLCodeId = Guid.NewGuid(),
                                BillComId = chartOfAccount.id,
                                GLCode = chartOfAccount.accountNumber != null ? chartOfAccount.accountNumber : string.Empty,
                                GLName = chartOfAccount.name,
                                Note = chartOfAccount.description,
                                AccountTypeId = !string.IsNullOrEmpty(chartOfAccount.accountType) ? GetAccountTypeIdByBillComId(chartOfAccount.accountType) : (Guid?)null,
                                ParentBillComId = chartOfAccount.parentChartOfAccountId,
                                ParentGLCodeId = !string.IsNullOrEmpty(chartOfAccount.parentChartOfAccountId) && chartOfAccount.parentChartOfAccountId != "00000000000000000000" ? GetGlCodeIdByBillComId(chartOfAccount.parentChartOfAccountId) : (Guid?)null,
                                Status = !string.IsNullOrEmpty(chartOfAccount.isActive) ? int.Parse(chartOfAccount.isActive) : (int)StatusEnum.Active,
                                CreatedDate = chartOfAccount.createdTime.ToUniversalTime(),
                                CreatedBy = currentUserId,
                                UpdatedDate = chartOfAccount.updatedTime.ToUniversalTime(),
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                ApprovedBy = changesMadeBy,
                            };
                            db.EquipmentGLCode.Add(newGlCode);
                            db.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SaveBulkGLCodeData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SaveBulkGLCodeData : {ex}");
            }
        }
        #endregion

        #region Periodic Sync Bill Dot Com ChartOfAccount (GL Code) - V2 Create,Update,Delete
        public async Task<ApiResponseModel> PeriodicSyncBillComChartOfAccountsAdd()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var lastSyncsRecordsCreatedDate = db.GLCodeBillCom.Where(p => !string.IsNullOrEmpty(p.billComId)).OrderByDescending(p => p.createdTime).Select(p => p.createdTime).FirstOrDefault();
                    if (lastSyncsRecordsCreatedDate == null)
                    {
                        lastSyncsRecordsCreatedDate = DateTime.MinValue;
                    }

                    var superadminuser = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a).FirstOrDefault();

                    var fomattedCreatedDate = lastSyncsRecordsCreatedDate.Value.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/ChartOfAccount.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/ChartOfAccount.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/ChartOfAccount.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/ChartOfAccount.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedlist = JsonConvert.DeserializeObject<BillComChartOfAccountListResponse>(responseBody.ToString());
                                if (respaginatedlist != null && respaginatedlist.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    InsertBulkGLCodeData(respaginatedlist, superadminuser.ID, superadminuser.FirstName + "" + superadminuser.LastName);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccurred = true;
                                hasMoreRecords = false;
                            }
                        }
                        if (isErrorOccurred)
                        {
                            res.Code = (int)HttpStatusCode.InternalServerError;
                            res.Message = "Error occurred in bill.com api calling.";
                        }
                        else
                        {
                            res.Message = $"Chart of accounts periodic sycned from Bill.com successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComVendor - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void InsertBulkGLCodeData(BillComChartOfAccountListResponse list, Guid currentUserId, string changesMadeBy)
        {
            try
            {
                // Fetch all active GL codes in advance
                var activeGLCodes = db.EquipmentGLCode
                    .Where(p => p.Status == (int)StatusEnum.Active)
                    .Select(p => new { p.GLCode, p.GLName }) // Only select required columns
                    .ToList();

                // Use HashSet for quick lookups
                var glCodeSet = new HashSet<string>(activeGLCodes.Select(p => p.GLCode.ToLower()));
                var glNameSet = new HashSet<string>(activeGLCodes.Select(p => p.GLName.ToLower()));

                // Prepare list for bulk insert
                var newGLCodeList = new List<EquipmentGLCode>();

                foreach (var chartOfAccount in list.response_data)
                {
                    try
                    {
                        var accountNumber = chartOfAccount.accountNumber?.Trim();
                        var name = chartOfAccount.name?.Trim();

                        if (string.IsNullOrWhiteSpace(accountNumber))
                        {
                            _logger.LogInformation($"[Bill.com] Skipped GL Code due to missing accountNumber. GLName: {name}, BillComId: {chartOfAccount.id}");
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(accountNumber) && string.IsNullOrWhiteSpace(name))
                        {
                            _logger.LogInformation($"[Bill.com] Skipped GL Code due to empty name/accountNumber. BillComId: {chartOfAccount.id}");
                            continue;
                        }

                        // Convert once to lower case for consistency
                        var accountNumberLower = accountNumber?.ToLower() ?? "";
                        var nameLower = name?.ToLower() ?? "";

                        if (glCodeSet.Contains(accountNumberLower) && glNameSet.Contains(nameLower))
                        {
                            //not insert
                            var glCodeUpdate = db.EquipmentGLCode.FirstOrDefault(p => p.GLCode.ToLower() == accountNumberLower && p.GLName.ToLower() == nameLower);
                            if (glCodeUpdate != null)
                            {
                                // Update fields with new data
                                glCodeUpdate.BillComId = chartOfAccount.id;
                                glCodeUpdate.ParentBillComId = chartOfAccount.parentChartOfAccountId;
                                glCodeUpdate.ParentGLCodeId = !string.IsNullOrEmpty(chartOfAccount.parentChartOfAccountId) && chartOfAccount.parentChartOfAccountId != "00000000000000000000" ? GetGlCodeIdByBillComId(chartOfAccount.parentChartOfAccountId) : (Guid?)null;
                                glCodeUpdate.Status = !string.IsNullOrEmpty(chartOfAccount.isActive) ? int.Parse(chartOfAccount.isActive) : (int)StatusEnum.Active;
                                db.Entry(glCodeUpdate).State = EntityState.Modified; // Mark as modified
                                db.SaveChanges();
                            }
                        }
                        else   //insert
                        {
                            #region For Temp Insert Check 
                            //GLCodeBillCom glcodeBillCom = new GLCodeBillCom
                            //{
                            //    id = Guid.NewGuid(),
                            //    accountNumber = chartOfAccount.accountNumber,
                            //    accountType = chartOfAccount.accountType,
                            //    parentChartOfAccountId = chartOfAccount.parentChartOfAccountId,
                            //    description = chartOfAccount.description,
                            //    ca1099FormType = chartOfAccount.ca1099FormType,
                            //    ca1099Type = chartOfAccount.ca1099Type,
                            //    isActive = chartOfAccount.isActive,
                            //    billComId = chartOfAccount.id,
                            //    name = chartOfAccount.name,
                            //    createdTime = chartOfAccount.createdTime.ToUniversalTime(),
                            //    updatedTime = chartOfAccount.updatedTime.ToUniversalTime(),
                            //    mergedIntoId = chartOfAccount.mergedIntoId
                            //};
                            //newGLCodeBillComList.Add(glcodeBillCom); 
                            #endregion

                            EquipmentGLCode newGlCode = new EquipmentGLCode()
                            {
                                EquipmentGLCodeId = Guid.NewGuid(),
                                BillComId = chartOfAccount.id,
                                GLCode = chartOfAccount.accountNumber != null ? chartOfAccount.accountNumber : string.Empty,
                                GLName = chartOfAccount.name,
                                Note = chartOfAccount.description,
                                AccountTypeId = !string.IsNullOrEmpty(chartOfAccount.accountType) ? GetAccountTypeIdByBillComId(chartOfAccount.accountType) : (Guid?)null,
                                ParentBillComId = chartOfAccount.parentChartOfAccountId,
                                ParentGLCodeId = !string.IsNullOrEmpty(chartOfAccount.parentChartOfAccountId) && chartOfAccount.parentChartOfAccountId != "00000000000000000000" ? GetGlCodeIdByBillComId(chartOfAccount.parentChartOfAccountId) : (Guid?)null,
                                Status = !string.IsNullOrEmpty(chartOfAccount.isActive) ? int.Parse(chartOfAccount.isActive) : (int)StatusEnum.Active,
                                CreatedDate = chartOfAccount.createdTime.ToUniversalTime(),
                                CreatedBy = currentUserId,
                                UpdatedDate = chartOfAccount.updatedTime.ToUniversalTime(),
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                ApprovedBy = changesMadeBy,
                            };
                            db.EquipmentGLCode.Add(newGlCode);
                            db.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository InsertBulkGLCodeData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }

            }
            catch (Exception ex)
            {
                //transaction.Rollback();
                _logger.LogError($"BillDotComRepository InsertBulkGLCodeData : {ex}");
            }
        }

        public async Task<ApiResponseModel> PeriodicSyncBillComChartOfAccountsUpdate()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {

                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var updatedSyncsRecordsCreatedDate = db.GLCodeBillCom.Where(p => !string.IsNullOrEmpty(p.billComId)).Select(p => p.createdTime).Max();
                    if (updatedSyncsRecordsCreatedDate == null)
                    {
                        updatedSyncsRecordsCreatedDate = DateTime.MinValue;
                    }

                    var superadminuser = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a).FirstOrDefault();

                    var fomattedCreatedDate = updatedSyncsRecordsCreatedDate.Value.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/ChartOfAccount.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/ChartOfAccount.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate }, new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/ChartOfAccount.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/ChartOfAccount.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate }, new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedlist = JsonConvert.DeserializeObject<BillComChartOfAccountListResponse>(responseBody.ToString());
                                if (respaginatedlist != null && respaginatedlist.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    UpdateBulkGLCodeData(respaginatedlist, superadminuser.ID, superadminuser.FirstName + "" + superadminuser.LastName);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccurred = true;
                                hasMoreRecords = false;
                            }
                        }
                        if (isErrorOccurred)
                        {
                            res.Code = (int)HttpStatusCode.InternalServerError;
                            res.Message = "Error occurred in bill.com api calling.";
                        }
                        else
                        {
                            res.Message = $"Chart of accounts periodic sycned from Bill.com successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComVendor - {ex.Message}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void UpdateBulkGLCodeData(BillComChartOfAccountListResponse list, Guid currentUserId, string changesMadeBy)
        {
            try
            {
                foreach (var chartOfAccount in list.response_data)
                {
                    try
                    {
                        var accountNumber = chartOfAccount.accountNumber?.Trim();
                        var name = chartOfAccount.name?.Trim();

                        // Skip updates if accountNumber (GLCode) is blank/null
                        if (string.IsNullOrWhiteSpace(accountNumber))
                        {
                            _logger.LogInformation($"[Bill.com] Skipped update due to blank accountNumber. GLName: {name}, BillComId: {chartOfAccount.id}");
                            continue;
                        }
                        //GLCodeBillCom gLCodeBillCom = db.GLCodeBillCom.FirstOrDefault(r => r.billComId == chartOfAccount.id);
                        //if (gLCodeBillCom != null)
                        //{
                        //    gLCodeBillCom.name = chartOfAccount.name;
                        //    gLCodeBillCom.isActive = chartOfAccount.isActive;
                        //    gLCodeBillCom.accountNumber = chartOfAccount.accountNumber;
                        //    gLCodeBillCom.accountType = chartOfAccount.accountType;
                        //    gLCodeBillCom.description = chartOfAccount.description;
                        //    gLCodeBillCom.parentChartOfAccountId = chartOfAccount.parentChartOfAccountId;
                        //    gLCodeBillCom.ca1099FormType = chartOfAccount.ca1099FormType;
                        //    gLCodeBillCom.ca1099Type = chartOfAccount.ca1099Type;
                        //    gLCodeBillCom.createdTime = chartOfAccount.createdTime.ToUniversalTime();
                        //    gLCodeBillCom.updatedTime = chartOfAccount.updatedTime.ToUniversalTime();
                        //    gLCodeBillCom.mergedIntoId = chartOfAccount.mergedIntoId;
                        //}
                        EquipmentGLCode gLCodeBillCom = db.EquipmentGLCode.FirstOrDefault(r => r.BillComId == chartOfAccount.id);
                        if (gLCodeBillCom != null)
                        {
                            gLCodeBillCom.BillComId = chartOfAccount.id;
                            gLCodeBillCom.GLCode = accountNumber;
                            gLCodeBillCom.GLName = name;
                            gLCodeBillCom.Note = chartOfAccount.description;
                            gLCodeBillCom.AccountTypeId = !string.IsNullOrEmpty(chartOfAccount.accountType) ? GetAccountTypeIdByBillComId(chartOfAccount.accountType) : (Guid?)null;
                            gLCodeBillCom.ParentBillComId = chartOfAccount.parentChartOfAccountId;
                            gLCodeBillCom.ParentGLCodeId = !string.IsNullOrEmpty(chartOfAccount.parentChartOfAccountId) && chartOfAccount.parentChartOfAccountId != "00000000000000000000" ? GetGlCodeIdByBillComId(chartOfAccount.parentChartOfAccountId) : (Guid?)null;
                            gLCodeBillCom.Status = !string.IsNullOrEmpty(chartOfAccount.isActive) ? int.Parse(chartOfAccount.isActive) : (int)StatusEnum.Active;
                            gLCodeBillCom.CreatedDate = chartOfAccount.createdTime.ToUniversalTime();
                            gLCodeBillCom.CreatedBy = currentUserId;
                            gLCodeBillCom.UpdatedDate = chartOfAccount.updatedTime.ToUniversalTime();
                            gLCodeBillCom.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                            gLCodeBillCom.ApprovedBy = changesMadeBy;
                            db.EquipmentGLCode.Update(gLCodeBillCom);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository UpdateBulkGLCodeData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository UpdateBulkGLCodeData : {ex}");
            }
        }

        #endregion


        #region Sync Bill Dot Com Bills  - V2
        public async Task<ApiResponseModel> SyncBillDotComBills(Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/Bill.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/Bill.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "false"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/Bill.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/Bill.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "false"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedlist = JsonConvert.DeserializeObject<BillComBillListResponse>(responseBody.ToString());
                                if (respaginatedlist != null && respaginatedlist.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    SaveBulkBillData(respaginatedlist, currentUserId, changesMadeBy);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                _logger.LogError($"BillDotComRepository SyncBillDotComBills - {errorContent.ToString()}");
                                isErrorOccurred = true;
                                hasMoreRecords = false;
                            }
                        }
                        if (isErrorOccurred)
                        {
                            res.Code = (int)HttpStatusCode.InternalServerError;
                            res.Message = "Error occurred in bill.com api calling.";
                        }
                        else
                        {
                            res.Message = $"Bills sycned from Bill.com successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComBills - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void SaveBulkBillData(BillComBillListResponse list, Guid currentUserId, string changesMadeBy)
        {
            try
            {

                string format = "yyyy-MM-dd";

                List<int> billComPaymentspendings = new List<int>()
                 {
                      (int)BillComPaymentStatus.Open,
                      (int)BillComPaymentStatus.Scheduled,
                      (int)BillComPaymentStatus.InProgress
                 };

                // Initialize lists for bulk insertion
                var billlist = new List<PurchaseOrderInvoices>();
                var billlineItemList = new List<PurchaseOrderInvoiceDetail>();
                foreach (var bill in list.response_data)
                {
                    try
                    {
                        var IsBillExist = db.PurchaseOrderInvoices.Any(p => !string.IsNullOrEmpty(p.BillComId) && p.BillComId.ToLower() == bill.id.ToLower());
                        if (!IsBillExist)
                        {
                            var billPaymentStatus = !string.IsNullOrEmpty(bill.paymentStatus) ? int.Parse(bill.paymentStatus) : (int?)null;
                            int OurBillPaymentStatus = (int)BillPaidStatusEnum.Pending;
                            if (billPaymentStatus.HasValue)
                            {
                                if (billComPaymentspendings.Contains(billPaymentStatus.Value))
                                    OurBillPaymentStatus = (int)BillPaidStatusEnum.Pending;
                                else if (billPaymentStatus == (int)BillComPaymentStatus.PartialPayment)
                                    OurBillPaymentStatus = (int)BillPaidStatusEnum.PartiallyPaid;
                                else if (billPaymentStatus == (int)BillComPaymentStatus.PaidInFull)
                                    OurBillPaymentStatus = (int)BillPaidStatusEnum.Paid;
                            }
                            // Map all fields for BillBillCom
                            var billCom = new PurchaseOrderInvoices
                            {
                                InvoiceId = Guid.NewGuid(),
                                CreatedBy = currentUserId,
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                ApprovedBy = changesMadeBy,
                                BillComId = bill.id,
                                Status = !string.IsNullOrEmpty(bill.isActive) ? int.Parse(bill.isActive) : (int)StatusEnum.Active,
                                BillComVendorId = bill.vendorId,
                                VendorId = GetVendorIdByBillComId(bill.vendorId),
                                InvoiceNo = bill.invoiceNumber,
                                BillComApprovalStatus = bill.approvalStatus,
                                InvoiceDate = DateTime.ParseExact(bill.invoiceDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None),
                                DueDate = DateTime.ParseExact(bill.dueDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None),
                                GlPostingDate = DateTime.ParseExact(bill.glPostingDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None),
                                SubTotal = bill.amount.Value,
                                GrandTotal = bill.amount.Value,
                                ScheduledAmount = bill.scheduledAmount,
                                PaidAmount = bill.paidAmount,
                                DueAmount = bill.dueAmount,
                                CreditAmount = bill.creditAmount,
                                PaymentStatus = bill.paymentStatus,
                                UiPaymentStatus = bill.uiPaymentStatus,
                                BillDescription = bill.description,
                                PONumberBillCom = bill.poNumber,
                                CreatedDate = bill.createdTime.ToUniversalTime(),
                                UpdatedDate = bill.updatedTime.ToUniversalTime(),
                                BillComPaymentTermId = bill.paymentTermId,
                                PaymentCycleId = GetPaymentTermIdByBillComId(bill.paymentTermId),
                                HasAutoPay = bill.hasAutoPay,
                                EBillCreated = bill.eBillCreated,
                                BillComChartOfAccountId = bill.chartOfAccountId,
                                GLCodeId = !string.IsNullOrEmpty(bill.chartOfAccountId) ? GetGlCodeIdByBillComId(bill.chartOfAccountId) : (Guid?)null,
                                BillComLocationId = bill.locationId,
                                LocationId = !string.IsNullOrEmpty(bill.locationId) ? GetLocationIdByBillComId(bill.locationId) : null,
                                actgClassId = bill.actgClassId,
                                ItemClassId = !string.IsNullOrEmpty(bill.actgClassId) ? GetItemClassIdByBillComId(bill.actgClassId) : null,
                                Source = bill.source,
                                NumApprPolicyEx = bill.numApprPolicyEx,
                                IsUseThisExpenseDescription = bill.useBillDesc,
                                Is1099MissingBill = bill.is1099MissingBill,
                                DefaultInvoiceNumber = bill.defaultInvoiceNumber,
                                IsAutoSaved = bill.isAutoSaved,
                                LastPaymentDate = !string.IsNullOrEmpty(bill.lastPaymentDate) ? DateTime.ParseExact(bill.lastPaymentDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None) : (DateTime?)null,
                                FullPaymentDate = !string.IsNullOrEmpty(bill.fullPaymentDate) ? DateTime.ParseExact(bill.fullPaymentDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None) : (DateTime?)null,
                                hasLinkedPurchaseOrders = bill.hasLinkedPurchaseOrders,
                                MultipleBillLineItems = bill.multipleBillLineItems,
                                BillComCreatedBy = bill.createdBy,
                                BillPaymentStatus = OurBillPaymentStatus
                            };
                            var vendorAddress = GetVendorBillingAddressById(billCom.VendorId);
                            if (vendorAddress != null)
                            {
                                string billingAddress = String.Join(" ",
                                        vendorAddress.BillingAddress,
                                        vendorAddress.BillingAddressState,
                                        vendorAddress.BillingAddressCountyName,
                                        vendorAddress.BillingAddressCity).Trim();

                                if (!string.IsNullOrEmpty(vendorAddress.BillingAddressZipCode))
                                {
                                    billingAddress += " - " + vendorAddress.BillingAddressZipCode;
                                }
                                billCom.BillingAddress = billingAddress;
                                billCom.VendorName = vendorAddress.VendorName == null ? string.Empty : vendorAddress.VendorName;
                            }
                            else
                            {
                                billCom.BillingAddress = string.Empty;
                                billCom.VendorName = string.Empty;
                            }
                            billlist.Add(billCom);

                            // Map all fields for each line item if available
                            if (bill.billLineItems != null)
                            {
                                foreach (var lineItem in bill.billLineItems)
                                {
                                    var billLineItem = new PurchaseOrderInvoiceDetail
                                    {
                                        InvoiceDetailId = Guid.NewGuid(),
                                        InvoiceId = billCom.InvoiceId,
                                        BillComLineItemId = lineItem.id,
                                        BillComBillId = lineItem.billId,
                                        Total = lineItem.amount.HasValue ? lineItem.amount.Value : 0,
                                        BillComChartOfAccountId = lineItem.chartOfAccountId,
                                        GLCodeId = !string.IsNullOrEmpty(lineItem.chartOfAccountId) ? GetGlCodeIdByBillComId(lineItem.chartOfAccountId) : (Guid?)null,
                                        BillComLocationId = lineItem.locationId,
                                        LocationId = !string.IsNullOrEmpty(lineItem.locationId) ? GetLocationIdByBillComId(lineItem.locationId) : null,
                                        BillComCustomerId = lineItem.customerId,
                                        CustomerId = !string.IsNullOrEmpty(lineItem.customerId) ? GetCustomerIdByBillComId(lineItem.customerId) : null,
                                        JobBillable = lineItem.jobBillable,
                                        Note = bill.useBillDesc == true ? bill.description : lineItem.description,
                                        CreatedDate = lineItem.createdTime.ToUniversalTime(),
                                        UpdatedDate = lineItem.updatedTime.HasValue ? lineItem.updatedTime.Value.ToUniversalTime() : (DateTime?)null,
                                        LineType = lineItem.lineType,
                                        actgClassId = lineItem.actgClassId,
                                        ItemClassId = !string.IsNullOrEmpty(lineItem.actgClassId) ? GetItemClassIdByBillComId(lineItem.actgClassId) : null,
                                        LineOrder = lineItem.lineOrder,
                                        IsReportable = lineItem.isReportable
                                    };
                                    billlineItemList.Add(billLineItem);
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SaveBulkBillData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }

                //Bulk insert BillBillCom records
                if (billlist.Any())
                {
                    db.PurchaseOrderInvoices.AddRange(billlist);
                }

                // Bulk insert BillLineItemBillCom records
                if (billlineItemList.Any())
                {
                    db.PurchaseOrderInvoiceDetail.AddRange(billlineItemList);
                }

                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SaveBulkBillData : {ex}");
                throw;
            }
        }
        #endregion


        #region Sync Bill Dot Com Bill Pay (Payment Information)  - V2
        public async Task<ApiResponseModel> SyncBillDotComBillPay(Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/BillPay.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/BillPay.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "false"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/BillPay.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/BillPay.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "false"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedlist = JsonConvert.DeserializeObject<BillComBillPayListResponse>(responseBody.ToString());
                                if (respaginatedlist != null && respaginatedlist.response_status == 0 && respaginatedlist.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    nextPageValue = maxRecord.ToString();
                                    SaveBulkBillPayData(respaginatedlist, currentUserId, changesMadeBy);
                                    currentPage++;
                                }
                                else if (respaginatedlist != null && respaginatedlist.response_status == 1)
                                {
                                    isErrorOccurred = true;
                                    hasMoreRecords = false;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccurred = true;
                                hasMoreRecords = false;
                            }
                        }
                        if (isErrorOccurred)
                        {
                            res.Code = (int)HttpStatusCode.InternalServerError;
                            res.Message = "Error occurred in bill.com api calling.";
                        }
                        else
                        {
                            res.Message = $"Bills sycned from Bill.com successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComBillPay - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void SaveBulkBillPayData(BillComBillPayListResponse list, Guid currentUserId, string changesMadeBy)
        {
            try
            {
                string format = "yyyy-MM-dd";

                // Initialize lists for bulk insertion
                var paymentList = new List<POInvoicePaymentInfo>();
                foreach (var billPay in list.response_data)
                {
                    try
                    {
                        var IsExist = db.POInvoicePaymentInfo.Any(p => !string.IsNullOrEmpty(p.BillComPaymentId) && p.BillComPaymentId.ToLower() == billPay.id.ToLower());
                        if (!IsExist)
                        {
                            // Map all fields for BillBillCom
                            var billPaymentInfo = new POInvoicePaymentInfo
                            {
                                PaymentInfoId = Guid.NewGuid(),
                                CreatedBy = currentUserId,
                                CreatedDate = billPay.createdTime.ToUniversalTime(),
                                UpdatedDate = billPay.updatedTime.ToUniversalTime(),
                                Status = (int)StatusEnum.Active,
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                ApprovedBy = changesMadeBy,
                                ReferenceNumber = billPay.name,
                                InvoiceDetailId = GetInvoiceIdBillComId(billPay.billId),
                                BillComBillId = billPay.billId,
                                Amount = billPay.amount,
                                PaymentDate = DateTime.ParseExact(billPay.processDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None),
                                ConfirmationNo = billPay.syncReference,
                                GLCodeId = !string.IsNullOrEmpty(billPay.chartOfAccountId) ? GetGlCodeIdByBillComId(billPay.chartOfAccountId) : (Guid?)null,
                                PaymentMethodId = !string.IsNullOrEmpty(billPay.paymentType) ? GetPaymentMethodIdByName(billPay.paymentType, "Invoice", currentUserId, changesMadeBy) : (Guid?)null,
                                BillComPaymentId = billPay.id,
                                BillComAllowExport = (bool)billPay.allowExport,
                                BillComDescription = billPay.description,
                                BillComPaymentStatus = billPay.paymentStatus,
                                BillComPaymentType = billPay.paymentType,
                                BillComToPrintCheck = (bool)billPay.toPrintCheck,
                                BillComSentPayId = billPay.sentPayId
                            };
                            paymentList.Add(billPaymentInfo);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SaveBulkBillPayData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }

                //Bulk insert BillBillCom records
                if (paymentList.Any())
                {
                    db.POInvoicePaymentInfo.AddRange(paymentList);
                }

                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SaveBulkBillPayData : {ex}");
                throw;
            }
        }
        public async Task<ApiResponseModel> SyncPeriodicBillDotComBillPay()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                Guid UserId = Guid.Empty;
                string userName = "";
                using (var context = new RogueDbContext())
                {
                    var user = (from role in context.Role
                                join userRole in context.UserRoleMapping on role.RoleId equals userRole.RoleId
                                join u in context.Users on userRole.UserId equals u.ID
                                where role.RoleName == "Super Admin" && u.Status != (int)StatusEnum.Deleted
                                select new { u.ID, u.UserName }).FirstOrDefault();
                    if (user != null)
                    {
                        UserId = user.ID;
                        userName = user.UserName;
                    }
                }


                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    DateTime maxDate = DateTime.Now;
                    var poInvoicePaymentInfo = db.POInvoicePaymentInfo.Max(s => s.CreatedDate);
                    if (poInvoicePaymentInfo != null)
                    {
                        maxDate = poInvoicePaymentInfo;
                    }

                    await paymentBillPayAddOrUpdate(res, UserId, userName, bcSetting, maxDate, false);
                    await paymentBillPayAddOrUpdate(res, UserId, userName, bcSetting, maxDate, true);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncPeriodicBillDotComBillPay - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private async System.Threading.Tasks.Task paymentBillPayAddOrUpdate(ApiResponseModel res, Guid UserId, string userName, BillDotComSettingModel bcSetting, DateTime maxDate, bool isNew)
        {
            List<BillComListFilter> filters = new List<BillComListFilter>();
            if (isNew)
            {
                filters.Add(new BillComListFilter
                {
                    field = "createdTime",
                    op = ">",
                    value = maxDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000"
                });
            }
            else
            {
                filters.Add(new BillComListFilter
                {
                    field = "createdTime",
                    op = "<",
                    value = maxDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000"
                });
                filters.Add(new BillComListFilter
                {
                    field = "updatedTime",
                    op = ">",
                    value = maxDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000"
                });
            }
            using (HttpClient client = new HttpClient())
            {
                int maxRecord = 100; // up to 999 
                int currentPage = 1;
                bool hasMoreRecords = true;
                string nextPageValue = "";
                BillComListOperation dataValue;
                string dataValueJson = "";
                Dictionary<string, string> payload = new Dictionary<string, string>();
                bool isErrorOccurred = false;
                while (hasMoreRecords)
                {
                    string url;
                    if (currentPage == 1)
                    {
                        // URL for the first request
                        url = bcSetting.AppEnvironment == "Sandbox"
                            ? $"{bcSetting.BaseApiUrlSandBox}List/BillPay.json"
                            : $"{bcSetting.BaseApiUrlProduction}List/BillPay.json";


                        dataValue = new BillComListOperation
                        {
                            start = 0,
                            max = maxRecord,
                            filters = filters,
                            sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                            nested = true
                        };

                        dataValueJson = JsonConvert.SerializeObject(dataValue);
                        payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(nextPageValue))
                        {
                            // URL for subsequent requests with page parameter
                            url = bcSetting.AppEnvironment == "Sandbox"
                          ? $"{bcSetting.BaseApiUrlSandBox}List/BillPay.json"
                          : $"{bcSetting.BaseApiUrlProduction}List/BillPay.json";

                            dataValue = new BillComListOperation
                            {
                                start = (currentPage - 1) * maxRecord + 1,
                                max = maxRecord,
                                filters = filters,
                                sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                nested = true
                            };

                            dataValueJson = JsonConvert.SerializeObject(dataValue);
                            payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                        }
                        else
                        {
                            hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                            break;
                        }
                    }

                    var content = new FormUrlEncodedContent(payload);
                    //Sending POST request
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    //Handling response
                    if (response.IsSuccessStatusCode)
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        var respaginatedlist = JsonConvert.DeserializeObject<BillComBillPayListResponse>(responseBody.ToString());
                        if (respaginatedlist != null && respaginatedlist.response_status == 0 && respaginatedlist.response_data.Any())
                        {
                            SavePeriodicBulkBillPayData(respaginatedlist, UserId, userName, isNew);
                            currentPage++;

                        }
                        else if (respaginatedlist != null && respaginatedlist.response_status == 1)
                        {
                            isErrorOccurred = true;
                            hasMoreRecords = false;
                        }
                        else
                        {
                            // No more records
                            hasMoreRecords = false;
                        }
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                        isErrorOccurred = true;
                        hasMoreRecords = false;
                    }
                }
                if (isErrorOccurred)
                {
                    res.Code = (int)HttpStatusCode.InternalServerError;
                    res.Message = "Error occurred in bill.com api calling.";
                }
                else
                {
                    res.Message = $"Bills sycned from Bill.com successfully.";
                }
            }
        }

        private void SavePeriodicBulkBillPayData(BillComBillPayListResponse list, Guid currentUserId, string changesMadeBy, bool IsNew)
        {
            try
            {
                string format = "yyyy-MM-dd";
                if (IsNew)
                {
                    // Initialize lists for bulk insertion
                    var paymentList = new List<POInvoicePaymentInfo>();
                    foreach (var billPay in list.response_data)
                    {
                        try
                        {
                            // Map all fields for BillBillCom
                            var billPaymentInfo = new POInvoicePaymentInfo
                            {
                                PaymentInfoId = Guid.NewGuid(),
                                CreatedBy = currentUserId,
                                CreatedDate = billPay.createdTime.ToUniversalTime(),
                                UpdatedDate = billPay.updatedTime.ToUniversalTime(),
                                Status = (int)StatusEnum.Active,
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                ApprovedBy = changesMadeBy,
                                ReferenceNumber = billPay.name,
                                InvoiceDetailId = GetInvoiceIdBillComId(billPay.billId),
                                BillComBillId = billPay.billId,
                                Amount = billPay.amount,
                                PaymentDate = DateTime.ParseExact(billPay.processDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None),
                                ConfirmationNo = billPay.syncReference,
                                GLCodeId = !string.IsNullOrEmpty(billPay.chartOfAccountId) ? GetGlCodeIdByBillComId(billPay.chartOfAccountId) : (Guid?)null,
                                PaymentMethodId = !string.IsNullOrEmpty(billPay.paymentType) ? GetPaymentMethodIdByName(billPay.paymentType, "Invoice", currentUserId, changesMadeBy) : (Guid?)null,
                                BillComPaymentId = billPay.id,
                                BillComAllowExport = (bool)billPay.allowExport,
                                BillComDescription = billPay.description,
                                BillComPaymentStatus = billPay.paymentStatus,
                                BillComPaymentType = billPay.paymentType,
                                BillComToPrintCheck = (bool)billPay.toPrintCheck,
                                BillComSentPayId = billPay.sentPayId
                            };
                            paymentList.Add(billPaymentInfo);
                        }
                        catch (Exception ex)
                        {
                            // Log the exception (you can log it in a file, database, or console for debugging)
                            _logger.LogError($"BillDotComRepository SavePeriodicBulkBillPayData: {ex.Message}");
                            // Continue to next iteration
                            continue;
                        }
                    }
                    using (var context = new RogueDbContext())
                    {
                        //Bulk insert BillBillCom records
                        if (paymentList.Any())
                        {
                            context.POInvoicePaymentInfo.AddRange(paymentList);
                        }

                        context.SaveChanges();
                    }
                }
                else
                {
                    using (var context = new RogueDbContext())
                    {
                        List<string> billPaymentIds = list.response_data.Select(s => s.id).ToList();
                        var invoicePaymentInfo = context.POInvoicePaymentInfo
    .Where(s => billPaymentIds.Any(c => c == s.BillComPaymentId))
    .ToList();
                        foreach (var item in list.response_data)
                        {
                            try
                            {
                                var paymentInfo = invoicePaymentInfo.FirstOrDefault(s => s.BillComPaymentId == item.id);
                                if (paymentInfo == null)
                                {
                                    continue;
                                }

                                paymentInfo.UpdatedBy = currentUserId;
                                paymentInfo.UpdatedDate = item.updatedTime.ToUniversalTime();
                                paymentInfo.ApprovedBy = changesMadeBy;
                                paymentInfo.ReferenceNumber = item.name;
                                paymentInfo.InvoiceDetailId = GetInvoiceIdBillComId(item.billId);
                                paymentInfo.BillComBillId = item.billId;
                                paymentInfo.Amount = item.amount;
                                paymentInfo.PaymentDate = DateTime.ParseExact(item.processDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None);
                                paymentInfo.ConfirmationNo = item.syncReference;
                                paymentInfo.GLCodeId = !string.IsNullOrEmpty(item.chartOfAccountId) ? GetGlCodeIdByBillComId(item.chartOfAccountId) : (Guid?)null;
                                paymentInfo.PaymentMethodId = !string.IsNullOrEmpty(item.paymentType) ? GetPaymentMethodIdByName(item.paymentType, "Invoice", currentUserId, changesMadeBy) : (Guid?)null;
                                paymentInfo.BillComPaymentId = item.id;
                                paymentInfo.BillComAllowExport = (bool)item.allowExport;
                                paymentInfo.BillComDescription = item.description;
                                paymentInfo.BillComPaymentStatus = item.paymentStatus;
                                paymentInfo.BillComPaymentType = item.paymentType;
                                paymentInfo.BillComToPrintCheck = (bool)item.toPrintCheck;
                                paymentInfo.BillComSentPayId = item.sentPayId;
                            }
                            catch (Exception ex)
                            {
                                // Log the exception (you can log it in a file, database, or console for debugging)
                                _logger.LogError($"BillDotComRepository SavePeriodicBulkBillPayData: {ex.Message}");
                                // Continue to next iteration
                                continue;
                            }
                        }
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SavePeriodBulkBillPayData : {ex}");
                throw;
            }
        }
        #endregion

        #region Sync Bill Dot Com Bill Attachments  - V2
        public async Task<ApiResponseModel> SyncBillDotComBillAttachements(Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var billCombillsList = (from poi in db.PurchaseOrderInvoices
                                            join a in db.PurchaseOrderInvoiceAttachement on poi.BillComId equals a.BillComId into aa
                                            from poia in aa.DefaultIfEmpty()
                                            where !string.IsNullOrEmpty(poi.BillComId)
                                            && string.IsNullOrEmpty(poia.BillComId)
                                            select poi
                                           ).ToList();
                    if (billCombillsList != null && billCombillsList.Count > 0)
                    {
                        int maxRecord = 99;
                        int currentPage = 1;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        foreach (var billdata in billCombillsList)
                        {
                            try
                            {
                                string url = bcSetting.AppEnvironment == "Sandbox"
                                   ? $"{bcSetting.BaseApiUrlSandBox}GetDocuments.json"
                                   : $"{bcSetting.BaseApiUrlProduction}GetDocuments.json";


                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    id = billdata.BillComId
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                {
                                                {  "devKey",bcSetting.DeveloperKey },
                                                {  "sessionId",bcSetting.SessionId },
                                                {  "data", dataValueJson   }
                                };

                                using (HttpClient client = new HttpClient())
                                {
                                    var content = new FormUrlEncodedContent(payload);
                                    //Sending POST request
                                    HttpResponseMessage response = await client.PostAsync(url, content);

                                    //Handling response
                                    string responseBody = await response.Content.ReadAsStringAsync();
                                    if (response.IsSuccessStatusCode)
                                    {
                                        var respaginatedlist = JsonConvert.DeserializeObject<BillComBillAttachementsResponse>(responseBody.ToString());
                                        if (respaginatedlist != null && respaginatedlist.response_status == 0 && respaginatedlist.response_data != null && respaginatedlist.response_data.documents.Any())
                                        {
                                            foreach (var billComDocuments in respaginatedlist.response_data.documents)
                                            {
                                                await SavePOInvoiceAtatchement(bcSetting, billdata, billComDocuments);
                                            }
                                            nextPageValue = maxRecord.ToString();
                                            currentPage++;
                                        }
                                        else if (respaginatedlist != null && respaginatedlist.response_status == 1)
                                        {
                                            isErrorOccurred = true;
                                            _logger.LogError($"BillDotComRepository SyncBillDotComBillAttachements - {responseBody.ToString()} ");
                                            //hasMoreRecords = false;
                                            continue;
                                        }
                                    }
                                    else
                                    {
                                        string errorContent = await response.Content.ReadAsStringAsync();
                                        isErrorOccurred = true;
                                        _logger.LogError($"BillDotComRepository SyncBillDotComBillAttachements - {responseBody.ToString()} ");
                                        continue;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError($"BillDotComRepository SyncBillDotComBillAttachements - {ex} ");
                            }
                        }
                        res.Message = $"Bill attachement sycned from Bill.com successfully.";
                    }
                    else
                    {
                        res.Code = (int)HttpStatusCode.NotFound;
                        res.Message = CommonString.NoRecordFound;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComBillAttachements - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private async System.Threading.Tasks.Task SavePOInvoiceAtatchement(BillDotComSettingModel bcSetting, PurchaseOrderInvoices billdata, BillComDocuments billComDocuments)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string urld = null;
                    //string urld = bcSetting.AppEnvironment == "Sandbox"
                    //? $"{bcSetting.BaseApiUrlSandBox.Replace("api/v2/", "")}DownloadBillDocumentServlet?id={billComDocuments.id}&billId={billdata.BillComId}"
                    //: $"{bcSetting.BaseApiUrlProduction.Replace("api/v2/", "")}DownloadBillDocumentServlet?id={billComDocuments.id}&billId={billdata.BillComId}";

                    client.DefaultRequestHeaders.Clear(); // Clear headers to ensure no conflicts

                    // Setting headers
                    client.DefaultRequestHeaders.Add("sessionId", bcSetting.SessionId);

                    //Sending POST request
                    HttpResponseMessage responsed = await client.GetAsync(urld);
                    //responsed.EnsureSuccessStatusCode();

                    // Read the response content as a byte array
                    byte[] fileBytes = await responsed.Content.ReadAsByteArrayAsync();

                    if (fileBytes != null && fileBytes.Length > 0)
                    {
                        var IsExist = db.PurchaseOrderInvoiceAttachement.Any(p => !string.IsNullOrEmpty(p.DocumentId) && p.DocumentId.ToLower() == billComDocuments.id.ToLower());
                        if (!IsExist)
                        {
                            string imageSubFolder = "POInvoiceAttachement";
                            var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", imageSubFolder));
                            if (!System.IO.Directory.Exists(folderPath))
                            {
                                System.IO.Directory.CreateDirectory(folderPath);
                            }

                            // Extract file name without extension and the file extension
                            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(billComDocuments.fileName);
                            string fileExtension = Path.GetExtension(billComDocuments.fileName);

                            // Append current DateTime ticks
                            string newFileName = $"{fileNameWithoutExtension}_{DateTime.Now.Ticks}{fileExtension}";

                            // Save the file to the specified folder with the dynamic filename
                            string savePath = Path.Combine(folderPath, newFileName);
                            await File.WriteAllBytesAsync(savePath, fileBytes);

                            PurchaseOrderInvoiceAttachement attchement = new PurchaseOrderInvoiceAttachement()
                            {
                                Id = Guid.NewGuid(),
                                PurchaseOrderInvoiceId = billdata.InvoiceId,
                                BillComId = billdata.BillComId,
                                DocumentId = billComDocuments.id,
                                CreatedDate = billComDocuments.createdDate.ToUniversalTime(),
                                FileName = billComDocuments.fileName,
                                NumPages = billComDocuments.numPages,
                                UniqueFileName = newFileName
                            };
                            db.PurchaseOrderInvoiceAttachement.Add(attchement);
                            db.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SavePOInvoiceAtatchement : {ex}");
            }
        }


        private async Task<bool> POInvoiceAtatchementDelete(string billComId)
        {


            var purchaseOrderInvoiceAttachement = await db.PurchaseOrderInvoiceAttachement
      .Where(s => s.BillComId == billComId)
      .ToListAsync();
            if (purchaseOrderInvoiceAttachement.Count > 0)
            {
                string imageSubFolder = "POInvoiceAttachement";
                var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", imageSubFolder));

                foreach (var item in purchaseOrderInvoiceAttachement)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(item.UniqueFileName))
                        {
                            string oldFullPath = Path.Combine(folderPath, item.UniqueFileName);
                            if (File.Exists(oldFullPath))
                            {
                                try
                                {
                                    File.Delete(oldFullPath);
                                }
                                catch (Exception ex)
                                {
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository POInvoiceAtatchementDelete: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.PurchaseOrderInvoiceAttachement.RemoveRange(purchaseOrderInvoiceAttachement);
                db.SaveChanges();
            }
            return true;
        }
        #endregion


        #region Sync Bill Dot Com Bill Notes  - V2
        public async Task<ApiResponseModel> SyncBillDotComBillNotes(Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var billCombillsList = (from poi in db.PurchaseOrderInvoices
                                            where !string.IsNullOrEmpty(poi.BillComId)
                                            select poi
                                           ).ToList();
                    if (billCombillsList != null && billCombillsList.Count > 0)
                    {

                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();

                        foreach (var billdata in billCombillsList)
                        {
                            int start = 0;
                            int maxRecord = 100;
                            bool hasMoreRecords = true;
                            int currentPage = 1;

                            while (hasMoreRecords)
                            {
                                try
                                {
                                    string url = bcSetting.AppEnvironment == "Sandbox"
                                       ? $"{bcSetting.BaseApiUrlSandBox}ListMessage.json"
                                       : $"{bcSetting.BaseApiUrlProduction}ListMessage.json";


                                    dataValue = new BillComListOperation
                                    {
                                        start = start,
                                        max = maxRecord,
                                        objectId = billdata.BillComId
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                                    {  "devKey",bcSetting.DeveloperKey },
                                                    {  "sessionId",bcSetting.SessionId },
                                                    {  "data", dataValueJson   }
                                    };

                                    using (HttpClient client = new HttpClient())
                                    {
                                        var content = new FormUrlEncodedContent(payload);
                                        //Sending POST request
                                        HttpResponseMessage response = await client.PostAsync(url, content);

                                        //Handling response
                                        string responseBody = await response.Content.ReadAsStringAsync();
                                        if (response.IsSuccessStatusCode)
                                        {
                                            var resbillnotelist = JsonConvert.DeserializeObject<BillComBillNoteListResponse>(responseBody.ToString());
                                            if (resbillnotelist != null && resbillnotelist.response_status == 0 && resbillnotelist.response_data != null)
                                            {
                                                SavePOInvoiceNotes(resbillnotelist, billdata, currentUserId, changesMadeBy);
                                                currentPage++;
                                                // Check if there are more records
                                                hasMoreRecords = resbillnotelist.response_data.Count == maxRecord;
                                                start = start + maxRecord + 1;
                                            }
                                            else if (resbillnotelist != null && resbillnotelist.response_status == 1)
                                            {
                                                _logger.LogError($"BillDotComRepository SyncBillDotComBillNotes - {responseBody.ToString()} ");
                                                hasMoreRecords = false;
                                                continue;
                                            }
                                        }
                                        else
                                        {
                                            string errorContent = await response.Content.ReadAsStringAsync();
                                            _logger.LogError($"BillDotComRepository SyncBillDotComBillNotes - {responseBody.ToString()} ");
                                            hasMoreRecords = false;
                                            continue;
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError($"BillDotComRepository SyncBillDotComBillNotes - {ex} ");
                                    hasMoreRecords = false;
                                }
                            }
                        }
                        res.Message = $"Bill notes sycned from Bill.com successfully.";
                    }
                    else
                    {
                        res.Code = (int)HttpStatusCode.NotFound;
                        res.Message = CommonString.NoRecordFound;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComBillNotes - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }


        public async Task<bool> SyncPeriodicBillDotComBillNotes(PurchaseOrderInvoices billdata, Guid currentUserId, string changesMadeBy, BillDotComSettingModel bcSetting)
        {
            try
            {

                if (bcSetting != null)
                {
                    if (billdata != null)
                    {

                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();


                        int start = 0;
                        int maxRecord = 100;
                        bool hasMoreRecords = true;
                        int currentPage = 1;

                        while (hasMoreRecords)
                        {
                            try
                            {
                                string url = bcSetting.AppEnvironment == "Sandbox"
                                   ? $"{bcSetting.BaseApiUrlSandBox}ListMessage.json"
                                   : $"{bcSetting.BaseApiUrlProduction}ListMessage.json";


                                dataValue = new BillComListOperation
                                {
                                    start = start,
                                    max = maxRecord,
                                    objectId = billdata.BillComId
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                    {
                                                    {  "devKey",bcSetting.DeveloperKey },
                                                    {  "sessionId",bcSetting.SessionId },
                                                    {  "data", dataValueJson   }
                                    };

                                using (HttpClient client = new HttpClient())
                                {
                                    var content = new FormUrlEncodedContent(payload);
                                    //Sending POST request
                                    HttpResponseMessage response = await client.PostAsync(url, content);

                                    //Handling response
                                    string responseBody = await response.Content.ReadAsStringAsync();
                                    if (response.IsSuccessStatusCode)
                                    {
                                        var resbillnotelist = JsonConvert.DeserializeObject<BillComBillNoteListResponse>(responseBody.ToString());
                                        if (resbillnotelist != null && resbillnotelist.response_status == 0 && resbillnotelist.response_data != null && resbillnotelist.response_data.Count > 0)
                                        {
                                            await DeletePOInvoiceNotes(billdata.BillComId);
                                            SavePOInvoiceNotes(resbillnotelist, billdata, currentUserId, changesMadeBy);
                                            currentPage++;

                                            hasMoreRecords = resbillnotelist.response_data.Count == maxRecord;
                                            start = start + maxRecord + 1;
                                        }
                                        else if (resbillnotelist != null && resbillnotelist.response_status == 0)
                                        {
                                            hasMoreRecords = false;
                                            await DeletePOInvoiceNotes(billdata.BillComId);
                                        }
                                        else if (resbillnotelist != null && resbillnotelist.response_status == 1)
                                        {
                                            _logger.LogError($"BillDotComRepository SyncPeriodicBillDotComBillNotes - {responseBody.ToString()} ");
                                            hasMoreRecords = false;
                                            continue;
                                        }
                                    }
                                    else
                                    {
                                        string errorContent = await response.Content.ReadAsStringAsync();
                                        _logger.LogError($"BillDotComRepository SyncPeriodicBillDotComBillNotes - {responseBody.ToString()} ");
                                        hasMoreRecords = false;
                                        continue;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError($"BillDotComRepository SyncBillDotComBillNotes - {ex} ");
                                hasMoreRecords = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComBillNotes - {ex}");
                return false;
            }
            return true;
        }
        private async Task<bool> DeletePOInvoiceNotes(string billComId)
        {
            try
            {
                List<PurchaseOrderInvoiceComments> purchaseOrderInvoiceComments = await db.PurchaseOrderInvoiceComments.Where(s => s.BillComId == billComId).ToListAsync();
                if (purchaseOrderInvoiceComments.Count() > 0)
                {
                    db.PurchaseOrderInvoiceComments.RemoveRange(purchaseOrderInvoiceComments);
                    db.SaveChanges();
                }
            }
            catch
            {

            }
            return true;
        }
        private void SavePOInvoiceNotes(BillComBillNoteListResponse noteslistResponse, PurchaseOrderInvoices billData, Guid currentUserId, string changesMadeBy)
        {
            try
            {
                foreach (var billComNotes in noteslistResponse.response_data)
                {
                    try
                    {
                        var IsExist = db.PurchaseOrderInvoiceComments.Any(p => !string.IsNullOrEmpty(p.BillComId) && p.BillComId.ToLower() == billComNotes.id.ToLower());
                        if (!IsExist)
                        {
                            PurchaseOrderInvoiceComments newComments = new PurchaseOrderInvoiceComments
                            {
                                Id = Guid.NewGuid(),
                                InvoiceId = billData.InvoiceId,
                                CommentDate = billComNotes.createdDate.ToUniversalTime(),
                                Comments = billComNotes.message,
                                BillComId = billComNotes.id,
                                CommentedBy = billComNotes.from.usersFirstName + " " + billComNotes.from.usersLastName,
                                IsCommentFromAdminPanel = true,
                                UserType = (int)POInvoiceCommentUserTypeEnum.All
                            };
                            db.PurchaseOrderInvoiceComments.Add(newComments);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SavePOInvoiceNotes: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SavePOInvoiceNotes : {ex}");
            }
        }

        #endregion


        #region Sync Bill Dot Com Accounting Class (Item Class) - V2
        public async Task<ApiResponseModel> SyncBillDotComAccountingClass(Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        bool isErrorOccure = false;
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/ActgClass.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/ActgClass.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "false"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/ActgClass.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/ActgClass.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "false"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            string responseBody = await response.Content.ReadAsStringAsync();
                            if (response.IsSuccessStatusCode)
                            {
                                var respaginatedallItemclass = JsonConvert.DeserializeObject<BillComAccountingClassListResponse>(responseBody.ToString());
                                if (respaginatedallItemclass != null && respaginatedallItemclass.response_status == 0 && respaginatedallItemclass.response_data.Any())
                                {
                                    nextPageValue = maxRecord.ToString();
                                    SaveBulkItemClassData(respaginatedallItemclass, currentUserId, changesMadeBy);
                                    currentPage++;
                                }
                                else if (respaginatedallItemclass != null && respaginatedallItemclass.response_status == 1)
                                {
                                    _logger.LogError($"BillDotComRepository SyncBillDotComItemClass - {responseBody.ToString()} ");
                                    isErrorOccure = true;
                                    hasMoreRecords = false;
                                }
                                else //respaginatedallItemclass != null && respaginatedallItemclass.response_status == 0 //means success but no records 
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                _logger.LogError($"BillDotComRepository SyncBillDotComItemClass - {responseBody.ToString()} ");
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccure = true;
                                hasMoreRecords = false;
                            }
                        }

                        if (isErrorOccure)
                        {
                            res.Message = "Error occurred in bill.com api calling.";
                            res.Code = (int)HttpStatusCode.InternalServerError;
                        }
                        else
                        {
                            res.Message = $"Accounting Class Sync from Bill.com {CommonString.Success}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComItemClass - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void SaveBulkItemClassData(BillComAccountingClassListResponse accountingClassList, Guid currentUserId, string changesMadeBy)
        {
            try
            {
                foreach (var actgClass in accountingClassList.response_data)
                {
                    try
                    {
                        ItemClass itemClass = db.ItemClass.FirstOrDefault(p => p.ItemClassName.ToLower() == actgClass.name.ToLower());
                        if (itemClass != null)
                        {
                            itemClass.BillComId = actgClass.id;
                            itemClass.UpdatedBy = currentUserId;
                            itemClass.UpdatedDate = actgClass.updatedTime.ToUniversalTime();
                            itemClass.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                            itemClass.ApprovedBy = changesMadeBy;
                            itemClass.Status = actgClass.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive;
                            db.Entry(itemClass).State = EntityState.Modified;
                        }
                        else
                        {
                            ItemClass newItemClss = new ItemClass
                            {
                                CreatedBy = currentUserId,
                                CreatedDate = actgClass.createdTime.ToUniversalTime(),
                                UpdatedDate = actgClass.updatedTime.ToUniversalTime(),
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                ApprovedBy = changesMadeBy,
                                Status = actgClass.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive,
                                BillComId = actgClass.id,
                                ItemClassName = actgClass.name,
                            };
                            db.ItemClass.Add(newItemClss);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SaveBulkItemClassData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SaveBulkItemClassData: {ex}");
                throw;
            }
            //}
        }
        #endregion

        #region Periodic Sync Bill Dot Com Accounting Class (Item Class) - V2 Create, Update, Delete
        public async Task<ApiResponseModel> PeriodicSyncBillDotComAccountingClassAdd()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    //if (string.IsNullOrEmpty(bcSetting.SessionId))
                    //{
                    //    await LoginToBillDotComV2();
                    //    bcSetting = GetBillDotComSettings();
                    //}
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var lastSyncsRecordsCreatedDate = db.ItemClass.Where(p => !string.IsNullOrEmpty(p.BillComId)).OrderByDescending(p => p.CreatedDate).Select(p => p.CreatedDate).FirstOrDefault();
                    if (lastSyncsRecordsCreatedDate == null)
                    {
                        lastSyncsRecordsCreatedDate = DateTime.MinValue;
                    }

                    var superadminuser = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a).FirstOrDefault();

                    var fomattedCreatedDate = lastSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        bool isErrorOccure = false;
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/ActgClass.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/ActgClass.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/ActgClass.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/ActgClass.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            string responseBody = await response.Content.ReadAsStringAsync();

                            if (response.IsSuccessStatusCode)
                            {
                                var respaginatedallItemclass = JsonConvert.DeserializeObject<BillComAccountingClassListResponse>(responseBody.ToString());
                                if (respaginatedallItemclass != null && respaginatedallItemclass.response_status == 0 && respaginatedallItemclass.response_data.Any())
                                {
                                    nextPageValue = maxRecord.ToString();
                                    AddBulkItemClassData(respaginatedallItemclass, superadminuser.ID, superadminuser.FirstName + "" + superadminuser.LastName);
                                    currentPage++;
                                }
                                else if (respaginatedallItemclass != null && respaginatedallItemclass.response_status == 1)
                                {
                                    _logger.LogError($"BillDotComRepository SyncBillDotComItemClass - {responseBody.ToString()} ");
                                    isErrorOccure = true;
                                    hasMoreRecords = false;
                                }
                                else //respaginatedallItemclass != null && respaginatedallItemclass.response_status == 0 //means success but no records 
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                _logger.LogError($"BillDotComRepository PeriodicSyncBillDotComAccountingClassAdd - {responseBody.ToString()} ");
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccure = true;
                                hasMoreRecords = false;
                            }
                        }

                        if (isErrorOccure)
                        {
                            res.Message = "Error occurred in bill.com api calling.";
                            res.Code = (int)HttpStatusCode.InternalServerError;
                        }
                        else
                        {
                            res.Message = $"Accounting Class Sync from Bill.com {CommonString.Success}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository PeriodicSyncBillDotComAccountingClassAdd - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void AddBulkItemClassData(BillComAccountingClassListResponse accountingClassList, Guid currentUserId, string changesMadeBy)
        {
            try
            {
                foreach (var actgClass in accountingClassList.response_data)
                {
                    try
                    {
                        ItemClass itemClass = db.ItemClass.FirstOrDefault(p => p.ItemClassName.ToLower() == actgClass.name.ToLower());
                        if (itemClass == null)
                        {
                            ItemClass newItemClss = new ItemClass
                            {
                                CreatedBy = currentUserId,
                                CreatedDate = actgClass.createdTime.ToUniversalTime(),
                                UpdatedDate = actgClass.updatedTime.ToUniversalTime(),
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                ApprovedBy = changesMadeBy,
                                Status = actgClass.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive,
                                BillComId = actgClass.id,
                                ItemClassName = actgClass.name,
                            };
                            db.ItemClass.Add(newItemClss);
                            db.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository AddBulkItemClassData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository AddBulkItemClassData: {ex}");
                throw;
            }
        }


        public async Task<ApiResponseModel> PeriodicSyncBillDotComAccountingClassUpdate()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    //if (string.IsNullOrEmpty(bcSetting.SessionId))
                    //{
                    //    await LoginToBillDotComV2();
                    //    bcSetting = GetBillDotComSettings();
                    //}
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var updatedSyncsRecordsCreatedDate = db.ItemClass.Where(p => !string.IsNullOrEmpty(p.BillComId)).Select(p => p.CreatedDate).Max();
                    if (updatedSyncsRecordsCreatedDate == null)
                    {
                        updatedSyncsRecordsCreatedDate = DateTime.MinValue;
                    }

                    var superadminuser = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a).FirstOrDefault();

                    var fomattedCreatedDate = updatedSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        bool isErrorOccure = false;
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/ActgClass.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/ActgClass.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate }, new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/ActgClass.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/ActgClass.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate }, new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            string responseBody = await response.Content.ReadAsStringAsync();
                            if (response.IsSuccessStatusCode)
                            {
                                var respaginatedallItemclass = JsonConvert.DeserializeObject<BillComAccountingClassListResponse>(responseBody.ToString());
                                if (respaginatedallItemclass != null && respaginatedallItemclass.response_status == 0 && respaginatedallItemclass.response_data.Any())
                                {
                                    nextPageValue = maxRecord.ToString();
                                    UpdateBulkItemClassData(respaginatedallItemclass, superadminuser.ID, superadminuser.FirstName + "" + superadminuser.LastName);
                                    currentPage++;
                                }
                                else if (respaginatedallItemclass != null && respaginatedallItemclass.response_status == 1)
                                {
                                    _logger.LogError($"BillDotComRepository SyncBillDotComItemClass - {responseBody.ToString()} ");
                                    isErrorOccure = true;
                                    hasMoreRecords = false;
                                }
                                else //respaginatedallItemclass != null && respaginatedallItemclass.response_status == 0 //means success but no records 
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                _logger.LogError($"BillDotComRepository PeriodicSyncBillDotComAccountingClassAdd - {responseBody.ToString()} ");
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccure = true;
                                hasMoreRecords = false;
                            }
                        }

                        if (isErrorOccure)
                        {
                            res.Message = "Error occurred in bill.com api calling.";
                            res.Code = (int)HttpStatusCode.InternalServerError;
                        }
                        else
                        {
                            res.Message = $"Accounting Class Sync from Bill.com {CommonString.Success}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository PeriodicSyncBillDotComAccountingClassAdd - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void UpdateBulkItemClassData(BillComAccountingClassListResponse accountingClassList, Guid currentUserId, string changesMadeBy)
        {
            try
            {
                foreach (var actgClass in accountingClassList.response_data)
                {
                    try
                    {
                        ItemClass itemClass = db.ItemClass.FirstOrDefault(p => p.BillComId == actgClass.id);
                        if (itemClass != null)
                        {
                            itemClass.ItemClassName = actgClass.name;
                            itemClass.BillComId = actgClass.id;
                            itemClass.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                            itemClass.ApprovedBy = changesMadeBy;
                            itemClass.Status = actgClass.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive;
                            itemClass.CreatedDate = actgClass.createdTime.ToUniversalTime();
                            itemClass.UpdatedBy = currentUserId;
                            itemClass.UpdatedDate = actgClass.updatedTime.ToUniversalTime();
                            db.Entry(itemClass).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository UpdateBulkItemClassData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository UpdateBulkItemClassData: {ex}");
                throw;
            }
        }


        #endregion

        #region Sync Bill Dot Com Customers - V2
        public async Task<ApiResponseModel> SyncBillDotComCustomers(Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        bool isErrorOccure = false;
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/Customer.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/Customer.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "false"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/Customer.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/Customer.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "false"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            string responseBody = await response.Content.ReadAsStringAsync();
                            if (response.IsSuccessStatusCode)
                            {
                                var respaginatedallCustomer = JsonConvert.DeserializeObject<BillComCustomerListResponse>(responseBody.ToString());
                                if (respaginatedallCustomer != null && respaginatedallCustomer.response_status == 0 && respaginatedallCustomer.response_data.Any())
                                {
                                    nextPageValue = maxRecord.ToString();
                                    SaveBulkCustomerData(respaginatedallCustomer, currentUserId, changesMadeBy);
                                    currentPage++;
                                }
                                else if (respaginatedallCustomer != null && respaginatedallCustomer.response_status == 1)
                                {
                                    _logger.LogError($"BillDotComRepository SyncBillDotComCustomers - {responseBody.ToString()} ");
                                    isErrorOccure = true;
                                    hasMoreRecords = false;
                                }
                                else //respaginatedallItemclass != null && respaginatedallItemclass.response_status == 0 //means success but no records 
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                _logger.LogError($"BillDotComRepository SyncBillDotComCustomers - {responseBody.ToString()} ");
                                //var resdata = JsonConvert.DeserializeObject<BillDotComErorResponse>(errorContent.ToString());
                                isErrorOccure = true;
                                hasMoreRecords = false;
                            }
                        }

                        if (isErrorOccure)
                        {
                            res.Message = "Error occurred in bill.com api calling.";
                            res.Code = (int)HttpStatusCode.InternalServerError;
                        }
                        else
                        {
                            res.Message = $"Customer Sync from Bill.com {CommonString.Success}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComCustomers - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void SaveBulkCustomerData(BillComCustomerListResponse customerList, Guid currentUserId, string changesMadeBy)
        {
            try
            {
                foreach (var billComCustomer in customerList.response_data)
                {
                    try
                    {
                        Rogue.Common.DBModels.Customer customer = db.Customer.FirstOrDefault(p => p.CustomerName.ToLower() == billComCustomer.name.ToLower());
                        if (customer != null)
                        {
                            customer.BillComId = billComCustomer.id;
                            customer.UpdatedBy = currentUserId;
                            customer.UpdatedDate = DateTime.Now;
                            db.Entry(customer).State = EntityState.Modified;
                        }
                        else
                        {
                            string billAddress1 = billComCustomer.billAddress1;
                            string billAddress2 = billComCustomer.billAddress2;
                            string billAddress3 = billComCustomer.billAddress3;
                            string billAddress4 = billComCustomer.billAddress4;

                            string address = string.Join(", ", new[] { billAddress1, billAddress2, billAddress3, billAddress4 }
                                                          .Where(addr => !string.IsNullOrEmpty(addr)));

                            Rogue.Common.DBModels.Customer newCustomer = new Rogue.Common.DBModels.Customer
                            {
                                CreatedBy = currentUserId,
                                CreatedDate = billComCustomer.createdTime.ToUniversalTime(),
                                UpdatedDate = billComCustomer.updatedTime.ToUniversalTime(),
                                Status = billComCustomer.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive,
                                BillComId = billComCustomer.id,
                                CustomerName = billComCustomer.name,
                                Description = billComCustomer.description,
                                Phone = billComCustomer.phone,
                                Email = billComCustomer.email,
                                Address = address,
                                ZipCode = billComCustomer.billAddressZip,
                                CityId = !string.IsNullOrEmpty(billComCustomer.billAddressCity) ? GetCityIdByName(billComCustomer.billAddressCity) : null,
                                StateId = !string.IsNullOrEmpty(billComCustomer.billAddressState) ? GetStateIdByNameOrAbbreviation(billComCustomer.billAddressState) : null,
                                FaxNumber = billComCustomer.fax,
                                CustomerSalesTaxTypeId = (int)CustomerSalesTaxTypeEnum.CustomerLocation,
                                BillComPaymentTermId = billComCustomer.paymentTermId,
                                PaymentCycleId = !string.IsNullOrEmpty(billComCustomer.paymentTermId) ? GetPaymentTermIdByBillComId(billComCustomer.paymentTermId) : (Guid?)null
                            };
                            db.Customer.Add(newCustomer);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SaveBulkCustomerData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SaveBulkCustomerData: {ex}");
                throw;
            }
            //}
        }


        public async Task<bool> SyncPeriodicBillDotComCustomers()
        {
            try
            {
                Guid userId = Guid.Empty;
                string userName = "";
                using (var context = new RogueDbContext())
                {
                    var user = (from role in context.Role
                                join userRole in context.UserRoleMapping on role.RoleId equals userRole.RoleId
                                join u in context.Users on userRole.UserId equals u.ID
                                where role.RoleName == "Super Admin" && u.Status != (int)StatusEnum.Deleted
                                select new { u.ID, u.UserName }).FirstOrDefault();
                    if (user != null)
                    {
                        userId = user.ID;
                        userName = user.UserName;
                    }
                }

                DateTime maxDate = DateTime.Now;
                var customerCreatedDate = db.Customer.Max(s => s.CreatedDate);
                if (customerCreatedDate != null)
                {
                    maxDate = customerCreatedDate;
                }

                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    await GetCustomerPeriodic(userId, userName, maxDate, false, bcSetting);
                    await GetCustomerPeriodic(userId, userName, maxDate, true, bcSetting);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncPeriodicBillDotComCustomers - {ex}");
                return false;
            }
            return true;
        }

        private async Task<bool> GetCustomerPeriodic(Guid userId, string userName, DateTime maxDate, bool isNew, BillDotComSettingModel bcSetting)
        {
            List<BillComListFilter> filters = new List<BillComListFilter>();
            if (isNew)
            {
                filters.Add(new BillComListFilter
                {
                    field = "createdTime",
                    op = ">",
                    value = maxDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000"
                });
            }
            else
            {
                filters.Add(new BillComListFilter
                {
                    field = "createdTime",
                    op = "<",
                    value = maxDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000"
                });
                filters.Add(new BillComListFilter
                {
                    field = "updatedTime",
                    op = ">",
                    value = maxDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000"
                });
            }

            using (HttpClient client = new HttpClient())
            {
                int maxRecord = 100; // up to 999 
                int currentPage = 1;
                bool hasMoreRecords = true;
                string nextPageValue = "";
                BillComListOperation dataValue;
                string dataValueJson = "";
                bool isErrorOccure = false;
                Dictionary<string, string> payload = new Dictionary<string, string>();
                while (hasMoreRecords)
                {
                    string url;
                    if (currentPage == 1)
                    {
                        // URL for the first request
                        url = bcSetting.AppEnvironment == "Sandbox"
                            ? $"{bcSetting.BaseApiUrlSandBox}List/Customer.json"
                            : $"{bcSetting.BaseApiUrlProduction}List/Customer.json";

                        dataValue = new BillComListOperation
                        {
                            start = 0,
                            max = maxRecord,
                            filters = filters,
                            sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "false"
                                                }
                                            },
                            nested = true
                        };

                        dataValueJson = JsonConvert.SerializeObject(dataValue);
                        payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(nextPageValue))
                        {
                            // URL for subsequent requests with page parameter
                            url = bcSetting.AppEnvironment == "Sandbox"
                                ? $"{bcSetting.BaseApiUrlSandBox}List/Customer.json"
                                : $"{bcSetting.BaseApiUrlProduction}List/Customer.json";

                            dataValue = new BillComListOperation
                            {
                                start = (currentPage - 1) * maxRecord + 1,
                                max = maxRecord,
                                filters = filters,
                                sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "false"
                                                    }
                                                },
                                nested = true
                            };

                            dataValueJson = JsonConvert.SerializeObject(dataValue);
                            payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                        }
                        else
                        {
                            hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                            break;
                        }
                    }

                    var content = new FormUrlEncodedContent(payload);
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    string responseBody = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        var respaginatedallCustomer = JsonConvert.DeserializeObject<BillComCustomerListResponse>(responseBody.ToString());
                        if (respaginatedallCustomer != null && respaginatedallCustomer.response_status == 0 && respaginatedallCustomer.response_data.Any())
                        {
                            nextPageValue = maxRecord.ToString();
                            SavePeriodicBulkCustomerData(respaginatedallCustomer, userId, userName);
                            currentPage++;
                        }
                        else if (respaginatedallCustomer != null && respaginatedallCustomer.response_status == 1)
                        {
                            _logger.LogError($"BillDotComRepository SyncBillDotComCustomers - {responseBody.ToString()} ");
                            isErrorOccure = true;
                            hasMoreRecords = false;
                        }
                        else
                        {
                            hasMoreRecords = false;
                        }
                    }
                    else
                    {
                        _logger.LogError($"BillDotComRepository SyncBillDotComCustomers - {responseBody.ToString()} ");
                        isErrorOccure = true;
                        hasMoreRecords = false;
                    }
                }

                if (isErrorOccure)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        private void SavePeriodicBulkCustomerData(BillComCustomerListResponse customerList, Guid currentUserId, string changesMadeBy)
        {
            try
            {
                foreach (var billComCustomer in customerList.response_data)
                {
                    try
                    {
                        string billAddress1 = billComCustomer.billAddress1;
                        string billAddress2 = billComCustomer.billAddress2;
                        string billAddress3 = billComCustomer.billAddress3;
                        string billAddress4 = billComCustomer.billAddress4;

                        string address = string.Join(", ", new[] { billAddress1, billAddress2, billAddress3, billAddress4 }
                                                      .Where(addr => !string.IsNullOrEmpty(addr)));


                        Rogue.Common.DBModels.Customer customer = db.Customer.FirstOrDefault(p => p.CustomerName.ToLower() == billComCustomer.name.ToLower());
                        if (customer != null)
                        {
                            customer.BillComId = billComCustomer.id;
                            customer.UpdatedBy = currentUserId;
                            customer.UpdatedDate = DateTime.Now.ToUniversalTime();
                            customer.Status = billComCustomer.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive;
                            customer.BillComId = billComCustomer.id;
                            customer.CustomerName = billComCustomer.name;
                            customer.Description = billComCustomer.description;
                            customer.Phone = billComCustomer.phone;
                            customer.Email = billComCustomer.email;
                            customer.Address = address;
                            customer.ZipCode = billComCustomer.billAddressZip;
                            customer.CityId = !string.IsNullOrEmpty(billComCustomer.billAddressCity) ? GetCityIdByName(billComCustomer.billAddressCity) : null;
                            customer.StateId = !string.IsNullOrEmpty(billComCustomer.billAddressState) ? GetStateIdByNameOrAbbreviation(billComCustomer.billAddressState) : null;
                            customer.FaxNumber = billComCustomer.fax;
                            customer.CustomerSalesTaxTypeId = (int)CustomerSalesTaxTypeEnum.CustomerLocation;
                            customer.BillComPaymentTermId = billComCustomer.paymentTermId;
                            db.Entry(customer).State = EntityState.Modified;
                        }
                        else
                        {
                            Rogue.Common.DBModels.Customer newCustomer = new Rogue.Common.DBModels.Customer
                            {
                                CreatedBy = currentUserId,
                                CreatedDate = billComCustomer.createdTime.ToUniversalTime(),
                                UpdatedDate = billComCustomer.updatedTime.ToUniversalTime(),
                                Status = billComCustomer.isActive == "1" ? (int)StatusEnum.Active : (int)StatusEnum.InActive,
                                BillComId = billComCustomer.id,
                                CustomerName = billComCustomer.name,
                                Description = billComCustomer.description,
                                Phone = billComCustomer.phone,
                                Email = billComCustomer.email,
                                Address = address,
                                ZipCode = billComCustomer.billAddressZip,
                                CityId = !string.IsNullOrEmpty(billComCustomer.billAddressCity) ? GetCityIdByName(billComCustomer.billAddressCity) : null,
                                StateId = !string.IsNullOrEmpty(billComCustomer.billAddressState) ? GetStateIdByNameOrAbbreviation(billComCustomer.billAddressState) : null,
                                FaxNumber = billComCustomer.fax,
                                CustomerSalesTaxTypeId = (int)CustomerSalesTaxTypeEnum.CustomerLocation,
                                BillComPaymentTermId = billComCustomer.paymentTermId,
                                PaymentCycleId = !string.IsNullOrEmpty(billComCustomer.paymentTermId) ? GetPaymentTermIdByBillComId(billComCustomer.paymentTermId) : (Guid?)null
                            };
                            db.Customer.Add(newCustomer);

                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository SavePeriodicBulkCustomerData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SavePeriodicBulkCustomerData: {ex}");
                throw;
            }
            //}
        }
        #endregion

        #region Sync Bill Dot Com Bill Approvers   - V2
        public async Task<ApiResponseModel> SyncBillDotComBillApprovers(Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var billCombillsList = (from poi in db.PurchaseOrderInvoices
                                            where !string.IsNullOrEmpty(poi.BillComId)
                                            select new
                                            {
                                                poi.BillComId,
                                                poi.InvoiceId
                                            }
                                           ).ToList();
                    if (billCombillsList != null && billCombillsList.Count > 0)
                    {
                        ////int maxRecord = 99;
                        ////int currentPage = 1;
                        ////string nextPageValue = "";
                        BillComApprover dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        foreach (var billdata in billCombillsList)
                        {
                            try
                            {
                                string url = bcSetting.AppEnvironment == "Sandbox"
                                   ? $"{bcSetting.BaseApiUrlSandBox}ListApprovers.json"
                                   : $"{bcSetting.BaseApiUrlProduction}ListApprovers.json";


                                dataValue = new BillComApprover
                                {
                                    objectId = billdata.BillComId,
                                    entity = "Bill",
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                {
                                                {  "devKey",bcSetting.DeveloperKey },
                                                {  "sessionId",bcSetting.SessionId },
                                                {  "data", dataValueJson   }
                                };

                                using (HttpClient client = new HttpClient())
                                {
                                    var content = new FormUrlEncodedContent(payload);
                                    //Sending POST request
                                    HttpResponseMessage response = await client.PostAsync(url, content);

                                    //Handling response
                                    string responseBody = await response.Content.ReadAsStringAsync();
                                    if (response.IsSuccessStatusCode)
                                    {
                                        var respaginatedlist = JsonConvert.DeserializeObject<BillcomBillApproverResponse>(responseBody.ToString());
                                        if (respaginatedlist != null && respaginatedlist.response_status == 0 && respaginatedlist.response_data != null)
                                        {
                                            foreach (var billComApprovers in respaginatedlist.response_data)
                                            {
                                                await SavePOInvoiceApprovers(billdata.InvoiceId, billComApprovers);
                                            }
                                            ////nextPageValue = maxRecord.ToString();
                                            ////currentPage++;
                                        }
                                        else if (respaginatedlist != null && respaginatedlist.response_status == 1)
                                        {
                                            isErrorOccurred = true;
                                            _logger.LogError($"BillDotComRepository SyncBillDotComBillApprovers - {responseBody.ToString()} ");
                                            //hasMoreRecords = false;
                                            continue;
                                        }
                                    }
                                    else
                                    {
                                        string errorContent = await response.Content.ReadAsStringAsync();
                                        isErrorOccurred = true;
                                        _logger.LogError($"BillDotComRepository SyncBillDotComBillApprovers - {responseBody.ToString()} ");
                                        continue;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError($"BillDotComRepository SyncBillDotComBillApprovers - {ex} ");
                            }
                        }
                        res.Message = $"Bill approvers sycned from Bill.com successfully.";
                    }
                    else
                    {
                        res.Code = (int)HttpStatusCode.NotFound;
                        res.Message = CommonString.NoRecordFound;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComBillApprovers - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        public async Task<bool> SyncPeriodicBillDotComBillApprovers(BillDotComSettingModel bcSetting, PurchaseOrderInvoices billdata)
        {
            try
            {

                if (bcSetting != null)
                {


                    if (billdata != null)
                    {
                        BillComApprover dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        try
                        {
                            string url = bcSetting.AppEnvironment == "Sandbox"
                               ? $"{bcSetting.BaseApiUrlSandBox}ListApprovers.json"
                               : $"{bcSetting.BaseApiUrlProduction}ListApprovers.json";


                            dataValue = new BillComApprover
                            {
                                objectId = billdata.BillComId,
                                entity = "Bill",
                            };

                            dataValueJson = JsonConvert.SerializeObject(dataValue);
                            payload = new Dictionary<string, string>
                                {
                                                {  "devKey",bcSetting.DeveloperKey },
                                                {  "sessionId",bcSetting.SessionId },
                                                {  "data", dataValueJson   }
                                };

                            using (HttpClient client = new HttpClient())
                            {
                                var content = new FormUrlEncodedContent(payload);
                                //Sending POST request
                                HttpResponseMessage response = await client.PostAsync(url, content);

                                //Handling response
                                string responseBody = await response.Content.ReadAsStringAsync();
                                if (response.IsSuccessStatusCode)
                                {
                                    var respaginatedlist = JsonConvert.DeserializeObject<BillcomBillApproverResponse>(responseBody.ToString());
                                    if (respaginatedlist != null && respaginatedlist.response_status == 0 && respaginatedlist.response_data != null)
                                    {
                                        await DeletePurchaseOrderInvoiceApprovers(billdata.BillComId);
                                        foreach (var billComApprovers in respaginatedlist.response_data)
                                        {
                                            await SavePOInvoiceApprovers(billdata.InvoiceId, billComApprovers);
                                        }
                                    }
                                    else if (respaginatedlist != null && respaginatedlist.response_status == 0)
                                    {
                                        await DeletePurchaseOrderInvoiceApprovers(billdata.BillComId);
                                    }
                                    else if (respaginatedlist != null && respaginatedlist.response_status == 1)
                                    {
                                        _logger.LogError($"BillDotComRepository SyncBillDotComBillApprovers - {responseBody.ToString()} ");
                                    }
                                }
                                else
                                {
                                    string errorContent = await response.Content.ReadAsStringAsync();
                                    _logger.LogError($"BillDotComRepository SyncBillDotComBillApprovers - {responseBody.ToString()} ");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"BillDotComRepository SyncBillDotComBillApprovers - {ex} ");
                        }



                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SyncBillDotComBillApprovers - {ex}");
                return false;
            }
            return true;
        }
        private async Task<bool> DeletePurchaseOrderInvoiceApprovers(string billComId)
        {
            try
            {
                List<PurchaseOrderInvoiceApprovers> list = await db.PurchaseOrderInvoiceApprovers.Where(s => s.BillcomBillid == billComId).ToListAsync();
                if (list.Count > 0)
                {
                    db.PurchaseOrderInvoiceApprovers.RemoveRange(list);
                    db.SaveChanges();
                }
            }
            catch
            {


            }
            return true;
        }
        private async System.Threading.Tasks.Task SavePOInvoiceApprovers(Guid poInvId, BillcomApprover billComApprovers)
        {
            try
            {
                var IsExist = db.PurchaseOrderInvoiceApprovers.Any(p => !string.IsNullOrEmpty(p.BillComId) && p.BillComId.ToLower() == billComApprovers.id.ToLower());
                if (!IsExist)
                {
                    PurchaseOrderInvoiceApprovers approver = new PurchaseOrderInvoiceApprovers()
                    {
                        Id = Guid.NewGuid(),
                        POInvoiceId = poInvId,
                        BillComId = billComApprovers.id,
                        BillcomEntity = billComApprovers.entity,
                        BillcomBillid = billComApprovers.billId,
                        BillcomUserId = billComApprovers.usersId,
                        BillcomActionUsersId = billComApprovers.actionUsersId,
                        BillcomReplacedUsersId = billComApprovers.replacedUsersId,
                        BillcomSortOrder = billComApprovers.sortOrder,
                        BillcomStatus = !string.IsNullOrEmpty(billComApprovers.status) ? Convert.ToInt16(billComApprovers.status) : 0,
                        BillcomStatusChangeDate = !string.IsNullOrEmpty(billComApprovers.statusChangedDate) ? Convert.ToDateTime(billComApprovers.statusChangedDate).ToUniversalTime() : (DateTime?)null,
                        BillcomLastReminderDate = !string.IsNullOrEmpty(billComApprovers.lastReminderDate) ? Convert.ToDateTime(billComApprovers.lastReminderDate).ToUniversalTime() : (DateTime?)null,
                        BillcomIsActive = !string.IsNullOrEmpty(billComApprovers.isActive) ? Convert.ToInt16(billComApprovers.isActive) : 0,
                        BillcomUsersIdType = billComApprovers.usersIdType,
                        BillcomApproverSource = billComApprovers.approverSource,
                        BillcomDenyMessage = billComApprovers.denyMessage,
                        BillcomDenyReason = billComApprovers.denyReason,
                        BillcomUpdatedBy = billComApprovers.updatedBy,
                    };
                    db.PurchaseOrderInvoiceApprovers.Add(approver);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository SavePOInvoiceApprovers : {ex}");
            }
        }

        #endregion

        public long? GetCityIdByName(string name)
        {
            long? cityId = db.CityMaster.Where(p => p.CityName.ToLower() == name.ToLower()).FirstOrDefault()?.CityId;
            if (cityId != null)
                return cityId.Value;
            else
                return null;
        }
        public string GetCountryNameById(long id)
        {
            string countryName = db.CountryMaster.Where(p => p.CountryId == id).FirstOrDefault()?.CountryName;
            if (!string.IsNullOrEmpty(countryName))
                return countryName;
            else
                return null;
        }

        public long? GetStateIdByName(string name)
        {
            long? stateId = db.StateMaster.Where(p => p.StateName.ToLower() == name.ToLower()).FirstOrDefault()?.StateId;
            if (stateId != null)
                return stateId.Value;
            else
                return null;
        }

        public string GetCityNameById(long Id)
        {
            string cityName = db.CityMaster.Where(p => p.CityId == Id).FirstOrDefault()?.CityName;
            if (!string.IsNullOrEmpty(cityName))
                return cityName;
            else
                return null;
        }

        public string GetStateNameById(long Id)
        {
            string stateName = db.StateMaster.Where(p => p.StateId == Id).FirstOrDefault()?.StateName;
            if (!string.IsNullOrEmpty(stateName))
                return stateName;
            else
                return null;
        }

        public long? GetStateIdByNameOrAbbreviation(string abbreviation)
        {
            long? stateId = db.StateMaster.Where(p => p.StateName.ToLower() == abbreviation.ToLower() || p.Abbreviation.ToLower() == abbreviation.ToLower()).FirstOrDefault()?.StateId;
            if (stateId != null)
                return stateId.Value;
            else
                return null;
        }


        //For Different location specify location, also from billcomid it will get id
        public Guid? GetPaymentMethodIdByName(string name, string paymentLocationName, Guid currentUserId, string changesMadeBy, string billComId = null)
        {
            Guid? id = (from ru in db.EquipmentPaymentMethod
                        join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                        where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == paymentLocationName &&
                              ru.PaymentMethodName != null
                              && (ru.PaymentMethodName.ToLower() == name.ToLower() || ru.BillComId == billComId)
                        select ru.EquipmentPaymentId).FirstOrDefault();
            if (id != null && id != Guid.Empty)
                return id.Value;
            else
            {     // Insert new method
                var locid = db.PaymentLocationMaster.Where(p => p.PaymentLocationName == paymentLocationName).FirstOrDefault()?.Id;

                EquipmentPaymentMethod equipmentPaymentMethod = new EquipmentPaymentMethod
                {
                    EquipmentPaymentId = Guid.NewGuid(),
                    CreatedBy = currentUserId,
                    CreatedDate = DateTime.Now,
                    Status = (int)StatusEnum.Active,
                    LocationId = locid,
                    PaymentMethodName = name.Trim(),
                    ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                    ApprovedBy = changesMadeBy,
                    BillComId = billComId
                };
                db.EquipmentPaymentMethod.Add(equipmentPaymentMethod);
                db.SaveChanges();

                return equipmentPaymentMethod.EquipmentPaymentId;
            }
        }


        public long GetVendorIdByBillComId(string billComId)
        {
            long? id = db.VendorMaster.Where(p => p.BillcomVendorId == billComId).FirstOrDefault()?.Id;
            if (id != null)
                return id.Value;
            else
                return 0;
        }

        public Guid GetPaymentTermIdByBillComId(string billComId)
        {
            Guid? id = db.PaymentTerms.Where(p => p.billComId == billComId).FirstOrDefault()?.id;
            if (id != null && id != Guid.Empty)
                return id.Value;
            else
                return Guid.Empty;
        }

        public long? GetLocationIdByBillComId(string billComId)
        {
            long? id = db.BranchLocation.Where(p => p.BillComId == billComId).FirstOrDefault()?.BranchId;
            if (id != null)
                return id.Value;
            else
                return null;
        }

        public long? GetCustomerIdByBillComId(string billComId)
        {
            long? id = db.Customer.Where(p => p.BillComId == billComId).FirstOrDefault()?.CustomerId;
            if (id != null)
                return id.Value;
            else
                return null;
        }

        public long? GetItemClassIdByBillComId(string billComId)
        {
            long? id = db.ItemClass.Where(p => p.BillComId == billComId).FirstOrDefault()?.ItemClassId;
            if (id != null)
                return id.Value;
            else
                return null;
        }

        public Guid GetGlCodeIdByBillComId(string billComId)
        {
            Guid? id = db.EquipmentGLCode.Where(p => p.BillComId == billComId).FirstOrDefault()?.EquipmentGLCodeId;
            if (id != null && id != Guid.Empty)
                return id.Value;
            else
                return Guid.Empty;
        }

        public VendorMasterViewModel GetVendorBillingAddressById(long vendorId)
        {
            try
            {
                var vendor = (from p in db.VendorMaster
                              join sm in db.StateMaster on p.BillingAddressStateId equals sm.StateId into aa
                              from stm in aa.DefaultIfEmpty()
                              join cm in db.CountyMaster on p.BillingAddressCountyId equals cm.CountyId into bb
                              from cunty in bb.DefaultIfEmpty()
                              join cts in db.CityMaster on p.BillingAddressCityId equals cts.CityId into cc
                              from ctymstr in cc.DefaultIfEmpty()
                              where p.Id == vendorId
                              select new VendorMasterViewModel
                              {
                                  BillingAddress = p.BillingAddress,
                                  BillingAddressState = stm.StateName == null ? "" : stm.StateName,
                                  BillingAddressCountyName = cunty.CountyName == null ? "" : cunty.CountyName,
                                  BillingAddressCity = ctymstr.CityName == null ? "" : ctymstr.CityName,
                                  BillingAddressZipCode = p.BillingAddressZipCode,
                                  VendorName = p.VendorName
                              }).FirstOrDefault();
                if (vendor != null)
                    return vendor;
                else
                    return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepo GetVendorBillingAddressById - {ex}");
                return null;
            }

        }


        public VendorMasterViewModel GetVendorBillingAddressByBillComVedorId(string billComId)
        {
            try
            {
                var vendor = (from p in db.VendorMaster
                              join sm in db.StateMaster on p.BillingAddressStateId equals sm.StateId into aa
                              from stm in aa.DefaultIfEmpty()
                              join cm in db.CountyMaster on p.BillingAddressCountyId equals cm.CountyId into bb
                              from cunty in bb.DefaultIfEmpty()
                              join cts in db.CityMaster on p.BillingAddressCityId equals cts.CityId into cc
                              from ctymstr in cc.DefaultIfEmpty()
                              where !string.IsNullOrEmpty(p.BillcomVendorId) &&
                                    p.BillcomVendorId.ToLower() == billComId.ToLower()
                              select new VendorMasterViewModel
                              {
                                  BillingAddress = p.BillingAddress,
                                  BillingAddressState = stm.StateName == null ? "" : stm.StateName,
                                  BillingAddressCountyName = cunty.CountyName == null ? "" : cunty.CountyName,
                                  BillingAddressCity = ctymstr.CityName == null ? "" : ctymstr.CityName,
                                  BillingAddressZipCode = p.BillingAddressZipCode,
                                  VendorName = p.VendorName
                              }).FirstOrDefault();
                if (vendor != null)
                    return vendor;
                else
                    return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepo GetVendorBillingAddressById - {ex}");
                return null;
            }

        }

        public Guid GetInvoiceIdBillComId(string billComId)
        {
            Guid? invoiceId = db.PurchaseOrderInvoices.Where(p => !string.IsNullOrEmpty(p.BillComId) && p.BillComId == billComId).FirstOrDefault()?.InvoiceId;
            if (invoiceId != null && invoiceId != Guid.Empty)
                return invoiceId.Value;
            else
                return Guid.Empty;
        }


        public Guid GetAccountTypeIdByBillComId(string billComId)
        {
            Guid? id = db.AccountTypeMaster.Where(p => p.BillComId == billComId).FirstOrDefault()?.AccountTypeId;
            if (id != null && id != Guid.Empty)
                return id.Value;
            else
                return Guid.Empty;
        }

        #region InsertPeriodicallyBills  - V2
        public async Task<bool> InsertPeriodicallyBills()
        {
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    List<string> billComIds = new List<string>();
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var lastSyncsRecordsCreatedDate = db.PurchaseOrderInvoices.Where(p => !string.IsNullOrEmpty(p.BillComId)).OrderByDescending(p => p.CreatedDate).Select(p => p.CreatedDate).FirstOrDefault();
                    if (lastSyncsRecordsCreatedDate == null)
                    {
                        lastSyncsRecordsCreatedDate = DateTime.MinValue;
                    }
                    var superadminuser = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a).FirstOrDefault();

                    var fomattedCreatedDate = lastSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";
                    //var fomattedCreatedDate = lastSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff");

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {

                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/Bill.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/Bill.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true,
                                    showAudit = true

                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/Bill.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/Bill.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true,
                                        showAudit = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedlist = JsonConvert.DeserializeObject<BillComBillListResponse>(responseBody.ToString());
                                if (respaginatedlist != null && respaginatedlist.response_data.Any())
                                {
                                    billComIds.AddRange(respaginatedlist.response_data.Select(s => s.id));
                                    nextPageValue = maxRecord.ToString();
                                    await InsertPeriodicallyBillData(respaginatedlist, bcSetting, superadminuser);
                                    currentPage++;
                                }
                                else
                                {
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                _logger.LogError($"BillDotComRepository InsertPeriodicallyBills - {errorContent.ToString()}");
                                isErrorOccurred = true;
                                hasMoreRecords = false;
                            }
                        }

                    }
                    if (billComIds.Any())
                    {
                        var PurchaseOrderInvoices = await db.PurchaseOrderInvoices.Where(p => !string.IsNullOrEmpty(p.BillComId) && billComIds.Any(s => s == p.BillComId)).ToListAsync();
                        foreach (var item in billComIds)
                        {
                            PurchaseOrderInvoices billCom = new PurchaseOrderInvoices();
                            billCom = PurchaseOrderInvoices.FirstOrDefault(s => s.BillComId == item);

                            await InsertPeriodicallyBillAttachment(item, bcSetting, billCom);

                            await SyncPeriodicBillDotComBillApprovers(bcSetting, billCom);

                            //await SyncPeriodicBillDotComBillNotes(billCom, superadminuser.ID, superadminuser.UserName, bcSetting);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository InsertPeriodicallyBills - {ex}");
                return false;
            }
            return true;
        }

        #region Periodically Insert Bills
        private async Task<bool> InsertPeriodicallyBillData(BillComBillListResponse list, BillDotComSettingModel bcsettings, Rogue.Common.DBModels.User superAdminUser)
        {
            try
            {

                string format = "yyyy-MM-dd";

                List<int> billComPaymentspendings = new List<int>()
                {
                     (int)BillComPaymentStatus.Open,
                     (int)BillComPaymentStatus.Scheduled,
                     (int)BillComPaymentStatus.InProgress
                };

                // Initialize lists for bulk insertion
                var billlist = new List<PurchaseOrderInvoices>();
                var billlineItemList = new List<PurchaseOrderInvoiceDetail>();
                foreach (var bill in list.response_data)
                {
                    using (RogueDbContext roguedb = new RogueDbContext())
                    {
                        var IsBillExist = roguedb.PurchaseOrderInvoices.Any(p => !string.IsNullOrEmpty(p.BillComId) && p.BillComId.ToLower() == bill.id.ToLower());
                        if (!IsBillExist)
                        {
                            var billPaymentStatus = !string.IsNullOrEmpty(bill.paymentStatus) ? int.Parse(bill.paymentStatus) : (int?)null;
                            int OurBillPaymentStatus = (int)BillPaidStatusEnum.Pending;
                            if (billPaymentStatus.HasValue)
                            {
                                if (billComPaymentspendings.Contains(billPaymentStatus.Value))
                                    OurBillPaymentStatus = (int)BillPaidStatusEnum.Pending;
                                else if (billPaymentStatus == (int)BillComPaymentStatus.PartialPayment)
                                    OurBillPaymentStatus = (int)BillPaidStatusEnum.PartiallyPaid;
                                else if (billPaymentStatus == (int)BillComPaymentStatus.PaidInFull)
                                    OurBillPaymentStatus = (int)BillPaidStatusEnum.Paid;
                            }


                            // Map all fields for BillBillCom
                            PurchaseOrderInvoices billCom = new PurchaseOrderInvoices
                            {
                                InvoiceId = Guid.NewGuid(),
                                CreatedBy = superAdminUser.ID,
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                ApprovedBy = superAdminUser.FirstName + "" + superAdminUser.LastName,
                                BillComId = bill.id,
                                Status = !string.IsNullOrEmpty(bill.isActive) ? int.Parse(bill.isActive) : (int)StatusEnum.Active,
                                BillComVendorId = bill.vendorId,
                                VendorId = GetVendorIdByBillComId(bill.vendorId),
                                InvoiceNo = bill.invoiceNumber,
                                BillComApprovalStatus = bill.approvalStatus,
                                InvoiceDate = DateTime.ParseExact(bill.invoiceDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None),
                                DueDate = DateTime.ParseExact(bill.dueDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None),
                                GlPostingDate = DateTime.ParseExact(bill.glPostingDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None),
                                SubTotal = bill.amount.Value,
                                GrandTotal = bill.amount.Value,
                                ScheduledAmount = bill.scheduledAmount,
                                PaidAmount = bill.paidAmount,
                                DueAmount = bill.dueAmount,
                                CreditAmount = bill.creditAmount,
                                PaymentStatus = bill.paymentStatus,
                                UiPaymentStatus = bill.uiPaymentStatus,
                                BillDescription = bill.description,
                                PONumberBillCom = bill.poNumber,
                                CreatedDate = bill.createdTime.ToUniversalTime(),
                                UpdatedDate = bill.updatedTime.ToUniversalTime(),
                                BillComPaymentTermId = bill.paymentTermId,
                                PaymentCycleId = GetPaymentTermIdByBillComId(bill.paymentTermId),
                                HasAutoPay = bill.hasAutoPay,
                                EBillCreated = bill.eBillCreated,
                                BillComChartOfAccountId = bill.chartOfAccountId,
                                GLCodeId = !string.IsNullOrEmpty(bill.chartOfAccountId) ? GetGlCodeIdByBillComId(bill.chartOfAccountId) : (Guid?)null,
                                BillComLocationId = bill.locationId,
                                LocationId = !string.IsNullOrEmpty(bill.locationId) ? GetLocationIdByBillComId(bill.locationId) : null,
                                actgClassId = bill.actgClassId,
                                ItemClassId = !string.IsNullOrEmpty(bill.actgClassId) ? GetLocationIdByBillComId(bill.actgClassId) : null,
                                Source = bill.source,
                                NumApprPolicyEx = bill.numApprPolicyEx,
                                IsUseThisExpenseDescription = bill.useBillDesc,
                                Is1099MissingBill = bill.is1099MissingBill,
                                DefaultInvoiceNumber = bill.defaultInvoiceNumber,
                                IsAutoSaved = bill.isAutoSaved,
                                LastPaymentDate = !string.IsNullOrEmpty(bill.lastPaymentDate) ? DateTime.ParseExact(bill.lastPaymentDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None) : (DateTime?)null,
                                FullPaymentDate = !string.IsNullOrEmpty(bill.fullPaymentDate) ? DateTime.ParseExact(bill.fullPaymentDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None) : (DateTime?)null,
                                hasLinkedPurchaseOrders = bill.hasLinkedPurchaseOrders,
                                MultipleBillLineItems = bill.multipleBillLineItems,
                                BillComCreatedBy = bill.createdBy,
                                BillPaymentStatus = OurBillPaymentStatus
                            };
                            var vendorAddress = GetVendorBillingAddressById(billCom.VendorId);
                            if (vendorAddress != null)
                            {
                                string billingAddress = String.Join(" ",
                                                                    vendorAddress.BillingAddress,
                                                                    vendorAddress.BillingAddressState,
                                                                    vendorAddress.BillingAddressCountyName,
                                                                    vendorAddress.BillingAddressCity).Trim();

                                if (!string.IsNullOrEmpty(vendorAddress.BillingAddressZipCode))
                                {
                                    billingAddress += " - " + vendorAddress.BillingAddressZipCode;
                                }
                                billCom.BillingAddress = billingAddress;
                                billCom.VendorName = vendorAddress.VendorName == null ? string.Empty : vendorAddress.VendorName;
                            }
                            else
                            {
                                billCom.BillingAddress = string.Empty;
                                billCom.VendorName = string.Empty;
                            }
                            billlist.Add(billCom);


                            // Map all fields for each line item if available
                            if (bill.billLineItems != null)
                            {
                                foreach (var lineItem in bill.billLineItems)
                                {
                                    PurchaseOrderInvoiceDetail billLineItem = new PurchaseOrderInvoiceDetail
                                    {
                                        InvoiceDetailId = Guid.NewGuid(),
                                        InvoiceId = billCom.InvoiceId,
                                        BillComLineItemId = lineItem.id,
                                        BillComBillId = lineItem.billId,
                                        Total = lineItem.amount.HasValue ? lineItem.amount.Value : 0,
                                        BillComChartOfAccountId = lineItem.chartOfAccountId,
                                        GLCodeId = !string.IsNullOrEmpty(lineItem.chartOfAccountId) ? GetGlCodeIdByBillComId(lineItem.chartOfAccountId) : (Guid?)null,
                                        BillComLocationId = lineItem.locationId,
                                        LocationId = !string.IsNullOrEmpty(lineItem.locationId) ? GetLocationIdByBillComId(lineItem.locationId) : null,
                                        BillComCustomerId = lineItem.customerId,
                                        CustomerId = !string.IsNullOrEmpty(lineItem.customerId) ? GetLocationIdByBillComId(lineItem.customerId) : null,
                                        JobBillable = lineItem.jobBillable,
                                        Note = bill.useBillDesc == true ? bill.description : lineItem.description,
                                        CreatedDate = lineItem.createdTime.ToUniversalTime(),
                                        UpdatedDate = lineItem.updatedTime.HasValue ? lineItem.updatedTime.Value.ToUniversalTime() : (DateTime?)null,
                                        LineType = lineItem.lineType,
                                        actgClassId = lineItem.actgClassId,
                                        ItemClassId = !string.IsNullOrEmpty(lineItem.actgClassId) ? GetLocationIdByBillComId(lineItem.actgClassId) : null,
                                        LineOrder = lineItem.lineOrder,
                                        IsReportable = lineItem.isReportable
                                    };
                                    billlineItemList.Add(billLineItem);
                                }
                            }
                        }
                    }
                }

                //Bulk insert BillBillCom records
                if (billlist.Any())
                {
                    db.PurchaseOrderInvoices.AddRange(billlist);
                }

                // Bulk insert BillLineItemBillCom records
                if (billlineItemList.Any())
                {
                    db.PurchaseOrderInvoiceDetail.AddRange(billlineItemList);
                }

                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository InsertPeriodicallyBillData : {ex}");
                return false;
                //throw;
            }
            return true;
        }

        private async Task<bool> InsertPeriodicallyBillAttachment(string billComBillId, BillDotComSettingModel bcSetting, PurchaseOrderInvoices billdata)
        {
            try
            {
                int maxRecord = 99;
                BillComListOperation dataValue;
                string dataValueJson = "";
                Dictionary<string, string> payload = new Dictionary<string, string>();


                string url = bcSetting.AppEnvironment == "Sandbox"
                   ? $"{bcSetting.BaseApiUrlSandBox}GetDocuments.json"
                   : $"{bcSetting.BaseApiUrlProduction}GetDocuments.json";

                dataValue = new BillComListOperation
                {
                    start = 0,
                    max = maxRecord,
                    id = billComBillId
                };

                dataValueJson = JsonConvert.SerializeObject(dataValue);
                payload = new Dictionary<string, string>
                                {
                                                {  "devKey",bcSetting.DeveloperKey },
                                                {  "sessionId",bcSetting.SessionId },
                                                {  "data", dataValueJson   }
                                };

                using (HttpClient client = new HttpClient())
                {
                    var content = new FormUrlEncodedContent(payload);
                    //Sending POST request
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    //Handling response
                    string responseBody = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        var respaginatedlist = JsonConvert.DeserializeObject<BillComBillAttachementsResponse>(responseBody.ToString());
                        if (respaginatedlist != null && respaginatedlist.response_status == 0 && respaginatedlist.response_data != null && respaginatedlist.response_data.documents.Any())
                        {
                            await POInvoiceAtatchementDelete(billComBillId);
                            foreach (var billComDocuments in respaginatedlist.response_data.documents)
                            {
                                await SavePOInvoiceAtatchement(bcSetting, billdata, billComDocuments);
                            }
                        }
                        else if (respaginatedlist != null && respaginatedlist.response_status == 0)
                        {
                            await POInvoiceAtatchementDelete(billComBillId);
                        }
                        else if (respaginatedlist != null && respaginatedlist.response_status == 1)
                        {
                            _logger.LogError($"BillDotComRepository InsertPeriodicallyBillAttachement - {responseBody.ToString()} ");
                        }
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        _logger.LogError($"BillDotComRepository InsertPeriodicallyBillAttachement - {responseBody.ToString()} ");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository InsertPeriodicallyBillAttachement - {ex} ");
                return false;
            }
            return true;
        }

        #endregion

        #endregion


        #region UpdatePeriodicallyBills  - V2
        public async Task<bool> UpdatePeriodicallyBills()
        {
            try
            {
                List<string> billComIds = new List<string>();
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var lastSyncsRecordsCreatedDate = db.PurchaseOrderInvoices.Where(p => !string.IsNullOrEmpty(p.BillComId)).Select(p => p.CreatedDate).Max();
                    if (lastSyncsRecordsCreatedDate == null)
                    {
                        lastSyncsRecordsCreatedDate = DateTime.MinValue;
                    }
                    var superadminuser = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a).FirstOrDefault();

                    var fomattedCreatedDate = lastSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {

                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/Bill.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/Bill.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate },
                                              new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true,
                                    showAudit = true

                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/Bill.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/Bill.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true,
                                        showAudit = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedlist = JsonConvert.DeserializeObject<BillComBillListResponse>(responseBody.ToString());
                                if (respaginatedlist != null && respaginatedlist.response_data.Any())
                                {
                                    nextPageValue = maxRecord.ToString();
                                    billComIds.AddRange(respaginatedlist.response_data.Select(s => s.id));
                                    await UpdatePeriodicallyBillData(respaginatedlist, bcSetting, superadminuser);
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                _logger.LogError($"BillDotComRepository UpdatePeriodicallyBills - {errorContent.ToString()}");
                                isErrorOccurred = true;
                                hasMoreRecords = false;
                            }
                        }
                    }

                    if (billComIds.Any())
                    {
                        var PurchaseOrderInvoices = await db.PurchaseOrderInvoices.Where(p => !string.IsNullOrEmpty(p.BillComId) && billComIds.Any(s => s == p.BillComId)).ToListAsync();
                        foreach (var item in billComIds)
                        {
                            PurchaseOrderInvoices billCom = new PurchaseOrderInvoices();
                            billCom = PurchaseOrderInvoices.FirstOrDefault(s => s.BillComId == item);

                            await InsertPeriodicallyBillAttachment(item, bcSetting, billCom);

                            await SyncPeriodicBillDotComBillApprovers(bcSetting, billCom);

                            //await SyncPeriodicBillDotComBillNotes(billCom, superadminuser.ID, superadminuser.UserName, bcSetting);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository UpdatePeriodicallyBills - {ex}");
                return false;
            }
            return true;
        }

        #region Periodically Update Bills
        private async Task<bool> UpdatePeriodicallyBillData(BillComBillListResponse list, BillDotComSettingModel bcsettings, Rogue.Common.DBModels.User superAdminUser)
        {
            try
            {
                string format = "yyyy-MM-dd";

                List<int> billComPaymentspendings = new List<int>()
                {
                      (int)BillComPaymentStatus.Open,
                      (int)BillComPaymentStatus.Scheduled,
                      (int)BillComPaymentStatus.InProgress
                };

                //using (RogueDbContext roguedb = new RogueDbContext())
                //{
                foreach (var bill in list.response_data)
                {
                    try
                    {
                        var billCom = await db.PurchaseOrderInvoices.Where(p => !string.IsNullOrEmpty(p.BillComId) && p.BillComId.ToLower() == bill.id.ToLower()).FirstOrDefaultAsync();
                        if (billCom != null)
                        {
                            var billPaymentStatus = !string.IsNullOrEmpty(bill.paymentStatus) ? int.Parse(bill.paymentStatus) : (int?)null;
                            int OurBillPaymentStatus = (int)BillPaidStatusEnum.Pending;
                            if (billPaymentStatus.HasValue)
                            {
                                if (billComPaymentspendings.Contains(billPaymentStatus.Value))
                                    OurBillPaymentStatus = (int)BillPaidStatusEnum.Pending;
                                else if (billPaymentStatus == (int)BillComPaymentStatus.PartialPayment)
                                    OurBillPaymentStatus = (int)BillPaidStatusEnum.PartiallyPaid;
                                else if (billPaymentStatus == (int)BillComPaymentStatus.PaidInFull)
                                    OurBillPaymentStatus = (int)BillPaidStatusEnum.Paid;
                            }


                            // roguedb.Entry(billCom).State = EntityState.Modified;
                            db.Entry(billCom).State = EntityState.Modified;
                            billCom.CreatedBy = superAdminUser.ID;
                            billCom.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                            billCom.ApprovedBy = superAdminUser.FirstName + "" + superAdminUser.LastName;
                            billCom.Status = !string.IsNullOrEmpty(bill.isActive) ? int.Parse(bill.isActive) : (int)StatusEnum.Active;
                            billCom.BillComVendorId = bill.vendorId;
                            billCom.VendorId = GetVendorIdByBillComId(bill.vendorId);
                            billCom.InvoiceNo = bill.invoiceNumber;
                            billCom.BillComApprovalStatus = bill.approvalStatus;
                            billCom.InvoiceDate = DateTime.ParseExact(bill.invoiceDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            billCom.DueDate = DateTime.ParseExact(bill.dueDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            billCom.GlPostingDate = DateTime.ParseExact(bill.glPostingDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            billCom.SubTotal = bill.amount.Value;
                            billCom.GrandTotal = bill.amount.Value;
                            billCom.ScheduledAmount = bill.scheduledAmount;
                            billCom.PaidAmount = bill.paidAmount;
                            billCom.DueAmount = bill.dueAmount;
                            billCom.CreditAmount = bill.creditAmount;
                            billCom.PaymentStatus = bill.paymentStatus;
                            billCom.UiPaymentStatus = bill.uiPaymentStatus;
                            billCom.BillDescription = bill.description;
                            billCom.PONumberBillCom = bill.poNumber;
                            billCom.CreatedDate = bill.createdTime.ToUniversalTime();
                            billCom.UpdatedDate = bill.updatedTime.ToUniversalTime();
                            billCom.BillComPaymentTermId = bill.paymentTermId;
                            billCom.PaymentCycleId = GetPaymentTermIdByBillComId(bill.paymentTermId);
                            billCom.HasAutoPay = bill.hasAutoPay;
                            billCom.EBillCreated = bill.eBillCreated;
                            billCom.BillComChartOfAccountId = bill.chartOfAccountId;
                            billCom.GLCodeId = !string.IsNullOrEmpty(bill.chartOfAccountId) ? GetGlCodeIdByBillComId(bill.chartOfAccountId) : (Guid?)null;
                            billCom.BillComLocationId = bill.locationId;
                            billCom.LocationId = !string.IsNullOrEmpty(bill.locationId) ? GetLocationIdByBillComId(bill.locationId) : null;
                            billCom.actgClassId = bill.actgClassId;
                            billCom.LocationId = !string.IsNullOrEmpty(bill.actgClassId) ? GetLocationIdByBillComId(bill.actgClassId) : null;
                            billCom.Source = bill.source;
                            billCom.NumApprPolicyEx = bill.numApprPolicyEx;
                            billCom.IsUseThisExpenseDescription = bill.useBillDesc;
                            billCom.Is1099MissingBill = bill.is1099MissingBill;
                            billCom.DefaultInvoiceNumber = bill.defaultInvoiceNumber;
                            billCom.IsAutoSaved = bill.isAutoSaved;
                            billCom.LastPaymentDate = !string.IsNullOrEmpty(bill.lastPaymentDate) ? DateTime.ParseExact(bill.lastPaymentDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None) : (DateTime?)null;
                            billCom.FullPaymentDate = !string.IsNullOrEmpty(bill.fullPaymentDate) ? DateTime.ParseExact(bill.fullPaymentDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None) : (DateTime?)null;
                            billCom.hasLinkedPurchaseOrders = bill.hasLinkedPurchaseOrders;
                            billCom.MultipleBillLineItems = bill.multipleBillLineItems;
                            billCom.BillComCreatedBy = bill.createdBy;
                            billCom.BillPaymentStatus = OurBillPaymentStatus;

                            var vendorAddress = GetVendorBillingAddressById(billCom.VendorId);
                            if (vendorAddress != null)
                            {

                                string billingAddress = String.Join(" ",
                                                                       vendorAddress.BillingAddress,
                                                                       vendorAddress.BillingAddressState,
                                                                       vendorAddress.BillingAddressCountyName,
                                                                       vendorAddress.BillingAddressCity).Trim();

                                if (!string.IsNullOrEmpty(vendorAddress.BillingAddressZipCode))
                                {
                                    billingAddress += " - " + vendorAddress.BillingAddressZipCode;
                                }
                                billCom.BillingAddress = billingAddress;
                                billCom.VendorName = vendorAddress.VendorName == null ? string.Empty : vendorAddress.VendorName;
                            }
                            else
                            {
                                billCom.BillingAddress = string.Empty;
                                billCom.VendorName = string.Empty;
                            }

                            await db.SaveChangesAsync();
                            // Map all fields for each line item if available
                            if (bill.billLineItems != null)
                            {
                                #region Remove line item record that are remove from bill com

                                //List<PurchaseOrderInvoiceDetail> oldBillLineItems = await db.PurchaseOrderInvoiceDetail.Where(p => p.BillComBillId == bill.id).ToListAsync();
                                List<PurchaseOrderInvoiceDetail> oldBillLineItems = await db.PurchaseOrderInvoiceDetail.Where(p => p.InvoiceId == billCom.InvoiceId).ToListAsync();
                                if (oldBillLineItems != null && oldBillLineItems.Count > 0)
                                {
                                    var mainlineIds = bill.billLineItems.Select(p => p.id).ToList();
                                    if (mainlineIds != null)
                                    {
                                        var removeDeleteRecs = oldBillLineItems.Where(p => !mainlineIds.Contains(p.BillComLineItemId)).ToList();
                                        if (removeDeleteRecs != null && removeDeleteRecs.Count > 0)
                                        {
                                            db.PurchaseOrderInvoiceDetail.RemoveRange(removeDeleteRecs);
                                            await db.SaveChangesAsync();
                                        }
                                    }
                                }

                                #endregion

                                foreach (var lineItem in bill.billLineItems)
                                {
                                    var updateLineItem = oldBillLineItems.Where(p => p.BillComLineItemId == lineItem.id).FirstOrDefault();
                                    if (updateLineItem != null)
                                    {
                                        updateLineItem.BillComLineItemId = lineItem.id;
                                        updateLineItem.BillComBillId = lineItem.billId;
                                        updateLineItem.Total = lineItem.amount.HasValue ? lineItem.amount.Value : 0;
                                        updateLineItem.BillComChartOfAccountId = lineItem.chartOfAccountId;
                                        updateLineItem.GLCodeId = !string.IsNullOrEmpty(lineItem.chartOfAccountId) ? GetGlCodeIdByBillComId(lineItem.chartOfAccountId) : (Guid?)null;
                                        updateLineItem.BillComLocationId = lineItem.locationId;
                                        updateLineItem.LocationId = !string.IsNullOrEmpty(lineItem.locationId) ? GetLocationIdByBillComId(lineItem.locationId) : null;
                                        updateLineItem.BillComCustomerId = lineItem.customerId;
                                        updateLineItem.CustomerId = !string.IsNullOrEmpty(lineItem.customerId) ? GetLocationIdByBillComId(lineItem.customerId) : null;
                                        updateLineItem.JobBillable = lineItem.jobBillable;
                                        updateLineItem.Note = bill.useBillDesc == true ? bill.description : lineItem.description;
                                        updateLineItem.CreatedDate = lineItem.createdTime.ToUniversalTime();
                                        updateLineItem.UpdatedDate = lineItem.updatedTime.HasValue ? lineItem.updatedTime.Value.ToUniversalTime() : (DateTime?)null;
                                        updateLineItem.LineType = lineItem.lineType;
                                        updateLineItem.actgClassId = lineItem.actgClassId;
                                        updateLineItem.ItemClassId = !string.IsNullOrEmpty(lineItem.actgClassId) ? GetLocationIdByBillComId(lineItem.actgClassId) : null;
                                        updateLineItem.LineOrder = lineItem.lineOrder;
                                        updateLineItem.IsReportable = lineItem.isReportable;
                                        db.Entry(updateLineItem).State = EntityState.Modified;
                                    }
                                    else
                                    {
                                        PurchaseOrderInvoiceDetail billLineItem = new PurchaseOrderInvoiceDetail
                                        {
                                            InvoiceDetailId = Guid.NewGuid(),
                                            InvoiceId = billCom.InvoiceId,
                                            BillComLineItemId = lineItem.id,
                                            BillComBillId = lineItem.billId,
                                            Total = lineItem.amount.HasValue ? lineItem.amount.Value : 0,
                                            BillComChartOfAccountId = lineItem.chartOfAccountId,
                                            GLCodeId = !string.IsNullOrEmpty(lineItem.chartOfAccountId) ? GetGlCodeIdByBillComId(lineItem.chartOfAccountId) : (Guid?)null,
                                            BillComLocationId = lineItem.locationId,
                                            LocationId = !string.IsNullOrEmpty(lineItem.locationId) ? GetLocationIdByBillComId(lineItem.locationId) : null,
                                            BillComCustomerId = lineItem.customerId,
                                            CustomerId = !string.IsNullOrEmpty(lineItem.customerId) ? GetLocationIdByBillComId(lineItem.customerId) : null,
                                            JobBillable = lineItem.jobBillable,
                                            Note = bill.useBillDesc == true ? bill.description : lineItem.description,
                                            CreatedDate = lineItem.createdTime.ToUniversalTime(),
                                            UpdatedDate = lineItem.updatedTime.HasValue ? lineItem.updatedTime.Value.ToUniversalTime() : (DateTime?)null,
                                            LineType = lineItem.lineType,
                                            actgClassId = lineItem.actgClassId,
                                            ItemClassId = !string.IsNullOrEmpty(lineItem.actgClassId) ? GetLocationIdByBillComId(lineItem.actgClassId) : null,
                                            LineOrder = lineItem.lineOrder,
                                            IsReportable = lineItem.isReportable,
                                        };
                                        db.PurchaseOrderInvoiceDetail.Add(billLineItem);
                                    }

                                }
                                await db.SaveChangesAsync();
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository UpdatePeriodicallyBillData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }

                await db.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository UpdatePeriodicallyBillData : {ex}");
                return false;
            }
            return true;
        }

        #endregion

        #endregion


        public async Task<ApiResponseModel> InsertPeriodicallyVendors()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var lastSyncsRecordsCreatedDate = db.VendorMaster.Where(p => !string.IsNullOrEmpty(p.BillcomVendorId)).OrderByDescending(p => p.CreatedDate).Select(p => p.CreatedDate).FirstOrDefault();
                    if (lastSyncsRecordsCreatedDate == null)
                    {
                        lastSyncsRecordsCreatedDate = DateTime.MinValue;
                    }
                    var fomattedCreatedDate = lastSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";

                    var superadminuser = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a).FirstOrDefault();

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100;
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/Vendor.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/Vendor.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/Vendor.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/Vendor.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "createdTime", op = ">", value = fomattedCreatedDate } },
                                        sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);

                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallvendor = JsonConvert.DeserializeObject<VendorBillComV2Repsponse>(responseBody.ToString());
                                if (respaginatedallvendor != null && respaginatedallvendor.response_status == 0 && respaginatedallvendor.response_data.Any())
                                {
                                    InsertPeriodicallyVendorsData(respaginatedallvendor, superadminuser);
                                    currentPage++;
                                    nextPageValue = maxRecord.ToString();
                                }
                                else if (respaginatedallvendor != null && respaginatedallvendor.response_status == 1)
                                {
                                    _logger.LogError($"BillDotComRepository InsertPeriodicallyVendors - {responseBody.ToString()}");
                                    currentPage++;
                                    nextPageValue = maxRecord.ToString();
                                }
                                else   //response_status=0 & data Is Null
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                _logger.LogError($"BillDotComRepository InsertPeriodicallyVendors - {errorContent.ToString()}");
                                res.Code = (int)HttpStatusCode.InternalServerError;
                                res.Message = "Error occurred in bill.com api calling.";
                                hasMoreRecords = false;
                            }
                        }
                        res.Message = $"Vendor Periodically Sync from Bill.com {CommonString.Success}";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository InsertPeriodicallyVendors - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void InsertPeriodicallyVendorsData(VendorBillComV2Repsponse vendorV2ResponseList, Rogue.Common.DBModels.User superadminUser)
        {
            try
            {
                var newvendorlist = new List<VendorMaster>();
                foreach (var vendor in vendorV2ResponseList.response_data)
                {
                    try
                    {
                        var IsVendorExist = db.VendorMaster.Any(p => !string.IsNullOrEmpty(p.VendorName) && p.VendorName.ToLower() == vendor.name.ToLower());
                        if (IsVendorExist)
                        {
                            continue;
                        }

                        string billAddress1 = vendor.address1;
                        string billAddress2 = vendor.address2;
                        string billAddress3 = vendor.address3;
                        string billAddress4 = vendor.address4;

                        string address = string.Join(", ", new[] { billAddress1, billAddress2, billAddress3, billAddress4 }
                                                      .Where(addr => !string.IsNullOrEmpty(addr)));

                        var vendorBillCom = new VendorMaster
                        {
                            BillcomVendorId = vendor.id,
                            //Archived = vendor.ha, 
                            VendorName = vendor.name,
                            AccountType = vendor.accountType,
                            Email = vendor.email,
                            Phone1 = vendor.phone,
                            Fax = vendor.fax,
                            BillingAddress = address,
                            BillComCity = vendor.addressCity,
                            BillingAddressCityId = !string.IsNullOrEmpty(vendor.addressCity) ? GetCityIdByName(vendor.addressCity) : null,
                            BillComStateOrProvince = vendor.addressState,
                            BillingAddressStateId = !string.IsNullOrEmpty(vendor.addressState) ? GetStateIdByName(vendor.addressState) : null,
                            BillingAddressZipCode = vendor.addressZip,
                            BillComCountry = vendor.addressCountry,
                            TaxId = vendor.taxId,
                            Track1099 = vendor.track1099,
                            CombinePayments = vendor.enabledCombinePayments,
                            BillComPaymentTermId = vendor.paymentTermId,
                            PaymentTermId = !string.IsNullOrEmpty(vendor.paymentTermId) ? GetPaymentTermIdByBillComId(vendor.paymentTermId) : (Guid?)null,
                            AutopayEnabled = vendor.hasBankAccountAutoPay,
                            //AutoPayBankAccountId = vendor.au,
                            //AutoPayCreatedBy = vendor.,
                            //AutoPayMaxAmount = vendor.ma,
                            //AutoPayDaysBeforeDueDate = vendor.payDaysBefore,
                            TotalBalance = vendor.balance,
                            BalanceLastUpdatedDate = string.IsNullOrEmpty(vendor.lastBalanceUpdate) ? (DateTime?)null : DateTime.Parse(vendor.lastBalanceUpdate).ToUniversalTime(),
                            PayeeName = vendor.payBy,
                            PayeeEmail = vendor.paymentEmail,
                            LastPaymentDate = string.IsNullOrEmpty(vendor.lastPaymentDate) ? (DateTime?)null : DateTime.Parse(vendor.lastPaymentDate).ToUniversalTime(),
                            BillComPayByType = vendor.payBy,
                            PaymentTypeId = !string.IsNullOrEmpty(vendor.payBy) ? GetPaymentMethodIdByName(vendor.payBy, "Vendor", superadminUser.ID, superadminUser.FirstName + " " + superadminUser.LastName, vendor.payBy) : null,
                            //payBySubType = vendor.paymentInformation.payBySubType,
                            PaymentInfovirtualcardstatus = vendor.vendorVCardStatus,
                            BillCurrency = vendor.billCurrency,
                            CreatedDate = vendor.createdTime.ToUniversalTime(),
                            UpdatedDate = vendor.updatedTime.ToUniversalTime(),
                            NetworkStatus = vendor.networkStatus,
                            CreatedBy = superadminUser.ID,
                            VendorID = string.Empty,  //default value set
                            ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                            ApprovedBy = superadminUser.FirstName + " " + superadminUser.LastName,
                            Status = !string.IsNullOrEmpty(vendor.isActive) ? int.Parse(vendor.isActive) : (int)StatusEnum.Active,
                            BillComPrefPmtMethod = vendor.prefPmtMethod,
                        };
                        newvendorlist.Add(vendorBillCom);
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository InsertPeriodicallyVendorsData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }

                if (newvendorlist.Any())
                {
                    db.VendorMaster.AddRange(newvendorlist);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository InsertPeriodicallyVendors: {ex}");
                //throw;
            }
        }

        public async Task<ApiResponseModel> UpdatePeriodicallyVendors()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var lastSyncsRecordsCreatedDate = db.VendorMaster.Where(p => !string.IsNullOrEmpty(p.BillcomVendorId)).OrderByDescending(p => p.CreatedDate).Select(p => p.CreatedDate).FirstOrDefault();
                    if (lastSyncsRecordsCreatedDate == null)
                    {
                        lastSyncsRecordsCreatedDate = DateTime.MinValue;
                    }
                    var fomattedCreatedDate = lastSyncsRecordsCreatedDate.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";
                    var superadminuser = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a).FirstOrDefault();

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100;
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/Vendor.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/Vendor.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate },
                                                                            new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate }
                                                                          },
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/Vendor.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/Vendor.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        filters = new List<BillComListFilter> { new BillComListFilter { field = "updatedTime", op = ">", value = fomattedCreatedDate },
                                                                                new BillComListFilter { field = "createdTime", op = "<", value = fomattedCreatedDate }
                                                                          },
                                        sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);

                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedallvendor = JsonConvert.DeserializeObject<VendorBillComV2Repsponse>(responseBody.ToString());
                                if (respaginatedallvendor != null && respaginatedallvendor.response_status == 0 && respaginatedallvendor.response_data.Any())
                                {
                                    UpdatePeriodicallyVendorsData(respaginatedallvendor, superadminuser);
                                    currentPage++;
                                }
                                else if (respaginatedallvendor != null && respaginatedallvendor.response_status == 1)
                                {
                                    _logger.LogError($"BillDotComRepository UpdatePeriodicallyVendors - {responseBody.ToString()}");
                                    currentPage++;
                                }
                                else   //response_status=0 & data Is Null
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                res.Code = (int)HttpStatusCode.InternalServerError;
                                res.Message = "Error occurred in bill.com api calling.";
                                hasMoreRecords = false;
                            }
                        }
                        res.Message = $"Vendor Periodically Sync from Bill.com {CommonString.Success}";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository UpdatePeriodicallyVendors - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        private void UpdatePeriodicallyVendorsData(VendorBillComV2Repsponse vendorV2ResponseList, Rogue.Common.DBModels.User superadminUser)
        {
            try
            {
                foreach (var vendor in vendorV2ResponseList.response_data)
                {
                    try
                    {
                        string billAddress1 = vendor.address1;
                        string billAddress2 = vendor.address2;
                        string billAddress3 = vendor.address3;
                        string billAddress4 = vendor.address4;

                        string address = string.Join(", ", new[] { billAddress1, billAddress2, billAddress3, billAddress4 }
                                                      .Where(addr => !string.IsNullOrEmpty(addr)));

                        var vm = db.VendorMaster.FirstOrDefault(p => !string.IsNullOrEmpty(p.BillcomVendorId) && p.BillcomVendorId.ToLower() == vendor.id.ToLower());
                        if (vm != null)
                        {
                            vm.BillcomVendorId = vendor.id;
                            //vm.Archived = vendor.ha,
                            vm.VendorName = vendor.name;
                            vm.AccountType = vendor.accountType;
                            vm.Email = vendor.email;
                            vm.Phone1 = vendor.phone;
                            vm.Fax = vendor.fax;
                            vm.BillingAddress = address;
                            vm.BillComCity = vendor.addressCity;
                            vm.BillingAddressCityId = !string.IsNullOrEmpty(vendor.addressCity) ? GetCityIdByName(vendor.addressCity) : null;
                            vm.BillComStateOrProvince = vendor.addressState;
                            vm.BillingAddressStateId = !string.IsNullOrEmpty(vendor.addressState) ? GetStateIdByName(vendor.addressState) : null;
                            vm.BillingAddressZipCode = vendor.addressZip;
                            vm.BillComCountry = vendor.addressCountry;
                            vm.TaxId = vendor.taxId;
                            vm.Track1099 = vendor.track1099;
                            vm.CombinePayments = vendor.enabledCombinePayments;
                            vm.BillComPaymentTermId = vendor.paymentTermId;
                            vm.PaymentTermId = !string.IsNullOrEmpty(vendor.paymentTermId) ? GetPaymentTermIdByBillComId(vendor.paymentTermId) : (Guid?)null;
                            vm.AutopayEnabled = vendor.hasBankAccountAutoPay;
                            vm.TotalBalance = vendor.balance;
                            vm.BalanceLastUpdatedDate = string.IsNullOrEmpty(vendor.lastBalanceUpdate) ? (DateTime?)null : DateTime.Parse(vendor.lastBalanceUpdate).ToUniversalTime();
                            vm.PayeeName = vendor.payBy;
                            vm.PayeeEmail = vendor.paymentEmail;
                            vm.LastPaymentDate = string.IsNullOrEmpty(vendor.lastPaymentDate) ? (DateTime?)null : DateTime.Parse(vendor.lastPaymentDate).ToUniversalTime();
                            vm.BillComPayByType = vendor.payBy;
                            vm.PaymentTypeId = !string.IsNullOrEmpty(vendor.payBy) ? GetPaymentMethodIdByName(vendor.payBy, "Vendor", superadminUser.ID, superadminUser.FirstName + " " + superadminUser.LastName, vendor.payBy) : null;
                            //vm.payBySubType = vendor.paymentInformation.payBySubType,
                            vm.PaymentInfovirtualcardstatus = vendor.vendorVCardStatus;
                            vm.BillCurrency = vendor.billCurrency;
                            vm.CreatedDate = vendor.createdTime.ToUniversalTime();
                            vm.UpdatedDate = vendor.updatedTime.ToUniversalTime();
                            vm.NetworkStatus = vendor.networkStatus;
                            vm.CreatedBy = superadminUser.ID;
                            vm.VendorID = string.Empty;  //default value set
                            vm.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                            vm.ApprovedBy = superadminUser.FirstName + " " + superadminUser.LastName;
                            vm.Status = !string.IsNullOrEmpty(vendor.isActive) ? int.Parse(vendor.isActive) : (int)StatusEnum.Active;
                            vm.BillComPrefPmtMethod = vendor.prefPmtMethod;
                            db.Entry(vm).State = EntityState.Modified;
                        }
                        ;

                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can log it in a file, database, or console for debugging)
                        _logger.LogError($"BillDotComRepository UpdatePeriodicallyVendorsData: {ex.Message}");
                        // Continue to next iteration
                        continue;
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository UpdatePeriodicallyVendorsData: {ex}");
                //throw;
            }
        }

        public async Task<VendorBillComV2BillRepsponse> VendorsSaveBillCom(VendorMaster model)
        {

            VendorBillComV2BillRepsponse apiResponse = new VendorBillComV2BillRepsponse();
            try
            {

                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();
                    var billComSetting = GetWriteToBillComSetting();
                    if (billComSetting.Data != null && billComSetting.Data.SoloToBDVendorEnable == false)
                    {
                        apiResponse.response_data = null;
                        return apiResponse;
                    }

                }
                using var client = new HttpClient();



                var url = "";
                if (string.IsNullOrEmpty(model.BillcomVendorId))
                {
                    url = bcSetting.AppEnvironment == "Sandbox"
                                       ? $"{bcSetting.BaseApiUrlSandBox}Crud/Create/Vendor.json"
                                       : $"{bcSetting.BaseApiUrlProduction}Crud/Create/Vendor.json";
                }
                else
                {
                    url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Update/Vendor.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Update/Vendor.json";
                }

                var address = model.BillingAddress.Split(",");
                string paymentTermId = GetBillComIdByPaymentTermId(model.PaymentById.HasValue ? model.PaymentById.Value : Guid.Empty);
                string PaymentusPmtType = await GetPaymentTypeBillComeId(model.PaymentTypeId.HasValue ? model.PaymentTypeId.Value : Guid.Empty);
                var locationsBillCom = new
                {
                    obj = new VendorBillComV2Data
                    {
                        id = string.IsNullOrEmpty(model.BillcomVendorId) ? "" : model.BillcomVendorId,
                        entity = "Vendor",
                        isActive = "1",
                        name = model.VendorName,
                        companyName = model.CompanyName,
                        taxId = model.TaxId,
                        track1099 = model.Track1099.HasValue ? model.Track1099.Value : false,
                        address1 = address.Length > 0 ? address[0] : "",
                        address2 = address.Length > 1 ? address[1] : "",
                        address3 = address.Length > 2 ? address[2] : "",
                        address4 = address.Length > 3 ? address[3] : "",
                        addressCity = GetCityNameById(model.BillingAddressCityId.HasValue ? model.BillingAddressCityId.Value : 0),
                        addressState = GetStateNameById(model.BillingAddressStateId.HasValue ? model.BillingAddressStateId.Value : 0),
                        addressZip = model.BillingAddressZipCode,
                        addressCountry = GetCountryNameById(model.BillingAddressCountyId.HasValue ? model.BillingAddressCountyId.Value : 0),
                        email = model.Email,
                        fax = model.Fax,
                        phone = model.Phone1,
                        paymentEmail = model.PayeeEmail,
                        description = model.Note,
                        contactFirstName = model.ContactName,
                        accountType = model.AccountType,
                        paymentTermId = paymentTermId,
                        enabledCombinePayments = model.CombinePayments.HasValue ? model.CombinePayments.Value : false,
                        billCurrency = model.BillCurrency,
                        prefPmtMethod = model.BillComPrefPmtMethod,
                        vendorVCardStatus = model.PaymentInfovirtualcardstatus,
                        // payBy = model.PayeeName,
                    }
                };
                if (model.LastPaymentDate.HasValue)
                {
                    locationsBillCom.obj.lastPaymentDate = model.LastPaymentDate.Value.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "+0000";
                }

                string jsonData = System.Text.Json.JsonSerializer.Serialize(locationsBillCom, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                string cleanedJson = RemoveNullProperties(jsonData);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
    {
        { "accept", "application/json" },
    },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
    {
        { "data", cleanedJson },
        { "sessionId", bcSetting.SessionId },
        { "devKey", bcSetting.DeveloperKey },
    }),
                };

                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    apiResponse = JsonConvert.DeserializeObject<VendorBillComV2BillRepsponse>(body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository VendorsSaveBillCom: {ex}");
            }
            return apiResponse;
        }

        private string RemoveNullProperties(string json)
        {
            using (var jsonDoc = JsonDocument.Parse(json))
            {
                using (var stream = new MemoryStream())
                using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
                {
                    RemoveNullProperties(jsonDoc.RootElement, writer);
                    writer.Flush();
                    return System.Text.Encoding.UTF8.GetString(stream.ToArray());
                }
            }
        }

        private void RemoveNullProperties(JsonElement element, Utf8JsonWriter writer)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                writer.WriteStartObject();
                foreach (var property in element.EnumerateObject())
                {
                    if (property.Value.ValueKind != JsonValueKind.Null)
                    {
                        writer.WritePropertyName(property.Name);
                        RemoveNullProperties(property.Value, writer);
                    }
                }
                writer.WriteEndObject();
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                writer.WriteStartArray();
                foreach (var item in element.EnumerateArray())
                {
                    RemoveNullProperties(item, writer);
                }
                writer.WriteEndArray();
            }
            else
            {
                element.WriteTo(writer);
            }
        }
        public async Task<VendorBillComV2BillRepsponse> VendorsDeleteBillCom(string billcomVendorId)
        {

            VendorBillComV2BillRepsponse apiResponse = new VendorBillComV2BillRepsponse();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();
                    var billComSetting = GetWriteToBillComSetting();
                    if (billComSetting.Data != null && billComSetting.Data.SoloToBDVendorEnable == false)
                    {
                        apiResponse.response_data = null;
                        return apiResponse;
                    }
                }
                using var client = new HttpClient();

                var url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Delete/Vendor.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Delete/Vendor.json";


                string jsonData = System.Text.Json.JsonSerializer.Serialize(new { id = billcomVendorId }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var httprequest = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
            {
                { "accept", "application/json" },
            },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "data", jsonData },
                { "sessionId", bcSetting.SessionId },
                { "devKey", bcSetting.DeveloperKey },
            }),
                };
                using (var response = await client.SendAsync(httprequest))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    apiResponse = JsonConvert.DeserializeObject<VendorBillComV2BillRepsponse>(body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository VendorsDeleteBillCom: {ex}");
            }
            return apiResponse;
        }

        public async Task<ApiResponseModel> UpdateBillsIdsData()
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    if (string.IsNullOrEmpty(bcSetting.SessionId))
                    {
                        await LoginToBillDotComV2();
                        bcSetting = GetBillDotComSettings();
                    }

                    using (HttpClient client = new HttpClient())
                    {
                        int maxRecord = 100; // up to 999 
                        int currentPage = 1;
                        bool hasMoreRecords = true;
                        string nextPageValue = "";
                        BillComListOperation dataValue;
                        string dataValueJson = "";
                        Dictionary<string, string> payload = new Dictionary<string, string>();
                        bool isErrorOccurred = false;
                        while (hasMoreRecords)
                        {
                            string url;
                            if (currentPage == 1)
                            {
                                // URL for the first request
                                url = bcSetting.AppEnvironment == "Sandbox"
                                    ? $"{bcSetting.BaseApiUrlSandBox}List/Bill.json"
                                    : $"{bcSetting.BaseApiUrlProduction}List/Bill.json";

                                dataValue = new BillComListOperation
                                {
                                    start = 0,
                                    max = maxRecord,
                                    sort = new List<BillComSort>
                                            {
                                                new BillComSort
                                                {
                                                    field = "createdTime",
                                                    asc = "true"
                                                }
                                            },
                                    nested = true
                                };

                                dataValueJson = JsonConvert.SerializeObject(dataValue);
                                payload = new Dictionary<string, string>
                                        {
                                            {  "devKey",bcSetting.DeveloperKey },
                                            {  "sessionId",bcSetting.SessionId },
                                            {  "data", dataValueJson   }
                                        };
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(nextPageValue))
                                {
                                    // URL for subsequent requests with page parameter
                                    url = bcSetting.AppEnvironment == "Sandbox"
                                        ? $"{bcSetting.BaseApiUrlSandBox}List/Bill.json"
                                        : $"{bcSetting.BaseApiUrlProduction}List/Bill.json";

                                    dataValue = new BillComListOperation
                                    {
                                        start = (currentPage - 1) * maxRecord + 1,
                                        max = maxRecord,
                                        sort = new List<BillComSort>
                                                {
                                                    new BillComSort
                                                    {
                                                        field = "createdTime",
                                                        asc = "true"
                                                    }
                                                },
                                        nested = true
                                    };

                                    dataValueJson = JsonConvert.SerializeObject(dataValue);
                                    payload = new Dictionary<string, string>
                                    {
                                        {  "devKey",bcSetting.DeveloperKey },
                                        {  "sessionId",bcSetting.SessionId },
                                        {  "data", dataValueJson   }
                                    };
                                }
                                else
                                {
                                    hasMoreRecords = false; // Exit the loop if there's no nextPageValue
                                    break;
                                }
                            }

                            var content = new FormUrlEncodedContent(payload);
                            //Sending POST request
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            //Handling response
                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var respaginatedlist = JsonConvert.DeserializeObject<BillComBillListResponse>(responseBody.ToString());
                                if (respaginatedlist != null && respaginatedlist.response_status == 0 && respaginatedlist.response_data.Any())
                                {
                                    // nextPageValue = respaginatedallpaymentterms.nextPage;
                                    UpdateBulkIds(respaginatedlist);
                                    nextPageValue = maxRecord.ToString();
                                    currentPage++;
                                }
                                else if (respaginatedlist != null && respaginatedlist.response_status == 1)
                                {
                                    _logger.LogError($"BillDotComRepository UpdateBillsIdsData - {responseBody.ToString()}");
                                    nextPageValue = maxRecord.ToString();
                                    currentPage++;
                                }
                                else
                                {
                                    // No more records
                                    hasMoreRecords = false;
                                }
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();
                                _logger.LogError($"BillDotComRepository UpdateBillsIdsData - {errorContent.ToString()}");
                                isErrorOccurred = true;
                                hasMoreRecords = false;
                            }
                        }
                        if (isErrorOccurred)
                        {
                            res.Code = (int)HttpStatusCode.InternalServerError;
                            res.Message = "Error occurred in bill.com api calling.";
                        }
                        else
                        {
                            res.Message = $"Bills Data Update from Bill.com successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository UpdateBillsIdsData - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        //For Updating New Ids Column data
        private void UpdateBulkIds(BillComBillListResponse list)
        {
            try
            {
                foreach (var bill in list.response_data)
                {
                    try
                    {
                        var updateMainTableIds = db.PurchaseOrderInvoices.FirstOrDefault(p => !string.IsNullOrEmpty(p.BillComId) && p.BillComId.ToLower() == bill.id.ToLower());
                        if (updateMainTableIds != null)
                        {
                            updateMainTableIds.BillComVendorId = bill.vendorId;
                            updateMainTableIds.BillComPaymentTermId = bill.paymentTermId;

                            var vendorAddress = GetVendorBillingAddressById(updateMainTableIds.VendorId);
                            if (vendorAddress != null)
                            {
                                string billingAddress = String.Join(" ",
                                                                    vendorAddress.BillingAddress,
                                                                    vendorAddress.BillingAddressState,
                                                                    vendorAddress.BillingAddressCountyName,
                                                                    vendorAddress.BillingAddressCity).Trim();

                                if (!string.IsNullOrEmpty(vendorAddress.BillingAddressZipCode))
                                {
                                    billingAddress += " - " + vendorAddress.BillingAddressZipCode;
                                }
                                updateMainTableIds.BillingAddress = billingAddress;
                            }

                            updateMainTableIds.PaymentCycleId = GetPaymentTermIdByBillComId(bill.paymentTermId);
                            updateMainTableIds.BillComChartOfAccountId = bill.chartOfAccountId;
                            updateMainTableIds.GLCodeId = !string.IsNullOrEmpty(bill.chartOfAccountId) ? GetGlCodeIdByBillComId(bill.chartOfAccountId) : (Guid?)null;
                            updateMainTableIds.BillComLocationId = bill.locationId;
                            updateMainTableIds.LocationId = !string.IsNullOrEmpty(bill.locationId) ? GetLocationIdByBillComId(bill.locationId) : null;
                            updateMainTableIds.actgClassId = bill.actgClassId;
                            updateMainTableIds.ItemClassId = !string.IsNullOrEmpty(bill.actgClassId) ? GetItemClassIdByBillComId(bill.actgClassId) : null;
                            updateMainTableIds.CreatedDate = bill.createdTime.ToUniversalTime();
                            updateMainTableIds.UpdatedDate = bill.updatedTime.ToUniversalTime();
                            updateMainTableIds.BillComCreatedBy = bill.createdBy;
                            db.Entry(updateMainTableIds).State = EntityState.Modified;

                            // Map all fields for each line item if available
                            if (bill.billLineItems != null)
                            {
                                var updateChildTableIds = db.PurchaseOrderInvoiceDetail.Where(p => !string.IsNullOrEmpty(p.BillComBillId) && p.BillComBillId.ToLower() == bill.id.ToLower()).OrderBy(p => p.LineOrder).ToList();
                                if (updateChildTableIds != null && updateChildTableIds.Count > 0)
                                {
                                    foreach (var lineItem in bill.billLineItems)
                                    {
                                        try
                                        {
                                            // Try to find a matching child record to update
                                            var chidRecord = updateChildTableIds.FirstOrDefault(item => item.LineOrder == lineItem.lineOrder); // Use a unique identifier for matching
                                            if (chidRecord != null)
                                            {
                                                chidRecord.BillComLineItemId = lineItem.id;
                                                chidRecord.BillComChartOfAccountId = lineItem.chartOfAccountId;
                                                chidRecord.GLCodeId = !string.IsNullOrEmpty(lineItem.chartOfAccountId) ? GetGlCodeIdByBillComId(lineItem.chartOfAccountId) : (Guid?)null;
                                                chidRecord.BillComLocationId = lineItem.locationId;
                                                chidRecord.LocationId = !string.IsNullOrEmpty(lineItem.locationId) ? GetLocationIdByBillComId(lineItem.locationId) : null;
                                                chidRecord.BillComCustomerId = lineItem.customerId;
                                                chidRecord.CustomerId = !string.IsNullOrEmpty(lineItem.customerId) ? GetCustomerIdByBillComId(lineItem.customerId) : null;
                                                chidRecord.actgClassId = lineItem.actgClassId;
                                                chidRecord.ItemClassId = !string.IsNullOrEmpty(lineItem.actgClassId) ? GetItemClassIdByBillComId(lineItem.actgClassId) : null;
                                                chidRecord.CreatedDate = lineItem.createdTime.ToUniversalTime();
                                                chidRecord.UpdatedDate = lineItem.updatedTime.HasValue ? lineItem.updatedTime.Value.ToUniversalTime() : (DateTime?)null;
                                                db.Entry(chidRecord).State = EntityState.Modified;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            _logger.LogError($"BillDotComRepository UpdateBulkIds ChildLineItem : {ex}");
                                        }
                                    }
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"BillDotComRepository UpdateBulkIds MainBill : {ex}");
                        continue;
                    }
                }

                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository UpdateBulkIds : {ex}");
            }

        }

        public async Task<ApiResponseModel> CreateOrUpdateBillSoloToBilCom(PurchaseOrderInvoices request, string billComId, Guid? invoiceId)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    string dateFormat = "yyyy-MM-dd";

                    PurchaseOrderInvoices poinvoice = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == invoiceId.Value);

                    decimal creditamount = 0;
                    BillComBillData billComBillData = new BillComBillData()
                    {
                        id = billComId,
                        entity = "Bill",
                        isActive = "1",
                        vendorId = GetVendorBillComIdByVendorId(request.VendorId),
                        invoiceNumber = request.InvoiceNo,
                        invoiceDate = request.InvoiceDate.ToString(dateFormat),
                        dueDate = request.DueDate.ToString(dateFormat),
                        paymentTermId = GetBillComIdByPaymentTermId(request.PaymentCycleId),
                        description = !string.IsNullOrEmpty(request.BillDescription) ? request.BillDescription.Trim() : string.Empty,
                        useBillDesc = request.IsUseThisExpenseDescription.HasValue,
                        amount = request.GrandTotal,
                        poNumber = request.PurchaseOrderNo,
                        //isAutoSaved=true,
                        //hasAutoPay=true,
                        //eBillCreated=true,
                        source = "0",
                        defaultInvoiceNumber = false,
                        createdBy = !string.IsNullOrEmpty(billComId) && poinvoice != null && poinvoice.BillComCreatedBy != null ? poinvoice.BillComCreatedBy : null, //For Update required this
                                                                                                                                                                     //scheduledAmount = !string.IsNullOrEmpty(billComId) &&  poinvoice!=null && poinvoice.ScheduledAmount.HasValue?  poinvoice.ScheduledAmount.Value:0.00  //For Update required this
                        scheduledAmount = request.GrandTotal,
                        creditAmount = !string.IsNullOrEmpty(billComId) && poinvoice != null && poinvoice.CreditAmount.HasValue ? poinvoice.CreditAmount.Value : creditamount  //For Update required this
                    };

                    if (string.IsNullOrEmpty(billComId))
                    {
                        var lineOrder = 0;
                        foreach (var item in db.PurchaseOrderInvoiceDetail.Where(r => r.InvoiceId == request.InvoiceId).ToList())
                        {
                            BillComBillLineItemData billLine = new BillComBillLineItemData()
                            {
                                entity = "BillLineItem",
                                amount = item.Total,
                                chartOfAccountId = item.GLCodeId.HasValue ? GetBillComIdByGLcodeId(item.GLCodeId.Value) : null,
                                locationId = item.LocationId.HasValue ? GetBillComIdByLocationId(item.LocationId.Value) : null,
                                customerId = item.CustomerId.HasValue ? GetBillComIdByCustomerId(item.CustomerId.Value) : null,
                                jobBillable = item.JobBillable.HasValue,
                                description = item.Note,
                                actgClassId = item.ItemClassId.HasValue ? GetBillComIdByItemClassId(item.ItemClassId.Value) : null,
                                lineType = "1",
                                lineOrder = lineOrder
                            };
                            billComBillData.billLineItems.Add(billLine);
                            lineOrder++;
                        }
                    }
                    else
                    {
                        var lineOrder = db.PurchaseOrderInvoiceDetail.Max(p => p.LineOrder);
                        lineOrder = lineOrder.HasValue ? lineOrder.Value : 0;
                        foreach (var item in db.PurchaseOrderInvoiceDetail.Where(r => r.InvoiceId == request.InvoiceId).ToList())
                        {
                            BillComBillLineItemData billLine = new BillComBillLineItemData()
                            {
                                id = item.BillComLineItemId,
                                entity = "BillLineItem",
                                amount = item.Total,
                                chartOfAccountId = item.GLCodeId.HasValue ? GetBillComIdByGLcodeId(item.GLCodeId.Value) : null,
                                locationId = item.LocationId.HasValue ? GetBillComIdByLocationId(item.LocationId.Value) : null,
                                customerId = item.CustomerId.HasValue ? GetBillComIdByCustomerId(item.CustomerId.Value) : null,
                                jobBillable = item.JobBillable.HasValue,
                                description = item.Note,
                                actgClassId = item.ItemClassId.HasValue ? GetBillComIdByItemClassId(item.ItemClassId.Value) : null,
                                lineType = "1",
                                lineOrder = item.LineOrder.HasValue ? item.LineOrder.Value : lineOrder++
                            };
                            billComBillData.billLineItems.Add(billLine);
                        }
                    }


                    string jsonData = System.Text.Json.JsonSerializer.Serialize(new { obj = billComBillData },
                                   new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

                    var url = "";
                    if (string.IsNullOrEmpty(billComId))
                    {
                        url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Create/Bill.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Create/Bill.json";
                    }
                    else
                    {
                        url = bcSetting.AppEnvironment == "Sandbox"
                                               ? $"{bcSetting.BaseApiUrlSandBox}Crud/Update/Bill.json"
                                               : $"{bcSetting.BaseApiUrlProduction}Crud/Update/Bill.json";
                    }

                    var client = new HttpClient();
                    var htttpRequest = new HttpRequestMessage
                    {
                        Method = HttpMethod.Post,
                        RequestUri = new Uri(url),
                        Headers =
                        {
                            { "accept", "application/json" },
                        },
                        Content = new FormUrlEncodedContent(new Dictionary<string, string>
                        {
                            { "devKey", bcSetting.DeveloperKey },
                            { "sessionId", bcSetting.SessionId },
                            { "data", jsonData },
                        }),
                    };

                    BillComBillCreateUpdateResponse billcomres = new BillComBillCreateUpdateResponse();
                    using (var httpresponse = await client.SendAsync(htttpRequest))
                    {
                        //httpresponse.EnsureSuccessStatusCode();
                        var body = await httpresponse.Content.ReadAsStringAsync();
                        billcomres = JsonConvert.DeserializeObject<BillComBillCreateUpdateResponse>(body);
                        if (billcomres.response_status == 0 && billcomres.response_data != null)
                        {
                            var billComResData = billcomres.response_data;
                            if (poinvoice != null)
                            {
                                poinvoice.BillComId = billComResData.id;
                                poinvoice.BillComCreatedBy = billComResData.createdBy;
                                poinvoice.CreatedDate = billComResData.createdTime.ToUniversalTime();
                                poinvoice.UpdatedDate = billComResData.updatedTime.ToUniversalTime();
                                poinvoice.BillComApprovalStatus = billComResData.approvalStatus;
                                poinvoice.ScheduledAmount = billComResData.scheduledAmount;
                                poinvoice.CreditAmount = billComResData.creditAmount;
                                poinvoice.PaidAmount = billComResData.paidAmount;
                                poinvoice.DueAmount = billComResData.dueAmount;
                                poinvoice.PaymentStatus = billComResData.paymentStatus;
                                poinvoice.UiPaymentStatus = billComResData.uiPaymentStatus;
                                poinvoice.PONumberBillCom = billComResData.poNumber;
                                poinvoice.HasAutoPay = billComResData.hasAutoPay;
                                poinvoice.EBillCreated = billComResData.eBillCreated;
                                poinvoice.BillComChartOfAccountId = billComResData.chartOfAccountId;
                                poinvoice.GLCodeId = GetGlCodeIdByBillComId(billComResData.chartOfAccountId);
                                poinvoice.Source = billComResData.source;
                                poinvoice.Is1099MissingBill = billComResData.is1099MissingBill;
                                poinvoice.IsAutoSaved = billComResData.isAutoSaved;
                                poinvoice.hasLinkedPurchaseOrders = billComResData.hasLinkedPurchaseOrders;
                                poinvoice.NumApprPolicyEx = billComResData.numApprPolicyEx;
                                //poinvoice.LastPaymentDate= billComResData.lastPaymentDate;
                                //poinvoice.FullPaymentDate = billComResData.lastPaymentDate;
                                poinvoice.MultipleBillLineItems = billComResData.multipleBillLineItems;
                                poinvoice.Status = !string.IsNullOrEmpty(billComResData.isActive) ? int.Parse(billComResData.isActive) : (int)StatusEnum.Active;
                                poinvoice.BillComVendorId = billComResData.vendorId;
                                poinvoice.BillComPaymentTermId = billComResData.paymentTermId;
                                poinvoice.BillComChartOfAccountId = billComResData.chartOfAccountId;
                                poinvoice.BillComLocationId = billComResData.locationId;
                                poinvoice.actgClassId = billComResData.actgClassId;
                                poinvoice.LocationId = billComResData.locationId != null ? GetLocationIdByBillComId(billComResData.locationId) : null;
                                poinvoice.ItemClassId = billComResData.actgClassId != null ? GetItemClassIdByBillComId(billComResData.actgClassId) : null;
                                db.Entry(poinvoice).State = EntityState.Modified;
                                db.SaveChanges();
                                if (string.IsNullOrEmpty(billComId))
                                {
                                    var newBilllineItems = db.PurchaseOrderInvoiceDetail.Where(p => p.InvoiceId == invoiceId.Value).OrderBy(p => p.LineOrder).ToList();
                                    foreach (var billComreslineItem in billComResData.billLineItems)
                                    {
                                        var updateNewLineItem = newBilllineItems.FirstOrDefault(p => p.LineOrder == billComreslineItem.lineOrder);
                                        if (updateNewLineItem != null)
                                        {
                                            updateNewLineItem.BillComBillId = billComResData.id;
                                            updateNewLineItem.BillComLineItemId = billComreslineItem.id;
                                            updateNewLineItem.BillComChartOfAccountId = billComreslineItem.chartOfAccountId;
                                            updateNewLineItem.BillComCustomerId = billComreslineItem.customerId;
                                            updateNewLineItem.BillComLocationId = billComreslineItem.locationId;
                                            updateNewLineItem.actgClassId = billComreslineItem.actgClassId;
                                            updateNewLineItem.LineType = billComreslineItem.lineType;
                                            updateNewLineItem.IsReportable = billComreslineItem.isReportable;
                                            updateNewLineItem.LineOrder = billComreslineItem.lineOrder;
                                            updateNewLineItem.CreatedDate = billComreslineItem.createdTime.ToUniversalTime();
                                            updateNewLineItem.UpdatedDate = billComreslineItem.updatedTime.HasValue ? billComreslineItem.updatedTime.Value.ToUniversalTime() : (DateTime?)null;
                                            db.Entry(updateNewLineItem).State = EntityState.Modified;
                                        }
                                    }
                                }
                                else
                                {
                                    var newBilllineItems = db.PurchaseOrderInvoiceDetail.Where(p => p.InvoiceId == invoiceId.Value).OrderBy(p => p.LineOrder).ToList();
                                    foreach (var billComreslineItem in billComResData.billLineItems)
                                    {
                                        var updateNewLineItem = newBilllineItems.FirstOrDefault(p => p.BillComLineItemId.ToLower() == billComreslineItem.id.ToLower());
                                        if (updateNewLineItem != null)
                                        {
                                            updateNewLineItem.BillComBillId = billComResData.id;
                                            updateNewLineItem.BillComLineItemId = billComreslineItem.id;
                                            updateNewLineItem.BillComChartOfAccountId = billComreslineItem.chartOfAccountId;
                                            updateNewLineItem.BillComCustomerId = billComreslineItem.customerId;
                                            updateNewLineItem.BillComLocationId = billComreslineItem.locationId;
                                            updateNewLineItem.actgClassId = billComreslineItem.actgClassId;
                                            updateNewLineItem.LineType = billComreslineItem.lineType;
                                            updateNewLineItem.IsReportable = billComreslineItem.isReportable;
                                            updateNewLineItem.LineOrder = billComreslineItem.lineOrder;
                                            updateNewLineItem.CreatedDate = billComreslineItem.createdTime.ToUniversalTime();
                                            updateNewLineItem.UpdatedDate = billComreslineItem.updatedTime.HasValue ? billComreslineItem.updatedTime.Value.ToUniversalTime() : (DateTime?)null;
                                            db.Entry(updateNewLineItem).State = EntityState.Modified;
                                        }
                                    }
                                }
                                db.SaveChanges();
                            }
                            res.Data = billcomres.response_data;
                            res.Message = CommonString.Success;

                            bool IsSyncWithbillCom = false;
                            var SyncbillAttach = await db.Setting.FirstOrDefaultAsync(x => x.SettingOption == "SyncSoloToBDCBillAttachements");
                            IsSyncWithbillCom = !string.IsNullOrEmpty(SyncbillAttach?.Value) ?
                                                    bool.Parse(SyncbillAttach?.Value) : false;
                            if (IsSyncWithbillCom)
                            {
                                await CreateBillAttachementSoloToBillCom(poinvoice.InvoiceId);
                            }

                            #region Note Note sync So
                            //bool IsSyncNoteWithbillCom = false;
                            //string SyncbillNote = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCBillNotes")?.Value;
                            //IsSyncNoteWithbillCom = !string.IsNullOrEmpty(SyncbillNote) ?
                            //                        bool.Parse(SyncbillNote) : false;
                            //if (IsSyncWithbillCom)
                            //{
                            //    await CreateUpdateBillNotesSoloToBillCom(poinvoice.InvoiceId);
                            //} 
                            #endregion
                        }
                        else
                        {
                            _logger.LogError($"BillDotComRepository CreateOrUpdateBillSoloToBilCom : VendorId:{request.VendorId}  InvoiceNo:{request.InvoiceNo} - {body}");

                            if (billcomres.response_status == 1 && billcomres.response_data != null && billcomres.response_data.error_code == "BDC_1109")
                            {
                                var sessionIdv2 = await db.Setting.FirstOrDefaultAsync(x => x.SettingOption == "BDCSessionId");
                                if (sessionIdv2 != null)
                                {
                                    sessionIdv2.Value = string.Empty;
                                    await db.SaveChangesAsync();

                                    await CreateOrUpdateBillSoloToBilCom(request, billComId, invoiceId);
                                }
                            }

                            res.Code = (int)HttpStatusCode.InternalServerError;
                            res.Message = "Error occurred calling create/update Bill api for bill.com.";
                        }
                    }
                }
                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository CreateOrUpdateBillSoloToBilCom : {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
                return res;
            }
        }


        public async System.Threading.Tasks.Task CreateBillAttachementSoloToBillCom(Guid invoiceId)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    BillComSessionIdCheckV3().GetAwaiter().GetResult();
                    bcSetting = GetBillDotComSettings();

                    var poinvoice = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == invoiceId);
                    if (poinvoice != null)
                    {
                        SaveDoc doc = new SaveDoc();
                        var poatatchList = await db.PurchaseOrderInvoiceAttachement.Where(p => p.PurchaseOrderInvoiceId == poinvoice.InvoiceId
                                                                && string.IsNullOrEmpty(p.BillComUploadedId)
                                                                && string.IsNullOrEmpty(p.BillComId)
                                                    ).ToListAsync();
                        if (poatatchList != null && poatatchList.Count > 0)
                        {
                            foreach (var item in poatatchList)
                            {
                                try
                                {
                                    var client = new HttpClient();
                                    var docImageUrl = _configuration.GetSection("BaseAPIURL").Value + doc.GetImageURL(item.UniqueFileName, ImageTypeEnum.POInvoiceAttachement);
                                    var responsefilebytes = await client.GetAsync(docImageUrl);
                                    var fileBytes = await responsefilebytes.Content.ReadAsByteArrayAsync();
                                    if (fileBytes != null || fileBytes.Length > 0)
                                    {
                                        var url = bcSetting.AppEnvironment == "Sandbox"
                                                           ? $"{bcSetting.BaseApiUrlSandBoxV3}/v3/documents/bills/{poinvoice.BillComId}?name={Uri.EscapeDataString(item.FileName)}"
                                                           : $"{bcSetting.BaseApiUrlProductionV3}/v3/documents/bills/{poinvoice.BillComId}?name={Uri.EscapeDataString(item.FileName)}";

                                        var request = new HttpRequestMessage
                                        {
                                            Method = HttpMethod.Post,
                                            RequestUri = new Uri(url),
                                            Headers =
                                            {
                                                { "accept", "application/json" },
                                                { "sessionId", bcSetting.SessionId },
                                                { "devKey", bcSetting.DeveloperKey }
                                            },
                                            Content = new ByteArrayContent(fileBytes)
                                            {
                                                Headers =
                                                {
                                                    ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("*/*")

                                                }
                                            }
                                        };
                                        using (var response = await client.SendAsync(request))
                                        {
                                            //response.EnsureSuccessStatusCode();
                                            var body = await response.Content.ReadAsStringAsync();
                                            if (response.IsSuccessStatusCode)
                                            {
                                                // Deserialize success response
                                                var successResponse = JsonConvert.DeserializeObject<BillComAttachementUploadResponseV3>(body);
                                                if (successResponse == null)
                                                {
                                                    _logger.LogError($"BillDotComRepository CreateOrUpdateAttachementSoloToBillCom FileUpoadRes InvoiceId:{invoiceId} FileName:{item.FileName} : {body.ToString()}");
                                                }
                                                else
                                                {
                                                    item.BillComId = poinvoice.BillComId;
                                                    item.BillComUploadedId = successResponse.uploadId;
                                                    item.BillComUploadedStatus = "IN_PROGRESS";
                                                    db.Entry(item).State = EntityState.Modified;
                                                    await db.SaveChangesAsync();
                                                }
                                            }
                                            else
                                            {
                                                // Deserialize error response
                                                _logger.LogError($"BillDotComRepository CreateOrUpdateAttachementSoloToBillCom FileUpoadRes  InvoiceId:{invoiceId} FileName:{item.FileName} : {body.ToString()}");
                                                //var errorResponse = JsonConvert.DeserializeObject<List<BillComErrorResponseV3>>(body);
                                            }
                                        }
                                    }

                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError($"BillDotComRepository CreateBillAttachementSoloToBillCom InnerAtatchement : {ex}");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository CreateBillAttachementSoloToBillCom : {ex}");
            }
        }

        public async Task<BillComAttachementUploadResponseV3> CreateOrUpdateAttachementSoloToBillCom(Guid invoiceId, AttachmentUploadViewModel attachmentUpload)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    BillComSessionIdCheckV3().GetAwaiter().GetResult();
                    bcSetting = GetBillDotComSettings();

                    var billComId = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == invoiceId).BillComId;
                    if (billComId != null)
                    {
                        MemoryStream ms = new MemoryStream();
                        attachmentUpload.File.CopyTo(ms);
                        byte[] fileBytes = ms.ToArray();
                        string base64 = Convert.ToBase64String(fileBytes);
                        ms.Dispose();

                        var url = bcSetting.AppEnvironment == "Sandbox"
                                               ? $"{bcSetting.BaseApiUrlSandBoxV3}/v3/documents/bills/{billComId}?name={Uri.EscapeDataString(attachmentUpload.File.FileName)}"
                                               : $"{bcSetting.BaseApiUrlProductionV3}/v3/documents/bills/{billComId}?name={Uri.EscapeDataString(attachmentUpload.File.FileName)}";

                        var client = new HttpClient();
                        var request = new HttpRequestMessage
                        {
                            Method = HttpMethod.Post,
                            RequestUri = new Uri(url),
                            Headers =
                            {
                                { "accept", "application/json" },
                                { "sessionId", bcSetting.SessionId },
                                { "devKey", bcSetting.DeveloperKey }
                            },
                            Content = new ByteArrayContent(fileBytes)
                            {
                                Headers =
                                {
                                    ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("*/*")

                                }
                            }
                        };
                        using (var response = await client.SendAsync(request))
                        {
                            //response.EnsureSuccessStatusCode();
                            var body = await response.Content.ReadAsStringAsync();
                            if (response.IsSuccessStatusCode)
                            {
                                // Deserialize success response
                                var successResponse = JsonConvert.DeserializeObject<BillComAttachementUploadResponseV3>(body);
                                if (successResponse == null)
                                {
                                    _logger.LogError($"BillDotComRepository CreateOrUpdateAttachementSoloToBillCom FileUpoadRes InvoiceId:{invoiceId} FileName:{attachmentUpload.File.FileName} : {body.ToString()}");
                                    return null;
                                }
                                else
                                {
                                    return successResponse;
                                }


                                //var getdocstatus = await GetBillComDocumentUploadStatusDetails(bcSetting, successResponse.uploadId);
                                //if (getdocstatus == null)
                                //{
                                //    _logger.LogError($"BillDotComRepository CreateOrUpdateAttachementSoloToBillCom  DocStatusGet InvoiceId:{invoiceId} FileName:{attachmentUpload.File.FileName} : {body.ToString()}");
                                //    return null;
                                //}
                                //BilComAttachementOurUseFieds billComAttachementOurUseFieds = new BilComAttachementOurUseFieds();
                                //billComAttachementOurUseFieds.documentId = getdocstatus.FirstOrDefault().documentId;

                                ////var getdocresp = await GetBillComDocumentDetails(bcSetting, getdocstatus.FirstOrDefault().documentId).GetAwaiter().GetResult();
                                //var getdocresp = GetBillComDocumentDetails(bcSetting, getdocstatus.FirstOrDefault().documentId).GetAwaiter().GetResult();
                                //if (getdocresp != null)
                                //{
                                //    billComAttachementOurUseFieds.CreatedTime = getdocresp.CreatedTime;
                                //    billComAttachementOurUseFieds.Id = getdocresp.Id;
                                //    billComAttachementOurUseFieds.Name = getdocresp.Name;
                                //    billComAttachementOurUseFieds.DownloadLink = getdocresp.DownloadLink;
                                //    return billComAttachementOurUseFieds;
                                //}
                                //else
                                //{
                                //    //_logger.LogError($"BillDotComRepository CreateOrUpdateAttachementSoloToBillCom DocDetailGet InvoiceId:{invoiceId} FileName:{attachmentUpload.File.FileName} : {body.ToString()}");
                                //    return billComAttachementOurUseFieds;
                                //}
                            }
                            else
                            {
                                // Deserialize error response
                                _logger.LogError($"BillDotComRepository CreateOrUpdateAttachementSoloToBillCom FileUpoadRes  InvoiceId:{invoiceId} FileName:{attachmentUpload.File.FileName} : {body.ToString()}");
                                //var errorResponse = JsonConvert.DeserializeObject<List<BillComErrorResponseV3>>(body);
                            }
                        }
                        return null;
                    }
                    else
                    {
                        _logger.LogError($"BillDotComRepository CreateOrUpdateAttachementSoloToBillCom  BillComId not set to invoice - InvoiceId:{invoiceId} FileName:{attachmentUpload.File.FileName}");
                        return null;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository CreateOrUpdateAttachementSoloToBillCom : {ex}");
                return null;
            }

        }

        public async System.Threading.Tasks.Task CreateUpdateBillNotesSoloToBillCom(Guid invoiceId)
        {
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var poInvoice = await db.PurchaseOrderInvoices.FirstOrDefaultAsync(p => p.InvoiceId == invoiceId);
                    if (poInvoice != null)
                    {
                        var poInvoiceCommentList = await db.PurchaseOrderInvoiceComments.Where(p => p.InvoiceId == invoiceId && string.IsNullOrEmpty(p.BillComId)).OrderBy(p => p.CommentDate).ToListAsync();
                        foreach (var poInvoiceComment in poInvoiceCommentList)
                        {
                            BillComBillAddNoteRequest billComBillAddNote = new BillComBillAddNoteRequest()
                            {
                                objectId = poInvoice.BillComId,
                                message = poInvoiceComment.Comments,
                                isPublic = false
                            };
                            var billComBillAddNoteJson = JsonConvert.SerializeObject(billComBillAddNote);

                            var url = bcSetting.AppEnvironment == "Sandbox"
                                                       ? $"{bcSetting.BaseApiUrlSandBox}SendMessage.json"
                                                       : $"{bcSetting.BaseApiUrlProduction}SendMessage.json";

                            var client = new HttpClient();
                            var request = new HttpRequestMessage
                            {
                                Method = HttpMethod.Post,
                                RequestUri = new Uri(url),
                                Headers =
                            {
                                { "accept", "application/json" },
                            },
                                Content = new FormUrlEncodedContent(new Dictionary<string, string>
                            {
                                { "data", billComBillAddNoteJson },
                                { "devKey", bcSetting.DeveloperKey },
                                { "sessionId", bcSetting.SessionId },
                            }),
                            };
                            using (var response = await client.SendAsync(request))
                            {
                                var body = await response.Content.ReadAsStringAsync();
                                var resbillcom = JsonConvert.DeserializeObject<BillComBillAddNoteResponse>(body.ToString());
                                if (resbillcom != null && resbillcom.response_status == 0 && resbillcom.response_data != null)
                                {
                                    if (poInvoiceComment != null)
                                    {
                                        poInvoiceComment.BillComId = resbillcom.response_data.id;
                                        poInvoiceComment.CommentDate = resbillcom.response_data.createdDate.ToUniversalTime();
                                        db.Entry(poInvoiceComment).State = EntityState.Modified;

                                    }
                                }
                            }
                        }
                        await db.SaveChangesAsync();
                    }
                    else
                    {
                        _logger.LogError($"BillDotComRepository CreateOrUpdateBillNotesSoloToBilCom InvoiceId not found");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository CreateOrUpdateBillNotesSoloToBilCom: {ex}");
            }
        }

        public async Task<BillComBillAddNoteResponse> CreateOrUpdateBillNotesSoloToBilCom(AddInvoiceCommentRequestViewModel model)
        {
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var billComId = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == model.InvoiceId).BillComId;

                    BillComBillAddNoteRequest billComBillAddNote = new BillComBillAddNoteRequest()
                    {
                        objectId = billComId,
                        message = model.Comments,
                        isPublic = false
                    };
                    var billComBillAddNoteJson = JsonConvert.SerializeObject(billComBillAddNote);

                    var url = bcSetting.AppEnvironment == "Sandbox"
                                               ? $"{bcSetting.BaseApiUrlSandBox}SendMessage.json"
                                               : $"{bcSetting.BaseApiUrlProduction}SendMessage.json";

                    var client = new HttpClient();
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Post,
                        RequestUri = new Uri(url),
                        Headers =
                        {
                            { "accept", "application/json" },
                        },
                        Content = new FormUrlEncodedContent(new Dictionary<string, string>
                        {
                            { "data", billComBillAddNoteJson },
                            { "devKey", bcSetting.DeveloperKey },
                            { "sessionId", bcSetting.SessionId },
                        }),
                    };
                    using (var response = await client.SendAsync(request))
                    {
                        var body = await response.Content.ReadAsStringAsync();
                        var resbillcom = JsonConvert.DeserializeObject<BillComBillAddNoteResponse>(body.ToString());

                        return resbillcom;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository CreateOrUpdateBillNotesSoloToBilCom: {ex}");
                return null;
            }
        }


        public async Task<BillComCustomerAddUpdateResponse> CreateOrUpdateCustomerSoloToBillCom(CustomerViewModel request, string billComId, long? customerId)
        {
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    string stateName = request.StateId.HasValue ? GetStateNameByStateId(request.StateId.Value) : "";
                    string cityName = request.CityId.HasValue ? GetCityNameByCityId(request.CityId.Value) : "";

                    BillComCustomer billComCustomer = new BillComCustomer()
                    {
                        id = billComId,
                        entity = "Customer",
                        name = request.CustomerName,
                        phone = request.Phone,
                        email = request.Email,
                        fax = request.FaxNumber,
                        billAddress1 = request.Address,
                        billAddressZip = request.ZipCode,
                        billAddressCity = cityName,
                        billAddressState = stateName,
                        paymentTermId = request.PaymentCycleId.HasValue ? GetBillComIdByPaymentTermId(request.PaymentCycleId.Value) : null

                    };


                    var options = new JsonSerializerOptions
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase// Ignore null values
                    };

                    string billComCustomerJsonData = System.Text.Json.JsonSerializer.Serialize(new { obj = billComCustomer }, options);

                    var url = "";
                    if (string.IsNullOrEmpty(billComId))
                    {
                        url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Create/Customer.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Create/Customer.json";
                    }
                    else
                    {
                        url = bcSetting.AppEnvironment == "Sandbox"
                                               ? $"{bcSetting.BaseApiUrlSandBox}Crud/Update/Customer.json"
                                               : $"{bcSetting.BaseApiUrlProduction}Crud/Update/Customer.json";
                    }

                    var client = new HttpClient();
                    var httpRequest = new HttpRequestMessage
                    {
                        Method = HttpMethod.Post,
                        RequestUri = new Uri(url),
                        Headers =
                        {
                            { "accept", "application/json" },
                        },
                        Content = new FormUrlEncodedContent(new Dictionary<string, string>
                        {
                            { "devKey", bcSetting.DeveloperKey },
                            { "sessionId", bcSetting.SessionId },
                            { "data", billComCustomerJsonData }
                        }),
                    };
                    using (var response = await client.SendAsync(httpRequest))
                    {
                        var body = await response.Content.ReadAsStringAsync();
                        var billcomResp = JsonConvert.DeserializeObject<BillComCustomerAddUpdateResponse>(body.ToString());
                        if (billcomResp != null && billcomResp.response_status == 0 && billcomResp.response_data != null)
                        {
                            var customer = await db.Customer.FirstOrDefaultAsync(p => p.CustomerId == customerId.Value);
                            if (customer != null)
                            {
                                customer.BillComId = billcomResp.response_data.id;
                                customer.CreatedDate = billcomResp.response_data.createdTime.ToUniversalTime();
                                customer.UpdatedDate = billcomResp.response_data.updatedTime.ToUniversalTime();
                                customer.BillComPaymentTermId = billcomResp.response_data.paymentTermId;
                                await db.SaveChangesAsync();
                            }
                        }
                        else
                        {
                            _logger.LogError($"BillDotComRepository CreateOrUpdateCustomerSoloToBilCom CustomerId:{request.CustomerId}");
                        }
                        return billcomResp;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository CreateOrUpdateCustomerSoloToBilCom {ex}");
                return null;
            }
        }


        public async Task<BillComCustomerDeleteResponse> DeleteCustomerSoloToBillCom(string billComId)
        {
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();

                    var url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Delete/Customer"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Delete/Customer";

                    string jsonData = System.Text.Json.JsonSerializer.Serialize(new { id = billComId }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

                    var client = new HttpClient();
                    var httpRequest = new HttpRequestMessage
                    {
                        Method = HttpMethod.Post,
                        RequestUri = new Uri(url),
                        Headers =
                        {
                            { "accept", "application/json" },
                        },
                        Content = new FormUrlEncodedContent(new Dictionary<string, string>
                        {
                            { "data", jsonData },
                            { "devKey", bcSetting.DeveloperKey },
                            { "sessionId", bcSetting.SessionId },
                        }),
                    };
                    using (var response = await client.SendAsync(httpRequest))
                    {
                        var body = await response.Content.ReadAsStringAsync();
                        var resDes = JsonConvert.DeserializeObject<BillComCustomerDeleteResponse>(body.ToString());
                        if (resDes != null && resDes.response_status == 1)
                        {
                            _logger.LogError($"BillDotComRepository CreateOrUpdateCustomerSoloToBilCom {body.ToString()}");
                        }
                        return resDes;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository CreateOrUpdateCustomerSoloToBilCom {ex}");
                return null;
            }
        }


        public async System.Threading.Tasks.Task UpdateUplodedAttchementStatus()
        {
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheckV3();
                    bcSetting = GetBillDotComSettings();

                    var getInProgressAttachements = await db.PurchaseOrderInvoiceAttachement.Where(p => !string.IsNullOrEmpty(p.BillComUploadedId) && !string.IsNullOrEmpty(p.BillComUploadedStatus) && p.BillComUploadedStatus.ToLower() == "in_progress").ToListAsync();
                    foreach (var updateAttachement in getInProgressAttachements)
                    {
                        try
                        {
                            var getdocstatus = await GetBillComDocumentUploadStatusDetails(bcSetting, updateAttachement.BillComUploadedId);
                            if (getdocstatus == null)
                            {
                                _logger.LogInformation($"BillDotComRepository UpdateUplodedAttchementStatus  DocStatusGet InvoiceId:{updateAttachement.PurchaseOrderInvoiceId} FileName:{updateAttachement.FileName}");
                                continue;
                            }
                            if (getdocstatus != null && getdocstatus.Count > 0)
                            {
                                updateAttachement.BillComUploadedStatus = getdocstatus.FirstOrDefault().status;
                                updateAttachement.DocumentId = getdocstatus.FirstOrDefault().documentId;
                                db.Entry(updateAttachement).State = EntityState.Modified;

                                var getdocresp = await GetBillComDocumentDetails(bcSetting, getdocstatus.FirstOrDefault().documentId);
                                if (getdocresp != null)
                                {
                                    updateAttachement.CreatedDate = getdocresp.CreatedTime.ToUniversalTime();
                                }
                                else
                                {
                                    _logger.LogError($"BillDotComRepository UpdateUplodedAttchementStatus DocDetailGet InvoiceId:{updateAttachement.PurchaseOrderInvoiceId} FileName:{updateAttachement.FileName} ");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"BillDotComRepository UpdateUplodedAttchementStatus UpdatingDocumentId InvoiceId:{updateAttachement.PurchaseOrderInvoiceId} FileName:{updateAttachement.FileName} - {ex}");
                            continue;
                        }
                    }
                    await db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository UpdateUplodedAttchementStatus : {ex}");
            }
        }

        public async Task<BillComAttachementUploadResponseDetailV3> GetBillComDocumentDetails(BillDotComSettingModel bcSetting, string documentId)
        {
            try
            {
                await BillComSessionIdCheckV3();
                bcSetting = GetBillDotComSettings();

                var url = bcSetting.AppEnvironment == "Sandbox"
                                              ? $"{bcSetting.BaseApiUrlSandBoxV3}/v3/documents/{documentId}"
                                              : $"{bcSetting.BaseApiUrlProductionV3}/v3/documents/{documentId}";

                var client = new HttpClient();
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(url),
                    Headers =
                    {
                        { "accept", "application/json" },
                        { "sessionId", bcSetting.SessionId },
                        { "devKey", bcSetting.DeveloperKey },
                    },
                };
                using (var response = await client.SendAsync(request))
                {
                    //response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        // Deserialize success response
                        var successResponse = JsonConvert.DeserializeObject<BillComAttachementUploadResponseDetailV3>(body);
                        return successResponse;
                    }
                    else
                    {
                        // Deserialize error response
                        _logger.LogError($"BillDotComRepository GetBillComDocumentDetails documentId:{documentId} {body.ToString()}");
                        //var errorResponse = JsonConvert.DeserializeObject<List<BillComErrorResponseV3>>(body);
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository GetBillComDocumentDetails {ex}");
                return null;
            }
        }

        public async Task<List<BillComAttachementUploadStatusV3>> GetBillComDocumentUploadStatusDetails(BillDotComSettingModel bcSetting, string upoadedId)
        {
            try
            {
                if (string.IsNullOrEmpty(upoadedId))
                {
                    return null;
                }

                await BillComSessionIdCheckV3();
                bcSetting = GetBillDotComSettings();

                var url = bcSetting.AppEnvironment == "Sandbox"
                                              ? $"{bcSetting.BaseApiUrlSandBoxV3}/v3/documents/upload-status?ids={upoadedId}"
                                              : $"{bcSetting.BaseApiUrlProductionV3}/v3/documents/upload-status?Ids={upoadedId}";

                var client = new HttpClient();
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(url),
                    Headers =
                    {
                        { "accept", "application/json" },
                        { "sessionId", bcSetting.SessionId },
                        { "devKey", bcSetting.DeveloperKey },
                    },
                };
                using (var response = await client.SendAsync(request))
                {
                    var body = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        var successResponse = JsonConvert.DeserializeObject<List<BillComAttachementUploadStatusV3>>(body);
                        return successResponse;
                    }
                    else
                    {
                        _logger.LogInformation($"BillDotComRepository GetBillComDocumentUploadStatusDetails upoadedId:{upoadedId} - {body.ToString()}");
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository GetBillComDocumentUploadStatusDetails {ex}");
                return null;
            }
        }


        #region GL Codes Create & Update & delete to bill.com
        public async Task<BillComApiResponse> GLCodesSaveBillCom(EquipmentGLCode request, string billComId)
        {
            BillComApiResponse apiResponse = new BillComApiResponse();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();
                }
                using var client = new HttpClient();
                var url = "";
                if (string.IsNullOrEmpty(billComId))
                {
                    url = bcSetting.AppEnvironment == "Sandbox"
                                       ? $"{bcSetting.BaseApiUrlSandBox}Crud/Create/ChartOfAccount.json"
                                       : $"{bcSetting.BaseApiUrlProduction}Crud/Create/ChartOfAccount.json";
                }
                else
                {
                    url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Update/ChartOfAccount.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Update/ChartOfAccount.json";
                }

                var accountId = "";
                var parentChartOfAccountId = "";
                var accountType = db.AccountTypeMaster.FirstOrDefault(s => s.AccountTypeId == request.AccountTypeId);
                if (accountType != null)
                {
                    accountId = accountType.BillComId;
                }
                if (request.IsSubGLCode)
                {
                    var parent = db.EquipmentGLCode.FirstOrDefault(s => s.EquipmentGLCodeId == request.ParentGLCodeId);
                    if (parent != null)
                    {
                        parentChartOfAccountId = parent.BillComId;
                    }
                }
                var chartOfAccount = new GLCodesBillComViewModel
                {
                    name = request.GLName,
                    id = string.IsNullOrEmpty(billComId) ? "" : billComId,
                    isActive = "1",
                    accountNumber = request.GLCode,
                    ca1099FormType = "0",
                    ca1099Type = "0",
                    accountType = accountId,
                    parentChartOfAccountId = parentChartOfAccountId,
                    description = request.Note,
                };
                string jsonData = System.Text.Json.JsonSerializer.Serialize(new { obj = chartOfAccount }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var httprequest = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
            {
                { "accept", "application/json" },
            },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "data", jsonData },
                { "sessionId", bcSetting.SessionId },
                { "devKey", bcSetting.DeveloperKey },
            }),
                };
                using (var response = await client.SendAsync(httprequest))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    apiResponse = JsonConvert.DeserializeObject<BillComApiResponse>(body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository GLCodesSaveBillCom: {ex}");
            }
            return apiResponse;
        }

        public async Task<BillComApiResponse> GLCodesDeleteBillCom(string billComId)
        {
            BillComApiResponse apiResponse = new BillComApiResponse();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();
                }
                using var client = new HttpClient();

                var url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Delete/ChartOfAccount.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Delete/ChartOfAccount.json";


                string jsonData = System.Text.Json.JsonSerializer.Serialize(new { id = billComId }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var httprequest = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
            {
                { "accept", "application/json" },
            },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "data", jsonData },
                { "sessionId", bcSetting.SessionId },
                { "devKey", bcSetting.DeveloperKey },
            }),
                };
                using (var response = await client.SendAsync(httprequest))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    apiResponse = JsonConvert.DeserializeObject<BillComApiResponse>(body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository GLCodesDeleteBillCom: {ex}");
            }
            return apiResponse;


        }
        #endregion


        #region Item Classes Create & Update & delete to bill.com
        public async Task<ActgClassResponseViewModel> ItemClassesSaveBillCom(ItemClass model, string billComId)
        {
            ActgClassResponseViewModel apiResponse = new ActgClassResponseViewModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();
                }
                using var client = new HttpClient();
                var url = "";
                if (string.IsNullOrEmpty(billComId))
                {
                    url = bcSetting.AppEnvironment == "Sandbox"
                                       ? $"{bcSetting.BaseApiUrlSandBox}Crud/Create/ActgClass.json"
                                       : $"{bcSetting.BaseApiUrlProduction}Crud/Create/ActgClass.json";
                }
                else
                {
                    url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Update/ActgClass.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Update/ActgClass.json";
                }


                var actgClassData = new
                {
                    obj = new ItemClassesBillComViewModel
                    {
                        id = string.IsNullOrEmpty(billComId) ? "" : billComId,
                        entity = "ActgClass",
                        isActive = "1",
                        name = model.ItemClassName
                    }
                };


                string jsonData = System.Text.Json.JsonSerializer.Serialize(actgClassData, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
    {
        { "accept", "application/json" },
    },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
    {
        { "data", jsonData },
        { "sessionId", bcSetting.SessionId },
        { "devKey", bcSetting.DeveloperKey },
    }),
                };
                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    apiResponse = JsonConvert.DeserializeObject<ActgClassResponseViewModel>(body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository ItemClassesSaveBillCom: {ex}");
            }
            return apiResponse;
        }

        public async Task<ActgClassResponseViewModel> ItemClassesDeleteBillCom(string billComId)
        {
            ActgClassResponseViewModel apiResponse = new ActgClassResponseViewModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();
                }
                using var client = new HttpClient();

                var url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Delete/ActgClass.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Delete/ActgClass.json";

                string jsonData = System.Text.Json.JsonSerializer.Serialize(new { id = billComId }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var httprequest = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
            {
                { "accept", "application/json" },
            },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "data", jsonData },
                { "sessionId", bcSetting.SessionId },
                { "devKey", bcSetting.DeveloperKey },
            }),
                };

                using (var response = await client.SendAsync(httprequest))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    apiResponse = JsonConvert.DeserializeObject<ActgClassResponseViewModel>(body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository ItemClassesDeleteBillCom: {ex}");
            }
            return apiResponse;
        }
        #endregion


        #region Locations  Create & Update & delete to bill.com
        public async Task<LocationsBillResponseViewModel> LocationsSaveBillCom(BranchLocationViewModel model, string billComId)
        {
            LocationsBillResponseViewModel apiResponse = new LocationsBillResponseViewModel();
            try
            {

                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();
                }
                using var client = new HttpClient();



                var url = "";
                if (string.IsNullOrEmpty(billComId))
                {
                    url = bcSetting.AppEnvironment == "Sandbox"
                                       ? $"{bcSetting.BaseApiUrlSandBox}Crud/Create/Location.json"
                                       : $"{bcSetting.BaseApiUrlProduction}Crud/Create/Location.json";
                }
                else
                {
                    url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Update/Location.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Update/Location.json";
                }


                var locationsBillCom = new
                {
                    obj = new LocationsBillComViewModel
                    {
                        id = string.IsNullOrEmpty(billComId) ? "" : billComId,
                        entity = "Location",
                        name = model.BranchProfileName,
                        shortName = "",
                        description = model.Note,
                    }
                };


                string jsonData = System.Text.Json.JsonSerializer.Serialize(locationsBillCom, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });


                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
    {
        { "accept", "application/json" },
    },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
    {
        { "data", jsonData },
        { "sessionId", bcSetting.SessionId },
        { "devKey", bcSetting.DeveloperKey },
    }),
                };

                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    apiResponse = JsonConvert.DeserializeObject<LocationsBillResponseViewModel>(body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository LocationsSaveBillCom: {ex}");
            }
            return apiResponse;

        }

        public async Task<LocationsBillResponseViewModel> LocationsDeleteBillCom(string billComId)
        {
            LocationsBillResponseViewModel apiResponse = new LocationsBillResponseViewModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();
                }
                using var client = new HttpClient();

                var url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Delete/Location.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Delete/Location.json";


                string jsonData = System.Text.Json.JsonSerializer.Serialize(new { id = billComId }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

                var httprequest = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
            {
                { "accept", "application/json" },
            },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "data", jsonData },
                { "sessionId", bcSetting.SessionId },
                { "devKey", bcSetting.DeveloperKey },
            }),
                };

                using (var response = await client.SendAsync(httprequest))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    apiResponse = JsonConvert.DeserializeObject<LocationsBillResponseViewModel>(body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository LocationsDeleteBillCom: {ex}");
            }
            return apiResponse;
        }
        #endregion

        #region Payment Terms  Create & Update & delete to bill.com
        public async Task<PaymentTermResponseViewModel> PaymentTermsSaveBillCom(ConfigPaymentTermViewModel model, string billComId)
        {
            PaymentTermResponseViewModel apiResponse = new PaymentTermResponseViewModel();
            try
            {
                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();
                }
                using var client = new HttpClient();

                var url = "";
                if (string.IsNullOrEmpty(billComId))
                {
                    url = bcSetting.AppEnvironment == "Sandbox"
                                       ? $"{bcSetting.BaseApiUrlSandBox}Crud/Create/PaymentTerm.json"
                                       : $"{bcSetting.BaseApiUrlProduction}Crud/Create/PaymentTerm.json";
                }
                else
                {
                    url = bcSetting.AppEnvironment == "Sandbox"
                                           ? $"{bcSetting.BaseApiUrlSandBox}Crud/Update/PaymentTerm.json"
                                           : $"{bcSetting.BaseApiUrlProduction}Crud/Update/PaymentTerm.json";
                }
                var paymentTermBill = new
                {
                    obj = new PaymentTermBillComViewModel
                    {
                        id = string.IsNullOrEmpty(billComId) ? "" : billComId,
                        entity = "PaymentTerm",
                        netDue = model.NetDue.HasValue ? model.NetDue.Value : 0,
                        name = model.Name

                    }
                };
                string jsonData = System.Text.Json.JsonSerializer.Serialize(paymentTermBill, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
    {
        { "accept", "application/json" },
    },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
    {
        { "data", jsonData },
        { "sessionId", bcSetting.SessionId },
        { "devKey", bcSetting.DeveloperKey },
    }),
                };

                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    apiResponse = JsonConvert.DeserializeObject<PaymentTermResponseViewModel>(body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository PaymentTermsSaveBillCom: {ex}");
            }
            return apiResponse;
        }
        #endregion



        public string GetVendorBillComIdByVendorId(long vendorId)
        {
            var BillcomVendorId = db.VendorMaster.Where(p => p.Id == vendorId).FirstOrDefault()?.BillcomVendorId;
            if (BillcomVendorId != null)
                return BillcomVendorId;
            else
                return string.Empty;
        }
        public async Task<string> GetPaymentTypeBillComeId(Guid id)
        {
            string bilComId = "";
            if (id == Guid.Empty)
            {
                bilComId = await (from ru in db.EquipmentPaymentMethod
                                  where ru.EquipmentPaymentId == id
                                  select ru.BillComId).FirstOrDefaultAsync();
            }
            return bilComId;
        }

        public string GetBillComIdByPaymentTermId(Guid paymentTermId)
        {
            var billComId = db.PaymentTerms.Where(p => p.id == paymentTermId).FirstOrDefault()?.billComId;
            if (billComId != null)
                return billComId;
            else
                return null;
        }

        public string GetBillComIdByGLcodeId(Guid glcodeId)
        {
            var billComId = db.EquipmentGLCode.Where(p => p.EquipmentGLCodeId == glcodeId).FirstOrDefault()?.BillComId;
            if (billComId != null)
                return billComId;
            else
                return null;
        }

        public string GetBillComIdByLocationId(long branchId)
        {
            var billComId = db.BranchLocation.Where(p => p.BranchId == branchId).FirstOrDefault()?.BillComId;
            if (billComId != null)
                return billComId;
            else
                return null;
        }

        public string GetBillComIdByCustomerId(long customerId)
        {
            var billComId = db.Customer.Where(p => p.CustomerId == customerId).FirstOrDefault()?.BillComId;
            if (billComId != null)
                return billComId;
            else
                return null;
        }

        public string GetBillComIdByItemClassId(long itemClassId)
        {
            var billComId = db.ItemClass.Where(p => p.ItemClassId == itemClassId).FirstOrDefault()?.BillComId;
            if (billComId != null)
                return billComId;
            else
                return null;
        }

        public string GetStateNameByStateId(long stateId)
        {
            var name = db.StateMaster.Where(p => p.StateId == stateId).FirstOrDefault()?.StateName;
            if (name != null)
                return name;
            else
                return null;
        }

        public string GetCityNameByCityId(long cityId)
        {
            var name = db.CityMaster.Where(p => p.CityId == cityId).FirstOrDefault()?.CityName;
            if (name != null)
                return name;
            else
                return null;
        }



        public async Task<BillComGetSessionAPIResponse> GetBillComApiSessionDetail(BillDotComSettingModel bcSetting, string sessionId)
        {
            try
            {
                BillComGetSessionAPIResponse respmodel = new BillComGetSessionAPIResponse();
                var url = bcSetting.AppEnvironment == "Sandbox"
                                          ? $"{bcSetting.BaseApiUrlSandBox}GetSessionInfo.json"
                                          : $"{bcSetting.BaseApiUrlProduction}GetSessionInfo.json";

                var client = new HttpClient();
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
                    {
                        { "accept", "application/json" },
                    },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        { "devKey",bcSetting.DeveloperKey },
                        { "sessionId", sessionId },
                    }),
                };
                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    respmodel = JsonConvert.DeserializeObject<BillComGetSessionAPIResponse>(body.ToString());
                }
                return respmodel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository GetBillComApiSessionDetail: {ex}");
                return null;
            }
        }

        public async System.Threading.Tasks.Task BillComSessionIdCheck()
        {
            var bcSetting = GetBillDotComSettings();
            if (bcSetting != null)
            {
                if (string.IsNullOrEmpty(bcSetting.SessionId))
                {
                    await LoginToBillDotComV2();
                }
                var billComSessionData = GetBillComApiSessionDetail(bcSetting, bcSetting.SessionId).GetAwaiter().GetResult();
                if (billComSessionData == null || billComSessionData.response_status == 1) //Error
                {
                    //LoginToBillDotComV2().GetAwaiter().GetResult();
                    await LoginToBillDotComV2();
                }
            }
        }


        public async Task<BillComGetSessionAPIResponseV3> GetBillComApiSessionDetailV3(BillDotComSettingModel bcSetting, string sessionId)
        {
            try
            {
                BillComGetSessionAPIResponse respmodel = new BillComGetSessionAPIResponse();
                var url = bcSetting.AppEnvironment == "Sandbox"
                                          ? $"{bcSetting.BaseApiUrlSandBoxV3}/v3/login/session"
                                          : $"{bcSetting.BaseApiUrlProductionV3}/v3/login/session";

                var client = new HttpClient();
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(url),
                    Headers =
                    {
                        { "accept", "application/json" },
                        { "devKey",bcSetting.DeveloperKey },
                        { "sessionId", sessionId },
                    },
                };
                using (var response = await client.SendAsync(request))
                {
                    //response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        // Deserialize success response
                        var successResponse = JsonConvert.DeserializeObject<BillComGetSessionAPIResponseV3>(body);
                        return successResponse;
                    }
                    else
                    {
                        // Deserialize error response
                        _logger.LogError($"BillDotComRepository GetBillComApiSessionDetailV3 : {body.ToString()}");

                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotComRepository GetBillComApiSessionDetail: {ex}");
                return null;
            }
        }

        public async System.Threading.Tasks.Task BillComSessionIdCheckV3()
        {
            var bcSetting = GetBillDotComSettings();
            if (bcSetting != null)
            {
                if (string.IsNullOrEmpty(bcSetting.SessionId))
                {
                    await LoginToBillDotComV3();
                }
                var billComSessionData = GetBillComApiSessionDetailV3(bcSetting, bcSetting.SessionId).GetAwaiter().GetResult();
                if (billComSessionData == null) //Error
                {
                    await LoginToBillDotComV3();
                }
            }
        }


        #region VendorPaymentSave
        public async Task<VendorPaymentApiResponse> VendorPaymentBillComSave(VendorPaymentBillComViewModel model)
        {
            VendorPaymentApiResponse apiResponse = new VendorPaymentApiResponse();
            try
            {

                var bcSetting = GetBillDotComSettings();
                if (bcSetting != null)
                {
                    await BillComSessionIdCheck();
                    bcSetting = GetBillDotComSettings();
                    var billComSetting = GetWriteToBillComSetting();
                    if (billComSetting.Data != null && billComSetting.Data.SyncVendorPaymentBillEnable == false)
                    {
                        apiResponse.response_data = null;
                        return apiResponse;
                    }
                }
                using var client = new HttpClient();
                var url = bcSetting.AppEnvironment == "Sandbox"
                                       ? $"{bcSetting.BaseApiUrlSandBox}RecordAPPayment.json"
                                       : $"{bcSetting.BaseApiUrlProduction}RecordAPPayment.json";

                string jsonData = System.Text.Json.JsonSerializer.Serialize(model, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                string cleanedJson = RemoveNullProperties(jsonData);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(url),
                    Headers =
    {
        { "accept", "application/json" },
    },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
    {
        { "data", cleanedJson },
        { "sessionId", bcSetting.SessionId },
        { "devKey", bcSetting.DeveloperKey },
    }),
                };
                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    apiResponse = JsonConvert.DeserializeObject<VendorPaymentApiResponse>(body);
                }
            }
            catch (Exception ex)

            {
                _logger.LogError($"BillDotComRepository VendorPaymentApiResponse: {ex}");
            }
            return apiResponse;

        }


        #endregion


    }
}
