using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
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
using System.Xml.Linq;

namespace Rogue.API.Repository
{
    public interface IVendorRepo
    {
        /// <summary>
        /// Get vendor detail for item price cost info by perticular Vendor Master id from database.
        /// </summary>
        /// <param name="roleId">The role identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorDetailForItemPriceCostInfo(long Id);

        /// <summary>
        /// Get vendors from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendors(SearchRequestModel searchRequest);

        /// <summary>
        /// Get vendor detail by perticular vendor master id from database.If IsShowVendorPortal true then display vendor items, items UOMs & prices. 
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <param name="IsShowVendorPortal">The IsShowVendorPortal identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendor(long vendorId, bool IsShowVendorPortal = false);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddVendor();

        /// <summary>
        /// Insert or update vendor in database.
        /// </summary>
        /// <param name="request"> <see cref="VendorMasterViewModel"/>The VendorMaster model.</param>
        /// <param name="changesMadeBy">The current user login username.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> SaveVendor(VendorMasterViewModel request, string changesMadeBy);

        /// <summary>
        /// Change vendor status like approve or reject
        /// </summary>
        /// <param name="request"> <see cref="VendorApproveRejectViewModel"/>The VendorApproveReject model.</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(VendorApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddVendorContact();

        /// <summary>
        /// Get Vendor Type dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="SelectListItem"/> object.
        /// </returns>
        List<SelectListItem> FillVendorTypes();

        /// <summary>
        /// Delete vendor by perticular Vendor Master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteVendor(long vendorId);
        ApiResponseModel DeleteAllVendor(List<long> vendorIds);

        /// <summary>
        /// Get vendor document by perticular vendor master id & vendor docmuent mapping id from database.
        /// </summary>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <param name="documentMappingId">The VendorDocumentsMapping identifier.</param>
        /// <returns>
        ///The <see cref="VendorDocumentsMappingViewModel"/> object.
        /// </returns>
        VendorDocumentsMappingViewModel GetDocument(long vendorId, Guid documentMappingId);

        /// <summary>
        /// Authenticates a vendor by validating the provided credentials against the database.
        /// </summary>
        /// <param name="request"> <see cref="SignInViewModel"/>The SignIn model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Login(SignInViewModel request);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddVendorItem();

        /// <summary>
        /// Check vendor email duplicate exist or not in database
        /// </summary>
        /// <param name="email">The vendor email identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsVendorEmailValid(string email);

        /// <summary>
        /// Get vendor item detail type by item code id and vendor master id from database.
        /// </summary>
        /// <param name="itemCodeID">The ItemCode identifier.</param>
        /// <param name="VendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorItemDetail(Guid itemCodeID, long VendorId);

        /// <summary>
        /// Change vendor password in database.
        /// </summary>
        /// <param name="request"> <see cref="ChangePasswordViewModel"/>The ChangePassword model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangePassword(ChangePasswordViewModel request, long currentVendorId);

        /// <summary>
        /// Reset vendor password in database.
        /// </summary>
        /// <param name="email">The vendor email identifier.</param>
        /// <param name="password">The vendor password identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ResetPassword(string email, string password);

        /// <summary>
        /// Get vendor dashboard data by perticular current login vendor id from database.
        /// </summary>
        /// <param name="currentVendorId">The login vendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorDashboardData(long currentVendorId);

        /// <summary>
        /// Get vendor Contacts detail by perticular vendor contacts id from database.
        /// </summary>
        /// <param name="Id">The login vendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorContactsdetails(long Id);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ItemUOMFromVendorViewModel"/> object.
        /// </returns>
        ItemUOMFromVendorViewModel AddItemPriceCostInfo(long? vendorId);

        /// <summary>
        /// Insert or update item price cost info in database.
        /// </summary>
        /// <param name="request"> <see cref="ItemUOMFromVendorViewModel"/>The ItemUOMFromVendor model.</param>
        /// <param name="currentUserName">The Login user name identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveItemPriceCostInfo(ItemUOMFromVendorViewModel request, string currentUserName);

        /// <summary>
        /// Get dropdown list data by perticular vendor master id in database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="VendorItemTaxDetailsViewModel"/> object.
        /// </returns>
        VendorItemTaxDetailsViewModel AddItemTaxRateDetail(long? vendorId);

        /// <summary>
        /// Insert or update item tax rates detail in database.
        /// </summary>
        /// <param name="request"> <see cref="VendorItemTaxDetailsViewModel"/>The VendorItemTaxDetails model.</param>
        /// <param name="currentUserName">The current user login username.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveItemTaxRateDetail(VendorItemTaxDetailsViewModel request, string currentUserName);

        /// <summary>
        /// Get vendor items with its UOMs from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorItemUOMs(SearchRequestModel searchRequest);

        /// <summary>
        /// Get vendor basic information by perticular vendor master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorBasicInfo(long vendorId);

        /// <summary>
        /// Get vendor item price cost info by perticular vendor master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorItemPriceCostInfo(long pricecostInfoId);

        /// <summary>
        /// Get vendor financial setting by payment cycle id from database.
        /// </summary>
        /// <param name="paymentCycleId">The PaymentCycle identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        ApiResponseModel GetVendorFinancialSetting(Guid paymentCycleId);

        /// <summary>
        /// Get vendor PO invoices from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorPOInvoices(SearchRequestModel searchRequest);

        /// <summary>
        /// Get uom setting dropdown list data.if vendor master id pass then return that vendor uoms else return approved & PriceListType vendor UOMs.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="SelectCustomeListItem"/> object.
        /// </returns>
        List<SelectCustomeListItem> AddUOMSetting(long? vendorId);

        /// <summary>
        /// Delete vendor tax rates by perticular item tax rates detail id from database.
        /// </summary>
        /// <param name="Id">The ItemTaxRatesDetail identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteVendorTaxRate(Guid Id);

        /// <summary>
        /// Get all city list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCity();

        /// <summary>
        /// Get all states list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllState();

        /// <summary>
        /// Get all vendor names list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllVendorNameList();

        /// <summary>
        /// Get all vendor ID list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllVendorIDList();

        /// <summary>
        /// Get all vendor class type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllVendorClassTypeList();

        /// <summary>
        /// Get all payment cycle list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllPaymentCycle();

        /// <summary>
        /// Get all modify record person names list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTOrderBy();

        /// <summary>
        /// Get all terms list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetTerms();

        /// <summary>
        /// Get vendor item list's item code list by perticular vendor master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorItemsItemCodeFilter(long vendorId);

        /// <summary>
        /// Get vendor item list's item description list by perticular vendor master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorItemsItemDescriptionFilter(long vendorId);

        /// <summary>
        /// Get vendor item list's item category list by perticular vendor master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorItemsItemCategoryFilter(long vendorId);

        /// <summary>
        /// Get vendor item list's item class list by perticular vendor master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorItemsItemClassFilter(long vendorId);

        /// <summary>
        /// Get vendor item list's UOM list by perticular vendor master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorItemsUOMFilter(long vendorId);

        /// <summary>
        /// Get vendor bills list's PO number list by perticular vendor master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorBillsPONumberFilter(long vendorId);

        /// <summary>
        /// Get vendor bills list's bill no list by perticular vendor master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorBillsBillNoFilter(long vendorId);

        /// <summary>
        /// Get vendor bills list's bill payment method by perticular vendor master id from database.
        /// </summary>
        /// <param name="vendorId">The VendorMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorBillsPaymentMethodFilter(long vendorId);

        ApiResponseModel ImportExcelSave(List<VendorListViewModel> request, Guid adminUserId);
    }

    public class VendorRepo : IVendorRepo
    {
        private readonly ILogger<VendorRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        public IHostEnvironment _hostingEnvironment;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly IBillDotComRepository _billDotComRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public VendorRepo(ILogger<VendorRepo> logger, RogueDbContext _db, IConfiguration configuration, IHostEnvironment hostingEnvironment, IWebHostEnvironment environment, IEmailHelper emailHelper,
            ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, IQuickbookRepository quickbookRepository, IBillDotComRepository billDotComRepository, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _quickbookRepository = quickbookRepository;
            _billDotComRepository = billDotComRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetVendorDetailForItemPriceCostInfo(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                VendorDetailForPriceCostInfo vendorDetailForPriceCostInfo = (from vm in db.VendorMaster
                                                                             join ep in db.EquipmentPaymentMethod on vm.PaymentMethodId equals ep.EquipmentPaymentId into cc
                                                                             from pm in cc.DefaultIfEmpty()
                                                                             join a in db.StateMaster on vm.PhysicalAddressStateId equals a.StateId into aa
                                                                             from psm in aa.DefaultIfEmpty()
                                                                             join b in db.CityMaster on vm.PhysicalAddressCityId equals b.CityId into bb
                                                                             from pcm in bb.DefaultIfEmpty()
                                                                             where vm.Status != (int)StatusEnum.Deleted
                                                                             && vm.Id == Id
                                                                             select new VendorDetailForPriceCostInfo()
                                                                             {
                                                                                 Id = vm.Id,
                                                                                 VendorId = vm.VendorID,
                                                                                 VendorName = vm.VendorName,
                                                                                 CityName = pcm.CityName,
                                                                                 StateName = psm.StateName,
                                                                                 PaymentMethodName = pm.PaymentMethodName,
                                                                                 Status = vm.Status
                                                                             }).FirstOrDefault();
                response.Data = vendorDetailForPriceCostInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorDetailForPriceCostInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error Occurred during vendor detail getting";
            }
            return response;
        }

