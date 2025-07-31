using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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
    public interface IEmployeeOnboardingRepo
    {
        /// <summary>
        /// Get all employee onboarding template from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllEmployeeOnboarding(SearchRequestModel searchRequest);

        /// <summary>
        /// Get employee onboarding template by perticular employee onboarding template id from database.
        /// </summary>
        /// <param name="Id">The EmployeeAssignOnboardingTemplate identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmpOnboardingTaskTemplate(Guid Id);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Add();

        /// <summary>
        /// Get supervisor list based on user
        /// </summary>
        /// <param name="empId">The Employee identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetSupervisor(Guid empId);

        /// <summary>
        /// Get employee onboarding template by perticular employee onboarding template id from database.
        /// </summary>
        /// <param name="templateId">The EmployeeAssignOnboarding identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetTemplateOnboardTask(Guid templateId);

        /// <summary>
        /// Insert or update employee onboarding in database.
        /// </summary>
        /// <param name="request"><see cref="EmployeeAssignOnboardingTaskViewModel"/>The EmployeeAssignOnboardingTask model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveEmployeeOnboardAsignTask(EmployeeAssignOnboardingTaskViewModel request);

        /// <summary>
        /// Delete employee onboarding by perticular employee onboarding id from database.
        /// </summary>
        /// <param name="Id">The EmployeeOnboarding identifier.</param>
        /// /// <param name="userId">The current login userid.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Delete(Guid Id, Guid userId);

        /// <summary>
        /// This is use for grid column employee onboarding employee name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeOnboardingEmployeeNameFilter();

        /// <summary>
        /// This is use for grid column employee onboarding supervisor dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeOnboardingSupervisorFilter();

        /// <summary>
        /// This is use for grid column employee onboarding status dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeOnboardingStatusFilter();

        /// <summary>
        /// This is use for grid column employee onboarding template name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeOnboardingTemplateNameFilter();

    }

    public class EmployeeOnboardingRepo : IEmployeeOnboardingRepo
    {
        private readonly ILogger<EmployeeOnboardingRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public EmployeeOnboardingRepo(ILogger<EmployeeOnboardingRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllEmployeeOnboarding(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                EmployeeOnboardingListViewModelData employeeOnboardingViewModelData = new EmployeeOnboardingListViewModelData();
                IQueryable<EmployeeOnboardingListViewModel> employeeOnboardingViewModel = (from eob in db.EmployeeOnboarding
                                                                                           join emp in db.Employee on eob.EmpId equals emp.ID
                                                                                           join sup in db.Employee on emp.SupervisorId equals sup.ID into suplist
                                                                                           from sup in suplist.DefaultIfEmpty()
                                                                                           where eob.Status != (int)StatusEnum.Deleted
                                                                                           orderby eob.CreatedDate descending
                                                                                           select new EmployeeOnboardingListViewModel()
                                                                                           {
                                                                                               Id = eob.Id,
                                                                                               EmpId = eob.EmpId,
                                                                                               EmployeeName = emp.FirstName + " " + emp.LastName,
                                                                                               SupvisorName = sup.FirstName + " " + sup.LastName,
                                                                                               TemplateName = eob.TemplateName,
                                                                                               OnboardingStatus = eob.OnboardingStatus,
                                                                                               Status = eob.OnboardingStatus,
                                                                                               CreatedDate = eob.CreatedDate,
                                                                                               TotalTaskcount = eob.TotalTask,
                                                                                               CompleteTaskCount = db.EmployeeAssignOnboardingTask.Where(x => x.EmpOnboardingId == eob.Id && x.IsComplete == true).Count()
                                                                                           });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    employeeOnboardingViewModel = employeeOnboardingViewModel.Where(e => e.EmployeeName.ToLower().Contains(searchRequest.searchText.ToLower()) || e.SupvisorName.ToLower().Contains(searchRequest.searchText.ToLower()) || e.TemplateName.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                employeeOnboardingViewModel = employeeOnboardingViewModel.ApplyFiltering(searchRequest.request.Filters);
                employeeOnboardingViewModelData.Total = employeeOnboardingViewModel.Count();
                employeeOnboardingViewModel = employeeOnboardingViewModel.ApplySorting(searchRequest.request.Sorts);
                employeeOnboardingViewModel = employeeOnboardingViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);

                var FinalData = employeeOnboardingViewModel.ToList();

                //Task Progress Calculation
                foreach (var item in FinalData)
                {
                    var per = item.TotalTaskcount > 0 ? Convert.ToDecimal((decimal)item.CompleteTaskCount / item.TotalTaskcount * 100).ToString("0.00") : "0.00";
                    item.completePercentage = Convert.ToDecimal(per);
                }

                employeeOnboardingViewModelData.Data = FinalData;
                response.Data = employeeOnboardingViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboardingRepo GetAllEmployeeOnboarding - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetEmpOnboardingTaskTemplate(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EmployeeAssignOnboardingTaskViewModel employeeOnboarding = new EmployeeAssignOnboardingTaskViewModel();

                // Employe Assign Template
                employeeOnboarding = (from eo in db.EmployeeOnboarding
                                      join emp in db.Employee on eo.EmpId equals emp.ID
                                      join sup in db.Employee on emp.SupervisorId equals sup.ID into suplist
                                      from sup in suplist.DefaultIfEmpty()
                                          //join to in db.OnboardingTemplate on eo.TemplateId equals to.Id
                                      where eo.Id == Id && eo.Status != (int)StatusEnum.Deleted
                                      select new EmployeeAssignOnboardingTaskViewModel
                                      {
                                          Id = eo.Id,
                                          EmpId = eo.EmpId,
                                          EmpName = emp.FirstName + " " + emp.LastName,
                                          SupvisorName = sup.FirstName + " " + sup.LastName,
                                          //TemplateId = eo.TemplateId,
                                          TemplateName = eo.TemplateName,
                                          OnboardingStatus = eo.OnboardingStatus
                                      }).FirstOrDefault();

                // Task Progress Calculation

                int totaltask = db.EmployeeAssignOnboardingTask.Where(x => x.EmpOnboardingId == employeeOnboarding.Id).Count();
                int totalcompletetask = db.EmployeeAssignOnboardingTask.Where(x => x.EmpOnboardingId == employeeOnboarding.Id && x.IsComplete == true).Count();

                employeeOnboarding.TotalTaskcount = totaltask;
                employeeOnboarding.CompleteTaskCount = totalcompletetask;
                var per = Convert.ToDecimal((decimal)totalcompletetask / totaltask * 100).ToString("0.00");
                employeeOnboarding.completePercentage = Convert.ToDecimal(per);

                // Section wise Assign Task List
                employeeOnboarding.EmployeeAssignOnboardTaskModel = (from eot in db.EmployeeAssignOnboardingTask
                                                                         //join ott in db.OnboardingTemplateTask on eot.TaskId equals ott.Id
                                                                         //join obs in db.OnboardingTemplateSection on ott.SectionId equals obs.Id
                                                                     where eot.EmpOnboardingId == Id //&& ott.TemplateId == employeeOnboarding.TemplateId
                                                                     group new { eot } by new
                                                                     {
                                                                         //eot.EmpOnboardingId,
                                                                         eot.SectionName
                                                                     } into gr
                                                                     select new EmployeeAssignOnboardTaskviewModel
                                                                     {
                                                                         //Id = gr.Key.EmpOnboardingId,
                                                                         SectionName = gr.Key.SectionName
                                                                     }).ToList();

                foreach (var item in employeeOnboarding.EmployeeAssignOnboardTaskModel)
                {
                    List<EmployeeAsignTaskViewModel> emptask = new List<EmployeeAsignTaskViewModel>();

                    emptask = (from eaot in db.EmployeeAssignOnboardingTask
                                   //join ot in db.OnboardingTemplateTask on eaot.TaskId equals ot.Id
                               where eaot.EmpOnboardingId == Id && eaot.SectionName == item.SectionName
                               select new EmployeeAsignTaskViewModel
                               {
                                   Id = eaot.Id,
                                   EmpOnboardingId = eaot.EmpOnboardingId,
                                   Task = eaot.TaskName,
                                   SectionName = eaot.SectionName,
                                   AssignEmpId = eaot.AssignEmpId,
                                   Duedate = eaot.Duedate,
                                   IsComplete = eaot.IsComplete,
                                   ListOfEmployee = (from u in db.Employee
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
                                                     }).ToList()

                               }).ToList();
                    if (emptask != null)
                    {
                        item.EmployeeAsignTaskModel.AddRange(emptask);
                    }
                }

                if (employeeOnboarding != null)
                {
                    response.Data = employeeOnboarding;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboardingRepo GetEmpOnboardingTaskTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EmployeeAssignOnboardingTaskViewModel emptaskModel = new EmployeeAssignOnboardingTaskViewModel();

                emptaskModel.ListOfEmployee = (from u in db.Employee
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
                emptaskModel.ListOfTemplate = (from t in db.OnboardingTemplate
                                               where t.Status == (int)StatusEnum.Active
                                               select new SelectListItem()
                                               {
                                                   Text = t.TemplateName,
                                                   Value = t.Id.ToString(),
                                               }).ToList();

                if (emptaskModel != null)
                {
                    response.Data = emptaskModel;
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
                _logger.LogError($"EmployeeOnboardingRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetSupervisor(Guid empId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var supid = db.Employee.Where(x => x.ID == empId).Select(r => r.SupervisorId).FirstOrDefault();
                if (supid != null)
                {
                    string supervisor = db.Employee.Where(x => x.ID == supid).Select(r => r.FirstName + " " + r.LastName).FirstOrDefault();
                    response.Data = supervisor;

                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboardingRepo GetSupervisor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetTemplateOnboardTask(Guid templateId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EmployeeAssignOnboardingTaskViewModel emponboardtask = new EmployeeAssignOnboardingTaskViewModel();

                emponboardtask.EmployeeAssignOnboardTaskModel = (from s in db.OnboardingTemplateSection
                                                                 where s.TemplateId == templateId
                                                                 select new EmployeeAssignOnboardTaskviewModel
                                                                 {
                                                                     Id = s.Id,
                                                                     SectionName = s.SectionName,
                                                                     EmployeeAsignTaskModel = (from r in db.OnboardingTemplateTask
                                                                                               where r.TemplateId == templateId && r.SectionId == s.Id
                                                                                               select new EmployeeAsignTaskViewModel
                                                                                               {
                                                                                                   Id = r.Id,
                                                                                                   SectionName = s.SectionName,
                                                                                                   Task = r.Task,
                                                                                                   AssignEmpId = r.EmployeeId,
                                                                                                   IsComplete = false,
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
                                                                                                                     }).ToList()
                                                                                               }).ToList()
                                                                 }).ToList();
                if (emponboardtask.EmployeeAssignOnboardTaskModel != null)
                {
                    response.Data = emponboardtask;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboardingRepo GetTemplateOnboardTask - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveEmployeeOnboardAsignTask(EmployeeAssignOnboardingTaskViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    EmployeeOnboarding employeeOnboarding;
                    if (request.Id != Guid.Empty) // Update
                    {
                        employeeOnboarding = db.EmployeeOnboarding.Where(p => p.Id == request.Id && p.Status == (int)StatusEnum.Active).FirstOrDefault();
                        employeeOnboarding.UpdatedBy = request.UpdatedBy;
                        employeeOnboarding.UpdatedDate = DateTime.Now;
                        db.Entry(employeeOnboarding).State = EntityState.Modified;

                        // Update Employee Assign Onboarding Task 
                        foreach (var item in request.EmployeeAssignOnboardTaskModel)
                        {
                            foreach (var atitem in item.EmployeeAsignTaskModel)
                            {
                                var empassigntask = db.EmployeeAssignOnboardingTask.Where(x => x.Id == atitem.Id).FirstOrDefault();
                                empassigntask.IsComplete = atitem.IsComplete;
                                empassigntask.AssignEmpId = atitem.AssignEmpId;
                                empassigntask.Duedate = atitem.Duedate;
                                db.SaveChanges();
                            }
                        }

                        // Task Progess Status Update
                        int totalcompletetask = db.EmployeeAssignOnboardingTask.Where(x => x.EmpOnboardingId == request.Id && x.IsComplete == true).Count();
                        if (employeeOnboarding.TotalTask == totalcompletetask)
                        {
                            employeeOnboarding.OnboardingStatus = "Completed";
                        }
                        else if (totalcompletetask >= 1)
                        {
                            employeeOnboarding.OnboardingStatus = "In Progress";
                        }
                        db.SaveChanges();

                    }
                    else // Insert
                    {
                        employeeOnboarding = new EmployeeOnboarding
                        {
                            Id = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now,
                            Status = (int)StatusEnum.Active,
                            OnboardingStatus = "Pending"
                        };
                        db.EmployeeOnboarding.Add(employeeOnboarding);
                        employeeOnboarding.EmpId = request.EmpId;
                        employeeOnboarding.TemplateName = request.TemplateName;
                        db.SaveChanges();

                        foreach (var item in request.EmployeeAssignOnboardTaskModel)
                        {
                            if (item != null)
                            {
                                List<EmployeeAssignOnboardingTask> empAssignOnboardingTask = item.EmployeeAsignTaskModel.Select(p => new EmployeeAssignOnboardingTask //.Where(x => x.AssignEmpId != null)
                                {
                                    Id = Guid.NewGuid(),
                                    EmpOnboardingId = employeeOnboarding.Id,
                                    TaskName = p.Task,
                                    SectionName = p.SectionName,
                                    AssignEmpId = p.AssignEmpId,
                                    Duedate = p.Duedate,
                                    IsComplete = p.IsComplete
                                }).ToList();
                                db.EmployeeAssignOnboardingTask.AddRange(empAssignOnboardingTask);
                                db.SaveChanges();
                            }

                        }

                        // Task Progess Status Update
                        int totaltask = db.EmployeeAssignOnboardingTask.Where(x => x.EmpOnboardingId == employeeOnboarding.Id).Count();
                        int totalcompletetask = db.EmployeeAssignOnboardingTask.Where(x => x.EmpOnboardingId == employeeOnboarding.Id && x.IsComplete == true).Count();
                        employeeOnboarding.TotalTask = totaltask;
                        if (totaltask == totalcompletetask)
                        {
                            employeeOnboarding.OnboardingStatus = "Completed";
                        }
                        else if (totalcompletetask >= 1)
                        {
                            employeeOnboarding.OnboardingStatus = "In Progress";
                        }
                        db.SaveChanges();
                    }

                    response.Message = $"Onboarding Template Assign to Employee {CommonString.SaveMsg}";
                    response.Data = request.Id != Guid.Empty ? request.Id : employeeOnboarding.Id;
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"EmployeeOnboardingRepo Save - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Onboarding  Template Assign to Employee {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboardingRepo Save - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel Delete(Guid Id, Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EmployeeOnboarding employee = db.EmployeeOnboarding.FirstOrDefault(p => p.Id == Id);
                if (employee != null)
                {
                    employee.Status = (int)StatusEnum.Deleted;
                    employee.UpdatedBy = userId;
                    employee.UpdatedDate = DateTime.UtcNow;
                    db.Entry(employee).State = EntityState.Modified;
                    db.SaveChanges();

                    response.Message = $"Employee Onboarding {CommonString.DeleteMsg}";
                    response.Data = employee.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboarding Delete - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeOnboarding {CommonString.DeleteFailedMsg}";
            }
            return response;
        }


        public ApiResponseModel EmployeeOnboardingEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from eob in db.EmployeeOnboarding
                                    join emp in db.Employee on eob.EmpId equals emp.ID
                                    where eob.Status != (int)StatusEnum.Deleted
                                    orderby emp.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = emp.FirstName + " " + emp.LastName,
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
                    response.Message = " EmployeeOnboardingEmployeeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboardingRepo EmployeeOnboardingEmployeeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeOnboardingEmployeeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel EmployeeOnboardingSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from eob in db.EmployeeOnboarding
                                    join emp in db.Employee on eob.EmpId equals emp.ID
                                    join sup in db.Employee on emp.SupervisorId equals sup.ID into suplist
                                    from sup in suplist.DefaultIfEmpty()
                                    where eob.Status != (int)StatusEnum.Deleted
                                    orderby sup.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = sup.FirstName + " " + sup.LastName,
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
                    response.Message = " EmployeeOnboardingSupervisorFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboardingRepo EmployeeOnboardingSupervisorFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeOnboardingSupervisorFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel EmployeeOnboardingStatusFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from eob in db.EmployeeOnboarding
                                    where eob.Status != (int)StatusEnum.Deleted
                                    orderby eob.OnboardingStatus
                                    select new SelectListItem()
                                    {
                                        Text = eob.OnboardingStatus,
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
                    response.Message = " EmployeeOnboardingStatusFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboardingRepo EmployeeOnboardingStatusFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeOnboardingStatusFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel EmployeeOnboardingTemplateNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from eob in db.EmployeeOnboarding
                                    where eob.Status != (int)StatusEnum.Deleted
                                    orderby eob.TemplateName
                                    select new SelectListItem()
                                    {
                                        Text = eob.TemplateName,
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
                    response.Message = " EmployeeOnboardingTemplateNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboardingRepo EmployeeOnboardingTemplateNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeOnboardingTemplateNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
