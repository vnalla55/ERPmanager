using EllipticCurve.Utils;
using Intuit.Ipp.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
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
    public interface IEquipmentPaymentMethodRepo
    {
        /// <summary>
        /// Get all equipment payment method from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllEquipmentPaymentMethod(SearchRequestModel searchRequest);

        /// <summary>
        /// Get equipment payment method by perticular equipment payment method id from database.
        /// </summary>
        /// <param name="equipmentPaymentId">The AFENumber identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEquipmentPaymentMethod(string equipmentPaymentId);

        /// <summary>
        /// Insert or update equipment payment method in database.
        /// </summary>
        /// <param name="request"><see cref="EquipmentPaymentMethodViewModel"/>The EquipmentPaymentMethod model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveEquipmentPaymentMethod(EquipmentPaymentMethodViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete equipment payment method by perticular equipment payment method id from database.
        /// </summary>
        /// <param name="equipmentPaymentId">The EquipmentPaymentMethod identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteEquipmentPaymentMethod(Guid equipmentPaymentId);

        /// <summary>
        /// Check afenumber duplicate exist or not in database
        /// </summary>
        /// <param name="GLCode">The GLCode identifier.</param>
        /// <param name="equipmentPaymentId">The Equipment Payment identifier.</param>
        /// <param name="locationId">The Location identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateEquipmentPaymentMethod(string GLCode, Guid equipmentPaymentId, Guid locationId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="EquipmentPaymentMethodViewModel"/> object.
        /// </returns>
        EquipmentPaymentMethodViewModel Add();

        /// <summary>
        /// This is use for grid column payment method name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PaymentMethodNameFilter();

        /// <summary>
        /// This is use for grid column payment location name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PaymentLocationNameFilter();

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class EquipmentPaymentMethodRepo : IEquipmentPaymentMethodRepo
    {
        private readonly ILogger<IEquipmentPaymentMethodRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public EquipmentPaymentMethodRepo(ILogger<IEquipmentPaymentMethodRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IQuickbookRepository quickbookRepository, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _quickbookRepository = quickbookRepository;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllEquipmentPaymentMethod(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                EquipmentPaymentMethodViewModelData equipmentPaymentMethodViewModelData = new EquipmentPaymentMethodViewModelData();
                IQueryable<EquipmentPaymentMethodViewModel> equipmentPaymentMethods = (from e in db.EquipmentPaymentMethod
                                                                                       join pl in db.PaymentLocationMaster on e.LocationId equals pl.Id into aa
                                                                                       from pl in aa.DefaultIfEmpty()
                                                                                       where e.Status != (int)StatusEnum.Deleted
                                                                                       select new EquipmentPaymentMethodViewModel()
                                                                                       {
                                                                                           EquipmentPaymentId = e.EquipmentPaymentId,
                                                                                           PaymentMethodName = e.PaymentMethodName,
                                                                                           PaymentLocationName = pl.PaymentLocationName,
                                                                                           PaymentLocationId = pl.Id,
                                                                                           Note = e.Note,
                                                                                           CreatedBy = e.CreatedBy,
                                                                                           CreatedDate = e.CreatedDate,
                                                                                           UpdatedBy = e.UpdatedBy,
                                                                                           UpdatedDate = e.UpdatedDate,
                                                                                           Status = e.Status,
                                                                                           ApprovedStatus = e.ApprovedStatus,
                                                                                           ApprovedBy = e.ApprovedBy,
                                                                                           RejectReason = e.RejectReason ?? ""
                                                                                       });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    equipmentPaymentMethods = equipmentPaymentMethods.Where(e => e.PaymentMethodName.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                equipmentPaymentMethods = equipmentPaymentMethods.ApplyFiltering(searchRequest.request.Filters);
                equipmentPaymentMethodViewModelData.Total = equipmentPaymentMethods.Count();
                equipmentPaymentMethods = equipmentPaymentMethods.ApplySorting(searchRequest.request.Sorts);
                equipmentPaymentMethods = equipmentPaymentMethods.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                equipmentPaymentMethodViewModelData.Data = equipmentPaymentMethods.ToList();
                response.Data = equipmentPaymentMethodViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentPaymentMethodRepo GetAllEquipmentPaymentMethod - {ex }");

                return null;
            }
        }

        public ApiResponseModel GetEquipmentPaymentMethod(string equipmentPaymentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EquipmentPaymentMethodViewModel equipmentPaymentMethodViewModel = (from e in db.EquipmentPaymentMethod
                                                                                   where e.Status != (int)StatusEnum.Deleted
                                                                                   && e.EquipmentPaymentId.ToString() == equipmentPaymentId
                                                                                   select new EquipmentPaymentMethodViewModel()
                                                                                   {
                                                                                       EquipmentPaymentId = e.EquipmentPaymentId,
                                                                                       PaymentMethodName = e.PaymentMethodName,
                                                                                       Note = e.Note,
                                                                                       PaymentLocationId = e.LocationId.Value,
                                                                                       CreatedBy = e.CreatedBy,
                                                                                       CreatedDate = e.CreatedDate,
                                                                                       UpdatedBy = e.UpdatedBy,
                                                                                       UpdatedDate = e.UpdatedDate,
                                                                                       Status = e.Status,
                                                                                       ApprovedStatus = e.ApprovedStatus,
                                                                                       ApprovedBy = e.ApprovedBy,
                                                                                       RejectReason = e.RejectReason ?? ""
                                                                                   }).FirstOrDefault();
                if (equipmentPaymentMethodViewModel != null)
                {
                    equipmentPaymentMethodViewModel.ListOfPaymentLocation = (from dlm in db.PaymentLocationMaster
                                                                             where dlm.Status == (int)StatusEnum.Active
                                                                             orderby dlm.PaymentLocationName
                                                                             select new SelectListItem()
                                                                             {
                                                                                 Text = dlm.PaymentLocationName,
                                                                                 Value = dlm.Id.ToString(),
                                                                             }).ToList();
                    response.Data = equipmentPaymentMethodViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentPaymentMethodRepo GetEquipmentPaymentMethod - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveEquipmentPaymentMethod(EquipmentPaymentMethodViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EquipmentPaymentMethod equipmentPaymentMethod;
                if (request.EquipmentPaymentId != Guid.Empty)//Update
                {
                    equipmentPaymentMethod = db.EquipmentPaymentMethod.FirstOrDefault(p => p.EquipmentPaymentId == request.EquipmentPaymentId);
                    equipmentPaymentMethod.UpdatedBy = request.UpdatedBy;
                    equipmentPaymentMethod.UpdatedDate = request.UpdatedDate;
                    db.Entry(equipmentPaymentMethod).State = EntityState.Modified;
                }
                else //Insert
                {
                    equipmentPaymentMethod = new EquipmentPaymentMethod
                    {
                        EquipmentPaymentId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.EquipmentPaymentMethod.Add(equipmentPaymentMethod);
                }
                equipmentPaymentMethod.PaymentMethodName = request.PaymentMethodName;
                equipmentPaymentMethod.Note = request.Note;
                equipmentPaymentMethod.LocationId = request.PaymentLocationId;
                equipmentPaymentMethod.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                db.SaveChanges();
                ////bool IsSyncWithQuickbook = false;
                ////string SyncPaymentMethod = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbPaymentMathod")?.Value;
                ////IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncPaymentMethod) ?
                ////                        bool.Parse(SyncPaymentMethod) : false;
                ////if (IsSyncWithQuickbook)
                ////{
                ////    _quickbookRepository.SyncPaymentMethodWithQuickBooks(equipmentPaymentMethod);
                ////}
                response.Message = $"Payment Method {CommonString.SaveMsg}";
                response.Data = equipmentPaymentMethod.EquipmentPaymentId;

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.VendorPaymentMethodApproval, equipmentPaymentMethod.EquipmentPaymentId.ToString(), request.EquipmentPaymentId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.EquipmentPaymentId == Guid.Empty ? false : true);

            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentPaymentMethodRepo SaveEquipmentPaymentMethod - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Payment Method {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteEquipmentPaymentMethod(Guid equipmentPaymentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.VendorMaster.Count(p => p.PaymentMethodId == equipmentPaymentId);
                if (usedCount > 0)
                    message = "Vendor";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Payment Method because it is already used in {message}.";
                    return response;
                }

                EquipmentPaymentMethod equipmentPaymentMethod = db.EquipmentPaymentMethod.FirstOrDefault(p => p.EquipmentPaymentId == equipmentPaymentId);
                if (equipmentPaymentMethod != null)
                {
                    equipmentPaymentMethod.Status = (int)StatusEnum.Deleted;
                    db.Entry(equipmentPaymentMethod).State = EntityState.Modified;
                    db.SaveChanges();
                    bool IsSyncWithQuickbook = false;
                    string SyncPaymentMethod = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbPaymentMathod")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncPaymentMethod) ?
                                            bool.Parse(SyncPaymentMethod) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.DeleteQuickBookPaymentMethod(equipmentPaymentMethod.QuickBookId);
                    }
                    response.Message = $"Payment Method {CommonString.DeleteMsg}";
                    response.Data = equipmentPaymentMethod.EquipmentPaymentId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentPaymentMethodRepo DeleteEquipmentPaymentMethod - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateEquipmentPaymentMethod(string equipmentPaymentMethod, Guid equipmentPaymentId, Guid locationId)
        {
            try
            {
                bool Isdup = false;
                if (equipmentPaymentId != Guid.Empty)
                    Isdup = db.EquipmentPaymentMethod.Any(p => p.PaymentMethodName == equipmentPaymentMethod && p.LocationId == locationId && p.EquipmentPaymentId != equipmentPaymentId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.EquipmentPaymentMethod.Any(p => p.PaymentMethodName == equipmentPaymentMethod && p.LocationId == locationId && p.Status != (int)StatusEnum.Deleted);

                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentPaymentMethodRepo IsDuplicateEquipmentPaymentMethod - {ex }");
                return false;
            }
        }

        public EquipmentPaymentMethodViewModel Add()
        {
            try
            {
                EquipmentPaymentMethodViewModel equipmentPayment = new EquipmentPaymentMethodViewModel
                {
                    ListOfPaymentLocation = (from dlm in db.PaymentLocationMaster
                                             where dlm.Status == (int)StatusEnum.Active
                                             orderby dlm.PaymentLocationName
                                             select new SelectListItem()
                                             {
                                                 Text = dlm.PaymentLocationName,
                                                 Value = dlm.Id.ToString(),
                                             }).ToList()
                };
                return equipmentPayment;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentPaymentMethodRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel PaymentMethodNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var listOfCustomTaxName = (from e in db.EquipmentPaymentMethod
                                           where e.Status != (int)StatusEnum.Deleted
                                           orderby e.PaymentMethodName
                                           select new SelectListItem()
                                           {
                                               Text = e.PaymentMethodName
                                           }).Distinct().ToList().Where(p => p.Text != null).ToList();
                if (listOfCustomTaxName == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfCustomTaxName;
                    response.Message = "PaymentMethodNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentPaymentMethodRepo PaymentMethodNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PaymentMethodNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel PaymentLocationNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var listOfStateAgencyName = (from epm in db.EquipmentPaymentMethod
                                             join plm in db.PaymentLocationMaster on epm.LocationId equals plm.Id
                                             where plm.Status == (int)StatusEnum.Active
                                             where epm.Status != (int)StatusEnum.Deleted
                                             orderby plm.PaymentLocationName
                                             select new SelectListItem()
                                             {
                                                 Text = plm.PaymentLocationName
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
                    response.Message = "PaymentLocationNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentPaymentMethodRepo PaymentLocationNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PaymentLocationNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.EquipmentPaymentMethod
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
                _logger.LogError($"EquipmentPaymentMethodRepo GetApproveBy - {ex}");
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

                    EquipmentPaymentMethod po = db.EquipmentPaymentMethod.FirstOrDefault(p => p.EquipmentPaymentId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.VendorPaymentMethodApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.PaymentMethodName;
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
                _logger.LogError($"EquipmentPaymentMethodRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
