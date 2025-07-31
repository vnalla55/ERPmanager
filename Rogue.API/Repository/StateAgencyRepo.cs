using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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

namespace Rogue.API.Repository
{
    public interface IStateAgencyRepo
    {
        /// <summary>
        /// Get all state agency from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllStateAgency(SearchRequestModel searchRequest);

        /// <summary>
        /// Get state agency by perticular state agency id from database.
        /// </summary>
        /// <param name="stateAgencyId">The StateAgency identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetStateAgency(Guid stateAgencyId);

        /// <summary>
        /// Insert or update state agency in database.
        /// </summary>
        /// <param name="request"><see cref="StateAgencyViewModel"/>The StateAgency model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveStateAgency(StateAgencyViewModel request);

        /// <summary>
        /// Get dropdown list data like list of State.
        /// </summary>
        /// <returns>
        ///The <see cref="StateAgencyViewModel"/> object.
        /// </returns>
        StateAgencyViewModel Add();

        /// <summary>
        /// Delete state agency by perticular state agency id from database.
        /// </summary>
        /// <param name="stateAgencyId">The StateAgency identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteStateAgency(Guid stateAgencyId);

        /// <summary>
        /// Get all state agency tax from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetStateAgencyTaxReports(SearchRequestModel searchRequest);

        /// <summary>
        /// Adds a new state agency tax record payment to the database.
        /// </summary>
        /// <param name="request"><see cref="StateAgencyTaxRecordPaymentViewModel"/>The view model containing payment details.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddRecordPayment(StateAgencyTaxRecordPaymentViewModel request);

        /// <summary>
        /// This is use for grid column agency name dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel StateAgencyNameFilter();

        /// <summary>
        /// This is use for grid column department name dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel TaxDepartmentNameFilter();
    }

    public class StateAgencyRepo : IStateAgencyRepo
    {
        private readonly ILogger<StateAgencyRepo> _logger;
        public readonly RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public StateAgencyRepo(ILogger<StateAgencyRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllStateAgency(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                StateAgencyViewModelData stateAgencyViewModelData = new StateAgencyViewModelData();
                IQueryable<StateAgencyViewModel> stateAgencyViewModel = (from sam in db.StateAgencyMaster
                                                                         join sm in db.StateMaster on sam.StateId equals sm.StateId
                                                                         where sam.Status != (int)StatusEnum.Deleted
                                                                         orderby sm.StateName
                                                                         select new StateAgencyViewModel()
                                                                         {
                                                                             StateAgencyId = sam.StateAgencyId,
                                                                             StateId = sam.StateId,
                                                                             StateName = sm.StateName,
                                                                             TaxDepartmentName = sam.TaxDepartmentName,
                                                                             CreatedBy = sam.CreatedBy,
                                                                             CreatedDate = sam.CreatedDate,
                                                                             UpdatedBy = sam.UpdatedBy,
                                                                             UpdatedDate = sam.UpdatedDate,
                                                                             Status = sam.Status
                                                                         });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    stateAgencyViewModel = stateAgencyViewModel.Where(e => e.StateName.ToLower().Contains(searchTextLower) ||
                                                        e.TaxDepartmentName.ToLower().Contains(searchTextLower)
                                                        );
                }
                stateAgencyViewModel = stateAgencyViewModel.ApplyFiltering(searchRequest.request.Filters);
                stateAgencyViewModelData.Total = stateAgencyViewModel.Count();
                stateAgencyViewModel = stateAgencyViewModel.ApplySorting(searchRequest.request.Sorts);
                stateAgencyViewModel = stateAgencyViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                stateAgencyViewModelData.Data = stateAgencyViewModel.ToList();
                response.Data = stateAgencyViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"StateAgencyRepo GetAllStateAgency - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetStateAgency(Guid stateAgencyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                StateAgencyViewModel stateAgencyViewModel = (from sam in db.StateAgencyMaster
                                                             where sam.Status != (int)StatusEnum.Deleted
                                                              && sam.StateAgencyId == stateAgencyId
                                                             select new StateAgencyViewModel()
                                                             {
                                                                 StateAgencyId = sam.StateAgencyId,
                                                                 StateId = sam.StateId,
                                                                 TaxDepartmentName = sam.TaxDepartmentName,
                                                                 CreatedBy = sam.CreatedBy,
                                                                 CreatedDate = sam.CreatedDate,
                                                                 UpdatedBy = sam.UpdatedBy,
                                                                 UpdatedDate = sam.UpdatedDate,
                                                                 Status = sam.Status,
                                                                 DueDate = sam.DueDate
                                                             }).FirstOrDefault();
                if (stateAgencyViewModel != null)
                {
                    stateAgencyViewModel.ListOfState = (from atm in db.StateMaster
                                                        where atm.Status == (int)StatusEnum.Active
                                                        orderby atm.StateName
                                                        select new SelectListItem()
                                                        {
                                                            Text = atm.StateName,
                                                            Value = atm.StateId.ToString(),
                                                        }).ToList();
                    response.Data = stateAgencyViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"StateAgencyRepo GetStateAgency - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetStateAgency failed.";
            }
            return response;
        }

