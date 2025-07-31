using Intuit.Ipp.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Customer = Rogue.Common.DBModels.Customer;


namespace Rogue.API.Repository
{
    public interface ICustomerRepo
    {
        /// <summary>
        /// Get all customer from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCustomer(SearchRequestModel searchRequest);
        ApiResponseModel GetAllCustomerTree();

        /// <summary>
        /// Get customer by perticular customer id from database.
        /// </summary>
        /// <param name="aFENumberId">The AFENumber identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomer(long customerId);

        /// <summary>
        /// Insert or update customer in database.
        /// </summary>
        /// <param name="request"><see cref="CustomerViewModel"/>The Customer model.</param>
        /// <param name="changesMadeBy">Current login user name.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveCustomer(CustomerViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete customer by perticular customer id from database.
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteCustomer(long customerId);
        ApiResponseModel AllDelete(List<long> ids);

        /// <summary>
        /// Check customer duplicate exist or not in database
        /// </summary>
        /// <param name="customerName">custome name for customer identifier</param>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        bool IsDuplicateCustomer(string customerName, long customerId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="CustomerViewModel"/> object.
        /// </returns>
        CustomerViewModel Add();

        /// <summary>
        /// Get UOM list based on customer
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="CustomerViewModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomerUOMOnly(long customerId);

        Task<ApiResponseModel> ImportExcelSave(List<CustomerViewModelExcelViewModel> request, Guid adminUserId);
        ApiResponseModel GetCustomerNameByCustomerId(long customerId);
    }

    public class CustomerRepo : ICustomerRepo
    {
        private readonly ILogger<CustomerRepo> _logger;
        public RogueDbContext db;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly IBillDotComRepository _billDotComRepository;
        private readonly IConfiguration _configuration;
        public IHostEnvironment _hostingEnvironment;
        private IWebHostEnvironment _hostEnvironment;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public CustomerRepo(ILogger<CustomerRepo> logger, IHostEnvironment hostingEnvironment, IWebHostEnvironment environment, RogueDbContext _db, IQuickbookRepository quickbookRepository, IConfiguration configuration, IBillDotComRepository billDotComRepository, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _quickbookRepository = quickbookRepository;
            _configuration = configuration;
            _billDotComRepository = billDotComRepository;
            _hostingEnvironment = hostingEnvironment;
            _hostEnvironment = environment;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllCustomer(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                CustomerViewModelData customerViewModelData = new CustomerViewModelData();
                IQueryable<CustomerViewModel> customerViewModels = (from cst in db.Customer
                                                                    join a in db.StateMaster on cst.StateId equals a.StateId into aa
                                                                    from sm in aa.DefaultIfEmpty()
                                                                    join b in db.CountyMaster on cst.CountyId equals b.CountyId into bb
                                                                    from counm in bb.DefaultIfEmpty()
                                                                    join c in db.CityMaster on cst.CityId equals c.CityId into cc
                                                                    from cm in cc.DefaultIfEmpty()
                                                                    join ctrm in db.CustomTaxRatesMaster on cst.CustomTaxRatesId equals ctrm.Id into ctr
                                                                    from ct in ctr.DefaultIfEmpty()
                                                                    join pmts in db.PaymentTerms on cst.PaymentCycleId equals pmts.id into pts
                                                                    from pc in pts.DefaultIfEmpty()
                                                                    join g in db.Customer on cst.ParentCustomerId equals g.CustomerId into gg
                                                                    from pcst in gg.DefaultIfEmpty()
                                                                    where cst.Status != (int)StatusEnum.Deleted
                                                                    orderby cst.CustomerName
                                                                    select new CustomerViewModel()
                                                                    {
                                                                        CustomerId = cst.CustomerId,
                                                                        CustomerName = cst.CustomerName,
                                                                        Phone = cst.Phone,
                                                                        Email = cst.Email.ToLower(),
                                                                        Description = cst.Description,
                                                                        Address = cst.Address,
                                                                        City = cm.CityName,
                                                                        State = sm.StateName,
                                                                        County = counm.CountyName,
                                                                        ZipCode = cst.ZipCode,
                                                                        OvertimeRateEnabled = cst.OvertimeRateEnabled,
                                                                        OvertimeRate = cst.OvertimeRate,
                                                                        CreatedBy = cst.CreatedBy,
                                                                        CreatedDate = cst.CreatedDate,
                                                                        UpdatedBy = cst.UpdatedBy,
                                                                        UpdatedDate = cst.UpdatedDate,
                                                                        Status = cst.Status,
                                                                        CustomTaxRate = ct == null ? "" : ct.CustomTaxName,
                                                                        PaymentCycle = pc == null ? "" : pc.name,
                                                                        CustomerSalesTaxTypeId = cst.CustomerSalesTaxTypeId,
                                                                        BranchNameList = (from blm in db.BranchLocationCustomerMapping
                                                                                          join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                                                                          where blm.CustomerId == cst.CustomerId
                                                                                          select bl.BranchLocationName
                                                                                           ).ToList(),
                                                                        ParentCustomerName = pcst == null ? "" : pcst.CustomerName
                                                                    });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    customerViewModels = customerViewModels.Where(c => c.CustomerName.ToLower().Contains(searchTextLower) || c.Phone.ToLower().Contains(searchTextLower) ||
                                     (c.Email != null && c.Email.ToLower().Contains(searchTextLower)) ||
                                     (c.Address != null && c.Address.ToLower().Contains(searchTextLower)) ||
                                     (c.ParentCustomerName != null && c.ParentCustomerName.ToLower().Contains(searchTextLower))
                                     );
                }
                customerViewModels = customerViewModels.ApplyFiltering(searchRequest.request.Filters);
                customerViewModelData.Total = customerViewModels.Count();
                customerViewModels = customerViewModels.ApplySorting(searchRequest.request.Sorts);
                customerViewModels = customerViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                customerViewModelData.Data = customerViewModels.ToList();
                response.Data = customerViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo GetAllCustomer - {ex}");
                return null;
            }
        }
        public ApiResponseModel GetAllCustomerTree()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                CustomerViewModelData customerViewModelData = new CustomerViewModelData();

