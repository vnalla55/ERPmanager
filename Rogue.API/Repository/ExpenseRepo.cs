using Hangfire;
using Intuit.Ipp.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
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
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace Rogue.API.Repository
{
    public interface IExpenseRepo
    {
        /// <summary>
        /// Get all expense from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetExpenseList(SearchRequestModel searchRequest);

        /// <summary>
        /// Get expense by perticular expense id from database.
        /// </summary>
        /// <param name="expenseId">The Expense identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ExpenseViewModel GetExpense(Guid expenseId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ExpenseViewModel"/> object.
        /// </returns>
        ExpenseViewModel Add();
        ExpenseDetailViewModel AddItemDetail();

        /// <summary>
        /// Insert or update expense in database.
        /// </summary>
        /// <param name="request"><see cref="ExpenseViewModel"/>The Expense model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        string SaveExpense(ExpenseViewModel request, string changesMadeBy);

        /// <summary>
        /// Change expense status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Delete expense by perticular afe number id from database.
        /// </summary>
        /// <param name="expenseId">The Expense identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteExpense(Guid expenseId);
        ApiResponseModel AllDeleteExpense(List<Guid> expenseId);

        /// <summary>
        /// Delete expense by perticular afe number id from database.
        /// </summary>
        /// <param name="expenseReceiptId">The Expense identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteExpenseReceipt(Guid expenseReceiptId);

        /// <summary>
        /// Delete afenumber by perticular afe number id from database.
        /// </summary>
        /// <param name="request" <see cref="DeleteExpensies"/>>The Expenses identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteExpensies(DeleteExpensies request);

        /// <summary>
        /// This is use for grid column gl type dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GLTypeFilter();

        /// <summary>
        /// This is use for grid column employee name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeNameFilter();

        /// <summary>
        /// Retrieves the full paths of purchase order documents associated with a given expense.
        /// </summary>
        /// <param name="expenseId">The unique identifier of the expense for which to retrieve the document paths.</param>
        /// <returns>A list of strings representing the full paths of the purchase order documents, or <c>null</c> if an error occurs.</returns>
        /// <exception cref="Exception">Logs any exceptions that occur during the document retrieval process.</exception>
        List<string> DownloadExpenseDocument(Guid expenseId);

        ApiResponseModel GetGlCodes(string searchTerm, int page = 0, int pageSize = 25, Guid? crntGlCodeId = (Guid?)null);
    }

    public class ExpenseRepo : IExpenseRepo
    {
        private readonly ILogger<ExpenseRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        public IHostEnvironment _hostingEnvironment;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        public readonly ICommonRepo _commonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public ExpenseRepo(ILogger<ExpenseRepo> logger, RogueDbContext _db, IConfiguration configuration, IHostEnvironment hostingEnvironment, IWebHostEnvironment environment, IEmailHelper emailHelper, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, IQuickbookRepository quickbookRepository, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _commonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _quickbookRepository = quickbookRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetExpenseList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ExpenseViewModelData expenseViewModelData = new ExpenseViewModelData();
                IQueryable<ExpenseViewModel> expenseViewModel = (from e in db.Expense
                                                                     //join er in db.ExpenseReceipts on e.ExpenseId equals er.ExpenseId into aa
                                                                     //from doc in aa.DefaultIfEmpty()
                                                                 join et in db.ExpenseType on e.ExpenseTypeId equals et.ExpenseTypeId into bb
                                                                 from exptype in bb.DefaultIfEmpty()
                                                                 join usr in db.Users on e.CreatedBy equals usr.ID
                                                                 orderby e.ExpenseDate descending
                                                                 select new ExpenseViewModel()
                                                                 {
                                                                     ExpenseId = e.ExpenseId,
                                                                     ExpenseDate = e.ExpenseDate,
                                                                     ReferenceNo = e.ReferenceNo,
                                                                     ExpenseTypeId = e.ExpenseTypeId.Value,
                                                                     ExpenseTypeName = exptype.ExpenseTypeName,
                                                                     Reason = e.Reason,
                                                                     Amount = e.Amount,
                                                                     CreatedBy = e.CreatedBy,
                                                                     CreatedDate = e.CreatedDate,
                                                                     UpdatedBy = e.UpdatedBy,
                                                                     UpdatedDate = e.UpdatedDate,
                                                                     ApprovedStatus = e.ApprovedStatus,
                                                                     CreatedByName = usr.FirstName + ' ' + usr.LastName,
                                                                     ApprovedBy = e.ApprovedBy,
                                                                     RejectReason = e.RejectReason,
                                                                     FileNames = (from ua in db.ExpenseReceipts
                                                                                  where ua.ExpenseId == e.ExpenseId
                                                                                  select ua.FileName
                                                                                  ).ToList(),
                                                                 }).OrderByDescending(s=>s.ExpenseDate);

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    expenseViewModel = expenseViewModel.Where(e => e.ExpenseTypeName.ToLower().Contains(searchTextLower) || e.CreatedByName.ToLower().Contains(searchTextLower)
                                                                    || e.Reason != null && e.Reason.ToLower().Contains(searchTextLower) || e.Amount.ToString().Contains(searchTextLower)
                                                                                                                );
                }
                expenseViewModel = expenseViewModel.ApplyFiltering(searchRequest.request.Filters);
                expenseViewModelData.Total = expenseViewModel.Count();
                expenseViewModel = expenseViewModel.ApplySorting(searchRequest.request.Sorts);
                expenseViewModel = expenseViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                expenseViewModelData.Data = expenseViewModel.ToList();
                response.Data = expenseViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo GetExpenseList - {ex}");
                return null;
            }
        }

        public ExpenseViewModel GetExpense(Guid expenseId)
        {
            try
            {
                SaveDoc doc = new SaveDoc();
                ExpenseViewModel expenseViewModel = (from e in db.Expense
                                                     where e.ExpenseId == expenseId
                                                     select new ExpenseViewModel()
                                                     {
                                                         ExpenseId = e.ExpenseId,
                                                         ExpenseDate = e.ExpenseDate,
                                                         ExpenseTypeId = e.ExpenseTypeId.Value,
                                                         Reason = e.Reason,
                                                         Amount = e.Amount,
                                                         PaymentMethodId = e.PaymentMethodId,
                                                         PayeeId = e.PayeeId,
                                                         CreatedBy = e.CreatedBy,
                                                         CreatedDate = e.CreatedDate,
                                                         UpdatedBy = e.UpdatedBy,
                                                         UpdatedDate = e.UpdatedDate,
                                                         ApprovedStatus = e.ApprovedStatus,
                                                         ApprovedBy = e.ApprovedBy,
                                                         RejectReason = e.RejectReason,
                                                         ReferenceNo = e.ReferenceNo,
                                                         PaymentAccountId = e.PaymentAccountId,
                                                         DepartmentId = e.DepartmentId
                                                     }).FirstOrDefault();
                if (expenseViewModel != null)
                {
                    expenseViewModel.ListOfPaymentAccount = (from et in db.EquipmentGLCode
                                                             join at in db.AccountTypeMaster on et.AccountTypeId equals at.AccountTypeId
                                                             where et.Status == (int)StatusEnum.Active && (at.AccountTypeName.ToLower() == "bank" || at.AccountTypeName.ToLower() == "credit card")
                                                             orderby et.GLName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = et.GLName,
                                                                 Value = et.EquipmentGLCodeId.ToString(),
                                                             }).ToList();
                    //expenseViewModel.ListOfExpenseType = (from et in db.ExpenseType
                    //                                      where et.Status != (int)StatusEnum.Deleted
                    //                                      orderby et.ExpenseTypeName ascending
                    //                                      select new SelectListItem()
                    //                                      {
                    //                                          Text = et.ExpenseTypeName,
                    //                                          Value = et.ExpenseTypeId.ToString(),
                    //                                      }).ToList();
                    expenseViewModel.ExpenseReceiptsViewModels = (from er in db.ExpenseReceipts
                                                                  where er.ExpenseId == expenseViewModel.ExpenseId
                                                                  select new ExpenseReceiptsViewModel()
                                                                  {
                                                                      ExpenseReceiptId = er.ExpenseReceiptId,
                                                                      ExpenseId = er.ExpenseId,
                                                                      FileName = er.FileName,
                                                                      FullPath = doc.GetImageURL(er.FileName, ImageTypeEnum.ExpenseDocument)
                                                                  }).ToList();
                    expenseViewModel.ListOfPaymentMethod = (from ru in db.EquipmentPaymentMethod
                                                            join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                                            where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Expense Management"
                                                            orderby ru.PaymentMethodName ascending
                                                            select new SelectListItem()
                                                            {
                                                                Text = ru.PaymentMethodName,
                                                                Value = ru.EquipmentPaymentId.ToString(),
                                                            }).ToList();
                    expenseViewModel.ListOfPayee = (from et in db.Customer
                                                    where et.Status == (int)StatusEnum.Active
                                                    orderby et.CustomerName ascending
                                                    select new SelectListItem()
                                                    {
                                                        Text = et.CustomerName,
                                                        Value = et.CustomerId.ToString(),
                                                        Group = new SelectListGroup
                                                        {
                                                            Name = "Customer"
                                                        }
                                                    }).ToList();
                    expenseViewModel.ListOfPayee.AddRange((from et in db.VendorMaster
                                                           where et.Status == (int)StatusEnum.Active
                                                           orderby et.VendorName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = et.VendorName,
                                                               Value = et.VendorID.ToString(),
                                                               Group = new SelectListGroup
                                                               {
                                                                   Name = "Vendor"
                                                               }
                                                           }).ToList());
                    expenseViewModel.ListOfPayee.AddRange((from u in db.Employee
                                                           //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                           //join r in db.Role on ur.RoleId equals r.RoleId
                                                           //where r.Status == (int)StatusEnum.Active
                                                           where u.Status == (int)StatusEnum.Active
                                                           //&& r.RoleName == "Employee"
                                                           orderby u.FirstName + ' ' + u.LastName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = u.FirstName + ' ' + u.LastName,
                                                               Value = u.ID.ToString(),
                                                               Group = new SelectListGroup
                                                               {
                                                                   Name = "Employee"
                                                               }
                                                           }).ToList());
                    expenseViewModel.ListOfPayee.AddRange((from u in db.QuickBookEmployee
                                                           where u.Active == true
                                                           orderby u.DisplayName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = u.DisplayName,
                                                               Value = u.EmployeeId.ToString(),
                                                               Group = new SelectListGroup
                                                               {
                                                                   Name = "Employee"
                                                               }
                                                           }).ToList());

                    expenseViewModel.ExpenseDetailViewModels = (from ed in db.ExpenseDetail
                                                                join gl in db.EquipmentGLCode on ed.GlCodeId equals gl.EquipmentGLCodeId into aa
                                                                from gl in aa.DefaultIfEmpty()
                                                                where ed.ExpenseId == expenseId
                                                                select new ExpenseDetailViewModel()
                                                                {
                                                                    ExpenseDetaiId = ed.ExpenseDetaiId,
                                                                    ExpenseId = ed.ExpenseId,
                                                                    GlCodeId = ed.GlCodeId,
                                                                    GLCode = gl.GLCode,
                                                                    GLName = gl.GLName,
                                                                    Description = ed.Description,
                                                                    Amount = ed.Amount,
                                                                    CustomerId = ed.CustomerId,
                                                                    ItemClassId = ed.ItemClassId,
                                                                    //ListOfGlCode = (from title in db.EquipmentGLCode
                                                                    //                join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                                                    //                from atm in aa.DefaultIfEmpty()
                                                                    //                where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Expense &&
                                                                    //                 title.Status == (int)StatusEnum.Active
                                                                    //                //&& title.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                    //                orderby title.GLCode ascending
                                                                    //                select new GlCodeSelectListItem()
                                                                    //                {
                                                                    //                    GLCode = title.GLCode + " - " + title.GLName,
                                                                    //                    Id = title.EquipmentGLCodeId,
                                                                    //                    ParentId = title.ParentGLCodeId,
                                                                    //                    AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                                                    //                }).ToList(),
                                                                    ListOfCustomer = (from cst in db.Customer
                                                                                      where cst.Status == (int)StatusEnum.Active
                                                                                      orderby cst.CustomerName ascending
                                                                                      select new SelectListItem()
                                                                                      {
                                                                                          Text = cst.CustomerName,
                                                                                          Value = cst.CustomerId.ToString(),
                                                                                      }).ToList(),
                                                                    ListOfItemClass = (from dt in db.ItemClass
                                                                                       where dt.Status == (int)StatusEnum.Active
                                                                                       //&& dt.Status == (int)ApprovedStatusEnum.Approved
                                                                                       orderby dt.ItemClassName ascending
                                                                                       select new SelectListItem()
                                                                                       {
                                                                                           Text = dt.ItemClassName,
                                                                                           Value = dt.ItemClassId.ToString(),
                                                                                       }).ToList()
                                                                }).ToList();

                }
                return expenseViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo GetExpense - {ex}");
                return null;
            }
        }

        public ExpenseViewModel Add()
        {
            try
            {
                ExpenseViewModel expenseViewModel = new ExpenseViewModel
                {
                    ListOfExpenseType = (from et in db.ExpenseType
                                         where et.Status == (int)StatusEnum.Active
                                         orderby et.ExpenseTypeName ascending
                                         select new SelectListItem()
                                         {
                                             Text = et.ExpenseTypeName,
                                             Value = et.ExpenseTypeId.ToString(),
                                         }).ToList(),
                    ListOfDepartment = (from dt in db.BranchLocation
                                        where dt.Status == (int)StatusEnum.Active
                                        orderby dt.BranchLocationName ascending
                                        select new SelectListItem()
                                        {
                                            Text = dt.BranchLocationName,
                                            Value = dt.BranchId.ToString(),
                                        }).ToList(),

                    ListOfPaymentAccount = (from et in db.EquipmentGLCode
                                            join at in db.AccountTypeMaster on et.AccountTypeId equals at.AccountTypeId
                                            where et.Status == (int)StatusEnum.Active && (at.AccountTypeName.ToLower() == "bank" || at.AccountTypeName.ToLower() == "credit card")
                                            orderby et.GLName ascending
                                            select new SelectListItem()
                                            {
                                                Text = et.GLName,
                                                Value = et.EquipmentGLCodeId.ToString(),
                                            }).ToList(),

                    ListOfPaymentMethod = (from ru in db.EquipmentPaymentMethod
                                           join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                           where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Expense Management"
                                           orderby ru.PaymentMethodName ascending
                                           select new SelectListItem()
                                           {
                                               Text = ru.PaymentMethodName,
                                               Value = ru.EquipmentPaymentId.ToString(),
                                           }).ToList(),
                };
                expenseViewModel.ListOfPayee = (from et in db.Customer
                                                where et.Status == (int)StatusEnum.Active
                                                orderby et.CustomerName ascending
                                                select new SelectListItem()
                                                {
                                                    Text = et.CustomerName,
                                                    Value = et.CustomerId.ToString(),
                                                    Group = new SelectListGroup
                                                    {
                                                        Name = "Customer"
                                                    }
                                                }).ToList();
                expenseViewModel.ListOfPayee.AddRange((from et in db.VendorMaster
                                                       where et.Status == (int)StatusEnum.Active
                                                       orderby et.VendorName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = et.VendorName,
                                                           Value = et.VendorID.ToString(),
                                                           Group = new SelectListGroup
                                                           {
                                                               Name = "Vendor"
                                                           }
                                                       }).ToList());
                expenseViewModel.ListOfPayee.AddRange((from u in db.Employee
                                                       //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                       //join r in db.Role on ur.RoleId equals r.RoleId
                                                       //where r.Status == (int)StatusEnum.Active
                                                       where u.Status == (int)StatusEnum.Active
                                                       //&& r.RoleName == "Employee"
                                                       orderby u.FirstName + ' ' + u.LastName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = u.FirstName + ' ' + u.LastName,
                                                           Value = u.ID.ToString(),
                                                           Group = new SelectListGroup
                                                           {
                                                               Name = "Employee"
                                                           }
                                                       }).ToList());

                expenseViewModel.ListOfPayee.AddRange((from u in db.QuickBookEmployee
                                                       where u.Active == true
                                                       orderby u.DisplayName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = u.DisplayName,
                                                           Value = u.EmployeeId.ToString(),
                                                           Group = new SelectListGroup
                                                           {
                                                               Name = "Employee"
                                                           }
                                                       }).ToList());
                return expenseViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo Add - {ex}");
                return null;
            }
        }

        public ExpenseDetailViewModel AddItemDetail()
        {
            try
            {
                ExpenseDetailViewModel expenseDetailViewModel = new ExpenseDetailViewModel
                {
                    //ListOfGlCode = (from title in db.EquipmentGLCode
                    //                join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                    //                from atm in aa.DefaultIfEmpty()
                    //                where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Expense &&
                    //                 title.Status == (int)StatusEnum.Active //&& atm.Status == (int)ApprovedStatusEnum.Approved
                    //                orderby title.GLCode ascending
                    //                select new GlCodeSelectListItem()
                    //                {
                    //                    GLCode = title.GLCode + " - " + title.GLName,
                    //                    Id = title.EquipmentGLCodeId,
                    //                    ParentId = title.ParentGLCodeId,
                    //                    AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                    //                }).ToList(),
                    ListOfCustomer = (from cst in db.Customer
                                      where cst.Status == (int)StatusEnum.Active
                                      orderby cst.CustomerName ascending
                                      select new SelectListItem()
                                      {
                                          Text = cst.CustomerName,
                                          Value = cst.CustomerId.ToString(),
                                      }).ToList(),
                    ListOfItemClass = (from dt in db.ItemClass
                                       where dt.Status == (int)StatusEnum.Active
                                       //&& dt.Status == (int)ApprovedStatusEnum.Approved
                                       orderby dt.ItemClassName ascending
                                       select new SelectListItem()
                                       {
                                           Text = dt.ItemClassName,
                                           Value = dt.ItemClassId.ToString(),
                                       }).ToList()
                };

                return expenseDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo AddItemDetail - {ex}");
                return null;
            }
        }

        public string SaveExpense(ExpenseViewModel request, string changesMadeBy)
        {
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    Expense expense;
                    SaveDoc doc = new SaveDoc();
                    if (request.ExpenseId != Guid.Empty)//Update
                    {
                        expense = db.Expense.FirstOrDefault(p => p.ExpenseId == request.ExpenseId);
                        expense.UpdatedBy = request.UpdatedBy;
                        expense.UpdatedDate = request.UpdatedDate;
                        db.Entry(expense).State = EntityState.Modified;

                        #region Delete Expense Detail 

                        IQueryable<ExpenseDetail> oldexpenseDetails = db.ExpenseDetail.Where(p => p.ExpenseId == request.ExpenseId);
                        List<Guid> newDetailsIds = request.ExpenseDetailViewModels.Where(x => x.GlCodeId != Guid.Empty).Select(p => p.ExpenseDetaiId).ToList();
                        List<ExpenseDetail> deleteExpenseDetailList = oldexpenseDetails.Where(p => !newDetailsIds.Any(u => u == p.ExpenseDetaiId)).ToList();
                        if (deleteExpenseDetailList != null && deleteExpenseDetailList.Count > 0)
                        {
                            db.ExpenseDetail.RemoveRange(deleteExpenseDetailList);
                        }

                        #endregion

                        #region Save & Update Expense Detail

                        foreach (ExpenseDetailViewModel item in request.ExpenseDetailViewModels.Where(x => x.GlCodeId != Guid.Empty))
                        {
                            ExpenseDetail expenseDetail = db.ExpenseDetail.Where(p => p.ExpenseDetaiId == item.ExpenseDetaiId).FirstOrDefault();
                            if (expenseDetail != null)
                            {
                                expenseDetail.ExpenseDetaiId = expenseDetail.ExpenseDetaiId;
                                expenseDetail.ExpenseId = request.ExpenseId;
                                expenseDetail.GlCodeId = item.GlCodeId;
                                expenseDetail.Description = item.Description;
                                expenseDetail.Amount = item.Amount;
                                expenseDetail.CustomerId = item.CustomerId;
                                expenseDetail.ItemClassId = item.ItemClassId;
                                db.Entry(expenseDetail).State = EntityState.Modified;
                            }
                            else
                            {
                                expenseDetail = new ExpenseDetail();

                                expenseDetail.ExpenseDetaiId = expenseDetail.ExpenseDetaiId;
                                expenseDetail.ExpenseId = request.ExpenseId;
                                expenseDetail.GlCodeId = item.GlCodeId;
                                expenseDetail.Description = item.Description;
                                expenseDetail.Amount = item.Amount;
                                expenseDetail.CustomerId = item.CustomerId;
                                expenseDetail.ItemClassId = item.ItemClassId;
                                db.ExpenseDetail.Add(expenseDetail);
                                db.SaveChanges();
                            }
                        }
                        #endregion

                        #region Save & Update Expense Receipts / Documents

                        foreach (ExpenseReceiptsViewModel item in request.ExpenseReceiptsViewModels)
                        {
                            MemoryStream ms = new MemoryStream();
                            item.ReceiptFile.CopyTo(ms);
                            byte[] fileBytes = ms.ToArray();
                            string base64 = Convert.ToBase64String(fileBytes);
                            item.Base64 = base64;
                            ms.Dispose();

                            ExpenseReceipts expenseReceipts = db.ExpenseReceipts.Where(p => p.ExpenseReceiptId == item.ExpenseReceiptId).FirstOrDefault();
                            if (expenseReceipts != null)
                            {
                                if (!string.IsNullOrEmpty(item.Base64))
                                {
                                    //Remove old Image
                                    doc.DeleteImage(expenseReceipts.FileName, ImageTypeEnum.ExpenseDocument, _hostingEnvironment);

                                    //Save new Images
                                    string name = Guid.NewGuid().ToString();
                                    string savedImageName = doc.SaveImage(item.Base64, ImageTypeEnum.ExpenseDocument, name, _hostingEnvironment, ImageSendType.Base64);
                                    expenseReceipts.FileName = savedImageName;
                                    expenseReceipts.OriginalFileName = item.ReceiptFile.FileName;
                                }
                                expenseReceipts.ExpenseId = expense.ExpenseId;
                            }
                            else
                            {
                                #region Save New Image

                                string name = Guid.NewGuid().ToString();
                                string savedImageName = doc.SaveImage(item.Base64, ImageTypeEnum.ExpenseDocument, name, _hostingEnvironment, ImageSendType.Base64);

                                #endregion

                                expenseReceipts = new ExpenseReceipts
                                {
                                    ExpenseId = expense.ExpenseId,
                                    FileName = savedImageName,
                                    OriginalFileName = item.ReceiptFile.FileName,
                                };
                                db.ExpenseReceipts.Add(expenseReceipts);
                            }
                            db.SaveChanges();
                        }

                        #endregion

                    }
                    else //Insert
                    {
                        expense = new Expense
                        {
                            ExpenseId = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate
                        };
                        db.Expense.Add(expense);

                        List<ExpenseDetail> expenseDetails = request.ExpenseDetailViewModels.Where(x => x.GlCodeId != Guid.Empty).Select(p => new ExpenseDetail
                        {
                            ExpenseDetaiId = Guid.NewGuid(),
                            ExpenseId = expense.ExpenseId,
                            GlCodeId = p.GlCodeId,
                            Description = p.Description,
                            Amount = p.Amount,
                            CustomerId = p.CustomerId,
                            ItemClassId = p.ItemClassId
                        }).ToList();
                        db.ExpenseDetail.AddRange(expenseDetails);

                        #region  Save  Expense Receipts / Documents

                        foreach (ExpenseReceiptsViewModel item in request.ExpenseReceiptsViewModels)
                        {
                            MemoryStream ms = new MemoryStream();
                            item.ReceiptFile.CopyTo(ms);
                            byte[] fileBytes = ms.ToArray();
                            string base64 = Convert.ToBase64String(fileBytes);
                            item.Base64 = base64;
                            ms.Dispose();

                            string name = Guid.NewGuid().ToString();
                            string savedImageName = doc.SaveImage(item.Base64, ImageTypeEnum.ExpenseDocument, name, _hostingEnvironment, ImageSendType.Base64);
                            ExpenseReceipts expenseReceipts = new ExpenseReceipts()
                            {
                                ExpenseId = expense.ExpenseId,
                                FileName = savedImageName,
                                OriginalFileName = item.ReceiptFile.FileName,
                            };
                            db.ExpenseReceipts.Add(expenseReceipts);
                        }

                        #endregion
                    }
                    expense.ExpenseDate = request.ExpenseDate;
                    expense.ExpenseTypeId = request.ExpenseTypeId;
                    expense.Reason = request.Reason;
                    expense.Amount = Convert.ToDecimal(request.ExpenseDetailViewModels?.Sum(p => p.Amount));
                    expense.PaymentMethodId = request.PaymentMethodId;
                    expense.PaymentAccountId = request.PaymentAccountId;
                    expense.PayeeId = request.PayeeId;
                    expense.DepartmentId = request.DepartmentId;
                    expense.ReferenceNo = request.ReferenceNo;
                    expense.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    db.SaveChanges();
                    transaction.Commit();
                    ////bool IsSyncWithQuickbook = false;
                    ////string SyncExpense = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbExpense")?.Value;
                    ////IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncExpense) ?
                    ////                        bool.Parse(SyncExpense) : false;
                    ////if (IsSyncWithQuickbook)
                    ////{
                    ////    _quickbookRepository.SyncExpenseWithQuickBooks(expense.ExpenseId);
                    ////}
                    _commonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ExpenseApproval, expense.ExpenseId.ToString(), request.UpdatedBy.HasValue ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.ExpenseId == Guid.Empty ? false : true);

                    return expense.ExpenseId.ToString();

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ExpenseRepo SaveExpense - {ex}");
                    return string.Empty;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo SaveExpense - {ex}");
                return string.Empty;
            }
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    Expense exp = db.Expense.FirstOrDefault(p => p.ExpenseId == itemId);
                    var expusername = db.Users.FirstOrDefault(r => r.ID == exp.CreatedBy);
                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.ExpenseApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = expusername.FirstName + "" + expusername.LastName;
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
                ////Expense expense = db.Expense.FirstOrDefault(p => p.ExpenseId == request.Id);
                ////if (expense != null)
                ////{
                ////    expense.ApprovedStatus = request.ApprovedStatus;
                ////    expense.ApprovedBy = userRequiredInfo.FullName;
                ////    expense.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////    db.Entry(expense).State = EntityState.Modified;

                ////    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;

                ////    db.SaveChanges();
                ////    response.Message = $"Expense status changed to {approvedStatusText} successfully.";

                ////    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ExpenseManagement.html";
                ////    string readdata = File.ReadAllText(path);
                ////    var body = "";
                ////    string replaceReason = Regex.Replace(readdata, "@ExpenseManagement_Review", approvedStatusText);

                ////    var expenseManagement = (from e in db.Expense
                ////                             join et in db.ExpenseType on e.ExpenseTypeId equals et.ExpenseTypeId into bb
                ////                             from exptype in bb.DefaultIfEmpty()
                ////                             join usr in db.Users on e.CreatedBy equals usr.ID
                ////                             select exptype.ExpenseTypeName).FirstOrDefault();

                ////    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////    {
                ////        var approved = " The Expense type <b>" + expenseManagement + "</b> with Amount <b>" + expense.Amount + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////    }
                ////    else
                ////    {
                ////        string rejectReason = request.RejectReason;
                ////        var rejected = " The Expense type <b>" + expenseManagement + "</b> with Amount <b>" + expense.Amount + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////    }

                ////    string subject = "Expense Review";
                ////    var review = db.EmailNoticeRecipients.Where(p => p.Action == "ExpenseManagement").Select(p => p.Emails).FirstOrDefault();
                ////    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                ////    //SendEmail(review, subject, body, "Rogue Energy Service");
                ////    //}
                ////    //else
                ////    //{
                ////    //    response.Message = CommonString.NoRecordFound;
                ////    //    response.Code = (int)HttpStatusCode.NotFound;
                ////    //}
                ////}
                ////else
                ////{
                ////    response.Message = "Only Admin User can approve or reject the Expense.";
                ////    response.Code = (int)HttpStatusCode.Forbidden;
                ////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public ApiResponseModel DeleteExpense(Guid expenseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    SaveDoc doc = new SaveDoc();
                    Expense expense = db.Expense.FirstOrDefault(p => p.ExpenseId == expenseId);
                    if (expense != null)
                    {
                        List<ExpenseReceipts> expenseReceipts = db.ExpenseReceipts.Where(p => p.ExpenseId == expenseId).ToList();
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

                            var expenseDetail = db.ExpenseDetail.Where(p => p.ExpenseId == expense.ExpenseId).ToList();
                            if (expenseDetail.Any())
                            {
                                db.ExpenseDetail.RemoveRange(expenseDetail);
                            }

                        }
                        db.SaveChanges();
                        db.Expense.Remove(expense);
                        db.SaveChanges();
                        transaction.Commit();
                        bool IsSyncWithQuickbook = false;
                        string SyncExpense = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbExpense")?.Value;
                        IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncExpense) ?
                                                bool.Parse(SyncExpense) : false;
                        if (IsSyncWithQuickbook)
                        {
                            _quickbookRepository.DeleteQuickBookExpense(expense.QuickBookId);
                        }
                        response.Message = $"Expense {CommonString.DeleteMsg}";
                    }
                    else
                    {
                        transaction.Commit();
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ExpenseRepo DeleteExpense - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Expense {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo DeleteExpense - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Expense {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel AllDeleteExpense(List<Guid> expIdS)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    bool IsSyncWithQuickbook = false;
                    string SyncExpense = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbExpense")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncExpense) ?
                                            bool.Parse(SyncExpense) : false;
                    foreach (var expenseId in expIdS)
                    {


                        SaveDoc doc = new SaveDoc();

                        Expense expense = db.Expense.FirstOrDefault(p => p.ExpenseId == expenseId);
                        if (expense != null)
                        {
                            List<ExpenseReceipts> expenseReceipts = db.ExpenseReceipts.Where(p => p.ExpenseId == expenseId).ToList();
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

                                var expenseDetail = db.ExpenseDetail.Where(p => p.ExpenseId == expense.ExpenseId).ToList();
                                if (expenseDetail.Any())
                                {
                                    db.ExpenseDetail.RemoveRange(expenseDetail);
                                }

                            }
                            db.SaveChanges();
                            db.Expense.Remove(expense);
                            db.SaveChanges();


                            if (IsSyncWithQuickbook)
                            {
                                _quickbookRepository.DeleteQuickBookExpense(expense.QuickBookId);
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
                        response.Message = $"Expense {CommonString.DeleteMsg}";
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ExpenseRepo DeleteExpense - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Expense {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo DeleteExpense - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Expense {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteExpenseReceipt(Guid expenseReceiptId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                ExpenseReceipts expenseReceipts = db.ExpenseReceipts.FirstOrDefault(p => p.ExpenseReceiptId == expenseReceiptId);
                if (expenseReceipts != null)
                {
                    doc.DeleteImage(expenseReceipts.FileName, ImageTypeEnum.ExpenseDocument, _hostingEnvironment);
                    db.ExpenseReceipts.Remove(expenseReceipts);
                    db.SaveChanges();
                    response.Message = $"Expense Receipt {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Message = $"No expense receipt Found.";
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo DeleteExpenseReceipt - {ex}");
                response.Message = $"Expense Receipt {CommonString.DeleteFailedMsg}";
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel DeleteExpensies(DeleteExpensies request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    List<Expense> expensies = db.Expense.Where(p => request.ExpenseIds.Contains(p.ExpenseId)).ToList();
                    if (expensies != null)
                    {
                        List<ExpenseReceipts> expenseReceipts = db.ExpenseReceipts.Where(p => request.ExpenseIds.Contains((Guid)p.ExpenseId)).ToList();
                        if (expenseReceipts != null && expenseReceipts.Count > 0)
                        {
                            #region Delete Mutiple Expenses Document

                            SaveDoc doc = new SaveDoc();
                            List<string> fileNames = expenseReceipts.Select(p => p.FileName).ToList();
                            doc.DeleteImages(fileNames, ImageTypeEnum.ExpenseDocument, _hostingEnvironment);

                            #endregion

                            db.ExpenseReceipts.RemoveRange(expenseReceipts);
                        }
                        db.SaveChanges();
                        db.Expense.RemoveRange(expensies);
                        db.SaveChanges();
                        response.Message = $"Expensies {CommonString.DeleteMsg}";
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ExpenseRepo DeleteExpensies - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Expensies {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo DeleteExpensies - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Expensies delete failed!";
            }
            return response;
        }

        public ApiResponseModel GLTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.Expense
                                    join et in db.ExpenseType on e.ExpenseTypeId equals et.ExpenseTypeId into bb
                                    from exptype in bb.DefaultIfEmpty()
                                    orderby e.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = exptype.ExpenseTypeName,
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
                    response.Message = "GLTypeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo GLTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GLTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel EmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.Expense
                                    join usr in db.Users on e.CreatedBy equals usr.ID
                                    orderby e.CreatedDate descending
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
                    response.Message = "EmployeeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo EmployeeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public List<string> DownloadExpenseDocument(Guid expenseId)
        {
            try
            {
                List<string> fileFullPath = new List<string>();
                SaveDoc doc = new SaveDoc();
                var fileNames = (from er in db.ExpenseReceipts
                                 where er.ExpenseId == expenseId
                                 select er.FileName
                                                        ).ToList();
                foreach (var item in fileNames)
                {
                    fileFullPath.Add(doc.GetImageURL(item, ImageTypeEnum.ExpenseDocument));
                }
                return fileFullPath;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo DownloadExpenseDocument - {ex}");
                return null;
            }
        }
        public ApiResponseModel GetGlCodes(string searchTerm, int page = 0, int pageSize = 25, Guid? crntGlCodeId = (Guid?)null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                GlCodeSelectList glCodeSelectList = new GlCodeSelectList();
                var query = db.EquipmentGLCode.AsQueryable();

                // Apply search term filter
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(x => x.GLName.Contains(searchTerm));
                }

                query = query.OrderBy(x => x.GLCode);

                // Paginate the query
                var items = query.Skip(page * pageSize).Take(pageSize)
                    .Select(x => new GlCodeViewModel
                    {
                        Id = x.EquipmentGLCodeId,
                        GLCode = x.GLCode,
                        GLName = x.GLName,
                        AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(db.AccountTypeMaster.FirstOrDefault(p => p.AccountTypeId == x.AccountTypeId).IncomeTypeOrExpenseType),
                        ParentId = x.ParentGLCodeId,
                        ParentGLCode = db.EquipmentGLCode.Where(p => p.EquipmentGLCodeId == x.ParentGLCodeId).Select(p => p.GLCode).FirstOrDefault(),
                        ParentGLName = db.EquipmentGLCode.Where(p => p.EquipmentGLCodeId == x.ParentGLCodeId).Select(p => p.GLName).FirstOrDefault()
                    }).ToList();
                if (crntGlCodeId != null)
                {
                    if (!items.Any(p => p.Id == crntGlCodeId || p.ParentId == crntGlCodeId))
                    {
                        var item = db.EquipmentGLCode.Where(p => p.EquipmentGLCodeId == crntGlCodeId).Select(x => new GlCodeViewModel
                        {
                            Id = x.EquipmentGLCodeId,
                            GLCode = x.GLCode,
                            GLName = x.GLName,
                            AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(db.AccountTypeMaster.FirstOrDefault(p => p.AccountTypeId == x.AccountTypeId).IncomeTypeOrExpenseType),
                            ParentId = x.ParentGLCodeId,
                            ParentGLCode = db.EquipmentGLCode.Where(p => p.EquipmentGLCodeId == x.ParentGLCodeId).Select(p => p.GLCode).FirstOrDefault()
                        }).FirstOrDefault();
                        items.Insert(0, item);
                    }
                }

                // Check if more records exist for lazy loading
                var hasMore = query.Skip((page + 1) * pageSize).Any();
                glCodeSelectList.hasMore = hasMore;
                glCodeSelectList.items = items;
                response.Data = glCodeSelectList;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseRepo GetGlCodes - {ex}");
                return response;
            }
            return response;

        }

    }
}
