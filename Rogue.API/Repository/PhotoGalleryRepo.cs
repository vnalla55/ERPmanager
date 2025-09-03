using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Rogue.API.Data;
using Rogue.API.IRepository;
using Rogue.Common.Models;
using System.Net;
using System;
using System.Threading.Tasks;
using System.Linq;
using Rogue.Common.Enums;
using Rogue.Common.DBModels;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.IO;
using Rogue.API.Helpers;
using Microsoft.Extensions.Hosting;
using SkiaSharp;
namespace Rogue.API.Repository
{
    public class PhotoGalleryRepo : IPhotoGalleryRepo
    {

        private readonly ILogger<PhotoGalleryRepo> _logger;
        public RogueDbContext db;
        private readonly AppSettingsModel _options;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private IHostEnvironment _hostingEnvironment;
        private readonly IClaimsHelper _claimsHelper;

        public PhotoGalleryRepo(ILogger<PhotoGalleryRepo> logger, RogueDbContext _db, IOptions<AppSettingsModel> options, IWebHostEnvironment env, IConfiguration configuration, IHostEnvironment hostingEnvironment, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            db = _db;
            _options = options.Value;
            _env = env;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _claimsHelper = claimsHelper;
        }

        public async Task<ApiResponseModel> GetImageToEditItemAsync(long imgId)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();