                var customerViewModels = (from cst in db.Customer
                                          join a in db.StateMaster on cst.StateId equals a.StateId into aa
                                          from sm in aa.DefaultIfEmpty()
                                          join b in db.CountyMaster on cst.CountyId equals b.CountyId into bb
                                          from counm in bb.DefaultIfEmpty()
                                          join c in db.CityMaster on cst.CityId equals c.CityId into cc
                                          from cm in cc.DefaultIfEmpty()
                                          join ctrm in db.CustomTaxRatesMaster on cst.CustomTaxRatesId equals ctrm.Id into ctr
                                          from ct in ctr.DefaultIfEmpty()
                                          join pmts in db.PaymentTerms on cst.PaymentCycleId equals pmts.id into pts
                                          from pc in pts.DefaultIfEmpty()
                                          join g in db.Customer on cst.ParentCustomerId equals g.CustomerId into gg
                                          from pcst in gg.DefaultIfEmpty()
                                          where cst.Status != (int)StatusEnum.Deleted
                                          orderby cst.CustomerName
                                          select new CustomerViewModel
                                          {
                                              CustomerId = cst.CustomerId,
                                              CustomerName = cst.CustomerName,
                                              Phone = cst.Phone,
                                              Email = cst.Email.ToLower(),
                                              Description = cst.Description,
                                              Address = cst.Address,
                                              City = cm.CityName,
                                              State = sm.StateName,
                                              County = counm.CountyName,
                                              ZipCode = cst.ZipCode,
                                              OvertimeRateEnabled = cst.OvertimeRateEnabled,
                                              OvertimeRate = cst.OvertimeRate,
                                              CreatedBy = cst.CreatedBy,
                                              CreatedDate = cst.CreatedDate,
                                              UpdatedBy = cst.UpdatedBy,
                                              UpdatedDate = cst.UpdatedDate,
                                              Status = cst.Status,
                                              CustomTaxRate = ct == null ? "" : ct.CustomTaxName,
                                              PaymentCycle = pc == null ? "" : pc.name,
                                              CustomerSalesTaxTypeId = cst.CustomerSalesTaxTypeId,
                                              ParentCustomerId = cst.ParentCustomerId,
                                              ParentCustomerName = pcst == null ? "" : pcst.CustomerName,
                                              BranchNameList = (from blm in db.BranchLocationCustomerMapping
                                                                join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                                                where blm.CustomerId == cst.CustomerId
                                                                select bl.BranchLocationName).ToList()
                                          }).ToList();

