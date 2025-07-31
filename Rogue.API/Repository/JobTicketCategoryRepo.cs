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
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public JobTicketCategoryRepo(ILogger<JobTicketCategoryRepo> logger, IWebHostEnvironment environment, RogueDbContext _db, IEmailNoticeRecipientsRepo emailNoticeRecipientsRepo, IEmailHelper emailHelper, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _emailHelper = emailHelper;
            _logger = logger;
            _emailNoticeRecipientsRepo = emailNoticeRecipientsRepo;
            _hostEnvironment = environment;
            _commonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);

        }

        public ApiResponseModel GetAllJobTicketCategories(SearchRequestModel searchRequest)
        {
            try
            {
                var response = new ApiResponseModel();

                var query = (from c in db.JobTicketCategory
                             join u in db.Users on c.CreatedBy equals u.ID into uu
                             from usr in uu.DefaultIfEmpty()
                             where c.Status == (int)StatusEnum.Active
                             select new JobTicketCategoryViewModel
                             {
                                 Id = c.Id,
                                 Name = c.Name,
                                 CreatedDate = c.CreatedDate,
                                 CreatedBy = c.CreatedBy,
                                 CreatedByName = usr.FirstName + " " + usr.LastName
                             });

                if (!string.IsNullOrWhiteSpace(searchRequest.searchText))
                {
                    var keyword = searchRequest.searchText.ToLower();
                    query = query.Where(x => x.Name.ToLower().Contains(keyword));
                }

                //query = query.ApplyFiltering(searchRequest.request.Filters);
                //int total = query.Count();

                //query = query.ApplySorting(searchRequest.request.Sorts);
                //query = query.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);

                var data = query.ToList();
                var total = data.Count;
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

        public ApiResponseModel GetJobTicketCategory(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!long.TryParse(Id, out long categoryId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Invalid ID format.";
                    return response;
                }

                var jobTicketCategory = (from c in db.JobTicketCategory
                                         join u in db.Users on c.CreatedBy equals u.ID into uu
                                         from usr in uu.DefaultIfEmpty()
                                         where c.Status == (int)StatusEnum.Active && c.Id == categoryId
                                         select new JobTicketCategoryViewModel
                                         {
                                             Id = c.Id,
                                             Name = c.Name,
                                             CreatedBy = c.CreatedBy,
                                             CreatedDate = c.CreatedDate,
                                             UpdatedBy = c.UpdatedBy,
                                             UpdatedDate = c.UpdatedDate,
                                             CreatedByName = usr.FirstName + " " + usr.LastName,
                                             Status = c.Status
                                         }).FirstOrDefault();

                if (jobTicketCategory != null)
                {
                    response.Data = jobTicketCategory;
                    response.Code = (int)HttpStatusCode.OK;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketCategoryRepo GetJobTicketCategory - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }

            return response;
        }

        public ApiResponseModel SaveJobTicketCategory(JobTicketCategoryViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                JobTicketCategory jobTicketCategory;

                if (request.Id > 0) // Update
                {
                    jobTicketCategory = db.JobTicketCategory.FirstOrDefault(p => p.Id == request.Id);
                    if (jobTicketCategory == null)
                    {
                        response.Code = (int)HttpStatusCode.BadRequest;
                        response.Message = "Job Ticket Category not found.";
                        return response;
                    }

                    jobTicketCategory.Name = request.Name;
                    jobTicketCategory.UpdatedBy = request.UpdatedBy;
                    jobTicketCategory.UpdatedDate = request.UpdatedDate == DateTime.MinValue ? DateTime.Now : request.UpdatedDate;
                    db.Entry(jobTicketCategory).State = EntityState.Modified;
                }
                else // Insert
                {
                    jobTicketCategory = new JobTicketCategory
                    {
                        Name = request.Name,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate == DateTime.MinValue ? DateTime.Now : request.CreatedDate,
                        Status = 1 
                    };
                    db.JobTicketCategory.Add(jobTicketCategory);
                }

                db.SaveChanges();

                response.Code = (int)HttpStatusCode.OK;
                response.Data = jobTicketCategory.Id;
                response.Message = $"Job Ticket Category {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketCategoryRepo SaveJobTicketCategory - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Job Ticket Category {CommonString.SaveFailedMsg}";
            }

            return response;
        }

        public ApiResponseModel DeleteJobTicketCategory(long categoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var category = db.JobTicketCategory.FirstOrDefault(p => p.Id == categoryId);
                if (category != null)
                {
                    category.Status = (int)StatusEnum.Deleted;
                    db.Entry(category).State = EntityState.Modified;
                    db.SaveChanges();

                    response.Message = $"Job Ticket Category {CommonString.DeleteMsg}";
                    response.Data = category.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketCategoryRepo DeleteJobTicketCategory - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel AllDelete(List<long> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                foreach (var id in ids)
                {
                    var category = db.JobTicketCategory.FirstOrDefault(p => p.Id == id);
                    if (category != null)
                    {
                        category.Status = (int)StatusEnum.Deleted;
                        db.Entry(category).State = EntityState.Modified;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        return response;
                    }
                }

                db.SaveChanges();
                response.Message = $"Job Ticket Categories {CommonString.DeleteMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketCategoryRepo AllDelete - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public JobTicketCategoryViewModel Add()
        {
            try
            {
                JobTicketCategoryViewModel jobTicketCategoryViewModel = new JobTicketCategoryViewModel();

                return jobTicketCategoryViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketCategeroyRepo Add - {ex}");
                return null;
            }
        }


        //public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        List<JTApprovedModel> resultList = new List<JTApprovedModel>();

        //        foreach (var itemId in request.IdSList)
        //        {
        //            var category = db.JobTicketCategory.FirstOrDefault(p => p.Id == itemId);
        //            if (category == null)
        //            {
        //                resultList.Add(new JTApprovedModel
        //                {
        //                    Id = itemId,
        //                    Name = "Not Found",
        //                    Status = 3,
        //                    Code = (int)HttpStatusCode.NotFound,
        //                    Message = CommonString.NoRecordFound
        //                });
        //                continue;
        //            }

        //            var approvalRequest = new ApproveRejectViewModel
        //            {
        //                Id = itemId,
        //                ApprovedStatus = request.ApprovedStatus,
        //                RejectReason = request.RejectReason,
        //                NewId = request.NewId
        //            };

        //            var approvalResponse = _ApprovalsRequests.ChangeApprovedStatus(
        //                approvalRequest,
        //                Guid.Parse(adminUserId),
        //                CommonString.JobTicketCategoryApproval,
        //                true
        //            );

        //            var jtResult = new JTApprovedModel
        //            {
        //                Id = itemId,
        //                Name = category.Name,
        //                Status = approvalResponse.Code == 404 ? 3 : approvalResponse.Code == 500 ? 5 : 1,
        //                Code = approvalResponse.Code,
        //                Message = approvalResponse.Message
        //            };

        //            resultList.Add(jtResult);
        //        }

        //        response.Data = resultList;
        //        response.Code = (int)HttpStatusCode.OK;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"JobTicketCategoryRepo ChangeApprovedStatus - {ex}");
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;
        //    }

        //    return response;
        //}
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
