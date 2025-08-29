using Intuit.Ipp.Core;
using Intuit.Ipp.Data;
using Intuit.Ipp.DataService;
using Intuit.Ipp.OAuth2PlatformClient;
using Intuit.Ipp.QueryFilter;
using Intuit.Ipp.Security;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System;
using System.Linq;
using System.Net;
using Rogue.Common.Models;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Intuit.Ipp.Exception;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;
using Newtonsoft.Json;
using Microsoft.Extensions.Hosting;
using Rogue.Common.Enums;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http;
using Rogue.API.Helpers;
using Hangfire;
using Rogue.Common.Helper;
using Customer = Rogue.Common.DBModels.Customer;
using System.Xml.Linq;
using Intuit.Ipp.Core.Configuration;
using System.Reflection.Metadata;

namespace Rogue.API.Repository
{
    public interface IQuickbookRepository
    {
        void RefreshToken();

        void QuickBookWebHookSync();

        ApiResponseModel SyncInvoice(Guid Id);
        ApiResponseModel DeleteQuickBookInvoice(string quickBooksSyncOrderId, bool isVoided = false);
        ApiResponseModel SyncCustomerWithQuickBooks(Customer customer);
        ApiResponseModel DeleteQuickBookCustomer(string QuickBookId);
        ApiResponseModel SyncExpenseWithQuickBooks(Guid expenseId);
        ApiResponseModel DeleteQuickBookExpense(string quickBookId);
        ApiResponseModel SyncItemClassWithQuickBooks(ItemClass itemClass);
        ApiResponseModel DeleteQuickBookItemClass(string quickBookId);
        ApiResponseModel SyncPaymentMethodWithQuickBooks(EquipmentPaymentMethod equipmentPaymentMethod);
        ApiResponseModel DeleteQuickBookPaymentMethod(string quickBookId);
        ApiResponseModel SyncBranchLocationWithQuickBooks(BranchLocation branchLocation);
        ApiResponseModel DeleteQuickBookDepartment(string quickBookId);
        ApiResponseModel SyncGLCodeWithQuickBooks(EquipmentGLCode equipmentGLCode);
        ApiResponseModel DeleteQuickBookAccount(string quickBookId);
        ApiResponseModel SyncVendorWithQuickBooks(VendorMaster vendorMaster);
        ApiResponseModel DeleteQuickBookVendor(string quickBookId);
        ApiResponseModel SyncItemCodeWithQuickBooks(ItemCode itemCode, string mItemCodeDeleteIds, List<ItemCode> mitemCodeList);
        ApiResponseModel SyncItemCategoryWithQuickBooks(ItemCategory itemCategory);
        ApiResponseModel SyncItemBundleCodeWithQuickBooks(Guid bundleId);
        ApiResponseModel DeleteQuickBookItem(string quickBookId);
        ApiResponseModel SyncUserWithQuickBooks(Rogue.Common.DBModels.User user);
        ApiResponseModel DeleteQuickBookEmployee(string quickBookEmployeeId);
        ApiResponseModel InvoiceReceivePayment(Guid paymentId);
        ApiResponseModel ReceiveWebhook(QuickBookEventNotification request);
        ApiResponseModel HandleAuthCallbackAsync(string realmId, string code);
        ApiResponseModel GetAuthorizationUrl();
        ApiResponseModel SyncQuickBookInvoice();
        ApiResponseModel SyncQuickBookInvoiceWithUs();

        /// <summary>
        /// periodically insert invoices with us
        /// </summary>
        /// <returns></returns>
        ApiResponseModel SyncQuickBookInvoicePeriodically();

        /// <summary>
        /// periodically insert invoice paymenr with us
        /// </summary>
        /// <returns></returns>
        ApiResponseModel SyncQuickBookPaymentPeriodically();

        /// <summary>
        /// periodically insert Customer with us
        /// </summary>
        /// <returns></returns>
        ApiResponseModel SyncQuickBookCustomerPeriodically();

        ApiResponseModel SyncQuickBookVendorPeriodically();
        ApiResponseModel UpdateSyncQuickBookCustomer();

        /// <summary>
        /// periodically insert Item code with us
        /// </summary>
        /// <returns></returns>
        ApiResponseModel SyncQuickBookItemPeriodically();

        /// <summary>
        /// periodically insert Expense with us
        /// </summary>
        /// <returns></returns>
        ApiResponseModel SyncQuickBookExpensePeriodically();

        /// <summary>
        /// periodically insert Item class with us
        /// </summary>
        /// <returns></returns>
        ApiResponseModel SyncQuickBookItemClassPeriodically();

        /// <summary>
        /// periodically insert Payment Method with us
        /// </summary>
        /// <returns></returns>
        ApiResponseModel SyncQuickBookPaymentMethosPeriodically();

        /// <summary>
        /// periodically insert GL Code with us
        /// </summary>
        /// <returns></returns>
        public ApiResponseModel SyncQuickBookGLCodePeriodically();

        /// <summary>
        /// periodically insert Branch Location(department) with us
        /// </summary>
        /// <returns></returns>
        ApiResponseModel SyncQuickBookDepartmentPeriodically();

        /// <summary>
        /// periodically insert Invoice Attachment with us
        /// </summary>
        /// <returns></returns>
        ApiResponseModel SyncQuickBookAttachmentPeriodically();

        /// <summary>
        /// periodically insert expense Attachment with us
        /// </summary>
        /// <returns></returns>
        ApiResponseModel SyncQuickBookExpenseAttachmentPeriodically();
        ApiResponseModel SyncQuickPaymentUpdate();
        ApiResponseModel SyncQuickBookInvoiceWithUsAll();
        ApiResponseModel UpdateSyncQuickBookInvoiceWithUs();
        ApiResponseModel SyncQuickInvoiceAttachmentsWithUs();
        ApiResponseModel SyncQuickBookProduct();
        ApiResponseModel SyncQuickBookItemUs();
        ApiResponseModel SyncQuickBookAccount();
        ApiResponseModel SyncQuickBookGlCodeUs();
        ApiResponseModel SyncQuickBookGlCodeUpdateUs();
        ApiResponseModel SyncQuickBookCustomer();
        ApiResponseModel SyncQuickBookCustomerUs();
        ApiResponseModel SyncQuickBookPayment();
        ApiResponseModel SyncQuickBookExpense();
        ApiResponseModel SyncQuickBookExpenseWithUs();
        ApiResponseModel SyncQuickExpenseBill();
        ApiResponseModel SyncQuickBookExpenseBillPayment();
        ApiResponseModel SyncQuickBookVendorUs();
        ApiResponseModel SyncQuickBookUserUs();
        ApiResponseModel SyncQuickBookExpenseAttachmentUs();
        ApiResponseModel GetSyncSetting();
        ApiResponseModel SaveSetting(QuickBookSoloToQBEnableViewModel model);
        ApiResponseModel SyncQuickBookSalesTaxPeriodically();
        ApiResponseModel PullQuickBooksSalesTaxIntoDb();
    }
    public class QuickbookRepository : IQuickbookRepository
    {
        private readonly ILogger<QuickbookRepository> _logger;
        public RogueDbContext db;
        private readonly QuickBookHelper _quickBookHelper;
        public readonly IConfiguration _configuration;
        public IHostEnvironment _hostingEnvironment;
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _tokenBuffer = TimeSpan.FromMinutes(3);
        public QuickbookRepository(ILogger<QuickbookRepository> logger, RogueDbContext _db, QuickBookHelper quickBookHelper, IConfiguration configuration, IHostEnvironment hostingEnvironment, IMemoryCache memoryCache)
        {
            _logger = logger;
            db = _db;
            _quickBookHelper = quickBookHelper;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _cache = memoryCache;
        }

        #region Refresh token
        public void RefreshToken()
        {
            try
            {
                _logger.LogError($"Call Refresh Token");
                var qbSetting = GetQuickbookSettings();
                using (var client = new HttpClient())
                {
                    using (var request = new HttpRequestMessage(HttpMethod.Post, qbSetting.BaseAuthURL))
                    {
                        var authorization = System.Text.Encoding.UTF8.GetBytes($"{qbSetting.ClientID}:{qbSetting.ClientSecret}");

                        request.Headers.Add("Accept", "application/json");
                        request.Headers.Add("Authorization", $"Basic {Convert.ToBase64String(authorization)}");

                        var collection = new List<KeyValuePair<string, string>>
                    {
                        new("grant_type", "refresh_token"),
                        new("refresh_token", qbSetting.RefreshToken)
                    };

                        var content = new FormUrlEncodedContent(collection);
                        request.Content = content;

                        var response = client.SendAsync(request).Result;
                        response.EnsureSuccessStatusCode();

                        var tokenResponse = JsonConvert.DeserializeObject<QuickBooksTokenResponse>(response.Content.ReadAsStringAsync().Result);

                        if (tokenResponse != null && string.IsNullOrWhiteSpace(tokenResponse.Error))
                        {
                            _logger.LogError($"Call Refresh Update");
                            var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, "Resources", "QuickBookData");
                            string filePath = Path.Combine(folderPath, "QBTkn");
                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }
                            System.IO.File.WriteAllText(filePath, tokenResponse.RefreshToken);
                            var setting = db.Setting.Where(t => t.SettingOption == "QBApiToken").FirstOrDefault();
                            if (setting != null)
                            {
                                setting.Value = tokenResponse.RefreshToken;
                                db.SaveChanges();
                            }
                            var settings = db.Setting.FirstOrDefault(t => t.SettingOption == "QuickBookIsConnected");
                            if (settings != null)
                            {
                                settings.Value = "True";
                                db.SaveChanges();
                            }
                        }
                        else
                        {
                            var settings = db.Setting.FirstOrDefault(t => t.SettingOption == "QuickBookIsConnected");
                            if (settings != null)
                            {
                                settings.Value = "False";
                                db.SaveChanges();
                            }
                            _logger.LogError($"QuickbookRepository RefreshToken - {tokenResponse.Error}");
                            throw new Exception("Refresh token failed - " + tokenResponse.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository RefreshToken - {ex}");
            }
        }

        #endregion

        #region Sync Our Invoice with QuickBook
        public ApiResponseModel SyncInvoice(Guid Id)
        {
            _logger.LogInformation("SyncInvoice called with Id: {Id}", Id);
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    Rogue.Common.DBModels.JobTicketInvoice jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == Id);
                    if (jobTicketInvoice != null)
                    {
                        List<Rogue.Common.DBModels.JobTicketInvoiceDetail> invoiceSalesGroupDetails = db.JobTicketInvoiceDetail.Where(s => s.JobTicketInvoiceId == jobTicketInvoice.Id && (s.ParentItemId == null || s.ParentItemId == Guid.Empty) && s.IsBundleItem == false).OrderBy(p => p.LineNum).ToList();
                        List<Rogue.Common.DBModels.JobTicketInvoiceDetail> invoiceChildDetails = db.JobTicketInvoiceDetail.Where(s => s.JobTicketInvoiceId == jobTicketInvoice.Id && (s.ParentItemId != null || s.ParentItemId != Guid.Empty) && s.IsBundleItem == true).OrderBy(p => p.LineNum).ToList();
                        Intuit.Ipp.Data.Customer objCustomer = FindOrAddCustomer(jobTicketInvoice.CustomerId, servicecontext);

                        bool anyItemNotExists = false;
                        List<Line> lineList = new List<Line>();
                        if (objCustomer != null)
                        {
                            if (invoiceSalesGroupDetails != null && invoiceSalesGroupDetails.Count > 0)
                            {
                                #region QB Invoice Items
                                foreach (var inv in invoiceSalesGroupDetails)
                                {
                                    var groupChildItems = invoiceChildDetails.Where(p => p.ParentItemId == inv.Id || p.ParentItemId == inv.ItemId).ToList();
                                    if (groupChildItems.Any())
                                    {
                                        string bundleQbId = string.Empty;
                                        var bundle = db.Bundle.FirstOrDefault(p => p.Id == inv.ItemId);
                                        if (bundle != null)
                                        {
                                            bundleQbId = bundle.QuickBookId;
                                            if (string.IsNullOrEmpty(bundleQbId))
                                            {
                                                bundleQbId = db.ItemCode.FirstOrDefault(p => p.ItemCodeName == bundle.BundleName && p.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Group)?.QuickBookId;
                                            }
                                        }
                                        if (string.IsNullOrEmpty(bundleQbId))
                                        {
                                            bundleQbId = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == inv.ItemId)?.QuickBookId;
                                        }
                                        var groupLineDetail = new GroupLineDetail()
                                        {
                                            ServiceDate = inv.SeviceDate.HasValue ? inv.SeviceDate.Value : DateTime.Now,
                                            ServiceDateSpecified = true,
                                            GroupItemRef = new ReferenceType()
                                            {
                                                Value = bundleQbId
                                            },
                                            Line = groupChildItems.Select(bundleItem => new Line()
                                            {
                                                Amount = Math.Round(Convert.ToDecimal(bundleItem.UnitPrice) * Convert.ToDecimal(bundleItem.Quantity), 3),
                                                AmountSpecified = true,
                                                Description = bundleItem.ItemDescription,
                                                DetailType = LineDetailTypeEnum.SalesItemLineDetail,
                                                DetailTypeSpecified = true,
                                                AnyIntuitObject = new SalesItemLineDetail()
                                                {
                                                    AnyIntuitObject = Convert.ToDecimal(bundleItem.UnitPrice),
                                                    ItemElementName = ItemChoiceType.UnitPrice,
                                                    Qty = Convert.ToDecimal(bundleItem.Quantity),
                                                    QtySpecified = true,
                                                    TaxClassificationRef = new ReferenceType()
                                                    {
                                                        // Add tax classification logic here
                                                    },
                                                    ClassRef = new ReferenceType()
                                                    {
                                                        Value = db.ItemClass.FirstOrDefault(p => p.ItemClassId == bundleItem.JobClassTypeId)?.QuickBookId
                                                    },
                                                    ServiceDate = bundleItem.SeviceDate.HasValue ? bundleItem.SeviceDate.Value : DateTime.Now,
                                                    ServiceDateSpecified = true,
                                                    TaxCodeRef = new ReferenceType()
                                                    {
                                                        Value = bundleItem.IsTaxApply ? "TAX" : "NON"
                                                    },
                                                    TaxInclusiveAmtSpecified = inv.IsTaxApply,
                                                    ItemRef = new ReferenceType()
                                                    {
                                                        Value = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == bundleItem.ItemId)?.QuickBookId
                                                    }
                                                }
                                            }).ToArray()
                                        };

                                        // Add the GroupLineDetail to the lineList
                                        lineList.Add(new Line()
                                        {
                                            Amount = inv.Total, // GroupLineDetail lines don't specify Amount
                                            AmountSpecified = true,
                                            Description = inv.ItemDescription,
                                            DetailType = LineDetailTypeEnum.GroupLineDetail,
                                            DetailTypeSpecified = true,
                                            AnyIntuitObject = groupLineDetail
                                        });
                                    }
                                    else
                                    {
                                        lineList.Add(new Line()
                                        {
                                            Amount = Math.Round(Convert.ToDecimal(inv.UnitPrice) * Convert.ToDecimal(inv.Quantity), 3),
                                            AmountSpecified = true,
                                            Description = inv.ItemDescription,
                                            DetailType = LineDetailTypeEnum.SalesItemLineDetail,
                                            DetailTypeSpecified = true,
                                            AnyIntuitObject = new SalesItemLineDetail()
                                            {
                                                AnyIntuitObject = Convert.ToDecimal(inv.UnitPrice),
                                                ItemElementName = ItemChoiceType.UnitPrice,
                                                Qty = Convert.ToDecimal(inv.Quantity),
                                                QtySpecified = true,
                                                TaxClassificationRef = new ReferenceType()
                                                {

                                                },
                                                ClassRef = new ReferenceType()
                                                {
                                                    Value = db.ItemClass.FirstOrDefault(p => p.ItemClassId == inv.JobClassTypeId)?.QuickBookId
                                                },
                                                ServiceDate = inv.SeviceDate.HasValue ? inv.SeviceDate.Value : DateTime.Now,
                                                ServiceDateSpecified = true,
                                                TaxCodeRef = new ReferenceType()
                                                {
                                                    Value = inv.IsTaxApply ? "TAX" : "NON"
                                                },
                                                TaxInclusiveAmtSpecified = inv.IsTaxApply, // Automatically set based on IsTaxApply
                                                ItemRef = new ReferenceType()
                                                {
                                                    Value = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == inv.ItemId)?.QuickBookId
                                                }
                                            }
                                        });
                                    }
                                    //}
                                }
                            }
                            //if (jobTicketInvoice.DiscountType != null)
                            //{
                            //    lineList.Add(new Line()
                            //    {
                            //        Amount = jobTicketInvoice.Discount,
                            //        DetailType = LineDetailTypeEnum.DiscountLineDetail,
                            //        AnyIntuitObject = new DiscountLineDetail()
                            //        {
                            //            PercentBased = jobTicketInvoice.DiscountType == (int)DiscountType.DiscountPercentage ? true : false
                            //        }
                            //    });
                            //}

                            var discountLine = new Line()
                            {
                                DetailType = LineDetailTypeEnum.DiscountLineDetail,
                                DetailTypeSpecified = true,
                                Description = jobTicketInvoice.DiscountType == (int)DiscountType.DiscountPercentage
                                    ? $"Discount ({jobTicketInvoice.Discount}%)"
                                    : "Discount",
                            };

                            if (jobTicketInvoice.DiscountType == (int)DiscountType.DiscountPercentage)
                            {
                                discountLine.AnyIntuitObject = new DiscountLineDetail()
                                {
                                    PercentBased = true,
                                    PercentBasedSpecified = true,
                                    DiscountPercent = jobTicketInvoice.Discount,
                                    DiscountPercentSpecified = true
                                };
                            }
                            else
                            {
                                discountLine.Amount = Math.Abs(jobTicketInvoice.Discount);
                                discountLine.AmountSpecified = true;
                                discountLine.AnyIntuitObject = new DiscountLineDetail()
                                {
                                    PercentBased = false,
                                    PercentBasedSpecified = true
                                };
                            }

                            lineList.Add(discountLine);

                            if (anyItemNotExists == false)
                            {
                                #region Add/Update QB Invoice
                                bool invoiceExists = true;
                                Intuit.Ipp.Data.Invoice existingInvoice = null;
                                if (!string.IsNullOrWhiteSpace(jobTicketInvoice.QuickBookInvoiceId))
                                {
                                    existingInvoice = _quickBookHelper.FindInvoiceById(servicecontext, Convert.ToInt32(jobTicketInvoice.QuickBookInvoiceId));
                                }

                                if (existingInvoice == null)
                                {
                                    invoiceExists = false;
                                    existingInvoice = new Intuit.Ipp.Data.Invoice();
                                }

                                existingInvoice.CustomerRef = !string.IsNullOrEmpty(objCustomer?.Id) ? new ReferenceType()
                                {
                                    Value = objCustomer?.Id
                                } : null;

                                var departmentRef = db.BranchLocation.FirstOrDefault(p => p.BranchId == jobTicketInvoice.DepertmentId);
                                existingInvoice.DepartmentRef = !string.IsNullOrEmpty(departmentRef?.QuickBookId) ? new ReferenceType()
                                {
                                    Value = departmentRef?.QuickBookId
                                } : null;

                                var paymentTermRef = db.PaymentTerms.FirstOrDefault(p => p.id == jobTicketInvoice.PaymentCycleId);
                                existingInvoice.SalesTermRef = !string.IsNullOrEmpty(paymentTermRef?.QuickBookId) ? new ReferenceType()
                                {
                                    Value = paymentTermRef?.QuickBookId
                                } : null;

                                var salesTaxRef = db.SalesTax.FirstOrDefault(p => p.SalesTaxId == jobTicketInvoice.SalesTaxId);

                                var taxCodeId = FindFirstTaxRateByValue(servicecontext, salesTaxRef?.QuickBookId);

                                existingInvoice.TxnTaxDetail = new TxnTaxDetail
                                {
                                    TxnTaxCodeRef = !string.IsNullOrEmpty(taxCodeId) ? new ReferenceType
                                    {
                                        Value = taxCodeId
                                    } : null,
                                    //TotalTax = (jobTicketInvoice.Total * jobTicketInvoice.SalesTaxPercentage) / 100,
                                    TotalTax = jobTicketInvoice.TaxTotal,
                                    TotalTaxSpecified = true,
                                    //TaxLine = new[]
                                    //{
                                    //    new Line
                                    //    {
                                    //        Amount = (jobTicketInvoice.Total * jobTicketInvoice.SalesTaxPercentage) / 100,
                                    //        AmountSpecified = true,
                                    //        DetailType = LineDetailTypeEnum.TaxLineDetail, // Explicitly set the DetailType
                                    //        DetailTypeSpecified = true, // Ensure it's specified
                                    //        AnyIntuitObject = new TaxLineDetail
                                    //        {
                                    //            TaxRateRef = new ReferenceType
                                    //            {
                                    //                Value = "2"
                                    //            },
                                    //            TaxPercent = jobTicketInvoice.SalesTaxPercentage,
                                    //        }
                                    //    }
                                    //}
                                };
                                existingInvoice.TotalAmt = jobTicketInvoice.GrandTotal + existingInvoice.TxnTaxDetail.TotalTax;
                                existingInvoice.TotalAmtSpecified = true;

                                existingInvoice.CustomField = new CustomField[]
                                 {
                                    new CustomField
                                    {
                                        DefinitionId = "1",
                                        Name = "ORDERED BY",
                                        Type = CustomFieldTypeEnum.StringType,
                                        AnyIntuitObject = jobTicketInvoice?.OrderBy ?? string.Empty
                                    },
                                    new CustomField
                                    {
                                        DefinitionId = "2",
                                        Name = "LEASE",
                                        Type = CustomFieldTypeEnum.StringType,
                                        AnyIntuitObject = jobTicketInvoice?.Lease != null
                                            ? (jobTicketInvoice.Lease.Length > 30 ? jobTicketInvoice.Lease.Substring(0, 30) : jobTicketInvoice.Lease)
                                            : string.Empty
                                    },
                                    new CustomField
                                    {
                                        DefinitionId = "3",
                                        Name = "AFE/LOE/PO",
                                        Type = CustomFieldTypeEnum.StringType,
                                        AnyIntuitObject = jobTicketInvoice?.AFE ?? string.Empty
                                    }
                                 };


                                if (objCustomer.PrimaryEmailAddr != null && !string.IsNullOrWhiteSpace(objCustomer.PrimaryEmailAddr.Address))
                                {
                                    existingInvoice.BillEmail = new Intuit.Ipp.Data.EmailAddress() { Address = jobTicketInvoice.CustomerEmail };
                                }

                                existingInvoice.AutoDocNumber = true;
                                existingInvoice.AutoDocNumberSpecified = true;

                                //existingInvoice.TotalAmt = jobTicketInvoice.GrandTotal;
                                existingInvoice.TotalAmtSpecified = true;
                                existingInvoice.Line = lineList.ToArray();
                                existingInvoice.TxnDate = jobTicketInvoice.InvoiceDate;
                                existingInvoice.DueDate = jobTicketInvoice.DueDate != null ? jobTicketInvoice.DueDate.Value : DateTime.Now;
                                existingInvoice.PrivateNote = jobTicketInvoice.Description;
                                existingInvoice.CustomerMemo = new MemoRef() { Value = jobTicketInvoice.CustomerNote };
                                existingInvoice.TxnDateSpecified = true;
                                existingInvoice.MetaData = new ModificationMetaData
                                {
                                    CreateTime = jobTicketInvoice.CreatedDate,
                                    LastUpdatedTime = jobTicketInvoice.UpdatedDate != null ? jobTicketInvoice.UpdatedDate.Value : jobTicketInvoice.CreatedDate,
                                };


                                servicecontext.RequestId = _quickBookHelper.GetGuid();

                                existingInvoice.BillAddr = new PhysicalAddress
                                {
                                    Line1 = jobTicketInvoice.BillingAddress
                                };

                                Intuit.Ipp.Data.Invoice addedUpdatedInvoice = new Intuit.Ipp.Data.Invoice();
                                if (!invoiceExists)
                                {
                                    addedUpdatedInvoice = _quickBookHelper.Add<Intuit.Ipp.Data.Invoice>(servicecontext, existingInvoice);
                                }
                                else
                                {
                                    addedUpdatedInvoice = _quickBookHelper.Update<Intuit.Ipp.Data.Invoice>(servicecontext, existingInvoice);
                                    var existingExpenseDoc = _quickBookHelper.GetAllInvoiceAttchmenById(servicecontext, addedUpdatedInvoice.Id);
                                    foreach (var item in existingExpenseDoc)
                                    {
                                        Attachable attachableToDelete = new Attachable
                                        {
                                            Id = item.Id
                                        };
                                        _quickBookHelper.Delete(servicecontext, attachableToDelete);
                                    }
                                }

                                _logger.LogInformation($"QuickbookRepository SyncInvoice - {JsonConvert.SerializeObject(addedUpdatedInvoice)}");

                                if (!string.IsNullOrWhiteSpace(addedUpdatedInvoice.Id))
                                {
                                    var qbCustomer = _quickBookHelper.GetCustomerById(servicecontext, objCustomer.Id);
                                    if (qbCustomer != null)
                                    {
                                        var existingCustomer = db.Customer.FirstOrDefault(p => p.QuickBookId == qbCustomer.Id);
                                        if (existingCustomer != null)
                                        {
                                            existingCustomer.QbBalance = qbCustomer.Balance;
                                            existingCustomer.QbBalanceWithJobs = qbCustomer.BalanceWithJobs;
                                            db.Customer.Update(existingCustomer);
                                        }
                                    }
                                    jobTicketInvoice.QuickBookInvoiceId = addedUpdatedInvoice.Id;
                                    jobTicketInvoice.DocNumber = addedUpdatedInvoice.DocNumber;
                                    jobTicketInvoice.IsQuickBookInvoice = true;
                                    db.JobTicketInvoice.Update(jobTicketInvoice);
                                    db.SaveChanges();
                                }
                                SaveDoc doc = new SaveDoc();
                                var invoiceAttchments = db.JobTicketInvoiceDocuments.Where(p => p.InvoiceId == jobTicketInvoice.Id).ToList();
                                if (invoiceAttchments.Any())
                                {
                                    foreach (var item in invoiceAttchments)
                                    {
                                        var filePath = _hostingEnvironment.ContentRootPath + doc.GetImageURL(item.FileName, ImageTypeEnum.JobTicketInvoiceDocument);
                                        if (File.Exists(filePath))
                                        {
                                            var OriginalFileName = item.OriginalFileName.ToLower().EndsWith(Path.GetExtension(filePath).ToLowerInvariant()) ? item.OriginalFileName : item.OriginalFileName + Path.GetExtension(filePath).ToLowerInvariant();
                                            // Create an Attachable object
                                            Attachable attachment = new Attachable
                                            {
                                                FileName = OriginalFileName,
                                                ContentType = GetContentType(filePath), // Assuming the file is a PDF
                                                Note = "Invoice Attachment",
                                                AttachableRef = new[]
                                            {
                                                        new AttachableRef
                                                        {
                                                            EntityRef = new ReferenceType
                                                            {
                                                        type = "Invoice",
                                                                Value = addedUpdatedInvoice.Id
                                                    }
                                                }
                                           }
                                            };

                                            byte[] fileContent = File.ReadAllBytes(filePath);
                                            using (MemoryStream fileStream = new MemoryStream(fileContent))
                                            {
                                                // Upload the attachment
                                                DataService service = new DataService(servicecontext);
                                                Attachable addedAttachment = service.Upload(attachment, fileStream);
                                                if (addedAttachment != null)
                                                    item.QuickBookId = addedAttachment.Id;
                                            }
                                        }
                                        db.SaveChanges();
                                    }

                                    response.Message = "Invoice Sync with QuickBook";
                                    #endregion
                                }
                                else
                                {
                                    response.Message = "Item not mapped with quickbook";
                                    response.Code = (int)HttpStatusCode.BadRequest;
                                }
                                #endregion
                            }
                            else
                            {
                                response.Message = "Customer is not valid";
                                response.Code = (int)HttpStatusCode.BadRequest;
                            }
                        }
                        else
                        {
                            response.Message = "JobTicket invoice not found.";
                            response.Code = (int)HttpStatusCode.BadRequest;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncInvoice - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync Our Customer with QuickBook
        public ApiResponseModel SyncCustomerWithQuickBooks(Customer customer)
        {
            var customerJson = customer != null
                ? System.Text.Json.JsonSerializer.Serialize(customer)
                : "null";

            _logger.LogInformation("SyncCustomerWithQuickBooks request parameter: {Customer}", customerJson);
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    // Check if customer exists in QuickBooks
                    Intuit.Ipp.Data.Customer existingCustomer = null;
                    if (!string.IsNullOrWhiteSpace(customer.QuickBookId))
                    {
                        existingCustomer = _quickBookHelper.FindCustomerById(servicecontext, Convert.ToInt32(customer.QuickBookId));
                    }

                    if (existingCustomer == null)
                    {
                        // Add new customer
                        var newCustomer = new Intuit.Ipp.Data.Customer
                        {
                            DisplayName = customer.CustomerName,
                            PrimaryPhone = new TelephoneNumber { FreeFormNumber = customer.Phone },
                            PrimaryEmailAddr = new EmailAddress { Address = customer.Email },
                            BillAddr = new PhysicalAddress
                            {
                                Line1 = customer.Address,
                                City = db.CityMaster.FirstOrDefault(p => p.CityId == customer.CityId)?.CityName,  // Replace with actual city
                                CountrySubDivisionCode = db.CountyMaster.FirstOrDefault(p => p.CountyId == customer.CountyId)?.CountyName,
                                PostalCode = customer.ZipCode
                            }
                        };
                        var addedCustomer = _quickBookHelper.Add<Intuit.Ipp.Data.Customer>(servicecontext, newCustomer);
                        customer.QuickBookId = addedCustomer.Id;
                        db.Customer.Update(customer);
                    }
                    else
                    {
                        // Update existing customer
                        existingCustomer.DisplayName = customer.CustomerName;
                        existingCustomer.PrimaryPhone = new TelephoneNumber { FreeFormNumber = customer.Phone };
                        existingCustomer.PrimaryEmailAddr = new EmailAddress { Address = customer.Email };
                        if (existingCustomer.BillAddr == null)
                        {
                            existingCustomer.BillAddr = new PhysicalAddress
                            {
                                Line1 = customer.Address,
                                City = db.CityMaster.FirstOrDefault(p => p.CityId == customer.CityId)?.CityName,  // Replace with actual city
                                CountrySubDivisionCode = db.CountyMaster.FirstOrDefault(p => p.CountyId == customer.CountyId)?.CountyName,
                                PostalCode = customer.ZipCode
                            };
                        }
                        else
                        {
                            existingCustomer.BillAddr.Line1 = customer.Address;
                            existingCustomer.BillAddr.City = db.CityMaster.FirstOrDefault(p => p.CityId == customer.CityId)?.CityName;
                            existingCustomer.BillAddr.CountrySubDivisionCode = db.CountyMaster.FirstOrDefault(p => p.CountyId == customer.CountyId)?.CountyName;
                            existingCustomer.BillAddr.PostalCode = customer.ZipCode;
                        }

                        var updatedCustomer = _quickBookHelper.Update<Intuit.Ipp.Data.Customer>(servicecontext, existingCustomer);
                        customer.QuickBookId = updatedCustomer.Id;
                        db.Customer.Update(customer);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncCustomerWithQuickBooks - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync Our Expense with QuickBook
        public ApiResponseModel SyncExpenseWithQuickBooks(Guid expenseId)
        {
            _logger.LogInformation("SyncExpenseWithQuickBooks request parameter: {ExpenseId}", expenseId.ToString());

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var expense = db.Expense.FirstOrDefault(p => p.ExpenseId == expenseId);
                if (expense == null)
                {
                    response.Message = "Expense not found.";
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                var expenseDetail = db.ExpenseDetail.Where(p => p.ExpenseId == expenseId).ToList();
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    bool expenseExists = true;
                    // Check if customer exists in QuickBooks
                    Intuit.Ipp.Data.Purchase existingExpense = null;
                    if (!string.IsNullOrWhiteSpace(expense.QuickBookId))
                    {
                        existingExpense = _quickBookHelper.GetExpenseById(servicecontext, expense.QuickBookId);
                    }
                    if (existingExpense == null)
                    {
                        expenseExists = false;
                        existingExpense = new Intuit.Ipp.Data.Purchase();
                    }

                    var paymentTermId = db.EquipmentPaymentMethod.FirstOrDefault(p => p.EquipmentPaymentId == expense.PaymentMethodId)?.QuickBookId;
                    var glCodeId = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == expense.PaymentAccountId)?.QuickBookId;
                    var branchLocationId = db.BranchLocation.FirstOrDefault(p => p.BranchId == expense.DepartmentId)?.QuickBookId;
                    string PayeeId = string.Empty;
                    PayeeId = db.VendorMaster.FirstOrDefault(p => p.Id == Convert.ToInt64(expense.PayeeId))?.QuickBookId;
                    if (string.IsNullOrEmpty(PayeeId))
                    {
                        PayeeId = db.Customer.FirstOrDefault(p => p.CustomerId == Convert.ToInt64(expense.PayeeId))?.QuickBookId;
                    }
                    if (string.IsNullOrEmpty(PayeeId))
                    {
                        PayeeId = db.QuickBookEmployee.FirstOrDefault(p => p.EmployeeId == Guid.Parse(expense.PayeeId))?.QuickBooksEmployeeId;
                    }

                    existingExpense.TxnDate = expense.ExpenseDate;
                    existingExpense.PrivateNote = expense.Reason;
                    existingExpense.PaymentTypeSpecified = true;
                    existingExpense.PaymentType = PaymentTypeEnum.Cash;
                    existingExpense.TotalAmt = expenseDetail.Sum(p => p.Amount).Value;
                    existingExpense.PaymentMethodRef = !string.IsNullOrEmpty(paymentTermId) ? new ReferenceType()
                    {
                        Value = paymentTermId
                    } : null;
                    existingExpense.AccountRef = !string.IsNullOrEmpty(glCodeId) ? new ReferenceType()
                    {
                        Value = glCodeId
                    } : null;
                    existingExpense.DocNumber = expense.ReferenceNo;
                    existingExpense.DepartmentRef = !string.IsNullOrEmpty(branchLocationId) ? new ReferenceType()
                    {
                        Value = branchLocationId
                    } : null;
                    existingExpense.EntityRef = new ReferenceType()
                    {
                        Value = PayeeId,
                    };
                    List<Line> lineList = new List<Line>();
                    foreach (var expenseDet in expenseDetail)
                    {
                        var itemClassId = db.ItemClass.FirstOrDefault(p => p.ItemClassId == expenseDet.ItemClassId)?.QuickBookId;
                        var accountId = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == expenseDet.GlCodeId)?.QuickBookId;
                        var customerId = db.Customer.FirstOrDefault(p => p.CustomerId == expenseDet.CustomerId)?.QuickBookId;
                        lineList.Add(new Line
                        {
                            Description = expenseDet.Description,
                            Amount = expenseDet.Amount.Value,
                            AmountSpecified = true,
                            DetailTypeSpecified = true,
                            DetailType = LineDetailTypeEnum.AccountBasedExpenseLineDetail, // Specify the detail type
                            AnyIntuitObject = new AccountBasedExpenseLineDetail // Populate this property
                            {
                                AccountRef = !string.IsNullOrEmpty(accountId) ? new ReferenceType
                                {
                                    Value = accountId
                                } : null,
                                ClassRef = !string.IsNullOrEmpty(itemClassId) ? new ReferenceType
                                {
                                    Value = itemClassId
                                } : null,
                                CustomerRef = !string.IsNullOrEmpty(customerId) ? new ReferenceType
                                {
                                    Value = customerId
                                } : null
                            }
                        });
                    }
                    existingExpense.Line = lineList.ToArray();
                    Intuit.Ipp.Data.Purchase addedUpdatedExpense = new Intuit.Ipp.Data.Purchase();
                    if (!expenseExists)
                    {
                        addedUpdatedExpense = _quickBookHelper.Add<Intuit.Ipp.Data.Purchase>(servicecontext, existingExpense);
                    }
                    else
                    {
                        addedUpdatedExpense = _quickBookHelper.Update<Intuit.Ipp.Data.Purchase>(servicecontext, existingExpense);

                        var existingExpenseDoc = _quickBookHelper.GetAllExpenseAttchmenById(servicecontext, addedUpdatedExpense.Id);
                        foreach (var item in existingExpenseDoc)
                        {
                            Attachable attachableToDelete = new Attachable
                            {
                                Id = item.Id
                            };
                            _quickBookHelper.Delete(servicecontext, attachableToDelete);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(addedUpdatedExpense.Id))
                    {
                        expense.QuickBookId = addedUpdatedExpense.Id;
                        db.Expense.Update(expense);
                        db.SaveChanges();
                    }

                    SaveDoc doc = new SaveDoc();
                    var expenseReciepts = db.ExpenseReceipts.Where(p => p.ExpenseId == expense.ExpenseId).ToList();
                    if (expenseReciepts.Any())
                    {
                        foreach (var item in expenseReciepts)
                        {
                            var filePath = _hostingEnvironment.ContentRootPath + doc.GetImageURL(item.FileName, ImageTypeEnum.ExpenseDocument);
                            if (File.Exists(filePath))
                            {
                                // Create an Attachable object
                                Attachable attachment = new Attachable
                                {
                                    FileName = item.OriginalFileName,
                                    ContentType = GetContentType(filePath), // Assuming the file is a PDF
                                    Note = "Expense Attachment",
                                    AttachableRef = new[]
                                    {
                                                        new AttachableRef
                                                        {
                                                            EntityRef = new ReferenceType
                                                            {
                                                                type = "Purchase",
                                                                Value = addedUpdatedExpense.Id
                                                            }
                                                        }
                                                    }
                                };

                                byte[] fileContent = File.ReadAllBytes(filePath);
                                using (MemoryStream fileStream = new MemoryStream(fileContent))
                                {
                                    // Upload the attachment
                                    DataService service = new DataService(servicecontext);
                                    Attachable addedAttachment = service.Upload(attachment, fileStream);
                                    item.QuickBookId = addedAttachment.Id;
                                }
                            }
                        }
                        db.SaveChanges();
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncExpenseWithQuickBooks - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync Our Item Class with QuickBook
        public ApiResponseModel SyncItemClassWithQuickBooks(ItemClass itemClass)
        {
            var itemClassJson = itemClass != null
                ? System.Text.Json.JsonSerializer.Serialize(itemClass)
                : "null";

            _logger.LogInformation("SyncItemClassWithQuickBooks request parameter: {ItemClass}", itemClassJson);

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    // Check if customer exists in QuickBooks
                    Intuit.Ipp.Data.Class existingClass = null;
                    if (!string.IsNullOrWhiteSpace(itemClass.QuickBookId))
                    {
                        existingClass = _quickBookHelper.GetItemClassById(servicecontext, itemClass.QuickBookId);
                    }

                    if (existingClass == null)
                    {
                        // Add new customer
                        var newClass = new Intuit.Ipp.Data.Class
                        {
                            Name = itemClass.ItemClassName,
                            FullyQualifiedName = itemClass.ItemClassName,
                        };
                        var addedClass = _quickBookHelper.Add<Intuit.Ipp.Data.Class>(servicecontext, newClass);
                        itemClass.QuickBookId = addedClass.Id;
                    }
                    else
                    {
                        existingClass.Name = itemClass.ItemClassName;
                        existingClass.FullyQualifiedName = itemClass.ItemClassName;
                        var updatedCustomer = _quickBookHelper.Update<Intuit.Ipp.Data.Class>(servicecontext, existingClass);
                        itemClass.QuickBookId = updatedCustomer.Id;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncItemClassWithQuickBooks - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync Our Payment Method with QuickBook
        public ApiResponseModel SyncPaymentMethodWithQuickBooks(EquipmentPaymentMethod equipmentPaymentMethod)
        {
            var paymentMethodJson = equipmentPaymentMethod != null
                ? System.Text.Json.JsonSerializer.Serialize(equipmentPaymentMethod)
                : "null";

            _logger.LogInformation("SyncPaymentMethodWithQuickBooks request parameter: {EquipmentPaymentMethod}", paymentMethodJson);

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    // Check if customer exists in QuickBooks
                    Intuit.Ipp.Data.PaymentMethod existingPaymentMethod = null;
                    if (!string.IsNullOrWhiteSpace(equipmentPaymentMethod.QuickBookId))
                    {
                        existingPaymentMethod = _quickBookHelper.GetPaymentMethodById(servicecontext, equipmentPaymentMethod.QuickBookId);
                    }

                    if (existingPaymentMethod == null)
                    {
                        // Add new customer
                        var newPaymentMethod = new Intuit.Ipp.Data.PaymentMethod
                        {
                            Name = equipmentPaymentMethod.PaymentMethodName,
                        };
                        var addedPaymentMethod = _quickBookHelper.Add<Intuit.Ipp.Data.PaymentMethod>(servicecontext, newPaymentMethod);
                        equipmentPaymentMethod.QuickBookId = addedPaymentMethod.Id;
                        db.EquipmentPaymentMethod.Update(equipmentPaymentMethod);
                    }
                    else
                    {
                        existingPaymentMethod.Name = equipmentPaymentMethod.PaymentMethodName;
                        var updatedPaymentMethod = _quickBookHelper.Update<Intuit.Ipp.Data.PaymentMethod>(servicecontext, existingPaymentMethod);
                        equipmentPaymentMethod.QuickBookId = updatedPaymentMethod.Id;
                        db.EquipmentPaymentMethod.Update(equipmentPaymentMethod);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncPaymentMethodWithQuickBooks - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync Our Branch Location with QuickBook
        public ApiResponseModel SyncBranchLocationWithQuickBooks(BranchLocation branchLocation)
        {
            var branchLocationJson = branchLocation != null
                ? System.Text.Json.JsonSerializer.Serialize(branchLocation)
                : "null";

            _logger.LogInformation("SyncBranchLocationWithQuickBooks request parameter: {BranchLocation}", branchLocationJson);


            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var syncSetting = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbBranchLOcation")?.Value;
                bool isSyncEnabled = !string.IsNullOrEmpty(syncSetting) && bool.Parse(syncSetting);
                if (!isSyncEnabled)
                {
                    response.Message = "Branch location sync with QuickBooks is disabled by setting.";
                    response.Code = (int)HttpStatusCode.Forbidden;
                    return response;
                }
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    // Check if customer exists in QuickBooks
                    Intuit.Ipp.Data.Department existingDepartment = null;
                    if (!string.IsNullOrWhiteSpace(branchLocation.QuickBookId))
                    {
                        existingDepartment = _quickBookHelper.GetDepartmentById(servicecontext, branchLocation.QuickBookId);
                    }

                    if (existingDepartment == null)
                    {
                        // Add new customer
                        var newDepartment = new Intuit.Ipp.Data.Department
                        {
                            Name = branchLocation.BranchLocationName,
                            Address = new PhysicalAddress
                            {
                                Line1 = branchLocation.Address,
                                City = db.CityMaster.FirstOrDefault(p => p.CityId == branchLocation.CityId)?.CityName,  // Replace with actual city
                                CountrySubDivisionCode = db.CountyMaster.FirstOrDefault(p => p.CountyId == branchLocation.CountyId)?.CountyName,
                                PostalCode = branchLocation.ZipCode
                            }
                        };
                        var addedDepartment = _quickBookHelper.Add<Intuit.Ipp.Data.Department>(servicecontext, newDepartment);
                        branchLocation.QuickBookId = addedDepartment.Id;
                        db.BranchLocation.Update(branchLocation);
                    }
                    else
                    {
                        existingDepartment.Name = branchLocation.BranchLocationName;
                        if (existingDepartment.Address == null)
                        {
                            existingDepartment.Address = new PhysicalAddress
                            {
                                Line1 = branchLocation.Address,
                                City = db.CityMaster.FirstOrDefault(p => p.CityId == branchLocation.CityId)?.CityName,  // Replace with actual city
                                CountrySubDivisionCode = db.CountyMaster.FirstOrDefault(p => p.CountyId == branchLocation.CountyId)?.CountyName,
                                PostalCode = branchLocation.ZipCode
                            };
                        }
                        else
                        {
                            existingDepartment.Address.Line1 = branchLocation.Address;
                            existingDepartment.Address.City = db.CityMaster.FirstOrDefault(p => p.CityId == branchLocation.CityId)?.CityName;
                            existingDepartment.Address.CountrySubDivisionCode = db.CountyMaster.FirstOrDefault(p => p.CountyId == branchLocation.CountyId)?.CountyName;
                            existingDepartment.Address.PostalCode = branchLocation.ZipCode;
                        }
                        var updatedDepartment = _quickBookHelper.Update<Intuit.Ipp.Data.Department>(servicecontext, existingDepartment);
                        branchLocation.QuickBookId = updatedDepartment.Id;
                        db.BranchLocation.Update(branchLocation);
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncBranchLocationWithQuickBooks - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync Our GLCode with QuickBook
        public ApiResponseModel SyncGLCodeWithQuickBooks(EquipmentGLCode equipmentGLCode)
        {
            var glCodeJson = equipmentGLCode != null
               ? System.Text.Json.JsonSerializer.Serialize(equipmentGLCode)
               : "null";

            _logger.LogInformation("SyncGLCodeWithQuickBooks request parameter: {EquipmentGLCode}", glCodeJson);

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    // Check if customer exists in QuickBooks
                    Intuit.Ipp.Data.Account existingGLCode = null;
                    if (!string.IsNullOrWhiteSpace(equipmentGLCode.QuickBookId))
                    {
                        existingGLCode = _quickBookHelper.GetGLCodeById(servicecontext, equipmentGLCode.QuickBookId);
                    }
                    string accountType = db.AccountTypeMaster.FirstOrDefault(p => p.AccountTypeId == equipmentGLCode.AccountTypeId)?.AccountSystemName;
                    string accountDetailType = db.AccountDetailTypeMaster.FirstOrDefault(p => p.AccountDetailTypeId == equipmentGLCode.AccountDetailTypeId)?.AccountDetailTypeName;
                    string parentGlCodeId = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == equipmentGLCode.ParentGLCodeId)?.QuickBookId;
                    if (existingGLCode == null)
                    {
                        // Add new customer
                        var newGLCode = new Intuit.Ipp.Data.Account
                        {
                            AcctNum = equipmentGLCode.GLCode,
                            Name = equipmentGLCode.GLName,
                            FullyQualifiedName = equipmentGLCode.GLName,
                            AccountType = !string.IsNullOrEmpty(accountType) && Enum.TryParse(accountType, true, out AccountTypeEnum parsedAccountType) ? parsedAccountType : AccountTypeEnum.Income,
                            AccountSubType = !string.IsNullOrEmpty(accountDetailType) ? Convert.ToString(MapToAccountSubType(accountDetailType)) : null,
                            Description = equipmentGLCode.Note,
                            SubAccount = equipmentGLCode.IsSubGLCode,
                            ParentRef = !string.IsNullOrEmpty(parentGlCodeId) ? new ReferenceType()
                            {
                                Value = parentGlCodeId
                            } : null
                        };
                        var addedGLCode = _quickBookHelper.Add<Intuit.Ipp.Data.Account>(servicecontext, newGLCode);
                        equipmentGLCode.QuickBookId = addedGLCode.Id;
                        db.EquipmentGLCode.Update(equipmentGLCode);
                    }
                    else
                    {
                        existingGLCode.AcctNum = equipmentGLCode.GLCode;
                        existingGLCode.Name = equipmentGLCode.GLName;
                        existingGLCode.FullyQualifiedName = equipmentGLCode.GLName;
                        existingGLCode.AccountType = !string.IsNullOrEmpty(accountType) && Enum.TryParse(accountType, true, out AccountTypeEnum parsedAccountType) ? parsedAccountType : AccountTypeEnum.Income;
                        existingGLCode.AccountSubType = !string.IsNullOrEmpty(accountDetailType) ? Convert.ToString(MapToAccountSubType(accountDetailType)) : null;
                        existingGLCode.Description = equipmentGLCode.Note;
                        existingGLCode.SubAccount = equipmentGLCode.IsSubGLCode;
                        existingGLCode.ParentRef = !string.IsNullOrEmpty(parentGlCodeId) ? new ReferenceType()
                        {
                            Value = parentGlCodeId
                        } : null;
                        var updatedGLCode = _quickBookHelper.Update<Intuit.Ipp.Data.Account>(servicecontext, existingGLCode);
                        equipmentGLCode.QuickBookId = updatedGLCode.Id;
                        db.EquipmentGLCode.Update(equipmentGLCode);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncGLCodeWithQuickBooks - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync Our GLCode with QuickBook
        public ApiResponseModel SyncVendorWithQuickBooks(VendorMaster vendorMaster)
        {
            var vendorJson = vendorMaster != null
                ? System.Text.Json.JsonSerializer.Serialize(vendorMaster)
                : "null";

            _logger.LogInformation("SyncVendorWithQuickBooks request parameter: {VendorMaster}", vendorJson);


            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    // Check if customer exists in QuickBooks
                    Intuit.Ipp.Data.Vendor existingVendor = null;
                    if (!string.IsNullOrWhiteSpace(vendorMaster.QuickBookId))
                    {
                        existingVendor = _quickBookHelper.GetVendorById(servicecontext, vendorMaster.QuickBookId);
                    }
                    if (existingVendor == null)
                    {
                        // Add new customer
                        var newVendor = new Intuit.Ipp.Data.Vendor
                        {
                            AcctNum = vendorMaster.VendorID,
                            DisplayName = vendorMaster.VendorName,
                            CompanyName = vendorMaster.CompanyName,
                            ContactName = vendorMaster.ContactName,
                            Notes = vendorMaster.Note,
                            PrimaryEmailAddr = new EmailAddress() { Address = vendorMaster.Email },
                            WebAddr = new WebSiteAddress() { URI = vendorMaster.Web },
                            PrimaryPhone = new TelephoneNumber() { FreeFormNumber = vendorMaster.Phone1 },
                            AlternatePhone = new TelephoneNumber() { FreeFormNumber = vendorMaster.Phone2 },
                            BillAddr = new PhysicalAddress
                            {
                                Line1 = vendorMaster.BillingAddress,
                                City = db.CityMaster.FirstOrDefault(p => p.CityId == vendorMaster.BillingAddressCityId)?.CityName,  // Replace with actual city
                                CountrySubDivisionCode = db.CountyMaster.FirstOrDefault(p => p.CountyId == vendorMaster.BillingAddressCountyId)?.CountyName,
                                PostalCode = vendorMaster.BillingAddressZipCode
                            }
                        };
                        var addedVendor = _quickBookHelper.Add<Intuit.Ipp.Data.Vendor>(servicecontext, newVendor);
                        vendorMaster.QuickBookId = addedVendor.Id;
                        db.VendorMaster.Update(vendorMaster);
                    }
                    else
                    {
                        existingVendor.AcctNum = vendorMaster.VendorID;
                        existingVendor.DisplayName = vendorMaster.VendorName;
                        existingVendor.CompanyName = vendorMaster.CompanyName;
                        existingVendor.ContactName = vendorMaster.ContactName;
                        existingVendor.Notes = vendorMaster.Note;
                        if (existingVendor.PrimaryEmailAddr == null)
                        {
                            existingVendor.PrimaryEmailAddr = new EmailAddress() { Address = vendorMaster.Email };
                        }
                        else
                        {
                            existingVendor.PrimaryEmailAddr.Address = vendorMaster.Email;
                        }
                        if (existingVendor.WebAddr == null)
                        {
                            existingVendor.WebAddr = new WebSiteAddress() { URI = vendorMaster.Web };
                        }
                        else
                        {
                            existingVendor.WebAddr.URI = vendorMaster.Web;
                        }
                        if (existingVendor.PrimaryPhone == null)
                        {
                            existingVendor.PrimaryPhone = new TelephoneNumber() { FreeFormNumber = vendorMaster.Phone1 };
                        }
                        else
                        {
                            existingVendor.PrimaryPhone.FreeFormNumber = vendorMaster.Phone1;
                        }
                        if (existingVendor.AlternatePhone == null)
                        {
                            existingVendor.AlternatePhone = new TelephoneNumber() { FreeFormNumber = vendorMaster.Phone2 };
                        }
                        else
                        {
                            existingVendor.AlternatePhone.FreeFormNumber = vendorMaster.Phone2;
                        }
                        if (existingVendor.BillAddr == null)
                        {
                            existingVendor.BillAddr = new PhysicalAddress
                            {
                                Line1 = vendorMaster.BillingAddress,
                                City = db.CityMaster.FirstOrDefault(p => p.CityId == vendorMaster.BillingAddressCityId)?.CityName,  // Replace with actual city
                                CountrySubDivisionCode = db.CountyMaster.FirstOrDefault(p => p.CountyId == vendorMaster.BillingAddressCountyId)?.CountyName,
                                PostalCode = vendorMaster.BillingAddressZipCode
                            };
                        }
                        else
                        {
                            existingVendor.BillAddr.Line1 = vendorMaster.BillingAddress;
                            existingVendor.BillAddr.City = db.CityMaster.FirstOrDefault(p => p.CityId == vendorMaster.BillingAddressCityId)?.CityName;
                            existingVendor.BillAddr.CountrySubDivisionCode = db.CountyMaster.FirstOrDefault(p => p.CountyId == vendorMaster.BillingAddressCountyId)?.CountyName;
                            existingVendor.BillAddr.PostalCode = vendorMaster.BillingAddressZipCode;
                        }

                        var updatedVendor = _quickBookHelper.Update<Intuit.Ipp.Data.Vendor>(servicecontext, existingVendor);
                        vendorMaster.QuickBookId = updatedVendor.Id;
                        db.VendorMaster.Update(vendorMaster);
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncVendorWithQuickBooks - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync User (Employee) with QuickBooks
        public ApiResponseModel SyncUserWithQuickBooks(Rogue.Common.DBModels.User user)
        {
            var userJson = user != null
               ? System.Text.Json.JsonSerializer.Serialize(user)
               : "null";

            _logger.LogInformation("SyncUserWithQuickBooks request parameter: {User}", userJson);

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for QuickBooks.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    // Check if the employee exists in QuickBooks
                    Intuit.Ipp.Data.Employee existingEmployee = null;
                    if (!string.IsNullOrWhiteSpace(user.QuickBookId))
                    {
                        existingEmployee = _quickBookHelper.GetEmployeeById(servicecontext, user.EmployeeID);
                    }

                    if (existingEmployee == null)
                    {
                        var newEmployee = new Intuit.Ipp.Data.Employee
                        {
                            GivenName = user.FirstName,
                            FamilyName = user.LastName,
                            DisplayName = user.FirstName + " " + user.LastName,
                            PrimaryEmailAddr = new EmailAddress { Address = user.EmailId },
                            PrimaryPhone = new TelephoneNumber { FreeFormNumber = user.PhoneNumber },
                            BillRate = user.BillingRate,
                            BirthDate = user.DateOfBirth.HasValue ? user.DateOfBirth.Value : DateTime.Now,
                            SSN = user.SocialSecurityNo,
                            Active = true
                        };

                        var addedEmployee = _quickBookHelper.Add<Intuit.Ipp.Data.Employee>(servicecontext, newEmployee);
                        user.QuickBookId = addedEmployee.Id;
                        db.Users.Update(user);
                        db.SaveChanges();
                    }
                    else
                    {
                        existingEmployee.GivenName = user.FirstName;
                        existingEmployee.FamilyName = user.LastName;
                        existingEmployee.DisplayName = user.FirstName + " " + user.LastName;
                        existingEmployee.PrimaryEmailAddr = new EmailAddress { Address = user.EmailId };
                        existingEmployee.PrimaryPhone = new TelephoneNumber { FreeFormNumber = user.PhoneNumber };
                        existingEmployee.BillRate = user.BillingRate;
                        existingEmployee.BirthDate = user.DateOfBirth.HasValue ? user.DateOfBirth.Value : DateTime.Now;
                        existingEmployee.SSN = user.SocialSecurityNo;

                        var updatedEmployee = _quickBookHelper.Update<Intuit.Ipp.Data.Employee>(servicecontext, existingEmployee);
                        user.QuickBookId = updatedEmployee.Id;
                        db.Users.Update(user);
                        db.SaveChanges();
                    }

                    response.Message = "User synced with QuickBooks successfully.";
                    response.Code = (int)HttpStatusCode.OK;
                }
                else
                {
                    response.Message = "QuickBooks settings not found.";
                    response.Code = (int)HttpStatusCode.BadRequest;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncUserWithQuickBooks - {ex}");
                response.Message = "An error occurred while syncing user with QuickBooks.";
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }
        #endregion


        #region Sync Our Item Code With Quickbook
        public ApiResponseModel SyncItemCodeWithQuickBooks(ItemCode itemCode, string mItemCodeDeleteIds, List<ItemCode> mitemCodeList)
        {
            var itemCodeJson = itemCode != null
            ? System.Text.Json.JsonSerializer.Serialize(itemCode)
            : "null";

            var itemCodeListJson = mitemCodeList != null
                ? System.Text.Json.JsonSerializer.Serialize(mitemCodeList)
                : "null";

            _logger.LogInformation(
                "SyncItemCodeWithQuickBooks request parameters: ItemCode={ItemCode}, DeleteIds={DeleteIds}, ItemCodeList={ItemCodeList}",
                itemCodeJson,
                mItemCodeDeleteIds ?? "null",
                itemCodeListJson
            );

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    Intuit.Ipp.Data.Item existingItem = null;
                    if (!string.IsNullOrWhiteSpace(itemCode.QuickBookId))
                    {
                        existingItem = _quickBookHelper.GetItemCodeById(servicecontext, itemCode.QuickBookId);
                    }

                    string glCodeIncomeId = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == itemCode.GLCodeIdIncome)?.QuickBookId;
                    string glCodeExpenseId = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == itemCode.GLCodeIdExpense)?.QuickBookId;
                    string itemClassId = db.ItemClass.FirstOrDefault(p => p.ItemClassId == itemCode.ItemClassId)?.QuickBookId;
                    if (existingItem == null)
                    {
                        var newItem = new Intuit.Ipp.Data.Item
                        {
                            Name = itemCode.ItemDescription,
                            Sku = itemCode.ItemCodeName,
                            FullyQualifiedName = itemCode.ItemCodeName,
                            Taxable = itemCode.IsTaxable,
                            ClassRef = !string.IsNullOrEmpty(itemClassId) ? new ReferenceType()
                            {
                                Value = itemClassId
                            } : null,
                            IncomeAccountRef = !string.IsNullOrEmpty(glCodeIncomeId) ? new ReferenceType()
                            {
                                Value = glCodeIncomeId
                            } : null,
                            ExpenseAccountRef = !string.IsNullOrEmpty(glCodeExpenseId) ? new ReferenceType()
                            {
                                Value = glCodeExpenseId
                            } : null,
                            Type = Intuit.Ipp.Data.ItemTypeEnum.Service,
                            TypeSpecified = true,
                            Active = true,
                        };
                        var addedItem = _quickBookHelper.Add<Intuit.Ipp.Data.Item>(servicecontext, newItem);
                        itemCode.QuickBookId = addedItem.Id;
                        db.ItemCode.Update(itemCode);
                    }
                    else
                    {
                        existingItem.Name = itemCode.ItemDescription;
                        existingItem.Sku = itemCode.ItemCodeName;
                        existingItem.FullyQualifiedName = itemCode.ItemCodeName;
                        existingItem.Taxable = itemCode.IsTaxable;
                        existingItem.ClassRef = !string.IsNullOrEmpty(itemClassId) ? new ReferenceType()
                        {
                            Value = itemClassId
                        } : null;
                        existingItem.IncomeAccountRef = !string.IsNullOrEmpty(glCodeIncomeId) ? new ReferenceType()
                        {
                            Value = glCodeIncomeId
                        } : null;
                        existingItem.ExpenseAccountRef = !string.IsNullOrEmpty(glCodeExpenseId) ? new ReferenceType()
                        {
                            Value = glCodeExpenseId
                        } : null;
                        existingItem.Type = Intuit.Ipp.Data.ItemTypeEnum.Service;
                        existingItem.TypeSpecified = true;
                        existingItem.Active = true;

                        var updatedItem = _quickBookHelper.Update<Intuit.Ipp.Data.Item>(servicecontext, existingItem);
                        itemCode.QuickBookId = updatedItem.Id;
                        db.ItemCode.Update(itemCode);
                    }

                    if (!string.IsNullOrEmpty(mItemCodeDeleteIds))
                    {
                        foreach (var item in mItemCodeDeleteIds.Split(','))
                        {
                            var icode = db.ItemCode.FirstOrDefault(r => r.ItemCodeId == Guid.Parse(item));
                            if (!string.IsNullOrWhiteSpace(icode.QuickBookId))
                            {
                                existingItem = _quickBookHelper.GetItemCodeById(servicecontext, icode.QuickBookId);
                                if (existingItem != null)
                                {
                                    existingItem.Active = false;
                                    _quickBookHelper.Update<Intuit.Ipp.Data.Item>(servicecontext, existingItem);
                                }
                            }
                        }
                    }

                    foreach (var item in mitemCodeList)
                    {
                        if (!string.IsNullOrWhiteSpace(item.QuickBookId))
                        {
                            existingItem = _quickBookHelper.GetItemCodeById(servicecontext, item.QuickBookId);
                        }

                        glCodeIncomeId = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == item.GLCodeIdIncome)?.QuickBookId;
                        glCodeExpenseId = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == item.GLCodeIdExpense)?.QuickBookId;
                        itemClassId = db.ItemClass.FirstOrDefault(p => p.ItemClassId == item.ItemClassId)?.QuickBookId;
                        if (existingItem == null)
                        {
                            var newItem = new Intuit.Ipp.Data.Item
                            {
                                Name = item.ItemDescription,
                                FullyQualifiedName = item.ItemCodeName,
                                Taxable = item.IsTaxable,
                                ClassRef = !string.IsNullOrEmpty(itemClassId) ? new ReferenceType()
                                {
                                    Value = itemClassId
                                } : null,
                                IncomeAccountRef = !string.IsNullOrEmpty(glCodeIncomeId) ? new ReferenceType()
                                {
                                    Value = glCodeIncomeId
                                } : null,
                                ExpenseAccountRef = !string.IsNullOrEmpty(glCodeExpenseId) ? new ReferenceType()
                                {
                                    Value = glCodeExpenseId
                                } : null,
                                Type = Intuit.Ipp.Data.ItemTypeEnum.Service,
                                TypeSpecified = true,
                                Active = true
                            };
                            var addedItem = _quickBookHelper.Add<Intuit.Ipp.Data.Item>(servicecontext, newItem);
                            item.QuickBookId = addedItem.Id;
                            db.ItemCode.Update(item);
                        }
                        else
                        {
                            existingItem.Name = item.ItemDescription;
                            existingItem.FullyQualifiedName = item.ItemCodeName;
                            existingItem.Taxable = item.IsTaxable;
                            existingItem.ClassRef = !string.IsNullOrEmpty(itemClassId) ? new ReferenceType()
                            {
                                Value = itemClassId
                            } : null;
                            existingItem.IncomeAccountRef = !string.IsNullOrEmpty(glCodeIncomeId) ? new ReferenceType()
                            {
                                Value = glCodeIncomeId
                            } : null;
                            existingItem.ExpenseAccountRef = !string.IsNullOrEmpty(glCodeExpenseId) ? new ReferenceType()
                            {
                                Value = glCodeExpenseId
                            } : null;
                            existingItem.Type = Intuit.Ipp.Data.ItemTypeEnum.Service;
                            existingItem.TypeSpecified = true;
                            existingItem.Active = true;
                            var updatedItem = _quickBookHelper.Update<Intuit.Ipp.Data.Item>(servicecontext, existingItem);
                            item.QuickBookId = updatedItem.Id;
                            db.ItemCode.Update(item);
                        }
                    }

                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncItemCodeWithQuickBooks - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync Our Item Category With Quickbook
        public ApiResponseModel SyncItemCategoryWithQuickBooks(ItemCategory itemCategory)
        {
            var itemCategoryJson = itemCategory != null
                ? System.Text.Json.JsonSerializer.Serialize(itemCategory)
                : "null";

            _logger.LogInformation("SyncItemCategoryWithQuickBooks request parameter: {ItemCategory}", itemCategoryJson);

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    Intuit.Ipp.Data.Item existingItem = null;
                    if (!string.IsNullOrWhiteSpace(itemCategory.QuickBookId))
                    {
                        existingItem = _quickBookHelper.GetItemCodeById(servicecontext, itemCategory.QuickBookId);
                    }

                    string parentCategoryId = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == itemCategory.ParentCategoryId)?.QuickBookId;
                    if (existingItem == null)
                    {
                        var newItem = new Intuit.Ipp.Data.Item
                        {
                            Name = itemCategory.ItemCategoryName,
                            FullyQualifiedName = itemCategory.FullyQualifiedCategoryName,
                            Type = Intuit.Ipp.Data.ItemTypeEnum.Category,
                            SubItem = itemCategory.IsSubCategory,
                            SubItemSpecified = itemCategory.IsSubCategory == true ? true : false,
                            ParentRef = !string.IsNullOrEmpty(parentCategoryId) ? new ReferenceType()
                            {
                                Value = parentCategoryId
                            } : null,
                            TypeSpecified = true,
                            Active = true,
                        };
                        var addedItem = _quickBookHelper.Add<Intuit.Ipp.Data.Item>(servicecontext, newItem);
                        itemCategory.QuickBookId = addedItem.Id;
                        db.ItemCategory.Update(itemCategory);
                    }
                    else
                    {
                        existingItem.Name = itemCategory.ItemCategoryName;
                        existingItem.FullyQualifiedName = itemCategory.FullyQualifiedCategoryName;
                        existingItem.ParentRef = !string.IsNullOrEmpty(parentCategoryId) ? new ReferenceType()
                        {
                            Value = parentCategoryId
                        } : null;
                        existingItem.SubItem = itemCategory.IsSubCategory;
                        existingItem.Type = Intuit.Ipp.Data.ItemTypeEnum.Category;
                        existingItem.TypeSpecified = true;
                        existingItem.SubItemSpecified = itemCategory.IsSubCategory == true ? true : false;
                        existingItem.Active = true;

                        var updatedItem = _quickBookHelper.Update<Intuit.Ipp.Data.Item>(servicecontext, existingItem);
                        itemCategory.QuickBookId = updatedItem.Id;
                        db.ItemCategory.Update(itemCategory);
                    }

                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncItemCategoryWithQuickBooks - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync Our Item Code With Quickbook
        public ApiResponseModel SyncItemBundleCodeWithQuickBooks(Guid bundleId)
        {
            _logger.LogInformation("SyncItemBundleCodeWithQuickBooks request parameter: {BundleId}", bundleId.ToString());

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var bundle = db.Bundle.FirstOrDefault(p => p.Id == bundleId);
                if (bundle == null)
                {
                    response.Message = "Bundle not found.";
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    Intuit.Ipp.Data.Item existingItem = null;
                    if (!string.IsNullOrWhiteSpace(bundle.QuickBookId))
                    {
                        existingItem = _quickBookHelper.GetItemCodeById(servicecontext, bundle.QuickBookId);
                    }

                    var bundelDetail = db.BundleItemMapping.Where(p => p.BundleId == bundleId).ToList();
                    List<ItemComponentLine> itemGroupLines = new List<ItemComponentLine>();

                    if (bundelDetail.Any())
                    {
                        itemGroupLines = bundelDetail.Select(item => new ItemComponentLine
                        {
                            ItemRef = new ReferenceType
                            {
                                Value = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == item.ItemCodeId)?.QuickBookId
                            },
                            Qty = item.Qty,
                            QtySpecified = true
                        }).ToList();
                    }

                    if (existingItem == null)
                    {
                        var itemGroupDetail = new ItemGroupDetail
                        {
                            ItemGroupLine = itemGroupLines.ToArray()
                        };
                        var newItem = new Intuit.Ipp.Data.Item
                        {
                            Name = bundle.BundleName,
                            FullyQualifiedName = bundle.BundleName,
                            Description = bundle.SalesDescription,
                            PrintGroupedItems = bundle.IsDisplayPrintingOrSending,
                            Type = Intuit.Ipp.Data.ItemTypeEnum.Group,
                            TypeSpecified = true,
                            Active = true,
                            ItemGroupDetail = itemGroupDetail.ItemGroupLine
                        };
                        var addedItem = _quickBookHelper.Add<Intuit.Ipp.Data.Item>(servicecontext, newItem);
                        bundle.QuickBookId = addedItem.Id;
                    }
                    else
                    {
                        existingItem.Name = bundle.BundleName;
                        existingItem.FullyQualifiedName = bundle.BundleName;
                        existingItem.Description = bundle.SalesDescription;
                        existingItem.PrintGroupedItems = bundle.IsDisplayPrintingOrSending;
                        existingItem.Type = Intuit.Ipp.Data.ItemTypeEnum.Group;
                        existingItem.TypeSpecified = true;
                        existingItem.Active = true;
                        existingItem.ItemGroupDetail = new ItemGroupDetail().ItemGroupLine = itemGroupLines.ToArray();

                        var updatedItem = _quickBookHelper.Update<Intuit.Ipp.Data.Item>(servicecontext, existingItem);
                        bundle.QuickBookId = updatedItem.Id;
                    }

                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncItemCodeWithQuickBooks - {ex}");
                return null;
            }
            return response;
        }
        #endregion

        #region Sync Our Sales Tax With Quickbook
        public ApiResponseModel PullQuickBooksSalesTaxIntoDb()
        {
            var response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting == null)
                {
                    response.Message = "QuickBooks settings not found.";
                    response.Code = 400;
                    return response;
                }

                var ctx = GetServiceContext(qbSetting);
                if (ctx == null)
                {
                    response.Message = "Access token not exist for QuickBooks.";
                    response.Code = 400;
                    return response;
                }

                // Read active TaxCodes
                var codeQs = new QueryService<Intuit.Ipp.Data.TaxCode>(ctx);
                var taxCodes = codeQs.ExecuteIdsQuery("SELECT * FROM TaxCode WHERE Active = true").ToList();

                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();

                // AST detection: only TAX/NON present or no rate details
                var looksLikeAST = !taxCodes.Any() ||
                                   taxCodes.All(c => (c.Name?.ToUpper() == "TAX" || c.Name?.ToUpper() == "NON") &&
                                                     (c.SalesTaxRateList?.TaxRateDetail == null || c.SalesTaxRateList.TaxRateDetail.Length == 0));

                if (looksLikeAST)
                {
                    // Map/ensure two rows locally (TAX / NON). Keep your own display names/rates if you like.
                    UpsertSalesTaxRow("TAX", "TAX", 0m, 1, syncToken: "0", userId);
                    UpsertSalesTaxRow("NON", "NON", 0m, 1, syncToken: "0", userId);

                    db.SaveChanges();
                    response.Message = "AST detected. Mapped TAX/NON from QuickBooks.";
                    response.Code = 200;
                    return response;
                }

                // Non-AST: pull TaxRates referenced by the TaxCodes
                var rateIds = taxCodes
                    .SelectMany(c => c.SalesTaxRateList?.TaxRateDetail ?? Array.Empty<TaxRateDetail>())
                    .Select(d => d.TaxRateRef?.Value)
                    .Where(id => !string.IsNullOrWhiteSpace(id))
                    .Distinct()
                    .ToList();

                var rateQs = new QueryService<Intuit.Ipp.Data.TaxRate>(ctx);
                var ratesById = new Dictionary<string, Intuit.Ipp.Data.TaxRate>();

                // QBO query limit safety: fetch in chunks
                const int chunk = 100;
                for (int i = 0; i < rateIds.Count; i += chunk)
                {
                    var ids = rateIds.Skip(i).Take(chunk).Select(id => $"'{id}'");
                    var query = $"SELECT * FROM TaxRate WHERE Id IN ({string.Join(",", ids)})";
                    foreach (var r in rateQs.ExecuteIdsQuery(query))
                        ratesById[r.Id] = r;
                }
          
                // Upsert each TaxCode into your SalesTax table
                int upserts = 0;
                foreach (var rateEntry in ratesById)
                {
                    var taxRate = rateEntry.Value;

                    // Skip inactive rates if needed
                    if (!taxRate.Active)
                        continue;

                    UpsertSalesTaxRow(
                        qbId: taxRate.Id,
                        name: taxRate.Name,
                        rate: taxRate.RateValue,
                        active: taxRate.Active ? 1 : 0,
                        syncToken: taxRate.SyncToken,
                        userId
                    );
                    upserts++;
                }

                db.SaveChanges();
                response.Message = $"Upserted {upserts} Sales Tax rates from QuickBooks.";
                response.Code = 200;
                return response;
            }
            catch (Intuit.Ipp.Exception.IdsException iex)
            {
                _logger.LogError($"PullQuickBooksSalesTaxIntoDb - {iex}");
                return new ApiResponseModel { Code = 500, Message = "QuickBooks error while reading sales tax." };
            }
            catch (Exception ex)
            {
                _logger.LogError($"PullQuickBooksSalesTaxIntoDb - {ex}");
                return new ApiResponseModel { Code = 500, Message = "Unexpected error while reading sales tax." };
            }
        }

        //upsert by QuickBookId; if you need to, fall back by name.
        private void UpsertSalesTaxRow(string qbId, string name, decimal rate, int active, string syncToken, Guid createdBy)
        {
            var existing = db.SalesTax.FirstOrDefault(x => x.QuickBookId == qbId);
            if (existing == null)
            {
                existing = new SalesTax
                {
                    SalesTaxId = Guid.NewGuid(),
                    SalesTaxName = name,
                    Tax = rate,
                    Status = active,
                    QuickBookId = qbId,
                    SyncToken = syncToken,
                    CreatedBy = createdBy,
                    CreatedDate = DateTime.UtcNow
                };
                db.SalesTax.Add(existing);
            }
            else
            {
                existing.SalesTaxName = name;
                existing.Tax = rate;
                existing.Status = active;
                existing.SyncToken = syncToken;
                existing.UpdatedBy = createdBy;
                existing.UpdatedDate = DateTime.UtcNow;
                db.SalesTax.Update(existing);
            }
        }
        private string FindFirstTaxRateByValue(ServiceContext ctx, string targetTaxRateValue)
        {
            try
            {
                var codeQs = new QueryService<Intuit.Ipp.Data.TaxCode>(ctx);
                var taxCodes = codeQs.ExecuteIdsQuery("SELECT * FROM TaxCode WHERE Active = true").ToList();

                foreach (var taxCode in taxCodes)
                {
                    if (taxCode.SalesTaxRateList != null)
                    {
                        var firstMatchingRate = taxCode.SalesTaxRateList?.TaxRateDetail
                            .FirstOrDefault(rate => rate.TaxRateRef?.Value == targetTaxRateValue);

                        if (firstMatchingRate != null)
                        {
                            return taxCode.Id; 
                        }
                    }
                }

                return null; 
            }
            catch
            {
                return null;
            }
        }
        #endregion

        private AccountSubTypeEnum MapToAccountSubType(string accountDetailType)
        {
            _logger.LogInformation("MapToAccountSubType request parameter: {AccountDetailType}", accountDetailType ?? "null");

            if (string.IsNullOrEmpty(accountDetailType))
            {
                throw new ArgumentException("Account detail type cannot be null or empty.", nameof(accountDetailType));
            }

            switch (accountDetailType.Trim())
            {
                case "Accounts payable (A/P)":
                    return AccountSubTypeEnum.AccountsPayable;
                case "Accounts receivable (A/R)":
                    return AccountSubTypeEnum.AccountsReceivable;
                case "Cash":
                    return AccountSubTypeEnum.CashOnHand;
                case "Other Current Assets":
                    return AccountSubTypeEnum.OtherCurrentAssets;
                case "Fixed Asset Software":
                    return AccountSubTypeEnum.FixedAssetSoftware;
                case "Fixed Asset Copiers":
                    return AccountSubTypeEnum.FixedAssetCopiers;
                case "Fixed Asset Furniture":
                    return AccountSubTypeEnum.FixedAssetFurniture;
                case "Fixed Asset Phone":
                    return AccountSubTypeEnum.FixedAssetPhone;
                case "Fixed Asset Computers":
                    return AccountSubTypeEnum.FixedAssetComputers;
                case "Fixed Asset Other Tools Equipment":
                    return AccountSubTypeEnum.FixedAssetOtherToolsEquipment;
                case "Inventory":
                    return AccountSubTypeEnum.Inventory;
                case "Supplies & Materials":
                    return AccountSubTypeEnum.SuppliesMaterials;
                case "Supplies & Materials - COGS":
                    return AccountSubTypeEnum.SuppliesMaterialsCogs;
                case "Bad Debts":
                    return AccountSubTypeEnum.BadDebts;
                case "Cost of Labor":
                    return AccountSubTypeEnum.CostOfLabor;
                case "Cost of labor - COS":
                    return AccountSubTypeEnum.CostOfLaborCos;
                case "Depreciation":
                    return AccountSubTypeEnum.Depreciation;
                case "Amortization":
                    return AccountSubTypeEnum.Amortization;
                case "Interest Paid":
                    return AccountSubTypeEnum.InterestPaid;
                case "Mortgage Interest Home Office":
                    return AccountSubTypeEnum.MortgageInterestHomeOffice;
                case "Vehicle Loan Interest":
                    return AccountSubTypeEnum.InterestPaid;
                case "Sales Tax Payable":
                    return AccountSubTypeEnum.SalesTaxPayable;
                case "Retained Earnings":
                    return AccountSubTypeEnum.RetainedEarnings;
                case "Owner's Equity":
                case "Owners Equity":
                    return AccountSubTypeEnum.OwnersEquity;
                case "Notes Payable":
                case "Loan Payable":
                    return AccountSubTypeEnum.NotesPayable;
                case "Vehicle Repairs":
                    return AccountSubTypeEnum.VehicleRepairs;
                case "Vehicle Insurance":
                    return AccountSubTypeEnum.VehicleInsurance;
                case "Vehicle Lease":
                    return AccountSubTypeEnum.VehicleLease;
                case "Vehicle Registration":
                    return AccountSubTypeEnum.VehicleRegistration;
                case "Charitable Contributions":
                    return AccountSubTypeEnum.CharitableContributions;
                case "Advertising/Promotional":
                    return AccountSubTypeEnum.AdvertisingPromotional;
                case "Payroll Expenses":
                    return AccountSubTypeEnum.PayrollExpenses;
                case "Payroll Tax Payable":
                    return AccountSubTypeEnum.PayrollTaxPayable;
                case "Payroll Tax Expenses":
                    return AccountSubTypeEnum.PayrollTaxExpenses;
                case "Payroll Wage Expenses":
                    return AccountSubTypeEnum.PayrollWageExpenses;
                case "Other Miscellaneous Income":
                    return AccountSubTypeEnum.OtherMiscellaneousIncome;
                case "Trust Accounts - Liabilities":
                    return AccountSubTypeEnum.TrustAccountsLiabilities;
                case "Sales of Product Income":
                    return AccountSubTypeEnum.SalesOfProductIncome;
                case "Rents Held in Trust":
                    return AccountSubTypeEnum.RentsHeldInTrust;
                case "Rents in trust - Liability":
                    return AccountSubTypeEnum.RentsHeldInTrust;
                case "Buildings":
                    return AccountSubTypeEnum.Buildings;
                case "Land":
                    return AccountSubTypeEnum.Land;
                case "Equipment Rental":
                    return AccountSubTypeEnum.EquipmentRental;
                case "Equipment Rental - COS":
                    return AccountSubTypeEnum.EquipmentRental;
                case "State/Local Income Tax Payable":
                    return AccountSubTypeEnum.StateLocalIncomeTaxPayable;
                case "Other Current Liabilities":
                    return AccountSubTypeEnum.OtherCurrentLiabilities;
                case "Federal Income Tax Payable":
                    return AccountSubTypeEnum.FederalIncomeTaxPayable;
                case "Utilities":
                    return AccountSubTypeEnum.Utilities;
                case "Utilities Home Office":
                    return AccountSubTypeEnum.Utilities;
                case "Communication":
                    return AccountSubTypeEnum.Communications;
                case "Dividend Income":
                    return AccountSubTypeEnum.DividendIncome;
                case "Goodwill":
                    return AccountSubTypeEnum.Goodwill;
                case "Other Long-term Assets":
                    return AccountSubTypeEnum.OtherLongTermAssets;
                case "Other Costs of Services - COS":
                    return AccountSubTypeEnum.OtherCostsOfServiceCos;
                case "Shipping, Freight & Delivery":
                    return AccountSubTypeEnum.ShippingFreightDelivery;
                case "Shipping, Freight & Delivery - COS":
                    return AccountSubTypeEnum.ShippingFreightDeliveryCos;
                case "Legal & Professional Fees":
                    return AccountSubTypeEnum.LegalProfessionalFees;
                case "Repairs and Maintenance Home Office":
                    return AccountSubTypeEnum.RepairsAndMaintainceHomeOffice;
                case "Repair & Maintenance":
                    return AccountSubTypeEnum.RepairMaintenance;
                case "Insurance":
                    return AccountSubTypeEnum.Insurance;
                case "Homeowner Rental Insurance":
                    return AccountSubTypeEnum.Insurance;
                case "Cash on hand":
                    return AccountSubTypeEnum.CashOnHand;
                case "Checking":
                    return AccountSubTypeEnum.Checking;
                case "Savings":
                    return AccountSubTypeEnum.Savings;
                case "Travel":
                case "Travel Meals":
                    return AccountSubTypeEnum.TravelMeals;
                case "Entertainment":
                    return AccountSubTypeEnum.Entertainment;
                case "Entertainment Meals":
                    return AccountSubTypeEnum.EntertainmentMeals;
                case "Bank Charges":
                    return AccountSubTypeEnum.BankCharges;
                case "Auto":
                case "Gas And Fuel":
                    return AccountSubTypeEnum.GasAndFuel;
                case "Parking and Tolls":
                    return AccountSubTypeEnum.ParkingAndTolls;
                case "Wash and Road Services":
                    return AccountSubTypeEnum.WashAndRoadServices;
                default:
                    throw new ArgumentException($"Invalid or unsupported AccountSubType: {accountDetailType}");
            }
        }

        private string GetContentType(string filePath)
        {
            _logger.LogInformation("GetContentType request parameter: {FilePath}", filePath ?? "null");

            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            var mimeTypes = new Dictionary<string, string>
            {
                { ".txt", "text/plain" },
                { ".pdf", "application/pdf" },
                { ".doc", "application/msword" },
                { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
                { ".xls", "application/vnd.ms-excel" },
                { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
                { ".png", "image/png" },
                { ".jpg", "image/jpeg" },
                { ".jpeg", "image/jpeg" },
                { ".gif", "image/gif" },
                { ".csv", "text/csv" },
                // Add more extensions and MIME types as needed
            };

            return mimeTypes.ContainsKey(extension) ? mimeTypes[extension] : "application/octet-stream"; // Default MIME type
        }
        #region Delete QuickBook Records
        public ApiResponseModel DeleteQuickBookInvoice(string quickBooksSyncOrderId, bool isVoided = false)
        {
            _logger.LogInformation(
                "DeleteQuickBookInvoice request parameters: quickBooksSyncOrderId={QuickBooksSyncOrderId}, isVoided={IsVoided}",
                quickBooksSyncOrderId ?? "null",
                isVoided
            );

            ApiResponseModel response = new ApiResponseModel();
            if (quickBooksSyncOrderId != null && quickBooksSyncOrderId != " ")
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    Intuit.Ipp.Data.Invoice existingInvoice = _quickBookHelper.FindInvoiceById(servicecontext, Convert.ToInt32(quickBooksSyncOrderId));
                    if (existingInvoice.Id != null)
                    {
                        try
                        {
                            if (isVoided)
                            {
                                existingInvoice.status = Intuit.Ipp.Data.EntityStatusEnum.Voided;
                                existingInvoice.PrivateNote = "Voided";
                                DataService service = new DataService(servicecontext);
                                var invoice = service.Void(existingInvoice);
                                //var invoice = _quickBookHelper.Update<Intuit.Ipp.Data.Invoice>(servicecontext, existingInvoice);
                                if (invoice.status == Intuit.Ipp.Data.EntityStatusEnum.Voided)
                                {
                                    response.Message = "Quickbook invoice voided successfully.";
                                    response.Code = (int)HttpStatusCode.OK;
                                    return response;
                                }
                            }
                            else
                            {
                                var invoice = _quickBookHelper.Delete<Intuit.Ipp.Data.Invoice>(servicecontext, existingInvoice);
                                if (invoice.status == Intuit.Ipp.Data.EntityStatusEnum.Deleted)
                                {
                                    var existingInvoiceDoc = _quickBookHelper.GetAllInvoiceAttchmenById(servicecontext, quickBooksSyncOrderId);
                                    foreach (var item in existingInvoiceDoc)
                                    {
                                        Attachable attachableToDelete = new Attachable
                                        {
                                            Id = item.Id
                                        };
                                        _quickBookHelper.Delete(servicecontext, attachableToDelete);
                                    }

                                    response.Message = "Quickbook invoice deleted successfully.";
                                    response.Code = (int)HttpStatusCode.OK;
                                    return response;
                                }
                            }
                        }
                        catch (IdsException ex)
                        {

                            response.Code = (int)HttpStatusCode.BadRequest;
                            response.Message = $"QuickBooks Invoice Delete Operation Failed: <br> {ex}";
                            return response;
                        }
                    }
                }
            }
            else
            {
                response.Code = (int)HttpStatusCode.OK;
                response.Message = "Quickbook in invoice not found.";
            }
            return response;
        }
        #endregion

        #region Delete QuickBook customer Records
        public ApiResponseModel DeleteQuickBookCustomer(string quickBookId)
        {
            _logger.LogInformation(
                "DeleteQuickBookCustomer request parameter: quickBookId={QuickBookId}",
                quickBookId ?? "null"
            );

            ApiResponseModel response = new ApiResponseModel();
            if (quickBookId != null && quickBookId != " ")
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    Intuit.Ipp.Data.Customer existingInvoice = _quickBookHelper.FindCustomerById(servicecontext, Convert.ToInt32(quickBookId));
                    if (existingInvoice.Id != null)
                    {
                        try
                        {
                            existingInvoice.Active = false;
                            var customer = _quickBookHelper.Update<Intuit.Ipp.Data.Customer>(servicecontext, existingInvoice);
                            if (customer.Active == false)
                            {
                                response.Message = "Quickbook Customer deleted successfully.";
                                response.Code = (int)HttpStatusCode.OK;
                                return response;
                            }
                        }
                        catch (IdsException ex)
                        {

                            response.Code = (int)HttpStatusCode.BadRequest;
                            response.Message = $"QuickBooks Customer Delete Operation Failed: <br> {ex}";
                            return response;
                        }
                    }
                }
            }
            else
            {
                response.Code = (int)HttpStatusCode.OK;
                response.Message = "Quickbook in Customer not found.";
            }
            return response;
        }
        #endregion

        #region Delete QuickBook Purchase Expense Records
        public ApiResponseModel DeleteQuickBookExpense(string quickBookId)
        {
            _logger.LogInformation(
                "DeleteQuickBookExpense request parameter: quickBookId={QuickBookId}",
                quickBookId ?? "null"
            );

            ApiResponseModel response = new ApiResponseModel();

            if (!string.IsNullOrWhiteSpace(quickBookId))
            {
                var qbSetting = GetQuickbookSettings();

                if (qbSetting != null)
                {
                    var serviceContext = GetServiceContext(qbSetting);

                    if (serviceContext == null)
                    {
                        response.Message = "Access token not exist for QuickBooks.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    Intuit.Ipp.Data.Purchase existingExpense = _quickBookHelper.GetExpenseById(serviceContext, quickBookId);

                    if (existingExpense != null && existingExpense.Id != null)
                    {
                        try
                        {
                            existingExpense.status = EntityStatusEnum.Deleted;
                            var updatedExpense = _quickBookHelper.Update<Intuit.Ipp.Data.Purchase>(serviceContext, existingExpense);

                            if (updatedExpense.status == EntityStatusEnum.Deleted)
                            {
                                response.Message = "QuickBooks Expense deleted successfully.";
                                response.Code = (int)HttpStatusCode.OK;
                                return response;
                            }
                        }
                        catch (IdsException ex)
                        {
                            response.Code = (int)HttpStatusCode.BadRequest;
                            response.Message = $"QuickBooks Expense Delete Operation Failed: <br> {ex}";
                            return response;
                        }
                    }
                }
            }
            else
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                response.Message = "QuickBooks Expense not found.";
            }

            return response;
        }
        #endregion

        #region Delete QuickBook ItemClass Records
        public ApiResponseModel DeleteQuickBookItemClass(string quickBookId)
        {
            _logger.LogInformation(
                "DeleteQuickBookItemClass request parameter: quickBookId={QuickBookId}",
                quickBookId ?? "null"
            );


            ApiResponseModel response = new ApiResponseModel();
            if (quickBookId != null && quickBookId != " ")
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for QuickBooks.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    Intuit.Ipp.Data.Class existingItemClass = _quickBookHelper.GetItemClassById(servicecontext, quickBookId);
                    if (existingItemClass?.Id != null)
                    {
                        try
                        {
                            existingItemClass.Active = false;
                            var itemClass = _quickBookHelper.Update<Intuit.Ipp.Data.Class>(servicecontext, existingItemClass);
                            if (itemClass.Active == false)
                            {
                                response.Message = "QuickBooks ItemClass deleted successfully.";
                                response.Code = (int)HttpStatusCode.OK;
                                return response;
                            }
                        }
                        catch (IdsException ex)
                        {
                            response.Code = (int)HttpStatusCode.BadRequest;
                            response.Message = $"QuickBooks ItemClass Delete Operation Failed: <br> {ex}";
                            return response;
                        }
                    }
                    else
                    {
                        response.Message = "ItemClass not found in QuickBooks.";
                        response.Code = (int)HttpStatusCode.NotFound;
                        return response;
                    }
                }
            }
            else
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                response.Message = "Invalid QuickBookId.";
            }
            return response;
        }
        #endregion

        #region Delete QuickBook PaymentMethod Records
        public ApiResponseModel DeleteQuickBookPaymentMethod(string quickBookId)
        {
            _logger.LogInformation(
                "DeleteQuickBookPaymentMethod request parameter: quickBookId={QuickBookId}",
                quickBookId ?? "null"
            );
            ApiResponseModel response = new ApiResponseModel();
            if (quickBookId != null && quickBookId != " ")
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for QuickBooks.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    Intuit.Ipp.Data.PaymentMethod existingPaymentMethod = _quickBookHelper.GetPaymentMethodById(servicecontext, quickBookId);
                    if (existingPaymentMethod?.Id != null)
                    {
                        try
                        {
                            existingPaymentMethod.Active = false;
                            var paymentMethod = _quickBookHelper.Update<Intuit.Ipp.Data.PaymentMethod>(servicecontext, existingPaymentMethod);
                            if (paymentMethod.Active == false)
                            {
                                response.Message = "QuickBooks PaymentMethod deleted successfully.";
                                response.Code = (int)HttpStatusCode.OK;
                                return response;
                            }
                        }
                        catch (IdsException ex)
                        {
                            response.Code = (int)HttpStatusCode.BadRequest;
                            response.Message = $"QuickBooks PaymentMethod Delete Operation Failed: <br> {ex}";
                            return response;
                        }
                    }
                    else
                    {
                        response.Message = "PaymentMethod not found in QuickBooks.";
                        response.Code = (int)HttpStatusCode.NotFound;
                        return response;
                    }
                }
            }
            else
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                response.Message = "Invalid QuickBookId.";
            }
            return response;
        }
        #endregion

        #region Delete QuickBook Department Records
        public ApiResponseModel DeleteQuickBookDepartment(string quickBookId)
        {
            _logger.LogInformation(
                "DeleteQuickBookDepartment request parameter: quickBookId={QuickBookId}",
                quickBookId ?? "null"
            );

            ApiResponseModel response = new ApiResponseModel();
            if (quickBookId != null && quickBookId != " ")
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for QuickBooks.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    Intuit.Ipp.Data.Department existingDepartment = _quickBookHelper.GetDepartmentById(servicecontext, quickBookId);
                    if (existingDepartment?.Id != null)
                    {
                        try
                        {
                            existingDepartment.Active = false;
                            var department = _quickBookHelper.Update<Intuit.Ipp.Data.Department>(servicecontext, existingDepartment);
                            if (department.Active == false)
                            {
                                response.Message = "QuickBooks Department deleted successfully.";
                                response.Code = (int)HttpStatusCode.OK;
                                return response;
                            }
                        }
                        catch (IdsException ex)
                        {
                            response.Code = (int)HttpStatusCode.BadRequest;
                            response.Message = $"QuickBooks Department Delete Operation Failed: <br> {ex}";
                            return response;
                        }
                    }
                    else
                    {
                        response.Message = "Department not found in QuickBooks.";
                        response.Code = (int)HttpStatusCode.NotFound;
                        return response;
                    }
                }
            }
            else
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                response.Message = "Invalid QuickBookId.";
            }
            return response;
        }
        #endregion

        #region Delete QuickBook Account Records
        public ApiResponseModel DeleteQuickBookAccount(string quickBookId)
        {
            _logger.LogInformation(
                "DeleteQuickBookAccount request parameter: quickBookId={QuickBookId}",
                quickBookId ?? "null"
            );

            ApiResponseModel response = new ApiResponseModel();
            if (quickBookId != null && quickBookId != " ")
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for QuickBooks.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    Intuit.Ipp.Data.Account existingAccount = _quickBookHelper.FindAccountById(servicecontext, quickBookId);
                    if (existingAccount?.Id != null)
                    {
                        try
                        {
                            existingAccount.Active = false;
                            var account = _quickBookHelper.Update<Intuit.Ipp.Data.Account>(servicecontext, existingAccount);
                            if (account.Active == false)
                            {
                                response.Message = "QuickBooks Account deleted successfully.";
                                response.Code = (int)HttpStatusCode.OK;
                                return response;
                            }
                        }
                        catch (IdsException ex)
                        {
                            response.Code = (int)HttpStatusCode.BadRequest;
                            response.Message = $"QuickBooks Account Delete Operation Failed: <br> {ex}";
                            return response;
                        }
                    }
                    else
                    {
                        response.Message = "Account not found in QuickBooks.";
                        response.Code = (int)HttpStatusCode.NotFound;
                        return response;
                    }
                }
            }
            else
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                response.Message = "Invalid QuickBookId.";
            }
            return response;
        }
        #endregion

        #region Delete QuickBook Vendor Records
        public ApiResponseModel DeleteQuickBookVendor(string quickBookId)
        {
            _logger.LogInformation(
                "DeleteQuickBookVendor request parameter: quickBookId={QuickBookId}",
                quickBookId ?? "null"
            );

            ApiResponseModel response = new ApiResponseModel();
            if (quickBookId != null && quickBookId != " ")
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for QuickBooks.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    Intuit.Ipp.Data.Vendor existingVendor = _quickBookHelper.GetVendorById(servicecontext, quickBookId);
                    if (existingVendor?.Id != null)
                    {
                        try
                        {
                            existingVendor.Active = false;
                            var vendor = _quickBookHelper.Update<Intuit.Ipp.Data.Vendor>(servicecontext, existingVendor);
                            if (vendor.Active == false)
                            {
                                response.Message = "QuickBooks Vendor deleted successfully.";
                                response.Code = (int)HttpStatusCode.OK;
                                return response;
                            }
                        }
                        catch (IdsException ex)
                        {
                            response.Code = (int)HttpStatusCode.BadRequest;
                            response.Message = $"QuickBooks Vendor Delete Operation Failed: <br> {ex}";
                            return response;
                        }
                    }
                    else
                    {
                        response.Message = "Vendor not found in QuickBooks.";
                        response.Code = (int)HttpStatusCode.NotFound;
                        return response;
                    }
                }
            }
            else
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                response.Message = "Invalid QuickBookId.";
            }
            return response;
        }
        #endregion

        #region Delete QuickBook Item Records
        public ApiResponseModel DeleteQuickBookItem(string quickBookId)
        {
            _logger.LogInformation(
                "DeleteQuickBookItem request parameter: quickBookId={QuickBookId}",
                quickBookId ?? "null"
            );

            ApiResponseModel response = new ApiResponseModel();
            if (quickBookId != null && quickBookId != " ")
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for QuickBooks.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    Intuit.Ipp.Data.Item existingItem = _quickBookHelper.GetItemCodeById(servicecontext, quickBookId);
                    if (existingItem?.Id != null)
                    {
                        try
                        {
                            existingItem.Active = false;
                            var item = _quickBookHelper.Update<Intuit.Ipp.Data.Item>(servicecontext, existingItem);
                            if (item.Active == false)
                            {
                                response.Message = "QuickBooks Item deleted successfully.";
                                response.Code = (int)HttpStatusCode.OK;
                                return response;
                            }
                        }
                        catch (IdsException ex)
                        {
                            response.Code = (int)HttpStatusCode.BadRequest;
                            response.Message = $"QuickBooks Item Delete Operation Failed: <br> {ex}";
                            return response;
                        }
                    }
                    else
                    {
                        response.Message = "Item not found in QuickBooks.";
                        response.Code = (int)HttpStatusCode.NotFound;
                        return response;
                    }
                }
            }
            else
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                response.Message = "Invalid QuickBookId.";
            }
            return response;
        }
        #endregion

        #region Delete QuickBook Employee Records
        public ApiResponseModel DeleteQuickBookEmployee(string quickBookEmployeeId)
        {
            _logger.LogInformation(
                "DeleteQuickBookEmployee request parameter: quickBookEmployeeId={QuickBookEmployeeId}",
                quickBookEmployeeId ?? "null"
            );

            ApiResponseModel response = new ApiResponseModel();
            if (!string.IsNullOrWhiteSpace(quickBookEmployeeId))
            {
                try
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var serviceContext = GetServiceContext(qbSetting);
                        if (serviceContext == null)
                        {
                            response.Message = "Access token not exist for QuickBooks.";
                            response.Code = (int)HttpStatusCode.BadRequest;
                            return response;
                        }

                        // Check if the Employee exists in QuickBooks
                        Intuit.Ipp.Data.Employee existingEmployee = _quickBookHelper.GetEmployeeById(serviceContext, quickBookEmployeeId);

                        if (existingEmployee?.Id != null)
                        {
                            try
                            {
                                // Mark Employee as inactive in QuickBooks
                                existingEmployee.Active = false;
                                var updatedEmployee = _quickBookHelper.Update<Intuit.Ipp.Data.Employee>(serviceContext, existingEmployee);

                                if (updatedEmployee.Active == false)
                                {
                                    response.Message = "QuickBooks Employee deleted successfully.";
                                    response.Code = (int)HttpStatusCode.OK;
                                    return response;
                                }
                            }
                            catch (IdsException ex)
                            {
                                response.Message = $"QuickBooks Employee Delete Operation Failed: {ex.Message}";
                                response.Code = (int)HttpStatusCode.BadRequest;
                                _logger.LogError($"QuickbookRepository DeleteQuickBookEmployee - {ex}");
                                return response;
                            }
                        }
                        else
                        {
                            response.Message = "Employee not found in QuickBooks.";
                            response.Code = (int)HttpStatusCode.NotFound;
                            return response;
                        }
                    }
                }
                catch (Exception ex)
                {
                    response.Message = $"An error occurred while deleting the QuickBooks Employee: {ex.Message}";
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    _logger.LogError($"QuickbookRepository DeleteQuickBookEmployee - {ex}");
                }
            }
            else
            {
                response.Message = "Invalid QuickBookEmployeeId.";
                response.Code = (int)HttpStatusCode.BadRequest;
            }
            return response;
        }
        #endregion



        #region Add Or Update Payment
        public ApiResponseModel InvoiceReceivePayment(Guid paymentId)
        {
            _logger.LogInformation(
                "InvoiceReceivePayment request parameter: paymentId={PaymentId}",
                paymentId.ToString()
            );

            ApiResponseModel response = new ApiResponseModel();
            if (paymentId != null && paymentId != Guid.Empty)
            {
                var receivePayment = db.ReceivePayment.FirstOrDefault(p => p.ReceivePaymentId == paymentId);
                if (receivePayment != null)
                {
                    var invoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == receivePayment.InvoiceId);
                    if (invoice != null)
                    {
                        var qbSetting = GetQuickbookSettings();
                        if (qbSetting != null)
                        {
                            var servicecontext = GetServiceContext(qbSetting);
                            if (servicecontext == null)
                            {
                                response.Message = "Access token not exist for quickbook.";
                                response.Code = (int)HttpStatusCode.BadRequest;
                                return response;
                            }
                            var existingPayment = _quickBookHelper.FindPaymentById(servicecontext, Convert.ToInt32(receivePayment.QuickInvoicePaymentId));
                            Intuit.Ipp.Data.Customer objCustomer = FindOrAddCustomer(invoice.CustomerId, servicecontext);
                            var paymentDetails = db.ReceivePaymentDetail
                                   .Where(d => d.ReceivePaymentId == receivePayment.ReceivePaymentId)
                                   .ToList();
                            decimal totalAmount = paymentDetails.Sum(d => d.AmountPaid.Value);
                            if (objCustomer != null)
                            {
                                var qbPaymentMethodId = db.EquipmentPaymentMethod.FirstOrDefault(p => p.EquipmentPaymentId == receivePayment.PaymentMethodId)?.QuickBookId;
                                var qbDepositAccountId = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == receivePayment.DepositAccountId)?.QuickBookId;
                                var qbPayment = new Intuit.Ipp.Data.Payment
                                {
                                    CustomerRef = new ReferenceType { Value = objCustomer.Id },
                                    TxnDate = receivePayment.PaymentDate,
                                    TotalAmt = totalAmount,
                                    TotalAmtSpecified = true,
                                    PaymentRefNum = receivePayment.ConfirmationNo,
                                    PaymentMethodRef = qbPaymentMethodId != null
                                  ? new ReferenceType { Value = qbPaymentMethodId }
                                  : null,
                                    DepositToAccountRef = qbDepositAccountId != null
                                  ? new ReferenceType { Value = qbDepositAccountId }
                                  : null,
                                    PrivateNote = receivePayment.Note
                                };


                                List<Line> lineList = new List<Line>();
                                foreach (var detail in paymentDetails)
                                {
                                    var invoiceId = db.JobTicketInvoice.FirstOrDefault(p => p.Id == detail.InvoiceId)?.QuickBookInvoiceId;
                                    var invoiceRef = new LinkedTxn
                                    {
                                        TxnId = invoiceId,
                                        TxnType = "Invoice"
                                    };

                                    var line = new Line
                                    {
                                        Amount = detail.AmountPaid.Value,
                                        LinkedTxn = new LinkedTxn[] { invoiceRef } // Convert to an array
                                    };
                                    line.AmountSpecified = true;
                                    lineList.Add(line);
                                }
                                qbPayment.Line = lineList.ToArray();
                                Intuit.Ipp.Data.Payment addedUpdatedPayment = new Intuit.Ipp.Data.Payment();
                                // Attempt to add the payment to QuickBooks
                                if (existingPayment == null)
                                    addedUpdatedPayment = _quickBookHelper.Add<Intuit.Ipp.Data.Payment>(servicecontext, qbPayment);
                                else
                                    addedUpdatedPayment = _quickBookHelper.Update<Intuit.Ipp.Data.Payment>(servicecontext, qbPayment);
                                var qbCustomer = _quickBookHelper.GetCustomerById(servicecontext, objCustomer.Id);
                                if (qbCustomer != null)
                                {
                                    var existingCustomer = db.Customer.FirstOrDefault(p => p.QuickBookId == qbCustomer.Id);
                                    if (existingCustomer != null)
                                    {
                                        existingCustomer.QbBalance = qbCustomer.Balance;
                                        existingCustomer.QbBalanceWithJobs = qbCustomer.BalanceWithJobs;
                                        db.Customer.Update(existingCustomer);
                                    }
                                }
                                // Update local database with QuickBooks Payment ID
                                receivePayment.QuickInvoicePaymentId = addedUpdatedPayment.Id;
                                db.SaveChanges();
                            }
                        }
                    }
                }
            }
            else
            {
                response.Code = (int)HttpStatusCode.OK;
                response.Message = "Quickbook in invoice not found.";
            }
            return response;

        }
        #endregion

        public ApiResponseModel ReceiveWebhook(QuickBookEventNotification request)
        {
            var requestJson = request != null
                ? System.Text.Json.JsonSerializer.Serialize(request)
                : "null";

            _logger.LogInformation(
                "ReceiveWebhook request parameter: {QuickBookEventNotification}",
                requestJson
            );

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                foreach (var eventNotification in request.eventNotifications)
                {
                    foreach (var item in eventNotification.dataChangeEvent.entities)
                    {
                        if (item.operation == "Create")
                        {
                            var existRecord = db.QuickBookWebHookEvents.FirstOrDefault(p => p.QuickBookId == item.id && p.Operation == "Create");
                            if (existRecord != null)
                            {
                                continue;
                            }
                        }
                        QuickBookWebHookEvents quickBookWebHookEvents = new QuickBookWebHookEvents();
                        quickBookWebHookEvents.QuickBookId = item.id;
                        quickBookWebHookEvents.Operation = item.operation;
                        quickBookWebHookEvents.Name = item.name;
                        quickBookWebHookEvents.CreatedDate = DateTime.Now;
                        quickBookWebHookEvents.LastUpdateDate = item.lastUpdated;
                        quickBookWebHookEvents.IsProcessed = false;
                        db.QuickBookWebHookEvents.Add(quickBookWebHookEvents);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository ReceiveWebhook - {ex}");
                return null;
            }
            return response;
        }

        #region Quick Book Event Process
        //Check each every minutes pending process event for quickbook like Insert,Update or delete
        public void QuickBookWebHookSync()
        {
            RecurringJob.RemoveIfExists("QuickBookWebHookSync");
            try
            {
                var pendingEvents = db.QuickBookWebHookEvents.Where(p => p.IsProcessed == false).ToList();
                foreach (var item in pendingEvents)
                {
                    try
                    {
                        switch (item.Name)
                        {
                            case "Invoice":
                                InsertUpdateOrDeleteQuickBookInvoiceData(item);
                                break;
                            case "Payment":
                                InsertUpdateOrDeleteQuickBookPaymentData(item);
                                break;
                            case "Customer":
                                InsertUpdateOrDeleteQuickBookCustomerData(item);
                                break;
                            case "Item":
                                InsertUpdateOrDeleteQuickBookItemCodeData(item);
                                break;
                            case "Purchase":
                                InsertUpdateOrDeleteQuickBookExpenseData(item);
                                break;
                            case "Class":
                                InsertUpdateOrDeleteQuickBookItemClassData(item);
                                break;
                            case "PaymentMethod":
                                InsertUpdateOrDeleteQuickBookPaymentMethodData(item);
                                break;
                            case "Account":
                                InsertUpdateOrDeleteQuickBookGLCodeData(item);
                                break;
                            case "Department":
                                InsertUpdateOrDeleteQuickBookDepartmentsData(item);
                                break;
                            case "Term":
                                InsertUpdateOrDeleteQuickBookPaymentTermData(item);
                                break;
                            case "Vendor":
                                InsertUpdateOrDeleteQuickBookVendorData(item);
                                break;
                            case "Employee":
                                InsertUpdateOrDeleteQuickBookEmployeeData(item);
                                break;
                            default:
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"QuickbookRepository QuickBookWebHookSync - {ex}");
                        continue;
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository QuickBookWebHookSync - {ex}");
            }
            finally
            {
                RecurringJob.AddOrUpdate<SchedulingHelper>("QuickBookWebHookSync", i => i.QuickBookWebHookSync(), "* * * * *");
            }
        }

        //For Invoice Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookInvoiceData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
                ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
                : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookInvoiceData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );

            SaveDoc doc = new SaveDoc();
            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        Intuit.Ipp.Data.Invoice qbInvoice = _quickBookHelper.GetQuickBookInvoiceById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        List<JobTicketInvoiceDetail> jobTicketInvoiceDetailsBKP = new();
                        if (qbInvoice != null)
                        {
                            var customerQbId = qbInvoice?.CustomerRef?.Value;
                            var jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == qbInvoice.Id);
                            if (jobTicketInvoice != null && quickBookWebHookEvent.Operation == "Create")
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (jobTicketInvoice != null)
                            {
                                List<string> deletedlist = new List<string>();
                                if (!string.IsNullOrEmpty(jobTicketInvoice.PrintFileName))
                                    deletedlist.Add(jobTicketInvoice.PrintFileName);

                                if (!string.IsNullOrEmpty(jobTicketInvoice.PrintWithTicketFileName))
                                    deletedlist.Add(jobTicketInvoice.PrintWithTicketFileName);

                                if (deletedlist.Count() > 0)
                                    doc.DeleteImages(deletedlist, ImageTypeEnum.FTInvoicePDF, _hostingEnvironment);

                                List<JobTicketInvoiceDetail> jobTicketInvoiceDetails = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id).ToList();
                                jobTicketInvoiceDetailsBKP = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id).AsNoTracking().ToList();
                                if (jobTicketInvoiceDetails != null && jobTicketInvoiceDetails.Count > 0)
                                {
                                    db.JobTicketInvoiceDetail.RemoveRange(jobTicketInvoiceDetails);
                                }

                                List<JobTicketInvoiceDocuments> jobTicketInvoiceDoc = db.JobTicketInvoiceDocuments.Where(p => p.InvoiceId == jobTicketInvoice.Id).ToList();
                                if (jobTicketInvoiceDoc != null && jobTicketInvoiceDoc.Count > 0)
                                {
                                    List<string> doclist = new List<string>();
                                    doclist.AddRange(jobTicketInvoiceDoc.Select(p => p.FileName));
                                    doc.DeleteImages(doclist, ImageTypeEnum.JobTicketInvoiceDocument, _hostingEnvironment);
                                    db.JobTicketInvoiceDocuments.RemoveRange(jobTicketInvoiceDoc);
                                }

                                jobTicketInvoice.UpdatedDate = qbInvoice.MetaData.LastUpdatedTime;
                                db.Entry(jobTicketInvoice).State = EntityState.Modified;
                            }
                            else
                            {
                                var userId = (from a in db.Users
                                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                              join r in db.Role on ur.RoleId equals r.RoleId
                                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                              select a.ID).FirstOrDefault();
                                var invoiceNo = GenerateInvoiceNo();
                                // Create new invoice
                                jobTicketInvoice = new JobTicketInvoice
                                {
                                    Id = Guid.NewGuid(),
                                    InvoiceNo = invoiceNo,
                                    QuickBookInvoiceId = qbInvoice.Id,
                                    CreatedBy = userId,
                                    ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                    CreatedDate = qbInvoice.MetaData.CreateTime.ToPacificTime(),
                                    UpdatedDate = qbInvoice.MetaData.LastUpdatedTime.ToPacificTime()
                                };
                                db.JobTicketInvoice.Add(jobTicketInvoice);
                                SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                                seriesNo.CustomerInvoiceNo = invoiceNo;
                                db.Entry(seriesNo).State = EntityState.Modified;
                            }

                            long? customerId = GetCustomerId(qbInvoice.CustomerRef?.name);
                            Guid? paymentCycleId = (qbInvoice.SalesTermRef != null) ? AddOrGetTermId(qbInvoice.SalesTermRef, customerId.Value) : null;


                            // Map invoice data to jobTicketInvoice
                            jobTicketInvoice.CustomerId = customerId.HasValue ? customerId.Value : 0;
                            jobTicketInvoice.PaymentCycleId = paymentCycleId;
                            jobTicketInvoice.CustomerEmail = qbInvoice.BillEmail?.Address;
                            jobTicketInvoice.BillingAddress = qbInvoice.BillAddr != null
                                ? string.Join("\r\n", new[] {
                                //!string.IsNullOrWhiteSpace(qbInvoice.CustomerRef?.name?.Trim()) && qbInvoice.CustomerRef?.name?.Trim() != qbInvoice.BillAddr?.Line1?.Trim()
                                //    ? qbInvoice.CustomerRef?.name?.Trim()
                                //    : null,
                                qbInvoice.BillAddr?.Line1?.Trim(),
                                qbInvoice.BillAddr?.Line2?.Trim(),
                                qbInvoice.BillAddr?.Line3?.Trim(),
                                qbInvoice.BillAddr?.Line4?.Trim(),
                                qbInvoice.BillAddr?.City?.Trim(),
                                qbInvoice.BillAddr?.CountrySubDivisionCode?.Trim(),
                                qbInvoice.BillAddr?.Country?.Trim(),
                                qbInvoice.BillAddr?.PostalCode?.Trim()
                                }.Where(value => !string.IsNullOrWhiteSpace(value)))
                                : "";
                            //jobTicketInvoice.DepartmentValue = qbInvoice?.DepartmentRef?.Value;
                            //jobTicketInvoice.DepartmentName = qbInvoice?.DepartmentRef?.name;
                            jobTicketInvoice.BillAddrId = qbInvoice?.BillAddr?.Id;
                            jobTicketInvoice.ShipAddrId = qbInvoice?.ShipAddr?.Id;
                            jobTicketInvoice.SalesTermValue = qbInvoice?.SalesTermRef?.Value;
                            jobTicketInvoice.SalesTermName = qbInvoice?.SalesTermRef?.name;
                            jobTicketInvoice.QuickBookStatus = Convert.ToInt32(qbInvoice?.status);

                            var taxdetail = qbInvoice.TxnTaxDetail?.TaxLine?[0]?.AnyIntuitObject as TaxLineDetail;
                            jobTicketInvoice.SalesTaxId = GetSalesTaxId(taxdetail?.TaxRateRef.Value);
                            jobTicketInvoice.TaxRateRefValue = taxdetail?.TaxRateRef?.Value;
                            jobTicketInvoice.TaxRateRefAmount = qbInvoice.TxnTaxDetail?.TaxLine?[0]?.Amount;
                            jobTicketInvoice.TaxRateRefPercent = taxdetail?.TaxPercent;
                            jobTicketInvoice.CurrencyRefValue = qbInvoice.CurrencyRef?.Value;
                            jobTicketInvoice.CurrencyRefName = qbInvoice.CurrencyRef?.name;
                            jobTicketInvoice.OrderBy = Convert.ToString(qbInvoice.CustomField?.Where(p => p.Name.ToUpper() == "ORDERED BY")?.FirstOrDefault()?.AnyIntuitObject);
                            jobTicketInvoice.Lease = Convert.ToString(qbInvoice.CustomField?.Where(p => p.Name.ToUpper() == "LEASE")?.FirstOrDefault()?.AnyIntuitObject);
                            jobTicketInvoice.AFE = Convert.ToString(qbInvoice.CustomField?.Where(p => p.Name.ToUpper() == "AFE")?.FirstOrDefault()?.AnyIntuitObject);
                            jobTicketInvoice.Tag = qbInvoice.Tag != null ? string.Join(",", qbInvoice.Tag.Select(t => Convert.ToString(t))) : string.Empty;
                            jobTicketInvoice.InvoiceDate = qbInvoice.TxnDate;
                            jobTicketInvoice.DueDate = qbInvoice.DueDate;
                            jobTicketInvoice.Description = qbInvoice.PrivateNote;
                            jobTicketInvoice.CustomerNote = qbInvoice.CustomerMemo?.Value;
                            //jobTicketInvoice.SubTotal = (decimal)invoice.;//TODO
                            //jobTicketInvoice.SubTotal = jobTicketInvoice.Total - jobTicketInvoice.TaxTotal;
                            jobTicketInvoice.GrandTotal = (decimal)qbInvoice.TotalAmt;
                            jobTicketInvoice.PrintFileName = "";
                            jobTicketInvoice.PrintWithTicketFileName = "";

                            //jobTicketInvoice.IsStandalone = true; TODO : Need To discuss
                            jobTicketInvoice.InvoiceFileType = (int)InvoiceFileTypeEnum.FieldTicketSummary;
                            //jobTicketInvoice.DepertmentId = GetDepartmentIdByQbId(qbInvoice.DepartmentRef != null ? qbInvoice.DepartmentRef?.Value : "");
                            jobTicketInvoice.QuickBookInvoiceId = qbInvoice.Id;
                            jobTicketInvoice.SyncToken = qbInvoice.SyncToken;
                            jobTicketInvoice.IsQuickBookInvoice = true;
                            jobTicketInvoice.DocNumber = qbInvoice.DocNumber;
                            jobTicketInvoice.Balance = qbInvoice.Balance;
                            jobTicketInvoice.IsStandalone = true;
                            jobTicketInvoice.OrderByLableText = "ORDERED BY";
                            jobTicketInvoice.LeaseLableText = "LEASE";
                            jobTicketInvoice.AFELableText = "AFE/LOE/PO";

                            //Step 2: Save Invoice Details
                            foreach (var line in qbInvoice.Line)
                            {
                                var jtNo = string.Empty;
                                Guid? JobTicketId;
                                // Check if the line is of type SalesItemLineDetail
                                if (line.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                                    line.AnyIntuitObject is SalesItemLineDetail salesItemLineDetail)
                                {
                                    //if (salesItemLineDetail.ItemRef != null && activeItems.Any(p => p.Id == salesItemLineDetail.ItemRef?.Value))
                                    //{
                                    var itemId = GetItemCodeIdByName(salesItemLineDetail.ItemRef?.Value);
                                    jtNo = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id && p.ItemId == itemId).FirstOrDefault()?.TicketNo;
                                    JobTicketId = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id && p.ItemId == itemId).FirstOrDefault()?.JobTicketId;
                                    decimal unitPrice = 0;
                                    if (salesItemLineDetail.AnyIntuitObject != null)
                                    {
                                        // Attempt to extract unit price, assuming it might be within AnyIntuitObject
                                        var unitPriceProperty = salesItemLineDetail.AnyIntuitObject.GetType()
                                            .GetProperty("UnitPrice");

                                        if (unitPriceProperty != null)
                                        {
                                            unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetail.AnyIntuitObject) ?? 0);
                                        }
                                    }
                                    var invoiceDetail = new JobTicketInvoiceDetail
                                    {
                                        Id = Guid.NewGuid(),
                                        JobTicketInvoiceId = jobTicketInvoice.Id,
                                        ItemId = salesItemLineDetail.ItemRef != null ? GetItemCodeIdByName(salesItemLineDetail.ItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                                        ItemName = salesItemLineDetail.ItemRef?.name,
                                        ItemDescription = line.Description,
                                        TicketNo = jtNo,
                                        JobTicketId = JobTicketId,
                                        Quantity = Convert.ToDecimal(salesItemLineDetail.Qty),
                                        UnitPrice = Convert.ToDecimal(salesItemLineDetail.AnyIntuitObject),
                                        Total = line.Amount,
                                        Tax = Convert.ToDecimal(salesItemLineDetail.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                                        IsTaxApply = salesItemLineDetail.TaxCodeRef?.Value == "TAX",
                                        SeviceDate = DateTime.MinValue == salesItemLineDetail.ServiceDate ? DateTime.Now : salesItemLineDetail.ServiceDate,
                                        JobClassTypeId = salesItemLineDetail.ClassRef != null ? GetJobClassTypeId(salesItemLineDetail.ClassRef?.name) : 0,
                                        JobClassType = salesItemLineDetail.ClassRef?.name,
                                        SKU = line.CustomField != null ? Convert.ToString(line.CustomField.Where(p => p.Name.ToUpper() == "SKU")?.FirstOrDefault()?.AnyIntuitObject) : string.Empty,
                                        UOMName = salesItemLineDetail.UOMRef?.Unit,
                                        UOMId = salesItemLineDetail.UOMRef?.Unit != null ? GetUOMId(salesItemLineDetail.UOMRef?.Unit) : Guid.Empty,
                                        TaxCodeRef = salesItemLineDetail.TaxCodeRef?.Value,
                                        TaxCodeRefName = salesItemLineDetail.TaxCodeRef?.name,
                                        ItemAccountValue = salesItemLineDetail.ItemAccountRef?.Value,
                                        ItemAccountName = salesItemLineDetail.ItemAccountRef?.name,
                                        LineNum = Convert.ToInt64(line.LineNum)
                                    };

                                    var jobTicketInvoiceDetailItemBKP = jobTicketInvoiceDetailsBKP.FirstOrDefault(p => p.ItemId == invoiceDetail.ItemId);

                                    if(jobTicketInvoiceDetailItemBKP != null)
                                    {
                                        invoiceDetail.UOMId = jobTicketInvoiceDetailItemBKP.UOMId;
                                        invoiceDetail.UOMName = jobTicketInvoiceDetailItemBKP.UOMName;
                                        invoiceDetail.JobTicketId = jobTicketInvoiceDetailItemBKP.JobTicketId;
                                    }


                                    db.JobTicketInvoiceDetail.Add(invoiceDetail);
                                }
                                else if (line.DetailType == LineDetailTypeEnum.DiscountLineDetail &&
                                    line.AnyIntuitObject is DiscountLineDetail discountLineDetail)
                                {
                                    //jobTicketInvoice.Discount = line.Amount;
                                    jobTicketInvoice.Discount = discountLineDetail.PercentBased ? discountLineDetail.DiscountPercent : line.Amount;
                                    jobTicketInvoice.DiscountType = discountLineDetail.PercentBased ? (int)DiscountType.DiscountPercentage : (int)DiscountType.DiscountValue;
                                }
                                else if (line.DetailType == LineDetailTypeEnum.SubTotalLineDetail &&
                                   line.AnyIntuitObject is SubTotalLineDetail subTotalLineDetail)
                                {
                                    jobTicketInvoice.SubTotal = line.Amount;

                                }
                                else if (line.DetailType == LineDetailTypeEnum.GroupLineDetail &&
                                    line.AnyIntuitObject is GroupLineDetail groupLineDetail)
                                {
                                    var itemId = GetItemCodeIdByName(groupLineDetail.GroupItemRef?.Value);
                                    jtNo = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id && p.ItemId == itemId).FirstOrDefault()?.TicketNo;
                                    JobTicketId = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id && p.ItemId == itemId).FirstOrDefault()?.JobTicketId;
                                    Guid invoiceDetailId = Guid.NewGuid();
                                    string className = "";
                                    if (groupLineDetail.Line != null)
                                    {
                                        foreach (var subLine in groupLineDetail.Line)
                                        {
                                            if (subLine.AnyIntuitObject is SalesItemLineDetail salesItemDetail && salesItemDetail.ClassRef != null)
                                            {
                                                className = salesItemDetail.ClassRef.name;
                                                break; // Exit loop after first match (or remove break if you want to process all)
                                            }
                                        }
                                    }
                                    var invoiceDetail = new JobTicketInvoiceDetail
                                    {
                                        Id = invoiceDetailId,
                                        LineNum = Convert.ToInt64(line.LineNum),
                                        JobTicketInvoiceId = jobTicketInvoice.Id,
                                        TicketNo = jtNo,
                                        JobTicketId = JobTicketId,
                                        ItemId = groupLineDetail.GroupItemRef != null ? GetBundleById(groupLineDetail.GroupItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                                        ItemName = groupLineDetail.GroupItemRef?.name,
                                        ItemDescription = line.Description,
                                        Quantity = Convert.ToDecimal(groupLineDetail.Quantity),
                                        JobClassTypeId = !string.IsNullOrEmpty(className) ? GetJobClassTypeId(className) : 0,
                                        JobClassType = className,
                                        UnitPrice = line.Amount,
                                        Total = line.Amount,
                                        SeviceDate = DateTime.MinValue == groupLineDetail.ServiceDate ? DateTime.Now : groupLineDetail.ServiceDate,
                                        UOMName = groupLineDetail.UOMRef?.Unit,
                                        UOMId = groupLineDetail.UOMRef?.Unit != null ? GetUOMId(groupLineDetail.UOMRef?.Unit) : Guid.Empty,
                                        DetailType = (int)LineDetailTypeEnum.GroupLineDetail,
                                    };
                                    db.JobTicketInvoiceDetail.Add(invoiceDetail);
                                    if (groupLineDetail.Line != null)
                                    {
                                        foreach (var item in groupLineDetail.Line)
                                        {
                                            if (item.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                                                    item.AnyIntuitObject is SalesItemLineDetail salesItemLineDetailInner)
                                            {
                                                decimal unitPrice = 0;
                                                if (salesItemLineDetailInner.AnyIntuitObject != null)
                                                {
                                                    var unitPriceProperty = salesItemLineDetailInner.AnyIntuitObject.GetType()
                                                        .GetProperty("UnitPrice");

                                                    if (unitPriceProperty != null)
                                                    {
                                                        unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetailInner.AnyIntuitObject) ?? 0);
                                                    }
                                                }

                                                itemId = GetItemCodeIdByName(salesItemLineDetailInner.ItemRef?.Value);
                                                jtNo = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id && p.ItemId == itemId).FirstOrDefault()?.TicketNo;
                                                JobTicketId = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id && p.ItemId == itemId).FirstOrDefault()?.JobTicketId;
                                                var invoiceBundleDetail = new JobTicketInvoiceDetail
                                                {
                                                    Id = Guid.NewGuid(),
                                                    LineNum = Convert.ToInt64(item.LineNum),
                                                    JobTicketInvoiceId = jobTicketInvoice.Id,
                                                    ItemId = salesItemLineDetailInner.ItemRef != null ? GetItemCodeIdByName(salesItemLineDetailInner.ItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                                                    ItemName = salesItemLineDetailInner.ItemRef?.name,
                                                    ItemDescription = item.Description,
                                                    TicketNo = jtNo,
                                                    JobTicketId = JobTicketId,
                                                    Quantity = Convert.ToDecimal(salesItemLineDetailInner.Qty),
                                                    UnitPrice = Convert.ToDecimal(salesItemLineDetailInner.AnyIntuitObject),
                                                    Total = Convert.ToDecimal(salesItemLineDetailInner.Qty) * Convert.ToDecimal(salesItemLineDetailInner.AnyIntuitObject),
                                                    Tax = Convert.ToDecimal(salesItemLineDetailInner.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                                                    IsTaxApply = salesItemLineDetailInner.TaxCodeRef?.Value == "TAX",
                                                    SeviceDate = DateTime.MinValue == salesItemLineDetailInner.ServiceDate ? (DateTime?)null : salesItemLineDetailInner.ServiceDate,
                                                    JobClassTypeId = salesItemLineDetailInner.ClassRef != null ? GetJobClassTypeId(salesItemLineDetailInner.ClassRef?.name) : 0,
                                                    JobClassType = salesItemLineDetailInner.ClassRef?.name,
                                                    SKU = line.CustomField != null ? Convert.ToString(line.CustomField.Where(p => p.Name.ToUpper() == "SKU")?.FirstOrDefault()?.AnyIntuitObject) : string.Empty,
                                                    UOMName = salesItemLineDetailInner.UOMRef?.Unit,
                                                    UOMId = salesItemLineDetailInner.UOMRef?.Unit != null ? GetUOMId(salesItemLineDetailInner.UOMRef?.Unit) : Guid.Empty,
                                                    TaxCodeRef = salesItemLineDetailInner.TaxCodeRef?.Value,
                                                    TaxCodeRefName = salesItemLineDetailInner.TaxCodeRef?.name,
                                                    ItemAccountValue = salesItemLineDetailInner.ItemAccountRef?.Value,
                                                    ItemAccountName = salesItemLineDetailInner.ItemAccountRef?.name,
                                                    DetailType = (int)LineDetailTypeEnum.SalesItemLineDetail,
                                                    ParentItemId = invoiceDetailId,
                                                    IsBundleItem = true
                                                };

                                                db.JobTicketInvoiceDetail.Add(invoiceBundleDetail);
                                            }
                                        }
                                    }
                                }
                            }

                            jobTicketInvoice.TaxTotal = (decimal)(qbInvoice.TxnTaxDetail?.TotalTax ?? 0);
                            jobTicketInvoice.Total = jobTicketInvoice.SubTotal + jobTicketInvoice.TaxTotal;

                            var attachables = _quickBookHelper.GetAllInvoiceAttchmenById(servicecontext, quickBookWebHookEvent.QuickBookId);
                            if (attachables != null && attachables.Any())
                            {
                                foreach (var attachable in attachables)
                                {
                                    var attachmentBase64 = DownloadAttachmentAsBase64(attachable.TempDownloadUri);
                                    if (!string.IsNullOrEmpty(attachmentBase64))
                                    {
                                        string name = Guid.NewGuid().ToString();
                                        string savedImageName = doc.SaveImage(attachmentBase64, ImageTypeEnum.JobTicketInvoiceDocument, name, _hostingEnvironment, ImageSendType.Base64);

                                        var document = new JobTicketInvoiceDocuments
                                        {
                                            InvoiceId = jobTicketInvoice.Id,
                                            FileName = savedImageName,
                                            OriginalFileName = attachable.FileName,
                                            QuickBookId = attachable.Id,
                                            SyncToken = attachable.SyncToken,
                                            CreatedDate = attachable.MetaData.CreateTime.ToPacificTime()
                                        };

                                        db.JobTicketInvoiceDocuments.Add(document);
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(customerQbId))
                            {
                                var qbCustomer = _quickBookHelper.GetCustomerById(servicecontext, customerQbId);
                                if (qbCustomer != null)
                                {
                                    var existingCustomer = db.Customer.FirstOrDefault(p => p.QuickBookId == qbCustomer.Id);
                                    if (existingCustomer != null)
                                    {
                                        existingCustomer.QbBalance = qbCustomer.Balance;
                                        existingCustomer.QbBalanceWithJobs = qbCustomer.BalanceWithJobs;
                                        db.Customer.Update(existingCustomer);
                                    }
                                }
                            }

                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                    }
                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == quickBookWebHookEvent.QuickBookId);
                    if (jobTicketInvoice != null)
                    {
                        List<JobTicketInvoiceDetail> jobTicketInvoiceDetails = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id).ToList();
                        if (jobTicketInvoiceDetails != null && jobTicketInvoiceDetails.Count > 0)
                        {
                            db.JobTicketInvoiceDetail.RemoveRange(jobTicketInvoiceDetails);
                        }

                        List<JobTicketInvoiceDocuments> jobTicketInvoiceDoc = db.JobTicketInvoiceDocuments.Where(p => p.InvoiceId == jobTicketInvoice.Id).ToList();
                        if (jobTicketInvoiceDoc != null && jobTicketInvoiceDoc.Count > 0)
                        {
                            List<string> doclist = new List<string>();
                            doclist.AddRange(jobTicketInvoiceDoc.Select(p => p.FileName));
                            doc.DeleteImages(doclist, ImageTypeEnum.JobTicketInvoiceDocument, _hostingEnvironment);
                            db.JobTicketInvoiceDocuments.RemoveRange(jobTicketInvoiceDoc);
                        }

                        List<ReceivePayment> jobTicketInvoicePayments = db.ReceivePayment.Where(p => p.InvoiceId == jobTicketInvoice.Id).ToList();
                        if (jobTicketInvoicePayments != null && jobTicketInvoicePayments.Count > 0)
                        {
                            db.ReceivePayment.RemoveRange(jobTicketInvoicePayments);
                        }

                        // Delete old invoice pdf file
                        List<string> deletedlist = new List<string>();
                        if (!string.IsNullOrEmpty(jobTicketInvoice.PrintFileName))
                            deletedlist.Add(jobTicketInvoice.PrintFileName);

                        if (!string.IsNullOrEmpty(jobTicketInvoice.PrintWithTicketFileName))
                            deletedlist.Add(jobTicketInvoice.PrintWithTicketFileName);

                        if (deletedlist.Count() > 0)
                            doc.DeleteImages(deletedlist, ImageTypeEnum.FTInvoicePDF, _hostingEnvironment);

                        db.JobTicketInvoice.Remove(jobTicketInvoice);
                        quickBookWebHookEvent.IsProcessed = true;
                        db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                        db.SaveChanges();
                    }

                }
                if (quickBookWebHookEvent.Operation == "Void")
                {
                    var jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == quickBookWebHookEvent.QuickBookId);
                    if (jobTicketInvoice != null)
                    {
                        jobTicketInvoice.ApprovedStatus = (int)ApprovedStatusEnum.Void;
                        db.JobTicketInvoice.Update(jobTicketInvoice);
                        quickBookWebHookEvent.IsProcessed = true;
                        db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                        db.SaveChanges();
                    }
                }
                if (quickBookWebHookEvent.Operation == "Emailed")
                {
                    var jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == quickBookWebHookEvent.QuickBookId);
                    if (jobTicketInvoice != null)
                    {
                        jobTicketInvoice.IsEmailed = true;
                        jobTicketInvoice.EmailSendDate = DateTime.Now;
                        db.JobTicketInvoice.Update(jobTicketInvoice);
                        quickBookWebHookEvent.IsProcessed = true;
                        db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookInvoiceData - {ex}");
                throw;
            }

        }

        //For Invoice Patment Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookPaymentData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
                ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
                : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookPaymentData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );
            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        var payments = _quickBookHelper.GetPaymentById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (payments != null && quickBookWebHookEvent.Operation == "Create")
                        {
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                            return;
                        }
                        if (payments != null)
                        {
                            var userId = (from a in db.Users
                                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                          join r in db.Role on ur.RoleId equals r.RoleId
                                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                          select a.ID).FirstOrDefault();
                            var existPayments = db.ReceivePayment.Where(p => p.QuickInvoicePaymentId == quickBookWebHookEvent.QuickBookId).ToList();
                            if (existPayments.Any())
                            {
                                db.ReceivePayment.RemoveRange(existPayments);
                            }
                            var invoiceTxn = payments.Line?
                                   .SelectMany(line => line.LinkedTxn)
                                   .FirstOrDefault(txn => txn.TxnType == "Invoice");

                            if (invoiceTxn == null)
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            var txnId = payments.Line?.FirstOrDefault()?.LinkedTxn?.FirstOrDefault()?.TxnId != null
                                    ? payments.Line.First().LinkedTxn.First().TxnId
                                    : string.Empty;

                            var jtInvoiceId = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == txnId)?.Id;
                            var receivePayment = new ReceivePayment
                            {
                                ReceivePaymentId = Guid.NewGuid(),
                                InvoiceId = jtInvoiceId,
                                CustomerId = GetCustomerIdByRef(payments.CustomerRef.Value),
                                PaymentDate = payments.TxnDate,
                                Amount = payments.TotalAmt,
                                AFENumberOrRefNo = payments.PaymentRefNum,
                                ConfirmationNo = payments.PaymentRefNum,
                                PaymentMethodId = GetPaymentMethodValue(payments.PaymentMethodRef?.Value),
                                DepositAccountId = GetGlCodeByName(payments.DepositToAccountRef?.Value),
                                QuickInvoicePaymentId = payments.Id,
                                Note = payments.PrivateNote,
                                SyncToken = payments.SyncToken,
                                QuickBookPaymentMethodId = payments.PaymentMethodRef?.Value,
                                DepositAccountRef = payments.DepositToAccountRef?.Value,
                                CreatedBy = userId,
                                CreatedDate = payments.MetaData.CreateTime.ToPacificTime(),
                                UpdatedDate = payments.MetaData.LastUpdatedTime.ToPacificTime()
                            };

                            db.ReceivePayment.Add(receivePayment);

                            foreach (var line in payments.Line)
                            {
                                decimal openAmount = 0;
                                var balance = line.LineEx?.Any
                                                    .FirstOrDefault(any => any.Name == "txnOpenBalance")
                                                    ?.Value;
                                var lineEx = line.LineEx;
                                if (lineEx != null)
                                {
                                    var anyArray = lineEx.Any;
                                    if (anyArray != null)
                                    {
                                        foreach (var any in anyArray)
                                        {
                                            if (any.InnerText.StartsWith("txnOpenBalance"))
                                            {
                                                balance = any.InnerText.Replace("txnOpenBalance", "");
                                            }
                                        }
                                    }
                                }
                                if (decimal.TryParse(balance, out decimal openBalance))
                                {
                                    openAmount = openBalance;
                                }

                                txnId = line?.LinkedTxn?.FirstOrDefault()?.TxnId != null
                                   ? line?.LinkedTxn.FirstOrDefault()?.TxnId
                                   : string.Empty;

                                jtInvoiceId = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == txnId)?.Id;
                                if (jtInvoiceId != null)
                                {
                                    foreach (var linkedTxn in line.LinkedTxn)
                                    {
                                        var detail = new ReceivePaymentDetail
                                        {
                                            ReceivePaymentId = receivePayment.ReceivePaymentId,
                                            InvoiceId = jtInvoiceId,
                                            OpenAmount = openAmount,
                                            AmountPaid = line.Amount
                                        };

                                        db.ReceivePaymentDetail.Add(detail);

                                        var ttlPayment = db.ReceivePaymentDetail.Where(p => p.InvoiceId == jtInvoiceId).Sum(p => p.AmountPaid) ?? 0;
                                        ttlPayment = ttlPayment + line.Amount;
                                        if (ttlPayment != null && ttlPayment > 0)
                                        {
                                            var jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == jtInvoiceId);
                                            if (jobTicketInvoice != null)
                                            {
                                                jobTicketInvoice.Balance = jobTicketInvoice.Balance - line.Amount;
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
                                }


                            }
                            var qbCustomer = _quickBookHelper.GetCustomerById(servicecontext, payments.CustomerRef?.Value);
                            if (qbCustomer != null)
                            {
                                var existingCustomer = db.Customer.FirstOrDefault(p => p.QuickBookId == qbCustomer.Id);
                                if (existingCustomer != null)
                                {
                                    existingCustomer.QbBalance = qbCustomer.Balance;
                                    existingCustomer.QbBalanceWithJobs = qbCustomer.BalanceWithJobs;
                                    db.Customer.Update(existingCustomer);
                                }
                            }
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                    }

                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var existPayments = db.ReceivePayment.Where(p => p.QuickInvoicePaymentId == quickBookWebHookEvent.QuickBookId).ToList();
                    if (existPayments.Any())
                    {
                        db.ReceivePayment.RemoveRange(existPayments);
                    }
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookPaymentData - {ex}");
                throw;
            }

        }

        //For Customer Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookCustomerData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
              ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
              : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookCustomerData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );
            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        var qbCustomers = _quickBookHelper.GetCustomerById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (qbCustomers != null)
                        {
                            var customer = db.Customer.FirstOrDefault(p => p.QuickBookId == qbCustomers.Id || p.CustomerName == qbCustomers.FullyQualifiedName);
                            if (customer != null && quickBookWebHookEvent.Operation == "Create")
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (customer != null)
                            {
                                customer.UpdatedDate = qbCustomers.MetaData.LastUpdatedTime.ToPacificTime();
                                customer.CreatedDate = qbCustomers.MetaData.CreateTime.ToPacificTime();
                                customer.ISExceptional = false;
                                db.Customer.Update(customer);
                            }
                            else
                            {
                                var userId = (from a in db.Users
                                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                              join r in db.Role on ur.RoleId equals r.RoleId
                                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                              select a.ID).FirstOrDefault();
                                customer = new Common.DBModels.Customer();
                                customer.Status = (int)StatusEnum.Active;
                                customer.InvoiceFileTypeId = 1;
                                customer.QuickBookId = qbCustomers.Id;
                                customer.CreatedDate = qbCustomers.MetaData.CreateTime;
                                customer.UpdatedDate = qbCustomers.MetaData.LastUpdatedTime;
                                customer.CreatedBy = userId;
                                customer.ISExceptional = false;
                                db.Customer.Add(customer);
                            }
                            customer.CustomerName = qbCustomers.FullyQualifiedName;
                            customer.Phone = qbCustomers.Mobile?.FreeFormNumber;
                            customer.QbBalance = qbCustomers.Balance;
                            customer.Email = qbCustomers.PrimaryEmailAddr?.Address;
                            customer.FaxNumber = qbCustomers.Fax?.FreeFormNumber;
                            customer.Description = qbCustomers.Notes;
                            customer.Address = qbCustomers.BillAddr != null ? $"{qbCustomers.BillAddr.Line1} {qbCustomers.BillAddr.Line2} {qbCustomers.BillAddr.Line3} {qbCustomers.BillAddr.Line4}" : "";
                            customer.ZipCode = qbCustomers.BillAddr?.PostalCode;
                            customer.ISExceptional = false;
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                        else
                        {
                            var customer = db.Customer.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                            if (customer != null)
                            {
                                customer.Status = (int)StatusEnum.Deleted;
                                db.Customer.Update(customer);
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                            }
                        }
                    }

                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var customer = db.Customer.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                    if (customer != null)
                    {
                        customer.Status = (int)StatusEnum.Deleted;
                        db.Customer.Update(customer);
                    }
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookPaymentData - {ex}");
                throw;
            }

        }

        //For Item Code Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookItemCodeData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
                ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
                : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookItemCodeData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );
            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        var qbItemCode = _quickBookHelper.GetItemCodeById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (qbItemCode != null)
                        {
                            if (qbItemCode.Type == ItemTypeEnum.Category)
                            {
                                var category = db.ItemCategory.FirstOrDefault(p => p.QuickBookId == qbItemCode.Id || p.ItemCategoryName == qbItemCode.Name);
                                if (category != null && quickBookWebHookEvent.Operation == "Create")
                                {
                                    quickBookWebHookEvent.IsProcessed = true;
                                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                    db.SaveChanges();
                                    return;
                                }
                                if (category != null)
                                {
                                    category.CreatedDate = qbItemCode.MetaData.CreateTime.ToPacificTime();
                                    category.UpdatedDate = qbItemCode.MetaData.LastUpdatedTime.ToPacificTime();
                                    db.ItemCategory.Update(category);
                                }
                                else
                                {
                                    category = new ItemCategory();
                                    var userId = (from a in db.Users
                                                  join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                                  join r in db.Role on ur.RoleId equals r.RoleId
                                                  where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                                  select a.ID).FirstOrDefault();
                                    category.Status = (int)StatusEnum.Active;
                                    category.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                                    category.CreatedDate = qbItemCode?.MetaData?.CreateTime ?? DateTime.MinValue;
                                    category.UpdatedDate = qbItemCode.MetaData.LastUpdatedTime;
                                    category.CreatedBy = userId;
                                    db.ItemCategory.Add(category);
                                }
                                category.ItemCategoryName = qbItemCode.Name;

                                category.FullyQualifiedCategoryName = qbItemCode.FullyQualifiedName;
                                category.Status = qbItemCode.Active ? (int)StatusEnum.Active : (int)StatusEnum.Deleted;
                                category.CategoryDescription = qbItemCode?.FullyQualifiedName ?? string.Empty; ;
                                category.IsSubCategory = qbItemCode.SubItem;
                                category.ParentCategoryId = GetItemCategoryId(qbItemCode?.ParentRef?.Value);
                                category.ParentRefName = qbItemCode?.ParentRef?.name;
                                category.ParentRefType = qbItemCode?.ParentRef?.type;
                                category.ParentRefValue = qbItemCode?.ParentRef?.Value;
                                category.QuickBookId = qbItemCode?.Id ?? string.Empty;
                                category.SyncToken = qbItemCode?.SyncToken ?? string.Empty;
                            }
                            else if (qbItemCode.Type != ItemTypeEnum.Group)
                            {
                                var itemCode = db.ItemCode.FirstOrDefault(p => p.QuickBookId == qbItemCode.Id || p.ItemCodeName == qbItemCode.Name);
                                if (itemCode != null && quickBookWebHookEvent.Operation == "Create")
                                {
                                    quickBookWebHookEvent.IsProcessed = true;
                                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                    db.SaveChanges();
                                    return;
                                }
                                if (itemCode != null)
                                {
                                    itemCode.CreatedDate = qbItemCode.MetaData.CreateTime.ToPacificTime();
                                    itemCode.UpdatedDate = qbItemCode.MetaData.LastUpdatedTime.ToPacificTime();
                                    db.ItemCode.Update(itemCode);
                                }
                                else
                                {
                                    var userId = (from a in db.Users
                                                  join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                                  join r in db.Role on ur.RoleId equals r.RoleId
                                                  where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                                  select a.ID).FirstOrDefault();
                                    itemCode = new Common.DBModels.ItemCode();
                                    itemCode.ItemCodeId = Guid.NewGuid();
                                    itemCode.Status = qbItemCode.Active ? (int)StatusEnum.Active : (int)StatusEnum.Deleted;
                                    itemCode.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                                    itemCode.CreatedDate = qbItemCode?.MetaData?.CreateTime ?? DateTime.MinValue;
                                    itemCode.UpdatedDate = qbItemCode.MetaData.LastUpdatedTime;
                                    itemCode.CreatedBy = userId;
                                    itemCode.QuickBookId = qbItemCode?.Id ?? string.Empty;
                                    itemCode.SyncToken = qbItemCode?.SyncToken ?? string.Empty;
                                    db.ItemCode.Add(itemCode);
                                }
                                itemCode.ItemCodeName = qbItemCode?.Sku ?? string.Empty;
                                itemCode.ItemName = qbItemCode?.Name ?? string.Empty;
                                itemCode.ItemDescription = qbItemCode?.FullyQualifiedName ?? string.Empty;
                                itemCode.StockedItems = "Yes";
                                itemCode.SerialNumber = "Yes";
                                itemCode.Type = (int)qbItemCode.Type;
                                itemCode.ParentRefName = qbItemCode.ParentRef?.name;
                                itemCode.ParentRefType = qbItemCode.ParentRef?.type;
                                itemCode.ParentRefValue = qbItemCode.ParentRef?.Value;
                                itemCode.IsTaxable = qbItemCode?.Taxable ?? false;
                                itemCode.IsCustomerRate = true;
                                itemCode.ItemClassId = qbItemCode?.ClassRef != null ? GetItemClassId(qbItemCode.ClassRef.name) : 0;
                                itemCode.GLCodeIdIncome = qbItemCode?.IncomeAccountRef != null ? GetGlCodeIdByName(qbItemCode.IncomeAccountRef.Value).Value : Guid.Empty;
                                itemCode.GLCodeIdExpense = qbItemCode?.ExpenseAccountRef != null ? GetGlCodeIdByName(qbItemCode.ExpenseAccountRef.Value).Value : Guid.Empty;
                                itemCode.ClassRefName = qbItemCode?.IncomeAccountRef?.name;
                                itemCode.ClassRefValue = qbItemCode?.IncomeAccountRef?.Value;
                            }
                            else
                            {
                                var bundle = db.Bundle.FirstOrDefault(p => p.QuickBookId == qbItemCode.Id || p.BundleName == qbItemCode.Name);
                                if (bundle != null && quickBookWebHookEvent.Operation == "Create")
                                {
                                    quickBookWebHookEvent.IsProcessed = true;
                                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                    db.SaveChanges();
                                    return;
                                }
                                if (bundle != null)
                                {
                                    var bundelDetails = db.BundleItemMapping.Where(p => p.BundleId == bundle.Id).ToList();
                                    if (bundelDetails.Any())
                                    {
                                        db.BundleItemMapping.RemoveRange(bundelDetails);
                                    }
                                    bundle.CreatedDate = qbItemCode.MetaData.CreateTime.ToPacificTime();
                                    bundle.UpdatedDate = qbItemCode.MetaData.LastUpdatedTime.ToPacificTime();
                                    db.Bundle.Update(bundle);
                                }
                                else
                                {
                                    var userId = (from a in db.Users
                                                  join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                                  join r in db.Role on ur.RoleId equals r.RoleId
                                                  where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                                  select a.ID).FirstOrDefault();
                                    bundle = new Common.DBModels.Bundle();
                                    bundle.Id = Guid.NewGuid();
                                    bundle.Status = qbItemCode.Active ? (int)StatusEnum.Active : (int)StatusEnum.Deleted;
                                    bundle.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                                    bundle.CreatedDate = qbItemCode?.MetaData?.CreateTime ?? DateTime.MinValue;
                                    bundle.UpdatedDate = qbItemCode.MetaData.LastUpdatedTime;
                                    bundle.CreatedBy = userId;
                                    bundle.QuickBookId = qbItemCode?.Id ?? string.Empty;
                                    bundle.SyncToken = qbItemCode?.SyncToken ?? string.Empty;
                                    db.Bundle.Add(bundle);
                                }
                                bundle.BundleName = qbItemCode?.Name ?? string.Empty;
                                bundle.ItemType = (int)Rogue.Common.Enums.BundleItemTypeEnum.Bundles;
                                List<BundleItemMapping> bundleItemMappings = new List<BundleItemMapping>();
                                foreach (var bundeleItem in qbItemCode.ItemGroupDetail)
                                {
                                    BundleItemMapping bundleItemMapping = new BundleItemMapping();
                                    bundleItemMapping.Id = Guid.NewGuid();
                                    bundleItemMapping.BundleId = bundle.Id;
                                    bundleItemMapping.ItemCodeId = GetItemCodeById(bundeleItem?.ItemRef?.Value);
                                    bundleItemMapping.Qty = Convert.ToInt32(bundeleItem.Qty);
                                    bundleItemMappings.Add(bundleItemMapping);
                                }
                                db.BundleItemMapping.AddRange(bundleItemMappings);
                            }
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                        else
                        {
                            var itemCode = db.ItemCode.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                            if (itemCode != null)
                            {
                                itemCode.Status = (int)StatusEnum.Deleted;
                                db.ItemCode.Update(itemCode);
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                            }
                            else
                            {
                                var bundle = db.Bundle.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                                if (bundle != null)
                                {
                                    bundle.Status = (int)StatusEnum.Deleted;
                                    db.Bundle.Update(bundle);
                                    quickBookWebHookEvent.IsProcessed = true;
                                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                    db.SaveChanges();
                                }
                                else
                                {
                                    var category = db.ItemCategory.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                                    if (category != null)
                                    {
                                        category.Status = (int)StatusEnum.Deleted;
                                        db.ItemCategory.Update(category);
                                        quickBookWebHookEvent.IsProcessed = true;
                                        db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                        db.SaveChanges();
                                    }
                                }
                            }
                        }
                    }

                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var itemCode = db.ItemCode.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                    if (itemCode != null)
                    {
                        itemCode.Status = (int)StatusEnum.Deleted;
                        db.ItemCode.Update(itemCode);
                    }
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookItemCodeData - {ex}");
                throw;
            }

        }

        //For Expenses Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookExpenseData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
                ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
                : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookExpenseData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );

            SaveDoc doc = new SaveDoc();
            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        Intuit.Ipp.Data.Purchase qbExpense = _quickBookHelper.GetExpenseById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (qbExpense != null)
                        {
                            var expense = db.Expense.FirstOrDefault(p => p.QuickBookId == qbExpense.Id);
                            if (expense != null && quickBookWebHookEvent.Operation == "Create")
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (expense != null)
                            {
                                List<ExpenseDetail> expenseDetails = db.ExpenseDetail.Where(p => p.ExpenseId == expense.ExpenseId).ToList();
                                if (expenseDetails != null && expenseDetails.Count > 0)
                                {
                                    db.ExpenseDetail.RemoveRange(expenseDetails);
                                }

                                List<ExpenseReceipts> expenseReceipts = db.ExpenseReceipts.Where(p => p.ExpenseId == expense.ExpenseId).ToList();
                                if (expenseReceipts != null && expenseReceipts.Count > 0)
                                {
                                    List<string> doclist = new List<string>();
                                    doclist.AddRange(expenseReceipts.Select(p => p.FileName));
                                    doc.DeleteImages(doclist, ImageTypeEnum.ExpenseDocument, _hostingEnvironment);
                                    db.ExpenseReceipts.RemoveRange(expenseReceipts);
                                }

                                expense.UpdatedDate = qbExpense.MetaData.LastUpdatedTime;
                                db.Entry(expense).State = EntityState.Modified;
                            }
                            else
                            {
                                var userId = (from a in db.Users
                                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                              join r in db.Role on ur.RoleId equals r.RoleId
                                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                              select a.ID).FirstOrDefault();
                                // Create new invoice
                                expense = new Expense
                                {
                                    ExpenseId = Guid.NewGuid(),
                                    QuickBookId = qbExpense.Id,
                                    CreatedBy = userId,
                                    CreatedDate = qbExpense.MetaData.CreateTime.ToPacificTime(),
                                    UpdatedDate = qbExpense.MetaData.LastUpdatedTime.ToPacificTime(),
                                    ApprovedStatus = (int)ApprovedStatusEnum.Approved
                                };
                                db.Expense.Add(expense);
                            }

                            expense.ExpenseDate = qbExpense.TxnDate;
                            expense.Reason = qbExpense.PrivateNote != null ? qbExpense.PrivateNote : "";
                            expense.Amount = qbExpense.TotalAmt;
                            expense.PaymentMethodId = GetPaymentMethoodById(qbExpense.PaymentMethodRef?.Value);
                            expense.PaymentMethodRefName = qbExpense.PaymentMethodRef?.name;
                            expense.PaymentMethodRefValue = qbExpense.PaymentMethodRef?.Value;
                            expense.PaymentAccountId = GetGlCodeByName(qbExpense.AccountRef?.Value);
                            expense.AccountRefName = qbExpense.AccountRef?.name;
                            expense.AccountRefValue = qbExpense.AccountRef?.Value;
                            expense.ReferenceNo = qbExpense.DocNumber;
                            expense.DepartmentId = GetDepartmentId(qbExpense.DepartmentRef?.name ?? "");
                            expense.DepartmentRefName = qbExpense.DepartmentRef?.name;
                            expense.DepartmentRefValue = qbExpense.DepartmentRef?.Value;
                            expense.EntityRefValue = qbExpense.EntityRef?.Value;
                            expense.EntityRefName = qbExpense.EntityRef?.name;
                            expense.EntityRefType = qbExpense.EntityRef?.type;
                            expense.PayeeId = GetExpensePayeeId(qbExpense.EntityRef?.Value, qbExpense.EntityRef?.type);
                            expense.SynkToken = qbExpense.SyncToken;

                            foreach (var item in qbExpense.Line)
                            {
                                string ClassRefName = string.Empty;
                                string ClassRefValue = string.Empty;
                                string customerName = string.Empty;
                                string customerValue = string.Empty;
                                string AccountRefName = string.Empty;
                                string AccountRefValue = string.Empty;
                                if (item.AnyIntuitObject != null)
                                {
                                    var anyIntuitObject = item.AnyIntuitObject as dynamic; // Use dynamic to access properties

                                    if (anyIntuitObject?.ClassRef != null)
                                    {
                                        ClassRefName = anyIntuitObject.ClassRef?.name ?? "";
                                        ClassRefValue = anyIntuitObject.ClassRef?.Value ?? "";
                                    }
                                    if (anyIntuitObject?.AccountRef != null)
                                    {
                                        AccountRefName = anyIntuitObject.AccountRef?.name ?? "";
                                        AccountRefValue = anyIntuitObject.AccountRef?.Value ?? "";
                                    }
                                    if (anyIntuitObject?.CustomerRef != null)
                                    {
                                        customerName = anyIntuitObject.CustomerRef?.name ?? "";
                                        customerValue = anyIntuitObject.CustomerRef?.Value ?? "";
                                    }
                                }
                                var expenseDetail = new ExpenseDetail
                                {
                                    ExpenseDetaiId = Guid.NewGuid(),
                                    ExpenseId = expense.ExpenseId,
                                    GlCodeId = GetGlCodeByName(AccountRefValue),
                                    AccountRefName = AccountRefName,
                                    AccountRefValue = AccountRefValue,
                                    Description = item.Description,
                                    Amount = item.Amount,
                                    CustomerId = GetCustomerId(customerName),
                                    ItemClassId = GetItemClassId(ClassRefName),
                                    ClassRefName = ClassRefName,
                                    ClassRefValue = ClassRefValue
                                };
                                db.ExpenseDetail.Add(expenseDetail);
                            }

                            var attachables = _quickBookHelper.GetAllExpenseAttchmenById(servicecontext, quickBookWebHookEvent.QuickBookId);
                            if (attachables != null && attachables.Any())
                            {
                                foreach (var attachable in attachables)
                                {
                                    var attachmentBase64 = DownloadAttachmentAsBase64(attachable.TempDownloadUri);
                                    if (!string.IsNullOrEmpty(attachmentBase64))
                                    {
                                        string name = Guid.NewGuid().ToString();
                                        string savedImageName = doc.SaveImage(attachmentBase64, ImageTypeEnum.ExpenseDocument, name, _hostingEnvironment, ImageSendType.Base64);

                                        var document = new ExpenseReceipts
                                        {
                                            ExpenseReceiptId = Guid.NewGuid(),
                                            ExpenseId = expense.ExpenseId,
                                            FileName = savedImageName,
                                            OriginalFileName = attachable.FileName,
                                            QuickBookId = attachable.Id,
                                            SyncToken = attachable.SyncToken,
                                            CreatedDate = attachable.MetaData.CreateTime.ToPacificTime(),
                                            UpdatedDate = attachable.MetaData.LastUpdatedTime.ToPacificTime(),
                                        };

                                        db.ExpenseReceipts.Add(document);
                                    }
                                }
                            }
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                    }
                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var expense = db.Expense.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                    if (expense != null)
                    {
                        List<ExpenseReceipts> expenseReceipts = db.ExpenseReceipts.Where(p => p.ExpenseId == expense.ExpenseId).ToList();
                        if (expenseReceipts != null)
                        {
                            #region Remove That Records Images  
                            List<string> deletedlist = new List<string>();
                            foreach (ExpenseReceipts item in expenseReceipts)
                            {
                                deletedlist.Add(item.FileName);
                            }
                            doc.DeleteImages(deletedlist, ImageTypeEnum.ExpenseDocument, _hostingEnvironment);
                            #endregion
                            db.ExpenseReceipts.RemoveRange(expenseReceipts);
                            db.SaveChanges();

                            var expenseDetail = db.ExpenseDetail.Where(p => p.ExpenseId == expense.ExpenseId).ToList();
                            if (expenseDetail.Any())
                            {
                                db.ExpenseDetail.RemoveRange(expenseDetail);
                            }

                        }
                        db.Expense.Remove(expense);
                        quickBookWebHookEvent.IsProcessed = true;
                        db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookExpenseData - {ex}");
                throw;
            }

        }

        //For ItemClass Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookItemClassData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
                ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
                : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookItemClassData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );

            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        var qbItemClass = _quickBookHelper.GetItemClassById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (qbItemClass != null)
                        {
                            var itemClass = db.ItemClass.FirstOrDefault(p => p.QuickBookId == qbItemClass.Id || p.ItemClassName == qbItemClass.Name);
                            if (itemClass != null && quickBookWebHookEvent.Operation == "Create")
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (itemClass != null)
                            {
                                itemClass.UpdatedDate = qbItemClass.MetaData.LastUpdatedTime.ToPacificTime();
                                itemClass.CreatedDate = qbItemClass.MetaData.CreateTime.ToPacificTime();
                                db.ItemClass.Update(itemClass);
                            }
                            else
                            {
                                var userId = (from a in db.Users
                                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                              join r in db.Role on ur.RoleId equals r.RoleId
                                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                              select a.ID).FirstOrDefault();
                                itemClass = new Common.DBModels.ItemClass();
                                itemClass.Status = qbItemClass.Active ? (int)StatusEnum.Active : (int)StatusEnum.Deleted;
                                itemClass.QuickBookId = qbItemClass.Id;
                                itemClass.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                                itemClass.CreatedDate = qbItemClass.MetaData.CreateTime.ToPacificTime();
                                itemClass.UpdatedDate = qbItemClass.MetaData.LastUpdatedTime.ToPacificTime();
                                itemClass.CreatedBy = userId;
                                db.ItemClass.Add(itemClass);
                            }
                            itemClass.ItemClassName = qbItemClass.Name;
                            itemClass.SyncToken = qbItemClass.SyncToken;
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                        else
                        {
                            var itemClass = db.ItemClass.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                            if (itemClass != null)
                            {
                                itemClass.Status = (int)StatusEnum.Deleted;
                                db.ItemClass.Update(itemClass);
                            }
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                    }

                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var itemClass = db.ItemClass.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                    if (itemClass != null)
                    {
                        itemClass.Status = (int)StatusEnum.Deleted;
                        db.ItemClass.Update(itemClass);
                    }
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookItemClassData - {ex}");
                throw;
            }

        }

        //For PaymentMethod Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookPaymentMethodData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
                ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
                : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookPaymentMethodData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );

            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        var qbPaymentMethod = _quickBookHelper.GetPaymentMethodById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (qbPaymentMethod != null)
                        {
                            var equipmentPaymentMethod = db.EquipmentPaymentMethod.FirstOrDefault(p => p.QuickBookId == qbPaymentMethod.Id || p.PaymentMethodName == qbPaymentMethod.Name);
                            if (equipmentPaymentMethod != null && quickBookWebHookEvent.Operation == "Create")
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (equipmentPaymentMethod != null)
                            {
                                equipmentPaymentMethod.UpdatedDate = qbPaymentMethod.MetaData.LastUpdatedTime;
                                equipmentPaymentMethod.CreatedDate = qbPaymentMethod.MetaData.CreateTime;
                                db.EquipmentPaymentMethod.Update(equipmentPaymentMethod);
                            }
                            else
                            {
                                var userId = (from a in db.Users
                                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                              join r in db.Role on ur.RoleId equals r.RoleId
                                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                              select a.ID).FirstOrDefault();

                                var paymentLocation = db.PaymentLocationMaster.FirstOrDefault(p => p.PaymentLocationName == "JobTicket Invoice Payment")?.Id;
                                equipmentPaymentMethod = new Common.DBModels.EquipmentPaymentMethod();
                                equipmentPaymentMethod.LocationId = paymentLocation;
                                equipmentPaymentMethod.QuickBookId = qbPaymentMethod.Id;
                                equipmentPaymentMethod.CreatedDate = qbPaymentMethod.MetaData.CreateTime.ToPacificTime();
                                equipmentPaymentMethod.UpdatedDate = qbPaymentMethod.MetaData.LastUpdatedTime.ToPacificTime();
                                equipmentPaymentMethod.Status = (int)StatusEnum.Active;
                                equipmentPaymentMethod.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                                equipmentPaymentMethod.CreatedBy = userId;
                                db.EquipmentPaymentMethod.Add(equipmentPaymentMethod);
                            }
                            equipmentPaymentMethod.PaymentMethodName = qbPaymentMethod.Name;
                            equipmentPaymentMethod.SyncToken = qbPaymentMethod.SyncToken;
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                        else
                        {
                            var equipmentPaymentMethod = db.EquipmentPaymentMethod.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                            if (equipmentPaymentMethod != null)
                            {
                                equipmentPaymentMethod.Status = (int)StatusEnum.Deleted;
                                db.EquipmentPaymentMethod.Update(equipmentPaymentMethod);
                            }
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                    }

                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var equipmentPaymentMethod = db.EquipmentPaymentMethod.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                    if (equipmentPaymentMethod != null)
                    {
                        equipmentPaymentMethod.Status = (int)StatusEnum.Deleted;
                        db.EquipmentPaymentMethod.Update(equipmentPaymentMethod);
                    }
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookPaymentMethodData - {ex}");
                throw;
            }

        }

        //For GLCode Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookGLCodeData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
                ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
                : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookGLCodeData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );

            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        var qbGLCode = _quickBookHelper.GetGLCodeById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (qbGLCode != null)
                        {
                            var equipmentGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.QuickBookId == qbGLCode.Id || (p.GLName == qbGLCode.Name && p.GLCode == qbGLCode.AcctNum));
                            if (equipmentGLCode != null && quickBookWebHookEvent.Operation == "Create")
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (equipmentGLCode != null)
                            {
                                equipmentGLCode.UpdatedDate = qbGLCode.MetaData.LastUpdatedTime.ToPacificTime();
                                equipmentGLCode.CreatedDate = qbGLCode.MetaData.CreateTime.ToPacificTime();
                                db.EquipmentGLCode.Update(equipmentGLCode);
                            }
                            else
                            {
                                var userId = (from a in db.Users
                                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                              join r in db.Role on ur.RoleId equals r.RoleId
                                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                              select a.ID).FirstOrDefault();
                                equipmentGLCode = new Common.DBModels.EquipmentGLCode();
                                equipmentGLCode.EquipmentGLCodeId = Guid.NewGuid();
                                equipmentGLCode.Status = (int)StatusEnum.Active;
                                equipmentGLCode.QuickBookId = qbGLCode.Id;
                                equipmentGLCode.CreatedDate = qbGLCode.MetaData.CreateTime.ToPacificTime();
                                equipmentGLCode.UpdatedDate = qbGLCode.MetaData.LastUpdatedTime.ToPacificTime();
                                equipmentGLCode.CreatedBy = userId;
                                db.EquipmentGLCode.Add(equipmentGLCode);
                            }
                            equipmentGLCode.GLCode = qbGLCode.AcctNum != null ? qbGLCode.AcctNum : qbGLCode.Name;
                            equipmentGLCode.GLName = qbGLCode.Name;
                            equipmentGLCode.AccountTypeId = GetAccountTypeId(Convert.ToString(qbGLCode.AccountType));
                            equipmentGLCode.AccountDetailTypeId = GetAccountDetailTypeId(Convert.ToString(qbGLCode.AccountSubType));
                            equipmentGLCode.Note = qbGLCode.Description;
                            equipmentGLCode.IsSubGLCode = qbGLCode.SubAccount;
                            equipmentGLCode.QuickBookId = qbGLCode.Id;
                            equipmentGLCode.ParentRefId = qbGLCode.ParentRef?.Value;
                            equipmentGLCode.ParentGLCodeId = GetGlCodeByName(qbGLCode.ParentRef?.Value);
                            equipmentGLCode.SyncToken = qbGLCode.SyncToken;
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                        else
                        {
                            var equipmentGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                            if (equipmentGLCode != null)
                            {
                                equipmentGLCode.Status = (int)StatusEnum.Deleted;
                                db.EquipmentGLCode.Update(equipmentGLCode);
                            }
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                    }

                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var equipmentGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                    if (equipmentGLCode != null)
                    {
                        equipmentGLCode.Status = (int)StatusEnum.Deleted;
                        db.EquipmentGLCode.Update(equipmentGLCode);
                    }
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookGLCodeData - {ex}");
                throw;
            }

        }

        //For ItemClass Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookDepartmentsData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
                ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
                : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookDepartmentsData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );

            try
            {
                // STOP if sync from QB to Solo is disabled
                var settingValue = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbBranchLOcation")?.Value;
                bool isSyncEnabled = !string.IsNullOrEmpty(settingValue) && bool.Parse(settingValue);
                if (!isSyncEnabled)
                {
                    // Mark event as processed but skip syncing
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                    return;
                }
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        var qbDepartment = _quickBookHelper.GetDepartmentById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (qbDepartment != null)
                        {
                            var branchLocation = db.BranchLocation.FirstOrDefault(p => p.QuickBookId == qbDepartment.Id || p.BranchLocationName == qbDepartment.FullyQualifiedName);
                            if (branchLocation != null && branchLocation.Status == (int)StatusEnum.Deleted)
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (branchLocation != null && quickBookWebHookEvent.Operation == "Create")
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (branchLocation != null)
                            {
                                branchLocation.UpdatedDate = qbDepartment.MetaData.LastUpdatedTime.ToPacificTime();
                                branchLocation.CreatedDate = qbDepartment.MetaData.CreateTime.ToPacificTime();
                                db.BranchLocation.Update(branchLocation);
                            }
                            else
                            {
                                var userId = (from a in db.Users
                                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                              join r in db.Role on ur.RoleId equals r.RoleId
                                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                              select a.ID).FirstOrDefault();
                                branchLocation = new Common.DBModels.BranchLocation();
                                branchLocation.Status = (int)StatusEnum.Active;
                                branchLocation.QuickBookId = qbDepartment.Id;
                                branchLocation.CreatedDate = qbDepartment.MetaData.CreateTime.ToPacificTime();
                                branchLocation.UpdatedDate = qbDepartment.MetaData.LastUpdatedTime.ToPacificTime();
                                branchLocation.CreatedBy = userId;
                                db.BranchLocation.Add(branchLocation);
                            }
                            branchLocation.Address = qbDepartment.Address?.City + " " + qbDepartment.Address?.Country + " " + qbDepartment.Address?.PostalCode;
                            branchLocation.BranchLocationName = qbDepartment.FullyQualifiedName;
                            branchLocation.SyncToken = qbDepartment.SyncToken;
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                        else
                        {
                            var branchLocation = db.BranchLocation.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                            if (branchLocation != null)
                            {

                                List<BranchLocationCustomerMapping> oldBranchLocationCustomerMappingList = db.BranchLocationCustomerMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                                if (oldBranchLocationCustomerMappingList != null && oldBranchLocationCustomerMappingList.Count > 0)
                                {
                                    db.BranchLocationCustomerMapping.RemoveRange(oldBranchLocationCustomerMappingList);
                                }

                                branchLocation.Status = (int)StatusEnum.Deleted;
                                db.BranchLocation.Update(branchLocation);
                            }
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                    }

                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var branchLocation = db.BranchLocation.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                    if (branchLocation != null)
                    {

                        List<BranchLocationCustomerMapping> oldBranchLocationCustomerMappingList = db.BranchLocationCustomerMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                        if (oldBranchLocationCustomerMappingList != null && oldBranchLocationCustomerMappingList.Count > 0)
                        {
                            db.BranchLocationCustomerMapping.RemoveRange(oldBranchLocationCustomerMappingList);
                        }

                        branchLocation.Status = (int)StatusEnum.Deleted;
                        db.BranchLocation.Update(branchLocation);
                    }
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookItemClassData - {ex}");
                throw;
            }

        }

        //For PaymentTerm Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookPaymentTermData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
            ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
            : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookPaymentTermData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );

            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        var qbTerm = _quickBookHelper.GetPaymentTermById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (qbTerm != null)
                        {
                            var paymentTerms = db.PaymentTerms.FirstOrDefault(p => p.QuickBookId == qbTerm.Id || p.name == qbTerm.Name);
                            if (paymentTerms != null && quickBookWebHookEvent.Operation == "Create")
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (paymentTerms != null)
                            {
                                paymentTerms.updatedTime = qbTerm.MetaData.LastUpdatedTime.ToPacificTime();
                                paymentTerms.createdTime = qbTerm.MetaData.CreateTime.ToPacificTime();
                                db.PaymentTerms.Update(paymentTerms);
                            }
                            else
                            {
                                paymentTerms = new Common.DBModels.PaymentTerms();
                                paymentTerms.QuickBookId = qbTerm.Id;
                                paymentTerms.netDue = (qbTerm.AnyIntuitObjects != null && qbTerm.ItemsElementName != null)
                                ? qbTerm.ItemsElementName.Zip(qbTerm.AnyIntuitObjects, (name, value) => new { name, value })
                                    .Where(item => item.name == ItemsChoiceType.DueDays)
                                    .Select(item => Convert.ToInt32(item.value))
                                    .FirstOrDefault()
                                : 0;
                                paymentTerms.DiscountDays = (qbTerm.AnyIntuitObjects != null && qbTerm.ItemsElementName != null)
                                ? qbTerm.ItemsElementName.Zip(qbTerm.AnyIntuitObjects, (name, value) => new { name, value })
                                    .Where(item => item.name == ItemsChoiceType.DiscountDays)
                                    .Select(item => Convert.ToInt32(item.value))
                                    .FirstOrDefault()
                                : 0;
                                paymentTerms.QuickStatus = qbTerm.Active;
                                paymentTerms.updatedTime = qbTerm.MetaData.LastUpdatedTime.ToPacificTime();
                                paymentTerms.createdTime = qbTerm.MetaData.CreateTime.ToPacificTime();
                                db.PaymentTerms.Add(paymentTerms);
                            }
                            paymentTerms.name = qbTerm.Name;
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                        else
                        {
                            var branchLocation = db.BranchLocation.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                            if (branchLocation != null)
                            {

                                List<BranchLocationCustomerMapping> oldBranchLocationCustomerMappingList = db.BranchLocationCustomerMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                                if (oldBranchLocationCustomerMappingList != null && oldBranchLocationCustomerMappingList.Count > 0)
                                {
                                    db.BranchLocationCustomerMapping.RemoveRange(oldBranchLocationCustomerMappingList);
                                }

                                branchLocation.Status = (int)StatusEnum.Deleted;
                                db.BranchLocation.Update(branchLocation);
                            }
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                    }

                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var branchLocation = db.BranchLocation.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                    if (branchLocation != null)
                    {

                        List<BranchLocationCustomerMapping> oldBranchLocationCustomerMappingList = db.BranchLocationCustomerMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                        if (oldBranchLocationCustomerMappingList != null && oldBranchLocationCustomerMappingList.Count > 0)
                        {
                            db.BranchLocationCustomerMapping.RemoveRange(oldBranchLocationCustomerMappingList);
                        }

                        branchLocation.Status = (int)StatusEnum.Deleted;
                        db.BranchLocation.Update(branchLocation);
                    }
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookItemClassData - {ex}");
                throw;
            }

        }

        //For Vendor Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookVendorData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
               ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
               : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookVendorData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );

            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        var qbVendor = _quickBookHelper.GetVendorById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (qbVendor != null)
                        {
                            var vendor = db.VendorMaster.FirstOrDefault(p => p.QuickBookId == qbVendor.Id || p.VendorName == qbVendor.DisplayName);
                            if (vendor != null && quickBookWebHookEvent.Operation == "Create")
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (vendor != null)
                            {
                                vendor.UpdatedDate = qbVendor.MetaData.LastUpdatedTime.ToPacificTime();
                                vendor.CreatedDate = qbVendor.MetaData.CreateTime.ToPacificTime();
                                vendor.QuickBookId = qbVendor.Id;
                                vendor.SyncToken = qbVendor.SyncToken;
                                db.VendorMaster.Update(vendor);
                            }
                            else
                            {
                                vendor = new Common.DBModels.VendorMaster();
                                vendor.QuickBookId = qbVendor.Id;
                                vendor.SyncToken = qbVendor.SyncToken;
                                vendor.Status = (int)StatusEnum.Active;
                                vendor.UpdatedDate = qbVendor.MetaData.LastUpdatedTime.ToPacificTime();
                                vendor.CreatedDate = qbVendor.MetaData.CreateTime.ToPacificTime();
                                db.VendorMaster.Add(vendor);
                            }
                            vendor.VendorID = qbVendor.AcctNum != null ? qbVendor.AcctNum : string.Empty;
                            vendor.VendorName = qbVendor.DisplayName ?? string.Empty;
                            vendor.CompanyName = qbVendor.CompanyName;
                            vendor.ContactName = qbVendor.ContactName;
                            vendor.Note = qbVendor.Notes;
                            vendor.Email = qbVendor.PrimaryEmailAddr?.Address ?? string.Empty;
                            vendor.Web = qbVendor.WebAddr?.URI;
                            vendor.Phone1 = qbVendor.PrimaryPhone?.FreeFormNumber;
                            vendor.Phone2 = qbVendor.AlternatePhone?.FreeFormNumber;
                            vendor.BillingAddress = qbVendor.BillAddr != null ? $" {qbVendor.BillAddr.Line1} {qbVendor.BillAddr.Line2} {qbVendor.BillAddr.Line3} {qbVendor.BillAddr.Line4} {qbVendor.BillAddr.City} {qbVendor.BillAddr.CountrySubDivisionCode} {qbVendor.BillAddr.Country} {qbVendor.BillAddr.PostalCode} " : "";
                            vendor.QbBalance = qbVendor.Balance;
                            vendor.QbBillAddrId = qbVendor?.BillAddr?.Id;
                            vendor.QbBillAddrLine1 = qbVendor?.BillAddr?.Line1;
                            vendor.QbBillAddrCity = qbVendor?.BillAddr?.City;
                            vendor.QbBillAddrCountrySubDivisionCode = qbVendor?.BillAddr?.CountrySubDivisionCode;
                            vendor.QbBillAddrPostalCode = qbVendor?.BillAddr?.PostalCode;
                            vendor.QbBillAddrLat = qbVendor?.BillAddr?.Lat;
                            vendor.QbBillAddrLong = qbVendor?.BillAddr?.Long;
                            vendor.QbVendor1099 = qbVendor.Vendor1099;
                            vendor.QbCurrencyRefValue = qbVendor.CurrencyRef?.Value;
                            vendor.QbCurrencyRefName = qbVendor.CurrencyRef?.name;
                            vendor.QbFamilyName = qbVendor.FamilyName;
                            vendor.QbCompanyName = qbVendor.CompanyName;
                            vendor.QbDisplayName = qbVendor.DisplayName;
                            vendor.QbPrintOnCheckName = qbVendor.PrintOnCheckName;
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                        else
                        {
                            var vendorMaster = db.VendorMaster.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                            if (vendorMaster != null)
                            {
                                vendorMaster.Status = (int)StatusEnum.Deleted;
                                db.VendorMaster.Update(vendorMaster);
                            }
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                    }

                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var vendorMaster = db.VendorMaster.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                    if (vendorMaster != null)
                    {
                        vendorMaster.Status = (int)StatusEnum.Deleted;
                        db.VendorMaster.Update(vendorMaster);
                    }
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookVendorData - {ex}");
                throw;
            }

        }

        //For Quickbook User Insert,Update or delete using webhook
        private void InsertUpdateOrDeleteQuickBookEmployeeData(QuickBookWebHookEvents quickBookWebHookEvent)
        {
            var eventJson = quickBookWebHookEvent != null
                ? System.Text.Json.JsonSerializer.Serialize(quickBookWebHookEvent)
                : "null";

            _logger.LogInformation(
                "InsertUpdateOrDeleteQuickBookEmployeeData request parameter: {QuickBookWebHookEvent}",
                eventJson
            );

            try
            {
                if (quickBookWebHookEvent.Operation == "Create" || quickBookWebHookEvent.Operation == "Update")
                {
                    var qbSetting = GetQuickbookSettings();
                    if (qbSetting != null)
                    {
                        var servicecontext = GetServiceContext(qbSetting);
                        if (servicecontext == null)
                        {
                            throw new Exception("Access token not exist for quickbook.");
                        }
                        var qbEmployee = _quickBookHelper.GetEmployeeById(servicecontext, quickBookWebHookEvent.QuickBookId);
                        if (qbEmployee != null)
                        {
                            var employee = db.QuickBookEmployee.FirstOrDefault(p => p.QuickBooksEmployeeId == qbEmployee.Id);
                            if (employee != null && quickBookWebHookEvent.Operation == "Create")
                            {
                                quickBookWebHookEvent.IsProcessed = true;
                                db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                                db.SaveChanges();
                                return;
                            }
                            if (employee != null)
                            {
                                employee.UpdatedDate = qbEmployee.MetaData.LastUpdatedTime.ToPacificTime();
                                employee.CreatedDate = qbEmployee.MetaData.CreateTime.ToPacificTime();
                                db.QuickBookEmployee.Update(employee);
                            }
                            else
                            {
                                employee = new Common.DBModels.QuickBookEmployee();
                                employee.EmployeeId = Guid.NewGuid();
                                employee.QuickBooksEmployeeId = qbEmployee.Id;
                                employee.SyncToken = qbEmployee.SyncToken;
                                employee.UpdatedDate = qbEmployee.MetaData.LastUpdatedTime.ToPacificTime();
                                employee.CreatedDate = qbEmployee.MetaData.CreateTime.ToPacificTime();
                                db.QuickBookEmployee.Add(employee);
                            }
                            employee.DisplayName = qbEmployee?.DisplayName;
                            employee.GivenName = qbEmployee?.GivenName;
                            employee.MiddleName = qbEmployee?.MiddleName;
                            employee.FamilyName = qbEmployee?.FamilyName;
                            employee.Suffix = qbEmployee?.Suffix;
                            employee.Title = qbEmployee?.Title;
                            employee.SSN = qbEmployee?.SSN;
                            employee.BirthDate = qbEmployee?.BirthDate == DateTime.MinValue ? (DateTime?)null : qbEmployee?.BirthDate;
                            employee.Gender = Convert.ToString(qbEmployee?.Gender);
                            employee.HireDate = qbEmployee?.HiredDate == DateTime.MinValue ? (DateTime?)null : qbEmployee?.HiredDate;
                            employee.ReleasedDate = qbEmployee?.ReleasedDate == DateTime.MinValue ? (DateTime?)null : qbEmployee?.ReleasedDate;
                            employee.Active = qbEmployee.Active;
                            employee.Email = qbEmployee.PrimaryEmailAddr?.Address;
                            employee.PrimaryPhone = qbEmployee.PrimaryPhone?.FreeFormNumber;
                            employee.MobilePhone = qbEmployee.Mobile?.FreeFormNumber;
                            employee.AddressLine1 = qbEmployee.PrimaryAddr?.Line1;
                            employee.City = qbEmployee.PrimaryAddr?.City;
                            employee.Country = qbEmployee.PrimaryAddr?.Country;
                            employee.PostalCode = qbEmployee.PrimaryAddr?.PostalCode;
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                        else
                        {
                            var vendorMaster = db.VendorMaster.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                            if (vendorMaster != null)
                            {
                                vendorMaster.Status = (int)StatusEnum.Deleted;
                                db.VendorMaster.Update(vendorMaster);
                            }
                            quickBookWebHookEvent.IsProcessed = true;
                            db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                            db.SaveChanges();
                        }
                    }

                }
                if (quickBookWebHookEvent.Operation == "Delete")
                {
                    var vendorMaster = db.VendorMaster.FirstOrDefault(p => p.QuickBookId == quickBookWebHookEvent.QuickBookId);
                    if (vendorMaster != null)
                    {
                        vendorMaster.Status = (int)StatusEnum.Deleted;
                        db.VendorMaster.Update(vendorMaster);
                    }
                    quickBookWebHookEvent.IsProcessed = true;
                    db.QuickBookWebHookEvents.Update(quickBookWebHookEvent);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository InsertUpdateOrDeleteQuickBookVendorData - {ex}");
                throw;
            }

        }
        #endregion

        #region Sync Quick Book Invoice With Our database
        public ApiResponseModel SyncQuickBookInvoice()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var maxInvoiceId = db.JobTicketInvoiceQB
                       .AsEnumerable()
                       .Where(invoice => int.TryParse(invoice.QuickBookInvoiceId, out _))
                       .Select(invoice => int.Parse(invoice.QuickBookInvoiceId))
                       .DefaultIfEmpty(0)
                       .Max();
                    var quickBookInvoices = _quickBookHelper.GetAllInvoices(servicecontext, maxInvoiceId);
                    if (quickBookInvoices != null)
                    {
                        //var quickBookInvoice = quickBookInvoices.ToList();
                        SaveSyncInvoiceData(quickBookInvoices);
                        //foreach (var item in quickBookInvoice)
                        //{
                        //    SaveSyncInvoiceData(item);
                        //}
                        response.Message = "Quickbook invoices sync successfully.";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookInvoiceWithUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    //var allActiveProduct = _quickBookHelper.GetAllActiveProduct(servicecontext);

                    //var allInvoicePayment = _quickBookHelper.GetAllPayment(servicecontext, 0);
                    var createdDates = db.JobTicketInvoice
                    .Where(p => p.QuickBookInvoiceId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Min()
                        : DateTime.Now; // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);
                        // var maxInvoiceId = db.JobTicketInvoice
                        //.AsEnumerable()
                        //.Where(invoice => int.TryParse(invoice.QuickBookInvoiceId, out _))
                        //.Select(invoice => int.Parse(invoice.QuickBookInvoiceId))
                        //.DefaultIfEmpty(0)
                        //.Min();

                        var quickBookInvoices = _quickBookHelper.GetAllInvoicesBatches(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookInvoices.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (quickBookInvoices.Count == 0)
                            break;
                        //GetAllPayment

                        //var allProductJson = JsonConvert.SerializeObject(quickBookInvoices);

                        //var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                        //string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_Invoice.json");
                        //if (!Directory.Exists(folderPath))
                        //{
                        //    Directory.CreateDirectory(folderPath);
                        //}
                        //System.IO.File.WriteAllText(filePath, allProductJson);
                        if (quickBookInvoices != null)
                        {
                            SaveSyncInvoiceDataUs(quickBookInvoices);
                            response.Message = "Quickbook invoices sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookInvoicePeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDatesPayment = db.ReceivePayment
                        .Where(p => p.QuickInvoicePaymentId != null)
                        .Select(invoice => invoice.CreatedDate)
                        .ToList(); // Bring data into memory

                    var minCreatedDateP = createdDatesPayment.Any()
                        ? createdDatesPayment.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection

                    //var allActiveProduct = _quickBookHelper.GetAllActiveProduct(servicecontext);

                    var allInvoicePayment = _quickBookHelper.GetAllPayments(servicecontext, minCreatedDateP);
                    var createdDates = db.JobTicketInvoice
                    .Where(p => p.QuickBookInvoiceId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookInvoices = _quickBookHelper.GetAllInvoicesPeriodicallyBatches(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookInvoices.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookInvoices.Count == 0)
                            break;

                        if (quickBookInvoices != null)
                        {
                            SaveSyncInvoicePeriodicallyDataUs(quickBookInvoices, allInvoicePayment);
                            response.Message = "Quickbook invoices sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoicePeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookPaymentPeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDatesPayment = db.ReceivePayment
                        .Where(p => p.QuickInvoicePaymentId != null)
                        .Select(invoice => invoice.CreatedDate)
                        .ToList(); // Bring data into memory

                    var minCreatedDateP = createdDatesPayment.Any()
                        ? createdDatesPayment.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookPayments = _quickBookHelper.GetAllPaymentPeriodicallyBatches(servicecontext, minCreatedDateP);
                        minCreatedDateP = quickBookPayments.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookPayments.Count == 0)
                            break;

                        if (quickBookPayments != null)
                        {
                            //SaveSyncInvoicePaymentPeriodicallyDataUs(quickBookPayments);
                            SaveSyncInvoicePaymentDataUs(quickBookPayments);
                            response.Message = "Quickbook payment sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookPaymentPeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookCustomerPeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDatesPayment = db.Customer
                        .Where(p => p.QuickBookId != null)
                        .Select(invoice => invoice.CreatedDate)
                        .ToList(); // Bring data into memory

                    var minCreatedDateP = createdDatesPayment.Any()
                        ? createdDatesPayment.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookCustomer = _quickBookHelper.GetAllCustomerPeriodicallyBatches(servicecontext, minCreatedDateP);
                        minCreatedDateP = quickBookCustomer.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookCustomer.Count == 0)
                            break;

                        if (quickBookCustomer != null)
                        {
                            SaveSyncInvoiceCustomerPeriodicallyDataUs(quickBookCustomer);
                            response.Message = "Quickbook customer sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookCustomerPeriodically - {ex}");
                return null;
            }
            return response;
        }
        public ApiResponseModel SyncQuickBookVendorPeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDatesPayment = db.VendorMaster
                        .Where(p => p.QuickBookId != null)
                        .Select(invoice => invoice.CreatedDate)
                        .ToList(); // Bring data into memory

                    var minCreatedDateP = createdDatesPayment.Any()
                        ? createdDatesPayment.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookGlCodes = _quickBookHelper.GetAllVendorPeriodicallyBatches(servicecontext, minCreatedDateP);
                        minCreatedDateP = quickBookGlCodes.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookGlCodes.Count == 0)
                            break;

                        if (quickBookGlCodes != null)
                        {
                            SaveSyncVendorPeriodicallyDataUs(quickBookGlCodes);
                            response.Message = "Quickbook GlCodes sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookGLCodePeriodically - {ex}");
                return null;
            }
            return response;
        }
        public ApiResponseModel UpdateSyncQuickBookCustomer()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var minCreatedDateP = DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookCustomer = _quickBookHelper.GetAllCustomerPeriodicallyBatches(servicecontext, minCreatedDateP);
                        minCreatedDateP = quickBookCustomer.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookCustomer.Count == 0)
                            break;

                        if (quickBookCustomer != null)
                        {
                            UpdateSyncQuickBookCustomer(quickBookCustomer);
                            response.Message = "Quickbook customer sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookCustomerPeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookItemPeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var createdDates = db.ItemCode
                    .Where(p => p.QuickBookId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookItems = _quickBookHelper.GetAllProductPeriodicallyBatches(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookItems.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookItems.Count == 0)
                            break;
                        if (quickBookItems != null)
                        {
                            SaveBulkProductPeriodicallyDataWithUS(quickBookItems);
                            response.Message = "Quickbook Item sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookItemPeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookSalesTaxPeriodically()
        {
            try
            {
                var result = PullQuickBooksSalesTaxIntoDb();
                return result ?? new ApiResponseModel
                {
                    Code = 500,
                    Message = "Unexpected null result from PullQuickBooksSalesTaxIntoDb"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookSalesTaxPeriodically - {ex}");
                return new ApiResponseModel
                {
                    Code = (int)HttpStatusCode.InternalServerError,
                    Message = "Error while syncing Sales Taxes."
                };
            }
        }

        public ApiResponseModel SyncQuickBookExpensePeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var createdDates = db.Expense
                    .Where(p => p.QuickBookId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookExpense = _quickBookHelper.GetAllExpensePeriodically(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookExpense.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookExpense.Count == 0)
                            break;
                        if (quickBookExpense != null)
                        {
                            SaveBulkExpenseDataWithUs(quickBookExpense);
                            response.Message = "Quickbook Expense sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookExpensePeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookItemClassPeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDatesPayment = db.ItemClass
                        .Where(p => p.QuickBookId != null)
                        .Select(invoice => invoice.CreatedDate)
                        .ToList(); // Bring data into memory

                    var minCreatedDateP = createdDatesPayment.Any()
                        ? createdDatesPayment.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookItemClass = _quickBookHelper.GetAllItemClassPeriodicallyBatches(servicecontext, minCreatedDateP);
                        minCreatedDateP = quickBookItemClass.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookItemClass.Count == 0)
                            break;

                        if (quickBookItemClass != null)
                        {
                            SaveSyncInvoiceItemClassPeriodicallyDataUs(quickBookItemClass);
                            response.Message = "Quickbook item class sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookItemClassPeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookPaymentMethosPeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDatesPayment = db.EquipmentPaymentMethod
                        .Where(p => p.QuickBookId != null)
                        .Select(invoice => invoice.CreatedDate)
                        .ToList(); // Bring data into memory

                    var minCreatedDateP = createdDatesPayment.Any()
                        ? createdDatesPayment.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookPaymentMethods = _quickBookHelper.GetAllPaymentMethodPeriodicallyBatches(servicecontext, minCreatedDateP);
                        minCreatedDateP = quickBookPaymentMethods.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookPaymentMethods.Count == 0)
                            break;

                        if (quickBookPaymentMethods != null)
                        {
                            SaveSyncInvoicePaymentMethodPeriodicallyDataUs(quickBookPaymentMethods);
                            response.Message = "Quickbook Payment Method sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookPaymentMethosPeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookGLCodePeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDatesPayment = db.EquipmentGLCode
                        .Where(p => p.QuickBookId != null)
                        .Select(invoice => invoice.CreatedDate)
                        .ToList(); // Bring data into memory

                    var minCreatedDateP = createdDatesPayment.Any()
                        ? createdDatesPayment.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookGlCodes = _quickBookHelper.GetAllGLCodePeriodicallyBatches(servicecontext, minCreatedDateP);
                        minCreatedDateP = quickBookGlCodes.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookGlCodes.Count == 0)
                            break;

                        if (quickBookGlCodes != null)
                        {
                            SaveSyncInvoiceGLCodePeriodicallyDataUs(quickBookGlCodes);
                            response.Message = "Quickbook GlCodes sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookGLCodePeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookDepartmentPeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDatesPayment = db.BranchLocation
                        .Where(p => p.QuickBookId != null)
                        .Select(invoice => invoice.CreatedDate)
                        .ToList(); // Bring data into memory

                    var minCreatedDateP = createdDatesPayment.Any()
                        ? createdDatesPayment.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookGlCodes = _quickBookHelper.GetAllDepartmentPeriodicallyBatches(servicecontext, minCreatedDateP);
                        minCreatedDateP = quickBookGlCodes.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookGlCodes.Count == 0)
                            break;

                        if (quickBookGlCodes != null)
                        {
                            SaveSyncInvoiceDepartmentPeriodicallyDataUs(quickBookGlCodes);
                            response.Message = "Quickbook departments sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookDepartmentPeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookAttachmentPeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDatesPayment = db.JobTicketInvoiceDocuments
                        .Where(p => p.QuickBookId != null)
                        .Select(invoice => invoice.CreatedDate)
                        .ToList(); // Bring data into memory

                    var minCreatedDateP = createdDatesPayment.Any()
                        ? createdDatesPayment.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookAttachements = _quickBookHelper.GetAllPeriodicallyAttachements(servicecontext, minCreatedDateP.Value);
                        minCreatedDateP = quickBookAttachements.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookAttachements.Count == 0)
                            break;

                        if (quickBookAttachements != null)
                        {
                            SyncInvoiceAttachementsPeriodicallyUs(quickBookAttachements);
                            response.Message = "Quickbook Invoice Attachments sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookAttachmentPeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookExpenseAttachmentPeriodically()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDatesPayment = db.ExpenseReceipts
                        .Where(p => p.QuickBookId != null)
                        .Select(invoice => invoice.CreatedDate)
                        .ToList(); // Bring data into memory

                    var minCreatedDateP = createdDatesPayment.Any()
                        ? createdDatesPayment.Max()
                        : DateTime.Parse("1970-01-01"); // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookAttachements = _quickBookHelper.GetAllPeriodicallyAttachements(servicecontext, minCreatedDateP.Value);
                        minCreatedDateP = quickBookAttachements.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Max();

                        if (quickBookAttachements.Count == 0)
                            break;

                        if (quickBookAttachements != null)
                        {
                            SyncExpenseAttachementsPeriodicallyUs(quickBookAttachements);
                            response.Message = "Quickbook Expense Attachments sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookAttachmentPeriodically - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickPaymentUpdate()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var minCreatedDate = DateTime.Now;
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var payments = _quickBookHelper.GetAllPayments(servicecontext, minCreatedDate);
                        minCreatedDate = payments.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (payments.Count == 0)
                            break;
                        if (payments != null)
                        {
                            UpdateInvoicePaymentData(payments);
                            response.Message = "Quickbook Payment sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookExpenseWithUs - {ex}");
                return null;
            }
            return response;
        }


        public ApiResponseModel SyncQuickBookInvoiceWithUsAll()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }


                    var allInvoicePayment = _quickBookHelper.GetAllPayment(servicecontext, 0);
                    var createdDates = db.JobTicketInvoiceQBSync
                    .Where(p => p.QuickBookInvoiceId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Min()
                        : DateTime.Now; // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);
                        var quickBookInvoices = _quickBookHelper.GetAllInvoicesBatches(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookInvoices.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (quickBookInvoices.Count == 0)
                            break;
                        if (quickBookInvoices != null)
                        {
                            SaveSyncInvoiceDataUsAll(quickBookInvoices, allInvoicePayment);
                            response.Message = "Quickbook invoices sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel UpdateSyncQuickBookInvoiceWithUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var minCreatedDate = DateTime.Now; // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookInvoices = _quickBookHelper.GetAllInvoicesBatches(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookInvoices.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (quickBookInvoices.Count == 0)
                            break;
                        //GetAllPayment

                        //var allProductJson = JsonConvert.SerializeObject(quickBookInvoices);

                        //var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                        //string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_Invoice.json");
                        //if (!Directory.Exists(folderPath))
                        //{
                        //    Directory.CreateDirectory(folderPath);
                        //}
                        //System.IO.File.WriteAllText(filePath, allProductJson);
                        if (quickBookInvoices != null)
                        {
                            UpdateSyncInvoiceDataUs(quickBookInvoices);
                            response.Message = "Quickbook invoices sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository UpdateSyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickInvoiceAttachmentsWithUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    var createdDates = db.JobTicketInvoiceDocuments
                    .Where(p => p.QuickBookId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList();

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Min()
                        : DateTime.Now; // Handle empty collection

                    minCreatedDate = minCreatedDate != null ? minCreatedDate : DateTime.Now;
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);
                        var attachables = _quickBookHelper.GetAllAttachements(servicecontext, minCreatedDate.Value);
                        minCreatedDate = attachables.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (attachables.Count == 0)
                            break;
                        if (attachables != null)
                        {
                            UpdateSyncInvoiceAttachementsUs(attachables);
                            response.Message = "Quickbook invoices attachements sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        private void SaveSyncInvoiceData(List<Intuit.Ipp.Data.Invoice> invoices)
        {
            var invoicesJson = invoices != null
                ? System.Text.Json.JsonSerializer.Serialize(invoices)
                : "null";

            _logger.LogInformation(
                "SaveSyncInvoiceData request parameter: {Invoices}",
                invoicesJson
            );

            // Assuming db is your DbContext
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    int batchSize = 100;
                    int count = 0;
                    var invoiceNo = GenerateInvoiceNo() + 1;
                    foreach (var invoice in invoices)
                    {
                        // Create new invoice
                        var jobTicketInvoice = new JobTicketInvoiceQB
                        {
                            Id = Guid.NewGuid(),
                            InvoiceNo = invoiceNo,
                            QuickBookInvoiceId = invoice.Id,
                            CreatedBy = Guid.NewGuid(), // Set actual creator ID
                            CreatedDate = DateTime.Now
                        };
                        db.JobTicketInvoiceQB.Add(jobTicketInvoice);

                        // Map invoice data to jobTicketInvoice
                        jobTicketInvoice.CustomerId = GetCustomerId(invoice.CustomerRef?.name);
                        jobTicketInvoice.PaymentCycleId = GetTermId(invoice.SalesTermRef?.name);
                        jobTicketInvoice.CustomerEmail = invoice.BillEmail?.Address;
                        jobTicketInvoice.BillingAddress = invoice.BillAddr != null
                            ? string.Join("\r\n", new[] {
                                // Only add CustomerRef?.name if it's not the same as BillAddr.Line1 (trimmed)
                                !string.IsNullOrWhiteSpace(invoice.CustomerRef?.name?.Trim()) && invoice.CustomerRef?.name?.Trim() != invoice.BillAddr?.Line1?.Trim()
                                    ? invoice.CustomerRef?.name?.Trim()
                                    : null,
                                invoice.BillAddr?.Line1?.Trim(),
                                invoice.BillAddr?.Line2?.Trim(),
                                invoice.BillAddr?.Line3?.Trim(),
                                invoice.BillAddr?.Line4?.Trim(),
                                invoice.BillAddr?.City?.Trim(),
                                invoice.BillAddr?.CountrySubDivisionCode?.Trim(),
                                invoice.BillAddr?.Country?.Trim(),
                                invoice.BillAddr?.PostalCode?.Trim()
                            }.Where(value => !string.IsNullOrWhiteSpace(value))) // Filter out null or empty values
                            : "";

                        jobTicketInvoice.OrderedBy = Convert.ToString(invoice.CustomField.Where(p => p.Name.ToUpper() == "ORDERED BY")?.FirstOrDefault()?.AnyIntuitObject);
                        jobTicketInvoice.Lease = Convert.ToString(invoice.CustomField.Where(p => p.Name.ToUpper() == "LEASE")?.FirstOrDefault()?.AnyIntuitObject);
                        jobTicketInvoice.AFE_LOE_PO = Convert.ToString(invoice.CustomField.Where(p => p.Name.ToUpper() == "AFE/LOE/PO")?.FirstOrDefault()?.AnyIntuitObject);
                        jobTicketInvoice.Tags = invoice.Tag != null ? string.Join(",", invoice.Tag.Select(t => Convert.ToString(t))) : string.Empty;
                        jobTicketInvoice.InvoiceDate = invoice.TxnDate; 
                        jobTicketInvoice.DueDate = invoice.DueDate;
                        jobTicketInvoice.Description = invoice.PrivateNote;
                        //jobTicketInvoice.SubTotal = (decimal)invoice.;//TODO
                        jobTicketInvoice.TaxTotal = (decimal)(invoice.TxnTaxDetail?.TotalTax ?? 0);
                        jobTicketInvoice.Total = (decimal)invoice.TotalAmt;
                        jobTicketInvoice.GrandTotal = (decimal)invoice.TotalAmt;
                        jobTicketInvoice.SubTotal = jobTicketInvoice.Total - jobTicketInvoice.TaxTotal;
                        jobTicketInvoice.PrintFileName = "";
                        jobTicketInvoice.IsStandalone = true;
                        jobTicketInvoice.PrintWithTicketFileName = "";


                        // Step 2: Save Invoice Details
                        foreach (var line in invoice.Line)
                        {
                            // Check if the line is of type SalesItemLineDetail
                            if (line.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                                line.AnyIntuitObject is SalesItemLineDetail salesItemLineDetail)
                            {
                                decimal unitPrice = 0;
                                if (salesItemLineDetail.AnyIntuitObject != null)
                                {
                                    // Attempt to extract unit price, assuming it might be within AnyIntuitObject
                                    var unitPriceProperty = salesItemLineDetail.AnyIntuitObject.GetType()
                                        .GetProperty("UnitPrice");

                                    if (unitPriceProperty != null)
                                    {
                                        unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetail.AnyIntuitObject) ?? 0);
                                    }
                                }
                                var invoiceDetail = new JobTicketInvoiceDetailQB
                                {
                                    Id = Guid.NewGuid(),
                                    JobTicketInvoiceId = jobTicketInvoice.Id,
                                    ItemId = GetItemCodeId(salesItemLineDetail.ItemRef?.name), // Adjust based on your actual item ID mapping
                                    ItemName = salesItemLineDetail.ItemRef?.name,
                                    Quantity = Convert.ToDecimal(salesItemLineDetail.Qty),
                                    UnitPrice = Convert.ToDecimal(salesItemLineDetail.AnyIntuitObject),
                                    Total = line.Amount,
                                    Tax = Convert.ToDecimal(salesItemLineDetail.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                                    IsTaxApply = salesItemLineDetail.TaxCodeRef?.Value == "TAX",
                                    SeviceDate = DateTime.MinValue == salesItemLineDetail.ServiceDate ? DateTime.Now : salesItemLineDetail.ServiceDate,
                                    JobClassType = GetJobClassTypeId(salesItemLineDetail.ClassRef?.name),
                                    SKU = line.CustomField != null ? Convert.ToString(line.CustomField.Where(p => p.Name.ToUpper() == "SKU")?.FirstOrDefault()?.AnyIntuitObject) : string.Empty,
                                    UOMName = salesItemLineDetail.UOMRef?.Unit,
                                    UOMId = GetUOMId(salesItemLineDetail.UOMRef?.Unit),
                                };

                                db.JobTicketInvoiceDetailQB.Add(invoiceDetail);
                            }
                        }
                        count++;
                        if (count % batchSize == 0)
                        {
                            db.SaveChanges();
                            count = 0;
                        }
                        // Step 3: Save changes and commit transaction
                        //db.SaveChanges();

                    }
                    if (count > 0) // Save any remaining records
                    {
                        db.SaveChanges();
                    }
                    SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                    seriesNo.CustomerInvoiceNo = invoiceNo;
                    db.Entry(seriesNo).State = EntityState.Modified;
                    transaction.Commit();
                    //if (existingInvoice == null)
                    //{

                    //}
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private void UpdateInvoicePaymentData(List<Intuit.Ipp.Data.Payment> payments)
        {
            var paymentsJson = payments != null
                ? System.Text.Json.JsonSerializer.Serialize(payments)
                : "null";

            _logger.LogInformation(
                "UpdateInvoicePaymentData request parameter: {Payments}",
                paymentsJson
            );

            try
            {
                foreach (var payment in payments)
                {
                    if (payment.Line != null)
                    {
                        foreach (var item in payment.Line)
                        {
                            if (item != null)
                            {
                                if (item.LinkedTxn != null && item.LinkedTxn.Any(p => p.TxnType == Convert.ToString(TxnTypeEnum.Invoice)))
                                {
                                    var reciewvPayment = db.ReceivePayment.Where(p => p.QuickInvoicePaymentId == payment.Id).ToList();
                                    if (reciewvPayment.Any())
                                    {
                                        foreach (var pit in reciewvPayment)
                                        {
                                            //pit.PaymentMethodId = GetPaymentMethodValue(payment.PaymentMethodRef?.Value);
                                            pit.QuickBookPaymentMethodId = payment.PaymentMethodRef?.Value;
                                        }
                                        db.ReceivePayment.UpdateRange(reciewvPayment);
                                    }
                                }
                            }
                        }
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception)
            {
                //transaction.Rollback();
                throw;
            }
        }

        private void SaveSyncInvoiceDataUs(List<Intuit.Ipp.Data.Invoice> invoices)
        {
            var invoicesJson = invoices != null
            ? System.Text.Json.JsonSerializer.Serialize(invoices)
            : "null";

            _logger.LogInformation(
                "SaveSyncInvoiceDataUs request parameter: {Invoices}",
                invoicesJson
            );

            // Assuming db is your DbContext

            try
            {
                var invoiceNo = GenerateInvoiceNo() + 1;

                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();


                foreach (var invoice in invoices)
                {
                    //bool hasActiveItem = false;
                    //foreach (var line in invoice.Line)
                    //{
                    //    if (line.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                    //        line.AnyIntuitObject is SalesItemLineDetail salesItemLineDetail &&
                    //        salesItemLineDetail.ItemRef != null &&
                    //        activeItems.Any(p => p.Id == salesItemLineDetail.ItemRef?.Value))
                    //    {
                    //        hasActiveItem = true;
                    //        break;
                    //    }
                    //}
                    //if (hasActiveItem)
                    //{
                    long? customerId = GetCustomerId(invoice.CustomerRef?.name);
                    Guid? paymentCycleId = (invoice.SalesTermRef != null) ? AddOrGetTermId(invoice.SalesTermRef, customerId.Value) : null;
                    // Create new invoice
                    var jobTicketInvoice = new JobTicketInvoice
                    {
                        Id = Guid.NewGuid(),
                        InvoiceNo = invoiceNo,
                        QuickBookInvoiceId = invoice.Id,
                        CreatedBy = userId,
                        CreatedDate = invoice.MetaData.CreateTime.ToPacificTime(),
                        UpdatedDate = invoice.MetaData.LastUpdatedTime.ToPacificTime()
                    };
                    db.JobTicketInvoice.Add(jobTicketInvoice);

                    // Map invoice data to jobTicketInvoice
                    jobTicketInvoice.CustomerId = customerId.HasValue ? customerId.Value : 0;
                    jobTicketInvoice.PaymentCycleId = paymentCycleId;
                    jobTicketInvoice.CustomerEmail = invoice.BillEmail?.Address;
                    jobTicketInvoice.BillingAddress = invoice.BillAddr != null
                      ? string.Join("\r\n", new[] {
                                // Only add CustomerRef?.name if it's not the same as BillAddr.Line1 (trimmed)
                                !string.IsNullOrWhiteSpace(invoice.CustomerRef?.name?.Trim()) && invoice.CustomerRef?.name?.Trim() != invoice.BillAddr?.Line1?.Trim()
                                    ? invoice.CustomerRef?.name?.Trim()
                                    : null,
                                invoice.BillAddr?.Line1?.Trim(),
                                invoice.BillAddr?.Line2?.Trim(),
                                invoice.BillAddr?.Line3?.Trim(),
                                invoice.BillAddr?.Line4?.Trim(),
                                invoice.BillAddr?.City?.Trim(),
                                invoice.BillAddr?.CountrySubDivisionCode?.Trim(),
                                invoice.BillAddr?.Country?.Trim(),
                                invoice.BillAddr?.PostalCode?.Trim()
                      }.Where(value => !string.IsNullOrWhiteSpace(value))) // Filter out null or empty values
                      : "";

                    jobTicketInvoice.OrderBy = Convert.ToString(invoice.CustomField?.Where(p => p.Name.ToUpper() == "ORDERED BY")?.FirstOrDefault()?.AnyIntuitObject);
                    jobTicketInvoice.Lease = Convert.ToString(invoice.CustomField?.Where(p => p.Name.ToUpper() == "LEASE")?.FirstOrDefault()?.AnyIntuitObject);
                    jobTicketInvoice.AFE = Convert.ToString(invoice.CustomField?.Where(p => p.Name.ToUpper() == "AFE")?.FirstOrDefault()?.AnyIntuitObject);
                    jobTicketInvoice.Tag = invoice.Tag != null ? string.Join(",", invoice.Tag.Select(t => Convert.ToString(t))) : string.Empty;
                    jobTicketInvoice.InvoiceDate = invoice.TxnDate;
                    jobTicketInvoice.DueDate = invoice.DueDate;
                    jobTicketInvoice.Description = invoice.PrivateNote;
                    jobTicketInvoice.CustomerNote = invoice.CustomerMemo?.Value;
                    //jobTicketInvoice.SubTotal = (decimal)invoice.;//TODO
                    jobTicketInvoice.TaxTotal = (decimal)(invoice.TxnTaxDetail?.TotalTax ?? 0);
                    jobTicketInvoice.Total = (decimal)invoice.TotalAmt;
                    jobTicketInvoice.GrandTotal = (decimal)invoice.TotalAmt;
                    jobTicketInvoice.SubTotal = jobTicketInvoice.Total - jobTicketInvoice.TaxTotal;
                    jobTicketInvoice.PrintFileName = "";
                    jobTicketInvoice.PrintWithTicketFileName = "";

                    jobTicketInvoice.DepartmentValue = invoice?.DepartmentRef?.Value;
                    jobTicketInvoice.DepartmentName = invoice?.DepartmentRef?.name;
                    jobTicketInvoice.BillAddrId = invoice?.BillAddr?.Id;
                    jobTicketInvoice.ShipAddrId = invoice?.ShipAddr?.Id;
                    jobTicketInvoice.SalesTermValue = invoice?.SalesTermRef?.Value;
                    jobTicketInvoice.SalesTermName = invoice?.SalesTermRef?.name;

                    var taxdetail = invoice.TxnTaxDetail?.TaxLine?[0]?.AnyIntuitObject as TaxLineDetail;

                    jobTicketInvoice.SalesTaxId = GetSalesTaxId(taxdetail?.TaxRateRef?.Value);
                    jobTicketInvoice.TaxRateRefValue = taxdetail?.TaxRateRef?.Value;
                    jobTicketInvoice.TaxRateRefAmount = invoice.TxnTaxDetail?.TaxLine?[0]?.Amount;
                    jobTicketInvoice.TaxRateRefPercent = taxdetail?.TaxPercent;


                    //jobTicketInvoice.IsStandalone = true; TODO : Need To discuss
                    jobTicketInvoice.InvoiceFileType = (int)InvoiceFileTypeEnum.FieldTicketSummary;
                    jobTicketInvoice.DepertmentId = GetDepartmentId(invoice.DepartmentRef != null ? invoice.DepartmentRef?.name : "");
                    jobTicketInvoice.QuickBookInvoiceId = invoice.Id;
                    jobTicketInvoice.SyncToken = invoice.SyncToken;
                    jobTicketInvoice.IsQuickBookInvoice = true;
                    jobTicketInvoice.DocNumber = invoice.DocNumber;
                    jobTicketInvoice.Balance = invoice.Balance;
                    jobTicketInvoice.IsStandalone = true;
                    jobTicketInvoice.OrderByLableText = "ORDERED BY";
                    jobTicketInvoice.LeaseLableText = "LEASE";
                    jobTicketInvoice.AFELableText = "AFE/LOE/PO";

                    //Step 2: Save Invoice Details
                    foreach (var line in invoice.Line)
                    {
                        // Check if the line is of type SalesItemLineDetail
                        if (line.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                            line.AnyIntuitObject is SalesItemLineDetail salesItemLineDetail)
                        {
                            //if (salesItemLineDetail.ItemRef != null && activeItems.Any(p => p.Id == salesItemLineDetail.ItemRef?.Value))
                            //{
                            decimal unitPrice = 0;
                            if (salesItemLineDetail.AnyIntuitObject != null)
                            {
                                // Attempt to extract unit price, assuming it might be within AnyIntuitObject
                                var unitPriceProperty = salesItemLineDetail.AnyIntuitObject.GetType()
                                    .GetProperty("UnitPrice");

                                if (unitPriceProperty != null)
                                {
                                    unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetail.AnyIntuitObject) ?? 0);
                                }
                            }


                            var invoiceDetail = new JobTicketInvoiceDetail
                            {
                                Id = Guid.NewGuid(),
                                JobTicketInvoiceId = jobTicketInvoice.Id,
                                ItemId = salesItemLineDetail.ItemRef != null ? GetItemCodeIdByName(salesItemLineDetail.ItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                                ItemName = salesItemLineDetail.ItemRef?.name,
                                ItemDescription = line.Description,
                                Quantity = Convert.ToDecimal(salesItemLineDetail.Qty),
                                UnitPrice = Convert.ToDecimal(salesItemLineDetail.AnyIntuitObject),
                                Total = line.Amount,
                                Tax = Convert.ToDecimal(salesItemLineDetail.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                                IsTaxApply = salesItemLineDetail.TaxCodeRef?.Value == "TAX",
                                SeviceDate = DateTime.MinValue == salesItemLineDetail.ServiceDate ? DateTime.Now : salesItemLineDetail.ServiceDate,
                                JobClassTypeId = salesItemLineDetail.ClassRef != null ? GetJobClassTypeId(salesItemLineDetail.ClassRef?.name) : 0,
                                JobClassType = salesItemLineDetail.ClassRef?.name,
                                SKU = line.CustomField != null ? Convert.ToString(line.CustomField.Where(p => p.Name.ToUpper() == "SKU")?.FirstOrDefault()?.AnyIntuitObject) : string.Empty,
                                UOMName = salesItemLineDetail.UOMRef?.Unit,
                                UOMId = salesItemLineDetail.UOMRef?.Unit != null ? GetUOMId(salesItemLineDetail.UOMRef?.Unit) : Guid.Empty,
                                TaxCodeRef = salesItemLineDetail.TaxCodeRef?.Value,
                                TaxCodeRefName = salesItemLineDetail.TaxCodeRef?.name,
                                ItemAccountValue = salesItemLineDetail.ItemAccountRef?.Value,
                                ItemAccountName = salesItemLineDetail.ItemAccountRef?.name,
                            };

                            db.JobTicketInvoiceDetail.Add(invoiceDetail);
                            //}
                        }
                        else if (line.DetailType == LineDetailTypeEnum.GroupLineDetail &&
                            line.AnyIntuitObject is GroupLineDetail groupLineDetail)
                        {
                            Guid invoiceDetailId = Guid.NewGuid();
                            var invoiceDetail = new JobTicketInvoiceDetail
                            {
                                Id = invoiceDetailId,
                                LineNum = Convert.ToInt64(line.LineNum),
                                JobTicketInvoiceId = jobTicketInvoice.Id,
                                ItemId = groupLineDetail.GroupItemRef != null ? GetItemCodeIdByName(groupLineDetail.GroupItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                                ItemName = groupLineDetail.GroupItemRef?.name,
                                ItemDescription = line.Description,
                                Quantity = Convert.ToDecimal(groupLineDetail.Quantity),
                                UnitPrice = line.Amount > 0 ? line.Amount / Convert.ToDecimal(groupLineDetail.Quantity) : 0,
                                Total = line.Amount,
                                SeviceDate = DateTime.MinValue == groupLineDetail.ServiceDate ? DateTime.Now : groupLineDetail.ServiceDate,
                                UOMName = groupLineDetail.UOMRef?.Unit,
                                UOMId = groupLineDetail.UOMRef?.Unit != null ? GetUOMId(groupLineDetail.UOMRef?.Unit) : Guid.Empty,
                                DetailType = (int)LineDetailTypeEnum.GroupLineDetail
                            };
                            db.JobTicketInvoiceDetail.Add(invoiceDetail);
                            foreach (var item in groupLineDetail.Line)
                            {
                                if (item.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                                        item.AnyIntuitObject is SalesItemLineDetail salesItemLineDetailInner)
                                {
                                    decimal unitPrice = 0;
                                    if (salesItemLineDetailInner.AnyIntuitObject != null)
                                    {
                                        var unitPriceProperty = salesItemLineDetailInner.AnyIntuitObject.GetType()
                                            .GetProperty("UnitPrice");

                                        if (unitPriceProperty != null)
                                        {
                                            unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetailInner.AnyIntuitObject) ?? 0);
                                        }
                                    }


                                    var invoiceBundleDetail = new JobTicketInvoiceDetail
                                    {
                                        Id = Guid.NewGuid(),
                                        LineNum = Convert.ToInt64(item.LineNum),
                                        JobTicketInvoiceId = jobTicketInvoice.Id,
                                        ItemId = salesItemLineDetailInner.ItemRef != null ? GetItemCodeIdByName(salesItemLineDetailInner.ItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                                        ItemName = salesItemLineDetailInner.ItemRef?.name,
                                        ItemDescription = line.Description,
                                        Quantity = Convert.ToDecimal(salesItemLineDetailInner.Qty),
                                        UnitPrice = Convert.ToDecimal(salesItemLineDetailInner.AnyIntuitObject),
                                        Total = line.Amount,
                                        Tax = Convert.ToDecimal(salesItemLineDetailInner.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                                        IsTaxApply = salesItemLineDetailInner.TaxCodeRef?.Value == "TAX",
                                        SeviceDate = DateTime.MinValue == salesItemLineDetailInner.ServiceDate ? (DateTime?)null : salesItemLineDetailInner.ServiceDate,
                                        JobClassTypeId = salesItemLineDetailInner.ClassRef != null ? GetJobClassTypeId(salesItemLineDetailInner.ClassRef?.name) : 0,
                                        JobClassType = salesItemLineDetailInner.ClassRef?.name,
                                        SKU = line.CustomField != null ? Convert.ToString(line.CustomField.Where(p => p.Name.ToUpper() == "SKU")?.FirstOrDefault()?.AnyIntuitObject) : string.Empty,
                                        UOMName = salesItemLineDetailInner.UOMRef?.Unit,
                                        UOMId = salesItemLineDetailInner.UOMRef?.Unit != null ? GetUOMId(salesItemLineDetailInner.UOMRef?.Unit) : Guid.Empty,
                                        TaxCodeRef = salesItemLineDetailInner.TaxCodeRef?.Value,
                                        TaxCodeRefName = salesItemLineDetailInner.TaxCodeRef?.name,
                                        ItemAccountValue = salesItemLineDetailInner.ItemAccountRef?.Value,
                                        ItemAccountName = salesItemLineDetailInner.ItemAccountRef?.name,
                                        DetailType = (int)LineDetailTypeEnum.SalesItemLineDetail,
                                        ParentItemId = invoiceDetailId
                                    };

                                    db.JobTicketInvoiceDetail.Add(invoiceBundleDetail);
                                }
                            }
                        }
                    }

                    //foreach (var payment in payments)
                    //{
                    //    var invoiceTxn = payment.Line?
                    //       .SelectMany(line => line.LinkedTxn)
                    //       .FirstOrDefault(txn => txn.TxnType == "Invoice");

                    //    if (invoiceTxn == null)
                    //    {
                    //        continue;
                    //    }
                    //    var txnId = payment.Line?.FirstOrDefault()?.LinkedTxn?.FirstOrDefault()?.TxnId != null
                    //            ? payment.Line.First().LinkedTxn.First().TxnId
                    //            : string.Empty;

                    //    var jtInvoiceId = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == txnId)?.Id;
                    //    var receivePayment = new ReceivePayment
                    //    {
                    //        ReceivePaymentId = Guid.NewGuid(),
                    //        InvoiceId = jtInvoiceId,
                    //        CustomerId = GetCustomerIdByRef(payment.CustomerRef.Value),
                    //        PaymentDate = payment.TxnDate,
                    //        Amount = payment.TotalAmt,
                    //        AFENumberOrRefNo = payment.PaymentRefNum,
                    //        ConfirmationNo = payment.PaymentRefNum,
                    //        PaymentMethodId = GetPaymentMethodValue(payment.PaymentMethodRef?.Value),
                    //        DepositAccountId = GetGlCodeByName(payment.DepositToAccountRef?.Value),
                    //        QuickInvoicePaymentId = payment.Id,
                    //        Note = payment.PrivateNote,
                    //        SyncToken = payment.SyncToken,
                    //        QuickBookPaymentMethodId = payment.PaymentMethodRef?.Value,
                    //        DepositAccountRef = payment.DepositToAccountRef?.Value,
                    //        CreatedBy = userId,
                    //        CreatedDate = payment.MetaData.CreateTime.ToPacificTime(),
                    //        UpdatedDate = payment.MetaData.LastUpdatedTime.ToPacificTime()
                    //    };

                    //    db.ReceivePayment.Add(receivePayment);

                    //    foreach (var line in payment.Line)
                    //    {
                    //        decimal openAmount = 0;
                    //        var balance = line.LineEx?.Any
                    //                            .FirstOrDefault(any => any.Name == "txnOpenBalance")
                    //                            ?.Value;
                    //        var lineEx = line.LineEx;
                    //        if (lineEx != null)
                    //        {
                    //            var anyArray = lineEx.Any;
                    //            if (anyArray != null)
                    //            {
                    //                foreach (var any in anyArray)
                    //                {
                    //                    if (any.InnerText.StartsWith("txnOpenBalance"))
                    //                    {
                    //                        balance = any.InnerText.Replace("txnOpenBalance", "");
                    //                    }
                    //                }
                    //            }
                    //        }
                    //        if (decimal.TryParse(balance, out decimal openBalance))
                    //        {
                    //            openAmount = openBalance;
                    //        }

                    //        txnId = line?.LinkedTxn?.FirstOrDefault()?.TxnId != null
                    //           ? line?.LinkedTxn.FirstOrDefault()?.TxnId
                    //           : string.Empty;

                    //        jtInvoiceId = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == txnId)?.Id;
                    //        if (jtInvoiceId != null)
                    //        {
                    //            foreach (var linkedTxn in line.LinkedTxn)
                    //            {
                    //                var detail = new ReceivePaymentDetail
                    //                {
                    //                    ReceivePaymentId = receivePayment.ReceivePaymentId,
                    //                    InvoiceId = jtInvoiceId,
                    //                    OpenAmount = openAmount,
                    //                    AmountPaid = line.Amount
                    //                };

                    //                db.ReceivePaymentDetail.Add(detail);
                    //            }
                    //        }
                    //    }
                    //}

                    //var attachables = _quickBookHelper.GetAllInvoiceAttchmenById(servicecontext, quickBookWebHookEvent.QuickBookId);
                    //if (attachables != null && attachables.Any())
                    //{
                    //    foreach (var attachable in attachables)
                    //    {
                    //        var attachmentBase64 = DownloadAttachmentAsBase64(attachable.TempDownloadUri);
                    //        if (!string.IsNullOrEmpty(attachmentBase64))
                    //        {
                    //            string name = Guid.NewGuid().ToString();
                    //            string savedImageName = doc.SaveImage(attachmentBase64, ImageTypeEnum.JobTicketInvoiceDocument, name, _hostingEnvironment, ImageSendType.Base64);

                    //            var document = new JobTicketInvoiceDocuments
                    //            {
                    //                InvoiceId = jobTicketInvoice.Id,
                    //                FileName = savedImageName,
                    //                OriginalFileName = attachable.FileName,
                    //                QuickBookId = attachable.Id,
                    //                SyncToken = attachable.SyncToken,
                    //                CreatedDate = attachable.MetaData.CreateTime.ToPacificTime()
                    //            };

                    //            db.JobTicketInvoiceDocuments.Add(document);
                    //        }
                    //    }
                    //}
                    //}
                }
                db.SaveChanges();
                SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                seriesNo.CustomerInvoiceNo = invoiceNo;
                db.Entry(seriesNo).State = EntityState.Modified;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SaveSyncInvoicePeriodicallyDataUs(List<Intuit.Ipp.Data.Invoice> invoices, List<Intuit.Ipp.Data.Payment> payments)
        {
            var invoicesJson = invoices != null
               ? System.Text.Json.JsonSerializer.Serialize(invoices)
               : "null";

            var paymentsJson = payments != null
                ? System.Text.Json.JsonSerializer.Serialize(payments)
                : "null";

            _logger.LogInformation(
                "SaveSyncInvoicePeriodicallyDataUs request parameters: Invoices={Invoices}, Payments={Payments}",
                invoicesJson,
                paymentsJson
            );

            try
            {
                var invoiceNo = GenerateInvoiceNo();

                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();


                foreach (var invoice in invoices)
                {
                    var existInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == invoice.Id);
                    if (existInvoice == null)
                    {
                        long? customerId = GetCustomerId(invoice.CustomerRef?.name);
                        Guid? paymentCycleId = (invoice.SalesTermRef != null) ? AddOrGetTermId(invoice.SalesTermRef, customerId.Value) : null;
                        // Create new invoice
                        var jobTicketInvoice = new JobTicketInvoice
                        {
                            Id = Guid.NewGuid(),
                            InvoiceNo = invoiceNo,
                            QuickBookInvoiceId = invoice.Id,
                            CreatedBy = userId,
                            CreatedDate = invoice.MetaData.CreateTime.ToPacificTime(),
                            UpdatedDate = invoice.MetaData.LastUpdatedTime.ToPacificTime()
                        };
                        db.JobTicketInvoice.Add(jobTicketInvoice);

                        // Map invoice data to jobTicketInvoice
                        jobTicketInvoice.CustomerId = customerId.HasValue ? customerId.Value : 0;
                        jobTicketInvoice.PaymentCycleId = paymentCycleId;
                        jobTicketInvoice.CustomerEmail = invoice.BillEmail?.Address;
                        jobTicketInvoice.BillingAddress = invoice.BillAddr != null
                            ? string.Join("\r\n", new[] {
                                // Only add CustomerRef?.name if it's not the same as BillAddr.Line1 (trimmed)
                                !string.IsNullOrWhiteSpace(invoice.CustomerRef?.name?.Trim()) && invoice.CustomerRef?.name?.Trim() != invoice.BillAddr?.Line1?.Trim()
                                    ? invoice.CustomerRef?.name?.Trim()
                                    : null,
                                invoice.BillAddr?.Line1?.Trim(),
                                invoice.BillAddr?.Line2?.Trim(),
                                invoice.BillAddr?.Line3?.Trim(),
                                invoice.BillAddr?.Line4?.Trim(),
                                invoice.BillAddr?.City?.Trim(),
                                invoice.BillAddr?.CountrySubDivisionCode?.Trim(),
                                invoice.BillAddr?.Country?.Trim(),
                                invoice.BillAddr?.PostalCode?.Trim()
                            }.Where(value => !string.IsNullOrWhiteSpace(value))) // Filter out null or empty values
                            : "";
                        jobTicketInvoice.DepartmentValue = invoice?.DepartmentRef?.Value;
                        jobTicketInvoice.DepartmentName = invoice?.DepartmentRef?.name;
                        jobTicketInvoice.BillAddrId = invoice?.BillAddr?.Id;
                        jobTicketInvoice.ShipAddrId = invoice?.ShipAddr?.Id;
                        jobTicketInvoice.SalesTermValue = invoice?.SalesTermRef?.Value;
                        jobTicketInvoice.SalesTermName = invoice?.SalesTermRef?.name;

                        var taxdetail = invoice.TxnTaxDetail?.TaxLine?[0]?.AnyIntuitObject as TaxLineDetail;

                        jobTicketInvoice.SalesTaxId = GetSalesTaxId(taxdetail?.TaxRateRef?.Value);
                        jobTicketInvoice.TaxRateRefValue = taxdetail?.TaxRateRef?.Value;
                        jobTicketInvoice.TaxRateRefAmount = invoice.TxnTaxDetail?.TaxLine?[0]?.Amount;
                        jobTicketInvoice.TaxRateRefPercent = taxdetail?.TaxPercent;
                        jobTicketInvoice.CurrencyRefValue = invoice.CurrencyRef?.Value;
                        jobTicketInvoice.CurrencyRefName = invoice.CurrencyRef?.name;
                        jobTicketInvoice.OrderBy = Convert.ToString(invoice.CustomField?.Where(p => p.Name.ToUpper() == "ORDERED BY")?.FirstOrDefault()?.AnyIntuitObject);
                        jobTicketInvoice.Lease = Convert.ToString(invoice.CustomField?.Where(p => p.Name.ToUpper() == "LEASE")?.FirstOrDefault()?.AnyIntuitObject);
                        jobTicketInvoice.AFE = Convert.ToString(invoice.CustomField?.Where(p => p.Name.ToUpper() == "AFE")?.FirstOrDefault()?.AnyIntuitObject);
                        jobTicketInvoice.Tag = invoice.Tag != null ? string.Join(",", invoice.Tag.Select(t => Convert.ToString(t))) : string.Empty;
                        jobTicketInvoice.InvoiceDate = invoice.TxnDate;
                        jobTicketInvoice.DueDate = invoice.DueDate;
                        jobTicketInvoice.Description = invoice.PrivateNote;
                        jobTicketInvoice.CustomerNote = invoice.CustomerMemo?.Value;
                        //jobTicketInvoice.SubTotal = (decimal)invoice.;//TODO
                        //jobTicketInvoice.SubTotal = jobTicketInvoice.Total - jobTicketInvoice.TaxTotal;
                        jobTicketInvoice.GrandTotal = (decimal)invoice.TotalAmt;
                        jobTicketInvoice.PrintFileName = "";
                        jobTicketInvoice.PrintWithTicketFileName = "";

                        //jobTicketInvoice.IsStandalone = true; TODO : Need To discuss
                        jobTicketInvoice.InvoiceFileType = (int)InvoiceFileTypeEnum.FieldTicketSummary;
                        jobTicketInvoice.DepertmentId = GetDepartmentIdByQbId(invoice.DepartmentRef != null ? invoice.DepartmentRef?.Value : "");
                        jobTicketInvoice.QuickBookInvoiceId = invoice.Id;
                        jobTicketInvoice.SyncToken = invoice.SyncToken;
                        jobTicketInvoice.IsQuickBookInvoice = true;
                        jobTicketInvoice.DocNumber = invoice.DocNumber;
                        jobTicketInvoice.Balance = invoice.Balance;
                        jobTicketInvoice.IsStandalone = true;
                        jobTicketInvoice.OrderByLableText = "ORDERED BY";
                        jobTicketInvoice.LeaseLableText = "LEASE";
                        jobTicketInvoice.AFELableText = "AFE/LOE/PO";

                        //Step 2: Save Invoice Details
                        foreach (var line in invoice.Line)
                        {
                            // Check if the line is of type SalesItemLineDetail
                            if (line.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                                line.AnyIntuitObject is SalesItemLineDetail salesItemLineDetail)
                            {
                                //if (salesItemLineDetail.ItemRef != null && activeItems.Any(p => p.Id == salesItemLineDetail.ItemRef?.Value))
                                //{
                                decimal unitPrice = 0;
                                if (salesItemLineDetail.AnyIntuitObject != null)
                                {
                                    // Attempt to extract unit price, assuming it might be within AnyIntuitObject
                                    var unitPriceProperty = salesItemLineDetail.AnyIntuitObject.GetType()
                                        .GetProperty("UnitPrice");

                                    if (unitPriceProperty != null)
                                    {
                                        unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetail.AnyIntuitObject) ?? 0);
                                    }
                                }
                                var invoiceDetail = new JobTicketInvoiceDetail
                                {
                                    Id = Guid.NewGuid(),
                                    JobTicketInvoiceId = jobTicketInvoice.Id,
                                    ItemId = salesItemLineDetail.ItemRef != null ? GetItemCodeIdByName(salesItemLineDetail.ItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                                    ItemName = salesItemLineDetail.ItemRef?.name,
                                    ItemDescription = line.Description,
                                    Quantity = Convert.ToDecimal(salesItemLineDetail.Qty),
                                    UnitPrice = Convert.ToDecimal(salesItemLineDetail.AnyIntuitObject),
                                    Total = line.Amount,
                                    Tax = Convert.ToDecimal(salesItemLineDetail.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                                    IsTaxApply = salesItemLineDetail.TaxCodeRef?.Value == "TAX",
                                    SeviceDate = DateTime.MinValue == salesItemLineDetail.ServiceDate ? DateTime.Now : salesItemLineDetail.ServiceDate,
                                    JobClassTypeId = salesItemLineDetail.ClassRef != null ? GetJobClassTypeId(salesItemLineDetail.ClassRef?.name) : 0,
                                    JobClassType = salesItemLineDetail.ClassRef?.name,
                                    SKU = line.CustomField != null ? Convert.ToString(line.CustomField.Where(p => p.Name.ToUpper() == "SKU")?.FirstOrDefault()?.AnyIntuitObject) : string.Empty,
                                    UOMName = salesItemLineDetail.UOMRef?.Unit,
                                    UOMId = salesItemLineDetail.UOMRef?.Unit != null ? GetUOMId(salesItemLineDetail.UOMRef?.Unit) : Guid.Empty,
                                    TaxCodeRef = salesItemLineDetail.TaxCodeRef?.Value,
                                    TaxCodeRefName = salesItemLineDetail.TaxCodeRef?.name,
                                    ItemAccountValue = salesItemLineDetail.ItemAccountRef?.Value,
                                    ItemAccountName = salesItemLineDetail.ItemAccountRef?.name,
                                    LineNum = Convert.ToInt64(line.LineNum)
                                };

                                db.JobTicketInvoiceDetail.Add(invoiceDetail);
                                //}
                            }
                            else if (line.DetailType == LineDetailTypeEnum.DiscountLineDetail &&
                                line.AnyIntuitObject is DiscountLineDetail discountLineDetail)
                            {
                                jobTicketInvoice.Discount = line.Amount;
                                jobTicketInvoice.DiscountType = discountLineDetail.PercentBased ? (int)DiscountType.DiscountPercentage : (int)DiscountType.DiscountValue;

                            }
                            else if (line.DetailType == LineDetailTypeEnum.SubTotalLineDetail &&
                               line.AnyIntuitObject is SubTotalLineDetail subTotalLineDetail)
                            {
                                jobTicketInvoice.SubTotal = line.Amount;

                            }
                        }

                        jobTicketInvoice.TaxTotal = (decimal)(invoice.TxnTaxDetail?.TotalTax ?? 0);
                        jobTicketInvoice.Total = jobTicketInvoice.SubTotal + jobTicketInvoice.TaxTotal;

                        foreach (var payment in payments)
                        {
                            if (payment.Line != null)
                            {
                                foreach (var item in payment.Line)
                                {
                                    if (item != null)
                                    {
                                        if (item.LinkedTxn != null && item.LinkedTxn.Any(p => p.TxnId == invoice.Id && p.TxnType == Convert.ToString(TxnTypeEnum.Invoice)))
                                        {
                                            var txnReferenceNumber = item.LineEx?.Any
                                             .FirstOrDefault(any => any.Name == "txnReferenceNumber")
                                             ?.Value;

                                            var lineEx = item.LineEx;
                                            if (lineEx != null)
                                            {
                                                var anyArray = lineEx.Any;
                                                if (anyArray != null)
                                                {
                                                    foreach (var any in anyArray)
                                                    {
                                                        if (any.InnerText.StartsWith("txnReferenceNumber"))
                                                        {
                                                            txnReferenceNumber = any.InnerText.Replace("txnReferenceNumber", "");
                                                        }
                                                    }
                                                }
                                            }

                                            ReceivePayment receivePayment = new ReceivePayment
                                            {
                                                ReceivePaymentId = Guid.NewGuid(),
                                                CreatedBy = userId,
                                                CreatedDate = payment.MetaData.CreateTime.ToPacificTime(),
                                                CustomerId = GetCustomerId(payment.CustomerRef?.name),
                                                AFENumberOrRefNo = txnReferenceNumber,
                                                ConfirmationNo = payment.PaymentRefNum,
                                                PaymentDate = payment.TxnDate,
                                                DueDate = invoice.DueDate,
                                                PaymentMethodId = GetPaymentMethodId(payment.PaymentMethodRef?.name),
                                                InvoiceId = jobTicketInvoice.Id,
                                                Amount = item.Amount,
                                                QuickInvoicePaymentId = payment.Id,
                                                SyncToken = payment.SyncToken,
                                            };
                                            db.ReceivePayment.Add(receivePayment);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    db.SaveChanges();
                    SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                    seriesNo.CustomerInvoiceNo = invoiceNo;
                    db.Entry(seriesNo).State = EntityState.Modified;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SaveSyncInvoicePaymentPeriodicallyDataUs(List<Intuit.Ipp.Data.Payment> payments)
        {
            var paymentsJson = payments != null
                ? System.Text.Json.JsonSerializer.Serialize(payments)
                : "null";

            _logger.LogInformation(
                "SaveSyncInvoicePaymentPeriodicallyDataUs request parameter: {Payments}",
                paymentsJson
            );
            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();
                foreach (var payment in payments)
                {
                    //payment.PaymentRefNum
                    if (payment.Line != null)
                    {
                        foreach (var item in payment.Line)
                        {
                            if (item != null)
                            {
                                if (item.LinkedTxn != null && item.LinkedTxn.Any(p => p.TxnType == Convert.ToString(TxnTypeEnum.Invoice)))
                                {
                                    var txnId = item.LinkedTxn.FirstOrDefault()?.TxnId; // Extract `TxnId` first
                                    if (txnId != null)
                                    {
                                        var invoice = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == txnId);
                                        if (invoice != null)
                                        {
                                            var txnReferenceNumber = item.LineEx?.Any
                                            .FirstOrDefault(any => any.Name == "txnReferenceNumber")
                                            ?.Value;
                                            var lineEx = item.LineEx;
                                            if (lineEx != null)
                                            {
                                                var anyArray = lineEx.Any;
                                                if (anyArray != null)
                                                {
                                                    foreach (var any in anyArray)
                                                    {
                                                        if (any.InnerText.StartsWith("txnReferenceNumber"))
                                                        {
                                                            txnReferenceNumber = any.InnerText.Replace("txnReferenceNumber", "");
                                                        }
                                                    }
                                                }
                                            }
                                            ReceivePayment receivePayment = new ReceivePayment
                                            {
                                                ReceivePaymentId = Guid.NewGuid(),
                                                CreatedBy = userId,
                                                CreatedDate = payment.MetaData.CreateTime.ToPacificTime(),
                                                UpdatedDate = payment.MetaData.LastUpdatedTime.ToPacificTime(),
                                                CustomerId = GetCustomerId(payment.CustomerRef?.name),
                                                AFENumberOrRefNo = txnReferenceNumber,
                                                ConfirmationNo = payment.PaymentRefNum,
                                                PaymentDate = payment.TxnDate,
                                                DueDate = invoice.DueDate,
                                                PaymentMethodId = GetPaymentMethodValue(payment.PaymentMethodRef?.Value),
                                                QuickBookPaymentMethodId = payment.PaymentMethodRef?.Value,
                                                InvoiceId = invoice.Id,
                                                Amount = item.Amount,
                                                QuickInvoicePaymentId = payment.Id,
                                                SyncToken = payment.SyncToken,
                                            };
                                            db.ReceivePayment.Add(receivePayment);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SaveSyncInvoicePaymentDataUs(List<Intuit.Ipp.Data.Payment> payments)
        {
            var paymentsJson = payments != null
                ? System.Text.Json.JsonSerializer.Serialize(payments)
                : "null";

            _logger.LogInformation(
                "SaveSyncInvoicePaymentDataUs request parameter: {Payments}",
                paymentsJson
            );

            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();
                foreach (var payment in payments)
                {
                    var invoiceTxn = payment.Line?
                       .SelectMany(line => line.LinkedTxn)
                       .FirstOrDefault(txn => txn.TxnType == "Invoice");

                    if (invoiceTxn == null)
                    {
                        continue;
                    }
                    var txnId = payment.Line?.FirstOrDefault()?.LinkedTxn?.FirstOrDefault()?.TxnId != null
                            ? payment.Line.First().LinkedTxn.First().TxnId
                            : string.Empty;

                    var jtInvoiceId = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == txnId)?.Id;
                    var receivePayment = new ReceivePayment
                    {
                        ReceivePaymentId = Guid.NewGuid(),
                        InvoiceId = jtInvoiceId,
                        CustomerId = GetCustomerIdByRef(payment.CustomerRef.Value),
                        PaymentDate = payment.TxnDate,
                        Amount = payment.TotalAmt,
                        AFENumberOrRefNo = payment.PaymentRefNum,
                        ConfirmationNo = payment.PaymentRefNum,
                        PaymentMethodId = GetPaymentMethodValue(payment.PaymentMethodRef?.Value),
                        DepositAccountId = GetGlCodeByName(payment.DepositToAccountRef?.Value),
                        QuickInvoicePaymentId = payment.Id,
                        Note = payment.PrivateNote,
                        SyncToken = payment.SyncToken,
                        QuickBookPaymentMethodId = payment.PaymentMethodRef?.Value,
                        DepositAccountRef = payment.DepositToAccountRef?.Value,
                        CreatedBy = userId,
                        CreatedDate = payment.MetaData.CreateTime.ToPacificTime(),
                        UpdatedDate = payment.MetaData.LastUpdatedTime.ToPacificTime()
                    };

                    db.ReceivePayment.Add(receivePayment);

                    foreach (var line in payment.Line)
                    {
                        decimal openAmount = 0;
                        var balance = line.LineEx?.Any
                                            .FirstOrDefault(any => any.Name == "txnOpenBalance")
                                            ?.Value;
                        var lineEx = line.LineEx;
                        if (lineEx != null)
                        {
                            var anyArray = lineEx.Any;
                            if (anyArray != null)
                            {
                                foreach (var any in anyArray)
                                {
                                    if (any.InnerText.StartsWith("txnOpenBalance"))
                                    {
                                        balance = any.InnerText.Replace("txnOpenBalance", "");
                                    }
                                }
                            }
                        }
                        if (decimal.TryParse(balance, out decimal openBalance))
                        {
                            openAmount = openBalance;
                        }

                        txnId = line?.LinkedTxn?.FirstOrDefault()?.TxnId != null
                           ? line?.LinkedTxn.FirstOrDefault()?.TxnId
                           : string.Empty;

                        jtInvoiceId = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == txnId)?.Id;
                        if (jtInvoiceId != null)
                        {
                            foreach (var linkedTxn in line.LinkedTxn)
                            {
                                var detail = new ReceivePaymentDetail
                                {
                                    ReceivePaymentId = receivePayment.ReceivePaymentId,
                                    InvoiceId = jtInvoiceId,
                                    OpenAmount = openAmount,
                                    AmountPaid = line.Amount
                                };

                                db.ReceivePaymentDetail.Add(detail);
                            }
                        }
                    }
                }

                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SaveSyncInvoiceCustomerPeriodicallyDataUs(List<Intuit.Ipp.Data.Customer> customers)
        {
            var customersJson = customers != null
                ? System.Text.Json.JsonSerializer.Serialize(customers)
                : "null";

            _logger.LogInformation(
                "SaveSyncInvoiceCustomerPeriodicallyDataUs request parameter: {Customers}",
                customersJson
            );

            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();

                foreach (var customer in customers)
                {
                    var existCus = db.Customer.FirstOrDefault(p => p.QuickBookId == customer.Id);
                    if (existCus == null)
                    {
                        existCus = db.Customer.FirstOrDefault(p => p.CustomerName == customer.FullyQualifiedName);
                        if (existCus == null)
                        {
                            var customertb = new Common.DBModels.Customer
                            {
                                CustomerName = customer.FullyQualifiedName,
                                Phone = customer.Mobile?.FreeFormNumber,
                                Email = customer.PrimaryEmailAddr?.Address,
                                FaxNumber = customer.Fax?.FreeFormNumber,
                                Description = customer.Notes,
                                Address = customer.BillAddr != null ? $"{customer.BillAddr.Line1} {customer.BillAddr.Line2} {customer.BillAddr.Line3} {customer.BillAddr.Line4}" : "",
                                ZipCode = customer.BillAddr?.PostalCode,
                                Status = (int)StatusEnum.Active,
                                InvoiceFileTypeId = 1,
                                QuickBookId = customer.Id,
                                ISExceptional = false,
                                CreatedDate = customer.MetaData.CreateTime.ToPacificTime(),
                                UpdatedDate = customer.MetaData.LastUpdatedTime.ToPacificTime(),
                                CreatedBy = userId,
                            };
                            db.Customer.Add(customertb);
                        }
                        else
                        {
                            existCus.QuickBookId = customer.Id;
                            existCus.CreatedDate = customer.MetaData.CreateTime.ToPacificTime();
                            existCus.UpdatedDate = customer.MetaData.LastUpdatedTime.ToPacificTime();
                            db.Customer.Update(existCus);
                        }
                    }
                    else
                    {
                        existCus.CreatedDate = customer.MetaData.CreateTime.ToPacificTime();
                        existCus.UpdatedDate = customer.MetaData.LastUpdatedTime.ToPacificTime();
                        db.Customer.Update(existCus);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SaveBulkAccountData: {ex}");
                throw;
            }
        }

        private void UpdateSyncQuickBookCustomer(List<Intuit.Ipp.Data.Customer> customers)
        {
            var customersJson = customers != null
                ? System.Text.Json.JsonSerializer.Serialize(customers)
                : "null";

            _logger.LogInformation(
                "UpdateSyncQuickBookCustomer request parameter: {Customers}",
                customersJson
            );

            try
            {
                foreach (var customer in customers)
                {
                    var existCus = db.Customer.FirstOrDefault(p => p.QuickBookId == customer.Id);
                    if (existCus != null)
                    {
                        existCus.QbBalance = customer.Balance;
                        existCus.QbBalanceWithJobs = customer.BalanceWithJobs;
                        db.Customer.Update(existCus);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in UpdateSyncQuickBookCustomer: {ex}");
                throw;
            }
        }

        private void SaveSyncInvoiceItemClassPeriodicallyDataUs(List<Intuit.Ipp.Data.Class> itemClases)
        {
            var itemClassesJson = itemClases != null
                ? System.Text.Json.JsonSerializer.Serialize(itemClases)
                : "null";

            _logger.LogInformation(
                "SaveSyncInvoiceItemClassPeriodicallyDataUs request parameter: {ItemClasses}",
                itemClassesJson
            );
            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();

                foreach (var itemclass in itemClases)
                {
                    var existclass = db.ItemClass.FirstOrDefault(p => p.QuickBookId == itemclass.Id);
                    if (existclass == null)
                    {
                        existclass = db.ItemClass.FirstOrDefault(p => p.ItemClassName == itemclass.Name);
                        if (existclass == null)
                        {
                            var itemClasstb = new Common.DBModels.ItemClass
                            {
                                ItemClassName = itemclass.Name,
                                SyncToken = itemclass.SyncToken,
                                QuickBookId = itemclass.Id,
                                CreatedDate = itemclass.MetaData.CreateTime.ToPacificTime(),
                                UpdatedDate = itemclass.MetaData.LastUpdatedTime.ToPacificTime(),
                                Status = (int)StatusEnum.Active,
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                CreatedBy = userId,
                            };
                            db.ItemClass.Add(itemClasstb);
                        }
                        else
                        {
                            existclass.QuickBookId = itemclass.Id;
                            existclass.CreatedDate = itemclass.MetaData.CreateTime.ToPacificTime();
                            existclass.UpdatedDate = itemclass.MetaData.LastUpdatedTime.ToPacificTime();
                            existclass.SyncToken = itemclass.SyncToken;
                            db.ItemClass.Update(existclass);
                        }
                    }
                    else
                    {
                        existclass.CreatedDate = itemclass.MetaData.CreateTime.ToPacificTime();
                        existclass.UpdatedDate = itemclass.MetaData.LastUpdatedTime.ToPacificTime();
                        existclass.SyncToken = itemclass.SyncToken;
                        db.ItemClass.Update(existclass);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SaveSyncInvoiceItemClassPeriodicallyDataUs: {ex}");
                throw;
            }
        }

        private void SaveBulkProductPeriodicallyDataWithUS(List<Intuit.Ipp.Data.Item> itemList)
        {
            var itemsJson = itemList != null
                ? System.Text.Json.JsonSerializer.Serialize(itemList)
                : "null";

            _logger.LogInformation(
                "SaveBulkProductPeriodicallyDataWithUS request parameter: {ItemList}",
                itemsJson
            );

            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();
                foreach (var item in itemList)
                {
                    var existItem = db.ItemCode.FirstOrDefault(p => p.QuickBookId == item.Id);
                    if (existItem == null)
                    {
                        var itemCode = new ItemCode
                        {
                            ItemCodeId = Guid.NewGuid(),
                            ItemCodeName = item?.Name ?? string.Empty,
                            ItemDescription = item?.FullyQualifiedName ?? string.Empty,
                            StockedItems = "Yes",
                            SerialNumber = "Yes",
                            Status = (int)StatusEnum.Active,
                            ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                            IsTaxable = item?.Taxable ?? false,
                            IsCustomerRate = true,
                            ItemClassId = item?.ClassRef != null ? GetItemClassId(item.ClassRef.name) : 0,
                            GLCodeIdIncome = item?.IncomeAccountRef != null ? GetGlCodeIdByName(item.IncomeAccountRef.Value).Value : Guid.Empty,
                            GLCodeIdExpense = item?.ExpenseAccountRef != null ? GetGlCodeIdByName(item.ExpenseAccountRef.Value).Value : Guid.Empty,
                            ClassRefName = item?.IncomeAccountRef?.name,
                            ClassRefValue = item?.IncomeAccountRef?.Value,
                            CreatedDate = item?.MetaData?.CreateTime.ToPacificTime() ?? DateTime.MinValue,
                            UpdatedDate = item.MetaData.LastUpdatedTime.ToPacificTime(),
                            CreatedBy = userId,
                            QuickBookId = item?.Id ?? string.Empty,
                            SyncToken = item?.SyncToken ?? string.Empty,
                        };
                        db.ItemCode.Add(itemCode);
                    }
                }

                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SaveBulkProductData: {ex}");
                throw;
            }
        }

        private void SaveSyncInvoicePaymentMethodPeriodicallyDataUs(List<Intuit.Ipp.Data.PaymentMethod> paymentMethods)
        {
            var paymentMethodsJson = paymentMethods != null
                ? System.Text.Json.JsonSerializer.Serialize(paymentMethods)
                : "null";

            _logger.LogInformation(
                "SaveSyncInvoicePaymentMethodPeriodicallyDataUs request parameter: {PaymentMethods}",
                paymentMethodsJson
            );

            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();

                var paymentLocation = db.PaymentLocationMaster.FirstOrDefault(p => p.PaymentLocationName == "JobTicket Invoice Payment")?.Id;

                foreach (var paymentMethod in paymentMethods)
                {
                    var existPaymentMethos = db.EquipmentPaymentMethod.FirstOrDefault(p => p.QuickBookId == paymentMethod.Id);
                    if (existPaymentMethos == null)
                    {
                        existPaymentMethos = db.EquipmentPaymentMethod.FirstOrDefault(p => p.PaymentMethodName == paymentMethod.Name);
                        if (existPaymentMethos == null)
                        {
                            var equipmentPayment = new Common.DBModels.EquipmentPaymentMethod
                            {
                                PaymentMethodName = paymentMethod.Name,
                                SyncToken = paymentMethod.SyncToken,
                                LocationId = paymentLocation,
                                QuickBookId = paymentMethod.Id,
                                CreatedDate = paymentMethod.MetaData.CreateTime.ToPacificTime(),
                                UpdatedDate = paymentMethod.MetaData.LastUpdatedTime.ToPacificTime(),
                                Status = (int)StatusEnum.Active,
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                CreatedBy = userId,
                            };
                            db.EquipmentPaymentMethod.Add(equipmentPayment);
                        }
                        else
                        {
                            existPaymentMethos.QuickBookId = paymentMethod.Id;
                            existPaymentMethos.CreatedDate = paymentMethod.MetaData.CreateTime.ToPacificTime();
                            existPaymentMethos.UpdatedDate = paymentMethod.MetaData.LastUpdatedTime.ToPacificTime();
                            existPaymentMethos.SyncToken = paymentMethod.SyncToken;
                            db.EquipmentPaymentMethod.Update(existPaymentMethos);
                        }
                    }
                    else
                    {
                        existPaymentMethos.CreatedDate = paymentMethod.MetaData.CreateTime.ToPacificTime();
                        existPaymentMethos.UpdatedDate = paymentMethod.MetaData.LastUpdatedTime.ToPacificTime();
                        existPaymentMethos.SyncToken = paymentMethod.SyncToken;
                        db.EquipmentPaymentMethod.Update(existPaymentMethos);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SyncQuickBookPaymentMethosPeriodically: {ex}");
                throw;
            }
        }

        private void SaveSyncInvoiceGLCodePeriodicallyDataUs(List<Intuit.Ipp.Data.Account> glCodes)
        {
            var glCodesJson = glCodes != null
                ? System.Text.Json.JsonSerializer.Serialize(glCodes)
                : "null";

            _logger.LogInformation(
                "SaveSyncInvoiceGLCodePeriodicallyDataUs request parameter: {GLCodes}",
                glCodesJson
            );

            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();
                foreach (var glcode in glCodes)
                {
                    string name = glcode.Name?.Trim();
                    string code = glcode.AcctNum?.Trim();

                    if (string.IsNullOrWhiteSpace(code))
                    {
                        _logger.LogInformation($"[QuickBooks] Skipped GL Code due to missing AcctNum and Name. QB ID: {glcode.Id}");
                        continue;
                    }

                    var existGlCode = db.EquipmentGLCode.FirstOrDefault(p => p.QuickBookId == glcode.Id);
                    if (existGlCode == null)
                    {
                        existGlCode = db.EquipmentGLCode.FirstOrDefault(p => p.GLName == name && p.GLCode == code);
                        if (existGlCode == null)
                        {
                            var equipmentGLCode = new EquipmentGLCode
                            {
                                EquipmentGLCodeId = Guid.NewGuid(),
                                CreatedBy = userId,
                                CreatedDate = glcode.MetaData.CreateTime.ToPacificTime(),
                                UpdatedDate = glcode.MetaData.LastUpdatedTime.ToPacificTime()
                            };
                            equipmentGLCode.GLCode = glcode.AcctNum != null ? glcode.AcctNum : glcode.Name;
                            equipmentGLCode.GLName = glcode.Name;
                            equipmentGLCode.AccountTypeId = GetAccountTypeId(Convert.ToString(glcode.AccountType));
                            equipmentGLCode.AccountDetailTypeId = GetAccountDetailTypeId(Convert.ToString(glcode.AccountSubType));
                            equipmentGLCode.Note = glcode.Description;
                            equipmentGLCode.IsSubGLCode = glcode.SubAccount;
                            equipmentGLCode.QuickBookId = glcode.Id;
                            equipmentGLCode.ParentRefId = glcode.ParentRef?.Value;
                            equipmentGLCode.ParentGLCodeId = GetGlCodeByName(glcode.ParentRef?.Value);
                            equipmentGLCode.SyncToken = glcode.SyncToken;
                            equipmentGLCode.Status = (int)StatusEnum.Active;
                            db.EquipmentGLCode.Add(equipmentGLCode);
                        }
                        else
                        {
                            existGlCode.QuickBookId = glcode.Id;
                            existGlCode.CreatedDate = glcode.MetaData.CreateTime.ToPacificTime();
                            existGlCode.UpdatedDate = glcode.MetaData.LastUpdatedTime.ToPacificTime();
                            existGlCode.SyncToken = glcode.SyncToken;
                            db.EquipmentGLCode.Update(existGlCode);
                        }
                    }
                    else
                    {
                        existGlCode.CreatedDate = glcode.MetaData.CreateTime.ToPacificTime();
                        existGlCode.UpdatedDate = glcode.MetaData.LastUpdatedTime.ToPacificTime();
                        existGlCode.SyncToken = glcode.SyncToken;
                        db.EquipmentGLCode.Update(existGlCode);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SaveSyncInvoiceGLCodePeriodicallyDataUs: {ex}");
                throw;
            }
        }
        private void SaveSyncVendorPeriodicallyDataUs(List<Intuit.Ipp.Data.Vendor> vendors)
        {
            var vendorsJson = vendors != null
                ? System.Text.Json.JsonSerializer.Serialize(vendors)
                : "null";

            _logger.LogInformation(
                "SaveSyncVendorPeriodicallyDataUs request parameter: {Vendors}",
                vendorsJson
            );

            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();
                foreach (var vendor in vendors)
                {
                    var existVendor = db.VendorMaster.FirstOrDefault(p => p.QuickBookId == vendor.Id);
                    if (existVendor == null)
                    {
                        existVendor = db.VendorMaster.FirstOrDefault(p => p.VendorName == vendor.DisplayName);
                        if (existVendor == null)
                        {
                            existVendor = new VendorMaster
                            {
                                QuickBookId = vendor.Id,
                                SyncToken = vendor.SyncToken,
                                Status = (int)StatusEnum.Active,
                                UpdatedDate = vendor.MetaData.LastUpdatedTime.ToPacificTime(),
                                CreatedDate = vendor.MetaData.CreateTime.ToPacificTime(),
                            };
                            db.VendorMaster.Add(existVendor);
                        };
                        existVendor.VendorID = vendor.AcctNum != null ? vendor.AcctNum : string.Empty;
                        existVendor.VendorName = vendor.DisplayName ?? string.Empty;
                        existVendor.CompanyName = vendor.CompanyName;
                        existVendor.ContactName = vendor.ContactName;
                        existVendor.Note = vendor.Notes;
                        existVendor.Email = vendor.PrimaryEmailAddr?.Address ?? string.Empty;
                        existVendor.Web = vendor.WebAddr?.URI;
                        existVendor.Phone1 = vendor.PrimaryPhone?.FreeFormNumber;
                        existVendor.Phone2 = vendor.AlternatePhone?.FreeFormNumber;
                        existVendor.BillingAddress = vendor.BillAddr != null ? $" {vendor.BillAddr.Line1} {vendor.BillAddr.Line2} {vendor.BillAddr.Line3} {vendor.BillAddr.Line4} {vendor.BillAddr.City} {vendor.BillAddr.CountrySubDivisionCode} {vendor.BillAddr.Country} {vendor.BillAddr.PostalCode} " : "";
                        existVendor.QbBalance = vendor.Balance;
                        existVendor.QbBillAddrId = vendor?.BillAddr?.Id;
                        existVendor.QbBillAddrLine1 = vendor?.BillAddr?.Line1;
                        existVendor.QbBillAddrCity = vendor?.BillAddr?.City;
                        existVendor.QbBillAddrCountrySubDivisionCode = vendor?.BillAddr?.CountrySubDivisionCode;
                        existVendor.QbBillAddrPostalCode = vendor?.BillAddr?.PostalCode;
                        existVendor.QbBillAddrLat = vendor?.BillAddr?.Lat;
                        existVendor.QbBillAddrLong = vendor?.BillAddr?.Long;
                        existVendor.QbVendor1099 = vendor.Vendor1099;
                        existVendor.QbCurrencyRefValue = vendor.CurrencyRef?.Value;
                        existVendor.QbCurrencyRefName = vendor.CurrencyRef?.name;
                        existVendor.QbFamilyName = vendor.FamilyName;
                        existVendor.QbCompanyName = vendor.CompanyName;
                        existVendor.QbDisplayName = vendor.DisplayName;
                        existVendor.QbPrintOnCheckName = vendor.PrintOnCheckName;
                    }
                    else
                    {
                        existVendor.QuickBookId = vendor.Id;
                        existVendor.CreatedDate = vendor.MetaData.CreateTime.ToPacificTime();
                        existVendor.UpdatedDate = vendor.MetaData.LastUpdatedTime.ToPacificTime();
                        existVendor.SyncToken = vendor.SyncToken;
                        db.VendorMaster.Update(existVendor);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SaveSyncVendorPeriodicallyDataUs: {ex}");
                throw;
            }
        }

        private void SaveSyncInvoiceDepartmentPeriodicallyDataUs(List<Intuit.Ipp.Data.Department> departments)
        {
            var departmentsJson = departments != null
                ? System.Text.Json.JsonSerializer.Serialize(departments)
                : "null";

            _logger.LogInformation(
                "SaveSyncInvoiceDepartmentPeriodicallyDataUs request parameter: {Departments}",
                departmentsJson
            );

            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();
                foreach (var department in departments)
                {
                    var existBranchLocation = db.BranchLocation.FirstOrDefault(p => p.QuickBookId == department.Id);
                    if (existBranchLocation == null)
                    {
                        existBranchLocation = db.BranchLocation.FirstOrDefault(p => p.BranchLocationName == department.FullyQualifiedName);
                        if (existBranchLocation == null)
                        {
                            var branchLocation = new BranchLocation
                            {
                                CreatedBy = userId,
                                CreatedDate = department.MetaData.CreateTime.ToPacificTime(),
                                UpdatedDate = department.MetaData.LastUpdatedTime.ToPacificTime()
                            };
                            branchLocation.Address = department.Address?.City + " " + department.Address?.Country + " " + department.Address?.PostalCode;
                            branchLocation.BranchLocationName = department.FullyQualifiedName;
                            branchLocation.QuickBookId = department.Id;
                            branchLocation.SyncToken = department.SyncToken;
                            branchLocation.Status = (int)StatusEnum.Active;
                            db.BranchLocation.Add(branchLocation);
                        }
                        else
                        {
                            existBranchLocation.QuickBookId = department.Id;
                            existBranchLocation.CreatedDate = department.MetaData.CreateTime.ToPacificTime();
                            existBranchLocation.UpdatedDate = department.MetaData.LastUpdatedTime.ToPacificTime();
                            existBranchLocation.SyncToken = department.SyncToken;
                            db.BranchLocation.Update(existBranchLocation);
                        }
                    }
                    else
                    {
                        existBranchLocation.CreatedDate = department.MetaData.CreateTime.ToPacificTime();
                        existBranchLocation.UpdatedDate = department.MetaData.LastUpdatedTime.ToPacificTime();
                        existBranchLocation.SyncToken = department.SyncToken;
                        db.BranchLocation.Update(existBranchLocation);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SaveSyncInvoiceGLCodePeriodicallyDataUs: {ex}");
                throw;
            }
        }

        private void SyncInvoiceAttachementsPeriodicallyUs(List<Intuit.Ipp.Data.Attachable> attachables)
        {
            var attachablesJson = attachables != null
                ? System.Text.Json.JsonSerializer.Serialize(attachables)
                : "null";

            _logger.LogInformation(
                "SyncInvoiceAttachementsPeriodicallyUs request parameter: {Attachables}",
                attachablesJson
            );


            try
            {
                SaveDoc doc = new SaveDoc();
                foreach (var attachable in attachables)
                {
                    if (attachable.AttachableRef != null && attachable.AttachableRef.Any(refItem => refItem.EntityRef.type == "Invoice"))
                    {
                        var invoiceRef = attachable.AttachableRef.FirstOrDefault(refItem => refItem.EntityRef.type == "Invoice");

                        if (invoiceRef != null)
                        {
                            var jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == invoiceRef.EntityRef.Value);
                            if (jobTicketInvoice != null)
                            {
                                var existAttachement = db.JobTicketInvoiceDocuments.FirstOrDefault(p => p.QuickBookId == attachable.Id);
                                if (existAttachement == null)
                                {
                                    var attachmentBase64 = DownloadAttachmentAsBase64(attachable.TempDownloadUri);
                                    if (!string.IsNullOrEmpty(attachmentBase64))
                                    {
                                        string name = Guid.NewGuid().ToString();
                                        string savedImageName = doc.SaveImage(attachmentBase64, ImageTypeEnum.JobTicketInvoiceDocument, name, _hostingEnvironment, ImageSendType.Base64);

                                        var document = new JobTicketInvoiceDocuments
                                        {
                                            InvoiceId = jobTicketInvoice.Id,
                                            FileName = savedImageName,
                                            OriginalFileName = attachable.FileName,
                                            QuickBookId = attachable.Id,
                                            SyncToken = attachable.SyncToken,
                                            CreatedDate = attachable.MetaData.CreateTime.ToPacificTime()
                                        };

                                        db.JobTicketInvoiceDocuments.Add(document);
                                    }
                                }
                            }
                        }
                    }
                }
                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SyncExpenseAttachementsPeriodicallyUs(List<Intuit.Ipp.Data.Attachable> attachables)
        {
            var attachablesJson = attachables != null
                ? System.Text.Json.JsonSerializer.Serialize(attachables)
                : "null";

            _logger.LogInformation(
                "SyncExpenseAttachementsPeriodicallyUs request parameter: {Attachables}",
                attachablesJson
            );

            try
            {
                SaveDoc doc = new SaveDoc();
                foreach (var attachable in attachables)
                {
                    if (attachable.AttachableRef != null && attachable.AttachableRef.Any(refItem => refItem.EntityRef.type == "Purchase"))
                    {
                        var expenseRef = attachable.AttachableRef.FirstOrDefault(refItem => refItem.EntityRef.type == "Purchase");

                        if (expenseRef != null)
                        {
                            var expense = db.Expense.FirstOrDefault(p => p.QuickBookId == expenseRef.EntityRef.Value);
                            if (expense != null)
                            {
                                var existAttachement = db.ExpenseReceipts.FirstOrDefault(p => p.QuickBookId == attachable.Id);
                                if (existAttachement == null)
                                {
                                    var attachmentBase64 = DownloadAttachmentAsBase64(attachable.TempDownloadUri);
                                    if (!string.IsNullOrEmpty(attachmentBase64))
                                    {
                                        string name = Guid.NewGuid().ToString();
                                        string savedImageName = doc.SaveImage(attachmentBase64, ImageTypeEnum.ExpenseDocument, name, _hostingEnvironment, ImageSendType.Base64);

                                        var document = new ExpenseReceipts
                                        {
                                            ExpenseId = expense.ExpenseId,
                                            FileName = savedImageName,
                                            OriginalFileName = attachable.FileName,
                                            QuickBookId = attachable.Id,
                                            SyncToken = attachable.SyncToken,
                                            CreatedDate = attachable.MetaData.CreateTime.ToPacificTime(),
                                            UpdatedDate = attachable.MetaData.LastUpdatedTime.ToPacificTime(),
                                        };

                                        db.ExpenseReceipts.Add(document);
                                    }
                                }
                            }
                        }
                    }
                }
                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SaveSyncInvoiceDataUsAll(List<Intuit.Ipp.Data.Invoice> invoices, List<Intuit.Ipp.Data.Payment> payments)
        {
            var invoicesJson = invoices != null
        ? System.Text.Json.JsonSerializer.Serialize(invoices)
        : "null";

            var paymentsJson = payments != null
                ? System.Text.Json.JsonSerializer.Serialize(payments)
                : "null";

            _logger.LogInformation(
                "SaveSyncInvoiceDataUsAll request parameters: {Invoices}, {Payments}",
                invoicesJson,
                paymentsJson
            );

            // Assuming db is your DbContext
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var invoiceNo = GenerateInvoiceNo();

                    var userId = (from a in db.Users
                                  join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                  join r in db.Role on ur.RoleId equals r.RoleId
                                  where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                  select a.ID).FirstOrDefault();


                    foreach (var invoice in invoices)
                    {
                        long? customerId = GetCustomerId(invoice.CustomerRef?.name);
                        Guid? paymentCycleId = (invoice.SalesTermRef != null) ? AddOrGetTermId(invoice.SalesTermRef, customerId.Value) : null;
                        var jobTicketInvoice = new JobTicketInvoiceQBSync
                        {
                            Id = Guid.NewGuid(),
                            InvoiceNo = invoiceNo,
                            QuickBookInvoiceId = invoice.Id,
                            CreatedBy = userId,
                            CreatedDate = invoice.MetaData.CreateTime.ToPacificTime()
                        };
                        db.JobTicketInvoiceQBSync.Add(jobTicketInvoice);

                        jobTicketInvoice.CustomerId = customerId.HasValue ? customerId.Value : 0;
                        jobTicketInvoice.PaymentCycleId = paymentCycleId;
                        jobTicketInvoice.CustomerEmail = invoice.BillEmail?.Address;
                        jobTicketInvoice.BillingAddress = invoice.BillAddr != null
                           ? string.Join("\r\n", new[] {
                                // Only add CustomerRef?.name if it's not the same as BillAddr.Line1 (trimmed)
                                !string.IsNullOrWhiteSpace(invoice.CustomerRef?.name?.Trim()) && invoice.CustomerRef?.name?.Trim() != invoice.BillAddr?.Line1?.Trim()
                                    ? invoice.CustomerRef?.name?.Trim()
                                    : null,
                                invoice.BillAddr?.Line1?.Trim(),
                                invoice.BillAddr?.Line2?.Trim(),
                                invoice.BillAddr?.Line3?.Trim(),
                                invoice.BillAddr?.Line4?.Trim(),
                                invoice.BillAddr?.City?.Trim(),
                                invoice.BillAddr?.CountrySubDivisionCode?.Trim(),
                                invoice.BillAddr?.Country?.Trim(),
                                invoice.BillAddr?.PostalCode?.Trim()
                           }.Where(value => !string.IsNullOrWhiteSpace(value))) // Filter out null or empty values
                           : "";

                        jobTicketInvoice.OrderBy = Convert.ToString(invoice.CustomField?.Where(p => p.Name.ToUpper() == "ORDERED BY")?.FirstOrDefault()?.AnyIntuitObject);
                        jobTicketInvoice.Lease = Convert.ToString(invoice.CustomField?.Where(p => p.Name.ToUpper() == "LEASE")?.FirstOrDefault()?.AnyIntuitObject);
                        jobTicketInvoice.AFE = Convert.ToString(invoice.CustomField?.Where(p => p.Name.ToUpper() == "AFE")?.FirstOrDefault()?.AnyIntuitObject);
                        jobTicketInvoice.Tag = invoice.Tag != null ? string.Join(",", invoice.Tag.Select(t => Convert.ToString(t))) : string.Empty;
                        jobTicketInvoice.InvoiceDate = invoice.TxnDate;
                        jobTicketInvoice.DueDate = invoice.DueDate;
                        jobTicketInvoice.Description = invoice.PrivateNote;
                        //jobTicketInvoice.SubTotal = (decimal)invoice.;//TODO
                        jobTicketInvoice.TaxTotal = (decimal)(invoice.TxnTaxDetail?.TotalTax ?? 0);
                        jobTicketInvoice.Total = (decimal)invoice.TotalAmt;
                        jobTicketInvoice.GrandTotal = (decimal)invoice.TotalAmt;
                        jobTicketInvoice.SubTotal = jobTicketInvoice.Total - jobTicketInvoice.TaxTotal;
                        jobTicketInvoice.PrintFileName = "";
                        jobTicketInvoice.PrintWithTicketFileName = "";

                        //jobTicketInvoice.IsStandalone = true; TODO : Need To discuss
                        jobTicketInvoice.InvoiceFileType = (int)InvoiceFileTypeEnum.FieldTicketSummary;
                        jobTicketInvoice.DepertmentId = GetDepartmentId(invoice.DepartmentRef != null ? invoice.DepartmentRef?.name : "");
                        jobTicketInvoice.QuickBookInvoiceId = invoice.Id;
                        jobTicketInvoice.SyncToken = invoice.SyncToken;
                        jobTicketInvoice.IsQuickBookInvoice = true;
                        jobTicketInvoice.DocNumber = invoice.DocNumber;
                        jobTicketInvoice.Balance = invoice.Balance;
                        jobTicketInvoice.IsStandalone = true;

                        //Step 2: Save Invoice Details
                        foreach (var line in invoice.Line)
                        {
                            // Check if the line is of type SalesItemLineDetail
                            if (line.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                                line.AnyIntuitObject is SalesItemLineDetail salesItemLineDetail)
                            {
                                //if (salesItemLineDetail.ItemRef != null && activeItems.Any(p => p.Id == salesItemLineDetail.ItemRef?.Value))
                                //{
                                decimal unitPrice = 0;
                                if (salesItemLineDetail.AnyIntuitObject != null)
                                {
                                    // Attempt to extract unit price, assuming it might be within AnyIntuitObject
                                    var unitPriceProperty = salesItemLineDetail.AnyIntuitObject.GetType()
                                        .GetProperty("UnitPrice");

                                    if (unitPriceProperty != null)
                                    {
                                        unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetail.AnyIntuitObject) ?? 0);
                                    }
                                }
                                var invoiceDetail = new JobTicketInvoiceDetailQBSync
                                {
                                    Id = Guid.NewGuid(),
                                    JobTicketInvoiceId = jobTicketInvoice.Id,
                                    ItemId = salesItemLineDetail.ItemRef != null ? GetItemCodeIdByName(salesItemLineDetail.ItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                                    ItemName = salesItemLineDetail.ItemRef?.name,
                                    ItemDescription = line.Description,
                                    Quantity = Convert.ToDecimal(salesItemLineDetail.Qty),
                                    UnitPrice = Convert.ToDecimal(salesItemLineDetail.AnyIntuitObject),
                                    Total = line.Amount,
                                    Tax = Convert.ToDecimal(salesItemLineDetail.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                                    IsTaxApply = salesItemLineDetail.TaxCodeRef?.Value == "TAX",
                                    SeviceDate = DateTime.MinValue == salesItemLineDetail.ServiceDate ? DateTime.Now : salesItemLineDetail.ServiceDate,
                                    JobClassTypeId = salesItemLineDetail.ClassRef != null ? GetJobClassTypeId(salesItemLineDetail.ClassRef?.name) : 0,
                                    JobClassType = salesItemLineDetail.ClassRef?.name,
                                    SKU = line.CustomField != null ? Convert.ToString(line.CustomField.Where(p => p.Name.ToUpper() == "SKU")?.FirstOrDefault()?.AnyIntuitObject) : string.Empty,
                                    UOMName = salesItemLineDetail.UOMRef?.Unit,
                                    UOMId = salesItemLineDetail.UOMRef?.Unit != null ? GetUOMId(salesItemLineDetail.UOMRef?.Unit) : Guid.Empty,
                                };

                                db.JobTicketInvoiceDetailQBSync.Add(invoiceDetail);
                                //}
                            }
                        }

                        foreach (var payment in payments)
                        {
                            if (payment.Line != null)
                            {
                                foreach (var item in payment.Line)
                                {
                                    if (item != null)
                                    {
                                        if (item.LinkedTxn != null && item.LinkedTxn.Any(p => p.TxnId == invoice.Id && p.TxnType == Convert.ToString(TxnTypeEnum.Invoice)))
                                        {
                                            var txnReferenceNumber = item.LineEx?.Any
                                             .FirstOrDefault(any => any.Name == "txnReferenceNumber")
                                             ?.Value;

                                            var lineEx = item.LineEx;
                                            if (lineEx != null)
                                            {
                                                var anyArray = lineEx.Any;
                                                if (anyArray != null)
                                                {
                                                    foreach (var any in anyArray)
                                                    {
                                                        if (any.InnerText.StartsWith("txnReferenceNumber"))
                                                        {
                                                            txnReferenceNumber = any.InnerText.Replace("txnReferenceNumber", "");
                                                        }
                                                    }
                                                }
                                            }

                                            ReceivePaymentQBSync receivePayment = new ReceivePaymentQBSync
                                            {
                                                ReceivePaymentId = Guid.NewGuid(),
                                                CreatedBy = userId,
                                                CreatedDate = DateTime.Now,
                                                CustomerId = GetCustomerId(payment.CustomerRef?.name),
                                                AFENumberOrRefNo = txnReferenceNumber,
                                                ConfirmationNo = payment.PaymentRefNum,
                                                PaymentDate = payment.TxnDate,
                                                DueDate = invoice.DueDate,
                                                PaymentMethodId = GetPaymentMethodId(payment.PaymentMethodRef?.name),
                                                InvoiceId = jobTicketInvoice.Id,
                                                Amount = item.Amount,
                                                QuickInvoicePaymentId = payment.Id,
                                                SyncToken = payment.SyncToken,
                                            };
                                            db.ReceivePaymentQBSync.Add(receivePayment);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    db.SaveChanges();
                    SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                    seriesNo.CustomerInvoiceNo = invoiceNo;
                    db.Entry(seriesNo).State = EntityState.Modified;
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private void UpdateSyncInvoiceDataUs(List<Intuit.Ipp.Data.Invoice> invoices)
        {
            var invoicesJson = invoices != null
        ? System.Text.Json.JsonSerializer.Serialize(invoices)
        : "null";

            _logger.LogInformation(
                "UpdateSyncInvoiceDataUs request parameter: {Invoices}",
                invoicesJson
            );

            try
            {
                foreach (var invoice in invoices)
                {
                    if (invoice == null) continue;

                    var jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == invoice.Id);
                    if (jobTicketInvoice != null)
                    {
                        jobTicketInvoice.CustomerNote = invoice.CustomerMemo?.Value;
                        //var jtDetail = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id).ToList();
                        //if (jtDetail.Any())
                        //{
                        //    db.JobTicketInvoiceDetail.RemoveRange(jtDetail);
                        //}
                        //foreach (var line in invoice.Line)
                        //{
                        //    if (line.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                        //            line.AnyIntuitObject is SalesItemLineDetail salesItemLineDetail)
                        //    {
                        //        //if (salesItemLineDetail.ItemRef != null && activeItems.Any(p => p.Id == salesItemLineDetail.ItemRef?.Value))
                        //        //{
                        //        var itemId = GetItemCodeIdByName(salesItemLineDetail.ItemRef?.Value);
                        //        decimal unitPrice = 0;
                        //        if (salesItemLineDetail.AnyIntuitObject != null)
                        //        {
                        //            // Attempt to extract unit price, assuming it might be within AnyIntuitObject
                        //            var unitPriceProperty = salesItemLineDetail.AnyIntuitObject.GetType()
                        //                .GetProperty("UnitPrice");

                        //            if (unitPriceProperty != null)
                        //            {
                        //                unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetail.AnyIntuitObject) ?? 0);
                        //            }
                        //        }
                        //        var invoiceDetail = new JobTicketInvoiceDetail
                        //        {
                        //            Id = Guid.NewGuid(),
                        //            JobTicketInvoiceId = jobTicketInvoice.Id,
                        //            ItemId = salesItemLineDetail.ItemRef != null ? GetItemCodeIdByName(salesItemLineDetail.ItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                        //            ItemName = salesItemLineDetail.ItemRef?.name,
                        //            ItemDescription = line.Description,
                        //            Quantity = Convert.ToDecimal(salesItemLineDetail.Qty),
                        //            UnitPrice = Convert.ToDecimal(salesItemLineDetail.AnyIntuitObject),
                        //            Total = line.Amount,
                        //            Tax = Convert.ToDecimal(salesItemLineDetail.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                        //            IsTaxApply = salesItemLineDetail.TaxCodeRef?.Value == "TAX",
                        //            SeviceDate = DateTime.MinValue == salesItemLineDetail.ServiceDate ? DateTime.Now : salesItemLineDetail.ServiceDate,
                        //            JobClassTypeId = salesItemLineDetail.ClassRef != null ? GetJobClassTypeId(salesItemLineDetail.ClassRef?.name) : 0,
                        //            JobClassType = salesItemLineDetail.ClassRef?.name,
                        //            SKU = line.CustomField != null ? Convert.ToString(line.CustomField.Where(p => p.Name.ToUpper() == "SKU")?.FirstOrDefault()?.AnyIntuitObject) : string.Empty,
                        //            UOMName = salesItemLineDetail.UOMRef?.Unit,
                        //            UOMId = salesItemLineDetail.UOMRef?.Unit != null ? GetUOMId(salesItemLineDetail.UOMRef?.Unit) : Guid.Empty,
                        //            TaxCodeRef = salesItemLineDetail.TaxCodeRef?.Value,
                        //            TaxCodeRefName = salesItemLineDetail.TaxCodeRef?.name,
                        //            ItemAccountValue = salesItemLineDetail.ItemAccountRef?.Value,
                        //            ItemAccountName = salesItemLineDetail.ItemAccountRef?.name,
                        //            LineNum = Convert.ToInt64(line.LineNum)
                        //        };

                        //        db.JobTicketInvoiceDetail.Add(invoiceDetail);
                        //        //}
                        //    }
                        //    else if (line.DetailType == LineDetailTypeEnum.DiscountLineDetail &&
                        //            line.AnyIntuitObject is DiscountLineDetail discountLineDetail)
                        //    {
                        //        jobTicketInvoice.Discount = line.Amount;
                        //        jobTicketInvoice.DiscountType = discountLineDetail.PercentBased ? (int)DiscountType.DiscountPercentage : (int)DiscountType.DiscountValue;

                        //    }
                        //    else if (line.DetailType == LineDetailTypeEnum.SubTotalLineDetail &&
                        //       line.AnyIntuitObject is SubTotalLineDetail subTotalLineDetail)
                        //    {
                        //        jobTicketInvoice.SubTotal = line.Amount;

                        //    }
                        //    // Check if the line is of type SalesItemLineDetail
                        //    else if (line.DetailType == LineDetailTypeEnum.GroupLineDetail &&
                        //        line.AnyIntuitObject is GroupLineDetail groupLineDetail)
                        //    {
                        //        Guid invoiceDetailId = Guid.NewGuid();
                        //        var invoiceDetail = new JobTicketInvoiceDetail
                        //        {
                        //            Id = invoiceDetailId,
                        //            LineNum = Convert.ToInt64(line.LineNum),
                        //            JobTicketInvoiceId = jobTicketInvoice.Id,
                        //            ItemId = groupLineDetail.GroupItemRef != null ? GetBundleById(groupLineDetail.GroupItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                        //            ItemName = groupLineDetail.GroupItemRef?.name,
                        //            ItemDescription = line.Description,
                        //            Quantity = Convert.ToDecimal(groupLineDetail.Quantity),
                        //            UnitPrice = line.Amount,
                        //            Total = line.Amount,
                        //            SeviceDate = DateTime.MinValue == groupLineDetail.ServiceDate ? DateTime.Now : groupLineDetail.ServiceDate,
                        //            UOMName = groupLineDetail.UOMRef?.Unit,
                        //            UOMId = groupLineDetail.UOMRef?.Unit != null ? GetUOMId(groupLineDetail.UOMRef?.Unit) : Guid.Empty,
                        //            DetailType = (int)LineDetailTypeEnum.GroupLineDetail,
                        //        };
                        //        db.JobTicketInvoiceDetail.Add(invoiceDetail);
                        //        foreach (var item in groupLineDetail.Line)
                        //        {
                        //            if (item.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                        //                    item.AnyIntuitObject is SalesItemLineDetail salesItemLineDetailUnder)
                        //            {
                        //                decimal unitPrice = 0;
                        //                if (salesItemLineDetailUnder.AnyIntuitObject != null)
                        //                {
                        //                    var unitPriceProperty = salesItemLineDetailUnder.AnyIntuitObject.GetType()
                        //                        .GetProperty("UnitPrice");

                        //                    if (unitPriceProperty != null)
                        //                    {
                        //                        unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetailUnder.AnyIntuitObject) ?? 0);
                        //                    }
                        //                }


                        //                var invoiceBundleDetail = new JobTicketInvoiceDetail
                        //                {
                        //                    Id = Guid.NewGuid(),
                        //                    LineNum = Convert.ToInt64(item.LineNum),
                        //                    JobTicketInvoiceId = jobTicketInvoice.Id,
                        //                    ItemId = salesItemLineDetailUnder.ItemRef != null ? GetItemCodeIdByName(salesItemLineDetailUnder.ItemRef?.Value) : Guid.NewGuid(), // Adjust based on your actual item ID mapping
                        //                    ItemName = salesItemLineDetailUnder.ItemRef?.name,
                        //                    ItemDescription = item.Description,
                        //                    Quantity = Convert.ToDecimal(salesItemLineDetailUnder.Qty),
                        //                    UnitPrice = Convert.ToDecimal(salesItemLineDetailUnder.AnyIntuitObject),
                        //                    Total = Convert.ToDecimal(salesItemLineDetailUnder.Qty) * Convert.ToDecimal(salesItemLineDetailUnder.AnyIntuitObject),
                        //                    Tax = Convert.ToDecimal(salesItemLineDetailUnder.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                        //                    IsTaxApply = salesItemLineDetailUnder.TaxCodeRef?.Value == "TAX",
                        //                    SeviceDate = DateTime.MinValue == salesItemLineDetailUnder.ServiceDate ? (DateTime?)null : salesItemLineDetailUnder.ServiceDate,
                        //                    JobClassTypeId = salesItemLineDetailUnder.ClassRef != null ? GetJobClassTypeId(salesItemLineDetailUnder.ClassRef?.name) : 0,
                        //                    JobClassType = salesItemLineDetailUnder.ClassRef?.name,
                        //                    SKU = line.CustomField != null ? Convert.ToString(line.CustomField.Where(p => p.Name.ToUpper() == "SKU")?.FirstOrDefault()?.AnyIntuitObject) : string.Empty,
                        //                    UOMName = salesItemLineDetailUnder.UOMRef?.Unit,
                        //                    UOMId = salesItemLineDetailUnder.UOMRef?.Unit != null ? GetUOMId(salesItemLineDetailUnder.UOMRef?.Unit) : Guid.Empty,
                        //                    TaxCodeRef = salesItemLineDetailUnder.TaxCodeRef?.Value,
                        //                    TaxCodeRefName = salesItemLineDetailUnder.TaxCodeRef?.name,
                        //                    ItemAccountValue = salesItemLineDetailUnder.ItemAccountRef?.Value,
                        //                    ItemAccountName = salesItemLineDetailUnder.ItemAccountRef?.name,
                        //                    DetailType = (int)LineDetailTypeEnum.SalesItemLineDetail,
                        //                    ParentItemId = invoiceDetailId,
                        //                    IsBundleItem = true
                        //                };

                        //                db.JobTicketInvoiceDetail.Add(invoiceBundleDetail);
                        //            }
                        //        }
                        //    }
                        //}
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating invoice data: " + ex.Message, ex);
            }
        }


        private void UpdateSyncInvoiceAttachementsUs(List<Intuit.Ipp.Data.Attachable> attachables)
        {
            var attachablesJson = attachables != null
        ? System.Text.Json.JsonSerializer.Serialize(attachables)
        : "null";

            _logger.LogInformation(
                "UpdateSyncInvoiceAttachementsUs request parameter: {Attachables}",
                attachablesJson
            );

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    SaveDoc doc = new SaveDoc();
                    foreach (var attachable in attachables)
                    {
                        if (attachable.AttachableRef != null && attachable.AttachableRef.Any(refItem => refItem.EntityRef.type == "Invoice"))
                        {
                            var invoiceRef = attachable.AttachableRef.FirstOrDefault(refItem => refItem.EntityRef.type == "Invoice");

                            if (invoiceRef != null)
                            {
                                var jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.QuickBookInvoiceId == invoiceRef.EntityRef.Value);
                                if (jobTicketInvoice != null)
                                {
                                    var attachmentBase64 = DownloadAttachmentAsBase64(attachable.TempDownloadUri);
                                    if (!string.IsNullOrEmpty(attachmentBase64))
                                    {
                                        string name = Guid.NewGuid().ToString();
                                        string savedImageName = doc.SaveImage(attachmentBase64, ImageTypeEnum.JobTicketInvoiceDocument, name, _hostingEnvironment, ImageSendType.Base64);

                                        var document = new JobTicketInvoiceDocuments
                                        {
                                            InvoiceId = jobTicketInvoice.Id,
                                            FileName = savedImageName,
                                            OriginalFileName = attachable.FileName,
                                            QuickBookId = attachable.Id,
                                            SyncToken = attachable.SyncToken,
                                            CreatedDate = attachable.MetaData.CreateTime.ToPacificTime()
                                        };

                                        db.JobTicketInvoiceDocuments.Add(document);
                                    }
                                }
                            }
                        }
                    }
                    db.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private string DownloadAttachmentAsBase64(string tempDownloadUri)
        {
            _logger.LogInformation(
        "DownloadAttachmentAsBase64 request parameter: {TempDownloadUri}",
        tempDownloadUri ?? "null"
    );
            using (var client = new HttpClient())
            {
                var response = client.GetAsync(tempDownloadUri).Result;
                if (response.IsSuccessStatusCode)
                {
                    var fileBytes = response.Content.ReadAsByteArrayAsync().Result;
                    return Convert.ToBase64String(fileBytes);
                }
            }
            return null;
        }

        private void SaveSyncInvoiceData(Intuit.Ipp.Data.Invoice invoice)
        {
            var invoiceJson = invoice != null
    ? System.Text.Json.JsonSerializer.Serialize(invoice)
    : "null";

            _logger.LogInformation(
                "SaveSyncInvoiceData request parameter: {Invoice}",
                invoiceJson
            );

            // Assuming db is your DbContext
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    string InvoiceNo = GenerateInvoiceNo();
                    // Create new invoice
                    var jobTicketInvoice = new JobTicketInvoiceQB
                    {
                        Id = Guid.NewGuid(),
                        InvoiceNo = InvoiceNo,
                        QuickBookInvoiceId = invoice.Id,
                        CreatedBy = Guid.NewGuid(), // Set actual creator ID
                        CreatedDate = DateTime.Now
                    };
                    db.JobTicketInvoiceQB.Add(jobTicketInvoice);

                    // Map invoice data to jobTicketInvoice
                    jobTicketInvoice.CustomerId = GetCustomerId(invoice.CustomerRef?.name);
                    jobTicketInvoice.PaymentCycleId = GetTermId(invoice.SalesTermRef?.name);
                    jobTicketInvoice.CustomerEmail = invoice.BillEmail?.Address;
                    jobTicketInvoice.BillingAddress = invoice.BillAddr != null
                           ? string.Join("\r\n", new[] {
                                // Only add CustomerRef?.name if it's not the same as BillAddr.Line1 (trimmed)
                                !string.IsNullOrWhiteSpace(invoice.CustomerRef?.name?.Trim()) && invoice.CustomerRef?.name?.Trim() != invoice.BillAddr?.Line1?.Trim()
                                    ? invoice.CustomerRef?.name?.Trim()
                                    : null,
                                invoice.BillAddr?.Line1?.Trim(),
                                invoice.BillAddr?.Line2?.Trim(),
                                invoice.BillAddr?.Line3?.Trim(),
                                invoice.BillAddr?.Line4?.Trim(),
                                invoice.BillAddr?.City?.Trim(),
                                invoice.BillAddr?.CountrySubDivisionCode?.Trim(),
                                invoice.BillAddr?.Country?.Trim(),
                                invoice.BillAddr?.PostalCode?.Trim()
                           }.Where(value => !string.IsNullOrWhiteSpace(value))) // Filter out null or empty values
                           : "";

                    jobTicketInvoice.OrderedBy = Convert.ToString(invoice.CustomField.Where(p => p.Name.ToUpper() == "ORDERED BY")?.FirstOrDefault()?.AnyIntuitObject);
                    jobTicketInvoice.Lease = Convert.ToString(invoice.CustomField.Where(p => p.Name.ToUpper() == "LEASE")?.FirstOrDefault()?.AnyIntuitObject);
                    jobTicketInvoice.AFE_LOE_PO = Convert.ToString(invoice.CustomField.Where(p => p.Name.ToUpper() == "AFE/LOE/PO")?.FirstOrDefault()?.AnyIntuitObject);
                    jobTicketInvoice.Tags = invoice.Tag != null ? string.Join(",", invoice.Tag.Select(t => Convert.ToString(t))) : string.Empty;
                    jobTicketInvoice.InvoiceDate = invoice.TxnDate;
                    jobTicketInvoice.DueDate = invoice.DueDate;
                    jobTicketInvoice.Description = invoice.PrivateNote;
                    //jobTicketInvoice.SubTotal = (decimal)invoice.;//TODO
                    jobTicketInvoice.TaxTotal = (decimal)(invoice.TxnTaxDetail?.TotalTax ?? 0);
                    jobTicketInvoice.Total = (decimal)invoice.TotalAmt;
                    jobTicketInvoice.GrandTotal = (decimal)invoice.TotalAmt;
                    jobTicketInvoice.SubTotal = jobTicketInvoice.Total - jobTicketInvoice.TaxTotal;
                    jobTicketInvoice.PrintFileName = "";
                    jobTicketInvoice.PrintWithTicketFileName = "";


                    // Step 2: Save Invoice Details
                    foreach (var line in invoice.Line)
                    {
                        // Check if the line is of type SalesItemLineDetail
                        if (line.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                            line.AnyIntuitObject is SalesItemLineDetail salesItemLineDetail)
                        {
                            decimal unitPrice = 0;
                            if (salesItemLineDetail.AnyIntuitObject != null)
                            {
                                // Attempt to extract unit price, assuming it might be within AnyIntuitObject
                                var unitPriceProperty = salesItemLineDetail.AnyIntuitObject.GetType()
                                    .GetProperty("UnitPrice");

                                if (unitPriceProperty != null)
                                {
                                    unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetail.AnyIntuitObject) ?? 0);
                                }
                            }
                            var invoiceDetail = new JobTicketInvoiceDetailQB
                            {
                                Id = Guid.NewGuid(),
                                JobTicketInvoiceId = jobTicketInvoice.Id,
                                ItemId = GetItemCodeId(salesItemLineDetail.ItemRef?.name), // Adjust based on your actual item ID mapping
                                ItemName = salesItemLineDetail.ItemRef?.name,
                                Quantity = Convert.ToDecimal(salesItemLineDetail.Qty),
                                UnitPrice = Convert.ToDecimal(salesItemLineDetail.AnyIntuitObject),
                                Total = line.Amount,
                                Tax = Convert.ToDecimal(salesItemLineDetail.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                                IsTaxApply = salesItemLineDetail.TaxCodeRef?.Value == "TAX",
                                SeviceDate = DateTime.MinValue == salesItemLineDetail.ServiceDate ? DateTime.Now : salesItemLineDetail.ServiceDate,
                                JobClassType = GetJobClassTypeId(salesItemLineDetail.ClassRef?.name),
                                SKU = line.CustomField != null ? Convert.ToString(line.CustomField.Where(p => p.Name.ToUpper() == "SKU")?.FirstOrDefault()?.AnyIntuitObject) : string.Empty,
                                UOMName = salesItemLineDetail.UOMRef?.Unit,
                                UOMId = GetUOMId(salesItemLineDetail.UOMRef?.Unit),
                            };

                            db.JobTicketInvoiceDetailQB.Add(invoiceDetail);
                        }
                    }
                    // Step 3: Save changes and commit transaction
                    db.SaveChanges();
                    transaction.Commit();
                    //if (existingInvoice == null)
                    //{
                    SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                    seriesNo.CustomerInvoiceNo = InvoiceNo;
                    db.Entry(seriesNo).State = EntityState.Modified;
                    db.SaveChanges();
                    //}
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
        #endregion
        #region AddOrUpdate Invoice Sync from quickbook

        private void SaveInvoiceData(Intuit.Ipp.Data.Invoice invoice)
        {
            var invoiceJson = invoice != null
        ? System.Text.Json.JsonSerializer.Serialize(invoice)
        : "null";

            _logger.LogInformation(
                "SaveInvoiceData request parameter: {Invoice}",
                invoiceJson
            );

            // Assuming db is your DbContext
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // Step 1: Check if invoice already exists
                    var existingInvoice = db.JobTicketInvoice
                        .FirstOrDefault(i => i.QuickBookInvoiceId == invoice.Id);

                    JobTicketInvoice jobTicketInvoice;

                    if (existingInvoice != null)
                    {
                        // Update existing invoice
                        jobTicketInvoice = existingInvoice;

                        var invoiceDetails = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == existingInvoice.Id).ToList();
                        if (invoiceDetails != null)
                        {
                            db.JobTicketInvoiceDetail.RemoveRange(invoiceDetails);
                        }
                    }
                    else
                    {
                        // Create new invoice
                        jobTicketInvoice = new JobTicketInvoice
                        {
                            Id = Guid.NewGuid(),
                            InvoiceNo = GenerateInvoiceNo() + 1,
                            QuickBookInvoiceId = invoice.Id,
                            CreatedBy = Guid.NewGuid(), // Set actual creator ID
                            CreatedDate = DateTime.Now
                        };
                        db.JobTicketInvoice.Add(jobTicketInvoice);
                    }

                    // Map invoice data to jobTicketInvoice
                    jobTicketInvoice.CustomerId = GetCustomerId(invoice.CustomerRef?.name);
                    jobTicketInvoice.CustomerEmail = invoice.BillEmail?.Address;
                    jobTicketInvoice.BillingAddress = invoice.BillAddr != null
                           ? string.Join("\r\n", new[] {
                                // Only add CustomerRef?.name if it's not the same as BillAddr.Line1 (trimmed)
                                !string.IsNullOrWhiteSpace(invoice.CustomerRef?.name?.Trim()) && invoice.CustomerRef?.name?.Trim() != invoice.BillAddr?.Line1?.Trim()
                                    ? invoice.CustomerRef?.name?.Trim()
                                    : null,
                                invoice.BillAddr?.Line1?.Trim(),
                                invoice.BillAddr?.Line2?.Trim(),
                                invoice.BillAddr?.Line3?.Trim(),
                                invoice.BillAddr?.Line4?.Trim(),
                                invoice.BillAddr?.City?.Trim(),
                                invoice.BillAddr?.CountrySubDivisionCode?.Trim(),
                                invoice.BillAddr?.Country?.Trim(),
                                invoice.BillAddr?.PostalCode?.Trim()
                           }.Where(value => !string.IsNullOrWhiteSpace(value))) // Filter out null or empty values
                           : "";

                    jobTicketInvoice.InvoiceDate = invoice.TxnDate;
                    jobTicketInvoice.DueDate = invoice.DueDate;
                    jobTicketInvoice.Description = invoice.PrivateNote;
                    jobTicketInvoice.CustomerNote = invoice.CustomerMemo?.Value;
                    //jobTicketInvoice.SubTotal = (decimal)invoice.;//TODO
                    jobTicketInvoice.TaxTotal = (decimal)(invoice.TxnTaxDetail?.TotalTax ?? 0);
                    jobTicketInvoice.Total = (decimal)invoice.TotalAmt;
                    jobTicketInvoice.GrandTotal = (decimal)invoice.TotalAmt;
                    jobTicketInvoice.SubTotal = jobTicketInvoice.Total - jobTicketInvoice.TaxTotal;
                    jobTicketInvoice.PrintFileName = "";
                    jobTicketInvoice.PrintWithTicketFileName = "";
                    jobTicketInvoice.IsStandalone = true;
                    jobTicketInvoice.OrderByLableText = "ORDERED BY";
                    jobTicketInvoice.LeaseLableText = "LEASE";
                    jobTicketInvoice.AFELableText = "AFE/LOE/PO";

                    // Step 2: Save Invoice Details
                    foreach (var line in invoice.Line)
                    {
                        // Check if the line is of type SalesItemLineDetail
                        if (line.DetailType == LineDetailTypeEnum.SalesItemLineDetail &&
                            line.AnyIntuitObject is SalesItemLineDetail salesItemLineDetail)
                        {
                            decimal unitPrice = 0;
                            if (salesItemLineDetail.AnyIntuitObject != null)
                            {
                                // Attempt to extract unit price, assuming it might be within AnyIntuitObject
                                var unitPriceProperty = salesItemLineDetail.AnyIntuitObject.GetType()
                                    .GetProperty("UnitPrice");

                                if (unitPriceProperty != null)
                                {
                                    unitPrice = (decimal)(unitPriceProperty.GetValue(salesItemLineDetail.AnyIntuitObject) ?? 0);
                                }
                            }
                            var invoiceDetail = new JobTicketInvoiceDetail
                            {
                                Id = Guid.NewGuid(),
                                JobTicketInvoiceId = jobTicketInvoice.Id,
                                ItemId = Guid.NewGuid(), // Adjust based on your actual item ID mapping
                                ItemName = salesItemLineDetail.ItemRef?.name,
                                Quantity = (decimal)(salesItemLineDetail.Qty),
                                UnitPrice = (decimal)(salesItemLineDetail.AnyIntuitObject),
                                Total = line.Amount,
                                Tax = (decimal)(salesItemLineDetail.TaxCodeRef?.Value == "TAX" ? line.Amount * 0.1M : 0),
                                IsTaxApply = salesItemLineDetail.TaxCodeRef?.Value == "TAX",
                                SeviceDate = DateTime.MinValue == salesItemLineDetail.ServiceDate ? DateTime.Now : salesItemLineDetail.ServiceDate,
                            };

                            db.JobTicketInvoiceDetail.Add(invoiceDetail);
                        }
                    }
                    // Step 3: Save changes and commit transaction
                    db.SaveChanges();
                    transaction.Commit();
                    if (existingInvoice == null)
                    {
                        SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
                        seriesNo.CustomerInvoiceNo = jobTicketInvoice.InvoiceNo;
                        db.Entry(seriesNo).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public string GenerateInvoiceNo()
        {
            string invoiceNo = db.SeriesNoMaster.FirstOrDefault().CustomerInvoiceNo;
            long invoice = 0;
            invoice = CommonMethods.ExtractNumbers(invoiceNo);
            return invoiceNo.Replace(invoice.ToString(), "") + (invoice + 1);
        }


        #endregion

        #region Sync Quick book Product
        public ApiResponseModel SyncQuickBookProduct()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var maxProductId = db.ItemCodeQB
                      .AsEnumerable()
                      .Where(invoice => int.TryParse(invoice.QuickBookProductId, out _))
                      .Select(invoice => int.Parse(invoice.QuickBookProductId))
                      .DefaultIfEmpty(0)
                      .Max();

                    var allProduct = _quickBookHelper.GetAllProduct(servicecontext, maxProductId);

                    var allProductJson = JsonConvert.SerializeObject(allProduct);

                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                    string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_Product.json");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    System.IO.File.WriteAllText(filePath, allProductJson);

                    if (allProduct != null)
                    {
                        SaveBulkProductData(allProduct);
                    }
                    response.Message = "Quickbook items sync successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }


        public ApiResponseModel SyncQuickBookItemUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var createdDates = db.ItemCode
                    .Where(p => p.QuickBookId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Min()
                        : DateTime.Now; // Handle empty collection
                    minCreatedDate = DateTime.Now;
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookItems = _quickBookHelper.GetAllProductBatches(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookItems.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (quickBookItems.Count == 0)
                            break;
                        if (quickBookItems != null)
                        {
                            SaveBulkProductDataUpdate(quickBookItems);
                            response.Message = "Quickbook Item sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        private void SaveBulkProductData(List<Intuit.Ipp.Data.Item> productList)
        {
            var productListJson = productList != null
        ? System.Text.Json.JsonSerializer.Serialize(productList)
        : "null";

            _logger.LogInformation(
                "SaveBulkProductData request parameter: {ProductList}",
                productListJson
            );
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    int batchSize = 100;
                    int count = 0;

                    foreach (var product in productList)
                    {
                        var itemCode = new ItemCodeQB
                        {
                            ItemCodeId = Guid.NewGuid(),
                            ItemCodeName = product.Name,
                            SKU = product.Sku,
                            ItemDescription = product.Description,
                            Active = product.Active,
                            SubItem = product.SubItem,
                            ParentRefName = product.ParentRef?.name,
                            ParentRefId = product.ParentRef?.Value != null ? Convert.ToString(product.ParentRef?.Value) : string.Empty,
                            Level = product.Level,
                            FullyQualifiedName = product.FullyQualifiedName,
                            IsTaxable = product.Taxable,
                            UnitPrice = Convert.ToDecimal(product.UnitPrice),
                            Type = Convert.ToInt32(product.Type),
                            PaymentMethodName = product.PaymentMethodRef?.name,
                            PaymentMethodId = product.PaymentMethodRef?.Value != null ? Convert.ToString(product.PaymentMethodRef?.Value) : string.Empty,
                            UOMSetName = product.UOMSetRef?.name,
                            UOMSetId = product.UOMSetRef?.Value != null ? Convert.ToString(product.UOMSetRef?.Value) : string.Empty,
                            IncomeAccountName = product.IncomeAccountRef?.name,
                            IncomeAccountId = product.IncomeAccountRef?.Value != null ? Convert.ToString(product.IncomeAccountRef?.Value) : string.Empty,
                            PurchaseDesc = product.PurchaseDesc,
                            PurchaseCost = product.PurchaseCost,
                            ExpenseAccountName = product.ExpenseAccountRef?.name,
                            ExpenseAccountId = product.ExpenseAccountRef?.Value != null ? Convert.ToString(product.ExpenseAccountRef?.Value) : string.Empty,
                            COGSAccountName = product.COGSAccountRef?.name,
                            COGSAccountId = product.COGSAccountRef?.Value != null ? Convert.ToString(product.COGSAccountRef?.Value) : string.Empty,
                            AssetAccountName = product.AssetAccountRef?.name,
                            AssetAccountId = product.AssetAccountRef?.Value != null ? Convert.ToString(product.AssetAccountRef?.Value) : string.Empty,
                            PrefVendorName = product.PrefVendorRef?.name,
                            PrefVendorId = product.PrefVendorRef?.Value != null ? Convert.ToString(product.PrefVendorRef?.Value) : string.Empty,
                            TrackQtyOnHand = product.TrackQtyOnHand,
                            ManPartNum = product.ManPartNum,
                            DepositToAccountName = product.DepositToAccountRef?.name,
                            DepositToAccountId = product.DepositToAccountRef?.Value != null ? Convert.ToString(product.DepositToAccountRef?.Value) : string.Empty,
                            SalesTaxCodeName = product.SalesTaxCodeRef?.name,
                            SalesTaxCodeId = product.SalesTaxCodeRef?.Value != null ? Convert.ToString(product.SalesTaxCodeRef?.Value) : string.Empty,
                            PurchaseTaxCodeName = product.PurchaseTaxCodeRef?.name,
                            PurchaseTaxCodeId = product.PurchaseTaxCodeRef?.Value != null ? Convert.ToString(product.PurchaseTaxCodeRef?.Value) : string.Empty,
                            ServiceType = product.ServiceType,
                            ItemCategoryType = product.ItemCategoryType,
                            TaxClassificationName = product.TaxClassificationRef?.name,
                            TaxClassificationId = product.TaxClassificationRef?.Value != null ? Convert.ToString(product.TaxClassificationRef?.Value) : string.Empty,
                            UQCDisplayText = product.UQCDisplayText,
                            UQCId = product.UQCId,
                            ClassName = product.ClassRef?.name,
                            ClassId = product.ClassRef?.Value != null ? Convert.ToString(product.ClassRef?.Value) : string.Empty,
                            Source = product.Source,
                            QuickBookProductId = product.Id,
                            CreatedDate = DateTime.Now
                        };

                        db.ItemCodeQB.Add(itemCode);
                        count++;

                        if (count % batchSize == 0)
                        {
                            db.SaveChanges();
                            count = 0;
                        }
                    }

                    if (count > 0) // Save any remaining records
                    {
                        db.SaveChanges();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"Error in SaveBulkProductData: {ex}");
                    throw;
                }
            }
        }

        private void SaveBulkProductDataWithUS(List<Intuit.Ipp.Data.Item> itemList)
        {
            var itemListJson = itemList != null
        ? System.Text.Json.JsonSerializer.Serialize(itemList)
        : "null";

            _logger.LogInformation(
                "SaveBulkProductDataWithUS request parameter: {ItemList}",
                itemListJson

            );
            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();
                foreach (var item in itemList)
                {
                    var itemCode = new ItemCode
                    {
                        ItemCodeId = Guid.NewGuid(),
                        ItemCodeName = item?.Name ?? string.Empty,
                        ItemDescription = item?.FullyQualifiedName ?? string.Empty,
                        StockedItems = "Yes",
                        SerialNumber = "Yes",
                        Status = (int)StatusEnum.Active,
                        ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                        IsTaxable = item?.Taxable ?? false,
                        IsCustomerRate = true,
                        ItemClassId = item?.ClassRef != null ? GetItemClassId(item.ClassRef.name) : 0,
                        GLCodeIdIncome = item?.IncomeAccountRef != null ? GetGlCodeIdByName(item.IncomeAccountRef.Value).Value : Guid.Empty,
                        GLCodeIdExpense = item?.ExpenseAccountRef != null ? GetGlCodeIdByName(item.ExpenseAccountRef.Value).Value : Guid.Empty,
                        ClassRefName = item?.IncomeAccountRef?.name,
                        ClassRefValue = item?.IncomeAccountRef?.Value,
                        CreatedDate = item?.MetaData?.CreateTime ?? DateTime.MinValue,
                        CreatedBy = userId,
                        QuickBookId = item?.Id ?? string.Empty,
                        SyncToken = item?.SyncToken ?? string.Empty,
                        Type = (int)item.Type,
                        ParentRefName = item.ParentRef?.name,
                        ParentRefType = item.ParentRef?.type,
                        ParentRefValue = item.ParentRef?.Value
                    };
                    db.ItemCode.Add(itemCode);
                }

                db.SaveChanges();

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SaveBulkProductData: {ex}");
                throw;
            }
        }

        private void SaveBulkProductDataUpdate(List<Intuit.Ipp.Data.Item> itemList)
        {
            var itemListJson = itemList != null
        ? System.Text.Json.JsonSerializer.Serialize(itemList)
        : "null";

            _logger.LogInformation(
                "SaveBulkProductDataUpdate request parameter: {ItemList}",
                itemListJson
            );

            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();
                foreach (var item in itemList)
                {
                    var itemCode = db.ItemCode.FirstOrDefault(p => p.QuickBookId == item.Id);
                    if (itemCode != null)
                    {
                        itemCode.ItemCodeName = item.Sku;
                        itemCode.ItemName = item.Name;
                        itemCode.Type = (int)item.Type;
                        //itemCode.ParentRefName = item.ParentRef?.name;
                        //itemCode.ParentRefType = item.ParentRef?.type;
                        //itemCode.ParentRefValue = item.ParentRef?.Value;
                        db.ItemCode.Update(itemCode);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SaveBulkProductData: {ex}");
                throw;
            }
        }
        #endregion

        #region Sync Quick book Account
        public ApiResponseModel SyncQuickBookAccount()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var maxAccountId = db.AccountTypeMasterQB
                      .AsEnumerable()
                      .Where(invoice => int.TryParse(invoice.QuickBooksId, out _))
                      .Select(invoice => int.Parse(invoice.QuickBooksId))
                      .DefaultIfEmpty(0)
                      .Max();
                    var allAccount = _quickBookHelper.GetAllAccount(servicecontext, maxAccountId);

                    var allAccountJson = JsonConvert.SerializeObject(allAccount);

                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                    string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_Accounts.json");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    System.IO.File.WriteAllText(filePath, allAccountJson);

                    if (allAccount != null)
                    {
                        SaveBulkAccountData(allAccount);
                    }
                    response.Message = "Quickbook accounts sync successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        private void SaveBulkAccountData(List<Account> accountList)
        {
            var accountListJson = accountList != null
        ? System.Text.Json.JsonSerializer.Serialize(accountList)
        : "null";

            _logger.LogInformation(
                "SaveBulkAccountData request parameter: {AccountList}",
                accountListJson
            );

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    int batchSize = 100;
                    int count = 0;

                    foreach (var account in accountList)
                    {
                        var accountType = new AccountTypeMasterQB
                        {
                            AccountId = Guid.NewGuid(),
                            Name = account.Name,
                            SubAccount = account.SubAccount,
                            ParentRefValue = account.ParentRef?.Value,
                            ParentRefName = account.ParentRef?.name,
                            Description = account.Description,
                            FullyQualifiedName = account.FullyQualifiedName,
                            Active = account.Active,
                            Classification = Convert.ToString(account.Classification),
                            AccountType = Convert.ToString(account.AccountType),
                            AccountSubType = account.AccountSubType,
                            AcctNum = account.AcctNum,
                            CurrentBalance = Convert.ToDecimal(account.CurrentBalance),
                            CurrentBalanceWithSubAccounts = Convert.ToDecimal(account.CurrentBalanceWithSubAccounts),
                            CurrencyRefValue = account.CurrencyRef?.Value,
                            CurrencyRefName = account.CurrencyRef?.name,
                            Domain = account.domain,
                            Sparse = account.sparse,
                            QuickBooksId = account.Id,
                            SyncToken = account.SyncToken,
                            CreateTime = account.MetaData?.CreateTime,
                            LastUpdatedTime = account.MetaData?.LastUpdatedTime,
                        };

                        db.AccountTypeMasterQB.Add(accountType);
                        count++;

                        if (count % batchSize == 0)
                        {
                            db.SaveChanges();
                            count = 0;
                        }
                    }

                    if (count > 0) // Save any remaining records
                    {
                        db.SaveChanges();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"Error in SaveBulkAccountData: {ex}");
                    throw;
                }
            }
        }

        public ApiResponseModel SyncQuickBookGlCodeUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    //var quickBookUser = _quickBookHelper.GetAllUserBatches(servicecontext, DateTime.Now);
                    //var jsonstringUser = JsonConvert.SerializeObject(quickBookUser);

                    //var quickBookVendors = _quickBookHelper.GetAllVendorBatches(servicecontext, DateTime.Now);

                    //var jsonstring = JsonConvert.SerializeObject(quickBookVendors);

                    var createdDates = db.EquipmentGLCode
                    .Where(p => p.QuickBookId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Min()
                        : DateTime.Now; // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookGlCode = _quickBookHelper.GetAllGLCodeBatches(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookGlCode.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (quickBookGlCode.Count == 0)
                            break;
                        //GetAllPayment

                        //var allProductJson = JsonConvert.SerializeObject(quickBookInvoices);

                        //var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                        //string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_Invoice.json");
                        //if (!Directory.Exists(folderPath))
                        //{
                        //    Directory.CreateDirectory(folderPath);
                        //}
                        //System.IO.File.WriteAllText(filePath, allProductJson);
                        if (quickBookGlCode != null)
                        {
                            SaveSuncGLCodeWithUs(quickBookGlCode);
                            response.Message = "Quickbook GLCode sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookGlCodeUpdateUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }

                    //var quickBookUser = _quickBookHelper.GetAllUserBatches(servicecontext, DateTime.Now);
                    //var jsonstringUser = JsonConvert.SerializeObject(quickBookUser);

                    //var quickBookVendors = _quickBookHelper.GetAllVendorBatches(servicecontext, DateTime.Now);

                    //var jsonstring = JsonConvert.SerializeObject(quickBookVendors);

                    var createdDates = db.EquipmentGLCode
                    .Where(p => p.QuickBookId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Min()
                        : DateTime.Now; // Handle empty collection
                    minCreatedDate = DateTime.Now;
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookGlCode = _quickBookHelper.GetAllGLCodeBatches(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookGlCode.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();
                        //_logger.LogInformation($"QuickbookRepository SyncQuickBookInvoiceWithUs - {JsonConvert.SerializeObject(quickBookGlCode)}");
                        if (quickBookGlCode.Count == 0)
                            break;
                        //GetAllPayment

                        //var allProductJson = JsonConvert.SerializeObject(quickBookInvoices);

                        //var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                        //string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_Invoice.json");
                        //if (!Directory.Exists(folderPath))
                        //{
                        //    Directory.CreateDirectory(folderPath);
                        //}
                        //System.IO.File.WriteAllText(filePath, allProductJson);
                        if (quickBookGlCode != null)
                        {
                            UpdateSyncGLCodeWithUs(quickBookGlCode);
                            response.Message = "Quickbook GLCode sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookVendorUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var createdDates = db.VendorMaster
                    .Where(p => p.QuickBookId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Min()
                        : DateTime.Now; // Handle empty collection
                    minCreatedDate = DateTime.Now;
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookVendor = _quickBookHelper.GetAllVendorBatches(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookVendor.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (quickBookVendor.Count == 0)
                            break;
                        if (quickBookVendor != null)
                        {
                            SaveSyncVendorWithUs(quickBookVendor);
                            response.Message = "Quickbook Vendor sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookVendorUs - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookUserUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var createdDates = db.QuickBookEmployee
                    .Where(p => p.QuickBooksEmployeeId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Min()
                        : DateTime.Now; // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookEmployee = _quickBookHelper.GetAllEmployeeBatches(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookEmployee.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (quickBookEmployee.Count == 0)
                            break;
                        if (quickBookEmployee != null)
                        {
                            SaveSyncUserWithUs(quickBookEmployee);
                            response.Message = "Quickbook User sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookUserUs - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookExpenseAttachmentUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var createdDates = db.ExpenseReceipts
                    .Where(p => p.QuickBookId != null)
                    .Select(invoice => invoice.CreatedDate.Value)
                    .ToList(); // Bring data into memory

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Min()
                        : DateTime.Now; // Handle empty collection
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookExpenseAttchment = _quickBookHelper.GetAllExpenseAttachements(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookExpenseAttchment.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (quickBookExpenseAttchment.Count == 0)
                            break;
                        if (quickBookExpenseAttchment != null)
                        {
                            SaveSyncExpenseAttachment(quickBookExpenseAttchment);
                            response.Message = "Quickbook Expense Attchements sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookExpenseAttachmentUs - {ex}");
                return null;
            }
            return response;
        }

        private void SaveSuncGLCodeWithUs(List<Account> accountList)
        {
            var accountListJson = accountList != null
        ? System.Text.Json.JsonSerializer.Serialize(accountList)
        : "null";

            _logger.LogInformation(
                "SaveSuncGLCodeWithUs request parameter: {AccountList}",
                accountListJson
            );
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var userId = (from a in db.Users
                                  join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                  join r in db.Role on ur.RoleId equals r.RoleId
                                  where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                  select a.ID).FirstOrDefault();
                    foreach (var item in accountList)
                    {
                        var equipmentGLCode = new EquipmentGLCode
                        {
                            EquipmentGLCodeId = Guid.NewGuid(),
                            CreatedBy = userId,
                            CreatedDate = item.MetaData.CreateTime.ToPacificTime()
                        };
                        equipmentGLCode.GLCode = item.AcctNum != null ? item.AcctNum : item.Name;
                        equipmentGLCode.GLName = item.Name;
                        equipmentGLCode.AccountTypeId = GetAccountTypeId(Convert.ToString(item.AccountType));
                        equipmentGLCode.AccountDetailTypeId = GetAccountDetailTypeId(Convert.ToString(item.AccountSubType));
                        equipmentGLCode.Note = item.Description;
                        equipmentGLCode.IsSubGLCode = item.SubAccount;
                        equipmentGLCode.QuickBookId = item.Id;
                        equipmentGLCode.ParentRefId = item.ParentRef?.Value;
                        equipmentGLCode.SyncToken = item.SyncToken;
                        equipmentGLCode.Status = (int)StatusEnum.Active;
                        db.EquipmentGLCode.Add(equipmentGLCode);
                    }
                    db.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private void UpdateSyncGLCodeWithUs(List<Account> accountList)
        {
            var accountListJson = accountList != null
       ? System.Text.Json.JsonSerializer.Serialize(accountList)
       : "null";

            _logger.LogInformation(
                "UpdateSyncGLCodeWithUs request parameter: {AccountList}",
                accountListJson
            );

            try
            {
                foreach (var item in accountList)
                {
                    var equipmentGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.QuickBookId == item.Id);
                    if (equipmentGLCode != null)
                    {
                        equipmentGLCode.AccountType = Convert.ToString(item.AccountType);
                        equipmentGLCode.AccountSubType = Convert.ToString(item.AccountSubType);
                        equipmentGLCode.AccountTypeId = GetAccountTypeId(Convert.ToString(item.AccountType));
                        equipmentGLCode.AccountDetailTypeId = GetAccountDetailTypeId(Convert.ToString(item.AccountSubType));
                        db.EquipmentGLCode.Update(equipmentGLCode);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }

        }

        private void SaveSyncVendorWithUs(List<Vendor> vendors)
        {
            var vendorsJson = vendors != null
        ? System.Text.Json.JsonSerializer.Serialize(vendors)
        : "null";

            _logger.LogInformation(
                "SaveSyncVendorWithUs request parameter: {Vendors}",
                vendorsJson
            );

            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();
                foreach (var item in vendors)
                {
                    var existVendor = db.VendorMaster.FirstOrDefault(p => p.VendorName == item.DisplayName);
                    if (existVendor == null)
                    {
                        var vendorMaster = new VendorMaster
                        {
                            CreatedBy = userId,
                            CreatedDate = item.MetaData.CreateTime.ToPacificTime(),
                            UpdatedDate = item.MetaData.LastUpdatedTime.ToPacificTime()
                        };
                        vendorMaster.VendorID = item.AcctNum != null ? item.AcctNum : string.Empty;
                        vendorMaster.VendorName = item.DisplayName ?? string.Empty;
                        vendorMaster.CompanyName = item.CompanyName;
                        vendorMaster.ContactName = item.ContactName;
                        vendorMaster.Note = item.Notes;
                        vendorMaster.Email = item.PrimaryEmailAddr?.Address ?? string.Empty;
                        vendorMaster.Web = item.WebAddr?.URI;
                        vendorMaster.Phone1 = item.PrimaryPhone?.FreeFormNumber;
                        vendorMaster.Phone2 = item.AlternatePhone?.FreeFormNumber;
                        vendorMaster.BillingAddress = item.BillAddr != null ? $" {item.BillAddr.Line1} {item.BillAddr.Line2} {item.BillAddr.Line3} {item.BillAddr.Line4} {item.BillAddr.City} {item.BillAddr.CountrySubDivisionCode} {item.BillAddr.Country} {item.BillAddr.PostalCode} " : "";
                        vendorMaster.QbBalance = item.Balance;
                        vendorMaster.QbBillAddrId = item?.BillAddr?.Id;
                        vendorMaster.QbBillAddrLine1 = item?.BillAddr?.Line1;
                        vendorMaster.QbBillAddrCity = item?.BillAddr?.City;
                        vendorMaster.QbBillAddrCountrySubDivisionCode = item?.BillAddr?.CountrySubDivisionCode;
                        vendorMaster.QbBillAddrPostalCode = item?.BillAddr?.PostalCode;
                        vendorMaster.QbBillAddrLat = item?.BillAddr?.Lat;
                        vendorMaster.QbBillAddrLong = item?.BillAddr?.Long;
                        vendorMaster.QbVendor1099 = item.Vendor1099;
                        vendorMaster.QbCurrencyRefValue = item.CurrencyRef?.Value;
                        vendorMaster.QbCurrencyRefName = item.CurrencyRef?.name;
                        vendorMaster.QbFamilyName = item.FamilyName;
                        vendorMaster.QbCompanyName = item.CompanyName;
                        vendorMaster.QbDisplayName = item.DisplayName;
                        vendorMaster.QbPrintOnCheckName = item.PrintOnCheckName;
                        vendorMaster.QuickBookId = item.Id;
                        vendorMaster.SyncToken = item.SyncToken;
                        vendorMaster.Status = (int)StatusEnum.Active;
                        db.VendorMaster.Add(vendorMaster);
                    }
                    else
                    {
                        existVendor.QuickBookId = item.Id;
                        existVendor.SyncToken = item.SyncToken;
                        existVendor.QbBalance = item.Balance;
                        existVendor.QbBillAddrId = item?.BillAddr?.Id;
                        existVendor.QbBillAddrLine1 = item?.BillAddr?.Line1;
                        existVendor.QbBillAddrCity = item?.BillAddr?.City;
                        existVendor.QbBillAddrCountrySubDivisionCode = item?.BillAddr?.CountrySubDivisionCode;
                        existVendor.QbBillAddrPostalCode = item?.BillAddr?.PostalCode;
                        existVendor.QbBillAddrLat = item?.BillAddr?.Lat;
                        existVendor.QbBillAddrLong = item?.BillAddr?.Long;
                        existVendor.QbVendor1099 = item.Vendor1099;
                        existVendor.QbCurrencyRefValue = item.CurrencyRef?.Value;
                        existVendor.QbCurrencyRefName = item.CurrencyRef?.name;
                        existVendor.QbFamilyName = item.FamilyName;
                        existVendor.QbCompanyName = item.CompanyName;
                        existVendor.QbDisplayName = item.DisplayName;
                        existVendor.QbPrintOnCheckName = item.PrintOnCheckName;
                        existVendor.CreatedDate = item.MetaData.CreateTime.ToPacificTime();
                        existVendor.UpdatedDate = item.MetaData.LastUpdatedTime.ToPacificTime();
                        db.VendorMaster.Update(existVendor);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SaveSyncUserWithUs(List<Intuit.Ipp.Data.Employee> employees)
        {
            var employeesJson = employees != null
        ? System.Text.Json.JsonSerializer.Serialize(employees)
        : "null";

            _logger.LogInformation(
                "SaveSyncUserWithUs request parameter: {Employees}",
                employeesJson
            );

            try
            {
                var userId = (from a in db.Users
                              join ur in db.UserRoleMapping on a.ID equals ur.UserId
                              join r in db.Role on ur.RoleId equals r.RoleId
                              where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                              select a.ID).FirstOrDefault();
                foreach (var item in employees)
                {
                    var quickBookEmployee = new QuickBookEmployee
                    {
                        EmployeeId = Guid.NewGuid(),
                        CreatedBy = userId,
                        CreatedDate = item.MetaData.CreateTime.ToPacificTime(),
                        UpdatedDate = item.MetaData.LastUpdatedTime.ToPacificTime()
                    };
                    quickBookEmployee.QuickBooksEmployeeId = item?.Id;
                    quickBookEmployee.DisplayName = item?.DisplayName;
                    quickBookEmployee.GivenName = item?.GivenName;
                    quickBookEmployee.MiddleName = item?.MiddleName;
                    quickBookEmployee.FamilyName = item?.FamilyName;
                    quickBookEmployee.Suffix = item?.Suffix;
                    quickBookEmployee.Title = item?.Title;
                    quickBookEmployee.SSN = item?.SSN;
                    quickBookEmployee.BirthDate = item?.BirthDate == DateTime.MinValue ? (DateTime?)null : item?.BirthDate;
                    quickBookEmployee.Gender = Convert.ToString(item?.Gender);
                    quickBookEmployee.HireDate = item?.HiredDate == DateTime.MinValue ? (DateTime?)null : item?.HiredDate;
                    quickBookEmployee.ReleasedDate = item?.ReleasedDate == DateTime.MinValue ? (DateTime?)null : item?.ReleasedDate;
                    quickBookEmployee.Active = item.Active;
                    quickBookEmployee.PrimaryPhone = item.PrimaryPhone?.FreeFormNumber;
                    quickBookEmployee.MobilePhone = item.Mobile?.FreeFormNumber;
                    quickBookEmployee.AddressLine1 = item.PrimaryAddr?.Line1;
                    quickBookEmployee.City = item.PrimaryAddr?.City;
                    quickBookEmployee.Email = item.PrimaryEmailAddr?.Address;
                    quickBookEmployee.Country = item.PrimaryAddr?.Country;
                    quickBookEmployee.PostalCode = item.PrimaryAddr?.PostalCode;
                    db.QuickBookEmployee.Add(quickBookEmployee);
                }
                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SaveSyncExpenseAttachment(List<Attachable> attachables)
        {
            var attachablesJson = attachables != null
        ? System.Text.Json.JsonSerializer.Serialize(attachables)
        : "null";

            _logger.LogInformation(
                "SaveSyncExpenseAttachment request parameter: {Attachables}",
                attachablesJson
            );
            try
            {
                SaveDoc doc = new SaveDoc();
                foreach (var attachable in attachables)
                {
                    if (attachable.AttachableRef != null && attachable.AttachableRef.Any(refItem => refItem.EntityRef.type == "Purchase"))
                    {
                        var expenseRef = attachable.AttachableRef.FirstOrDefault(refItem => refItem.EntityRef.type == "Purchase");

                        if (expenseRef != null)
                        {
                            var expense = db.Expense.FirstOrDefault(p => p.QuickBookId == expenseRef.EntityRef.Value);
                            if (expense != null)
                            {
                                var existAttachement = db.ExpenseReceipts.FirstOrDefault(p => p.QuickBookId == attachable.Id);
                                if (existAttachement == null)
                                {
                                    var attachmentBase64 = DownloadAttachmentAsBase64(attachable.TempDownloadUri);
                                    if (!string.IsNullOrEmpty(attachmentBase64))
                                    {
                                        string name = Guid.NewGuid().ToString();
                                        string savedImageName = doc.SaveImage(attachmentBase64, ImageTypeEnum.ExpenseDocument, name, _hostingEnvironment, ImageSendType.Base64);

                                        var document = new ExpenseReceipts
                                        {
                                            ExpenseId = expense.ExpenseId,
                                            FileName = savedImageName,
                                            OriginalFileName = attachable.FileName,
                                            QuickBookId = attachable.Id,
                                            SyncToken = attachable.SyncToken,
                                            CreatedDate = attachable.MetaData.CreateTime.ToPacificTime(),
                                            UpdatedDate = attachable.MetaData.LastUpdatedTime.ToPacificTime(),
                                        };

                                        db.ExpenseReceipts.Add(document);
                                    }
                                }
                            }
                        }
                    }
                }
                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Guid? GetAccountTypeId(string name)
        {
            _logger.LogInformation(
    "GetAccountTypeId request parameter: {Name}",
    name ?? "null"
);

            if (!string.IsNullOrWhiteSpace(name))
            {
                string processedName = name.Replace(" ", "").ToLower();

                var accountId = db.AccountTypeMaster
                    .Where(p => p.AccountSystemName.Replace(" ", "").ToLower() == processedName)
                    .Select(p => p.AccountTypeId)
                    .FirstOrDefault();

                return accountId;
            }
            return null;
        }

        public Guid? GetAccountDetailTypeId(string name)
        {
            _logger.LogInformation(
       "GetAccountDetailTypeId request parameter: {Name}",
       name ?? "null"
   );

            if (!string.IsNullOrWhiteSpace(name))
            {
                var accountId = db.AccountDetailTypeMaster
                    .Where(p => p.AccountDetailTypeName.ToLower().Contains(name.ToLower()))
                    .FirstOrDefault()?.AccountDetailTypeId;
                if (accountId != null)
                    return accountId;
                return null;
            }
            return null;
        }
        #endregion

        #region Sync Quick book Account
        public ApiResponseModel SyncQuickBookCustomer()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var maxCustomerId = db.CustomerQB
                      .AsEnumerable()
                      .Where(invoice => int.TryParse(invoice.QuickBookId, out _))
                      .Select(invoice => int.Parse(invoice.QuickBookId))
                      .DefaultIfEmpty(0)
                      .Max();
                    var allCustomer = _quickBookHelper.GetAllCustomer(servicecontext, maxCustomerId);

                    var allCustomerJson = JsonConvert.SerializeObject(allCustomer);

                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                    string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_Customers.json");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    System.IO.File.WriteAllText(filePath, allCustomerJson);

                    if (allCustomer != null)
                    {
                        SaveBulkCustomerData(allCustomer);
                    }
                    response.Message = "Quickbook customers sync successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookCustomerUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var maxCustomerId = db.Customer
                      .AsEnumerable()
                      .Where(invoice => int.TryParse(invoice.QuickBookId, out _))
                      .Select(invoice => int.Parse(invoice.QuickBookId))
                      .DefaultIfEmpty(0)
                      .Max();
                    var allCustomer = _quickBookHelper.GetAllCustomer(servicecontext, maxCustomerId);

                    var allCustomerJson = JsonConvert.SerializeObject(allCustomer);

                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                    string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_Customers.json");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    System.IO.File.WriteAllText(filePath, allCustomerJson);

                    if (allCustomer != null)
                    {
                        SaveBulkCustomerDataWithUs(allCustomer);
                    }
                    response.Message = "Quickbook customers sync successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }


        private void SaveBulkCustomerData(List<Intuit.Ipp.Data.Customer> customerList)
        {
            var customerListJson = customerList != null
        ? System.Text.Json.JsonSerializer.Serialize(customerList)
        : "null";

            _logger.LogInformation(
                "SaveBulkCustomerData request parameter: {CustomerList}",
                customerListJson
            );

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    int batchSize = 100;
                    int count = 0;

                    foreach (var customer in customerList)
                    {
                        var customertb = new CustomerQB
                        {
                            CustomerName = customer.FullyQualifiedName,
                            Phone = customer.Mobile?.FreeFormNumber,
                            Email = customer.PrimaryEmailAddr?.Address,
                            Description = customer.Notes,
                            Address = customer.BillAddr?.Line1,
                            ZipCode = customer.BillAddr?.PostalCode,
                            FaxNumber = customer.Fax?.FreeFormNumber,
                            Taxable = customer.Taxable,
                            BillAddrId = Convert.ToInt32(customer.BillAddr?.Id),
                            BillAddrLine1 = Convert.ToString(customer.BillAddr?.Line1),
                            BillAddrLine2 = Convert.ToString(customer.BillAddr?.Line2),
                            BillAddrLine3 = Convert.ToString(customer.BillAddr?.Line3),
                            BillAddrLine4 = Convert.ToString(customer.BillAddr?.Line4),
                            BillAddrLine5 = Convert.ToString(customer.BillAddr?.Line5),
                            BillAddrCity = Convert.ToString(customer.BillAddr?.City),
                            BillAddrCountry = Convert.ToString(customer.BillAddr?.Country),
                            BillAddrCountryCode = Convert.ToString(customer.BillAddr?.CountryCode),
                            BillAddrCounty = Convert.ToString(customer.BillAddr?.County),
                            BillAddrCountrySubDivisionCode = Convert.ToString(customer.BillAddr?.CountrySubDivisionCode),
                            BillAddrPostalCode = Convert.ToString(customer.BillAddr?.PostalCode),
                            BillAddrPostalCodeSuffix = Convert.ToString(customer.BillAddr?.PostalCodeSuffix),
                            BillAddrLat = Convert.ToString(customer.BillAddr?.Lat),
                            BillAddrLong = Convert.ToString(customer.BillAddr?.Long),
                            BillAddrTag = Convert.ToString(customer.BillAddr?.Tag),
                            BillAddrNote = Convert.ToString(customer.BillAddr?.Note),
                            ShipAddrId = Convert.ToInt32(customer.ShipAddr?.Id),
                            ShipAddrLine1 = Convert.ToString(customer.ShipAddr?.Line1),
                            ShipAddrLine2 = Convert.ToString(customer.ShipAddr?.Line2),
                            ShipAddrLine3 = Convert.ToString(customer.ShipAddr?.Line3),
                            ShipAddrLine4 = Convert.ToString(customer.ShipAddr?.Line4),
                            ShipAddrLine5 = Convert.ToString(customer.ShipAddr?.Line5),
                            ShipAddrCity = Convert.ToString(customer.ShipAddr?.City),
                            ShipAddrCountry = Convert.ToString(customer.ShipAddr?.Country),
                            ShipAddrCountryCode = Convert.ToString(customer.ShipAddr?.CountryCode),
                            ShipAddrCounty = Convert.ToString(customer.ShipAddr?.County),
                            ShipAddrCountrySubDivisionCode = Convert.ToString(customer.ShipAddr?.CountrySubDivisionCode),
                            ShipAddrPostalCode = Convert.ToString(customer.ShipAddr?.PostalCode),
                            ShipAddrPostalCodeSuffix = Convert.ToString(customer.ShipAddr?.PostalCodeSuffix),
                            ShipAddrLat = Convert.ToString(customer.ShipAddr?.Lat),
                            ShipAddrLong = Convert.ToString(customer.ShipAddr?.Long),
                            ShipAddrTag = Convert.ToString(customer.ShipAddr?.Tag),
                            ShipAddrNote = Convert.ToString(customer.ShipAddr?.Note),
                            OtherAddrId = Convert.ToInt32(customer.OtherAddr?.FirstOrDefault().Id),
                            OtherAddrLine1 = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.Line1),
                            OtherAddrLine2 = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.Line2),
                            OtherAddrLine3 = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.Line3),
                            OtherAddrLine4 = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.Line4),
                            OtherAddrLine5 = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.Line5),
                            OtherAddrCity = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.City),
                            OtherAddrCountry = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.Country),
                            OtherAddrCountryCode = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.CountryCode),
                            OtherAddrCounty = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.County),
                            OtherAddrCountrySubDivisionCode = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.CountrySubDivisionCode),
                            OtherAddrPostalCode = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.PostalCode),
                            OtherAddrPostalCodeSuffix = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.PostalCodeSuffix),
                            OtherAddrLat = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.Lat),
                            OtherAddrLong = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.Long),
                            OtherAddrTag = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.Tag),
                            OtherAddrNote = Convert.ToString(customer.OtherAddr?.FirstOrDefault()?.Note),
                            ContactName = customer.ContactName,
                            AltContactName = customer.AltContactName,
                            Notes = customer.Notes,
                            Job = customer.Job,
                            BillWithParent = customer.BillWithParent,
                            RootCustomerName = customer.RootCustomerRef?.name,
                            RootCustomerId = customer.RootCustomerRef?.Value,
                            ParentName = customer.ParentRef?.name,
                            ParentId = customer.ParentRef?.Value,
                            CustomerTypeName = customer.CustomerTypeRef?.name,
                            CustomerTypeId = customer.CustomerTypeRef?.Value,
                            SalesTermName = customer.SalesTermRef?.name,
                            SalesTermId = customer.SalesTermRef?.Value,
                            SalesRepName = customer.SalesRepRef?.name,
                            SalesRepId = customer.SalesRepRef?.Value,
                            PriceLevelName = customer.PriceLevelRef?.name,
                            PriceLevelId = customer.PriceLevelRef?.Value,
                            Balance = customer.Balance,
                            BalanceWithJobs = customer.BalanceWithJobs,
                            AcctNum = customer.AcctNum,
                            CurrencyName = customer.CurrencyRef?.name,
                            CurrencyId = customer.CurrencyRef?.Value,
                            PreferredDeliveryMethod = customer.PreferredDeliveryMethod,
                            ResaleNum = customer.ResaleNum,
                            SecondaryTaxIdentifier = customer.SecondaryTaxIdentifier,
                            ARAccountName = customer.ARAccountRef?.name,
                            ARAccountId = customer.ARAccountRef?.Value,
                            PrimaryTaxIdentifier = customer.PrimaryTaxIdentifier,
                            TaxExemptionReasonId = customer.TaxExemptionReasonId,
                            IsProject = customer.IsProject,
                            BusinessNumber = customer.BusinessNumber,
                            GSTRegistrationType = customer.GSTRegistrationType,
                            ClientCompanyId = customer.ClientCompanyId,
                            ClientEntityId = customer.ClientEntityId,
                            Source = customer.Source,
                            TaxRegime = customer.TaxRegime,
                            GivenName = customer.GivenName,
                            GSTIN = customer.GSTIN,
                            MiddleName = customer.MiddleName,
                            FamilyName = customer.FamilyName,
                            Suffix = customer.Suffix,
                            FullyQualifiedName = customer.FullyQualifiedName,
                            CompanyName = customer.CompanyName,
                            DisplayName = customer.DisplayName,
                            PrintOnCheckName = customer.PrintOnCheckName,
                            UserId = customer.UserId,
                            Active = customer.Active,
                            V4IDPseudonym = customer.V4IDPseudonym,
                            PrimaryPhoneId = customer.PrimaryPhone?.Id,
                            PrimaryPhoneNo = customer.PrimaryPhone?.FreeFormNumber,
                            AlternatePhoneId = customer.AlternatePhone?.Id,
                            AlternatePhoneNo = customer.AlternatePhone?.FreeFormNumber,
                            WebAddr = customer.WebAddr?.URI,
                            DefaultTaxCodeName = customer.DefaultTaxCodeRef?.name,
                            DefaultTaxCodeId = customer.DefaultTaxCodeRef?.Value,
                            QuickBookId = customer.Id
                        };

                        db.CustomerQB.Add(customertb);
                        count++;

                        if (count % batchSize == 0)
                        {
                            db.SaveChanges();
                            count = 0;
                        }
                    }

                    if (count > 0) // Save any remaining records
                    {
                        db.SaveChanges();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"Error in SaveBulkAccountData: {ex}");
                    throw;
                }
            }
        }

        private void SaveBulkCustomerDataWithUs(List<Intuit.Ipp.Data.Customer> customerList)
        {
            var customerListJson = customerList != null
        ? System.Text.Json.JsonSerializer.Serialize(customerList)
        : "null";

            _logger.LogInformation(
                "SaveBulkCustomerDataWithUs request parameter: {CustomerList}",
                customerListJson
            );

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    int batchSize = 100;
                    int count = 0;
                    var userId = (from a in db.Users
                                  join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                  join r in db.Role on ur.RoleId equals r.RoleId
                                  where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                  select a.ID).FirstOrDefault();

                    foreach (var customer in customerList)
                    {
                        var customertb = new Common.DBModels.Customer
                        {
                            CustomerName = customer.FullyQualifiedName,
                            Phone = customer.Mobile?.FreeFormNumber,
                            Email = customer.PrimaryEmailAddr?.Address,
                            FaxNumber = customer.Fax?.FreeFormNumber,
                            Description = customer.Notes,
                            Address = customer.BillAddr != null ? $"{customer.BillAddr.Line1} {customer.BillAddr.Line2} {customer.BillAddr.Line3} {customer.BillAddr.Line4}" : "",
                            ZipCode = customer.BillAddr?.PostalCode,
                            Status = (int)StatusEnum.Active,
                            InvoiceFileTypeId = 1,
                            QuickBookId = customer.Id,
                            ISExceptional = false,
                            CreatedDate = customer.MetaData.CreateTime.ToPacificTime(),
                            UpdatedDate = customer.MetaData.LastUpdatedTime.ToPacificTime(),
                            CreatedBy = userId,
                        };

                        db.Customer.Add(customertb);
                        count++;

                        if (count % batchSize == 0)
                        {
                            db.SaveChanges();
                            count = 0;
                        }
                    }

                    if (count > 0) // Save any remaining records
                    {
                        db.SaveChanges();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"Error in SaveBulkAccountData: {ex}");
                    throw;
                }
            }
        }
        #endregion


        #region Sync Quick Book Payments
        public ApiResponseModel SyncQuickBookPayment()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var maxPaymentId = db.PaymentQB
                      .AsEnumerable()
                      .Where(invoice => int.TryParse(invoice.QuickBooksId, out _))
                      .Select(invoice => int.Parse(invoice.QuickBooksId))
                      .DefaultIfEmpty(0)
                      .Max();


                    var allPayments = _quickBookHelper.GetAllPayment(servicecontext, maxPaymentId);

                    var allmaxPaymentJson = JsonConvert.SerializeObject(allPayments);

                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                    string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_Payment.json");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    System.IO.File.WriteAllText(filePath, allmaxPaymentJson);

                    if (allPayments != null)
                    {
                        SaveBulkPaymentData(allPayments);
                    }
                    response.Message = "Quickbook payments sync successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        private void SaveBulkPaymentData(List<Intuit.Ipp.Data.Payment> paymentList)
        {
            var paymentListJson = paymentList != null
        ? System.Text.Json.JsonSerializer.Serialize(paymentList)
        : "null";

            _logger.LogInformation(
                "SaveBulkPaymentData request parameter: {PaymentList}",
                paymentListJson
            );

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    int batchSize = 100;
                    int count = 0;

                    foreach (var payment in paymentList)
                    {
                        var paymentQB = new PaymentQB
                        {
                            TransactionId = Guid.NewGuid(),
                            QuickBooksId = payment.Id,
                            CustomerName = payment.CustomerRef?.name,
                            CustomerRefValue = payment.CustomerRef?.Value,
                            RemitToRef = payment.RemitToRef != null ? payment.RemitToRef.Value : string.Empty,
                            ARAccountRef = payment.ARAccountRef?.Value ?? "",
                            DepositToAccountRef = payment.DepositToAccountRef?.Value ?? "",
                            PaymentMethodRef = payment.PaymentMethodRef?.Value ?? "",
                            PaymentRefNum = payment.PaymentRefNum,
                            TotalAmt = payment.TotalAmt,
                            UnappliedAmt = payment.UnappliedAmt,
                            ProcessPayment = payment.ProcessPayment,
                            DocNumber = payment.DocNumber,
                            TxnDate = payment.TxnDate,
                            CurrencyName = payment.CurrencyRef?.name ?? "",
                            CurrencyValue = payment.CurrencyRef?.Value ?? "",
                            PrivateNote = payment.PrivateNote,
                            TxnStatus = payment.TxnStatus,
                            SyncToken = payment.SyncToken,
                            CreateTime = payment.MetaData?.CreateTime,
                            LastUpdatedTime = payment.MetaData?.LastUpdatedTime,
                            Domain = payment.domain,
                            Sparse = payment.sparse
                        };

                        db.PaymentQB.Add(paymentQB);
                        if (payment.Line != null)
                        {
                            foreach (var line in payment.Line)
                            {
                                var paymentDetail = new PaymentDetailQB
                                {
                                    LineId = Guid.NewGuid(),
                                    TransactionId = paymentQB.TransactionId, // Foreign key reference
                                    LineNum = Convert.ToInt32(line.LineNum ?? "0"),
                                    Description = line.Description,
                                    Amount = line.Amount,
                                    TxnId = line.LinkedTxn?.FirstOrDefault()?.TxnId,
                                    TxnType = line.LinkedTxn?.FirstOrDefault()?.TxnType,
                                    TxnLineId = line.LinkedTxn?.FirstOrDefault()?.TxnLineId,
                                    txnOpenBalance = decimal.TryParse(line.LineEx?.Any?.FirstOrDefault(n => n.Name == "txnOpenBalance")?.Value, out var openBalance) ? openBalance : 0,
                                    txnReferenceNumber = line.LineEx?.Any?.FirstOrDefault(n => n.Name == "txnReferenceNumber")?.Value ?? ""
                                };

                                db.PaymentDetailQB.Add(paymentDetail);
                            }
                        }

                        count++;

                        if (count % batchSize == 0)
                        {
                            db.SaveChanges();
                            count = 0;
                        }
                    }

                    if (count > 0) // Save any remaining records
                    {
                        db.SaveChanges();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"Error in SaveBulkPaymentData: {ex}");
                    throw;
                }
            }
        }

        #endregion

        #region Sync Quick Book Expense
        public ApiResponseModel SyncQuickBookExpense()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var maxExpensesId = db.ExpensesQB
                      .AsEnumerable()
                      .Where(invoice => int.TryParse(invoice.QuickBookId, out _))
                      .Select(invoice => int.Parse(invoice.QuickBookId))
                      .DefaultIfEmpty(0)
                      .Max();

                    var allExpenses = _quickBookHelper.GetAllPurchase(servicecontext, maxExpensesId);

                    var allExpensesJson = JsonConvert.SerializeObject(allExpenses);

                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                    string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_Expenses.json");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    System.IO.File.WriteAllText(filePath, allExpensesJson);

                    if (allExpenses != null)
                    {
                        SaveBulkExpenseData(allExpenses);
                    }
                    response.Message = "Quickbook expense sync successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookExpense - {ex}");
                return null;
            }
            return response;
        }

        public ApiResponseModel SyncQuickBookExpenseWithUs()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var createdDates = db.Expense
                    .Where(p => p.QuickBookId != null)
                    .Select(invoice => invoice.CreatedDate)
                    .ToList();

                    var minCreatedDate = createdDates.Any()
                        ? createdDates.Min()
                        : DateTime.Now;
                    while (true)
                    {
                        servicecontext = GetServiceContext(qbSetting);

                        var quickBookExpense = _quickBookHelper.GetAllExpense(servicecontext, minCreatedDate);
                        minCreatedDate = quickBookExpense.Select(p => p.MetaData.CreateTime).DefaultIfEmpty(DateTime.MinValue).Min();

                        if (quickBookExpense.Count == 0)
                            break;
                        if (quickBookExpense != null)
                        {
                            SaveBulkExpenseDataWithUs(quickBookExpense);
                            response.Message = "Quickbook Expense sync successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookExpenseWithUs - {ex}");
                return null;
            }
            return response;
        }

        private void SaveBulkExpenseData(List<Intuit.Ipp.Data.Purchase> expenseList)
        {
            var expenseListJson = expenseList != null
        ? System.Text.Json.JsonSerializer.Serialize(expenseList)
        : "null";

            _logger.LogInformation(
                "SaveBulkExpenseData request parameter: {ExpenseList}",
                expenseListJson
            );
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    int batchSize = 100;
                    int count = 0;

                    foreach (var expense in expenseList)
                    {
                        var expenseRecord = new ExpensesQB
                        {

                            Id = Guid.NewGuid(),
                            QuickBookId = expense.Id,
                            AccountName = expense.AccountRef?.name ?? "",
                            AccountValue = expense.AccountRef?.Value ?? "",
                            PaymentType = Convert.ToInt32(expense.PaymentType),
                            EntityName = expense.EntityRef?.name ?? "",
                            EntityType = expense.EntityRef?.Value ?? "",
                            AddrId = Convert.ToInt32(expense.RemitToAddr?.Id ?? "0"),
                            Line1 = expense.RemitToAddr?.Line1 ?? "",
                            Line2 = expense.RemitToAddr?.Line2 ?? "",
                            Line3 = expense.RemitToAddr?.Line3 ?? "",
                            City = expense.RemitToAddr?.City ?? "",
                            State = expense.RemitToAddr?.County ?? "",
                            PostalCode = expense.RemitToAddr?.PostalCode ?? "",
                            Country = expense.RemitToAddr?.Country ?? "",
                            TotalAmt = expense.TotalAmt,
                            TxnNum = expense.TxnNum,
                            Memo = expense.Memo,
                            PrintStatus = Convert.ToInt32(expense.PrintStatus),
                            //TxnType = expense.TxnTaxDetail,
                            DocNumber = expense.DocNumber,
                            TxnDate = expense.TxnDate,
                            DepartmentName = expense.DepartmentRef?.name ?? "",
                            DepartmentValue = expense.DepartmentRef?.Value ?? "",
                            CurrencyName = expense.CurrencyRef?.name ?? "",
                            CurrencyValue = expense.CurrencyRef.Value ?? "",
                            PrivateNote = expense.PrivateNote,
                            SyncToken = expense.SyncToken,
                            CreatedTime = expense.MetaData.CreateTime,
                            LastUpdatedTime = expense.MetaData.LastUpdatedTime
                        };

                        db.ExpensesQB.Add(expenseRecord);
                        count++;

                        if (count % batchSize == 0)
                        {
                            db.SaveChanges();
                            count = 0;
                        }
                    }

                    if (count > 0) // Save any remaining records
                    {
                        db.SaveChanges();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"Error in SaveBulkExpenseData: {ex}");
                    throw;
                }
            }
        }

        private void SaveBulkExpenseDataWithUs(List<Intuit.Ipp.Data.Purchase> expenseList)
        {
            var expenseListJson = expenseList != null
        ? System.Text.Json.JsonSerializer.Serialize(expenseList)
        : "null";

            _logger.LogInformation(
                "SaveBulkExpenseDataWithUs request parameter: {ExpenseList}",
                expenseListJson
            );
            var userId = (from a in db.Users
                          join ur in db.UserRoleMapping on a.ID equals ur.UserId
                          join r in db.Role on ur.RoleId equals r.RoleId
                          where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                          select a.ID).FirstOrDefault();
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    foreach (var expense in expenseList)
                    {
                        var existExpense = db.Expense.FirstOrDefault(p => p.QuickBookId == expense.Id);
                        if (existExpense == null)
                        {
                            var expenseRecord = new Expense
                            {
                                ExpenseId = Guid.NewGuid(),
                                ExpenseDate = expense.TxnDate,
                                Reason = expense.PrivateNote != null ? expense.PrivateNote : "",
                                Amount = expense.TotalAmt,
                                PaymentMethodId = GetPaymentMethoodById(expense.PaymentMethodRef?.Value),
                                PaymentMethodRefName = expense.PaymentMethodRef?.name,
                                PaymentMethodRefValue = expense.PaymentMethodRef?.Value,
                                PaymentAccountId = GetGlCodeByName(expense.AccountRef?.Value),
                                AccountRefName = expense.AccountRef?.name,
                                AccountRefValue = expense.AccountRef?.Value,
                                CreatedDate = expense.MetaData.CreateTime.ToPacificTime(),
                                UpdatedDate = expense.MetaData.LastUpdatedTime.ToPacificTime(),
                                CreatedBy = userId,
                                ReferenceNo = expense.DocNumber,
                                DepartmentId = GetDepartmentId(expense.DepartmentRef?.name ?? ""),
                                DepartmentRefName = expense.DepartmentRef?.name,
                                DepartmentRefValue = expense.DepartmentRef?.Value,
                                EntityRefValue = expense.EntityRef?.Value,
                                EntityRefName = expense.EntityRef?.name,
                                EntityRefType = expense.EntityRef?.type,
                                ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                                PayeeId = GetExpensePayeeId(expense.EntityRef?.Value, expense.EntityRef?.type),//TODO
                                QuickBookId = expense.Id,
                                SynkToken = expense.SyncToken
                            };
                            db.Expense.Add(expenseRecord);

                            foreach (var item in expense.Line)
                            {
                                string ClassRefName = string.Empty;
                                string ClassRefValue = string.Empty;
                                string customerName = string.Empty;
                                string customerValue = string.Empty;
                                string AccountRefName = string.Empty;
                                string AccountRefValue = string.Empty;
                                if (item.AnyIntuitObject != null)
                                {
                                    var anyIntuitObject = item.AnyIntuitObject as dynamic; // Use dynamic to access properties

                                    if (anyIntuitObject?.ClassRef != null)
                                    {
                                        ClassRefName = anyIntuitObject.ClassRef?.name ?? "";
                                        ClassRefValue = anyIntuitObject.ClassRef?.Value ?? "";
                                    }
                                    if (anyIntuitObject?.AccountRef != null)
                                    {
                                        AccountRefName = anyIntuitObject.AccountRef?.name ?? "";
                                        AccountRefValue = anyIntuitObject.AccountRef?.Value ?? "";
                                    }
                                    if (anyIntuitObject?.CustomerRef != null)
                                    {
                                        customerName = anyIntuitObject.CustomerRef?.name ?? "";
                                        customerValue = anyIntuitObject.CustomerRef?.Value ?? "";
                                    }
                                }
                                var expenseDetail = new ExpenseDetail
                                {
                                    ExpenseDetaiId = Guid.NewGuid(),
                                    ExpenseId = expenseRecord.ExpenseId,
                                    GlCodeId = GetGlCodeByName(AccountRefValue),
                                    AccountRefName = AccountRefName,
                                    AccountRefValue = AccountRefValue,
                                    Description = item.Description,
                                    Amount = item.Amount,
                                    CustomerId = GetCustomerId(customerName),
                                    ItemClassId = GetItemClassId(ClassRefName),
                                    ClassRefName = ClassRefName,
                                    ClassRefValue = ClassRefValue
                                };
                                db.ExpenseDetail.Add(expenseDetail);
                            }
                        }
                    }
                    db.SaveChanges();

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"Error in SaveBulkExpenseDataWithUs: {ex}");
                    throw;
                }
            }
        }

        private Guid? GetPaymentMethoodByName(string name)
        {
            _logger.LogInformation(
    "GetPaymentMethoodByName request parameter: {Name}",
    name ?? "null"
);
            if (!string.IsNullOrWhiteSpace(name))
            {
                var accountId = db.EquipmentPaymentMethod
                    .Where(p => p.PaymentMethodName.ToLower() == name.ToLower())
                    .FirstOrDefault()?.EquipmentPaymentId;
                if (accountId != null && accountId != Guid.Empty)
                    return accountId;
                return null;
            }
            return null;
        }

        private Guid? GetPaymentMethoodById(string value)
        {
            _logger.LogInformation(
    "GetPaymentMethoodById request parameter: {Value}",
    value ?? "null"
);
            if (!string.IsNullOrWhiteSpace(value))
            {
                var accountId = db.EquipmentPaymentMethod
                    .Where(p => p.QuickBookId.ToLower() == value.ToLower())
                    .FirstOrDefault()?.EquipmentPaymentId;
                if (accountId != null && accountId != Guid.Empty)
                    return accountId;
                return null;
            }
            return null;
        }

        private string GetExpensePayeeId(string qbid, string type)
        {
            _logger.LogInformation(
    "GetExpensePayeeId request parameters: QBId={QbId}, Type={Type}",
    qbid ?? "null",
    type ?? "null"
);
            string payeeId = string.Empty;
            if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(qbid))
            {
                if (type.ToLower() == "vendor")
                {
                    var id = db.VendorMaster.FirstOrDefault(p => p.QuickBookId == qbid)?.Id;
                    payeeId = Convert.ToString(id);
                }
                else if (type.ToLower() == "employee")
                {
                    var id = db.QuickBookEmployee.FirstOrDefault(p => p.QuickBooksEmployeeId == qbid)?.EmployeeId;
                    payeeId = Convert.ToString(id);
                }
                else if (type.ToLower() == "customer")
                {
                    var id = db.Customer.FirstOrDefault(p => p.QuickBookId == qbid)?.CustomerId;
                    payeeId = Convert.ToString(id);
                }
            }
            return payeeId;
        }

        private Guid? GetGlCodeByName(string name)
        {
            _logger.LogInformation(
        "GetGlCodeByName request parameter: {Name}",
        name ?? "null"
    );
            if (!string.IsNullOrWhiteSpace(name))
            {
                var accountId = db.EquipmentGLCode
                    .Where(p => p.QuickBookId.ToLower() == name.ToLower())
                    .FirstOrDefault()?.EquipmentGLCodeId;
                if (accountId != null && accountId != Guid.Empty)
                    return accountId;
                return null;
            }
            return null;
        }
        #endregion

        #region Sync Quick Expense Bill
        public ApiResponseModel SyncQuickExpenseBill()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var maxExpenseBillId = db.ExpenseBillQB
                      .AsEnumerable()
                      .Where(invoice => int.TryParse(invoice.QuickBooksBillId, out _))
                      .Select(invoice => int.Parse(invoice.QuickBooksBillId))
                      .DefaultIfEmpty(0)
                      .Max();

                    var AllExpenseBill = _quickBookHelper.GetAllExpenseBill(servicecontext, maxExpenseBillId);


                    var allAllExpenseBillJson = JsonConvert.SerializeObject(AllExpenseBill);

                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                    string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_ExpenseBill.json");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    System.IO.File.WriteAllText(filePath, allAllExpenseBillJson);

                    if (AllExpenseBill != null)
                    {
                        SaveBulkExpenseBillData(AllExpenseBill);
                    }
                    response.Message = "Quickbook Expense Bill sync successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        private void SaveBulkExpenseBillData(List<Intuit.Ipp.Data.Bill> Bills)
        {
            var billsJson = Bills != null
        ? System.Text.Json.JsonSerializer.Serialize(Bills)
        : "null";

            _logger.LogInformation(
                "SaveBulkExpenseBillData request parameter: {Bills}",
                billsJson
            );
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    int batchSize = 100;
                    int count = 0;

                    foreach (var bill in Bills)
                    {
                        // Map main bill data to ExpenseBillQB
                        var expenseBill = new ExpenseBillQB
                        {
                            Id = Guid.NewGuid(),
                            QuickBooksBillId = bill.Id,
                            DueDate = bill.DueDate,
                            Balance = bill.Balance,
                            TotalAmt = bill.TotalAmt,
                            DocNumber = bill.DocNumber,
                            TxnDate = bill.TxnDate,
                            PrivateNote = bill.PrivateNote,
                            SyncToken = bill.SyncToken,
                            CreatedByRef = bill.MetaData?.CreatedByRef?.name ?? "",
                            CreateTime = bill.MetaData?.CreateTime,
                            LastModifiedByRef = bill.MetaData?.LastModifiedByRef?.Value ?? "",
                            LastUpdatedTime = bill.MetaData?.LastUpdatedTime,
                            VendorRefName = bill.VendorRef?.name,
                            VendorRefValue = bill.VendorRef?.Value,
                            APAccountRefName = bill.APAccountRef?.name,
                            APAccountRefValue = bill.APAccountRef?.Value,
                            DepartmentRefName = bill.DepartmentRef?.name,
                            DepartmentRefValue = bill.DepartmentRef?.Value,
                            CurrencyRefName = bill.CurrencyRef?.name,
                            CurrencyRefValue = bill.CurrencyRef?.Value,
                            VendorAddrId = bill.VendorAddr?.Id,
                            VendorAddrLine1 = bill.VendorAddr?.Line1,
                            VendorAddrCity = bill.VendorAddr?.City,
                            VendorAddrCountry = bill.VendorAddr?.Country,
                            VendorAddrCountrySubDivisionCode = bill.VendorAddr?.CountrySubDivisionCode,
                            VendorAddrPostalCode = bill.VendorAddr?.PostalCode
                        };

                        db.ExpenseBillQB.Add(expenseBill);

                        // Map line details to ExpenseBillDetailQB
                        foreach (var line in bill.Line)
                        {
                            string customerRefName = string.Empty;
                            string customerRefValue = string.Empty;
                            string ClassRefName = string.Empty;
                            string ClassRefValue = string.Empty;
                            string AccountRefName = string.Empty;
                            string AccountRefValue = string.Empty;
                            string BillableStatus = string.Empty;
                            string TaxCodeRefValue = string.Empty;
                            if (line.AnyIntuitObject != null)
                            {
                                var anyIntuitObject = line.AnyIntuitObject as dynamic; // Use dynamic to access properties

                                if (anyIntuitObject?.CustomerRef != null)
                                {
                                    customerRefName = anyIntuitObject.CustomerRef?.name ?? "";
                                    customerRefValue = anyIntuitObject.CustomerRef?.Value ?? "";
                                }
                                if (anyIntuitObject?.ClassRef != null)
                                {
                                    ClassRefName = anyIntuitObject.ClassRef?.name ?? "";
                                    ClassRefValue = anyIntuitObject.ClassRef?.Value ?? "";
                                }
                                if (anyIntuitObject?.AccountRef != null)
                                {
                                    AccountRefName = anyIntuitObject.AccountRef?.name ?? "";
                                    AccountRefValue = anyIntuitObject.AccountRef?.Value ?? "";
                                }
                                if (anyIntuitObject?.TaxCodeRef != null)
                                {
                                    AccountRefValue = anyIntuitObject.TaxCodeRef?.Value ?? "";
                                }
                                if (anyIntuitObject?.BillableStatus != null)
                                {
                                    AccountRefValue = Convert.ToString(anyIntuitObject.BillableStatus);
                                }
                            }
                            var expenseBillDetail = new ExpenseBillDetailQB
                            {
                                LineId = Guid.NewGuid(),
                                QuickBooksBillId = expenseBill.Id,
                                LineNum = Convert.ToInt32(line.LineNum),
                                LineDescription = line.Description,
                                LineAmount = line.Amount,
                                CustomerRefName = customerRefName,
                                CustomerRefValue = customerRefValue,
                                ClassRefName = ClassRefName,
                                ClassRefValue = ClassRefValue,
                                AccountRefName = AccountRefName,
                                AccountRefValue = AccountRefValue,
                                BillableStatus = AccountRefValue,
                                TaxCodeRefValue = AccountRefValue
                            };

                            db.ExpenseBillDetailQB.Add(expenseBillDetail);
                        }

                        count++;

                        // Save in batches
                        if (count % batchSize == 0)
                        {
                            db.SaveChanges();
                            count = 0;
                        }
                    }

                    if (count > 0) // Save any remaining records
                    {
                        db.SaveChanges();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"Error in SaveBulkExpenseBillData: {ex}");
                    throw;
                }
            }
        }

        #endregion

        #region Sync Quick Expense Bill Payment
        public ApiResponseModel SyncQuickBookExpenseBillPayment()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var qbSetting = GetQuickbookSettings();
                if (qbSetting != null)
                {
                    var servicecontext = GetServiceContext(qbSetting);
                    if (servicecontext == null)
                    {
                        response.Message = "Access token not exist for quickbook.";
                        response.Code = (int)HttpStatusCode.BadRequest;
                        return response;
                    }
                    var maxPaymentId = db.ExpenseBillPaymentQB
                      .AsEnumerable()
                      .Where(invoice => int.TryParse(invoice.QuickBooksBillId, out _))
                      .Select(invoice => int.Parse(invoice.QuickBooksBillId))
                      .DefaultIfEmpty(0)
                      .Max();


                    var allBillPayments = _quickBookHelper.GetAllBillPayment(servicecontext, maxPaymentId);

                    var allmaxPaymentJson = JsonConvert.SerializeObject(allBillPayments);

                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                    string filePath = Path.Combine(folderPath, DateTime.Now.Ticks.ToString() + "_ExpenseBillPayment.json");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    System.IO.File.WriteAllText(filePath, allmaxPaymentJson);

                    if (allBillPayments != null)
                    {
                        SaveBulkExpenseBillPaymentData(allBillPayments);
                    }
                    response.Message = "Quickbook payments sync successfully.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SyncQuickBookInvoiceWithUs - {ex}");
                return null;
            }
            return response;
        }

        private void SaveBulkExpenseBillPaymentData(List<Intuit.Ipp.Data.BillPayment> billPaymentList)
        {
            var billPaymentListJson = billPaymentList != null
        ? System.Text.Json.JsonSerializer.Serialize(billPaymentList)
        : "null";

            _logger.LogInformation(
                "SaveBulkExpenseBillPaymentData request parameter: {BillPaymentList}",
                billPaymentListJson
            );

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    int batchSize = 100;
                    int count = 0;

                    foreach (var billPayment in billPaymentList)
                    {
                        string BankAccountRefName = string.Empty;
                        string BankAccountRefValue = string.Empty;

                        var anyIntuitObject = billPayment.AnyIntuitObject as dynamic; // Use dynamic to access properties

                        if (anyIntuitObject?.BankAccountRef != null)
                        {
                            BankAccountRefName = anyIntuitObject.BankAccountRef?.name ?? "";
                            BankAccountRefValue = anyIntuitObject.BankAccountRef?.Value ?? "";
                        }
                        var expenseBillPayment = new ExpenseBillPaymentQB
                        {
                            Id = Guid.NewGuid(),
                            QuickBooksBillId = billPayment.Id,
                            VendorRef_Value = Convert.ToInt32(billPayment.VendorRef?.Value),
                            VendorRef_Name = billPayment.VendorRef?.name,
                            PayType = Convert.ToInt32(billPayment.PayType),
                            BankAccountRef_Value = Convert.ToInt32(BankAccountRefValue),
                            BankAccountRef_Name = BankAccountRefName,
                            TotalAmt = billPayment.TotalAmt,
                            TxnDate = billPayment.TxnDate,
                            DepartmentRef_Value = Convert.ToInt32(billPayment.DepartmentRef?.Value),
                            CurrencyRef_Value = billPayment.CurrencyRef?.Value,
                            PrivateNote = Convert.ToString(billPayment.PrivateNote),
                            TxnStatus = billPayment.TxnStatus,
                            DocNumber = billPayment.DocNumber,
                            SyncToken = Convert.ToInt32(billPayment.SyncToken),
                            CreateTime = billPayment.MetaData?.CreateTime ?? DateTime.Now,
                            LastUpdatedTime = billPayment.MetaData?.LastUpdatedTime ?? DateTime.Now
                        };

                        db.ExpenseBillPaymentQB.Add(expenseBillPayment);

                        if (billPayment.Line != null)
                        {
                            foreach (var line in billPayment.Line)
                            {
                                var expenseBillPaymentDetail = new ExpenseBillPaymentDetailQB
                                {
                                    Id = Guid.NewGuid(),
                                    BillPaymentId = expenseBillPayment.Id,
                                    Amount = line.Amount,
                                    LinkedTxn_TxnId = Convert.ToInt32(line.LinkedTxn?.FirstOrDefault()?.TxnId),
                                    LinkedTxn_TxnType = line.LinkedTxn?.FirstOrDefault()?.TxnType,
                                    LinkedTxn_TxnLineId = Convert.ToInt32(line.LinkedTxn?.FirstOrDefault()?.TxnLineId)
                                };

                                db.ExpenseBillPaymentDetailQB.Add(expenseBillPaymentDetail);
                            }
                        }

                        count++;

                        if (count % batchSize == 0)
                        {
                            db.SaveChanges();
                            count = 0;
                        }
                    }

                    if (count > 0) // Save any remaining records
                    {
                        db.SaveChanges();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"Error in SaveBulkExpenseBillPaymentData: {ex}");
                    throw;
                }
            }
        }


        #endregion

        #region Get Quickbook Settings from Integrations
        private QuickBookSetttingModel GetQuickbookSettings()
        {
            QuickBookSetttingModel quickBookSetttingModel = new QuickBookSetttingModel();
            var setting = db.Setting.ToList();

            quickBookSetttingModel.ClientID = setting.FirstOrDefault(x => x.SettingOption == "QBClientID")?.Value;
            quickBookSetttingModel.ClientSecret = setting.FirstOrDefault(x => x.SettingOption == "QBClientSecret")?.Value;
            quickBookSetttingModel.RealmID = setting.FirstOrDefault(x => x.SettingOption == "QBRealmID")?.Value;
            quickBookSetttingModel.RefreshToken = setting.FirstOrDefault(x => x.SettingOption == "QBApiToken")?.Value;
            quickBookSetttingModel.AppEnvironment = setting.FirstOrDefault(x => x.SettingOption == "QBIsSandBox")?.Value;
            quickBookSetttingModel.BaseUrlSandBox = setting.FirstOrDefault(x => x.SettingOption == "QBBaseUrlSandBox")?.Value;
            quickBookSetttingModel.BaseUrlProduction = setting.FirstOrDefault(x => x.SettingOption == "QBBaseUrlProduction")?.Value;
            quickBookSetttingModel.RedirectURI = setting.FirstOrDefault(x => x.SettingOption == "QBRedirectURI")?.Value;
            quickBookSetttingModel.BaseAuthURL = setting.FirstOrDefault(x => x.SettingOption == "QBBaseAuthURL")?.Value;
            return quickBookSetttingModel;
            //return db.Integration.Where(x => x.IntegrationsTypeId == (int)IntegrationTypes.QuickBooks && x.IsDeleted != (int)StatusEnum.Deleted)
            //    .Select(x => new QuickBookSetttingModel
            //    {
            //        ClientID = x.Username,
            //        ClientSecret = x.Password,
            //        RealmID = x.LicenseNumber,
            //        RefreshToken = x.Apitoken,
            //        AppEnvironment = (x.IsSandBoxMode ?? true) ? "Sandbox" : "production"
            //    }).FirstOrDefault();
        }
        #endregion

        #region Get Sync Setting
        public ApiResponseModel GetSyncSetting()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            try
            {
                QuickBookSoloToQBEnableViewModel quickBookSetttingModel = new QuickBookSoloToQBEnableViewModel();
                var setting = db.Setting.ToList();
                quickBookSetttingModel.SoloToQbInvoiceEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbInvoice")?.Value);
                quickBookSetttingModel.SoloToQbCustomerEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbCustomer")?.Value);
                quickBookSetttingModel.SoloToQbExpenseEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbExpense")?.Value);
                quickBookSetttingModel.SoloToQbItemClassEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemClass")?.Value);
                quickBookSetttingModel.SoloToQbPaymentMethodEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbPaymentMathod")?.Value);
                quickBookSetttingModel.SoloToQbGLCodeEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbGLCode")?.Value);
                quickBookSetttingModel.SoloToQbBranchLocationEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbBranchLOcation")?.Value);
                quickBookSetttingModel.SoloToQbBranchVendorEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbVendor")?.Value);
                quickBookSetttingModel.SoloToQbItemCodeEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCode")?.Value);
                quickBookSetttingModel.QuickBookToSoloWebHookEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncQuickBookWebHookEnable")?.Value);
                quickBookSetttingModel.SoloToQbInvoicePaymentEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbInvoicePayment")?.Value);
                quickBookSetttingModel.SoloToQbUserEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbUser")?.Value);
                quickBookSetttingModel.EnableDeletionOfInvoicesFromSolo = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "EnableDeletionOfInvoicesFromSolo")?.Value);
                quickBookSetttingModel.SoloToQbItemCategoryEnable = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCategory")?.Value);
                quickBookSetttingModel.QuickBookAPIToken = setting.FirstOrDefault(x => x.SettingOption == "QBApiToken")?.Value;
                quickBookSetttingModel.QuickBookIsConnected = Convert.ToBoolean(setting.FirstOrDefault(x => x.SettingOption == "QuickBookIsConnected")?.Value);
                apiResponse.Data = quickBookSetttingModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository GetSyncSetting - {ex}");
            }
            return apiResponse;
        }

        public ApiResponseModel SaveSetting(QuickBookSoloToQBEnableViewModel model)
        {
            var modelJson = model != null
        ? System.Text.Json.JsonSerializer.Serialize(model)
        : "null";

            _logger.LogInformation(
                "SaveSetting request parameter: {Model}",
                modelJson
            );

            ApiResponseModel apiResponse = new ApiResponseModel();
            try
            {
                QuickBookSoloToQBEnableViewModel quickBookSetttingModel = new QuickBookSoloToQBEnableViewModel();
                var settings = db.Setting.ToList();
                if (settings.Any())
                {
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbInvoice") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbInvoice").Value = Convert.ToString(model.SoloToQbInvoiceEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbCustomer") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbCustomer").Value = Convert.ToString(model.SoloToQbCustomerEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbExpense") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbExpense").Value = Convert.ToString(model.SoloToQbExpenseEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbItemClass") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbItemClass").Value = Convert.ToString(model.SoloToQbItemClassEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbPaymentMathod") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbPaymentMathod").Value = Convert.ToString(model.SoloToQbPaymentMethodEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbGLCode") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbGLCode").Value = Convert.ToString(model.SoloToQbGLCodeEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbBranchLOcation") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbBranchLOcation").Value = Convert.ToString(model.SoloToQbBranchLocationEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbVendor") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbVendor").Value = Convert.ToString(model.SoloToQbBranchVendorEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbItemCode") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbItemCode").Value = Convert.ToString(model.SoloToQbItemCodeEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncQuickBookWebHookEnable") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncQuickBookWebHookEnable").Value = Convert.ToString(model.QuickBookToSoloWebHookEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbInvoicePayment") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbInvoicePayment").Value = Convert.ToString(model.SoloToQbInvoicePaymentEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbUser") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbUser").Value = Convert.ToString(model.SoloToQbUserEnable);
                    if (settings.FirstOrDefault(p => p.SettingOption == "EnableDeletionOfInvoicesFromSolo") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "EnableDeletionOfInvoicesFromSolo").Value = Convert.ToString(model.EnableDeletionOfInvoicesFromSolo);
                    if (settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbItemCategory") != null)
                        settings.FirstOrDefault(p => p.SettingOption == "SyncSoloToQbItemCategory").Value = Convert.ToString(model.SoloToQbItemCategoryEnable);
                    settings.FirstOrDefault(p => p.SettingOption == "QBApiToken").Value = model.QuickBookAPIToken;

                    db.SaveChanges();
                    apiResponse.Message = "Setting save successfully.";
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickbookRepository SaveSetting - {ex}");
                apiResponse.Message = "Setting save failed.";
            }
            return apiResponse;
        }
        #endregion

        #region Get Quickbook ServiceContext
        private ServiceContext GetServiceContext(QuickBookSetttingModel qbSetting)
        {
            var qbSettingJson = qbSetting != null
        ? System.Text.Json.JsonSerializer.Serialize(qbSetting)
        : "null";

            _logger.LogInformation(
                "GetServiceContext request parameter: {QBSetting}",
                qbSettingJson
            );
            Dictionary<string, string> dictionary = GetAccessTokenUsingRestAPI(qbSetting.ClientID, qbSetting.ClientSecret, qbSetting.RefreshToken, qbSetting.RealmID, qbSetting.BaseAuthURL);
            if ((dictionary.ContainsKey("refreshToken")) && (dictionary.ContainsKey("accessToken")) && (dictionary.ContainsKey("realmId")))
            {
                var apiBaseUrl = qbSetting.AppEnvironment == "Sandbox" ? qbSetting.BaseUrlSandBox : qbSetting.BaseUrlProduction;
                QBOServiceInitializer initialize = new QBOServiceInitializer(dictionary["accessToken"], dictionary["refreshToken"], dictionary["realmId"], apiBaseUrl);

                // Update refresh token
                //var integrationDetails = db.Integration.Where(t => t.IntegrationsTypeId == (byte)IntegrationTypes.QuickBooks).FirstOrDefault();
                var setting = db.Setting.Where(t => t.SettingOption == "QBApiToken").FirstOrDefault();
                if (setting != null && setting.Value != initialize.RefreshToken)
                {
                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", "QuickBookData"));
                    string filePath = Path.Combine(folderPath, "QBTkn");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    System.IO.File.WriteAllText(filePath, initialize.RefreshToken);
                    setting.Value = initialize.RefreshToken;
                    db.SaveChanges();
                }

                ServiceContext servicecontext = initialize.InitializeQBOServiceContextUsingoAuth();
                return servicecontext;
            }
            return null;
        }
        #endregion

        #region Find or Add Customer
        private Intuit.Ipp.Data.Customer FindOrAddCustomer(long ContactId, ServiceContext servicecontext)
        {
            _logger.LogInformation(
       "FindOrAddCustomer request parameters: ContactId={ContactId}, ServiceContext={ServiceContext}",
       ContactId,
       servicecontext != null ? System.Text.Json.JsonSerializer.Serialize(servicecontext) : "null"
   );

            Intuit.Ipp.Data.Customer addedUpdatedCustomer = null;
            if (servicecontext == null)
            {
                return null;
            }
            var customerModel = (from c in db.Customer
                                 join city in db.CityMaster on c.CityId equals city.CityId into aa
                                 from cty in aa.DefaultIfEmpty()
                                 where c.CustomerId == ContactId
                                 select new QBCustomerModel
                                 {
                                     CompanyName = c.CustomerName.Replace(":", "").Trim(),
                                     DisplayName = $"{c.CustomerName.Replace(":", "").Trim()} (Customer)",
                                     FirstName = c.CustomerName.Replace(":", "").Trim(),
                                     LastName = c.CustomerName.Replace(":", "").Trim(),
                                     WebSiteAddress = new WebSiteAddress() { URI = string.Empty },
                                     PrimaryEmailAddr = new EmailAddress() { Address = c.Email },
                                     Mobile = new TelephoneNumber() { FreeFormNumber = c.Phone },
                                     PhysicalAddress = (cty != null) ? new PhysicalAddress
                                     {
                                         Line1 = c.Address,
                                         City = cty.CityName,
                                         PostalCode = c.ZipCode,
                                         Country = "US"
                                     } : null
                                 }).FirstOrDefault();

            if (customerModel != null)
            {
                Intuit.Ipp.Data.Customer objCustomer = _quickBookHelper.FindCustomerByDisplayName(servicecontext, customerModel);

                bool isCustomerExists = objCustomer != null;
                Intuit.Ipp.Data.Customer thisCustomer = isCustomerExists ? objCustomer : new Intuit.Ipp.Data.Customer();
                thisCustomer.Mobile = customerModel.Mobile;
                thisCustomer.GivenName = customerModel.FirstName;
                thisCustomer.FamilyName = customerModel.LastName;
                thisCustomer.CompanyName = customerModel.CompanyName;
                thisCustomer.PrimaryEmailAddr = customerModel.PrimaryEmailAddr;
                thisCustomer.PrimaryPhone = customerModel.Mobile;
                thisCustomer.ShipAddr = customerModel.PhysicalAddress;
                if (!isCustomerExists)
                {
                    thisCustomer.DisplayName = customerModel.DisplayName;
                    addedUpdatedCustomer = _quickBookHelper.Add<Intuit.Ipp.Data.Customer>(servicecontext, thisCustomer);
                }
                else
                {
                    thisCustomer.sparse = true;
                    thisCustomer.sparseSpecified = true;
                    addedUpdatedCustomer = _quickBookHelper.Update<Intuit.Ipp.Data.Customer>(servicecontext, thisCustomer);
                }
            }
            return addedUpdatedCustomer;
        }
        #endregion

        public long GetCustomerId(string customerName)
        {
            _logger.LogInformation(
       "GetCustomerId request parameter: CustomerName={CustomerName}",
       customerName ?? "null"
   );
            string customer = customerName.Replace("(Customer)", "").Trim().ToLower();
            long? cus = db.Customer.Where(p => p.CustomerName.ToLower() == customer).FirstOrDefault()?.CustomerId;
            if (cus != null)
            {
                return cus.Value;
            }
            return 0;
        }

        public long GetCustomerIdByRef(string id)
        {
            _logger.LogInformation(
    "GetCustomerIdByRef request parameter: Id={Id}",
    id ?? "null"
);

            long? cus = db.Customer.Where(p => p.QuickBookId == id).FirstOrDefault()?.CustomerId;
            if (cus != null)
            {
                return cus.Value;
            }
            return 0;
        }

        public long GetItemClassId(string itemName)
        {
            _logger.LogInformation(
    "GetItemClassId request parameter: ItemName={ItemName}",
    itemName ?? "null"
);
            long? item = db.ItemClass.FirstOrDefault(p => p.ItemClassName.ToLower() == itemName.ToLower())?.ItemClassId;
            if (item != null)
            {
                return item.Value;
            }
            else
            {
                return db.ItemClass.FirstOrDefault().ItemClassId;
            }
        }

        public long? GetItemCategoryId(string qbId)
        {
            _logger.LogInformation(
    "GetItemCategoryId request parameter: QBId={QBId}",
    qbId ?? "null"
);

            long? id = db.ItemCategory.FirstOrDefault(p => p.QuickBookId == qbId)?.ItemCategoryId;
            return id;
        }

        public long? GetDepartmentId(string departmentName)
        {
            _logger.LogInformation(
    "GetDepartmentId request parameter: DepartmentName={DepartmentName}",
    departmentName ?? "null"
);
            long? deptId = db.BranchLocation.Where(p => p.BranchLocationName.ToLower() == departmentName.ToLower()).FirstOrDefault()?.BranchId;
            if (deptId != null)
            {
                return deptId.Value;
            }
            return null;
        }

        public long? GetDepartmentIdByQbId(string id)
        {
            _logger.LogInformation(
    "GetDepartmentIdByQbId request parameter: Id={Id}",
    id ?? "null"
);
            long? deptId = db.BranchLocation.Where(p => p.QuickBookId == id).FirstOrDefault()?.BranchId;
            if (deptId != null)
            {
                return deptId.Value;
            }
            return null;
        }


        public Guid? GetTermId(string Term)
        {
            _logger.LogInformation(
    "GetTermId request parameter: Term={Term}",
    Term ?? "null"
);
            Guid? paymentTerm = db.PaymentCycle.Where(p => p.PaymentCycleName.ToLower() == Term.ToLower()).FirstOrDefault()?.PaymentCycleId;
            if (paymentTerm != null)
                return paymentTerm.Value;
            else
                return null;
        }

        public Guid GetPaymentMethodId(string name)
        {
            _logger.LogInformation(
    "GetPaymentMethodId request parameter: Name={Name}",
    name ?? "null"
);
            if (name != null)
            {
                Guid? paymentTerm = (from p in db.EquipmentPaymentMethod
                                     join pm in db.PaymentLocationMaster on p.LocationId equals pm.Id
                                     where pm.PaymentLocationName == "JobTicket Invoice Payment" &&
                                           p.PaymentMethodName.Trim().ToLower() == name.Trim().ToLower()
                                     select p.EquipmentPaymentId).FirstOrDefault();
                if (paymentTerm.HasValue)
                    return paymentTerm.Value;
            }
            else
            {
                Guid? defaultPaymentTerm = (from p in db.EquipmentPaymentMethod
                                            join pm in db.PaymentLocationMaster on p.LocationId equals pm.Id
                                            where pm.PaymentLocationName == "JobTicket Invoice Payment"
                                            select p.EquipmentPaymentId).FirstOrDefault();
                if (defaultPaymentTerm.HasValue)
                    return defaultPaymentTerm.Value;
            }

            return Guid.Empty;
        }

        public Guid GetPaymentMethodValue(string id)
        {
            _logger.LogInformation(
    "GetPaymentMethodValue request parameter: Id={Id}",
    id ?? "null"
);
            if (id != null)
            {
                Guid? paymentTerm = (from p in db.EquipmentPaymentMethod
                                     join pm in db.PaymentLocationMaster on p.LocationId equals pm.Id
                                     where pm.PaymentLocationName == "JobTicket Invoice Payment" &&
                                           p.QuickBookId.Trim().ToLower() == id.Trim().ToLower()
                                     select p.EquipmentPaymentId).FirstOrDefault();
                if (paymentTerm.HasValue)
                    return paymentTerm.Value;
            }
            else
            {
                Guid? defaultPaymentTerm = (from p in db.EquipmentPaymentMethod
                                            join pm in db.PaymentLocationMaster on p.LocationId equals pm.Id
                                            where pm.PaymentLocationName == "JobTicket Invoice Payment" && p.PaymentMethodName == "Check"
                                            select p.EquipmentPaymentId).FirstOrDefault();
                if (defaultPaymentTerm.HasValue)
                    return defaultPaymentTerm.Value;
            }

            return Guid.Empty;
        }


        public Guid? AddOrGetTermId(ReferenceType Term, long customerId)
        {
            _logger.LogInformation(
    "AddOrGetTermId request parameters: Term={Term}, CustomerId={CustomerId}",
    Term != null ? System.Text.Json.JsonSerializer.Serialize(Term) : "null",
    customerId
);

            Guid? paymentTerm = db.PaymentTerms
                    .Where(p => p.name.ToLower() == Term.name.ToLower())
                    .FirstOrDefault()?.id;

            if (paymentTerm != null && paymentTerm.Value != Guid.Empty)
                return paymentTerm.Value;
            else
                return Guid.NewGuid();

            //Guid? paymentTerm = db.CustomerPaymentCycle.Where(p => p.CustomerId == customerId && p.PaymentCycleName.ToLower().Contains(Term != null ? Term.name : "")).FirstOrDefault()?.PaymentCycleId;
            //if (paymentTerm != null)
            //    return paymentTerm.Value;
            //else if (Term != null)
            //{
            //    var userId = (from a in db.Users
            //                  join ur in db.UserRoleMapping on a.ID equals ur.UserId
            //                  join r in db.Role on ur.RoleId equals r.RoleId
            //                  where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
            //                  select a.ID).FirstOrDefault();

            //    CustomerPaymentCycle customerPaymentCycle = new CustomerPaymentCycle();
            //    customerPaymentCycle.PaymentCycleId = Guid.NewGuid();
            //    customerPaymentCycle.PaymentCycleName = Term.name;
            //    customerPaymentCycle.CustomerId = customerId;
            //    customerPaymentCycle.CreatedBy = userId;
            //    customerPaymentCycle.CreatedDate = DateTime.Now;
            //    customerPaymentCycle.Status = (int)StatusEnum.Active;
            //    db.CustomerPaymentCycle.Add(customerPaymentCycle);
            //    return customerPaymentCycle.PaymentCycleId;
            //}
            //else
            //    return null;

            //using (var dbContext = new RogueDbContext()) // Replace with your actual DbContext class name
            //{
            //    Guid? paymentTerm = dbContext.CustomerPaymentCycle
            //        .Where(p => p.CustomerId == customerId && p.PaymentCycleName.ToLower().Contains(Term != null ? Term.name : ""))
            //        .FirstOrDefault()?.PaymentCycleId;

            //    if (paymentTerm != null)
            //        return paymentTerm.Value;

            //    if (Term != null)
            //    {
            //        var userId = (from a in dbContext.Users
            //                      join ur in dbContext.UserRoleMapping on a.ID equals ur.UserId
            //                      join r in dbContext.Role on ur.RoleId equals r.RoleId
            //                      where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
            //                      select a.ID).FirstOrDefault();

            //        CustomerPaymentCycle customerPaymentCycle = new CustomerPaymentCycle
            //        {
            //            PaymentCycleId = Guid.NewGuid(),
            //            PaymentCycleName = Term.name,
            //            CustomerId = customerId,
            //            CreatedBy = userId,
            //            CreatedDate = DateTime.Now,
            //            Status = (int)StatusEnum.Active
            //        };

            //        dbContext.CustomerPaymentCycle.Add(customerPaymentCycle);
            //        dbContext.SaveChanges();
            //        return customerPaymentCycle.PaymentCycleId;
            //    }

            //    return null;
            //}
        }

        public Guid? GetItemCodeId(string ItemName)
        {
            _logger.LogInformation(
    "GetItemCodeId request parameter: ItemName={ItemName}",
    ItemName ?? "null"
);

            Guid? itemId = db.ItemCode.Where(p => p.ItemCodeName.ToLower() == ItemName.ToLower()).FirstOrDefault()?.ItemCodeId;
            if (itemId != null && itemId != Guid.Empty)
                return itemId.Value;
            else
                return null;
        }

        public Guid GetItemCodeById(string id)
        {
            _logger.LogInformation(
    "GetItemCodeById request parameter: id={Id}",
    id ?? "null"
);
            Guid? itemId = db.ItemCode.Where(p => p.QuickBookId == id).FirstOrDefault()?.ItemCodeId;
            if (itemId != null && itemId != Guid.Empty)
                return itemId.Value;
            else
                return Guid.NewGuid();
        }

        public Guid GetItemCodeIdByName(string quickBookId)
        {
            _logger.LogInformation(
    "GetItemCodeIdByName request parameter: quickBookId={QuickBookId}",
    quickBookId ?? "null"
);
            Guid? itemId = db.ItemCode.Where(p => p.QuickBookId.ToLower() == quickBookId.ToLower()).FirstOrDefault()?.ItemCodeId;
            if (itemId != null && itemId != Guid.Empty)
                return itemId.Value;
            else
                return Guid.NewGuid();
        }

        public Guid GetBundleById(string id)
        {
            _logger.LogInformation(
    "GetBundleById request parameter: id={Id}",
    id ?? "null"
);
            Guid? itemId = db.Bundle.Where(p => p.QuickBookId == id).FirstOrDefault()?.Id;
            if (itemId != null && itemId != Guid.Empty)
                return itemId.Value;
            else
                return Guid.NewGuid();
        }


        public Guid GetSalesTaxId(string id)
        {
            _logger.LogInformation(
    "GetSalesTaxId request parameter: id={Id}",
    id ?? "null"
);
            Guid? itemId = db.SalesTax.Where(p => p.QuickBookId == id).FirstOrDefault()?.SalesTaxId;
            if (itemId != null && itemId != Guid.Empty)
                return itemId.Value;
            else
                return Guid.NewGuid();
        }

        public Guid? GetGlCodeIdByName(string QuickbookId)
        {
            _logger.LogInformation(
    "GetGlCodeIdByName request parameter: QuickbookId={QuickbookId}",
    QuickbookId ?? "null"
);
            Guid? itemId = db.EquipmentGLCode.FirstOrDefault(p => p.QuickBookId == QuickbookId)?.EquipmentGLCodeId;
            if (itemId != null && itemId != Guid.Empty)
                return itemId.Value;
            else
                return db.EquipmentGLCode.FirstOrDefault().EquipmentGLCodeId;
        }


        public long? GetJobClassTypeId(string JobClassTypeName)
        {
            _logger.LogInformation(
       "GetJobClassTypeId request parameter: JobClassTypeName={JobClassTypeName}",
       JobClassTypeName ?? "null"
   );
            long? jobClassType = db.ItemClass.Where(p => p.ItemClassName.ToLower() == JobClassTypeName.ToLower()).FirstOrDefault()?.ItemClassId;
            if (jobClassType != null)
                return jobClassType.Value;
            else
                return null;
        }


        public Guid? GetUOMId(string UOM)
        {
            _logger.LogInformation(
    "GetUOMId request parameter: UOM={UOM}",
    UOM ?? "null"
);
            Guid? uomName = db.UOMforCustomerAndVendor.Where(p => p.UnitOfMeasureName.ToLower() == UOM.ToLower()).FirstOrDefault()?.Id;
            if (uomName != null && uomName != Guid.Empty)
                return uomName.Value;
            else
                return null;
        }


        #region Find or Add Product
        private Intuit.Ipp.Data.Item FindOrAddItem(ItemCode product, ServiceContext servicecontext, Account incomeAccount, Account expenseAccount, string oldName = "")
        {
            _logger.LogInformation(
        "FindOrAddItem request parameters: Product={Product}, IncomeAccount={IncomeAccount}, ExpenseAccount={ExpenseAccount}, OldName={OldName}",
        product != null ? System.Text.Json.JsonSerializer.Serialize(product) : "null",
        incomeAccount != null ? System.Text.Json.JsonSerializer.Serialize(incomeAccount) : "null",
        expenseAccount != null ? System.Text.Json.JsonSerializer.Serialize(expenseAccount) : "null",
        oldName ?? "null"
    );
            Intuit.Ipp.Data.Item existingItem = null;
            if (product != null)
            {
                product.ItemDescription = product.ItemDescription.Replace(":", "").Trim();
                var productName = string.IsNullOrEmpty(oldName) ? product.ItemDescription : oldName;

                existingItem = _quickBookHelper.FindItemByName(servicecontext, productName);
                if (existingItem == null)
                {
                    existingItem = new Intuit.Ipp.Data.Item();
                    existingItem.Name = product.ItemDescription;
                    existingItem.Type = ItemTypeEnum.NonInventory;
                    existingItem.TypeSpecified = true;
                    existingItem.Active = true;
                    existingItem.ActiveSpecified = true;
                    existingItem.IncomeAccountRef = new ReferenceType()
                    {
                        name = incomeAccount.Name,
                        Value = incomeAccount.Id
                    };
                    existingItem.ExpenseAccountRef = new ReferenceType()
                    {
                        name = expenseAccount.Name,
                        Value = expenseAccount.Id
                    };
                    existingItem = _quickBookHelper.Add<Intuit.Ipp.Data.Item>(servicecontext, existingItem);
                }
                else
                {
                    if (!string.IsNullOrEmpty(oldName) && oldName != product.ItemDescription)
                    {
                        existingItem.Name = product.ItemDescription;
                        existingItem.sparse = true;
                        existingItem.sparseSpecified = true;
                        existingItem = _quickBookHelper.Update<Intuit.Ipp.Data.Item>(servicecontext, existingItem);
                    }
                }
            }

            return existingItem;
        }
        #endregion

        #region Global Code
        private Dictionary<string, string> GetAccessToken(string clientID, string clientSecret, string refreshToken, string realmID, string appEnvironment, string returnUri)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            const string cacheKey = "QuickBooksAccessToken";
            const string expirationKey = "QuickBooksAccessTokenExpiration";

            if (_cache.TryGetValue(cacheKey, out string accessToken) &&
                _cache.TryGetValue(expirationKey, out DateTime expirationTime) &&
                DateTime.UtcNow < expirationTime)
            {
                return new Dictionary<string, string>
                {
                    { "accessToken", accessToken },
                    { "refreshToken", refreshToken },
                    { "realmId", realmID }
                };
            }
            var oauth2Client = new OAuth2Client(clientID, clientSecret, returnUri, appEnvironment);
            var tokenResp = oauth2Client.RefreshTokenAsync(refreshToken);
            tokenResp.Wait();
            var data = tokenResp.Result;

            if (!string.IsNullOrEmpty(data.Error) || string.IsNullOrEmpty(data.RefreshToken) ||
                  string.IsNullOrEmpty(data.AccessToken))
            {
                throw new Exception("Refresh token failed - " + data.Error);
            }
            var newExpirationTime = DateTime.UtcNow.AddSeconds(data.AccessTokenExpiresIn).Subtract(_tokenBuffer);

            _cache.Set(cacheKey, data.AccessToken, newExpirationTime);
            _cache.Set(expirationKey, newExpirationTime, newExpirationTime);
            if (!dictionary.ContainsKey("accessToken"))
            {
                dictionary.Add("accessToken", data.AccessToken);
            }
            if (!dictionary.ContainsKey("refreshToken"))
            {
                dictionary.Add("refreshToken", data.RefreshToken);
            }
            if (!dictionary.ContainsKey("realmId"))
            {
                dictionary.Add("realmId", realmID);
            }
            return dictionary;

        }

        private Dictionary<string, string> GetAccessTokenUsingRestAPI(string clientID, string clientSecret, string refreshToken, string realmID, string baseAuthURL)
        {
            _logger.LogInformation(
    "GetAccessTokenUsingRestAPI request parameters: ClientID={ClientID}, ClientSecret=****, RefreshToken=****, RealmID={RealmID}, BaseAuthURL={BaseAuthURL}",
    clientID ?? "null",
    realmID ?? "null",
    baseAuthURL ?? "null"
);
            try
            {
                Dictionary<string, string> dictionary = new Dictionary<string, string>();
                if (!_cache.TryGetValue("QBAccessToken", out string accessToken))
                {
                    using (var client = new HttpClient())
                    {
                        using (var request = new HttpRequestMessage(HttpMethod.Post, baseAuthURL))
                        {
                            var authorization = System.Text.Encoding.UTF8.GetBytes($"{clientID}:{clientSecret}");

                            request.Headers.Add("Accept", "application/json");
                            request.Headers.Add("Authorization", $"Basic {Convert.ToBase64String(authorization)}");

                            var collection = new List<KeyValuePair<string, string>>
                        {
                            new("grant_type", "refresh_token"),
                            new("refresh_token", refreshToken)
                        };

                            var content = new FormUrlEncodedContent(collection);
                            request.Content = content;

                            var response = client.SendAsync(request).Result;
                            response.EnsureSuccessStatusCode();

                            var tokenResponse = JsonConvert.DeserializeObject<QuickBooksTokenResponse>(response.Content.ReadAsStringAsync().Result);

                            if (tokenResponse != null && string.IsNullOrWhiteSpace(tokenResponse.Error))
                            {
                                _cache.Set("QBAccessToken", tokenResponse.AccessToken, new MemoryCacheEntryOptions
                                {
                                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(tokenResponse.ExpiresIn).Add(TimeSpan.FromSeconds(-300))
                                });

                                var setting = db.Setting.FirstOrDefault(t => t.SettingOption == "QBApiToken");
                                if (setting != null)
                                {
                                    setting.Value = tokenResponse.RefreshToken;
                                    db.SaveChanges();
                                }
                                var settings = db.Setting.FirstOrDefault(t => t.SettingOption == "QuickBookIsConnected");
                                if (settings != null)
                                {
                                    settings.Value = "True";
                                    db.SaveChanges();
                                }
                                var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, "Resources", "QuickBookData");
                                string filePath = Path.Combine(folderPath, "QBTkn");
                                if (!Directory.Exists(folderPath))
                                {
                                    Directory.CreateDirectory(folderPath);
                                }
                                if (!dictionary.ContainsKey("accessToken"))
                                {
                                    dictionary.Add("accessToken", tokenResponse.AccessToken);
                                }
                                if (!dictionary.ContainsKey("refreshToken"))
                                {
                                    dictionary.Add("refreshToken", tokenResponse.RefreshToken);
                                }
                                if (!dictionary.ContainsKey("realmId"))
                                {
                                    dictionary.Add("realmId", realmID);
                                }
                                return dictionary;
                            }
                            else
                            {
                                var settings = db.Setting.FirstOrDefault(t => t.SettingOption == "QuickBookIsConnected");
                                if (settings != null)
                                {
                                    settings.Value = "False";
                                    db.SaveChanges();
                                }
                                _logger.LogError($"QuickbookRepository GetAccessTokenUsingRestAPI - {tokenResponse.Error}");
                                throw new Exception("Refresh token failed - " + tokenResponse.Error);
                            }
                        }
                    }
                }
                else
                {
                    if (!dictionary.ContainsKey("accessToken"))
                    {
                        dictionary.Add("accessToken", accessToken);
                    }
                    if (!dictionary.ContainsKey("refreshToken"))
                    {
                        dictionary.Add("refreshToken", refreshToken);
                    }
                    if (!dictionary.ContainsKey("realmId"))
                    {
                        dictionary.Add("realmId", realmID);
                    }
                    return dictionary;
                }
            }
            catch (Exception ex)
            {
                var settings = db.Setting.FirstOrDefault(t => t.SettingOption == "QuickBookIsConnected");
                if (settings != null)
                {
                    settings.Value = "False";
                    db.SaveChanges();
                }
                throw ex;
            }
        }

        private string GetNewRefreshToken(string clientID, string clientSecret, string refreshToken, string realmID, string appEnvironment, string returnUri)
        {
            _logger.LogInformation(
    "GetNewRefreshToken request parameters: ClientID={ClientID}, ClientSecret=****, RefreshToken=****, RealmID={RealmID}, AppEnvironment={AppEnvironment}, ReturnUri={ReturnUri}",
    clientID ?? "null",
    realmID ?? "null",
    appEnvironment ?? "null",
    returnUri ?? "null"
);
            var oauth2Client = new OAuth2Client(clientID, clientSecret, returnUri, appEnvironment); // environment is “sandbox” or “production”
            var tokenResp = oauth2Client.RefreshTokenAsync(refreshToken).Result;
            var data = tokenResp;

            if (!string.IsNullOrEmpty(data.Error) || string.IsNullOrEmpty(data.RefreshToken) || string.IsNullOrEmpty(data.AccessToken))
            {
                throw new Exception("Refresh token failed - " + data.Error);
            }
            else
            {
                return data.RefreshToken;
            }
        }
        #endregion

        public ApiResponseModel GetAuthorizationUrl()
        {
            ApiResponseModel response = new ApiResponseModel();
            var scopes = new List<OidcScopes>
            {
                OidcScopes.Accounting,
                OidcScopes.OpenId,
                OidcScopes.Profile
            };

            var qbSetting = GetQuickbookSettings(); // Define this method to retrieve settings
            var _oauthClient = new OAuth2Client(qbSetting.ClientID, qbSetting.ClientSecret, qbSetting.RealmID, qbSetting.AppEnvironment);
            var url = _oauthClient.GetAuthorizationURL(scopes);
            //response.Data = url;

            string text = "";
            for (int i = 0; i < scopes.Count; i++)
            {
                text = text + scopes[i].GetStringValue() + " ";
            }

            text = text.TrimEnd(Array.Empty<char>());
            var CSRFToken = GenerateCSRFToken();
            var apiBaseUrl = qbSetting.AppEnvironment == "Sandbox" ? qbSetting.BaseUrlSandBox : qbSetting.BaseUrlProduction;
            string text2 = $"https://appcenter.intuit.com/connect/oauth2?client_id={qbSetting.ClientID}&response_type=code&scope={Uri.EscapeDataString(text)}&redirect_uri={Uri.EscapeDataString(qbSetting.RedirectURI)}&state={CSRFToken}";
            response.Data = text2;
            return response;
        }

        public string GenerateCSRFToken()
        {
            return CryptoRandom.CreateUniqueId();
        }

        public ApiResponseModel HandleAuthCallbackAsync(string realmId, string code)
        {
            _logger.LogInformation(
    "HandleAuthCallbackAsync request parameters: RealmId={RealmId}, Code={Code}",
    realmId ?? "null",
    code ?? "null"
);
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (realmId != null)
                {
                    var setting = db.Setting.ToList();
                    if (setting != null)
                    {
                        var realmIdRec = setting.FirstOrDefault(x => x.SettingOption == "QBRealmID");
                        if (realmId != null)
                        {
                            realmIdRec.Value = realmId;
                        }
                        else
                        {
                            Setting realms = new Setting();
                            realms.SettingOption = "QBRealmID";
                            realms.Value = realmId;
                            realms.DisplayLabel = "Quick Realm Id";
                            db.Setting.Add(realms);
                        }

                        var qbSetting = GetQuickbookSettings();
                        //var _oauthClient = new OAuth2Client(qbSetting.ClientID, qbSetting.ClientSecret, qbSetting.RedirectURI, qbSetting.AppEnvironment);
                        //var result = _oauthClient.RefreshTokenAsync(qbSetting.RefreshToken).Result;

                        OAuth2Client Client = null;
                        Client = new(qbSetting.ClientID, qbSetting.ClientSecret, qbSetting.RedirectURI, qbSetting.AppEnvironment);
                        Intuit.Ipp.OAuth2PlatformClient.TokenResponse responce = Client.GetBearerTokenAsync(code).Result;
                        var refreshToken = setting.FirstOrDefault(x => x.SettingOption == "QBApiToken");
                        if (responce != null && !string.IsNullOrWhiteSpace(responce.RefreshToken))
                        {
                            if (refreshToken != null)
                            {
                                refreshToken.Value = responce.RefreshToken;
                            }
                            else
                            {
                                Setting realmrt = new Setting();
                                realmrt.SettingOption = "QBApiToken";
                                realmrt.Value = responce.RefreshToken;
                                realmrt.DisplayLabel = "Quick Book API Token";
                                db.Setting.Add(realmrt);
                            }
                        }
                    }
                    db.SaveChanges();
                }
                response.Message = "QuickBook connected successfully.";
                return response;
            }
            catch (Exception)
            {
                response.Message = "QuickBook connection failed.";
                return response;
            }
        }
    }



    public class QuickBookHelper
    {

        public QuickBookHelper()
        {
        }

        #region Find Customer By DisplayName
        public Intuit.Ipp.Data.Customer FindCustomerByDisplayName(ServiceContext qboContextoAuth, QBCustomerModel customerModel)
        {
            QueryService<Intuit.Ipp.Data.Customer> entityQuery = new QueryService<Intuit.Ipp.Data.Customer>(qboContextoAuth);
            customerModel.DisplayName = customerModel.DisplayName.Replace("'", "\\'").Replace("’", "\\'").Replace(":", "").Trim();
            customerModel.CompanyName = customerModel.CompanyName.Replace("'", "\\'").Replace("’", "\\'").Replace(":", "").Trim();
            return entityQuery.ExecuteIdsQuery("SELECT * FROM Customer where  DisplayName in ('" + customerModel.DisplayName + "', '" + customerModel.CompanyName + "')").FirstOrDefault<Intuit.Ipp.Data.Customer>();
        }
        #endregion

        #region Find Vendor By DisplayName
        public Vendor FindVendorByDisplayName(ServiceContext qboContextoAuth, QBVendorModel vendorModel)
        {
            QueryService<Vendor> entityQuery = new QueryService<Vendor>(qboContextoAuth);
            vendorModel.DisplayName = vendorModel.DisplayName.Replace("'", "\\'").Replace("’", "\\'").Replace(":", "").Trim();
            vendorModel.CompanyName = vendorModel.CompanyName.Replace("'", "\\'").Replace("’", "\\'").Replace(":", "").Trim();
            return entityQuery.ExecuteIdsQuery("SELECT * FROM Vendor where DisplayName in ('" + vendorModel.DisplayName + "', '" + vendorModel.CompanyName + "')").FirstOrDefault<Vendor>();
        }
        #endregion

        #region Find Invoice By Id
        public Intuit.Ipp.Data.Invoice FindInvoiceById(ServiceContext qboContextoAuth, int invoiceId)
        {
            QueryService<Intuit.Ipp.Data.Invoice> entityQuery = new QueryService<Intuit.Ipp.Data.Invoice>(qboContextoAuth);
            return entityQuery.ExecuteIdsQuery("SELECT * FROM Invoice where  id='" + invoiceId + "'").FirstOrDefault<Intuit.Ipp.Data.Invoice>();
        }

        public Intuit.Ipp.Data.Customer FindCustomerById(ServiceContext qboContextoAuth, int customerId)
        {
            QueryService<Intuit.Ipp.Data.Customer> entityQuery = new QueryService<Intuit.Ipp.Data.Customer>(qboContextoAuth);
            return entityQuery.ExecuteIdsQuery("SELECT * FROM Customer where  id='" + customerId + "'").FirstOrDefault<Intuit.Ipp.Data.Customer>();
        }
        #endregion


        #region Find Invoice By Id
        //public List<Intuit.Ipp.Data.Invoice> GetAllInvoices(ServiceContext qboContextoAuth)
        //{
        //    QueryService<Intuit.Ipp.Data.Invoice> entityQuery = new QueryService<Intuit.Ipp.Data.Invoice>(qboContextoAuth);
        //    return entityQuery.ExecuteIdsQuery("SELECT * FROM Invoice Order by Id").ToList<Intuit.Ipp.Data.Invoice>();
        //}
        public List<Intuit.Ipp.Data.Invoice> GetAllInvoices(ServiceContext qboContextoAuth, int maxQBIvoiceId)
        {
            var allInvoices = new List<Intuit.Ipp.Data.Invoice>();
            int startPosition = 1;
            int batchSize = 10;

            QueryService<Intuit.Ipp.Data.Invoice> entityQuery = new QueryService<Intuit.Ipp.Data.Invoice>(qboContextoAuth);

            while (true)
            {
                // Construct the query with pagination parameters
                var query = $"SELECT * FROM Invoice WHERE Id < '{maxQBIvoiceId}' ORDER BY Id desc STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM Invoice ORDER BY Id desc STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                var paginatedInvoices = entityQuery.ExecuteIdsQuery(query).ToList();

                if (paginatedInvoices.Count == 0)
                    break; // Exit the loop if there are no more records to fetch

                allInvoices.AddRange(paginatedInvoices);
                startPosition += batchSize;
            }

            return allInvoices;
        }

        public List<Intuit.Ipp.Data.Invoice> GetAllInvoicesBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Invoice> entityQuery = new QueryService<Intuit.Ipp.Data.Invoice>(qboContextoAuth);
                var query = $"SELECT * FROM Invoice WHERE Metadata.CreateTime < '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime desc MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }


            //    if (paginatedInvoices.Count == 0)
            //        break; // Exit the loop if there are no more records to fetch

            //    allInvoices.AddRange(paginatedInvoices);
            //    startPosition += batchSize;
            //}

            //return allInvoices;
        }

        public List<Intuit.Ipp.Data.Invoice> GetAllInvoicesPeriodicallyBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Invoice> entityQuery = new QueryService<Intuit.Ipp.Data.Invoice>(qboContextoAuth);

                //while (true)
                //{
                // Construct the query with pagination parameters
                //var query = $"SELECT * FROM Invoice WHERE Id < '{maxQBIvoiceId}' ORDER BY Metadata.CreateTime desc STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                var query = $"SELECT * FROM Invoice WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM Invoice ORDER BY Id desc STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }


            //    if (paginatedInvoices.Count == 0)
            //        break; // Exit the loop if there are no more records to fetch

            //    allInvoices.AddRange(paginatedInvoices);
            //    startPosition += batchSize;
            //}

            //return allInvoices;
        }

        public Intuit.Ipp.Data.Invoice GetQuickBookInvoiceById(ServiceContext qboContextoAuth, string id)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Invoice> entityQuery = new QueryService<Intuit.Ipp.Data.Invoice>(qboContextoAuth);
                if (!string.IsNullOrWhiteSpace(id))
                {
                    var query = $"SELECT * FROM Invoice WHERE  id='" + id + "'";
                    return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Get All Attachments
        public List<Intuit.Ipp.Data.Attachable> GetAllAttachements(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;
                QueryService<Intuit.Ipp.Data.Attachable> entityQuery = new QueryService<Intuit.Ipp.Data.Attachable>(qboContextoAuth);
                var query = $"SELECT * FROM Attachable WHERE Metadata.CreateTime < '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime desc MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.Attachable> GetAllExpenseAttachements(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;
                QueryService<Intuit.Ipp.Data.Attachable> entityQuery = new QueryService<Intuit.Ipp.Data.Attachable>(qboContextoAuth);
                var query = $"SELECT * FROM Attachable WHERE AttachableRef.EntityRef.Type = 'Purchase' AND Metadata.CreateTime < '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime desc MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.Attachable> GetAllPeriodicallyAttachements(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;
                QueryService<Intuit.Ipp.Data.Attachable> entityQuery = new QueryService<Intuit.Ipp.Data.Attachable>(qboContextoAuth);
                var query = $"SELECT * FROM Attachable WHERE AttachableRef.EntityRef.Type = 'Purchase' AND Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }


        public List<Intuit.Ipp.Data.Attachable> GetAllInvoiceAttchmenById(ServiceContext qboContextoAuth, string invoiceId)
        {
            try
            {
                int batchSize = 100;
                QueryService<Intuit.Ipp.Data.Attachable> entityQuery = new QueryService<Intuit.Ipp.Data.Attachable>(qboContextoAuth);
                var query = $"SELECT * FROM Attachable where AttachableRef.EntityRef.Type = 'invoice' and AttachableRef.EntityRef.value = '{invoiceId}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Get All Active Product
        public List<Intuit.Ipp.Data.Item> GetAllActiveProduct(ServiceContext qboContextoAuth)
        {
            var allProduct = new List<Intuit.Ipp.Data.Item>();
            int startPosition = 1;
            int batchSize = 100;

            QueryService<Intuit.Ipp.Data.Item> entityQuery = new QueryService<Intuit.Ipp.Data.Item>(qboContextoAuth);

            while (true)
            {
                // Construct the query with pagination parameters
                var query = $"SELECT * FROM Item WHERE Active = true ORDER BY Id STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM Item ORDER BY Name STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                var paginatedItem = entityQuery.ExecuteIdsQuery(query).ToList();

                if (paginatedItem.Count == 0)
                    break; // Exit the loop if there are no more records to fetch

                allProduct.AddRange(paginatedItem);
                startPosition += batchSize;
            }

            return allProduct;
        }
        #endregion


        #region Find Payment By Id
        public Intuit.Ipp.Data.Payment FindPaymentById(ServiceContext qboContextoAuth, int paymentId)
        {
            QueryService<Intuit.Ipp.Data.Payment> entityQuery = new QueryService<Intuit.Ipp.Data.Payment>(qboContextoAuth);
            return entityQuery.ExecuteIdsQuery("SELECT * FROM Payment where  id='" + paymentId + "'").FirstOrDefault<Intuit.Ipp.Data.Payment>();
        }
        #endregion

        #region Find PurchaseOrder By Id
        public Intuit.Ipp.Data.PurchaseOrder FindPurchaseOrderById(ServiceContext qboContextoAuth, int purchaseOrderId)
        {
            QueryService<Intuit.Ipp.Data.PurchaseOrder> entityQuery = new QueryService<Intuit.Ipp.Data.PurchaseOrder>(qboContextoAuth);
            Intuit.Ipp.Data.PurchaseOrder purchaseOrder = entityQuery.ExecuteIdsQuery("SELECT * FROM PurchaseOrder where  id='" + purchaseOrderId + "'").FirstOrDefault<Intuit.Ipp.Data.PurchaseOrder>();
            return purchaseOrder;
        }
        #endregion

        #region Find Item By Name
        public Intuit.Ipp.Data.Item FindItemByName(ServiceContext qboContextoAuth, string itemName)
        {
            itemName = itemName.Replace("'", "\\'").Replace("’", "\\'").Replace(":", "").Trim();
            QueryService<Intuit.Ipp.Data.Item> entityQuery = new QueryService<Intuit.Ipp.Data.Item>(qboContextoAuth);
            Intuit.Ipp.Data.Item item = entityQuery.ExecuteIdsQuery("SELECT * FROM Item where  name='" + itemName + "'").FirstOrDefault<Intuit.Ipp.Data.Item>();
            return item;
        }
        #endregion

        #region Get All Product
        public List<Intuit.Ipp.Data.Item> GetAllProduct(ServiceContext qboContextoAuth, int productId)
        {
            var allProduct = new List<Intuit.Ipp.Data.Item>();
            int startPosition = 1;
            int batchSize = 100;

            QueryService<Intuit.Ipp.Data.Item> entityQuery = new QueryService<Intuit.Ipp.Data.Item>(qboContextoAuth);

            while (true)
            {
                // Construct the query with pagination parameters
                var query = $"SELECT * FROM Item WHERE Id > '{productId}' ORDER BY Id STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM Item ORDER BY Name STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                var paginatedItem = entityQuery.ExecuteIdsQuery(query).ToList();

                if (paginatedItem.Count == 0)
                    break; // Exit the loop if there are no more records to fetch

                allProduct.AddRange(paginatedItem);
                startPosition += batchSize;
            }

            return allProduct;
        }

        public List<Intuit.Ipp.Data.Item> GetAllProductBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Item> entityQuery = new QueryService<Intuit.Ipp.Data.Item>(qboContextoAuth);
                var query = $"SELECT * FROM Item WHERE Type = 'Service'  ORDER BY Metadata.CreateTime desc MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.Item> GetAllProductPeriodicallyBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Item> entityQuery = new QueryService<Intuit.Ipp.Data.Item>(qboContextoAuth);
                var query = $"SELECT * FROM Item WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.Item GetItemCodeById(ServiceContext qboContextoAuth, string itemCodeId)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Item> entityQuery = new QueryService<Intuit.Ipp.Data.Item>(qboContextoAuth);
                var query = $"SELECT * FROM Item WHERE Id = '{itemCodeId}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Get All By Account
        public List<Intuit.Ipp.Data.Account> GetAllAccount(ServiceContext qboContextoAuth, int accountId)
        {
            var allProduct = new List<Intuit.Ipp.Data.Account>();
            int startPosition = 1;
            int batchSize = 100;

            QueryService<Intuit.Ipp.Data.Account> entityQuery = new QueryService<Intuit.Ipp.Data.Account>(qboContextoAuth);

            while (true)
            {
                // Construct the query with pagination parameters
                var query = $"SELECT * FROM Account WHERE Id > '{accountId}' ORDER BY Id STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM Account ORDER BY Name STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                var paginatedItem = entityQuery.ExecuteIdsQuery(query).ToList();

                if (paginatedItem.Count == 0)
                    break; // Exit the loop if there are no more records to fetch

                allProduct.AddRange(paginatedItem);
                startPosition += batchSize;
            }

            return allProduct;
        }

        public List<Intuit.Ipp.Data.Account> GetAllGLCodeBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Account> entityQuery = new QueryService<Intuit.Ipp.Data.Account>(qboContextoAuth);
                var query = $"SELECT * FROM Account WHERE Metadata.CreateTime < '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime desc MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


        #region Get All Vendor
        public List<Intuit.Ipp.Data.Vendor> GetAllVendorBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Vendor> entityQuery = new QueryService<Intuit.Ipp.Data.Vendor>(qboContextoAuth);
                var query = $"SELECT * FROM Vendor WHERE Metadata.CreateTime < '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime desc MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.Vendor GetVendorById(ServiceContext qboContextoAuth, string vendorId)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Vendor> entityQuery = new QueryService<Intuit.Ipp.Data.Vendor>(qboContextoAuth);
                var query = $"SELECT * FROM Vendor WHERE Id = '{vendorId}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Get All User
        public List<Intuit.Ipp.Data.Employee> GetAllEmployeeBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;
                QueryService<Intuit.Ipp.Data.Employee> entityQuery = new QueryService<Intuit.Ipp.Data.Employee>(qboContextoAuth);
                var query = $"SELECT * FROM Employee WHERE Metadata.CreateTime < '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime desc MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.Employee GetEmployeeById(ServiceContext qboContextoAuth, string employeeId)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Employee> entityQuery = new QueryService<Intuit.Ipp.Data.Employee>(qboContextoAuth);
                var query = $"SELECT * FROM Employee WHERE Id = '{employeeId}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Get All Account
        public List<Intuit.Ipp.Data.Customer> GetAllCustomer(ServiceContext qboContextoAuth, int customerId)
        {
            var allCustomer = new List<Intuit.Ipp.Data.Customer>();
            int startPosition = 1;
            int batchSize = 100;

            QueryService<Intuit.Ipp.Data.Customer> entityQuery = new QueryService<Intuit.Ipp.Data.Customer>(qboContextoAuth);

            while (true)
            {
                // Construct the query with pagination parameters
                var query = $"SELECT * FROM Customer WHERE Id > '{customerId}' ORDER BY FullyQualifiedName STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM Customer ORDER BY FullyQualifiedName STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                var paginatedCustomer = entityQuery.ExecuteIdsQuery(query).ToList();

                if (paginatedCustomer.Count == 0)
                    break; // Exit the loop if there are no more records to fetch

                allCustomer.AddRange(paginatedCustomer);
                startPosition += batchSize;
            }

            return allCustomer;
        }

        public List<Intuit.Ipp.Data.Customer> GetAllCustomerPeriodicallyBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Customer> entityQuery = new QueryService<Intuit.Ipp.Data.Customer>(qboContextoAuth);
                var query = $"SELECT * FROM Customer WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.Customer GetCustomerById(ServiceContext qboContextoAuth, string customerId)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Customer> entityQuery = new QueryService<Intuit.Ipp.Data.Customer>(qboContextoAuth);
                var query = $"SELECT * FROM Customer WHERE Id = '{customerId}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.Class> GetAllItemClassPeriodicallyBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Class> entityQuery = new QueryService<Intuit.Ipp.Data.Class>(qboContextoAuth);
                var query = $"SELECT * FROM Class WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.Class GetItemClassById(ServiceContext qboContextoAuth, string id)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Class> entityQuery = new QueryService<Intuit.Ipp.Data.Class>(qboContextoAuth);
                var query = $"SELECT * FROM Class WHERE Id = '{id}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.PaymentMethod> GetAllPaymentMethodPeriodicallyBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.PaymentMethod> entityQuery = new QueryService<Intuit.Ipp.Data.PaymentMethod>(qboContextoAuth);
                var query = $"SELECT * FROM PaymentMethod WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.PaymentMethod GetPaymentMethodById(ServiceContext qboContextoAuth, string paymentId)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.PaymentMethod> entityQuery = new QueryService<Intuit.Ipp.Data.PaymentMethod>(qboContextoAuth);
                var query = $"SELECT * FROM PaymentMethod WHERE Id = '{paymentId}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.Account> GetAllGLCodePeriodicallyBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Account> entityQuery = new QueryService<Intuit.Ipp.Data.Account>(qboContextoAuth);
                var query = $"SELECT * FROM Account WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.Vendor> GetAllVendorPeriodicallyBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Vendor> entityQuery = new QueryService<Intuit.Ipp.Data.Vendor>(qboContextoAuth);
                var query = $"SELECT * FROM Vendor WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.Account GetGLCodeById(ServiceContext qboContextoAuth, string glCodeId)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Account> entityQuery = new QueryService<Intuit.Ipp.Data.Account>(qboContextoAuth);
                var query = $"SELECT * FROM Account WHERE Id = '{glCodeId}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.Department> GetAllDepartmentPeriodicallyBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Department> entityQuery = new QueryService<Intuit.Ipp.Data.Department>(qboContextoAuth);
                var query = $"SELECT * FROM Department WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.Department GetDepartmentById(ServiceContext qboContextoAuth, string locationId)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Department> entityQuery = new QueryService<Intuit.Ipp.Data.Department>(qboContextoAuth);
                var query = $"SELECT * FROM Department WHERE Id = '{locationId}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.Term GetPaymentTermById(ServiceContext qboContextoAuth, string termId)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Term> entityQuery = new QueryService<Intuit.Ipp.Data.Term>(qboContextoAuth);
                var query = $"SELECT * FROM Term WHERE Id = '{termId}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Get All Payment
        public List<Intuit.Ipp.Data.Payment> GetAllPayment(ServiceContext qboContextoAuth, int paymentId)
        {
            var allPayment = new List<Intuit.Ipp.Data.Payment>();
            int startPosition = 1;
            int batchSize = 100;

            QueryService<Intuit.Ipp.Data.Payment> entityQuery = new QueryService<Intuit.Ipp.Data.Payment>(qboContextoAuth);

            while (true)
            {
                // Construct the query with pagination parameters
                var query = $"SELECT * FROM Payment WHERE Id > '{paymentId}' ORDER BY Id STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM Payment ORDER BY TxnDate DESC STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                var paginatedPayment = entityQuery.ExecuteIdsQuery(query).ToList();

                if (paginatedPayment.Count == 0)
                    break; // Exit the loop if there are no more records to fetch

                allPayment.AddRange(paginatedPayment);
                startPosition += batchSize;
            }

            return allPayment;
        }

        public List<Intuit.Ipp.Data.Payment> GetAllPayments(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                var allInvoices = new List<Intuit.Ipp.Data.Payment>();
                int startPosition = 1;
                int batchSize = 100;
                while (true)
                {
                    QueryService<Intuit.Ipp.Data.Payment> entityQuery = new QueryService<Intuit.Ipp.Data.Payment>(qboContextoAuth);
                    var query = $"SELECT * FROM Payment WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime desc STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                    var paginatedPayment = entityQuery.ExecuteIdsQuery(query).ToList();

                    if (paginatedPayment.Count == 0)
                        break; // Exit the loop if there are no more records to fetch

                    allInvoices.AddRange(paginatedPayment);
                    startPosition += batchSize;
                }

                return allInvoices;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.Payment> GetAllPaymentPeriodicallyBatches(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Payment> entityQuery = new QueryService<Intuit.Ipp.Data.Payment>(qboContextoAuth);
                var query = $"SELECT * FROM Payment WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.Payment GetPaymentById(ServiceContext qboContextoAuth, string paymentId)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Payment> entityQuery = new QueryService<Intuit.Ipp.Data.Payment>(qboContextoAuth);
                var query = $"SELECT * FROM Payment WHERE Id = '{paymentId}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Get All Expense
        public List<Intuit.Ipp.Data.Purchase> GetAllPurchase(ServiceContext qboContextoAuth, int purchaseId)
        {
            var allPurchase = new List<Intuit.Ipp.Data.Purchase>();
            int startPosition = 1;
            int batchSize = 100;

            QueryService<Intuit.Ipp.Data.Purchase> entityQuery = new QueryService<Intuit.Ipp.Data.Purchase>(qboContextoAuth);

            while (true)
            {
                // Construct the query with pagination parameters
                var query = $"SELECT * FROM Purchase WHERE Id > '{purchaseId}' ORDER BY Id STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM Purchase ORDER BY TxnDate DESC STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                var paginatedPurchase = entityQuery.ExecuteIdsQuery(query).ToList();

                if (paginatedPurchase.Count == 0)
                    break; // Exit the loop if there are no more records to fetch

                allPurchase.AddRange(paginatedPurchase);
                startPosition += batchSize;
            }

            return allPurchase;
        }

        public List<Intuit.Ipp.Data.Purchase> GetAllExpense(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Purchase> entityQuery = new QueryService<Intuit.Ipp.Data.Purchase>(qboContextoAuth);
                var query = $"SELECT * FROM Purchase WHERE Metadata.CreateTime < '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' AND PaymentType = 'Expense' ORDER BY Metadata.CreateTime desc MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.Purchase> GetAllExpensePeriodically(ServiceContext qboContextoAuth, DateTime minCreateDate)
        {
            try
            {
                int batchSize = 100;

                QueryService<Intuit.Ipp.Data.Purchase> entityQuery = new QueryService<Intuit.Ipp.Data.Purchase>(qboContextoAuth);
                var query = $"SELECT * FROM Purchase WHERE Metadata.CreateTime > '{minCreateDate.ToString("yyyy-MM-ddTHH:mm:sszzz")}' AND PaymentType = 'Expense' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Intuit.Ipp.Data.Attachable> GetAllExpenseAttchmenById(ServiceContext qboContextoAuth, string expenseId)
        {
            try
            {
                int batchSize = 100;
                QueryService<Intuit.Ipp.Data.Attachable> entityQuery = new QueryService<Intuit.Ipp.Data.Attachable>(qboContextoAuth);
                var query = $"SELECT * FROM Attachable where AttachableRef.EntityRef.Type = 'Purchase' and AttachableRef.EntityRef.value = '{expenseId}' ORDER BY Metadata.CreateTime ASC MAXRESULTS {batchSize}";
                return entityQuery.ExecuteIdsQuery(query).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Intuit.Ipp.Data.Purchase GetExpenseById(ServiceContext qboContextoAuth, string expenseId)
        {
            try
            {
                QueryService<Intuit.Ipp.Data.Purchase> entityQuery = new QueryService<Intuit.Ipp.Data.Purchase>(qboContextoAuth);
                var query = $"SELECT * FROM Purchase WHERE Id = '{expenseId}'";
                return entityQuery.ExecuteIdsQuery(query).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }


        #endregion

        #region Get All Purchase Expense
        public List<Intuit.Ipp.Data.PurchaseOrder> GetAllExpensePurchase(ServiceContext qboContextoAuth, int expurchaseId)
        {
            var allPurchase = new List<Intuit.Ipp.Data.PurchaseOrder>();
            int startPosition = 1;
            int batchSize = 100;

            QueryService<Intuit.Ipp.Data.PurchaseOrder> entityQuery = new QueryService<Intuit.Ipp.Data.PurchaseOrder>(qboContextoAuth);

            while (true)
            {
                // Construct the query with pagination parameters
                var query = $"SELECT * FROM PurchaseOrder WHERE Id > '{expurchaseId}' ORDER BY Id STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM PurchaseOrder ORDER BY TxnDate DESC STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                var paginatedPurchase = entityQuery.ExecuteIdsQuery(query).ToList();

                if (paginatedPurchase.Count == 0)
                    break; // Exit the loop if there are no more records to fetch

                allPurchase.AddRange(paginatedPurchase);
                startPosition += batchSize;
            }

            return allPurchase;
        }
        #endregion

        #region Get All ExpenseBill
        public List<Intuit.Ipp.Data.Bill> GetAllExpenseBill(ServiceContext qboContextoAuth, int expurchaseId)
        {
            var allExpenseBill = new List<Intuit.Ipp.Data.Bill>();
            int startPosition = 1;
            int batchSize = 100;

            QueryService<Intuit.Ipp.Data.Bill> entityQuery = new QueryService<Intuit.Ipp.Data.Bill>(qboContextoAuth);

            while (true)
            {
                // Construct the query with pagination parameters
                var query = $"SELECT * FROM Bill WHERE Id > '{expurchaseId}' ORDER BY Id STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM Bill ORDER BY TxnDate DESC STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                var paginatedExpenseBill = entityQuery.ExecuteIdsQuery(query).ToList();

                if (paginatedExpenseBill.Count == 0)
                    break; // Exit the loop if there are no more records to fetch

                allExpenseBill.AddRange(paginatedExpenseBill);
                startPosition += batchSize;
            }

            return allExpenseBill;
        }
        #endregion

        #region Get All ExpenseBill
        public List<Intuit.Ipp.Data.BillPayment> GetAllBillPayment(ServiceContext qboContextoAuth, int billPaymentId)
        {
            var allBillPayment = new List<Intuit.Ipp.Data.BillPayment>();
            int startPosition = 1;
            int batchSize = 100;

            QueryService<Intuit.Ipp.Data.BillPayment> entityQuery = new QueryService<Intuit.Ipp.Data.BillPayment>(qboContextoAuth);

            while (true)
            {
                // Construct the query with pagination parameters
                var query = $"SELECT * FROM BillPayment WHERE Id > '{billPaymentId}' ORDER BY Id STARTPOSITION {startPosition} MAXRESULTS {batchSize}";
                //var query = $"SELECT * FROM BillPayment ORDER BY TxnDate DESC STARTPOSITION {startPosition} MAXRESULTS {batchSize}";

                // Execute the query
                var paginatedBillPayment = entityQuery.ExecuteIdsQuery(query).ToList();

                if (paginatedBillPayment.Count == 0)
                    break; // Exit the loop if there are no more records to fetch

                allBillPayment.AddRange(paginatedBillPayment);
                startPosition += batchSize;
            }

            return allBillPayment;
        }
        #endregion

        public Account FindAccountById(ServiceContext qboContextoAuth, string accountId)
        {
            QueryService<Account> entityQuery = new(qboContextoAuth);
            return entityQuery.ExecuteIdsQuery($"SELECT * FROM Account WHERE Id ='{accountId}'").FirstOrDefault();
        }

        public Account FindOrAddAccount(ServiceContext context, AccountTypeEnum accountType, AccountClassificationEnum classification)
        {
            Account typeOfAccount = null;
            List<Account> listOfAccount = FindAll<Account>(context, new Account(), 1, 500);
            if (listOfAccount.Count > 0)
            {
                foreach (Account acc in listOfAccount)
                {
                    if (acc.AccountType == accountType && acc.Classification == classification && acc.status != EntityStatusEnum.SyncError)
                    {
                        typeOfAccount = acc;
                        break;
                    }
                }
            }

            if (typeOfAccount == null)
            {
                typeOfAccount = CreateAccount(context, accountType, classification);
            }

            return typeOfAccount;
        }

        public Account CreateAccount(ServiceContext context, AccountTypeEnum accountType, AccountClassificationEnum classification)
        {
            DataService service = new DataService(context);
            Account account = new Account();
            string guid = GetGuid();
            account.Name = "Name_" + guid;
            account.FullyQualifiedName = account.Name;
            account.Classification = classification;
            account.ClassificationSpecified = true;
            account.AccountType = accountType;
            account.AccountTypeSpecified = true;
            account.CurrencyRef = new ReferenceType()
            {
                name = "United States Dollar",
                Value = "USD"
            };
            return service.Add<Account>(account);
        }

        #region Data Service
        public T Add<T>(ServiceContext context, T entity) where T : IEntity
        {
            try
            {
                //Initializing the Dataservice object with ServiceContext
                DataService service = new DataService(context);
                T added = service.Add<T>(entity);
                return added;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public T FindById<T>(ServiceContext context, T entity) where T : IEntity
        {
            DataService service = new DataService(context);
            T foundEntity = service.FindById(entity);
            return foundEntity;
        }

        public List<T> FindAll<T>(ServiceContext context, T entity, int startPosition = 1, int maxResults = 500) where T : IEntity
        {
            DataService service = new DataService(context);
            ReadOnlyCollection<T> entityList = service.FindAll(entity, startPosition, maxResults);
            return entityList.ToList<T>();
        }

        public T Update<T>(ServiceContext context, T entity) where T : IEntity
        {
            //initializing the dataservice object with servicecontext
            DataService service = new DataService(context);
            T updated = service.Update<T>(entity);
            return updated;
        }

        public string GetGuid()
        {
            return Guid.NewGuid().ToString("N");
        }

        public T Delete<T>(ServiceContext context, T entity) where T : IEntity
        {
            try
            {
                // Initializing the DataService object with ServiceContext
                DataService service = new DataService(context);

                // Deleting the entity
                T deleted = service.Delete<T>(entity);
                return deleted;
            }
            catch (Exception)
            {
                throw;
            }

        }
        #endregion

        #region Global Code
        public Dictionary<string, string> GetAccessToken(string clientID, string clientSecret, string refreshToken, string realmID, string appEnvironment, string returnUri)
        {
            //var scopes = new List<OidcScopes>
            //{
            //    OidcScopes.Accounting,
            //    OidcScopes.Payment
            //};
            //var oauth = new OAuth2Client(clientID, clientSecret, returnUri, appEnvironment);
            //var authURL = oauth.GetAuthorizationURL(scopes);

            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            var oauth2Client = new OAuth2Client(clientID, clientSecret, returnUri, appEnvironment); // appEnvironment is “sandbox” or “production”
            var tokenResp = oauth2Client.RefreshTokenAsync(refreshToken);
            tokenResp.Wait();
            var data = tokenResp.Result;

            if (!string.IsNullOrEmpty(data.Error) || string.IsNullOrEmpty(data.RefreshToken) ||
                  string.IsNullOrEmpty(data.AccessToken))
            {
                throw new Exception("Refresh token failed - " + data.Error);
            }
            if (!dictionary.ContainsKey("accessToken"))
            {
                dictionary.Add("accessToken", data.AccessToken);
            }
            if (!dictionary.ContainsKey("refreshToken"))
            {
                dictionary.Add("refreshToken", data.RefreshToken);
            }
            if (!dictionary.ContainsKey("realmId"))
            {
                dictionary.Add("realmId", realmID);
            }
            return dictionary;

        }
        #endregion
    }

    public class QBOServiceInitializer
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public string RealmId { get; set; }
        public string BaseURL { get; set; }
        public QBOServiceInitializer()
        {
        }

        public QBOServiceInitializer(string accessToken, string refreshToken, string realmId, string baseURL)
        {
            this.AccessToken = accessToken;
            this.RefreshToken = refreshToken;
            this.RealmId = realmId;
            this.BaseURL = baseURL;
        }

        public ServiceContext InitializeQBOServiceContextUsingoAuth()
        {
            //Initialize();
            OAuth2RequestValidator reqValidator = new OAuth2RequestValidator(this.AccessToken);
            ServiceContext context = new ServiceContext(this.RealmId, IntuitServicesType.QBO, reqValidator);

            //MinorVersion represents the latest features/fields in the xsd supported by the QBO apis.
            //Read more details here- https://developer.intuit.com/docs/0100_quickbooks_online/0200_dev_guides/accounting/querying_data

            context.IppConfiguration.MinorVersion.Qbo = "73";
            context.IppConfiguration.BaseUrl.Qbo = BaseURL;

            return context;
        }
    }

    public class QBCustomerModel
    {
        public string DisplayName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public TelephoneNumber Mobile { get; set; }
        public WebSiteAddress WebSiteAddress { get; set; }
        public EmailAddress PrimaryEmailAddr { get; set; }
        public PhysicalAddress PhysicalAddress { get; set; }
    }

    public class QBVendorModel
    {
        public string DisplayName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public TelephoneNumber Mobile { get; set; }
        public WebSiteAddress WebSiteAddress { get; set; }
        public EmailAddress PrimaryEmailAddr { get; set; }
        public PhysicalAddress PhysicalAddress { get; set; }
    }

}
