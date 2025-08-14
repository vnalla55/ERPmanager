using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Intuit.Ipp.Data;
using Intuit.Ipp.QueryFilter;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph.Models.Security;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;

namespace Rogue.API.Repository
{
    public class PhotoLibraryRepo : IPhotoLibraryRepo
    {

        private readonly ILogger<PhotoLibraryRepo> _logger;
        public RogueDbContext db;
        private readonly AppSettingsModel _options;

        public PhotoLibraryRepo(ILogger<PhotoLibraryRepo> logger, RogueDbContext _db, IOptions<AppSettingsModel> options)
        {
            _logger = logger;
            db = _db;
            _options = options.Value;
        }

        public PhotoLibraryViewModel FillAFEMappingData(long branchLocationId, long customerId)
        {
            try
            {
                PhotoLibraryViewModel photoLibraryViewModel = new PhotoLibraryViewModel
                {
                    AFEProjectNumbers = (from c in db.AFENumber
                                         join map in db.AFEBranchLocationMapping on c.AFENumberId equals map.AFENumberId
                                         where c.Status == (int)StatusEnum.Active
                                               && c.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                               && c.CustomerId == customerId
                                               && map.BranchLocationId == branchLocationId
                                         select new SelectListItem
                                         {
                                             Text = c.AFENumberOrAFEProperty,
                                             Value = c.AFENumberId.ToString(),
                                         }).ToList(),

                };

                return photoLibraryViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo FillAFEMappingData - {ex}");
                return null;
            }

        }

        public PhotoLibraryViewModel FillCustomerMappingData(long branchLocationId)
        {

            try
            {
                PhotoLibraryViewModel photoLibraryViewModel = new PhotoLibraryViewModel
                {
                    Customers = (from c in db.Customer
                                 join jctbm in db.BranchLocationCustomerMapping on c.CustomerId equals jctbm.CustomerId
                                 where c.Status == (int)StatusEnum.Active && jctbm.BranchId == branchLocationId && c.ParentCustomerId == null
                                 orderby c.CustomerName ascending
                                 select new SelectListItem()
                                 {
                                     Text = c.CustomerName,
                                     Value = c.CustomerId.ToString(),
                                 }).ToList(),
                };
                return photoLibraryViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo FillCustomerMappingData - {ex}");
                return null;
            }
        }

        public PhotoLibraryViewModel FillServiceMappingData(Guid AFENumberId)
        {
            try
            {
                PhotoLibraryViewModel photoLibraryViewModel = new PhotoLibraryViewModel
                {
                    ServiceItems = (from jt in db.JobTicket
                                    join afen in db.AFENumber
                                        on jt.AFENumber equals afen.AFENumberOrAFEProperty
                                    join jtsd in db.JobTicketServiceDetail
                                        on jt.JobTicketId equals jtsd.JobTicketId
                                    join ic in db.ItemCode
                                        on jtsd.ServiceId equals ic.ItemCodeId
                                    where afen.AFENumberId == AFENumberId
                                          && afen.Status == (int)StatusEnum.Active
                                          && afen.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                          && jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    select new SelectListItem()
                                    {
                                        Text = ic.ItemCodeName,
                                        Value = ic.ItemCodeId.ToString(),
                                    }).ToList(),
                };

                return photoLibraryViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo FillServiceMappingData - {ex}");
                return null;
            }
        }

