using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Hangfire.Common; 
using Intuit.Ipp.Data;
using Intuit.Ipp.QueryFilter;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph.Models;
using Microsoft.Graph.Models.Security;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X509;
using PdfSharp.Snippets.Drawing;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static PdfSharp.Capabilities.Features;

namespace Rogue.API.Repository
{
    public class PhotoLibraryRepo : IPhotoLibraryRepo
    {

        private readonly ILogger<PhotoLibraryRepo> _logger;
        public RogueDbContext db;
        private readonly AppSettingsModel _options;
        private readonly IWebHostEnvironment _env; 
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        public PhotoLibraryRepo(ILogger<PhotoLibraryRepo> logger, RogueDbContext _db, IOptions<AppSettingsModel> options, IWebHostEnvironment env,IConfiguration configuration )
        {
            _logger = logger;
            db = _db;
            _options = options.Value;
            _env = env;
            _configuration = configuration;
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

            int pageSize = 50;
            int pageNumber = request.PageNumber; 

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
                                        on new { jt.JobTicketId,  jtd.ItemCodeId}
                                        equals new { jtsd.JobTicketId, jtsd.ItemCodeId }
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
                                        Tags = jtd.Tags,
                                        JobTicketId = jt.JobTicketId,
                                        JobTicketNo = jt.JobTicketNo,
                                        Comments = new List<CommentViewModel>()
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

                if (!string.IsNullOrWhiteSpace(request.JobTicketId))
                { 
                    var jobTicketIds = (request.JobTicketId ?? string.Empty)
                              .Split(',', StringSplitOptions.RemoveEmptyEntries)
                              .Select(t => t.Trim())
                              .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    var images = ListOfImages.Distinct().ToList(); // execute SQL first

                    ListOfImages = images
                        .Where(x => jobTicketIds.Contains(x.JobTicketId.ToString()))
                        .AsQueryable();
                }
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
                
                
                var imagesList = ListOfImages.ToList();
                int totalRecords = imagesList.Count();
                int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

                photoLibraryViewModel.TotalPages = totalPages;  
                photoLibraryViewModel.PageNumber  = pageNumber;  

                var photoComments = (from pc in db.PhotoComments
                                     join u in db.Users on pc.CreatedBy equals u.ID
                                     where imagesList.Select(i => i.ImageId).Contains(pc.DocumentId)
                                     select new CommentViewModel
                                     { 
                                         DocumentId = pc.DocumentId,
                                         Comment = pc.Comment,
                                         CommentHtml = pc.CommentHtml,
                                         CreatedBy = u.FirstName + " " + u.LastName,
                                         CreatedDate = pc.CreatedDate
                                     }).ToList();


                var photoResult = imagesList.Select(img => new
                {
                    img.ImageId,
                    img.ImageUrl,
                    img.AFENumber,
                    img.Customer,
                    img.BranchLocation,
                    img.ServiceItem,
                    img.DateTaken,
                    img.BranchLocationId,
                    img.CustomerId,
                    img.AFENumberId,
                    img.ServiceItemCodeId,
                    img.Tags,
                    img.JobTicketId,
                    img.JobTicketNo,
                    Comments = (photoComments ?? new List<CommentViewModel>())
                 .Where(c => c.DocumentId == img.ImageId)
                 .ToList()
                }).ToList();
                
                //.Skip((pageNumber - 1) * pageSize)
            //.Take(pageSize)
            //.ToList();

                string domainURL = _configuration.GetSection("BaseAPIURL").Value; 
                photoLibraryViewModel.Photos = photoResult.Select(p => new PhotoCardViewModel
                {
                    ImageId = p.ImageId,
                    ImageUrl = domainURL + doc.GetImageURL(p.ImageUrl, ImageTypeEnum.JobTicketDocuments),
                    AFENumber = p.AFENumber,
                    Customer = p.Customer,
                    BranchLocation = p.BranchLocation,
                    ServiceItem = p.ServiceItem,
                    DateTaken = p.DateTaken,
                    Tags = p.Tags,
                    JobTicketNo = p.JobTicketNo,
                    Comments= p.Comments
                })
                .Distinct().OrderByDescending(x=>x.ImageId)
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

        ApiResponseModel IPhotoLibraryRepo.GetTagsAndCommentsByDocumentId(long documentId)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try
            {
                JobTicketDocuments jobTicketDocument = db.JobTicketDocuments.FirstOrDefault(x => x.DocumentId == documentId);
                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = jobTicketDocument.Tags; 

                PhotoCardViewModel photoCardView = new PhotoCardViewModel()
                {
                    Tags = jobTicketDocument.Tags,
                    Comments = (from pc in db.PhotoComments
                                join u in db.Users on pc.CreatedBy equals u.ID
                                where pc.DocumentId == documentId
                                select new CommentViewModel
                                {
                                    DocumentId = pc.DocumentId,
                                    Comment = pc.Comment,
                                    CommentHtml = pc.CommentHtml,
                                    CreatedBy = u.FirstName + " " + u.LastName,
                                    CreatedDate = pc.CreatedDate
                                }).OrderBy(c => c.CreatedDate).ToList()
                };

                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = photoCardView; 
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo GetTagsAndCommentsByDocumentId - {ex}");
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
                   .ExecuteStoredProc((handler) =>
                   {
                       tagResult = handler.ReadToList<TagResult>().ToList();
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

        public async Task<ApiResponseModel> SearchJobTicketNo(string q, int page = 1)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try
            {
                int pageSize = 7;
                List<JobTicketNoSearchResult> jobTickets = new List<JobTicketNoSearchResult>();

                db.LoadStoredProc("dbo.JobTicketSearch")
                   .WithSqlParam("@JobTicket", q)
                   .WithSqlParam("@Page", page)
                   .ExecuteStoredProc((handler) =>
                   {
                       jobTickets = handler.ReadToList<JobTicketNoSearchResult>().ToList();
                   });

                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = jobTickets;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo SearchJobTicketNo - {ex}");
                apiResponseModel.Code = (int)HttpStatusCode.BadRequest;
            }
            return apiResponseModel;
        } 

       

        public string GetUserId()
        {
            var user = _httpContextAccessor?.HttpContext?.User;
            if (user == null) return "anonymous";

            // Assuming your token has a claim type "sub" or "userId"
            var userIdClaim = user.FindFirst("sub") ?? user.FindFirst("userId");
            return userIdClaim?.Value ?? "anonymous";
        }

        public async Task<ApiResponseModel> GetUserAsync(string txt)
        { 
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try {  
            var userList = (from u in db.Users
                            where u.Status == (int)StatusEnum.Active
                            && u.FirstName.StartsWith(txt)
                            orderby u.FirstName ascending
                            select new SelectListItem()
                            {
                                Text = u.FirstName + " " + u.LastName,
                                Value = u.ID.ToString(),
                            }).ToList();

                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = userList;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo GetUser - {ex}");
                apiResponseModel.Code = (int)HttpStatusCode.BadRequest;
                apiResponseModel.Message= ex.Message;
            }
            return apiResponseModel;
        }

        public async Task<ApiResponseModel> SaveCommentAsync(CommentModel commentModel)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try
            {
                PhotoComments photoComments = new PhotoComments
                {
                    CommentId = Guid.NewGuid(),
                    Comment = commentModel.Comment,
                    CommentHtml = commentModel.CommentHtml,
                    DocumentId = commentModel.DocumentId,
                    CreatedBy = Guid.Parse(commentModel.CreatedBy),
                    CreatedDate = DateTime.UtcNow
                };

                db.PhotoComments.Add(photoComments);
                db.SaveChanges();

                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = photoComments;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryRepo GetUser - {ex}");
                apiResponseModel.Code = (int)HttpStatusCode.BadRequest;
                apiResponseModel.Message = ex.Message;
            }
            return apiResponseModel;
        }
    }
} 