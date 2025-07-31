using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IDocumentLocationRepo
    {
        /// <summary>
        /// Get all document location from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllDocumentLocation(SearchRequestModel searchRequest);

        /// <summary>
        /// Get document location by perticular afe document location id from database.
        /// </summary>
        /// <param name="id">The DocumentLocation identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetDocumentLocation(Guid id);

        /// <summary>
        /// Insert or update DocumentLocation in database.
        /// </summary>
        /// <param name="request"><see cref="DocumentLocationViewModel"/>The DocumentLocation model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveDocumentLocation(DocumentLocationViewModel request);

        /// <summary>
        /// Delete afenumber by perticular afe number id from database.
        /// </summary>
        /// <param name="id">The DocumentLocation identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteDocumentLocation(Guid id);
    }

    public class DocumentLocationRepo : IDocumentLocationRepo
    {
        private readonly ILogger<DocumentLocationRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public DocumentLocationRepo(ILogger<DocumentLocationRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllDocumentLocation(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                DocumentLocationViewModelData documentLocationViewModelData = new DocumentLocationViewModelData();
                IQueryable<DocumentLocationViewModel> documentLocationViewModel = (from atm in db.DocumentLocationMaster
                                                                                   where atm.Status != (int)StatusEnum.Deleted
                                                                                   select new DocumentLocationViewModel()
                                                                                   {
                                                                                       Id = atm.Id,
                                                                                       DocumentLocationName = atm.DocumentLocationName,
                                                                                       CreatedBy = atm.CreatedBy,
                                                                                       CreatedDate = atm.CreatedDate,
                                                                                       UpdatedBy = atm.UpdatedBy,
                                                                                       UpdatedDate = atm.UpdatedDate,
                                                                                       Status = atm.Status
                                                                                   });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    documentLocationViewModel = documentLocationViewModel.Where(e => e.DocumentLocationName.ToLower().Contains(searchTextLower));
                }
                documentLocationViewModel = documentLocationViewModel.ApplyFiltering(searchRequest.request.Filters);
                documentLocationViewModelData.Total = documentLocationViewModel.Count();
                documentLocationViewModel = documentLocationViewModel.ApplySorting(searchRequest.request.Sorts);
                documentLocationViewModel = documentLocationViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                documentLocationViewModelData.Data = documentLocationViewModel.ToList();
                response.Data = documentLocationViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentLocationRepo GetAllDocumentLocation - {ex.Message }");
                return null;
            }
        }

        public ApiResponseModel GetDocumentLocation(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DocumentLocationViewModel documentLocationViewModel = (from atm in db.DocumentLocationMaster
                                                                       where atm.Status != (int)StatusEnum.Deleted
                                                                            && atm.Id == id
                                                                       select new DocumentLocationViewModel()
                                                                       {
                                                                           Id = atm.Id,
                                                                           DocumentLocationName = atm.DocumentLocationName,
                                                                           CreatedBy = atm.CreatedBy,
                                                                           CreatedDate = atm.CreatedDate,
                                                                           UpdatedBy = atm.UpdatedBy,
                                                                           UpdatedDate = atm.UpdatedDate,
                                                                           Status = atm.Status
                                                                       }).FirstOrDefault();
                if (documentLocationViewModel != null)
                {
                    response.Data = documentLocationViewModel;
                    response.Message = "Get Document Location Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentLocationRepo GetDocumentLocation - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveDocumentLocation(DocumentLocationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.Id != Guid.Empty)
                    Isdup = db.DocumentLocationMaster.Any(p => p.DocumentLocationName == request.DocumentLocationName && p.Id != request.Id && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.DocumentLocationMaster.Any(p => p.DocumentLocationName == request.DocumentLocationName && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = CommonString.RecordAlreadyExist;
                    return response;
                }
                DocumentLocationMaster acccountTypeMaster;
                if (request.Id != Guid.Empty)//Update
                {
                    acccountTypeMaster = db.DocumentLocationMaster.FirstOrDefault(p => p.Id == request.Id);
                    acccountTypeMaster.UpdatedBy = request.UpdatedBy;
                    acccountTypeMaster.UpdatedDate = request.UpdatedDate;
                    db.Entry(acccountTypeMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    acccountTypeMaster = new DocumentLocationMaster
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.DocumentLocationMaster.Add(acccountTypeMaster);
                }
                acccountTypeMaster.DocumentLocationName = request.DocumentLocationName;
                db.SaveChanges();
                response.Message = $"Document Location { CommonString.SaveMsg}";
                response.Data = acccountTypeMaster.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentLocationRepo SaveDocumentLocation - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Document Location {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteDocumentLocation(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.DocumentTypeMaster.Count(p => p.Status != (int)StatusEnum.Deleted && p.Id == id);
                if (usedCount > 0)
                {
                    message = "Document Type Master";
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Document Location because it is already used in {message}.";
                    return response;
                }
                DocumentLocationMaster documentLocationMaster = db.DocumentLocationMaster.FirstOrDefault(p => p.Id == id);
                if (documentLocationMaster != null)
                {
                    documentLocationMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(documentLocationMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Document Location {CommonString.DeleteMsg}";
                    response.Data = documentLocationMaster.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentLocationRepo DeleteDocumentLocation - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
    }

}