        public ApiResponseModel SaveStateAgency(StateAgencyViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.StateAgencyId != Guid.Empty)
                    Isdup = db.StateAgencyMaster.Any(p => p.StateId == request.StateId && p.TaxDepartmentName == request.TaxDepartmentName && p.StateAgencyId != request.StateAgencyId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.StateAgencyMaster.Any(p => p.StateId == request.StateId && p.TaxDepartmentName == request.TaxDepartmentName && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = "Record already exists!";
                    return response;
                }
                StateAgencyMaster stateAgencyMaster;
                if (request.StateAgencyId != Guid.Empty)//Update
                {
                    stateAgencyMaster = db.StateAgencyMaster.FirstOrDefault(p => p.StateAgencyId == request.StateAgencyId);
                    stateAgencyMaster.UpdatedBy = request.UpdatedBy;
                    stateAgencyMaster.UpdatedDate = request.UpdatedDate;
                    db.Entry(stateAgencyMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    stateAgencyMaster = new StateAgencyMaster
                    {
                        StateAgencyId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.StateAgencyMaster.Add(stateAgencyMaster);
                }
                stateAgencyMaster.StateId = request.StateId;
                stateAgencyMaster.TaxDepartmentName = request.TaxDepartmentName;
                stateAgencyMaster.DueDate = request.DueDate;
                db.SaveChanges();
                response.Message = $"State Agency {CommonString.SaveMsg}";
                response.Data = stateAgencyMaster.StateAgencyId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"StateAgencyRepo SaveStateAgency - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"State Agency {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public StateAgencyViewModel Add()
        {
            try
            {
                StateAgencyViewModel stateAgencyViewModel = new StateAgencyViewModel
                {
                    ListOfState = (from atm in db.StateMaster
                                   where atm.Status == (int)StatusEnum.Active
                                   orderby atm.StateName
                                   select new SelectListItem()
                                   {
                                       Text = atm.StateName,
                                       Value = atm.StateId.ToString(),
                                   }).ToList()
                };
                return stateAgencyViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"StateAgencyRepo Add - {ex.Message}");
                return null;
            }
        }

        public ApiResponseModel DeleteStateAgency(Guid stateAgencyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.JobTicketTaxMaster.Count(p => p.Status != (int)StatusEnum.Deleted && p.StateAgencyId == stateAgencyId);
                if (usedCount > 0)
                    message = "Job Ticket Tax Master";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete State Agency because it is already used in {message}.";
                    return response;
                }
                StateAgencyMaster stateAgencyMaster = db.StateAgencyMaster.FirstOrDefault(p => p.StateAgencyId == stateAgencyId);
                if (stateAgencyMaster != null)
                {
                    stateAgencyMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(stateAgencyMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"State Agency {CommonString.DeleteMsg}";
                    response.Data = stateAgencyMaster.StateAgencyId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"StateAgencyRepo DeleteStateAgency - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"State Agency {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetStateAgencyTaxReports(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                StateAgencyTaxReportsModelData stateAgencyTaxReportsModelData = new StateAgencyTaxReportsModelData();
                DateTime? dueDateST;
                DateTime? dueDateEd;
                if (searchRequest.DueDateStart != null && searchRequest.DueDateStart != DateTime.MinValue)
                    dueDateST = searchRequest.DueDateStart;
                else
                    dueDateST = null;
                if (searchRequest.DueDateEnd != null && searchRequest.DueDateEnd != DateTime.MinValue)
                    dueDateEd = searchRequest.DueDateEnd;
                else
                    dueDateEd = null;
                List<StateAgencyTaxReportsViewModel> model = new List<StateAgencyTaxReportsViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_StateAgencyTaxReports")
                    .WithSqlParam("DueDateStart", dueDateST)
                    .WithSqlParam("DueDateEnd", dueDateEd)
                    .WithSqlParam("TaxStatus", searchRequest.TaxStatus)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<StateAgencyTaxReportsViewModel>().ToList();
                   });

                IQueryable<StateAgencyTaxReportsViewModel> stateAgencyTaxReportsViewModel = model.AsQueryable<StateAgencyTaxReportsViewModel>();
                string searchText = searchRequest.searchText;
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    stateAgencyTaxReportsViewModel = stateAgencyTaxReportsViewModel.Where(e => e.StateAgency.ToLower().Contains(searchTextLower) ||
                                                                                                e.Period.ToLower().Contains(searchTextLower) ||
                                                                                                e.TaxAmount.ToString().Contains(searchTextLower) ||
                                                                                                e.TotalPaid.ToString().Contains(searchTextLower) ||
                                                                                                e.TaxStatus.ToLower().ToString().Contains(searchTextLower));
                }
                stateAgencyTaxReportsViewModel = stateAgencyTaxReportsViewModel.ApplyFiltering(searchRequest.request.Filters);
                stateAgencyTaxReportsModelData.Total = stateAgencyTaxReportsViewModel.Count();
                stateAgencyTaxReportsViewModel = stateAgencyTaxReportsViewModel.ApplySorting(searchRequest.request.Sorts);
                stateAgencyTaxReportsViewModel = stateAgencyTaxReportsViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                stateAgencyTaxReportsModelData.Data = stateAgencyTaxReportsViewModel.ToList();
                response.Data = stateAgencyTaxReportsModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo GetStateAgencyTaxReports - {ex }");
                return null;
            }
        }

        public ApiResponseModel AddRecordPayment(StateAgencyTaxRecordPaymentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                StateAgencyTaxRecordPayment stateAgencyTaxRecordPayment = new StateAgencyTaxRecordPayment
                {
                    Id = Guid.NewGuid(),
                    StateAgencyId = request.StateAgencyId,
                    Period = request.Period,
                    TotalPaidAmount = request.TotalPaidAmount,
                    Note = request.Note,
                    PaymentDate = DateTime.Now,
                    CreatedBy = request.CreatedBy,
                    CreatedDate = DateTime.Now,
                    Status = (int)StatusEnum.Active
                };
                db.StateAgencyTaxRecordPayment.Add(stateAgencyTaxRecordPayment);
                db.SaveChanges();
                response.Message = $"Record Payment {CommonString.SaveMsg}";
                response.Data = stateAgencyTaxRecordPayment.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Record Payment AddRecordPayment - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Record Payment {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel StateAgencyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var listOfStateAgencyName = (from e in db.StateAgencyMaster
                                             join sm in db.StateMaster on e.StateId equals sm.StateId
                                             where sm.Status == (int)StatusEnum.Active
                                             where e.Status != (int)StatusEnum.Deleted
                                             orderby sm.StateName
                                             select new SelectListItem()
                                             {
                                                 Text = sm.StateName,
                                             }).Distinct().ToList().Where(p => p.Text != null).ToList();
                if (listOfStateAgencyName == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfStateAgencyName;
                    response.Message = " StateAgencyNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"StateAgencyRepo StateAgencyNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"StateAgencyNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel TaxDepartmentNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var listOfTaxDepartment = (from sam in db.StateAgencyMaster
                                           where sam.Status != (int)StatusEnum.Deleted
                                           orderby sam.TaxDepartmentName
                                           select new SelectListItem()
                                           {
                                               Text = sam.TaxDepartmentName
                                           }).Distinct().ToList().Where(p => p.Text != null).ToList();
                if (listOfTaxDepartment == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfTaxDepartment;
                    response.Message = "TaxDepartmentNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"StateAgencyRepo TaxDepartmentNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"TaxDepartmentNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }
}
