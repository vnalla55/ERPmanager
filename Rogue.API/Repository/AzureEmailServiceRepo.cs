using Azure.Identity;
using ImageMagick;
using iTextSharp.text.pdf;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Rogue.API.Data;
using Rogue.Common.Models;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Tesseract;
using SkiaSharp;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Hangfire;
using EllipticCurve.Utils;
using Rogue.API.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace Rogue.API.Repository
{
    public interface IAzureEmailServiceRepo
    {
        void ReadMailAndAddProcessBill();
        void UpdateInvoiceWithCustomerSign();
    }
    public class AzureEmailServiceRepo : IAzureEmailServiceRepo
    {
        private readonly ILogger<AzureEmailServiceRepo> _logger;
        public readonly IConfiguration _configuration;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public AzureEmailServiceRepo(ILogger<AzureEmailServiceRepo> logger, RogueDbContext _db, IConfiguration configuration, IWebHostEnvironment environment, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _configuration = configuration;
            _hostEnvironment = environment;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public void ReadMailAndAddProcessBill()
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                RecurringJob.RemoveIfExists("SoloManagerAzureEmailSync");
                var azureSetting = GetAzureEmailSettings();
                if (azureSetting != null)
                {
                    var basePath = _configuration.GetSection("WebResourceFullPath").Value;
                    var clientSecretCredential = new ClientSecretCredential(azureSetting.TenantId, azureSetting.ClientId, azureSetting.ClientSecret);

                    var graphClient = new GraphServiceClient(clientSecretCredential);

                    DateTime maxReceivedDateTime = db.ProcessBill
                            .OrderByDescending(e => e.InboxReceivedDate)
                            .Select(e => e.InboxReceivedDate)
                            .FirstOrDefault() ?? DateTime.MinValue;

                    string filterDateTime = maxReceivedDateTime.AddSeconds(1).ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

                    var messages = graphClient.Users[azureSetting.AccountsPayablesEmail].Messages
                        .GetAsync(requestConfig =>
                        {
                            requestConfig.QueryParameters.Top = 10;
                            requestConfig.QueryParameters.Filter = $"receivedDateTime ge {filterDateTime}";
                            requestConfig.QueryParameters.Orderby = new[] { "receivedDateTime asc" };
                        }).Result;

                    var userId = (from a in db.Users
                                  join ur in db.UserRoleMapping on a.ID equals ur.UserId
                                  join r in db.Role on ur.RoleId equals r.RoleId
                                  where a.Status != (int)StatusEnum.Deleted && r.RoleName.Contains("Super Admin")
                                  select a.ID).FirstOrDefault();

                    foreach (var message in messages.Value)
                    {
                        try
                        {
                            var attachments = graphClient.Users[azureSetting.AccountsPayablesEmail]
                              .Messages[message.Id]
                              .Attachments
                              .GetAsync().Result;
                            if (!db.ProcessBill.Any(p => p.AzureEmailMessageId == message.Id))
                            {
                                if (attachments != null)
                                {
                                    foreach (var attachment in attachments.Value)
                                    {
                                        if (attachment is FileAttachment fileAttachment)
                                        {
                                            var attachmentContent = fileAttachment.ContentBytes;
                                            string FileSaveName = string.Empty;
                                            var imageName = Guid.NewGuid();
                                            byte[] fileBytes = attachmentContent;
                                            string base64 = Convert.ToBase64String(fileBytes);
                                            string extenstion = "pdf";
                                            var fileName = Guid.NewGuid();
                                            var folderPath = System.IO.Path.Combine(basePath, string.Format("{0}", "Resources"));
                                            var ImagePath = System.IO.Path.Combine(basePath, string.Format("{0}", "BillImages"));
                                            if (!System.IO.Directory.Exists(folderPath))
                                                System.IO.Directory.CreateDirectory(folderPath);
                                            if (!System.IO.Directory.Exists(ImagePath))
                                                System.IO.Directory.CreateDirectory(ImagePath);
                                            System.IO.File.WriteAllBytes(Path.Combine(folderPath, string.Format("{0}.{1}", fileName, extenstion)), Convert.FromBase64String(base64));
                                            FileSaveName = fileName + "." + extenstion;
                                            var magickReadSettings = new MagickReadSettings
                                            {
                                                Density = new Density(300, 300),
                                                AntiAlias = true,
                                                FontFamily = "Arial",
                                                ColorType = ColorType.TrueColor,
                                                BackgroundColor = new MagickColor(255, 255, 255, 255),
                                                UseMonochrome = true
                                            };
                                            var languageFilePath = Path.Combine(basePath, "tessdata");
                                            var pdfText = string.Empty;
                                            var pdfTextVendor = string.Empty;

                                            using (MagickImageCollection images = new MagickImageCollection())
                                            {
                                                images.Read(Path.Combine(folderPath, string.Format("{0}.{1}", fileName, extenstion)), magickReadSettings);
                                                int pageNumber = 1; // Start from page 1

                                                foreach (MagickImage image in images)
                                                {
                                                    string crntImagePath = Path.Combine(ImagePath, $"{imageName}_Page{pageNumber}.jpg");

                                                    image.Quality = 100;
                                                    image.ColorSpace = ColorSpace.Gray;
                                                    image.Threshold(new Percentage(60));
                                                    image.Despeckle();
                                                    image.ReduceNoise();
                                                    image.Sharpen();
                                                    image.Density = new Density(300);
                                                    image.ColorType = ColorType.TrueColor;
                                                    image.BackgroundColor = new MagickColor(255, 255, 255, 255);
                                                    image.Write(crntImagePath, MagickFormat.Jpg); // Save the image to the path

                                                    using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                                                    {
                                                        engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                                                        using (var inputStream = System.IO.File.OpenRead(crntImagePath))
                                                        {
                                                            using (var skImage = SKBitmap.Decode(inputStream)) // Decode the image with SkiaSharp
                                                            {
                                                                using (var ms = new MemoryStream())
                                                                {
                                                                    skImage.Encode(SKEncodedImageFormat.Jpeg, 100).SaveTo(ms);
                                                                    ms.Seek(0, SeekOrigin.Begin);

                                                                    using (var pix = Pix.LoadFromMemory(ms.ToArray()))
                                                                    {
                                                                        using (var page = engine.Process(pix))
                                                                        {
                                                                            pdfTextVendor += page.GetText(); // Accumulate the text from each page
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }

                                                    pageNumber++; // Increment page number for the next image
                                                }

                                                images.Dispose();
                                            }


                                            using (PdfReader reader = new PdfReader(Path.Combine(folderPath, string.Format("{0}.{1}", fileName, extenstion))))
                                            {
                                                for (int page = 1; page <= reader.NumberOfPages; page++)
                                                {
                                                    iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
                                                    pdfText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                                                }
                                            }

                                            string headerText = string.Empty;
                                            string headerTextVendor = string.Empty;
                                            DateTime? dueDate = null;
                                            DateTime? Date = null;
                                            string VendorName = string.Empty;
                                            string Amount = string.Empty;
                                            string invoiceNo = string.Empty;
                                            string PoNo = string.Empty;
                                            headerText = pdfText.Substring(0, pdfText.Length);
                                            headerText = headerText.Trim();
                                            var headerTextline = headerText.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();

                                            if (pdfTextVendor.Contains("Page 1 of 1"))
                                                pdfTextVendor = pdfTextVendor.Replace("Page 1 of 1", "");
                                            headerTextVendor = pdfTextVendor.Substring(0, pdfTextVendor.Length);
                                            var headerTextlineForVendor = headerTextVendor.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                            headerTextlineForVendor.RemoveAll(string.IsNullOrWhiteSpace);

                                            if (headerTextlineForVendor != null && headerTextlineForVendor.Count > 0)
                                            {
                                                VendorName = Regex.Replace(headerTextlineForVendor[0], "[^a-zA-Z0-9 ,.]+", "");
                                            }
                                            dueDate = GetDueDateFromBill(headerText);
                                            if (dueDate == null)
                                            {
                                                if (dueDate == null)
                                                {
                                                    dueDate = GetNextLineDueDateFromBill(headerText);
                                                }
                                                else if (dueDate == null)
                                                {
                                                    dueDate = GetDueDateFromBill(headerTextVendor);
                                                }
                                            }
                                            Date = GetInvoiceDateFromBill(headerText);
                                            if (Date == null)
                                            {
                                                if (Date == null)
                                                    Date = GetNextLineInvoiceDateFromBill(headerText);
                                                else if (Date == null)
                                                    Date = GetInvoiceDateFromBill(headerTextVendor);
                                            }
                                            invoiceNo = GetInvoiceNo(headerText);
                                            if (invoiceNo == null)
                                            {
                                                invoiceNo = GetInvoiceNo(headerTextVendor);
                                            }
                                            for (int i = 0; i < headerTextlineForVendor.Count; i++)
                                            {
                                                if (headerTextlineForVendor[i].ToLower().Contains("total due"))
                                                {
                                                    var data = headerTextlineForVendor[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                                    if (data.Count > 2)
                                                    {
                                                        Amount = data[data.Count - 1];
                                                    }
                                                    else
                                                    {
                                                        Amount = headerTextlineForVendor[i + 1];
                                                    }
                                                    if (Amount.Contains("$"))
                                                    {
                                                        Amount = Amount.Replace("$", "");
                                                    }
                                                }
                                                else if (headerTextlineForVendor[i].ToLower().Contains("balance due"))
                                                {
                                                    var data = headerTextlineForVendor[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                                    if (data.Count > 2)
                                                    {
                                                        Amount = data[data.Count - 1];
                                                    }
                                                    else
                                                    {
                                                        Amount = headerTextlineForVendor[i + 1];
                                                    }
                                                    if (Amount.Contains("$"))
                                                    {
                                                        Amount = Amount.Replace("$", "");
                                                    }
                                                }
                                                else if (headerTextlineForVendor[i].ToLower().Contains("total"))
                                                {
                                                    string[] Word = headerTextlineForVendor[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    var amt = GetNextElement(Word, "total");
                                                    if (amt.Contains("$"))
                                                        Amount = amt.Replace("$", "");
                                                    else
                                                        Amount = amt;
                                                }
                                                else if (headerTextlineForVendor[i].ToLower().Contains("amount due"))
                                                {
                                                    string[] Word = headerTextlineForVendor[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    var amt = GetNextElement(Word, "due");
                                                    if (string.IsNullOrWhiteSpace(amt))
                                                        amt = GetNextElement(Word, "due:");
                                                    if (amt.Contains("$"))
                                                        Amount = amt.Replace("$", "");
                                                    else
                                                        Amount = amt;
                                                }
                                                else if (headerTextlineForVendor[i].ToLower().Contains("due amount"))
                                                {
                                                    string[] Word = headerTextlineForVendor[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    var amt = GetNextElement(Word, "amount");
                                                    if (amt.Contains("$"))
                                                        Amount = amt.Replace("$", "");
                                                    else
                                                        Amount = amt;
                                                }
                                                else if (headerTextlineForVendor[i].ToLower().Contains("po location") || headerTextlineForVendor[i].ToLower().Contains("p/o number"))
                                                {
                                                    string[] Word = headerTextlineForVendor[i + 1].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    if (string.IsNullOrEmpty(PoNo))
                                                        PoNo = Word[0];
                                                }
                                                else if (headerTextlineForVendor[i].ToLower().Contains("p.o. number:"))
                                                {
                                                    string[] Word = headerTextlineForVendor[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    if (string.IsNullOrEmpty(PoNo))
                                                        PoNo = GetNextElement(Word, "Number:");
                                                }
                                            }
                                            decimal totalAmount = 0;
                                            try
                                            {
                                                totalAmount = decimal.Parse(Amount);
                                            }
                                            catch
                                            {
                                                totalAmount = 0;
                                            }

                                            var lastBillNo = (from bill in db.ProcessBill
                                                              orderby bill.BillNo descending
                                                              select bill.BillNo).FirstOrDefault();

                                            lastBillNo = lastBillNo == 0 ? 1 : lastBillNo + 1;
                                            ProcessBill processBillViewModel = new ProcessBill();
                                            processBillViewModel.ProcessBillId = Guid.NewGuid();
                                            processBillViewModel.VendorName = VendorName;
                                            processBillViewModel.BillNo = lastBillNo;
                                            processBillViewModel.InvoiceNo = invoiceNo;
                                            processBillViewModel.InvoiceDate = Date;
                                            processBillViewModel.DueDate = dueDate;
                                            processBillViewModel.PoNo = PoNo;
                                            processBillViewModel.Total = totalAmount;
                                            processBillViewModel.ImageName = Convert.ToString(fileName);
                                            processBillViewModel.OriginalFileName = attachment.Name;
                                            processBillViewModel.Status = (int)StatusEnum.Active;
                                            processBillViewModel.CreatedDate = DateTime.Now;
                                            processBillViewModel.InboxReceivedDate = message.ReceivedDateTime?.UtcDateTime;
                                            processBillViewModel.CreatedBy = userId;
                                            processBillViewModel.AzureEmailMessageId = message.Id;
                                            db.ProcessBill.Add(processBillViewModel);
                                            db.SaveChanges();
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"AzureEmailServiceRepo ReadMailAndAddProcessBill - {ex}");
                            continue;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"AzureEmailServiceRepo ReadMailAndAddProcessBill - {ex}");
            }
            finally
            {
                var cronExpression = db.Setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureEmailSyncCronExpression")?.Value;
                RecurringJob.AddOrUpdate<SchedulingHelper>("SoloManagerAzureEmailSync", i => i.SoloManagerAzureEmailSync(), !string.IsNullOrWhiteSpace(cronExpression) ? cronExpression : "* * * * *");
            }
        }

        public void UpdateInvoiceWithCustomerSign()
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                RecurringJob.RemoveIfExists("SoloManagerAzureCustomerInvoiceSync");
                var azureSetting = GetAzureEmailSettings();
                if (azureSetting != null)
                {
                    var clientSecretCredential = new ClientSecretCredential(azureSetting.TenantId, azureSetting.ClientId, azureSetting.ClientSecret);

                    var graphClient = new GraphServiceClient(clientSecretCredential);

                    DateTime maxReceivedDateTime = db.JobTicketInvoice
                            .OrderByDescending(e => e.CustomerSignedDate)
                            .Select(e => e.CustomerSignedDate)
                            .FirstOrDefault() ?? DateTime.MinValue;

                    string filterDateTime = maxReceivedDateTime.AddSeconds(1).ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

                    var messages = graphClient.Users[azureSetting.AccountsReceivablesEmail].Messages
                        .GetAsync(requestConfig =>
                        {
                            requestConfig.QueryParameters.Top = 10;
                            requestConfig.QueryParameters.Filter = $"receivedDateTime ge {filterDateTime}";
                            requestConfig.QueryParameters.Orderby = new[] { "receivedDateTime asc" };
                        }).Result;

                    foreach (var message in messages.Value)
                    {
                        try
                        {
                            var attachments = graphClient.Users[azureSetting.AccountsReceivablesEmail]
                             .Messages[message.Id]
                             .Attachments
                             .GetAsync().Result;

                            if (!db.JobTicketInvoice.Any(p => p.AzureEmailMessageId == message.Id))
                            {
                                if (attachments != null)
                                {
                                    foreach (var attachment in attachments.Value)
                                    {
                                        if (attachment is FileAttachment fileAttachment)
                                        {
                                            if (message.Subject != null)
                                            {
                                                string[] parts = message.Subject.Split('#');
                                                string invoceNo = parts[1];
                                                var attachmentContent = fileAttachment.ContentBytes;
                                                byte[] fileBytes = attachmentContent;
                                                string base64 = Convert.ToBase64String(fileBytes);
                                                if (invoceNo != null)
                                                {
                                                    var jobTicketInvoce = db.JobTicketInvoice.FirstOrDefault(p => p.DocNumber == invoceNo.Trim() || p.InvoiceNo == invoceNo.Trim());
                                                    if (jobTicketInvoce != null)
                                                    {
                                                        SaveDoc doc = new SaveDoc();
                                                        var attachemtName = attachment.Name;
                                                        if (invoceNo.Trim() == jobTicketInvoce.InvoiceNo || invoceNo.Trim() == jobTicketInvoce.DocNumber)
                                                        {
                                                            var fileName = Path.GetFileNameWithoutExtension(jobTicketInvoce.PrintFileName);
                                                            doc.SaveImage(base64, ImageTypeEnum.FTInvoicePDF, fileName, _hostEnvironment, ImageSendType.Base64);
                                                        }
                                                        else
                                                        {
                                                            var jtInvoiceDocument = db.JobTicketInvoiceDocuments.Where(p => p.InvoiceId == jobTicketInvoce.Id).ToList();
                                                            foreach (var item in jtInvoiceDocument)
                                                            {
                                                                if (item.OriginalFileName == attachemtName)
                                                                {
                                                                    var fileName = Path.GetFileNameWithoutExtension(item.FileName);
                                                                    doc.SaveImage(base64, ImageTypeEnum.JobTicketInvoiceDocument, fileName, _hostEnvironment, ImageSendType.Base64);
                                                                    item.IsCustomerSigned = true;
                                                                    db.Entry(item).State = EntityState.Modified;
                                                                }
                                                            }
                                                        }
                                                        jobTicketInvoce.IsCustomerSigned = true;
                                                        jobTicketInvoce.CustomerSignedDate = message.ReceivedDateTime?.UtcDateTime;
                                                        jobTicketInvoce.AzureEmailMessageId = message.Id;
                                                        db.Entry(jobTicketInvoce).State = EntityState.Modified;
                                                        db.SaveChanges();
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"AzureEmailServiceRepo UpdateInvoiceWithCustomerSign - {ex}");
                            continue;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AzureEmailServiceRepo UpdateInvoiceWithCustomerSign - {ex}");
            }
            finally
            {
                var cronExpression = db.Setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureEmailSyncCronExpression")?.Value;
                RecurringJob.AddOrUpdate<SchedulingHelper>("SoloManagerAzureCustomerInvoiceSync", i => i.SoloManagerAzureCustomerInvoiceSync(), !string.IsNullOrWhiteSpace(cronExpression) ? cronExpression : "* * * * *");
            }
        }

        private AzureEmailSetting GetAzureEmailSettings()
        {
            using var db = _tenantDbContextFactory.Create();
            AzureEmailSetting azureEmailSetting = new AzureEmailSetting();
            var setting = db.Setting.ToList();

            azureEmailSetting.TenantId = setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureTenantId")?.Value;
            azureEmailSetting.ClientId = setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureClientId")?.Value;
            azureEmailSetting.ClientSecret = setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureClientSecret")?.Value;
            azureEmailSetting.AccountsReceivablesEmail = setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureAccountsReceivablesEmail")?.Value;
            azureEmailSetting.AccountsPayablesEmail = setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureAccountsPayablesEmail")?.Value;
            return azureEmailSetting;
        }

        private static DateTime? GetDueDateFromBill(string headerText)
        {
            DateTime? dueDate = null;
            string pattern = @"(?i)(?:(?<=\bDue Date\s+)|(?<=\bDate Due\s+)|(?<=\bDue Date:\s+)|(?<=\bDate Due:\s+))\b\d{2}/\d{2}/\d{4}\b";

            MatchCollection match = Regex.Matches(headerText, pattern);
            if (match.Count == 0)
            {
                pattern = @"(?i)(?:(?<=\bDue Date\s+)|(?<=\bDate Due\s+)|(?<=\bDue Date:\s+)|(?<=\bDate Due:\s+))\b\d{2}-\d{2}-\d{4}\b";
                match = Regex.Matches(headerText, pattern);
            }
            if (match.Count == 0)
            {
                pattern = @"(?i)(?:(?<=\bDue Date\s+)|(?<=\bDate Due\s+)|(?<=\bDue Date:\s+)|(?<=\bDate Due:\s+))\b\d{2}.\d{2}.\d{4}\b";
                match = Regex.Matches(headerText, pattern);
            }

            if (match.Count == 0)
            {
                pattern = @"(?i)(?:(?<=\bDue Date\s+)|(?<=\bDate Due\s+)|(?<=\bDue Date:\s+)|(?<=\bDate Due:\s+))\b\d{2}/\d{2}/\d{2}\b";
                match = Regex.Matches(headerText, pattern);
            }
            if (match.Count == 0)
            {
                pattern = @"(?i)(?:(?<=\bDue Date\s+)|(?<=\bDate Due\s+)|(?<=\bDue Date:\s+)|(?<=\bDate Due:\s+))\b\d{2}-\d{2}-\d{2}\b";
                match = Regex.Matches(headerText, pattern);
            }
            if (match.Count == 0)
            {
                pattern = @"(?i)(?:(?<=\bDue Date\s+)|(?<=\bDate Due\s+)|(?<=\bDue Date:\s+)|(?<=\bDate Due:\s+))\b\d{2}.\d{2}.\d{2}\b";
                match = Regex.Matches(headerText, pattern);
            }


            foreach (Match mat in match)
            {
                if (DateTime.TryParseExact(mat.Value, "MM/dd/yyyy", null, DateTimeStyles.None, out DateTime date))
                {
                    dueDate = date;
                }
            }

            return dueDate;
        }

        private static DateTime? GetNextLineDueDateFromBill(string headerText)
        {
            DateTime? dueDate = null;

            // Updated pattern to match the specific structure: Due Date P.O. Number Sales Rep
            string pattern = @"(?<=Due Date\s+P\.O\.\s+Number\s+Sales\s+Rep\s+)(\d{2}[-/\\.\\]\d{2}[-/\\.\\](\d{2}|\d{4}))";

            // Find match
            Match match = Regex.Match(headerText, pattern);

            if (match.Success)
            {
                // Try parsing the matched date
                if (DateTime.TryParse(match.Value, out DateTime parsedDate))
                {
                    dueDate = parsedDate;
                }
            }

            return dueDate;
        }

        /// <summary>
        /// Extracts and parses the invoice date from a bill's header text.
        /// </summary>
        /// <param name="headerText">
        /// A string containing the header text from which the invoice date will be extracted.
        /// </param>
        /// <returns>
        /// A <see cref="DateTime?"/> representing the invoice date extracted from the header text.
        /// If no valid invoice date is found, returns <c>null</c>.
        /// </returns>
        /// <remarks>
        /// This method uses regular expressions to search for date patterns in the header text that match various formats:
        /// <list type="bullet">
        ///     <item><description>MM/dd/yyyy</description></item>
        ///     <item><description>MM-dd-yyyy</description></item>
        ///     <item><description>MM.dd.yyyy</description></item>
        /// </list>
        /// The method first attempts to match the date patterns with the format "MM/dd/yyyy". If no match is found, it then tries "MM-dd-yyyy", and finally "MM.dd.yyyy".
        /// Once a match is found, it attempts to parse the date using the "MM/dd/yyyy" format. If parsing is successful, the date is returned.
        /// If no valid date is found or parsing fails, the method returns <c>null</c>.
        /// </remarks>
        private static DateTime? GetInvoiceDateFromBill(string headerText)
        {
            DateTime? dueDate = null;
            string pattern = @"(?i)(?:(?<=\bDate\s+)|(?<=\bDate:\s+)|(?<=\bInvoice Date\s+)|(?<=\bInvoice Date:\s+))\b\d{2}/\d{2}/\d{4}\b";

            MatchCollection match = Regex.Matches(headerText, pattern);
            if (match.Count == 0)
            {
                pattern = @"(?i)(?:(?<=\bDate\s+)|(?<=\bDate:\s+)|(?<=\bInvoice Date\s+)|(?<=\bInvoice Date:\s+)|(?<=\bInvoice Date:\s+))\b\d{2}-\d{2}-\d{4}\b";
                match = Regex.Matches(headerText, pattern);
            }
            if (match.Count == 0)
            {
                pattern = @"(?i)(?:(?<=\bDate\s+)|(?<=\bDate:\s+)|(?<=\bInvoice Date\s+)|(?<=\bInvoice Date:\s+))\b\d{2}.\d{2}.\d{4}\b";
                match = Regex.Matches(headerText, pattern);
            }
            if (match.Count == 0)
            {
                pattern = @"(?i)(?<=Invoice Date:\s)\b\d{2}/\d{2}/\d{4}\b";
                match = Regex.Matches(headerText, pattern);
            }
            if (match.Count == 0)
            {
                pattern = @"(?i)(?:(?<=\bDate\s+)|(?<=\bDate:\s+)|(?<=\bInvoice Date\s+)|(?<=\bInvoice Date:\s+))\b\d{2}/\d{2}/\d{2}\b";
                match = Regex.Matches(headerText, pattern);
            }

            if (match.Count == 0)
            {
                pattern = @"(?i)(?:(?<=\bDate\s+)|(?<=\bDate:\s+)|(?<=\bInvoice Date\s+)|(?<=\bInvoice Date:\s+)|(?<=\bInvoice Date:\s+))\b\d{2}-\d{2}-\d{2}\b";
                match = Regex.Matches(headerText, pattern);
            }
            if (match.Count == 0)
            {
                pattern = @"(?i)(?:(?<=\bDate\s+)|(?<=\bDate:\s+)|(?<=\bInvoice Date\s+)|(?<=\bInvoice Date:\s+))\b\d{2}.\d{2}.\d{2}\b";
                match = Regex.Matches(headerText, pattern);
            }
            if (match.Count == 0)
            {
                pattern = @"(?i)(?<=Invoice Date:\s)\b\d{2}/\d{2}/\d{2}\b";
                match = Regex.Matches(headerText, pattern);
            }
            if (match.Count > 0)
            {
                if (DateTime.TryParseExact(match[0].Value, "MM/dd/yyyy", null, DateTimeStyles.None, out DateTime date))
                {
                    dueDate = date;
                }
                else if (DateTime.TryParseExact(match[0].Value, "MM/dd/yy", null, DateTimeStyles.None, out date))
                {
                    dueDate = date;
                }
            }

            return dueDate;
        }

        private static DateTime? GetNextLineInvoiceDateFromBill(string headerText)
        {
            DateTime? dueDate = null;

            // Updated pattern to match the specific structure: Due Date P.O. Number Sales Rep
            string pattern = @"Date\s*?(\d{1,2}[-/]\d{1,2}[-/]\d{4})";

            Match match = Regex.Match(headerText, pattern);

            if (match.Success)
            {
                // Try parsing the matched date
                if (DateTime.TryParse(match.Groups[1].Value, out DateTime parsedDate))
                {
                    dueDate = parsedDate;
                }
            }

            return dueDate;
        }

        /// <summary>
        /// Extracts the invoice number from the given header text.
        /// </summary>
        /// <param name="headerText">
        /// A string containing the header text from which the invoice number will be extracted.
        /// </param>
        /// <returns>
        /// A string representing the invoice number extracted from the header text.
        /// If no invoice number is found, returns an empty string.
        /// </returns>
        /// <remarks>
        /// This method uses regular expressions to search for invoice numbers in the header text. It supports various formats and keywords, such as:
        /// <list type="bullet">
        ///     <item><description>"invoice #"</description></item>
        ///     <item><description>"invoice no"</description></item>
        ///     <item><description>"invoice number"</description></item>
        ///     <item><description>"Invoice #"</description></item>
        ///     <item><description>"Invoice no"</description></item>
        /// </list>
        /// The method constructs a regular expression pattern that looks for the invoice number after these keywords. If a match is found, it is returned after trimming any whitespace.
        /// If no valid invoice number is found, the method performs a secondary search using individual formats to ensure comprehensive extraction. If no match is found in this secondary search, it returns an empty string.
        /// </remarks>
        private static string GetInvoiceNo(string headerText)
        {
            string[] invoiceFormats = {
            "invoice#",
            "invoice #:",
            "invoice #",
            "invoice:",
            "invoice-",
            "invoice no",
            "invoice no:",
            "invoice no-",
            "invoice no.",
            "invoice number",
            "invoice number.",
            "invoice number:",
            "invoice number#",
            "invoice number-",
            "invoice num",
            "invoice num.",
            "invoice num:",
            "invoice num#",
            "invoice num-",
            "Invoice",
            "Invoice #:",
             "Invoice #:",
            "Invoice #:"
            };
            string regexPattern = @"(?<=(" + string.Join("|", invoiceFormats) + @"))\s*\d+\s*";
            Regex regex = new Regex(regexPattern, RegexOptions.IgnoreCase);
            Match match = regex.Match(headerText);

            if (match.Success && !string.IsNullOrEmpty(match.Value))
            {
                return match.Value.Trim();
            }
            else
            {
                // Recursive call for each format
                foreach (string format in invoiceFormats)
                {
                    string recursivePattern = @"(?<=(" + string.Join("|", format) + @"))\s*\w+";
                    Regex recursiveRegex = new Regex(recursivePattern, RegexOptions.IgnoreCase);
                    Match recursiveMatch = recursiveRegex.Match(headerText);

                    if (recursiveMatch.Success && !string.IsNullOrEmpty(recursiveMatch.Value))
                    {
                        return recursiveMatch.Value.Trim();
                    }
                }
            }
            return string.Empty;
        }

        private string GetNextElement(string[] array, string targetElement)
        {
            int index = Array.IndexOf(array, targetElement);

            if (index >= 0 && index < array.Length - 1)
            {
                return array[index + 1];
            }

            return string.Empty;
        }
    }
}