        public ApiResponseModel GetVendors(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                VendorListViewModelData vendorListViewModelData = new VendorListViewModelData();
                List<VendorListViewModel> model = new List<VendorListViewModel>();

                VendorSearchViewModel vendorSearchViewModel = new VendorSearchViewModel();
                IQueryable<VendorListViewModel> vendorListViewModel = (from vm in db.VendorMaster
                                                                       join u in db.Users on vm.UpdatedBy equals u.ID into aa
                                                                       from usr in aa.DefaultIfEmpty()
                                                                       join p in db.PaymentCycle on vm.PaymentCycleId equals p.PaymentCycleId into bb
                                                                       from pc in bb.DefaultIfEmpty()
                                                                       join c in db.StateMaster on vm.PhysicalAddressStateId equals c.StateId into cc
                                                                       from psm in cc.DefaultIfEmpty()
                                                                       join d in db.CityMaster on vm.PhysicalAddressCityId equals d.CityId into dd
                                                                       from pcm in dd.DefaultIfEmpty()
                                                                       join cm in db.CountyMaster on vm.PhysicalAddressCountyId equals cm.CountyId into ee
                                                                       from pco in ee.DefaultIfEmpty()
                                                                       join c in db.StateMaster on vm.BillingAddressStateId equals c.StateId into ff
                                                                       from bsm in ff.DefaultIfEmpty()
                                                                       join cm in db.CityMaster on vm.BillingAddressCityId equals cm.CityId into gg
                                                                       from bcm in gg.DefaultIfEmpty()
                                                                       join bcom in db.CountyMaster on vm.BillingAddressCountyId equals bcom.CountyId into hh
                                                                       from bcomm in hh.DefaultIfEmpty()
                                                                       join pts in db.PaymentTerms on vm.PaymentTermId equals pts.id into ii
                                                                       from ptsii in ii.DefaultIfEmpty()
                                                                       join epn in db.EquipmentPaymentMethod on vm.PaymentTypeId equals epn.EquipmentPaymentId into jj
                                                                       from epnjj in jj.DefaultIfEmpty()
                                                                       where vm.Status != (int)StatusEnum.Deleted
                                                                       orderby vm.CreatedDate descending
                                                                       select new VendorListViewModel()
                                                                       {
                                                                           Id = vm.Id,
                                                                           VendorId = vm.VendorID,
                                                                           VendorName = vm.VendorName,
                                                                           CompanyName = vm.CompanyName,
                                                                           ContactName = vm.ContactName,
                                                                           ContactEmail = vm.Email,
                                                                           ContactPhone1 = vm.Phone1,
                                                                           ContactPhone2 = vm.Phone2,
                                                                           Fax = vm.Fax,
                                                                           ContactWeb = vm.Web,
                                                                           AccountRef = vm.AccountReference,
                                                                           BillingAddress = vm.BillingAddress,
                                                                           BillingState = bsm.StateName,
                                                                           BillingCounty = bcomm.CountyName,
                                                                           BillingCity = bcm.CityName,
                                                                           BillingZipcode = vm.BillingAddressZipCode,
                                                                           PhysicalAddress = vm.PhysicalAddress,
                                                                           PhysicalCounty = pco.CountyName,
                                                                           PhysicalZipcode = vm.PhysicalAddressZipCode,
                                                                           ApprovedStatus = vm.ApprovedStatus,
                                                                           ApprovedBy = vm.ApprovedBy,
                                                                           RejectReason = vm.RejectReason,
                                                                           CreatedDate = vm.CreatedDate,
                                                                           UpdatedBy = vm.UpdatedBy,
                                                                           LastUpdatedByName = usr.FirstName + ' ' + usr.LastName,
                                                                           PhysicalAddressState = psm.StateName,
                                                                           PhysicalAddressCity = pcm.CityName,
                                                                           PaymentCycleName = pc.PaymentCycleName,
                                                                           PaymentTerm = ptsii.name,
                                                                           PaymentTermNote = vm.PaymentTermNote,
                                                                           Status = vm.Status,
                                                                           VendorTypeNames = (from ua in db.VendorTypeMapping
                                                                                              join r in db.ItemClass on ua.ItemClassId equals r.ItemClassId
                                                                                              where ua.VendorId == vm.Id
                                                                                              select r.ItemClassName
                                                                                           ).ToList(),
                                                                           VendorTypeIds = (from ua in db.VendorTypeMapping
                                                                                            join r in db.ItemClass on ua.ItemClassId equals r.ItemClassId
                                                                                            where ua.VendorId == vm.Id
                                                                                            select r.ItemClassId
                                                                                           ).ToList(),
                                                                           PaymentMethod = epnjj.PaymentMethodName
                                                                       }).OrderByDescending(s => s.CreatedDate);
                if (!string.IsNullOrEmpty(searchRequest.searchText) || searchRequest.ItemClassId != 0)
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    if (searchRequest.ItemClassId != 0)
                    {
                        List<VendorListViewModel> vendorModelList = vendorListViewModel.ToList();
                        vendorModelList = vendorModelList.Where(p => p.VendorTypeIds.Any(u => u == searchRequest.ItemClassId)).ToList();
                        vendorListViewModel = vendorModelList.AsQueryable<VendorListViewModel>().Where(e => e.VendorId.ToLower().Contains(searchTextLower) || e.VendorName.ToLower().Contains(searchTextLower) ||
                       (e.ItemClassName != null && e.ItemClassName.ToLower().Contains(searchTextLower)) || (e.LastUpdatedByName != null && e.LastUpdatedByName.ToLower().Contains(searchTextLower)) ||
                       (e.PhysicalAddressState != null && e.PhysicalAddressState.ToLower().Contains(searchTextLower)) ||
                       (e.PhysicalAddressCity != null && e.PhysicalAddressCity.ToLower().Contains(searchTextLower)) ||
                       (e.PaymentCycleName != null && e.PaymentCycleName.ToLower().Contains(searchTextLower)) ||
                       (e.PaymentTermNote != null && e.PaymentTermNote.ToLower().Contains(searchTextLower)));
                    }
                    else
                    {
                        List<VendorListViewModel> vendorModelList = vendorListViewModel.ToList();
                        vendorListViewModel = vendorModelList.AsQueryable<VendorListViewModel>().Where(e => e.VendorId.ToLower().Contains(searchTextLower) || e.VendorName.ToLower().Contains(searchTextLower) ||
                        (e.ItemClassName != null && e.ItemClassName.ToLower().Contains(searchTextLower)) ||
                        (e.LastUpdatedByName != null && e.LastUpdatedByName.ToLower().Contains(searchTextLower)) ||
                        (e.PhysicalAddressState != null && e.PhysicalAddressState.ToLower().Contains(searchTextLower)) ||
                        (e.PhysicalAddressCity != null && e.PhysicalAddressCity.ToLower().Contains(searchTextLower)) ||
                        (e.PaymentCycleName != null && e.PaymentCycleName.ToLower().Contains(searchTextLower)) ||
                        (e.PaymentTermNote != null && e.PaymentTermNote.ToLower().Contains(searchTextLower)));
                    }
                }
                vendorListViewModel = vendorListViewModel.ApplyFiltering(searchRequest.request.Filters);
                vendorListViewModelData.Total = vendorListViewModel.Count();
                vendorListViewModel = vendorListViewModel.ApplySorting(searchRequest.request.Sorts);
                vendorListViewModel = vendorListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                vendorListViewModelData.Data = vendorListViewModel.ToList();
                response.Data = vendorListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendors - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetVendor(long Id, bool IsShowVendorPortal = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> commonStartEndList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="1", Value = "1" },
                    new SelectListItem{ Text="2", Value = "2" },
                    new SelectListItem{ Text="3", Value = "3" },
                    new SelectListItem{ Text="4", Value = "4" },
                    new SelectListItem{ Text="5", Value = "5" },
                    new SelectListItem{ Text="6", Value = "6" },
                    new SelectListItem{ Text="7", Value = "7" },
                    new SelectListItem{ Text="8", Value = "8" },
                };
                SaveDoc doc = new SaveDoc();
                VendorMasterViewModel vendorMasterViewModel = (from vm in db.VendorMaster
                                                               join c in db.StateMaster on vm.PhysicalAddressStateId equals c.StateId into cc
                                                               from psm in cc.DefaultIfEmpty()
                                                               join d in db.CityMaster on vm.PhysicalAddressCityId equals d.CityId into dd
                                                               from pcm in dd.DefaultIfEmpty()
                                                               join f in db.StateMaster on vm.BillingAddressStateId equals f.StateId into ff
                                                               from bsm in ff.DefaultIfEmpty()
                                                               join g in db.CityMaster on vm.BillingAddressCityId equals g.CityId into gg
                                                               from bcm in gg.DefaultIfEmpty()
                                                               where vm.Id == Id
                                                               select new VendorMasterViewModel()
                                                               {
                                                                   Id = vm.Id,
                                                                   VendorID = vm.VendorID,
                                                                   VendorName = vm.VendorName,
                                                                   VendorEmail = vm.VEndorEmail,
                                                                   IsAddToHauler = vm.IsAddToHauler,
                                                                   Note = vm.Note,
                                                                   CompanyName = vm.CompanyName,
                                                                   ContactName = vm.ContactName,
                                                                   Email = vm.Email,
                                                                   Web = vm.Web,
                                                                   Phone1 = vm.Phone1,
                                                                   Phone2 = vm.Phone2,
                                                                   Fax = vm.Fax,
                                                                   AccountReference = vm.AccountReference,
                                                                   BillingAddress = vm.BillingAddress,
                                                                   BillingAddressCity = bcm.CityName,
                                                                   BillingAddressState = bsm.StateName,
                                                                   BillingAddressZipCode = vm.BillingAddressZipCode,
                                                                   PhysicalAddress = vm.PhysicalAddress,
                                                                   PhysicalAddressCity = pcm.CityName,
                                                                   PhysicalAddressState = psm.StateName,
                                                                   PhysicalAddressZipCode = vm.PhysicalAddressZipCode,
                                                                   //PaymentCycleId = vm.PaymentCycleId,
                                                                   PaymentTermNote = vm.PaymentTermNote,
                                                                   PaymentMethodId = vm.PaymentMethodId,
                                                                   PaymentTypeId = vm.PaymentTypeId,
                                                                   PaymentById = vm.PaymentById,
                                                                   TotalBalance = vm.TotalBalance,
                                                                   PrePaymentBalance = vm.PrePaymentBalance,
                                                                   ApprovedStatus = vm.ApprovedStatus,
                                                                   ApprovedBy = vm.ApprovedBy,
                                                                   RejectReason = vm.RejectReason,
                                                                   CreatedBy = vm.CreatedBy,
                                                                   CreatedDate = vm.CreatedDate,
                                                                   UpdatedBy = vm.UpdatedBy,
                                                                   UpdatedDate = vm.UpdatedDate,
                                                                   Status = vm.Status,
                                                                   PhysicalAddressStateId = vm.PhysicalAddressStateId,
                                                                   PhysicalAddressCountyId = vm.PhysicalAddressCountyId,
                                                                   PhysicalAddressCityId = vm.PhysicalAddressCityId,
                                                                   BillingAddressStateId = vm.BillingAddressStateId,
                                                                   BillingAddressCountyId = vm.BillingAddressCountyId,
                                                                   BillingAddressCityId = vm.BillingAddressCityId,
                                                                   IsAccessVendorPannel = vm.IsAccessVendorPannel,
                                                                   PaymentCycleId = vm.PaymentTermId
                                                               }).FirstOrDefault();
                if (vendorMasterViewModel != null)
                {
                    List<SelectListItem> yesNoList = new List<SelectListItem>
                    {
                        new SelectListItem{ Text="Yes", Value = "Yes" },
                        new SelectListItem{ Text="No", Value = "No" },
                    };
                    List<SelectListItem> stateList = (from lm in db.StateMaster
                                                      where lm.Status == (int)StatusEnum.Active
                                                      orderby lm.StateName
                                                      select new SelectListItem
                                                      {
                                                          Text = lm.StateName,
                                                          Value = lm.StateId.ToString()
                                                      }).ToList();
                    vendorMasterViewModel.VendorHistoryViewModels = (from vh in db.VendorHistory
                                                                     where vh.VendorId == vendorMasterViewModel.Id
                                                                     orderby vh.EffectDate descending
                                                                     select new VendorHistoryViewModel()
                                                                     {
                                                                         VendorHistoryId = vh.VendorHistoryId,
                                                                         VendorId = vh.VendorId,
                                                                         EffectDate = vh.EffectDate,
                                                                         Action = vh.Action,
                                                                         ChangesMadeBy = vh.ChangesMadeBy,
                                                                         Notes = vh.Notes
                                                                     }).ToList();
                    vendorMasterViewModel.VendorContactsViewModels = (from vc in db.VendorContacts
                                                                      where vc.VendorId == vendorMasterViewModel.Id
                                                                      select new VendorContactsViewModel()
                                                                      {
                                                                          VendorContactId = vc.VendorContactId,
                                                                          VendorId = vc.VendorId,
                                                                          CompanyName = vc.CompanyName,
                                                                          Name = vc.Name,
                                                                          JobTitle = vc.JobTitle,
                                                                          Email = vc.Email,
                                                                          Phone = vc.Phone,
                                                                          ListOfContactPersonNotification = yesNoList,
                                                                          CityId = vc.CityId,
                                                                          CountyId = vc.CountyId,
                                                                          StateId = vc.StateId,
                                                                          IsContactPersonNotification = vc.IsContactPersonNotification,
                                                                      }).ToList();
                    vendorMasterViewModel.VendorFinancialSettingViewModel = (from vfc in db.VendorFinancialSetting
                                                                             where vfc.PaymentCycleId == vendorMasterViewModel.PaymentCycleId
                                                                             select new VendorFinancialSettingViewModel()
                                                                             {
                                                                                 Id = vfc.Id,
                                                                                 NoOfUOM = vfc.NoOfUOM,
                                                                                 PaymentCycleId = vfc.PaymentCycleId.ToString(),
                                                                                 UnitOfMeasureId = vfc.UnitOfMeasureId
                                                                             }).ToList();
                    if (vendorMasterViewModel.VendorFinancialSettingViewModel != null || vendorMasterViewModel.VendorFinancialSettingViewModel.Count() > 0)
                    {
                        vendorMasterViewModel.VendorFinancialSettingViewModel.ForEach(p => p.ListOfUOM = (from uomcv in db.UOMforCustomerAndVendor
                                                                                                          join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                                                                                          from uomt in bb.DefaultIfEmpty()
                                                                                                          where uomcv.Status == (int)StatusEnum.Active
                                                                                                         && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                         && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                                                                         && (uomcv.VendorId == vendorMasterViewModel.Id || uomcv.VendorId == null && uomcv.CustomerId == null)
                                                                                                          orderby uomcv.CreatedDate
                                                                                                          select new SelectCustomeListItem()
                                                                                                          {
                                                                                                              Text = uomcv.UnitOfMeasureName,
                                                                                                              Value = uomcv.Id.ToString(),
                                                                                                              UOMType = uomt.MeasureTypeName
                                                                                                          }).ToList()
                                                                                        );

                    }
                    vendorMasterViewModel.VendorPOInvoicesViewModelList = (from poi in db.PurchaseOrderInvoices
                                                                           where poi.VendorId == vendorMasterViewModel.Id
                                                                           orderby poi.InvoiceDate descending
                                                                           select new VendorPOInvoicesViewModelList()
                                                                           {
                                                                               PurchaseOrderId = poi.PurchaseOrderId.Value,
                                                                               InvoiceId = poi.InvoiceId,
                                                                               PurchaseOrderNo = poi.PurchaseOrderNo,
                                                                               InvoiceNo = poi.InvoiceNo,
                                                                               InvoiceDate = poi.InvoiceDate,
                                                                               DueDate = poi.DueDate,
                                                                               InvoiceAmount = poi.GrandTotal,
                                                                               InvoiceApprovedBy = poi.ApprovedBy,
                                                                               InvoiceApprovedStatus = poi.ApprovedStatus,
                                                                               InvoiceRejectReason = poi.RejectReason,
                                                                               InvoiceFullPath = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(poi.FileName, ImageTypeEnum.VendorPOInvoice)
                                                                           }).ToList();
                    if (vendorMasterViewModel.VendorContactsViewModels != null && vendorMasterViewModel.VendorContactsViewModels.Count > 0)
                    {
                        vendorMasterViewModel.VendorContactsViewModels.ForEach(p => p.ListOfState = (from lm in db.StateMaster
                                                                                                     orderby lm.StateName
                                                                                                     select new SelectListItem
                                                                                                     {
                                                                                                         Text = lm.StateName,
                                                                                                         Value = lm.StateId.ToString(),
                                                                                                     }).ToList());

                        vendorMasterViewModel.VendorContactsViewModels.ForEach(p => p.ListOfCounty = (from cm in db.CountyMaster
                                                                                                      orderby cm.CountyName
                                                                                                      where cm.StateId == p.StateId
                                                                                                      select new SelectListItem
                                                                                                      {
                                                                                                          Text = cm.CountyName,
                                                                                                          Value = cm.CountyId.ToString(),
                                                                                                      }).ToList());

                        vendorMasterViewModel.VendorContactsViewModels.ForEach(p => p.ListOfCity = (from ctm in db.CityMaster
                                                                                                    orderby ctm.CityName
                                                                                                    where ctm.CountyId == p.CountyId
                                                                                                    select new SelectListItem
                                                                                                    {
                                                                                                        Text = ctm.CityName,
                                                                                                        Value = ctm.CityId.ToString(),
                                                                                                    }).ToList());
                    }


                    vendorMasterViewModel.VendorItemDetailsViewModels = (from ic in db.ItemCode
                                                                         join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                         join c in db.ItemClass on ic.ItemClassId equals c.ItemClassId into aa
                                                                         from cls in aa.DefaultIfEmpty()
                                                                         where ic.Status != (int)StatusEnum.Deleted
                                                                         && pci.VendorId == vendorMasterViewModel.Id
                                                                         let expenseUnitCount = (from pci in db.ItemPriceCostInfo
                                                                                                 join uomCV in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals uomCV.Id
                                                                                                 where pci.ItemCodeId == ic.ItemCodeId
                                                                                                 && pci.VendorId == vendorMasterViewModel.Id
                                                                                                 select pci.UOMforCustomerAndVendorId).Count()
                                                                         let itemTaxesCount = (from itrd in db.ItemTaxRatesDetail
                                                                                               join tm in db.TaxMaster on itrd.TaxId equals tm.TaxId
                                                                                               where itrd.ItemCodeId == ic.ItemCodeId
                                                                                                && itrd.VendorId == vendorMasterViewModel.Id
                                                                                               select itrd.TaxId
                                                                                              ).Distinct().Count()
                                                                         select new VendorItemDetailsViewModel()
                                                                         {

                                                                             ItemCodeId = ic.ItemCodeId,
                                                                             ItemDescription = ic.ItemDescription,
                                                                             ItemClassName = cls.ItemClassName,
                                                                             ExpenseUnitCount = expenseUnitCount,
                                                                             ItemTaxesCount = itemTaxesCount,
                                                                             ApprovedStatus = ic.ApprovedStatus,
                                                                             ApprovedBy = ic.ApprovedBy,
                                                                             RejectReason = ic.RejectReason
                                                                         }).Distinct().ToList();

                    vendorMasterViewModel.VendorItemTaxDetailsViewModels = (from itrd in db.ItemTaxRatesDetail
                                                                            join ic in db.ItemCode on itrd.ItemCodeId equals ic.ItemCodeId
                                                                            join tm in db.TaxMaster on itrd.TaxId equals tm.TaxId
                                                                            join vm in db.VendorMaster on itrd.VendorId equals vm.Id
                                                                            where ic.Status != (int)StatusEnum.Deleted
                                                                            && itrd.VendorId == vendorMasterViewModel.Id
                                                                            orderby ic.ItemDescription ascending
                                                                            select new VendorItemTaxDetailsViewModel()
                                                                            {
                                                                                Id = itrd.Id,
                                                                                ItemCodeId = ic.ItemCodeId,
                                                                                VendorName = vendorMasterViewModel.VendorName,
                                                                                ItemName = ic.ItemDescription,
                                                                                //TaxCount = itemTaxesCount,
                                                                                TaxName = tm.TaxName,
                                                                                TaxId = itrd.TaxId,
                                                                                TaxPercentage = itrd.TaxRatePercentage,
                                                                                VendorId = itrd.VendorId,
                                                                                UniqueId = Guid.NewGuid()
                                                                            }).Distinct().ToList();
                    vendorMasterViewModel.VendorDocumentsMappingViewModels = (from dtm in db.DocumentTypeMaster
                                                                              join a in db.VendorDocumentsMapping.Where(p => p.VendorId == vendorMasterViewModel.Id) on dtm.Id equals a.DocumentId into aa
                                                                              from vdm in aa.DefaultIfEmpty()
                                                                              join b in db.DocumentLocationMaster.Where(p => p.DocumentLocationName == "Vendor Document Tab") on dtm.DocumentLocationId equals b.Id
                                                                              where dtm.Status == (int)StatusEnum.Active
                                                                              select new VendorDocumentsMappingViewModel()
                                                                              {
                                                                                  DocumentMappingId = vdm.DocumentMappingId,
                                                                                  VendorId = vendorMasterViewModel.Id,
                                                                                  DocumentId = dtm.Id,
                                                                                  DocumentTypeName = dtm.DocumentTypeName,
                                                                                  DateAdded = vdm.DateAdded,
                                                                                  DateEdited = vdm.DateEdited,
                                                                                  FileName = vdm.FileName,
                                                                                  //IsRequired = dm.IsRequired,
                                                                                  DisplayName = vdm.DisplayName,
                                                                                  ImageFullPath = doc.GetImageURL(vdm.FileName, ImageTypeEnum.VendorDocument)
                                                                              }).ToList();

                    if (IsShowVendorPortal)
                    {
                        vendorMasterViewModel.ItemPriceCostInfoViewModels = (from pci in db.ItemPriceCostInfo
                                                                             join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId
                                                                             where pci.VendorId == vendorMasterViewModel.Id && ic.Status != (int)StatusEnum.Deleted
                                                                             select new ItemPriceCostInfoViewModel
                                                                             {
                                                                                 PriceCostInfoId = pci.PriceCostInfoId,
                                                                                 ItemCodeId = pci.ItemCodeId,
                                                                                 ItemDescription = ic.ItemDescription,
                                                                                 VendorId = vendorMasterViewModel.Id,
                                                                                 VendorName = vendorMasterViewModel.VendorName,
                                                                             }).ToList();
                        vendorMasterViewModel.VendorItemPriceCostInfoDetailsViewModels = (from pci in db.ItemPriceCostInfo
                                                                                          join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId
                                                                                          join UOMCV in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals UOMCV.Id
                                                                                          where pci.VendorId == vendorMasterViewModel.Id && ic.Status != (int)StatusEnum.Deleted
                                                                                          select new VendorItemPriceCostInfoDetailsViewModel
                                                                                          {
                                                                                              PriceCostInfoId = pci.PriceCostInfoId,
                                                                                              ItemCodeId = pci.ItemCodeId,
                                                                                              ItemDescription = ic.ItemDescription,
                                                                                              Price = pci.Price,
                                                                                              UnitOfMeasureName = UOMCV.UnitOfMeasureName,
                                                                                              ApprovedStatus = pci.ApprovedStatus,

                                                                                          }).ToList();

                        vendorMasterViewModel.IsShowVendorPortal = IsShowVendorPortal;
                    }
                    vendorMasterViewModel.ListOfStatus = (from r in db.Status
                                                          where r.Description != "Deleted"
                                                          orderby r.Description ascending
                                                          select new SelectListItem()
                                                          {
                                                              Text = r.Description,
                                                              Value = r.StatusID.ToString(),
                                                          }).ToList();
                    vendorMasterViewModel.ListOfBillingState = stateList;
                    vendorMasterViewModel.ListOfBillingCounty = (from cm in db.CountyMaster
                                                                 orderby cm.CountyName
                                                                 where cm.StateId == vendorMasterViewModel.BillingAddressStateId
                                                                 select new SelectListItem
                                                                 {
                                                                     Text = cm.CountyName,
                                                                     Value = cm.CountyId.ToString(),
                                                                 }).ToList();
                    vendorMasterViewModel.ListOfBillingCity = (from ctm in db.CityMaster
                                                               orderby ctm.CityName
                                                               where ctm.CountyId == vendorMasterViewModel.BillingAddressCountyId
                                                               select new SelectListItem
                                                               {
                                                                   Text = ctm.CityName,
                                                                   Value = ctm.CityId.ToString(),
                                                               }).ToList();
                    vendorMasterViewModel.ListOfPhysicalState = stateList;
                    vendorMasterViewModel.ListOfPhysicalCounty = (from cm in db.CountyMaster
                                                                  orderby cm.CountyName
                                                                  where cm.StateId == vendorMasterViewModel.PhysicalAddressStateId
                                                                  select new SelectListItem
                                                                  {
                                                                      Text = cm.CountyName,
                                                                      Value = cm.CountyId.ToString(),
                                                                  }).ToList();
                    vendorMasterViewModel.ListOfPhysicalCity = (from ctm in db.CityMaster
                                                                orderby ctm.CityName
                                                                where ctm.CountyId == vendorMasterViewModel.PhysicalAddressCountyId
                                                                select new SelectListItem
                                                                {
                                                                    Text = ctm.CityName,
                                                                    Value = ctm.CityId.ToString(),
                                                                }).ToList();

                    vendorMasterViewModel.ListOfItemClass = (from ic in db.ItemClass
                                                             where ic.Status == (int)StatusEnum.Active
                                                             orderby ic.ItemClassName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = ic.ItemClassName,
                                                                 Value = ic.ItemClassId.ToString(),
                                                             }).ToList();
                    //vendorMasterViewModel.ListOfPaymentCycle = (from p in db.PaymentCycle
                    //                                            where p.Status == (int)StatusEnum.Active && p.VendorId == vendorMasterViewModel.Id
                    //                                            orderby p.PaymentCycleName ascending
                    //                                            select new SelectListItem()
                    //                                            {
                    //                                                Text = p.PaymentCycleName,
                    //                                                Value = p.PaymentCycleId.ToString(),
                    //                                            }).ToList(); // old code 
                    vendorMasterViewModel.ListOfPaymentCycle = (from p in db.PaymentTerms
                                                                orderby p.name ascending
                                                                select new SelectListItem()
                                                                {
                                                                    Text = p.name,
                                                                    Value = p.id.ToString(),
                                                                }).ToList();

