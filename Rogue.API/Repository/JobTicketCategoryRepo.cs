using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public class JobTicketCategoryRepo : IJobTicketCategoryRepo
    {
        private readonly ILogger<JobTicketCategoryRepo> _logger;
        public RogueDbContext db;
        private readonly IEmailNoticeRecipientsRepo _emailNoticeRecipientsRepo;
        private readonly IEmailHelper _emailHelper;
        private IWebHostEnvironment _hostEnvironment;
        private readonly ICommonRepo _commonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;


        public JobTicketCategoryRepo(ILogger<JobTicketCategoryRepo> logger, IWebHostEnvironment environment, RogueDbContext _db, IEmailNoticeRecipientsRepo emailNoticeRecipientsRepo, IEmailHelper emailHelper, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests)
        {
            _emailHelper = emailHelper;
            _logger = logger;
            db = _db;
            _emailNoticeRecipientsRepo = emailNoticeRecipientsRepo;
            _hostEnvironment = environment;
            _commonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;

        }

        public ApiResponseModel GetAllJobTicketCategories(SearchRequestModel searchRequest)
        {
            try
            {
                var response = new ApiResponseModel();
                var query = db.JobTicketCategory
                    .Where(x => x.Status == (int)StatusEnum.Active)
                    .Select(x => new
                    {
                        x.Id,
                        x.Name,
                        x.CreatedDate,
                        x.CreatedBy
                    });

                if (!string.IsNullOrWhiteSpace(searchRequest.searchText))
                {
                    string keyword = searchRequest.searchText.ToLower();
                    query = query.Where(x => x.Name.ToLower().Contains(keyword));
                }

                var total = query.Count();
                var data = query.Skip((searchRequest.request.Page - 1) * searchRequest.request.PageSize)
                                .Take(searchRequest.request.PageSize)
                                .ToList();

                response.Data = new { Data = data, Total = total };
                response.Code = (int)HttpStatusCode.OK;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketCategoryRepo GetAllJobTicketCategories - {ex}");
                return new ApiResponseModel
                {
                    Code = (int)HttpStatusCode.InternalServerError,
                    Message = "Error fetching job ticket categories"
                };
            }
        }

        public ApiResponseModel GetAFENumber(string aFENumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AFENumberViewModel aFENumberViewModel = (from a in db.AFENumber
                                                         where a.Status != (int)StatusEnum.Deleted
                                                               && a.AFENumberId.ToString() == aFENumberId
                                                         select new AFENumberViewModel()
                                                         {
                                                             AFENumberId = a.AFENumberId,
                                                             AFENumberOrAFEProperty = a.AFENumberOrAFEProperty,
                                                             CustomerId = a.CustomerId,
                                                             SubCustomerId = a.SubCustomerId,
                                                             LeaseLocationId = a.LeaseLocationId,
                                                             Note = a.Note,
                                                             ApprovedStatus = a.ApprovedStatus,
                                                             ApprovedBy = a.ApprovedBy,
                                                             RejectReason = a.RejectReason,
                                                             CreatedBy = a.CreatedBy,
                                                             CreatedDate = a.CreatedDate,
                                                             UpdatedBy = a.UpdatedBy,
                                                             UpdatedDate = a.UpdatedDate,
                                                             Status = a.Status,
                                                             MinimumRequiredImages = (bool)a.MinimumRequiredImages,
                                                             EnableServiceItems = (bool)a.EnableServiceItems,
                                                             ReceivedDate = a.ReceivedDate,
                                                             StartDate = a.StartDate,
                                                             DueDate = a.DueDate,
                                                             EndDate = a.EndDate,
                                                         }).FirstOrDefault();

                if (aFENumberViewModel != null)
                {
                    //Get ParentCustomerId from the selected Customer
                    long? parentCustomerId = db.Customer
                        .Where(c => c.CustomerId == aFENumberViewModel.CustomerId)
                        .Select(c => c.CustomerId)
                        .FirstOrDefault();

                    aFENumberViewModel.ListOfCustomer = db.Customer
                        .Where(r => r.Status == (int)StatusEnum.Active
                                    && !r.IsSubCustomer
                                    && r.ParentCustomerId == null)
                        .OrderBy(r => r.CustomerName)
                        .Select(r => new SelectListItem
                        {
                            Text = r.CustomerName,
                            Value = r.CustomerId.ToString()
                        }).ToList();

                    //Filter subcustomers only for that parent
                    aFENumberViewModel.ListOfSubCustomer = db.Customer
                        .Where(c => c.Status == (int)StatusEnum.Active
                                    && c.IsSubCustomer == true
                                    && c.ParentCustomerId == parentCustomerId)
                        .OrderBy(c => c.CustomerName)
                        .Select(c => new SelectListItem
                        {
                            Text = c.CustomerName,
                            Value = c.CustomerId.ToString()
                        }).ToList();

                    aFENumberViewModel.ListOfleaselocations = aFENumberViewModel.SubCustomerId.HasValue
                    ? db.LeaseLocation
                    .Where(r => r.Status == (int)StatusEnum.Active
                    && r.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    && r.SubCustomerId == aFENumberViewModel.SubCustomerId)
                    .OrderBy(r => r.LeaseLocationName)
                    .Select(r => new SelectListItem
                    {
                        Text = r.LeaseLocationName,
                        Value = r.LeaseLocationId.ToString()
                    }).ToList()
                    : new List<SelectListItem>();


                    aFENumberViewModel.BranchIds = db.AFEBranchLocationMapping
                        .Where(x => x.AFENumberId == aFENumberViewModel.AFENumberId)
                        .Select(x => x.BranchLocationId)
                        .ToList();

                    aFENumberViewModel.ListOfBranch = (from blm in db.BranchLocationCustomerMapping
                                                       join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                                       where blm.CustomerId == aFENumberViewModel.CustomerId
                                                             && bl.Status == (int)StatusEnum.Active
                                                       orderby bl.BranchLocationName
                                                       select new SelectListItem
                                                       {
                                                           Text = bl.BranchLocationName,
                                                           Value = blm.BranchId.ToString()
                                                       }).ToList();

                    // Load manual image counts
                    aFENumberViewModel.ImageCounts = db.AFEJobTicketItemImageCounts
                        .Where(x => x.AFENumberId == aFENumberViewModel.AFENumberId)
                        .Select(x => new ImageCountUpdateViewModel
                        {
                            ItemCodeId = x.ItemCodeId,
                            ItemCodeName = db.ItemCode.Where(c => c.ItemCodeId == x.ItemCodeId).Select(c => c.ItemCodeName).FirstOrDefault(),
                            ImageCount = x.ImageCount
                        }).ToList();

                    response.Data = aFENumberViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAFENumber - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveAFENumber(AFENumberViewModel request, string currentUserName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AFENumber aFENumber;
                if (request.AFENumberId != Guid.Empty)//Update
                {
                    aFENumber = db.AFENumber.FirstOrDefault(p => p.AFENumberId == request.AFENumberId);
                    aFENumber.UpdatedBy = request.UpdatedBy;
                    aFENumber.UpdatedDate = request.UpdatedDate;
                    db.Entry(aFENumber).State = EntityState.Modified;
                }
                else //Insert
                {
                    aFENumber = new AFENumber
                    {
                        AFENumberId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.AFENumber.Add(aFENumber);
                }
                aFENumber.AFENumberOrAFEProperty = request.AFENumberOrAFEProperty;
                aFENumber.CustomerId = request.CustomerId;
                aFENumber.SubCustomerId = request.SubCustomerId;
                aFENumber.LeaseLocationId = request.LeaseLocationId;
                aFENumber.Note = request.Note;
                aFENumber.EnableServiceItems = request.EnableServiceItems;
                aFENumber.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                aFENumber.ReceivedDate = request.ReceivedDate;
                aFENumber.StartDate = request.StartDate;
                aFENumber.DueDate = request.DueDate;
                aFENumber.EndDate = request.EndDate;
                db.SaveChanges();

                #region Update Lease Location AFE

                //var leaseLocationName = (from afe in db.AFENumber
                //                              join ll in db.LeaseLocation  on afe.LeaseLocationId equals ll.LeaseLocationId
                //                              where ll.CustomerId == aFENumber.CustomerId 
                //                             select new {
                //                                 ll.LeaseLocationName
                //                             }).FirstOrDefault();
                var leaseLocationUpdate = db.LeaseLocation.FirstOrDefault(p => p.CustomerId == aFENumber.CustomerId && p.LeaseLocationId == aFENumber.LeaseLocationId);
                if (leaseLocationUpdate != null)
                {
                    db.Entry(leaseLocationUpdate).State = EntityState.Modified;
                    leaseLocationUpdate.AFENumber = aFENumber.AFENumberOrAFEProperty;
                    leaseLocationUpdate.UpdatedDate = DateTime.Now;
                    leaseLocationUpdate.UpdatedBy = request.AFENumberId == Guid.Empty ? aFENumber.CreatedBy : aFENumber.UpdatedBy;
                    db.SaveChanges();
                }
                #endregion


                if (request.AFENumberId != Guid.Empty)
                {
                    List<AFEBranchLocationMapping> deleteLeaseLocationsBranchMapping =
                                     (from x in db.AFEBranchLocationMapping
                                      where x.AFENumberId == aFENumber.AFENumberId && !request.BranchIds.Contains(x.BranchLocationId)
                                      select x).ToList();
                    if (deleteLeaseLocationsBranchMapping != null && deleteLeaseLocationsBranchMapping.Count > 0)
                    {
                        db.AFEBranchLocationMapping.RemoveRange(deleteLeaseLocationsBranchMapping);
                    }
                }

                if (request.BranchIds != null && request.BranchIds.Count > 0)
                {
                    var oldAFEBranchLocationMapping = db.AFEBranchLocationMapping.Where(s => s.AFENumberId == request.AFENumberId);
                    var oldBranchId = oldAFEBranchLocationMapping.Select(s => s.BranchLocationId);
                    var AfeBranchMapping = (from x in request.BranchIds
                                            where !oldBranchId.Contains(x)
                                            select new AFEBranchLocationMapping
                                            {
                                                Id = Guid.NewGuid(),
                                                AFENumberId = aFENumber.AFENumberId,
                                                BranchLocationId = x,
                                            }).ToList();

                    if (AfeBranchMapping != null && AfeBranchMapping.Count > 0)
                    {
                        db.AFEBranchLocationMapping.AddRange(AfeBranchMapping);
                    }
                }

                response.Message = $"AFE Number/Property {CommonString.SaveMsg}";
                response.Data = aFENumber.AFENumberId;

                _commonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.AFENumerApproval, aFENumber.AFENumberId.ToString(), request.AFENumberId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, currentUserName, request.AFENumberId == Guid.Empty ? false : true);

                if (request.ImageCounts != null && request.ImageCounts.Any())
                {
                    var existingItems = db.AFEJobTicketItemImageCounts
                        .Where(x => x.AFENumberId == aFENumber.AFENumberId)
                        .ToList();

                    db.AFEJobTicketItemImageCounts.RemoveRange(existingItems);

                    var newItems = request.ImageCounts.Select(x => new AFEJobTicketItemImageCount
                    {
                        Id = Guid.NewGuid(),
                        AFENumberId = aFENumber.AFENumberId,
                        ItemCodeId = x.ItemCodeId,
                        ImageCount = x.ImageCount,
                        CreatedDate = DateTime.Now
                    }).ToList();

                    db.AFEJobTicketItemImageCounts.AddRange(newItems);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo SaveAFENumber - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AFE Number/Property {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteAFENumber(string aFENumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AFENumber aFENumber = db.AFENumber.FirstOrDefault(p => p.AFENumberId.ToString() == aFENumberId);
                if (aFENumber != null)
                {
                    #region Check Dependency 
                    int usedCount = 0;
                    string message = "";
                    usedCount = db.JobTicket.Count(p => p.AFENumber == aFENumber.AFENumberOrAFEProperty);
                    if (usedCount > 0)
                        message = "Job Ticket";
                    //else if (usedCount <= 0)
                    //{
                    //    usedCount = db.JobBid.Count(p => p.Status != (int)StatusEnum.Deleted && p.AFENumber == aFENumber.AFENumberOrAFEProperty);
                    //    message = "Job Bid";
                    //}
                    else if (usedCount <= 0)
                    {
                        usedCount = db.ReceivePayment.Count(p => p.AFENumberOrRefNo == aFENumber.AFENumberOrAFEProperty);
                        message = "Receive Payment";
                    }
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not delete AFENumber because it is already used in {message}.";
                        return response;
                    }
                    #endregion

                    aFENumber.Status = (int)StatusEnum.Deleted;
                    db.Entry(aFENumber).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"AFE Number/Property {CommonString.DeleteMsg}";
                    response.Data = aFENumber.AFENumberId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo DeleteAFENumber - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel AllDelete(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                foreach (var item in ids)
                {
                    string aFENumberId = item.ToString();

                    AFENumber aFENumber = db.AFENumber.FirstOrDefault(p => p.AFENumberId.ToString() == aFENumberId);
                    if (aFENumber != null)
                    {
                        #region Check Dependency 
                        int usedCount = 0;
                        string message = "";
                        usedCount = db.JobTicket.Count(p => p.AFENumber == aFENumber.AFENumberOrAFEProperty);
                        if (usedCount > 0)
                            message = "Job Ticket";
                        else if (usedCount <= 0)
                        {
                            usedCount = db.ReceivePayment.Count(p => p.AFENumberOrRefNo == aFENumber.AFENumberOrAFEProperty);
                            message = "Receive Payment";
                        }
                        if (usedCount > 0)
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = $"Can not delete AFENumber because it is already used in {message}.";
                            return response;
                        }
                        #endregion

                        aFENumber.Status = (int)StatusEnum.Deleted;
                        db.Entry(aFENumber).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Data = aFENumber.AFENumberId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"AFE Number/Property {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo DeleteAFENumber - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public AFENumberViewModel Add()
        {
            try
            {
                AFENumberViewModel afeNumberViewModel = new AFENumberViewModel
                {
                    ListOfBranch = (from blm in db.BranchLocationCustomerMapping
                                    join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                    where bl.Status == (int)StatusEnum.Active
                                    orderby bl.BranchLocationName
                                    select new SelectListItem
                                    {
                                        Text = bl.BranchLocationName,
                                        Value = bl.BranchId.ToString()
                                    }).Distinct().ToList()
                };

                return afeNumberViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo Add - {ex}");
                return null;
            }
        }


        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    AFENumber po = db.AFENumber.FirstOrDefault(p => p.AFENumberId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, Guid.Parse(adminUserId), CommonString.AFENumerApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.AFENumberOrAFEProperty;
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
                ////                               && a.ID.ToString() == adminUserId
                ////                              select new UserModel
                ////                              {
                ////                                  FullName = a.FirstName + ' ' + a.LastName,
                ////                                  userRoles = (from ua in db.UserRoleMapping
                ////                                               join r in db.Role on ua.RoleId equals r.RoleId
                ////                                               where ua.UserId.ToString() == adminUserId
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
                ////    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////    AFENumber aFENumber = db.AFENumber.FirstOrDefault(p => p.AFENumberId == request.Id);

                ////    if (aFENumber != null)
                ////    {
                ////        aFENumber.ApprovedStatus = request.ApprovedStatus;
                ////        aFENumber.ApprovedBy = userRequiredInfo.FullName;
                ////        aFENumber.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////        db.Entry(aFENumber).State = EntityState.Modified;
                ////        db.SaveChanges();
                ////        response.Message = $"AFE Numbers status changed  to {approvedStatusText} successfully.";

                ////        var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\AFEreview.html";
                ////        string readdata = File.ReadAllText(path);
                ////        var body = "";
                ////        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                ////        string customerName = db.Customer.Where(p => p.CustomerId == aFENumber.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                ////        string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == aFENumber.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();

                ////        if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////        {
                ////            var approved = " The AFE No. <b>" + aFENumber.AFENumberOrAFEProperty + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b> for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                ////            body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////        }
                ////        else
                ////        {
                ////            string rejectReason = request.RejectReason;
                ////            var rejected = " The AFE No. <b>" + aFENumber.AFENumberOrAFEProperty + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b> the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                ////            body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////        }

                ////        string subject = "AFE Review";
                ////        var affreview = db.EmailNoticeRecipients.Where(p => p.Action == "AFEreview").Select(p => p.Emails).FirstOrDefault();
                ////        //var emailsend = _emailHelper.SendEmail(affreview, subject, body, "Rogue Energy Service");
                ////        BackgroundJob.Enqueue(() => SendEmail(affreview, subject, body, "Rogue Energy Service"));
                ////    }
                ////    else
                ////    {
                ////        response.Message = CommonString.NoRecordFound;
                ////        response.Code = (int)HttpStatusCode.NotFound;
                ////    }
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the AFE Number/Property.";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public bool IsDuplicateCustomerIdAndAFENumber(long customerId, string AfeNumber, Guid aFENumberId)
        {
            try
            {
                bool Isdup = false;
                if (aFENumberId != Guid.Empty)
                    Isdup = db.AFENumber.Any(p => p.CustomerId == customerId && p.AFENumberOrAFEProperty == AfeNumber && p.AFENumberId != aFENumberId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.AFENumber.Any(p => p.CustomerId == customerId && p.AFENumberOrAFEProperty == AfeNumber && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo IsDuplicateCustomerIdAndAFENumber - {ex}");
                return false;
            }
        }

        public ApiResponseModel GetAllCustomersList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfCustomer = (from a in db.AFENumber
                                      join c in db.Customer on a.CustomerId equals c.CustomerId
                                      where a.Status != (int)StatusEnum.Deleted
                                      && c.ParentCustomerId == null && c.IsSubCustomer == false
                                      orderby c.CustomerName ascending
                                      select new SelectListItem()
                                      {
                                          Text = c.CustomerName,
                                          Value = c.CustomerId.ToString(),
                                      }).Distinct().ToList();


                if (ListOfCustomer == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfCustomer;
                    response.Message = "CustomersList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAllCustomersList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomersList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public List<SelectListItem> GetSubCustomersByParent(long parentCustomerId)
        {
            try
            {
                var subCustomers = (from c in db.Customer
                                    where c.Status == (int)StatusEnum.Active
                                          && c.IsSubCustomer == true
                                          && c.ParentCustomerId == parentCustomerId
                                    orderby c.CustomerName
                                    select new SelectListItem
                                    {
                                        Text = c.CustomerName,
                                        Value = c.CustomerId.ToString()
                                    }).ToList();

                return subCustomers;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo GetSubCustomersByParent - {ex}");
                return new List<SelectListItem>();
            }
        }

        public ApiResponseModel GetAllJTOrderBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.AFENumber
                                        join u in db.Users on a.UpdatedBy equals u.ID
                                        where a.Status != (int)StatusEnum.Deleted && a.UpdatedBy != null
                                        orderby u.FirstName + ' ' + u.LastName ascending
                                        select new SelectListItem()
                                        {
                                            Text = u.FirstName + ' ' + u.LastName,
                                            Value = u.ID.ToString(),
                                        }).Distinct().ToList();

                if (ListOfSupervisor == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfSupervisor;
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAllJTOrderBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.AFENumber
                                        where a.Status != (int)StatusEnum.Deleted && a.ApprovedBy != null
                                        group a by a.ApprovedBy into g
                                        select new SelectListItem()
                                        {
                                            Text = g.Key,
                                            Value = g.Key.ToString(),
                                        }).Distinct().ToList();

                if (ListOfSupervisor == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfSupervisor;
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetApproveBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllJTAFE()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from u in db.AFENumber
                                        where u.Status == (int)StatusEnum.Active && u.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                                        select new SelectListItem()
                                        {
                                            Text = u.AFENumberOrAFEProperty,
                                            Value = u.AFENumberId.ToString(),
                                        }).Distinct().ToList();

                if (ListOfSupervisor == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfSupervisor;
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAllJTAFE - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }

}