        public PhotoLibraryViewModel GetImagesByFilters(PhotoFilterViewModel request)
        {
            try
            {
                SaveDoc doc = new SaveDoc();

                // Bind All Location List
                PhotoLibraryViewModel photoLibraryViewModel = new PhotoLibraryViewModel
                {

                    BranchLocations = (from bl in db.BranchLocation
                                       where bl.Status == (int)StatusEnum.Active
                                       orderby bl.BranchLocationName ascending
                                       select new SelectListItem()
                                       {
                                           Text = bl.BranchLocationName,
                                           Value = bl.BranchId.ToString(),
                                       }).ToList()
                };

                // Bind Customer Details 
                if (request.BranchLocationId != null && request.BranchLocationId > 0)
                {
                    photoLibraryViewModel.Customers = (from c in db.Customer
                                                       join jctbm in db.BranchLocationCustomerMapping on c.CustomerId equals jctbm.CustomerId
                                                       where c.Status == (int)StatusEnum.Active && jctbm.BranchId == request.BranchLocationId && c.ParentCustomerId == null
                                                       orderby c.CustomerName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = c.CustomerName,
                                                           Value = c.CustomerId.ToString(),
                                                       }).ToList();
                    // Selected Branch Details
                    photoLibraryViewModel.SelectedBranchLocationId = request.BranchLocationId.Value;
                    photoLibraryViewModel.SelectedBranchLocation = photoLibraryViewModel.BranchLocations
                            .Where(bl => bl.Value == photoLibraryViewModel.SelectedBranchLocationId.ToString())
                            .Select(bl => bl.Text)
                            .FirstOrDefault();
                }

                // Bind AFENumber Details
                if (request.BranchLocationId != null && request.BranchLocationId > 0 && request.CustomerId != null && request.CustomerId > 0)
                {
                    photoLibraryViewModel.AFEProjectNumbers = (from c in db.AFENumber
                                                               join map in db.AFEBranchLocationMapping on c.AFENumberId equals map.AFENumberId
                                                               where c.Status == (int)StatusEnum.Active
                                                                     && c.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                     && c.CustomerId == request.CustomerId
                                                                     && map.BranchLocationId == request.BranchLocationId
                                                               select new SelectListItem
                                                               {
                                                                   Text = c.AFENumberOrAFEProperty,
                                                                   Value = c.AFENumberId.ToString(),
                                                               }).ToList();

                    // Selected Customer Details 
                    photoLibraryViewModel.SelectedCustomerId = request.CustomerId.Value;
                    photoLibraryViewModel.SelectedCustomer = photoLibraryViewModel.Customers
                            .Where(c => c.Value == photoLibraryViewModel.SelectedCustomerId.ToString())
                            .Select(c => c.Text)
                            .FirstOrDefault();
                }

                // Bind Service Details
                if (!string.IsNullOrWhiteSpace(request.AFENumberId))
                {
                    photoLibraryViewModel.ServiceItems = (from jt in db.JobTicket
                                                          join afen in db.AFENumber
                                                              on jt.AFENumber equals afen.AFENumberOrAFEProperty
                                                          join jtsd in db.JobTicketServiceDetail
                                                              on jt.JobTicketId equals jtsd.JobTicketId
                                                          join ic in db.ItemCode
                                                              on jtsd.ServiceId equals ic.ItemCodeId
                                                          where afen.AFENumberId == Guid.Parse(request.AFENumberId)
                                                                && afen.Status == (int)StatusEnum.Active
                                                                && afen.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                && jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                          select new SelectListItem()
                                                          {
                                                              Text = ic.ItemCodeName,
                                                              Value = ic.ItemCodeId.ToString(),
                                                          }).ToList();

                    // Bind the Selected AFENumber 
                    photoLibraryViewModel.SelectedAFENumberId = Guid.Parse(request.AFENumberId);
                    photoLibraryViewModel.SelectedAFENumber = photoLibraryViewModel.AFEProjectNumbers
                            .Where(c => c.Value == photoLibraryViewModel.SelectedAFENumberId.ToString())
                            .Select(c => c.Text)
                            .FirstOrDefault();

                }

                if (!string.IsNullOrWhiteSpace(request.ServiceItemId))
                {
                    // Bind Selected Service Items 

                    photoLibraryViewModel.SelectedServiceItemId = Guid.Parse(request.ServiceItemId);
                    photoLibraryViewModel.SelectedServiceItem = photoLibraryViewModel.ServiceItems
                            .Where(c => c.Value == photoLibraryViewModel.SelectedServiceItemId.ToString())
                            .Select(c => c.Text)
                            .FirstOrDefault();
                }




                var ListOfImages = (from jtd in db.JobTicketDocuments
                                    join ic in db.ItemCode
                                        on jtd.ItemCodeId equals ic.ItemCodeId
                                    join jt in db.JobTicket
                                        on jtd.JobTicketId equals jt.JobTicketId
                                    join afe in db.AFENumber
                                        on jt.AFENumber equals afe.AFENumberOrAFEProperty
                                    join bl in db.BranchLocation
                                        on jt.BranchLocationId equals bl.BranchId
                                    join jtsd in db.JobTicketServiceDetail
                                        on jt.JobTicketId equals jtsd.JobTicketId
                                    join cpsd in db.Customer
                                        on jt.CustomerId equals cpsd.CustomerId
                                    where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                          afe.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                          afe.Status == (int)StatusEnum.Active
                                    select new
                                    {
                                        ImageId = jtd.DocumentId,
                                        ImageUrl = jtd.FileName,
                                        AFENumber = jt.AFENumber,
                                        Customer = cpsd.CustomerName,
                                        BranchLocation = bl.BranchLocationName,
                                        ServiceItem = ic.ItemCodeName,
                                        DateTaken = jtd.CreatedDate,
                                        BranchLocationId = bl.BranchId,
                                        CustomerId = cpsd.CustomerId,
                                        AFENumberId = afe.AFENumberId,
                                        ServiceItemCodeId = ic.ItemCodeId,
                                        Tags = jtd.Tags
                                    })
                              .AsQueryable();

                if (request.BranchLocationId.HasValue && request.BranchLocationId.Value != 0)
                    ListOfImages = ListOfImages.Where(x => x.BranchLocationId == request.BranchLocationId);

                if (request.CustomerId.HasValue && request.CustomerId.Value != 0)
                    ListOfImages = ListOfImages.Where(x => x.CustomerId == request.CustomerId);

                if (!string.IsNullOrWhiteSpace(request.AFENumberId))
                    ListOfImages = ListOfImages.Where(x => x.AFENumberId.ToString() == request.AFENumberId);

                if (!string.IsNullOrWhiteSpace(request.ServiceItemId))
                    ListOfImages = ListOfImages.Where(x => x.ServiceItemCodeId.ToString() == request.ServiceItemId);

                if (!string.IsNullOrWhiteSpace(request.Tag))
                {
                    var tagSet = (request.Tag ?? string.Empty)
                               .Split(',', StringSplitOptions.RemoveEmptyEntries)
                               .Select(t => t.Trim())
                               .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    var images = ListOfImages.Distinct().ToList(); // execute SQL first

                    ListOfImages = images
                        .Where(x => !string.IsNullOrWhiteSpace(x.Tags) &&
                                    x.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                          .Select(t => t.Trim())
                                          .Any(t => tagSet.Contains(t)))
                        .AsQueryable();
                }

                if (request.StartDate.HasValue)
                    ListOfImages = ListOfImages.Where(x => x.DateTaken >= request.StartDate.Value);

                if (request.EndDate.HasValue)
                    ListOfImages = ListOfImages.Where(x => x.DateTaken <= request.EndDate.Value);

                string domainURL = _options.BaseAPIURL;

                photoLibraryViewModel.Photos = ListOfImages.Select(p => new PhotoCardViewModel
                {
                    ImageId = p.ImageId,
                    ImageUrl = domainURL + doc.GetImageURL(p.ImageUrl, ImageTypeEnum.JobTicketDocuments),
                    AFENumber = p.AFENumber,
                    Customer = p.Customer,
                    BranchLocation = p.BranchLocation,
                    ServiceItem = p.ServiceItem,
                    DateTaken = p.DateTaken,
                    Tags = p.Tags
                })
                .Distinct()
                .ToList();

                return photoLibraryViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo GetImagesByFilters - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveTags(PhotoTagModel tagModel)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try
            {
                JobTicketDocuments jobTicketDocument = db.JobTicketDocuments.FirstOrDefault(x => x.DocumentId == tagModel.DocumentId);
                jobTicketDocument.Tags = tagModel.Tags;
                db.SaveChanges();

                apiResponseModel.Code = (int)HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo SaveTags - {ex}");
                apiResponseModel.Code = (int)HttpStatusCode.BadRequest;
            }
            return apiResponseModel;
        }

        ApiResponseModel IPhotoLibraryRepo.GetTagsByDocumentId(long documentId)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try
            {
                JobTicketDocuments jobTicketDocument = db.JobTicketDocuments.FirstOrDefault(x => x.DocumentId == documentId);
                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = jobTicketDocument.Tags;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo SaveTags - {ex}");
                apiResponseModel.Code = (int)HttpStatusCode.BadRequest;
            }
            return apiResponseModel;
        }

        public ApiResponseModel SearchTagsByTxt(string q, int page = 1)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try
            {
                int pageSize = 7;
                List<TagResult> tagResult = new List<TagResult>();

                 db.LoadStoredProc("dbo.TagSearch")
                    .WithSqlParam("@SearchTerm", q)
                    .WithSqlParam("@Page", page)
                    .ExecuteStoredProc((handler) => {
                    tagResult =  handler.ReadToList<TagResult>().ToList();
                });

                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = tagResult;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo SearchTagsByTxt - {ex}");
                apiResponseModel.Code = (int)HttpStatusCode.BadRequest;
            }
            return apiResponseModel;
        }
    }
}
