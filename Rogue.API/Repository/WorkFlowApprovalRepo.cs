using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using static System.Net.Mime.MediaTypeNames;
using SendGrid;


namespace Rogue.API.Repository
{
    public interface IWorkFlowApprovalRepo
    {
        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="WorkFlowApprovalRequestViewModel"/> object.
        /// </returns>
        WorkFlowApprovalRequestViewModel Add();

        /// <summary>
        /// Get Workflow Approval list from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetWorkFlowApprovalList(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// Delete Workflow Approval by perticular id from database.
        /// </summary>
        /// <param name="id">The WorkFlowApprovalRequest identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteWorkFlowApproval(int id, Guid currentUserId);

        /// <summary>
        /// This is use for Workflow Approval grid column Approval Type dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ApprovalTypeFilter(Guid currentUserId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApprovalCriteriaViewModel"/> object.
        /// </returns>
        ApprovalCriteriaViewModel GetApprovalCriteriaByID(int typeId);

        /// <summary>
        /// Insert or update wfapplreq in database.
        /// </summary>
        /// <param name="request"><see cref="wfapplreqViewModel"/>The wfapplreq model.</param>
        /// <param name="changesMadeBy">The current login user identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveWFApproval(WorkFlowApprovalRequestViewModel request, string changesMadeBy);

        /// <summary>
        /// Get Workflow Approval data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetWorkFlowApproval(int id);

        /// <summary>
        /// Get list of BillingType,Supervisior,JobClassType and Customer based on Branch Location
        /// </summary>
        /// <param name="branchLocationId">The BranchLocation identifier.</param>
        /// <returns>
        ///The <see cref="WorkFlowApprovalRequestViewModel"/> object.
        /// </returns>
        WorkFlowApprovalRequestViewModel FillBranchMappingData(long branchLocationId);

        /// <summary>
        /// Get list of BillingType,Supervisior,JobClassType and Customer based on Branch Location
        /// </summary>
        /// <param name="branchLocationId">The BranchLocation identifier.</param>
        /// <returns>
        ///The <see cref="WorkFlowApprovalRequestViewModel"/> object.
        /// </returns>
        WorkFlowApprovalRequestViewModel FillDeptUsersData(string deptIds);
        ApiResponseModel GetCustomerData(string customerId);
        ApiResponseModel FillBidClass(string projectId);
        ApiResponseModel FillBidItem(string projectId, string bidClassId);
        ApiResponseModel FillProject(string custId, string type);
    }

    public class WorkFlowApprovalRepo : IWorkFlowApprovalRepo
    {
        private readonly ILogger<WorkFlowApprovalRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public WorkFlowApprovalRepo(ILogger<WorkFlowApprovalRepo> logger, IConfiguration configuration, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _configuration = configuration;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }


        public WorkFlowApprovalRequestViewModel Add()
        {
            try
            {
                List<SelectListItem> HierarchyLevel = new List<SelectListItem> {
                    new SelectListItem() { Text = "1", Value = "1" },
                    new SelectListItem() { Text = "2", Value = "2" },
                    new SelectListItem() { Text = "3", Value = "3" }
                };

                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };

                WorkFlowApprovalRequestViewModel jobTicketViewModel = new WorkFlowApprovalRequestViewModel
                {
                    ListOfApprovalType = (from wat in db.WorkFlowApprovalType
                                          where wat.Status == (int)StatusEnum.Active
                                          orderby wat.ApprovalName ascending
                                          select new SelectListItem()
                                          {
                                              Text = wat.ApprovalName,
                                              Value = wat.Id.ToString(),
                                          }).ToList(),
                    ListOfHierarchyLevel = HierarchyLevel,

                    ListOfBranchLocation = (from bl in db.BranchLocation
                                            where bl.Status == (int)StatusEnum.Active
                                            orderby bl.BranchLocationName ascending
                                            select new SelectListItem()
                                            {
                                                Text = bl.BranchLocationName,
                                                Value = bl.BranchId.ToString(),
                                            }).ToList(),
                    ListOfAssetCategoryItem = (from bl in db.AssetCategory
                                               where bl.Status == (int)StatusEnum.Active
                                               orderby bl.AssetCategoryName ascending
                                               select new SelectListItem()
                                               {
                                                   Text = bl.AssetCategoryName,
                                                   Value = bl.AssetCategoryId.ToString(),
                                               }).ToList(),
                    ListOfAssetLocationItem = (from bl in db.AssetLocation
                                               where bl.Status == (int)StatusEnum.Active
                                               orderby bl.AssetLocationName ascending
                                               select new SelectListItem()
                                               {
                                                   Text = bl.AssetLocationName,
                                                   Value = bl.AssetLocationId.ToString(),
                                               }).ToList(),
                    ListOfAssetBillable = yesNoList,
                    WorkFlowExemptedUsersMappingViewModels = (from d in db.Department
                                                                  where d.Status == (int)StatusEnum.Active
                                                                  orderby d.DepartmentName ascending
                                                                  select new WorkFlowExemptedUsersMappingViewModel
                                                                  {
                                                                      DepartmentName = d.DepartmentName,
                                                                      DepartmentId = d.DepartmentId,
                                                                      ExempUserList = db.Employee
                                                                          .Where(u => u.Status == (int)StatusEnum.Active &&
                                                                                      !string.IsNullOrEmpty(u.DepartmentIds) &&
                                                                                      ("," + u.DepartmentIds + ",").Contains("," + d.DepartmentId + ","))
                                                                          .AsEnumerable()
                                                                          .Select(u => new ExemptedUserViewModel
                                                                          {
                                                                              UserId = u.ID,
                                                                              UserName = u.FirstName + " " + u.LastName,
                                                                              DepartmentId = d.DepartmentId
                                                                          })
                                                                          .OrderBy(r => r.UserName)
                                                                          .ToList()
                                                                  }).AsEnumerable()
                                              .Where(wf => wf.ExempUserList.Any())
                                              .ToList(),
                    ListOfApprover = (from u in db.Users
                                      join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                      join r in db.Role on ur.RoleId equals r.RoleId
                                      where 
                                      r.Status == (int)StatusEnum.Active &&
                                      u.Status == (int)StatusEnum.Active
                                      && (r.RoleName.Contains("Super Admin") || r.RoleName.Contains("Admin") || r.RoleName.Contains("Supervisor"))
                                      && u.IsEnable == true
                                      orderby u.FirstName + ' ' + u.LastName ascending
                                      select new SelectListItem()
                                      {
                                          Text = u.FirstName + ' ' + u.LastName,
                                          Value = u.ID.ToString(),
                                      }).ToList(),
                    ListOfBidClass = (from cst in db.BidClassMaster
                                      where cst.Status == (int)StatusEnum.Active
                                      orderby cst.BidClassName
                                      select new SelectListItem()
                                      {
                                          Text = cst.BidClassName,
                                          Value = cst.BidClassId.ToString(),
                                      }).ToList(),
                    ListOfItemCategory = (from sm in db.ItemCategory
                                          where sm.Status == (int)StatusEnum.Active
                                          orderby sm.ItemCategoryName ascending
                                          select new SelectListItem()
                                          {
                                              Text = sm.ItemCategoryName,
                                              Value = sm.ItemCategoryId.ToString(),
                                          }).ToList(),
                    //ListOfCustomer = (from r in db.Customer
                    //                  where r.Status == (int)StatusEnum.Active
                    //                  orderby r.CustomerName ascending
                    //                  select new SelectListItem()
                    //                  {
                    //                      Text = r.CustomerName,
                    //                      Value = r.CustomerId.ToString(),
                    //                  }).ToList(),
                    ListOfEmployeeTitle = (from r in db.EmployeeTitle
                                           where r.Status == (int)StatusEnum.Active
                                           orderby r.EmployeeTitleName ascending
                                           select new SelectListItem()
                                           {
                                               Text = r.EmployeeTitleName,
                                               Value = r.EmployeeTitleId.ToString(),
                                           }).ToList(),
                    ListOfPaymentMethod = (from ru in db.EquipmentPaymentMethod
                                           join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                           where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Purchase Order"
                                           orderby ru.PaymentMethodName ascending
                                           select new SelectListItem()
                                           {
                                               Text = ru.PaymentMethodName,
                                               Value = ru.EquipmentPaymentId.ToString(),
                                           }).ToList(),
                    ListOfVendor = (from dpt in db.VendorMaster
                                    where dpt.Status == (int)StatusEnum.Active
                                    orderby dpt.VendorName ascending
                                    select new SelectListItem()
                                    {
                                        Text = dpt.VendorName,
                                        Value = dpt.VendorID.ToString(),
                                    }).ToList(),
                    ListOfEmployee = (from u in db.Employee
                                      //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                      //join r in db.Role on ur.RoleId equals r.RoleId
                                      //where r.Status == (int)StatusEnum.Active
                                      where u.Status == (int)StatusEnum.Active
                                      //&& r.RoleName == "Employee"
                                      orderby u.FirstName + ' ' + u.LastName
                                      select new SelectListItem()
                                      {
                                          Text = u.FirstName + ' ' + u.LastName,
                                          Value = u.ID.ToString()
                                      }).ToList(),
                    ListOfPOType = (from rt in db.PORecurringType
                                    where rt.Status == (int)StatusEnum.Active
                                    orderby rt.PORecurringTypeName ascending
                                    select new SelectListItem()
                                    {
                                        Text = rt.PORecurringTypeName,
                                        Value = rt.PORecurringTypeId.ToString(),
                                    }).ToList(),
                };
                return jobTicketViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo Add - {ex}");
                return null;
            }
        }


