using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PugPdf.Core;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Rogue.API.Repository
{
    public interface IProjectInvoiceRepo
    {
        /// <summary>
        /// Get basic details for create new project invoice and drop down list data like Terms,JobTicketNo and DiscountType. 
        /// </summary>
        /// <param name="request"><see cref="AddProjectInvoiceViewModel"/>The AddProjectInvoice model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ProjectInvoiceViewModel AddProjectInvoice(AddProjectInvoiceViewModel request);

        /// <summary>
        /// Insert new  project invoice in database.
        /// </summary>
        /// <param name="request"><see cref="ProjectInvoiceViewModel"/>The ProjectInvoice model.</param>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> SaveProjectInvoice(ProjectInvoiceViewModel request, Guid currentUserId);

        /// <summary>
        /// Generate new project invoice number.
        /// </summary>
        /// <returns>Return new project invoice number as long</returns>
        long GenerateProjectInvoiceNo();

        /// <summary>
        /// Get basic details for create new project invoice based on project and project invoice type like based on bid class or based on bid item.
        /// </summary>
        /// <param name="request"><see cref="AddInvoiceDetailRequestModel"/>The AddInvoiceDetailRequest model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ProjectInvoiceDetailViewModel AddInvoiceDetail(AddInvoiceDetailRequestModel request);

        /// <summary>
        /// Get price and tax based project,bid class and no of job tickets.
        /// </summary>
        /// <param name="projectId">The Project identifier.</param>
        /// <param name="bidClassOrItemId">The Bid Class or Bid Item identifier.</param>
        /// <param name="noOfJobticketCount">The no of job ticket count.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPriceAndTax(Guid projectId, Guid bidClassOrItemId, int noOfJobticketCount);

        /// <summary>
        /// Get job ticket invoice by perticular job ticket invoice id from database.
        /// </summary>
        /// <param name="id">The Job Ticket Invoice identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetByIdCombineAndGenerateInvoice(Guid id);
    }

    public class ProjectInvoiceRepo : IProjectInvoiceRepo
    {
        private readonly ILogger<ProjectInvoiceRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IConfiguration _configuration;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public ProjectInvoiceRepo(ILogger<ProjectInvoiceRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IConfiguration configuration, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _hostEnvironment = environment;
            _configuration = configuration;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);

        }

        public ProjectInvoiceViewModel AddProjectInvoice(AddProjectInvoiceViewModel request)
        {
            try
            {
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == request.ProjectId);
                if (project == null)
                    return null;
                Customer customer = db.Customer.FirstOrDefault(p => p.CustomerId == project.CustomerId);
                if (customer == null)
                    return null;
                string termsName = db.CustomerPaymentCycle.Where(p => p.PaymentCycleId == customer.PaymentCycleId).Select(p => p.PaymentCycleName).FirstOrDefault();
                int days = 0;
                if (!string.IsNullOrEmpty(termsName))
                    days = Int32.Parse(Regex.Match(termsName, @"\d+").Value);

                ProjectInvoiceViewModel projectInvoiceViewModel = new ProjectInvoiceViewModel
                {
                    CustomerId = project.CustomerId,
                    CustomerName = customer.CustomerName,
                    CustomerEmail = customer.Email,
                    BillingAddress = customer.Address,
                    InvoiceDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(days),
                    InvoiceNo = GenerateProjectInvoiceNo().ToString(),
                    ListOfTerms = (from r in db.CustomerPaymentCycle
                                   where r.Status == (int)StatusEnum.Active
                                   && r.CustomerId == project.CustomerId
                                   orderby r.PaymentCycleName ascending
                                   select new SelectListItem()
                                   {
                                       Text = r.PaymentCycleName,
                                       Value = r.PaymentCycleId.ToString(),
                                   }).ToList(),
                    ListOfJobTicketNo = (from r in db.JobTicket
                                         where r.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                                         && request.JobTicketId.Contains(r.JobTicketId)
                                         select new SelectListItem()
                                         {
                                             Text = r.JobTicketNo,
                                             Value = r.JobTicketId.ToString(),
                                         }).ToList(),
                    ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>(),
                    //JobTicketIds = request.JobTicketId,
                    //hdnJobTicketIds = request.JobTicketId,
                    TermId = customer?.PaymentCycleId,
                    ProjectInvoiceType = project.ProjectInvoiceType.Value
                };

                if (project.ProjectInvoiceType.HasValue)
                {
                    List<ProjectInvoiceDetailViewModel> projectInvoiceDetaillist = new List<ProjectInvoiceDetailViewModel>();
                    decimal qty = 1;
                    if (project.ProjectInvoiceType.Value == (int)ProjectInvoiceTypeEnum.BasedonBidClass)
                    {
                        var JTBidClass = db.JobTicket.Where(x => request.JobTicketId.Contains(x.JobTicketId)).Select(x => x.BidClassId).ToList();

                        var bidClassIds = (from bc in JTBidClass
                                           join pbi in db.ProjectBidItemDetail on bc.Value equals pbi.BidClassId
                                           where pbi.ProjectId == request.ProjectId
                                           group new { bc, pbi.BidItemQty, pbi.TotalPrice, pbi.TotalTax } by new
                                           {
                                               bc
                                           } into grp
                                           select new
                                           {
                                               BidClassId = grp.Key.bc,
                                               //Qty = grp.Sum(p => p.BidItemQty),
                                               //Price = grp.Sum(p => p.TotalPrice),
                                               TotalTax = grp.Sum(p => p.TotalTax)
                                           }).ToList();
                        if (bidClassIds != null && bidClassIds.Count > 0)
                        {

                            foreach (var item in bidClassIds)
                            {
                                //Default First Option Case Perform
                                //var qty = db.ProjectBidItemDetail.Where(p => p.ProjectId == request.ProjectId && p.BidClassId == item.BidClassId).Sum(p => p.BidItemQty);
                                //var price = db.ProjectBidItemDetail.Where(p => p.ProjectId == request.ProjectId && p.BidClassId == item.BidClassId).Sum(p => p.TotalPrice);
                                //var tax = db.ProjectBidItemDetail.Where(p => p.ProjectId == request.ProjectId && p.BidClassId == item.BidClassId).Sum(p => p.TotalTax);
                                ProjectInvoiceDetailViewModel projectInvoiceDetail = new ProjectInvoiceDetailViewModel()
                                {
                                    BidClassId = item.BidClassId.Value,
                                    BidClassName = db.BidClassMaster.FirstOrDefault(p => p.BidClassId == item.BidClassId)?.BidClassName,
                                    Description = "",
                                    AmountEntered = 0,
                                    Qty = qty,
                                    //Price = item.Price,
                                    //Total = qty * item.Price,
                                    Total = 0,
                                    TaxAmount = item.TotalTax,
                                    ProjectInvoiceType = project.ProjectInvoiceType.Value,
                                    InvoiceTotalAmount = request.ProjectAmounts
                                };
                                projectInvoiceDetaillist.Add(projectInvoiceDetail);
                            }
                            projectInvoiceViewModel.SubTotal = projectInvoiceDetaillist.Sum(p => p.Total);
                            //projectInvoiceViewModel.Tax = projectInvoiceDetaillist.Sum(p => p.TaxAmount);
                            projectInvoiceViewModel.Tax = 0;
                            projectInvoiceViewModel.Total = projectInvoiceViewModel.SubTotal + projectInvoiceViewModel.Tax;
                            projectInvoiceViewModel.GrandTotal = projectInvoiceViewModel.Total;
                            projectInvoiceViewModel.ProjectInvoiceDetailViewModels.AddRange(projectInvoiceDetaillist);
                        }
                    }
                    else // Based On Bid Item
                    {
                        var JTBidItem = db.JobTicket.Where(x => request.JobTicketId.Contains(x.JobTicketId)).Select(x => x.BidItemId).ToList();

                        var bidItemIds = (from bc in JTBidItem
                                          join pbi in db.ProjectBidItemDetail on bc.Value equals pbi.BidItemId
                                          where pbi.ProjectId == request.ProjectId
                                          group new { bc, pbi.BidItemQty, pbi.TotalPrice, pbi.TotalTax } by new
                                          {
                                              bc
                                          } into grp
                                          select new
                                          {
                                              BidItemId = grp.Key.bc,
                                              //Qty = grp.Sum(p => p.BidItemQty), // old code new code Has 1 Qty Prices Change
                                              //Price = grp.Sum(p => p.TotalPrice),
                                              TotalTax = grp.Sum(p => p.TotalTax)
                                          }).ToList();
                        if (bidItemIds != null && bidItemIds.Count > 0)
                        {
                            foreach (var item in bidItemIds)
                            {
                                ProjectInvoiceDetailViewModel projectInvoiceDetail = new ProjectInvoiceDetailViewModel()
                                {
                                    BidItemId = item.BidItemId.Value,
                                    BidItemName = db.BidItemMaster.FirstOrDefault(p => p.BidItemId == item.BidItemId)?.BidItemName,
                                    Description = "",
                                    AmountEntered = 0,
                                    Qty = qty,
                                    //Price = item.Price,
                                    Price = 0,
                                    //Total = qty * item.Price,
                                    Total = 0,
                                    TaxAmount = item.TotalTax,
                                    ProjectInvoiceType = project.ProjectInvoiceType.Value,
                                    InvoiceTotalAmount = request.ProjectAmounts
                                };
                                projectInvoiceDetaillist.Add(projectInvoiceDetail);
                            }
                            projectInvoiceViewModel.SubTotal = projectInvoiceDetaillist.Sum(p => p.Total);
                            //projectInvoiceViewModel.Tax = projectInvoiceDetaillist.Sum(p => p.TaxAmount);
                            projectInvoiceViewModel.Tax = 0;
                            projectInvoiceViewModel.Total = projectInvoiceViewModel.SubTotal + projectInvoiceViewModel.Tax;
                            projectInvoiceViewModel.GrandTotal = projectInvoiceViewModel.Total;
                            projectInvoiceViewModel.ProjectInvoiceDetailViewModels.AddRange(projectInvoiceDetaillist);
                        }

                    }
                }

                return projectInvoiceViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectInvoiceRepo AddProjectInvoice - {ex}");
                return null;
            }
        }

        public long GenerateProjectInvoiceNo()
        {
            AutoNumberLongModel model = new AutoNumberLongModel();
            db.LoadStoredProc("dbo.SP_AutoNumber")
              .WithSqlParam("Action", "ProjectInvoiceNo")
              .ExecuteStoredProc((handler) =>
              {
                  model = handler.ReadToList<AutoNumberLongModel>().FirstOrDefault();
              });
            if (model == null)
            {
                return 1;
            }
            else
            {
                return model.AutoNo + 1;
            }
        }

        public async Task<ApiResponseModel> SaveProjectInvoice(ProjectInvoiceViewModel request, Guid currentUserId)
        {
            var PrintFileName = Guid.NewGuid();

            ApiResponseModel response = new ApiResponseModel();
            try
            {

                if (request.Id != Guid.Empty)
                {
                    request.UpdatedBy = currentUserId;
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = currentUserId;
                    request.CreatedDate = DateTime.UtcNow;
                }

                SaveDoc doc = new SaveDoc();
                ProjectInvoice projectInvoice;
                if (request.Id != Guid.Empty)//Update
                {
                    projectInvoice = db.ProjectInvoice.FirstOrDefault(p => p.Id == request.Id);

                    // Delete old invoice pdf file
                    List<string> deletedlist = new List<string>();

                    if (!string.IsNullOrEmpty(projectInvoice.PrintWithTicketFileName))
                        deletedlist.Add(projectInvoice.PrintWithTicketFileName);

                    if (deletedlist.Count() > 0)
                        doc.DeleteImages(deletedlist, ImageTypeEnum.ProjectInvoicePDF, _hostEnvironment);

                    projectInvoice.UpdatedBy = request.UpdatedBy;
                    projectInvoice.UpdatedDate = request.UpdatedDate;
                    db.Entry(projectInvoice).State = EntityState.Modified;
                }
                else //Insert
                {
                    projectInvoice = new ProjectInvoice
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate
                    };
                    db.ProjectInvoice.Add(projectInvoice);
                }

                projectInvoice.CustomerId = request.CustomerId;
                projectInvoice.TermId = request.TermId.Value;
                projectInvoice.CustomerEmail = request.CustomerEmail;
                projectInvoice.BillingAddress = request.BillingAddress;
                projectInvoice.Description = request.Description;
                projectInvoice.InvoiceDate = request.InvoiceDate;
                projectInvoice.InvoiceNo = request.InvoiceNo;
                projectInvoice.DueDate = request.DueDate;
                projectInvoice.SubTotal = request.SubTotal;
                projectInvoice.Tax = request.Tax;
                projectInvoice.Total = request.Total;
                projectInvoice.DiscountAmount = request.DiscountAmount;
                projectInvoice.DiscountType = request.DiscountType;
                projectInvoice.DiscountValue = request.DiscountValue;
                projectInvoice.GrandTotal = request.GrandTotal;
                projectInvoice.Status = (int)StatusEnum.Active;
                projectInvoice.ProjectAmount = request.ProjectInvoiceAmount;
                projectInvoice.ProjectRemainingAmount = request.ProjectAmounts;
                projectInvoice.ProjectId = request.ProjectId;

                projectInvoice.PrintWithTicketFileName = PrintFileName.ToString() + ".pdf";

                db.SaveChanges();

                // Update : ProjectInvoiceDetail Remove old data
                List<ProjectInvoiceDetail> projectInvoiceDetail = db.ProjectInvoiceDetail.Where(p => p.ProjectInvoiceId == projectInvoice.Id).ToList();
                if (projectInvoiceDetail != null && projectInvoiceDetail.Count > 0)
                {
                    db.ProjectInvoiceDetail.RemoveRange(projectInvoiceDetail);
                    db.SaveChanges();
                }
                if (request.ProjectInvoiceDetailViewModels != null && request.ProjectInvoiceDetailViewModels.Count > 0)
                {
                    List<ProjectInvoiceDetail> addprojectInvoiceDetail = request.ProjectInvoiceDetailViewModels.Select(p => new ProjectInvoiceDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectInvoiceId = projectInvoice.Id,
                        BidClassId = p.BidClassId,
                        BidItemId = p.BidItemId,
                        AmountEntered = p.AmountEntered,
                        Description = p.Description,
                        Price = 0,
                        Qty = p.Qty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        Total = p.Total,
                        AmountOrPercentage = p.AmountOrPercentage,
                        Amount = p.InvoiceTotalAmount
                    }).ToList();
                    if (addprojectInvoiceDetail != null && addprojectInvoiceDetail.Count > 0)
                    {
                        db.ProjectInvoiceDetail.AddRange(addprojectInvoiceDetail);
                    }
                    db.SaveChanges();
                }

                // Update : ProjectInvoiceJobTicketMapping Remove old data
                List<ProjectInvoiceJobTicketMapping> projectInvoiceJobTicketMapping = db.ProjectInvoiceJobTicketMapping.Where(p => p.ProjectInvoiceId == projectInvoice.Id).ToList();
                if (projectInvoiceJobTicketMapping != null && projectInvoiceJobTicketMapping.Count > 0)
                {
                    db.ProjectInvoiceJobTicketMapping.RemoveRange(projectInvoiceJobTicketMapping);
                    db.SaveChanges();
                }

                List<ProjectInvoiceJobTicketMapping> addprojectInvoiceJobTicketMapping = request.JobTicketIds.Select(p => new ProjectInvoiceJobTicketMapping
                {
                    Id = Guid.NewGuid(),
                    ProjectInvoiceId = projectInvoice.Id,
                    JobTicketId = p
                }).ToList();

                if (addprojectInvoiceJobTicketMapping != null && addprojectInvoiceJobTicketMapping.Count > 0)
                {
                    db.ProjectInvoiceJobTicketMapping.AddRange(addprojectInvoiceJobTicketMapping);
                    db.SaveChanges();
                }

                ProjectSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new ProjectSummaryInvoiceModelViewModelData();
                ftsummaryinvoicedata.CompanyDetail = (from p in db.Company
                                                      join sm in db.StateMaster on p.StateId equals sm.StateId into aa
                                                      from stm in aa.DefaultIfEmpty()
                                                      join cm in db.CountyMaster on p.CountyId equals cm.CountyId into bb
                                                      from cunty in bb.DefaultIfEmpty()
                                                      join cts in db.CityMaster on p.CityId equals cts.CityId into cc
                                                      from ctymstr in cc.DefaultIfEmpty()
                                                      select new CompanyDataViewModel
                                                      {
                                                          CompanyId = p.CompanyId,
                                                          CompanyName = p.CompanyName,
                                                          PhoneNo = p.PhoneNo,
                                                          Address = p.Address,
                                                          StateName = stm.StateName == null ? "" : stm.StateName,
                                                          CountyName = cunty.CountyName == null ? "" : cunty.CountyName,
                                                          CityName = ctymstr.CityName == null ? "" : ctymstr.CityName,
                                                          Email = p.Email,
                                                          ZipCode = p.ZipCode,
                                                          Website = p.Website,
                                                          LogoImageUrl = p.LogoImageUrl
                                                      }).FirstOrDefault();

                int? custInvFileType = db.Customer.FirstOrDefault(x => x.CustomerId == request.CustomerId).InvoiceFileTypeId;

                var ProjectINVType = db.Project.FirstOrDefault(r => r.ProjectId == request.ProjectId).ProjectInvoiceType;

                string BIDType = "ITEM";
                if (ProjectINVType != null)
                {
                    BIDType = ProjectINVType == 1 ? "BID CLASS" : "BID ITEM";
                }

                // PDF Generate File Type
                if (custInvFileType != null && custInvFileType != 0)
                {
                    string htmlFileContent = string.Empty;
                    string ISwithFThtmlFileContent = string.Empty;

                    StringBuilder FTHtml = new StringBuilder();
                    SaveDoc docs = new SaveDoc();
                    var LogoImagename = ftsummaryinvoicedata.CompanyDetail.LogoImageUrl;
                    var compurl = LogoImagename != null ? _configuration.GetSection("BaseAPIURL").Value + "" + docs.GetImageURL(LogoImagename, ImageTypeEnum.CompanyProfileLogo) : _configuration.GetSection("WebBaseUrl").Value + "" + "/images/NoImage103x52.png";
                    if (!string.IsNullOrEmpty(compurl))
                        compurl = CommonMethods.ImageUrlToBase64(compurl).Result;

                    //Field Ticket Summary
                    if (custInvFileType == (int)InvoiceFileTypeEnum.FieldTicketSummary)
                    {
                        ftsummaryinvoicedata = FieldTicketSummary(projectInvoice.Id);

                        // PDF Start with FT 

                        if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
                        {
                            string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/ProjectInvoiceSummaryWithFT.html");

                            using (System.IO.StreamReader file = new System.IO.StreamReader(ISwithFTTemplatesPath))
                                ISwithFThtmlFileContent = file.ReadToEnd();

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("dd/MM/yyyy"));
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("dd/MM/yyyy") : "");
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ITEMTYPE}", BIDType);

                            StringBuilder tblFTItem = new StringBuilder();

                            foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
                            {
                                tblFTItem.Append("<tbody>");
                                tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
                                //tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
                                tblFTItem.Append("</tr>");
                                tblFTItem.Append("</tbody>");
                            }

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DiscountAmount}", ftsummaryinvoicedata.FTSummaryInvoice.DiscountAmount.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

                            FTHtml.Append(ISwithFThtmlFileContent);

                            FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);

                            // PDF Start END FT 
                        }

                    } //Combined Item Summary
                    else if (custInvFileType == (int)InvoiceFileTypeEnum.CombinedItemSummary)
                    {
                        ftsummaryinvoicedata = CombinedItemSummary(projectInvoice.Id);

                        // PDF Start with FT 
                        if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
                        {
                            string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/ProjectInvoiceItemSummaryWithFT.html");

                            using (System.IO.StreamReader file = new System.IO.StreamReader(ISwithFTTemplatesPath))
                                ISwithFThtmlFileContent = file.ReadToEnd();

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("dd/MM/yyyy"));
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("dd/MM/yyyy") : "");
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ITEMTYPE}", BIDType);

                            StringBuilder tblFTItem = new StringBuilder();

                            foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
                            {
                                tblFTItem.Append("<tbody>");
                                tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
                                //tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
                                tblFTItem.Append("</tr>");
                                tblFTItem.Append("</tbody>");
                            }

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DiscountAmount}", ftsummaryinvoicedata.FTSummaryInvoice.DiscountAmount.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

                            FTHtml.Append(ISwithFThtmlFileContent);

                            FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);
                        }

                    } //Item Detail Summary
                    else if (custInvFileType == (int)InvoiceFileTypeEnum.ItemDetailSummary)
                    {
                        ftsummaryinvoicedata = ItemDetailSummary(projectInvoice.Id);

                        if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
                        {
                            // PDF 2 Start with FT 
                            string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/ProjectInvoiceItemDetailSummaryWithFT.html");

                            using (System.IO.StreamReader file = new System.IO.StreamReader(ISwithFTTemplatesPath))
                                ISwithFThtmlFileContent = file.ReadToEnd();

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);


                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("dd/MM/yyyy"));
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("dd/MM/yyyy") : "");
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ITEMTYPE}", BIDType);

                            StringBuilder tblFTItem = new StringBuilder();

                            foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
                            {
                                tblFTItem.Append("<tbody>");
                                tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
                                //tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
                                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
                                tblFTItem.Append("</tr>");
                                tblFTItem.Append("</tbody>");
                            }

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DiscountAmount}", ftsummaryinvoicedata.FTSummaryInvoice.DiscountAmount.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

                            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

                            FTHtml.Append(ISwithFThtmlFileContent);

                            FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);
                        }
                    }

                    //await OnlyInvociePDF(htmlFileContent, PrintFileName);

                    await InvoicePDFwithJT(FTHtml.ToString(), PrintFileName);

                }

                response.Data = request.ProjectId;
                response.Message = $"Project Invoice {CommonString.SaveMsg}";

                //using IDbContextTransaction transaction = db.Database.BeginTransaction();
                //try
                //{
                //    ProjectInvoice projectInvoice = new ProjectInvoice()
                //    {
                //        Id = Guid.NewGuid(),
                //        CustomerId = request.CustomerId,
                //        TermId = request.TermId.Value,
                //        CustomerEmail = request.CustomerEmail,
                //        BillingAddress = request.BillingAddress,
                //        Description = request.Description,
                //        InvoiceDate = request.InvoiceDate,
                //        InvoiceNo = request.InvoiceNo,
                //        DueDate = request.DueDate,
                //        SubTotal = request.SubTotal,
                //        Tax = request.Tax,
                //        Total = request.Total,
                //        DiscountAmount = request.DiscountAmount,
                //        DiscountType = request.DiscountType,
                //        DiscountValue = request.DiscountValue,
                //        GrandTotal = request.GrandTotal,
                //        CreatedDate = request.CreatedDate,
                //        CreatedBy = request.CreatedBy,
                //        Status = (int)StatusEnum.Active,
                //        ProjectAmount = request.ProjectInvoiceAmount,
                //        ProjectRemainingAmount = request.ProjectAmounts,
                //        ProjectId = request.ProjectId
                //    };
                //    db.ProjectInvoice.Add(projectInvoice);
                //    db.SaveChanges();

                //    List<ProjectInvoiceDetail> projectInvoiceDetail = request.ProjectInvoiceDetailViewModels.Select(p => new ProjectInvoiceDetail
                //    {
                //        Id = Guid.NewGuid(),
                //        ProjectInvoiceId = projectInvoice.Id,
                //        BidClassId = p.BidClassId,
                //        BidItemId = p.BidItemId,
                //        AmountEntered = p.AmountEntered,
                //        Description = p.Description,
                //        Price = 0,
                //        Qty = p.Qty,
                //        IsTaxApply = p.IsTaxApply,
                //        TaxAmount = p.TaxAmount,
                //        Total = p.Total,
                //        AmountOrPercentage = p.AmountOrPercentage,
                //        Amount = p.InvoiceTotalAmount
                //    }).ToList();
                //    if (projectInvoiceDetail != null && projectInvoiceDetail.Count > 0)
                //    {
                //        db.ProjectInvoiceDetail.AddRange(projectInvoiceDetail);
                //    }

                //    List<ProjectInvoiceJobTicketMapping> projectInvoiceJobTicketMapping = request.JobTicketIds.Select(p => new ProjectInvoiceJobTicketMapping
                //    {
                //        Id = Guid.NewGuid(),
                //        ProjectInvoiceId = projectInvoice.Id,
                //        JobTicketId = p
                //    }).ToList();
                //    if (projectInvoiceJobTicketMapping != null && projectInvoiceJobTicketMapping.Count > 0)
                //    {
                //        db.ProjectInvoiceJobTicketMapping.AddRange(projectInvoiceJobTicketMapping);
                //    }
                //    db.SaveChanges();
                //    transaction.Commit();
                //    response.Data = request.ProjectId;
                //    response.Message = $"Project Invoice {CommonString.SaveMsg}";
                //}
                //catch (Exception ex)
                //{
                //    transaction.Rollback();
                //    _logger.LogError($"ProjectInvoiceRepo SaveProjectInvoice - {ex}");
                //    response.Code = (int)HttpStatusCode.InternalServerError;
                //    response.Message = $"Project Invoice {CommonString.SaveFailedMsg}";
                //}
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectInvoiceRepo SaveProjectInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Project Invoice {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ProjectInvoiceDetailViewModel AddInvoiceDetail(AddInvoiceDetailRequestModel request)
        {
            try
            {
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == request.ProjectId);
                if (project == null || !project.ProjectInvoiceType.HasValue)
                    return null;

                ProjectInvoiceDetailViewModel projectInvoiceDetailViewModel = new ProjectInvoiceDetailViewModel();
                if (project.ProjectInvoiceType.Value == (int)ProjectInvoiceTypeEnum.BasedonBidClass)
                {
                    var selectedProjectBillingTicketsBidClassList = (from a in db.JobTicket
                                                                     join b in db.FieldTicketBilingType on a.BillingTypeId equals b.BilingTypeId into bb
                                                                     from BT in bb.DefaultIfEmpty()
                                                                     join c in db.BidClassMaster on a.BidClassId equals c.BidClassId into cc
                                                                     from bc in cc.DefaultIfEmpty()
                                                                     where a.ProjectId == request.ProjectId
                                                                     && a.BidClassId != null
                                                                     && a.BidItemId != null
                                                                     && BT.BilingTypeName != "ChangeOrder"
                                                                     select new SelectListItem { Value = a.BidClassId.ToString(), Text = bc.BidClassName }).Distinct().ToList();
                    var JTGropedBidClass = db.JobTicket.Where(x => request.JobTicketIds.Contains(x.JobTicketId)).Select(x => x.BidClassId).Distinct().ToList();
                    projectInvoiceDetailViewModel.ListOfBidClass = selectedProjectBillingTicketsBidClassList.Where(p => !JTGropedBidClass.Contains(Guid.Parse(p.Value))).ToList();
                    projectInvoiceDetailViewModel.InvoiceTotalAmount = request.ProjectInvoiceAmount;
                    projectInvoiceDetailViewModel.Qty = 1;
                    projectInvoiceDetailViewModel.ProjectInvoiceType = (int)ProjectInvoiceTypeEnum.BasedonBidClass;
                }
                else if (project.ProjectInvoiceType.Value == (int)ProjectInvoiceTypeEnum.BasedonBidItem) // Based On Bid Item
                {
                    var selectedProjectBillingTicketsBidItemList = (from a in db.JobTicket
                                                                    join b in db.FieldTicketBilingType on a.BillingTypeId equals b.BilingTypeId into bb
                                                                    from BT in bb.DefaultIfEmpty()
                                                                    join c in db.BidItemMaster on a.BidItemId equals c.BidItemId into cc
                                                                    from bi in cc.DefaultIfEmpty()
                                                                    where a.ProjectId == request.ProjectId
                                                                    && a.BidClassId != null
                                                                    && a.BidItemId != null
                                                                    && BT.BilingTypeName != "ChangeOrder"
                                                                    select new SelectListItem { Value = a.BidItemId.ToString(), Text = bi.BidItemName }).Distinct().ToList();
                    var JTGropedBidItem = db.JobTicket.Where(x => request.JobTicketIds.Contains(x.JobTicketId)).Select(x => x.BidItemId).Distinct().ToList();
                    projectInvoiceDetailViewModel.ListOfBidItem = selectedProjectBillingTicketsBidItemList.Where(p => !JTGropedBidItem.Contains(Guid.Parse(p.Value))).ToList();
                    projectInvoiceDetailViewModel.InvoiceTotalAmount = request.ProjectInvoiceAmount;
                    projectInvoiceDetailViewModel.Qty = 1;
                    projectInvoiceDetailViewModel.ProjectInvoiceType = (int)ProjectInvoiceTypeEnum.BasedonBidItem;
                }
                return projectInvoiceDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectInvoiceRepo AddInvoiceDetail - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetPriceAndTax(Guid projectId, Guid bidClassOrItemId, int noOfJobticketCount)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                GetPriceAndTaxViewModel getPriceAndTaxViewModel = (from pbi in db.ProjectBidItemDetail
                                                                       //join prj in db.Project on pbi.ProjectId equals prj.ProjectId 
                                                                   where (pbi.BidClassId == bidClassOrItemId || pbi.BidItemId == bidClassOrItemId)
                                                                   && pbi.ProjectId == projectId
                                                                   let totalPrice = pbi.TotalPrice * noOfJobticketCount
                                                                   let totaltax = pbi.TotalTax * noOfJobticketCount
                                                                   select new GetPriceAndTaxViewModel
                                                                   {
                                                                       Price = totalPrice,
                                                                       Total = totalPrice,
                                                                       TaxAmount = totaltax,
                                                                   }).FirstOrDefault();
                if (getPriceAndTaxViewModel != null)
                    response.Data = getPriceAndTaxViewModel;
                else
                    response.Data = new GetPriceAndTaxViewModel { Price = 0, TaxAmount = 0, Total = 0 };
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectInvoiceRepo GetPricesAndTaxByBidClassId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                response.Data = new GetPriceAndTaxViewModel { Price = 0, TaxAmount = 0, Total = 0 };
                return response;
            }
        }

        public ApiResponseModel GetByIdCombineAndGenerateInvoice(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ProjectInvoiceViewModel projectInvoice = (from PI in db.ProjectInvoice
                                                          where PI.Id == id
                                                          select new ProjectInvoiceViewModel()
                                                          {
                                                              Id = PI.Id,
                                                              CustomerId = PI.CustomerId,
                                                              CustomerName = db.Customer.FirstOrDefault(p => p.CustomerId == PI.CustomerId).CustomerName,
                                                              CustomerEmail = PI.CustomerEmail,
                                                              BillingAddress = PI.BillingAddress,
                                                              //PaymentCycleId = PI.PaymentCycleId,
                                                              InvoiceNo = PI.InvoiceNo,
                                                              InvoiceDate = PI.InvoiceDate,
                                                              DueDate = PI.DueDate,
                                                              Description = PI.Description,
                                                              SubTotal = PI.SubTotal,
                                                              Tax = PI.Tax,
                                                              Total = PI.Total,
                                                              GrandTotal = PI.GrandTotal,
                                                              DiscountType = PI.DiscountType,
                                                              DiscountAmount = PI.DiscountAmount,
                                                              DiscountValue = PI.DiscountValue,
                                                              CreatedBy = PI.CreatedBy,
                                                              CreatedDate = PI.CreatedDate,
                                                              UpdatedBy = PI.UpdatedBy,
                                                              UpdatedDate = PI.UpdatedDate,
                                                              ProjectAmounts = PI.ProjectAmount,
                                                              ProjectId = (Guid)PI.ProjectId,
                                                              TermId = PI.TermId,
                                                              RemainingTotal = PI.ProjectRemainingAmount,

                                                          }).FirstOrDefault();
                if (projectInvoice != null)
                {

                    projectInvoice.ListOfTerms = (from r in db.CustomerPaymentCycle
                                                  where r.Status == (int)StatusEnum.Active
                                                  && r.CustomerId == projectInvoice.CustomerId
                                                  orderby r.PaymentCycleName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = r.PaymentCycleName,
                                                      Value = r.PaymentCycleId.ToString(),
                                                  }).ToList();
                    projectInvoice.ListOfJobTicketNo = (from r in db.JobTicket
                                                        join pijtm in db.ProjectInvoiceJobTicketMapping on r.JobTicketId equals pijtm.JobTicketId
                                                        where r.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                                                        && projectInvoice.Id == pijtm.ProjectInvoiceId
                                                        select new SelectListItem()
                                                        {
                                                            Text = r.JobTicketNo,
                                                            Value = r.JobTicketId.ToString(),
                                                        }).ToList();
                    projectInvoice.JobTicketIds = db.ProjectInvoiceJobTicketMapping.Where(r => r.ProjectInvoiceId == id).Select(x => x.JobTicketId).ToList();
                    projectInvoice.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>();
                    projectInvoice.ProjectInvoiceType = (int)db.Project.FirstOrDefault(p => p.ProjectId == projectInvoice.ProjectId).ProjectInvoiceType;


                    List<ProjectInvoiceDetail> ProjectInvoiceDetail = db.ProjectInvoiceDetail.Where(p => p.ProjectInvoiceId == id).ToList();
                    if (ProjectInvoiceDetail != null && ProjectInvoiceDetail.Count > 0)
                    {
                        foreach (var item in ProjectInvoiceDetail)
                        {
                            ProjectInvoiceDetailViewModel PINVDetail = new ProjectInvoiceDetailViewModel();
                            PINVDetail.Id = item.Id;
                            PINVDetail.ProjectInvoiceId = item.ProjectInvoiceId;
                            PINVDetail.BidItemId = item.BidItemId;
                            PINVDetail.BidItemName = db.BidItemMaster.FirstOrDefault(p => p.BidItemId == item.BidItemId)?.BidItemName;
                            PINVDetail.BidClassName = db.BidClassMaster.FirstOrDefault(p => p.BidClassId == item.BidClassId)?.BidClassName;
                            PINVDetail.BidClassId = item.BidClassId;
                            PINVDetail.ProjectInvoiceType = projectInvoice.ProjectInvoiceType;
                            PINVDetail.Description = item.Description;
                            PINVDetail.AmountEntered = item.AmountEntered;
                            PINVDetail.Qty = item.Qty;
                            PINVDetail.Price = item.Price;
                            PINVDetail.Total = item.Total;
                            PINVDetail.TaxAmount = item.TaxAmount;
                            PINVDetail.AmountOrPercentage = item.AmountOrPercentage;
                            PINVDetail.IsTaxApply = item.IsTaxApply;
                            PINVDetail.InvoiceTotalAmount = item.Amount;
                            projectInvoice.ProjectInvoiceDetailViewModels.Add(PINVDetail);
                        }
                    }

                    response.Data = projectInvoice;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectInvoiceRepo GetByIdCombineAndGenerateInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        #region 3 Type PDF Generate Code

        public ProjectSummaryInvoiceModelViewModelData FieldTicketSummary(Guid InvoiceID)
        {
            try
            {

                ProjectSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new ProjectSummaryInvoiceModelViewModelData();
                ftsummaryinvoicedata.CompanyDetail = (from p in db.Company
                                                      join sm in db.StateMaster on p.StateId equals sm.StateId into aa
                                                      from stm in aa.DefaultIfEmpty()
                                                      join cm in db.CountyMaster on p.CountyId equals cm.CountyId into bb
                                                      from cunty in bb.DefaultIfEmpty()
                                                      join cts in db.CityMaster on p.CityId equals cts.CityId into cc
                                                      from ctymstr in cc.DefaultIfEmpty()
                                                      select new CompanyDataViewModel
                                                      {
                                                          CompanyId = p.CompanyId,
                                                          CompanyName = p.CompanyName,
                                                          PhoneNo = p.PhoneNo,
                                                          Address = p.Address,
                                                          StateName = stm.StateName == null ? "" : stm.StateName,
                                                          CountyName = cunty.CountyName == null ? "" : cunty.CountyName,
                                                          CityName = ctymstr.CityName == null ? "" : ctymstr.CityName,
                                                          Email = p.Email,
                                                          ZipCode = p.ZipCode,
                                                          Website = p.Website,
                                                          LogoImageUrl = p.LogoImageUrl
                                                      }).FirstOrDefault();

                ftsummaryinvoicedata.FTSummaryInvoice = (from jti in db.ProjectInvoice
                                                         join cust in db.Customer on jti.CustomerId equals cust.CustomerId
                                                         join ct in db.CityMaster on cust.CityId equals ct.CityId into bb
                                                         from ct in bb.DefaultIfEmpty()
                                                         join st in db.StateMaster on cust.StateId equals st.StateId into cc
                                                         from st in cc.DefaultIfEmpty()
                                                         join cou in db.CountyMaster on cust.CountyId equals cou.CountyId into dd
                                                         from cou in dd.DefaultIfEmpty()
                                                         join pc in db.CustomerPaymentCycle on jti.TermId equals pc.PaymentCycleId into aa
                                                         from pc in aa.DefaultIfEmpty()
                                                         join u in db.Employee on jti.CreatedBy equals u.ID
                                                         join l in db.LeaseLocation on cust.CustomerId equals l.CustomerId into ll
                                                         from l in ll.DefaultIfEmpty()
                                                         where jti.Id == InvoiceID
                                                         select new ProjectSummaryInvoiceModel
                                                         {
                                                             Id = jti.Id,
                                                             CompanyName = cust.CustomerName,
                                                             BillingAddress = jti.BillingAddress,
                                                             City = ct.CityName,
                                                             State = st.StateName,
                                                             Country = cou.CountyName,
                                                             ZipCode = cust.ZipCode,
                                                             InvoiceDate = jti.InvoiceDate,
                                                             DueDate = jti.DueDate,
                                                             InvoiceNo = jti.InvoiceNo,
                                                             Terms = pc.PaymentCycleName,
                                                             OrderBy = u.FirstName + " " + u.LastName,
                                                             Lease = l.LeaseLocationName,
                                                             AFENo = l.AFENumber,
                                                             InvTotal = jti.GrandTotal,
                                                             SubTotal = jti.SubTotal,
                                                             TaxTotal = jti.Tax,
                                                             DiscountAmount=jti.DiscountAmount,
                                                             GrandTotal = jti.GrandTotal
                                                         }).FirstOrDefault();

                if (ftsummaryinvoicedata.FTSummaryInvoice != null)
                {
                    if (db.ProjectInvoiceDetail.Where(x => x.ProjectInvoiceId == InvoiceID && (x.BidItemId != null && x.BidItemId != Guid.Empty)).Count() > 0)
                    {
                        ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem = (from jtid in db.ProjectInvoiceDetail
                                                                               where jtid.ProjectInvoiceId == InvoiceID
                                                                               select new ProjectInvItem
                                                                               {
                                                                                   BidId = jtid.BidItemId,
                                                                                   ItemName = db.BidItemMaster.FirstOrDefault(r => r.BidItemId == jtid.BidItemId).BidItemName,
                                                                                   Description = jtid.Description,
                                                                                   Qty = jtid.Qty,
                                                                                   Rate = jtid.AmountEntered,
                                                                                   Amount = jtid.Total
                                                                               }).ToList();
                    }
                    else
                    {
                        ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem = (from jtid in db.ProjectInvoiceDetail
                                                                               where jtid.ProjectInvoiceId == InvoiceID
                                                                               select new ProjectInvItem
                                                                               {
                                                                                   BidId = jtid.BidClassId,
                                                                                   ItemName = db.BidClassMaster.FirstOrDefault(r => r.BidClassId == jtid.BidClassId).BidClassName,
                                                                                   Description = jtid.Description,
                                                                                   Qty = jtid.Qty,
                                                                                   Rate = jtid.AmountEntered,
                                                                                   Amount = jtid.Total
                                                                               }).ToList();
                    }

                    var ProjectJTIds = db.ProjectInvoiceJobTicketMapping.Where(r => r.ProjectInvoiceId == InvoiceID).Select(r => r.JobTicketId).ToList();

                    if (ProjectJTIds != null && ProjectJTIds.Count() > 0)
                    {
                        ftsummaryinvoicedata.JobTicketDetail = JobTicketDetail(ProjectJTIds, ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo);
                    }

                }

                return ftsummaryinvoicedata;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo FieldTicketSummary - {ex}");
                return null;
            }
        }

        public ProjectSummaryInvoiceModelViewModelData CombinedItemSummary(Guid InvoiceID)
        {
            try
            {

                ProjectSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new ProjectSummaryInvoiceModelViewModelData();
                ftsummaryinvoicedata.CompanyDetail = (from p in db.Company
                                                      join sm in db.StateMaster on p.StateId equals sm.StateId into aa
                                                      from stm in aa.DefaultIfEmpty()
                                                      join cm in db.CountyMaster on p.CountyId equals cm.CountyId into bb
                                                      from cunty in bb.DefaultIfEmpty()
                                                      join cts in db.CityMaster on p.CityId equals cts.CityId into cc
                                                      from ctymstr in cc.DefaultIfEmpty()
                                                      select new CompanyDataViewModel
                                                      {
                                                          CompanyId = p.CompanyId,
                                                          CompanyName = p.CompanyName,
                                                          PhoneNo = p.PhoneNo,
                                                          Address = p.Address,
                                                          StateName = stm.StateName == null ? "" : stm.StateName,
                                                          CountyName = cunty.CountyName == null ? "" : cunty.CountyName,
                                                          CityName = ctymstr.CityName == null ? "" : ctymstr.CityName,
                                                          Email = p.Email,
                                                          ZipCode = p.ZipCode,
                                                          Website = p.Website,
                                                          LogoImageUrl = p.LogoImageUrl
                                                      }).FirstOrDefault();

                ftsummaryinvoicedata.FTSummaryInvoice = (from jti in db.ProjectInvoice
                                                         join cust in db.Customer on jti.CustomerId equals cust.CustomerId
                                                         join ct in db.CityMaster on cust.CityId equals ct.CityId into bb
                                                         from ct in bb.DefaultIfEmpty()
                                                         join st in db.StateMaster on cust.StateId equals st.StateId into cc
                                                         from st in cc.DefaultIfEmpty()
                                                         join cou in db.CountyMaster on cust.CountyId equals cou.CountyId into dd
                                                         from cou in dd.DefaultIfEmpty()
                                                         join pc in db.CustomerPaymentCycle on jti.TermId equals pc.PaymentCycleId into aa
                                                         from pc in aa.DefaultIfEmpty()
                                                         join u in db.Users on jti.CreatedBy equals u.ID
                                                         join l in db.LeaseLocation on cust.CustomerId equals l.CustomerId into ll
                                                         from l in ll.DefaultIfEmpty()
                                                         where jti.Id == InvoiceID
                                                         select new ProjectSummaryInvoiceModel
                                                         {
                                                             Id = jti.Id,
                                                             CompanyName = cust.CustomerName,
                                                             BillingAddress = jti.BillingAddress,
                                                             City = ct.CityName,
                                                             State = st.StateName,
                                                             Country = cou.CountyName,
                                                             ZipCode = cust.ZipCode,
                                                             InvoiceDate = jti.InvoiceDate,
                                                             DueDate = jti.DueDate,
                                                             InvoiceNo = jti.InvoiceNo,
                                                             Terms = pc.PaymentCycleName,
                                                             OrderBy = u.FirstName + " " + u.LastName,
                                                             Lease = l.LeaseLocationName,
                                                             AFENo = l.AFENumber,
                                                             InvTotal = jti.GrandTotal,
                                                             SubTotal = jti.SubTotal,
                                                             TaxTotal = jti.Tax,
                                                             DiscountAmount = jti.DiscountAmount,
                                                             GrandTotal = jti.GrandTotal
                                                         }).FirstOrDefault();

                if (ftsummaryinvoicedata.FTSummaryInvoice != null)
                {

                    var joinedData = (from jtid in db.ProjectInvoiceDetail
                                      where jtid.ProjectInvoiceId == InvoiceID
                                      select new ProjectInvItem
                                      {
                                          BidId = (jtid.BidItemId != null && jtid.BidItemId != Guid.Empty) ? jtid.BidItemId : jtid.BidClassId,
                                          ItemName = (jtid.BidItemId != null && jtid.BidItemId != Guid.Empty) ? db.BidItemMaster.FirstOrDefault(r => r.BidItemId == jtid.BidItemId).BidItemName : db.BidClassMaster.FirstOrDefault(r => r.BidClassId == jtid.BidClassId).BidClassName,
                                          Description = jtid.Description,
                                          Qty = jtid.Qty,
                                          Rate = jtid.AmountEntered,
                                          Amount = jtid.Total
                                      }).ToList();

                    var groupedData = from data in joinedData
                                      group data by new { data.ItemName, data.Rate }
                                      into pg
                                      select new ProjectInvItem
                                      {
                                          ItemName = pg.Key.ItemName,
                                          Qty = pg.Sum(x => x.Qty),
                                          Rate = pg.Average(x => x.Rate),
                                          Amount = pg.Sum(x => x.Amount)
                                      };

                    ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem = groupedData.ToList();

                    foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
                    {
                        var desc = joinedData.Where(x => x.ItemName == item.ItemName).Select(x => x.Description).FirstOrDefault();
                        item.Description = desc;
                    }

                    var ProjectJTIds = db.ProjectInvoiceJobTicketMapping.Where(r => r.ProjectInvoiceId == InvoiceID).Select(r => r.JobTicketId).ToList();

                    if (ProjectJTIds != null && ProjectJTIds.Count() > 0)
                    {
                        ftsummaryinvoicedata.JobTicketDetail = JobTicketDetail(ProjectJTIds, ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo);
                    }

                }

                return ftsummaryinvoicedata;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo FieldTicketSummary - {ex}");
                return null;
            }
        }

        public ProjectSummaryInvoiceModelViewModelData ItemDetailSummary(Guid InvoiceID)
        {
            try
            {

                ProjectSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new ProjectSummaryInvoiceModelViewModelData();
                ftsummaryinvoicedata.CompanyDetail = (from p in db.Company
                                                      join sm in db.StateMaster on p.StateId equals sm.StateId into aa
                                                      from stm in aa.DefaultIfEmpty()
                                                      join cm in db.CountyMaster on p.CountyId equals cm.CountyId into bb
                                                      from cunty in bb.DefaultIfEmpty()
                                                      join cts in db.CityMaster on p.CityId equals cts.CityId into cc
                                                      from ctymstr in cc.DefaultIfEmpty()
                                                      select new CompanyDataViewModel
                                                      {
                                                          CompanyId = p.CompanyId,
                                                          CompanyName = p.CompanyName,
                                                          PhoneNo = p.PhoneNo,
                                                          Address = p.Address,
                                                          StateName = stm.StateName == null ? "" : stm.StateName,
                                                          CountyName = cunty.CountyName == null ? "" : cunty.CountyName,
                                                          CityName = ctymstr.CityName == null ? "" : ctymstr.CityName,
                                                          Email = p.Email,
                                                          ZipCode = p.ZipCode,
                                                          Website = p.Website,
                                                          LogoImageUrl = p.LogoImageUrl
                                                      }).FirstOrDefault();

                ftsummaryinvoicedata.FTSummaryInvoice = (from jti in db.ProjectInvoice
                                                         join cust in db.Customer on jti.CustomerId equals cust.CustomerId
                                                         join ct in db.CityMaster on cust.CityId equals ct.CityId into bb
                                                         from ct in bb.DefaultIfEmpty()
                                                         join st in db.StateMaster on cust.StateId equals st.StateId into cc
                                                         from st in cc.DefaultIfEmpty()
                                                         join cou in db.CountyMaster on cust.CountyId equals cou.CountyId into dd
                                                         from cou in dd.DefaultIfEmpty()
                                                         join pc in db.CustomerPaymentCycle on jti.TermId equals pc.PaymentCycleId into aa
                                                         from pc in aa.DefaultIfEmpty()
                                                         join u in db.Users on jti.CreatedBy equals u.ID
                                                         join l in db.LeaseLocation on cust.CustomerId equals l.CustomerId into ll
                                                         from l in ll.DefaultIfEmpty()
                                                         where jti.Id == InvoiceID
                                                         select new ProjectSummaryInvoiceModel
                                                         {
                                                             Id = jti.Id,
                                                             CompanyName = cust.CustomerName,
                                                             BillingAddress = jti.BillingAddress,
                                                             City = ct.CityName,
                                                             State = st.StateName,
                                                             Country = cou.CountyName,
                                                             ZipCode = cust.ZipCode,
                                                             InvoiceDate = jti.InvoiceDate,
                                                             DueDate = jti.DueDate,
                                                             InvoiceNo = jti.InvoiceNo,
                                                             Terms = pc.PaymentCycleName,
                                                             OrderBy = u.FirstName + " " + u.LastName,
                                                             Lease = l.LeaseLocationName,
                                                             AFENo = l.AFENumber,
                                                             InvTotal = jti.GrandTotal,
                                                             SubTotal = jti.SubTotal,
                                                             TaxTotal = jti.Tax,
                                                             DiscountAmount = jti.DiscountAmount,
                                                             GrandTotal = jti.GrandTotal
                                                         }).FirstOrDefault();

                if (ftsummaryinvoicedata.FTSummaryInvoice != null)
                {

                    if (db.ProjectInvoiceDetail.Where(x => x.ProjectInvoiceId == InvoiceID && (x.BidItemId != null && x.BidItemId != Guid.Empty)).Count() > 0)
                    {
                        ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem = (from jtid in db.ProjectInvoiceDetail
                                                                               where jtid.ProjectInvoiceId == InvoiceID
                                                                               select new ProjectInvItem
                                                                               {
                                                                                   BidId = jtid.BidItemId,
                                                                                   ItemName = db.BidItemMaster.FirstOrDefault(r => r.BidItemId == jtid.BidItemId).BidItemName,
                                                                                   Description = jtid.Description,
                                                                                   Qty = jtid.Qty,
                                                                                   Rate = jtid.AmountEntered,
                                                                                   Amount = jtid.Total
                                                                               }).ToList();
                    }
                    else
                    {
                        ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem = (from jtid in db.ProjectInvoiceDetail
                                                                               where jtid.ProjectInvoiceId == InvoiceID
                                                                               select new ProjectInvItem
                                                                               {
                                                                                   BidId = jtid.BidClassId,
                                                                                   ItemName = db.BidClassMaster.FirstOrDefault(r => r.BidClassId == jtid.BidClassId).BidClassName,
                                                                                   Description = jtid.Description,
                                                                                   Qty = jtid.Qty,
                                                                                   Rate = jtid.AmountEntered,
                                                                                   Amount = jtid.Total
                                                                               }).ToList();
                    }


                    var ProjectJTIds = db.ProjectInvoiceJobTicketMapping.Where(r => r.ProjectInvoiceId == InvoiceID).Select(r => r.JobTicketId).ToList();

                    if (ProjectJTIds != null && ProjectJTIds.Count() > 0)
                    {
                        ftsummaryinvoicedata.JobTicketDetail = JobTicketDetail(ProjectJTIds, ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo);
                    }
                }

                return ftsummaryinvoicedata;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo FieldTicketSummary - {ex}");
                return null;
            }
        }

        public List<FieldTicketInvoiceModel> JobTicketDetail(List<Guid> ListOfJTIds, string InvNo)
        {
            List<FieldTicketInvoiceModel> ftinvLST = new List<FieldTicketInvoiceModel>();

            foreach (var item in ListOfJTIds)
            {
                FieldTicketInvoiceModel ftinv = new FieldTicketInvoiceModel();

                ftinv = (from jt in db.JobTicket
                         join cu in db.Customer on jt.CustomerId equals cu.CustomerId
                         join sup in db.Employee on jt.SupervisorId equals sup.ID
                         join u in db.Users on jt.CreatedBy equals u.ID
                         join jc in db.JobClassType on jt.JobClassTypeId equals jc.JobClassTypeId
                         join le in db.LeaseLocation on jt.LeaseLocationId equals le.LeaseLocationId
                         join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                         join bl in db.BranchLocation on jt.BranchLocationId equals bl.BranchId
                         where jt.JobTicketId == item
                         select new FieldTicketInvoiceModel
                         {
                             JobTicketNo = jt.JobTicketNo,
                             JobDate = jt.JobDate,
                             Customer = cu.CustomerName,
                             OrderBy = u.FirstName + " " + u.LastName,
                             Supervisor = sup.FirstName + " " + sup.LastName,
                             ClassName = jc.JobClassTypeName,
                             Lease = le.LeaseLocationName,
                             AFE = jt.AFENumber,
                             YardLocation = bl.BranchLocationName,
                             Gen = "",
                             BillingType = bt.BilingTypeName,
                             InvocieNo = InvNo,
                             Description = jt.Description

                         }).FirstOrDefault();

                if (ftinv != null)
                {
                    #region EmployeeDetail
                    var jobTicketEmployeeDetail = (from jte in db.JobTicketEmployeeDetail
                                                   join usr in db.Employee on jte.EmployeeId equals usr.ID into aa
                                                   from emp in aa.DefaultIfEmpty()
                                                   join d in db.EmployeeTitle on jte.EmployeeTitleId equals d.EmployeeTitleId into dd
                                                   from title in dd.DefaultIfEmpty()
                                                   join pdr in db.PerDiemRequest on jte.PerDiemRequestId equals pdr.Id into cc
                                                   from pdr in cc.DefaultIfEmpty()
                                                   join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id into ee
                                                   from pds in ee.DefaultIfEmpty()
                                                   join l in db.MileageRequest on jte.MileageRequestId equals l.Id into ll
                                                   from mlr in ll.DefaultIfEmpty()
                                                   join g in db.MileageSetting on mlr.MileageSettingId equals g.Id into gg
                                                   from ms in gg.DefaultIfEmpty()
                                                   where jte.JobTicketId == item
                                                   select new Labor()
                                                   {
                                                       Name = emp.FirstName + " " + emp.LastName,
                                                       Title = title.EmployeeTitleName == null ? pds.Name == null ? ms.Name == null ? "" : ms.Name : pds.Name : title.EmployeeTitleName,
                                                       Hours = jte.Hours,
                                                       Rate = jte.Rate,
                                                       Total = jte.Amount,
                                                   }).ToList();

                    if (jobTicketEmployeeDetail != null && jobTicketEmployeeDetail.Count > 0)
                    {
                        ftinv.ListOfLabor.AddRange(jobTicketEmployeeDetail);
                    }
                    #endregion

                    #region FleetDetail
                    var JobTicketFleetDetailViewModels = (from jtf in db.JobTicketFleetDetail
                                                          join ic in db.ItemCode on jtf.FleetId equals ic.ItemCodeId into aa
                                                          from icn in aa.DefaultIfEmpty()
                                                          join uomcv in db.UOMforCustomerAndVendor on jtf.UOMforCustomerAndVendorId equals uomcv.Id into cc
                                                          from uomcv in cc.DefaultIfEmpty()
                                                          where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                          where jtf.JobTicketId == item
                                                          select new Equipment()
                                                          {
                                                              Name = icn.ItemDescription,
                                                              RateType = uomcv.UnitOfMeasureName,
                                                              Qty = jtf.Hours,
                                                              Rate = jtf.Rate,
                                                              Total = jtf.Amount,
                                                          }).ToList();

                    if (JobTicketFleetDetailViewModels != null && JobTicketFleetDetailViewModels.Count > 0)
                    {
                        ftinv.ListOfFleet.AddRange(JobTicketFleetDetailViewModels);
                    }
                    #endregion

                    #region EquipmentsDetail
                    var JobTicketEquipmentsDetailViewModels = (from jte in db.JobTicketEquipmentsDetail
                                                               join ic in db.ItemCode on jte.EquipmentId equals ic.ItemCodeId into aa
                                                               from icn in aa.DefaultIfEmpty()
                                                               join uomcv in db.UOMforCustomerAndVendor on jte.UOMforCustomerAndVendorId equals uomcv.Id into cc
                                                               from uomcv in cc.DefaultIfEmpty()
                                                               where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                               where jte.JobTicketId == item
                                                               select new Equipment()
                                                               {
                                                                   Name = icn.ItemDescription,
                                                                   RateType = uomcv.UnitOfMeasureName,
                                                                   Qty = jte.Quantity,
                                                                   Rate = jte.Rate,
                                                                   Total = jte.Amount,
                                                               }).ToList();

                    if (JobTicketEquipmentsDetailViewModels != null && JobTicketEquipmentsDetailViewModels.Count > 0)
                    {
                        ftinv.ListOfEquipment.AddRange(JobTicketEquipmentsDetailViewModels);
                    }
                    #endregion

                    #region HaulDetail
                    var JobTicketHaulDetailViewModels = (from jth in db.JobTicketHaulDetail
                                                         join ic in db.ItemCode on jth.HaulId equals ic.ItemCodeId into aa
                                                         from icn in aa.DefaultIfEmpty()
                                                         join uomcv in db.UOMforCustomerAndVendor on jth.UOMforCustomerAndVendorId equals uomcv.Id into cc
                                                         from uomcv in cc.DefaultIfEmpty()
                                                         where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                         where jth.JobTicketId == item
                                                         select new Equipment()
                                                         {
                                                             Name = icn.ItemDescription,
                                                             RateType = uomcv.UnitOfMeasureName,
                                                             Qty = jth.Quantity,
                                                             Rate = jth.Rate,
                                                             Total = jth.Amount,
                                                         }).ToList();

                    if (JobTicketHaulDetailViewModels != null && JobTicketHaulDetailViewModels.Count > 0)
                    {
                        ftinv.ListOfHaul.AddRange(JobTicketHaulDetailViewModels);
                    }
                    #endregion

                    #region ServiceDetail
                    var JobTicketServiceDetailViewModels = (from jts in db.JobTicketServiceDetail
                                                            join ic in db.ItemCode on jts.ServiceId equals ic.ItemCodeId into aa
                                                            from icn in aa.DefaultIfEmpty()
                                                            join uomcv in db.UOMforCustomerAndVendor on jts.UOMforCustomerAndVendorId equals uomcv.Id into cc
                                                            from uomcv in cc.DefaultIfEmpty()
                                                            where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                            where jts.JobTicketId == item
                                                            select new Equipment()
                                                            {
                                                                Name = icn.ItemDescription,
                                                                RateType = uomcv.UnitOfMeasureName,
                                                                Qty = jts.Quantity,
                                                                Rate = jts.Rate,
                                                                Total = jts.Amount,
                                                            }).ToList();
                    if (JobTicketServiceDetailViewModels != null && JobTicketServiceDetailViewModels.Count > 0)
                    {
                        ftinv.ListOfService.AddRange(JobTicketServiceDetailViewModels);

                    }
                    #endregion

                    #region MaterialDetail
                    var JobTicketMaterialDetailViewModels = (from jtm in db.JobTicketMaterialDetail
                                                             join ic in db.ItemCode on jtm.MaterialId equals ic.ItemCodeId into aa
                                                             from icn in aa.DefaultIfEmpty()
                                                             join uomcv in db.UOMforCustomerAndVendor on jtm.UOMforCustomerAndVendorId equals uomcv.Id into cc
                                                             from uomcv in cc.DefaultIfEmpty()
                                                             where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                             where jtm.JobTicketId == item
                                                             select new Equipment()
                                                             {
                                                                 Name = icn.ItemDescription,
                                                                 RateType = uomcv.UnitOfMeasureName,
                                                                 Qty = jtm.Quantity,
                                                                 Rate = jtm.Rate,
                                                                 Total = jtm.Amount,
                                                             }).ToList();
                    if (JobTicketMaterialDetailViewModels != null && JobTicketMaterialDetailViewModels.Count > 0)
                    {
                        ftinv.ListOfMaterial.AddRange(JobTicketMaterialDetailViewModels);

                    }
                    #endregion
                }
                ftinvLST.Add(ftinv);
            }
            return ftinvLST;
        }

        public StringBuilder TicketDetailHTML(StringBuilder FTHtml, List<FieldTicketInvoiceModel> JobTicketDetail)
        {
            int cnt = JobTicketDetail.Count();
            int i = 0;
            SaveDoc doc = new SaveDoc();
            string LogoImagename = db.Company.FirstOrDefault()?.LogoImageUrl;
            var compurl = LogoImagename != null ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(LogoImagename, ImageTypeEnum.CompanyProfileLogo) : _configuration.GetSection("WebBaseUrl").Value + "" + "/images/NoImage103x52.png";
            if (!string.IsNullOrEmpty(compurl))
                compurl = CommonMethods.ImageUrlToBase64(compurl).Result;

            foreach (var jtditem in JobTicketDetail)
            {
                decimal InvTotal = 0;
                i++;
                string DetailTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/FTDetail.html");
                string DetailhtmlFileContent = string.Empty;

                using (System.IO.StreamReader file = new System.IO.StreamReader(DetailTemplatesPath))
                    DetailhtmlFileContent = file.ReadToEnd();

                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{JobTicketNo}", jtditem.JobTicketNo);
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{CreatedDate}", jtditem.JobDate.ToString("MMMM dd, yyyy"));
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{CustomerName}", jtditem.Customer);
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{OrderedBy}", jtditem.OrderBy);
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{SupervisorName}", jtditem.Supervisor);
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{ClassName}", jtditem.ClassName);
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{LeaseLocationName}", jtditem.Lease);
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{AFENumber}", jtditem.AFE);
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{BranchLocation}", jtditem.YardLocation);
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{Gen}", jtditem.Gen);
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{BilingType}", jtditem.BillingType);
                DetailhtmlFileContent = DetailhtmlFileContent.Replace("{InvoiceNumber}", jtditem.InvocieNo.ToString());

                FTHtml.Append(DetailhtmlFileContent);

                if (jtditem.ListOfLabor.Count() > 0)
                {
                    string LaborTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/Labor.html");

                    string LaborhtmlFileContent = string.Empty;

                    using (System.IO.StreamReader file = new System.IO.StreamReader(LaborTemplatesPath))
                        LaborhtmlFileContent = file.ReadToEnd();

                    StringBuilder stlabor = new StringBuilder();

                    foreach (var item in jtditem.ListOfLabor)
                    {
                        stlabor.Append("<tr>");
                        stlabor.Append("<td>" + item.Title + "</td>");
                        stlabor.Append("<td>" + item.Name + "</td>");
                        stlabor.Append("<td style='text-align:center;'>" + item.Hours + "</td>");
                        stlabor.Append("<td style='text-align:right;'>" + item.Rate + "</td>");
                        stlabor.Append("<td style='text-align:right;'>" + item.Total + "</td>");
                        stlabor.Append("</tr>");
                    }

                    LaborhtmlFileContent = LaborhtmlFileContent.Replace("{tbody}", stlabor.ToString());
                    LaborhtmlFileContent = LaborhtmlFileContent.Replace("{Total}", jtditem.ListOfLabor.Sum(x => x.Total).ToString());

                    StringBuilder sttotal = new StringBuilder();
                    sttotal.Append("<tr>");
                    sttotal.Append("<td style='font-weight:bold;'>Labor Total</td>");
                    sttotal.Append("<td>$" + jtditem.ListOfLabor.Sum(x => x.Total).ToString() + "</td>");
                    sttotal.Append("</tr>");

                    InvTotal = InvTotal + jtditem.ListOfLabor.Sum(x => x.Total);

                    FTHtml = FTHtml.Replace("{LaborTotal}", sttotal.ToString());
                    FTHtml = FTHtml.Replace("{Labor}", LaborhtmlFileContent);
                }
                else
                {
                    FTHtml = FTHtml.Replace("{LaborTotal}", "");
                    FTHtml = FTHtml.Replace("{Labor}", "");
                }

                string CommonTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/CommonEquFltHMS.html");

                if (jtditem.ListOfEquipment.Count() > 0)
                {
                    string commonhtmlFileContent = string.Empty;

                    using (System.IO.StreamReader file = new System.IO.StreamReader(CommonTemplatesPath))
                        commonhtmlFileContent = file.ReadToEnd();

                    commonhtmlFileContent = commonhtmlFileContent.Replace("{TitleName}", "Equipment");

                    StringBuilder stlequ = new StringBuilder();

                    foreach (var item in jtditem.ListOfEquipment)
                    {
                        stlequ.Append("<tr>");
                        stlequ.Append("<td>" + item.Name + "</td>");
                        stlequ.Append("<td style='text-align:center;'>" + item.RateType + "</td>");
                        stlequ.Append("<td style='text-align:center;'>" + item.Qty + "</td>");
                        stlequ.Append("<td style='text-align:right;'>" + item.Rate + "</td>");
                        stlequ.Append("<td style='text-align:right;'>" + item.Total + "</td>");
                        stlequ.Append("</tr>");
                    }

                    commonhtmlFileContent = commonhtmlFileContent.Replace("{tbody}", stlequ.ToString());
                    commonhtmlFileContent = commonhtmlFileContent.Replace("{Total}", jtditem.ListOfEquipment.Sum(x => x.Total).ToString());


                    StringBuilder sttotal = new StringBuilder();
                    sttotal.Append("<tr>");
                    sttotal.Append("<td style='font-weight:bold;'>Equipment Total</td>");
                    sttotal.Append("<td>$" + jtditem.ListOfEquipment.Sum(x => x.Total).ToString() + "</td>");
                    sttotal.Append("</tr>");
                    InvTotal = InvTotal + jtditem.ListOfEquipment.Sum(x => x.Total);

                    FTHtml = FTHtml.Replace("{EquipmentTotal}", sttotal.ToString());
                    FTHtml = FTHtml.Replace("{FTEquipment}", commonhtmlFileContent);
                }
                else
                {
                    FTHtml = FTHtml.Replace("{EquipmentTotal}", "");
                    FTHtml = FTHtml.Replace("{FTEquipment}", "");
                }

                if (jtditem.ListOfFleet.Count() > 0)
                {
                    string commonhtmlFileContent = string.Empty;

                    using (System.IO.StreamReader file = new System.IO.StreamReader(CommonTemplatesPath))
                        commonhtmlFileContent = file.ReadToEnd();

                    commonhtmlFileContent = commonhtmlFileContent.Replace("{TitleName}", "Fleets");

                    StringBuilder stlequ = new StringBuilder();

                    foreach (var item in jtditem.ListOfFleet)
                    {
                        stlequ.Append("<tr>");
                        stlequ.Append("<td>" + item.Name + "</td>");
                        stlequ.Append("<td style='text-align:center;'>" + item.RateType + "</td>");
                        stlequ.Append("<td style='text-align:center;'>" + item.Qty + "</td>");
                        stlequ.Append("<td style='text-align:right;'>" + item.Rate + "</td>");
                        stlequ.Append("<td style='text-align:right;'>" + item.Total + "</td>");
                        stlequ.Append("</tr>");
                    }

                    commonhtmlFileContent = commonhtmlFileContent.Replace("{tbody}", stlequ.ToString());
                    commonhtmlFileContent = commonhtmlFileContent.Replace("{Total}", jtditem.ListOfFleet.Sum(x => x.Total).ToString());

                    StringBuilder sttotal = new StringBuilder();
                    sttotal.Append("<tr>");
                    sttotal.Append("<td style='font-weight:bold;'>Fleets Total</td>");
                    sttotal.Append("<td>$" + jtditem.ListOfFleet.Sum(x => x.Total).ToString() + "</td>");
                    sttotal.Append("</tr>");
                    InvTotal = InvTotal + jtditem.ListOfFleet.Sum(x => x.Total);

                    FTHtml = FTHtml.Replace("{FleetsTotal}", sttotal.ToString());
                    FTHtml = FTHtml.Replace("{FTFleets}", commonhtmlFileContent);
                }
                else
                {
                    FTHtml = FTHtml.Replace("{FleetsTotal}", "");
                    FTHtml = FTHtml.Replace("{FTFleets}", "");

                }
                if (jtditem.ListOfHaul.Count() > 0)
                {
                    string commonhtmlFileContent = string.Empty;

                    using (System.IO.StreamReader file = new System.IO.StreamReader(CommonTemplatesPath))
                        commonhtmlFileContent = file.ReadToEnd();

                    commonhtmlFileContent = commonhtmlFileContent.Replace("{TitleName}", "Hauls");

                    StringBuilder stlequ = new StringBuilder();

                    foreach (var item in jtditem.ListOfHaul)
                    {
                        stlequ.Append("<tr>");
                        stlequ.Append("<td>" + item.Name + "</td>");
                        stlequ.Append("<td style='text-align:center;'>" + item.RateType + "</td>");
                        stlequ.Append("<td style='text-align:center;'>" + item.Qty + "</td>");
                        stlequ.Append("<td style='text-align:right;'>" + item.Rate + "</td>");
                        stlequ.Append("<td style='text-align:right;'>" + item.Total + "</td>");
                        stlequ.Append("</tr>");
                    }

                    commonhtmlFileContent = commonhtmlFileContent.Replace("{tbody}", stlequ.ToString());
                    commonhtmlFileContent = commonhtmlFileContent.Replace("{Total}", jtditem.ListOfHaul.Sum(x => x.Total).ToString());

                    StringBuilder sttotal = new StringBuilder();
                    sttotal.Append("<tr>");
                    sttotal.Append("<td style='font-weight:bold;'>Hauls Total</td>");
                    sttotal.Append("<td>$" + jtditem.ListOfHaul.Sum(x => x.Total).ToString() + "</td>");
                    sttotal.Append("</tr>");
                    InvTotal = InvTotal + jtditem.ListOfHaul.Sum(x => x.Total);

                    FTHtml = FTHtml.Replace("{HaulsTotal}", sttotal.ToString());
                    FTHtml = FTHtml.Replace("{FtHauls}", commonhtmlFileContent);
                }
                else
                {
                    FTHtml = FTHtml.Replace("{HaulsTotal}", "");
                    FTHtml = FTHtml.Replace("{FtHauls}", "");
                }

                if (jtditem.ListOfService.Count() > 0)
                {
                    string commonhtmlFileContent = string.Empty;

                    using (System.IO.StreamReader file = new System.IO.StreamReader(CommonTemplatesPath))
                        commonhtmlFileContent = file.ReadToEnd();

                    commonhtmlFileContent = commonhtmlFileContent.Replace("{TitleName}", "Services");

                    StringBuilder stlequ = new StringBuilder();

                    foreach (var item in jtditem.ListOfService)
                    {
                        stlequ.Append("<tr>");
                        stlequ.Append("<td>" + item.Name + "</td>");
                        stlequ.Append("<td style='text-align:center;'>" + item.RateType + "</td>");
                        stlequ.Append("<td style='text-align:center;'>" + item.Qty + "</td>");
                        stlequ.Append("<td style='text-align:right;'>" + item.Rate + "</td>");
                        stlequ.Append("<td style='text-align:right;'>" + item.Total + "</td>");
                        stlequ.Append("</tr>");
                    }

                    commonhtmlFileContent = commonhtmlFileContent.Replace("{tbody}", stlequ.ToString());
                    commonhtmlFileContent = commonhtmlFileContent.Replace("{Total}", jtditem.ListOfService.Sum(x => x.Total).ToString());

                    StringBuilder sttotal = new StringBuilder();
                    sttotal.Append("<tr>");
                    sttotal.Append("<td style='font-weight:bold;'>Services Total</td>");
                    sttotal.Append("<td>$" + jtditem.ListOfService.Sum(x => x.Total).ToString() + "</td>");
                    sttotal.Append("</tr>");
                    InvTotal = InvTotal + jtditem.ListOfService.Sum(x => x.Total);

                    FTHtml = FTHtml.Replace("{ServicesTotal}", sttotal.ToString());
                    FTHtml = FTHtml.Replace("{FtServicesl}", commonhtmlFileContent);
                }
                else
                {
                    FTHtml = FTHtml.Replace("{ServicesTotal}", "");
                    FTHtml = FTHtml.Replace("{FtServicesl}", "");
                }

                if (jtditem.ListOfMaterial.Count() > 0)
                {
                    string commonhtmlFileContent = string.Empty;

                    using (System.IO.StreamReader file = new System.IO.StreamReader(CommonTemplatesPath))
                        commonhtmlFileContent = file.ReadToEnd();

                    commonhtmlFileContent = commonhtmlFileContent.Replace("{TitleName}", "Materials");

                    StringBuilder stlequ = new StringBuilder();

                    foreach (var item in jtditem.ListOfMaterial)
                    {
                        stlequ.Append("<tr>");
                        stlequ.Append("<td>" + item.Name + "</td>");
                        stlequ.Append("<td style='text-align:center;'>" + item.RateType + "</td>");
                        stlequ.Append("<td style='text-align:center;'>" + item.Qty + "</td>");
                        stlequ.Append("<td style='text-align:right;'>" + item.Rate + "</td>");
                        stlequ.Append("<td style='text-align:right;'>" + item.Total + "</td>");
                        stlequ.Append("</tr>");
                    }

                    commonhtmlFileContent = commonhtmlFileContent.Replace("{tbody}", stlequ.ToString());
                    commonhtmlFileContent = commonhtmlFileContent.Replace("{Total}", jtditem.ListOfMaterial.Sum(x => x.Total).ToString());

                    StringBuilder sttotal = new StringBuilder();
                    sttotal.Append("<tr>");
                    sttotal.Append("<td style='font-weight:bold;'>Materials Total</td>");
                    sttotal.Append("<td>$" + jtditem.ListOfMaterial.Sum(x => x.Total).ToString() + "</td>");
                    sttotal.Append("</tr>");
                    InvTotal = InvTotal + jtditem.ListOfMaterial.Sum(x => x.Total);

                    FTHtml = FTHtml.Replace("{MaterialsTotal}", sttotal.ToString());
                    FTHtml = FTHtml.Replace("{FTMaterials}", commonhtmlFileContent);
                }
                else
                {
                    FTHtml = FTHtml.Replace("{MaterialsTotal}", "");
                    FTHtml = FTHtml.Replace("{FTMaterials}", "");
                }

                FTHtml = FTHtml.Replace("{InvoiceTotal}", InvTotal.ToString());
                FTHtml = FTHtml.Replace("{Description}", jtditem.Description);
                if (cnt != i)
                {
                    FTHtml.Append("<div style='page-break-after:always'>&nbsp;</div>");
                }
            }

            return FTHtml;
        }

        public async Task InvoicePDFwithJT(string FTHtml, Guid PrintWithTicketFileName)
        {
            #region Invocie Summary with FT PDF

            string imgSubFolder = "ProjectInvoice";

            var folderPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", imgSubFolder));
            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
            }

            if (FTHtml != string.Empty)
            {
                string FTfilename = "/" + PrintWithTicketFileName.ToString() + ".pdf";

                var renderer = new HtmlToPdf();
                renderer.PrintOptions = new PdfPrintOptions
                {
                    DPI = 300
                };
                var pdf = await renderer.RenderHtmlAsPdfAsync(FTHtml);

                byte[] FTpdf = pdf.BinaryData;

                System.IO.FileStream FTfiles = System.IO.File.Create(folderPath + FTfilename);
                FTfiles.Write(FTpdf, 0, FTpdf.Length);
                FTfiles.Close();
            }
            #endregion  Invocie Summary with FT PDF
        }

        #endregion

    }
}