                string domainURL = _options.BaseAPIURL;
                var img = (from jtd in db.JobTicketDocuments
                           join itm in db.ItemCode on jtd.ItemCodeId equals itm.ItemCodeId
                           where jtd.DocumentId == imgId
                           select new PhotoGalleryItemModel
                           {
                               AfeNumber = jtd.DocAFENumber,
                               AfeNumberId = jtd.DocAFEId.ToString(),
                               ImageName = domainURL + doc.GetImageURL(jtd.FileName, ImageTypeEnum.JobTicketDocuments),
                               ItemCodeId = itm.ItemCodeId.ToString(),
                               ItemCodeName = itm.ItemCodeName,
                               ItemDescription = itm.ItemDescription
                           }).FirstOrDefault();

                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = img;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryRepo GetImageToEditItemAsync - {ex}");
                apiResponseModel.Code = (int)HttpStatusCode.BadRequest;
                apiResponseModel.Message = ex.Message;
            }
            return apiResponseModel;
        }

        public async Task<ApiResponseModel> SearchAFEAsync(string afe)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try
            {
                var afeNumber = (from a in db.AFENumber
                                 join ai in db.AFEJobTicketItemImageCounts on a.AFENumberId equals ai.AFENumberId
                                 where a.AFENumberOrAFEProperty.StartsWith(afe)
                                 && a.EnableServiceItems == true
                                 && a.Status == (int)StatusEnum.Active
                                               && a.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                 select new
                                 {
                                     Text = a.AFENumberOrAFEProperty,
                                     Value = a.AFENumberId.ToString()

                                 }).Distinct().Take(10).ToList();

                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = afeNumber;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryRepo SearchAFE - {ex}");
                apiResponseModel.Code = (int)HttpStatusCode.BadRequest;
                apiResponseModel.Message = ex.Message;
            }
            return apiResponseModel;
        }

        public async Task<ApiResponseModel> SearchServiceItemAsync(string serviceItem, string afeID)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try
            {
                var itemList = (from itm in db.ItemCode
                                join ai in db.AFEJobTicketItemImageCounts on itm.ItemCodeId equals ai.ItemCodeId
                                where (itm.ItemDescription.Contains(serviceItem) || itm.ItemCodeName.Contains(serviceItem))
                                && ai.AFENumberId == Guid.Parse(afeID)
                                && itm.Status == (int)StatusEnum.Active
                                select new
                                {
                                    ItemDescription = itm.ItemDescription + itm.ItemCodeName,
                                    ItemCodeName = itm.ItemCodeName,
                                    ItemCodeId = itm.ItemCodeId.ToString()

                                }).Distinct().Take(10).ToList();

                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = itemList;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryRepo SearchServiceItemAsync - {ex}");
                apiResponseModel.Code = (int)HttpStatusCode.BadRequest;
                apiResponseModel.Message = ex.Message;
            }
            return apiResponseModel;
        }

        public async Task<ApiResponseModel> save(List<IFormFile> files, string documentModel)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            SaveDoc doc = new SaveDoc();
            try
            {
                List<JobTicketDocumentsRequestModel> JobTicketDocuments = JsonConvert.DeserializeObject<List<JobTicketDocumentsRequestModel>>(documentModel);


                foreach (var file in files)
                {

                    var jobTicketRespDocument = JobTicketDocuments.FirstOrDefault(f => f.FileName == file.FileName);

                    if (jobTicketRespDocument != null)
                    {
                        string savedImageName = await embedTimeStampAsync(file, jobTicketRespDocument);
                        var document = new JobTicketDocuments
                        {
                            JobTicketId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
                            FileName = savedImageName,
                            DisplayName = jobTicketRespDocument.DisplayName,
                            Latitude = jobTicketRespDocument.Latitude,
                            Longitude = jobTicketRespDocument.Longitude,
                            CreatedDate = DateTime.UtcNow,
                            CreatedBy = jobTicketRespDocument.CreatedBy,
                            PurchaseOrderId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
                            ItemCodeId = Guid.Parse(jobTicketRespDocument.ItemCodeId),
                            RowId = 0,
                            IsTimestamp = jobTicketRespDocument.IsTimestamp,
                            Country = jobTicketRespDocument.Country,
                            Street = jobTicketRespDocument.Street,
                            CityStateZip = jobTicketRespDocument.CityStateZip,
                            FormattedDate = jobTicketRespDocument.FormattedDate,
                            DocAFEId = Guid.Parse(jobTicketRespDocument.DocAFEId),
                            DocAFENumber = jobTicketRespDocument.DocAFENumber
                        };

                        db.JobTicketDocuments.Add(document);
                    }
                }

                await db.SaveChangesAsync();

                apiResponseModel.Code = (int)HttpStatusCode.OK;
                apiResponseModel.Data = "";
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryRepo save - {ex}");
                apiResponseModel.Code = (int)HttpStatusCode.BadRequest;
                apiResponseModel.Message = ex.Message;
            }
            return apiResponseModel;
        }


        private async Task<string> embedTimeStampAsync(IFormFile photo, JobTicketDocumentsRequestModel jobTicketDocuments)
        {
            SaveDoc doc = new SaveDoc();
            string savedImageName = "";

            if (jobTicketDocuments != null && jobTicketDocuments.IsTimestamp.ToUpper().Contains("Y"))
            {
                using (var stream = new MemoryStream())
                {
                    await photo.CopyToAsync(stream);
                    stream.Position = 0;

                    // Decode image into SkiaSharp bitmap
                    using (var skBitmap = SKBitmap.Decode(stream))
                    using (var canvas = new SKCanvas(skBitmap))
                    {
                        var parts = new List<string>
                    {
                        jobTicketDocuments.FormattedDate,
                        $"{jobTicketDocuments.Latitude},{jobTicketDocuments.Longitude}",
                        jobTicketDocuments.Street,
                        jobTicketDocuments.CityStateZip,
                        jobTicketDocuments.Country

                    };
                        // string gpsText = $"{jobTicketDocuments.FormattedDate}\n {jobTicketDocuments.Latitude},{jobTicketDocuments.Longitude}\n{jobTicketDocuments.Street}\n{jobTicketDocuments.CityStateZip}\n{jobTicketDocuments.Country}";
                        // Remove null/empty/whitespace entries
                        parts = parts.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

                        // Join with new line only for non-empty values
                        string gpsText = string.Join("\n", parts);

                        string[] lines = gpsText.Split('\n');

                        // Define paint for main text
                        using var paint = new SKPaint
                        {
                            Typeface = SKTypeface.FromFamilyName("Arial"),
                            TextSize = 142,   // adjust as needed (128 was very large)
                            IsAntialias = true,
                            Color = SKColors.White,
                            Style = SKPaintStyle.Fill
                        };

                        using var shadowPaint = paint.Clone();
                        shadowPaint.Color = SKColors.Black;

                        // Line height
                        float lineHeight = paint.TextSize + 10; // 10px padding between lines

                        // Start position (top-right corner with padding)
                        float padding = 128;
                        float y = padding + paint.TextSize;

                        foreach (var line in lines)
                        {
                            // Measure line width for right alignment
                            float textWidth = paint.MeasureText(line);
                            float x = skBitmap.Width - textWidth - padding;

                            // Draw shadow (slightly offset for readability)
                            canvas.DrawText(line, x + 2, y + 2, shadowPaint);

                            // Draw actual text
                            canvas.DrawText(line, x, y, paint);

                            // Move Y down for next line
                            y += lineHeight;
                        }

                        // Encode final image to memory stream
                        using (var ms = new MemoryStream())
                        using (var skImage = SKImage.FromBitmap(skBitmap))
                        using (var data = skImage.Encode(SKEncodedImageFormat.Jpeg, 100)) // quality 90
                        {
                            data.SaveTo(ms);
                            byte[] fileBytes = ms.ToArray();
                            string base64 = Convert.ToBase64String(fileBytes);
                            jobTicketDocuments.ImageBase64 = base64;
                        }
                    }
                }
            }
            else
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    photo.CopyTo(ms);
                    byte[] fileBytes = ms.ToArray();
                    string base64 = Convert.ToBase64String(fileBytes);
                    jobTicketDocuments.ImageBase64 = base64;
                }
            }

            // Save final image using your custom SaveDoc
            string name = Guid.NewGuid().ToString();
             
            savedImageName = doc.SaveImage(jobTicketDocuments.ImageBase64,
                                           ImageTypeEnum.JobTicketDocuments,
                                           name,
                                           _hostingEnvironment,
                                           ImageSendType.Base64);
            return savedImageName;
        }


        /*
                private async Task<string> embedTimeStampAsync(IFormFile photo, JobTicketDocumentsRequestModel jobTicketDocuments)
                {
                    SaveDoc doc = new SaveDoc();
                    string savedImageName = "";

                    using (var stream = new MemoryStream())
                    {
                        await photo.CopyToAsync(stream);
                        stream.Position = 0; // reset to beginning

                        using (var img = Image.FromStream(stream))
                        using (var g = Graphics.FromImage(img))
                        using (var font = new Font("Arial", 28, FontStyle.Bold))
                        using (var brush = new SolidBrush(Color.Yellow))
                        using (var outlineBrush = new SolidBrush(Color.Black))
                        {
                            // Text to display
                            string gpsText = $"Lat: {jobTicketDocuments.Latitude}, Long: {jobTicketDocuments.Longitude}";

                            // Measure text size
                            SizeF textSize = g.MeasureString(gpsText, font);

                            // Position: top-right (20px padding)
                            float x = img.Width - textSize.Width - 20;
                            float y = 20;

                            // Draw outline for better visibility
                            g.DrawString(gpsText, font, outlineBrush, x + 2, y + 2);
                            g.DrawString(gpsText, font, brush, x, y);

                            // Save modified image to memory stream
                            using (var ms = new MemoryStream())
                            {
                                img.Save(ms, img.RawFormat); // save with original format (JPEG, PNG, etc.)
                                byte[] fileBytes = ms.ToArray();
                                string base64 = Convert.ToBase64String(fileBytes);
                                jobTicketDocuments.ImageBase64 = base64;
                            }
                        }
                    }

                    // Save final image using your custom SaveDoc
                    string name = Guid.NewGuid().ToString();
                    savedImageName = doc.SaveImage(jobTicketDocuments.ImageBase64,
                                                   ImageTypeEnum.JobTicketDocuments,
                                                   name,
                                                   _hostingEnvironment,
                                                   ImageSendType.Base64);

                    return savedImageName;
                }
        */




        public async Task<ApiResponseModel> updateItemAsync(PhotoGalleryItemUpdateModel photoGalleryItem)
        {
            ApiResponseModel apiResponseModel = new ApiResponseModel();
            try
            {
                JobTicketDocuments jobTicketDocument = db.JobTicketDocuments.FirstOrDefault(x => x.DocumentId == photoGalleryItem.DocumentId);
                jobTicketDocument.ItemCodeId = Guid.Parse(photoGalleryItem.ItemCodeId);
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
    }
}
