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
                                 join afe in db.AFENumber on c.CustomerId equals afe.CustomerId
                                 join jctbm in db.AFEBranchLocationMapping on afe.AFENumberId equals jctbm.AFENumberId
                                 where afe.Status == (int)StatusEnum.Active
                                 orderby c.CustomerName ascending
                                 select new SelectListItem()
                                 {
                                     Text = c.CustomerName,
                                     Value = c.CustomerId.ToString(),
                                 }).Distinct().ToList() 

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
                PhotoLibraryViewModel photoLibraryViewModel = new PhotoLibraryViewModel();
                var itemList = (from itm in db.ItemCode
                                join ai in db.AFEJobTicketItemImageCounts on itm.ItemCodeId equals ai.ItemCodeId
                                where ai.AFENumberId == AFENumberId
                                && itm.Status == (int)StatusEnum.Active
                                select new
                                {
                                    ItemDescription = itm.ItemDescription + itm.ItemCodeName,
                                    ItemCodeName = itm.ItemCodeName,
                                    ItemCodeId = itm.ItemCodeId.ToString()
                                }).ToList();

                photoLibraryViewModel.ServiceItems = itemList.Select(itm => new SelectListItem
                {
                    Text = itm.ItemCodeName,
                    Value = itm.ItemCodeId
                }).ToList(); 
               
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
            PhotoLibraryViewModel photoLibraryViewModel = new PhotoLibraryViewModel();
            int pageSize = 20;
            int pageNumber = request.PageNumber; 

            try
            {
                SaveDoc doc = new SaveDoc(); 
                
                if(!string.IsNullOrWhiteSpace(request.AFENumberId) && Guid.Parse(request.AFENumberId) == Guid.Empty)
                {
                    request.AFENumberId = "";
                }
                if (!string.IsNullOrWhiteSpace(request.ServiceItemId) && Guid.Parse(request.ServiceItemId) == Guid.Empty)
                {
                    request.ServiceItemId = "";
                }

                var afeList = (from afe in db.AFENumber
                               join map in db.AFEBranchLocationMapping on afe.AFENumberId equals map.AFENumberId
                               where afe.Status == (int)StatusEnum.Active
                                     && afe.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                     && afe.EnableServiceItems == true
                               select new 
                               {
                                   AFENumber =afe.AFENumberOrAFEProperty,
                                   AFENumberId= afe.AFENumberId.ToString(),
                                   CustomerId = afe.CustomerId.ToString(),
                                   BranchLocationId = map.BranchLocationId
                               }).Distinct().ToList();

                var customerList= (from c in db.Customer.ToList()
                                   join afe in afeList on c.CustomerId.ToString() equals afe.CustomerId
                                   where c.Status == (int)StatusEnum.Active
                                   orderby c.CustomerName ascending
                                   select new
                                   {
                                       CustomerName = c.CustomerName,
                                       CustomerId = c.CustomerId.ToString(),
                                   })
                                   .Distinct()
                                   .ToList();

                var branchList = (from bl in db.BranchLocation.ToList()
                                  join afe in afeList on bl.BranchId equals afe.BranchLocationId
                                  where bl.Status == (int)StatusEnum.Active
                                  orderby bl.BranchLocationName ascending
                                  select new
                                  {
                                      BranchLocationName = bl.BranchLocationName,
                                      BranchLocationId = bl.BranchId.ToString(),
                                      AFENumber = afe.AFENumber,
                                      AFENumberId = afe.AFENumberId

                                  }).Distinct().ToList();

                var itemList = (from itm in db.ItemCode
                                join ai in db.AFEJobTicketItemImageCounts on itm.ItemCodeId equals ai.ItemCodeId
                                where (string.IsNullOrWhiteSpace(request.AFENumberId) || ai.AFENumberId == Guid.Parse(request.AFENumberId))
                                && itm.Status == (int)StatusEnum.Active
                                select new
                                {
                                    ItemDescription = itm.ItemDescription + itm.ItemCodeName,
                                    ItemCodeName = itm.ItemCodeName,
                                    ItemCodeId = itm.ItemCodeId.ToString()
                                }).ToList();


                photoLibraryViewModel.AFEProjectNumbers = afeList.Select(afe => new SelectListItem
                {
                    Text = afe.AFENumber,
                    Value = afe.AFENumberId
                }).Distinct().ToList();

                if (!string.IsNullOrWhiteSpace(request.AFENumberId) )
                {
                    photoLibraryViewModel.SelectedAFENumberId = Guid.Parse(request.AFENumberId);
                    photoLibraryViewModel.SelectedAFENumber = photoLibraryViewModel.AFEProjectNumbers
                        .Where(x => x.Value == request.AFENumberId.ToString().ToUpper())
                        .Select(b => b.Text).FirstOrDefault();
                }

                photoLibraryViewModel.BranchLocations = branchList.Select(b => new
                {
                    BranchName = b.BranchLocationName,
                    BranchId = b.BranchLocationId
                }).Distinct().Select(b => new SelectListItem
                {
                    Text = b.BranchName,
                    Value = b.BranchId
                }).Distinct().ToList();

                if (request.BranchLocationId != null && request.BranchLocationId > 0 )
                {
                    photoLibraryViewModel.SelectedBranchLocationId = request.BranchLocationId.Value;
                    photoLibraryViewModel.SelectedBranchLocation = photoLibraryViewModel.BranchLocations
                        .Where(x => x.Value == request.BranchLocationId.ToString())
                        .Select(b => b.Text).FirstOrDefault();
                }

                photoLibraryViewModel.Customers = customerList.Select(c => new SelectListItem
                {
                    Text = c.CustomerName,
                    Value = c.CustomerId.ToString()
                }).Distinct().ToList();

                if (request.CustomerId != null && request.CustomerId > 0)
                {
                    photoLibraryViewModel.SelectedCustomerId = request.CustomerId.Value;
                    photoLibraryViewModel.SelectedCustomer = photoLibraryViewModel.Customers
                        .Where(x => x.Value == request.CustomerId.ToString())
                        .Select(b => b.Text).FirstOrDefault();
                }

                if (!string.IsNullOrWhiteSpace(request.JobTicketId))
                {
                    photoLibraryViewModel.SelectedJobTicketNo = request.JobTicketId; 
                }

                var matchingCategoryIds = db.ItemCategory
                    .Where(cat =>
                        cat.Status == (int)StatusEnum.Active &&
                        cat.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                        cat.ItemCategoryName != null
                    )
                    .AsEnumerable()
                    .Where(cat =>
                        customerList.Any(cl =>
                            cat.ItemCategoryName.Trim().ToLower()
                               .Contains(cl.CustomerName.Trim().ToLower())
                        )
                    )
                    .Select(cat => cat.ItemCategoryId)
                    .ToList();


                


                if (!string.IsNullOrWhiteSpace(request.AFENumberId) )
                {               
                    photoLibraryViewModel.ServiceItems = itemList.Select(itm => new SelectListItem { 
                        Text = itm.ItemCodeName,
                        Value = itm.ItemCodeId
                    }).ToList();

                    if (!string.IsNullOrWhiteSpace(request.ServiceItemId) )
                    {
                        photoLibraryViewModel.SelectedServiceItemId = Guid.Parse(request.ServiceItemId);
                        photoLibraryViewModel.SelectedServiceItem = photoLibraryViewModel.ServiceItems
                            .Where(x => x.Value == request.ServiceItemId.ToString())
                            .Select(b => b.Text).FirstOrDefault();
                    }
                }

                var listOfImages1 = (from jtd in db.JobTicketDocuments
                                     join ic in db.ItemCode
                                         on jtd.ItemCodeId equals ic.ItemCodeId
                                     join jt in db.JobTicket
                                         on jtd.JobTicketId equals jt.JobTicketId
                                     join afe in db.AFENumber
                                         on jt.AFENumber equals afe.AFENumberOrAFEProperty
                                     join bl in db.BranchLocation
                                         on jt.BranchLocationId equals bl.BranchId
                                     join jtsd in db.JobTicketServiceDetail
                                         on new { jt.JobTicketId, jtd.ItemCodeId }
                                         equals new { jtsd.JobTicketId, jtsd.ItemCodeId }
                                     join cust in db.Customer
                                         on jt.CustomerId equals cust.CustomerId
                                     where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                           afe.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                           afe.Status == (int)StatusEnum.Active
                                     select new PhotoCardViewModel
                                     {
                                         ImageId = jtd.DocumentId,
                                         ImageUrl = jtd.FileName,
                                         AFENumber = afe.AFENumberOrAFEProperty,
                                         AFENumberId = afe.AFENumberId.ToString(),
                                         Customer = cust.CustomerName,
                                         CustomerId = cust.CustomerId.ToString(),
                                         BranchLocation = bl.BranchLocationName,
                                         BranchLocationId = bl.BranchId.ToString(),
                                         ServiceItem = ic.ItemCodeName, 
                                         DateTaken = jtd.CreatedDate,
                                         Tags = jtd.Tags, 
                                         JobTicketNo = jt.JobTicketNo,
                                         Comments = new List<CommentViewModel>() 
                                     })
               .AsQueryable().ToList();

                var listOfImages2 =
                     db.JobTicketDocuments.Where(jtd => jtd.DocAFEId != null).ToList()                      
                    .Select(jtd =>
                    { 
                        var itm = itemList.FirstOrDefault(i => i.ItemCodeId.ToUpper() == jtd.ItemCodeId.ToString().ToUpper()); 
                        var afe = afeList.FirstOrDefault(afe => afe.AFENumberId.ToUpper() == jtd.DocAFEId.ToString().ToUpper() && (string.IsNullOrWhiteSpace(request.AFENumberId) || afe.AFENumberId.ToString().ToUpper() == request.AFENumberId.ToString().ToUpper()));
                        var cust = customerList.FirstOrDefault(c => afe != null && c.CustomerId == afe.CustomerId.ToString() && (string.IsNullOrWhiteSpace(request.AFENumberId) || afe.AFENumberId.ToString().ToUpper() == request.AFENumberId.ToString().ToUpper())); 
                        var branch = branchList.FirstOrDefault(b => afe != null && b.AFENumberId == afe.AFENumberId.ToString() && (request.BranchLocationId == null || request.BranchLocationId == 0 || b.BranchLocationId == request.BranchLocationId.ToString()));                         

                        return new PhotoCardViewModel
                        {
                            ImageId = jtd.DocumentId,
                            ImageUrl = jtd.FileName,
                            AFENumber = afe?.AFENumber ?? jtd.DocAFENumber,
                            AFENumberId = afe?.AFENumberId.ToString() ?? jtd.DocAFEId.ToString(),
                            Customer = cust?.CustomerName ?? "",
                            CustomerId = cust?.CustomerId ?? "0",
                            BranchLocation = branch?.BranchLocationName ?? "",
                            BranchLocationId = branch?.BranchLocationId ?? "0",
                            ServiceItemId = itm?.ItemCodeId.ToString()?? "",
                            ServiceItem = itm?.ItemCodeName?? "",
                            DateTaken = jtd.CreatedDate,
                            Tags = jtd.Tags,   
                            JobTicketNo =  "", 
                            Comments = new List<CommentViewModel>() 
                        };
                    }).ToList();


                var listOfImages = listOfImages1
                            .Union(listOfImages2) 
                            .ToList(); 

                if (request.BranchLocationId.HasValue && request.BranchLocationId.Value != 0)
                    listOfImages = listOfImages.Where(x => x.BranchLocationId == request.BranchLocationId+"").ToList();

                if (request.CustomerId.HasValue && request.CustomerId.Value != 0)
                    listOfImages = listOfImages.Where(x => x.CustomerId == request.CustomerId+"").ToList();

                if (!string.IsNullOrWhiteSpace(request.AFENumberId) )
                    listOfImages = listOfImages.Where(x => x.AFENumberId.ToUpper().ToString() == request.AFENumberId.ToUpper()).ToList();

                if (!string.IsNullOrWhiteSpace(request.ServiceItemId) )
                    listOfImages = listOfImages.Where(x => x.ServiceItemId.ToString() == request.ServiceItemId).ToList(); 
                

                 if (!string.IsNullOrWhiteSpace(request.JobTicketId))
                 {
                     var jobTicketIds = (request.JobTicketId ?? string.Empty)
                               .Split(',', StringSplitOptions.RemoveEmptyEntries)
                               .Select(t => t.Trim())
                               .ToHashSet(StringComparer.OrdinalIgnoreCase); 
                 
                     listOfImages = listOfImages
                         .Where(x => jobTicketIds.Contains(x.JobTicketNo.ToString())).ToList();
                 }


                if (!string.IsNullOrWhiteSpace(request.Tag))
                {
                    var tagSet = (request.Tag ?? string.Empty)
                               .Split(',', StringSplitOptions.RemoveEmptyEntries)
                               .Select(t => t.Trim())
                               .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    var images = listOfImages.Distinct().ToList(); // execute SQL first

                    listOfImages = images
                        .Where(x => !string.IsNullOrWhiteSpace(x.Tags) &&
                                    x.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                          .Select(t => t.Trim())
                                          .Any(t => tagSet.Contains(t))).ToList();

                }


                if (request.StartDate.HasValue)
                {
                    photoLibraryViewModel.StartDate = request.StartDate.Value;
                    listOfImages = listOfImages.Where(x => x.DateTaken >= request.StartDate.Value).ToList();
                }

                if (request.EndDate.HasValue)
                {
                    photoLibraryViewModel.EndDate = request.EndDate.Value;
                    listOfImages = listOfImages.Where(x => x.DateTaken <= request.EndDate.Value.AddDays(1)).ToList();
                }

                //var imagesList = listOfImages.ToList();
                int totalRecords = listOfImages.Count();
                int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

                photoLibraryViewModel.TotalPages = totalPages;
                photoLibraryViewModel.PageNumber = pageNumber;
                photoLibraryViewModel.TotalPhotos = totalRecords;
                photoLibraryViewModel.SelectedTag = request.Tag;

                var photoComments = (from pc in db.PhotoComments
                                     join u in db.Users on pc.CreatedBy equals u.ID
                                     where listOfImages.Select(i => i.ImageId).Contains(pc.DocumentId)
                                     select new CommentViewModel
                                     {
                                         DocumentId = pc.DocumentId,
                                         Comment = pc.Comment,
                                         CommentHtml = pc.CommentHtml,
                                         CreatedBy = u.FirstName + " " + u.LastName,
                                         CreatedDate = pc.CreatedDate
                                     }).ToList();


                var photoResult = listOfImages.Select(img => new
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
                    img.Tags, 
                    img.JobTicketNo,
                    Comments = (photoComments ?? new List<CommentViewModel>())
                 .Where(c => c.DocumentId == img.ImageId)
                 .ToList()
                }).OrderByDescending(order => order.DateTaken).Skip((pageNumber - 1) * pageSize)
               .Take(pageSize)
               .ToList();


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
                    Comments = p.Comments
                })
                .Distinct().OrderByDescending(x => x.ImageId)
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