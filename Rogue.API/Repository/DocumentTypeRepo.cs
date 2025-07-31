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
    public interface IDocumentTypeRepo
    {
        /// <summary>
        /// Get all document type from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllDocumentType(SearchRequestModel searchRequest);

        /// <summary>
        /// Get document type by perticular document type id from database.
        /// </summary>
        /// <param name="id">The DocumentType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetDocumentType(Guid id);

        /// <summary>
        /// Insert or update document type in database.
        /// </summary>
        /// <param name="request"><see cref="DocumentTypeViewModel"/>The DocumentType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveDocumentType(DocumentTypeViewModel request);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="DocumentTypeViewModel"/> object.
        /// </returns>
        DocumentTypeViewModel Add();

        /// <summary>
        /// Delete document type by perticular document type id from database.
        /// </summary>
        /// <param name="id">The DocumentType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteDocumentType(Guid id);

        /// <summary>
        /// This is use for grid column document type dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DocumentTypeFilter();

        /// <summary>
        /// This is use for grid column document location dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DocumentLocationFilter();
    }

    public class DocumentTypeRepo : IDocumentTypeRepo
    {
        private readonly ILogger<AssignmentTypeRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public DocumentTypeRepo(ILogger<AssignmentTypeRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllDocumentType(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                DocumentTypeViewModelData documentTypeViewModelData = new DocumentTypeViewModelData();
                IQueryable<DocumentTypeViewModel> documentTypeViewModel = (from dtm in db.DocumentTypeMaster
                                                                           join a in db.DocumentLocationMaster on dtm.DocumentLocationId equals a.Id into aa
                                                                           from dlm in aa.DefaultIfEmpty()
                                                                           where dtm.Status != (int)StatusEnum.Deleted
                                                                           orderby dlm.DocumentLocationName
                                                                           select new DocumentTypeViewModel()
                                                                           {
                                                                               Id = dtm.Id,
                                                                               DocumentTypeName = dtm.DocumentTypeName,
                                                                               DocumentLocation = dlm.DocumentLocationName,
                                                                               DocumentLocationId = dtm.DocumentLocationId,
                                                                               CreatedBy = dtm.CreatedBy,
                                                                               CreatedDate = dtm.CreatedDate,
                                                                               UpdatedBy = dtm.UpdatedBy,
                                                                               UpdatedDate = dtm.UpdatedDate,
                                                                               Status = dtm.Status
                                                                           }); ;
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    documentTypeViewModel = documentTypeViewModel.Where(e => e.DocumentTypeName.ToLower().Contains(searchTextLower) ||
                                                       (e.DocumentLocation != null && e.DocumentLocation.ToLower().Contains(searchTextLower))
                                                        );
                }
                documentTypeViewModel = documentTypeViewModel.ApplyFiltering(searchRequest.request.Filters);
                documentTypeViewModelData.Total = documentTypeViewModel.Count();
                documentTypeViewModel = documentTypeViewModel.ApplySorting(searchRequest.request.Sorts);
                documentTypeViewModel = documentTypeViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                documentTypeViewModelData.Data = documentTypeViewModel.ToList();
                response.Data = documentTypeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentTypeRepo GetAllDocumentType - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetDocumentType(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DocumentTypeViewModel documentTypeViewModel = (from dtm in db.DocumentTypeMaster
                                                               where dtm.Status != (int)StatusEnum.Deleted
                                                                      && dtm.Id == id
                                                               select new DocumentTypeViewModel()
                                                               {
                                                                   Id = dtm.Id,
                                                                   DocumentTypeName = dtm.DocumentTypeName,
                                                                   DocumentLocationId = dtm.DocumentLocationId,
                                                                   CreatedBy = dtm.CreatedBy,
                                                                   CreatedDate = dtm.CreatedDate,
                                                                   UpdatedBy = dtm.UpdatedBy,
                                                                   UpdatedDate = dtm.UpdatedDate,
                                                                   Status = dtm.Status
                                                               }).FirstOrDefault();
                if (documentTypeViewModel != null)
                {
                    documentTypeViewModel.ListOfDocumentLocation = (from dlm in db.DocumentLocationMaster
                                                                    where dlm.Status == (int)StatusEnum.Active
                                                                    orderby dlm.DocumentLocationName
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = dlm.DocumentLocationName,
                                                                        Value = dlm.Id.ToString(),
                                                                    }).ToList();
                    response.Data = documentTypeViewModel;
                    response.Message = "Get Document Type Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentTypeRepo GetDocumentType - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetDocumentType failed.";
            }
            return response;
        }

        public DocumentTypeViewModel Add()
        {
            try
            {
                DocumentTypeViewModel documentTypeViewModel = new DocumentTypeViewModel
                {
                    ListOfDocumentLocation = (from dlm in db.DocumentLocationMaster
                                              where dlm.Status == (int)StatusEnum.Active
                                              orderby dlm.DocumentLocationName
                                              select new SelectListItem()
                                              {
                                                  Text = dlm.DocumentLocationName,
                                                  Value = dlm.Id.ToString(),
                                              }).ToList()
                };
                return documentTypeViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentTypeRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveDocumentType(DocumentTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.Id != Guid.Empty)
                    Isdup = db.DocumentTypeMaster.Any(p => p.DocumentTypeName == request.DocumentTypeName && p.DocumentLocationId == request.DocumentLocationId && p.Id != request.Id && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.DocumentTypeMaster.Any(p => p.DocumentTypeName == request.DocumentTypeName && p.DocumentLocationId == request.DocumentLocationId && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Document Type {CommonString.AlreadyExist}";
                    return response;
                }
                DocumentTypeMaster documentTypeMaster;
                if (request.Id != Guid.Empty)//Update
                {
                    documentTypeMaster = db.DocumentTypeMaster.FirstOrDefault(p => p.Id == request.Id);
                    documentTypeMaster.UpdatedBy = request.UpdatedBy;
                    documentTypeMaster.UpdatedDate = request.UpdatedDate;
                    db.Entry(documentTypeMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    documentTypeMaster = new DocumentTypeMaster
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.DocumentTypeMaster.Add(documentTypeMaster);
                }
                documentTypeMaster.DocumentLocationId = request.DocumentLocationId;
                documentTypeMaster.DocumentTypeName = request.DocumentTypeName;
                db.SaveChanges();
                response.Message = $"Document Type {CommonString.SaveMsg}";
                response.Data = documentTypeMaster.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentTypeRepo SaveDocumentType - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Document Type {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteDocumentType(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DocumentTypeMaster documentTypeMaster = db.DocumentTypeMaster.FirstOrDefault(p => p.Id == id);
                if (documentTypeMaster != null)
                {
                    documentTypeMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(documentTypeMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Document Type {CommonString.DeleteMsg}";
                    response.Data = documentTypeMaster.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentTypeRepo Delete DocumentType - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Document Type {CommonString.DeleteFailedMsg}";
            }
            return response;
        }


        public ApiResponseModel DocumentTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from dtm in db.DocumentTypeMaster
                                    where dtm.Status != (int)StatusEnum.Deleted
                                    orderby dtm.DocumentTypeName
                                    select new SelectListItem()
                                    {
                                        Text = dtm.DocumentTypeName.Trim(),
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
                    response.Message = "DocumentTypeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentTypeRepo DocumentTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DocumentTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel DocumentLocationFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from dtm in db.DocumentTypeMaster
                                    join a in db.DocumentLocationMaster on dtm.DocumentLocationId equals a.Id into aa
                                    from dlm in aa.DefaultIfEmpty()
                                    where dtm.Status != (int)StatusEnum.Deleted
                                    orderby dlm.DocumentLocationName
                                    select new SelectListItem()
                                    {
                                        Text = dlm.DocumentLocationName.Trim(),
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
                    response.Message = "DocumentLocationFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentTypeRepo DocumentLocationFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DocumentLocationFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
