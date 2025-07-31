using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IOnboardingTemplateRepo
    {
        /// <summary>
        /// Get all onboarding template from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllOnboardingTemplate(SearchRequestModel searchRequest);

        /// <summary>
        /// Insert or update onboarding template in database.
        /// </summary>
        /// <param name="request"><see cref="OnboardingTemplateViewModel"/>The OnboardingTemplate model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveOnboardingTemplate(OnboardingTemplateViewModel request,string changesMadeby);

        /// <summary>
        /// Get onboarding template by perticular onboarding template id from database.
        /// </summary>
        /// <param name="Id">The OnboardingTemplate identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetOnboardingTemplate(Guid Id);

        /// <summary>
        /// Delete onboarding template by perticular onboarding template id from database.
        /// </summary>
        /// <param name="Id">The OnboardingTemplate identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteOnboardingTemplate(Guid Id);

        /// <summary>
        /// Check onboarding template duplicate exist or not in database
        /// </summary>
        /// <param name="Name">The onboarding template name identifier.</param>
        /// <param name="Id">The onboarding template identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateOnboardingTemplate(string Name, Guid Id);

        /// <summary>
        /// Get dropdown list data like Employee list.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Add();

        /// <summary>
        /// This is use for grid column onboarding template name dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel OnboardingTemplateNameFilter();

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }
    public class OnboardingTemplateRepo : IOnboardingTemplateRepo
    {
        private readonly ILogger<OnboardingTemplateRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        public IHostEnvironment _hostingEnvironment;
        private IWebHostEnvironment _hostEnvironment;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public OnboardingTemplateRepo(ILogger<OnboardingTemplateRepo> logger, RogueDbContext _db, IConfiguration configuration, IHostEnvironment hostingEnvironment, IWebHostEnvironment environment, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _hostEnvironment = environment;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllOnboardingTemplate(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                OnboardingTemplateViewModelData onboardingTemplateViewModelData = new OnboardingTemplateViewModelData();
                IQueryable<OnboardingTemplateListViewModel> onboardingTemplateViewModels = (from e in db.OnboardingTemplate
                                                                                            where e.Status != (int)StatusEnum.Deleted
                                                                                            orderby e.TemplateName ascending
                                                                                            select new OnboardingTemplateListViewModel()
                                                                                            {
                                                                                                Id = e.Id,
                                                                                                TemplateName = e.TemplateName,
                                                                                                TaskCount = db.OnboardingTemplateTask.Count(p => p.TemplateId == e.Id),
                                                                                                AssignedCount = (from eo in db.EmployeeOnboarding
                                                                                                                 join eaot in db.EmployeeAssignOnboardingTask on eo.Id equals eaot.EmpOnboardingId
                                                                                                                 where eo.Status == (int)StatusEnum.Active && eo.TemplateName.ToLower() == e.TemplateName.ToLower()
                                                                                                                 && eaot.AssignEmpId != null
                                                                                                                 select eaot.AssignEmpId).Count(),
                                                                                                ApprovedStatus = e.ApprovedStatus,
                                                                                                ApprovedBy = e.ApprovedBy,
                                                                                                RejectReason = e.RejectReason ?? ""
                                                                                            });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    onboardingTemplateViewModels = onboardingTemplateViewModels.Where(e =>
                     e.TemplateName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                     e.TaskCount.ToString().Contains(searchRequest.searchText) ||
                     e.AssignedCount.ToString().Contains(searchRequest.searchText)
                      );
                }
                onboardingTemplateViewModels = onboardingTemplateViewModels.ApplyFiltering(searchRequest.request.Filters);
                onboardingTemplateViewModelData.Total = onboardingTemplateViewModels.Count();
                onboardingTemplateViewModels = onboardingTemplateViewModels.ApplySorting(searchRequest.request.Sorts);
                onboardingTemplateViewModels = onboardingTemplateViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                onboardingTemplateViewModelData.Data = onboardingTemplateViewModels.ToList();
                response.Data = onboardingTemplateViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplateRepo GetAllOnboardingTemplate - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetOnboardingTemplate(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                OnboardingTemplateViewModel onboardingTemplate = (from p in db.OnboardingTemplate
                                                                  where p.Id == Id
                                                                  select new OnboardingTemplateViewModel
                                                                  {
                                                                      Id = p.Id,
                                                                      Note = p.Note,
                                                                      TemplateName = p.TemplateName,
                                                                      ListOfEmployee = (from u in db.Employee
                                                                                        //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                                                        //join rl in db.Role on ur.RoleId equals rl.RoleId
                                                                                        //where rl.Status == (int)StatusEnum.Active
                                                                                        where u.Status == (int)StatusEnum.Active
                                                                                        //&& rl.RoleName == "Employee"
                                                                                        orderby u.FirstName + ' ' + u.LastName ascending
                                                                                        select new SelectListItem()
                                                                                        {
                                                                                            Text = u.FirstName + " " + u.LastName,
                                                                                            Value = u.ID.ToString(),
                                                                                        }).ToList(),
                                                                      OnboardingTemplateSectionViewModel = (from s in db.OnboardingTemplateSection
                                                                                                            where s.TemplateId == Id
                                                                                                            select new OnboardingTemplateSectionViewModel
                                                                                                            {
                                                                                                                Id = s.Id,
                                                                                                                TemplateId = s.TemplateId,
                                                                                                                SectionName = s.SectionName,
                                                                                                                OnboardingTemplateTaskViewModel = (from r in db.OnboardingTemplateTask
                                                                                                                                                   where r.TemplateId == Id && r.SectionId == s.Id
                                                                                                                                                   select new OnboardingTemplateTaskViewModel
                                                                                                                                                   {
                                                                                                                                                       Id = r.Id,
                                                                                                                                                       SectionId = r.SectionId,
                                                                                                                                                       TemplateId = r.TemplateId,
                                                                                                                                                       Task = r.Task,
                                                                                                                                                       EmployeeId = r.EmployeeId,
                                                                                                                                                   }).ToList()
                                                                                                            }).ToList()
                                                                  }).FirstOrDefault();
                if (onboardingTemplate != null)
                {
                    response.Data = onboardingTemplate;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplate GetOnboardingTemplate - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Onboarding Template {CommonString.InternalServerError}";
            }
            return response;
        }

        public ApiResponseModel SaveOnboardingTemplate(OnboardingTemplateViewModel request,string changesMadeby)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    OnboardingTemplate onboardingTemplate;
                    if (request.Id != Guid.Empty)
                    {
                        onboardingTemplate = db.OnboardingTemplate.Where(p => p.Id == request.Id && p.Status == (int)StatusEnum.Active).FirstOrDefault();
                        onboardingTemplate.UpdatedBy = request.UpdatedBy;
                        onboardingTemplate.UpdatedDate = DateTime.Now;
                        db.Entry(onboardingTemplate).State = EntityState.Modified;

                        //OnboardingTemplateSection Delete
                        List<OnboardingTemplateSection> onboardingTemplateSection = db.OnboardingTemplateSection.Where(p => p.TemplateId == request.Id).ToList();
                        if (onboardingTemplateSection != null && onboardingTemplateSection.Count > 0)
                        {
                            db.OnboardingTemplateSection.RemoveRange(onboardingTemplateSection);
                        }

                        //onboardingTemplateTasks Delete
                        List<OnboardingTemplateTask> onboardingTemplateTasks = db.OnboardingTemplateTask.Where(p => p.TemplateId == request.Id).ToList();
                        if (onboardingTemplateTasks != null && onboardingTemplateTasks.Count > 0)
                        {
                            db.OnboardingTemplateTask.RemoveRange(onboardingTemplateTasks);
                        }
                    }
                    else
                    {
                        onboardingTemplate = new OnboardingTemplate
                        {
                            Id = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now,
                            Status = (int)StatusEnum.Active,
                        };
                        db.OnboardingTemplate.Add(onboardingTemplate);
                    }
                    onboardingTemplate.Note = request.Note;
                    onboardingTemplate.TemplateName = request.TemplateName;
                    onboardingTemplate.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    db.SaveChanges();

                    foreach (var item in request.OnboardingTemplateSectionViewModel)
                    {
                        OnboardingTemplateSection onboardingTemplateSection1 = new OnboardingTemplateSection
                        {
                            Id = Guid.NewGuid(),
                            SectionName = item.SectionName,
                            TemplateId = onboardingTemplate.Id
                        };
                        db.OnboardingTemplateSection.Add(onboardingTemplateSection1);
                        db.SaveChanges();

                        List<OnboardingTemplateTask> onboardingTemplateTasks1 = item.OnboardingTemplateTaskViewModel.Select(p => new OnboardingTemplateTask
                        {
                            Id = Guid.NewGuid(),
                            SectionId = onboardingTemplateSection1.Id,
                            TemplateId = onboardingTemplate.Id,
                            Task = p.Task,
                            EmployeeId = p.EmployeeId
                        }).ToList();
                        db.OnboardingTemplateTask.AddRange(onboardingTemplateTasks1);
                        db.SaveChanges();
                    }
                    transaction.Commit();
                    response.Message = $"Onboarding Template {CommonString.SaveMsg}";

                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.OnboardingProfileApproval, onboardingTemplate.Id.ToString(), request.Id != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeby, request.Id == Guid.Empty ? false : true);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"OnboardingTemplate Save - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Onboarding Template {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplate Save - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Onboarding Template {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public bool IsDuplicateOnboardingTemplate(string Name, Guid Id)
        {
            try
            {
                bool Isdup = false;
                if (Id != Guid.Empty)
                    Isdup = db.OnboardingTemplate.Any(p => p.Status == (int)StatusEnum.Active && p.TemplateName == Name && p.Id != Id);
                else
                    Isdup = db.OnboardingTemplate.Any(p => p.Status == (int)StatusEnum.Active && p.TemplateName == Name);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplateRepo IsDuplicateOnboardingTemplate - {ex }");
                return false;
            }
        }

        public ApiResponseModel DeleteOnboardingTemplate(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                string templtname = db.OnboardingTemplate.Where(x => x.Id == Id).Select(x => x.TemplateName).FirstOrDefault();
                usedCount = db.EmployeeOnboarding.Count(p => p.TemplateName.ToLower() == templtname.ToLower());
                if (usedCount > 0)
                    message = "Employee Onboarding";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Onboarding Template because it is already used in {message}.";
                    return response;
                }

                OnboardingTemplate onboardingTemplate = db.OnboardingTemplate.Where(p => p.Id == Id && p.Status == (int)StatusEnum.Active).FirstOrDefault();
                if (onboardingTemplate != null)
                {
                    onboardingTemplate.Status = (int)StatusEnum.Deleted;
                    db.Entry(onboardingTemplate).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Onboarding Template {CommonString.DeleteMsg}";
                    response.Data = onboardingTemplate.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplate Delete - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Onboarding Template {CommonString.InternalServerError}";
            }
            return response;
        }

        public ApiResponseModel Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                OnboardingTemplateViewModel onboarding = new OnboardingTemplateViewModel();

                onboarding.ListOfEmployee = (from u in db.Employee
                                             //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                             //join r in db.Role on ur.RoleId equals r.RoleId
                                             //where r.Status == (int)StatusEnum.Active
                                             where u.Status == (int)StatusEnum.Active
                                             //&& r.RoleName == "Employee"
                                             orderby u.FirstName + ' ' + u.LastName ascending
                                             select new SelectListItem()
                                             {
                                                 Text = u.FirstName + " " + u.LastName,
                                                 Value = u.ID.ToString(),
                                             }).ToList();

                if (onboarding != null)
                {
                    response.Data = onboarding;
                    response.Message = "Add successfully.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplateRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public ApiResponseModel OnboardingTemplateNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.OnboardingTemplate
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby e.TemplateName
                                    select new SelectListItem()
                                    {
                                        Text = e.TemplateName.Trim(),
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
                    response.Message = " OnboardingTemplateNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplateRepo OnboardingTemplateNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"OnboardingTemplateNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }


        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.OnboardingTemplate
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
                    response.Message = "ApproveByList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplateRepo GetApproveBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ApproveBy failed.";
                response.Data = new List<SelectListItem>();
                return response;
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

                    OnboardingTemplate po = db.OnboardingTemplate.FirstOrDefault(p => p.Id == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.OnboardingProfileApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.TemplateName;
                    jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                    jtmv.Code = response.Code;
                    jtmv.Message = response.Message;

                    response.Data = jtmv;
                    jtmvLst.Add(response.Data);
                }
                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplateRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