        public ApprovalCriteriaViewModel GetApprovalCriteriaByID(int typeId)
        {
            try
            {
                var approvalCriteria = (from ac in db.WorkFlowApprovalCriteria
                                        where ac.Status == (int)StatusEnum.Active
                                        && ac.ApprovalTypeId == typeId
                                        select new ApprovalCriteriasModel()
                                        {
                                            CriteriaId = ac.Id,
                                            CriteriaName = ac.CriteriaName
                                        }).ToList();

                ApprovalCriteriaViewModel acViewModel = new ApprovalCriteriaViewModel();
                acViewModel.ApprovalCriteriaList = approvalCriteria;

                //acViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                //                                    where bl.Status == (int)StatusEnum.Active
                //                                    orderby bl.BranchLocationName ascending
                //                                    select new SelectListItem()
                //                                    {
                //                                        Text = bl.BranchLocationName,
                //                                        Value = bl.BranchId.ToString(),
                //                                    }).ToList();

                //acViewModel.ListOfDepartment = (from bl in db.Department
                //                                where bl.Status == (int)StatusEnum.Active
                //                                orderby bl.DepartmentName ascending
                //                                select new SelectListItem()
                //                                {
                //                                    Text = bl.DepartmentName,
                //                                    Value = bl.DepartmentId.ToString(),
                //                                }).ToList();

                return acViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetWorkFlowApprovalList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                WorkFlowApprovalListViewModelData workFlowApprovalListViewModelData = new WorkFlowApprovalListViewModelData();
                List<WorkFlowApprovalListViewModel> model = new List<WorkFlowApprovalListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_WorkFlowApprovalList")
                    .WithSqlParam("@Status", (int)StatusEnum.Active)
                    .WithSqlParam("@UserId", currentUserId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<WorkFlowApprovalListViewModel>().ToList();
                   });
                IQueryable<WorkFlowApprovalListViewModel> workFlowApprovalListViewModel = model.AsQueryable();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    workFlowApprovalListViewModel = workFlowApprovalListViewModel.ToList().AsQueryable().Where(e =>
                                                (e.ApprovalType != null && e.ApprovalType.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                e.HierarchyLevel.ToString().Contains(searchRequest.searchText) ||
                                                (e.ApproverName != null && e.ApproverName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.AlternateApproverName != null && e.AlternateApproverName.ToLower().Contains(searchRequest.searchText.ToLower()))
                                                );
                }
                workFlowApprovalListViewModel = workFlowApprovalListViewModel.ApplyFiltering(searchRequest.request.Filters);
                workFlowApprovalListViewModelData.Total = workFlowApprovalListViewModel.Count();
                workFlowApprovalListViewModel = workFlowApprovalListViewModel.ApplySorting(searchRequest.request.Sorts);
                workFlowApprovalListViewModel = workFlowApprovalListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                workFlowApprovalListViewModelData.Data = workFlowApprovalListViewModel.ToList();

                foreach (var item in workFlowApprovalListViewModelData.Data)
                {
                    string formattedOutput = FormatCriteria(item.Criteria.TrimStart(','));
                    item.Criteria = formattedOutput;
                }
                response.Data = workFlowApprovalListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo GetWorkFlowApprovalList - {ex}");
                return null;
            }
        }

        public static string FormatCriteria(string input)
        {
            // Split the input by ",," (extra commas) and remove empty entries
            var parts = input.Split(new string[] { ",," }, StringSplitOptions.RemoveEmptyEntries);

            // Create a dictionary to store the categories and their associated values
            var groupedData = new Dictionary<string, List<string>>();

            // Loop through the parts and group them by the category (key before the '=' symbol)
            foreach (var part in parts)
            {
                var split = part.Split(new string[] { " = " }, StringSplitOptions.None);
                if (split.Length == 2)
                {
                    var key = split[0].Trim();
                    var value = split[1].Trim();

                    // Check if the key is "Amount" and add "$" to the value
                    if (key.Equals("Amount", StringComparison.OrdinalIgnoreCase))
                    {
                        value = "$ " + value;  // Add $ sign to the amount
                    }

                    if (!groupedData.ContainsKey(key))
                    {
                        groupedData[key] = new List<string>();
                    }

                    groupedData[key].Add(value);
                }
            }

            // Build the final formatted string
            var result = new System.Text.StringBuilder();
            // Print the output, each category and its values, separated by commas
            foreach (var kvp in groupedData)
            {
                result.Append(kvp.Key + " = " + string.Join(", ", kvp.Value) + "<br/>");
            }

            return result.ToString();
        }
        public ApiResponseModel DeleteWorkFlowApproval(int id, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                WorkFlowApprovalRequest workFlowApprovalRequest = db.WorkFlowApprovalRequest.FirstOrDefault(p => p.Id == id);
                if (workFlowApprovalRequest != null)
                {
                    workFlowApprovalRequest.Status = (int)StatusEnum.Deleted;
                    workFlowApprovalRequest.UpdatedDate = DateTime.Now;
                    workFlowApprovalRequest.UpdatedBy = currentUserId;
                    db.Entry(workFlowApprovalRequest).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Workflow Approval {CommonString.DeleteMsg}";
                    response.Data = workFlowApprovalRequest.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo DeleteWorkFlowApproval - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Workflow Approval {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel ApprovalTypeFilter(Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName
                                                                                ).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                {
                    ListOfFilter = (from wfr in db.WorkFlowApprovalRequest
                                    join wfat in db.WorkFlowApprovalType on wfr.ApprovalTypeId equals wfat.Id
                                    where wfr.Status == (int)StatusEnum.Active
                                    orderby wfr.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = wfat.ApprovalName,
                                    }).Distinct().ToList();
                }
                else
                {
                    ListOfFilter = (from wfr in db.WorkFlowApprovalRequest
                                    join wfat in db.WorkFlowApprovalType on wfr.ApprovalTypeId equals wfat.Id
                                    where wfr.Status == (int)StatusEnum.Active
                                    & wfr.CreatedBy == currentUserId
                                    orderby wfr.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = wfat.ApprovalName,
                                    }).Distinct().ToList();
                }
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
                    response.Message = " ApprovalTypeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo ApprovalTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ApprovalTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel SaveWFApproval(WorkFlowApprovalRequestViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool IsDuplicate = false;

                #region Add Data IN WorkFlowApprovalRequestDetail

                // Request Data set in List
                List<WorkFlowApprovalRequestDetail> wfapplreqDetailLst = new List<WorkFlowApprovalRequestDetail>();

                var aprlcret = db.WorkFlowApprovalCriteria.Where(r => r.ApprovalTypeId == request.ApprovalTypeId && r.Status == (int)StatusEnum.Active).ToList();

                foreach (var item in aprlcret)
                {
                    if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BranchLocation.ToString().ToLower() && request.BranchLocationId != 0)
                    {
                        WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                        wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                        wfapplreqDetail.ApprovalCriteriaId = item.Id;
                        wfapplreqDetail.ApprovalCriteriaValue = request.BranchLocationId.ToString();

                        if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                        {
                            wfapplreqDetailLst.Add(wfapplreqDetail);
                        }
                    }
                    ////else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Department.ToString().ToLower() && request.DepartmentId != null && request.DepartmentId.Count > 0)
                    ////{
                    ////    wfapplreqDetail.ApprovalCriteriaId = item.Id;
                    ////    wfapplreqDetail.ApprovalCriteriaValue = request.DepartmentId.ToString();
                    ////}
                    else
                    if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BidClass.ToString().ToLower() && (request.BidClassIds != null && request.BidClassIds.Count > 0))
                    {

                        foreach (var itemId in request.BidClassIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }

                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BidItem.ToString().ToLower() && (request.BidItemIds != null && request.BidItemIds.Count > 0))
                    {

                        foreach (var itemId in request.BidItemIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.ItemCategory.ToString().ToLower() && (request.ItemCategoryIds != null && request.ItemCategoryIds.Count > 0))
                    {

                        foreach (var itemId in request.ItemCategoryIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.ItemClass.ToString().ToLower() && (request.ItemClassIds != null && request.ItemClassIds.Count > 0))
                    {

                        foreach (var itemId in request.ItemClassIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.AttachtoCustomerRate.ToString().ToLower())
                    {
                        WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                        wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                        wfapplreqDetail.ApprovalCriteriaId = item.Id;
                        wfapplreqDetail.ApprovalCriteriaValue = request.AttachtoCustomerRate != null ? request.AttachtoCustomerRate.ToString() : null;
                        if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                        {
                            wfapplreqDetailLst.Add(wfapplreqDetail);
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.User.ToString().ToLower() && (request.UserIds != null && request.UserIds.Count > 0))
                    {

                        foreach (var itemId in request.UserIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Amount.ToString().ToLower())
                    {
                        WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                        wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                        wfapplreqDetail.ApprovalCriteriaId = item.Id;
                        wfapplreqDetail.ApprovalCriteriaValue = request.FromAmount.ToString();
                        wfapplreqDetail.ApprovalCriteriaValueOther = request.ToAmount.ToString();
                        if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                        {
                            wfapplreqDetailLst.Add(wfapplreqDetail);
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Customer.ToString().ToLower() && (request.CustomerIds != null && request.CustomerIds.Count > 0))
                    {

                        foreach (var itemId in request.CustomerIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if ((item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.CustomerRep.ToString().ToLower() || item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.CustomerRepresentative.ToString().ToLower()) && (request.CustomerRepIds != null && request.CustomerRepIds.Count > 0))
                    {

                        foreach (var itemId in request.CustomerRepIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.JobClassType.ToString().ToLower() && (request.JobClassTypeIds != null && request.JobClassTypeIds.Count > 0))
                    {

                        foreach (var itemId in request.JobClassTypeIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BillingType.ToString().ToLower() && (request.BillTypeIds != null && request.BillTypeIds.Count > 0))
                    {
                        foreach (var itemId in request.BillTypeIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.CustomerLocation.ToString().ToLower() && (request.CustomerLocationIds != null && request.CustomerLocationIds.Count > 0))
                    {

                        foreach (var itemId in request.CustomerLocationIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Supervisor.ToString().ToLower() && (request.SupervisorIds != null && request.SupervisorIds.Count > 0))
                    {

                        foreach (var itemId in request.SupervisorIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Project.ToString().ToLower() && (request.ProjectIds != null && request.ProjectIds.Count > 0))
                    {

                        foreach (var itemId in request.ProjectIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.EmployeeTitle.ToString().ToLower() && (request.EmployeeTitleIds != null && request.EmployeeTitleIds.Count > 0))
                    {

                        foreach (var itemId in request.EmployeeTitleIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Employee.ToString().ToLower() && (request.EmployeeIds != null && request.EmployeeIds.Count > 0))
                    {

                        foreach (var itemId in request.EmployeeIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.PayIncrease.ToString().ToLower())
                    {
                        WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                        wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                        wfapplreqDetail.ApprovalCriteriaId = item.Id;
                        wfapplreqDetail.ApprovalCriteriaValue = request.FromPayIncrease.ToString();
                        wfapplreqDetail.ApprovalCriteriaValueOther = request.ToPayIncrease.ToString();
                        if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                        {
                            wfapplreqDetailLst.Add(wfapplreqDetail);
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.PoType.ToString().ToLower() && (request.POTypeIds != null && request.POTypeIds.Count > 0))
                    {

                        foreach (var itemId in request.POTypeIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Vendor.ToString().ToLower() && request.VendorIds != null)
                    {
                        foreach (var itemId in request.VendorIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.PaymentMethod.ToString().ToLower() && (request.PaymentMethodIds != null && request.PaymentMethodIds.Count > 0))
                    {
                        foreach (var itemId in request.PaymentMethodIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if ((item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.LeaseLocation.ToString().ToLower() || item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Location.ToString().ToLower()) && (request.LeaseLocationIds != null && request.LeaseLocationIds.Count > 0))
                    {
                        foreach (var itemId in request.LeaseLocationIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.AssetLocation.ToString().ToLower() && (request.AssetLocationIds != null && request.AssetLocationIds.Count > 0))
                    {
                        foreach (var itemId in request.AssetLocationIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.AssetCategory.ToString().ToLower() && (request.AssetCategoryId != null && request.AssetCategoryIds.Count > 0))
                    {
                        foreach (var itemId in request.AssetCategoryIds)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                    else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BillableAsset.ToString().ToLower() && (request.BillableAssets != null && request.BillableAssets.Count > 0))
                    {
                        foreach (var itemId in request.BillableAssets)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = request.Id.HasValue ? request.Id.Value : 0;
                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = itemId.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                wfapplreqDetailLst.Add(wfapplreqDetail);
                            }
                        }
                    }
                }

                #endregion

                #region Check Duplicate Only Rule No Criteria

                if (request.Id != null && request.Id != 0) // Update
                {
                    IsDuplicate = db.WorkFlowApprovalRequest.Any(p => p.ApprovalTypeId == request.ApprovalTypeId && p.Id != request.Id && p.Status != (int)StatusEnum.Deleted);
                    if (IsDuplicate)
                    {
                        if (db.WorkFlowApprovalRequestDetail.Where(r => r.WorkFlowApprovalRequestId == request.Id).Count() > 0)
                        {
                            IsDuplicate = false;
                        }
                    }
                }
                else // ADD
                {
                    IsDuplicate = db.WorkFlowApprovalRequest.Any(p => p.ApprovalTypeId == request.ApprovalTypeId && p.Status != (int)StatusEnum.Deleted);
                    if (IsDuplicate)
                    {
                        if (wfapplreqDetailLst.Count() > 0)
                        {
                            IsDuplicate = false;
                        }
                    }
                }

                if (IsDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Approval rule {CommonString.AlreadyExist}";
                    return response;
                }

                #endregion

                #region Check Duplicate With Criteria and Value


                List<WorkFlowApprovalRequest> wfarlist = new List<WorkFlowApprovalRequest>();
                if (request.Id != null && request.Id != 0) // Update
                {
                    wfarlist = db.WorkFlowApprovalRequest.Where(r => r.ApprovalTypeId == request.ApprovalTypeId && r.Id != request.Id && r.Status != (int)StatusEnum.Deleted).ToList();
                }
                else // Add
                {
                    wfarlist = db.WorkFlowApprovalRequest.Where(r => r.ApprovalTypeId == request.ApprovalTypeId && r.Status != (int)StatusEnum.Deleted).ToList();
                }

                foreach (var witem in wfarlist)
                {
                    var wfard = db.WorkFlowApprovalRequestDetail.Where(r => r.WorkFlowApprovalRequestId == witem.Id).ToList();

                    if (wfard != null && wfard.Count > 0)
                    {

                        var approvalCritIds = wfard.Select(p => p.ApprovalCriteriaId).Distinct().ToHashSet();
                        var approvalCritValues = wfard.Select(p => p.ApprovalCriteriaValue).Distinct().ToHashSet();

                        var reqapprovalCritIds = wfapplreqDetailLst.Select(p => p.ApprovalCriteriaId).Distinct().ToHashSet();
                        var reqapprovalCritValues = wfapplreqDetailLst.Select(p => p.ApprovalCriteriaValue).Distinct().ToHashSet();

                        // Match Ids & Values
                        bool allMatchIds = approvalCritIds.SetEquals(reqapprovalCritIds);
                        bool allMatchValue = approvalCritValues.SetEquals(reqapprovalCritValues);

                        if (allMatchIds && allMatchValue)
                        {
                            IsDuplicate = true;
                            break;
                        }
                    }
                }

                if (IsDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Approval rule {CommonString.AlreadyExist}";
                    return response;
                }

                #endregion

                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {

                    string actionForHistory = "", savemsg = "";
                    WorkFlowApprovalRequest wfapplreq;
                    if (request.Id != null)//Update
                    {
                        wfapplreq = db.WorkFlowApprovalRequest.FirstOrDefault(p => p.Id == request.Id);
                        wfapplreq.UpdatedBy = request.UpdatedBy;
                        wfapplreq.UpdatedDate = request.UpdatedDate;
                        db.Entry(wfapplreq).State = EntityState.Modified;
                        actionForHistory = CommonString.Edited;
                        savemsg = "updated";
                    }
                    else //Insert
                    {
                        wfapplreq = new WorkFlowApprovalRequest
                        {
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            Status = (int)StatusEnum.Active
                        };
                        db.WorkFlowApprovalRequest.Add(wfapplreq);
                        actionForHistory = CommonString.Added;
                        savemsg = "created";
                    }


                    wfapplreq.ApprovalTypeId = request.ApprovalTypeId;
                    wfapplreq.HierarchyLevel = request.HierarchyLevel;
                    wfapplreq.Approver1 = request.Approver1;
                    wfapplreq.AlternateApprover1 = request.AlterneteApprover1;
                    wfapplreq.Approver2 = request.Approver2;
                    wfapplreq.AlternateApprover2 = request.AlterneteApprover2;
                    wfapplreq.Approver3 = request.Approver3;
                    wfapplreq.AlternateApprover3 = request.AlterneteApprover3;
                    wfapplreq.IsSendAlertAlternateApprover = request.IsSendAlertAlternateApprover;
                    wfapplreq.IsApproversApproveOwntransactions = request.IsApproversApproveOwntransactions;
                    wfapplreq.Status = (int)StatusEnum.Active;
                    wfapplreq.MainBranchId = request.MainBranchLocationId;

                    db.SaveChanges();

                    if (request.Id != null)
                    {
                        #region Remove Old Detail Table Entry

                        List<WorkFlowApprovalRequestDetail> oldwfapplreqMapping = db.WorkFlowApprovalRequestDetail.Where(p => p.WorkFlowApprovalRequestId == wfapplreq.Id).ToList();
                        if (oldwfapplreqMapping != null && oldwfapplreqMapping.Count > 0)
                        {
                            db.WorkFlowApprovalRequestDetail.RemoveRange(oldwfapplreqMapping);
                            db.SaveChanges();
                        }

                        List<WorkFlowApprovalExemptedUsers> oldwfapplreqUserMappingList = db.WorkFlowApprovalExemptedUsers.Where(p => p.WorkFlowApprovalRequestId == wfapplreq.Id).ToList();
                        if (oldwfapplreqUserMappingList != null && oldwfapplreqUserMappingList.Count > 0)
                        {
                            db.WorkFlowApprovalExemptedUsers.RemoveRange(oldwfapplreqUserMappingList);
                            db.SaveChanges();
                        }

                        List<WorkFlowApprovalRequestDeparments> oldwfapplreqdeptList = db.WorkFlowApprovalRequestDeparments.Where(p => p.WorkFlowReqId == wfapplreq.Id).ToList();
                        if (oldwfapplreqdeptList != null && oldwfapplreqdeptList.Count > 0)
                        {
                            db.WorkFlowApprovalRequestDeparments.RemoveRange(oldwfapplreqdeptList);
                            db.SaveChanges();
                        }

                        #endregion
                    }

                    if (request.DepartmentId != null && request.DepartmentId.Count > 0)
                    {
                        var approvalcretDeptId = db.WorkFlowApprovalCriteria.FirstOrDefault(r => r.ApprovalTypeId == request.ApprovalTypeId && r.CriteriaName == "Department").Id;

                        foreach (var ditem in request.DepartmentId)
                        {
                            WorkFlowApprovalRequestDeparments wfard = new WorkFlowApprovalRequestDeparments();
                            wfard.WorkFlowReqId = wfapplreq.Id;
                            wfard.ApprovalCriteriaId = approvalcretDeptId;
                            wfard.DepartmentId = ditem;
                            db.WorkFlowApprovalRequestDeparments.Add(wfard);
                            db.SaveChanges();
                        }
                    }

                    #region Insert In Detail Table 
                    var approvalcret = db.WorkFlowApprovalCriteria.Where(r => r.ApprovalTypeId == request.ApprovalTypeId && r.Status == (int)StatusEnum.Active).ToList();
                    foreach (var item in approvalcret)
                    {

                        if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BranchLocation.ToString().ToLower() && request.BranchLocationId != 0)
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                            wfapplreqDetail.Status = (int)StatusEnum.Active;
                            wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                            wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = request.BranchLocationId.ToString();

                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                db.SaveChanges();
                            }
                        }
                        ////else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Department.ToString().ToLower() && request.DepartmentId != null && request.DepartmentId.Count > 0)
                        ////{
                        ////    wfapplreqDetail.ApprovalCriteriaId = item.Id;
                        ////    wfapplreqDetail.ApprovalCriteriaValue = request.DepartmentId.ToString();
                        ////}
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BidClass.ToString().ToLower() && (request.BidClassIds != null && request.BidClassIds.Count > 0))
                        {
                            foreach (var bcitem in request.BidClassIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = bcitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BidItem.ToString().ToLower() && (request.BidItemIds != null && request.BidItemIds.Count > 0))
                        {
                            foreach (var bcitem in request.BidItemIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = bcitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.ItemCategory.ToString().ToLower() && (request.ItemCategoryIds != null && request.ItemCategoryIds.Count > 0))
                        {
                            foreach (var ictitem in request.ItemCategoryIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = ictitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.ItemClass.ToString().ToLower() && (request.ItemClassIds != null && request.ItemClassIds.Count > 0))
                        {
                            foreach (var icitem in request.ItemClassIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.AttachtoCustomerRate.ToString().ToLower())
                        {

                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                            wfapplreqDetail.Status = (int)StatusEnum.Active;
                            wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                            wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = request.AttachtoCustomerRate != null ? request.AttachtoCustomerRate.ToString() : null;
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                db.SaveChanges();
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.User.ToString().ToLower() && (request.UserIds != null && request.UserIds.Count > 0))
                        {
                            foreach (var icitem in request.UserIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Amount.ToString().ToLower())
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                            wfapplreqDetail.Status = (int)StatusEnum.Active;
                            wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                            wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = request.FromAmount.ToString();
                            wfapplreqDetail.ApprovalCriteriaValueOther = request.ToAmount.ToString();

                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                db.SaveChanges();
                            }

                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Customer.ToString().ToLower() && (request.CustomerIds != null && request.CustomerIds.Count > 0))
                        {
                            foreach (var icitem in request.CustomerIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if ((item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.CustomerRep.ToString().ToLower() || item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.CustomerRepresentative.ToString().ToLower()) && (request.CustomerRepIds != null && request.CustomerRepIds.Count > 0))
                        {
                            foreach (var icitem in request.CustomerRepIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.JobClassType.ToString().ToLower() && (request.JobClassTypeIds != null && request.JobClassTypeIds.Count > 0))
                        {
                            foreach (var icitem in request.JobClassTypeIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BillingType.ToString().ToLower() && (request.BillTypeIds != null && request.BillTypeIds.Count > 0))
                        {
                            foreach (var icitem in request.BillTypeIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.CustomerLocation.ToString().ToLower() && (request.CustomerLocationIds != null && request.CustomerLocationIds.Count > 0))
                        {
                            foreach (var icitem in request.CustomerLocationIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Supervisor.ToString().ToLower() && (request.SupervisorIds != null && request.SupervisorIds.Count > 0))
                        {
                            foreach (var icitem in request.SupervisorIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Project.ToString().ToLower() && (request.ProjectIds != null && request.ProjectIds.Count > 0))
                        {
                            foreach (var icitem in request.ProjectIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.EmployeeTitle.ToString().ToLower() && (request.EmployeeTitleIds != null && request.EmployeeTitleIds.Count > 0))
                        {
                            foreach (var icitem in request.EmployeeTitleIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Employee.ToString().ToLower() && (request.EmployeeIds != null && request.EmployeeIds.Count > 0))
                        {
                            foreach (var icitem in request.EmployeeIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.PayIncrease.ToString().ToLower())
                        {
                            WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                            wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                            wfapplreqDetail.Status = (int)StatusEnum.Active;
                            wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                            wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                            wfapplreqDetail.ApprovalCriteriaId = item.Id;
                            wfapplreqDetail.ApprovalCriteriaValue = request.FromPayIncrease.ToString();
                            wfapplreqDetail.ApprovalCriteriaValueOther = request.ToPayIncrease.ToString();
                            if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                            {
                                db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                db.SaveChanges();
                            }

                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.PoType.ToString().ToLower() && (request.POTypeIds != null && request.POTypeIds.Count > 0))
                        {
                            foreach (var icitem in request.POTypeIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Vendor.ToString().ToLower() && request.VendorIds != null)
                        {
                            foreach (var icitem in request.VendorIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.PaymentMethod.ToString().ToLower() && (request.PaymentMethodIds != null && request.PaymentMethodIds.Count > 0))
                        {
                            foreach (var icitem in request.PaymentMethodIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if ((item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.LeaseLocation.ToString().ToLower() || item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Location.ToString().ToLower()) && (request.LeaseLocationIds != null && request.LeaseLocationIds.Count > 0))
                        {
                            foreach (var icitem in request.LeaseLocationIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.AssetLocation.ToString().ToLower() && (request.AssetLocationIds != null && request.AssetLocationIds.Count > 0))
                        {
                            foreach (var icitem in request.AssetLocationIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.AssetCategory.ToString().ToLower() && (request.AssetCategoryIds != null && request.AssetCategoryIds.Count > 0))
                        {
                            foreach (var icitem in request.AssetCategoryIds)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (item.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BillableAsset.ToString().ToLower() && (request.BillableAsset != null && request.BillableAssets.Count > 0))
                        {
                            foreach (var icitem in request.BillableAssets)
                            {
                                WorkFlowApprovalRequestDetail wfapplreqDetail = new WorkFlowApprovalRequestDetail();
                                wfapplreqDetail.WorkFlowApprovalRequestId = wfapplreq.Id;
                                wfapplreqDetail.Status = (int)StatusEnum.Active;
                                wfapplreqDetail.CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy;
                                wfapplreqDetail.CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate;

                                wfapplreqDetail.ApprovalCriteriaId = item.Id;
                                wfapplreqDetail.ApprovalCriteriaValue = icitem.ToString();
                                if (wfapplreqDetail.ApprovalCriteriaId != 0 && !string.IsNullOrEmpty(wfapplreqDetail.ApprovalCriteriaValue))
                                {
                                    db.WorkFlowApprovalRequestDetail.Add(wfapplreqDetail);
                                    db.SaveChanges();
                                }
                            }
                        }
                    }

                    #endregion

                    #region Insert In WorkFlowApprovalExemptedUsers
                    List<WorkFlowApprovalExemptedUsers> wfapplreqExeUserMapping = request.WorkFlowExemptedUsersMappingViewModels.Where(r => r.IsUsed == true).Select(p => new WorkFlowApprovalExemptedUsers
                    {
                        WorkFlowApprovalRequestId = wfapplreq.Id,
                        ApproverUserId = p.UserId,
                        Status = (int)StatusEnum.Active,
                        CreatedDate = request.Id == null ? request.CreatedDate : (DateTime)request.UpdatedDate,
                        CreatedBy = request.Id == null ? request.CreatedBy : (Guid)request.UpdatedBy
                    }).ToList();
                    if (wfapplreqExeUserMapping != null && wfapplreqExeUserMapping.Count > 0)
                    {
                        db.WorkFlowApprovalExemptedUsers.AddRange(wfapplreqExeUserMapping);
                        db.SaveChanges();

                    }

                    #endregion



                    #region Manage History Table - Inserting Record

                    //wfapplreqHistory wfapplreqHistory = new wfapplreqHistory()
                    //{
                    //    wfapplreqHistoryId = Guid.NewGuid(),
                    //    wfapplreqId = wfapplreq.wfapplreqId,
                    //    EffectDate = request.UpdatedDate.HasValue ? request.UpdatedDate.Value : request.CreatedDate,
                    //    Action = actionForHistory,
                    //    ChangesMadeBy = changesMadeBy,
                    //    Notes = "",
                    //};
                    //db.wfapplreqHistory.Add(wfapplreqHistory);

                    #endregion

                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Workflow Create Approval Request has been successfully {savemsg}.";
                    response.Data = wfapplreq.Id;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"WorkFlowApprovalRepo Save - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Workflow Create Approval Request {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo Save - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Workflow Create Approval Request {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetWorkFlowApproval(int id)
        {
            ApiResponseModel res = new ApiResponseModel();
            try
            {
                List<SelectListItem> HierarchyLevel = new List<SelectListItem> {
                    new SelectListItem() { Text = "1", Value = "1" },
                    new SelectListItem() { Text = "2", Value = "2" },
                    new SelectListItem() { Text = "3", Value = "3" }
                };

                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };

                WorkFlowApprovalRequestViewModel WorkFlowApprovaldata = (from wfan in db.WorkFlowApprovalRequest
                                                                         join wfat in db.WorkFlowApprovalType on wfan.ApprovalTypeId equals wfat.Id
                                                                         where wfan.Id == id
                                                                         select new WorkFlowApprovalRequestViewModel
                                                                         {
                                                                             Id = wfan.Id,
                                                                             ApprovalName = wfat.ApprovalName,
                                                                             HierarchyLevel = wfan.HierarchyLevel,
                                                                             ApprovalTypeId = wfan.ApprovalTypeId,
                                                                             Approver1 = wfan.Approver1,
                                                                             Approver2 = wfan.Approver2,
                                                                             Approver3 = wfan.Approver3,
                                                                             AlterneteApprover1 = wfan.AlternateApprover1,
                                                                             AlterneteApprover2 = wfan.AlternateApprover2,
                                                                             AlterneteApprover3 = wfan.AlternateApprover3,
                                                                             IsSendAlertAlternateApprover = wfan.IsSendAlertAlternateApprover,
                                                                             IsApproversApproveOwntransactions = wfan.IsApproversApproveOwntransactions,
                                                                             MainBranchLocationId = (int)wfan.MainBranchId
                                                                         }).FirstOrDefault();
                if (WorkFlowApprovaldata == null)
                {
                    res.Message = CommonString.NoRecordFound;
                    res.Code = (int)HttpStatusCode.NotFound;
                    return res;
                }
                var exempteduserId = db.WorkFlowApprovalExemptedUsers.Where(p => p.WorkFlowApprovalRequestId == WorkFlowApprovaldata.Id);

                var exmDept = db.WorkFlowApprovalRequestDeparments.Where(r => r.WorkFlowReqId == id).ToList();

                if (exmDept.Count() > 0)
                {
                    WorkFlowApprovaldata.WorkFlowExemptedUsersMappingViewModels = (from d in db.Department
                                                                                   join wf in db.WorkFlowApprovalRequestDeparments on d.DepartmentId equals wf.DepartmentId
                                                                                   where d.Status == (int)StatusEnum.Active && wf.WorkFlowReqId == id
                                                                                   orderby d.DepartmentName ascending
                                                                                   select new WorkFlowExemptedUsersMappingViewModel
                                                                                   {
                                                                                       DepartmentName = d.DepartmentName,
                                                                                       DepartmentId = d.DepartmentId,
                                                                                       ExempUserList = db.Employee
                                                                                           .Where(u => u.Status == (int)StatusEnum.Active &&
                                                                                                       !string.IsNullOrEmpty(u.DepartmentIds) &&
                                                                                                       ("," + u.DepartmentIds + ",").Contains("," + d.DepartmentId + ","))
                                                                                           .AsEnumerable()
                                                                                           .Select(u => new ExemptedUserViewModel
                                                                                           {
                                                                                               UserId = u.ID,
                                                                                               UserName = u.FirstName + " " + u.LastName,
                                                                                               DepartmentId = d.DepartmentId
                                                                                           })
                                                                                           .OrderBy(r => r.UserName)
                                                                                           .ToList()
                                                                                   })
                                                                                   .AsEnumerable()
                                                                                   .Where(wf => wf.ExempUserList.Any())
                                                                                   .ToList();
                }
                else
                {
                    WorkFlowApprovaldata.WorkFlowExemptedUsersMappingViewModels = (from d in db.Department
                                                                                   where d.Status == (int)StatusEnum.Active
                                                                                   orderby d.DepartmentName ascending
                                                                                   select new WorkFlowExemptedUsersMappingViewModel
                                                                                   {
                                                                                       DepartmentName = d.DepartmentName,
                                                                                       DepartmentId = d.DepartmentId,
                                                                                       ExempUserList = db.Employee
                                                                                           .Where(u => u.Status == (int)StatusEnum.Active &&
                                                                                                       !string.IsNullOrEmpty(u.DepartmentIds) &&
                                                                                                       ("," + u.DepartmentIds + ",").Contains("," + d.DepartmentId + ","))
                                                                                           .AsEnumerable()
                                                                                           .Select(u => new ExemptedUserViewModel
                                                                                           {
                                                                                               UserId = u.ID,
                                                                                               UserName = u.FirstName + " " + u.LastName,
                                                                                               DepartmentId = d.DepartmentId
                                                                                           })
                                                                                           .OrderBy(r => r.UserName)
                                                                                           .ToList()
                                                                                   })
                                                                                   .AsEnumerable()
                                                                                   .Where(wf => wf.ExempUserList.Any())
                                                                                   .ToList();
                }


                WorkFlowApprovaldata.ListOfApprovalType = (from wat in db.WorkFlowApprovalType
                                                           where wat.Status == (int)StatusEnum.Active
                                                           orderby wat.ApprovalName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = wat.ApprovalName,
                                                               Value = wat.Id.ToString(),
                                                           }).ToList();
                WorkFlowApprovaldata.ListOfHierarchyLevel = HierarchyLevel;
                WorkFlowApprovaldata.ListOfBranchLocation = (from bl in db.BranchLocation
                                                             where bl.Status == (int)StatusEnum.Active
                                                             orderby bl.BranchLocationName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = bl.BranchLocationName,
                                                                 Value = bl.BranchId.ToString(),
                                                             }).ToList();
                WorkFlowApprovaldata.ListOfDepartment = (from bl in db.Department
                                                         where bl.Status == (int)StatusEnum.Active
                                                         orderby bl.DepartmentName ascending
                                                         select new SelectListItem()
                                                         {
                                                             Text = bl.DepartmentName,
                                                             Value = bl.DepartmentId.ToString(),
                                                         }).ToList();
                WorkFlowApprovaldata.ListOfAssetCategoryItem = (from bl in db.AssetCategory
                                                                where bl.Status == (int)StatusEnum.Active
                                                                orderby bl.AssetCategoryName ascending
                                                                select new SelectListItem()
                                                                {
                                                                    Text = bl.AssetCategoryName,
                                                                    Value = bl.AssetCategoryId.ToString(),
                                                                }).ToList();
                WorkFlowApprovaldata.ListOfAssetLocationItem = (from bl in db.AssetLocation
                                                                where bl.Status == (int)StatusEnum.Active
                                                                orderby bl.AssetLocationName ascending
                                                                select new SelectListItem()
                                                                {
                                                                    Text = bl.AssetLocationName,
                                                                    Value = bl.AssetLocationId.ToString(),
                                                                }).ToList();
                WorkFlowApprovaldata.ListOfAssetBillable = yesNoList;
                WorkFlowApprovaldata.ListOfApprover = (from u in db.Employee
                                                       //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                       //join r in db.Role on ur.RoleId equals r.RoleId
                                                       //where r.Status == (int)StatusEnum.Active
                                                       where u.Status == (int)StatusEnum.Active
                                                       //&& r.RoleName.Contains("Employee")
                                                       //&& u.IsEnable == true
                                                       orderby u.FirstName + ' ' + u.LastName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = u.FirstName + ' ' + u.LastName,
                                                           Value = u.ID.ToString(),
                                                       }).ToList();
                WorkFlowApprovaldata.ListOfBidClass = (from cst in db.BidClassMaster
                                                       where cst.Status == (int)StatusEnum.Active
                                                       orderby cst.BidClassName
                                                       select new SelectListItem()
                                                       {
                                                           Text = cst.BidClassName,
                                                           Value = cst.BidClassId.ToString(),
                                                       }).ToList();
                WorkFlowApprovaldata.ListOfBidItem = (from cst in db.BidItemMaster
                                                      where cst.Status == (int)StatusEnum.Active
                                                      orderby cst.BidItemName
                                                      select new SelectListItem()
                                                      {
                                                          Text = cst.BidItemName,
                                                          Value = cst.BidItemId.ToString(),
                                                      }).ToList();
                var branchIdStr = WorkFlowApprovaldata.MainBranchLocationId.ToString();

                WorkFlowApprovaldata.ListOfSupervisor = db.Employee
                    .Where(u => u.Status == (int)StatusEnum.Active)
                    .Join(db.EmployeeTitle, u => u.EmployeeTitleId, et => et.EmployeeTitleId, (u, et) => new { u, et })
                    .AsEnumerable()
                    .Where(x => x.et.IsSupervisor &&
                                x.u.BranchLocationIds.Split(',').Contains(branchIdStr))
                    .OrderBy(x => x.u.FirstName + " " + x.u.LastName)
                    .Select(x => new SelectListItem
                    {
                        Text = x.u.FirstName + " " + x.u.LastName,
                        Value = x.u.ID.ToString()
                    })
                    .ToList();
                WorkFlowApprovaldata.ListOfItemCategory = (from sm in db.ItemCategory
                                                           where sm.Status == (int)StatusEnum.Active
                                                           orderby sm.ItemCategoryName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = sm.ItemCategoryName,
                                                               Value = sm.ItemCategoryId.ToString(),
                                                           }).ToList();
                WorkFlowApprovaldata.ListOfItemClass = (from sm in db.ItemClass
                                                        join jctbm in db.ItemClassBranchMapping on sm.ItemClassId equals jctbm.ItemClassId
                                                        where sm.Status == (int)StatusEnum.Active && jctbm.BranchId == WorkFlowApprovaldata.MainBranchLocationId
                                                        orderby sm.ItemClassName ascending
                                                        select new SelectListItem()
                                                        {
                                                            Text = sm.ItemClassName,
                                                            Value = sm.ItemClassId.ToString(),
                                                        }).ToList();
                WorkFlowApprovaldata.ListOfCustomer = (from r in db.Customer
                                                       join jctbm in db.BranchLocationCustomerMapping on r.CustomerId equals jctbm.CustomerId
                                                       where r.Status == (int)StatusEnum.Active && jctbm.BranchId == WorkFlowApprovaldata.MainBranchLocationId
                                                       orderby r.CustomerName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = r.CustomerName,
                                                           Value = r.CustomerId.ToString(),
                                                       }).ToList();
                WorkFlowApprovaldata.ListOfCustomerRep = (from r in db.CustomerForeman
                                                          where r.Status == (int)StatusEnum.Active
                                                          orderby (r.FirstName + " " + r.LastName) ascending
                                                          select new SelectListItem()
                                                          {
                                                              Text = r.FirstName + " " + r.LastName,
                                                              Value = r.CustomerForemanId.ToString(),
                                                          }).ToList();
                WorkFlowApprovaldata.ListOfEmployeeTitle = (from r in db.EmployeeTitle
                                                            where r.Status == (int)StatusEnum.Active
                                                            orderby r.EmployeeTitleName ascending
                                                            select new SelectListItem()
                                                            {
                                                                Text = r.EmployeeTitleName,
                                                                Value = r.EmployeeTitleId.ToString(),
                                                            }).ToList();
                WorkFlowApprovaldata.ListOfPaymentMethod = (from ru in db.EquipmentPaymentMethod
                                                            join pm in db.PaymentLocationMaster on ru.LocationId equals pm.Id
                                                            where ru.Status == (int)StatusEnum.Active && pm.PaymentLocationName == "Purchase Order"
                                                            orderby ru.PaymentMethodName ascending
                                                            select new SelectListItem()
                                                            {
                                                                Text = ru.PaymentMethodName,
                                                                Value = ru.EquipmentPaymentId.ToString(),
                                                            }).ToList();
                WorkFlowApprovaldata.ListOfVendor = (from dpt in db.VendorMaster
                                                     where dpt.Status == (int)StatusEnum.Active
                                                     orderby dpt.VendorName ascending
                                                     select new SelectListItem()
                                                     {
                                                         Text = dpt.VendorName,
                                                         Value = dpt.Id.ToString(),
                                                     }).ToList();
                WorkFlowApprovaldata.ListOfLeaseLocation = (from r in db.LeaseLocation
                                                            where r.Status == (int)StatusEnum.Active
                                                            ////&& r.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                            orderby r.LeaseLocationName ascending
                                                            select new SelectListItem()
                                                            {
                                                                Text = r.LeaseLocationName,
                                                                Value = r.LeaseLocationId.ToString(),
                                                            }).ToList();
                WorkFlowApprovaldata.ListOfProjects = (from p in db.Project
                                                       where p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved
                                                       ////&& p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                       orderby p.ProjectName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = p.ProjectName,
                                                           Value = p.ProjectId.ToString(),
                                                       }).ToList();
                WorkFlowApprovaldata.ListOfEmployee = (from u in db.Employee
                                                       //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                       //join r in db.Role on ur.RoleId equals r.RoleId
                                                       //where r.Status == (int)StatusEnum.Active
                                                       where u.Status == (int)StatusEnum.Active
                                                       //&& r.RoleName == "Employee"
                                                       orderby u.FirstName + ' ' + u.LastName
                                                       select new SelectListItem()
                                                       {
                                                           Text = u.FirstName + ' ' + u.LastName,
                                                           Value = u.ID.ToString()
                                                       }).ToList();
                WorkFlowApprovaldata.ListOfPOType = (from rt in db.PORecurringType
                                                     where rt.Status == (int)StatusEnum.Active
                                                     orderby rt.PORecurringTypeName ascending
                                                     select new SelectListItem()
                                                     {
                                                         Text = rt.PORecurringTypeName,
                                                         Value = rt.PORecurringTypeId.ToString(),
                                                     }).ToList();
                WorkFlowApprovaldata.ListOfJobClassType = (from jct in db.JobClassType
                                                           join jctbm in db.JobClassTypeBranchMapping on jct.JobClassTypeId equals jctbm.JobClassTypeId
                                                           where jct.Status == (int)StatusEnum.Active && jctbm.BranchId == WorkFlowApprovaldata.MainBranchLocationId
                                                           orderby jct.JobClassTypeName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = jct.JobClassTypeName,
                                                               Value = jct.JobClassTypeId.ToString(),
                                                           }).ToList();
                WorkFlowApprovaldata.ListOfBillType = (from bt in db.FieldTicketBilingType
                                                       join btbm in db.BilingTypeBranchMapping on bt.BilingTypeId equals btbm.BilingTypeId
                                                       where bt.Status == (int)StatusEnum.Active && btbm.BranchId == WorkFlowApprovaldata.MainBranchLocationId
                                                       orderby bt.BilingTypeName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = bt.BilingTypeName,
                                                           Value = bt.BilingTypeId.ToString(),
                                                       }).ToList();
                WorkFlowApprovaldata.DepartmentId = (from am in db.WorkFlowApprovalRequestDeparments
                                                     where am.WorkFlowReqId == id
                                                     select am.DepartmentId).ToList();

                foreach (Guid selectedValue in WorkFlowApprovaldata.DepartmentId)
                {
                    foreach (SelectListItem item in WorkFlowApprovaldata.ListOfDepartment)
                    {
                        if (selectedValue.ToString() == item.Value.ToLower())
                            item.Selected = true;
                    }
                }

                if (WorkFlowApprovaldata.WorkFlowExemptedUsersMappingViewModels.Count > 0)
                {
                    var exempteduserIds = exempteduserId.Select(p => p.ApproverUserId).ToList();
                    foreach (var item in WorkFlowApprovaldata.WorkFlowExemptedUsersMappingViewModels)
                    {
                        var filteredUsers = item.ExempUserList.Where(p => exempteduserIds.Contains(p.UserId)).ToList();
                        foreach (var user in filteredUsers)
                        {
                            user.IsUsed = true;
                        }
                    }

                }

                #region Get In Detail Table 
                var approvalcret = db.WorkFlowApprovalRequestDetail.Where(r => r.WorkFlowApprovalRequestId == WorkFlowApprovaldata.Id).ToList();
                foreach (var item in approvalcret)
                {
                    var approvalCriteria = db.WorkFlowApprovalCriteria.Where(r => r.Id == item.ApprovalCriteriaId).FirstOrDefault();
                    if (approvalCriteria != null)
                    {
                        if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BranchLocation.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.BranchLocationId = Convert.ToInt16(item.ApprovalCriteriaValue);
                        }
                        //else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Department.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        //{
                        //    WorkFlowApprovaldata.DepartmentId = Guid.Parse(item.ApprovalCriteriaValue);
                        //}
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BidClass.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.BidClassIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.BidClassIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfBidClass)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BidItem.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.BidItemIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.BidItemIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfBidItem)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.ItemCategory.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.ItemCategoryIds.Add(Convert.ToInt16(item.ApprovalCriteriaValue));

                            foreach (long selectedValue in WorkFlowApprovaldata.ItemCategoryIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfItemCategory)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.ItemClass.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.ItemClassIds.Add(Convert.ToInt16(item.ApprovalCriteriaValue));

                            foreach (long selectedValue in WorkFlowApprovaldata.ItemClassIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfItemClass)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }

                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.AttachtoCustomerRate.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.AttachtoCustomerRate = Convert.ToString(item.ApprovalCriteriaValue);
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.User.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.UserIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.UserIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfApprover)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Amount.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.FromAmount = !string.IsNullOrEmpty(item.ApprovalCriteriaValue) ? (decimal?)Convert.ToDecimal(item.ApprovalCriteriaValue) : (decimal?)null;
                            WorkFlowApprovaldata.ToAmount = !string.IsNullOrEmpty(item.ApprovalCriteriaValueOther) ? (decimal?)Convert.ToDecimal(item.ApprovalCriteriaValueOther) : (decimal?)null;
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Customer.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.CustomerIds.Add(Convert.ToInt16(item.ApprovalCriteriaValue));

                            foreach (long selectedValue in WorkFlowApprovaldata.CustomerIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfCustomer)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if ((approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.CustomerRep.ToString().ToLower() || approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.CustomerRepresentative.ToString().ToLower()) && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.CustomerRepIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.CustomerRepIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfCustomerRep)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.JobClassType.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.JobClassTypeIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.JobClassTypeIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfJobClassType)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BillingType.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.BillTypeIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.BillTypeIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfBillType)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.CustomerLocation.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.CustomerLocationIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.CustomerLocationIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfLeaseLocation)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Supervisor.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.SupervisorIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.SupervisorIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfSupervisor)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Project.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.ProjectIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.ProjectIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfProjects)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.EmployeeTitle.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.EmployeeTitleIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.EmployeeTitleIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfEmployeeTitle)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Employee.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.EmployeeIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.EmployeeIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfEmployee)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.PayIncrease.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.FromPayIncrease = !string.IsNullOrEmpty(item.ApprovalCriteriaValue) ? Convert.ToDecimal(item.ApprovalCriteriaValue) : 0;
                            WorkFlowApprovaldata.ToPayIncrease = !string.IsNullOrEmpty(item.ApprovalCriteriaValue) ? Convert.ToDecimal(item.ApprovalCriteriaValueOther) : 0;
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.PoType.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.POTypeIds.Add(Convert.ToInt16(item.ApprovalCriteriaValue));

                            foreach (long selectedValue in WorkFlowApprovaldata.POTypeIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfPOType)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Vendor.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.VendorIds.Add(Convert.ToInt16(item.ApprovalCriteriaValue));

                            foreach (long selectedValue in WorkFlowApprovaldata.VendorIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfVendor)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.PaymentMethod.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.PaymentMethodIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.PaymentMethodIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfPaymentMethod)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if ((approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.LeaseLocation.ToString().ToLower() || approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.Location.ToString().ToLower()) && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.LeaseLocationIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.LeaseLocationIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfLeaseLocation)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.BillableAsset.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.BillableAssets.Add(item.ApprovalCriteriaValue);

                            foreach (string selectedValue in WorkFlowApprovaldata.BillableAssets)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfAssetBillable)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.AssetCategory.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.AssetCategoryIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.AssetCategoryIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfAssetCategoryItem)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                        else if (approvalCriteria.CriteriaName.ToLower().Replace(" ", "") == WorkFlowApprovalCriteriaEnum.AssetLocation.ToString().ToLower() && !string.IsNullOrEmpty(item.ApprovalCriteriaValue))
                        {
                            WorkFlowApprovaldata.AssetLocationIds.Add(Guid.Parse(item.ApprovalCriteriaValue));

                            foreach (Guid selectedValue in WorkFlowApprovaldata.AssetLocationIds)
                            {
                                foreach (SelectListItem ictem in WorkFlowApprovaldata.ListOfAssetLocationItem)
                                {
                                    if (selectedValue.ToString() == ictem.Value.ToLower())
                                        ictem.Selected = true;
                                }
                            }
                        }
                    }
                }

                #endregion

                res.Data = WorkFlowApprovaldata;
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo GetWorkFlowApproval - {ex}");
                res.Code = (int)HttpStatusCode.InternalServerError;
                res.Message = CommonString.InternalServerError;
            }
            return res;
        }

        public WorkFlowApprovalRequestViewModel FillBranchMappingData(long branchLocationId)
        {
            try
            {
                WorkFlowApprovalRequestViewModel jobTicketViewModel = new WorkFlowApprovalRequestViewModel
                {
                    //ListOfDepartment = (from dpt in db.Department
                    //                    where dpt.Status == (int)StatusEnum.Active && dpt.BranchLocationId == branchLocationId
                    //                    orderby dpt.DepartmentName ascending
                    //                    select new SelectListItem()
                    //                    {
                    //                        Text = dpt.DepartmentName,
                    //                        Value = dpt.DepartmentId.ToString(),
                    //                    }).ToList(),

                    ListOfDepartment = db.Department
                    .Where(dpt => dpt.Status == (int)StatusEnum.Active)
                    .AsEnumerable()
                    .Where(dpt =>
                        !string.IsNullOrWhiteSpace(dpt.BranchLocationIds) &&
                        dpt.BranchLocationIds
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(id => long.TryParse(id, out var val) ? val : 0)
                            .Contains(branchLocationId)
                    )
                    .OrderBy(dpt => dpt.DepartmentName)
                    .Select(dpt => new SelectListItem
                    {
                        Text = dpt.DepartmentName,
                        Value = dpt.DepartmentId.ToString()
                    })
                    .ToList(),


                    ListOfBillType = (from bt in db.FieldTicketBilingType
                                      join btbm in db.BilingTypeBranchMapping on bt.BilingTypeId equals btbm.BilingTypeId
                                      where bt.Status == (int)StatusEnum.Active && btbm.BranchId == branchLocationId
                                      orderby bt.BilingTypeName ascending
                                      select new SelectListItem()
                                      {
                                          Text = bt.BilingTypeName,
                                          Value = bt.BilingTypeId.ToString(),
                                      }).ToList(),
                    ListOfSupervisor = (from u in db.Employee // Emp title is supervisour then get user.
                                        join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
                                        where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true
                                         && ("," + u.BranchLocationIds + ",").Contains("," + branchLocationId + ",")
                                        orderby u.FirstName + ' ' + u.LastName ascending
                                        select new SelectListItem()
                                        {
                                            Text = u.FirstName + ' ' + u.LastName,
                                            Value = u.ID.ToString(),
                                        }).ToList(),
                    ListOfJobClassType = (from jct in db.JobClassType
                                          join jctbm in db.JobClassTypeBranchMapping on jct.JobClassTypeId equals jctbm.JobClassTypeId
                                          where jct.Status == (int)StatusEnum.Active && jctbm.BranchId == branchLocationId
                                          orderby jct.JobClassTypeName ascending
                                          select new SelectListItem()
                                          {
                                              Text = jct.JobClassTypeName,
                                              Value = jct.JobClassTypeId.ToString(),
                                          }).ToList(),
                    ListOfCustomer = (from c in db.Customer
                                      join jctbm in db.BranchLocationCustomerMapping on c.CustomerId equals jctbm.CustomerId
                                      where c.Status == (int)StatusEnum.Active && jctbm.BranchId == branchLocationId
                                      orderby c.CustomerName ascending
                                      select new SelectListItem()
                                      {
                                          Text = c.CustomerName,
                                          Value = c.CustomerId.ToString(),
                                      }).ToList(),
                    ListOfItemClass = (from c in db.ItemClass
                                       join jctbm in db.ItemClassBranchMapping on c.ItemClassId equals jctbm.ItemClassId
                                       where c.Status == (int)StatusEnum.Active && jctbm.BranchId == branchLocationId
                                       orderby c.ItemClassName ascending
                                       select new SelectListItem()
                                       {
                                           Text = c.ItemClassName,
                                           Value = c.ItemClassId.ToString(),
                                       }).ToList(),

                };
                return jobTicketViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo FillBranchMappingData - {ex}");
                return null;
            }
        }

        public WorkFlowApprovalRequestViewModel FillDeptUsersData(string deptIds)
        {
            try
            {

                List<Guid> depIds = null;
                if (!string.IsNullOrEmpty(deptIds))
                {
                    depIds = deptIds.Split(',').Select(r => Guid.Parse(r)).ToList();
                }

                WorkFlowApprovalRequestViewModel jobTicketViewModel = new WorkFlowApprovalRequestViewModel
                {

                    WorkFlowExemptedUsersMappingViewModels = (from d in db.Department
                                                              where d.Status == (int)StatusEnum.Active
                                                              && (depIds == null || depIds.Contains(d.DepartmentId))
                                                              orderby d.DepartmentName ascending
                                                              select new WorkFlowExemptedUsersMappingViewModel
                                                              {
                                                                  DepartmentName = d.DepartmentName,
                                                                  DepartmentId = d.DepartmentId,
                                                                  ExempUserList = db.Employee
                                                                      .Where(u => u.Status == (int)StatusEnum.Active &&
                                                                                  !string.IsNullOrEmpty(u.DepartmentIds) &&
                                                                                  ("," + u.DepartmentIds + ",").Contains("," + d.DepartmentId + ","))
                                                                      .AsEnumerable()
                                                                      .Select(u => new ExemptedUserViewModel
                                                                      {
                                                                          UserId = u.ID,
                                                                          UserName = u.FirstName + " " + u.LastName,
                                                                          DepartmentId = d.DepartmentId
                                                                      })
                                                                      .ToList()
                                                              })
                                          .AsEnumerable()
                                          .Where(wf => wf.ExempUserList.Any())
                                          .ToList()
                };
                return jobTicketViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo FillDeptUsersData - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetCustomerData(string customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerDataViewModel customerData = new CustomerDataViewModel();
                #region Common Code 

                List<long> customerIds = null;
                if (!string.IsNullOrEmpty(customerId))
                {
                    customerIds = customerId.Split(',').Select(r => Convert.ToInt64(r)).ToList();

                }
                customerData.ListOfCustomerForeman = (from cf in db.CustomerForeman
                                                      where cf.Status == (int)StatusEnum.Active
                                                      && customerIds.Contains(cf.CustomerId)
                                                      orderby cf.FirstName + ' ' + cf.LastName ascending
                                                      select new SelectListItem()
                                                      {
                                                          Text = cf.FirstName + ' ' + cf.LastName,
                                                          Value = cf.CustomerForemanId.ToString(),
                                                      }).ToList();
                customerData.ListOfLeaseLocation = (from ll in db.LeaseLocation
                                                    orderby ll.LeaseLocationName
                                                    where customerIds.Contains(ll.CustomerId)
                                                    ////&& ll.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                    && ll.Status == (int)StatusEnum.Active
                                                    select new SelectListItem
                                                    {
                                                        Text = ll.LeaseLocationName,
                                                        Value = ll.LeaseLocationId.ToString(),
                                                    }).ToList();
                #endregion
                response.Data = customerData;

            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo GetCustomerData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel FillBidClass(string projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<Guid> projectIds = null;
                if (!string.IsNullOrEmpty(projectId))
                {
                    projectIds = projectId.Split(',').Select(r => Guid.Parse(r)).ToList();

                }

                FillBidClassViewModel fillBidClassViewModel = new FillBidClassViewModel();
                fillBidClassViewModel.ListOfBidClass = (from bd in db.ProjectBidItemDetail
                                                        join bcm in db.BidClassMaster on bd.BidClassId equals bcm.BidClassId
                                                        where bcm.Status == (int)StatusEnum.Active
                                                        where projectIds.Contains(bd.ProjectId)
                                                        orderby bcm.BidClassName
                                                        select new SelectListItem
                                                        {
                                                            Text = bcm.BidClassName,
                                                            Value = bcm.BidClassId.ToString(),
                                                        }).Distinct().ToList();

                if (fillBidClassViewModel.ListOfBidClass == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = fillBidClassViewModel;
                    response.Message = "FillBidClass Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo FillBidClass - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillBidClass failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel FillBidItem(string projectId, string bidClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<Guid> projectIds = null;
                if (!string.IsNullOrEmpty(projectId))
                {
                    projectIds = projectId.Split(',').Select(r => Guid.Parse(r)).ToList();

                }

                List<Guid> bidClassIds = null;
                if (!string.IsNullOrEmpty(projectId))
                {
                    bidClassIds = bidClassId.Split(',').Select(r => Guid.Parse(r)).ToList();

                }

                List<SelectListItem> listOfBidItem = new List<SelectListItem>();

                listOfBidItem = (from bd in db.ProjectBidItemDetail
                                 join bci in db.BidItemMaster on bd.BidItemId equals bci.BidItemId
                                 where bci.Status == (int)StatusEnum.Active
                                 orderby bci.BidItemName
                                 where projectIds.Contains(bd.ProjectId) && bidClassIds.Contains(bci.BidClassId)
                                 select new SelectListItem
                                 {
                                     Text = bci.BidItemName,
                                     Value = bci.BidItemId.ToString(),
                                 }).ToList();
                if (listOfBidItem == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfBidItem;
                    response.Message = "FillBidItem Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo FillBidItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillBidItem failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel FillProject(string custId, string type)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<long> custIds = null;
                if (!string.IsNullOrEmpty(custId))
                {
                    custIds = custId.Split(',').Select(r => Convert.ToInt64(r)).ToList();
                }

                List<SelectListItem> ListOfProject = new List<SelectListItem>();
                ListOfProject = (from p in db.Project
                                 join bcm in db.Customer on p.CustomerId equals bcm.CustomerId
                                 where bcm.Status == (int)StatusEnum.Active
                                 where p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved
                                 ////&& p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                 && custIds.Contains(p.CustomerId)
                                 orderby p.ProjectName ascending
                                 select new SelectListItem
                                 {
                                     Text = p.ProjectName,
                                     Value = p.ProjectId.ToString(),
                                 }).ToList();

                if (type.Contains("C"))
                {
                    var lst = db.ChangeOrderRequest.Where(p => p.ApprovedStatus == 2).Select(p => p.ProjectId).ToList();
                    ListOfProject = ListOfProject.Where(p => lst.Contains(Guid.Parse(p.Value))).ToList();
                }

                if (ListOfProject == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfProject;
                    response.Message = "FillProject Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"WorkFlowApprovalRepo FillProject - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillBidClass failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }
    }
}