                    vendorMasterViewModel.ListOfPaymentType = (from ru in db.EquipmentPaymentMethod
                                                               join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                                               where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Vendor"
                                                               orderby ru.PaymentMethodName ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = ru.PaymentMethodName,
                                                                   Value = ru.EquipmentPaymentId.ToString(),
                                                               }).ToList();
                    vendorMasterViewModel.ListOfPaymentMethod = (from p in db.VendorPaymentSettingsMethod
                                                                 where p.Status == (int)StatusEnum.Active
                                                                 orderby p.PaymentMethodName ascending
                                                                 select new SelectListItem()
                                                                 {
                                                                     Text = p.PaymentMethodName,
                                                                     Value = p.Id.ToString(),
                                                                 }).ToList();
                    vendorMasterViewModel.ListOfPaymentBy = (from p in db.VendorPaymentSettingsBy
                                                             where p.Status == (int)StatusEnum.Active
                                                             orderby p.PaymentByName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = p.PaymentByName,
                                                                 Value = p.Id.ToString(),
                                                             }).ToList();
                    vendorMasterViewModel.VendorTypes = (from vtm in db.VendorTypeMapping
                                                         where vtm.VendorId == vendorMasterViewModel.Id
                                                         select vtm.ItemClassId.ToString()).ToList();
                    foreach (string selectedValue in vendorMasterViewModel.VendorTypes)
                    {
                        foreach (SelectListItem item in vendorMasterViewModel.ListOfItemClass)
                        {
                            if (item.Value == selectedValue)
                                item.Selected = true;
                        }
                    }
                    if (vendorMasterViewModel.VendorDocumentsMappingViewModels == null || vendorMasterViewModel.VendorDocumentsMappingViewModels.Count == 0)
                    {
                        vendorMasterViewModel.VendorDocumentsMappingViewModels = (from dtm in db.DocumentTypeMaster
                                                                                  join dlm in db.DocumentLocationMaster on dtm.DocumentLocationId equals dlm.Id
                                                                                  where dtm.Status == (int)StatusEnum.Active
                                                                                  && dlm.DocumentLocationName == "Vendor Document Tab"
                                                                                  orderby dtm.DocumentTypeName
                                                                                  select new VendorDocumentsMappingViewModel()
                                                                                  {
                                                                                      DocumentTypeName = dtm.DocumentTypeName,
                                                                                      DocumentId = dtm.Id,
                                                                                  }).ToList();
                    }
                    // vendorMasterViewModel.ListOfPaymentCycle.Insert(0, new SelectListItem { Text = "+ Add New Payment Term", Value = "-1" }); // now global so here remove
                    response.Data = vendorMasterViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel AddVendor()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> stateList = (from r in db.StateMaster
                                                  where r.Status == (int)StatusEnum.Active
                                                  orderby r.StateName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = r.StateName,
                                                      Value = r.StateId.ToString(),
                                                  }).ToList();
                VendorMasterViewModel vendorMasterViewModel = new VendorMasterViewModel
                {
                    ListOfStatus = (from r in db.Status
                                    where r.Description != "Deleted"
                                    orderby r.Description ascending
                                    select new SelectListItem()
                                    {
                                        Text = r.Description,
                                        Value = r.StatusID.ToString(),
                                    }).ToList(),
                    ListOfBillingState = stateList,
                    ListOfPhysicalState = stateList,
                    ListOfItemClass = (from ic in db.ItemClass
                                       where ic.Status == (int)StatusEnum.Active
                                       orderby ic.ItemClassName ascending
                                       select new SelectListItem()
                                       {
                                           Text = ic.ItemClassName,
                                           Value = ic.ItemClassId.ToString(),
                                       }).ToList(),
                    ListOfPaymentCycle = (from p in db.PaymentTerms
                                          orderby p.name ascending
                                          select new SelectListItem()
                                          {
                                              Text = p.name,
                                              Value = p.id.ToString(),
                                          }).ToList(),
                    ListOfPaymentType = (from ru in db.EquipmentPaymentMethod
                                         join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                         where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Vendor"
                                         orderby ru.PaymentMethodName ascending
                                         select new SelectListItem()
                                         {
                                             Text = ru.PaymentMethodName,
                                             Value = ru.EquipmentPaymentId.ToString(),
                                         }).ToList(),
                    ListOfPaymentMethod = (from p in db.VendorPaymentSettingsMethod
                                           where p.Status == (int)StatusEnum.Active
                                           orderby p.PaymentMethodName ascending
                                           select new SelectListItem()
                                           {
                                               Text = p.PaymentMethodName,
                                               Value = p.Id.ToString(),
                                           }).ToList(),
                    ListOfPaymentBy = (from p in db.VendorPaymentSettingsBy
                                       where p.Status == (int)StatusEnum.Active
                                       orderby p.PaymentByName ascending
                                       select new SelectListItem()
                                       {
                                           Text = p.PaymentByName,
                                           Value = p.Id.ToString(),
                                       }).ToList(),
                    VendorDocumentsMappingViewModels = (from dtm in db.DocumentTypeMaster
                                                        join dlm in db.DocumentLocationMaster on dtm.DocumentLocationId equals dlm.Id
                                                        where dtm.Status == (int)StatusEnum.Active
                                                        && dlm.DocumentLocationName == "Vendor Document Tab"
                                                        orderby dtm.DocumentTypeName
                                                        select new VendorDocumentsMappingViewModel()
                                                        {
                                                            DocumentTypeName = dtm.DocumentTypeName,
                                                            DocumentId = dtm.Id,
                                                        }).ToList()
                };
                //vendorMasterViewModel.ListOfPaymentCycle.Insert(0, new SelectListItem { Text = "+ Add New Payment Term", Value = "-1" }); //now global so,here remove
                response.Data = vendorMasterViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo AddVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error occurred getting Add Vendor";
            }
            return response;
        }

        public async Task<ApiResponseModel> SaveVendor(VendorMasterViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    bool Isdup = false;
                    if (request.Email != null)
                    {
                        if (request.Id > 0)
                            Isdup = db.VendorMaster.Any(p => p.Email.ToLower() == request.Email.ToLower() && p.Id != request.Id && p.Status != (int)StatusEnum.Deleted);
                        else
                            Isdup = db.VendorMaster.Any(p => p.Email.ToLower() == request.Email.ToLower() && p.Status != (int)StatusEnum.Deleted);
                        if (Isdup)
                        {
                            response.Code = (int)HttpStatusCode.AlreadyReported;
                            response.Message = $"Vendor Email {CommonString.AlreadyExist}";
                            return response;
                        }
                    }
                    SaveDoc doc = new SaveDoc();
                    string actionForHistory = "";
                    VendorMaster vendorMaster;
                    if (request.Id > 0)//Update
                    {
                        vendorMaster = db.VendorMaster.FirstOrDefault(p => p.Id == request.Id);
                        vendorMaster.UpdatedBy = request.UpdatedBy;
                        vendorMaster.UpdatedDate = request.UpdatedDate;
                        db.Entry(vendorMaster).State = EntityState.Modified;

                        #region Delete UserCertificateMapping 

                        IQueryable<VendorDocumentsMapping> oldVendorDocumentsMappingList = db.VendorDocumentsMapping.Where(p => p.VendorId == vendorMaster.Id);
                        List<Guid> newDetailsIds = request.VendorDocumentsMappingViewModels.Select(p => p.DocumentMappingId).ToList();
                        List<VendorDocumentsMapping> deleteVendorDocumentList = oldVendorDocumentsMappingList.Where(p => !newDetailsIds.Any(u => u == p.DocumentMappingId)).ToList();
                        if (deleteVendorDocumentList != null && deleteVendorDocumentList.Count > 0)
                        {
                            #region Remove Images Deleted By Vendor

                            List<string> deletedlist = new List<string>();
                            foreach (VendorDocumentsMapping item in deleteVendorDocumentList)
                            {
                                deletedlist.Add(item.FileName);
                            }
                            doc.DeleteImages(deletedlist, ImageTypeEnum.VendorDocument, _hostingEnvironment);

                            #endregion

                            db.VendorDocumentsMapping.RemoveRange(deleteVendorDocumentList);
                        }

                        #endregion

                        #region Save & Update VendorDocumentMapping

                        foreach (VendorDocumentsMappingViewModel item in request.VendorDocumentsMappingViewModels)
                        {
                            if (item.DocumentFile != null)
                            {
                                MemoryStream ms = new MemoryStream();
                                item.DocumentFile.CopyTo(ms);
                                byte[] fileBytes = ms.ToArray();
                                string base64 = Convert.ToBase64String(fileBytes);
                                item.ImageBase64 = base64;
                                ms.Dispose();
                            }

                            VendorDocumentsMapping documentDetail = db.VendorDocumentsMapping.Where(p => p.DocumentMappingId == item.DocumentMappingId).FirstOrDefault();
                            if (documentDetail != null)
                            {
                                if (!string.IsNullOrEmpty(item.ImageBase64))
                                {
                                    //Remove old Image
                                    doc.DeleteImage(documentDetail.FileName, ImageTypeEnum.VendorDocument, _hostingEnvironment);

                                    //Save new Images
                                    string name = Guid.NewGuid().ToString();
                                    string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.VendorDocument, name, _hostingEnvironment, ImageSendType.Base64);
                                    documentDetail.FileName = savedImageName;
                                    documentDetail.DisplayName = item.DisplayName;
                                }
                                documentDetail.DateEdited = DateTime.Now;
                                documentDetail.DocumentId = item.DocumentId;
                            }
                            else
                            {
                                #region Save New Image
                                if (!string.IsNullOrEmpty(item.DisplayName))
                                {
                                    string name = Guid.NewGuid().ToString();
                                    string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.VendorDocument, name, _hostingEnvironment, ImageSendType.Base64);

                                    #endregion

                                    VendorDocumentsMapping vendorDocumentsMapping = new VendorDocumentsMapping
                                    {
                                        DocumentMappingId = Guid.NewGuid(),
                                        VendorId = vendorMaster.Id,
                                        DocumentId = item.DocumentId,
                                        DateAdded = DateTime.Now,
                                        FileName = savedImageName,
                                        DisplayName = item.DisplayName
                                    };
                                    db.VendorDocumentsMapping.Add(vendorDocumentsMapping);
                                }
                            }
                        }

                        #endregion

                        actionForHistory = CommonString.Edited;
                    }
                    else //Insert
                    {
                        vendorMaster = new VendorMaster
                        {
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            Password = CommonMethods.Encrypt(request.Password)
                        };
                        db.VendorMaster.Add(vendorMaster);
                        actionForHistory = CommonString.Added;
                    }
                    vendorMaster.VendorID = request.VendorID;
                    vendorMaster.VendorName = request.VendorName;
                    vendorMaster.VEndorEmail = request.VendorEmail;
                    vendorMaster.Status = request.Status;
                    vendorMaster.Note = request.Note;
                    vendorMaster.CompanyName = request.CompanyName;
                    vendorMaster.ContactName = request.ContactName;
                    vendorMaster.Email = request.Email;
                    vendorMaster.Web = request.Web;
                    vendorMaster.Phone1 = request.Phone1;
                    vendorMaster.Phone2 = request.Phone2;
                    vendorMaster.Fax = request.Fax;
                    vendorMaster.AccountReference = request.AccountReference;
                    vendorMaster.BillingAddress = request.BillingAddress;
                    vendorMaster.BillingAddressZipCode = request.BillingAddressZipCode;
                    vendorMaster.PhysicalAddress = request.PhysicalAddress;
                    vendorMaster.PhysicalAddressZipCode = request.PhysicalAddressZipCode;
                    //vendorMaster.PaymentCycleId = request.PaymentCycleId;
                    vendorMaster.PaymentTermNote = request.PaymentTermNote;
                    vendorMaster.PaymentMethodId = request.PaymentMethodId;
                    vendorMaster.PaymentTypeId = request.PaymentTypeId;
                    vendorMaster.PaymentById = request.PaymentById;
                    vendorMaster.TotalBalance = request.TotalBalance;
                    vendorMaster.PrePaymentBalance = request.PrePaymentBalance;
                    vendorMaster.PhysicalAddressStateId = request.PhysicalAddressStateId;
                    vendorMaster.PhysicalAddressCountyId = request.PhysicalAddressCountyId;
                    vendorMaster.PhysicalAddressCityId = request.PhysicalAddressCityId;
                    vendorMaster.BillingAddressStateId = request.BillingAddressStateId;
                    vendorMaster.BillingAddressCountyId = request.BillingAddressCountyId;
                    vendorMaster.BillingAddressCityId = request.BillingAddressCityId;
                    vendorMaster.IsAddToHauler = request.IsAddToHauler;
                    vendorMaster.IsAccessVendorPannel = request.IsAccessVendorPannel;
                    vendorMaster.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    vendorMaster.PaymentTermId = request.PaymentCycleId;
                    ////if (!request.IsShowVendorPortal)
                    ////{
                    ////    vendorMaster.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    ////}
                    ////else
                    ////{
                    ////    vendorMaster.ApprovedStatus = request.ApprovedStatus;
                    ////}
                    ////vendorMaster.ApprovedBy = request.ApprovedBy;
                    ////vendorMaster.RejectReason = request.RejectReason;
                    vendorMaster.Status = request.Status;
                    db.SaveChanges();

                    #region If In Add Mode Payment Terms Added Then Save IN DB
                    if (request.Id == 0 && !string.IsNullOrEmpty(request.NewPaymentTerms))
                    {
                        string[] newPaymentTerms = request.NewPaymentTerms.Split('|');
                        PaymentCycle paymentCycle;
                        foreach (string paymentTerm in newPaymentTerms)
                        {
                            if (!string.IsNullOrEmpty(paymentTerm))
                            {
                                paymentCycle = new PaymentCycle()
                                {
                                    PaymentCycleId = Guid.NewGuid(),
                                    VendorId = vendorMaster.Id,
                                    CreatedBy = request.CreatedBy,
                                    CreatedDate = request.CreatedDate,
                                    PaymentCycleName = paymentTerm,
                                    Status = (int)StatusEnum.Active
                                };
                                db.PaymentCycle.Add(paymentCycle);
                            }
                        }
                        db.SaveChanges();

                        var updatePaymentCycle = db.PaymentCycle.FirstOrDefault(p => p.VendorId == vendorMaster.Id && p.PaymentCycleName == request.PaymentTermSelectedOption);
                        if (updatePaymentCycle != null)
                        {
                            vendorMaster.PaymentCycleId = updatePaymentCycle.PaymentCycleId;
                        }

                        foreach (var item in request.VendorFinancialSettingViewModel.Where(p => p.UnitOfMeasureId != null && p.UnitOfMeasureId != Guid.Empty))
                        {
                            var paymentTerm = db.PaymentCycle.FirstOrDefault(p => p.VendorId == vendorMaster.Id && p.PaymentCycleName == item.PaymentCycleId);
                            if (paymentTerm != null)
                            {
                                VendorFinancialSetting vendorFinancialSetting = new VendorFinancialSetting()
                                {
                                    Id = Guid.NewGuid(),
                                    PaymentCycleId = paymentTerm.PaymentCycleId,
                                    UnitOfMeasureId = item.UnitOfMeasureId,
                                    NoOfUOM = item.NoOfUOM
                                };
                                db.VendorFinancialSetting.Add(vendorFinancialSetting);
                            }
                        }
                        db.SaveChanges();
                    }
                    #endregion

                    #region If In Edit Mode Vendor Financial Settings & Delete Vendor Financial Settings

                    if (request.Id > 0)
                    {
                        //foreach (var item in request.VendorFinancialSettingViewModel)
                        foreach (var item in request.VendorFinancialSettingViewModel.Where(p => p.UnitOfMeasureId != null && p.UnitOfMeasureId != Guid.Empty))
                        {
                            var paymentTerm = db.PaymentCycle.FirstOrDefault(p => p.VendorId == vendorMaster.Id && p.PaymentCycleId == Guid.Parse(item.PaymentCycleId));
                            if (paymentTerm != null)
                            {
                                VendorFinancialSetting vendorFinancialSetting;
                                vendorFinancialSetting = db.VendorFinancialSetting.FirstOrDefault(p => p.Id == item.Id);
                                if (vendorFinancialSetting != null)
                                {
                                    vendorFinancialSetting.NoOfUOM = item.NoOfUOM;
                                    vendorFinancialSetting.UnitOfMeasureId = item.UnitOfMeasureId;
                                    db.Entry(vendorFinancialSetting).State = EntityState.Modified;
                                }
                                else
                                {
                                    vendorFinancialSetting = new VendorFinancialSetting()
                                    {
                                        Id = Guid.NewGuid(),
                                        NoOfUOM = item.NoOfUOM,
                                        PaymentCycleId = paymentTerm.PaymentCycleId,
                                        UnitOfMeasureId = item.UnitOfMeasureId
                                    };
                                    db.VendorFinancialSetting.Add(vendorFinancialSetting);
                                }

                            }
                        }

                        #region New Code For Deleted UOM

                        List<Guid> vendorFinancialSettingIds = request.DeletedVendorFinancialSettings.Select(p => p.Id).ToList();
                        List<VendorFinancialSetting> deleteVendorFinancialSettingList = db.VendorFinancialSetting.Where(p => vendorFinancialSettingIds.Any(u => u == p.Id)).ToList();
                        if (deleteVendorFinancialSettingList != null && deleteVendorFinancialSettingList.Count > 0)
                        {
                            db.VendorFinancialSetting.RemoveRange(deleteVendorFinancialSettingList);
                        }

                        #endregion

                        db.SaveChanges();
                    }

                    #endregion

                    //#region If In Add Mode Add New Item UOM Prices
                    //if (request.Id == 0 && request.NewVendorItemDetailsViewModels != null && request.NewVendorItemDetailsViewModels.Count > 0)
                    //{
                    //    List<ItemPriceCostInfo> newItemPriceCostInfos = request.NewVendorItemDetailsViewModels.Select(p => new ItemPriceCostInfo()
                    //    {
                    //        VendorId = vendorMaster.Id,
                    //        ItemCodeId = p.ItemCodeId,
                    //        UOMforCustomerAndVendorId = p.UOMId,
                    //        AddEditAction = 1,
                    //        Price = p.Price,
                    //        CreatedDate = DateTime.Now,
                    //        ApprovedBy = changesMadeBy,
                    //        ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                    //    }).ToList();
                    //    if (newItemPriceCostInfos != null && newItemPriceCostInfos.Count > 0)
                    //    {
                    //        db.ItemPriceCostInfo.AddRange(newItemPriceCostInfos);
                    //    }
                    //}
                    //#endregion

                    #region If In Add Mode Add New Item Taxes

                    if (request.Id == 0 && request.VendorItemTaxDetailsViewModels != null && request.VendorItemTaxDetailsViewModels.Count > 0)
                    {
                        List<ItemTaxRatesDetail> newItemTaxRatesDetails = request.VendorItemTaxDetailsViewModels.Select(p => new ItemTaxRatesDetail()
                        {
                            VendorId = vendorMaster.Id,
                            ItemCodeId = p.ItemCodeId,
                            TaxId = p.TaxId,
                            AddEditAction = 1,
                            TaxRatePercentage = p.TaxPercentage,
                            CreatedDate = DateTime.Now,
                            ApprovedBy = changesMadeBy,
                            ApprovedStatus = (int)ApprovedStatusEnum.Approved,
                        }).ToList();
                        if (newItemTaxRatesDetails != null && newItemTaxRatesDetails.Count > 0)
                        {
                            db.ItemTaxRatesDetail.AddRange(newItemTaxRatesDetails);
                        }
                    }

                    #endregion





                    if (request.IsAddToHauler.HasValue && request.IsAddToHauler.Value == true)
                    {
                        Hauler haulerManagement = db.Hauler.FirstOrDefault(p => p.VendorId == vendorMaster.Id && p.Status == (int)StatusEnum.Active);
                        if (haulerManagement != null)
                        {
                            haulerManagement.VendorId = vendorMaster.Id;
                            haulerManagement.HaulerName = vendorMaster.VendorName;
                            haulerManagement.UpdatedDate = DateTime.Now;
                            if (request.IsShowVendorPortal)
                            {
                                haulerManagement.VendorUpdatedBy = vendorMaster.Id;
                            }
                            else
                            {
                                haulerManagement.UpdatedBy = request.CreatedBy == Guid.Empty ? request.UpdatedBy : request.CreatedBy;
                            }
                            db.Entry(haulerManagement).State = EntityState.Modified;
                        }
                        else
                        {
                            haulerManagement = new Hauler();
                            haulerManagement.Id = Guid.NewGuid();
                            haulerManagement.VendorId = vendorMaster.Id;
                            haulerManagement.HaulerName = vendorMaster.VendorName;

                            if (request.IsShowVendorPortal)
                            {
                                haulerManagement.VendorCreatedBy = vendorMaster.Id;
                            }
                            else
                            {
                                haulerManagement.CreatedBy = (Guid)(request.CreatedBy == Guid.Empty ? request.UpdatedBy : request.CreatedBy);
                            }
                            haulerManagement.CreatedDate = DateTime.Now;
                            haulerManagement.Status = (int)StatusEnum.Active;
                            db.Hauler.Add(haulerManagement);
                        }
                        db.SaveChanges();
                    }
                    else
                    {
                        Hauler haulerManagement = db.Hauler.FirstOrDefault(p => p.VendorId == vendorMaster.Id && p.Status == (int)StatusEnum.Active);
                        if (haulerManagement != null)
                        {
                            haulerManagement.Status = (int)StatusEnum.Deleted;
                            db.Entry(haulerManagement).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                    }

                    if (request.Id > 0) //Update
                    {
                        #region Remove Old Detail Table Entry

                        List<VendorTypeMapping> oldVendorTypeMappings = db.VendorTypeMapping.Where(p => p.VendorId == vendorMaster.Id).ToList();
                        if (oldVendorTypeMappings != null && oldVendorTypeMappings.Count > 0)
                        {
                            db.VendorTypeMapping.RemoveRange(oldVendorTypeMappings);
                        }
                        List<VendorContacts> oldVendorContacts = db.VendorContacts.Where(p => p.VendorId == vendorMaster.Id).ToList();
                        if (oldVendorContacts != null && oldVendorContacts.Count > 0)
                        {
                            db.VendorContacts.RemoveRange(oldVendorContacts);
                        }

                        #endregion
                    }

                    #region Insert In Detail Table 

                    List<VendorContacts> vendorContacts = request.VendorContactsViewModels.Select(p => new VendorContacts
                    {
                        VendorContactId = Guid.NewGuid(),
                        VendorId = vendorMaster.Id,
                        CompanyName = p.CompanyName,
                        Name = p.Name,
                        JobTitle = p.JobTitle,
                        //City = p.City,
                        //State = p.State,
                        Email = p.Email,
                        Phone = p.Phone,

                        StateId = p.StateId,
                        CountyId = p.CountyId,
                        CityId = p.CityId,
                        IsContactPersonNotification = p.IsContactPersonNotification
                    }).ToList();
                    db.VendorContacts.AddRange(vendorContacts);

                    VendorTypeMapping vendorTypeMapping;
                    foreach (string itemClassId in request.VendorTypes)
                    {
                        vendorTypeMapping = new VendorTypeMapping
                        {
                            Id = Guid.NewGuid(),
                            VendorId = vendorMaster.Id,
                            ItemClassId = long.Parse(itemClassId)
                        };
                        db.VendorTypeMapping.Add(vendorTypeMapping);
                    }

                    #region Vendor Document Mapping - Insert
                    if (request.Id <= 0)
                    {
                        foreach (VendorDocumentsMappingViewModel item in request.VendorDocumentsMappingViewModels)
                        {
                            if (item.DocumentFile != null)
                            {
                                MemoryStream ms = new MemoryStream();
                                item.DocumentFile.CopyTo(ms);
                                byte[] fileBytes = ms.ToArray();
                                string base64 = Convert.ToBase64String(fileBytes);
                                item.ImageBase64 = base64;
                                ms.Dispose();

                                string name = Guid.NewGuid().ToString();
                                string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.VendorDocument, name, _hostingEnvironment, ImageSendType.Base64);
                                VendorDocumentsMapping vendorDocumentsMapping = new VendorDocumentsMapping
                                {
                                    DocumentMappingId = Guid.NewGuid(),
                                    VendorId = vendorMaster.Id,
                                    DocumentId = item.DocumentId,
                                    DateAdded = DateTime.Now,
                                    FileName = savedImageName,
                                    DisplayName = item.DisplayName
                                };
                                db.VendorDocumentsMapping.Add(vendorDocumentsMapping);
                            }
                        }
                    }

                    #endregion

                    foreach (ItemPriceCostInfoViewModel item in request.ItemPriceCostInfoViewModels)
                    {
                        ItemPriceCostInfo itemPriceCostInfo = db.ItemPriceCostInfo.Where(p => p.PriceCostInfoId == item.PriceCostInfoId).FirstOrDefault();
                        if (itemPriceCostInfo != null)
                        {
                            itemPriceCostInfo.ApprovedStatus = item.ApprovedStatus;
                        }
                        else
                        {
                            itemPriceCostInfo = new ItemPriceCostInfo
                            {
                                ApprovedStatus = (int)ApprovedStatusEnum.Pending
                            };
                            db.ItemPriceCostInfo.Add(itemPriceCostInfo);
                        }
                        itemPriceCostInfo.ItemCodeId = item.ItemCodeId.Value;
                        itemPriceCostInfo.VendorId = vendorMaster.Id;
                    }

                    #endregion

                    #region Manage History Table - Inserting Record

                    VendorHistory vendorHistory = new VendorHistory()
                    {
                        VendorHistoryId = Guid.NewGuid(),
                        VendorId = vendorMaster.Id,
                        EffectDate = DateTime.Now,
                        Action = actionForHistory,
                        ChangesMadeBy = changesMadeBy,
                        Notes = vendorMaster.Note,
                    };
                    db.VendorHistory.Add(vendorHistory);
                    db.SaveChanges();

                    #endregion

                    transaction.Commit();
                    response.Message = $"Vendor {CommonString.SaveMsg}";
                    response.Data = vendorMaster.Id;
                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.VendorApproval, vendorMaster.Id.ToString(), request.Id != 0 ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.Id == 0 ? false : true);

                    ////bool IsSyncWithQuickbook = false;
                    ////string SyncVendor = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbVendor")?.Value;
                    ////IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncVendor) ?
                    ////                        bool.Parse(SyncVendor) : false;
                    ////if (IsSyncWithQuickbook)
                    ////{
                    ////    _quickbookRepository.SyncVendorWithQuickBooks(vendorMaster);
                    ////}

                    ////var vendorsBillCom =await _billDotComRepository.VendorsSaveBillCom(vendorMaster);
                    ////if (!string.IsNullOrEmpty(vendorsBillCom?.response_data?.id))
                    ////{
                    ////    vendorMaster.BillcomVendorId= vendorsBillCom?.response_data?.id;
                    ////    await db.SaveChangesAsync();
                    ////}
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"VendorRepo SaveVendor - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Vendor {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo SaveVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Vendor {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel ChangeApprovedStatus(VendorApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdsLst)
                {

                    VendorMaster po = db.VendorMaster.FirstOrDefault(p => p.Id == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = (int)itemId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.VendorApproval, true, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.VendorId = itemId;
                    jtmv.Name = po.VendorName;
                    jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                    jtmv.Code = response.Code;
                    jtmv.Message = response.Message;

                    response.Data = jtmv;
                    jtmvLst.Add(response.Data);
                }
                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;

                ////UserModel userRequiredInfo = (from a in db.Users
                ////                              where a.Status == (int)StatusEnum.Active
                ////                               && a.ID == adminUserId
                ////                              select new UserModel
                ////                              {
                ////                                  FullName = a.FirstName + ' ' + a.LastName,
                ////                                  userRoles = (from ua in db.UserRoleMapping
                ////                                               join r in db.Role on ua.RoleId equals r.RoleId
                ////                                               where ua.UserId == adminUserId
                ////                                               select r.RoleName
                ////                                                                ).ToList(),
                ////                              }).FirstOrDefault();
                ////if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////    return response;
                ////}
                //////if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //////{
                ////VendorMaster vendorMaster = db.VendorMaster.FirstOrDefault(p => p.Id == request.Id);
                ////if (vendorMaster != null)
                ////{
                ////    vendorMaster.ApprovedStatus = request.ApprovedStatus;
                ////    vendorMaster.ApprovedBy = userRequiredInfo.FullName;
                ////    vendorMaster.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////    db.Entry(vendorMaster).State = EntityState.Modified;

                ////    #region Manage History Table - Inserting Record

                ////    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////    VendorHistory vendorHistory = new VendorHistory()
                ////    {
                ////        VendorId = vendorMaster.Id,
                ////        EffectDate = DateTime.Now,
                ////        Action = approvedStatusText,
                ////        ChangesMadeBy = userRequiredInfo.FullName,
                ////        Notes = string.Empty,
                ////    };
                ////    db.VendorHistory.Add(vendorHistory);

                ////    #endregion

                ////    db.SaveChanges();

                ////    response.Message = $"Vendor status changed to {approvedStatusText} successfully.";

                ////    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\VendorReview.html";
                ////    string readdata = File.ReadAllText(path);
                ////    var body = "";
                ////    string replaceReason = Regex.Replace(readdata, "@Vendor_Review", approvedStatusText);

                ////    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////    {
                ////        var approved = " The Vendor <b>" + vendorMaster.VendorName + "(" + vendorMaster.VendorID + ")" + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////    }
                ////    else
                ////    {
                ////        string rejectReason = request.RejectReason;
                ////        var rejected = " The Vendor <b>" + vendorMaster.VendorName + "(" + vendorMaster.VendorID + ")" + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////    }

                ////    string subject = "Vendor Review";
                ////    var review = db.EmailNoticeRecipients.Where(p => p.Action == "ManageVendors").Select(p => p.Emails).FirstOrDefault();
                ////    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                ////    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                ////    //SendEmail(review, subject, body, "Rogue Energy Service");

                ////    #region Send Mail To Vendor

                ////    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus && vendorMaster.IsAccessVendorPannel)
                ////    {
                ////        if (vendorMaster.IsApproveMailSend == false)
                ////        {
                ////            var templatePath = _hostEnvironment.ContentRootPath + @"\EmailTemplates\VendorApproved.html";
                ////            string webBaseUrl = _configuration.GetValue<string>("WebBaseUrl");
                ////            var vendorLoginUrl = webBaseUrl + @"/Vendor/Login";
                ////            var vendorEmail = vendorMaster.Email;
                ////            var vendorPassword = CommonMethods.Decrypt(vendorMaster.Password);

                ////            string readTemplateData = File.ReadAllText(templatePath);
                ////            var vendorEmailbody = "";
                ////            string vendorEmailsubject = "Your vendor account is approved";
                ////            string afterUrlReplace = Regex.Replace(readTemplateData, "@Url", vendorLoginUrl);
                ////            vendorEmailbody = Regex.Replace(afterUrlReplace, "@Email", vendorEmail);
                ////            vendorEmailbody = Regex.Replace(vendorEmailbody, "@Password", vendorPassword);
                ////            //BackgroundJob.Enqueue(() => SendEmail(vendorEmail, vendorEmailsubject, vendorEmailbody, "Rogue Energy Service"));
                ////            //SendEmail(vendorEmail, vendorEmailsubject, vendorEmailbody, "Rogue Energy Service");
                ////            bool isMailSend = _emailHelper.SendEmail(vendorEmail, vendorEmailsubject, vendorEmailbody, "Rogue Energy Service");
                ////            if (isMailSend)
                ////            {
                ////                vendorMaster.IsApproveMailSend = true;
                ////                db.Entry(vendorMaster).State = EntityState.Modified;
                ////                db.SaveChanges();
                ////            }
                ////        }
                ////    }
                ////    #endregion
                ////}
                ////else
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////}
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the Vendor.";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }

        public ApiResponseModel AddVendorContact()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                VendorContactsViewModel vendorContactsViewModel = new VendorContactsViewModel
                {
                    ListOfState = (from r in db.StateMaster
                                   where r.Status == (int)StatusEnum.Active
                                   orderby r.StateName ascending
                                   select new SelectListItem()
                                   {
                                       Text = r.StateName,
                                       Value = r.StateId.ToString(),
                                   }).ToList(),
                    ListOfContactPersonNotification = yesNoList
                };
                response.Data = vendorContactsViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo AddVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error occurred getting Add Vendor Contact";
            }
            return response;
        }

        public List<SelectListItem> FillVendorTypes()
        {
            try
            {
                return (from r in db.ItemClass
                        where r.Status == (int)StatusEnum.Active
                        orderby r.ItemClassName ascending
                        select new SelectListItem()
                        {
                            Text = r.ItemClassName,
                            Value = r.ItemClassId.ToString(),
                        }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo FillVendorTypes - {ex}");
                return null;
            }
        }

        public ApiResponseModel DeleteVendor(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    List<ItemCode> itemcode = db.ItemCode.Where(p => p.Status != (int)StatusEnum.Deleted).ToList();
                    foreach (ItemCode item in itemcode)
                    {
                        int vendorUsedCount = db.ItemPriceCostInfo.Count(p => p.ApprovedStatus != (int)ApprovedStatusEnum.Rejected && p.VendorId == vendorId);
                        if (vendorUsedCount > 0)
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = $"Vendor can not delete because it is already used in Item's Price Cost Info.";
                            return response;
                        }
                    }
                    int vendorUsedInPOCount = db.PurchaseOrder.Count(p => p.VendorId == vendorId);
                    if (vendorUsedInPOCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Vendor can not delete because it is already in use Purchase Order.";
                        return response;
                    }

                    VendorMaster vendor = db.VendorMaster.Where(p => p.Id == vendorId).FirstOrDefault();
                    if (vendor != null)
                    {

                        Hauler haulerManagement = db.Hauler.FirstOrDefault(p => p.VendorId == vendorId && p.Status == (int)StatusEnum.Active);
                        if (haulerManagement != null)
                        {
                            haulerManagement.Status = (int)StatusEnum.Deleted;
                            db.Entry(haulerManagement).State = EntityState.Modified;
                        }

                        #region Not Required for our Facility only Status is deleted 
                        //var vendorHistory = db.VendorHistory.Where(p => p.VendorId == vendorId).ToList();
                        //if (vendorHistory != null && vendorHistory.Count > 0)
                        //{
                        //    db.VendorHistory.RemoveRange(vendorHistory);
                        //    db.SaveChanges();
                        //}
                        //var vendorContacts = db.VendorContacts.Where(p => p.VendorId == vendorId).ToList();
                        //if (vendorContacts != null && vendorContacts.Count > 0)
                        //{
                        //    db.VendorContacts.RemoveRange(vendorContacts);
                        //    db.SaveChanges();
                        //}
                        //var vendorDocumentsMapping = db.VendorDocumentsMapping.Where(p => p.VendorId == vendorId).ToList();
                        //if (vendorDocumentsMapping != null && vendorDocumentsMapping.Count > 0)
                        //{
                        //    #region Remove That Records Images 

                        //    SaveDoc doc = new SaveDoc(_configuration);

                        //    List<string> imageFileNameListToDelete = vendorDocumentsMapping.Select(p => p.FileName).ToList();
                        //    if (imageFileNameListToDelete != null && imageFileNameListToDelete.Count > 0)
                        //        doc.DeleteImages(imageFileNameListToDelete, ImageTypeEnum.VendorDocument, _hostingEnvironment);

                        //    #endregion

                        //    db.VendorDocumentsMapping.RemoveRange(vendorDocumentsMapping);
                        //    db.SaveChanges();
                        //} 
                        #endregion

                        vendor.Status = (int)StatusEnum.Deleted;
                        db.Entry(vendor).State = EntityState.Modified;
                        db.SaveChanges();
                        transaction.Commit();

                        bool IsSyncWithQuickbook = false;
                        string SyncVendor = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbVendor")?.Value;
                        IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncVendor) ?
                                                bool.Parse(SyncVendor) : false;
                        if (IsSyncWithQuickbook)
                        {
                            _quickbookRepository.DeleteQuickBookVendor(vendor.QuickBookId);
                        }

                        _billDotComRepository.VendorsDeleteBillCom(vendor.BillcomVendorId);

                        response.Message = $"Vendor {CommonString.DeleteMsg}";
                        response.Data = vendorId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"VendorRepo DeleteVendor - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Vendor {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo DeleteVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Vendor delete failed!";
            }
            return response;
        }

        public ApiResponseModel DeleteAllVendor(List<long> vendorIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    bool IsSyncWithQuickbook = false;
                    string SyncVendor = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbVendor")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncVendor) ?
                                            bool.Parse(SyncVendor) : false;

                    List<ItemCode> itemcode = db.ItemCode.Where(p => p.Status != (int)StatusEnum.Deleted).ToList();
                    foreach (var vendorId in vendorIds)
                    {
                        VendorMaster vendor = db.VendorMaster.Where(p => p.Id == vendorId).FirstOrDefault();

                        foreach (ItemCode item in itemcode)
                        {
                            int vendorUsedCount = db.ItemPriceCostInfo.Count(p => p.ApprovedStatus != (int)ApprovedStatusEnum.Rejected && p.VendorId == vendorId);
                            if (vendorUsedCount > 0)
                            {
                                response.Code = (int)HttpStatusCode.Forbidden;
                                response.Message = $"Vendor  can not delete because it is already used in Item's Price Cost Info.";
                                return response;
                            }
                        }
                        int vendorUsedInPOCount = db.PurchaseOrder.Count(p => p.VendorId == vendorId);
                        if (vendorUsedInPOCount > 0)
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = $"Vendor  can not delete because it is already in use Purchase Order.";
                            return response;
                        }


                        if (vendor != null)
                        {

                            Hauler haulerManagement = db.Hauler.FirstOrDefault(p => p.VendorId == vendorId && p.Status == (int)StatusEnum.Active);
                            if (haulerManagement != null)
                            {
                                haulerManagement.Status = (int)StatusEnum.Deleted;
                                db.Entry(haulerManagement).State = EntityState.Modified;
                            }
                            vendor.Status = (int)StatusEnum.Deleted;
                            db.Entry(vendor).State = EntityState.Modified;
                            db.SaveChanges();


                            if (IsSyncWithQuickbook)
                            {
                                _quickbookRepository.DeleteQuickBookVendor(vendor.QuickBookId);
                            }

                            _billDotComRepository.VendorsDeleteBillCom(vendor.BillcomVendorId);


                        }
                        else
                        {
                            response.Code = (int)HttpStatusCode.NotFound;
                            response.Message = CommonString.NoRecordFound;
                        }
                    }
                    if (string.IsNullOrEmpty(response.Message))
                    {
                        response.Message = $"Vendor {CommonString.DeleteMsg}";
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"VendorRepo DeleteVendor - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Vendor {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo DeleteVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Vendor delete failed!";
            }
            return response;
        }

        public VendorDocumentsMappingViewModel GetDocument(long vendorId, Guid documentMappingId)
        {
            try
            {
                SaveDoc doc = new SaveDoc();
                VendorDocumentsMappingViewModel vendorDocumentsMappingViewModel = (from vdm in db.VendorDocumentsMapping
                                                                                   where vdm.VendorId == vendorId && vdm.DocumentMappingId == documentMappingId
                                                                                   select new VendorDocumentsMappingViewModel()
                                                                                   {
                                                                                       DocumentMappingId = vdm.DocumentMappingId,
                                                                                       DocumentId = vdm.DocumentId,
                                                                                       DateAdded = vdm.DateAdded,
                                                                                       DateEdited = vdm.DateEdited,
                                                                                       FileName = vdm.FileName,
                                                                                       DisplayName = vdm.DisplayName,
                                                                                       ImageFullPath = doc.GetImageURL(vdm.FileName, ImageTypeEnum.VendorDocument)
                                                                                   }).FirstOrDefault();
                return vendorDocumentsMappingViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetDocument - {ex}");
                return null;
            }
        }

        public ApiResponseModel Login(SignInViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string encryptedPassword = CommonMethods.Encrypt(request.Password);
                if (request == null || !request.EmailId.IsValidEmail() || string.IsNullOrEmpty(encryptedPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Invalid input values.";
                    return response;
                }
                VendorMaster vendorMaster = (from vm in db.VendorMaster
                                             where vm.Status != (int)StatusEnum.Deleted && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved && vm.IsAccessVendorPannel == true &&
                                             vm.Email.ToLower() == request.EmailId.ToLower() && vm.Password == encryptedPassword
                                             select vm
                            ).FirstOrDefault();
                if (vendorMaster != null)
                {
                    response.Data = vendorMaster;
                    response.Message = "Login Successfully.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorRepo Login - {ex}");
            }
            return response;
        }

        public ApiResponseModel AddVendorItem()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                VendorItemDetailsViewModel vendorItemDetailsViewModel = new VendorItemDetailsViewModel
                {
                    ListOfItems = (from ic in db.ItemCode
                                   where ic.Status != (int)StatusEnum.Deleted && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                   select new SelectListItem()
                                   {
                                       Text = ic.ItemDescription,
                                       Value = ic.ItemCodeId.ToString(),
                                   }).ToList()
                };
                response.Data = vendorItemDetailsViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo AddVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error occurred getting Add Vendor";
            }
            return response;
        }

        public ApiResponseModel GetVendorItemDetail(Guid itemCodeID, long VendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> commonStartEndList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="1", Value = "1" },
                    new SelectListItem{ Text="2", Value = "2" },
                    new SelectListItem{ Text="3", Value = "3" },
                    new SelectListItem{ Text="4", Value = "4" },
                    new SelectListItem{ Text="5", Value = "5" },
                    new SelectListItem{ Text="6", Value = "6" },
                    new SelectListItem{ Text="7", Value = "7" },
                    new SelectListItem{ Text="8", Value = "8" },
                };
                VendorMaster vendor = db.VendorMaster.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.Status != (int)StatusEnum.Deleted && p.Id == VendorId);
                ManageVendorItemAndPriceCostInfo manageVendorItemAndPriceCostInfo = new ManageVendorItemAndPriceCostInfo
                {
                    VendorItemDetailsViewModel = (from ic in db.ItemCode
                                                  join c in db.ItemClass on ic.ItemClassId equals c.ItemClassId into aa
                                                  from cls in aa.DefaultIfEmpty()
                                                  where ic.Status != (int)StatusEnum.Deleted && ic.ItemCodeId == itemCodeID
                                                  orderby ic.ItemDescription ascending
                                                  select new VendorItemDetailsViewModel()
                                                  {
                                                      ItemCodeId = ic.ItemCodeId,
                                                      ItemDescription = ic.ItemDescription,
                                                      ItemClassName = cls.ItemClassName,
                                                      ApprovedStatus = ic.ApprovedStatus,
                                                  }).FirstOrDefault(),
                    ItemPriceCostInfoViewModel = (from pci in db.ItemPriceCostInfo
                                                  join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId into aa
                                                  from itm in aa.DefaultIfEmpty()
                                                  where pci.ItemCodeId == itemCodeID && pci.VendorId == VendorId &&
                                                  pci.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                                                  select new ItemPriceCostInfoViewModel
                                                  {
                                                      PriceCostInfoId = pci.PriceCostInfoId,
                                                      ItemCodeId = pci.ItemCodeId,
                                                      ItemDescription = itm.ItemDescription,
                                                      VendorId = vendor.Id,
                                                      VendorName = vendor.VendorName,
                                                  }).FirstOrDefault()
                };
                if (manageVendorItemAndPriceCostInfo.ItemPriceCostInfoViewModel == null)
                {
                    manageVendorItemAndPriceCostInfo.ItemPriceCostInfoViewModel = (from ic in db.ItemCode
                                                                                   where ic.ItemCodeId == itemCodeID
                                                                                   select new ItemPriceCostInfoViewModel
                                                                                   {
                                                                                       ItemCodeId = ic.ItemCodeId,
                                                                                       ItemDescription = ic.ItemDescription,
                                                                                       VendorId = vendor.Id,
                                                                                       VendorName = vendor.VendorName,
                                                                                       ApprovedStatus = 0,
                                                                                   }).FirstOrDefault();
                }
                response.Data = manageVendorItemAndPriceCostInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorItemDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error occurred getting GetVendorItemDetail";
            }
            return response;
        }

        public ApiResponseModel ChangePassword(ChangePasswordViewModel request, long currentVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                VendorMaster userCheckValidPassword = db.VendorMaster.FirstOrDefault(p => p.Id == currentVendorId && p.Password == CommonMethods.Encrypt(request.OldPassword));
                if (userCheckValidPassword == null)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Old Password entered is incorrect.Please enter valid Old Password.";
                    return response;
                }
                VendorMaster vendorMaster = db.VendorMaster.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        && p.Id == currentVendorId);
                if (vendorMaster != null)
                {
                    vendorMaster.Password = CommonMethods.Encrypt(request.NewPassword);
                    db.Entry(vendorMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Data = vendorMaster.Id;
                    response.Message = $"Change Password Successfully.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo ChangePassWord - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error occurred during Changing Password.";
            }
            return response;
        }

        public bool IsVendorEmailValid(string email)
        {
            try
            {
                bool IsVendorEmailExist = false;
                IsVendorEmailExist = db.VendorMaster.Any(p => p.Status != (int)StatusEnum.Deleted && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                        p.Email == email);
                return IsVendorEmailExist;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo IsVendorEmailValid - {ex}");
                return false;
            }
        }

        public ApiResponseModel ResetPassword(string email, string password)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Invalid Request.";
                    return response;
                }
                VendorMaster vendorMaster = db.VendorMaster.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted &&
                                    p.Email == email);
                if (vendorMaster != null)
                {
                    vendorMaster.Password = CommonMethods.Encrypt(password);
                    db.Entry(vendorMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Code = (int)HttpStatusCode.OK;
                    response.Message = "Password updated Successfully.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "Vendor not found.";
                    response.Data = null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo ResetPassword - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Password change failed.";
            }
            return response;
        }

        public ApiResponseModel GetVendorDashboardData(long currentVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                VendorDashboardViewModel vendorDashboardViewModel = new VendorDashboardViewModel();
                db.LoadStoredProc("dbo.SP_VendorDashboardData")
                  .WithSqlParam("VendorId", currentVendorId)
                  .ExecuteStoredProc((handler) =>
                  {
                      vendorDashboardViewModel = handler.ReadToList<VendorDashboardViewModel>().FirstOrDefault();
                  });
                response.Data = vendorDashboardViewModel;
                response.Message = "GetVendorDashboardData Success.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorDashboardData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Vednor Dashboard data loading failed.";
            }
            return response;
        }

        public ApiResponseModel GetVendorContactsdetails(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<VendorContactsExportViewModel> vendorContactsViewModel = (from p in db.VendorContacts
                                                                               join vm in db.VendorMaster on p.VendorId equals vm.Id
                                                                               join st in db.StateMaster on p.StateId equals st.StateId into aa
                                                                               from st in aa.DefaultIfEmpty()
                                                                               join ct in db.CityMaster on p.CityId equals ct.CityId into bb
                                                                               from ct in bb.DefaultIfEmpty()
                                                                               where p.VendorId == Id
                                                                               select new VendorContactsExportViewModel
                                                                               {
                                                                                   Name = vm.VendorName,
                                                                                   CompanyName = vm.CompanyName,
                                                                                   JobTitle = p.JobTitle,
                                                                                   City = ct.CityName,
                                                                                   State = st.StateName,
                                                                                   Email = p.Email,
                                                                                   Phone = p.Phone,
                                                                                   IsContactPersonNotification = p.IsContactPersonNotification
                                                                               }).ToList();
                if (vendorContactsViewModel != null && vendorContactsViewModel.Count > 0)
                {
                    response.Data = vendorContactsViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorContactsdetails - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                throw;
            }
            return response;

        }


        public ItemUOMFromVendorViewModel AddItemPriceCostInfo(long? vendorId)
        {
            try
            {
                List<SelectListItem> approvedStatusList = new List<SelectListItem>
                {
                    new SelectListItem{ Text=ApprovedStatusEnum.Approved.ToString(), Value = ((int)ApprovedStatusEnum.Approved).ToString() },
                    new SelectListItem{ Text=ApprovedStatusEnum.Pending.ToString() , Value = ((int)ApprovedStatusEnum.Pending).ToString() },
                };
                ItemUOMFromVendorViewModel itemCodeViewModel = new ItemUOMFromVendorViewModel();
                itemCodeViewModel.ListOfStatus = approvedStatusList;
                itemCodeViewModel.ListOfItem = (from ic in db.ItemCode
                                                    //join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                    //where pci.VendorId == vendorId   
                                                where ic.Status == (int)StatusEnum.Active
                                                      && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      && (ic.Type.HasValue ? ic.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false) && ic.ParentItemCodeId == null
                                                orderby ic.ItemDescription ascending
                                                select new SelectListItem()
                                                {
                                                    Text = ic.ItemName,
                                                    Value = ic.ItemCodeId.ToString(),
                                                }).Distinct().ToList();
                if (vendorId.HasValue)
                {
                    itemCodeViewModel.ListOfUOMForCustomerAndVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                                       where uomcv.Status == (int)StatusEnum.Active
                                                                           && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                           && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                                           && (uomcv.VendorId == vendorId.Value || uomcv.VendorId == null)
                                                                       orderby uomcv.CreatedDate
                                                                       select new SelectListItem()
                                                                       {
                                                                           Text = uomcv.UnitOfMeasureName,
                                                                           Value = uomcv.Id.ToString(),
                                                                       }).ToList();


                }
                return itemCodeViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo AddItemPriceCostInfo - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveItemPriceCostInfo(ItemUOMFromVendorViewModel request, string currentUserName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == request.ItemCodeId);
                string itemCategory = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == itemCode.ItemCategoryId)?.ItemCategoryName;
                //TODO:ItemCategoryId Remove
                //string itemClass = db.ItemClass.FirstOrDefault(p => p.ItemCategoryId == itemCode.ItemCategoryId)?.ItemClassName;
                string unitOfMeasureName = db.UOMforCustomerAndVendor.FirstOrDefault(p => p.Id == request.UOMforCustomerAndVendorId)?.UnitOfMeasureName;
                if (request.VendorId != 0)
                {
                    bool IsDuplicate = false;
                    if (request.PriceCostInfoId > 0)
                        IsDuplicate = db.ItemPriceCostInfo.Any(p => p.ItemCodeId == request.ItemCodeId && p.VendorId == request.VendorId && p.UOMforCustomerAndVendorId == request.UOMforCustomerAndVendorId && p.PriceCostInfoId != request.PriceCostInfoId);
                    else
                        IsDuplicate = db.ItemPriceCostInfo.Any(p => p.ItemCodeId == request.ItemCodeId && p.VendorId == request.VendorId && p.UOMforCustomerAndVendorId == request.UOMforCustomerAndVendorId);
                    if (IsDuplicate)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Item Price Cost {CommonString.AlreadyExist}";
                        return response;
                    }

                    ItemPriceCostInfo itemPriceCostInfo;
                    if (request.PriceCostInfoId > 0)//Update
                    {
                        itemPriceCostInfo = db.ItemPriceCostInfo.FirstOrDefault(p => p.PriceCostInfoId == request.PriceCostInfoId);
                        itemPriceCostInfo.UpdatedDate = DateTime.Now;
                        itemPriceCostInfo.AddEditAction = 2;
                        db.Entry(itemPriceCostInfo).State = EntityState.Modified;
                    }
                    else //Insert
                    {
                        itemPriceCostInfo = new ItemPriceCostInfo
                        {
                            CreatedDate = DateTime.Now,
                            AddEditAction = 1,
                            ApprovedBy = currentUserName,
                        };
                        db.ItemPriceCostInfo.Add(itemPriceCostInfo);
                    }
                    itemPriceCostInfo.ItemCodeId = request.ItemCodeId.Value;
                    itemPriceCostInfo.VendorId = request.VendorId;
                    itemPriceCostInfo.Price = request.Price;
                    itemPriceCostInfo.UOMforCustomerAndVendorId = request.UOMforCustomerAndVendorId;
                    itemPriceCostInfo.ApprovedStatus = request.ApprovedStatus;
                    db.SaveChanges();
                    response.Message = $"Price Cost Info {CommonString.SaveMsg}";
                    NewVendorItemDetailsViewModel newVendorItemDetailsViewModel = new NewVendorItemDetailsViewModel
                    {
                        PriceCostInfoId = itemPriceCostInfo.PriceCostInfoId,
                        ItemCodeId = itemPriceCostInfo.ItemCodeId,
                        ItemCodeName = itemCode.ItemCodeName,
                        ItemCategoryName = itemCategory,
                        //ItemClassName = itemClass,
                        ItemDescription = itemCode.ItemDescription,
                        UnitOfMeasureName = unitOfMeasureName,
                        Price = itemPriceCostInfo.Price,
                        ApprovedStatus = itemPriceCostInfo.ApprovedStatus,
                        VendorId = itemPriceCostInfo.VendorId,
                        UOMId = itemPriceCostInfo.UOMforCustomerAndVendorId
                    };
                    response.Data = newVendorItemDetailsViewModel;
                    return response;
                }
                NewVendorItemDetailsViewModel vendorUOMDetail = new NewVendorItemDetailsViewModel
                {
                    PriceCostInfoId = request.PriceCostInfoId,
                    ItemCodeId = request.ItemCodeId,
                    ItemCodeName = itemCode.ItemCodeName,
                    ItemCategoryName = itemCategory,
                    //ItemClassName = itemClass,
                    ItemDescription = itemCode.ItemDescription,
                    UnitOfMeasureName = unitOfMeasureName,
                    Price = request.Price,
                    ApprovedStatus = request.ApprovedStatus,
                    VendorId = request.VendorId,
                    UOMId = request.UOMforCustomerAndVendorId
                };
                response.Data = vendorUOMDetail;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo SaveItemPriceCostInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public VendorItemTaxDetailsViewModel AddItemTaxRateDetail(long? vendorId)
        {
            try
            {
                VendorItemTaxDetailsViewModel itemTaxRatesDetailViewModel = new VendorItemTaxDetailsViewModel
                {
                    ListOfItem = (from ic in db.ItemCode
                                      //join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                      //where pci.VendorId == vendorId   
                                  where ic.Status == (int)StatusEnum.Active
                                        && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                        && (ic.Type.HasValue ? ic.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false) && ic.ParentItemCodeId == null
                                  orderby ic.ItemDescription ascending
                                  select new SelectListItem()
                                  {
                                      Text = ic.ItemName,
                                      Value = ic.ItemCodeId.ToString(),
                                  }).Distinct().ToList(),
                    ListOfTax = (from p in db.TaxMaster
                                 where p.Status == (int)StatusEnum.Active
                                 orderby p.TaxName
                                 select new SelectListItem()
                                 {
                                     Text = p.TaxName,
                                     Value = p.TaxId.ToString(),
                                 }).ToList()
                };
                return itemTaxRatesDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo AddItemTaxRateDetail - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveItemTaxRateDetail(VendorItemTaxDetailsViewModel request, string currentUserName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == request.ItemCodeId);
                TaxMaster taxMaster = db.TaxMaster.FirstOrDefault(p => p.TaxId == request.TaxId);
                VendorMaster VendorMaster = db.VendorMaster.FirstOrDefault(p => p.Id == request.VendorId);
                if (request.VendorId != 0)
                {
                    bool IsDuplicate = false;
                    if (request.Id != Guid.Empty)
                        IsDuplicate = db.ItemTaxRatesDetail.Any(p => p.ItemCodeId == request.ItemCodeId && p.VendorId == request.VendorId && p.TaxId == request.TaxId && p.Id != request.Id);
                    else
                        IsDuplicate = db.ItemTaxRatesDetail.Any(p => p.ItemCodeId == request.ItemCodeId && p.VendorId == request.VendorId && p.TaxId == request.TaxId);
                    if (IsDuplicate)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Item Price Cost {CommonString.AlreadyExist}";
                        return response;
                    }

                    ItemTaxRatesDetail itemTaxRatesDetail;
                    if (request.Id != Guid.Empty)//Update
                    {
                        itemTaxRatesDetail = db.ItemTaxRatesDetail.FirstOrDefault(p => p.Id == request.Id);
                        itemTaxRatesDetail.UpdatedDate = DateTime.Now;
                        itemTaxRatesDetail.AddEditAction = 2;
                        db.Entry(itemTaxRatesDetail).State = EntityState.Modified;
                    }
                    else //Insert
                    {
                        itemTaxRatesDetail = new ItemTaxRatesDetail
                        {
                            CreatedDate = DateTime.Now,
                            AddEditAction = 1,
                            ApprovedStatus = (int)ApprovedStatusEnum.Approved,

                            ApprovedBy = currentUserName,
                        };
                        db.ItemTaxRatesDetail.Add(itemTaxRatesDetail);
                    }
                    itemTaxRatesDetail.ItemCodeId = request.ItemCodeId;
                    itemTaxRatesDetail.VendorId = request.VendorId;
                    itemTaxRatesDetail.TaxId = request.TaxId;
                    itemTaxRatesDetail.TaxRatePercentage = request.TaxPercentage;
                    db.SaveChanges();
                    response.Message = $"Item Tax {CommonString.SaveMsg}";
                    VendorItemTaxDetailsViewModel newVendorItemTaxDetailsViewModel = new VendorItemTaxDetailsViewModel
                    {
                        Id = itemTaxRatesDetail.Id,
                        ItemCodeId = request.ItemCodeId,
                        ItemName = itemCode.ItemDescription,
                        TaxId = request.TaxId,
                        TaxName = taxMaster.TaxName,
                        VendorId = request.VendorId,
                        TaxPercentage = request.TaxPercentage,
                    };
                    response.Data = newVendorItemTaxDetailsViewModel;
                    return response;
                }
                VendorItemTaxDetailsViewModel vendorItemTaxDetail = new VendorItemTaxDetailsViewModel
                {
                    Id = request.Id,
                    ItemCodeId = request.ItemCodeId,
                    ItemName = itemCode.ItemDescription,
                    TaxId = request.TaxId,
                    TaxName = taxMaster.TaxName,
                    VendorId = request.VendorId,
                    TaxPercentage = request.TaxPercentage,
                };
                response.Data = vendorItemTaxDetail;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo SaveItemTaxRateDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetVendorItemUOMs(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                NewVendorItemDetailsViewModelData newVendorItemDetailsViewModelData = new NewVendorItemDetailsViewModelData();
                List<NewVendorItemDetailsViewModel> model = new List<NewVendorItemDetailsViewModel>();
                IQueryable<NewVendorItemDetailsViewModel> newVendorItemDetailsViewModels = (from ic in db.ItemCode
                                                                                            join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                                            where pci.VendorId == searchRequest.VendorId
                                                                                            join d in db.ItemCategory on ic.ItemCategoryId equals d.ItemCategoryId into dd
                                                                                            from cat in dd.DefaultIfEmpty()
                                                                                            join c in db.ItemClass on ic.ItemClassId equals c.ItemClassId into aa
                                                                                            from cls in aa.DefaultIfEmpty()
                                                                                            join UOMCV in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals UOMCV.Id
                                                                                            where ic.Status != (int)StatusEnum.Deleted
                                                                                            orderby pci.CreatedDate descending
                                                                                            select new NewVendorItemDetailsViewModel()
                                                                                            {
                                                                                                //UniqueId = Guid.NewGuid(),
                                                                                                PriceCostInfoId = pci.PriceCostInfoId,
                                                                                                ItemCodeId = ic.ItemCodeId,
                                                                                                ItemCodeName = ic.ItemCodeName,
                                                                                                ItemDescription = ic.ItemDescription,
                                                                                                ItemCategoryName = cat.ItemCategoryName,
                                                                                                ItemClassName = cls.ItemClassName,
                                                                                                ApprovedStatus = pci.ApprovedStatus,
                                                                                                Price = pci.Price,
                                                                                                UnitOfMeasureName = UOMCV.UnitOfMeasureName,
                                                                                                VendorId = pci.VendorId,
                                                                                                UOMId = pci.UOMforCustomerAndVendorId,
                                                                                                ApprovedBy = pci.ApprovedBy,
                                                                                                RejectReason = pci.RejectReason
                                                                                            });
                //remove Distict 
                if (!string.IsNullOrEmpty(searchRequest.searchText) || searchRequest.ItemClassId != 0)
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    newVendorItemDetailsViewModels = newVendorItemDetailsViewModels.Where(e =>
                                                    e.ItemCodeName.ToLower().Contains(searchTextLower) ||
                                                    e.ItemDescription.ToLower().Contains(searchTextLower) ||
                                                    e.ItemCategoryName.ToLower().Contains(searchTextLower) ||
                                                    e.ItemClassName.ToLower().Contains(searchTextLower) ||
                                                    e.UnitOfMeasureName.ToLower().Contains(searchTextLower) ||
                                                    e.Price.ToString().Contains(searchTextLower)
                                                    );
                }
                newVendorItemDetailsViewModels = newVendorItemDetailsViewModels.ApplyFiltering(searchRequest.request.Filters);
                newVendorItemDetailsViewModelData.Total = newVendorItemDetailsViewModels.Count();
                newVendorItemDetailsViewModels = newVendorItemDetailsViewModels.ApplySorting(searchRequest.request.Sorts);
                newVendorItemDetailsViewModels = newVendorItemDetailsViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                newVendorItemDetailsViewModelData.Data = newVendorItemDetailsViewModels.ToList();
                response.Data = newVendorItemDetailsViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorItemUOMs - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetVendorBasicInfo(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                BasicVendorInfoViewModel basicVendorInfoViewModel = (from vm in db.VendorMaster
                                                                     where vm.Id == vendorId
                                                                     select new BasicVendorInfoViewModel()
                                                                     {
                                                                         Id = vendorId,
                                                                         VendorName = vm.VendorName
                                                                     }).FirstOrDefault();
                response.Data = basicVendorInfoViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorBasicInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public ApiResponseModel GetVendorItemPriceCostInfo(long pricecostInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemUOMFromVendorViewModel itemUOMFromVendorViewModel = (from pci in db.ItemPriceCostInfo
                                                                         join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId
                                                                         where ic.Status != (int)StatusEnum.Deleted
                                                                         where pci.PriceCostInfoId == pricecostInfoId
                                                                         select new ItemUOMFromVendorViewModel()
                                                                         {
                                                                             PriceCostInfoId = pci.PriceCostInfoId,
                                                                             ItemCodeId = pci.ItemCodeId,
                                                                             AddEditAction = pci.AddEditAction,
                                                                             VendorId = pci.VendorId,
                                                                             ItemDescription = ic.ItemDescription,
                                                                             ApprovedStatus = pci.ApprovedStatus,
                                                                             Price = pci.Price,
                                                                             UOMforCustomerAndVendorId = pci.UOMforCustomerAndVendorId,
                                                                             ApprovedBy = pci.ApprovedBy
                                                                         }).FirstOrDefault();
                if (itemUOMFromVendorViewModel != null)
                {
                    List<SelectListItem> approvedStatusList = new List<SelectListItem>
                    {
                        new SelectListItem{ Text=ApprovedStatusEnum.Approved.ToString(), Value = ((int)ApprovedStatusEnum.Approved).ToString() },
                        new SelectListItem{ Text=ApprovedStatusEnum.Pending.ToString() , Value = ((int)ApprovedStatusEnum.Pending).ToString() },
                    };
                    itemUOMFromVendorViewModel.ListOfItem = (from ic in db.ItemCode
                                                                 //join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                 //where pci.VendorId == vendorId   
                                                             where ic.Status == (int)StatusEnum.Active
                                                                   && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                   && (ic.Type.HasValue ? ic.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false)
                                                             orderby ic.ItemDescription ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = ic.ItemDescription,
                                                                 Value = ic.ItemCodeId.ToString(),
                                                             }).Distinct().ToList();
                    itemUOMFromVendorViewModel.ListOfUOMForCustomerAndVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                                                where uomcv.Status == (int)StatusEnum.Active
                                                                                    && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                    && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                                                    && (uomcv.VendorId == itemUOMFromVendorViewModel.VendorId || uomcv.VendorId == null)
                                                                                orderby uomcv.CreatedDate
                                                                                select new SelectListItem()
                                                                                {
                                                                                    Text = uomcv.UnitOfMeasureName,
                                                                                    Value = uomcv.Id.ToString(),
                                                                                }).ToList();
                    itemUOMFromVendorViewModel.ListOfStatus = approvedStatusList;
                    response.Data = itemUOMFromVendorViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorBasicInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public ApiResponseModel GetVendorFinancialSetting(Guid paymentCycleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<VendorFinancialSettingViewModel> vendorFinancialSettingViewModel = (from vfc in db.VendorFinancialSetting
                                                                                         where vfc.PaymentCycleId == paymentCycleId
                                                                                         //orderby vfc.UOMType ascending
                                                                                         select new VendorFinancialSettingViewModel()
                                                                                         {
                                                                                             Id = vfc.Id,
                                                                                             NoOfUOM = vfc.NoOfUOM,
                                                                                             PaymentCycleId = vfc.PaymentCycleId.ToString(),
                                                                                             UnitOfMeasureId = vfc.UnitOfMeasureId,
                                                                                             UniqueId = Guid.NewGuid()
                                                                                         }).ToList();
                if (vendorFinancialSettingViewModel != null && vendorFinancialSettingViewModel.Count > 0)
                {
                    PaymentCycle paymentCycle = db.PaymentCycle.FirstOrDefault(p => p.PaymentCycleId == paymentCycleId && p.Status == (int)StatusEnum.Active);
                    vendorFinancialSettingViewModel.ForEach(p => p.ListOfUOM = (from uomcv in db.UOMforCustomerAndVendor
                                                                                join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                                                                from uomt in bb.DefaultIfEmpty()
                                                                                where uomcv.Status == (int)StatusEnum.Active
                                                                               && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                               && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                                               && (uomcv.VendorId == paymentCycle.VendorId || uomcv.VendorId == null && uomcv.CustomerId == null)
                                                                                orderby uomcv.CreatedDate
                                                                                select new SelectCustomeListItem()
                                                                                {
                                                                                    Text = uomcv.UnitOfMeasureName,
                                                                                    Value = uomcv.Id.ToString(),
                                                                                    UOMType = uomt.MeasureTypeName
                                                                                }).ToList()
                    );
                    response.Data = vendorFinancialSettingViewModel;
                }
                else
                {
                    response.Data = paymentCycleId;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorFinancialSetting - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetVendorPOInvoices(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                VendorPOInvoicesViewModelListData vendorPOInvoicesViewModelListData = new VendorPOInvoicesViewModelListData();
                SaveDoc doc = new SaveDoc();
                IQueryable<VendorPOInvoicesViewModelList> vendorPOInvoicesViewModelList = (from poi in db.PurchaseOrderInvoices
                                                                                           join por in db.PurchaseOrderReceiveItems on poi.ReceiptId equals por.Id into aa
                                                                                           from por in aa.DefaultIfEmpty()
                                                                                           join pip in db.POInvoicePaymentInfo on poi.InvoiceId equals pip.InvoiceDetailId into bb
                                                                                           from pip in bb.DefaultIfEmpty()
                                                                                           join pm in db.EquipmentPaymentMethod on pip.PaymentMethodId equals pm.EquipmentPaymentId into cc
                                                                                           from pm in cc.DefaultIfEmpty()
                                                                                           where poi.VendorId == searchRequest.VendorId
                                                                                           orderby poi.InvoiceDate descending
                                                                                           select new VendorPOInvoicesViewModelList()
                                                                                           {
                                                                                               PurchaseOrderId = poi.PurchaseOrderId.Value,
                                                                                               InvoiceId = poi.InvoiceId,
                                                                                               PurchaseOrderNo = poi.PurchaseOrderNo,
                                                                                               InvoiceNo = poi.InvoiceNo,
                                                                                               InvoiceDate = poi.InvoiceDate,
                                                                                               DueDate = poi.DueDate,
                                                                                               InvoiceAmount = poi.GrandTotal,
                                                                                               InvoiceApprovedBy = poi.ApprovedBy,
                                                                                               InvoiceApprovedStatus = poi.ApprovedStatus,
                                                                                               InvoiceRejectReason = poi.RejectReason,
                                                                                               InvoiceFullPath = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(poi.FileName, ImageTypeEnum.VendorPOInvoice),
                                                                                               ReceiptDate = por.Id != null ? por.ReceiveDate : (DateTime?)null,
                                                                                               ClearDate = pip.PaymentInfoId != null ? pip.PaymentDate : (DateTime?)null,
                                                                                               ReceiptId = por.Id,
                                                                                               PaymentId = pip.PaymentInfoId,
                                                                                               PaymentMethod = pip.PaymentMethodId != null ? pm.PaymentMethodName : string.Empty,
                                                                                               VendorId = searchRequest.VendorId
                                                                                           });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    vendorPOInvoicesViewModelList = vendorPOInvoicesViewModelList.Where(e => e.PurchaseOrderNo.ToLower().Contains(searchTextLower) ||
                         e.InvoiceNo.ToLower().Contains(searchTextLower) ||
                         e.InvoiceAmount.ToString().Contains(searchTextLower) ||
                        (e.PaymentMethod != null && e.PaymentMethod.ToLower().Contains(searchTextLower)));
                }
                vendorPOInvoicesViewModelList = vendorPOInvoicesViewModelList.ApplyFiltering(searchRequest.request.Filters);
                vendorPOInvoicesViewModelListData.Total = vendorPOInvoicesViewModelList.Count();
                vendorPOInvoicesViewModelList = vendorPOInvoicesViewModelList.ApplySorting(searchRequest.request.Sorts);
                vendorPOInvoicesViewModelList = vendorPOInvoicesViewModelList.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                vendorPOInvoicesViewModelListData.Data = vendorPOInvoicesViewModelList.ToList();
                response.Data = vendorPOInvoicesViewModelListData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorPOInvoices - {ex}");
                return null;
            }
        }

        public List<SelectCustomeListItem> AddUOMSetting(long? vendorId)
        {
            try
            {
                List<SelectCustomeListItem> UOMForAllVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                               join b in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals b.MeasureTypeId into bb
                                                               from uomt in bb.DefaultIfEmpty()
                                                               where uomcv.Status == (int)StatusEnum.Active
                                                              && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                              && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                              && (uomcv.VendorId == (vendorId.HasValue ? vendorId.Value : 0) || uomcv.VendorId == null && uomcv.CustomerId == null)
                                                               orderby uomcv.CreatedDate
                                                               select new SelectCustomeListItem()
                                                               {
                                                                   Text = uomcv.UnitOfMeasureName,
                                                                   Value = uomcv.Id.ToString(),
                                                                   UOMType = uomt.MeasureTypeName
                                                               }).ToList();
                return UOMForAllVendor;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo AddUOMSetting - {ex}");
                return null;
            }
        }

        public ApiResponseModel DeleteVendorTaxRate(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemTaxRatesDetail itemTaxRatesDetail = db.ItemTaxRatesDetail.FirstOrDefault(p => p.Id == Id);
                if (itemTaxRatesDetail != null)
                {
                    db.ItemTaxRatesDetail.Remove(itemTaxRatesDetail);
                    db.SaveChanges();
                    response.Message = $"Tax Detail {CommonString.DeleteMsg}";
                    response.Data = itemTaxRatesDetail.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo DeleteVendorTaxRate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Tax Detail {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        #region Admin Panel Side Vendor Grid Dropdown Filter 
        public ApiResponseModel GetAllCity()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.VendorMaster
                                    join c in db.CityMaster on u.PhysicalAddressCityId equals c.CityId
                                    where u.Status != (int)StatusEnum.Deleted
                                    select new SelectListItem()
                                    {
                                        Text = c.CityName,
                                        Value = u.PhysicalAddressCityId.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "CityList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetAllCity - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CityList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllState()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.VendorMaster
                                    join s in db.StateMaster on u.PhysicalAddressStateId equals s.StateId
                                    where u.Status != (int)StatusEnum.Deleted
                                    select new SelectListItem()
                                    {
                                        Text = s.StateName,
                                        Value = u.PhysicalAddressStateId.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "StateList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetAllState - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"StateList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllVendorNameList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.VendorMaster
                                    where u.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = u.VendorName,
                                        Value = u.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "VendorNameList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetAllVendorNameList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"VendorNameList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllVendorIDList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.VendorMaster
                                    where u.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = u.VendorID,
                                        Value = u.Id.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "VendorIDList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetAllVendorIDList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"VendorIDList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllVendorClassTypeList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.ItemClass
                                    where u.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = u.ItemClassName,
                                        Value = u.ItemClassId.ToString(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "VendorClassTypeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetAllVendorClassTypeList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"VendorClassTypeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllPaymentCycle()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from vm in db.VendorMaster
                                    join p in db.PaymentCycle on vm.PaymentCycleId equals p.PaymentCycleId into bb
                                    from pc in bb.DefaultIfEmpty()
                                    where vm.Status != (int)StatusEnum.Deleted
                                    orderby vm.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = pc.PaymentCycleName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "PaymentCycleList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetAllPaymentCycle - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PaymentCycleList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllJTOrderBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from vm in db.VendorMaster
                                    join u in db.Users on vm.UpdatedBy equals u.ID into aa
                                    from usr in aa.DefaultIfEmpty()
                                    where vm.Status != (int)StatusEnum.Deleted
                                    orderby vm.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = usr.FirstName + ' ' + usr.LastName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "GetAllJTOrderBy Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetAllJTOrderBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetAllJTOrderBy failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetTerms()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from vm in db.VendorMaster
                                    where vm.Status != (int)StatusEnum.Deleted
                                    orderby vm.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = vm.PaymentTermNote,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();

                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "GetTerms Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetTerms - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetTerms failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        #endregion

        #region Admin Panel Side Vendor Item Uom Grid Filter

        public ApiResponseModel GetVendorItemsItemCodeFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ic in db.ItemCode
                                    join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                    where pci.VendorId == vendorId && ic.Status != (int)StatusEnum.Deleted
                                    orderby pci.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = ic.ItemCodeName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "GetVendorItemsItemCodeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorItemsItemCodeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetVendorItemsItemCodeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetVendorItemsItemDescriptionFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ic in db.ItemCode
                                    join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                    where pci.VendorId == vendorId && ic.Status != (int)StatusEnum.Deleted
                                    orderby pci.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = ic.ItemDescription
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "GetVendorItemsItemDescriptionFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorItemsItemDescriptionFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetVendorItemsItemDescriptionFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetVendorItemsItemCategoryFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ic in db.ItemCode
                                    join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                    join cat in db.ItemCategory on ic.ItemCategoryId equals cat.ItemCategoryId
                                    where pci.VendorId == vendorId && ic.Status != (int)StatusEnum.Deleted
                                    orderby pci.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = cat.ItemCategoryName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "GetVendorItemsItemCategoryFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorItemsItemCategoryFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetVendorItemsItemCategoryFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetVendorItemsItemClassFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ic in db.ItemCode
                                    join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                    join cls in db.ItemClass on ic.ItemClassId equals cls.ItemClassId
                                    where pci.VendorId == vendorId && ic.Status != (int)StatusEnum.Deleted
                                    orderby pci.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = cls.ItemClassName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "GetVendorItemsItemClassFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorItemsItemClassFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetVendorItemsItemClassFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetVendorItemsUOMFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ic in db.ItemCode
                                    join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                    join UOMCV in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals UOMCV.Id
                                    where pci.VendorId == vendorId && ic.Status != (int)StatusEnum.Deleted
                                    orderby pci.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = UOMCV.UnitOfMeasureName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "GetVendorItemsUOMFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorItemsUOMFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetVendorItemsUOMFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        #endregion

        #region Admin Panel Side Vendor Bills Grid 

        public ApiResponseModel GetVendorBillsPONumberFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from poi in db.PurchaseOrderInvoices
                                    where poi.VendorId == vendorId
                                    orderby poi.InvoiceDate descending
                                    select new SelectListItem()
                                    {
                                        Text = poi.PurchaseOrderNo
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "GetVendorBillsPONumberFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorBillsPONumberFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetVendorBillsPONumberFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetVendorBillsBillNoFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from poi in db.PurchaseOrderInvoices
                                    where poi.VendorId == vendorId
                                    orderby poi.InvoiceDate descending
                                    select new SelectListItem()
                                    {
                                        Text = poi.InvoiceNo.ToString()
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "GetVendorBillsBillNoFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorBillsBillNoFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetVendorBillsBillNoFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetVendorBillsPaymentMethodFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from poi in db.PurchaseOrderInvoices
                                    join pip in db.POInvoicePaymentInfo on poi.InvoiceId equals pip.InvoiceDetailId into bb
                                    from pip in bb.DefaultIfEmpty()
                                    join pm in db.EquipmentPaymentMethod on pip.PaymentMethodId equals pm.EquipmentPaymentId into cc
                                    from pm in cc.DefaultIfEmpty()
                                    where poi.VendorId == vendorId
                                    orderby poi.InvoiceDate descending
                                    select new SelectListItem()
                                    {
                                        Text = pm.PaymentMethodName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "GetVendorBillsBillDateFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorBillsBillDateFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetVendorBillsBillDateFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        #endregion

        public ApiResponseModel ImportExcelSave(List<VendorListViewModel> request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var dataSet = new DataSet();

                DataTable VModelListdt = _CommonRepo.ToDataTable(request.Select(p => new
                {
                    p.VendorId,
                    p.VendorName,
                    p.CompanyName,
                    p.ContactName,
                    p.ContactEmail,
                    p.ContactWeb,
                    p.ContactPhone1,
                    p.ContactPhone2,
                    p.Fax,
                    p.AccountRef,
                    p.BillingAddress,
                    p.BillingState,
                    p.BillingCounty,
                    p.BillingCity,
                    p.BillingZipcode,
                    p.PhysicalAddress,
                    p.PhysicalAddressState,
                    p.PhysicalCounty,
                    p.PhysicalAddressCity,
                    p.PhysicalZipcode,
                    p.PaymentTerm,
                    p.PaymentTermNote,
                    p.PaymentMethod,
                    p.VendorTypeClass
                }).ToList());

                // Increase the command timeout (e.g., 2 minutes = 120 seconds)
                short commandTimeout = 120; // Timeout in seconds

                List<VendorListViewModel> model = new List<VendorListViewModel>();
                db.LoadStoredProc("dbo.SP_ImportVendor", true, commandTimeout)
                    .WithSqlParam("@CreatedBy", adminUserId)
                    .WithSqlParam("@VendorListData", VModelListdt)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<VendorListViewModel>().ToList();
                   });
                if (model.Count() > 0)
                {
                    var ids = model.Where(s => string.IsNullOrEmpty(s.RejectReason)).Select(s => s.Id).ToList();
                    var list = db.VendorMaster.Where(s => ids.Contains(s.Id)).ToList();

                    bool IsSyncWithQuickbook = false;
                    string SyncVendor = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbVendor")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncVendor) ?
                                            bool.Parse(SyncVendor) : false;


                    bool IsSyncWithBill = false;
                    string SyncVendorBill = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToVendors")?.Value;
                    IsSyncWithBill = !string.IsNullOrEmpty(SyncVendorBill) ?
                                            bool.Parse(SyncVendorBill) : false;

                    foreach (var vendor in list)
                    {
                        if (IsSyncWithQuickbook)
                        {
                            _quickbookRepository.SyncVendorWithQuickBooks(vendor);
                        }

                        if (IsSyncWithBill)
                        {
                            var vendorsBillCom = _billDotComRepository.VendorsSaveBillCom(vendor).GetAwaiter().GetResult();
                            if (!string.IsNullOrEmpty(vendorsBillCom?.response_data?.id))
                            {
                                vendor.BillcomVendorId = vendorsBillCom?.response_data?.id;
                                db.SaveChangesAsync();
                            }
                        }
                    }
                }
                response.Data = model.Where(s => !string.IsNullOrEmpty(s.RejectReason));
                response.Message = $"Vendors {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo ImportExcelSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"VendorRepo Import Excel {CommonString.SaveFailedMsg}";
            }
            return response;
        }
    }
}