                customerViewModelData.Total = customerViewModels.Count;
                customerViewModelData.Data = customerViewModels;
                response.Data = customerViewModelData;
                response.Code = (int)HttpStatusCode.OK;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo GetAllCustomerTree - {ex}");
                return new ApiResponseModel
                {
                    Code = (int)HttpStatusCode.InternalServerError,
                    Message = "Internal server error"
                };
            }
        }
        public ApiResponseModel GetCustomer(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerViewModel customerViewModel = (from c in db.Customer
                                                       where c.Status != (int)StatusEnum.Deleted
                                                       && c.CustomerId == customerId
                                                       orderby c.CustomerName
                                                       select new CustomerViewModel()
                                                       {
                                                           CustomerId = c.CustomerId,
                                                           CustomerName = c.CustomerName,
                                                           Phone = c.Phone,
                                                           Email = c.Email.ToLower(),
                                                           FaxNumber = c.FaxNumber,
                                                           Description = c.Description,
                                                           Address = c.Address,
                                                           CityId = c.CityId,
                                                           StateId = c.StateId,
                                                           CountyId = c.CountyId,
                                                           ZipCode = c.ZipCode,
                                                           OvertimeRateEnabled = c.OvertimeRateEnabled,
                                                           OvertimeRate = c.OvertimeRate,
                                                           CustomerSalesTaxTypeId = c.CustomerSalesTaxTypeId,
                                                           CustomTaxRatesId = c.CustomTaxRatesId,
                                                           CreatedBy = c.CreatedBy,
                                                           CreatedDate = c.CreatedDate,
                                                           UpdatedBy = c.UpdatedBy,
                                                           UpdatedDate = c.UpdatedDate,
                                                           Status = c.Status,
                                                           IsShowUOMStartEndDateInInvoice = c.IsShowUOMStartEndDateInInvoice,
                                                           InvoiceFileTypeId = c.InvoiceFileTypeId,
                                                           PaymentCycleId = c.PaymentCycleId,
                                                           IsSubCustomer = c.IsSubCustomer,
                                                           ParentCustomerId = c.ParentCustomerId
                                                       }).FirstOrDefault();
                if (customerViewModel != null)
                {
                    SaveDoc doc = new SaveDoc();

                    customerViewModel.Attachments = (from x in db.CustomerAttachment
                                                     where x.CustomerId == customerViewModel.CustomerId
                                                     select new CustomerAttachmentViewModel
                                                     {
                                                         CustomerId = customerViewModel.CustomerId,
                                                         AttachmentId = x.Id,
                                                         AttachmentDate = x.CreatedDate,
                                                         AttachmentPath = !string.IsNullOrWhiteSpace(x.DocumentPath) ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(x.DocumentPath, ImageTypeEnum.CustomerAttachment) : "",
                                                         AttachmentName = x.DocumentName,
                                                         DisplayName = x.DisplayName
                                                     }).ToList();
                    customerViewModel.ListofStates = (from r in db.StateMaster
                                                      where r.Status == (int)StatusEnum.Active
                                                      orderby r.StateName ascending
                                                      select new SelectListItem()
                                                      {
                                                          Text = r.StateName,
                                                          Value = r.StateId.ToString(),
                                                      }).ToList();
                    customerViewModel.ListOfCounty = (from lm in db.CountyMaster
                                                      orderby lm.CountyName
                                                      where lm.StateId == customerViewModel.StateId
                                                      select new SelectListItem
                                                      {
                                                          Text = lm.CountyName,
                                                          Value = lm.CountyId.ToString(),
                                                      }).ToList();
                    customerViewModel.ListOfCity = (from ctm in db.CityMaster
                                                    orderby ctm.CityName
                                                    where ctm.CountyId == customerViewModel.CountyId
                                                    select new SelectListItem
                                                    {
                                                        Text = ctm.CityName,
                                                        Value = ctm.CityId.ToString(),
                                                    }).ToList();
                    customerViewModel.ListInvoiceFileType = Common.Helper.CommonMethods.GetEnumLists<InvoiceFileTypeEnum>();
                    customerViewModel.CustomerHistoryViewModels = (from cush in db.CustomerHistory
                                                                   where cush.CustomerId == customerViewModel.CustomerId
                                                                   orderby cush.EffectDate descending
                                                                   select new CustomerHistoryViewModel()
                                                                   {
                                                                       Id = cush.Id,
                                                                       CustomerId = cush.CustomerId,
                                                                       Action = cush.Action,
                                                                       ChangesMadeBy = cush.ChangesMadeBy,
                                                                       EffectDate = cush.EffectDate,
                                                                       Notes = cush.Notes
                                                                   }).ToList();
                    if (customerViewModel.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                    {
                        customerViewModel.ListOfCustomTaxRates = (from ctm in db.CustomTaxRatesMaster
                                                                  where ctm.Status == (int)StatusEnum.Active
                                                                  orderby ctm.CustomTaxName
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = ctm.CustomTaxName,
                                                                      Value = ctm.Id.ToString()
                                                                  }).ToList();
                        decimal taxPercentage = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == customerViewModel.CustomTaxRatesId).TaxPercentage;
                        customerViewModel.TaxPercentage = taxPercentage;
                    }
                    //customerViewModel.ListOfPaymentCycle = (from p in db.CustomerPaymentCycle
                    //                                        where p.Status == (int)StatusEnum.Active && p.CustomerId == customerViewModel.CustomerId
                    //                                        orderby p.PaymentCycleName ascending
                    //                                        select new SelectListItem()
                    //                                        {
                    //                                            Text = p.PaymentCycleName,
                    //                                            Value = p.PaymentCycleId.ToString(),
                    //                                        }).ToList();


                    customerViewModel.ListOfPaymentCycle = (from p in db.PaymentTerms
                                                            where p.Status == (int)StatusEnum.Active && p.QuickBookId != null
                                                            orderby p.name ascending
                                                            select new SelectListItem()
                                                            {
                                                                Text = p.name,
                                                                Value = p.id.ToString(),
                                                            }).ToList();

                    customerViewModel.BranchIds = (from am in db.BranchLocationCustomerMapping
                                                   where am.CustomerId == customerViewModel.CustomerId
                                                   select am.BranchId).ToList();
                    customerViewModel.ListOfBranches = (from p in db.BranchLocation
                                                        where p.Status == (int)StatusEnum.Active
                                                              && (p.BranchLocationName.ToLower() == "midland, tx"
                                                                  || p.BranchLocationName.ToLower() == "haltom city, tx")
                                                        orderby p.BranchLocationName ascending
                                                        select new SelectListItem
                                                        {
                                                            Text = p.BranchLocationName,
                                                            Value = p.BranchId.ToString(),
                                                        }).ToList();
                    foreach (long selectedValue in customerViewModel.BranchIds)
                    {
                        foreach (SelectListItem item in customerViewModel.ListOfBranches)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }


                    customerViewModel.ListOfCustomer = (from g in db.Customer
                                                        where g.Status == (int)StatusEnum.Active
                                                        orderby g.CustomerName ascending
                                                        select new CustomerSelectListItem()
                                                        {
                                                            CustomeName = g.CustomerName,
                                                            Id = g.CustomerId,
                                                            ParentId = g.ParentCustomerId,
                                                            ParentCustomerName = g.ParentCustomerId.HasValue ? db.Customer.FirstOrDefault(p => p.CustomerId == g.ParentCustomerId.Value).CustomerName : string.Empty,
                                                        }).ToList();
                    //customerViewModel.ListOfPaymentCycle.Insert(0, new SelectListItem { Text = "+ Add New Payment Term", Value = "-1" });
                    response.Data = customerViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo GetCustomer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveCustomer(CustomerViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string actionForHistory = "";
                Rogue.Common.DBModels.Customer customer;
                if (request.CustomerId > 0)//Update
                {
                    customer = db.Customer.FirstOrDefault(p => p.CustomerId == request.CustomerId);
                    customer.UpdatedBy = request.UpdatedBy;
                    customer.UpdatedDate = request.UpdatedDate;
                    db.Entry(customer).State = EntityState.Modified;
                    actionForHistory = CommonString.Edited;

                    #region Delete & Insert  BranchLocationCustomerMapping

                    if (request.BranchIds != null && request.BranchIds.Count > 0)
                    {
                        List<BranchLocationCustomerMapping> oldBranchLocationCustomerMappingList = db.BranchLocationCustomerMapping.Where(p => p.CustomerId == customer.CustomerId && !request.BranchIds.Contains(p.BranchId)).ToList();
                        if (oldBranchLocationCustomerMappingList != null && oldBranchLocationCustomerMappingList.Count > 0)
                        {
                            db.BranchLocationCustomerMapping.RemoveRange(oldBranchLocationCustomerMappingList);
                        }
                        var branchIds = db.BranchLocationCustomerMapping.Where(p => p.CustomerId == customer.CustomerId && request.BranchIds.Contains(p.BranchId)).ToList();
                        List<BranchLocationCustomerMapping> branchLocationCustomerMappings = request.BranchIds
                                                            .Where(branchId => !branchIds.Any(b => b.BranchId == branchId))
                                                            .Select(p => new BranchLocationCustomerMapping
                                                            {
                                                                BranchId = p,
                                                                CustomerId = customer.CustomerId,
                                                            }).ToList();
                        if (branchLocationCustomerMappings != null && branchLocationCustomerMappings.Count > 0)
                        {
                            db.BranchLocationCustomerMapping.AddRange(branchLocationCustomerMappings);
                        }
                    }
                    else
                    {
                        //remove all 
                        List<BranchLocationCustomerMapping> oldBranchLocationCustomerMappingList = db.BranchLocationCustomerMapping.Where(p => p.CustomerId == customer.CustomerId).ToList();
                        if (oldBranchLocationCustomerMappingList != null && oldBranchLocationCustomerMappingList.Count > 0)
                        {
                            db.BranchLocationCustomerMapping.RemoveRange(oldBranchLocationCustomerMappingList);
                        }
                    }
                    db.SaveChanges();


                    #endregion
                }
                else //Insert
                {
                    customer = new Customer
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.Customer.Add(customer);
                    actionForHistory = CommonString.Added;
                }
                customer.CustomerName = request.CustomerName;
                customer.Phone = request.Phone;
                customer.Email = !string.IsNullOrEmpty(request.Email) ? request.Email.ToLower() : request.Email;
                customer.Description = request.Description;
                customer.Address = request.Address;
                customer.CityId = request.CityId;
                customer.StateId = request.StateId;
                customer.CountyId = request.CountyId;
                customer.ZipCode = request.ZipCode;
                customer.OvertimeRateEnabled = request.OvertimeRateEnabled;
                customer.OvertimeRate = request.OvertimeRate;
                customer.CustomerSalesTaxTypeId = request.CustomerSalesTaxTypeId;
                customer.CustomTaxRatesId = request.CustomTaxRatesId;
                customer.IsShowUOMStartEndDateInInvoice = request.IsShowUOMStartEndDateInInvoice;
                customer.InvoiceFileTypeId = request.InvoiceFileTypeId ?? 1;
                customer.PaymentCycleId = request.PaymentCycleId;
                customer.IsSubCustomer = request.IsSubCustomer;
                customer.ParentCustomerId = request.ParentCustomerId;
                customer.ISExceptional = true;
                db.SaveChanges();

                if (request.CustomerId == 0)
                {
                    #region Insert In  BranchLocationCustomerMapping
                    if (request.BranchIds != null)
                    {
                        List<BranchLocationCustomerMapping> branchLocationCustomerMappings = request.BranchIds.Select(p => new BranchLocationCustomerMapping
                        {
                            BranchId = p,
                            CustomerId = customer.CustomerId,
                        }).ToList();
                        if (branchLocationCustomerMappings != null && branchLocationCustomerMappings.Count > 0)
                        {
                            db.BranchLocationCustomerMapping.AddRange(branchLocationCustomerMappings);
                        }
                        db.SaveChanges();
                    }
                    #endregion
                }



                SaveDoc doc = new SaveDoc();

                var attachmentIds = request.Attachments.Select(s => s.AttachmentId).ToList();
                var oldRemoveDocument = db.CustomerAttachment.Where(s => s.CustomerId == customer.CustomerId && !attachmentIds.Contains(s.Id)).ToList();
                if (oldRemoveDocument.Count > 0)
                {
                    foreach (var item in oldRemoveDocument)
                    {
                        doc.DeleteImage(item.DocumentPath, ImageTypeEnum.CustomerAttachment, _hostingEnvironment);
                    }
                    db.CustomerAttachment.RemoveRange(oldRemoveDocument);
                    db.SaveChanges();
                }
                foreach (CustomerAttachmentViewModel item in request.Attachments)
                {
                    if (item.Attachment != null)
                    {
                        MemoryStream ms = new MemoryStream();
                        item.Attachment.CopyTo(ms);
                        byte[] fileBytes = ms.ToArray();
                        string base64 = Convert.ToBase64String(fileBytes);
                        item.ImageBase64 = base64;
                        ms.Dispose();
                    }
                    CustomerAttachment documentDetail = db.CustomerAttachment.Where(p => p.CustomerId == customer.CustomerId && p.Id == item.AttachmentId).FirstOrDefault();


                    if (documentDetail != null)
                    {
                        documentDetail.DocumentName = item.AttachmentName;
                        if (!string.IsNullOrEmpty(item.ImageBase64))
                        {
                            //Remove old Image
                            doc.DeleteImage(documentDetail.DocumentPath, ImageTypeEnum.CustomerAttachment, _hostingEnvironment);

                            //Save new Images
                            string name = Guid.NewGuid().ToString();
                            string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.CustomerAttachment, name, _hostingEnvironment, ImageSendType.Base64);
                            documentDetail.DocumentPath = savedImageName;
                            documentDetail.DisplayName = item.DisplayName;
                            documentDetail.CreatedDate = DateTime.Now;
                            db.SaveChanges();
                        }

                    }
                    else
                    {
                        #region Save New
                        if (!string.IsNullOrEmpty(item.AttachmentName))
                        {
                            string name = Guid.NewGuid().ToString();
                            string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.CustomerAttachment, name, _hostingEnvironment, ImageSendType.Base64);

                            #endregion

                            CustomerAttachment customerAttachement = new CustomerAttachment
                            {
                                Id = Guid.NewGuid(),
                                CustomerId = customer.CustomerId,
                                CreatedDate = DateTime.Now,
                                DocumentPath = savedImageName,
                                DocumentName = item.AttachmentName,
                                DisplayName = item.DisplayName
                            };
                            db.CustomerAttachment.Add(customerAttachement);
                        }
                    }
                }

                bool IsSyncWithQuickbook = false;
                string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbCustomer")?.Value;
                IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
                                        bool.Parse(SyncInvoice) : false;
                if (IsSyncWithQuickbook)
                {
                    _quickbookRepository.SyncCustomerWithQuickBooks(customer);
                }

                bool isSyncWithBillCom = false;
                string synCustomter = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCCustomer")?.Value;
                isSyncWithBillCom = !string.IsNullOrEmpty(synCustomter) ?
                                        bool.Parse(synCustomter) : false;
                if (isSyncWithBillCom)
                {
                    _billDotComRepository.CreateOrUpdateCustomerSoloToBillCom(request, customer.BillComId, customer.CustomerId).GetAwaiter().GetResult();
                }



                #region Manage History Table - Inserting Record

                CustomerHistory editHistory = new CustomerHistory()
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customer.CustomerId,
                    EffectDate = DateTime.Now,
                    Action = actionForHistory,
                    ChangesMadeBy = changesMadeBy,
                    Notes = customer.Description,
                };
                db.CustomerHistory.Add(editHistory);

                #endregion
                db.SaveChanges();
                response.Message = $"Customer {CommonString.SaveMsg}";
                response.Data = customer.CustomerId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo SaveCustomer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Customer {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteCustomer(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.Invoice.Count(p => p.CustomerId == customerId);
                if (usedCount > 0)
                    message = "Invoice";
                else if (usedCount <= 0)
                {
                    usedCount = db.JobTicket.Count(p => p.CustomerId == customerId);
                    message = "Job Ticket";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.PurchaseOrder.Count(p => p.CustomerId == customerId);
                    message = "Purchase Order";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.LeaseLocation.Count(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                    message = "Lease Location";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.AFENumber.Count(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                    message = "AFE Number";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.CustomerForeman.Count(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                    message = "Customer Foreman";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.CustomerPriceSheet.Count(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                    message = "Customer PriceSheet";
                }
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Customer because it is already used in {message}.";
                    return response;
                }
                Customer customer = db.Customer.FirstOrDefault(p => p.CustomerId == customerId);
                if (customer != null)
                {
                    customer.Status = (int)StatusEnum.Deleted;
                    db.Entry(customer).State = EntityState.Modified;
                    db.SaveChanges();
                    bool IsSyncWithQuickbook = false;
                    string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbCustomer")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
                                            bool.Parse(SyncInvoice) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.DeleteQuickBookCustomer(customer.QuickBookId);
                    }

                    bool isSyncWithBillCom = false;
                    string synCustomter = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCCustomer")?.Value;
                    isSyncWithBillCom = !string.IsNullOrEmpty(synCustomter) ?
                                            bool.Parse(synCustomter) : false;
                    if (isSyncWithBillCom)
                    {
                        _billDotComRepository.DeleteCustomerSoloToBillCom(customer.BillComId).GetAwaiter().GetResult();
                    }

                    response.Message = $"Customer {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo DeleteCustomer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Customer {CommonString.DeleteFailedMsg}";

            }
            return response;
        }
        public ApiResponseModel AllDelete(List<long> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool IsSyncWithQuickbook = false;
                string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbCustomer")?.Value;
                IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
                                        bool.Parse(SyncInvoice) : false;

                bool isSyncWithBillCom = false;
                string synCustomter = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCCustomer")?.Value;
                isSyncWithBillCom = !string.IsNullOrEmpty(synCustomter) ?
                                        bool.Parse(synCustomter) : false;
                foreach (var item in ids)
                {
                    long customerId = item;

                    int usedCount = 0;
                    string message = "";
                    usedCount = db.Invoice.Count(p => p.CustomerId == customerId);
                    if (usedCount > 0)
                        message = "Invoice";
                    else if (usedCount <= 0)
                    {
                        usedCount = db.JobTicket.Count(p => p.CustomerId == customerId);
                        message = "Job Ticket";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.PurchaseOrder.Count(p => p.CustomerId == customerId);
                        message = "Purchase Order";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.LeaseLocation.Count(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                        message = "Lease Location";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.AFENumber.Count(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                        message = "AFE Number";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.CustomerForeman.Count(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                        message = "Customer Foreman";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.CustomerPriceSheet.Count(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                        message = "Customer PriceSheet";
                    }
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not delete Customer because it is already used in {message}.";
                        return response;
                    }
                    Customer customer = db.Customer.FirstOrDefault(p => p.CustomerId == customerId);
                    if (customer != null)
                    {
                        customer.Status = (int)StatusEnum.Deleted;
                        db.Entry(customer).State = EntityState.Modified;
                        db.SaveChanges();

                        if (IsSyncWithQuickbook)
                        {
                            _quickbookRepository.DeleteQuickBookCustomer(customer.QuickBookId);
                        }


                        if (isSyncWithBillCom)
                        {
                            _billDotComRepository.DeleteCustomerSoloToBillCom(customer.BillComId).GetAwaiter().GetResult();
                        }


                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"Customer {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo DeleteCustomer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Customer {CommonString.DeleteFailedMsg}";

            }
            return response;
        }

        public bool IsDuplicateCustomer(string customerName, long customerId)
        {
            try
            {
                bool Isdup = false;
                if (customerId > 0)
                    Isdup = db.Customer.Any(p => p.CustomerName == customerName && p.CustomerId != customerId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.Customer.Any(p => p.CustomerName == customerName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo IsDuplicateCustomer - {ex}");
                return false;
            }
        }

        public CustomerViewModel Add()
        {
            try
            {
                CustomerViewModel customerViewModel = new CustomerViewModel
                {
                    ListofStates = (from r in db.StateMaster
                                    where r.Status == (int)StatusEnum.Active
                                    orderby r.StateName ascending
                                    select new SelectListItem()
                                    {
                                        Text = r.StateName,
                                        Value = r.StateId.ToString(),
                                    }).ToList(),
                    ListInvoiceFileType = Common.Helper.CommonMethods.GetEnumLists<InvoiceFileTypeEnum>(),
                    ListOfPaymentCycle = (from p in db.PaymentTerms
                                          where p.Status == (int)StatusEnum.Active && p.QuickBookId != null
                                          orderby p.name ascending
                                          select new SelectListItem()
                                          {
                                              Text = p.name,
                                              Value = p.id.ToString(),
                                          }).ToList(),
                    ListOfBranches = (from p in db.BranchLocation
                                      where p.Status == (int)StatusEnum.Active
                                            && (p.BranchLocationName.ToLower() == "midland, tx"
                                                || p.BranchLocationName.ToLower() == "haltom city, tx")
                                      orderby p.BranchLocationName ascending
                                      select new SelectListItem
                                      {
                                          Text = p.BranchLocationName,
                                          Value = p.BranchId.ToString(),
                                      }).ToList(),
                    ListOfCustomer = (from g in db.Customer
                                      where g.Status == (int)StatusEnum.Active
                                      orderby g.CustomerName ascending
                                      select new CustomerSelectListItem()
                                      {
                                          CustomeName = g.CustomerName,
                                          Id = g.CustomerId,
                                          ParentId = g.ParentCustomerId,
                                          ParentCustomerName = g.ParentCustomerId.HasValue ? db.Customer.FirstOrDefault(p => p.CustomerId == g.ParentCustomerId.Value).CustomerName : string.Empty,
                                      }).ToList()
                };
                //customerViewModel.ListOfPaymentCycle.Insert(0, new SelectListItem { Text = "+ Add New Payment Term", Value = "-1" });
                return customerViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo Add - {ex}");
                return null;
            }
        }


        public ApiResponseModel GetCustomerUOMOnly(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> customerUOMList = new List<SelectListItem>();
                customerUOMList = (from uomcv in db.UOMforCustomerAndVendor
                                   where uomcv.Status == (int)StatusEnum.Active
                                       && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                       && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                       && (uomcv.CustomerId == customerId || (uomcv.CustomerId == null && uomcv.CustomerId == null))
                                   orderby uomcv.CreatedDate
                                   select new SelectListItem()
                                   {
                                       Text = uomcv.UnitOfMeasureName,
                                       Value = uomcv.Id.ToString(),
                                   }).ToList();

                if (customerUOMList != null && customerUOMList.Count > 0)
                {
                    response.Message = "Success.";
                    response.Data = customerUOMList;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo GetCustomerUOMOnly - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public async Task<ApiResponseModel> ImportExcelSave(List<CustomerViewModelExcelViewModel> request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var dataSet = new DataSet();
                DataTable dt = JsonConvert.DeserializeObject<DataTable>(JsonConvert.SerializeObject(request));

                short commandTimeout = 120; // Timeout in seconds

                List<CustomerViewModelExcelViewModel> model = new List<CustomerViewModelExcelViewModel>();
                dt.Columns.Remove("RejectReason");
                dt.Columns.Remove("Id");
                db.LoadStoredProc("dbo.SP_ImportCustomer", true, commandTimeout)
                    .WithSqlParam("@CreatedBy", adminUserId)
                    .WithSqlParam("@CustomerTableType", dt)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<CustomerViewModelExcelViewModel>().ToList();
                   });
                if (model.Count() > 0)
                {
                    var ids = model.Where(s => string.IsNullOrEmpty(s.RejectReason)).Select(s => s.Id).ToList();
                    var list = db.Customer.Where(s => ids.Contains(s.CustomerId)).ToList();
                    bool IsSyncWithQuickbook = false;
                    string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbCustomer")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
                                            bool.Parse(SyncInvoice) : false;


                    bool isSyncWithBillCom = false;
                    string synCustomter = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCCustomer")?.Value;
                    isSyncWithBillCom = !string.IsNullOrEmpty(synCustomter) ?
                                            bool.Parse(synCustomter) : false;


                    foreach (var customer in list)
                    {
                        if (IsSyncWithQuickbook)
                        {
                            _quickbookRepository.SyncCustomerWithQuickBooks(customer);
                        }
                        if (isSyncWithBillCom)
                        {
                            CustomerViewModel newRequest = new CustomerViewModel();
                            newRequest.CustomerId = customer.CustomerId;
                            newRequest.CustomerName = customer.CustomerName;
                            newRequest.Phone = customer.Phone;
                            newRequest.Email = customer.Email.ToLower();
                            newRequest.FaxNumber = customer.FaxNumber;
                            newRequest.Description = customer.Description;
                            newRequest.Address = customer.Address;
                            newRequest.CityId = customer.CityId;
                            newRequest.StateId = customer.StateId;
                            newRequest.CountyId = customer.CountyId;
                            newRequest.ZipCode = customer.ZipCode;
                            newRequest.OvertimeRateEnabled = customer.OvertimeRateEnabled;
                            newRequest.OvertimeRate = customer.OvertimeRate;
                            newRequest.CustomerSalesTaxTypeId = customer.CustomerSalesTaxTypeId;
                            newRequest.CustomTaxRatesId = customer.CustomTaxRatesId;
                            newRequest.CreatedBy = customer.CreatedBy;
                            newRequest.CreatedDate = customer.CreatedDate;
                            newRequest.UpdatedBy = customer.UpdatedBy;
                            newRequest.UpdatedDate = customer.UpdatedDate;
                            newRequest.Status = customer.Status;
                            newRequest.IsShowUOMStartEndDateInInvoice = customer.IsShowUOMStartEndDateInInvoice;
                            newRequest.InvoiceFileTypeId = customer.InvoiceFileTypeId;
                            newRequest.PaymentCycleId = customer.PaymentCycleId;
                            _billDotComRepository.CreateOrUpdateCustomerSoloToBillCom(newRequest, customer.BillComId, customer.CustomerId).GetAwaiter().GetResult();
                        }
                    }
                }
                response.Data = model.Where(s => !string.IsNullOrEmpty(s.RejectReason));
                response.Message = $"Customer {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo ImportExcelSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomerRepo Import Excel {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        public ApiResponseModel GetCustomerNameByCustomerId(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var customerName = db.Customer.Where(c => c.CustomerId == customerId).Select(c => c.CustomerName).FirstOrDefault();
                if (customerName != "")
                {
                    response.Message = "Success.";
                    response.Data = customerName;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = "";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo GetCustomerNameByCustomerId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                response.Data = "";
            }
            return response;
        }

    }
}
