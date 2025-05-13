using Hangfire;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PugPdf.Core;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using SendGrid;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static Rogue.Common.Enums.PayrollEnums;
using Microsoft.Extensions.Options;

namespace Rogue.API.Repository
{
	public class JobTicketRepo : IJobTicketRepo
	{
		private readonly AppSettingsModel _options;
		public IHostEnvironment _hostingEnvironment;
		private readonly ILogger<JobTicketRepo> _logger;
		public RogueDbContext db;
		private readonly IEmailHelper _emailHelper;
		private IWebHostEnvironment _hostEnvironment;
		private readonly IEmailNoticeRecipientsRepo _emailNoticeRecipientsRepo;
		private readonly IConfiguration _configuration;
		private readonly ICommonRepo _CommonRepo;
		private readonly IApprovalsRequestsRepo _ApprovalsRequests;
		private readonly IQuickbookRepository _quickbookRepository;

		public JobTicketRepo(IOptions<AppSettingsModel> options, IHostEnvironment hostingEnvironment, ILogger<JobTicketRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailNoticeRecipientsRepo emailNoticeRecipientsRepo, IEmailHelper emailHelper, IConfiguration configuration, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, IQuickbookRepository quickbookRepository)
		{
			_options = options.Value;
			_hostingEnvironment = hostingEnvironment;
			_emailNoticeRecipientsRepo = emailNoticeRecipientsRepo;
			_hostEnvironment = environment;
			_logger = logger;
			db = _db;
			_emailHelper = emailHelper;
			_configuration = configuration;
			_CommonRepo = commonRepo;
			_ApprovalsRequests = approvalsRequests;
			_quickbookRepository = quickbookRepository;
		}

		public ApiResponseModel GetAllJobTicket(SearchRequestModel searchRequest)
		{
			try
			{
				SaveDoc doc = new SaveDoc();
				ApiResponseModel response = new ApiResponseModel();
				JobTicketListViewModelData jobTicketListViewModelData = new JobTicketListViewModelData();
				List<JobTicketListViewModel> model = new List<JobTicketListViewModel>();
				db.LoadStoredProc("dbo.SP_Datatable_JobTicket")
					.WithSqlParam("IsApprovedTickets", searchRequest.IsApprovedTickets == (int)ApprovedStatusEnum.Rejected ? (int)ApprovedStatusEnum.Rejected : -1)
					.WithSqlParam("UserId", searchRequest.UserId)
				   .ExecuteStoredProc((handler) =>
				   {
					   model = handler.ReadToList<JobTicketListViewModel>().ToList();
				   });
				IQueryable<JobTicketListViewModel> jobTicketListViewModel = model.AsQueryable<JobTicketListViewModel>();
				if (!string.IsNullOrEmpty(searchRequest.searchText))
				{
					string searchTextLower = searchRequest.searchText.ToLower();
					jobTicketListViewModel = jobTicketListViewModel.Where(e => e.CustomerName.ToLower().Contains(searchTextLower) || (e.InvoiceNo.ToString().Contains(searchTextLower)) ||
								e.CreatedByName.ToLower().Contains(searchTextLower) || (e.SupervisorName != null && e.SupervisorName.ToLower().Contains(searchTextLower)) ||
								e.LeaseLocationName.ToLower().Contains(searchTextLower) || (e.AFENumber != null && e.AFENumber.ToLower().Contains(searchTextLower)) ||
								e.JobTicketNo.ToLower().Contains(searchTextLower) || e.InvoiceTotal.ToString().Contains(searchTextLower) ||
								(e.BilingTypeName != null && e.BilingTypeName.ToLower().Contains(searchTextLower)) ||
								(e.SupervisorName != null && e.SupervisorName.ToLower().Contains(searchTextLower)) ||
								(e.JobClassTypeName != null && e.JobClassTypeName.ToLower().Contains(searchTextLower)));
				}
				if (searchRequest.request.Filters.Count() > 0)
				{
					jobTicketListViewModel = jobTicketListViewModel.ApplyFiltering(searchRequest.request.Filters);
					jobTicketListViewModelData.Total = jobTicketListViewModel.Count();
					jobTicketListViewModel = jobTicketListViewModel.ApplySorting(searchRequest.request.Sorts);
					jobTicketListViewModel = jobTicketListViewModel
					   .OrderBy(order => order.ApprovedStatus != (int)ApprovedStatusEnum.Pending);
					jobTicketListViewModel = jobTicketListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
					jobTicketListViewModelData.Data = jobTicketListViewModel.ToList();
				}
				else
				{
					//jobTicketListViewModelData.Total = jobTicketListViewModel.Where(x => x.ApprovedStatus == searchRequest.IsApprovedTickets).Count();
					jobTicketListViewModel = jobTicketListViewModel.ApplyFiltering(searchRequest.request.Filters);
					jobTicketListViewModel = jobTicketListViewModel.ApplySorting(searchRequest.request.Sorts);
					jobTicketListViewModel = jobTicketListViewModel
			 .OrderBy(order => order.ApprovedStatus != (int)ApprovedStatusEnum.Pending);
					jobTicketListViewModel = jobTicketListViewModel.Where(x => x.ApprovedStatus == searchRequest.IsApprovedTickets || searchRequest.IsApprovedTickets == -1);
					jobTicketListViewModelData.Total = jobTicketListViewModel.Count();
					jobTicketListViewModel = jobTicketListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
					jobTicketListViewModelData.Data = jobTicketListViewModel.ToList();
					//jobTicketListViewModelData.Data = jobTicketListViewModel.Where(x => x.ApprovedStatus == searchRequest.IsApprovedTickets || searchRequest.IsApprovedTickets == -1).ToList();
				}
				foreach (var item in jobTicketListViewModelData.Data)
				{
					item.JobTicketFile = !string.IsNullOrWhiteSpace(item.JobTicketFile) ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(item.JobTicketFile, ImageTypeEnum.JobTicketFile) : "";
				}
				response.Data = jobTicketListViewModelData;
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllJobTicket - {ex}");
				return null;
			}
		}

		public ApiResponseModel GetAllApprovedJobTicket(SearchRequestModel searchRequest)
		{
			try
			{
				SaveDoc doc = new SaveDoc();
				ApiResponseModel response = new ApiResponseModel();
				JobTicketListViewModelData jobTicketListViewModelData = new JobTicketListViewModelData();
				List<JobTicketListViewModel> model = new List<JobTicketListViewModel>();
				db.LoadStoredProc("dbo.SP_Datatable_JobTicket")
					.WithSqlParam("IsApprovedTickets", 2)
					.WithSqlParam("UserId", searchRequest.UserId)
				   .ExecuteStoredProc((handler) =>
				   {
					   model = handler.ReadToList<JobTicketListViewModel>().ToList();
				   });
				IQueryable<JobTicketListViewModel> jobTicketListViewModel = model.Where(p => string.IsNullOrWhiteSpace(p.InvoiceNos)).AsQueryable<JobTicketListViewModel>();
				if (!string.IsNullOrEmpty(searchRequest.searchText))
				{
					string searchTextLower = searchRequest.searchText.ToLower();
					jobTicketListViewModel = jobTicketListViewModel.Where(e => e.CustomerName.ToLower().Contains(searchTextLower) || (e.InvoiceNo != null && e.InvoiceNo.ToString().Contains(searchTextLower)) ||
								e.CreatedByName.ToLower().Contains(searchTextLower) || (e.SupervisorName != null && e.SupervisorName.ToLower().Contains(searchTextLower)) ||
								e.LeaseLocationName.ToLower().Contains(searchTextLower) || (e.AFENumber != null && e.AFENumber.ToLower().Contains(searchTextLower)) ||
								e.JobTicketNo.ToLower().Contains(searchTextLower) || e.InvoiceTotal.ToString().Contains(searchTextLower) ||
								(e.BilingTypeName != null && e.BilingTypeName.ToLower().Contains(searchTextLower)) ||
								(e.JobClassTypeName != null && e.JobClassTypeName.ToLower().Contains(searchTextLower)));
				}

				jobTicketListViewModel = jobTicketListViewModel.ApplyFiltering(searchRequest.request.Filters);
				jobTicketListViewModelData.Total = jobTicketListViewModel.Count();
				jobTicketListViewModel = jobTicketListViewModel.ApplySorting(searchRequest.request.Sorts);
				jobTicketListViewModel = jobTicketListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
				jobTicketListViewModelData.Data = jobTicketListViewModel.ToList();
				foreach (var item in jobTicketListViewModelData.Data)
				{
					item.JobTicketFile = !string.IsNullOrWhiteSpace(item.JobTicketFile) ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(item.JobTicketFile, ImageTypeEnum.JobTicketFile) : "";
				}
				response.Data = jobTicketListViewModelData;
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllApprovedJobTicket - {ex}");
				return null;
			}
		}
		public ApiResponseModel GetJobTicket(string jobTicketId, Guid currentUserId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				SaveDoc doc = new SaveDoc();
				db.Database.SetCommandTimeout(6000);

				var jt = db.JobTicket.FirstOrDefault(j => j.JobTicketId.ToString() == jobTicketId);

				if (jt == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					return response;
				}

				var itemClassIdList = string.IsNullOrEmpty(jt.ItemClassIds)
					? new List<long>()
					: jt.ItemClassIds.Split(',').Select(long.Parse).ToList();

				var jobTicket = new JobTicketViewModel
				{
					JobTicketId = jt.JobTicketId,
					JobTicketNo = jt.JobTicketNo,
					JobDate = jt.JobDate,
					CustomerId = jt.CustomerId,
					BillingTypeId = jt.BillingTypeId,
					AFENumber = jt.AFENumber,
					SupervisorId = jt.SupervisorId,
					CustomerForemanId = jt.CustomerForemanId,
					JobClassTypeId = jt.JobClassTypeId,
					LeaseLocationId = jt.LeaseLocationId,
					BranchLocationId = jt.BranchLocationId,
					Description = jt.Description,
					ApprovedBy = jt.ApprovedBy,
					ApprovedStatus = jt.ApprovedStatus,
					RejectReason = jt.RejectReason,
					TaxPercentage = jt.TaxPercentage,
					CreatedBy = jt.CreatedBy,
					CreatedDate = jt.CreatedDate,
					UpdatedBy = jt.UpdatedBy,
					UpdatedDate = jt.UpdatedDate,
					ProjectId = jt.ProjectId,
					ProjectBidClassId = jt.BidClassId,
					ProjectBidItemId = jt.BidItemId,
					CustomerSalesTaxTypeId = jt.CustomerSalesTaxTypeId,
					CustomTaxRatesId = jt.CustomTaxRatesId,
					ChangeOrderId = jt.ChangeOrderRequestId,
					SubCustomerId = jt.SubCustomerId,
					ItemClassIds = itemClassIdList,
					ItemClassId = itemClassIdList.FirstOrDefault(),
					SelectedItemClassId = null // set if needed
				};

				if (db.JobTicketDocuments.Any(c => c.JobTicketId.ToString() == jobTicketId))
				{
					string domainURL = _options.BaseAPIURL;
					jobTicket.JobTicketDocumentsViewModels = (from pod in db.JobTicketDocuments
															  where pod.JobTicketId.ToString() == jobTicketId
															  select new JobTicketDocumentsViewModel()
															  {
																  DocumentId = pod.DocumentId,
																  JobTicketId = pod.JobTicketId,
																  FileName = pod.FileName,
																  DisplayName = pod.DisplayName,
																  Latitude = pod.Latitude,
																  Longitude = pod.Longitude,
																  ImageFullPath = domainURL + doc.GetImageURL(pod.FileName, ImageTypeEnum.JobTicketDocuments),
																  CreatedBy = db.Users.Where(c => c.ID.ToString() == pod.CreatedBy).Select(c => c.FirstName + " " + c.LastName).FirstOrDefault() ?? "",
																  CreatedOn = pod.CreatedDate
															  }).ToList();
				}

				var customerPriceSheetId = db.CustomerPriceSheet
					.Where(p => p.Status == (int)StatusEnum.Active && p.CustomerId == jobTicket.CustomerId)
					.Select(p => (Guid?)p.CustomerPriceSheetId).FirstOrDefault();

				var isMarkupDisable = false;
				if (jobTicket.ProjectId.HasValue && jobTicket.ProjectId != Guid.Empty)
				{
					isMarkupDisable = db.Project
						.Where(p => p.ProjectId == jobTicket.ProjectId)
						.Select(p => p.IsRateFromMarkup)
						.FirstOrDefault();
				}

				LoadPreviousAndNextRecords(jobTicket);
				jobTicket.ListOfClass = LoadItemClasses(jobTicket.BranchLocationId);
				jobTicket.JobTicketEmployeeDetailViewModels = LoadJobTicketEmployeeDetails(jobTicket, isMarkupDisable, customerPriceSheetId);
				jobTicket.JobTicketFleetDetailViewModels = LoadFleetDetails(jobTicket, currentUserId, customerPriceSheetId, isMarkupDisable);
				jobTicket.JobTicketEquipmentsDetailViewModels = LoadEquipmentDetails(jobTicket, currentUserId, customerPriceSheetId, isMarkupDisable);
				jobTicket.JobTicketHaulDetailViewModels = LoadHaulDetails(jobTicket, currentUserId, customerPriceSheetId, isMarkupDisable);
				jobTicket.JobTicketServiceDetailViewModels = LoadServiceDetails(jobTicket, currentUserId, customerPriceSheetId, isMarkupDisable);
				jobTicket.JobTicketMaterialDetailViewModels = LoadMaterialDetails(jobTicket, currentUserId, customerPriceSheetId, isMarkupDisable);
				jobTicket.JobTicketHistoryViewModels = LoadHistory(jobTicket.JobTicketId);
				jobTicket.ListOfCustomTaxRates = LoadCustomTaxRates(jobTicket.CustomerSalesTaxTypeId);
				jobTicket.ListOfCustomer = LoadCustomers(jobTicket.BranchLocationId);
				jobTicket.ListOfSubCustomer = GetSubCustomersByParent(jt.CustomerId);
				jobTicket.ListOfLeaselocations = LoadLeaseLocations(jobTicket.CustomerId);
				jobTicket.ListOfBilingType = LoadBillingTypes(jobTicket.JobClassTypeId);
				LoadEmployeeDropDowns(jobTicket);
				jobTicket.ListOfSupervisor = LoadSupervisors(jobTicket.BranchLocationId);
				jobTicket.ListOfJobClassType = LoadJobClassTypes(jobTicket.BranchLocationId);
				jobTicket.ListOfCustomerForeman = LoadCustomerForemen(jobTicket.CustomerId);
				jobTicket.ListOfBranchLocation = LoadBranchLocations();
				jobTicket.ListOfProjects = LoadProjects();
				jobTicket.ListChangeOrderRequest = LoadChangeOrderRequests(jobTicket.ProjectId);
				LoadBidClassAndItems(jobTicket);

				response.Data = jobTicket;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetJobTicket - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}
		public ApiResponseModel SaveJobTicket(JobTicketViewModel request, string changesMadeBy, string currentUserId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				using IDbContextTransaction transaction = db.Database.BeginTransaction();
				try
				{
					Guid parsedUserId;
					var PrintFileName = Guid.NewGuid();
					SaveDoc doc = new SaveDoc();
					#region Default Save/Edit Functionality For One JT Entry

					#region Check EMP Payroll Set or not
					////if(request.JobTicketEmployeeDetailViewModels.Count > 0)
					////{
					////    foreach (var item in request.JobTicketEmployeeDetailViewModels)
					////    {
					////        var checkuser = db.UserPayrollSetting.FirstOrDefault(r => r.UserId == item.EmployeeId);
					////        if(checkuser == null)
					////        {
					////            var emapname = db.Users.FirstOrDefault(r=>r.ID ==item.EmployeeId);

					////            response.Message = $"This user '{emapname.FirstName +" "+emapname.LastName}' payroll setting not found.";
					////            response.Code = (int)HttpStatusCode.BadRequest;
					////            return response;
					////        }
					////    }
					////}
					#endregion
					if (request.ItemClassId != 0 && request.ItemClassIds == null)
					{
						request.ItemClassIds = new List<long>();
						request.ItemClassIds.Add(request.ItemClassId);
					}
					#region Hours Conflicts Error With Clock In Clock Out

					foreach (var item in request.JobTicketEmployeeDetailViewModels)
					{
						var clockInClockOutEmployee = (from ce in db.EmployeeClockInClockOut
													   join e in db.Employee on ce.EmployeeId equals e.ID into aa
													   from e in aa.DefaultIfEmpty()
													   where ce.Status != (int)StatusEnum.Deleted && ce.JobDate.Date == request.JobDate.Date && ce.EmployeeId == item.EmployeeId
													   && ((item.Endtime != null && ce.StartTime < DateTime.Parse(item.Endtime).TimeOfDay) && (item.Starttime != null && ce.EndTime > DateTime.Parse(item.Starttime).TimeOfDay))
													   select new
													   {
														   Id = ce.Id,
														   EmployeeName = e.FirstName + " " + e.LastName
													   }).FirstOrDefault();

						if (clockInClockOutEmployee != null && Convert.ToInt64(clockInClockOutEmployee.Id) > 0)
						{
							response.Message = $"Hours entered for user '{clockInClockOutEmployee.EmployeeName}' conflicts with Clock-In / Clock-Out entry";
							response.Code = (int)HttpStatusCode.BadRequest;
							return response;
						}
					}

					#endregion

					#region If AFENumber Not Exist Then Insert In AFEnumber
					bool isMarkupProject = false;
					if (request.ProjectId != null)
					{
						isMarkupProject = db.Project.FirstOrDefault(p => p.ProjectId == request.ProjectId).IsRateFromMarkup;
					}
					AFENumber aFENumber;
					if (!string.IsNullOrEmpty(request.AFENumber))//Update
					{
						aFENumber = db.AFENumber.FirstOrDefault(p => p.CustomerId == request.CustomerId && p.LeaseLocationId == request.LeaseLocationId);
						if (aFENumber == null)
						{
							aFENumber = new AFENumber
							{
								AFENumberId = Guid.NewGuid(),
								CreatedBy = (request.CreatedBy == Guid.Empty && Guid.TryParse(currentUserId, out parsedUserId))
											 ? parsedUserId : request.CreatedBy,
								CreatedDate = (request.CreatedDate < new DateTime(1753, 1, 1)) ? DateTime.Now : request.CreatedDate,
								Status = (int)StatusEnum.Active,
								AFENumberOrAFEProperty = request.AFENumber,
								CustomerId = request.CustomerId,
								LeaseLocationId = request.LeaseLocationId,
								Note = request.Description,
								ApprovedStatus = (int)ApprovedStatusEnum.Pending
							};
							db.AFENumber.Add(aFENumber);
						}
						else
						{
							aFENumber.AFENumberOrAFEProperty = request.AFENumber;
							aFENumber.UpdatedBy = (request.UpdatedBy == Guid.Empty && Guid.TryParse(currentUserId, out parsedUserId))
											 ? parsedUserId : request.UpdatedBy;
							aFENumber.UpdatedDate = (request.UpdatedDate < new DateTime(1753, 1, 1)) ? DateTime.Now : request.UpdatedDate;
							db.Entry(aFENumber).State = EntityState.Modified;
						}
					}
					db.SaveChanges();

					#endregion

					string actionForHistory = "";
					decimal jobTicketTotalAmount = 0, totalJobTicketTax = 0;
					JobTicket jobTicket;
					if (request.JobTicketId != Guid.Empty)//Update
					{
						jobTicket = db.JobTicket.FirstOrDefault(p => p.JobTicketId == request.JobTicketId);
						if (!string.IsNullOrEmpty(jobTicket.JobTicketPdf))
						{
							doc.DeleteImage(jobTicket.JobTicketPdf, ImageTypeEnum.JobTicketFile, _hostEnvironment);
						}
						jobTicket.UpdatedBy = request.UpdatedBy;
						jobTicket.UpdatedDate = request.UpdatedDate;
						#region Delete JobTicketDocuments

						var oldJobTicketDocumentList = db.JobTicketDocuments.Where(p => p.JobTicketId == jobTicket.JobTicketId);
						List<JobTicketDocuments> deleteJobTicketDocumentList = new List<JobTicketDocuments>();
						if (request.JobTicketDocumentsViewModels == null)
						{
							deleteJobTicketDocumentList = oldJobTicketDocumentList.ToList();
						}
						else
						{
							var newDetailsDocIds = request.JobTicketDocumentsViewModels.Select(p => p.DocumentId).ToList();
							deleteJobTicketDocumentList = oldJobTicketDocumentList.Where(p => !newDetailsDocIds.Any(u => u == p.DocumentId)).ToList();
						}
						if (deleteJobTicketDocumentList != null && deleteJobTicketDocumentList.Count > 0)
						{
							#region Remove Images Deleted By User

							List<string> deletedlist = new List<string>();
							foreach (var item in deleteJobTicketDocumentList)
							{
								deletedlist.Add(item.FileName);
							}
							doc.DeleteImages(deletedlist, ImageTypeEnum.JobTicketDocuments, _hostingEnvironment);

							#endregion

							db.JobTicketDocuments.RemoveRange(deleteJobTicketDocumentList);
						}

						#region Add New JobTicketDocuments
						if (request.JobTicketDocumentsViewModels != null)
						{
							foreach (JobTicketDocumentsViewModel item in request.JobTicketDocumentsViewModels)
							{
								if (item.file != null && !String.IsNullOrEmpty(item.DocumentId.ToString()))
								{
									using (MemoryStream ms = new MemoryStream())
									{
										item.file.CopyTo(ms);
										byte[] fileBytes = ms.ToArray();
										string base64 = Convert.ToBase64String(fileBytes);
										item.ImageBase64 = base64;
									}

									string name = Guid.NewGuid().ToString();
									string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.JobTicketDocuments, name, _hostingEnvironment, ImageSendType.Base64);

									JobTicketDocuments jobTicketDocuments = new JobTicketDocuments()
									{
										JobTicketId = jobTicket.JobTicketId,
										FileName = savedImageName,
										DisplayName = item.DisplayName,
										Latitude = item.Latitude,
										Longitude = item.Longitude,
										CreatedDate = (request.CreatedDate < new DateTime(1753, 1, 1)) ? DateTime.UtcNow : request.CreatedDate,
										CreatedBy = item.CreatedBy
									};
									db.JobTicketDocuments.Add(jobTicketDocuments);
								}
								else if (!string.IsNullOrEmpty(item.DisplayName))
								{
									var documentInfo = db.JobTicketDocuments.Where(c => c.DocumentId == item.DocumentId).FirstOrDefault();
									if (item.DisplayName != documentInfo.DisplayName)
									{
										documentInfo.DisplayName = item.DisplayName;
									}
								}
							}
							#endregion

							db.SaveChanges();
							db.Entry(jobTicket).State = EntityState.Modified;
							#endregion
							actionForHistory = CommonString.Edited;

						}
					}
					else //Insert
					{
						//long jobTicketNo = 0;
						//SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
						//jobTicketNo = CommonMethods.ExtractNumbers(seriesNo.JobTicketNo);
						//seriesNo.JobTicketNo = seriesNo.JobTicketNo.Replace(jobTicketNo.ToString(), "") + (jobTicketNo + 1);
						//db.Entry(seriesNo).State = EntityState.Modified;
						//request.JobTicketNo = seriesNo.JobTicketNo;

						jobTicket = new JobTicket
						{

							JobTicketId = Guid.NewGuid(),
							CreatedBy = request.CreatedBy,
							CreatedDate = request.CreatedDate,
							JobTicketNo = request.JobTicketNo
						};
						db.JobTicket.Add(jobTicket);

						#region Update Series No

						SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
						seriesNo.JobTicketNo = jobTicket.JobTicketNo;
						db.Entry(seriesNo).State = EntityState.Modified;

						#endregion

						#region  Save JobTicketDocuments
						if (request.JobTicketDocumentsViewModels != null)
						{
							foreach (JobTicketDocumentsViewModel item in request.JobTicketDocumentsViewModels)
							{
								if (item.file != null && !String.IsNullOrEmpty(item.DocumentId.ToString()))
								{
									MemoryStream ms = new MemoryStream();
									item.file.CopyTo(ms);
									byte[] fileBytes = ms.ToArray();
									string base64 = Convert.ToBase64String(fileBytes);
									item.ImageBase64 = base64;
									ms.Dispose();

									string name = Guid.NewGuid().ToString();
									string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.JobTicketDocuments, name, _hostingEnvironment, ImageSendType.Base64);

									JobTicketDocuments jobTicketDocuments = new JobTicketDocuments()
									{
										JobTicketId = jobTicket.JobTicketId,
										FileName = savedImageName,
										DisplayName = item.DisplayName,
										Latitude = item.Latitude,
										Longitude = item.Longitude,
										CreatedDate = (request.CreatedDate < new DateTime(1753, 1, 1)) ? DateTime.UtcNow : request.CreatedDate,
										CreatedBy = item.CreatedBy
									};
									db.JobTicketDocuments.Add(jobTicketDocuments);
								}
							}
						}
						#endregion

						actionForHistory = CommonString.Added;
					}
					jobTicket.JobTicketPdf = PrintFileName.ToString() + ".pdf";
					jobTicket.CustomerId = request.CustomerId;
					jobTicket.SubCustomerId = request.SubCustomerId;
					jobTicket.JobDate = request.JobDate;
					jobTicket.BillingTypeId = request.BillingTypeId;
					jobTicket.AFENumber = request.AFENumber;
					jobTicket.SupervisorId = request.SupervisorId;
					jobTicket.CustomerForemanId = request.CustomerForemanId;
					jobTicket.JobClassTypeId = request.JobClassTypeId;
					jobTicket.LeaseLocationId = request.LeaseLocationId;
					jobTicket.BranchLocationId = request.BranchLocationId;
					jobTicket.Description = request.Description;
					if (request.IsSaveAsDraft)
						jobTicket.ApprovedStatus = (int)ApprovedStatusEnum.Draft;
					else
						jobTicket.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
					jobTicket.ApprovedBy = request.ApprovedBy;
					jobTicket.RejectReason = request.RejectReason;
					jobTicket.ProjectId = request.ProjectId;
					jobTicket.BidClassId = request.ProjectBidClassId;
					jobTicket.BidItemId = request.ProjectBidItemId;
					if (request.ProjectId != Guid.Empty && request.ChangeOrderId == null && request.ChangeOrderId == Guid.Empty && request.ProjectBidItemId != null && request.ProjectBidItemId != Guid.Empty)
					{
						jobTicket.TotalQuoteAmount = db.ProjectBidItemDetail.FirstOrDefault(p => p.ProjectId == request.ProjectId && p.BidClassId == request.ProjectBidClassId && p.BidItemId == request.ProjectBidItemId).TotalPrice;
					}
					else if (request.ProjectId != Guid.Empty && request.ChangeOrderId != null && request.ChangeOrderId != Guid.Empty && request.ProjectBidItemId != null && request.ProjectBidItemId != Guid.Empty)
					{
						jobTicket.TotalQuoteAmount = db.ChangeOrderBidItemDetail.FirstOrDefault(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.BidClassId == request.ProjectBidClassId && p.BidItemId == request.ProjectBidItemId).TotalPrice;
					}
					else
					{
						jobTicket.TotalQuoteAmount = 0;
					}
					jobTicket.TaxPercentage = request.TaxPercentage;
					jobTicket.CustomerSalesTaxTypeId = request.CustomerSalesTaxTypeId;
					jobTicket.CustomTaxRatesId = request.CustomTaxRatesId;
					jobTicket.ChangeOrderRequestId = request.ChangeOrderId;
					db.SaveChanges();
					// Extract ItemClassIds from all tab detail viewmodels
					request.ItemClassIds = new List<long>();
					if (request.JobTicketEmployeeDetailViewModels != null)
					{
						request.ItemClassIds.AddRange(request.JobTicketEmployeeDetailViewModels
							.Where(x => x.ItemClassId.HasValue)
							.Select(x => x.ItemClassId.Value));
					}
					if (request.JobTicketEquipmentsDetailViewModels != null)
					{
						request.ItemClassIds.AddRange(request.JobTicketEquipmentsDetailViewModels
							.Where(x => x.ItemClassId.HasValue)
							.Select(x => x.ItemClassId.Value));
					}
					if (request.JobTicketEquipmentsDetailViewModels != null)
					{
						request.ItemClassIds.AddRange(request.JobTicketEquipmentsDetailViewModels
							.Where(x => x.ItemClassId.HasValue)
							.Select(x => x.ItemClassId.Value));
					}
					if (request.JobTicketFleetDetailViewModels != null)
					{
						request.ItemClassIds.AddRange(request.JobTicketFleetDetailViewModels
							.Where(x => x.ItemClassId.HasValue)
							.Select(x => x.ItemClassId.Value));
					}
					if (request.JobTicketHaulDetailViewModels != null)
					{
						request.ItemClassIds.AddRange(request.JobTicketHaulDetailViewModels
							.Where(x => x.ItemClassId.HasValue)
							.Select(x => x.ItemClassId.Value));
					}
					if (request.JobTicketServiceDetailViewModels != null)
					{
						request.ItemClassIds.AddRange(request.JobTicketServiceDetailViewModels
							.Where(x => x.ItemClassId.HasValue)
							.Select(x => x.ItemClassId.Value));
					}
					if (request.JobTicketMaterialDetailViewModels != null)
					{
						request.ItemClassIds.AddRange(request.JobTicketMaterialDetailViewModels
							.Where(x => x.ItemClassId.HasValue)
							.Select(x => x.ItemClassId.Value));
					}

					// Keep only distinct ItemClassIds
					jobTicket.ItemClassIds = request.ItemClassIdsHeader;



					if (request.JobTicketId != Guid.Empty) //Update
					{
						List<JobTicketItemCategoryToMapping> oldJobTicketItemCategoryToMapping = db.JobTicketItemCategoryToMapping.Where(p => p.JobTicketId == jobTicket.JobTicketId).ToList();
						if (oldJobTicketItemCategoryToMapping != null && oldJobTicketItemCategoryToMapping.Count > 0)
						{
							db.JobTicketItemCategoryToMapping.RemoveRange(oldJobTicketItemCategoryToMapping);
						}

						List<JobTicketItemCategoryToMapping> jobTicketItemCategoryToMappings = request.ItemClassIds.Select(p => new JobTicketItemCategoryToMapping
						{
							Id = Guid.NewGuid(),
							JobTicketId = jobTicket.JobTicketId,
							ItemCategoryId = p,
							UpdatedDate = request.UpdatedDate
						}).ToList();
						if (jobTicketItemCategoryToMappings != null && jobTicketItemCategoryToMappings.Count > 0)
						{
							db.JobTicketItemCategoryToMapping.AddRange(jobTicketItemCategoryToMappings);
						}

						List<JobTicketsPOMapping> oldJobTIcketsPOMapping = db.JobTicketsPOMapping.Where(p => p.JobTicketId == jobTicket.JobTicketId).ToList();
						if (oldJobTIcketsPOMapping != null && oldJobTIcketsPOMapping.Count > 0)
						{
							db.JobTicketsPOMapping.RemoveRange(oldJobTIcketsPOMapping);
						}

						#region Delete Old deleted records In Employee Tab
						List<JobTicketEmployeeDetail> oldEmployeeDetails = db.JobTicketEmployeeDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).ToList();
						List<long> newEmployeeDetailsIds = request.JobTicketEmployeeDetailViewModels.Select(p => p.Id).ToList();
						List<JobTicketEmployeeDetail> deleteEmployeeDetailList = oldEmployeeDetails.Where(p => !newEmployeeDetailsIds.Any(u => u == p.Id)).ToList();
						if (deleteEmployeeDetailList != null && deleteEmployeeDetailList.Count > 0)
						{
							db.JobTicketEmployeeDetail.RemoveRange(deleteEmployeeDetailList);
						}

						List<JobTicketEmployeeHoursMapping> oldEmployeeHoursDetails = db.JobTicketEmployeeHoursMapping.Where(p => p.JobTicketId == jobTicket.JobTicketId).ToList();
						List<JobTicketEmployeeHoursMapping> deleteEmployeeHoursDetailList = oldEmployeeHoursDetails.Where(p => !newEmployeeDetailsIds.Any(u => u == p.JobTicketEmployeeDetailId)).ToList();
						if (deleteEmployeeHoursDetailList != null && deleteEmployeeHoursDetailList.Count > 0)
						{
							db.JobTicketEmployeeHoursMapping.RemoveRange(deleteEmployeeHoursDetailList);
						}
						#endregion

						#region Update Record in Employee Tab 

						List<long> oldEmployeeIds = oldEmployeeDetails.Select(p => p.Id).ToList();
						List<JobTicketEmployeeDetailViewModel> updatedEmployees = request.JobTicketEmployeeDetailViewModels.Where(p => p.Id != 0 & oldEmployeeIds.Contains(p.Id)).ToList();
						foreach (var item in updatedEmployees)
						{
							var updateEmployee = db.JobTicketEmployeeDetail.FirstOrDefault(p => p.Id == item.Id);
							if (updateEmployee != null)
							{
								updateEmployee.JobTicketId = jobTicket.JobTicketId;
								updateEmployee.EmployeeId = item.EmployeeId;
								updateEmployee.EmployeeTitleName = item.EmployeeTitleName;
								updateEmployee.Hours = item.Hours;
								updateEmployee.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
								updateEmployee.Rate = item.Rate;
								updateEmployee.IsTaxApply = item.IsTaxApply;
								updateEmployee.TaxAmount = item.TaxAmount;
								updateEmployee.Amount = item.IsTaxApply == true ? item.Hours * item.Rate + item.TaxAmount : item.Hours * item.Rate;
								updateEmployee.EmployeeTitleId = item.IsPrediem == false && (item.MileageRequestId == null || item.MileageRequestId == Guid.Empty) ? item.EmployeeTitleId : Guid.Empty;
								updateEmployee.PerDiemRequestId = item.IsPrediem == true && (item.MileageRequestId == null || item.MileageRequestId == Guid.Empty) ? item.EmployeeTitleId : Guid.Empty;
								updateEmployee.MileageRequestId = item.MileageRequestId != Guid.Empty ? item.MileageRequestId : Guid.Empty;
								updateEmployee.Starttime = item.Starttime != null ? DateTime.Parse(item.Starttime).TimeOfDay : (TimeSpan?)null;
								updateEmployee.Endtime = item.Endtime != null ? DateTime.Parse(item.Endtime).TimeOfDay : (TimeSpan?)null;
								updateEmployee.Note = item.Note;
								updateEmployee.RefId = item.RefId;
								updateEmployee.UpdatedDate = request.UpdatedDate;
								updateEmployee.IsOverTime = item.IsOverTime;
								updateEmployee.ItemClassId = item.ItemClassId;

							}
						}

						if (isMarkupProject)
						{
							foreach (var item in updatedEmployees)
							{
								var updateEmployeeHours = db.JobTicketEmployeeHoursMapping.FirstOrDefault(p => p.JobTicketEmployeeDetailId == item.Id && p.EmployeeId == item.EmployeeId && p.JobTicketId == request.JobTicketId);
								if (updateEmployeeHours != null)
								{
									var uomId = (from uomcv in db.UOMforCustomerAndVendor
													 //where (uomcv.UnitOfMeasureName.ToLower() == "hourly" || uomcv.UnitOfMeasureName.ToLower() == "daily")
												 where (uomcv.UnitOfMeasureName.ToLower() == "hourly")
												 && uomcv.Status == (int)StatusEnum.Active
												 && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
												 && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
												 && uomcv.Id == item.UOMforCustomerAndVendorId
												 select new
												 {
													 Id = uomcv.Id,
													 UOM = uomcv.UnitOfMeasureName
												 }).FirstOrDefault();
									if (uomId != null)
									{
										if (uomId.Id != null)
										{
											if (uomId.Id != Guid.Empty)
											{
												var employeePayScheduleId = db.EmployeePayrollSetting.FirstOrDefault(p => p.EmployeeId == item.EmployeeId);
												if (employeePayScheduleId.PayScheduleId != Guid.Empty)
												{
													var paySchedule = db.PaySchedule.Where(p => p.PayScheduleId == employeePayScheduleId.PayScheduleId).FirstOrDefault();
													if (paySchedule != null)
													{
														var payScheduleDetailId = (from p in db.PayScheduleDetail
																				   where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= jobTicket.JobDate && p.PayScheduleEndDate >= jobTicket.JobDate)
																				   orderby p.PayScheduleStartDate descending
																				   select new
																				   {
																					   p.Id
																				   }).FirstOrDefault();
														if (payScheduleDetailId != null)
														{
															if (uomId.UOM.ToLower() == "hourly")
															{
																updateEmployeeHours.Hours = item.Hours;
																updateEmployeeHours.ModuleCreateDate = request.JobDate;
																updateEmployeeHours.CreatedDate = DateTime.Now;
																updateEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
															}
															else
															{
																updateEmployeeHours.Hours = employeePayScheduleId.NoOfHoursDay.Value;
																updateEmployeeHours.ModuleCreateDate = request.JobDate;
																updateEmployeeHours.CreatedDate = DateTime.Now;
																updateEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
															}
															db.JobTicketEmployeeHoursMapping.Update(updateEmployeeHours);
														}
													}
												}
											}
										}
									}
								}
							}
						}
						else
						{
							foreach (var item in updatedEmployees)
							{
								var updateEmployeeHours = db.JobTicketEmployeeHoursMapping.FirstOrDefault(p => p.JobTicketEmployeeDetailId == item.Id && p.EmployeeId == item.EmployeeId && p.JobTicketId == request.JobTicketId);
								if (updateEmployeeHours != null)
								{
									db.JobTicketEmployeeHoursMapping.Remove(updateEmployeeHours);
								}
							}
						}
						#endregion

						#region New Record Insert Employee Tab
						List<JobTicketEmployeeDetail> newEmployeeAdded = request.JobTicketEmployeeDetailViewModels.Where(p => p.Id == 0).Select(p => new JobTicketEmployeeDetail
						{
							JobTicketId = jobTicket.JobTicketId,
							EmployeeId = p.EmployeeId,
							EmployeeTitleName = p.EmployeeTitleName,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Hours = p.Hours,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Hours * p.Rate + p.TaxAmount : p.Hours * p.Rate,
							EmployeeTitleId = p.IsPrediem == false && (p.MileageRequestId == null || p.MileageRequestId == Guid.Empty) ? p.EmployeeTitleId : Guid.Empty,
							PerDiemRequestId = p.IsPrediem == true && (p.MileageRequestId == null || p.MileageRequestId == Guid.Empty) ? p.EmployeeTitleId : Guid.Empty,
							MileageRequestId = p.MileageRequestId != Guid.Empty ? p.MileageRequestId : Guid.Empty,
							Starttime = p.Starttime != null ? DateTime.Parse(p.Starttime).TimeOfDay : (TimeSpan?)null,
							Endtime = p.Endtime != null ? DateTime.Parse(p.Endtime).TimeOfDay : (TimeSpan?)null,
							Note = p.Note,
							RefId = p.RefId,
							CreatedDate = request.UpdatedDate,
							UpdatedDate = request.UpdatedDate,
							IsOverTime = p.IsOverTime,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (newEmployeeAdded != null && newEmployeeAdded.Count > 0)
						{
							db.JobTicketEmployeeDetail.AddRange(newEmployeeAdded);
						}
						db.SaveChanges();

						if (isMarkupProject)
						{
							Guid? mainId = null;
							foreach (var item in newEmployeeAdded.Where(p => p.EmployeeTitleId != Guid.Empty))
							{
								var uomId = (from uomcv in db.UOMforCustomerAndVendor
												 //where (uomcv.UnitOfMeasureName.ToLower() == "hourly" || uomcv.UnitOfMeasureName.ToLower() == "daily")
											 where (uomcv.UnitOfMeasureName.ToLower() == "hourly")
											&& uomcv.Status == (int)StatusEnum.Active
											 && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
											 && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
											 && uomcv.Id == item.UOMforCustomerAndVendorId
											 select new
											 {
												 Id = uomcv.Id,
												 UOM = uomcv.UnitOfMeasureName
											 }).FirstOrDefault();
								if (uomId != null)
								{
									if (uomId.Id != null)
									{
										if (uomId.Id != Guid.Empty)
										{
											var employeePayScheduleId = db.EmployeePayrollSetting.FirstOrDefault(p => p.EmployeeId == item.EmployeeId);
											if (employeePayScheduleId.PayScheduleId != Guid.Empty)
											{
												var paySchedule = db.PaySchedule.Where(p => p.PayScheduleId == employeePayScheduleId.PayScheduleId).FirstOrDefault();
												if (paySchedule != null)
												{

													var payScheduleDetailId = (from p in db.PayScheduleDetail
																			   where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= jobTicket.JobDate && p.PayScheduleEndDate >= jobTicket.JobDate)
																			   orderby p.PayScheduleStartDate descending
																			   select new
																			   {
																				   p.Id
																			   }).FirstOrDefault();
													if (payScheduleDetailId != null)
													{
														JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
														if (uomId.UOM.ToLower() == "hourly")
														{
															if (item.IsOverTime == false)
															{
																jobTicketEmployeeHours.Id = new Guid();
																jobTicketEmployeeHours.JobTicketEmployeeDetailId = item.Id;
																jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
																jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
																jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
																jobTicketEmployeeHours.Hours = item.Hours;
																jobTicketEmployeeHours.IsOverTime = false;
																jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
																jobTicketEmployeeHours.CreatedDate = DateTime.Now;
																db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
																db.SaveChanges();
																mainId = jobTicketEmployeeHours.Id;
															}
															else
															{
																JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOver = new JobTicketEmployeeHoursMapping();
																jobTicketEmployeeHoursOver.Id = new Guid();
																jobTicketEmployeeHoursOver.JobTicketEmployeeDetailId = item.Id;
																jobTicketEmployeeHoursOver.JobTicketId = jobTicket.JobTicketId;
																jobTicketEmployeeHoursOver.EmployeeId = item.EmployeeId;
																jobTicketEmployeeHoursOver.PayScheduleDetailId = payScheduleDetailId.Id;
																jobTicketEmployeeHoursOver.Hours = item.Hours;
																jobTicketEmployeeHoursOver.IsOverTime = true;
																jobTicketEmployeeHoursOver.MainEmployeeHoursMapping = mainId;
																jobTicketEmployeeHoursOver.ModuleCreateDate = jobTicket.JobDate;
																jobTicketEmployeeHoursOver.CreatedDate = DateTime.Now;
																db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOver);
															}
														}
														else
														{
															jobTicketEmployeeHours.Id = new Guid();
															jobTicketEmployeeHours.JobTicketEmployeeDetailId = item.Id;
															jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
															jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
															jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
															jobTicketEmployeeHours.Hours = employeePayScheduleId.NoOfHoursDay.Value;
															jobTicketEmployeeHours.IsOverTime = false;
															jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
															jobTicketEmployeeHours.CreatedDate = DateTime.Now;
															db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
															db.SaveChanges();
														}
													}
												}
											}
										}
									}
								}
							}
						}

						#endregion

						#region Delete Old deleted records In FleetTab
						List<JobTicketFleetDetail> oldFleetDetails = db.JobTicketFleetDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).ToList();
						List<long> newFleetDetailsIds = request.JobTicketFleetDetailViewModels.Select(p => p.Id).ToList();
						List<JobTicketFleetDetail> deleteFleetDetailList = oldFleetDetails.Where(p => !newFleetDetailsIds.Any(u => u == p.Id)).ToList();
						if (deleteFleetDetailList != null && deleteFleetDetailList.Count > 0)
						{
							db.JobTicketFleetDetail.RemoveRange(deleteFleetDetailList);
						}
						#endregion

						#region Update Record in FleetTab 

						List<long> oldFleetIds = oldFleetDetails.Select(p => p.Id).ToList();
						List<JobTicketFleetDetailViewModel> updatedFleets = request.JobTicketFleetDetailViewModels.Where(p => p.Id != 0 & oldFleetIds.Contains(p.Id)).ToList();
						foreach (var item in updatedFleets)
						{
							var updateFleet = db.JobTicketFleetDetail.FirstOrDefault(p => p.Id == item.Id);
							if (updateFleet != null)
							{
								updateFleet.JobTicketId = jobTicket.JobTicketId;
								updateFleet.FleetId = item.FleetId;
								updateFleet.ItemCodeId = item.ItemCodeId;
								updateFleet.IsMarkUp = item.IsMarkUp;
								updateFleet.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
								updateFleet.Hours = item.Hours;
								updateFleet.Rate = item.Rate;
								updateFleet.IsTaxApply = item.IsTaxApply;
								updateFleet.TaxAmount = item.TaxAmount;
								updateFleet.Amount = item.IsTaxApply == true ? item.Hours * item.Rate + item.TaxAmount : item.Hours * item.Rate;
								updateFleet.Note = item.Note;
								updateFleet.PurchaseOrderId = item.IsAsset == false ? item.PurchaseOrderId : Guid.Empty;
								updateFleet.AssignAssetId = item.IsAsset ? item.PurchaseOrderId : Guid.Empty;
								updateFleet.RefId = item.RefId;
								updateFleet.MarkUpAmount = item.MarkUpAmount;
								updateFleet.UpdatedDate = request.UpdatedDate;
								updateFleet.ItemClassId = item.ItemClassId;
							}
						}

						#endregion

						#region New Record Insert Fleet Tab
						List<JobTicketFleetDetail> newFleetAdded = request.JobTicketFleetDetailViewModels.Where(p => p.Id == 0).Select(p => new JobTicketFleetDetail
						{
							JobTicketId = jobTicket.JobTicketId,
							FleetId = p.FleetId,
							ItemCodeId = p.ItemCodeId,
							IsMarkUp = p.IsMarkUp,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Hours = p.Hours,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Hours * p.Rate + p.TaxAmount : p.Hours * p.Rate,
							Note = p.Note,
							PurchaseOrderId = p.IsAsset == false ? p.PurchaseOrderId : Guid.Empty,
							AssignAssetId = p.IsAsset ? p.PurchaseOrderId : Guid.Empty,
							RefId = p.RefId,
							MarkUpAmount = p.MarkUpAmount,
							CreatedDate = request.UpdatedDate,
							UpdatedDate = request.UpdatedDate,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (newFleetAdded != null && newFleetAdded.Count > 0)
						{
							db.JobTicketFleetDetail.AddRange(newFleetAdded);
						}
						#endregion

						#region Delete Old deleted records In Equipment Tab

						List<JobTicketEquipmentsDetail> oldJobTicketEquipmentsDetails = db.JobTicketEquipmentsDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).ToList();
						List<long> newEquipmentDetailsIds = request.JobTicketEquipmentsDetailViewModels.Select(p => p.Id).ToList();
						List<JobTicketEquipmentsDetail> deleteEquipmentDetailList = oldJobTicketEquipmentsDetails.Where(p => !newEquipmentDetailsIds.Any(u => u == p.Id)).ToList();
						if (deleteEquipmentDetailList != null && deleteEquipmentDetailList.Count > 0)
						{
							db.JobTicketEquipmentsDetail.RemoveRange(deleteEquipmentDetailList);
						}

						#endregion

						#region Update Record in Equipment Tab 

						List<long> oldEquipmentIds = oldJobTicketEquipmentsDetails.Select(p => p.Id).ToList();
						List<JobTicketEquipmentsDetailViewModel> updatedEquipments = request.JobTicketEquipmentsDetailViewModels.Where(p => p.Id != 0 & oldEquipmentIds.Contains(p.Id)).ToList();
						foreach (var item in updatedEquipments)
						{
							var updateEquipment = db.JobTicketEquipmentsDetail.FirstOrDefault(p => p.Id == item.Id);
							if (updateEquipment != null)
							{
								updateEquipment.JobTicketId = jobTicket.JobTicketId;
								updateEquipment.EquipmentId = item.EquipmentId;
								updateEquipment.ItemCodeId = item.ItemCodeId;
								updateEquipment.Quantity = item.Quantity;
								updateEquipment.IsMarkUp = item.IsMarkUp;
								updateEquipment.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
								updateEquipment.Rate = item.Rate;
								updateEquipment.IsTaxApply = item.IsTaxApply;
								updateEquipment.TaxAmount = item.TaxAmount;
								updateEquipment.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
								updateEquipment.Note = item.Note;
								updateEquipment.PurchaseOrderId = item.IsAsset == false ? item.PurchaseOrderId : Guid.Empty;
								updateEquipment.AssignAssetId = item.IsAsset ? item.PurchaseOrderId : Guid.Empty;
								updateEquipment.MarkUpAmount = item.MarkUpAmount;
								updateEquipment.UpdatedDate = request.UpdatedDate;
								updateEquipment.ItemClassId = item.ItemClassId;
							}
						}

						#endregion

						#region New Record Insert Equipment Tab
						List<JobTicketEquipmentsDetail> newEquipmentAdded = request.JobTicketEquipmentsDetailViewModels.Where(p => p.Id == 0).Select(p => new JobTicketEquipmentsDetail
						{
							JobTicketId = jobTicket.JobTicketId,
							EquipmentId = p.EquipmentId,
							ItemCodeId = p.ItemCodeId,
							Quantity = p.Quantity,
							IsMarkUp = p.IsMarkUp,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Quantity * p.Rate + p.TaxAmount : p.Quantity * p.Rate,
							Note = p.Note,
							PurchaseOrderId = p.IsAsset == false ? p.PurchaseOrderId : Guid.Empty,
							AssignAssetId = p.IsAsset ? p.PurchaseOrderId : Guid.Empty,
							MarkUpAmount = p.MarkUpAmount,
							UpdatedDate = request.UpdatedDate,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (newEquipmentAdded != null && newEquipmentAdded.Count > 0)
						{
							db.JobTicketEquipmentsDetail.AddRange(newEquipmentAdded);
						}
						#endregion

						#region Delete Old deleted records In Haul Tab

						List<JobTicketHaulDetail> oldJobTicketHaulDetails = db.JobTicketHaulDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).ToList();
						List<long> newHaulDetailsIds = request.JobTicketHaulDetailViewModels.Select(p => p.Id).ToList();
						List<JobTicketHaulDetail> deleteHaulDetailList = oldJobTicketHaulDetails.Where(p => !newHaulDetailsIds.Any(u => u == p.Id)).ToList();
						if (deleteHaulDetailList != null && deleteHaulDetailList.Count > 0)
						{
							db.JobTicketHaulDetail.RemoveRange(deleteHaulDetailList);
						}

						#endregion

						#region Update Record in Haul Tab 

						List<long> oldHaulIds = oldJobTicketHaulDetails.Select(p => p.Id).ToList();
						List<JobTicketHaulDetailViewModel> updatedHauls = request.JobTicketHaulDetailViewModels.Where(p => p.Id != 0 & oldHaulIds.Contains(p.Id)).ToList();
						foreach (var item in updatedHauls)
						{
							var updatedHaul = db.JobTicketHaulDetail.FirstOrDefault(p => p.Id == item.Id);
							if (updatedHaul != null)
							{
								updatedHaul.JobTicketId = jobTicket.JobTicketId;
								updatedHaul.HaulId = item.HaulId;
								updatedHaul.ItemCodeId = item.ItemCodeId;
								updatedHaul.Quantity = item.Quantity;
								updatedHaul.IsMarkUp = item.IsMarkUp;
								updatedHaul.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
								updatedHaul.Rate = item.Rate;
								updatedHaul.IsTaxApply = item.IsTaxApply;
								updatedHaul.TaxAmount = item.TaxAmount;
								updatedHaul.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
								updatedHaul.Note = item.Note;
								updatedHaul.PurchaseOrderId = item.IsAsset == false ? item.PurchaseOrderId : Guid.Empty;
								updatedHaul.AssignAssetId = item.IsAsset ? item.PurchaseOrderId : Guid.Empty;
								updatedHaul.MarkUpAmount = item.MarkUpAmount;
								updatedHaul.UpdatedDate = request.UpdatedDate;
								updatedHaul.ItemClassId = item.ItemClassId;
							}
						}

						#endregion

						#region New Record Insert Haul Tab
						List<JobTicketHaulDetail> newHaulAdded = request.JobTicketHaulDetailViewModels.Where(p => p.Id == 0).Select(p => new JobTicketHaulDetail
						{
							JobTicketId = jobTicket.JobTicketId,
							HaulId = p.HaulId,
							ItemCodeId = p.ItemCodeId,
							Quantity = p.Quantity,
							IsMarkUp = p.IsMarkUp,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Quantity * p.Rate + p.TaxAmount : p.Quantity * p.Rate,
							Note = p.Note,
							PurchaseOrderId = p.IsAsset == false ? p.PurchaseOrderId : Guid.Empty,
							AssignAssetId = p.IsAsset ? p.PurchaseOrderId : Guid.Empty,
							MarkUpAmount = p.MarkUpAmount,
							UpdatedDate = request.UpdatedDate,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (newHaulAdded != null && newHaulAdded.Count > 0)
						{
							db.JobTicketHaulDetail.AddRange(newHaulAdded);
						}
						#endregion

						#region Delete Old deleted records In Service Tab

						List<JobTicketServiceDetail> oldJobTicketServiceDetails = db.JobTicketServiceDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).ToList();
						List<long> newServiceDetailsIds = request.JobTicketServiceDetailViewModels.Select(p => p.Id).ToList();
						List<JobTicketServiceDetail> deleteServiceDetailList = oldJobTicketServiceDetails.Where(p => !newServiceDetailsIds.Any(u => u == p.Id)).ToList();
						if (deleteServiceDetailList != null && deleteServiceDetailList.Count > 0)
						{
							db.JobTicketServiceDetail.RemoveRange(deleteServiceDetailList);
						}

						#endregion

						#region Update Record in Service Tab 

						List<long> oldServiceIds = oldJobTicketServiceDetails.Select(p => p.Id).ToList();
						List<JobTicketServiceDetailViewModel> updatedServices = request.JobTicketServiceDetailViewModels.Where(p => p.Id != 0 & oldServiceIds.Contains(p.Id)).ToList();
						foreach (var item in updatedServices)
						{
							var updatedService = db.JobTicketServiceDetail.FirstOrDefault(p => p.Id == item.Id);
							if (updatedService != null)
							{
								updatedService.JobTicketId = jobTicket.JobTicketId;
								updatedService.ServiceId = item.ServiceId;
								updatedService.ItemCodeId = item.ItemCodeId;
								updatedService.Quantity = item.Quantity;
								updatedService.IsMarkUp = item.IsMarkUp;
								updatedService.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
								updatedService.Rate = item.Rate;
								updatedService.IsTaxApply = item.IsTaxApply;
								updatedService.TaxAmount = item.TaxAmount;
								updatedService.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
								updatedService.Note = item.Note;
								updatedService.PurchaseOrderId = item.IsAsset == false ? item.PurchaseOrderId : Guid.Empty;
								updatedService.AssignAssetId = item.IsAsset ? item.PurchaseOrderId : Guid.Empty;
								updatedService.MarkUpAmount = item.MarkUpAmount;
								updatedService.UpdatedDate = request.UpdatedDate;
								updatedService.ItemClassId = item.ItemClassId;
							}
						}

						#endregion

						#region New Record Insert Service Tab
						List<JobTicketServiceDetail> newServiceAdd = request.JobTicketServiceDetailViewModels.Where(p => p.Id == 0).Select(p => new JobTicketServiceDetail
						{
							JobTicketId = jobTicket.JobTicketId,
							ServiceId = p.ServiceId,
							ItemCodeId = p.ItemCodeId,
							Quantity = p.Quantity,
							IsMarkUp = p.IsMarkUp,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Quantity * p.Rate + p.TaxAmount : p.Quantity * p.Rate,
							Note = p.Note,
							PurchaseOrderId = p.IsAsset == false ? p.PurchaseOrderId : Guid.Empty,
							AssignAssetId = p.IsAsset ? p.PurchaseOrderId : Guid.Empty,
							MarkUpAmount = p.MarkUpAmount,
							UpdatedDate = request.UpdatedDate,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (newServiceAdd != null && newServiceAdd.Count > 0)
						{
							db.JobTicketServiceDetail.AddRange(newServiceAdd);
						}
						#endregion

						#region Delete Old deleted records In Material Tab

						List<JobTicketMaterialDetail> oldJobTicketMaterialDetails = db.JobTicketMaterialDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).ToList();
						List<long> newMaterialDetailsIds = request.JobTicketMaterialDetailViewModels.Select(p => p.Id).ToList();
						List<JobTicketMaterialDetail> deleteMaterialDetailList = oldJobTicketMaterialDetails.Where(p => !newMaterialDetailsIds.Any(u => u == p.Id)).ToList();
						if (deleteMaterialDetailList != null && deleteMaterialDetailList.Count > 0)
						{
							db.JobTicketMaterialDetail.RemoveRange(deleteMaterialDetailList);
						}

						#endregion

						#region Update Record in Material Tab 

						List<long> oldMaterialIds = oldJobTicketMaterialDetails.Select(p => p.Id).ToList();
						List<JobTicketMaterialDetailViewModel> updatedMaterials = request.JobTicketMaterialDetailViewModels.Where(p => p.Id != 0 & oldMaterialIds.Contains(p.Id)).ToList();
						foreach (var item in updatedMaterials)
						{
							var updateMaterial = db.JobTicketMaterialDetail.FirstOrDefault(p => p.Id == item.Id);
							if (updateMaterial != null)
							{
								updateMaterial.JobTicketId = jobTicket.JobTicketId;
								updateMaterial.MaterialId = item.MaterialId;
								updateMaterial.ItemCodeId = item.ItemCodeId;
								updateMaterial.Quantity = item.Quantity;
								updateMaterial.IsMarkUp = item.IsMarkUp;
								updateMaterial.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
								updateMaterial.Rate = item.Rate;
								updateMaterial.IsTaxApply = item.IsTaxApply;
								updateMaterial.TaxAmount = item.TaxAmount;
								updateMaterial.Amount = item.IsTaxApply == true ? item.Quantity * item.Rate + item.TaxAmount : item.Quantity * item.Rate;
								updateMaterial.Note = item.Note;
								updateMaterial.PurchaseOrderId = item.IsAsset == false ? item.PurchaseOrderId : Guid.Empty;
								updateMaterial.AssignAssetId = item.IsAsset ? item.PurchaseOrderId : Guid.Empty;
								updateMaterial.MarkUpAmount = item.MarkUpAmount;
								updateMaterial.UpdatedDate = request.UpdatedDate;
								updateMaterial.ItemClassId = item.ItemClassId;
							}
						}

						#endregion

						#region New Record Insert Material Tab
						List<JobTicketMaterialDetail> newMaterialAdd = request.JobTicketMaterialDetailViewModels.Where(p => p.Id == 0).Select(p => new JobTicketMaterialDetail
						{
							JobTicketId = jobTicket.JobTicketId,
							MaterialId = p.MaterialId,
							ItemCodeId = p.ItemCodeId,
							Quantity = p.Quantity,
							IsMarkUp = p.IsMarkUp,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Quantity * p.Rate + p.TaxAmount : p.Quantity * p.Rate,
							Note = p.Note,
							PurchaseOrderId = p.IsAsset == false ? p.PurchaseOrderId : Guid.Empty,
							AssignAssetId = p.IsAsset ? p.PurchaseOrderId : Guid.Empty,
							MarkUpAmount = p.MarkUpAmount,
							UpdatedDate = request.UpdatedDate,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (newMaterialAdd != null && newMaterialAdd.Count > 0)
						{
							db.JobTicketMaterialDetail.AddRange(newMaterialAdd);
						}
						#endregion

					}

					#region Insert In Detail Table 

					JobTicketsPOMapping jobTicketsPOMapping;
					foreach (string PurchaseOrderId in request.EquipmentsPOListIds)
					{
						PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.PurchaseOrderId == Guid.Parse(PurchaseOrderId));
						jobTicketsPOMapping = new JobTicketsPOMapping
						{
							JobTicketId = jobTicket.JobTicketId,
							PurchaseOrderId = Guid.Parse(PurchaseOrderId),
						};
						db.JobTicketsPOMapping.Add(jobTicketsPOMapping);
					}
					foreach (string PurchaseOrderId in request.HaulPOListIds)
					{
						PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.PurchaseOrderId == Guid.Parse(PurchaseOrderId));
						jobTicketsPOMapping = new JobTicketsPOMapping
						{
							JobTicketId = jobTicket.JobTicketId,
							PurchaseOrderId = Guid.Parse(PurchaseOrderId),
						};
						db.JobTicketsPOMapping.Add(jobTicketsPOMapping);
					}

					foreach (string PurchaseOrderId in request.FleetPOListIds)
					{
						PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.PurchaseOrderId == Guid.Parse(PurchaseOrderId));
						jobTicketsPOMapping = new JobTicketsPOMapping
						{
							JobTicketId = jobTicket.JobTicketId,
							PurchaseOrderId = Guid.Parse(PurchaseOrderId),
						};
						db.JobTicketsPOMapping.Add(jobTicketsPOMapping);
					}

					foreach (string PurchaseOrderId in request.ServicesPOListIds)
					{
						PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.PurchaseOrderId == Guid.Parse(PurchaseOrderId));
						jobTicketsPOMapping = new JobTicketsPOMapping
						{
							JobTicketId = jobTicket.JobTicketId,
							PurchaseOrderId = Guid.Parse(PurchaseOrderId),
						};
						db.JobTicketsPOMapping.Add(jobTicketsPOMapping);
					}
					foreach (string PurchaseOrderId in request.MaterialPOListIds)
					{
						PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.PurchaseOrderId == Guid.Parse(PurchaseOrderId));
						jobTicketsPOMapping = new JobTicketsPOMapping
						{
							JobTicketId = jobTicket.JobTicketId,
							PurchaseOrderId = Guid.Parse(PurchaseOrderId),
						};
						db.JobTicketsPOMapping.Add(jobTicketsPOMapping);
					}


					if (request.JobTicketId == Guid.Empty)
					{
						#region Insert In  Category To Mapping
						List<JobTicketItemCategoryToMapping> jobTicketItemCategoryToMappings = request.ItemClassIds.Select(p => new JobTicketItemCategoryToMapping
						{
							Id = Guid.NewGuid(),
							JobTicketId = jobTicket.JobTicketId,
							ItemCategoryId = p,
							CreatedDate = request.CreatedDate
						}).ToList();
						if (jobTicketItemCategoryToMappings != null && jobTicketItemCategoryToMappings.Count > 0)
						{
							db.JobTicketItemCategoryToMapping.AddRange(jobTicketItemCategoryToMappings);
						}
						#endregion

						List<JobTicketEmployeeDetail> jobTicketEmployeeDetails = request.JobTicketEmployeeDetailViewModels.Where(p => p.EmployeeId != Guid.Empty && p.EmployeeItemId != Guid.Empty).Select(p => new JobTicketEmployeeDetail
						{
							JobTicketId = jobTicket.JobTicketId,
							EmployeeId = p.EmployeeId,
							EmployeeTitleName = p.EmployeeTitleName,
							Hours = p.Hours,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Hours * p.Rate + p.TaxAmount : p.Hours * p.Rate,
							EmployeeTitleId = p.IsPrediem == false && (p.MileageRequestId == null || p.MileageRequestId == Guid.Empty) ? p.EmployeeTitleId : Guid.Empty,
							PerDiemRequestId = p.IsPrediem == true && (p.MileageRequestId == null || p.MileageRequestId == Guid.Empty) ? p.EmployeeTitleId : Guid.Empty,
							MileageRequestId = p.MileageRequestId != Guid.Empty ? p.MileageRequestId : Guid.Empty,
							Starttime = p.Starttime != null ? DateTime.Parse(p.Starttime).TimeOfDay : (TimeSpan?)null,
							Endtime = p.Endtime != null ? DateTime.Parse(p.Endtime).TimeOfDay : (TimeSpan?)null,
							Note = p.Note,
							RefId = p.RefId,
							CreatedDate = request.CreatedDate,
							IsOverTime = p.IsOverTime,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (jobTicketEmployeeDetails != null && jobTicketEmployeeDetails.Count > 0)
							db.JobTicketEmployeeDetail.AddRange(jobTicketEmployeeDetails);
						db.SaveChanges();

						List<JobTicketFleetDetail> jobTicketFleetDetails = request.JobTicketFleetDetailViewModels.Where(p => /*p.PurchaseOrderId != Guid.Empty*/p.ItemCodeId != Guid.Empty && p.FleetId != Guid.Empty).Select(p => new JobTicketFleetDetail()
						{
							JobTicketId = jobTicket.JobTicketId,
							FleetId = p.FleetId,
							ItemCodeId = p.ItemCodeId,
							IsMarkUp = p.IsMarkUp,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Hours = p.Hours,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Hours * p.Rate + p.TaxAmount : p.Hours * p.Rate,
							Note = p.Note,
							PurchaseOrderId = p.IsAsset == false ? p.PurchaseOrderId : Guid.Empty,
							AssignAssetId = p.IsAsset ? p.PurchaseOrderId : Guid.Empty,
							RefId = p.RefId,
							MarkUpAmount = p.MarkUpAmount,
							CreatedDate = request.CreatedDate,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (jobTicketFleetDetails != null && jobTicketFleetDetails.Count > 0)
							db.JobTicketFleetDetail.AddRange(jobTicketFleetDetails);

						List<JobTicketEquipmentsDetail> jobTicketEquipmentsDetails = request.JobTicketEquipmentsDetailViewModels.Where(p => /*p.PurchaseOrderId != null*/p.ItemCodeId != Guid.Empty && p.EquipmentId != null).Select(p => new JobTicketEquipmentsDetail()
						{
							JobTicketId = jobTicket.JobTicketId,
							EquipmentId = p.EquipmentId,
							ItemCodeId = p.ItemCodeId,
							Quantity = p.Quantity,
							IsMarkUp = p.IsMarkUp,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Quantity * p.Rate + p.TaxAmount : p.Quantity * p.Rate,
							Note = p.Note,
							PurchaseOrderId = p.IsAsset == false ? p.PurchaseOrderId : Guid.Empty,
							AssignAssetId = p.IsAsset ? p.PurchaseOrderId : Guid.Empty,
							MarkUpAmount = p.MarkUpAmount,
							CreatedDate = request.CreatedDate,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (jobTicketEquipmentsDetails != null && jobTicketEquipmentsDetails.Count > 0)
							db.JobTicketEquipmentsDetail.AddRange(jobTicketEquipmentsDetails);

						List<JobTicketHaulDetail> jobTicketHaulDetails = request.JobTicketHaulDetailViewModels.Where(p => p.PurchaseOrderId != Guid.Empty && p.HaulId != Guid.Empty).Select(p => new JobTicketHaulDetail()
						{
							JobTicketId = jobTicket.JobTicketId,
							HaulId = p.HaulId,
							ItemCodeId = p.ItemCodeId,
							Quantity = p.Quantity,
							IsMarkUp = p.IsMarkUp,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Quantity * p.Rate + p.TaxAmount : p.Quantity * p.Rate,
							Note = p.Note,
							PurchaseOrderId = p.IsAsset == false ? p.PurchaseOrderId : Guid.Empty,
							AssignAssetId = p.IsAsset ? p.PurchaseOrderId : Guid.Empty,
							MarkUpAmount = p.MarkUpAmount,
							CreatedDate = request.CreatedDate,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (jobTicketHaulDetails != null && jobTicketHaulDetails.Count > 0)
							db.JobTicketHaulDetail.AddRange(jobTicketHaulDetails);

						List<JobTicketServiceDetail> jobTicketServiceDetails = request.JobTicketServiceDetailViewModels.Where(p => /*p.PurchaseOrderId != Guid.Empty*/p.ItemCodeId != Guid.Empty && p.ServiceId != Guid.Empty).Select(p => new JobTicketServiceDetail()
						{
							JobTicketId = jobTicket.JobTicketId,
							ServiceId = p.ServiceId,
							ItemCodeId = p.ItemCodeId,
							Quantity = p.Quantity,
							IsMarkUp = p.IsMarkUp,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Quantity * p.Rate + p.TaxAmount : p.Quantity * p.Rate,
							Note = p.Note,
							PurchaseOrderId = p.IsAsset == false ? p.PurchaseOrderId : Guid.Empty,
							AssignAssetId = p.IsAsset ? p.PurchaseOrderId : Guid.Empty,
							MarkUpAmount = p.MarkUpAmount,
							CreatedDate = request.CreatedDate,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (jobTicketServiceDetails != null && jobTicketServiceDetails.Count > 0)
							db.JobTicketServiceDetail.AddRange(jobTicketServiceDetails);

						List<JobTicketMaterialDetail> jobTicketMaterialDetails = request.JobTicketMaterialDetailViewModels.Where(p => p.PurchaseOrderId != Guid.Empty && p.MaterialId != Guid.Empty).Select(p => new JobTicketMaterialDetail()
						{
							JobTicketId = jobTicket.JobTicketId,
							MaterialId = p.MaterialId,
							ItemCodeId = p.ItemCodeId,
							Quantity = p.Quantity,
							IsMarkUp = p.IsMarkUp,
							UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
							Rate = p.Rate,
							IsTaxApply = p.IsTaxApply,
							TaxAmount = p.TaxAmount,
							Amount = p.IsTaxApply == true ? p.Quantity * p.Rate + p.TaxAmount : p.Quantity * p.Rate,
							Note = p.Note,
							PurchaseOrderId = p.IsAsset == false ? p.PurchaseOrderId : Guid.Empty,
							AssignAssetId = p.IsAsset ? p.PurchaseOrderId : Guid.Empty,
							MarkUpAmount = p.MarkUpAmount,
							CreatedDate = request.CreatedDate,
							ItemClassId = p.ItemClassId
						}).ToList();
						if (jobTicketMaterialDetails != null && jobTicketMaterialDetails.Count > 0)
							db.JobTicketMaterialDetail.AddRange(jobTicketMaterialDetails);

						#region Manage Employee Hours
						if (isMarkupProject)
						{
							Guid? mainId = null;
							foreach (var item in jobTicketEmployeeDetails.Where(p => p.EmployeeTitleId != Guid.Empty))
							{
								var uomId = (from uomcv in db.UOMforCustomerAndVendor
												 //where (uomcv.UnitOfMeasureName.ToLower() == "hourly" || uomcv.UnitOfMeasureName.ToLower() == "daily")
											 where (uomcv.UnitOfMeasureName.ToLower() == "hourly")
											&& uomcv.Status == (int)StatusEnum.Active
											 && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
											 && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
											 && uomcv.Id == item.UOMforCustomerAndVendorId
											 select new
											 {
												 Id = uomcv.Id,
												 UOM = uomcv.UnitOfMeasureName
											 }).FirstOrDefault();
								if (uomId != null)
								{
									if (uomId.Id != null)
									{
										if (uomId.Id != Guid.Empty)
										{
											var employeePayScheduleId = db.EmployeePayrollSetting.FirstOrDefault(p => p.EmployeeId == item.EmployeeId);
											if (employeePayScheduleId.PayScheduleId != Guid.Empty)
											{
												var paySchedule = db.PaySchedule.Where(p => p.PayScheduleId == employeePayScheduleId.PayScheduleId).FirstOrDefault();
												if (paySchedule != null)
												{

													var payScheduleDetailId = (from p in db.PayScheduleDetail
																			   where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= jobTicket.JobDate && p.PayScheduleEndDate >= jobTicket.JobDate)
																			   orderby p.PayScheduleStartDate descending
																			   select new
																			   {
																				   p.Id
																			   }).FirstOrDefault();
													if (payScheduleDetailId != null)
													{
														JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
														if (uomId.UOM.ToLower() == "hourly")
														{
															if (item.IsOverTime == false)
															{
																jobTicketEmployeeHours.Id = new Guid();
																jobTicketEmployeeHours.JobTicketEmployeeDetailId = item.Id;
																jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
																jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
																jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
																jobTicketEmployeeHours.Hours = item.Hours;
																jobTicketEmployeeHours.IsOverTime = false;
																jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
																jobTicketEmployeeHours.CreatedDate = DateTime.Now;
																db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
																db.SaveChanges();
																mainId = jobTicketEmployeeHours.Id;
															}
															else
															{
																JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOver = new JobTicketEmployeeHoursMapping();
																jobTicketEmployeeHoursOver.Id = new Guid();
																jobTicketEmployeeHoursOver.JobTicketEmployeeDetailId = item.Id;
																jobTicketEmployeeHoursOver.JobTicketId = jobTicket.JobTicketId;
																jobTicketEmployeeHoursOver.EmployeeId = item.EmployeeId;
																jobTicketEmployeeHoursOver.PayScheduleDetailId = payScheduleDetailId.Id;
																jobTicketEmployeeHoursOver.Hours = item.Hours;
																jobTicketEmployeeHoursOver.IsOverTime = true;
																jobTicketEmployeeHoursOver.MainEmployeeHoursMapping = mainId;
																jobTicketEmployeeHoursOver.ModuleCreateDate = jobTicket.JobDate;
																jobTicketEmployeeHoursOver.CreatedDate = DateTime.Now;
																db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOver);
															}
														}
														else
														{
															jobTicketEmployeeHours.Id = new Guid();
															jobTicketEmployeeHours.JobTicketEmployeeDetailId = item.Id;
															jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
															jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
															jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
															jobTicketEmployeeHours.Hours = employeePayScheduleId.NoOfHoursDay.Value;
															jobTicketEmployeeHours.IsOverTime = false;
															jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
															jobTicketEmployeeHours.CreatedDate = DateTime.Now;
															db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
															db.SaveChanges();
														}
													}
													#region old commented code
													//var jobTicketEmployeeHoursMapping = db.JobTicketEmployeeHoursMapping.FirstOrDefault(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.IsOverTime == false);
													//decimal totalHoursOfEmployee = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.EmployeeId == item.EmployeeId && p.IsOverTime == false).Sum(p => p.Hours);
													//if (paySchedule.PayFrequency == (int)PaySchedulePayFrequency.Weekly)
													//{
													//    if (totalHoursOfEmployee != 0 && totalHoursOfEmployee < (int)PayFrequencyEnum.Weekly)
													//    {
													//        decimal remainingHours = 40 - totalHoursOfEmployee;
													//        if (remainingHours < item.Hours)
													//        {
													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHours.Id = new Guid();
													//            jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHours.Hours = remainingHours;
													//            jobTicketEmployeeHours.IsOverTime = false;
													//            jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHours.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);

													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHoursOvertime.Id = new Guid();
													//            jobTicketEmployeeHoursOvertime.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHoursOvertime.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHoursOvertime.Hours = item.Hours - remainingHours;
													//            jobTicketEmployeeHoursOvertime.IsOverTime = true;
													//            jobTicketEmployeeHoursOvertime.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOvertime);
													//        }
													//        else
													//        {
													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHours.Id = new Guid();
													//            jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHours.Hours = item.Hours;
													//            jobTicketEmployeeHours.IsOverTime = false;
													//            jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHours.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
													//        }
													//    }
													//    else
													//    {
													//        if (totalHoursOfEmployee == 40)
													//        {
													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOver = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHoursOver.Id = new Guid();
													//            jobTicketEmployeeHoursOver.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHoursOver.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHoursOver.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHoursOver.Hours = item.Hours;
													//            jobTicketEmployeeHoursOver.IsOverTime = true;
													//            jobTicketEmployeeHoursOver.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHoursOver.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOver);
													//        }
													//        else if (item.Hours < 40)
													//        {
													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHours.Id = new Guid();
													//            jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHours.Hours = item.Hours;
													//            jobTicketEmployeeHours.IsOverTime = false;
													//            jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHours.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
													//        }
													//        else
													//        {
													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHours.Id = new Guid();
													//            jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHours.Hours = 40;
													//            jobTicketEmployeeHours.IsOverTime = false;
													//            jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHours.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);

													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOver = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHoursOver.Id = new Guid();
													//            jobTicketEmployeeHoursOver.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHoursOver.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHoursOver.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHoursOver.Hours = item.Hours - 40;
													//            jobTicketEmployeeHoursOver.IsOverTime = true;
													//            jobTicketEmployeeHoursOver.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHoursOver.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOver);
													//        }
													//    }
													//}
													//else
													//{
													//    if (totalHoursOfEmployee != 0 && totalHoursOfEmployee < 80)
													//    {
													//        decimal remainingHours = 80 - totalHoursOfEmployee;
													//        if (remainingHours < item.Hours)
													//        {
													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHours.Id = new Guid();
													//            jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHours.Hours = remainingHours;
													//            jobTicketEmployeeHours.IsOverTime = false;
													//            jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHours.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);

													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHoursOvertime.Id = new Guid();
													//            jobTicketEmployeeHoursOvertime.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHoursOvertime.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHoursOvertime.Hours = item.Hours - remainingHours;
													//            jobTicketEmployeeHoursOvertime.IsOverTime = true;
													//            jobTicketEmployeeHoursOvertime.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOvertime);
													//        }
													//        else
													//        {
													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHours.Id = new Guid();
													//            jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHours.Hours = item.Hours;
													//            jobTicketEmployeeHours.IsOverTime = false;
													//            jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHours.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
													//        }
													//    }
													//    else
													//    {
													//        if (totalHoursOfEmployee == 80)
													//        {
													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOver = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHoursOver.Id = new Guid();
													//            jobTicketEmployeeHoursOver.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHoursOver.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHoursOver.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHoursOver.Hours = item.Hours;
													//            jobTicketEmployeeHoursOver.IsOverTime = true;
													//            jobTicketEmployeeHoursOver.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHoursOver.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOver);
													//        }
													//        else if (item.Hours < 80)
													//        {
													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHours.Id = new Guid();
													//            jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHours.Hours = item.Hours;
													//            jobTicketEmployeeHours.IsOverTime = false;
													//            jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHours.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
													//        }
													//        else
													//        {
													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHours.Id = new Guid();
													//            jobTicketEmployeeHours.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHours.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHours.Hours = 40;
													//            jobTicketEmployeeHours.IsOverTime = false;
													//            jobTicketEmployeeHours.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHours.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);

													//            JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOver = new JobTicketEmployeeHoursMapping();
													//            jobTicketEmployeeHoursOver.Id = new Guid();
													//            jobTicketEmployeeHoursOver.JobTicketId = jobTicket.JobTicketId;
													//            jobTicketEmployeeHoursOver.EmployeeId = item.EmployeeId;
													//            jobTicketEmployeeHoursOver.PayScheduleDetailId = payScheduleDetailId.Id;
													//            jobTicketEmployeeHoursOver.Hours = item.Hours - 80;
													//            jobTicketEmployeeHoursOver.IsOverTime = true;
													//            jobTicketEmployeeHoursOver.ModuleCreateDate = jobTicket.JobDate;
													//            jobTicketEmployeeHoursOver.CreatedDate = DateTime.Now;
													//            db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOver);
													//        }
													//    }
													//}
													#endregion
												}
											}
										}
									}
								}
							}
						}
						#endregion

					}

					#endregion

					#region Calculate TotalJobTicketAmount And Save/Update it's Value 

					db.SaveChanges();

					JobTicket updateValue = db.JobTicket.FirstOrDefault(p => p.JobTicketId == jobTicket.JobTicketId);

					#region Update Tax Related Fields
					updateValue.EmployeeTotalTax = db.JobTicketEmployeeDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.TaxAmount);
					updateValue.ContractEmployeeTotalTax = db.JobTicketContractEmployee.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.TaxAmount);
					updateValue.FleetTotalTax = db.JobTicketFleetDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.TaxAmount);
					updateValue.EquipmentTotalTax = db.JobTicketEquipmentsDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.TaxAmount);
					updateValue.HaulTotalTax = db.JobTicketHaulDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.TaxAmount);
					updateValue.ServiceTotalTax = db.JobTicketServiceDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.TaxAmount);
					updateValue.MaterialTotalTax = db.JobTicketMaterialDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.TaxAmount);

					totalJobTicketTax = updateValue.EmployeeTotalTax + updateValue.ContractEmployeeTotalTax + updateValue.FleetTotalTax + updateValue.EquipmentTotalTax +
									   updateValue.HaulTotalTax + updateValue.ServiceTotalTax + updateValue.MaterialTotalTax;
					updateValue.TotalJobTicketTax = totalJobTicketTax;

					#endregion

					updateValue.EmployeeDetailTotalAmount = db.JobTicketEmployeeDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.Amount);
					updateValue.ContractEmployeeTotalAmount = db.JobTicketContractEmployee.Where(p => p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.Amount);
					updateValue.FleetDetailTotalAmount = db.JobTicketFleetDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.Amount);
					updateValue.EquipmentsDetailTotalAmount = db.JobTicketEquipmentsDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.Amount);
					updateValue.HaulDetailTotalAmount = db.JobTicketHaulDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.Amount);
					updateValue.ServiceDetailTotalAmount = db.JobTicketServiceDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.Amount);
					updateValue.MaterialDetailTotalAmount = db.JobTicketMaterialDetail.Where(p => p.JobTicketId == jobTicket.JobTicketId).Sum(p => p.Amount);

					updateValue.PerDiemRequestTotalAmount = (from jtpdr in db.JobTicketPerDiemRequestDetail
															 join pdr in db.PerDiemRequest on jtpdr.PerDiemRequestId equals pdr.Id
															 where pdr.Status == (int)StatusEnum.Active
															 where jtpdr.JobTicketId == jobTicket.JobTicketId
															 select pdr.BillableRate).Sum();

					updateValue.MileageRequestTotalAmount = (from jtpdr in db.JobTicketEmployeeDetail
															 join mlgr in db.MileageRequest on jtpdr.MileageRequestId equals mlgr.Id
															 where mlgr.Status == (int)StatusEnum.Active
															 where jtpdr.JobTicketId == jobTicket.JobTicketId
															 select jtpdr.Amount).Sum();

					jobTicketTotalAmount = updateValue.EmployeeDetailTotalAmount + updateValue.ContractEmployeeTotalAmount + +updateValue.FleetDetailTotalAmount + updateValue.EquipmentsDetailTotalAmount +
										   updateValue.HaulDetailTotalAmount + updateValue.ServiceDetailTotalAmount + updateValue.MaterialDetailTotalAmount + updateValue.PerDiemRequestTotalAmount;
					updateValue.TotalJobTicketAmount = jobTicketTotalAmount;
					db.Entry(updateValue).State = EntityState.Modified;
					db.SaveChanges();
					#endregion

					#region Manage History Table - Inserting Record

					JobTicketHistory jobTicketHistory = new JobTicketHistory()
					{
						JobTicketId = jobTicket.JobTicketId,
						EffectDate = request.UpdatedDate.HasValue ? request.UpdatedDate.Value : request.CreatedDate,
						Action = actionForHistory,
						ChangesMadeBy = changesMadeBy,
						Notes = jobTicket.Description,
					};
					db.JobTicketHistory.Add(jobTicketHistory);

					#endregion

					#region Manage LeaseLocation AFE History

					//TODO: LeaseLocationsAFEHistory - EndDate Value Not known
					LeaseLocationsAFEHistory leaseLocationsAFEHistory;
					leaseLocationsAFEHistory = db.LeaseLocationsAFEHistory.FirstOrDefault(p => p.JobTicketId == jobTicket.JobTicketId);
					if (leaseLocationsAFEHistory == null)
					{
						leaseLocationsAFEHistory = new LeaseLocationsAFEHistory
						{
							LeaseLocationId = updateValue.LeaseLocationId,
							AFENumber = updateValue.AFENumber,
							BillingTypeId = updateValue.BillingTypeId,
							StartingDate = updateValue.JobDate,
							SubmittedById = updateValue.UpdatedBy != null ? updateValue.UpdatedBy : updateValue.CreatedBy,
							UpdatedDate = DateTime.Now,
							TotalBilledout = jobTicketTotalAmount,
							JobTicketId = jobTicket.JobTicketId
						};
						db.LeaseLocationsAFEHistory.Add(leaseLocationsAFEHistory);
					}
					else
					{
						leaseLocationsAFEHistory.LeaseLocationId = updateValue.LeaseLocationId;
						leaseLocationsAFEHistory.AFENumber = updateValue.AFENumber;
						leaseLocationsAFEHistory.BillingTypeId = updateValue.BillingTypeId;
						leaseLocationsAFEHistory.StartingDate = updateValue.JobDate;
						leaseLocationsAFEHistory.SubmittedById = updateValue.UpdatedBy != null ? updateValue.UpdatedBy : updateValue.CreatedBy;
						leaseLocationsAFEHistory.UpdatedDate = DateTime.Now;
						leaseLocationsAFEHistory.TotalBilledout = jobTicketTotalAmount;
						db.Entry(leaseLocationsAFEHistory).State = EntityState.Modified;
					}

					#endregion

					db.SaveChanges();

					var jtDetails = JobTicketDetailForPrint(jobTicket.JobTicketId);
					StringBuilder FTHtml = new StringBuilder();
					//FTHtml = TicketDetailHTMLForPrint(jtDetails);
					//if (!string.IsNullOrWhiteSpace(Convert.ToString(FTHtml)))
					//{
					//    InvoicePDFwithJT(FTHtml.ToString(), PrintFileName, "JobTicketFile");
					//}
					List<Guid> purchaseOrderIds = db.JobTicketsPOMapping.Where(p => p.JobTicketId == jobTicket.JobTicketId).Select(p => p.PurchaseOrderId).Distinct().ToList();
					transaction.Commit();
					response.Message = $"Job Ticket {CommonString.SaveMsg}";
					response.Data = purchaseOrderIds;
					#endregion

					_CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.JobTicketApproval, jobTicket.JobTicketId.ToString(), request.JobTicketId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.JobTicketId != Guid.Empty ? true : false);

				}
				catch (Exception ex)
				{
					transaction.Rollback();
					_logger.LogError($"JobTicketRepo SaveJobTicket - {ex}");
					response.Code = (int)HttpStatusCode.InternalServerError;
					response.Message = $"Job Ticket {CommonString.SaveFailedMsg}";
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo SaveJobTicket - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"Job Ticket {CommonString.SaveFailedMsg}";
			}
			return response;
		}

		public ApiResponseModel DeleteJobTicket(string jobTicketId, string currentUserId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				#region Supervisor can only view the job ticket.

				UserModel userRequiredInfo = (from a in db.Users
											  where a.Status != (int)StatusEnum.Deleted
											   && a.ID.ToString() == currentUserId
											  select new UserModel
											  {
												  FullName = a.FirstName + ' ' + a.LastName,
												  userRoles = (from ua in db.UserRoleMapping
															   join r in db.Role on ua.RoleId equals r.RoleId
															   where ua.UserId.ToString() == currentUserId
															   select r.RoleName
																				).ToList(),
											  }).FirstOrDefault();
				if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
				{
					response.Message = CommonString.NoRecordFound;
					response.Code = (int)HttpStatusCode.NotFound;
					return response;
				}
				if (userRequiredInfo.userRoles.Count() == 1)
				{
					if (userRequiredInfo.userRoles.Contains("Employee")) // Supervisor can only view the job ticket
					{
						response.Message = $"Supervisor can only view the job ticket.";
						response.Code = (int)HttpStatusCode.BadRequest;
						return response;
					}
				}

				#endregion

				using IDbContextTransaction transaction = db.Database.BeginTransaction();
				try
				{
					JobTicket jobTicket = db.JobTicket.FirstOrDefault(p => p.JobTicketId.ToString() == jobTicketId);
					if (jobTicket != null)
					{
						List<JobTicketEmployeeDetail> jobTicketEmployeeDetails = db.JobTicketEmployeeDetail.Where(p => p.JobTicketId.ToString() == jobTicketId).ToList();
						if (jobTicketEmployeeDetails != null)
							db.JobTicketEmployeeDetail.RemoveRange(jobTicketEmployeeDetails);
						db.SaveChanges();
						List<JobTicketContractEmployee> jobTicketContractEmployees = db.JobTicketContractEmployee.Where(p => p.JobTicketId.ToString() == jobTicketId).ToList();
						if (jobTicketContractEmployees != null)
						{
							db.JobTicketContractEmployee.RemoveRange(jobTicketContractEmployees);
						}
						db.SaveChanges();
						List<JobTicketFleetDetail> jobTicketFleetDetails = db.JobTicketFleetDetail.Where(p => p.JobTicketId.ToString() == jobTicketId).ToList();
						if (jobTicketFleetDetails != null)
							db.JobTicketFleetDetail.RemoveRange(jobTicketFleetDetails);
						db.SaveChanges();
						List<JobTicketEquipmentsDetail> jobTicketEquipmentsDetails = db.JobTicketEquipmentsDetail.Where(p => p.JobTicketId.ToString() == jobTicketId).ToList();
						if (jobTicketEquipmentsDetails != null)
							db.JobTicketEquipmentsDetail.RemoveRange(jobTicketEquipmentsDetails);
						db.SaveChanges();
						List<JobTicketHaulDetail> jobTicketHaulDetails = db.JobTicketHaulDetail.Where(p => p.JobTicketId.ToString() == jobTicketId).ToList();
						if (jobTicketHaulDetails != null)
							db.JobTicketHaulDetail.RemoveRange(jobTicketHaulDetails);
						db.SaveChanges();
						List<JobTicketServiceDetail> jobTicketServiceDetails = db.JobTicketServiceDetail.Where(p => p.JobTicketId.ToString() == jobTicketId).ToList();
						if (jobTicketServiceDetails != null)
							db.JobTicketServiceDetail.RemoveRange(jobTicketServiceDetails);
						db.SaveChanges();
						List<JobTicketMaterialDetail> jobTicketMaterialDetails = db.JobTicketMaterialDetail.Where(p => p.JobTicketId.ToString() == jobTicketId).ToList();
						if (jobTicketMaterialDetails != null)
							db.JobTicketMaterialDetail.RemoveRange(jobTicketMaterialDetails);
						db.SaveChanges();
						List<JobTicketHistory> jobTicketHistory = db.JobTicketHistory.Where(p => p.JobTicketId.ToString() == jobTicketId).ToList();
						if (jobTicketHistory != null)
							db.JobTicketHistory.RemoveRange(jobTicketHistory);
						db.SaveChanges();
						db.JobTicket.Remove(jobTicket);
						SaveDoc doc = new SaveDoc();
						List<JobTicketDocuments> jobTicketDocuments = db.JobTicketDocuments.Where(p => p.JobTicketId.ToString() == jobTicketId).ToList();
						if (jobTicketDocuments != null)
						{
							#region Remove That Records Images  

							List<string> deletedlist = new List<string>();
							foreach (JobTicketDocuments item in jobTicketDocuments)
							{
								deletedlist.Add(item.FileName);
							}
							doc.DeleteImages(deletedlist, ImageTypeEnum.JobTicketDocuments, _hostingEnvironment);

							#endregion

							db.JobTicketDocuments.RemoveRange(jobTicketDocuments);
						}
						db.SaveChanges();
						transaction.Commit();
						response.Message = $"Job Ticket {CommonString.DeleteMsg}";
						response.Code = (int)HttpStatusCode.InternalServerError;
					}
					else
					{
						transaction.Commit();
						response.Message = "Job Ticket record not found.";
						response.Code = (int)HttpStatusCode.NotFound;
					}
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					_logger.LogError($"JobTicketRepo DeleteJobTicket - {ex}");
					response.Message = $"Job Ticket {CommonString.DeleteFailedMsg}";
					response.Code = (int)HttpStatusCode.InternalServerError;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo DeleteJobTicket - {ex}");
				response.Message = $"Job Ticket {CommonString.DeleteFailedMsg}";
				response.Code = (int)HttpStatusCode.InternalServerError;
			}
			return response;
		}

		public ApiResponseModel AllDelete(List<Guid> ids, string currentUserId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				foreach (var Id in ids)
				{


					SaveDoc doc = new SaveDoc();
					JobTicketInvoice jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == Id);
					if (jobTicketInvoice != null)
					{
						List<JobTicketInvoiceDetail> jobTicketInvoiceDetails = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == Id).ToList();
						if (jobTicketInvoiceDetails != null && jobTicketInvoiceDetails.Count > 0)
						{
							db.JobTicketInvoiceDetail.RemoveRange(jobTicketInvoiceDetails);
						}

						// Delete old invoice pdf file
						List<string> deletedlist = new List<string>();
						if (!string.IsNullOrEmpty(jobTicketInvoice.PrintFileName))
							deletedlist.Add(jobTicketInvoice.PrintFileName);

						if (!string.IsNullOrEmpty(jobTicketInvoice.PrintWithTicketFileName))
							deletedlist.Add(jobTicketInvoice.PrintWithTicketFileName);

						if (deletedlist.Count() > 0)
							doc.DeleteImages(deletedlist, ImageTypeEnum.FTInvoicePDF, _hostEnvironment);

						db.JobTicketInvoice.Remove(jobTicketInvoice);
						db.SaveChanges();
						bool IsSyncWithQuickbook = false;
						string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "EnableDeletionOfInvoicesFromSolo")?.Value;
						IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
												bool.Parse(SyncInvoice) : false;
						if (IsSyncWithQuickbook)
						{
							_quickbookRepository.DeleteQuickBookInvoice(jobTicketInvoice.QuickBookInvoiceId);
						}
						response.Data = jobTicketInvoice.Id;
					}
					else
					{
						response.Code = (int)HttpStatusCode.NotFound;
						response.Message = CommonString.NoRecordFound;
					}
				}
				if (string.IsNullOrEmpty(response.Message))
				{
					response.Message = $"Invoice {CommonString.DeleteMsg}";
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo DeleteJobTicket - {ex}");
				response.Message = $"Job Ticket {CommonString.DeleteFailedMsg}";
				response.Code = (int)HttpStatusCode.InternalServerError;
			}
			return response;
		}

		public JobTicketViewModel Add()
		{
			try
			{
				SeriesNoStringModel model = new SeriesNoStringModel();
				db.LoadStoredProc("dbo.SP_AutoNumber")
				  .WithSqlParam("Action", "JobTicket")
				  .ExecuteStoredProc((handler) =>
				  {
					  model = handler.ReadToList<SeriesNoStringModel>().FirstOrDefault();
				  });
				string lastNo = "1";
				if (model != null)
				{
					long no = 0;
					no = CommonMethods.ExtractNumbers(model.SeriesNo);
					lastNo = model.SeriesNo.Replace(no.ToString(), "") + (no + 1);
				}
				JobTicketViewModel jobTicketViewModel = new JobTicketViewModel
				{
					//JobTicketNo = GenerateJobTicketNo(),
					//ListOfCustomer = (from r in db.Customer
					//                  where r.Status == (int)StatusEnum.Active
					//                  orderby r.CustomerName ascending
					//                  select new SelectListItem()
					//                  {
					//                      Text = r.CustomerName,
					//                      Value = r.CustomerId.ToString(),
					//                  }).ToList(),
					// OLD Code
					//ListOfBilingType = (from bt in db.FieldTicketBilingType
					//                    where bt.Status == (int)StatusEnum.Active
					//                    orderby bt.BilingTypeName ascending
					//                    select new SelectListItem()
					//                    {
					//                        Text = bt.BilingTypeName,
					//                        Value = bt.BilingTypeId.ToString(),
					//                    }).ToList(),
					//ListOfSupervisor = (from u in db.Users // Emp title is supervisour then get user.
					//                    join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
					//                    //join ur in db.UserRoleMapping on u.ID equals ur.UserId
					//                    //join r in db.Role on ur.RoleId equals r.RoleId
					//                    //where r.Status == (int)StatusEnum.Active
					//                    where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true
					//                    //&& r.RoleName == "Employee"
					//                    orderby u.FirstName + ' ' + u.LastName ascending
					//                    select new SelectListItem()
					//                    {
					//                        Text = u.FirstName + ' ' + u.LastName,
					//                        Value = u.ID.ToString(),
					//                    }).ToList(),
					//ListOfJobClassType = (from jct in db.JobClassType
					//                      where jct.Status == (int)StatusEnum.Active
					//                      orderby jct.JobClassTypeName ascending
					//                      select new SelectListJTItemOption()
					//                      {
					//                          Text = jct.JobClassTypeName,
					//                          Value = jct.JobClassTypeId.ToString(),
					//                          IsTaxable = jct.TaxApplicable
					//                      }).ToList(),
					JobTicketNo = lastNo,
					ListOfBranchLocation = (from bl in db.BranchLocation
											where bl.Status == (int)StatusEnum.Active
												  && (bl.BranchLocationName.ToLower() == "midland, tx"
													  || bl.BranchLocationName.ToLower() == "haltom city, tx")
											orderby bl.BranchLocationName ascending
											select new SelectListItem()
											{
												Text = bl.BranchLocationName,
												Value = bl.BranchId.ToString(),
											}).ToList()
					//ListOfClass = (from g in db.ItemClass
					//               where g.Status == (int)StatusEnum.Active && g.Status != (int)StatusEnum.Deleted
					//               orderby g.ItemClassName ascending
					//               select new SelectListItem()
					//               {
					//                   Text = g.ItemClassName.ToString(),
					//                   Value = Convert.ToString(g.ItemClassId),
					//               }).ToList()
					//ListOfProjects = (from p in db.Project
					//                  where p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved
					//                  && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
					//                  orderby p.ProjectName ascending
					//                  select new SelectListItem()
					//                  {
					//                      Text = p.ProjectName,
					//                      Value = p.ProjectId.ToString(),
					//                  }).ToList()
				};

				return jobTicketViewModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo Add - {ex}");
				return null;
			}
		}

		public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				JobTicket jobTicket = db.JobTicket.FirstOrDefault(p => p.JobTicketId == request.Id);

				JTApprovedModel jtmv = new JTApprovedModel();


				if (request.ApprovedStatus != (int)ApprovedStatusEnum.Pending) //Approved or Reject //
				{
					response = _ApprovalsRequests.ChangeApprovedStatus(request, adminUserId, CommonString.JobTicketApproval, true);
					jtmv.Id = request.Id;
					jtmv.Name = jobTicket.JobTicketNo;
					jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
					jtmv.Code = response.Code;
					jtmv.Message = response.Message;

					response.Data = jtmv;
				}
				else // UnApproved //
				{
					UserModel userRequiredInfo = (from a in db.Users
												  where a.Status == (int)StatusEnum.Active
												   && a.ID == adminUserId
												  select new UserModel
												  {
													  FullName = a.FirstName + ' ' + a.LastName,
													  userRoles = (from ua in db.UserRoleMapping
																   join r in db.Role on ua.RoleId equals r.RoleId
																   where ua.UserId == adminUserId
																   select r.RoleName
																					).ToList(),
												  }).FirstOrDefault();
					if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
					{
						response.Message = CommonString.NoRecordFound;
						response.Code = (int)HttpStatusCode.NotFound;
						return response;
					}

					if (jobTicket != null)
					{
						jobTicket.ApprovedStatus = request.ApprovedStatus;
						jobTicket.ApprovedBy = userRequiredInfo.FullName;
						jobTicket.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
						db.Entry(jobTicket).State = EntityState.Modified;

						#region Manage History Table - Inserting Record
						//string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
						string approvedStatusText = "";
						if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
						{
							approvedStatusText = CommonString.Approved;
						}
						else if (request.ApprovedStatus == (int)ApprovedStatusEnum.Pending)
						{
							approvedStatusText = CommonString.UnApproved;
						}
						else
						{
							approvedStatusText = CommonString.Rejected;
						}
						JobTicketHistory jobTicketHistory = new JobTicketHistory()
						{
							JobTicketId = jobTicket.JobTicketId,
							EffectDate = DateTime.Now,
							Action = approvedStatusText,
							ChangesMadeBy = userRequiredInfo.FullName,
							Notes = request.RejectReason == null ? string.Empty : request.RejectReason
						};
						db.JobTicketHistory.Add(jobTicketHistory);

						#endregion

						db.SaveChanges();


						var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\JobTicketReview.html";
						string readdata = File.ReadAllText(path);
						var body = "";
						string replaceReason = Regex.Replace(readdata, "@JobTicket_Review", approvedStatusText);
						string customerName = db.Customer.Where(p => p.CustomerId == jobTicket.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
						string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == jobTicket.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();

						if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
						{
							var approved = "The Job Ticket No. <b>" + jobTicket.JobTicketNo + "</b> is approved by <b>" + jobTicket.ApprovedBy + "</b> for the customer <b>" + customerName + "</b>.";
							body = Regex.Replace(replaceReason, "@STATUS", approved);
							List<Guid> purchaseOrderIds = db.JobTicketsPOMapping.Where(p => p.JobTicketId == jobTicket.JobTicketId).Select(p => p.PurchaseOrderId).Distinct().ToList();
							jtmv.PurchaseOrderIds = purchaseOrderIds;
						}
						else if ((int)ApprovedStatusEnum.Pending == request.ApprovedStatus)
						{
							var approved = "The Job Ticket No. <b>" + jobTicket.JobTicketNo + "</b> is Unapprove by <b>" + jobTicket.ApprovedBy + "</b> for the customer <b>" + customerName + "</b>.";
							body = Regex.Replace(replaceReason, "@STATUS", approved);
							List<Guid> purchaseOrderIds = db.JobTicketsPOMapping.Where(p => p.JobTicketId == jobTicket.JobTicketId).Select(p => p.PurchaseOrderId).Distinct().ToList();
							jtmv.PurchaseOrderIds = purchaseOrderIds;
						}
						else
						{
							string rejectReason = request.RejectReason;
							var rejected = "The Job Ticket No. <b>" + jobTicket.JobTicketNo + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + jobTicket.ApprovedBy + "</b> the customer <b>" + customerName + "</b>.";
							body = Regex.Replace(replaceReason, "@STATUS", rejected);
						}

						string subject = "Job Ticket Review";
						var review = db.EmailNoticeRecipients.Where(p => p.Action == "FieldTicketReview").Select(p => p.Emails).FirstOrDefault();
						//var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");
						BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service", null));

						_CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.JobTicketApproval, jobTicket.JobTicketId.ToString(), adminUserId, userRequiredInfo.FullName, request.Id != Guid.Empty ? true : false);

						jtmv.Status = 1;
						jtmv.Name = jobTicket.JobTicketNo;
						jtmv.Id = jobTicket.JobTicketId;
						jtmv.Code = (int)HttpStatusCode.OK;
						jtmv.Message = $"Job Ticket status changed to {approvedStatusText} successfully.";

						response.Code = (int)HttpStatusCode.OK;
						response.Data = jtmv;
					}
					else
					{
						response.Message = CommonString.NoRecordFound;
						response.Code = (int)HttpStatusCode.NotFound;
					}

				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo ChangeApprovedStatus - {ex}");

				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
				return response;
			}
		}
		public void SendEmail(string review, string subject, string body, string title, Attachment attachment = null)
		{
			_emailHelper.SendEmail(review, subject, body, title, attachment);
		}

		public ApiResponseModel InvoiceChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				JobTicketInvoice jtInv = db.JobTicketInvoice.FirstOrDefault(p => p.Id == request.Id);

				JTApprovedModel jtmv = new JTApprovedModel();
				if (jtInv.IsStandalone)
				{
					response = _ApprovalsRequests.ChangeApprovedStatus(request, adminUserId, CommonString.StandAloneInvoiceApproval, true);
				}
				else
				{
					response = _ApprovalsRequests.ChangeApprovedStatus(request, adminUserId, CommonString.InvoiceApproval, true);
				}
				jtmv.Id = request.Id;
				jtmv.Name = jtInv.InvoiceNo.ToString();
				jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
				jtmv.Code = response.Code;
				jtmv.Message = response.Message;

				response.Data = jtmv;

				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo InvoiceChangeApprovedStatus - {ex}");

				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
				return response;
			}
		}

		public JobTicketEmployeeDetailViewModel AddEmployee(Guid userId, long customerId, long Id, Guid supervisorId, long branchId)
		{
			try
			{
				JobTicketEmployeeDetailViewModel jobTicketEmployeeDetailViewModel = new JobTicketEmployeeDetailViewModel();
				if (Id > 0)
				{
					jobTicketEmployeeDetailViewModel = (from jed in db.JobTicketEmployeeDetail
														join a in db.EmployeeTitle on jed.EmployeeTitleId equals a.EmployeeTitleId into aa
														from title in aa.DefaultIfEmpty()
														where jed.Id == Id
														select new JobTicketEmployeeDetailViewModel
														{
															Id = jed.Id,
															JobTicketId = jed.JobTicketId,
															EmployeeId = jed.EmployeeId,
															EmployeeTitleId = jed.EmployeeTitleId,
															EmployeeTitleName = title.EmployeeTitleName,
															UOMforCustomerAndVendorId = jed.UOMforCustomerAndVendorId,
															Hours = jed.Hours,
															Rate = jed.Rate,
															IsTaxApply = jed.IsTaxApply,
															TaxAmount = jed.TaxAmount,
															Amount = jed.Amount,
															Note = jed.Note,
															RefId = jed.RefId
														}).FirstOrDefault();
				}
				else
					jobTicketEmployeeDetailViewModel.RefId = Guid.NewGuid();
				// check login user role
				var rolename = (from u in db.Users // Emp title is supervisour then get user.
								join ur in db.UserRoleMapping on u.ID equals ur.UserId
								join r in db.Role on ur.RoleId equals r.RoleId
								where r.Status == (int)StatusEnum.Active
								where u.ID == userId
								select r.RoleName).ToList();

                //if (rolename.Contains("Super Admin"))
                //{
                //	//jobTicketEmployeeDetailViewModel.ListOfEmployee = (from ic in db.Employee
                //	//                                                       //join au in db.Users on ic.AssignedToId equals au.ID into aa
                //	//                                                       //from au in aa.DefaultIfEmpty()
                //	//                                                   where ic.Status == (int)StatusEnum.Active /*&& ic.IsContractor == "No"*/
                //	//                                                   //&& (ic.SupervisorId != null && ic.SupervisorId == supervisorId)
                //	//                                                   //&& (ic.AssignedToId == userId || ic.AssignedToId == null)
                //	//                                                   orderby ic.FirstName + ' ' + ic.LastName ascending
                //	//                                                   select new SelectListItem()
                //	//                                                   {
                //	//                                                       Text = ic.FirstName + ' ' + ic.LastName,
                //	//                                                       Value = ic.ID.ToString(),
                //	//                                                   }).ToList();
                //	jobTicketEmployeeDetailViewModel.ListOfEmployeeTitle = (from r in db.EmployeeTitle
                //															where r.Status == (int)StatusEnum.Active
                //															orderby r.EmployeeTitleName ascending
                //															select new SelectListItem()
                //															{
                //																Text = r.EmployeeTitleName,
                //																Value = r.EmployeeTitleId.ToString(),
                //															}).ToList();
                //}
                //else
                //{


                //var employeeId = db.Employee.FirstOrDefault(p => p.EmailId.Trim() == db.Users.FirstOrDefault(p => p.ID == userId).EmailId.Trim()).ID;
                //jobTicketEmployeeDetailViewModel.ListOfEmployeeTitle = (from r in db.EmployeeTitle
                //														join e in db.Employee
                //														on r.EmployeeTitleId equals e.EmployeeTitleId
                //														join asm in db.EmployeeAssignToMapping
                //														 on e.ID equals asm.EmployeeId
                //														where r.Status == (int)StatusEnum.Active && asm.AssignedToId == employeeId
                //														orderby r.EmployeeTitleName ascending
                //														select new SelectListItem()
                //														{
                //															Text = r.EmployeeTitleName,
                //															Value = r.EmployeeTitleId.ToString(),
                //														}).ToList();

																		jobTicketEmployeeDetailViewModel.ListOfEmployeeTitle = (
																			from r in db.EmployeeTitle
																			join e in db.Employee on r.EmployeeTitleId equals e.EmployeeTitleId
																			where r.Status == (int)StatusEnum.Active
																			select new { r.EmployeeTitleId, r.EmployeeTitleName }
																		)
																		.Distinct()
																		.OrderBy(x => x.EmployeeTitleName)
																		.Select(x => new SelectListItem
																		{
																			Text = x.EmployeeTitleName,
																			Value = x.EmployeeTitleId.ToString()
																		})
																		.ToList();



                //jobTicketEmployeeDetailViewModel.ListOfEmployee = (from asm in db.EmployeeAssignToMapping
                //                                                   join ep in db.Employee on asm.EmployeeId equals ep.ID
                //                                                   where asm.AssignedToId == employeeId
                //                                                   orderby ep.FirstName + " " + ep.LastName
                //                                                   select new SelectListItem()
                //                                                   {
                //                                                       Value = ep.ID.ToString(),
                //                                                       Text = ep.FirstName + " " + ep.LastName
                //                                                   }).ToList();

                //    //jobTicketEmployeeDetailViewModel.ListOfEmployee = (from ic in db.Users
                //    //                                                   where ic.Status == (int)StatusEnum.Active /*&& ic.IsContractor == "No"*/ &&
                //    //                                                   ic.ID != userId && (ic.SupervisorId != null && ic.SupervisorId == supervisorId)
                //    //                                                   orderby ic.FirstName + ' ' + ic.LastName ascending
                //    //                                                   select new SelectListItem()
                //    //                                                   {
                //    //                                                       Text = ic.FirstName + ' ' + ic.LastName,
                //    //                                                       Value = ic.ID.ToString(),
                //    //                                                   }).ToList();
                //}

                //jobTicketEmployeeDetailViewModel.ListOfEmployeeTitle = (from i in db.ItemCode
                //                                                        join ic in db.ItemCategory on i.ItemCategoryId equals ic.ItemCategoryId
                //                                                        where i.ApprovedStatus == (int)ApprovedStatusEnum.Approved && i.Status == (int)StatusEnum.Active && ic.ItemCategoryName.ToLower() == "employee"
                //                                                        orderby i.ItemDescription ascending
                //                                                        select new SelectListItem()
                //                                                        {
                //                                                            Text = i.ItemDescription,
                //                                                            Value = i.ItemCodeId.ToString()
                //                                                        }).ToList();



                //jobTicketEmployeeDetailViewModel.ListOfEmployeeChargesType = GetCustomerUnits(customerId);
                jobTicketEmployeeDetailViewModel.ListOfItemClass = (from ic in db.ItemClass
																	where ic.Status == (int)StatusEnum.Active
																	orderby ic.ItemClassName
																	select new SelectListItem
																	{
																		Value = ic.ItemClassId.ToString(),
																		Text = ic.ItemClassName
																	}).ToList();
				return jobTicketEmployeeDetailViewModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddEmployee - {ex}");
				return null;
			}
		}

		public JobTicketEmployeeDetailViewModel AddEmployeeOverTime(Guid userId, long customerId, Guid employeeId, long Id, bool isProjectMarkup, bool isDaily)
		{
			try
			{
				JobTicketEmployeeDetailViewModel jobTicketEmployeeDetailViewModel = new JobTicketEmployeeDetailViewModel();
				if (Id > 0)
				{
					jobTicketEmployeeDetailViewModel = (from jed in db.JobTicketEmployeeDetail
														join a in db.EmployeeTitle on jed.EmployeeTitleId equals a.EmployeeTitleId into aa
														from title in aa.DefaultIfEmpty()
														where jed.Id == Id
														select new JobTicketEmployeeDetailViewModel
														{
															Id = jed.Id,
															JobTicketId = jed.JobTicketId,
															EmployeeId = jed.EmployeeId,
															EmployeeTitleId = jed.EmployeeTitleId,
															EmployeeTitleName = title.EmployeeTitleName,
															UOMforCustomerAndVendorId = jed.UOMforCustomerAndVendorId,
															Hours = jed.Hours,
															Rate = jed.Rate,
															IsTaxApply = jed.IsTaxApply,
															TaxAmount = jed.TaxAmount,
															Amount = jed.Amount,
															Note = jed.Note,
															RefId = jed.RefId
														}).FirstOrDefault();
				}
				else
					jobTicketEmployeeDetailViewModel.RefId = Guid.NewGuid();
				// check login user role
				var rolename = (from u in db.Users // Emp title is supervisour then get user.
								join ur in db.UserRoleMapping on u.ID equals ur.UserId
								join r in db.Role on ur.RoleId equals r.RoleId
								where r.Status == (int)StatusEnum.Active
								where u.ID == userId
								select r.RoleName).ToList();

				if (rolename.Contains("Super Admin"))
				{
					jobTicketEmployeeDetailViewModel.ListOfEmployee = (from ic in db.Employee
																		   //join au in db.Users on ic.AssignedToId equals au.ID into aa
																		   //from au in aa.DefaultIfEmpty()
																	   where ic.Status == (int)StatusEnum.Active /*&& ic.IsContractor == "No"*/
																	   //&& (ic.SupervisorId != null && ic.SupervisorId == supervisorId)
																	   //&& (ic.AssignedToId == userId || ic.AssignedToId == null)
																	   orderby ic.FirstName + ' ' + ic.LastName ascending
																	   select new SelectListItem()
																	   {
																		   Text = ic.FirstName + ' ' + ic.LastName,
																		   Value = ic.ID.ToString(),
																	   }).ToList();
				}
				else
				{
					var crntEmployeeId = db.Employee.FirstOrDefault(p => p.EmailId.Trim() == db.Users.FirstOrDefault(p => p.ID == userId).EmailId.Trim()).ID;
					jobTicketEmployeeDetailViewModel.ListOfEmployee = (from asm in db.EmployeeAssignToMapping
																	   join ep in db.Employee on asm.EmployeeId equals ep.ID
																	   where asm.AssignedToId == crntEmployeeId
																	   orderby ep.FirstName + " " + ep.LastName
																	   select new SelectListItem()
																	   {
																		   Value = ep.ID.ToString(),
																		   Text = ep.FirstName + " " + ep.LastName
																	   }).ToList();

					//jobTicketEmployeeDetailViewModel.ListOfEmployee = (from ic in db.Users
					//                                                   where ic.Status == (int)StatusEnum.Active /*&& ic.IsContractor == "No"*/ &&
					//                                                   ic.ID != userId && (ic.SupervisorId != null && ic.SupervisorId == supervisorId)
					//                                                   orderby ic.FirstName + ' ' + ic.LastName ascending
					//                                                   select new SelectListItem()
					//                                                   {
					//                                                       Text = ic.FirstName + ' ' + ic.LastName,
					//                                                       Value = ic.ID.ToString(),
					//                                                   }).ToList();
				}

				jobTicketEmployeeDetailViewModel.ListOfEmployeeTitle = (from r in db.EmployeeTitle
																		where r.Status == (int)StatusEnum.Active
																		orderby r.EmployeeTitleName ascending
																		select new SelectListItem()
																		{
																			Text = r.EmployeeTitleName,
																			Value = r.EmployeeTitleId.ToString(),
																		}).ToList();
				jobTicketEmployeeDetailViewModel.UOMforCustomerAndVendorId = (from uomcv in db.UOMforCustomerAndVendor
																			  where (uomcv.UnitOfMeasureName.ToLower() == "hourly")
																			  && uomcv.Status == (int)StatusEnum.Active
																			  && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																			  && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
																			  select new
																			  {
																				  uomcv.Id
																			  }).FirstOrDefault().Id;
				decimal payRollRate = 0;
				if (isProjectMarkup)
				{
					EmployeePayrollSetting userPayroll = db.EmployeePayrollSetting.FirstOrDefault(p => p.EmployeeId == employeeId);
					if (userPayroll == null)
						payRollRate = 0;
					else
					{
						if (!isDaily)
						{
							payRollRate = userPayroll.DayRatePayRate.HasValue ? userPayroll.SupplementalWagesPayRate.Value : 0;
						}
						else
						{
							payRollRate = userPayroll.HourlyPayRate.HasValue ? userPayroll.SupplementalWagesPayRate.Value : 0;
						}
					}
				}
				else
				{
					//if (isDaily)
					//{
					//	payRollRate = (from uomcv in db.UOMforCustomerAndVendor
					//				   join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.CustomerPriceSheetId
					//				   where (uomcv.UnitOfMeasureName.ToLower() == "daily")
					//				   && uomcv.Status == (int)StatusEnum.Active
					//				   && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
					//				   && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
					//				   select new
					//				   {
					//					   cpd.Price
					//				   }).FirstOrDefault().Price;
					//}
					//else
					//{
					CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
					payRollRate = (from cpd in db.CustomerPriceSheetDetail
								   join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
								   where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
								   where
								   //cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved && 
								   cpd.IsDeleted == false
								   && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId && cpd.UOMForCustomerAndVendorId == jobTicketEmployeeDetailViewModel.UOMforCustomerAndVendorId
								   select new
								   {
									   cpd.Price
								   }).FirstOrDefault().Price;
					//}
				}
				jobTicketEmployeeDetailViewModel.Rate = payRollRate;

				return jobTicketEmployeeDetailViewModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddEmployee - {ex}");
				return null;
			}
		}

		public JobTicketContractEmployeeViewModel AddContractEmployee(Guid userId, Guid supervisorId, long customerId, long Id)
		{
			try
			{
				JobTicketContractEmployeeViewModel jobTicketContractEmployeeViewModel = new JobTicketContractEmployeeViewModel();
				if (Id > 0) // for Edit Mode
				{
					jobTicketContractEmployeeViewModel = (from jtc in db.JobTicketContractEmployee
														  join a in db.EmployeeTitle on jtc.EmployeeTitleId equals a.EmployeeTitleId into aa
														  from title in aa.DefaultIfEmpty()
														  where jtc.Id == Id
														  select new JobTicketContractEmployeeViewModel
														  {
															  Id = jtc.Id,
															  JobTicketId = jtc.JobTicketId,
															  EmployeeId = jtc.EmployeeId,
															  EmployeeTitleId = jtc.EmployeeTitleId,
															  EmployeeTitleName = title.EmployeeTitleName,
															  UOMforCustomerAndVendorId = jtc.UOMforCustomerAndVendorId,
															  Hours = jtc.Hours,
															  Rate = jtc.Rate,
															  IsTaxApply = jtc.IsTaxApply,
															  TaxAmount = jtc.TaxAmount,
															  Amount = jtc.Amount,
															  Note = jtc.Note,
															  RefId = jtc.RefId
														  }).FirstOrDefault();
				}
				else //for Add Mode
					jobTicketContractEmployeeViewModel.RefId = Guid.NewGuid();
				//jobTicketContractEmployeeViewModel.ListOfContractEmployee = (from ic in db.Users
				//                                                             where ic.Status == (int)StatusEnum.Active && ic.IsContractor == "Yes" &&
				//                                                              (ic.SupervisorId != null && ic.SupervisorId == supervisorId)
				//                                                             orderby ic.FirstName + ' ' + ic.LastName ascending
				//                                                             select new SelectListItem()
				//                                                             {
				//                                                                 Text = ic.FirstName + ' ' + ic.LastName,
				//                                                                 Value = ic.ID.ToString(),
				//                                                             }).ToList();
				var rolename = (from u in db.Users // Emp title is supervisour then get user.
								join ur in db.UserRoleMapping on u.ID equals ur.UserId
								join r in db.Role on ur.RoleId equals r.RoleId
								where r.Status == (int)StatusEnum.Active
								where u.ID == userId
								select r.RoleName).ToList();

				if (rolename.Contains("Super Admin"))
				{
					jobTicketContractEmployeeViewModel.ListOfContractEmployee = (from ic in db.Employee
																					 //join au in db.Users on ic.AssignedToId equals au.ID into aa
																					 //from au in aa.DefaultIfEmpty()
																				 where ic.Status == (int)StatusEnum.Active && ic.IsContractor == "Yes"/*&& ic.IsContractor == "No"*/
																				 //&& (ic.SupervisorId != null && ic.SupervisorId == supervisorId)
																				 //&& (ic.AssignedToId == userId || ic.AssignedToId == null)
																				 orderby ic.FirstName + ' ' + ic.LastName ascending
																				 select new SelectListItem()
																				 {
																					 Text = ic.FirstName + ' ' + ic.LastName,
																					 Value = ic.ID.ToString(),
																				 }).ToList();
				}
				else
				{
					var employeeId = db.Employee.FirstOrDefault(p => p.EmailId.Trim() == db.Users.FirstOrDefault(p => p.ID == userId).EmailId.Trim()).ID;
					jobTicketContractEmployeeViewModel.ListOfContractEmployee = (from asm in db.EmployeeAssignToMapping
																				 join ep in db.Employee on asm.EmployeeId equals ep.ID
																				 where asm.AssignedToId == employeeId && ep.IsContractor == "Yes"
																				 orderby ep.FirstName + " " + ep.LastName
																				 select new SelectListItem()
																				 {
																					 Value = ep.ID.ToString(),
																					 Text = ep.FirstName + " " + ep.LastName
																				 }).ToList();

					//jobTicketEmployeeDetailViewModel.ListOfEmployee = (from ic in db.Users
					//                                                   where ic.Status == (int)StatusEnum.Active /*&& ic.IsContractor == "No"*/ &&
					//                                                   ic.ID != userId && (ic.SupervisorId != null && ic.SupervisorId == supervisorId)
					//                                                   orderby ic.FirstName + ' ' + ic.LastName ascending
					//                                                   select new SelectListItem()
					//                                                   {
					//                                                       Text = ic.FirstName + ' ' + ic.LastName,
					//                                                       Value = ic.ID.ToString(),
					//                                                   }).ToList();
				}

				jobTicketContractEmployeeViewModel.ListOfEmployeeTitle = (from r in db.EmployeeTitle
																		  where r.Status == (int)StatusEnum.Active
																		  orderby r.EmployeeTitleName ascending
																		  select new SelectListItem()
																		  {
																			  Text = r.EmployeeTitleName,
																			  Value = r.EmployeeTitleId.ToString(),
																		  }).ToList();
				jobTicketContractEmployeeViewModel.ListOfEmployeeChargesType = GetCustomerUnits(customerId);
				return jobTicketContractEmployeeViewModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddContractEmployee - {ex}");
				return null;
			}
		}

		public JobTicketFleetDetailViewModel AddFleet(AddFleetInJobTicketModel request)//New Code 
		{
			try
			{
				JobTicketFleetDetailViewModel jobTicketFleetDetailViewModel = new JobTicketFleetDetailViewModel();
				if (request.Id > 0)
				{
					JobTicketFleetDetail jobTicketFleetDetail = db.JobTicketFleetDetail.FirstOrDefault(p => p.Id == request.Id);
					if (jobTicketFleetDetail != null)
					{
						jobTicketFleetDetailViewModel.Id = jobTicketFleetDetail.Id;
						jobTicketFleetDetailViewModel.JobTicketId = jobTicketFleetDetail.JobTicketId;
						jobTicketFleetDetailViewModel.FleetId = jobTicketFleetDetail.FleetId;
						jobTicketFleetDetailViewModel.UOMforCustomerAndVendorId = jobTicketFleetDetail.UOMforCustomerAndVendorId;
						jobTicketFleetDetailViewModel.Hours = jobTicketFleetDetail.Hours;
						jobTicketFleetDetailViewModel.Rate = jobTicketFleetDetail.Rate;
						jobTicketFleetDetailViewModel.IsTaxApply = jobTicketFleetDetail.IsTaxApply;
						jobTicketFleetDetailViewModel.TaxAmount = jobTicketFleetDetail.TaxAmount;
						jobTicketFleetDetailViewModel.Amount = jobTicketFleetDetail.Amount;
						jobTicketFleetDetailViewModel.Note = jobTicketFleetDetail.Note;
						jobTicketFleetDetailViewModel.RefId = jobTicketFleetDetail.RefId;
					}
				}
				jobTicketFleetDetailViewModel.RefId = Guid.NewGuid();
				#region Old Code 
				//jobTicketFleetDetailViewModel.ListOfAsset = (from ast in db.AssignAsset
				//                                             join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
				//                                             join po in db.PurchaseOrder on ast.PurchaseOrderId equals po.PurchaseOrderId
				//                                             join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
				//                                             from ac in aa.DefaultIfEmpty()
				//                                             where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
				//                                             && ast.AssetEventAndStatusId == 0
				//                                             && ast.IsDeleted == false
				//                                             && ic.Status == (int)StatusEnum.Active
				//                                             && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
				//                                             select new SelectListItem()
				//                                             {
				//                                                 Text = po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription,
				//                                                 Value = ast.Id.ToString()
				//                                             }).ToList(); 
				#endregion
				#region New Code For Adding New Asset Of Employee
				jobTicketFleetDetailViewModel.ListOfEquipment = (from ast in db.AssignAsset
																 join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
																 join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
																 from po in bb.DefaultIfEmpty()
																 join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
																 from ac in aa.DefaultIfEmpty()
																 where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
																 && ast.AssetEventAndStatusId == 0
																 && ast.IsDeleted == false
																 && ic.Status == (int)StatusEnum.Active
																 && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																 select new SelectListItem()
																 {
																	 Text = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemName : ast.AssignAssetNo + '-' + ic.ItemName,
																	 Value = ast.Id.ToString()
																 }).ToList();
				#endregion
				jobTicketFleetDetailViewModel.ListOfRateType = GetCustomerUnits(request.CustomerId);
				return jobTicketFleetDetailViewModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddFleet - {ex}");
				return null;
			}
		}

		public FillPurchaseOrderNo FillPurchaseOrderNo(PoToItemViewModel request, Guid userId)
		{
			try
			{
				List<AllPurchaseOrderNo> allPurchaseOrderNos = new List<AllPurchaseOrderNo>();
				List<AllPurchaseOrderNo> allUnUsedPurchaseOrderNos = new List<AllPurchaseOrderNo>();
				FillPurchaseOrderNo fillPurchaseOrderNo = new FillPurchaseOrderNo();
				if (request.PurchaseOrderId.Count > 0)
				{
					foreach (Guid item in request.PurchaseOrderId)
					{
						db.LoadStoredProc("dbo.SP_FillPurchaseOrderNo")
					   .WithSqlParam("CustomerId", request.CustomerId)
					   .WithSqlParam("UserId", userId)
					   .WithSqlParam("PurchaseOrderId", item)
					  .ExecuteStoredProc((handler) =>
					  {
						  allPurchaseOrderNos = handler.ReadToList<AllPurchaseOrderNo>().ToList();
					  });
					}

					foreach (var item in allPurchaseOrderNos)
					{
						var poitem = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						var usedItemInJobTicket = db.JobTicketsPOMapping.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						if (poitem != usedItemInJobTicket)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
						else if (item.PORecurringTypeId == 2)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}


					}

					fillPurchaseOrderNo.ListOfEquipmentTypePurchaseOrder = allUnUsedPurchaseOrderNos.Where(p => p.Name == "Equipment").Select(p => new SelectListItemCustome { Text = p.POName + " [" + p.Text + "]", Value = p.Value }).ToList();
					fillPurchaseOrderNo.ListOfHaulPurchaseOrder = allUnUsedPurchaseOrderNos.Where(p => p.Name == "Hauler").Select(p => new SelectListItemCustome { Text = p.POName + " [" + p.Text + "]", Value = p.Value }).ToList();
					fillPurchaseOrderNo.ListOfServicePurchaseOrder = allUnUsedPurchaseOrderNos
						.Where(p => p.Name == "Service")
						.Select(p =>
						{
							var itemCode = db.ItemCode.FirstOrDefault(x => x.ItemCodeId.ToString() == p.ItemCodeId);
							return new SelectListItemCustome
							{
								Text = p.POName + " [" + p.Text + "]",
								Value = p.Value,
								IsAsset = false,
								ItemDescription = itemCode?.ItemDescription ?? ""
							};
						}).ToList();
					fillPurchaseOrderNo.ListOfMaterialPurchaseOrder = allUnUsedPurchaseOrderNos.Where(p => p.Name == "Material").Select(p => new SelectListItemCustome { Text = p.POName + " [" + p.Text + "]", Value = p.Value }).ToList();
					fillPurchaseOrderNo.ListOfFleetPurchaseOrder = allUnUsedPurchaseOrderNos.Where(p => p.Name == "Fleet").Select(p => new SelectListItemCustome { Text = p.POName + " [" + p.Text + "]", Value = p.Value }).ToList();
				}
				else
				{
					db.LoadStoredProc("dbo.SP_FillPurchaseOrderNo")
					.WithSqlParam("CustomerId", request.CustomerId)
					.WithSqlParam("UserId", userId)
				   .ExecuteStoredProc((handler) =>
				   {
					   allPurchaseOrderNos = handler.ReadToList<AllPurchaseOrderNo>().ToList();
				   });

					//foreach (var item in allPurchaseOrderNos)
					//{
					//    var poitem = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
					//    var usedItemInJobTicket = db.JobTicketsPOMapping.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
					//    if (poitem != usedItemInJobTicket)
					//    {
					//        allUnUsedPurchaseOrderNos.Add(item);
					//    }
					//    else if (item.PORecurringTypeId == 2)
					//    {
					//        allUnUsedPurchaseOrderNos.Add(item);
					//    }
					//}
					foreach (var item in allPurchaseOrderNos.Where(p => p.Name == "Equipment"))
					{
						var poitem = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						var usedItemInJobTicket = db.JobTicketEquipmentsDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						if (poitem != usedItemInJobTicket)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
						else if (item.PORecurringTypeId == 2)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
					}
					foreach (var item in allPurchaseOrderNos.Where(p => p.Name == "Hauler"))
					{
						var poitem = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						var usedItemInJobTicket = db.JobTicketHaulDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						if (poitem != usedItemInJobTicket)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
						else if (item.PORecurringTypeId == 2)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
					}
					foreach (var item in allPurchaseOrderNos.Where(p => p.Name == "Service"))
					{
						var poitem = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						var usedItemInJobTicket = db.JobTicketServiceDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						if (poitem != usedItemInJobTicket)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
						else if (item.PORecurringTypeId == 2)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
					}
					foreach (var item in allPurchaseOrderNos.Where(p => p.Name == "Material"))
					{
						var poitem = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						var usedItemInJobTicket = db.JobTicketMaterialDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						if (poitem != usedItemInJobTicket)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
						else if (item.PORecurringTypeId == 2)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
					}
					foreach (var item in allPurchaseOrderNos.Where(p => p.Name == "Fleet"))
					{
						var poitem = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						var usedItemInJobTicket = db.JobTicketFleetDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
						if (poitem != usedItemInJobTicket)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
						else if (item.PORecurringTypeId == 2)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
					}



					fillPurchaseOrderNo.ListOfEquipmentTypePurchaseOrder = allUnUsedPurchaseOrderNos.Where(p => p.Name == "Equipment").Select(p => new SelectListItemCustome { Text = p.POName + " [" + p.Text + "]", Value = p.Value }).ToList();
					fillPurchaseOrderNo.ListOfHaulPurchaseOrder = allUnUsedPurchaseOrderNos.Where(p => p.Name == "Hauler").Select(p => new SelectListItemCustome { Text = p.POName + " [" + p.Text + "]", Value = p.Value }).ToList();
					fillPurchaseOrderNo.ListOfServicePurchaseOrder = allUnUsedPurchaseOrderNos
						.Where(p => p.Name == "Service")
						.Select(p =>
						{
							var itemCode = db.ItemCode.FirstOrDefault(x => x.ItemCodeId.ToString() == p.ItemCodeId);
							return new SelectListItemCustome
							{
								Text = p.POName + " [" + p.Text + "]",
								Value = p.Value,
								IsAsset = false,
								ItemDescription = itemCode?.ItemDescription ?? ""
							};
						}).ToList();
					fillPurchaseOrderNo.ListOfMaterialPurchaseOrder = allUnUsedPurchaseOrderNos.Where(p => p.Name == "Material").Select(p => new SelectListItemCustome { Text = p.POName + " [" + p.Text + "]", Value = p.Value }).ToList();
					fillPurchaseOrderNo.ListOfFleetPurchaseOrder = allUnUsedPurchaseOrderNos.Where(p => p.Name == "Fleet").Select(p => new SelectListItemCustome { Text = p.POName + " [" + p.Text + "]", Value = p.Value }).ToList();
				}
				return fillPurchaseOrderNo;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillPurchaseOrderNo - {ex}");
				return null;
			}
		}

		public FillPurchaseOrderNo FillEquipmentPurchaseOrderNo(PoToItemViewModel request, Guid userId)
		{
			try
			{
				string categoryIdsCsv = string.Join(",", request.Categories);
				FillPurchaseOrderNo fillPurchaseOrderNo = new FillPurchaseOrderNo();

				List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
				fillPurchaseOrderNo.ListOfRateType = customerUnitsList;

				List<AllPurchaseOrderNo> allPurchaseOrderNos = new List<AllPurchaseOrderNo>();
				List<AllPurchaseOrderNo> allUnUsedPurchaseOrderNos = new List<AllPurchaseOrderNo>();

				// db.LoadStoredProc("dbo.SP_JobTicketFillPOItemNo")
				// .WithSqlParam("CustomerId", request.CustomerId)
				// .WithSqlParam("UserId", userId)
				// .WithSqlParam("JobTypeId", request.JobClassTypeId)
				// .WithSqlParam("JTCategory", "Equipment")
				// .WithSqlParam("ProjectId", request.ProjectId)
				// .WithSqlParam("ItemClassId", categoryIdsCsv)
				//.ExecuteStoredProc((handler) =>
				//{
				//    allPurchaseOrderNos = handler.ReadToList<AllPurchaseOrderNo>().ToList();
				//});

				var command = db.LoadStoredProc("dbo.SP_JobTicketFillPOItemNo")
							.WithSqlParam("CustomerId", request.CustomerId)
							.WithSqlParam("BranchId", request.BranchLocationId)
							.WithSqlParam("UserId", userId)
							.WithSqlParam("JobTypeId", request.JobClassTypeId)
							.WithSqlParam("JTCategory", "Equipment")
							.WithSqlParam("ProjectId", request.ProjectId)
							.WithSqlParam("ItemClassId", categoryIdsCsv);

				command.CommandTimeout = 300;

				command.ExecuteStoredProc((handler) =>
				{
					allPurchaseOrderNos = handler.ReadToList<AllPurchaseOrderNo>().ToList();
				});

				foreach (var item in allPurchaseOrderNos)
				{
					//var poitemcount = (from p in db.PurchaseOrderDetail
					//                   //join ic in db.ItemCode on p.ItemCodeId equals ic.ItemCodeId
					//                   //join ps in db.PriceSheetMaster on ic.ItemCategoryId equals ps.CategoryId
					//                   //where ps.Status == (int)StatusEnum.Active
					//                   //join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
					//                   //where jtc.Status == (int)StatusEnum.Active
					//                   where  //jtc.Name.ToLower() == "equipment" && 
					//                         p.IsBillable == true && p.IsRelease == false && p.PurchaseOrderId.ToString() == item.POId
					//                         && p.ItemCodeId == new Guid(item.ItemCodeId)
					//                   select
					//                       p.PurchaseOrderDetailId).Distinct().Count();

					//var usedItemInJobTicket = db.JobTicketEquipmentsDetail.Where(p => p.PurchaseOrderId.ToString() == item.POId && p.EquipmentId == new Guid(item.ItemCodeId)).Count();
					//if (poitemcount != usedItemInJobTicket)
					//{
					//    allUnUsedPurchaseOrderNos.Add(item);
					//}
					//else 

					if (item.MeasureTypeName == "Time")  //For UOM Type Time Skip Received qty check 
					{
						allUnUsedPurchaseOrderNos.Add(item);
					}
					else
					{
						if (item.PORecurringTypeId == 1) // 1 Time PO QTy & Received QTY not same then PO show in List.
						{
							decimal jtqty = 0;
							jtqty = db.JobTicketEquipmentsDetail.Where(p => p.PurchaseOrderId.ToString() == item.POId && p.EquipmentId == new Guid(item.ItemCodeId)).Select(x => x.Quantity).Sum();
							if (jtqty < item.ReceiveQuantity)
							{
								allUnUsedPurchaseOrderNos.Add(item);
							}
						}
						else if (item.PORecurringTypeId == 2)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
					}
				}

				UserModel userRequiredInfo = (from a in db.Users
											  where a.Status != (int)StatusEnum.Deleted
											   && a.ID == userId
											  select new UserModel
											  {
												  FullName = a.FirstName + ' ' + a.LastName,
												  userRoles = (from ua in db.UserRoleMapping
															   join r in db.Role on ua.RoleId equals r.RoleId
															   where ua.UserId == userId
															   select r.RoleName
																				).ToList(),
											  }).FirstOrDefault();
				if (userRequiredInfo.userRoles.Contains("Super Admin"))
				{
					fillPurchaseOrderNo.ListOfEquipmentTypePurchaseOrder = allUnUsedPurchaseOrderNos.Select(p =>
							new SelectListItemCustome
							{
								Text = "PO" + p.Text + " - " + p.ItemName,  //p.POName + " [" + p.Text + "] - " + p.ItemName,
								Value = p.POId + "," + p.ItemCodeId,
								IsAsset = false
							}).ToList();
				}
				else
				{
					var employeeId = db.Employee.FirstOrDefault(p => p.EmailId.Trim() == db.Users.FirstOrDefault(p => p.ID == userId).EmailId.Trim()).ID;
					var assignedPOs = db.PurchaseOrderAssignToMapping
					.Where(p => p.AssignedToId == employeeId)
					.Select(p => p.PurchaseOrderId)
					.ToList();

					fillPurchaseOrderNo.ListOfEquipmentTypePurchaseOrder = allUnUsedPurchaseOrderNos
						.Where(p => assignedPOs.Contains(Guid.Parse(p.POId)))
						.Select(p => new SelectListItemCustome
						{
							Text = "PO" + p.Text + " - " + p.ItemName,
							Value = p.POId + "," + p.ItemCodeId,
							IsAsset = false
						}).ToList();
				}

				fillPurchaseOrderNo.ListOfEquipmentTypePurchaseOrder.AddRange((from ast in db.AssignAsset
																			   join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
																			   join ls in db.LeaseStartAsset on ast.Id equals ls.AssignAssetId
																			   where ls.CustomerId == request.CustomerId
																			   where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																			   join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
																			   from po in bb.DefaultIfEmpty()
																			   join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
																			   from ac in aa.DefaultIfEmpty()
																			   where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "equipment"
																			   && ast.AssetEventAndStatusId == 11
																			   && ast.IsDeleted == false
																			   select new SelectListItemCustome()
																			   {
																				   Text = ast.AssignAssetNo + " - " + ic.ItemName,
																				   Value = ast.Id.ToString() + "," + ic.ItemCodeId.ToString(),
																				   IsAsset = true
																			   }).Distinct().ToList());
				return fillPurchaseOrderNo;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillEquipmentPurchaseOrderNo - {ex}");
				return new FillPurchaseOrderNo
				{
					ListOfEquipmentTypePurchaseOrder = new List<SelectListItemCustome>()
				};
			}
		}

		public FillPurchaseOrderNo FillFleetPurchaseOrderNo(PoToItemViewModel request, Guid userId)
		{
			try
			{
				string categoryIdsCsv = string.Join(",", request.Categories);
				FillPurchaseOrderNo fillPurchaseOrderNo = new FillPurchaseOrderNo();

				List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
				fillPurchaseOrderNo.ListOfRateType = customerUnitsList;

				List<AllPurchaseOrderNo> allPurchaseOrderNos = new List<AllPurchaseOrderNo>();
				List<AllPurchaseOrderNo> allUnUsedPurchaseOrderNos = new List<AllPurchaseOrderNo>();

				var command = db.LoadStoredProc("dbo.SP_JobTicketFillPOItemNo")
						  .WithSqlParam("CustomerId", request.CustomerId)
						  .WithSqlParam("BranchId", request.BranchLocationId)
						  .WithSqlParam("UserId", userId)
						  .WithSqlParam("JobTypeId", request.JobClassTypeId)
						  .WithSqlParam("JTCategory", "Fleet")
						  .WithSqlParam("ProjectId", request.ProjectId)
						  .WithSqlParam("ItemClassId", categoryIdsCsv);

				command.CommandTimeout = 300;

				command.ExecuteStoredProc((handler) =>
				{
					allPurchaseOrderNos = handler.ReadToList<AllPurchaseOrderNo>().ToList();
				});

				foreach (var item in allPurchaseOrderNos)
				{
					//var poitemcount = (from p in db.PurchaseOrderDetail
					//                   join ic in db.ItemCode on p.ItemCodeId equals ic.ItemCodeId
					//                   join ps in db.PriceSheetMaster on ic.ItemCategoryId equals ps.CategoryId
					//                   where ps.Status == (int)StatusEnum.Active
					//                   join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
					//                   where jtc.Status == (int)StatusEnum.Active
					//                   where jtc.Name.ToLower() == "fleet" && p.IsBillable == true
					//                         && p.IsRelease == false && p.PurchaseOrderId.ToString() == item.POId
					//                         && p.ItemCodeId == new Guid(item.ItemCodeId)
					//                   select
					//                       p.PurchaseOrderDetailId).Distinct().Count();

					//var usedItemInJobTicket = db.JobTicketFleetDetail.Where(p => p.PurchaseOrderId.ToString() == item.POId && p.FleetId == new Guid(item.ItemCodeId)).Count();
					//if (poitemcount != usedItemInJobTicket)
					//{
					//    allUnUsedPurchaseOrderNos.Add(item);
					//}
					if (item.MeasureTypeName == "Time")  //For UOM Type Time Skip Received qty check 
					{
						allUnUsedPurchaseOrderNos.Add(item);
					}
					else
					{
						if (item.PORecurringTypeId == 1) // 1 Time PO QTy & Received QTY not same then PO show in List.
						{
							decimal jtqty = 0;
							jtqty = db.JobTicketFleetDetail.Where(p => p.PurchaseOrderId.ToString() == item.POId && p.FleetId == new Guid(item.ItemCodeId)).Select(x => x.Hours).Sum();
							if (jtqty < item.ReceiveQuantity)
							{
								allUnUsedPurchaseOrderNos.Add(item);
							}
						}
						else if (item.PORecurringTypeId == 2)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
					}
				}

				UserModel userRequiredInfo = (from a in db.Users
											  where a.Status != (int)StatusEnum.Deleted
											   && a.ID == userId
											  select new UserModel
											  {
												  FullName = a.FirstName + ' ' + a.LastName,
												  userRoles = (from ua in db.UserRoleMapping
															   join r in db.Role on ua.RoleId equals r.RoleId
															   where ua.UserId == userId
															   select r.RoleName
																				).ToList(),
											  }).FirstOrDefault();
				if (userRequiredInfo.userRoles.Contains("Super Admin"))
				{
					fillPurchaseOrderNo.ListOfFleetPurchaseOrder = allUnUsedPurchaseOrderNos.Select(p =>
				new SelectListItemCustome
				{
					Text = "PO-" + p.POName + " - " + p.ItemName, //p.POName + " [" + p.Text + "] - " + p.ItemName,
					Value = p.POId + "," + p.ItemCodeId,
					IsAsset = false
				}).ToList();
				}
				else
				{
					var employeeId = db.Employee.FirstOrDefault(p => p.EmailId.Trim() == db.Users.FirstOrDefault(p => p.ID == userId).EmailId.Trim()).ID;
					var assignedPOs = db.PurchaseOrderAssignToMapping
					.Where(p => p.AssignedToId == employeeId)
					.Select(p => p.PurchaseOrderId)
					.ToList();

					fillPurchaseOrderNo.ListOfFleetPurchaseOrder = allUnUsedPurchaseOrderNos
						.Where(p => assignedPOs.Contains(Guid.Parse(p.POId)))
						.Select(p => new SelectListItemCustome
						{
							Text = "PO-" + p.POName + " - " + p.ItemName,
							Value = p.POId + "," + p.ItemCodeId,
							IsAsset = false
						}).ToList();
				}

				fillPurchaseOrderNo.ListOfFleetPurchaseOrder.AddRange((from ast in db.AssignAsset
																	   join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
																	   join ls in db.LeaseStartAsset on ast.Id equals ls.AssignAssetId
																	   where ls.CustomerId == request.CustomerId
																	   where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																	   join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
																	   from po in bb.DefaultIfEmpty()
																	   join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
																	   from ac in aa.DefaultIfEmpty()
																	   where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
																	   && ast.AssetEventAndStatusId == 11
																	   && ast.IsDeleted == false
																	   select new SelectListItemCustome()
																	   {
																		   Text = ast.AssignAssetNo + " - " + ic.ItemName,
																		   Value = ast.Id.ToString() + "," + ic.ItemCodeId.ToString(),
																		   IsAsset = true
																	   }).Distinct().ToList());


				return fillPurchaseOrderNo;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillFleetPurchaseOrderNo - {ex}");
				return null;
			}
		}

		public FillPurchaseOrderNo FillHaulPurchaseOrderNo(PoToItemViewModel request, Guid userId)
		{
			try
			{
				string categoryIdsCsv = string.Join(",", request.Categories);
				FillPurchaseOrderNo fillPurchaseOrderNo = new FillPurchaseOrderNo();

				List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
				fillPurchaseOrderNo.ListOfRateType = customerUnitsList;

				List<AllPurchaseOrderNo> allPurchaseOrderNos = new List<AllPurchaseOrderNo>();
				List<AllPurchaseOrderNo> allUnUsedPurchaseOrderNos = new List<AllPurchaseOrderNo>();

				// db.LoadStoredProc("dbo.SP_JobTicketFillPOItemNo")
				// .WithSqlParam("CustomerId", request.CustomerId)
				// .WithSqlParam("UserId", userId)
				// .WithSqlParam("JobTypeId", request.JobClassTypeId)
				// .WithSqlParam("JTCategory", "Hauler")
				// .WithSqlParam("ProjectId", request.ProjectId)
				// .WithSqlParam("ItemClassId", categoryIdsCsv)
				//.ExecuteStoredProc((handler) =>
				//{
				//    allPurchaseOrderNos = handler.ReadToList<AllPurchaseOrderNo>().ToList();
				//});
				var command = db.LoadStoredProc("dbo.SP_JobTicketFillPOItemNo")
						   .WithSqlParam("CustomerId", request.CustomerId)
						   .WithSqlParam("BranchId", request.BranchLocationId)
						   .WithSqlParam("UserId", userId)
						   .WithSqlParam("JobTypeId", request.JobClassTypeId)
						   .WithSqlParam("JTCategory", "Hauler")
						   .WithSqlParam("ProjectId", request.ProjectId)
						   .WithSqlParam("ItemClassId", categoryIdsCsv);

				command.CommandTimeout = 300;

				command.ExecuteStoredProc((handler) =>
				{
					allPurchaseOrderNos = handler.ReadToList<AllPurchaseOrderNo>().ToList();
				});

				foreach (var item in allPurchaseOrderNos)
				{
					//var poitem = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId.ToString() == item.Value).Count();
					//var poitemcount = (from p in db.PurchaseOrderDetail
					//                   join ic in db.ItemCode on p.ItemCodeId equals ic.ItemCodeId
					//                   join ps in db.PriceSheetMaster on ic.ItemCategoryId equals ps.CategoryId
					//                   where ps.Status == (int)StatusEnum.Active
					//                   join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
					//                   where jtc.Status == (int)StatusEnum.Active
					//                   where jtc.Name.ToLower() == "hauler" && p.IsBillable == true
					//                         && p.IsRelease == false && p.PurchaseOrderId.ToString() == item.POId
					//                         && p.ItemCodeId == new Guid(item.ItemCodeId)
					//                   select
					//                       p.PurchaseOrderDetailId).Distinct().Count();

					//var usedItemInJobTicket = db.JobTicketHaulDetail.Where(p => p.PurchaseOrderId.ToString() == item.POId && p.HaulId == new Guid(item.ItemCodeId)).Count();
					//if (poitemcount != usedItemInJobTicket)
					//{
					//    allUnUsedPurchaseOrderNos.Add(item);
					//}
					if (item.MeasureTypeName == "Time")  //For UOM Type Time Skip Received qty check 
					{
						allUnUsedPurchaseOrderNos.Add(item);
					}
					else
					{
						if (item.PORecurringTypeId == 1) // 1 Time PO QTy & Received QTY not same then PO show in List.
						{
							decimal jtqty = 0;
							jtqty = db.JobTicketHaulDetail.Where(p => p.PurchaseOrderId.ToString() == item.POId && p.HaulId == new Guid(item.ItemCodeId)).Select(x => x.Quantity).Sum();
							if (jtqty < item.ReceiveQuantity)
							{
								allUnUsedPurchaseOrderNos.Add(item);
							}
						}
						else if (item.PORecurringTypeId == 2)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
					}
				}


				UserModel userRequiredInfo = (from a in db.Users
											  where a.Status != (int)StatusEnum.Deleted
											   && a.ID == userId
											  select new UserModel
											  {
												  FullName = a.FirstName + ' ' + a.LastName,
												  userRoles = (from ua in db.UserRoleMapping
															   join r in db.Role on ua.RoleId equals r.RoleId
															   where ua.UserId == userId
															   select r.RoleName
																				).ToList(),
											  }).FirstOrDefault();
				if (userRequiredInfo.userRoles.Contains("Super Admin"))
				{
					fillPurchaseOrderNo.ListOfHaulPurchaseOrder = allUnUsedPurchaseOrderNos.Select(p =>
				new SelectListItemCustome
				{
					Text = "PO" + p.Text + " - " + p.ItemName, //p.POName + " [" + p.Text + "] - " + p.ItemName,
					Value = p.POId + "," + p.ItemCodeId,
					IsAsset = false
				}).ToList();
				}
				else
				{
					var employeeId = db.Employee.FirstOrDefault(p => p.EmailId.Trim() == db.Users.FirstOrDefault(p => p.ID == userId).EmailId.Trim()).ID;
					var assignedPOs = db.PurchaseOrderAssignToMapping
					.Where(p => p.AssignedToId == employeeId)
					.Select(p => p.PurchaseOrderId)
					.ToList();

					fillPurchaseOrderNo.ListOfHaulPurchaseOrder = allUnUsedPurchaseOrderNos
						.Where(p => assignedPOs.Contains(Guid.Parse(p.POId)))
						.Select(p => new SelectListItemCustome
						{
							Text = "PO" + p.Text + " - " + p.ItemName,
							Value = p.POId + "," + p.ItemCodeId,
							IsAsset = false
						}).ToList();
				}

				fillPurchaseOrderNo.ListOfHaulPurchaseOrder.AddRange((from ast in db.AssignAsset
																	  join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
																	  where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																	  join ls in db.LeaseStartAsset on ast.Id equals ls.AssignAssetId
																	  where ls.CustomerId == request.CustomerId
																	  join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
																	  from po in bb.DefaultIfEmpty()
																	  join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
																	  from ac in aa.DefaultIfEmpty()
																	  where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "haul"
																	  && ast.AssetEventAndStatusId == 11
																	  && ast.IsDeleted == false
																	  select new SelectListItemCustome()
																	  {
																		  Text = ast.AssignAssetNo + " - " + ic.ItemName,
																		  Value = ast.Id.ToString() + "," + ic.ItemCodeId.ToString(),
																		  IsAsset = true
																	  }).Distinct().ToList());

				return fillPurchaseOrderNo;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillHaulPurchaseOrderNo - {ex}");
				return null;
			}
		}

		public FillPurchaseOrderNo FillServicePurchaseOrderNo(PoToItemViewModel request, Guid userId)
		{
			try
			{
				var fillPurchaseOrderNo = new FillPurchaseOrderNo
				{
					ListOfRateType = GetCustomerUnits(request.CustomerId)
				};

				// Step 1: Retrieve all purchase order items via stored procedure
				var categoryIdsCsv = string.Join(",", request.Categories);
				var allPurchaseOrderNos = new List<AllPurchaseOrderNo>();

				db.LoadStoredProc("dbo.SP_JobTicketFillPOItemNo")
					.WithSqlParam("CustomerId", request.CustomerId)
					.WithSqlParam("BranchId", request.BranchLocationId)
					.WithSqlParam("UserId", userId)
					.WithSqlParam("JobTypeId", request.JobClassTypeId)
					.WithSqlParam("JTCategory", "Service")
					.WithSqlParam("ProjectId", request.ProjectId)
					.WithSqlParam("ItemClassId", categoryIdsCsv)
					.ExecuteStoredProc(handler =>
					{
						allPurchaseOrderNos = handler.ReadToList<AllPurchaseOrderNo>().ToList();
					});

				// Step 2: Prepare lists for batch processing
				var poItemPairs = allPurchaseOrderNos
					.Select(x => new
					{
						POId = Guid.Parse(x.POId),
						ItemCodeId = Guid.Parse(x.ItemCodeId)
					})
					.ToList();

				var poIdList = poItemPairs.Select(p => p.POId).Distinct().ToList();
				var itemCodeIdList = poItemPairs.Select(p => p.ItemCodeId).Distinct().ToList();

				// Step 3: Retrieve job ticket usage in batch
				var jobTicketUsage = db.JobTicketServiceDetail
				.Where(x => x.PurchaseOrderId.HasValue
				&& poIdList.Contains(x.PurchaseOrderId.Value)
				&& itemCodeIdList.Contains(x.ServiceId))
				.GroupBy(x => new { x.PurchaseOrderId.Value, x.ServiceId })
				.Select(g => new
				{
					PurchaseOrderId = g.Key.Value,
					g.Key.ServiceId,
					Quantity = g.Sum(x => x.Quantity)
				})
				.ToList();

				// Step 4: Identify unused or underused purchase order items
				var allUnUsedPurchaseOrderNos = allPurchaseOrderNos.Where(item =>
				{
					if (item.MeasureTypeName == "Time")
						return true;

					var poId = Guid.Parse(item.POId);
					var itemCodeId = Guid.Parse(item.ItemCodeId);
					var usedQty = jobTicketUsage
						.FirstOrDefault(x => x.PurchaseOrderId == poId && x.ServiceId == itemCodeId)?.Quantity ?? 0;

					return item.PORecurringTypeId switch
					{
						1 => usedQty < item.ReceiveQuantity,
						2 => true,
						_ => false
					};
				}).ToList();

				// Step 5: Retrieve item descriptions in batch
				var itemCodeIds = allUnUsedPurchaseOrderNos.Select(x => Guid.Parse(x.ItemCodeId)).Distinct().ToList();
				var itemCodeMap = db.ItemCode
					.Where(x => itemCodeIds.Contains(x.ItemCodeId))
					.ToDictionary(x => x.ItemCodeId, x => x.ItemDescription ?? "");

				// Step 6: Determine user roles and permissions
				var user = db.Users.FirstOrDefault(u => u.ID == userId && u.Status != (int)StatusEnum.Deleted);
				var userRoles = db.UserRoleMapping
					.Where(r => r.UserId == userId)
					.Join(db.Role, ur => ur.RoleId, r => r.RoleId, (ur, r) => r.RoleName)
					.ToList();

				var isSuperAdmin = userRoles.Contains("Super Admin");
				var employee = db.Employee.FirstOrDefault(e => e.EmailId.Trim() == user.EmailId.Trim());
				var employeeId = employee?.ID;

				var assignedPOs = db.PurchaseOrderAssignToMapping
					.Where(p => p.AssignedToId == employeeId)
					.Select(p => p.PurchaseOrderId)
					.ToHashSet();

				// Step 7: Build dropdown list of service purchase orders
				var allowedPOItems = allUnUsedPurchaseOrderNos
					.Where(p => isSuperAdmin || assignedPOs.Contains(Guid.Parse(p.POId)))
					.Select(p =>
					{
						var itemCodeId = Guid.Parse(p.ItemCodeId);
						itemCodeMap.TryGetValue(itemCodeId, out var description);
						return new SelectListItemCustome
						{
							Text = "PO" + p.Text + " - " + p.ItemName,
							Value = p.POId + "," + p.ItemCodeId,
							IsAsset = false,
							ItemDescription = description
						};
					})
					.ToList();

				fillPurchaseOrderNo.ListOfServicePurchaseOrder = allowedPOItems;
				string subCustomerName = null;

				if (request.SubCustomerId.HasValue)
				{
					subCustomerName = db.Customer
						.Where(c => c.CustomerId == request.SubCustomerId.Value)
						.Select(c => c.CustomerName)
						.FirstOrDefault();
				}

				var itemCategoryId = db.ItemCategory
				.Where(x => x.IsSubCategory == true
				&& x.ParentCategoryId != null
				&& x.Status == (int)StatusEnum.Active
				&& x.ApprovedStatus == (int)ApprovedStatusEnum.Approved
				&& (x.CategoryDescription.Contains(subCustomerName) || x.ItemCategoryName == subCustomerName))
				.Select(x => x.ItemCategoryId)
				.FirstOrDefault();

				// Step 8: Append customer price sheet items (latest only)
				var latestCustomerPriceSheetId = db.CustomerPriceSheet
					.Where(x => x.CustomerId == request.CustomerId)
					.OrderByDescending(x => x.CreatedDate)
					.Select(x => x.CustomerPriceSheetId)
					.FirstOrDefault();

				var customerPriceSheetItems = (from cpsd in db.CustomerPriceSheetDetail
											   join ic in db.ItemCode on cpsd.ItemCodeId equals ic.ItemCodeId
											   where cpsd.CustomerPriceSheetId == latestCustomerPriceSheetId
											   && ic.Status == (int)StatusEnum.Active
											   && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
											   && cpsd.ItemCategoryId == itemCategoryId
											   select new SelectListItemCustome
											   {
												   Text = ic.ItemCodeName,
												   Value = Guid.Empty + "," + ic.ItemCodeId.ToString(),
												   IsAsset = false,
												   ItemDescription = ic.ItemDescription ?? ""
											   }).ToList();

				fillPurchaseOrderNo.ListOfServicePurchaseOrder.AddRange(customerPriceSheetItems);

				// Step 9: Append assigned assets for services
				var serviceAssets = (from ast in db.AssignAsset
									 join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
									 join ls in db.LeaseStartAsset on ast.Id equals ls.AssignAssetId
									 join ac in db.AssetCategory on ast.AssetCategoryId equals ac.AssetCategoryId
									 where ls.CustomerId == request.CustomerId
									 && ic.Status == (int)StatusEnum.Active
									 && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									 && ac.AssetCategoryName.ToLower() == "service"
									 && ast.AssetEventAndStatusId == 11
									 && !ast.IsDeleted
									 select new SelectListItemCustome
									 {
										 Text = ast.AssignAssetNo + " - " + ic.ItemName,
										 Value = ast.Id.ToString() + "," + ic.ItemCodeId.ToString(),
										 IsAsset = true,
										 ItemDescription = ic.ItemDescription ?? ""
									 }).Distinct().ToList();

				fillPurchaseOrderNo.ListOfServicePurchaseOrder.AddRange(serviceAssets);

				return fillPurchaseOrderNo;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillServicePurchaseOrderNo - {ex}");
				return null;
			}
		}

		public FillPurchaseOrderNo FillMaterialPurchaseOrderNo(PoToItemViewModel request, Guid userId)
		{
			try
			{
				string categoryIdsCsv = string.Join(",", request.Categories);
				FillPurchaseOrderNo fillPurchaseOrderNo = new FillPurchaseOrderNo();

				List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
				fillPurchaseOrderNo.ListOfRateType = customerUnitsList;

				List<AllPurchaseOrderNo> allPurchaseOrderNos = new List<AllPurchaseOrderNo>();
				List<AllPurchaseOrderNo> allUnUsedPurchaseOrderNos = new List<AllPurchaseOrderNo>();

				// db.LoadStoredProc("dbo.SP_JobTicketFillPOItemNo")
				// .WithSqlParam("CustomerId", request.CustomerId)
				// .WithSqlParam("UserId", userId)
				// .WithSqlParam("JobTypeId", request.JobClassTypeId)
				// .WithSqlParam("JTCategory", "Material")
				// .WithSqlParam("ProjectId", request.ProjectId)
				// .WithSqlParam("CategoryIds", categoryIdsCsv)
				//.ExecuteStoredProc((handler) =>
				//{
				//    allPurchaseOrderNos = handler.ReadToList<AllPurchaseOrderNo>().ToList();
				//});

				var command = db.LoadStoredProc("dbo.SP_JobTicketFillPOItemNo")
						  .WithSqlParam("CustomerId", request.CustomerId)
						  .WithSqlParam("BranchId", request.BranchLocationId)
						  .WithSqlParam("UserId", userId)
						  .WithSqlParam("JobTypeId", request.JobClassTypeId)
						  .WithSqlParam("JTCategory", "Material")
						  .WithSqlParam("ProjectId", request.ProjectId)
						  .WithSqlParam("ItemClassId", categoryIdsCsv);

				command.CommandTimeout = 300;

				command.ExecuteStoredProc((handler) =>
				{
					allPurchaseOrderNos = handler.ReadToList<AllPurchaseOrderNo>().ToList();
				});

				foreach (var item in allPurchaseOrderNos)
				{

					//var poitemcount = (from p in db.PurchaseOrderDetail
					//                   join ic in db.ItemCode on p.ItemCodeId equals ic.ItemCodeId
					//                   join ps in db.PriceSheetMaster on ic.ItemCategoryId equals ps.CategoryId
					//                   where ps.Status == (int)StatusEnum.Active
					//                   join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
					//                   where jtc.Status == (int)StatusEnum.Active
					//                   where jtc.Name.ToLower() == "material" && p.IsBillable == true
					//                         && p.IsRelease == false && p.PurchaseOrderId.ToString() == item.POId
					//                         && p.ItemCodeId == new Guid(item.ItemCodeId)
					//                   select
					//                       p.PurchaseOrderDetailId).Distinct().Count();

					//var usedItemInJobTicket = db.JobTicketMaterialDetail.Where(p => p.PurchaseOrderId.ToString() == item.POId && p.MaterialId == new Guid(item.ItemCodeId)).Count();
					//if (poitemcount != usedItemInJobTicket)
					//{
					//    allUnUsedPurchaseOrderNos.Add(item);
					//}

					if (item.MeasureTypeName == "Time")  //For UOM Type Time Skip Received qty check 
					{
						allUnUsedPurchaseOrderNos.Add(item);
					}
					else
					{
						if (item.PORecurringTypeId == 1) // 1 Time PO QTy & Received QTY not same then PO show in List.
						{
							decimal jtqty = 0;
							jtqty = db.JobTicketMaterialDetail.Where(p => p.PurchaseOrderId.ToString() == item.POId && p.MaterialId == new Guid(item.ItemCodeId)).Select(x => x.Quantity).Sum();
							if (jtqty < item.ReceiveQuantity)
							{
								allUnUsedPurchaseOrderNos.Add(item);
							}
						}
						else if (item.PORecurringTypeId == 2)
						{
							allUnUsedPurchaseOrderNos.Add(item);
						}
					}
				}

				UserModel userRequiredInfo = (from a in db.Users
											  where a.Status != (int)StatusEnum.Deleted
											   && a.ID == userId
											  select new UserModel
											  {
												  FullName = a.FirstName + ' ' + a.LastName,
												  userRoles = (from ua in db.UserRoleMapping
															   join r in db.Role on ua.RoleId equals r.RoleId
															   where ua.UserId == userId
															   select r.RoleName
																				).ToList(),
											  }).FirstOrDefault();
				if (userRequiredInfo.userRoles.Contains("Super Admin"))
				{
					fillPurchaseOrderNo.ListOfMaterialPurchaseOrder = allUnUsedPurchaseOrderNos.Select(p =>
			   new SelectListItemCustome
			   {
				   Text = "PO" + p.Text + " - " + p.ItemName,  //p.POName + " [" + p.Text + "] - " + p.ItemName,
				   Value = p.POId + "," + p.ItemCodeId,
				   IsAsset = false
			   }).ToList();
				}
				else
				{
					var employeeId = db.Employee.FirstOrDefault(p => p.EmailId.Trim() == db.Users.FirstOrDefault(p => p.ID == userId).EmailId.Trim()).ID;
					var assignedPOs = db.PurchaseOrderAssignToMapping
					.Where(p => p.AssignedToId == employeeId)
					.Select(p => p.PurchaseOrderId)
					.ToList();

					fillPurchaseOrderNo.ListOfMaterialPurchaseOrder = allUnUsedPurchaseOrderNos
						.Where(p => assignedPOs.Contains(Guid.Parse(p.POId)))
						.Select(p => new SelectListItemCustome
						{
							Text = "PO" + p.Text + " - " + p.ItemName,
							Value = p.POId + "," + p.ItemCodeId,
							IsAsset = false
						}).ToList();
				}

				fillPurchaseOrderNo.ListOfMaterialPurchaseOrder.AddRange((from ast in db.AssignAsset
																		  join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
																		  join ls in db.LeaseStartAsset on ast.Id equals ls.AssignAssetId
																		  where ls.CustomerId == request.CustomerId
																		  where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																		  join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
																		  from po in bb.DefaultIfEmpty()
																		  join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
																		  from ac in aa.DefaultIfEmpty()
																		  where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "material"
																		  && ast.AssetEventAndStatusId == 11
																		  && ast.IsDeleted == false
																		  select new SelectListItemCustome()
																		  {
																			  Text = ast.AssignAssetNo + " - " + ic.ItemName,
																			  Value = ast.Id.ToString() + "," + ic.ItemCodeId.ToString(),
																			  IsAsset = true
																		  }).Distinct().ToList());
				return fillPurchaseOrderNo;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillMaterialPurchaseOrderNo - {ex}");
				return null;
			}
		}

		public string GenerateJobTicketNo()
		{
			//var lastNo = db.Invoice.OrderByDescending(p => p.InvoiceNo).FirstOrDefault()?.InvoiceNo; // not working corretly
			AutoNumberModel model = new AutoNumberModel();
			db.LoadStoredProc("dbo.SP_AutoNumber")
			  .WithSqlParam("Action", "JobTicket")
			  .ExecuteStoredProc((handler) =>
			  {
				  model = handler.ReadToList<AutoNumberModel>().FirstOrDefault();
			  });
			string lastNo = "";
			if (model == null)
			{
				lastNo = "1";
			}
			else
			{
				lastNo = model.AutoNo;
				if (string.IsNullOrEmpty(lastNo))
					lastNo = "1";
				else
				{
					long incrementValue = Convert.ToInt32(lastNo) + 1;
					lastNo = incrementValue.ToString();
				}
			}
			return lastNo;
		}

		#region Fleet
		public JobTicketFleetDetailViewModel AddNewFleets(PoToItemViewModel request)
		{
			try
			{
				//decimal taxPercentage = GetTaxPercentage(request.CustomerId, request.JobClassTypeId, request.LeaseLocationId, request.BranchLocationId);
				List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
				//CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == request.CustomerId);

				JobTicketFleetDetailViewModel jobTicketEquipmentsDetailViewModels = new JobTicketFleetDetailViewModel();

				var usedItem = (from jed in db.JobTicketFleetDetail
								join itm in db.ItemCode on jed.FleetId equals itm.ItemCodeId
								where request.PurchaseOrderId.Any(u => u == jed.PurchaseOrderId.Value)
								select new
								{
									itm.ItemCodeId
								}).Distinct().ToList();

				List<SelectListItem> ItemList = new List<SelectListItem>();

				var poid = request.PurchaseOrderId.FirstOrDefault();

				var RecuringID = db.PurchaseOrder.Where(p => p.PurchaseOrderId == poid).Select(p => p.PORecurringTypeId).FirstOrDefault();
				if (request.JobTicketId == Guid.Empty && RecuringID != 1)
				{
					ItemList = (from pod in db.PurchaseOrderDetail
								join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
								join ps in db.PriceSheetMaster on itm.ItemCategoryId equals ps.CategoryId
								where ps.Status == 1
								join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
								where jtc.Status == 1
								where (request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId))
									  && pod.IsRelease == false
									  && pod.IsBillable == true
									  && jtc.Name.ToLower() == "fleet"

								select new SelectListItem()
								{
									Text = itm.ItemName,
									Value = itm.ItemCodeId.ToString(),
								}).Distinct().ToList();
				}
				else
				{
					ItemList = (from pod in db.PurchaseOrderDetail
								join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
								join ps in db.PriceSheetMaster on itm.ItemCategoryId equals ps.CategoryId
								where ps.Status == 1
								join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
								where jtc.Status == 1
								where (request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId))
									  && pod.IsRelease == false
									  && pod.IsBillable == true
									  && !usedItem.Select(s => s.ItemCodeId).Contains(itm.ItemCodeId)
									  && jtc.Name.ToLower() == "fleet"

								select new SelectListItem()
								{
									Text = itm.ItemName,
									Value = itm.ItemCodeId.ToString(),
								}).Distinct().ToList();
				}



				//var ItemList = (from pod in db.PurchaseOrderDetail
				//                join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
				//                where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId)
				//                      && pod.IsRelease == false
				//                      && pod.IsBillable == true
				//                select new SelectListItem()
				//                {
				//                    Text = itm.ItemDescription,
				//                    Value = itm.ItemCodeId.ToString(),
				//                }).Distinct().ToList();
				// remove used item in list
				if (request.UsedItemIds != null)
				{
					jobTicketEquipmentsDetailViewModels.ListOfEquipment = ItemList.Where(p => !request.UsedItemIds.Contains(Guid.Parse(p.Value))).ToList();
				}
				else
				{
					jobTicketEquipmentsDetailViewModels.ListOfEquipment = ItemList;
				}

				if (jobTicketEquipmentsDetailViewModels.ListOfEquipment.Count() > 0)
				{
					jobTicketEquipmentsDetailViewModels.ListOfRateType = customerUnitsList;
				}

				jobTicketEquipmentsDetailViewModels.PurchaseOrderId = request.PurchaseOrderId.FirstOrDefault();

				if (jobTicketEquipmentsDetailViewModels.ListOfEquipment.Count() <= 1)
				{
					jobTicketEquipmentsDetailViewModels.RemovePurchaseOrderId = request.PurchaseOrderId.FirstOrDefault();
				}

				return jobTicketEquipmentsDetailViewModels;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddNewFleets - {ex}");
				return null;
			}
		}

		public AssignAssetJobTicketResponseModel GetAssetIdToItem(Guid assignAseetId, long customerId)
		{
			try
			{
				AssignAssetJobTicketResponseModel assignAssetJobTicketResponseModel = new AssignAssetJobTicketResponseModel();
				List<SelectListItem> customerUnitsList = GetCustomerUnits(customerId);

				assignAssetJobTicketResponseModel.ItemList = (from ast in db.AssignAsset
															  join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
															  where ast.Id == assignAseetId
															  && ast.IsDeleted == false
															  select new SelectListItem()
															  {
																  Text = ic.ItemName,
																  Value = ic.ItemCodeId.ToString()
															  }).FirstOrDefault();
				assignAssetJobTicketResponseModel.ListOfRateType = customerUnitsList;
				return assignAssetJobTicketResponseModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetFleetPOItem - {ex}");
				return null;
			}
		}

		public ApiResponseModel GetFleetPOItem(Guid equipmentId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{

				JobTicketFleetDetailViewModel jobTicketFleetsDetailViewModels = new JobTicketFleetDetailViewModel();

				if (purchaseId != null && purchaseId != Guid.Empty && !isAsset)
				{
					//for default qty 1 load 
					//decimal receivedQty = (from POR in db.PurchaseOrderReceiveItems
					//                       join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
					//                       where POR.PurchaseOrderId == purchaseId && PORD.ItemCodeId == equipmentId
					//                       select
					//                        PORD.ReceiveQty
					//                        ).Sum();
					jobTicketFleetsDetailViewModels = (from pod in db.PurchaseOrderDetail
													   join uomcv in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals uomcv.Id into aa
													   from uomcv in aa.DefaultIfEmpty()
													   join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
													   where pod.PurchaseOrderId == purchaseId && pod.IsRelease == false
															 && pod.IsBillable == true && pod.ItemCodeId == equipmentId
													   select new JobTicketFleetDetailViewModel()
													   {
														   PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
														   //Hours = pod.ReceivedQty,
														   //Hours = receivedQty,
														   Hours = 1,
														   Rate = 0,
														   IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
														   TaxAmount = 0,      //taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
														   UnitPrice = pod.UnitPrice,
														   UOMforCustomerAndVendorId = pod.UOMforCustomerAndVendorId,
														   UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName
													   }).FirstOrDefault();



				}
				if (jobTicketFleetsDetailViewModels != null)
				{
					//for qty default load 1 so
					//Received Qty Minus JT Used Qty = Remaining Qty
					//var jtfleetQty = db.JobTicketFleetDetail.Where(x => x.PurchaseOrderId == purchaseId && x.FleetId == equipmentId).Select(r => r.Hours).Sum();
					//jobTicketFleetsDetailViewModels.Hours = jobTicketFleetsDetailViewModels != null ? jobTicketFleetsDetailViewModels.Hours - jtfleetQty : jtfleetQty;
					decimal MarkUpPercentage = 0;
					CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId);
					if (customerPriceSheet != null)
					{
						MarkUpPercentage = customerPriceSheet.MarkUpPercentage;
					}
					if (isAsset)
					{
						var IsRateFromMarkup = false;
						if (projectId != null && projectId != Guid.Empty)
							IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
										 && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
						if (IsRateFromMarkup)
						{
							jobTicketFleetsDetailViewModels.IsRateFromMarkup = true;
						}
						else
						{
							jobTicketFleetsDetailViewModels.IsRateFromMarkup = false;
						}
						var totalPOTax = db.AssignAsset.Where(x => x.Id == purchaseId).Sum(r => r.Cost);
						jobTicketFleetsDetailViewModels.Rate = totalPOTax + (totalPOTax * MarkUpPercentage / 100);
					}
					else if (projectId != null && IsCheckInProject) // bill type Bid or change order
					{
						var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
						var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == equipmentId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
						var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									  && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
						if (IsRateFromMarkup)
						{

							jobTicketFleetsDetailViewModels.IsRateFromMarkup = true;
							jobTicketFleetsDetailViewModels.Rate = jobTicketFleetsDetailViewModels.UnitPrice + ((jobTicketFleetsDetailViewModels.UnitPrice * ItemTaxRatesDetail) / 100);
						}
						else
						{
							var PoAmountWithTax = jobTicketFleetsDetailViewModels.UnitPrice + ((jobTicketFleetsDetailViewModels.UnitPrice * ItemTaxRatesDetail) / 100);
							jobTicketFleetsDetailViewModels.IsRateFromMarkup = false;
							jobTicketFleetsDetailViewModels.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
						}
					}
					else // LOE, Time & Material, Work Order, Yard
					{
						var vendor = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId);
						long? vendorId = null;
						if (vendor.VendorId != null)
						{
							vendorId = vendor.VendorId;
						}
						var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == equipmentId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
						var PoAmountWithTax = jobTicketFleetsDetailViewModels.UnitPrice + ((jobTicketFleetsDetailViewModels.UnitPrice * ItemTaxRatesDetail) / 100);
						jobTicketFleetsDetailViewModels.IsRateFromMarkup = false;
						jobTicketFleetsDetailViewModels.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
					}
					var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId).CustomerPriceSheetId;
					jobTicketFleetsDetailViewModels.ListOfRateType = (from cpd in db.CustomerPriceSheetDetail
																	  join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
																	  from uom in aa.DefaultIfEmpty()
																	  where uom.Status == (int)StatusEnum.Active
																		  && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																		  && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
																		  //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																		  && cpd.CustomerPriceSheetId == customerPriceSheetid
																		   && cpd.IsDeleted == false && cpd.ItemCodeId == equipmentId
																	  select new SelectListItem()
																	  {
																		  Text = uom.UnitOfMeasureName,
																		  Value = uom.Id.ToString(),
																	  }).ToList();


					response.Data = jobTicketFleetsDetailViewModels;
				}

				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetFleetPOItem - {ex}");
				return null;
			}
		}

		public ApiResponseModel GetEmployeeUOM(Guid employeeTitleId, Guid projectId, long custId)
		{
			var response = new ApiResponseModel();
			try
			{
				var employeeTitleUOM = new EmployeeTitleUOM();
				var standardUOMs = new[] { "hourly", "daily", "weekly", "monthly" };

				// Check if project is using markup pricing
				var projectIsMarkup = projectId != Guid.Empty &&
									  db.Project.FirstOrDefault(p => p.ProjectId == projectId)?.IsRateFromMarkup == true;

				if (projectIsMarkup)
				{
					employeeTitleUOM.ListOfEmployeeChargesType = GetStandardCustomerUOMs(standardUOMs);
					employeeTitleUOM.IsProjectMarkup = true;
					response.Data = employeeTitleUOM;
					return response;
				}

				// Fetch Employee Title
				var employeeTitle = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == employeeTitleId);
				if (employeeTitle == null)
				{
					response.Message = "Employee Title not found.";
					return response;
				}

				var customerPriceSheet = db.CustomerPriceSheet
					.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId);

				if (customerPriceSheet == null)
				{
					response.Message = "Customer price sheet not found.";
					return response;
				}

				// Fetch matching item codes by title name
				var matchingItemCodes = db.ItemCode
					.Where(p => p.Status == (int)StatusEnum.Active &&
								p.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
								p.ItemDescription != null &&
								p.ItemDescription.ToLower().Contains(employeeTitle.EmployeeTitleName.Trim().ToLower()))
					.ToList();

				// Find matching item code that exists in the price sheet
				var matchedItemCode = matchingItemCodes
					.FirstOrDefault(ic => db.CustomerPriceSheetDetail.Any(cpd =>
						cpd.ItemCodeId == ic.ItemCodeId &&
						cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId &&
						!cpd.IsDeleted));

				List<SelectListItem> customerUnits = new();

				if (matchedItemCode != null)
				{
					customerUnits = (from cpd in db.CustomerPriceSheetDetail
									 join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id
									 where uom.Status == (int)StatusEnum.Active &&
										   uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
										   uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer &&
										   cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId &&
										   cpd.ItemCodeId == matchedItemCode.ItemCodeId &&
										   !cpd.IsDeleted
									 select new SelectListItem
									 {
										 Text = uom.UnitOfMeasureName,
										 Value = uom.Id.ToString()
									 }).Distinct().ToList();
				}

				// Optional fallback logic if no UOMs found
				// if (!customerUnits.Any())
				// {
				//     customerUnits = GetStandardCustomerUOMs(standardUOMs);
				// }

				employeeTitleUOM.ListOfEmployeeChargesType = customerUnits;
				employeeTitleUOM.IsProjectMarkup = false;

				response.Data = employeeTitleUOM;
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicket GetEmployeeUOM - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = "Get UOM failed.";
				return response;
			}
		}

		#region Helper Methods

		private List<SelectListItem> GetStandardCustomerUOMs(string[] standardUOMs)
		{
			return db.UOMforCustomerAndVendor
				.Where(u => standardUOMs.Contains(u.UnitOfMeasureName.ToLower()) &&
							u.Status == (int)StatusEnum.Active &&
							u.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
							u.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer)
				.OrderBy(u => u.CreatedDate)
				.Select(u => new SelectListItem
				{
					Text = u.UnitOfMeasureName,
					Value = u.Id.ToString()
				}).ToList();
		}

		#endregion

		#endregion

		#region Equipment
		public JobTicketEquipmentsDetailViewModel AddNewEquipments(PoToItemViewModel request)
		{
			try
			{
				//decimal taxPercentage = GetTaxPercentage(request.CustomerId, request.JobClassTypeId, request.LeaseLocationId, request.BranchLocationId);
				List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
				//CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == request.CustomerId);

				JobTicketEquipmentsDetailViewModel jobTicketEquipmentsDetailViewModels = new JobTicketEquipmentsDetailViewModel();

				var usedItem = (from jed in db.JobTicketEquipmentsDetail
								join itm in db.ItemCode on jed.EquipmentId equals itm.ItemCodeId
								where request.PurchaseOrderId.Any(u => u == jed.PurchaseOrderId.Value)
								select new
								{
									itm.ItemCodeId
								}).Distinct().ToList();

				List<SelectListItem> ItemList = new List<SelectListItem>();

				var poid = request.PurchaseOrderId.FirstOrDefault();

				var RecuringID = db.PurchaseOrder.Where(p => p.PurchaseOrderId == poid).Select(p => p.PORecurringTypeId).FirstOrDefault();
				if (request.JobTicketId == Guid.Empty && RecuringID != 1)
				{
					ItemList = (from pod in db.PurchaseOrderDetail
								join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
								join ps in db.PriceSheetMaster on itm.ItemCategoryId equals ps.CategoryId
								where ps.Status == 1
								join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
								where jtc.Status == 1
								where (request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId))
									  && pod.IsRelease == false
									  && pod.IsBillable == true
									  && jtc.Name.ToLower() == "equipment"
								select new SelectListItem()
								{
									Text = itm.ItemName,
									Value = itm.ItemCodeId.ToString(),
								}).Distinct().ToList();
				}
				else
				{
					ItemList = (from pod in db.PurchaseOrderDetail
								join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
								join ps in db.PriceSheetMaster on itm.ItemCategoryId equals ps.CategoryId
								where ps.Status == 1
								join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
								where jtc.Status == 1
								where (request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId))
									  && pod.IsRelease == false
									  && pod.IsBillable == true
									  && !usedItem.Select(s => s.ItemCodeId).Contains(itm.ItemCodeId)
									  && jtc.Name.ToLower() == "equipment"
								select new SelectListItem()
								{
									Text = itm.ItemName,
									Value = itm.ItemCodeId.ToString(),
								}).Distinct().ToList();
				}
				// remove used item in list
				if (request.UsedItemIds != null)
				{
					jobTicketEquipmentsDetailViewModels.ListOfEquipment = ItemList.Where(p => !request.UsedItemIds.Contains(Guid.Parse(p.Value))).ToList();
				}
				else
				{
					jobTicketEquipmentsDetailViewModels.ListOfEquipment = ItemList;
				}

				if (jobTicketEquipmentsDetailViewModels.ListOfEquipment.Count() > 0)
				{
					jobTicketEquipmentsDetailViewModels.ListOfEquipmentChargesType = customerUnitsList;
				}

				jobTicketEquipmentsDetailViewModels.PurchaseOrderId = request.PurchaseOrderId.FirstOrDefault();

				if (jobTicketEquipmentsDetailViewModels.ListOfEquipment.Count() <= 1)
				{
					jobTicketEquipmentsDetailViewModels.RemovePurchaseOrderId = request.PurchaseOrderId.FirstOrDefault();
				}

				return jobTicketEquipmentsDetailViewModels;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddNewEquipments - {ex}");
				return null;
			}
		}

		public ApiResponseModel GetEquipmentsPOItem(Guid equipmentId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				JobTicketEquipmentsDetailViewModel jobTicketEquipmentsDetailViewModels = new JobTicketEquipmentsDetailViewModel();
				if (purchaseId != null && purchaseId != Guid.Empty && !isAsset)
				{
					//for qty default load 1 so
					//decimal receivedQty = (from POR in db.PurchaseOrderReceiveItems
					//                       join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
					//                       where POR.PurchaseOrderId == purchaseId && PORD.ItemCodeId == equipmentId
					//                       select
					//                        PORD.ReceiveQty
					//                       ).Sum();
					jobTicketEquipmentsDetailViewModels = (from pod in db.PurchaseOrderDetail
														   join uomcv in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals uomcv.Id into aa
														   from uomcv in aa.DefaultIfEmpty()
															   //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId into bb
															   //from uom in bb.DefaultIfEmpty()
														   join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
														   where pod.PurchaseOrderId == purchaseId && pod.IsRelease == false
																&& pod.IsBillable == true && pod.ItemCodeId == equipmentId
														   select new JobTicketEquipmentsDetailViewModel()
														   {
															   PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
															   //Quantity = pod.ReceivedQty,
															   // Quantity = receivedQty,
															   Quantity = 1,
															   Rate = 0,
															   IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
															   TaxAmount = 0,      //taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
															   UnitPrice = pod.UnitPrice,
															   UOMforCustomerAndVendorId = pod.UOMforCustomerAndVendorId,
															   UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName
														   }).FirstOrDefault();

					//Received Qty Minus JT Used Qty = Remaining Qty
				}

				if (jobTicketEquipmentsDetailViewModels != null)
				{
					//for qty default load 1 so
					//var jtQty = db.JobTicketEquipmentsDetail.Where(x => x.PurchaseOrderId == purchaseId && x.EquipmentId == equipmentId).Select(r => r.Quantity).Sum();
					//jobTicketEquipmentsDetailViewModels.Quantity = jobTicketEquipmentsDetailViewModels != null ? jobTicketEquipmentsDetailViewModels.Quantity - jtQty : jtQty;
					Decimal MarkUpPercentage = 0;
					CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId);
					if (customerPriceSheet != null)
					{
						MarkUpPercentage = customerPriceSheet.MarkUpPercentage;
					}
					if (isAsset)
					{
						var IsRateFromMarkup = false;
						if (projectId != null && projectId != Guid.Empty)
							IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
										 && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
						if (IsRateFromMarkup)
						{
							jobTicketEquipmentsDetailViewModels.IsRateFromMarkup = true;
						}
						else
						{
							jobTicketEquipmentsDetailViewModels.IsRateFromMarkup = false;
						}
						var totalPOTax = db.AssignAsset.Where(x => x.Id == purchaseId).Sum(r => r.Cost);
						jobTicketEquipmentsDetailViewModels.Rate = totalPOTax + (totalPOTax * MarkUpPercentage / 100);
					}
					else if (projectId != null && IsCheckInProject) // bill type Bid or change order
					{
						var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
						var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == equipmentId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
						var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									  && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
						if (IsRateFromMarkup)
						{

							jobTicketEquipmentsDetailViewModels.IsRateFromMarkup = true;
							jobTicketEquipmentsDetailViewModels.Rate = jobTicketEquipmentsDetailViewModels.UnitPrice + ((jobTicketEquipmentsDetailViewModels.UnitPrice * ItemTaxRatesDetail) / 100);
						}
						else
						{
							var PoAmountWithTax = jobTicketEquipmentsDetailViewModels.UnitPrice + ((jobTicketEquipmentsDetailViewModels.UnitPrice * ItemTaxRatesDetail) / 100);
							jobTicketEquipmentsDetailViewModels.IsRateFromMarkup = false;
							jobTicketEquipmentsDetailViewModels.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
						}
					}
					else // LOE, Time & Material, Work Order, Yard
					{
						var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
						var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == equipmentId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
						var PoAmountWithTax = jobTicketEquipmentsDetailViewModels.UnitPrice + ((jobTicketEquipmentsDetailViewModels.UnitPrice * ItemTaxRatesDetail) / 100);
						jobTicketEquipmentsDetailViewModels.IsRateFromMarkup = false;
						jobTicketEquipmentsDetailViewModels.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
					}

					var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId).CustomerPriceSheetId;
					jobTicketEquipmentsDetailViewModels.ListOfEquipmentChargesType = (from cpd in db.CustomerPriceSheetDetail
																					  join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
																					  from uom in aa.DefaultIfEmpty()
																					  where uom.Status == (int)StatusEnum.Active
																						  && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																						  && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
																						   //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																						   && cpd.CustomerPriceSheetId == customerPriceSheetid
																						   && cpd.IsDeleted == false && cpd.ItemCodeId == equipmentId
																					  select new SelectListItem()
																					  {
																						  Text = uom.UnitOfMeasureName,
																						  Value = uom.Id.ToString(),
																					  }).ToList();

					response.Data = jobTicketEquipmentsDetailViewModels;
				}

				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetEquipmentsPOItem - {ex}");
				return null;
			}
		}

		// OLD Code 26-5-2023
		//public List<JobTicketEquipmentsDetailViewModel> AddNewEquipments(PoToItemViewModel request)
		//{
		//    try
		//    {
		//        decimal taxPercentage = GetTaxPercentage(request.CustomerId, request.JobClassTypeId, request.LeaseLocationId, request.BranchLocationId);
		//        List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
		//        CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == request.CustomerId);
		//        #region Old Code 1
		//        //List<JobTicketEquipmentsDetailViewModel> jobTicketEquipmentsDetailViewModels = (from pod in db.PurchaseOrderDetail
		//        //                                                                                join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                                                                #region UOM Join
		//        //                                                                                join uomcv in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals uomcv.UnitOfMeasureId into aa
		//        //                                                                                from uomcv in aa.DefaultIfEmpty()
		//        //                                                                                where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.CustomerId == request.CustomerId
		//        //                                                                                #endregion
		//        //                                                                                join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                                                                where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                                                                join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                                                                where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId)
		//        //                                                                                let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                                                                select new JobTicketEquipmentsDetailViewModel()
		//        //                                                                                {
		//        //                                                                                    EquipmentName = itm.ItemDescription,
		//        //                                                                                    PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                                                                    EquipmentId = itm.ItemCodeId,
		//        //                                                                                    UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                                                                    ChargesTypeName = unt.UnitOfMeasureName,
		//        //                                                                                    Quantity = pod.Qty,
		//        //                                                                                    Rate = rate,
		//        //                                                                                    IsTaxApply = cpd.Taxable == "Yes",  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                                                                    TaxAmount = taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
		//        //                                                                                }).Distinct().ToList(); 
		//        #endregion

		//        #region Old Code 2
		//        //if (customerPriceSheet != null)
		//        //{
		//        //    jobTicketEquipmentsDetailViewModels = (from pod in db.PurchaseOrderDetail
		//        //                                           join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                           #region UOM Join
		//        //                                           join a in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals a.UnitOfMeasureId into aa
		//        //                                           from uomcv in aa.DefaultIfEmpty()
		//        //                                           where uomcv.Status == (int)StatusEnum.Active
		//        //                                           && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                           && uomcv.CustomerId == request.CustomerId
		//        //                                           #endregion
		//        //                                           join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId into bb
		//        //                                           from cpd in bb.DefaultIfEmpty()
		//        //                                           where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                           join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                           where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                           let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                           select new JobTicketEquipmentsDetailViewModel()
		//        //                                           {
		//        //                                               EquipmentName = itm.ItemDescription,
		//        //                                               PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                               EquipmentId = itm.ItemCodeId,
		//        //                                               UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                               ChargesTypeName = unt.UnitOfMeasureName,
		//        //                                               Quantity = pod.Qty,
		//        //                                               Rate = rate,
		//        //                                               IsTaxApply = cpd.Taxable == "Yes",  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                               TaxAmount = taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
		//        //                                           }).Distinct().ToList();
		//        //}
		//        //else
		//        //{
		//        //    jobTicketEquipmentsDetailViewModels = (from pod in db.PurchaseOrderDetail
		//        //                                           join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                           #region UOM Join
		//        //                                           join a in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals a.UnitOfMeasureId into aa
		//        //                                           from uomcv in aa.DefaultIfEmpty()
		//        //                                           where uomcv.Status == (int)StatusEnum.Active
		//        //                                           && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                           && uomcv.CustomerId == request.CustomerId
		//        //                                           #endregion
		//        //                                           //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                           //where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                           join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                           where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                           //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                           select new JobTicketEquipmentsDetailViewModel()
		//        //                                           {
		//        //                                               EquipmentName = itm.ItemDescription,
		//        //                                               PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                               EquipmentId = itm.ItemCodeId,
		//        //                                               UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                               ChargesTypeName = unt.UnitOfMeasureName,
		//        //                                               Quantity = pod.Qty,
		//        //                                               Rate = pod.UnitPrice,
		//        //                                               IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                               TaxAmount = 0
		//        //                                           }).Distinct().ToList();
		//        //} 
		//        #endregion

		//        List<JobTicketEquipmentsDetailViewModel> jobTicketEquipmentsDetailViewModels = new List<JobTicketEquipmentsDetailViewModel>();
		//        //if (customerPriceSheet != null)
		//        //{
		//        jobTicketEquipmentsDetailViewModels = (from pod in db.PurchaseOrderDetail
		//                                               join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//                                               #region UOM Join
		//                                               //join a in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals a.Id into aa
		//                                               //from uomcv in aa.DefaultIfEmpty()
		//                                               //where uomcv.Status == (int)StatusEnum.Active
		//                                               //&& uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//                                               ////&& uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
		//                                               //&& (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//                                               #endregion
		//                                               //join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//                                               //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId into bb
		//                                               //from cpd in bb.DefaultIfEmpty()
		//                                               //where (cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved || cpd == null)
		//                                               where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//                                                     && pod.IsBillable == true
		//                                               // let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//                                               select new JobTicketEquipmentsDetailViewModel()
		//                                               {
		//                                                   EquipmentName = itm.ItemDescription,
		//                                                   PurchaseOrderId = pod.PurchaseOrderId,
		//                                                   PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
		//                                                   EquipmentId = itm.ItemCodeId,
		//                                                   //UOMforCustomerAndVendorId = uomcv.Id,
		//                                                   //ChargesTypeName = unt.UnitOfMeasureName,
		//                                                   Quantity = pod.Qty,
		//                                                   //Rate = pod.UnitPrice,
		//                                                   Rate = 0,
		//                                                   IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//                                                   TaxAmount = 0      //taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
		//                                               }).Distinct().ToList();
		//        //}
		//        //else
		//        //{
		//        //    jobTicketEquipmentsDetailViewModels = (from pod in db.PurchaseOrderDetail
		//        //                                           join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                           #region UOM Join
		//        //                                           join a in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals a.Id into aa
		//        //                                           from uomcv in aa.DefaultIfEmpty()
		//        //                                           where uomcv.Status == (int)StatusEnum.Active
		//        //                                           && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                           && (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//        //                                           #endregion
		//        //                                           //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                           //where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                           join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                           where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                           //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                           select new JobTicketEquipmentsDetailViewModel()
		//        //                                           {
		//        //                                               EquipmentName = itm.ItemDescription,
		//        //                                               PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                               EquipmentId = itm.ItemCodeId,
		//        //                                               UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                               ChargesTypeName = unt.UnitOfMeasureName,
		//        //                                               Quantity = pod.Qty,
		//        //                                               Rate = pod.UnitPrice,
		//        //                                               IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                               TaxAmount = 0
		//        //                                           }).Distinct().ToList();
		//        //}
		//        if (jobTicketEquipmentsDetailViewModels != null && jobTicketEquipmentsDetailViewModels.Count > 0)
		//        {
		//            jobTicketEquipmentsDetailViewModels.ForEach(p => p.ListOfEquipmentChargesType = customerUnitsList);
		//        }
		//        return jobTicketEquipmentsDetailViewModels;
		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.LogError($"JobTicketRepo AddNewEquipments - {ex}");
		//        return null;
		//    }
		//}

		#endregion

		#region Haul
		public JobTicketHaulDetailViewModel AddNewHauls(PoToItemViewModel request)
		{
			try
			{
				//decimal taxPercentage = GetTaxPercentage(request.CustomerId, request.JobClassTypeId, request.LeaseLocationId, request.BranchLocationId);
				List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
				//CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == request.CustomerId);

				JobTicketHaulDetailViewModel jobTicketHaulDetailViewModel = new JobTicketHaulDetailViewModel();


				var usedItem = (from jed in db.JobTicketHaulDetail
								join itm in db.ItemCode on jed.HaulId equals itm.ItemCodeId
								where request.PurchaseOrderId.Any(u => u == jed.PurchaseOrderId.Value)
								select new
								{
									itm.ItemCodeId
								}).Distinct().ToList();

				List<SelectListItem> ItemList = new List<SelectListItem>();

				var poid = request.PurchaseOrderId.FirstOrDefault();

				var RecuringID = db.PurchaseOrder.Where(p => p.PurchaseOrderId == poid).Select(p => p.PORecurringTypeId).FirstOrDefault();
				if (request.JobTicketId == Guid.Empty && RecuringID != 1)
				{
					ItemList = (from pod in db.PurchaseOrderDetail
								join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
								join ps in db.PriceSheetMaster on itm.ItemCategoryId equals ps.CategoryId
								where ps.Status == 1
								join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
								where jtc.Status == 1
								where (request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId))
									  && pod.IsRelease == false
									  && pod.IsBillable == true
									  && jtc.Name.ToLower() == "hauler"
								select new SelectListItem()
								{
									Text = itm.ItemName,
									Value = itm.ItemCodeId.ToString(),
								}).Distinct().ToList();
				}
				else
				{
					ItemList = (from pod in db.PurchaseOrderDetail
								join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
								join ps in db.PriceSheetMaster on itm.ItemCategoryId equals ps.CategoryId
								where ps.Status == 1
								join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
								where jtc.Status == 1
								where (request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId))
									  && pod.IsRelease == false
									  && pod.IsBillable == true
									  && !usedItem.Select(s => s.ItemCodeId).Contains(itm.ItemCodeId)
									  && jtc.Name.ToLower() == "hauler"
								select new SelectListItem()
								{
									Text = itm.ItemName,
									Value = itm.ItemCodeId.ToString(),
								}).Distinct().ToList();
				}

				//var ItemList = (from pod in db.PurchaseOrderDetail
				//                join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
				//                where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId)
				//                      && pod.IsRelease == false
				//                      && pod.IsBillable == true
				//                select new SelectListItem()
				//                {
				//                    Text = itm.ItemDescription,
				//                    Value = itm.ItemCodeId.ToString(),
				//                }).Distinct().ToList();
				// remove used item in list
				if (request.UsedItemIds != null)
				{
					jobTicketHaulDetailViewModel.ListOfHaul = ItemList.Where(p => !request.UsedItemIds.Contains(Guid.Parse(p.Value))).ToList();
				}
				else
				{
					jobTicketHaulDetailViewModel.ListOfHaul = ItemList;
				}

				if (jobTicketHaulDetailViewModel.ListOfHaul.Count() > 0)
				{
					jobTicketHaulDetailViewModel.ListOfEquipmentChargesType = customerUnitsList;
				}

				jobTicketHaulDetailViewModel.PurchaseOrderId = request.PurchaseOrderId.FirstOrDefault();

				if (jobTicketHaulDetailViewModel.ListOfHaul.Count() <= 1)
				{
					jobTicketHaulDetailViewModel.RemovePurchaseOrderId = request.PurchaseOrderId.FirstOrDefault();
				}

				return jobTicketHaulDetailViewModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddNewHauls - {ex}");
				return null;
			}
		}

		public ApiResponseModel GetHaulPOItem(Guid haulId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				JobTicketHaulDetailViewModel jobTicketHaulDetailViewModel = new JobTicketHaulDetailViewModel();
				if (purchaseId != null && purchaseId != Guid.Empty && !isAsset)
				{
					//for default qty 1 load
					//decimal receivedQty = (from POR in db.PurchaseOrderReceiveItems
					//                       join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
					//                       where POR.PurchaseOrderId == purchaseId && PORD.ItemCodeId == haulId
					//                       select
					//                        PORD.ReceiveQty
					//                       ).Sum();
					jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
													join uomcv in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals uomcv.Id into aa
													from uomcv in aa.DefaultIfEmpty()
														//join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId into bb
														//from uom in bb.DefaultIfEmpty()
													join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
													where pod.PurchaseOrderId == purchaseId && pod.IsRelease == false
														  && pod.IsBillable == true && pod.ItemCodeId == haulId
													select new JobTicketHaulDetailViewModel()
													{
														PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
														//Quantity = pod.ReceivedQty,
														//Quantity = receivedQty,
														Quantity = 1,
														Rate = 0,
														IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
														TaxAmount = 0,      //taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
														UnitPrice = pod.UnitPrice,
														UOMforCustomerAndVendorId = pod.UOMforCustomerAndVendorId,
														UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName
													}).FirstOrDefault();

				}

				if (jobTicketHaulDetailViewModel != null)
				{
					//for default qty 1 load
					//Received Qty Minus JT Used Qty = Remaining Qty
					//var jtQty = db.JobTicketHaulDetail.Where(x => x.PurchaseOrderId == purchaseId && x.HaulId == haulId).Select(r => r.Quantity).Sum();
					//jobTicketHaulDetailViewModel.Quantity = jobTicketHaulDetailViewModel != null ? jobTicketHaulDetailViewModel.Quantity - jtQty : jtQty;

					Decimal MarkUpPercentage = 0;
					CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId);
					if (customerPriceSheet != null)
					{
						MarkUpPercentage = customerPriceSheet.MarkUpPercentage;
					}
					if (isAsset)
					{
						var IsRateFromMarkup = false;
						if (projectId != null && projectId != Guid.Empty)
							IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
										 && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
						if (IsRateFromMarkup)
						{
							jobTicketHaulDetailViewModel.IsRateFromMarkup = true;
						}
						else
						{
							jobTicketHaulDetailViewModel.IsRateFromMarkup = false;
						}
						var totalPOTax = db.AssignAsset.Where(x => x.Id == purchaseId).Sum(r => r.Cost);
						jobTicketHaulDetailViewModel.Rate = totalPOTax + (totalPOTax * MarkUpPercentage / 100);
					}
					else if (projectId != null && IsCheckInProject) // bill type Bid or change order
					{
						var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
						var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == haulId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
						var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									  && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
						if (IsRateFromMarkup)
						{

							jobTicketHaulDetailViewModel.IsRateFromMarkup = true;
							jobTicketHaulDetailViewModel.Rate = jobTicketHaulDetailViewModel.UnitPrice + ((jobTicketHaulDetailViewModel.UnitPrice * ItemTaxRatesDetail) / 100);
						}
						else
						{
							var PoAmountWithTax = jobTicketHaulDetailViewModel.UnitPrice + ((jobTicketHaulDetailViewModel.UnitPrice * ItemTaxRatesDetail) / 100);
							jobTicketHaulDetailViewModel.IsRateFromMarkup = false;
							jobTicketHaulDetailViewModel.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
						}
					}
					else // LOE, Time & Material, Work Order, Yard
					{
						var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
						var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == haulId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
						var PoAmountWithTax = jobTicketHaulDetailViewModel.UnitPrice + ((jobTicketHaulDetailViewModel.UnitPrice * ItemTaxRatesDetail) / 100);
						jobTicketHaulDetailViewModel.IsRateFromMarkup = false;
						jobTicketHaulDetailViewModel.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
					}

					var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId).CustomerPriceSheetId;
					jobTicketHaulDetailViewModel.ListOfEquipmentChargesType = (from cpd in db.CustomerPriceSheetDetail
																			   join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
																			   from uom in aa.DefaultIfEmpty()
																			   where uom.Status == (int)StatusEnum.Active
																				   && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																				   && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
																				   //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																				   && cpd.CustomerPriceSheetId == customerPriceSheetid
																					&& cpd.IsDeleted == false && cpd.ItemCodeId == haulId
																			   select new SelectListItem()
																			   {
																				   Text = uom.UnitOfMeasureName,
																				   Value = uom.Id.ToString(),
																			   }).ToList();

					response.Data = jobTicketHaulDetailViewModel;
				}

				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetHaulPOItem - {ex}");
				return null;
			}
		}

		// OLD Code 26-5-2023
		//public List<JobTicketHaulDetailViewModel> AddNewHauls(PoToItemViewModel request)
		//{
		//    try
		//    {
		//        decimal taxPercentage = GetTaxPercentage(request.CustomerId, request.JobClassTypeId, request.LeaseLocationId, request.BranchLocationId);
		//        List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
		//        CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == request.CustomerId);
		//        #region old Code 1
		//        //List<JobTicketHaulDetailViewModel> jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                                                   join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                                                   #region UOM Join
		//        //                                                                   join uomcv in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals uomcv.UnitOfMeasureId into aa
		//        //                                                                   from uomcv in aa.DefaultIfEmpty()
		//        //                                                                   where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.CustomerId == request.CustomerId
		//        //                                                                   #endregion
		//        //                                                                   join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                                                   where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                                                   join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                                                   where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId)
		//        //                                                                   let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                                                   select new JobTicketHaulDetailViewModel()
		//        //                                                                   {
		//        //                                                                       HaulName = itm.ItemDescription,
		//        //                                                                       PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                                                       HaulId = itm.ItemCodeId,
		//        //                                                                       UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                                                       RateTypeName = unt.UnitOfMeasureName,
		//        //                                                                       Quantity = pod.Qty,
		//        //                                                                       // Rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price,
		//        //                                                                       Rate = rate,
		//        //                                                                       IsTaxApply = cpd.Taxable == "Yes", //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                                                       TaxAmount = taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
		//        //                                                                   }).Distinct().ToList(); 
		//        #endregion

		//        #region Old Code 2
		//        //List<JobTicketHaulDetailViewModel> jobTicketHaulDetailViewModel = new List<JobTicketHaulDetailViewModel>();
		//        //if (customerPriceSheet != null)
		//        //{
		//        //    jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                    join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                    #region UOM Join
		//        //                                    join a in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals a.UnitOfMeasureId into aa
		//        //                                    from uomcv in aa.DefaultIfEmpty()
		//        //                                    where uomcv.Status == (int)StatusEnum.Active
		//        //                                    && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                    && uomcv.CustomerId == request.CustomerId
		//        //                                    #endregion
		//        //                                    join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId into bb
		//        //                                    from cpd in bb.DefaultIfEmpty()
		//        //                                    where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                    join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                    where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                    let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                    select new JobTicketHaulDetailViewModel()
		//        //                                    {
		//        //                                        HaulName = itm.ItemDescription,
		//        //                                        PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                        HaulId = itm.ItemCodeId,
		//        //                                        UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                        RateTypeName = unt.UnitOfMeasureName,
		//        //                                        Quantity = pod.Qty,
		//        //                                        Rate = rate,
		//        //                                        IsTaxApply = cpd.Taxable == "Yes",  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                        TaxAmount = taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
		//        //                                    }).Distinct().ToList();
		//        //}
		//        //else
		//        //{
		//        //    jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                    join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                    #region UOM Join
		//        //                                    join a in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals a.UnitOfMeasureId into aa
		//        //                                    from uomcv in aa.DefaultIfEmpty()
		//        //                                    where uomcv.Status == (int)StatusEnum.Active
		//        //                                    && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                    && uomcv.CustomerId == request.CustomerId
		//        //                                    #endregion
		//        //                                    //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                    //where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                    join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                    where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                    //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                    select new JobTicketHaulDetailViewModel()
		//        //                                    {
		//        //                                        HaulName = itm.ItemDescription,
		//        //                                        PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                        HaulId = itm.ItemCodeId,
		//        //                                        UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                        RateTypeName = unt.UnitOfMeasureName,
		//        //                                        Quantity = pod.Qty,
		//        //                                        Rate = pod.UnitPrice,
		//        //                                        IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                        TaxAmount = 0
		//        //                                    }).Distinct().ToList();
		//        //} 
		//        #endregion

		//        List<JobTicketHaulDetailViewModel> jobTicketHaulDetailViewModel = new List<JobTicketHaulDetailViewModel>();
		//        //if (customerPriceSheet != null)
		//        //{
		//        jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
		//                                        join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//                                        #region UOM Join
		//                                        //join a in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals a.Id into aa
		//                                        //from uomcv in aa.DefaultIfEmpty()
		//                                        //where uomcv.Status == (int)StatusEnum.Active
		//                                        //&& uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//                                        //&& (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//                                        #endregion
		//                                        //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId into bb
		//                                        //from cpd in bb.DefaultIfEmpty()
		//                                        //where (cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved || cpd == null)
		//                                        //join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//                                        where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//                                        //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//                                        select new JobTicketHaulDetailViewModel()
		//                                        {
		//                                            HaulName = itm.ItemDescription,
		//                                            PurchaseOrderId = pod.PurchaseOrderId,
		//                                            PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
		//                                            HaulId = itm.ItemCodeId,
		//                                            //UOMforCustomerAndVendorId = uomcv.Id,
		//                                            // RateTypeName = unt.UnitOfMeasureName,
		//                                            Quantity = pod.Qty,
		//                                            //Rate = pod.UnitPrice,
		//                                            Rate = 0,
		//                                            IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//                                            TaxAmount = 0//taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
		//                                        }).Distinct().ToList();
		//        //}
		//        //else
		//        //{
		//        //jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                #region UOM Join
		//        //                                join a in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals a.UnitOfMeasureId into aa
		//        //                                from uomcv in aa.DefaultIfEmpty()
		//        //                                where uomcv.Status == (int)StatusEnum.Active
		//        //                                && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                && (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//        //                                #endregion
		//        //                                //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                //where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                select new JobTicketHaulDetailViewModel()
		//        //                                {
		//        //                                    HaulName = itm.ItemDescription,
		//        //                                    PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                    HaulId = itm.ItemCodeId,
		//        //                                    UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                    RateTypeName = unt.UnitOfMeasureName,
		//        //                                    Quantity = pod.Qty,
		//        //                                    Rate = pod.UnitPrice,
		//        //                                    IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                    TaxAmount = 0
		//        //                                }).Distinct().ToList();


		//        //    jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                    join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                    #region UOM Join
		//        //                                    join a in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals a.Id into aa
		//        //                                    from uomcv in aa.DefaultIfEmpty()
		//        //                                    where uomcv.Status == (int)StatusEnum.Active
		//        //                                    && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                    && (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//        //                                    #endregion
		//        //                                    //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                    //where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                    join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                    where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                    //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                    select new JobTicketHaulDetailViewModel()
		//        //                                    {
		//        //                                        HaulName = itm.ItemDescription,
		//        //                                        PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                        HaulId = itm.ItemCodeId,
		//        //                                        UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                        RateTypeName = unt.UnitOfMeasureName,
		//        //                                        Quantity = pod.Qty,
		//        //                                        Rate = pod.UnitPrice,
		//        //                                        IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                        TaxAmount = 0
		//        //                                    }).Distinct().ToList();
		//        //}

		//        if (jobTicketHaulDetailViewModel != null && jobTicketHaulDetailViewModel.Count > 0)
		//        {
		//            jobTicketHaulDetailViewModel.ForEach(p => p.ListOfEquipmentChargesType = customerUnitsList);
		//        }
		//        return jobTicketHaulDetailViewModel;
		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.LogError($"JobTicketRepo AddNewHauls - {ex}");
		//        return null;
		//    }
		//}

		#endregion

		#region Services
		public JobTicketServiceDetailViewModel AddNewServices(PoToItemViewModel request)
		{
			try
			{
				//decimal taxPercentage = GetTaxPercentage(request.CustomerId, request.JobClassTypeId, request.LeaseLocationId, request.BranchLocationId);
				List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
				//CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == request.CustomerId);

				JobTicketServiceDetailViewModel jobTicketServiceDetailViewModel = new JobTicketServiceDetailViewModel();

				var usedItem = (from jed in db.JobTicketServiceDetail
								join itm in db.ItemCode on jed.ServiceId equals itm.ItemCodeId
								where request.PurchaseOrderId.Any(u => u == jed.PurchaseOrderId.Value)
								select new
								{
									itm.ItemCodeId
								}).Distinct().ToList();

				List<SelectListItem> ItemList = new List<SelectListItem>();

				var poid = request.PurchaseOrderId.FirstOrDefault();

				var RecuringID = db.PurchaseOrder.Where(p => p.PurchaseOrderId == poid).Select(p => p.PORecurringTypeId).FirstOrDefault();
				if (request.JobTicketId == Guid.Empty && RecuringID != 1)
				{
					ItemList = (from pod in db.PurchaseOrderDetail
								join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
								join ps in db.PriceSheetMaster on itm.ItemCategoryId equals ps.CategoryId
								where ps.Status == 1
								join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
								where jtc.Status == 1
								where (request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId))
									  && pod.IsRelease == false
									  && pod.IsBillable == true
									  && jtc.Name.ToLower() == "service"
								select new SelectListItem()
								{
									Text = itm.ItemName,
									Value = itm.ItemCodeId.ToString(),
								}).Distinct().ToList();
				}
				else
				{
					ItemList = (from pod in db.PurchaseOrderDetail
								join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
								join ps in db.PriceSheetMaster on itm.ItemCategoryId equals ps.CategoryId
								where ps.Status == 1
								join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
								where jtc.Status == 1
								where (request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId))
									  && pod.IsRelease == false
									  && pod.IsBillable == true
									  && !usedItem.Select(s => s.ItemCodeId).Contains(itm.ItemCodeId)
									  && jtc.Name.ToLower() == "service"
								select new SelectListItem()
								{
									Text = itm.ItemName,
									Value = itm.ItemCodeId.ToString(),
								}).Distinct().ToList();
				}


				//var ItemList = (from pod in db.PurchaseOrderDetail
				//                join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
				//                where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId)
				//                      && pod.IsRelease == false
				//                      && pod.IsBillable == true
				//                select new SelectListItem()
				//                {
				//                    Text = itm.ItemDescription,
				//                    Value = itm.ItemCodeId.ToString(),
				//                }).Distinct().ToList();
				// remove used item in list
				if (request.UsedItemIds != null)
				{
					jobTicketServiceDetailViewModel.ListOfService = ItemList.Where(p => !request.UsedItemIds.Contains(Guid.Parse(p.Value))).ToList();
				}
				else
				{
					jobTicketServiceDetailViewModel.ListOfService = ItemList;
				}

				if (jobTicketServiceDetailViewModel.ListOfService.Count() > 0)
				{
					jobTicketServiceDetailViewModel.ListOfEquipmentChargesType = customerUnitsList;
				}

				//if (jobTicketServiceDetailViewModel.ListOfService.Count() <= 1)
				//{
				jobTicketServiceDetailViewModel.PurchaseOrderId = request.PurchaseOrderId.FirstOrDefault();
				//}

				if (jobTicketServiceDetailViewModel.ListOfService.Count() <= 1)
				{
					jobTicketServiceDetailViewModel.RemovePurchaseOrderId = request.PurchaseOrderId.FirstOrDefault();
				}

				return jobTicketServiceDetailViewModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddNewService - {ex}");
				return null;
			}
		}

		public ApiResponseModel GetServicePOItem(Guid serviceId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{

				JobTicketServiceDetailViewModel jobTicketServiceDetailViewModel = new JobTicketServiceDetailViewModel();

				if (purchaseId != null && purchaseId != Guid.Empty && !isAsset)
				{
					//for default qty 1 load 
					//decimal receivedQty = (from POR in db.PurchaseOrderReceiveItems
					//                       join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
					//                       where POR.PurchaseOrderId == purchaseId && PORD.ItemCodeId == serviceId
					//                       select
					//                        PORD.ReceiveQty
					//                          ).Sum();
					jobTicketServiceDetailViewModel = (from pod in db.PurchaseOrderDetail
													   join uomcv in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals uomcv.Id into aa
													   from uomcv in aa.DefaultIfEmpty()
														   //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId into bb
														   //from uom in bb.DefaultIfEmpty()
													   join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
													   where pod.PurchaseOrderId == purchaseId && pod.IsRelease == false
															 && pod.IsBillable == true && pod.ItemCodeId == serviceId
													   select new JobTicketServiceDetailViewModel()
													   {
														   PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
														   //Quantity = pod.ReceivedQty,
														   //Quantity = receivedQty,
														   Quantity = 1,
														   Rate = 0,
														   IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
														   TaxAmount = 0,      //taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
														   UnitPrice = pod.UnitPrice,
														   UOMforCustomerAndVendorId = pod.UOMforCustomerAndVendorId,
														   UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName
													   }).FirstOrDefault();

				}

				if (purchaseId == Guid.Empty && !isAsset)
				{
					var customerPriceSheetId = db.CustomerPriceSheet
						.Where(p => p.CustomerId == custId && p.Status == (int)StatusEnum.Active)
						.OrderByDescending(p => p.CreatedDate)
						.Select(p => p.CustomerPriceSheetId)
						.FirstOrDefault();

					var cpsDetail = (from cpsd in db.CustomerPriceSheetDetail
									 join uomcv in db.UOMforCustomerAndVendor on cpsd.UOMForCustomerAndVendorId equals uomcv.Id
									 where cpsd.CustomerPriceSheetId == customerPriceSheetId
										   && cpsd.ItemCodeId == serviceId
										   && cpsd.IsDeleted == false
										   && cpsd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									 select new
									 {
										 cpsd.Price,
										 cpsd.UOMForCustomerAndVendorId,
										 UOMName = uomcv.UnitOfMeasureName
									 }).FirstOrDefault();

					if (cpsDetail != null)
					{
						jobTicketServiceDetailViewModel = new JobTicketServiceDetailViewModel()
						{
							Quantity = 1,
							Rate = cpsDetail.Price,
							UOMforCustomerAndVendorId = cpsDetail.UOMForCustomerAndVendorId,
							UOMforCustomerAndVendorName = cpsDetail.UOMName,
							IsRateFromMarkup = false,
							ListOfEquipmentChargesType = new List<SelectListItem>()
			{
				new SelectListItem
				{
					Text = cpsDetail.UOMName,
					Value = cpsDetail.UOMForCustomerAndVendorId.ToString()
				}
			}
						};

						response.Data = jobTicketServiceDetailViewModel;
					}
				}


				if (jobTicketServiceDetailViewModel != null)
				{
					//for default qty 1 load 
					//Received Qty Minus JT Used Qty = Remaining Qty
					//var jtQty = db.JobTicketServiceDetail.Where(x => x.PurchaseOrderId == purchaseId && x.ServiceId == serviceId).Select(r => r.Quantity).Sum();
					//jobTicketServiceDetailViewModel.Quantity = jobTicketServiceDetailViewModel != null ? jobTicketServiceDetailViewModel.Quantity - jtQty : jtQty;
					decimal MarkUpPercentage = 0;
					CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId);
					if (customerPriceSheet != null)
					{
						MarkUpPercentage = customerPriceSheet.MarkUpPercentage;
					}
					if (isAsset)
					{
						var IsRateFromMarkup = false;
						if (projectId != null && projectId != Guid.Empty)
							IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
										 && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
						if (IsRateFromMarkup)
						{
							jobTicketServiceDetailViewModel.IsRateFromMarkup = true;
						}
						else
						{
							jobTicketServiceDetailViewModel.IsRateFromMarkup = false;
						}
						var totalPOTax = db.AssignAsset.Where(x => x.Id == purchaseId).Sum(r => r.Cost);
						jobTicketServiceDetailViewModel.Rate = totalPOTax + (totalPOTax * MarkUpPercentage / 100);
					}
					else if (projectId != null && IsCheckInProject) // bill type Bid or change order
					{
						var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
						var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == serviceId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
						var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									  && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
						if (IsRateFromMarkup)
						{

							jobTicketServiceDetailViewModel.IsRateFromMarkup = true;
							jobTicketServiceDetailViewModel.Rate = jobTicketServiceDetailViewModel.UnitPrice + ((jobTicketServiceDetailViewModel.UnitPrice * ItemTaxRatesDetail) / 100);
						}
						else
						{
							var PoAmountWithTax = jobTicketServiceDetailViewModel.UnitPrice + ((jobTicketServiceDetailViewModel.UnitPrice * ItemTaxRatesDetail) / 100);
							jobTicketServiceDetailViewModel.IsRateFromMarkup = false;
							jobTicketServiceDetailViewModel.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
						}
					}
					else // LOE, Time & Material, Work Order, Yard
					{
						var purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId);
						if (purchaseOrder == null)
						{
							response.Code = (int)HttpStatusCode.BadRequest;
							response.Message = "Invalid Purchase Order ID.";
							return response;
						}
						var vendorId = purchaseOrder.VendorId;
						//var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
						var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == serviceId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
						var PoAmountWithTax = jobTicketServiceDetailViewModel.UnitPrice + ((jobTicketServiceDetailViewModel.UnitPrice * ItemTaxRatesDetail) / 100);
						jobTicketServiceDetailViewModel.IsRateFromMarkup = false;
						jobTicketServiceDetailViewModel.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
					}

					var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId).CustomerPriceSheetId;
					jobTicketServiceDetailViewModel.ListOfEquipmentChargesType = (from cpd in db.CustomerPriceSheetDetail
																				  join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
																				  from uom in aa.DefaultIfEmpty()
																				  where uom.Status == (int)StatusEnum.Active
																					  && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																					  && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
																					  //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																					  && cpd.CustomerPriceSheetId == customerPriceSheetid
																					   && cpd.IsDeleted == false && cpd.ItemCodeId == serviceId
																				  select new SelectListItem()
																				  {
																					  Text = uom.UnitOfMeasureName,
																					  Value = uom.Id.ToString(),
																				  }).ToList();

					response.Data = jobTicketServiceDetailViewModel;
				}

				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetServicePOItem - {ex}");
				return null;
			}
		}

		// OLD Code 26-5-2023
		//public List<JobTicketServiceDetailViewModel> AddNewServices(PoToItemViewModel request)
		//{
		//    try
		//    {
		//        decimal taxPercentage = GetTaxPercentage(request.CustomerId, request.JobClassTypeId, request.LeaseLocationId, request.BranchLocationId);
		//        List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
		//        CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == request.CustomerId);
		//        List<JobTicketServiceDetailViewModel> jobTicketHaulDetailViewModel = new List<JobTicketServiceDetailViewModel>();
		//        //if (customerPriceSheet != null)
		//        //{
		//        jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
		//                                        join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//                                        #region UOM Join
		//                                        //join a in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals a.Id into aa
		//                                        //from uomcv in aa.DefaultIfEmpty()
		//                                        //where uomcv.Status == (int)StatusEnum.Active
		//                                        //&& uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//                                        //&& (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//                                        #endregion
		//                                        //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId into bb
		//                                        //from cpd in bb.DefaultIfEmpty()
		//                                        //where (cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved || cpd == null)
		//                                        //join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//                                        where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//                                        //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//                                        select new JobTicketServiceDetailViewModel()
		//                                        {
		//                                            ServiceName = itm.ItemDescription,
		//                                            PurchaseOrderId = pod.PurchaseOrderId,
		//                                            PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
		//                                            ServiceId = itm.ItemCodeId,
		//                                            //UOMforCustomerAndVendorId = uomcv.Id,
		//                                            //RateTypeName = unt.UnitOfMeasureName,
		//                                            Quantity = pod.Qty,
		//                                            //Rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price,
		//                                            //Rate = pod.UnitPrice,
		//                                            Rate = 0,
		//                                            IsTaxApply = false, //cpd.Taxable == "Yes", // IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//                                            TaxAmount = 0 //,taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
		//                                        }).Distinct().ToList();
		//        //}
		//        //else
		//        //{
		//        //    #region 16_5_code
		//        //jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                #region UOM Join
		//        //                                join a in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals a.UnitOfMeasureId into aa
		//        //                                from uomcv in aa.DefaultIfEmpty()
		//        //                                where uomcv.Status == (int)StatusEnum.Active
		//        //                                && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                && (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//        //                                #endregion
		//        //                                //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                //where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                select new JobTicketServiceDetailViewModel()
		//        //                                {
		//        //                                    ServiceName = itm.ItemDescription,
		//        //                                    PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                    ServiceId = itm.ItemCodeId,
		//        //                                    UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                    RateTypeName = unt.UnitOfMeasureName,
		//        //                                    Quantity = pod.Qty,
		//        //                                    //Rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price,
		//        //                                    Rate = pod.UnitPrice,
		//        //                                    IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                    TaxAmount = 0
		//        //                                }).Distinct().ToList(); 
		//        //#endregion


		//        //    jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                    join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                    #region UOM Join
		//        //                                    join a in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals a.Id into aa
		//        //                                    from uomcv in aa.DefaultIfEmpty()
		//        //                                    where uomcv.Status == (int)StatusEnum.Active
		//        //                                    && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                    && (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//        //                                    #endregion
		//        //                                    //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                    //where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                    join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                    where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                    //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                    select new JobTicketServiceDetailViewModel()
		//        //                                    {
		//        //                                        ServiceName = itm.ItemDescription,
		//        //                                        PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                        ServiceId = itm.ItemCodeId,
		//        //                                        UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                        RateTypeName = unt.UnitOfMeasureName,
		//        //                                        Quantity = pod.Qty,
		//        //                                        Rate = pod.UnitPrice,
		//        //                                        IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                        TaxAmount = 0
		//        //                                    }).Distinct().ToList();
		//        //}
		//        //List<JobTicketServiceDetailViewModel> jobTicketHaulDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                                                      join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                                                      #region UOM Join
		//        //                                                                      join uomcv in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals uomcv.UnitOfMeasureId into aa
		//        //                                                                      from uomcv in aa.DefaultIfEmpty()
		//        //                                                                      where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.CustomerId == request.CustomerId
		//        //                                                                      #endregion
		//        //                                                                      join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                                                      where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                                                      join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                                                      where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId)
		//        //                                                                      let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                                                      select new JobTicketServiceDetailViewModel()
		//        //                                                                      {
		//        //                                                                          ServiceName = itm.ItemDescription,
		//        //                                                                          PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                                                          ServiceId = itm.ItemCodeId,
		//        //                                                                          UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                                                          RateTypeName = unt.UnitOfMeasureName,
		//        //                                                                          Quantity = pod.Qty,
		//        //                                                                          //Rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price,
		//        //                                                                          Rate = rate,
		//        //                                                                          IsTaxApply = cpd.Taxable == "Yes", // IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                                                          TaxAmount = taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
		//        //                                                                      }).Distinct().ToList();
		//        if (jobTicketHaulDetailViewModel != null && jobTicketHaulDetailViewModel.Count > 0)
		//        {
		//            jobTicketHaulDetailViewModel.ForEach(p => p.ListOfEquipmentChargesType = customerUnitsList);
		//        }
		//        return jobTicketHaulDetailViewModel;
		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.LogError($"JobTicketRepo AddNewService - {ex}");
		//        return null;
		//    }
		//}

		#endregion

		#region Maretial
		public JobTicketMaterialDetailViewModel AddNewMaterials(PoToItemViewModel request)
		{
			try
			{
				//decimal taxPercentage = GetTaxPercentage(request.CustomerId, request.JobClassTypeId, request.LeaseLocationId, request.BranchLocationId);
				List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
				//CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == request.CustomerId);
				JobTicketMaterialDetailViewModel jobTicketMaterialDetailViewModel = new JobTicketMaterialDetailViewModel();

				var usedItem = (from jed in db.JobTicketMaterialDetail
								join itm in db.ItemCode on jed.MaterialId equals itm.ItemCodeId
								where request.PurchaseOrderId.Any(u => u == jed.PurchaseOrderId.Value)
								select new
								{
									itm.ItemCodeId
								}).Distinct().ToList();

				List<SelectListItem> ItemList = new List<SelectListItem>();

				var poid = request.PurchaseOrderId.FirstOrDefault();

				var RecuringID = db.PurchaseOrder.Where(p => p.PurchaseOrderId == poid).Select(p => p.PORecurringTypeId).FirstOrDefault();
				if (request.JobTicketId == Guid.Empty && RecuringID != 1)
				{
					ItemList = (from pod in db.PurchaseOrderDetail
								join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
								join ps in db.PriceSheetMaster on itm.ItemCategoryId equals ps.CategoryId
								where ps.Status == 1
								join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
								where jtc.Status == 1
								where (request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId))
									  && pod.IsRelease == false
									  && pod.IsBillable == true
									  && jtc.Name.ToLower() == "material"
								select new SelectListItem()
								{
									Text = itm.ItemName,
									Value = itm.ItemCodeId.ToString(),
								}).Distinct().ToList();
				}
				else
				{
					ItemList = (from pod in db.PurchaseOrderDetail
								join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
								join ps in db.PriceSheetMaster on itm.ItemCategoryId equals ps.CategoryId
								where ps.Status == 1
								join jtc in db.JobTicketCategory on ps.JobTicketCategoryId equals jtc.Id
								where jtc.Status == 1
								where (request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId))
									  && pod.IsRelease == false
									  && pod.IsBillable == true
									  && !usedItem.Select(s => s.ItemCodeId).Contains(itm.ItemCodeId)
									  && jtc.Name.ToLower() == "material"
								select new SelectListItem()
								{
									Text = itm.ItemName,
									Value = itm.ItemCodeId.ToString(),
								}).Distinct().ToList();
				}

				//var ItemList = (from pod in db.PurchaseOrderDetail
				//                join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
				//                where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId)
				//                      && pod.IsRelease == false
				//                      && pod.IsBillable == true
				//                select new SelectListItem()
				//                {
				//                    Text = itm.ItemDescription,
				//                    Value = itm.ItemCodeId.ToString(),
				//                }).Distinct().ToList();
				// remove used item in list
				if (request.UsedItemIds != null)
				{
					jobTicketMaterialDetailViewModel.ListOfMaterial = ItemList.Where(p => !request.UsedItemIds.Contains(Guid.Parse(p.Value))).ToList();
				}
				else
				{
					jobTicketMaterialDetailViewModel.ListOfMaterial = ItemList;
				}

				if (jobTicketMaterialDetailViewModel.ListOfMaterial.Count() > 0)
				{
					jobTicketMaterialDetailViewModel.ListOfEquipmentChargesType = customerUnitsList;
				}

				//if (jobTicketMaterialDetailViewModel.ListOfMaterial.Count() <= 1)
				//{
				jobTicketMaterialDetailViewModel.PurchaseOrderId = request.PurchaseOrderId.FirstOrDefault();
				//}
				if (jobTicketMaterialDetailViewModel.ListOfMaterial.Count() <= 1)
				{
					jobTicketMaterialDetailViewModel.RemovePurchaseOrderId = request.PurchaseOrderId.FirstOrDefault();
				}


				return jobTicketMaterialDetailViewModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddNewMaterial - {ex}");
				return null;
			}
		}

		public ApiResponseModel GetMaterialPOItem(Guid materialId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{

				JobTicketMaterialDetailViewModel jobTicketMaterialDetailViewModel = new JobTicketMaterialDetailViewModel();

				if (purchaseId != null && purchaseId != Guid.Empty && !isAsset)
				{
					//for default qty 1 load 
					//decimal receivedQty = (from POR in db.PurchaseOrderReceiveItems
					//                       join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
					//                       where POR.PurchaseOrderId == purchaseId && PORD.ItemCodeId == materialId
					//                       select
					//                        PORD.ReceiveQty
					//                       ).Sum();
					jobTicketMaterialDetailViewModel = (from pod in db.PurchaseOrderDetail
														join uomcv in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals uomcv.Id into aa
														from uomcv in aa.DefaultIfEmpty()
															//join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId into bb
															//from uom in bb.DefaultIfEmpty()
														join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
														where pod.PurchaseOrderId == purchaseId && pod.IsRelease == false
															 && pod.IsBillable == true && pod.ItemCodeId == materialId
														select new JobTicketMaterialDetailViewModel()
														{
															PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
															// Quantity = pod.ReceivedQty,
															// Quantity = receivedQty,
															Quantity = 1,
															Rate = 0,
															IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
															TaxAmount = 0,      //taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
															UnitPrice = pod.UnitPrice,
															UOMforCustomerAndVendorId = pod.UOMforCustomerAndVendorId,
															UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName
														}).FirstOrDefault();

				}

				if (jobTicketMaterialDetailViewModel != null)
				{
					//for default qty 1 load 
					//Received Qty Minus JT Used Qty = Remaining Qty
					//var jtQty = db.JobTicketMaterialDetail.Where(x => x.PurchaseOrderId == purchaseId && x.MaterialId == materialId).Select(r => r.Quantity).Sum();
					//jobTicketMaterialDetailViewModel.Quantity = jobTicketMaterialDetailViewModel != null ? jobTicketMaterialDetailViewModel.Quantity - jtQty : jtQty;

					decimal MarkUpPercentage = 0;
					CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId);
					if (customerPriceSheet != null)
					{
						MarkUpPercentage = customerPriceSheet.MarkUpPercentage;
					}
					if (isAsset)
					{
						var IsRateFromMarkup = false;
						if (projectId != null && projectId != Guid.Empty)
							IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
										 && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
						if (IsRateFromMarkup)
						{
							jobTicketMaterialDetailViewModel.IsRateFromMarkup = true;
						}
						else
						{
							jobTicketMaterialDetailViewModel.IsRateFromMarkup = false;
						}
						var totalPOTax = db.AssignAsset.Where(x => x.Id == purchaseId).Sum(r => r.Cost);
						jobTicketMaterialDetailViewModel.Rate = totalPOTax + (totalPOTax * MarkUpPercentage / 100);
					}
					else if (projectId != null && IsCheckInProject) // bill type Bid or change order
					{
						var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
						var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == materialId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
						var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									  && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
						if (IsRateFromMarkup)
						{

							jobTicketMaterialDetailViewModel.IsRateFromMarkup = true;
							jobTicketMaterialDetailViewModel.Rate = jobTicketMaterialDetailViewModel.UnitPrice + ((jobTicketMaterialDetailViewModel.UnitPrice * ItemTaxRatesDetail) / 100);
						}
						else
						{
							var PoAmountWithTax = jobTicketMaterialDetailViewModel.UnitPrice + ((jobTicketMaterialDetailViewModel.UnitPrice * ItemTaxRatesDetail) / 100);
							jobTicketMaterialDetailViewModel.IsRateFromMarkup = false;
							jobTicketMaterialDetailViewModel.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
						}
					}
					else // LOE, Time & Material, Work Order, Yard
					{
						var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseId).VendorId;
						var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == materialId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
						var PoAmountWithTax = jobTicketMaterialDetailViewModel.UnitPrice + ((jobTicketMaterialDetailViewModel.UnitPrice * ItemTaxRatesDetail) / 100);
						jobTicketMaterialDetailViewModel.IsRateFromMarkup = false;
						jobTicketMaterialDetailViewModel.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
					}

					var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == custId).CustomerPriceSheetId;
					jobTicketMaterialDetailViewModel.ListOfEquipmentChargesType = (from cpd in db.CustomerPriceSheetDetail
																				   join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
																				   from uom in aa.DefaultIfEmpty()
																				   where uom.Status == (int)StatusEnum.Active
																					   && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																					   && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
																					   //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																					   && cpd.CustomerPriceSheetId == customerPriceSheetid
																						&& cpd.IsDeleted == false && cpd.ItemCodeId == materialId
																				   select new SelectListItem()
																				   {
																					   Text = uom.UnitOfMeasureName,
																					   Value = uom.Id.ToString(),
																				   }).ToList();

					response.Data = jobTicketMaterialDetailViewModel;
				}

				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetMaterialPOItem - {ex}");
				return null;
			}
		}

		// OLD Code 26-5-2023
		//public List<JobTicketMaterialDetailViewModel> AddNewMaterials(PoToItemViewModel request)
		//{
		//    try
		//    {
		//        decimal taxPercentage = GetTaxPercentage(request.CustomerId, request.JobClassTypeId, request.LeaseLocationId, request.BranchLocationId);
		//        List<SelectListItem> customerUnitsList = GetCustomerUnits(request.CustomerId);
		//        CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == request.CustomerId);
		//        List<JobTicketMaterialDetailViewModel> jobTicketMaterialDetailViewModel = new List<JobTicketMaterialDetailViewModel>();
		//        //if (customerPriceSheet != null)
		//        //{
		//        jobTicketMaterialDetailViewModel = (from pod in db.PurchaseOrderDetail
		//                                            join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//                                            #region UOM Join
		//                                            //join a in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals a.Id into aa
		//                                            //from uomcv in aa.DefaultIfEmpty()
		//                                            //where uomcv.Status == (int)StatusEnum.Active
		//                                            //&& uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//                                            //&& (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//                                            #endregion
		//                                            //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId into bb
		//                                            //from cpd in bb.DefaultIfEmpty()
		//                                            //where (cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved || cpd == null)
		//                                            //join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//                                            where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//                                            //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//                                            select new JobTicketMaterialDetailViewModel()
		//                                            {
		//                                                MaterialName = itm.ItemDescription,
		//                                                PurchaseOrderId = pod.PurchaseOrderId,
		//                                                PurchaseOrderDetailId = pod.PurchaseOrderDetailId,
		//                                                MaterialId = itm.ItemCodeId,
		//                                                //UOMforCustomerAndVendorId = uomcv.Id,
		//                                                //RateTypeName = unt.UnitOfMeasureName,
		//                                                Quantity = pod.Qty,
		//                                                //Rate = pod.UnitPrice,
		//                                                Rate = 0,
		//                                                IsTaxApply = false,// cpd.Taxable == "Yes", //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//                                                TaxAmount = 0 // taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
		//                                            }).Distinct().ToList();
		//        //}
		//        //else
		//        //{
		//        //#region 16_5_code
		//        //jobTicketMaterialDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                    join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                    #region UOM Join
		//        //                                    join a in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals a.UnitOfMeasureId into aa
		//        //                                    from uomcv in aa.DefaultIfEmpty()
		//        //                                    where uomcv.Status == (int)StatusEnum.Active
		//        //                                    && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                     && (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//        //                                    #endregion
		//        //                                    //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                    //where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                    join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                    where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                    //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                    select new JobTicketMaterialDetailViewModel()
		//        //                                    {
		//        //                                        MaterialName = itm.ItemDescription,
		//        //                                        PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                        MaterialId = itm.ItemCodeId,
		//        //                                        UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                        RateTypeName = unt.UnitOfMeasureName,
		//        //                                        Quantity = pod.Qty,
		//        //                                        Rate = pod.UnitPrice,
		//        //                                        IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                        TaxAmount = 0
		//        //                                    }).Distinct().ToList(); 
		//        // #endregion


		//        //    jobTicketMaterialDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                        join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                        #region UOM Join
		//        //                                        join a in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals a.Id into aa
		//        //                                        from uomcv in aa.DefaultIfEmpty()
		//        //                                        where uomcv.Status == (int)StatusEnum.Active
		//        //                                        && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                        && (uomcv.CustomerId == request.CustomerId || (uomcv.CustomerId == null || uomcv.VendorId == null))
		//        //                                        #endregion
		//        //                                        //join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                        //where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                        join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                        where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId) && pod.IsRelease == false
		//        //                                        //let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                        select new JobTicketMaterialDetailViewModel()
		//        //                                        {
		//        //                                            MaterialName = itm.ItemDescription,
		//        //                                            PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                            MaterialId = itm.ItemCodeId,
		//        //                                            UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                            RateTypeName = unt.UnitOfMeasureName,
		//        //                                            Quantity = pod.Qty,
		//        //                                            Rate = pod.UnitPrice,
		//        //                                            IsTaxApply = false,  //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                            TaxAmount = 0
		//        //                                        }).Distinct().ToList();

		//        //}
		//        //List<JobTicketMaterialDetailViewModel> jobTicketMaterialDetailViewModel = (from pod in db.PurchaseOrderDetail
		//        //                                                                           join itm in db.ItemCode on pod.ItemCodeId equals itm.ItemCodeId
		//        //                                                                           #region UOM Join
		//        //                                                                           join uomcv in db.UOMforCustomerAndVendor on pod.UnitOfMeasureId equals uomcv.UnitOfMeasureId into aa
		//        //                                                                           from uomcv in aa.DefaultIfEmpty()
		//        //                                                                           where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.CustomerId == request.CustomerId
		//        //                                                                           #endregion
		//        //                                                                           join cpd in db.CustomerPriceSheetDetail on uomcv.Id equals cpd.UOMForCustomerAndVendorId
		//        //                                                                           where cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//        //                                                                           join unt in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals unt.UnitOfMeasureId
		//        //                                                                           where request.PurchaseOrderId.Any(u => u == pod.PurchaseOrderId)
		//        //                                                                           let rate = customerPriceSheet == null ? pod.UnitPrice : cpd.Price
		//        //                                                                           select new JobTicketMaterialDetailViewModel()
		//        //                                                                           {
		//        //                                                                               MaterialName = itm.ItemDescription,
		//        //                                                                               PurchaseOrderId = pod.PurchaseOrderId,
		//        //                                                                               MaterialId = itm.ItemCodeId,
		//        //                                                                               UOMforCustomerAndVendorId = uomcv.Id,
		//        //                                                                               RateTypeName = unt.UnitOfMeasureName,
		//        //                                                                               Quantity = pod.Qty,
		//        //                                                                               Rate = rate,
		//        //                                                                               IsTaxApply = cpd.Taxable == "Yes", //IsTaxApply = cpd.Taxable == "Yes" ? true : false,
		//        //                                                                               TaxAmount = taxPercentage > 0 ? (rate * pod.Qty) * taxPercentage / 100 : 0
		//        //                                                                           }).Distinct().ToList();
		//        if (jobTicketMaterialDetailViewModel != null && jobTicketMaterialDetailViewModel.Count > 0)
		//        {
		//            jobTicketMaterialDetailViewModel.ForEach(p => p.ListOfEquipmentChargesType = customerUnitsList);
		//        }
		//        return jobTicketMaterialDetailViewModel;
		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.LogError($"JobTicketRepo AddNewMaterial - {ex}");
		//        return null;
		//    }
		//}

		#endregion

		#region Get UOM for Customer Perticular if Not Found Than all -Old Code Commented
		//public List<SelectListItem> GetCustomerUnits(long customerId)
		//{
		//    try
		//    {
		//        List<SelectListItem> customerUnits = (from UOMCV in db.UOMforCustomerAndVendor
		//                                              join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
		//                                              where UOMCV.Status == (int)StatusEnum.Active
		//                                              && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//                                              && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
		//                                              && UOMCV.CustomerId == customerId
		//                                              orderby a.UnitOfMeasureName ascending
		//                                              select new SelectListItem()
		//                                              {
		//                                                  Text = a.UnitOfMeasureName,
		//                                                  Value = UOMCV.Id.ToString(),
		//                                              }).ToList();
		//        if (customerUnits != null && customerUnits.Count > 0)
		//        {
		//            return customerUnits;
		//        }
		//        else
		//        {
		//            #region Get All Customer Units
		//            List<SelectListItem> allCustomerUnits = (from UOMCV in db.UOMforCustomerAndVendor
		//                                                     join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
		//                                                     where UOMCV.Status == (int)StatusEnum.Active
		//                                                      && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
		//                                                     && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
		//                                                     && UOMCV.CustomerId == null && UOMCV.VendorId == null
		//                                                     orderby a.UnitOfMeasureName ascending
		//                                                     select new SelectListItem()
		//                                                     {
		//                                                         Text = a.UnitOfMeasureName,
		//                                                         Value = UOMCV.Id.ToString(),
		//                                                     }).ToList();
		//            #endregion

		//            if (allCustomerUnits != null && allCustomerUnits.Count > 0)
		//                return allCustomerUnits;
		//            else
		//                return new List<SelectListItem>();
		//        }
		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.LogError($"JobTicketRepo GetCustomerUnits - {ex}");
		//        return new List<SelectListItem>();
		//    }
		//}

		#endregion

		#region Get UOM for Customer Perticular Or all
		public List<SelectListItem> GetCustomerUnits(long customerId)
		{
			try
			{
				List<SelectListItem> customerUnits = (from uomcv in db.UOMforCustomerAndVendor
														  //join a in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals a.UnitOfMeasureId into aa
														  //from uom in aa.DefaultIfEmpty()
													  where uomcv.Status == (int)StatusEnum.Active
														  && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
														  && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
														  && (uomcv.CustomerId == customerId || (uomcv.CustomerId == null && uomcv.CustomerId == null))
													  orderby uomcv.CreatedDate
													  select new SelectListItem()
													  {
														  Text = uomcv.UnitOfMeasureName,
														  Value = uomcv.Id.ToString(),
													  }).ToList();
				if (customerUnits != null && customerUnits.Count > 0)
				{
					return customerUnits;
				}
				else
				{
					return new List<SelectListItem>();
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetCustomerUnits - {ex}");
				return new List<SelectListItem>();
			}
		}

		#endregion

		//public ApiResponseModel AddAutomaticFleet(Guid employeeId, int hours, Guid refId, long customerId)
		//{
		//    ApiResponseModel response = new ApiResponseModel();
		//    try
		//    {
		//        List<JobTicketFleetDetailViewModel> jobTicketFleetDetailViewModels = new List<JobTicketFleetDetailViewModel>();
		//        jobTicketFleetDetailViewModels = (from ufa in db.UserFleetAssetMapping
		//                                          join ast in db.AssignAsset on ufa.AssignAssetId equals ast.Id
		//                                          join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
		//                                          join po in db.PurchaseOrder on ast.PurchaseOrderId equals po.PurchaseOrderId
		//                                          where ast.IsDeleted == false
		//                                          && ufa.UserId == employeeId
		//                                          select new JobTicketFleetDetailViewModel()
		//                                          {
		//                                              FleetName = ic.ItemDescription,
		//                                              Hours = hours,
		//                                              Rate = 0,
		//                                              Note = string.Empty,
		//                                              RefId = refId
		//                                          }).ToList();
		//        if (jobTicketFleetDetailViewModels != null && jobTicketFleetDetailViewModels.Count > 0)
		//        {
		//            jobTicketFleetDetailViewModels.ForEach(p => p.ListOfEquipment = (from ufa in db.UserFleetAssetMapping
		//                                                                             join ast in db.AssignAsset on ufa.AssignAssetId equals ast.Id
		//                                                                             join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
		//                                                                             join po in db.PurchaseOrder on ast.PurchaseOrderId equals po.PurchaseOrderId
		//                                                                             where ast.IsDeleted == false
		//                                                                             && ufa.UserId == employeeId
		//                                                                             select new SelectListItem()
		//                                                                             {
		//                                                                                 Text = po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription,
		//                                                                                 Value = ufa.AssignAssetId.ToString()
		//                                                                             }).ToList()
		//                                                                      );
		//            jobTicketFleetDetailViewModels.ForEach(p => p.ListOfRateType = GetCustomerUnits(customerId));
		//            response.Data = jobTicketFleetDetailViewModels;
		//        }
		//        else
		//        {
		//            response.Code = (int)HttpStatusCode.NotFound;
		//            response.Message = CommonString.NoRecordFound;
		//        }
		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.LogError($"JobTicketRepo AddAutomaticFleet - {ex}");
		//        response.Code = (int)HttpStatusCode.InternalServerError;
		//        response.Message = CommonString.InternalServerError;
		//    }
		//    return response;
		//}

		public decimal GetTaxPercentage(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
		{
			try
			{
				string jobClassType = db.JobClassType.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.JobClassTypeId == jobClassTypeId)?.TaxApplicable;
				if (!string.IsNullOrEmpty(jobClassType) || jobClassType == "Yes")
				{
					Customer customer = db.Customer.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
					if (customer != null)
					{
						if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
						{
							if (customer.CityId == null)
							{
								return 0;
							}
							else
							{
								JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == customer.CityId);
								if (jobTicketTaxMaster != null)
								{
									return jobTicketTaxMaster.TotalTaxPercentage;
								}
								else
								{
									return 0;
								}
							}
						}
						else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
						{
							LeaseLocation leaseLocation = db.LeaseLocation.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.LeaseLocationId == leaseLocationId);
							if (leaseLocation != null && leaseLocation.CityId != null)
							{
								JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == leaseLocation.CityId);
								if (jobTicketTaxMaster != null)
								{
									return jobTicketTaxMaster.TotalTaxPercentage;
								}
								else
								{
									return 0;
								}
							}
							else
							{
								return 0;
							}
						}
						else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
						{
							BranchLocation branchLocation = db.BranchLocation.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.BranchId == branchLocationId);
							if (branchLocation != null && branchLocation.CityId != null)
							{
								JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == branchLocation.CityId);
								if (jobTicketTaxMaster != null)
								{
									return jobTicketTaxMaster.TotalTaxPercentage;
								}
								else
								{
									return 0;
								}
							}
							else
							{
								return 0;
							}
						}
						else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
						{
							CustomTaxRatesMaster customTaxRatesMaster = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.Id == customer.CustomTaxRatesId);
							if (customTaxRatesMaster != null)
							{
								return customTaxRatesMaster.TaxPercentage;
							}
							else
							{
								return 0;
							}
						}
					}
					else
					{
						return 0;
					}
				}
				return 0;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetTaxPercentage - {ex}");
				return 0;
			}
		}

		public decimal GetTaxPercentageForJobTicket(long customerId, int CustomerSalesTaxTypeId, Guid leaseLocationId, long branchLocationId)
		{
			try
			{
				Customer customer = db.Customer.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
				if (customer != null)
				{
					if (CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
					{
						if (customer.CityId == null)
						{
							return 0;
						}
						else
						{
							JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == customer.CityId);
							if (jobTicketTaxMaster != null)
							{
								return jobTicketTaxMaster.TotalTaxPercentage;
							}
							else
							{
								return 0;
							}
						}
					}
					else if (CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
					{
						LeaseLocation leaseLocation = db.LeaseLocation.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.LeaseLocationId == leaseLocationId);
						if (leaseLocation != null && leaseLocation.CityId != null)
						{
							JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == leaseLocation.CityId);
							if (jobTicketTaxMaster != null)
							{
								return jobTicketTaxMaster.TotalTaxPercentage;
							}
							else
							{
								return 0;
							}
						}
						else
						{
							return 0;
						}
					}
					else if (CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
					{
						BranchLocation branchLocation = db.BranchLocation.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.BranchId == branchLocationId);
						if (branchLocation != null && branchLocation.CityId != null)
						{
							JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == branchLocation.CityId);
							if (jobTicketTaxMaster != null)
							{
								return jobTicketTaxMaster.TotalTaxPercentage;
							}
							else
							{
								return 0;
							}
						}
						else
						{
							return 0;
						}
					}
					else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
					{
						CustomTaxRatesMaster customTaxRatesMaster = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.Id == customer.CustomTaxRatesId);
						if (customTaxRatesMaster != null)
						{
							return customTaxRatesMaster.TaxPercentage;
						}
						else
						{
							return 0;
						}
					}
				}
				else
				{
					return 0;
				}
				return 0;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetTaxPercentageForJobTicket - {ex}");
				return 0;
			}
		}

		public ApiResponseModel GetCustomerData(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				string afeNumberOrAFEProperty = (from a in db.AFENumber
												 where a.Status != (int)StatusEnum.Deleted
												 && a.ApprovedStatus == (int)ApprovedStatusEnum.Approved
												 && a.CustomerId == customerId && a.LeaseLocationId == leaseLocationId
												 select a.AFENumberOrAFEProperty).FirstOrDefault();
				var customer = (from cst in db.Customer
								where cst.Status == (int)StatusEnum.Active && cst.CustomerId == customerId
								select cst).FirstOrDefault();
				if (customer == null)
				{
					response.Message = "Customer not found or not active";
					response.Code = (int)HttpStatusCode.NotFound;
					return response;
				}
				decimal taxPercentage = 0;
				CustomerDataViewModel customerData;
				if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation || customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation || customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
				{
					taxPercentage = GetTaxPercentage(customerId, jobClassTypeId, leaseLocationId, branchLocationId);
					customerData = new CustomerDataViewModel()
					{
						AFENumber = afeNumberOrAFEProperty,
						IsCustomTax = false,
						CustomTaxName = string.Empty,
						CustomerSalesTaxTypeId = customer.CustomerSalesTaxTypeId,
						TaxPercentage = taxPercentage,
					};
				}
				else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
				{
					customerData = (from cst in db.Customer
									join a in db.CustomTaxRatesMaster on cst.CustomTaxRatesId equals a.Id into aa
									from cstmtx in aa.DefaultIfEmpty()
									where cst.Status == (int)StatusEnum.Active && cst.CustomerId == customerId
									select new CustomerDataViewModel
									{
										AFENumber = afeNumberOrAFEProperty,
										IsCustomTax = cst.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax, //IsCustomTax = cst.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax ? true : false,
										CustomTaxName = cstmtx.CustomTaxName,
										CustomerSalesTaxTypeId = cst.CustomerSalesTaxTypeId,
										TaxPercentage = cstmtx.TaxPercentage,
									}).FirstOrDefault();
				}
				else
				{
					customerData = new CustomerDataViewModel()
					{
						AFENumber = afeNumberOrAFEProperty,
						IsCustomTax = false,
						CustomTaxName = string.Empty,
						CustomerSalesTaxTypeId = customer.CustomerSalesTaxTypeId,
						TaxPercentage = 0,
					};
				}
				#region Common Code 
				customerData.LeaseLocationId = leaseLocationId;
				customerData.ListOfLeaseLocation = (from r in db.LeaseLocation
													where r.Status == (int)StatusEnum.Active
													&& r.ApprovedStatus == (int)ApprovedStatusEnum.Approved
													&& r.CustomerId == customerId
													orderby r.LeaseLocationName ascending
													select new SelectListItem()
													{
														Text = r.LeaseLocationName,
														Value = r.LeaseLocationId.ToString(),
													}).ToList();
				customerData.ListOfCustomerForeman = (from cf in db.CustomerForeman
													  where cf.Status == (int)StatusEnum.Active
													  && cf.CustomerId == customerId
													  orderby cf.FirstName + ' ' + cf.LastName ascending
													  select new SelectListItem()
													  {
														  Text = cf.FirstName + ' ' + cf.LastName,
														  Value = cf.CustomerForemanId.ToString(),
													  }).ToList();
				#endregion
				response.Data = customerData;

			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetCustomerData - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}

		public ApiResponseModel AddPerDiemRequest(Guid? id)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				JobTicketPerDiemRequestViewModel jobTicketPerDiemRequestViewModel;
				if (id != Guid.Empty) //Edit
				{
					jobTicketPerDiemRequestViewModel = (from jpdr in db.JobTicketPerDiemRequestDetail
														join emp in db.Employee on jpdr.EmployeeId equals emp.ID
														join pdr in db.PerDiemRequest on jpdr.PerDiemRequestId equals pdr.Id
														join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id
														join uomcv in db.UOMforCustomerAndVendor on pdr.UOMId equals uomcv.Id
														where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
														//join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
														where jpdr.Id == id
														select new JobTicketPerDiemRequestViewModel()
														{
															Id = jpdr.Id,
															JobTicketId = jpdr.JobTicketId,
															BillableRate = pdr.BillableRate,
															EmployeeId = jpdr.EmployeeId,
															EmployeeName = emp.FirstName + ' ' + emp.LastName,
															PayDiemRate = pdr.PayDiemRate,
															Date = pdr.Date.ToString("MM-dd-yyyy"),
															UOM = uomcv.UnitOfMeasureName,
															PerDiemName = pds.Name,
															PerDiemRequestId = jpdr.PerDiemRequestId
														}).FirstOrDefault();
					if (jobTicketPerDiemRequestViewModel != null)
					{
						jobTicketPerDiemRequestViewModel.ListOfDate = (from pdr in db.PerDiemRequest
																	   where pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																	   && pdr.Status == (int)StatusEnum.Active
																	   && pdr.EmployeeId == jobTicketPerDiemRequestViewModel.EmployeeId
																	   && pdr.IsUsed == false
																	   || pdr.Id == jobTicketPerDiemRequestViewModel.PerDiemRequestId
																	   select new SelectListItem
																	   {
																		   Text = pdr.Date.ToString("MM-dd-yyyy"),
																		   Value = pdr.Id.ToString()
																	   }).ToList();
						jobTicketPerDiemRequestViewModel.ListOfEmployee = (from pdr in db.PerDiemRequest
																		   join emp in db.Employee on pdr.EmployeeId equals emp.ID
																		   where pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																		   && pdr.Status == (int)StatusEnum.Active
																		   && pdr.IsUsed == false
																		   || emp.ID == jobTicketPerDiemRequestViewModel.EmployeeId
																		   orderby emp.FirstName + ' ' + emp.LastName ascending
																		   select new SelectListItem
																		   {
																			   Text = emp.FirstName + ' ' + emp.LastName,
																			   Value = emp.ID.ToString()
																		   }).Distinct().ToList();

						response.Data = jobTicketPerDiemRequestViewModel;
					}
					else
					{
						response.Code = (int)HttpStatusCode.NotFound;
						response.Message = CommonString.NoRecordFound;
						response.Data = jobTicketPerDiemRequestViewModel = new JobTicketPerDiemRequestViewModel();
					}
				}
				else  //Add
				{
					//Add Both Employee Dropdown Data
					jobTicketPerDiemRequestViewModel = new JobTicketPerDiemRequestViewModel();
					jobTicketPerDiemRequestViewModel.ListOfEmployee = (from pdr in db.PerDiemRequest
																	   join emp in db.Employee on pdr.EmployeeId equals emp.ID
																	   where pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved
																	   && pdr.Status == (int)StatusEnum.Active
																	   && pdr.IsUsed == false
																	   orderby emp.FirstName + ' ' + emp.LastName ascending
																	   select new SelectListItem
																	   {
																		   Text = emp.FirstName + ' ' + emp.LastName,
																		   Value = emp.ID.ToString()
																	   }).Distinct().ToList();
					if (jobTicketPerDiemRequestViewModel.ListOfEmployee != null && jobTicketPerDiemRequestViewModel.ListOfEmployee.Count > 0)
					{
						response.Data = jobTicketPerDiemRequestViewModel;
					}
					else
					{
						response.Code = (int)HttpStatusCode.NotFound;
						response.Message = CommonString.NoRecordFound;
						response.Data = jobTicketPerDiemRequestViewModel = new JobTicketPerDiemRequestViewModel();
					}
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddPerDiemRequest - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}

		public ApiResponseModel GetPerDiemRequestDateList(Guid employeeId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				List<SelectListItem> listOfDates = new List<SelectListItem>();
				listOfDates = (from pdr in db.PerDiemRequest
							   where pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved
							   && pdr.Status == (int)StatusEnum.Active
							   && pdr.EmployeeId == employeeId
							   && pdr.IsUsed == false
							   select new SelectListItem
							   {
								   Text = pdr.Date.ToString("MM-dd-yyyy"),
								   Value = pdr.Id.ToString()
							   }).ToList();
				if (listOfDates != null && listOfDates.Count > 0)
				{
					response.Data = listOfDates;
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetPerDiemRequestDateList - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}

		public ApiResponseModel GetPerDiemRequestData(Guid employeeId, Guid perDiemRequestId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				PerDiemRequestData perDiemRequestData = (from pdr in db.PerDiemRequest
														 join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id
														 join uomcv in db.UOMforCustomerAndVendor on pdr.UOMId equals uomcv.Id
														 //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId into aa
														 //from uom in aa.DefaultIfEmpty()
														 join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into bb
														 from uomt in bb.DefaultIfEmpty()
														 where pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved
														 && pdr.Status == (int)StatusEnum.Active
														 && pdr.EmployeeId == employeeId && pdr.Id == perDiemRequestId
														 && pdr.IsUsed == false
														 select new PerDiemRequestData
														 {
															 PerDiemName = pds.Name,
															 PerDiemRate = pdr.PayDiemRate,
															 BillableRate = pdr.BillableRate,
															 UOMName = uomcv.UnitOfMeasureName,
															 UOMId = uomcv.Id,
															 UOMType = uomt.MeasureTypeName
														 }).FirstOrDefault();
				if (perDiemRequestData != null)
				{
					response.Data = perDiemRequestData;
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetPerDiemRequestDateList - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}

		public ApiResponseModel FillProject(long custId, string type)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				List<SelectListItem> ListOfProject = new List<SelectListItem>();
				if (type == "C")
				{
					ListOfProject = (from p in db.Project
										 //join r in db.ChangeOrderRequest on p.ProjectId equals r.ProjectId
									 join bcm in db.Customer on p.CustomerId equals bcm.CustomerId
									 where bcm.Status == (int)StatusEnum.Active
									 where p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved
									 && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									 && p.CustomerId == custId
									 orderby p.ProjectName ascending
									 select new SelectListItem
									 {
										 Text = p.ProjectName,
										 Value = p.ProjectId.ToString(),
									 }).ToList();

					//var lst = (from r in db.ChangeOrderRequest
					//           where r.ApprovedStatus == (int)ApprovedStatusEnum.Approved
					//           select new
					//           {
					//               r.ProjectId
					//           }).ToList();

					var lst = db.ChangeOrderRequest.Where(p => p.ApprovedStatus == 2).Select(p => p.ProjectId).ToList();

					ListOfProject = ListOfProject.Where(p => lst.Contains(Guid.Parse(p.Value))).ToList();
				}
				else
				{
					ListOfProject = (from p in db.Project
									 join bcm in db.Customer on p.CustomerId equals bcm.CustomerId
									 where bcm.Status == (int)StatusEnum.Active
									 where p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved
									 && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									 && p.CustomerId == custId
									 orderby p.ProjectName ascending
									 select new SelectListItem
									 {
										 Text = p.ProjectName,
										 Value = p.ProjectId.ToString(),
									 }).ToList();
				}


				if (ListOfProject == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = ListOfProject;
					response.Message = "FillProject Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillProject - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"FillBidClass failed.";
				response.Data = new List<SelectListItem>();
			}
			return response;
		}

		public ApiResponseModel FillBidClass(Guid projectId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				FillBidClassViewModel fillBidClassViewModel = new FillBidClassViewModel();
				fillBidClassViewModel.ListOfBidClass = (from bd in db.ProjectBidItemDetail
														join bcm in db.BidClassMaster on bd.BidClassId equals bcm.BidClassId
														where bcm.Status == (int)StatusEnum.Active
														where bd.ProjectId == projectId
														orderby bcm.BidClassName
														select new SelectListItem
														{
															Text = bcm.BidClassName,
															Value = bcm.BidClassId.ToString(),
														}).Distinct().ToList();
				var leaselocation = db.Project.Where(p => p.ProjectId == projectId).Select(p => p.LeaseLocationId).FirstOrDefault();
				fillBidClassViewModel.LeaseLocationId = leaselocation.HasValue ? leaselocation.Value : Guid.Empty;
				if (fillBidClassViewModel.ListOfBidClass == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = fillBidClassViewModel;
					response.Message = "FillBidClass Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillBidClass - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"FillBidClass failed.";
				response.Data = new List<SelectListItem>();
			}
			return response;
		}

		public ApiResponseModel FillBidItem(Guid projectId, Guid bidClassId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				List<SelectListItem> listOfBidItem = new List<SelectListItem>();

				listOfBidItem = (from bd in db.ProjectBidItemDetail
								 join bci in db.BidItemMaster on bd.BidItemId equals bci.BidItemId
								 where bci.Status == (int)StatusEnum.Active
								 orderby bci.BidItemName
								 where bd.ProjectId == projectId && bci.BidClassId == bidClassId
								 select new SelectListItem
								 {
									 Text = bci.BidItemName,
									 Value = bci.BidItemId.ToString(),
								 }).ToList();
				if (listOfBidItem == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = listOfBidItem;
					response.Message = "FillBidItem Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillBidItem - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"FillBidItem failed.";
				response.Data = new List<SelectListItem>();
			}
			return response;
		}

		public ApiResponseModel GetPONameById(Guid poId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				SelectListItem poNameId = new SelectListItem();
				poNameId = (from p in db.PurchaseOrder
							where p.PurchaseOrderId == poId
							select new SelectListItem
							{
								Text = p.POName + " [" + p.PurchaseOrderNo + "]",
								Value = p.PurchaseOrderId.ToString(),
							}).FirstOrDefault();
				if (poNameId == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = poNameId;
					response.Message = "PoName Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillBidClass - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"FillBidClass failed.";
				response.Data = new List<SelectListItem>();
			}
			return response;
		}

		public ApiResponseModel GetEmployeePrediem(Guid employeeId, DateTime jobTicketDate, long customerId, Guid projectId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				EmployeePrediemResponseModel employeePrediem = new EmployeePrediemResponseModel();

				bool IsEmpPayroll = db.EmployeePayrollSetting.Any(r => r.EmployeeId == employeeId);

				employeePrediem = (from u in db.Employee
								   join e in db.EmployeeTitle on u.EmployeeTitleId equals e.EmployeeTitleId
								   join p in db.EmployeePayrollSetting on u.ID equals p.EmployeeId into aa
								   from p in aa.DefaultIfEmpty()
								   join pay in db.PaySchedule on p.PayScheduleId equals pay.PayScheduleId into bb
								   from pay in bb.DefaultIfEmpty()
								   where u.ID == employeeId && e.Status == (int)StatusEnum.Active
								   select new EmployeePrediemResponseModel()
								   {
									   EmployeeTitleId = e.EmployeeTitleId,
									   TotalHours = pay.PayFrequency == (int)PayFrequencyType.Weekly ? 40 : 80,
									   NoOfHoursDay = p.NoOfHoursDay
								   }).FirstOrDefault();
				if (employeePrediem != null)
				{
					employeePrediem.IsEmpPayroll = IsEmpPayroll;
					employeePrediem.ListOfEmployeePreDiem = (from pdr in db.PerDiemRequest
															 join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id
															 where pdr.ApprovedStatus == (int)ApprovedStatusEnum.Approved
															 && pdr.Status == (int)StatusEnum.Active
															 && pdr.EmployeeId == employeeId
															 && pdr.Date.Date == jobTicketDate.Date && pdr.CustomerId == customerId
															 && pds.Billable.ToLower() == "yes"
															 select new SelectListItem
															 {
																 Text = pds.Name,
																 Value = pdr.Id.ToString(),
															 }).ToList();
					employeePrediem.ListOfMileageRequest = (from mlgr in db.MileageRequest
															join ms in db.MileageSetting on mlgr.MileageSettingId equals ms.Id
															join mcm in db.MileageRequestCustomerMapping on mlgr.Id equals mcm.MileageRequestId
															where mlgr.ApprovedStatus == (int)ApprovedStatusEnum.Approved
															&& mlgr.Status == (int)StatusEnum.Active
															&& mlgr.EmployeeId == employeeId
															&& mlgr.Date.Date == jobTicketDate.Date && mcm.CustomerId == customerId
															&& mlgr.Billable.ToLower() == "yes"
															select new SelectListItem
															{
																Text = ms.Name,
																Value = mlgr.Id.ToString(),
															}).Distinct().ToList();
					employeePrediem.UsedHours = (from jthm in db.JobTicketEmployeeHoursMapping
												 join p in db.PayScheduleDetail on jthm.PayScheduleDetailId equals p.Id
												 where (p.PayScheduleStartDate <= jobTicketDate && p.PayScheduleEndDate >= jobTicketDate) && jthm.EmployeeId == employeeId
												 select new
												 {
													 jthm.Hours
												 }).Sum(x => x.Hours);
					if (projectId != Guid.Empty)
						employeePrediem.IsProjectMarkup = db.Project.FirstOrDefault(p => p.ProjectId == projectId).IsRateFromMarkup;
					response.Data = employeePrediem;
				}
				else
				{
					EmployeePrediemResponseModel eprm = new EmployeePrediemResponseModel();
					eprm.IsEmpPayroll = IsEmpPayroll;

					response.Data = eprm;
					response.Code = (int)HttpStatusCode.NotFound;
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillBidClass - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"FillBidClass failed.";
				response.Data = new List<SelectListItem>();
			}
			return response;
		}

		public ApiResponseModel MatchPOReceiveQuantity(Guid itemId, Guid poId, int type, int detailId, Guid uomTypeId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				MatchPOReceiveQuantityViewModel model = new MatchPOReceiveQuantityViewModel();

				model.RecurringType = db.PurchaseOrder.Where(p => p.PurchaseOrderId == poId).Select(p => p.PORecurringTypeId).FirstOrDefault();

				//var POQty = (from p in db.PurchaseOrderDetail
				//             where p.PurchaseOrderId == poId && p.ItemCodeId == itemId && p.IsBillable == true && p.IsRelease == false
				//             select p.ReceivedQty).FirstOrDefault();

				decimal POQty = (from POR in db.PurchaseOrderReceiveItems
								 join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
								 where POR.PurchaseOrderId == poId && PORD.ItemCodeId == itemId
								 select
						PORD.ReceiveQty
						).Sum();

				model.TotalQty = POQty;
				if (POQty == 0)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = 0;
				}
				else
				{
					//Received Qty Minus JT Used Qty = Remaining Qty


					var unitOfMeasureTypeMaster = (from uomcv in db.UOMforCustomerAndVendor
												   join uommt in db.UnitOfMeasureTypeMaster
							   on uomcv.MeasureTypeId equals uommt.MeasureTypeId
												   where uomcv.Id == uomTypeId
												   select new
												   {
													   uommt.MeasureTypeName,

												   }).FirstOrDefault();
					model.MeasureTypeName = "";
					if (unitOfMeasureTypeMaster != null)
					{
						model.MeasureTypeName = unitOfMeasureTypeMaster.MeasureTypeName;
					}
					if (type == 2) // Fleet 
					{
						var jtQty = db.JobTicketFleetDetail.Where(x => x.Id != detailId && x.PurchaseOrderId == poId && x.FleetId == itemId).Select(r => r.Hours).Sum();
						//response.Data = POQty - jtQty;
						model.POQty = POQty - jtQty;
					}
					else if (type == 3) // Equipment
					{
						var jtQty = db.JobTicketEquipmentsDetail.Where(x => x.Id != detailId && x.PurchaseOrderId == poId && x.EquipmentId == itemId).Select(r => r.Quantity).Sum();
						//response.Data = POQty - jtQty;
						model.POQty = POQty - jtQty;
					}
					else if (type == 4) // Haul
					{
						var jtQty = db.JobTicketHaulDetail.Where(x => x.Id != detailId && x.PurchaseOrderId == poId && x.HaulId == itemId).Select(r => r.Quantity).Sum();
						//response.Data = POQty - jtQty;
						model.POQty = POQty - jtQty;
					}
					else if (type == 5) // Material
					{
						var jtQty = db.JobTicketMaterialDetail.Where(x => x.Id != detailId && x.PurchaseOrderId == poId && x.MaterialId == itemId).Select(r => r.Quantity).Sum();
						//response.Data = POQty - jtQty;
						model.POQty = POQty - jtQty;
					}
					else if (type == 6) // Service
					{
						var jtQty = db.JobTicketServiceDetail.Where(x => x.Id != detailId && x.PurchaseOrderId == poId && x.ServiceId == itemId).Select(r => r.Quantity).Sum();
						//response.Data = POQty - jtQty;
						model.POQty = POQty - jtQty;
					}
					else
					{
						//response.Data = POQty;
						model.POQty = POQty;
					}
					////response.Data = POQty;
					response.Data = model;
					response.Message = "PO Received Quantity Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo MatchPOReceiveQuantity - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"MatchPOReceiveQuantity failed.";
				response.Data = 0;
			}
			return response;
		}

		public JobTicketViewModel FillBranchMappingData(long branchLocationId)
		{
			try
			{
				JobTicketViewModel jobTicketViewModel = new JobTicketViewModel
				{

					ListOfBilingType = (from bt in db.FieldTicketBilingType
										join btbm in db.BilingTypeBranchMapping on bt.BilingTypeId equals btbm.BilingTypeId
										where bt.Status == (int)StatusEnum.Active && btbm.BranchId == branchLocationId
										orderby bt.BilingTypeName ascending
										select new SelectListItem()
										{
											Text = bt.BilingTypeName,
											Value = bt.BilingTypeId.ToString(),
										}).ToList(),
					ListOfSupervisor = (from u in db.Employee // Emp title is supervisour then get user.
										join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
										where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true
										 && u.BranchLocationId == branchLocationId
										orderby u.FirstName + ' ' + u.LastName ascending
										select new SelectListItem()
										{
											Text = u.FirstName + ' ' + u.LastName,
											Value = u.ID.ToString(),
										}).ToList(),
					//ListOfJobClassType = (from jct in db.JobClassType
					//                      join jctbm in db.JobClassTypeBranchMapping on jct.JobClassTypeId equals jctbm.JobClassTypeId
					//                      where jct.Status == (int)StatusEnum.Active && jctbm.BranchId == branchLocationId
					//                      orderby jct.JobClassTypeName ascending
					//                      select new SelectListJTItemOption()
					//                      {
					//                          Text = jct.JobClassTypeName,
					//                          Value = jct.JobClassTypeId.ToString(),
					//                          IsTaxable = jct.TaxApplicable
					//                      }).ToList(),
					ListOfCustomer = (from c in db.Customer
									  join jctbm in db.BranchLocationCustomerMapping on c.CustomerId equals jctbm.CustomerId
									  where c.Status == (int)StatusEnum.Active && jctbm.BranchId == branchLocationId && (c.ISExceptional == true || c.QuickBookId != null) && c.ParentCustomerId == null
									  orderby c.CustomerName ascending
									  select new SelectListItem()
									  {
										  Text = c.CustomerName,
										  Value = c.CustomerId.ToString(),
									  }).ToList(),
					ListOfClass = (from c in db.ItemClass
								   join jctbm in db.ItemClassBranchMapping on c.ItemClassId equals jctbm.ItemClassId
								   where c.Status == (int)StatusEnum.Active && jctbm.BranchId == branchLocationId /*&& c.QuickBookId != null*/
								   orderby c.ItemClassName ascending
								   select new SelectListItem()
								   {
									   Text = c.ItemClassName,
									   Value = c.ItemClassId.ToString(),
								   }).ToList(),
					ListOfSubCustomer = (from c in db.Customer
										 where c.Status == (int)StatusEnum.Active
											   && c.IsSubCustomer == true
											   && c.ParentCustomerId != null
										 orderby c.CustomerName
										 select new SelectListItem
										 {
											 Text = c.CustomerName,
											 Value = c.CustomerId.ToString()
										 }).ToList(),
				};
				return jobTicketViewModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillBranchMappingData - {ex}");
				return null;
			}
		}

		public ApiResponseModel FillBillingTypeBasedOnJobType(Guid jobClassTypeId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var listOfBilingType = (from bt in db.FieldTicketBilingType
										join btbm in db.JobClassTypeBillingTypesMapping on bt.BilingTypeId equals btbm.BillingTypeId
										where bt.Status == (int)StatusEnum.Active && btbm.JobClassTypeId == jobClassTypeId
										orderby bt.BilingTypeName ascending
										select new SelectListItem()
										{
											Text = bt.BilingTypeName,
											Value = bt.BilingTypeId.ToString(),
										}).ToList();
				response.Data = listOfBilingType;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillBillingTypeBasedOnJobType - {ex}");
				return response;
			}
			return response;
		}

		public List<SelectListJTItemOption> GetJobClassTypesByItemClass(List<long> itemClassIds)
		{
			try
			{
				var jobClassTypes = (from jct in db.JobClassType
									 join map in db.ItemClassJobClassTypeMappings on jct.JobClassTypeId equals map.JobClassTypeId
									 where itemClassIds.Contains(map.ItemClassId)
									 && jct.Status == (int)StatusEnum.Active
									 orderby jct.JobClassTypeName
									 select new SelectListJTItemOption
									 {
										 Text = jct.JobClassTypeName,
										 Value = jct.JobClassTypeId.ToString(),
										 IsTaxable = jct.TaxApplicable
									 }).Distinct().ToList();

				return jobClassTypes;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetJobClassTypesByItemClass - {ex}");
				return new List<SelectListJTItemOption>();
			}
		}

		public List<SelectListItem> GetSubCustomersByParent(long parentCustomerId)
		{
			try
			{
				var subCustomers = (from c in db.Customer
									where c.Status == (int)StatusEnum.Active
										  && c.IsSubCustomer == true
										  && c.ParentCustomerId == parentCustomerId
									orderby c.CustomerName
									select new SelectListItem
									{
										Text = c.CustomerName,
										Value = c.CustomerId.ToString()
									}).ToList();

				return subCustomers;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetSubCustomersByParent - {ex}");
				return new List<SelectListItem>();
			}
		}


		public ApiResponseModel ViewHistoryDetail(long historyId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				DateTime? effectDate = db.JobTicketHistory.FirstOrDefault(p => p.JobTicketHistoryId == historyId).EffectDate;
				HistoryDetailListViewModel historyDetailListViewModel = new HistoryDetailListViewModel();
				List<JobTicket_Audit> jobTicket_Audit = db.JobTicket_Audit.Where(p => p.UpdatedDate == effectDate).Take(2).ToList();
				if (jobTicket_Audit != null && jobTicket_Audit.Count > 0)
				{
					JobTicket_Audit oldHistory = jobTicket_Audit.Where(p => p.Flag == "OLD").FirstOrDefault();
					JobTicket_Audit newHistory = jobTicket_Audit.Where(p => p.Flag == "NEW").FirstOrDefault();

					HistoryDetailViewModel historyDetail;
					if (oldHistory.JobDate != newHistory.JobDate)
					{
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Job Date";
						historyDetail.OldValue = oldHistory.JobDate.ToString("MM/dd/yyyy");
						historyDetail.NewValue = newHistory.JobDate.ToString("MM/dd/yyyy");
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);
					}
					if (oldHistory.BranchLocationId != newHistory.BranchLocationId)
					{
						string oldBranchLocationName = db.BranchLocation.FirstOrDefault(p => p.BranchId == oldHistory.BranchLocationId)?.BranchLocationName;
						string newBranchLocationName = db.BranchLocation.FirstOrDefault(p => p.BranchId == newHistory.BranchLocationId)?.BranchLocationName;
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Branch Location";
						historyDetail.OldValue = oldBranchLocationName;
						historyDetail.NewValue = newBranchLocationName;
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);
					}
					if (oldHistory.SupervisorId != newHistory.SupervisorId)
					{
						Employee oldSupervisorName = db.Employee.FirstOrDefault(p => p.ID == oldHistory.SupervisorId);
						Employee newSupervisorName = db.Employee.FirstOrDefault(p => p.ID == newHistory.SupervisorId);
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Supervisor";
						historyDetail.OldValue = oldSupervisorName.FirstName + ' ' + oldSupervisorName.LastName;
						historyDetail.NewValue = newSupervisorName.FirstName + ' ' + newSupervisorName.LastName;
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);
					}
					if (oldHistory.CustomerId != newHistory.CustomerId)
					{
						string oldCustomerName = db.Customer.FirstOrDefault(p => p.CustomerId == oldHistory.CustomerId)?.CustomerName;
						string newCustomerName = db.Customer.FirstOrDefault(p => p.CustomerId == newHistory.CustomerId)?.CustomerName;
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Customer";
						historyDetail.OldValue = oldCustomerName;
						historyDetail.NewValue = newCustomerName;
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);
					}
					if (oldHistory.BillingTypeId != newHistory.BillingTypeId)
					{
						string oldBilingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == oldHistory.BillingTypeId)?.BilingTypeName;
						string newBilingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == newHistory.BillingTypeId)?.BilingTypeName;
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Billing Type";
						historyDetail.OldValue = oldBilingTypeName;
						historyDetail.NewValue = newBilingTypeName;
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);

						List<string> billingTypeArray = new List<string>()
						{
							"bid",
							"changeorder"
						};
						if (billingTypeArray.Contains(oldBilingTypeName.ToLower()) || billingTypeArray.Contains(newBilingTypeName.ToLower()))
						{
							string oldProjectName = db.Project.FirstOrDefault(p => p.ProjectId == oldHistory.ProjectId)?.ProjectName;
							string newProjectName = db.Project.FirstOrDefault(p => p.ProjectId == newHistory.ProjectId)?.ProjectName;
							historyDetail = new HistoryDetailViewModel();
							historyDetail.ColumnName = "Project";
							historyDetail.OldValue = string.IsNullOrEmpty(oldProjectName) ? "" : oldProjectName;
							historyDetail.NewValue = string.IsNullOrEmpty(newProjectName) ? "" : newProjectName;
							historyDetailListViewModel.HistoryDetails.Add(historyDetail);

							string oldBidClassName = db.BidClassMaster.FirstOrDefault(p => p.BidClassId == oldHistory.BidClassId)?.BidClassName;
							string newBidClassName = db.BidClassMaster.FirstOrDefault(p => p.BidClassId == newHistory.BidClassId)?.BidClassName;
							if (oldProjectName != newProjectName)
							{
								historyDetail = new HistoryDetailViewModel();
								historyDetail.ColumnName = "Bid Class";
								historyDetail.OldValue = string.IsNullOrEmpty(oldBidClassName) ? "" : oldBidClassName;
								historyDetail.NewValue = string.IsNullOrEmpty(newBidClassName) ? "" : newBidClassName;
								historyDetailListViewModel.HistoryDetails.Add(historyDetail);
							}
							string oldBidItemName = db.BidItemMaster.FirstOrDefault(p => p.BidItemId == oldHistory.BidItemId)?.BidItemName;
							string newBidItemName = db.BidItemMaster.FirstOrDefault(p => p.BidItemId == newHistory.BidItemId)?.BidItemName;
							if (oldProjectName != newProjectName)
							{
								historyDetail = new HistoryDetailViewModel();
								historyDetail.ColumnName = "Bid Item";
								historyDetail.OldValue = string.IsNullOrEmpty(oldBidItemName) ? "" : oldBidItemName;
								historyDetail.NewValue = string.IsNullOrEmpty(newBidItemName) ? "" : newBidItemName;
								historyDetailListViewModel.HistoryDetails.Add(historyDetail);
							}

						}
					}
					if (oldHistory.BillingTypeId == newHistory.BillingTypeId)
					{
						string oldBilingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == oldHistory.BillingTypeId)?.BilingTypeName;
						string newBilingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == newHistory.BillingTypeId)?.BilingTypeName;
						List<string> billingTypeArray = new List<string>()
						{
							"bid",
							"changeorder"
						};
						if (billingTypeArray.Contains(oldBilingTypeName.ToLower()) || billingTypeArray.Contains(newBilingTypeName.ToLower()))
						{
							string oldProjectName = db.Project.FirstOrDefault(p => p.ProjectId == oldHistory.ProjectId)?.ProjectName;
							string newProjectName = db.Project.FirstOrDefault(p => p.ProjectId == newHistory.ProjectId)?.ProjectName;
							if (oldProjectName != newProjectName)
							{
								historyDetail = new HistoryDetailViewModel();
								historyDetail.ColumnName = "Project";
								historyDetail.OldValue = string.IsNullOrEmpty(oldProjectName) ? "" : oldProjectName;
								historyDetail.NewValue = string.IsNullOrEmpty(newProjectName) ? "" : newProjectName;
								historyDetailListViewModel.HistoryDetails.Add(historyDetail);
							}
							string oldBidClassName = db.BidClassMaster.FirstOrDefault(p => p.BidClassId == oldHistory.BidClassId)?.BidClassName;
							string newBidClassName = db.BidClassMaster.FirstOrDefault(p => p.BidClassId == newHistory.BidClassId)?.BidClassName;
							if (oldProjectName != newProjectName)
							{
								historyDetail = new HistoryDetailViewModel();
								historyDetail.ColumnName = "Bid Class";
								historyDetail.OldValue = string.IsNullOrEmpty(oldBidClassName) ? "" : oldBidClassName;
								historyDetail.NewValue = string.IsNullOrEmpty(newBidClassName) ? "" : newBidClassName;
								historyDetailListViewModel.HistoryDetails.Add(historyDetail);
							}
							string oldBidItemName = db.BidItemMaster.FirstOrDefault(p => p.BidItemId == oldHistory.BidItemId)?.BidItemName;
							string newBidItemName = db.BidItemMaster.FirstOrDefault(p => p.BidItemId == newHistory.BidItemId)?.BidItemName;
							if (oldProjectName != newProjectName)
							{
								historyDetail = new HistoryDetailViewModel();
								historyDetail.ColumnName = "Bid Item";
								historyDetail.OldValue = string.IsNullOrEmpty(oldBidItemName) ? "" : oldBidItemName;
								historyDetail.NewValue = string.IsNullOrEmpty(newBidItemName) ? "" : newBidItemName;
								historyDetailListViewModel.HistoryDetails.Add(historyDetail);
							}
						}
					}

					if (oldHistory.CustomerForemanId != newHistory.CustomerForemanId)
					{
						CustomerForeman oldCustomerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == oldHistory.CustomerForemanId);
						CustomerForeman newCustomerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == newHistory.CustomerForemanId);
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Customer Representative";
						historyDetail.OldValue = oldCustomerForeman.FirstName + ' ' + oldCustomerForeman.LastName;
						historyDetail.NewValue = newCustomerForeman.FirstName + ' ' + newCustomerForeman.LastName;
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);
					}
					if (oldHistory.LeaseLocationId != newHistory.LeaseLocationId)
					{
						string oldLeaseLocationName = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == oldHistory.LeaseLocationId)?.LeaseLocationName;
						string newLeaseLocationName = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == newHistory.LeaseLocationId)?.LeaseLocationName;
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Lease Location";
						historyDetail.OldValue = oldLeaseLocationName;
						historyDetail.NewValue = newLeaseLocationName;
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);
					}

					if (oldHistory.AFENumber != newHistory.AFENumber)
					{
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "AFE/Project #";
						historyDetail.OldValue = oldHistory.AFENumber;
						historyDetail.NewValue = newHistory.AFENumber;
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);
					}
					if (oldHistory.JobClassTypeId != newHistory.JobClassTypeId)
					{
						string oldJobClassTypeName = db.JobClassType.FirstOrDefault(p => p.JobClassTypeId == oldHistory.JobClassTypeId)?.JobClassTypeName;
						string newJobClassTypeName = db.JobClassType.FirstOrDefault(p => p.JobClassTypeId == newHistory.JobClassTypeId)?.JobClassTypeName;
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Job Class Type";
						historyDetail.OldValue = oldJobClassTypeName;
						historyDetail.NewValue = newJobClassTypeName;
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);
					}

					if (oldHistory.CustomerSalesTaxTypeId != newHistory.CustomerSalesTaxTypeId)
					{
						string oldCustomerSalesTaxType = "";
						string newCustomerSalesTaxType = "";
						if (oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
							oldCustomerSalesTaxType = "Customer Location";
						else if (oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
							oldCustomerSalesTaxType = "Customer Lease Location";
						else if (oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
							oldCustomerSalesTaxType = "Branch Location";
						else if (oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
							oldCustomerSalesTaxType = "Custom Tax";

						if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
							newCustomerSalesTaxType = "Customer Location";
						else if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
							newCustomerSalesTaxType = "Customer Lease Location";
						else if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
							newCustomerSalesTaxType = "Branch Location";
						else if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
							newCustomerSalesTaxType = "Custom Tax";

						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Customer Sales Tax Type";
						historyDetail.OldValue = oldCustomerSalesTaxType;
						historyDetail.NewValue = newCustomerSalesTaxType;
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);

						if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax || oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
						{
							string oldCustomTaxName = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == oldHistory.CustomTaxRatesId)?.CustomTaxName;
							string newCustomTaxName = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == newHistory.CustomTaxRatesId)?.CustomTaxName;
							if (oldCustomTaxName != newCustomTaxName)
							{
								historyDetail = new HistoryDetailViewModel();
								historyDetail.ColumnName = "Custom Tax Name";
								historyDetail.OldValue = string.IsNullOrEmpty(oldCustomTaxName) ? "" : oldCustomTaxName;
								historyDetail.NewValue = string.IsNullOrEmpty(newCustomTaxName) ? "" : newCustomTaxName;
								historyDetailListViewModel.HistoryDetails.Add(historyDetail);
							}
						}
					}
					if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax && oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
					{
						string oldCustomTaxName = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == oldHistory.CustomTaxRatesId)?.CustomTaxName;
						string newCustomTaxName = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == newHistory.CustomTaxRatesId)?.CustomTaxName;
						if (oldCustomTaxName != newCustomTaxName)
						{
							historyDetail = new HistoryDetailViewModel();
							historyDetail.ColumnName = "Custom Tax Name";
							historyDetail.OldValue = string.IsNullOrEmpty(oldCustomTaxName) ? "" : oldCustomTaxName;
							historyDetail.NewValue = string.IsNullOrEmpty(newCustomTaxName) ? "" : newCustomTaxName;
							historyDetailListViewModel.HistoryDetails.Add(historyDetail);
						}
					}
					if (oldHistory.TaxPercentage != newHistory.TaxPercentage)
					{
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Tax Percentage";
						historyDetail.OldValue = oldHistory.TaxPercentage.ToString();
						historyDetail.NewValue = newHistory.TaxPercentage.ToString();
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);
					}
					if (oldHistory.Description != newHistory.Description)
					{
						historyDetail = new HistoryDetailViewModel();
						historyDetail.ColumnName = "Description";
						historyDetail.OldValue = oldHistory.Description;
						historyDetail.NewValue = newHistory.Description;
						historyDetailListViewModel.HistoryDetails.Add(historyDetail);
					}


					List<JobTicketEquipmentsDetail_Audit> auditJTEquipmentDetailList = new List<JobTicketEquipmentsDetail_Audit>();
					List<JobTicketHaulDetail_Audit> auditJTHaulDetailList = new List<JobTicketHaulDetail_Audit>();
					List<JobTicketServiceDetail_Audit> auditJTServiceDetailList = new List<JobTicketServiceDetail_Audit>();
					List<JobTicketMaterialDetail_Audit> auditJTMaterialDetailList = new List<JobTicketMaterialDetail_Audit>();
					List<JobTicketFleetDetail_Audit> auditJTFleetDetailList = new List<JobTicketFleetDetail_Audit>();
					List<JobTicketEmployeeDetail_Audit> auditJTEmployeeDetailList = new List<JobTicketEmployeeDetail_Audit>();

					db.LoadStoredProc("dbo.SP_GetJobTicketHistoryDetail")
						.WithSqlParam("@historyId", historyId)
					   .ExecuteStoredProc((handler) =>
					   {
						   auditJTEquipmentDetailList = handler.ReadToList<JobTicketEquipmentsDetail_Audit>().ToList();
						   handler.NextResult();
						   auditJTHaulDetailList = handler.ReadToList<JobTicketHaulDetail_Audit>().ToList();
						   handler.NextResult();
						   auditJTServiceDetailList = handler.ReadToList<JobTicketServiceDetail_Audit>().ToList();
						   handler.NextResult();
						   auditJTMaterialDetailList = handler.ReadToList<JobTicketMaterialDetail_Audit>().ToList();
						   handler.NextResult();
						   auditJTFleetDetailList = handler.ReadToList<JobTicketFleetDetail_Audit>().ToList();
						   handler.NextResult();
						   auditJTEmployeeDetailList = handler.ReadToList<JobTicketEmployeeDetail_Audit>().ToList();
					   });

					if (auditJTEmployeeDetailList != null && auditJTEmployeeDetailList.Count > 0)
					{
						var auditJTEmployeeDetailGroupList = from element in auditJTEmployeeDetailList
															 group element by element.AuditId
																into groups
															 select groups.OrderByDescending(p => p.UpdatedDate).ToList();
						foreach (var item in auditJTEmployeeDetailGroupList)
						{
							JobTicketEmployeeDetail_Audit newJTEmployeeHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
							JobTicketEmployeeDetail_Audit oldJTEmployeeHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
							HistoryDetailViewModel historyDetailEmployees;
							if (oldJTEmployeeHistory == null && newJTEmployeeHistory != null)
							{
								Employee newUser = db.Employee.FirstOrDefault(p => p.ID == newJTEmployeeHistory.EmployeeId);
								string newIsTaxApply = newJTEmployeeHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTEmployeeHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								string newStartTime = "";
								if (newJTEmployeeHistory.Starttime != null)
								{
									DateTime newStarttime = DateTime.Today.Add(newJTEmployeeHistory.Starttime.Value);
									newStartTime = newStarttime.ToString("hh:mm tt");
								}
								string newEndTime = "";
								if (newJTEmployeeHistory.Endtime != null)
								{
									DateTime newEndtime = DateTime.Today.Add(newJTEmployeeHistory.Endtime.Value);
									newEndTime = newEndtime.ToString("hh:mm tt");
								}
								if (newJTEmployeeHistory.PerDiemRequestId != Guid.Empty)
								{
									PerDiemRequest newPerDiemRequest = db.PerDiemRequest.FirstOrDefault(p => p.Id == newJTEmployeeHistory.PerDiemRequestId);
									PerDiemSetting newPerDiemSetting = db.PerDiemSetting.FirstOrDefault(p => p.Id == newPerDiemRequest.Id);
									historyDetailEmployees = new HistoryDetailViewModel();
									historyDetailEmployees.ColumnName = "Employees <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailEmployees.OldValue = string.Empty;
									historyDetailEmployees.NewValue = "Employee: " + newUser.FirstName + " " + newUser.LastName + " | " + "Title Name: " + newPerDiemSetting.Name + " | " + "UOM:" + newUnitOfMeasure + " | " + "Start Time:" + newStartTime + " | " + "End Time:" + newEndTime + " | " + "Quantity:" + newJTEmployeeHistory.Hours + " | " + "Rate ($):" + newJTEmployeeHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + newJTEmployeeHistory.Amount + " | " + "Note:" + newJTEmployeeHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailEmployees);
								}
								else if (newJTEmployeeHistory.MileageRequestId.HasValue && newJTEmployeeHistory.MileageRequestId.Value != Guid.Empty)
								{
									MileageRequest newMileageRequest = db.MileageRequest.FirstOrDefault(p => p.Id == newJTEmployeeHistory.MileageRequestId.Value);
									MileageSetting newMileageSetting = db.MileageSetting.FirstOrDefault(p => p.Id == newMileageRequest.MileageSettingId);
									historyDetailEmployees = new HistoryDetailViewModel();
									historyDetailEmployees.ColumnName = "Employees <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailEmployees.OldValue = string.Empty;
									historyDetailEmployees.NewValue = "Employee: " + newUser.FirstName + " " + newUser.LastName + " | " + "Title Name: " + newMileageSetting.Name + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTEmployeeHistory.Hours + " | " + "Rate ($):" + newJTEmployeeHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + newJTEmployeeHistory.Amount + " | " + "Note:" + newJTEmployeeHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailEmployees);
								}
								else
								{
									string newEmployeeTitleName = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == newJTEmployeeHistory.EmployeeTitleId).EmployeeTitleName;
									historyDetailEmployees = new HistoryDetailViewModel();
									historyDetailEmployees.ColumnName = "Employees <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailEmployees.OldValue = string.Empty;
									historyDetailEmployees.NewValue = "Employee: " + newUser.FirstName + " " + newUser.LastName + " | " + "Title Name: " + newEmployeeTitleName + " | " + "UOM:" + newUnitOfMeasure + " | " + "Start Time:" + newStartTime + " | " + "End Time:" + newEndTime + " | " + "Quantity:" + newJTEmployeeHistory.Hours + " | " + "Rate ($):" + newJTEmployeeHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + newJTEmployeeHistory.Amount + " | " + "Note:" + newJTEmployeeHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailEmployees);
								}

							}
							else if (oldJTEmployeeHistory != null && newJTEmployeeHistory == null)
							{
								Employee oldUser = db.Employee.FirstOrDefault(p => p.ID == oldJTEmployeeHistory.EmployeeId);
								string oldIsTaxApply = oldJTEmployeeHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTEmployeeHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								string oldStartTime = "";
								if (oldJTEmployeeHistory.Starttime != null)
								{
									DateTime oldStarttime = DateTime.Today.Add(oldJTEmployeeHistory.Starttime.Value);
									oldStartTime = oldStarttime.ToString("hh:mm tt");
								}
								string oldEndTime = "";
								if (oldJTEmployeeHistory.Endtime != null)
								{
									DateTime oldEndtime = DateTime.Today.Add(oldJTEmployeeHistory.Endtime.Value);
									oldEndTime = oldEndtime.ToString("hh:mm tt");
								}
								if (oldJTEmployeeHistory.PerDiemRequestId != Guid.Empty)
								{
									PerDiemRequest oldPerDiemRequest = db.PerDiemRequest.FirstOrDefault(p => p.Id == oldJTEmployeeHistory.PerDiemRequestId);
									PerDiemSetting oldPerDiemSetting = db.PerDiemSetting.FirstOrDefault(p => p.Id == oldPerDiemRequest.Id);
									historyDetailEmployees = new HistoryDetailViewModel();
									historyDetailEmployees.ColumnName = "Employees <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailEmployees.NewValue = string.Empty;
									historyDetailEmployees.OldValue = "Employee: " + oldUser.FirstName + " " + oldUser.LastName + " | " + "Title Name: " + oldPerDiemSetting.Name + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Start Time:" + oldStartTime + " | " + "End Time:" + oldEndTime + " | " + "Quantity:" + oldJTEmployeeHistory.Hours + " | " + "Rate ($):" + oldJTEmployeeHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + oldJTEmployeeHistory.Amount + " | " + "Note:" + oldJTEmployeeHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailEmployees);
								}
								else if (oldJTEmployeeHistory.MileageRequestId.HasValue && oldJTEmployeeHistory.MileageRequestId.Value != Guid.Empty)
								{
									MileageRequest oldMileageRequest = db.MileageRequest.FirstOrDefault(p => p.Id == oldJTEmployeeHistory.MileageRequestId.Value);
									MileageSetting oldMileageSetting = db.MileageSetting.FirstOrDefault(p => p.Id == oldMileageRequest.MileageSettingId);
									historyDetailEmployees = new HistoryDetailViewModel();
									historyDetailEmployees.ColumnName = "Employees <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailEmployees.NewValue = string.Empty;
									historyDetailEmployees.OldValue = "Employee: " + oldUser.FirstName + " " + oldUser.LastName + " | " + "Title Name: " + oldMileageSetting.Name + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTEmployeeHistory.Hours + " | " + "Rate ($):" + oldJTEmployeeHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + oldJTEmployeeHistory.Amount + " | " + "Note:" + oldJTEmployeeHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailEmployees);
								}
								else
								{
									string oldEmployeeTitleName = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == oldJTEmployeeHistory.EmployeeTitleId).EmployeeTitleName;

									historyDetailEmployees = new HistoryDetailViewModel();
									historyDetailEmployees.ColumnName = "Employees <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailEmployees.NewValue = string.Empty;
									historyDetailEmployees.OldValue = "Employee: " + oldUser.FirstName + " " + oldUser.LastName + " | " + "Title Name: " + oldEmployeeTitleName + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Start Time:" + oldStartTime + " | " + "End Time:" + oldEndTime + " | " + "Quantity:" + oldJTEmployeeHistory.Hours + " | " + "Rate ($):" + oldJTEmployeeHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + oldJTEmployeeHistory.Amount + " | " + "Note:" + oldJTEmployeeHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailEmployees);
								}
							}
							else if (oldJTEmployeeHistory != null && newJTEmployeeHistory != null)
							{
								Employee newUser = db.Employee.FirstOrDefault(p => p.ID == newJTEmployeeHistory.EmployeeId);
								string newIsTaxApply = newJTEmployeeHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTEmployeeHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								string newStartTime = "";
								if (newJTEmployeeHistory.Starttime != null)
								{
									DateTime newStarttime = DateTime.Today.Add(newJTEmployeeHistory.Starttime.Value);
									newStartTime = newStarttime.ToString("hh:mm tt");
								}
								string newEndTime = "";
								if (newJTEmployeeHistory.Endtime != null)
								{
									DateTime newEndtime = DateTime.Today.Add(newJTEmployeeHistory.Endtime.Value);
									newEndTime = newEndtime.ToString("hh:mm tt");
								}

								Employee oldUser = db.Employee.FirstOrDefault(p => p.ID == oldJTEmployeeHistory.EmployeeId);
								string oldIsTaxApply = oldJTEmployeeHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTEmployeeHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();


								string oldStartTime = "";
								if (oldJTEmployeeHistory.Starttime != null)
								{
									DateTime oldStarttime = DateTime.Today.Add(oldJTEmployeeHistory.Starttime.Value);
									oldStartTime = oldStarttime.ToString("hh:mm tt");
								}
								string oldEndTime = "";
								if (oldJTEmployeeHistory.Endtime != null)
								{
									DateTime oldEndtime = DateTime.Today.Add(oldJTEmployeeHistory.Endtime.Value);
									oldEndTime = oldEndtime.ToString("hh:mm tt");
								}

								if (oldJTEmployeeHistory.PerDiemRequestId != Guid.Empty && newJTEmployeeHistory.PerDiemRequestId != Guid.Empty)
								{
									PerDiemRequest oldPerDiemRequest = db.PerDiemRequest.FirstOrDefault(p => p.Id == oldJTEmployeeHistory.PerDiemRequestId);
									PerDiemSetting oldPerDiemSetting = db.PerDiemSetting.FirstOrDefault(p => p.Id == oldPerDiemRequest.Id);
									PerDiemRequest newPerDiemRequest = db.PerDiemRequest.FirstOrDefault(p => p.Id == newJTEmployeeHistory.PerDiemRequestId);
									PerDiemSetting newPerDiemSetting = db.PerDiemSetting.FirstOrDefault(p => p.Id == newPerDiemRequest.Id);
									if (oldPerDiemRequest != newPerDiemRequest || oldUnitOfMeasure != newUnitOfMeasure || newJTEmployeeHistory.Hours != oldJTEmployeeHistory.Hours || newJTEmployeeHistory.Rate != oldJTEmployeeHistory.Rate || newIsTaxApply + " " + newJTEmployeeHistory.TaxAmount != oldIsTaxApply + " " + oldJTEmployeeHistory.TaxAmount || oldJTEmployeeHistory.Amount != newJTEmployeeHistory.Amount || oldJTEmployeeHistory.Note != newJTEmployeeHistory.Note)
									{
										historyDetailEmployees = new HistoryDetailViewModel();
										historyDetailEmployees.ColumnName = "Employees <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailEmployees.NewValue = "Employee: " + newUser.FirstName + " " + newUser.LastName + " | " + "Title Name: " + newPerDiemSetting.Name + " | " + "UOM:" + newUnitOfMeasure + " | " + "Start Time:" + newStartTime + " | " + "End Time:" + newEndTime + " | " + "Quantity:" + newJTEmployeeHistory.Hours + " | " + "Rate ($):" + newJTEmployeeHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + newJTEmployeeHistory.Amount + " | " + "Note:" + newJTEmployeeHistory.Note;
										historyDetailEmployees.OldValue = "Employee: " + oldUser.FirstName + " " + oldUser.LastName + " | " + "Title Name: " + oldPerDiemSetting.Name + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Start Time:" + oldStartTime + " | " + "End Time:" + oldEndTime + " | " + "Quantity:" + oldJTEmployeeHistory.Hours + " | " + "Rate ($):" + oldJTEmployeeHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + oldJTEmployeeHistory.Amount + " | " + "Note:" + oldJTEmployeeHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailEmployees);
									}
								}
								else if (oldJTEmployeeHistory.MileageRequestId.HasValue && oldJTEmployeeHistory.MileageRequestId.Value != Guid.Empty && newJTEmployeeHistory.MileageRequestId.HasValue && newJTEmployeeHistory.MileageRequestId.Value != Guid.Empty)
								{
									MileageRequest oldMileageRequest = db.MileageRequest.FirstOrDefault(p => p.Id == oldJTEmployeeHistory.MileageRequestId.Value);
									MileageSetting oldMileageSetting = db.MileageSetting.FirstOrDefault(p => p.Id == oldMileageRequest.MileageSettingId);
									MileageRequest newMileageRequest = db.MileageRequest.FirstOrDefault(p => p.Id == newJTEmployeeHistory.MileageRequestId.Value);
									MileageSetting newMileageSetting = db.MileageSetting.FirstOrDefault(p => p.Id == newMileageRequest.MileageSettingId);
									if (oldMileageRequest != newMileageRequest || oldUnitOfMeasure != newUnitOfMeasure || newJTEmployeeHistory.Hours != oldJTEmployeeHistory.Hours || newJTEmployeeHistory.Rate != oldJTEmployeeHistory.Rate || newIsTaxApply + " " + newJTEmployeeHistory.TaxAmount != oldIsTaxApply + " " + oldJTEmployeeHistory.TaxAmount || oldJTEmployeeHistory.Amount != newJTEmployeeHistory.Amount || oldJTEmployeeHistory.Note != newJTEmployeeHistory.Note)
									{
										historyDetailEmployees = new HistoryDetailViewModel();
										historyDetailEmployees.ColumnName = "Employees <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailEmployees.NewValue = "Employee: " + newUser.FirstName + " " + newUser.LastName + " | " + "Title Name: " + newMileageSetting.Name + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTEmployeeHistory.Hours + " | " + "Rate ($):" + newJTEmployeeHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + newJTEmployeeHistory.Amount + " | " + "Note:" + newJTEmployeeHistory.Note;
										historyDetailEmployees.OldValue = "Employee: " + oldUser.FirstName + " " + oldUser.LastName + " | " + "Title Name: " + oldMileageSetting.Name + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTEmployeeHistory.Hours + " | " + "Rate ($):" + oldJTEmployeeHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + oldJTEmployeeHistory.Amount + " | " + "Note:" + oldJTEmployeeHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailEmployees);
									}
								}
								else
								{
									string newEmployeeTitleName = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == newJTEmployeeHistory.EmployeeTitleId).EmployeeTitleName;
									string oldEmployeeTitleName = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == oldJTEmployeeHistory.EmployeeTitleId).EmployeeTitleName;

									if (oldEmployeeTitleName != newEmployeeTitleName || oldUnitOfMeasure != newUnitOfMeasure || newJTEmployeeHistory.Hours != oldJTEmployeeHistory.Hours || newJTEmployeeHistory.Rate != oldJTEmployeeHistory.Rate || oldIsTaxApply != newIsTaxApply || oldJTEmployeeHistory.TaxAmount != newJTEmployeeHistory.TaxAmount || oldJTEmployeeHistory.Amount != newJTEmployeeHistory.Amount || oldJTEmployeeHistory.Note != newJTEmployeeHistory.Note)
									{
										historyDetailEmployees = new HistoryDetailViewModel();
										historyDetailEmployees.ColumnName = "Employees <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailEmployees.NewValue = "Employee: " + newUser.FirstName + " " + newUser.LastName + " | " + "Title Name: " + newEmployeeTitleName + " | " + "UOM:" + newUnitOfMeasure + " | " + "Start Time:" + newStartTime + " | " + "End Time:" + newEndTime + " | " + "Quantity:" + newJTEmployeeHistory.Hours + " | " + "Rate ($):" + newJTEmployeeHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + newJTEmployeeHistory.Amount + " | " + "Note:" + newJTEmployeeHistory.Note;
										historyDetailEmployees.OldValue = "Employee: " + oldUser.FirstName + " " + oldUser.LastName + " | " + "Title Name: " + oldEmployeeTitleName + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Start Time:" + oldStartTime + " | " + "End Time:" + oldEndTime + " | " + "Quantity:" + oldJTEmployeeHistory.Hours + " | " + "Rate ($):" + oldJTEmployeeHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTEmployeeHistory.TaxAmount + " | " + "Total ($):" + oldJTEmployeeHistory.Amount + " | " + "Note:" + oldJTEmployeeHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailEmployees);
									}
								}

							}

						}
					}

					if (auditJTFleetDetailList != null && auditJTFleetDetailList.Count > 0)
					{
						var auditJTFleetDetailGroupList = from element in auditJTFleetDetailList
														  group element by element.AuditId
																into groups
														  select groups.OrderByDescending(p => p.UpdatedDate).ToList();
						foreach (var item in auditJTFleetDetailGroupList)
						{
							JobTicketFleetDetail_Audit newJTFleetHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
							JobTicketFleetDetail_Audit oldJTFleetHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
							HistoryDetailViewModel historyDetailFleets;
							if (oldJTFleetHistory == null && newJTFleetHistory != null)
							{
								string newIsMarkUp = newJTFleetHistory.IsMarkUp == true ? "Yes" : "No";
								string newIsTaxApply = newJTFleetHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTFleetHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								if (newJTFleetHistory.AssignAssetId != Guid.Empty)
								{
									AssignAsset newAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == newJTFleetHistory.AssignAssetId);
									ItemCode newAssetItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newAssignAsset.ItemCodeId);
									historyDetailFleets = new HistoryDetailViewModel();
									historyDetailFleets.ColumnName = "Fleet <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailFleets.OldValue = string.Empty;
									historyDetailFleets.NewValue = "Asset: " + newAssignAsset.AssignAssetNo + " - " + newAssetItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTFleetHistory.Hours + " | " + "Rate ($):" + newJTFleetHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTFleetHistory.TaxAmount + " | " + "Total ($):" + newJTFleetHistory.Amount + " | " + "Note:" + newJTFleetHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailFleets);
								}
								//if (newJTEquipmentHistory.EquipmentId != Guid.Empty)
								else
								{
									string newPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == newJTFleetHistory.PurchaseOrderId)?.PurchaseOrderNo;
									ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newJTFleetHistory.FleetId);
									historyDetailFleets = new HistoryDetailViewModel();
									historyDetailFleets.ColumnName = "Fleet <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailFleets.OldValue = string.Empty;
									historyDetailFleets.NewValue = "Fleet: " + "PO" + newPONumber + " - " + newItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTFleetHistory.Hours + " | " + "Rate ($):" + newJTFleetHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTFleetHistory.TaxAmount + " | " + "Total ($):" + newJTFleetHistory.Amount + " | " + "Note:" + newJTFleetHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailFleets);
								}

							}
							else if (oldJTFleetHistory != null && newJTFleetHistory == null)
							{
								string oldIsMarkUp = oldJTFleetHistory.IsMarkUp == true ? "Yes" : "No";
								string oldIsTaxApply = oldJTFleetHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTFleetHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								if (oldJTFleetHistory.AssignAssetId != Guid.Empty)
								{
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTFleetHistory.PurchaseOrderId)?.PurchaseOrderNo;
									AssignAsset oldAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == oldJTFleetHistory.AssignAssetId);
									ItemCode oldAssetItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldAssignAsset.ItemCodeId);
									historyDetailFleets = new HistoryDetailViewModel();
									historyDetailFleets.ColumnName = "Fleet <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailFleets.NewValue = string.Empty;
									historyDetailFleets.OldValue = "Asset: " + oldAssignAsset.AssignAssetNo + " - " + oldAssetItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTFleetHistory.Hours + " | " + "Rate ($):" + oldJTFleetHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTFleetHistory.TaxAmount + " | " + "Total ($):" + oldJTFleetHistory.Amount + " | " + "Note:" + oldJTFleetHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailFleets);
								}
								//if (oldJTEquipmentHistory.EquipmentId != Guid.Empty)
								else
								{
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTFleetHistory.PurchaseOrderId)?.PurchaseOrderNo;
									ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldJTFleetHistory.FleetId);

									historyDetailFleets = new HistoryDetailViewModel();
									historyDetailFleets.ColumnName = "Fleet <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailFleets.NewValue = string.Empty;
									historyDetailFleets.OldValue = "Fleet: " + "PO" + oldPONumber + " - " + oldItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTFleetHistory.Hours + " | " + "Rate ($):" + oldJTFleetHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTFleetHistory.TaxAmount + " | " + "Total ($):" + oldJTFleetHistory.Amount + " | " + "Note:" + oldJTFleetHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailFleets);
								}
							}
							else if (oldJTFleetHistory != null && newJTFleetHistory != null)
							{
								string newIsMarkUp = newJTFleetHistory.IsMarkUp == true ? "Yes" : "No";
								string newIsTaxApply = newJTFleetHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTFleetHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								string oldIsMarkUp = oldJTFleetHistory.IsMarkUp == true ? "Yes" : "No";
								string oldIsTaxApply = oldJTFleetHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTFleetHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();

								if (oldJTFleetHistory.AssignAssetId != Guid.Empty && newJTFleetHistory.AssignAssetId != Guid.Empty)
								{
									AssignAsset newAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == newJTFleetHistory.AssignAssetId);
									ItemCode newAssetItem = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newAssignAsset.ItemCodeId);
									AssignAsset oldAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == oldJTFleetHistory.AssignAssetId);
									ItemCode oldAssetItem = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldAssignAsset.ItemCodeId);
									if (newAssignAsset != oldAssignAsset || oldIsMarkUp != newIsMarkUp || oldUnitOfMeasure != newUnitOfMeasure || newJTFleetHistory.Hours != oldJTFleetHistory.Hours || newJTFleetHistory.Rate != oldJTFleetHistory.Rate || newIsTaxApply + " " + newJTFleetHistory.TaxAmount != oldIsTaxApply + " " + oldJTFleetHistory.TaxAmount || oldJTFleetHistory.Amount != newJTFleetHistory.Amount || oldJTFleetHistory.Note != newJTFleetHistory.Note)
									{
										historyDetailFleets = new HistoryDetailViewModel();
										historyDetailFleets.ColumnName = "Fleet <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailFleets.OldValue = "Asset: " + oldAssignAsset.AssignAssetNo + " - " + oldAssetItem.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTFleetHistory.Hours + " | " + "Rate ($):" + oldJTFleetHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTFleetHistory.TaxAmount + " | " + "Total ($):" + oldJTFleetHistory.Amount + " | " + "Note:" + oldJTFleetHistory.Note;
										historyDetailFleets.NewValue = "Asset: " + newAssignAsset.AssignAssetNo + " - " + newAssetItem.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTFleetHistory.Hours + " | " + "Rate ($):" + newJTFleetHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTFleetHistory.TaxAmount + " | " + "Total ($):" + newJTFleetHistory.Amount + " | " + "Note:" + newJTFleetHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailFleets);
									}
								}
								//if (oldJTEquipmentHistory.EquipmentId!=Guid.Empty && newJTEquipmentHistory.EquipmentId != Guid.Empty )
								else
								{
									string newPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == newJTFleetHistory.PurchaseOrderId)?.PurchaseOrderNo;
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTFleetHistory.PurchaseOrderId)?.PurchaseOrderNo;

									ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newJTFleetHistory.FleetId);
									ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldJTFleetHistory.FleetId);
									if (oldPONumber != newPONumber || oldItemCode != newItemCode || oldIsMarkUp != newIsMarkUp || oldUnitOfMeasure != newUnitOfMeasure || newJTFleetHistory.Hours != oldJTFleetHistory.Hours || newJTFleetHistory.Rate != oldJTFleetHistory.Rate || oldIsTaxApply != newIsTaxApply || oldJTFleetHistory.TaxAmount != newJTFleetHistory.TaxAmount || oldJTFleetHistory.Amount != newJTFleetHistory.Amount || oldJTFleetHistory.Note != newJTFleetHistory.Note)
									{
										historyDetailFleets = new HistoryDetailViewModel();
										historyDetailFleets.ColumnName = "Fleet <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailFleets.OldValue = "Fleet: " + "PO" + oldPONumber + " - " + oldItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTFleetHistory.Hours + " | " + "Rate ($):" + oldJTFleetHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTFleetHistory.TaxAmount + " | " + "Total ($):" + oldJTFleetHistory.Amount + " | " + "Note:" + oldJTFleetHistory.Note;
										historyDetailFleets.NewValue = "Fleet: " + "PO" + newPONumber + " - " + newItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTFleetHistory.Hours + " | " + "Rate ($):" + newJTFleetHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTFleetHistory.TaxAmount + " | " + "Total ($):" + newJTFleetHistory.Amount + " | " + "Note:" + newJTFleetHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailFleets);
									}
								}

							}

						}
					}

					if (auditJTEquipmentDetailList != null && auditJTEquipmentDetailList.Count > 0)
					{
						var auditJTEquipmetDetailGroupList = from element in auditJTEquipmentDetailList
															 group element by element.AuditId
																into groups
															 select groups.OrderByDescending(p => p.UpdatedDate).ToList();
						foreach (var item in auditJTEquipmetDetailGroupList)
						{
							JobTicketEquipmentsDetail_Audit newJTEquipmentHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
							JobTicketEquipmentsDetail_Audit oldJTEquipmentHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
							HistoryDetailViewModel historyDetailEquipments;
							if (oldJTEquipmentHistory == null && newJTEquipmentHistory != null)
							{
								string newIsMarkUp = newJTEquipmentHistory.IsMarkUp == true ? "Yes" : "No";
								string newIsTaxApply = newJTEquipmentHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTEquipmentHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								if (newJTEquipmentHistory.AssignAssetId != Guid.Empty)
								{
									AssignAsset newAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == newJTEquipmentHistory.AssignAssetId);
									ItemCode newAssetItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newAssignAsset.ItemCodeId);
									historyDetailEquipments = new HistoryDetailViewModel();
									historyDetailEquipments.ColumnName = "Equipments <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailEquipments.OldValue = string.Empty;
									historyDetailEquipments.NewValue = "Asset: " + newAssignAsset.AssignAssetNo + " - " + newAssetItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTEquipmentHistory.Quantity + " | " + "Rate ($):" + newJTEquipmentHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTEquipmentHistory.TaxAmount + " | " + "Total ($):" + newJTEquipmentHistory.Amount + " | " + "Note:" + newJTEquipmentHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailEquipments);
								}
								//if (newJTEquipmentHistory.EquipmentId != Guid.Empty)
								else
								{
									string newPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == newJTEquipmentHistory.PurchaseOrderId)?.PurchaseOrderNo;
									ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newJTEquipmentHistory.EquipmentId);
									historyDetailEquipments = new HistoryDetailViewModel();
									historyDetailEquipments.ColumnName = "Equipments <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailEquipments.OldValue = string.Empty;
									historyDetailEquipments.NewValue = "Equipment: " + "PO" + newPONumber + " - " + newItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTEquipmentHistory.Quantity + " | " + "Rate ($):" + newJTEquipmentHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTEquipmentHistory.TaxAmount + " | " + "Total ($):" + newJTEquipmentHistory.Amount + " | " + "Note:" + newJTEquipmentHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailEquipments);
								}

							}
							else if (oldJTEquipmentHistory != null && newJTEquipmentHistory == null)
							{
								string oldIsMarkUp = oldJTEquipmentHistory.IsMarkUp == true ? "Yes" : "No";
								string oldIsTaxApply = oldJTEquipmentHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTEquipmentHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								if (oldJTEquipmentHistory.AssignAssetId != Guid.Empty)
								{
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTEquipmentHistory.PurchaseOrderId)?.PurchaseOrderNo;
									AssignAsset oldAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == oldJTEquipmentHistory.AssignAssetId);
									ItemCode oldAssetItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldAssignAsset.ItemCodeId);
									historyDetailEquipments = new HistoryDetailViewModel();
									historyDetailEquipments.ColumnName = "Equipments <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailEquipments.NewValue = string.Empty;
									historyDetailEquipments.OldValue = "Asset: " + oldAssignAsset.AssignAssetNo + " - " + oldAssetItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTEquipmentHistory.Quantity + " | " + "Rate ($):" + oldJTEquipmentHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTEquipmentHistory.TaxAmount + " | " + "Total ($):" + oldJTEquipmentHistory.Amount + " | " + "Note:" + oldJTEquipmentHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailEquipments);
								}
								//if (oldJTEquipmentHistory.EquipmentId != Guid.Empty)
								else
								{
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTEquipmentHistory.PurchaseOrderId)?.PurchaseOrderNo;
									ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldJTEquipmentHistory.EquipmentId);

									historyDetailEquipments = new HistoryDetailViewModel();
									historyDetailEquipments.ColumnName = "Equipments <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailEquipments.NewValue = string.Empty;
									historyDetailEquipments.OldValue = "Equipment: " + "PO" + oldPONumber + " - " + oldItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTEquipmentHistory.Quantity + " | " + "Rate ($):" + oldJTEquipmentHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTEquipmentHistory.TaxAmount + " | " + "Total ($):" + oldJTEquipmentHistory.Amount + " | " + "Note:" + oldJTEquipmentHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailEquipments);
								}
							}
							else if (oldJTEquipmentHistory != null && newJTEquipmentHistory != null)
							{
								string newIsMarkUp = newJTEquipmentHistory.IsMarkUp == true ? "Yes" : "No";
								string newIsTaxApply = newJTEquipmentHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTEquipmentHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								string oldIsMarkUp = oldJTEquipmentHistory.IsMarkUp == true ? "Yes" : "No";
								string oldIsTaxApply = oldJTEquipmentHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTEquipmentHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();

								if (oldJTEquipmentHistory.AssignAssetId != Guid.Empty && newJTEquipmentHistory.AssignAssetId != Guid.Empty)
								{
									AssignAsset newAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == newJTEquipmentHistory.AssignAssetId);
									ItemCode newAssetItem = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newAssignAsset.ItemCodeId);
									AssignAsset oldAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == oldJTEquipmentHistory.AssignAssetId);
									ItemCode oldAssetItem = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldAssignAsset.ItemCodeId);
									if (newAssignAsset != oldAssignAsset || oldIsMarkUp != newIsMarkUp || oldUnitOfMeasure != newUnitOfMeasure || newJTEquipmentHistory.Quantity != oldJTEquipmentHistory.Quantity || newJTEquipmentHistory.Rate != oldJTEquipmentHistory.Rate || newIsTaxApply + " " + newJTEquipmentHistory.TaxAmount != oldIsTaxApply + " " + oldJTEquipmentHistory.TaxAmount || oldJTEquipmentHistory.Amount != newJTEquipmentHistory.Amount || oldJTEquipmentHistory.Note != newJTEquipmentHistory.Note)
									{
										historyDetailEquipments = new HistoryDetailViewModel();
										historyDetailEquipments.ColumnName = "Equipments <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailEquipments.OldValue = "Asset: " + oldAssignAsset.AssignAssetNo + " - " + oldAssetItem.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTEquipmentHistory.Quantity + " | " + "Rate ($):" + oldJTEquipmentHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTEquipmentHistory.TaxAmount + " | " + "Total ($):" + oldJTEquipmentHistory.Amount + " | " + "Note:" + oldJTEquipmentHistory.Note;
										historyDetailEquipments.NewValue = "Asset: " + newAssignAsset.AssignAssetNo + " - " + newAssetItem.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTEquipmentHistory.Quantity + " | " + "Rate ($):" + newJTEquipmentHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTEquipmentHistory.TaxAmount + " | " + "Total ($):" + newJTEquipmentHistory.Amount + " | " + "Note:" + newJTEquipmentHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailEquipments);
									}
								}
								//if (oldJTEquipmentHistory.EquipmentId!=Guid.Empty && newJTEquipmentHistory.EquipmentId != Guid.Empty )
								else
								{
									string newPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == newJTEquipmentHistory.PurchaseOrderId)?.PurchaseOrderNo;
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTEquipmentHistory.PurchaseOrderId)?.PurchaseOrderNo;

									ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newJTEquipmentHistory.EquipmentId);
									ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldJTEquipmentHistory.EquipmentId);
									if (oldPONumber != newPONumber || oldItemCode != newItemCode || oldIsMarkUp != newIsMarkUp || oldUnitOfMeasure != newUnitOfMeasure || newJTEquipmentHistory.Quantity != oldJTEquipmentHistory.Quantity || newJTEquipmentHistory.Rate != oldJTEquipmentHistory.Rate || oldIsTaxApply != newIsTaxApply || oldJTEquipmentHistory.TaxAmount != newJTEquipmentHistory.TaxAmount || oldJTEquipmentHistory.Amount != newJTEquipmentHistory.Amount || oldJTEquipmentHistory.Note != newJTEquipmentHistory.Note)
									{
										historyDetailEquipments = new HistoryDetailViewModel();
										historyDetailEquipments.ColumnName = "Equipments <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailEquipments.OldValue = "Equipment: " + "PO" + oldPONumber + " - " + oldItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTEquipmentHistory.Quantity + " | " + "Rate ($):" + oldJTEquipmentHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTEquipmentHistory.TaxAmount + " | " + "Total ($):" + oldJTEquipmentHistory.Amount + " | " + "Note:" + oldJTEquipmentHistory.Note;
										historyDetailEquipments.NewValue = "Equipment: " + "PO" + newPONumber + " - " + newItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTEquipmentHistory.Quantity + " | " + "Rate ($):" + newJTEquipmentHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTEquipmentHistory.TaxAmount + " | " + "Total ($):" + newJTEquipmentHistory.Amount + " | " + "Note:" + newJTEquipmentHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailEquipments);
									}
								}

							}

						}
					}

					if (auditJTHaulDetailList != null && auditJTHaulDetailList.Count > 0)
					{
						var auditJTHaulGroupList = from element in auditJTHaulDetailList
												   group element by element.AuditId
																into groups
												   select groups.OrderByDescending(p => p.UpdatedDate).ToList();
						foreach (var item in auditJTHaulGroupList)
						{
							JobTicketHaulDetail_Audit newJTHaulHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
							JobTicketHaulDetail_Audit oldJTHaulHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
							HistoryDetailViewModel historyDetailHauls;
							if (oldJTHaulHistory == null && newJTHaulHistory != null)
							{
								string newIsMarkUp = newJTHaulHistory.IsMarkUp == true ? "Yes" : "No";
								string newIsTaxApply = newJTHaulHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTHaulHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								if (newJTHaulHistory.AssignAssetId != Guid.Empty)
								{
									AssignAsset newAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == newJTHaulHistory.AssignAssetId);
									ItemCode newAssetItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newAssignAsset.ItemCodeId);
									historyDetailHauls = new HistoryDetailViewModel();
									historyDetailHauls.ColumnName = "Haul <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailHauls.OldValue = string.Empty;
									historyDetailHauls.NewValue = "Asset: " + newAssignAsset.AssignAssetNo + " - " + newAssetItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTHaulHistory.Quantity + " | " + "Rate ($):" + newJTHaulHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTHaulHistory.TaxAmount + " | " + "Total ($):" + newJTHaulHistory.Amount + " | " + "Note:" + newJTHaulHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailHauls);
								}
								//if (newJTEquipmentHistory.EquipmentId != Guid.Empty)
								else
								{
									string newPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == newJTHaulHistory.PurchaseOrderId)?.PurchaseOrderNo;
									ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newJTHaulHistory.HaulId);
									historyDetailHauls = new HistoryDetailViewModel();
									historyDetailHauls.ColumnName = "Haul <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailHauls.OldValue = string.Empty;
									historyDetailHauls.NewValue = "Haul: " + "PO" + newPONumber + " - " + newItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTHaulHistory.Quantity + " | " + "Rate ($):" + newJTHaulHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTHaulHistory.TaxAmount + " | " + "Total ($):" + newJTHaulHistory.Amount + " | " + "Note:" + newJTHaulHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailHauls);
								}
							}
							else if (oldJTHaulHistory != null && newJTHaulHistory == null)
							{
								string oldIsMarkUp = oldJTHaulHistory.IsMarkUp == true ? "Yes" : "No";
								string oldIsTaxApply = oldJTHaulHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTHaulHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								if (oldJTHaulHistory.AssignAssetId != Guid.Empty)
								{
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTHaulHistory.PurchaseOrderId)?.PurchaseOrderNo;
									AssignAsset oldAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == oldJTHaulHistory.AssignAssetId);
									ItemCode oldAssetItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldAssignAsset.ItemCodeId);
									historyDetailHauls = new HistoryDetailViewModel();
									historyDetailHauls.ColumnName = "Haul <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailHauls.NewValue = string.Empty;
									historyDetailHauls.OldValue = "Asset: " + oldAssignAsset.AssignAssetNo + " - " + oldAssetItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTHaulHistory.Quantity + " | " + "Rate ($):" + oldJTHaulHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTHaulHistory.TaxAmount + " | " + "Total ($):" + oldJTHaulHistory.Amount + " | " + "Note:" + oldJTHaulHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailHauls);
								}
								//if (oldJTEquipmentHistory.EquipmentId != Guid.Empty)
								else
								{
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTHaulHistory.PurchaseOrderId)?.PurchaseOrderNo;
									ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldJTHaulHistory.HaulId);

									historyDetailHauls = new HistoryDetailViewModel();
									historyDetailHauls.ColumnName = "Haul <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailHauls.NewValue = string.Empty;
									historyDetailHauls.OldValue = "Haul: " + "PO" + oldPONumber + " - " + oldItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTHaulHistory.Quantity + " | " + "Rate ($):" + oldJTHaulHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTHaulHistory.TaxAmount + " | " + "Total ($):" + oldJTHaulHistory.Amount + " | " + "Note:" + oldJTHaulHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailHauls);
								}
							}
							else if (oldJTHaulHistory != null && newJTHaulHistory != null)
							{
								string newIsMarkUp = newJTHaulHistory.IsMarkUp == true ? "Yes" : "No";
								string newIsTaxApply = newJTHaulHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTHaulHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								string oldIsMarkUp = oldJTHaulHistory.IsMarkUp == true ? "Yes" : "No";
								string oldIsTaxApply = oldJTHaulHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTHaulHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();

								if (oldJTHaulHistory.AssignAssetId != Guid.Empty && newJTHaulHistory.AssignAssetId != Guid.Empty)
								{
									AssignAsset newAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == newJTHaulHistory.AssignAssetId);
									ItemCode newAssetItem = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newAssignAsset.ItemCodeId);
									AssignAsset oldAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == oldJTHaulHistory.AssignAssetId);
									ItemCode oldAssetItem = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldAssignAsset.ItemCodeId);
									if (newAssignAsset != oldAssignAsset || oldIsMarkUp != newIsMarkUp || oldUnitOfMeasure != newUnitOfMeasure || newJTHaulHistory.Quantity != oldJTHaulHistory.Quantity || newJTHaulHistory.Rate != oldJTHaulHistory.Rate || newIsTaxApply + " " + newJTHaulHistory.TaxAmount != oldIsTaxApply + " " + oldJTHaulHistory.TaxAmount || oldJTHaulHistory.Amount != newJTHaulHistory.Amount || oldJTHaulHistory.Note != newJTHaulHistory.Note)
									{
										historyDetailHauls = new HistoryDetailViewModel();
										historyDetailHauls.ColumnName = "Haul <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailHauls.OldValue = "Asset: " + oldAssignAsset.AssignAssetNo + " - " + oldAssetItem.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTHaulHistory.Quantity + " | " + "Rate ($):" + oldJTHaulHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTHaulHistory.TaxAmount + " | " + "Total ($):" + oldJTHaulHistory.Amount + " | " + "Note:" + oldJTHaulHistory.Note;
										historyDetailHauls.NewValue = "Asset: " + newAssignAsset.AssignAssetNo + " - " + newAssetItem.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTHaulHistory.Quantity + " | " + "Rate ($):" + newJTHaulHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTHaulHistory.TaxAmount + " | " + "Total ($):" + newJTHaulHistory.Amount + " | " + "Note:" + newJTHaulHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailHauls);
									}
								}
								//if (oldJTEquipmentHistory.EquipmentId!=Guid.Empty && newJTEquipmentHistory.EquipmentId != Guid.Empty )
								else
								{
									string newPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == newJTHaulHistory.PurchaseOrderId)?.PurchaseOrderNo;
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTHaulHistory.PurchaseOrderId)?.PurchaseOrderNo;

									ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newJTHaulHistory.HaulId);
									ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldJTHaulHistory.HaulId);
									if (oldPONumber != newPONumber || oldItemCode != newItemCode || oldIsMarkUp != newIsMarkUp || oldUnitOfMeasure != newUnitOfMeasure || newJTHaulHistory.Quantity != oldJTHaulHistory.Quantity || newJTHaulHistory.Rate != oldJTHaulHistory.Rate || oldIsTaxApply != newIsTaxApply || oldJTHaulHistory.TaxAmount != newJTHaulHistory.TaxAmount || oldJTHaulHistory.Amount != newJTHaulHistory.Amount || oldJTHaulHistory.Note != newJTHaulHistory.Note)
									{
										historyDetailHauls = new HistoryDetailViewModel();
										historyDetailHauls.ColumnName = "Haul <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailHauls.OldValue = "Haul: " + "PO" + oldPONumber + " - " + oldItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTHaulHistory.Quantity + " | " + "Rate ($):" + oldJTHaulHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTHaulHistory.TaxAmount + " | " + "Total ($):" + oldJTHaulHistory.Amount + " | " + "Note:" + oldJTHaulHistory.Note;
										historyDetailHauls.NewValue = "Haul: " + "PO" + newPONumber + " - " + newItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTHaulHistory.Quantity + " | " + "Rate ($):" + newJTHaulHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTHaulHistory.TaxAmount + " | " + "Total ($):" + newJTHaulHistory.Amount + " | " + "Note:" + newJTHaulHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailHauls);
									}
								}

							}

						}
					}

					if (auditJTServiceDetailList != null && auditJTServiceDetailList.Count > 0)
					{
						var auditJTServiceGroupList = from element in auditJTServiceDetailList
													  group element by element.AuditId
																into groups
													  select groups.OrderByDescending(p => p.UpdatedDate).ToList();
						foreach (var item in auditJTServiceGroupList)
						{
							JobTicketServiceDetail_Audit newJTServiceHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
							JobTicketServiceDetail_Audit oldJTServiceHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
							HistoryDetailViewModel historyDetailService;
							if (oldJTServiceHistory == null && newJTServiceHistory != null)
							{
								string newIsMarkUp = newJTServiceHistory.IsMarkUp == true ? "Yes" : "No";
								string newIsTaxApply = newJTServiceHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTServiceHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								if (newJTServiceHistory.AssignAssetId != Guid.Empty)
								{
									AssignAsset newAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == newJTServiceHistory.AssignAssetId);
									ItemCode newAssetItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newAssignAsset.ItemCodeId);
									historyDetailService = new HistoryDetailViewModel();
									historyDetailService.ColumnName = "Service <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailService.OldValue = string.Empty;
									historyDetailService.NewValue = "Asset: " + newAssignAsset.AssignAssetNo + " - " + newAssetItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTServiceHistory.Quantity + " | " + "Rate ($):" + newJTServiceHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTServiceHistory.TaxAmount + " | " + "Total ($):" + newJTServiceHistory.Amount + " | " + "Note:" + newJTServiceHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailService);
								}
								//if (newJTEquipmentHistory.EquipmentId != Guid.Empty)
								else
								{
									string newPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == newJTServiceHistory.PurchaseOrderId)?.PurchaseOrderNo;
									ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newJTServiceHistory.ServiceId);
									historyDetailService = new HistoryDetailViewModel();
									historyDetailService.ColumnName = "Service <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailService.OldValue = string.Empty;
									historyDetailService.NewValue = "Service: " + "PO" + newPONumber + " - " + newItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTServiceHistory.Quantity + " | " + "Rate ($):" + newJTServiceHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTServiceHistory.TaxAmount + " | " + "Total ($):" + newJTServiceHistory.Amount + " | " + "Note:" + newJTServiceHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailService);
								}
							}
							else if (oldJTServiceHistory != null && newJTServiceHistory == null)
							{
								string oldIsMarkUp = oldJTServiceHistory.IsMarkUp == true ? "Yes" : "No";
								string oldIsTaxApply = oldJTServiceHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTServiceHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								if (oldJTServiceHistory.AssignAssetId != Guid.Empty)
								{
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTServiceHistory.PurchaseOrderId)?.PurchaseOrderNo;
									AssignAsset oldAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == oldJTServiceHistory.AssignAssetId);
									ItemCode oldAssetItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldAssignAsset.ItemCodeId);
									historyDetailService = new HistoryDetailViewModel();
									historyDetailService.ColumnName = "Service <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailService.NewValue = string.Empty;
									historyDetailService.OldValue = "Service: " + oldAssignAsset.AssignAssetNo + " - " + oldAssetItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTServiceHistory.Quantity + " | " + "Rate ($):" + oldJTServiceHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTServiceHistory.TaxAmount + " | " + "Total ($):" + oldJTServiceHistory.Amount + " | " + "Note:" + oldJTServiceHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailService);
								}
								//if (oldJTEquipmentHistory.EquipmentId != Guid.Empty)
								else
								{
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTServiceHistory.PurchaseOrderId)?.PurchaseOrderNo;
									ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldJTServiceHistory.ServiceId);

									historyDetailService = new HistoryDetailViewModel();
									historyDetailService.ColumnName = "Service <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailService.NewValue = string.Empty;
									historyDetailService.OldValue = "Service: " + "PO" + oldPONumber + " - " + oldItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTServiceHistory.Quantity + " | " + "Rate ($):" + oldJTServiceHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTServiceHistory.TaxAmount + " | " + "Total ($):" + oldJTServiceHistory.Amount + " | " + "Note:" + oldJTServiceHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailService);
								}
							}
							else if (oldJTServiceHistory != null && newJTServiceHistory != null)
							{
								string newIsMarkUp = newJTServiceHistory.IsMarkUp == true ? "Yes" : "No";
								string newIsTaxApply = newJTServiceHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTServiceHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								string oldIsMarkUp = oldJTServiceHistory.IsMarkUp == true ? "Yes" : "No";
								string oldIsTaxApply = oldJTServiceHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTServiceHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();

								if (oldJTServiceHistory.AssignAssetId != Guid.Empty && newJTServiceHistory.AssignAssetId != Guid.Empty)
								{
									AssignAsset newAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == newJTServiceHistory.AssignAssetId);
									ItemCode newAssetItem = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newAssignAsset.ItemCodeId);
									AssignAsset oldAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == oldJTServiceHistory.AssignAssetId);
									ItemCode oldAssetItem = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldAssignAsset.ItemCodeId);
									if (newAssignAsset != oldAssignAsset || oldIsMarkUp != newIsMarkUp || oldUnitOfMeasure != newUnitOfMeasure || newJTServiceHistory.Quantity != oldJTServiceHistory.Quantity || newJTServiceHistory.Rate != oldJTServiceHistory.Rate || newIsTaxApply + " " + newJTServiceHistory.TaxAmount != oldIsTaxApply + " " + oldJTServiceHistory.TaxAmount || oldJTServiceHistory.Amount != newJTServiceHistory.Amount || oldJTServiceHistory.Note != newJTServiceHistory.Note)
									{
										historyDetailService = new HistoryDetailViewModel();
										historyDetailService.ColumnName = "Service <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailService.OldValue = "Service: " + oldAssignAsset.AssignAssetNo + " - " + oldAssetItem.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTServiceHistory.Quantity + " | " + "Rate ($):" + oldJTServiceHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTServiceHistory.TaxAmount + " | " + "Total ($):" + oldJTServiceHistory.Amount + " | " + "Note:" + oldJTServiceHistory.Note;
										historyDetailService.NewValue = "Service: " + newAssignAsset.AssignAssetNo + " - " + newAssetItem.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTServiceHistory.Quantity + " | " + "Rate ($):" + newJTServiceHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTServiceHistory.TaxAmount + " | " + "Total ($):" + newJTServiceHistory.Amount + " | " + "Note:" + newJTServiceHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailService);
									}
								}
								//if (oldJTEquipmentHistory.EquipmentId!=Guid.Empty && newJTEquipmentHistory.EquipmentId != Guid.Empty )
								else
								{
									string newPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == newJTServiceHistory.PurchaseOrderId)?.PurchaseOrderNo;
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTServiceHistory.PurchaseOrderId)?.PurchaseOrderNo;

									ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newJTServiceHistory.ServiceId);
									ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldJTServiceHistory.ServiceId);
									if (oldPONumber != newPONumber || oldItemCode != newItemCode || oldIsMarkUp != newIsMarkUp || oldUnitOfMeasure != newUnitOfMeasure || newJTServiceHistory.Quantity != oldJTServiceHistory.Quantity || newJTServiceHistory.Rate != oldJTServiceHistory.Rate || oldIsTaxApply != newIsTaxApply || oldJTServiceHistory.TaxAmount != newJTServiceHistory.TaxAmount || oldJTServiceHistory.Amount != newJTServiceHistory.Amount || oldJTServiceHistory.Note != newJTServiceHistory.Note)
									{
										historyDetailService = new HistoryDetailViewModel();
										historyDetailService.ColumnName = "Service <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailService.OldValue = "Service: " + "PO" + oldPONumber + " - " + oldItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTServiceHistory.Quantity + " | " + "Rate ($):" + oldJTServiceHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTServiceHistory.TaxAmount + " | " + "Total ($):" + oldJTServiceHistory.Amount + " | " + "Note:" + oldJTServiceHistory.Note;
										historyDetailService.NewValue = "Service: " + "PO" + newPONumber + " - " + newItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTServiceHistory.Quantity + " | " + "Rate ($):" + newJTServiceHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTServiceHistory.TaxAmount + " | " + "Total ($):" + newJTServiceHistory.Amount + " | " + "Note:" + newJTServiceHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailService);
									}
								}

							}

						}
					}

					if (auditJTMaterialDetailList != null && auditJTMaterialDetailList.Count > 0)
					{
						var auditJTMaterialDetailGroupList = from element in auditJTMaterialDetailList
															 group element by element.AuditId
																into groups
															 select groups.OrderByDescending(p => p.UpdatedDate).ToList();
						foreach (var item in auditJTMaterialDetailGroupList)
						{
							JobTicketMaterialDetail_Audit newJTMaterialHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
							JobTicketMaterialDetail_Audit oldJTMaterialHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
							HistoryDetailViewModel historyDetailMaterial;
							if (oldJTMaterialHistory == null && newJTMaterialHistory != null)
							{
								string newIsMarkUp = newJTMaterialHistory.IsMarkUp == true ? "Yes" : "No";
								string newIsTaxApply = newJTMaterialHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTMaterialHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								if (newJTMaterialHistory.AssignAssetId != Guid.Empty)
								{
									AssignAsset newAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == newJTMaterialHistory.AssignAssetId);
									ItemCode newAssetItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newAssignAsset.ItemCodeId);
									historyDetailMaterial = new HistoryDetailViewModel();
									historyDetailMaterial.ColumnName = "Material <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailMaterial.OldValue = string.Empty;
									historyDetailMaterial.NewValue = "Asset: " + newAssignAsset.AssignAssetNo + " - " + newAssetItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTMaterialHistory.Quantity + " | " + "Rate ($):" + newJTMaterialHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTMaterialHistory.TaxAmount + " | " + "Total ($):" + newJTMaterialHistory.Amount + " | " + "Note:" + newJTMaterialHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailMaterial);
								}
								//if (newJTEquipmentHistory.EquipmentId != Guid.Empty)
								else
								{
									string newPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == newJTMaterialHistory.PurchaseOrderId)?.PurchaseOrderNo;
									ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newJTMaterialHistory.MaterialId);
									historyDetailMaterial = new HistoryDetailViewModel();
									historyDetailMaterial.ColumnName = "Material <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
									historyDetailMaterial.OldValue = string.Empty;
									historyDetailMaterial.NewValue = "Material: " + "PO" + newPONumber + " - " + newItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTMaterialHistory.Quantity + " | " + "Rate ($):" + newJTMaterialHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTMaterialHistory.TaxAmount + " | " + "Total ($):" + newJTMaterialHistory.Amount + " | " + "Note:" + newJTMaterialHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailMaterial);
								}

							}
							else if (oldJTMaterialHistory != null && newJTMaterialHistory == null)
							{
								string oldIsMarkUp = oldJTMaterialHistory.IsMarkUp == true ? "Yes" : "No";
								string oldIsTaxApply = oldJTMaterialHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTMaterialHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								if (oldJTMaterialHistory.AssignAssetId != Guid.Empty)
								{
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTMaterialHistory.PurchaseOrderId)?.PurchaseOrderNo;
									AssignAsset oldAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == oldJTMaterialHistory.AssignAssetId);
									ItemCode oldAssetItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldAssignAsset.ItemCodeId);
									historyDetailMaterial = new HistoryDetailViewModel();
									historyDetailMaterial.ColumnName = "Material <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailMaterial.NewValue = string.Empty;
									historyDetailMaterial.OldValue = "Asset: " + oldAssignAsset.AssignAssetNo + " - " + oldAssetItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTMaterialHistory.Quantity + " | " + "Rate ($):" + oldJTMaterialHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTMaterialHistory.TaxAmount + " | " + "Total ($):" + oldJTMaterialHistory.Amount + " | " + "Note:" + oldJTMaterialHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailMaterial);
								}
								//if (oldJTEquipmentHistory.EquipmentId != Guid.Empty)
								else
								{
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTMaterialHistory.PurchaseOrderId)?.PurchaseOrderNo;
									ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldJTMaterialHistory.MaterialId);

									historyDetailMaterial = new HistoryDetailViewModel();
									historyDetailMaterial.ColumnName = "Material <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
									historyDetailMaterial.NewValue = string.Empty;
									historyDetailMaterial.OldValue = "Material: " + "PO" + oldPONumber + " - " + oldItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTMaterialHistory.Quantity + " | " + "Rate ($):" + oldJTMaterialHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTMaterialHistory.TaxAmount + " | " + "Total ($):" + oldJTMaterialHistory.Amount + " | " + "Note:" + oldJTMaterialHistory.Note;
									historyDetailListViewModel.HistoryDetails.Add(historyDetailMaterial);
								}
							}
							else if (oldJTMaterialHistory != null && newJTMaterialHistory != null)
							{
								string newIsMarkUp = newJTMaterialHistory.IsMarkUp == true ? "Yes" : "No";
								string newIsTaxApply = newJTMaterialHistory.IsTaxApply == true ? "Yes" : "No";
								string newUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == newJTMaterialHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();
								string oldIsMarkUp = oldJTMaterialHistory.IsMarkUp == true ? "Yes" : "No";
								string oldIsTaxApply = oldJTMaterialHistory.IsTaxApply == true ? "Yes" : "No";
								string oldUnitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
														   where uomcv.Id == oldJTMaterialHistory.UOMforCustomerAndVendorId
														   select uomcv.UnitOfMeasureName).FirstOrDefault();

								if (oldJTMaterialHistory.AssignAssetId != Guid.Empty && newJTMaterialHistory.AssignAssetId != Guid.Empty)
								{
									AssignAsset newAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == newJTMaterialHistory.AssignAssetId);
									ItemCode newAssetItem = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newAssignAsset.ItemCodeId);
									AssignAsset oldAssignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == oldJTMaterialHistory.AssignAssetId);
									ItemCode oldAssetItem = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldAssignAsset.ItemCodeId);
									if (newAssignAsset != oldAssignAsset || oldIsMarkUp != newIsMarkUp || oldUnitOfMeasure != newUnitOfMeasure || newJTMaterialHistory.Quantity != oldJTMaterialHistory.Quantity || newJTMaterialHistory.Rate != oldJTMaterialHistory.Rate || newIsTaxApply + " " + newJTMaterialHistory.TaxAmount != oldIsTaxApply + " " + oldJTMaterialHistory.TaxAmount || oldJTMaterialHistory.Amount != newJTMaterialHistory.Amount || oldJTMaterialHistory.Note != newJTMaterialHistory.Note)
									{
										historyDetailMaterial = new HistoryDetailViewModel();
										historyDetailMaterial.ColumnName = "Material <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailMaterial.OldValue = "Asset: " + oldAssignAsset.AssignAssetNo + "-" + oldAssetItem.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTMaterialHistory.Quantity + " | " + "Rate ($):" + oldJTMaterialHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTMaterialHistory.TaxAmount + " | " + "Total ($):" + oldJTMaterialHistory.Amount + " | " + "Note:" + oldJTMaterialHistory.Note;
										historyDetailMaterial.NewValue = "Asset: " + newAssignAsset.AssignAssetNo + "-" + newAssetItem.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTMaterialHistory.Quantity + " | " + "Rate ($):" + newJTMaterialHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTMaterialHistory.TaxAmount + " | " + "Total ($):" + newJTMaterialHistory.Amount + " | " + "Note:" + newJTMaterialHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailMaterial);
									}
								}
								//if (oldJTEquipmentHistory.EquipmentId!=Guid.Empty && newJTEquipmentHistory.EquipmentId != Guid.Empty )
								else
								{
									string newPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == newJTMaterialHistory.PurchaseOrderId)?.PurchaseOrderNo;
									string oldPONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == oldJTMaterialHistory.PurchaseOrderId)?.PurchaseOrderNo;

									ItemCode newItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == newJTMaterialHistory.MaterialId);
									ItemCode oldItemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == oldJTMaterialHistory.MaterialId);
									if (oldPONumber != newPONumber || oldItemCode != newItemCode || oldIsMarkUp != newIsMarkUp || oldUnitOfMeasure != newUnitOfMeasure || newJTMaterialHistory.Quantity != oldJTMaterialHistory.Quantity || newJTMaterialHistory.Rate != oldJTMaterialHistory.Rate || oldIsTaxApply != newIsTaxApply || oldJTMaterialHistory.TaxAmount != newJTMaterialHistory.TaxAmount || oldJTMaterialHistory.Amount != newJTMaterialHistory.Amount || oldJTMaterialHistory.Note != newJTMaterialHistory.Note)
									{
										historyDetailMaterial = new HistoryDetailViewModel();
										historyDetailMaterial.ColumnName = "Material <img src='/images/modified.png' class='img-fluid' style='height:21px;'>";
										historyDetailMaterial.OldValue = "Material: " + "PO" + oldPONumber + "-" + oldItemCode.ItemDescription + " | " + "Markup: " + oldIsMarkUp + " | " + "UOM:" + oldUnitOfMeasure + " | " + "Quantity:" + oldJTMaterialHistory.Quantity + " | " + "Rate ($):" + oldJTMaterialHistory.Rate + " | " + "Tax: " + oldIsTaxApply + " " + oldJTMaterialHistory.TaxAmount + " | " + "Total ($):" + oldJTMaterialHistory.Amount + " | " + "Note:" + oldJTMaterialHistory.Note;
										historyDetailMaterial.NewValue = "Material: " + "PO" + newPONumber + "-" + newItemCode.ItemDescription + " | " + "Markup: " + newIsMarkUp + " | " + "UOM:" + newUnitOfMeasure + " | " + "Quantity:" + newJTMaterialHistory.Quantity + " | " + "Rate ($):" + newJTMaterialHistory.Rate + " | " + "Tax: " + newIsTaxApply + " " + newJTMaterialHistory.TaxAmount + " | " + "Total ($):" + newJTMaterialHistory.Amount + " | " + "Note:" + newJTMaterialHistory.Note;
										historyDetailListViewModel.HistoryDetails.Add(historyDetailMaterial);
									}
								}

							}

						}
					}

				}
				response.Data = historyDetailListViewModel;
				response.Message = $"{CommonString.Success}";
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo ViewHistoryDetail - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"View History Detail {CommonString.Failed}";
			}
			return response;
		}

		public ApiResponseModel GetJobTicketComments(Guid jobTicketId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				List<JobTicketCommentsViewModel> jobTicketCommentsViewModels = (from jtc in db.JobTicketComment
																				where jtc.JobticketId == jobTicketId
																				//&& (jtc.UserType == (int)JobTicketCommentUserTypeEnum.All || poic.UserType == (int)JobTicketCommentUserTypeEnum.Employee)
																				orderby jtc.CommentDate descending
																				select new JobTicketCommentsViewModel
																				{
																					Id = jtc.Id,
																					JobTicketId = jtc.JobticketId,
																					CommentDate = jtc.CommentDate,
																					CommentedBy = jtc.CommentedBy,
																					Comments = jtc.Comments
																				}).ToList();
				if (jobTicketCommentsViewModels != null && jobTicketCommentsViewModels.Count > 0)
				{
					response.Data = jobTicketCommentsViewModels;
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetInvoiceComments - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}

		public ApiResponseModel AddJobTicketComment(AddJobTicketCommentRequestViewModel request, string CommentedByName)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				JobTicketComment jobTicketComment = new JobTicketComment
				{
					Id = Guid.NewGuid(),
					JobticketId = request.JobTicketId,
					CommentDate = DateTime.UtcNow,
					CommentedBy = CommentedByName,
					Comments = request.Comments,
					UserType = request.UserType,
				};
				db.JobTicketComment.Add(jobTicketComment);
				db.SaveChanges();
				response.Message = $"Add Comment Successfully.";
				response.Data = jobTicketComment.Id;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddJobTicketComment - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}

		public ApiResponseModel GetMileageRequestData(Guid mileageRequestId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var uom = (from uomcv in db.UOMforCustomerAndVendor
						   join umt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals umt.MeasureTypeId
						   where uomcv.UnitOfMeasureName == "Mileage"
						   && uomcv.Status == (int)StatusEnum.Active
						   && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
						   select new
						   {
							   UOMId = uomcv.Id,
							   UOMName = uomcv.UnitOfMeasureName,
							   UOMType = umt.MeasureTypeName
						   }).FirstOrDefault();
				MileageRequestData mileageRequestData = (from mr in db.MileageRequest
														 join ms in db.MileageSetting on mr.MileageSettingId equals ms.Id
														 where mr.Id == mileageRequestId
														 && mr.Status == (int)StatusEnum.Active
														 && mr.ApprovedStatus == (int)ApprovedStatusEnum.Approved
														 select new MileageRequestData
														 {
															 BillableRate = mr.BillableRate,
															 MileageName = ms.Name,
															 RatePerMile = mr.RatePerMile
														 }).FirstOrDefault();
				if (mileageRequestData != null)
				{
					if (uom != null)
					{
						mileageRequestData.UOMId = uom.UOMId;
						mileageRequestData.UOMName = uom.UOMName;
						mileageRequestData.UOMType = uom.UOMType;
					}
					response.Data = mileageRequestData;
				}
				else
				{
					MileageRequestData mileageRequestDataDefault = new MileageRequestData();
					if (uom != null)
					{
						mileageRequestDataDefault.UOMId = uom.UOMId;
						mileageRequestDataDefault.UOMName = uom.UOMName;
						mileageRequestDataDefault.UOMType = uom.UOMType;
					}
					response.Data = mileageRequestDataDefault;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetMileageRequestData - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}

		public ApiResponseModel GetCustInvType(string customername)
		{
			ApiResponseModel responseModel = new ApiResponseModel();

			try
			{

				var Cust = (from cst in db.Customer
							where cst.CustomerName.ToLower() == customername
							select cst.InvoiceFileTypeId).FirstOrDefault();
				if (Cust != null)
				{
					responseModel.Data = Cust;
				}
				else
				{
					responseModel.Data = 0;
				}

				return responseModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetCustInvType - {ex}");
				return responseModel;
			}
		}

		public ApiResponseModel GetCombineAndGenerateInvoice(GenerateInvoice request)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{

				List<JobTicket> approvedjobTicket = db.JobTicket.Where(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
								   && request.JobTicketId.Any(u => u == p.JobTicketId)).ToList();
				if (approvedjobTicket == null || approvedjobTicket.Count <= 0)
				{
					response.Code = (int)HttpStatusCode.BadRequest;
					response.Message = CommonString.InvalidInputValues;
					return response;
				}
				List<long> customerIds = approvedjobTicket.Select(p => p.CustomerId).ToList();
				long customerIdsFirstVal = customerIds.First();
				bool IsEqual = customerIds.All(x => x == customerIdsFirstVal);
				if (!IsEqual)
				{
					response.Code = (int)HttpStatusCode.BadRequest;
					response.Message = $"Customer should be same on combine & Generate Invoice.";
					return response;
				}
				List<string> jobTicketNos = new List<string>();
				var listItemsClass = (from dt in db.ItemClass
									  where dt.Status == (int)StatusEnum.Active && dt.QuickBookId != null
									  orderby dt.ItemClassName ascending
									  select new SelectListItem()
									  {
										  Text = dt.ItemClassName,
										  Value = dt.ItemClassId.ToString(),
									  }).ToList();
				JobTicketInvoiceViewModel jobTicketInvoiceViewModel = new JobTicketInvoiceViewModel();
				decimal TaxTotal = 0;
				decimal Total = 0;
				decimal GrandTotal = 0;
				if (request.InvType == (int)InvoiceFileTypeEnum.ItemDetailSummary || request.InvType == (int)InvoiceFileTypeEnum.CombinedItemSummary) //3.Itemized invoice  or //2.Grouped Items invoice
				{
					foreach (var item in request.JobTicketId)
					{
						JobTicket jobTicket = db.JobTicket.Where(p => p.JobTicketId == item).FirstOrDefault();
						jobTicketNos.Add(jobTicket.JobTicketNo);
						#region EmployeeDetail

						var jobTicketEmployeeDetail = (from jte in db.JobTicketEmployeeDetail
													   join usr in db.Employee on jte.EmployeeId equals usr.ID into aa
													   from emp in aa.DefaultIfEmpty()
													   join p in db.EmployeePayrollSetting on emp.ID equals p.EmployeeId into xx
													   from p in xx.DefaultIfEmpty()
													   join pay in db.PaySchedule on p.PayScheduleId equals pay.PayScheduleId into bb
													   from pay in bb.DefaultIfEmpty()
													   join pdr in db.PerDiemRequest on jte.PerDiemRequestId equals pdr.Id into cc
													   from pdr in cc.DefaultIfEmpty()
													   join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id into ee
													   from pds in ee.DefaultIfEmpty()
													   join l in db.MileageRequest on jte.MileageRequestId equals l.Id into ll
													   from mlr in ll.DefaultIfEmpty()
													   join g in db.MileageSetting on mlr.MileageSettingId equals g.Id into gg
													   from ms in gg.DefaultIfEmpty()
													   join d in db.EmployeeTitle on jte.EmployeeTitleId equals d.EmployeeTitleId into dd
													   from title in dd.DefaultIfEmpty()
													   join uomcv in db.UOMforCustomerAndVendor on jte.UOMforCustomerAndVendorId equals uomcv.Id
													   where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
													   join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
													   from uomt in ff.DefaultIfEmpty()
													   where jte.JobTicketId == item
													   select new JobTicketEmployeeDetailViewModel()
													   {
														   Id = jte.Id,
														   JobTicketId = jte.JobTicketId,
														   EmployeeId = jte.EmployeeId,
														   EmployeeName = emp.FirstName + ' ' + emp.LastName,
														   PerDiemName = pds.Name,
														   EmployeeTitleName = title.EmployeeTitleName,
														   Hours = jte.Hours,
														   UOMforCustomerAndVendorId = jte.UOMforCustomerAndVendorId,
														   EmployeeTitleId = jte.EmployeeTitleId == Guid.Empty && (jte.MileageRequestId == null || jte.MileageRequestId == Guid.Empty) ? jte.PerDiemRequestId : jte.EmployeeTitleId,
														   PerDiemRequestId = jte.PerDiemRequestId,
														   MileageRequestId = jte.MileageRequestId,
														   Rate = jte.Rate,
														   IsTaxApply = jte.IsTaxApply,
														   TaxAmount = jte.TaxAmount,
														   Amount = jte.Amount,
														   ChargesTypeName = uomcv.UnitOfMeasureName,
														   //MileageSettingName = jte.EmployeeTitleId == Guid.Empty && (jte.MileageRequestId == null || jte.MileageRequestId == Guid.Empty) ? pds.Name : title.EmployeeTitleName,
														   MileageSettingName = jte.MileageRequestId != null && jte.MileageRequestId != Guid.Empty ? ms.Name : (jte.EmployeeTitleId != Guid.Empty ? title.EmployeeTitleName : pds.Name),
													   }).ToList();
						if (jobTicketEmployeeDetail != null && jobTicketEmployeeDetail.Count > 0)
						{
							foreach (var i in jobTicketEmployeeDetail)
							{

								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.EmployeeId;
								JTINVDetail.ItemName = i.EmployeeName;
								JTINVDetail.ItemDescription = i.MileageSettingName;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.ChargesTypeName;
								JTINVDetail.Quantity = i.Hours;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						#region FleetDetail
						var JobTicketFleetDetailViewModels = (from jtf in db.JobTicketFleetDetail
															  join ic in db.ItemCode on jtf.FleetId equals ic.ItemCodeId into aa
															  from icn in aa.DefaultIfEmpty()
															  join ica in db.ItemCategory on icn.ItemCategoryId equals ica.ItemCategoryId into xx
															  from ica in xx.DefaultIfEmpty()
															  join uomcv in db.UOMforCustomerAndVendor on jtf.UOMforCustomerAndVendorId equals uomcv.Id into cc
															  from uomcv in cc.DefaultIfEmpty()
															  where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
															  join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
															  from uomt in ff.DefaultIfEmpty()
															  join ass in db.AssignAsset on jtf.AssignAssetId equals ass.Id into ee
															  from ass in ee.DefaultIfEmpty()
															  where jtf.JobTicketId == item
															  select new JobTicketFleetDetailViewModel()
															  {
																  Id = jtf.Id,
																  FleetId = jtf.FleetId,
																  ItemCategory = ica.ItemCategoryName,
																  FleetName = icn.ItemName,
																  UOMforCustomerAndVendorId = jtf.UOMforCustomerAndVendorId,
																  UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName,
																  Hours = jtf.Hours,
																  Rate = jtf.Rate,
																  IsTaxApply = jtf.IsTaxApply,
																  TaxAmount = jtf.TaxAmount,
																  MarkUpAmount = jtf.MarkUpAmount,
																  ItemClassId = icn.ItemClassId,
																  Amount = jtf.Amount,
															  }).ToList();
						if (JobTicketFleetDetailViewModels != null && JobTicketFleetDetailViewModels.Count > 0)
						{
							foreach (var i in JobTicketFleetDetailViewModels)
							{
								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.FleetId;
								JTINVDetail.ItemName = i.FleetName;
								JTINVDetail.ItemCategory = i.ItemCategory;
								JTINVDetail.ItemDescription = i.FleetName;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.UOMforCustomerAndVendorName;
								JTINVDetail.Quantity = i.Hours;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ItemClassId = i.ItemClassId;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						#region EquipmentsDetail
						var JobTicketEquipmentsDetailViewModels = (from jte in db.JobTicketEquipmentsDetail
																   join ic in db.ItemCode on jte.EquipmentId equals ic.ItemCodeId into aa
																   from icn in aa.DefaultIfEmpty()
																   join ica in db.ItemCategory on icn.ItemCategoryId equals ica.ItemCategoryId into xx
																   from ica in xx.DefaultIfEmpty()
																   join uomcv in db.UOMforCustomerAndVendor on jte.UOMforCustomerAndVendorId equals uomcv.Id into cc
																   from uomcv in cc.DefaultIfEmpty()
																   where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
																   join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
																   from uomt in ff.DefaultIfEmpty()
																   join ass in db.AssignAsset on jte.AssignAssetId equals ass.Id into ee
																   from ass in ee.DefaultIfEmpty()
																   where jte.JobTicketId == item
																   select new JobTicketEquipmentsDetailViewModel()
																   {
																	   Id = jte.Id,
																	   JobTicketId = jte.JobTicketId,
																	   EquipmentId = jte.EquipmentId,
																	   ItemCategory = ica.ItemCategoryName,
																	   EquipmentName = icn.ItemName,
																	   Quantity = jte.Quantity,
																	   UOMforCustomerAndVendorId = jte.UOMforCustomerAndVendorId,
																	   UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName,
																	   Rate = jte.Rate,
																	   IsTaxApply = jte.IsTaxApply,
																	   ItemClassId = icn.ItemClassId,
																	   TaxAmount = jte.TaxAmount,
																	   Amount = jte.Amount,
																   }).ToList();

						if (JobTicketEquipmentsDetailViewModels != null && JobTicketEquipmentsDetailViewModels.Count > 0)
						{
							foreach (var i in JobTicketEquipmentsDetailViewModels)
							{
								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.EquipmentId.Value;
								JTINVDetail.ItemName = i.EquipmentName;
								JTINVDetail.ItemCategory = i.ItemCategory;
								JTINVDetail.ItemDescription = i.EquipmentName;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.UOMforCustomerAndVendorName;
								JTINVDetail.Quantity = i.Quantity;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ItemClassId = i.ItemClassId;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						#region HaulDetail
						var JobTicketHaulDetailViewModels = (from jth in db.JobTicketHaulDetail
															 join ic in db.ItemCode on jth.HaulId equals ic.ItemCodeId into aa
															 from icn in aa.DefaultIfEmpty()
															 join ica in db.ItemCategory on icn.ItemCategoryId equals ica.ItemCategoryId into xx
															 from ica in xx.DefaultIfEmpty()
															 join uomcv in db.UOMforCustomerAndVendor on jth.UOMforCustomerAndVendorId equals uomcv.Id into cc
															 from uomcv in cc.DefaultIfEmpty()
															 where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
															 join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
															 from uomt in ff.DefaultIfEmpty()
															 join ass in db.AssignAsset on jth.AssignAssetId equals ass.Id into ee
															 from ass in ee.DefaultIfEmpty()
															 where jth.JobTicketId == item
															 select new JobTicketHaulDetailViewModel()
															 {
																 Id = jth.Id,
																 JobTicketId = jth.JobTicketId,
																 HaulId = jth.HaulId,
																 ItemCategory = ica.ItemCategoryName,
																 HaulName = icn.ItemName,
																 Quantity = jth.Quantity,
																 UOMforCustomerAndVendorId = jth.UOMforCustomerAndVendorId,
																 UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName,
																 TaxAmount = jth.TaxAmount,
																 ItemClassId = icn.ItemClassId,
																 IsTaxApply = jth.IsTaxApply,
																 Amount = jth.Amount,
															 }).ToList();
						if (JobTicketHaulDetailViewModels != null && JobTicketHaulDetailViewModels.Count > 0)
						{
							foreach (var i in JobTicketHaulDetailViewModels)
							{
								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.HaulId;
								JTINVDetail.ItemName = i.HaulName;
								JTINVDetail.ItemDescription = i.HaulName;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.ItemCategory = i.ItemCategory;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.UOMforCustomerAndVendorName;
								JTINVDetail.Quantity = i.Quantity;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ItemClassId = i.ItemClassId;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						#region ServiceDetail
						var JobTicketServiceDetailViewModels = (from jts in db.JobTicketServiceDetail
																join ic in db.ItemCode on jts.ServiceId equals ic.ItemCodeId into aa
																from icn in aa.DefaultIfEmpty()
																join ica in db.ItemCategory on icn.ItemCategoryId equals ica.ItemCategoryId into xx
																from ica in xx.DefaultIfEmpty()
																join uomcv in db.UOMforCustomerAndVendor on jts.UOMforCustomerAndVendorId equals uomcv.Id into cc
																from uomcv in cc.DefaultIfEmpty()
																where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
																join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
																from uomt in ff.DefaultIfEmpty()
																join ass in db.AssignAsset on jts.AssignAssetId equals ass.Id into ee
																from ass in ee.DefaultIfEmpty()
																where jts.JobTicketId == item
																select new JobTicketServiceDetailViewModel()
																{
																	Id = jts.Id,
																	JobTicketId = jts.JobTicketId,
																	ServiceId = jts.ServiceId,
																	ItemCategory = ica.ItemCategoryName,
																	ServiceName = icn.ItemName,
																	Quantity = jts.Quantity,
																	UOMforCustomerAndVendorId = jts.UOMforCustomerAndVendorId,
																	UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName,
																	Rate = jts.Rate,
																	IsTaxApply = jts.IsTaxApply,
																	ItemClassId = icn.ItemClassId,
																	TaxAmount = jts.TaxAmount,
																	Amount = jts.Amount,
																}).ToList();
						if (JobTicketServiceDetailViewModels != null && JobTicketServiceDetailViewModels.Count > 0)
						{
							foreach (var i in JobTicketServiceDetailViewModels)
							{
								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.ServiceId;
								JTINVDetail.ItemName = i.ServiceName;
								JTINVDetail.ItemDescription = i.ServiceName;
								JTINVDetail.ItemCategory = i.ItemCategory;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.UOMforCustomerAndVendorName;
								JTINVDetail.Quantity = i.Quantity;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ItemClassId = i.ItemClassId;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						#region MaterialDetail
						var JobTicketMaterialDetailViewModels = (from jtm in db.JobTicketMaterialDetail
																 join ic in db.ItemCode on jtm.MaterialId equals ic.ItemCodeId into aa
																 from icn in aa.DefaultIfEmpty()
																 join ica in db.ItemCategory on icn.ItemCategoryId equals ica.ItemCategoryId into xx
																 from ica in xx.DefaultIfEmpty()
																 join uomcv in db.UOMforCustomerAndVendor on jtm.UOMforCustomerAndVendorId equals uomcv.Id into cc
																 from uomcv in cc.DefaultIfEmpty()
																 where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
																 join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
																 from uomt in ff.DefaultIfEmpty()
																 join ass in db.AssignAsset on jtm.AssignAssetId equals ass.Id into ee
																 from ass in ee.DefaultIfEmpty()
																 where jtm.JobTicketId == item
																 select new JobTicketMaterialDetailViewModel()
																 {
																	 Id = jtm.Id,
																	 JobTicketId = jtm.JobTicketId,
																	 MaterialId = jtm.MaterialId,
																	 MaterialName = icn.ItemName,
																	 ItemCategory = ica.ItemCategoryName,
																	 Quantity = jtm.Quantity,
																	 UOMforCustomerAndVendorId = jtm.UOMforCustomerAndVendorId,
																	 UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName,
																	 Rate = jtm.Rate,
																	 TaxAmount = jtm.TaxAmount,
																	 ItemClassId = icn.ItemClassId,
																	 IsTaxApply = jtm.IsTaxApply,
																	 Amount = jtm.Amount,
																 }).ToList();
						if (JobTicketMaterialDetailViewModels != null && JobTicketMaterialDetailViewModels.Count > 0)
						{
							foreach (var i in JobTicketMaterialDetailViewModels)
							{
								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.MaterialId;
								JTINVDetail.ItemName = i.MaterialName;
								JTINVDetail.ItemDescription = i.MaterialName;
								JTINVDetail.ItemCategory = i.ItemCategory;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.UOMforCustomerAndVendorName;
								JTINVDetail.Quantity = i.Quantity;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ItemClassId = i.ItemClassId;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion
					}

					if (request.InvType == (int)InvoiceFileTypeEnum.CombinedItemSummary) //2.Grouped Items invoice
					{
						// Iterate over all bundles
						var bundleList = db.Bundle.Where(r => r.ItemType == (int)BundleItemTypeEnum.Bundles && r.Status == (int)StatusEnum.Active).ToList();

						var bundleAddedItems = new List<JobTicketInvoiceDetailViewModel>();

						foreach (var bitem in bundleList)
						{
							// Get the items that belong to this bundle
							var bundleItems = db.BundleItemMapping.Where(r => r.BundleId == bitem.Id).ToList();

							// If the bundle contains at least 1 item, proceed
							if (bundleItems.Count > 0)
							{
								// List to hold matched items from the invoice
								var matchedItems = new List<JobTicketInvoiceDetailViewModel>();

								var AllBundleItemsMatched = true;
								foreach (var bitems in bundleItems)
								{
									var matcheditem = jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.FirstOrDefault(r => r.ItemId == bitems.ItemCodeId && !bundleAddedItems.Any(x => x.UniqueId == r.UniqueId));
									if (matcheditem == null)
									{
										AllBundleItemsMatched = false;
										break;
									}
									else
									{
										matcheditem.IsBundleItem = true;
										matchedItems.Add(matcheditem);
									}
								}

								if (!AllBundleItemsMatched)
								{
									continue;
								}
								else
								{
									// Check if all matched items have the same ServiceDate
									var allItemsHaveSameServiceDate = matchedItems.All(m => m.SeviceDate == matchedItems[0].SeviceDate);

									if (allItemsHaveSameServiceDate)
									{
										// Create the bundle line item
										var bundleLineItem = new JobTicketInvoiceDetailViewModel
										{
											Id = Guid.NewGuid(), // Generate a new GUID for the bundle item
											JobTicketInvoiceId = matchedItems[0].JobTicketInvoiceId, // Use the same JobTicketInvoiceId as the first matched item
											ItemId = bitem.Id, // Bundle's ItemId
											ItemName = bitem.BundleName, // Bundle name
											ItemDescription = !string.IsNullOrWhiteSpace(bitem.SalesDescription) ? bitem.SalesDescription : bitem.BundleName, //bitem.SalesDescription, // Bundle description
											ItemCategory = string.Empty, // Item category from the first matched item
											Quantity = 1, // Set to 1 since it's a bundle
											UnitPrice = matchedItems.Sum(m => m.Total), // Sum of the unit prices of the matched items
											Total = matchedItems.Sum(m => m.Total), // Sum of the totals of the matched items
											Tax = 0, // Sum of the tax of the matched items
											IsTaxApply = false, // Assume same tax application for the bundle
											ItemClass = string.Empty, // Mark as bundle
											ItemClassId = null, // Use ItemClassId from the first matched item
											SeviceDate = matchedItems[0].SeviceDate, // Use the ServiceDate from the first matched item
											JobTicketId = matchedItems[0].JobTicketId,
											TicketNo = matchedItems[0].TicketNo,
											SKU = bitem.Sku,
										};

										foreach (var matchedItem in matchedItems)
										{
											bundleAddedItems.Add(matchedItem);
											//jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Remove(matchedItem);

											// Check if the matched item satisfies the condition for a match
											var matchedDetail = jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.FirstOrDefault(detail => detail.ItemId == matchedItem.ItemId); // Replace SomeProperty with the condition to match
											if (matchedDetail != null)
											{
												matchedDetail.IsBundleItem = true; // Assuming there is a boolean IsMatched property
																				   // Set the id, assuming matchedItem has an Id property
												matchedDetail.BundleId = bundleLineItem.Id; // Assuming you have a MatchedItemId property to store the id
											}
										}
										// Add the new bundle line item to the list
										jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(bundleLineItem);
									}
								}
							}
						}
					}
				}
				else if (request.InvType == (int)InvoiceFileTypeEnum.FieldTicketSummary) //1.Ticket Overview invoice
				{
					List<JobTicket> jobTicket = db.JobTicket.Where(p => request.JobTicketId.Contains(p.JobTicketId)).ToList();

					foreach (var item in jobTicket)
					{
						JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
						JTINVDetail.ItemId = Guid.Empty;
						JTINVDetail.ItemName = string.Empty;
						JTINVDetail.ItemDescription = item.JobTicketNo + " " + item.Description;
						JTINVDetail.SeviceDate = item.JobDate;
						JTINVDetail.JobTicketId = item.JobTicketId;
						JTINVDetail.TicketNo = item.JobTicketNo;
						JTINVDetail.UOMId = null;
						JTINVDetail.UOMName = string.Empty;
						JTINVDetail.Quantity = 1;
						JTINVDetail.UnitPrice = item.TotalJobTicketAmount;
						JTINVDetail.Total = item.TotalJobTicketAmount;
						JTINVDetail.Tax = item.TotalJobTicketTax;

						Total = Total + item.TotalJobTicketAmount;
						TaxTotal = TaxTotal + item.TotalJobTicketTax;
						GrandTotal = GrandTotal + item.TotalJobTicketAmount;

						jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
					}
				}

				JobTicket jobTicketdata = db.JobTicket.Where(p => p.JobTicketId == request.JobTicketId.FirstOrDefault()).FirstOrDefault();
				if (jobTicketdata != null)
				{
					List<SelectListItem> yesNoList = new List<SelectListItem>
					{
						new SelectListItem{ Text="Yes", Value ="true" },
						new SelectListItem{ Text="No", Value = "false" },
					};
					jobTicketInvoiceViewModel.CustomerId = jobTicketdata.CustomerId;
					var customer = db.Customer.Where(p => p.CustomerId == jobTicketdata.CustomerId && p.Status != (int)StatusEnum.Deleted).FirstOrDefault();
					int days = 0;
					if (customer.PaymentCycleId != null)
					{
						int? termsName = db.PaymentTerms.Where(p => p.id == customer.PaymentCycleId).Select(p => p.netDue)?.FirstOrDefault();
						if (termsName != null)
							days = termsName.Value;
					}
					jobTicketInvoiceViewModel.CustomerEmail = customer.Email;
					jobTicketInvoiceViewModel.PaymentCycleId = customer.PaymentCycleId;
					jobTicketInvoiceViewModel.InvoiceFileType = request.InvType;  //customer.InvoiceFileTypeId.HasValue ? customer.InvoiceFileTypeId.Value : 0;
					jobTicketInvoiceViewModel.BillingAddress = customer.Address;
					jobTicketInvoiceViewModel.AFE = jobTicketdata.AFENumber;
					jobTicketInvoiceViewModel.Lease = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == jobTicketdata.LeaseLocationId)?.LeaseLocationName;
					jobTicketInvoiceViewModel.SubTotal = GrandTotal - TaxTotal;
					//jobTicketInvoiceViewModel.Total = Total;
					jobTicketInvoiceViewModel.Total = GrandTotal;
					jobTicketInvoiceViewModel.TaxTotal = TaxTotal;
					jobTicketInvoiceViewModel.GrandTotal = GrandTotal;
					jobTicketInvoiceViewModel.BilingTypeId = jobTicketdata.BillingTypeId;
					jobTicketInvoiceViewModel.JobTicketNos = string.Join(",", jobTicketNos);
					jobTicketInvoiceViewModel.JobClassTypeId = jobTicketdata.JobClassTypeId;
					jobTicketInvoiceViewModel.ListOfFactored = yesNoList;
					jobTicketInvoiceViewModel.DepertmentId = jobTicketdata.BranchLocationId;
					jobTicketInvoiceViewModel.DocNumber = "?????";
					string orderByName = (from a in db.Users
										  where a.ID == jobTicketdata.CreatedBy
										  select a.FirstName + " " + a.LastName).FirstOrDefault();
					jobTicketInvoiceViewModel.OrderBy = orderByName;
					jobTicketInvoiceViewModel.ListOfBilingType = (from bt in db.FieldTicketBilingType
																  join btbm in db.BilingTypeBranchMapping on bt.BilingTypeId equals btbm.BilingTypeId
																  where bt.Status == (int)StatusEnum.Active && btbm.BranchId == jobTicketdata.BranchLocationId
																  orderby bt.BilingTypeName ascending
																  select new SelectListItem()
																  {
																	  Text = bt.BilingTypeName,
																	  Value = bt.BilingTypeId.ToString(),
																  }).ToList();
					jobTicketInvoiceViewModel.ListOfJobClassType = (from jct in db.JobClassType
																	join jctbm in db.JobClassTypeBranchMapping on jct.JobClassTypeId equals jctbm.JobClassTypeId
																	where jct.Status == (int)StatusEnum.Active && jctbm.BranchId == jobTicketdata.BranchLocationId
																	orderby jct.JobClassTypeName ascending
																	select new SelectListJTItemOption()
																	{
																		Text = jct.JobClassTypeName,
																		Value = jct.JobClassTypeId.ToString(),
																		IsTaxable = jct.TaxApplicable
																	}).ToList();
					jobTicketInvoiceViewModel.ListOfCustomer = (from c in db.Customer
																join cm in db.CityMaster on c.CityId equals cm.CityId into aa
																from cm in aa.DefaultIfEmpty()
																join sm in db.StateMaster on c.StateId equals sm.StateId into bb
																from sm in bb.DefaultIfEmpty()
																join com in db.CountryMaster on c.CountyId equals com.CountryId into cc
																from com in cc.DefaultIfEmpty()
																	//join jctbm in db.BranchLocationCustomerMapping on c.CustomerId equals jctbm.CustomerId
																where c.Status == (int)StatusEnum.Active /*&& jctbm.BranchId == jobTicketViewModel.BranchLocationId*/
																orderby c.CustomerName ascending
																select new CustomerSelectList()
																{
																	Text = c.CustomerName,
																	Value = c.CustomerId.ToString(),
																	EmailAddresss = c.Email,
																	InvoiceTypeId = c.InvoiceFileTypeId.HasValue ? Convert.ToString(c.InvoiceFileTypeId.Value) : null,
																	CustomerAddress = $"{c.Address} {cm.CityName} {sm.StateName} {com.CountryName} {c.ZipCode}",
																	PaymentTermId = c.PaymentCycleId
																}).ToList();
					jobTicketInvoiceViewModel.ListOfDepartment = (from dt in db.BranchLocation
																  where dt.Status == (int)StatusEnum.Active
																  orderby dt.BranchLocationName ascending
																  select new SelectListItem()
																  {
																	  Text = dt.BranchLocationName,
																	  Value = dt.BranchId.ToString(),
																  }).ToList();
					//SaveDoc doc = new SaveDoc();
					//jobTicketInvoiceViewModel.InvoiceDocument.Add(new JobTicketInvoiceDocumentsViewModel()
					//{
					//    IsJtInvoice = true,
					//    OriginalFileName = $"Field Ticket #{jobTicketdata.JobTicketNo}",
					//    FileName = jobTicketdata.JobTicketPdf,
					//    ImageFullPath = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(jobTicketdata.JobTicketPdf, ImageTypeEnum.JobTicketFile)
					//});
					//jobTicketInvoiceViewModel.ListOfPaymentCycle = (from pc in db.PaymentCycle
					//                                                where pc.Status == (int)StatusEnum.Active
					//                                                orderby pc.PaymentCycleName
					//                                                select new SelectListItem
					//                                                {
					//                                                    Text = pc.PaymentCycleName,
					//                                                    Value = Convert.ToString(pc.PaymentCycleId),
					//                                                }).ToList();
					jobTicketInvoiceViewModel.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>();
					jobTicketInvoiceViewModel.ListInvoiceFileType = Common.Helper.CommonMethods.GetEnumLists<InvoiceFileTypeEnum>();
					jobTicketInvoiceViewModel.InvoiceDate = DateTime.Now;
					jobTicketInvoiceViewModel.DueDate = DateTime.Now.AddDays(days);
					jobTicketInvoiceViewModel.ListOfPaymentCycle = (from dt in db.PaymentTerms
																	where dt.QuickBookId != null && dt.QuickStatus == true
																	orderby dt.name ascending
																	select new SelectListItem()
																	{
																		Text = dt.name,
																		Value = dt.id.ToString(),
																	}).ToList();
					string invoiceNo = GenerateInvoiceNo();
					jobTicketInvoiceViewModel.InvoiceNo = invoiceNo;
				}
				SaveDoc doc = new SaveDoc();
				foreach (var item in request.JobTicketId)
				{
					JobTicket jobTicket = db.JobTicket.Where(p => p.JobTicketId == item).FirstOrDefault();
					jobTicketInvoiceViewModel.InvoiceDocument.Add(new JobTicketInvoiceDocumentsViewModel()
					{

						IsJtInvoice = true,
						OriginalFileName = $"Field Ticket #{jobTicket.JobTicketNo}",
						FileName = jobTicket.JobTicketPdf,
						ImageFullPath = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(jobTicket.JobTicketPdf, ImageTypeEnum.JobTicketFile)
					});
				}

				if (jobTicketInvoiceViewModel != null)
				{
					response.Data = jobTicketInvoiceViewModel;
					response.Message = "Invoice Generated Successfully.";
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}
				var equipmentData = new List<dynamic>();
				Guid jobClassTypeId = Guid.Empty;
				if (response.Data != null)
				{
					jobClassTypeId = Guid.Parse(response.Data.JobClassTypeId.ToString());
				}
				foreach (var jobTicketId in request.JobTicketId)
				{
					if (jobClassTypeId != Guid.Empty)
					{
						using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
						{
							connection.Open();
							using (var command = new SqlCommand("GetJobTicketDetailsByJobClassType", connection))
							{
								command.CommandType = CommandType.StoredProcedure;
								command.Parameters.Add("@JobClassTypeId", SqlDbType.UniqueIdentifier).Value = jobClassTypeId;
								command.Parameters.AddWithValue("@JobTicketId", jobTicketId);
								using (var reader = command.ExecuteReader())
								{
									while (reader.Read())
									{
										equipmentData.Add(new
										{
											ItemId = reader["ItemId"],
											ItemName = reader["ItemName"],
											ItemClassId = reader["ItemClassId"],
											JobTicketId = reader["JobTicketId"],
											JobTicketNo = reader["JobTicketNo"]?.ToString(),
											JobClassTypeName = reader["JobClassTypeName"]?.ToString(),
											UOMName = reader["UnitOfMeasureName"]?.ToString(),
											JobClassTypeId = jobClassTypeId,
											ItemDescription = reader["ItemDescription"],
											UnitPrice = reader["Rate"],
											Quantity = reader["Quantity"],
											IsTaxApply = reader["IsTaxApply"],
											TaxAmount = reader["Tax"],
											Total = reader["Total"],
											ListOfItemClass = listItemsClass,
											SeviceDate = reader["ServiceDate"]
										});
									}
								}
							}
						}
					}
				}
				response.Data = new
				{
					JobTicket = response.Data,
					EquipmentDetails = equipmentData
				};
				response.Message = "Combined invoice and equipment data fetched successfully.";
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo CombineAndGenerateInvoice - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = "CombineAndGenerateInvoice failed.";
			}
			return response;
		}

		public ApiResponseModel GetMultipleCombineAndGenerateInvoice(GenerateInvoice request)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{

				List<JobTicket> approvedjobTicket = db.JobTicket.Where(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
								   && request.JobTicketId.Any(u => u == p.JobTicketId)).ToList();
				if (approvedjobTicket == null || approvedjobTicket.Count <= 0)
				{
					response.Code = (int)HttpStatusCode.BadRequest;
					response.Message = CommonString.InvalidInputValues;
					return response;
				}
				//List<long> customerIds = approvedjobTicket.Select(p => p.CustomerId).ToList();
				//long customerIdsFirstVal = customerIds.First();
				//bool IsEqual = customerIds.All(x => x == customerIdsFirstVal);
				//if (!IsEqual)
				//{
				//    response.Code = (int)HttpStatusCode.BadRequest;
				//    response.Message = $"Customer should be same on combine & Generate Invoice.";
				//    return response;
				//}
				var listItemsClass = (from dt in db.ItemClass
									  where dt.Status == (int)StatusEnum.Active
									  //&& dt.QuickBookId != null
									  orderby dt.ItemClassName ascending
									  select new SelectListItem()
									  {
										  Text = dt.ItemClassName,
										  Value = dt.ItemClassId.ToString(),
									  }).ToList();
				List<JobTicketInvoiceViewModel> jobTicketInvoiceViewModels = new List<JobTicketInvoiceViewModel>();
				SaveDoc doc = new SaveDoc();
				foreach (var item in request.JobTicketId)
				{
					decimal TaxTotal = 0;
					decimal Total = 0;
					decimal GrandTotal = 0;
					JobTicketInvoiceViewModel jobTicketInvoiceViewModel = new JobTicketInvoiceViewModel();
					if (request.InvType == (int)InvoiceFileTypeEnum.ItemDetailSummary || request.InvType == (int)InvoiceFileTypeEnum.CombinedItemSummary) //3.Itemized invoice  or //2.Grouped Items invoice
					{
						JobTicket jobTicket = db.JobTicket.Where(p => p.JobTicketId == item).FirstOrDefault();
						#region EmployeeDetail

						var jobTicketEmployeeDetail = (from jte in db.JobTicketEmployeeDetail
													   join usr in db.Employee on jte.EmployeeId equals usr.ID into aa
													   from emp in aa.DefaultIfEmpty()
													   join p in db.EmployeePayrollSetting on emp.ID equals p.EmployeeId into xx
													   from p in xx.DefaultIfEmpty()
													   join pay in db.PaySchedule on p.PayScheduleId equals pay.PayScheduleId into bb
													   from pay in bb.DefaultIfEmpty()
													   join pdr in db.PerDiemRequest on jte.PerDiemRequestId equals pdr.Id into cc
													   from pdr in cc.DefaultIfEmpty()
													   join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id into ee
													   from pds in ee.DefaultIfEmpty()
													   join l in db.MileageRequest on jte.MileageRequestId equals l.Id into ll
													   from mlr in ll.DefaultIfEmpty()
													   join g in db.MileageSetting on mlr.MileageSettingId equals g.Id into gg
													   from ms in gg.DefaultIfEmpty()
													   join d in db.EmployeeTitle on jte.EmployeeTitleId equals d.EmployeeTitleId into dd
													   from title in dd.DefaultIfEmpty()
													   join uomcv in db.UOMforCustomerAndVendor on jte.UOMforCustomerAndVendorId equals uomcv.Id
													   where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
													   join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
													   from uomt in ff.DefaultIfEmpty()
													   where jte.JobTicketId == item
													   select new JobTicketEmployeeDetailViewModel()
													   {
														   Id = jte.Id,
														   JobTicketId = jte.JobTicketId,
														   EmployeeId = jte.EmployeeId,
														   EmployeeName = emp.FirstName + ' ' + emp.LastName,
														   PerDiemName = pds.Name,
														   EmployeeTitleName = title.EmployeeTitleName,
														   Hours = jte.Hours,
														   UOMforCustomerAndVendorId = jte.UOMforCustomerAndVendorId,
														   EmployeeTitleId = jte.EmployeeTitleId == Guid.Empty && (jte.MileageRequestId == null || jte.MileageRequestId == Guid.Empty) ? jte.PerDiemRequestId : jte.EmployeeTitleId,
														   PerDiemRequestId = jte.PerDiemRequestId,
														   MileageRequestId = jte.MileageRequestId,
														   Rate = jte.Rate,
														   IsTaxApply = jte.IsTaxApply,
														   TaxAmount = jte.TaxAmount,
														   Amount = jte.Amount,
														   ChargesTypeName = uomcv.UnitOfMeasureName,
														   //MileageSettingName = jte.EmployeeTitleId == Guid.Empty && (jte.MileageRequestId == null || jte.MileageRequestId == Guid.Empty) ? pds.Name : title.EmployeeTitleName,
														   MileageSettingName = jte.MileageRequestId != null && jte.MileageRequestId != Guid.Empty ? ms.Name : (jte.EmployeeTitleId != Guid.Empty ? title.EmployeeTitleName : pds.Name),
													   }).ToList();
						if (jobTicketEmployeeDetail != null && jobTicketEmployeeDetail.Count > 0)
						{
							foreach (var i in jobTicketEmployeeDetail)
							{

								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.EmployeeId;
								JTINVDetail.ItemName = i.EmployeeName;
								JTINVDetail.ItemDescription = i.MileageSettingName;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.ChargesTypeName;
								JTINVDetail.Quantity = i.Hours;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						#region FleetDetail
						var JobTicketFleetDetailViewModels = (from jtf in db.JobTicketFleetDetail
															  join ic in db.ItemCode on jtf.FleetId equals ic.ItemCodeId into aa
															  from icn in aa.DefaultIfEmpty()
															  join ica in db.ItemCategory on icn.ItemCategoryId equals ica.ItemCategoryId into xx
															  from ica in xx.DefaultIfEmpty()
															  join uomcv in db.UOMforCustomerAndVendor on jtf.UOMforCustomerAndVendorId equals uomcv.Id into cc
															  from uomcv in cc.DefaultIfEmpty()
															  where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
															  join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
															  from uomt in ff.DefaultIfEmpty()
															  join ass in db.AssignAsset on jtf.AssignAssetId equals ass.Id into ee
															  from ass in ee.DefaultIfEmpty()
															  where jtf.JobTicketId == item
															  select new JobTicketFleetDetailViewModel()
															  {
																  Id = jtf.Id,
																  FleetId = jtf.FleetId,
																  ItemCategory = ica.ItemCategoryName,
																  FleetName = icn.ItemDescription,
																  UOMforCustomerAndVendorId = jtf.UOMforCustomerAndVendorId,
																  UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName,
																  Hours = jtf.Hours,
																  Rate = jtf.Rate,
																  IsTaxApply = jtf.IsTaxApply,
																  TaxAmount = jtf.TaxAmount,
																  MarkUpAmount = jtf.MarkUpAmount,
																  ItemClassId = icn.ItemClassId,
																  Amount = jtf.Amount,
															  }).ToList();
						if (JobTicketFleetDetailViewModels != null && JobTicketFleetDetailViewModels.Count > 0)
						{
							foreach (var i in JobTicketFleetDetailViewModels)
							{
								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.FleetId;
								JTINVDetail.ItemName = i.FleetName;
								JTINVDetail.ItemCategory = i.ItemCategory;
								JTINVDetail.ItemDescription = i.FleetName;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.UOMforCustomerAndVendorName;
								JTINVDetail.Quantity = i.Hours;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ItemClassId = i.ItemClassId;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						#region EquipmentsDetail
						var JobTicketEquipmentsDetailViewModels = (from jte in db.JobTicketEquipmentsDetail
																   join ic in db.ItemCode on jte.EquipmentId equals ic.ItemCodeId into aa
																   from icn in aa.DefaultIfEmpty()
																   join ica in db.ItemCategory on icn.ItemCategoryId equals ica.ItemCategoryId into xx
																   from ica in xx.DefaultIfEmpty()
																   join uomcv in db.UOMforCustomerAndVendor on jte.UOMforCustomerAndVendorId equals uomcv.Id into cc
																   from uomcv in cc.DefaultIfEmpty()
																   where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
																   join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
																   from uomt in ff.DefaultIfEmpty()
																   join ass in db.AssignAsset on jte.AssignAssetId equals ass.Id into ee
																   from ass in ee.DefaultIfEmpty()
																   where jte.JobTicketId == item
																   select new JobTicketEquipmentsDetailViewModel()
																   {
																	   Id = jte.Id,
																	   JobTicketId = jte.JobTicketId,
																	   EquipmentId = jte.EquipmentId,
																	   ItemCategory = ica.ItemCategoryName,
																	   EquipmentName = icn.ItemDescription,
																	   Quantity = jte.Quantity,
																	   UOMforCustomerAndVendorId = jte.UOMforCustomerAndVendorId,
																	   UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName,
																	   Rate = jte.Rate,
																	   IsTaxApply = jte.IsTaxApply,
																	   TaxAmount = jte.TaxAmount,
																	   ItemClassId = icn.ItemClassId,
																	   Amount = jte.Amount,
																   }).ToList();

						if (JobTicketEquipmentsDetailViewModels != null && JobTicketEquipmentsDetailViewModels.Count > 0)
						{
							foreach (var i in JobTicketEquipmentsDetailViewModels)
							{
								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.EquipmentId.Value;
								JTINVDetail.ItemName = i.EquipmentName;
								JTINVDetail.ItemCategory = i.ItemCategory;
								JTINVDetail.ItemDescription = i.EquipmentName;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.UOMforCustomerAndVendorName;
								JTINVDetail.Quantity = i.Quantity;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ItemClassId = i.ItemClassId;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						#region HaulDetail
						var JobTicketHaulDetailViewModels = (from jth in db.JobTicketHaulDetail
															 join ic in db.ItemCode on jth.HaulId equals ic.ItemCodeId into aa
															 from icn in aa.DefaultIfEmpty()
															 join ica in db.ItemCategory on icn.ItemCategoryId equals ica.ItemCategoryId into xx
															 from ica in xx.DefaultIfEmpty()
															 join uomcv in db.UOMforCustomerAndVendor on jth.UOMforCustomerAndVendorId equals uomcv.Id into cc
															 from uomcv in cc.DefaultIfEmpty()
															 where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
															 join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
															 from uomt in ff.DefaultIfEmpty()
															 join ass in db.AssignAsset on jth.AssignAssetId equals ass.Id into ee
															 from ass in ee.DefaultIfEmpty()
															 where jth.JobTicketId == item
															 select new JobTicketHaulDetailViewModel()
															 {
																 Id = jth.Id,
																 JobTicketId = jth.JobTicketId,
																 HaulId = jth.HaulId,
																 ItemCategory = ica.ItemCategoryName,
																 HaulName = icn.ItemDescription,
																 Quantity = jth.Quantity,
																 UOMforCustomerAndVendorId = jth.UOMforCustomerAndVendorId,
																 UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName,
																 TaxAmount = jth.TaxAmount,
																 IsTaxApply = jth.IsTaxApply,
																 ItemClassId = icn.ItemClassId,
																 Amount = jth.Amount,
															 }).ToList();
						if (JobTicketHaulDetailViewModels != null && JobTicketHaulDetailViewModels.Count > 0)
						{
							foreach (var i in JobTicketHaulDetailViewModels)
							{
								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.HaulId;
								JTINVDetail.ItemName = i.HaulName;
								JTINVDetail.ItemDescription = i.HaulName;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.ItemCategory = i.ItemCategory;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.UOMforCustomerAndVendorName;
								JTINVDetail.Quantity = i.Quantity;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ItemClassId = i.ItemClassId;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						#region ServiceDetail
						var JobTicketServiceDetailViewModels = (from jts in db.JobTicketServiceDetail
																join ic in db.ItemCode on jts.ServiceId equals ic.ItemCodeId into aa
																from icn in aa.DefaultIfEmpty()
																join ica in db.ItemCategory on icn.ItemCategoryId equals ica.ItemCategoryId into xx
																from ica in xx.DefaultIfEmpty()
																join uomcv in db.UOMforCustomerAndVendor on jts.UOMforCustomerAndVendorId equals uomcv.Id into cc
																from uomcv in cc.DefaultIfEmpty()
																where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
																join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
																from uomt in ff.DefaultIfEmpty()
																join ass in db.AssignAsset on jts.AssignAssetId equals ass.Id into ee
																from ass in ee.DefaultIfEmpty()
																where jts.JobTicketId == item
																select new JobTicketServiceDetailViewModel()
																{
																	Id = jts.Id,
																	JobTicketId = jts.JobTicketId,
																	ServiceId = jts.ServiceId,
																	ItemCategory = ica.ItemCategoryName,
																	ServiceName = icn.ItemDescription,
																	Quantity = jts.Quantity,
																	UOMforCustomerAndVendorId = jts.UOMforCustomerAndVendorId,
																	UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName,
																	Rate = jts.Rate,
																	IsTaxApply = jts.IsTaxApply,
																	TaxAmount = jts.TaxAmount,
																	ItemClassId = icn.ItemClassId,
																	Amount = jts.Amount,
																}).ToList();
						if (JobTicketServiceDetailViewModels != null && JobTicketServiceDetailViewModels.Count > 0)
						{
							foreach (var i in JobTicketServiceDetailViewModels)
							{
								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.ServiceId;
								JTINVDetail.ItemName = i.ServiceName;
								JTINVDetail.ItemDescription = i.ServiceName;
								JTINVDetail.ItemCategory = i.ItemCategory;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.UOMforCustomerAndVendorName;
								JTINVDetail.Quantity = i.Quantity;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ItemClassId = i.ItemClassId;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						#region MaterialDetail
						var JobTicketMaterialDetailViewModels = (from jtm in db.JobTicketMaterialDetail
																 join ic in db.ItemCode on jtm.MaterialId equals ic.ItemCodeId into aa
																 from icn in aa.DefaultIfEmpty()
																 join ica in db.ItemCategory on icn.ItemCategoryId equals ica.ItemCategoryId into xx
																 from ica in xx.DefaultIfEmpty()
																 join uomcv in db.UOMforCustomerAndVendor on jtm.UOMforCustomerAndVendorId equals uomcv.Id into cc
																 from uomcv in cc.DefaultIfEmpty()
																 where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
																 join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
																 from uomt in ff.DefaultIfEmpty()
																 join ass in db.AssignAsset on jtm.AssignAssetId equals ass.Id into ee
																 from ass in ee.DefaultIfEmpty()
																 where jtm.JobTicketId == item
																 select new JobTicketMaterialDetailViewModel()
																 {
																	 Id = jtm.Id,
																	 JobTicketId = jtm.JobTicketId,
																	 MaterialId = jtm.MaterialId,
																	 MaterialName = icn.ItemDescription,
																	 ItemCategory = ica.ItemCategoryName,
																	 Quantity = jtm.Quantity,
																	 UOMforCustomerAndVendorId = jtm.UOMforCustomerAndVendorId,
																	 UOMforCustomerAndVendorName = uomcv.UnitOfMeasureName,
																	 Rate = jtm.Rate,
																	 TaxAmount = jtm.TaxAmount,
																	 ItemClassId = icn.ItemClassId,
																	 IsTaxApply = jtm.IsTaxApply,
																	 Amount = jtm.Amount,
																 }).ToList();
						if (JobTicketMaterialDetailViewModels != null && JobTicketMaterialDetailViewModels.Count > 0)
						{
							foreach (var i in JobTicketMaterialDetailViewModels)
							{
								JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
								//JTINVDetail.Id = i.Id;
								JTINVDetail.UniqueId = Guid.NewGuid();
								JTINVDetail.ItemId = i.MaterialId;
								JTINVDetail.ItemName = i.MaterialName;
								JTINVDetail.ItemDescription = i.MaterialName;
								JTINVDetail.ItemCategory = i.ItemCategory;
								JTINVDetail.SeviceDate = jobTicket.JobDate;
								JTINVDetail.JobTicketId = jobTicket.JobTicketId;
								JTINVDetail.TicketNo = jobTicket.JobTicketNo;
								JTINVDetail.UOMId = i.UOMforCustomerAndVendorId;
								JTINVDetail.UOMName = i.UOMforCustomerAndVendorName;
								JTINVDetail.Quantity = i.Quantity;
								JTINVDetail.UnitPrice = i.Rate;
								//JTINVDetail.Total = i.Amount;
								JTINVDetail.Total = i.Amount - i.TaxAmount;
								JTINVDetail.Tax = i.TaxAmount;
								JTINVDetail.ItemClassId = i.ItemClassId;
								JTINVDetail.ListOfItemClass = listItemsClass;
								Total = Total + i.Rate;
								TaxTotal = TaxTotal + i.TaxAmount;
								GrandTotal = GrandTotal + i.Amount;

								jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
							}
						}
						#endregion

						if (request.InvType == (int)InvoiceFileTypeEnum.CombinedItemSummary) //2.Grouped Items invoice
						{
							// Iterate over all bundles
							var bundleList = db.Bundle.Where(r => r.ItemType == (int)BundleItemTypeEnum.Bundles && r.Status == (int)StatusEnum.Active).ToList();

							var bundleAddedItems = new List<JobTicketInvoiceDetailViewModel>();

							foreach (var bitem in bundleList)
							{
								// Get the items that belong to this bundle
								var bundleItems = db.BundleItemMapping.Where(r => r.BundleId == bitem.Id).ToList();

								// If the bundle contains at least 1 item, proceed
								if (bundleItems.Count > 0)
								{
									// List to hold matched items from the invoice
									var matchedItems = new List<JobTicketInvoiceDetailViewModel>();

									var AllBundleItemsMatched = true;
									foreach (var bitems in bundleItems)
									{
										var matcheditem = jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.FirstOrDefault(r => r.ItemId == bitems.ItemCodeId && !bundleAddedItems.Any(x => x.UniqueId == r.UniqueId));
										if (matcheditem == null)
										{
											AllBundleItemsMatched = false;
											break;
										}
										else
										{
											matcheditem.IsBundleItem = true;
											matchedItems.Add(matcheditem);
										}
									}

									if (!AllBundleItemsMatched)
									{
										continue;
									}
									else
									{
										// Check if all matched items have the same ServiceDate
										var allItemsHaveSameServiceDate = matchedItems.All(m => m.SeviceDate == matchedItems[0].SeviceDate);

										if (allItemsHaveSameServiceDate)
										{
											// Create the bundle line item
											var bundleLineItem = new JobTicketInvoiceDetailViewModel
											{
												Id = Guid.NewGuid(), // Generate a new GUID for the bundle item
												JobTicketInvoiceId = matchedItems[0].JobTicketInvoiceId, // Use the same JobTicketInvoiceId as the first matched item
												ItemId = bitem.Id, // Bundle's ItemId
												ItemName = bitem.BundleName, // Bundle name
												ItemDescription = !string.IsNullOrWhiteSpace(bitem.SalesDescription) ? bitem.SalesDescription : bitem.BundleName, //bitem.SalesDescription, // Bundle description
												ItemCategory = string.Empty, // Item category from the first matched item
												Quantity = 1, // Set to 1 since it's a bundle
												UnitPrice = matchedItems.Sum(m => m.Total), // Sum of the unit prices of the matched items
												Total = matchedItems.Sum(m => m.Total), // Sum of the totals of the matched items
												Tax = 0, // Sum of the tax of the matched items
												IsTaxApply = false, // Assume same tax application for the bundle
												ItemClass = string.Empty, // Mark as bundle
												ItemClassId = null, // Use ItemClassId from the first matched item
												SeviceDate = matchedItems[0].SeviceDate, // Use the ServiceDate from the first matched item
												JobTicketId = matchedItems[0].JobTicketId,
												TicketNo = matchedItems[0].TicketNo,
												SKU = bitem.Sku,
											};

											foreach (var matchedItem in matchedItems)
											{
												bundleAddedItems.Add(matchedItem);
												//jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Remove(matchedItem);

												// Check if the matched item satisfies the condition for a match
												var matchedDetail = jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.FirstOrDefault(detail => detail.ItemId == matchedItem.ItemId); // Replace SomeProperty with the condition to match
												if (matchedDetail != null)
												{
													matchedDetail.IsBundleItem = true; // Assuming there is a boolean IsMatched property
																					   // Set the id, assuming matchedItem has an Id property
													matchedDetail.BundleId = bundleLineItem.Id; // Assuming you have a MatchedItemId property to store the id
												}
											}
											// Add the new bundle line item to the list
											jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(bundleLineItem);
										}
									}
								}
							}
						}
					}
					else if (request.InvType == (int)InvoiceFileTypeEnum.FieldTicketSummary) //1.Ticket Overview invoice
					{
						JobTicket jobTicket = db.JobTicket.FirstOrDefault(p => p.JobTicketId == item);

						JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
						JTINVDetail.ItemId = Guid.Empty;
						JTINVDetail.ItemName = string.Empty;
						JTINVDetail.ItemDescription = jobTicket.JobTicketNo + " " + jobTicket.Description;
						JTINVDetail.SeviceDate = jobTicket.JobDate;
						JTINVDetail.JobTicketId = jobTicket.JobTicketId;
						JTINVDetail.TicketNo = jobTicket.JobTicketNo;
						JTINVDetail.UOMId = null;
						JTINVDetail.UOMName = string.Empty;
						JTINVDetail.Quantity = 1;
						JTINVDetail.UnitPrice = jobTicket.TotalJobTicketAmount;
						JTINVDetail.Total = jobTicket.TotalJobTicketAmount;
						JTINVDetail.Tax = jobTicket.TotalJobTicketTax;

						Total = Total + jobTicket.TotalJobTicketAmount;
						TaxTotal = TaxTotal + jobTicket.TotalJobTicketTax;
						GrandTotal = GrandTotal + jobTicket.TotalJobTicketAmount;

						jobTicketInvoiceViewModel.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
					}

					JobTicket jobTicketdata = db.JobTicket.Where(p => p.JobTicketId == item).FirstOrDefault();
					if (jobTicketdata != null)
					{
						List<SelectListItem> yesNoList = new List<SelectListItem>
					{
						new SelectListItem{ Text="Yes", Value ="true" },
						new SelectListItem{ Text="No", Value = "false" },
					};
						jobTicketInvoiceViewModel.CustomerId = jobTicketdata.CustomerId;
						var customer = db.Customer.Where(p => p.CustomerId == jobTicketdata.CustomerId && p.Status != (int)StatusEnum.Deleted).FirstOrDefault();
						int days = 0;
						if (customer.PaymentCycleId != null)
						{
							int? termsName = db.PaymentTerms.Where(p => p.id == customer.PaymentCycleId).Select(p => p.netDue)?.FirstOrDefault();
							if (termsName != null)
								days = termsName.Value;
						}
						jobTicketInvoiceViewModel.CustomerEmail = customer.Email;
						jobTicketInvoiceViewModel.PaymentCycleId = customer.PaymentCycleId;
						jobTicketInvoiceViewModel.InvoiceFileType = request.InvType;  //customer.InvoiceFileTypeId.HasValue ? customer.InvoiceFileTypeId.Value : 0;
						jobTicketInvoiceViewModel.BillingAddress = customer.Address;
						jobTicketInvoiceViewModel.AFE = jobTicketdata.AFENumber;
						jobTicketInvoiceViewModel.Lease = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == jobTicketdata.LeaseLocationId)?.LeaseLocationName;
						jobTicketInvoiceViewModel.SubTotal = GrandTotal - TaxTotal;
						//jobTicketInvoiceViewModel.Total = Total;
						jobTicketInvoiceViewModel.Total = GrandTotal;
						jobTicketInvoiceViewModel.TaxTotal = TaxTotal;
						jobTicketInvoiceViewModel.GrandTotal = GrandTotal;
						jobTicketInvoiceViewModel.BilingTypeId = jobTicketdata.BillingTypeId;
						jobTicketInvoiceViewModel.JobTicketNos = jobTicketdata.JobTicketNo;
						jobTicketInvoiceViewModel.JobClassTypeId = jobTicketdata.JobClassTypeId;
						jobTicketInvoiceViewModel.ListOfFactored = yesNoList;
						jobTicketInvoiceViewModel.DepertmentId = jobTicketdata.BranchLocationId;
						jobTicketInvoiceViewModel.DocNumber = "?????";
						string orderByName = (from a in db.Users
											  where a.ID == jobTicketdata.CreatedBy
											  select a.FirstName + " " + a.LastName).FirstOrDefault();
						jobTicketInvoiceViewModel.OrderBy = orderByName;

						jobTicketInvoiceViewModel.InvoiceDocument.Add(new JobTicketInvoiceDocumentsViewModel()
						{
							IsJtInvoice = true,
							OriginalFileName = $"Field Ticket #{jobTicketdata.JobTicketNo}",
							FileName = jobTicketdata.JobTicketPdf,
							ImageFullPath = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(jobTicketdata.JobTicketPdf, ImageTypeEnum.JobTicketFile)
						});
						jobTicketInvoiceViewModel.ListOfBilingType = (from bt in db.FieldTicketBilingType
																	  join btbm in db.BilingTypeBranchMapping on bt.BilingTypeId equals btbm.BilingTypeId
																	  where bt.Status == (int)StatusEnum.Active && btbm.BranchId == jobTicketdata.BranchLocationId
																	  orderby bt.BilingTypeName ascending
																	  select new SelectListItem()
																	  {
																		  Text = bt.BilingTypeName,
																		  Value = bt.BilingTypeId.ToString(),
																	  }).ToList();
						jobTicketInvoiceViewModel.ListOfJobClassType = (from jct in db.JobClassType
																		join jctbm in db.JobClassTypeBranchMapping on jct.JobClassTypeId equals jctbm.JobClassTypeId
																		where jct.Status == (int)StatusEnum.Active && jctbm.BranchId == jobTicketdata.BranchLocationId
																		orderby jct.JobClassTypeName ascending
																		select new SelectListJTItemOption()
																		{
																			Text = jct.JobClassTypeName,
																			Value = jct.JobClassTypeId.ToString(),
																			IsTaxable = jct.TaxApplicable
																		}).ToList();
						jobTicketInvoiceViewModel.ListOfCustomer = (from c in db.Customer
																	join cm in db.CityMaster on c.CityId equals cm.CityId into aa
																	from cm in aa.DefaultIfEmpty()
																	join sm in db.StateMaster on c.StateId equals sm.StateId into bb
																	from sm in bb.DefaultIfEmpty()
																	join com in db.CountryMaster on c.CountyId equals com.CountryId into cc
																	from com in cc.DefaultIfEmpty()
																		//join jctbm in db.BranchLocationCustomerMapping on c.CustomerId equals jctbm.CustomerId
																	where c.Status == (int)StatusEnum.Active /*&& jctbm.BranchId == jobTicketViewModel.BranchLocationId*/
																	orderby c.CustomerName ascending
																	select new CustomerSelectList()
																	{
																		Text = c.CustomerName,
																		Value = c.CustomerId.ToString(),
																		EmailAddresss = c.Email,
																		InvoiceTypeId = c.InvoiceFileTypeId.HasValue ? Convert.ToString(c.InvoiceFileTypeId.Value) : null,
																		CustomerAddress = $"{c.Address} {cm.CityName} {sm.StateName} {com.CountryName} {c.ZipCode}",
																		PaymentTermId = c.PaymentCycleId
																	}).ToList();
						jobTicketInvoiceViewModel.ListOfDepartment = (from dt in db.BranchLocation
																	  where dt.Status == (int)StatusEnum.Active
																	  orderby dt.BranchLocationName ascending
																	  select new SelectListItem()
																	  {
																		  Text = dt.BranchLocationName,
																		  Value = dt.BranchId.ToString(),
																	  }).ToList();
						//jobTicketInvoiceViewModel.ListOfPaymentCycle = (from pc in db.PaymentCycle
						//                                                where pc.Status == (int)StatusEnum.Active
						//                                                orderby pc.PaymentCycleName
						//                                                select new SelectListItem
						//                                                {
						//                                                    Text = pc.PaymentCycleName,
						//                                                    Value = Convert.ToString(pc.PaymentCycleId),
						//                                                }).ToList();
						jobTicketInvoiceViewModel.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>();
						jobTicketInvoiceViewModel.ListInvoiceFileType = Common.Helper.CommonMethods.GetEnumLists<InvoiceFileTypeEnum>();
						jobTicketInvoiceViewModel.InvoiceDate = DateTime.Now;
						jobTicketInvoiceViewModel.DueDate = DateTime.Now.AddDays(days);
						jobTicketInvoiceViewModel.ListOfPaymentCycle = (from dt in db.PaymentTerms
																		where dt.QuickBookId != null && dt.QuickStatus == true
																		orderby dt.name ascending
																		select new SelectListItem()
																		{
																			Text = dt.name,
																			Value = dt.id.ToString(),
																		}).ToList();
						string invoiceNo = GenerateInvoiceNo();
						jobTicketInvoiceViewModel.InvoiceNo = invoiceNo;
					}

					jobTicketInvoiceViewModels.Add(jobTicketInvoiceViewModel);
				}


				if (jobTicketInvoiceViewModels != null)
				{
					response.Data = jobTicketInvoiceViewModels;
					response.Message = "Invoice Generated Successfully.";
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}

				Guid jobClassTypeId = Guid.Empty;
				string jobTicketId = string.Empty;
				if (response.Data is IEnumerable<dynamic> jobTicketList)
				{
					var firstTicket = jobTicketList.FirstOrDefault();
					if (firstTicket?.JobClassTypeId != null)
					{
						jobTicketId = firstTicket.JobTicketInvoiceDetailViewModels[0].JobTicketId.ToString();
						jobClassTypeId = Guid.Parse(firstTicket.JobClassTypeId.ToString());
					}
				}

				if (jobClassTypeId != Guid.Empty)
				{
					var equipmentData = new List<dynamic>();
					using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
					{
						connection.Open();
						using (var command = new SqlCommand("GetJobTicketDetailsByJobClassType", connection))
						{
							command.CommandType = CommandType.StoredProcedure;
							command.Parameters.Add("@JobClassTypeId", SqlDbType.UniqueIdentifier).Value = jobClassTypeId;
							command.Parameters.AddWithValue("@JobTicketId", jobTicketId);
							using (var reader = command.ExecuteReader())
							{
								while (reader.Read())
								{
									equipmentData.Add(new
									{
										ItemId = reader["ItemId"],
										ItemName = reader["ItemName"],
										ItemClassId = reader["ItemClassId"],
										JobTicketId = reader["JobTicketId"],
										JobTicketNo = reader["JobTicketNo"]?.ToString(),
										JobClassTypeName = reader["JobClassTypeName"]?.ToString(),
										UOMName = reader["UnitOfMeasureName"]?.ToString(),
										JobClassTypeId = jobClassTypeId,
										ItemDescription = reader["ItemDescription"],
										UnitPrice = reader["Rate"],
										Quantity = reader["Quantity"],
										IsTaxApply = reader["IsTaxApply"],
										TaxAmount = reader["Tax"],
										Total = reader["Total"],
										ListOfItemClass = listItemsClass,
										SeviceDate = reader["ServiceDate"]
									});
								}
							}
						}
					}

					// Merge both results into one object
					response.Data = new
					{
						JobTickets = response.Data,
						EquipmentDetails = equipmentData
					};
					response.Message = "Combined invoice and equipment data fetched successfully.";
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo CombineAndGenerateInvoice - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = "CombineAndGenerateInvoice failed.";
			}
			return response;
		}

		public bool IsDuplicateCombineAndGenerateInvoice(Guid id, string invoiceNo)
		{
			try
			{
				bool Isdup = false;
				if (id != Guid.Empty)
					Isdup = db.JobTicketInvoice.Any(p => p.InvoiceNo == invoiceNo && p.Id != id && p.QuickBookInvoiceId == null);
				else
					Isdup = db.JobTicketInvoice.Any(p => p.InvoiceNo == invoiceNo);
				return Isdup;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo IsDuplicateCombineAndGenerateInvoice - {ex}");
				return false;
			}
		}
		public async Task<ApiResponseModel> CombineAndGenerateInvoiceSave(JobTicketInvoiceViewModel request, string changesMadeBy)
		{
			var PrintFileName = Guid.NewGuid();
			var PrintWithTicketFileName = Guid.NewGuid();
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				SaveDoc doc = new SaveDoc();
				JobTicketInvoice jobTicketInvoice;
				if (request.Id != Guid.Empty)//Update
				{
					jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == request.Id);

					// Delete old invoice pdf file
					List<string> deletedlist = new List<string>();
					if (!string.IsNullOrEmpty(jobTicketInvoice.PrintFileName))
						deletedlist.Add(jobTicketInvoice.PrintFileName);

					if (!string.IsNullOrEmpty(jobTicketInvoice.PrintWithTicketFileName))
						deletedlist.Add(jobTicketInvoice.PrintWithTicketFileName);

					if (deletedlist.Count() > 0)
						doc.DeleteImages(deletedlist, ImageTypeEnum.FTInvoicePDF, _hostEnvironment);

					var oldPurchaseOrderDocumentList = db.JobTicketInvoiceDocuments.Where(p => p.InvoiceId == request.Id);
					var newDetailsDocIds = request.InvoiceDocument.Select(p => p.DocumentId).ToList();
					var deleteInvoiceDocumentList = oldPurchaseOrderDocumentList.Where(p => !newDetailsDocIds.Any(u => u == p.DocumentId)).ToList();
					if (deleteInvoiceDocumentList != null && deleteInvoiceDocumentList.Count > 0)
					{
						List<string> deletedlistinv = new List<string>();
						foreach (var item in deleteInvoiceDocumentList.Where(p => Convert.ToBoolean(p.IsCustomerSigned) != true))
						{
							deletedlistinv.Add(item.FileName);
						}
						doc.DeleteImages(deletedlistinv, ImageTypeEnum.JobTicketInvoiceDocument, _hostEnvironment);

						db.JobTicketInvoiceDocuments.RemoveRange(deleteInvoiceDocumentList);
						db.SaveChanges();
					}


					foreach (JobTicketInvoiceDocumentsViewModel item in request.InvoiceDocument)
					{
						if (item.file != null && item.file.Length > 0)
						{
							MemoryStream ms = new MemoryStream();
							item.file.CopyTo(ms);
							byte[] fileBytes = ms.ToArray();
							string base64 = Convert.ToBase64String(fileBytes);
							item.ImageBase64 = base64;
							ms.Dispose();

							#region Save New Image
							string name = Guid.NewGuid().ToString();
							string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.JobTicketInvoiceDocument, name, _hostEnvironment, ImageSendType.Base64);
							#endregion
							var invoiceDocument = new JobTicketInvoiceDocuments
							{
								InvoiceId = request.Id,
								FileName = savedImageName,
								OriginalFileName = item.file.FileName,
								IsAttachToEmail = item.IsAttachToEmail
							};
							db.JobTicketInvoiceDocuments.Add(invoiceDocument);
						}
						else
						{
							var document = db.JobTicketInvoiceDocuments.FirstOrDefault(p => p.DocumentId == item.DocumentId);
							if (document != null)
							{
								document.IsAttachToEmail = item.IsAttachToEmail;
							}
							db.JobTicketInvoiceDocuments.Update(document);
						}
						db.SaveChanges();
					}

					jobTicketInvoice.UpdatedBy = request.UpdatedBy;
					jobTicketInvoice.UpdatedDate = request.UpdatedDate;
					db.Entry(jobTicketInvoice).State = EntityState.Modified;
				}
				else //Insert
				{
					string invoiceNo = GenerateInvoiceNo();
					jobTicketInvoice = new JobTicketInvoice
					{
						Id = Guid.NewGuid(),
						CreatedBy = request.CreatedBy,
						CreatedDate = request.CreatedDate,
						PaymentStatus = (int)InvoicePaidStatusEnum.Pending,
						Balance = request.GrandTotal,
						InvoiceNo = invoiceNo
					};
					db.JobTicketInvoice.Add(jobTicketInvoice);


					foreach (JobTicketInvoiceDocumentsViewModel item in request.InvoiceDocument)
					{
						if (item.file != null)
						{
							MemoryStream ms = new MemoryStream();
							item.file.CopyTo(ms);
							byte[] fileBytes = ms.ToArray();
							string base64 = Convert.ToBase64String(fileBytes);
							item.ImageBase64 = base64;
							ms.Dispose();

							string name = Guid.NewGuid().ToString();
							string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.JobTicketInvoiceDocument, name, _hostEnvironment, ImageSendType.Base64);

							JobTicketInvoiceDocuments jobTicketInvoiceDocuments = new JobTicketInvoiceDocuments()
							{
								InvoiceId = jobTicketInvoice.Id,
								FileName = savedImageName,
								OriginalFileName = item.file.FileName,
								IsAttachToEmail = item.IsAttachToEmail
							};
							db.JobTicketInvoiceDocuments.Add(jobTicketInvoiceDocuments);
						}
						else
						{
							if (!string.IsNullOrEmpty(item.FileName))
							{
								string base64 = doc.ConvertImageUrlToBase64img(_configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(item.FileName, ImageTypeEnum.JobTicketFile));
								if (!string.IsNullOrWhiteSpace(base64))
								{
									string name = Guid.NewGuid().ToString();
									string savedImageName = doc.SaveImage(base64, ImageTypeEnum.JobTicketInvoiceDocument, name, _hostEnvironment, ImageSendType.Base64);

									JobTicketInvoiceDocuments jobTicketInvoiceDocuments = new JobTicketInvoiceDocuments()
									{
										InvoiceId = jobTicketInvoice.Id,
										FileName = savedImageName,
										OriginalFileName = item.OriginalFileName,
										IsAttachToEmail = item.IsAttachToEmail
									};
									db.JobTicketInvoiceDocuments.Add(jobTicketInvoiceDocuments);
								}
							}
						}
					}
				}
				jobTicketInvoice.CustomerId = request.CustomerId;
				jobTicketInvoice.CustomerEmail = request.CustomerEmail;
				jobTicketInvoice.BillingAddress = request.BillingAddress;
				jobTicketInvoice.PaymentCycleId = request.PaymentCycleId;
				jobTicketInvoice.InvoiceNo = request.InvoiceNo;
				jobTicketInvoice.InvoiceDate = request.InvoiceDate;
				jobTicketInvoice.DueDate = request.DueDate;
				jobTicketInvoice.SubTotal = request.SubTotal;
				jobTicketInvoice.TaxTotal = request.TaxTotal;
				jobTicketInvoice.Total = request.Total;
				jobTicketInvoice.GrandTotal = request.GrandTotal;
				jobTicketInvoice.DiscountType = request.DiscountType;
				jobTicketInvoice.Discount = request.Discount;
				jobTicketInvoice.IsStandalone = request.IsStandalone;
				jobTicketInvoice.InvoiceFileType = request.InvoiceFileType;
				if (jobTicketInvoice.IsCustomerSigned == null || jobTicketInvoice.IsCustomerSigned == false)
				{
					jobTicketInvoice.PrintFileName = "";
					jobTicketInvoice.PrintWithTicketFileName = "";
				}
				//jobTicketInvoice.PrintFileName = request.InvoiceFileType == 0 ? "" : PrintFileName.ToString() + ".pdf";

				jobTicketInvoice.IsQuickBookInvoice = true;
				jobTicketInvoice.DocNumber = request.DocNumber;
				//if (request.IsStandalone == false)
				//{
				//    jobTicketInvoice.PrintWithTicketFileName = request.InvoiceFileType == 0 ? "" : PrintWithTicketFileName.ToString() + ".pdf";
				//}
				//else
				//{
				//    jobTicketInvoice.PrintWithTicketFileName = "";
				//}
				jobTicketInvoice.Description = request.Description;
				jobTicketInvoice.CustomerNote = request.CustomerNote;
				jobTicketInvoice.SalesTaxId = request.SalesTaxId;
				jobTicketInvoice.SalesTaxAmount = request.SalesTaxAmount;
				jobTicketInvoice.SalesTaxPercentage = request.SalesTaxPercentage;

				if (!request.IsSaveAndSend)
					jobTicketInvoice.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

				jobTicketInvoice.OrderBy = request.OrderBy;
				jobTicketInvoice.Lease = request.Lease;
				jobTicketInvoice.AFE = request.AFE;
				jobTicketInvoice.DepertmentId = request.DepertmentId;
				jobTicketInvoice.EnteredInOT = request.EnteredInOT;
				jobTicketInvoice.EnteredInOI = request.EnteredInOI;
				jobTicketInvoice.EmailedToCustomer = request.EmailedToCustomer;
				jobTicketInvoice.ApprovedInOI = request.ApprovedInOI;
				jobTicketInvoice.ApprovedInOT = request.ApprovedInOT;
				jobTicketInvoice.EmailedToAP = request.EmailedToAP;
				jobTicketInvoice.OrderByLableText = request.OrderByLableText;
				jobTicketInvoice.LeaseLableText = request.LeaseLableText;
				jobTicketInvoice.AFELableText = request.AFELableText;
				jobTicketInvoice.BilingTypeId = request.BilingTypeId;
				jobTicketInvoice.JobTicketNos = request.JobTicketNos;
				jobTicketInvoice.JobClassTypeId = request.JobClassTypeId;
				jobTicketInvoice.Factored = request.Factored;
				jobTicketInvoice.EmailSendDate = request.EmailedToCustomer;
				db.SaveChanges();

				if (request.Id == Guid.Empty)
				{
					SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
					seriesNo.CustomerInvoiceNo = request.InvoiceNo;
					db.Entry(seriesNo).State = EntityState.Modified;
					db.SaveChanges();
				}

				List<JobTicketInvoiceDetail> jobTicketInvoiceDetail = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id).ToList();
				if (jobTicketInvoiceDetail != null)
				{
					db.JobTicketInvoiceDetail.RemoveRange(jobTicketInvoiceDetail);
					db.SaveChanges();
				}
				if (request.JobTicketInvoiceDetailViewModels != null && request.JobTicketInvoiceDetailViewModels.Count > 0)
				{
					int i = 1;
					foreach (var item in request.JobTicketInvoiceDetailViewModels)
					{
						JobTicketInvoiceDetail invDetail = new JobTicketInvoiceDetail();
						invDetail.Id = item.Id != Guid.Empty ? item.Id : Guid.NewGuid();
						invDetail.JobTicketInvoiceId = jobTicketInvoice.Id;
						invDetail.ItemId = item.ItemId;
						invDetail.LineNum = i;
						invDetail.ItemName = item.ItemName == null ? string.Empty : item.ItemName;
						invDetail.ItemDescription = item.ItemDescription != null ? item.ItemDescription.Trim() : null;
						invDetail.SeviceDate = item.SeviceDate;
						invDetail.JobTicketId = item.JobTicketId;
						invDetail.TicketNo = item.TicketNo;
						invDetail.UOMId = item.UOMId;
						invDetail.UOMName = item.UOMName ?? string.Empty.Trim();
						invDetail.Quantity = item.Quantity;
						invDetail.UnitPrice = item.UnitPrice;
						invDetail.Total = item.Total;
						invDetail.Tax = item.Tax;
						invDetail.IsTaxApply = item.IsTaxApply;
						invDetail.SKU = item.SKU;
						invDetail.JobClassTypeId = item.ItemClassId;
						invDetail.ParentItemId = item.BundleId;
						invDetail.IsBundleItem = item.IsBundleItem;
						db.JobTicketInvoiceDetail.Add(invDetail);
						i++;
						db.SaveChanges();
					}
				}

				// When Inovice Approved Then SYNC TO QUICKBOOK

				////bool IsSyncWithQuickbook = false;
				//////IsSyncWithQuickbook = !string.IsNullOrEmpty(_configuration.GetSection("SyncSoloDataToQuickBook").Value) ?
				//////bool.Parse(_configuration.GetSection("SyncSoloDataToQuickBook").Value) : false;
				////string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbInvoice")?.Value;
				////IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
				////                        bool.Parse(SyncInvoice) : false;
				////if (IsSyncWithQuickbook)
				////{
				////    _quickbookRepository.SyncInvoice(jobTicketInvoice.Id);
				////    //if (request.Id == null || request.Id == Guid.Empty)
				////    //{
				////    //    //_quickbookRepository.SyncInvoice(jobTicketInvoice.Id);
				////    //    BackgroundJob.Enqueue(() => SyncInvoice(jobTicketInvoice.Id));
				////    //}
				////}

				// Approval Request //
				if (request.IsSaveAndSend != true && request.IsStandalone == true)
				{
					_CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.StandAloneInvoiceApproval, jobTicketInvoice.Id.ToString(), request.Id != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.Id == Guid.Empty ? false : true);
				}
				else if (request.IsSaveAndSend != true)
				{
					_CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.InvoiceApproval, jobTicketInvoice.Id.ToString(), request.Id != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.Id == Guid.Empty ? false : true);
				}

				FieldTicketSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new FieldTicketSummaryInvoiceModelViewModelData();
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
				#region Old Code
				// PDF Generate File Type
				//if (request.InvoiceFileType != 0)
				//{
				//    string htmlFileContent = string.Empty;
				//    string ISwithFThtmlFileContent = string.Empty;

				//    StringBuilder FTHtml = new StringBuilder();
				//    SaveDoc docs = new SaveDoc();
				//    var LogoImagename = ftsummaryinvoicedata.CompanyDetail.LogoImageUrl;
				//    var compurl = LogoImagename != null ? _configuration.GetSection("BaseAPIURL").Value + "" + docs.GetImageURL(LogoImagename, ImageTypeEnum.CompanyProfileLogo) : _configuration.GetSection("WebBaseUrl").Value + "" + "/images/NoImage103x52.png";
				//    if (!string.IsNullOrEmpty(compurl))
				//        compurl = CommonMethods.ImageUrlToBase64(compurl).Result;

				//    //Field Ticket Summary
				//    if (request.InvoiceFileType == (int)InvoiceFileTypeEnum.FieldTicketSummary)
				//    {
				//        ftsummaryinvoicedata = FieldTicketSummary(jobTicketInvoice.Id);

				//        // PDF 1 Start
				//        string TemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceSummary.html");

				//        using (System.IO.StreamReader file = new System.IO.StreamReader(TemplatesPath))
				//            htmlFileContent = file.ReadToEnd();

				//        htmlFileContent = htmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

				//        htmlFileContent = htmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);


				//        htmlFileContent = htmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
				//        htmlFileContent = htmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
				//        htmlFileContent = htmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
				//        htmlFileContent = htmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
				//        htmlFileContent = htmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
				//        htmlFileContent = htmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
				//        htmlFileContent = htmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
				//        htmlFileContent = htmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
				//        htmlFileContent = htmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);


				//        htmlFileContent = htmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
				//        htmlFileContent = htmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
				//        htmlFileContent = htmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

				//        htmlFileContent = htmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
				//        htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
				//        htmlFileContent = htmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

				//        StringBuilder tblItem = new StringBuilder();

				//        foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
				//        {
				//            tblItem.Append("<tbody>");
				//            tblItem.Append("<tr style='border:1px solid #000000;vertical-align:top;'>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
				//            if (item.ServiceDate != null)
				//            {
				//                tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
				//            }
				//            else
				//            {
				//                tblItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
				//            }
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
				//            tblItem.Append("</tr>");
				//            tblItem.Append("</tbody>");
				//        }

				//        htmlFileContent = htmlFileContent.Replace("{tbody}", tblItem.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

				//        // PDF 1 End

				//        // PDF 2 Start with FT 

				//        if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
				//        {
				//            string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceSummaryWithFT.html");

				//            using (System.IO.StreamReader file = new System.IO.StreamReader(ISwithFTTemplatesPath))
				//                ISwithFThtmlFileContent = file.ReadToEnd();

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

				//            StringBuilder tblFTItem = new StringBuilder();

				//            foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
				//            {
				//                tblFTItem.Append("<tbody>");
				//                tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
				//                tblFTItem.Append("</tr>");
				//                tblFTItem.Append("</tbody>");
				//            }

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

				//            FTHtml.Append(ISwithFThtmlFileContent);

				//            FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);

				//            // PDF 2 Start END FT 
				//        }

				//    } //Combined Item Summary
				//    else if (request.InvoiceFileType == (int)InvoiceFileTypeEnum.CombinedItemSummary)
				//    {
				//        ftsummaryinvoicedata = CombinedItemSummary(jobTicketInvoice.Id);


				//        // PDF 1 Start
				//        string TemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemSummary.html");

				//        using (System.IO.StreamReader file = new System.IO.StreamReader(TemplatesPath))
				//            htmlFileContent = file.ReadToEnd();

				//        htmlFileContent = htmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

				//        htmlFileContent = htmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

				//        htmlFileContent = htmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
				//        htmlFileContent = htmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
				//        htmlFileContent = htmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
				//        htmlFileContent = htmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
				//        htmlFileContent = htmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
				//        htmlFileContent = htmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
				//        htmlFileContent = htmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
				//        htmlFileContent = htmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
				//        htmlFileContent = htmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

				//        htmlFileContent = htmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
				//        htmlFileContent = htmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
				//        htmlFileContent = htmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

				//        htmlFileContent = htmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
				//        htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
				//        htmlFileContent = htmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

				//        StringBuilder tblItem = new StringBuilder();

				//        foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
				//        {
				//            tblItem.Append("<tbody>");
				//            tblItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
				//            tblItem.Append("</tr>");
				//            tblItem.Append("</tbody>");
				//        }

				//        htmlFileContent = htmlFileContent.Replace("{tbody}", tblItem.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

				//        // PDF 1 End

				//        // PDF 2 Start with FT 
				//        if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
				//        {
				//            string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemSummaryWithFT.html");

				//            using (System.IO.StreamReader file = new System.IO.StreamReader(ISwithFTTemplatesPath))
				//                ISwithFThtmlFileContent = file.ReadToEnd();

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

				//            StringBuilder tblFTItem = new StringBuilder();

				//            foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
				//            {
				//                tblFTItem.Append("<tbody>");
				//                tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
				//                tblFTItem.Append("</tr>");
				//                tblFTItem.Append("</tbody>");
				//            }

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

				//            FTHtml.Append(ISwithFThtmlFileContent);

				//            FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);
				//        }

				//    } //Item Detail Summary
				//    else if (request.InvoiceFileType == (int)InvoiceFileTypeEnum.ItemDetailSummary)
				//    {
				//        ftsummaryinvoicedata = ItemDetailSummary(jobTicketInvoice.Id);

				//        // PDF 1 Start
				//        string TemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemDetailSummary.html");

				//        using (System.IO.StreamReader file = new System.IO.StreamReader(TemplatesPath))
				//            htmlFileContent = file.ReadToEnd();

				//        htmlFileContent = htmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

				//        htmlFileContent = htmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
				//        htmlFileContent = htmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

				//        htmlFileContent = htmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
				//        htmlFileContent = htmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
				//        htmlFileContent = htmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
				//        htmlFileContent = htmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
				//        htmlFileContent = htmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
				//        htmlFileContent = htmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
				//        htmlFileContent = htmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
				//        htmlFileContent = htmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
				//        htmlFileContent = htmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

				//        htmlFileContent = htmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
				//        htmlFileContent = htmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
				//        htmlFileContent = htmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

				//        htmlFileContent = htmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
				//        htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
				//        htmlFileContent = htmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

				//        StringBuilder tblItem = new StringBuilder();

				//        foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
				//        {
				//            tblItem.Append("<tbody>");
				//            tblItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
				//            if (item.ServiceDate != null)
				//            {
				//                tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
				//            }
				//            else
				//            {
				//                tblItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
				//            }
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
				//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
				//            tblItem.Append("</tr>");
				//            tblItem.Append("</tbody>");
				//        }

				//        htmlFileContent = htmlFileContent.Replace("{tbody}", tblItem.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
				//        htmlFileContent = htmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

				//        // PDF 1 End

				//        if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
				//        {
				//            // PDF 2 Start with FT 
				//            string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemDetailSummaryWithFT.html");

				//            using (System.IO.StreamReader file = new System.IO.StreamReader(ISwithFTTemplatesPath))
				//                ISwithFThtmlFileContent = file.ReadToEnd();

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);


				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

				//            StringBuilder tblFTItem = new StringBuilder();

				//            foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
				//            {
				//                tblFTItem.Append("<tbody>");
				//                tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
				//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
				//                tblFTItem.Append("</tr>");
				//                tblFTItem.Append("</tbody>");
				//            }

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

				//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

				//            FTHtml.Append(ISwithFThtmlFileContent);

				//            FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);
				//        }
				//    }

				//    await OnlyInvociePDF(htmlFileContent, PrintFileName);

				//    if (request.IsStandalone == false)
				//    {
				//        await InvoicePDFwithJT(FTHtml.ToString(), PrintWithTicketFileName);
				//    }
				//}
				#endregion

				if (request.IsSaveAndSend)
				{
					string term = db.PaymentTerms.FirstOrDefault(p => p.id == jobTicketInvoice.PaymentCycleId)?.name;
					string invoiceStatus = "Pending";
					if (jobTicketInvoice.PaymentStatus.HasValue)
					{
						if (jobTicketInvoice.PaymentStatus.Value == (int)InvoicePaidStatusEnum.Pending)
							invoiceStatus = CommonString.Pending;
						else if (jobTicketInvoice.PaymentStatus.Value == (int)InvoicePaidStatusEnum.Paid)
							invoiceStatus = CommonString.Paid;
						else if (jobTicketInvoice.PaymentStatus.Value == (int)InvoicePaidStatusEnum.PartiallyPaid)
							invoiceStatus = CommonString.PartiallyPaid;
					}
					var customerNmae = db.Customer.FirstOrDefault(p => p.CustomerId == request.CustomerId).CustomerName;
					var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\JobTicketInvoiceCustomer.html";
					string readdata = File.ReadAllText(path);
					var body = readdata.Replace("{{CustomerName}}", customerNmae);
					body = body.Replace("{{InvoiceDate}}", request.InvoiceDate.ToString("MM/dd/yyyy"));
					body = body.Replace("{{InvoiceNo}}", (string.IsNullOrEmpty(request.DocNumber) || request.DocNumber == "?????") ? Convert.ToString(jobTicketInvoice.InvoiceNo) : request.DocNumber);
					body = body.Replace("{{InvoiceAmount}}", $"$ {Convert.ToString(request.GrandTotal)}");
					body = body.Replace("{{DueDate}}", request.DueDate.HasValue ? request.DueDate.Value.ToString("MM/dd/yyyy") : "");
					body = body.Replace("{{YourCompanyName}}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
					body = body.Replace("{{Terms}}", term);
					body = body.Replace("{{InvoiceStatus}}", $"{invoiceStatus}");
					body = body.Replace("{{InvoiceBalance}}", $"$ {Convert.ToString(jobTicketInvoice.Balance)}");


					//doc.GetImageURL(request.PrintFileName, ImageTypeEnum.FTInvoicePDF)
					//string attachmentsFolderPath = Path.Combine(_configuration.GetSection("BaseAPIURL").Value, doc.GetImageURL(jobTicketInvoice.PrintFileName, ImageTypeEnum.FTInvoicePDF));
					//BackgroundJob.Enqueue(() => SendEmail(request.CustomerEmail, "Job Ticket Invoice", body, "Rogue Energy Service", attachment));
					//BackgroundJob.Enqueue(() => SendEmail(request.CustomerEmail, "Job Ticket Invoice", body, "Rogue Energy Service", attachment));
					string relativePath = string.Empty;
					string fullPath = string.Empty;
					List<Attachment> attachments = new List<Attachment>();
					var documents = db.JobTicketInvoiceDocuments.Where(p => p.InvoiceId == jobTicketInvoice.Id && p.IsAttachToEmail == true).ToList();
					if (documents.Any())
					{
						foreach (var item in documents)
						{
							relativePath = doc.GetImageURL(item.FileName, ImageTypeEnum.JobTicketInvoiceDocument);
							fullPath = Path.Combine(_hostEnvironment.ContentRootPath, relativePath.TrimStart('/').Replace("/", "\\"));
							var attachment = new Attachment(fullPath);
							attachment.Name = item.OriginalFileName; // Set the original file name
							attachment.ContentDisposition.FileName = item.OriginalFileName; // Ensure the email uses the original file name
							attachments.Add(attachment);
						}
					}

					relativePath = doc.GetImageURL(jobTicketInvoice.PrintFileName, ImageTypeEnum.FTInvoicePDF);
					fullPath = Path.Combine(_hostEnvironment.ContentRootPath, relativePath.TrimStart('/').Replace("/", "\\"));
					if (File.Exists(fullPath))
					{
						var attachmentInv = new Attachment(fullPath);
						string nameOfFile = "Invoice_" + ((string.IsNullOrEmpty(request.DocNumber) || request.DocNumber == "?????") ? Convert.ToString(jobTicketInvoice.InvoiceNo) : request.DocNumber) + ".pdf";
						attachmentInv.Name = nameOfFile; // Set the original file name
						attachmentInv.ContentDisposition.FileName = nameOfFile; // Ensure the email uses the original file name
																				//attachments.Add(attachment);
						attachments.Add(attachmentInv);
					}
					else
					{
						var result = GenerateInvoiceFile(jobTicketInvoice.Id).Result;
						var JtData = db.JobTicketInvoice.FirstOrDefault(p => p.Id == jobTicketInvoice.Id);

						relativePath = doc.GetImageURL(JtData.PrintFileName, ImageTypeEnum.FTInvoicePDF);
						fullPath = Path.Combine(_hostEnvironment.ContentRootPath, relativePath.TrimStart('/').Replace("/", "\\"));

						var attachmentInv = new Attachment(fullPath);
						string nameOfFile = "Invoice_" + ((string.IsNullOrEmpty(request.DocNumber) || request.DocNumber == "?????") ? Convert.ToString(jobTicketInvoice.InvoiceNo) : request.DocNumber) + ".pdf";
						attachmentInv.Name = nameOfFile; // Set the original file name
						attachmentInv.ContentDisposition.FileName = nameOfFile; // Ensure the email uses the original file name
																				//attachments.Add(attachment);
						attachments.Add(attachmentInv);
					}

					string subject = $"{ftsummaryinvoicedata.CompanyDetail.CompanyName} - Invoice # {((string.IsNullOrEmpty(request.DocNumber) || request.DocNumber == "?????") ? Convert.ToString(request.InvoiceNo) : request.DocNumber)}";
					if (!string.IsNullOrEmpty(request.CustomerEmail))
					{
						_emailHelper.SendEmailToCustomer(request.CustomerEmail, subject, body, "", attachments);
						response.Message = "Invoice has been successfully sent to the customer.";
					}
					else
					{
						string customerEmail = db.Customer.FirstOrDefault(p => p.CustomerId == request.CustomerId)?.Email;
						if (!string.IsNullOrEmpty(request.CustomerEmail))
						{
							_emailHelper.SendEmailToCustomer(customerEmail, subject, body, "", attachments);
							response.Message = "Invoice saved successfully. Invoice has been successfully sent to the customer.";
						}
					}
					jobTicketInvoice.EmailSendDate = DateTime.Now;
					db.Entry(jobTicketInvoice).State = EntityState.Modified;
					db.SaveChanges();
				}

				response.Data = jobTicketInvoice.Id;
				response.Message = $"Invoice {CommonString.SaveMsg}";
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo CombineAndGenerateInvoiceSave - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"Invoice {CommonString.SaveFailedMsg}";
			}
			return response;
		}

		public async Task<ApiResponseModel> CombineAndGenerateMultiInvoiceSave(MultiplJobTicketInvoiceViewModel model, string changesMadeBy)
		{

			var PrintFileName = Guid.NewGuid();
			var PrintWithTicketFileName = Guid.NewGuid();
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				SaveDoc doc = new SaveDoc();
				foreach (var item in model.JobTicketInvoiceViewModels)
				{
					try
					{
						var request = item;
						JobTicketInvoice jobTicketInvoice;
						if (request.Id != Guid.Empty)//Update
						{
							jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == request.Id);

							// Delete old invoice pdf file
							List<string> deletedlist = new List<string>();
							if (!string.IsNullOrEmpty(jobTicketInvoice.PrintFileName))
								deletedlist.Add(jobTicketInvoice.PrintFileName);

							if (!string.IsNullOrEmpty(jobTicketInvoice.PrintWithTicketFileName))
								deletedlist.Add(jobTicketInvoice.PrintWithTicketFileName);

							if (deletedlist.Count() > 0)
								doc.DeleteImages(deletedlist, ImageTypeEnum.FTInvoicePDF, _hostEnvironment);

							var oldPurchaseOrderDocumentList = db.JobTicketInvoiceDocuments.Where(p => p.InvoiceId == request.Id);
							var newDetailsDocIds = request.InvoiceDocument.Select(p => p.DocumentId).ToList();
							var deleteInvoiceDocumentList = oldPurchaseOrderDocumentList.Where(p => !newDetailsDocIds.Any(u => u == p.DocumentId)).ToList();
							if (deleteInvoiceDocumentList != null && deleteInvoiceDocumentList.Count > 0)
							{
								List<string> deletedlistinv = new List<string>();
								foreach (var deleteitem in deleteInvoiceDocumentList)
								{
									deletedlistinv.Add(deleteitem.FileName);
								}
								doc.DeleteImages(deletedlistinv, ImageTypeEnum.JobTicketInvoiceDocument, _hostEnvironment);

								db.JobTicketInvoiceDocuments.RemoveRange(deleteInvoiceDocumentList);
								db.SaveChanges();
							}


							foreach (JobTicketInvoiceDocumentsViewModel itemInsert in request.InvoiceDocument)
							{
								if (itemInsert.file != null && itemInsert.file.Length > 0)
								{
									MemoryStream ms = new MemoryStream();
									itemInsert.file.CopyTo(ms);
									byte[] fileBytes = ms.ToArray();
									string base64 = Convert.ToBase64String(fileBytes);
									itemInsert.ImageBase64 = base64;
									ms.Dispose();

									#region Save New Image
									string name = Guid.NewGuid().ToString();
									string savedImageName = doc.SaveImage(itemInsert.ImageBase64, ImageTypeEnum.JobTicketInvoiceDocument, name, _hostEnvironment, ImageSendType.Base64);
									#endregion
									var invoiceDocument = new JobTicketInvoiceDocuments
									{
										InvoiceId = request.Id,
										FileName = savedImageName,
										OriginalFileName = itemInsert.file.FileName,
										IsAttachToEmail = itemInsert.IsAttachToEmail
									};
									db.JobTicketInvoiceDocuments.Add(invoiceDocument);
								}
								else
								{
									var document = db.JobTicketInvoiceDocuments.FirstOrDefault(p => p.DocumentId == itemInsert.DocumentId);
									if (document != null)
									{
										document.IsAttachToEmail = itemInsert.IsAttachToEmail;
									}
									db.JobTicketInvoiceDocuments.Update(document);
								}
								db.SaveChanges();
							}

							jobTicketInvoice.UpdatedBy = request.UpdatedBy;
							jobTicketInvoice.UpdatedDate = request.UpdatedDate;
							db.Entry(jobTicketInvoice).State = EntityState.Modified;
						}
						else //Insert
						{
							string invoiceNo = GenerateInvoiceNo();
							jobTicketInvoice = new JobTicketInvoice
							{
								Id = Guid.NewGuid(),
								CreatedBy = request.CreatedBy,
								CreatedDate = DateTime.UtcNow,
								PaymentStatus = (int)InvoicePaidStatusEnum.Pending,
								Balance = request.GrandTotal,
								InvoiceNo = invoiceNo
							};
							db.JobTicketInvoice.Add(jobTicketInvoice);


							foreach (JobTicketInvoiceDocumentsViewModel itemAttach in request.InvoiceDocument)
							{
								if (itemAttach.file != null)
								{
									MemoryStream ms = new MemoryStream();
									itemAttach.file.CopyTo(ms);
									byte[] fileBytes = ms.ToArray();
									string base64 = Convert.ToBase64String(fileBytes);
									itemAttach.ImageBase64 = base64;
									ms.Dispose();

									string name = Guid.NewGuid().ToString();
									string savedImageName = doc.SaveImage(itemAttach.ImageBase64, ImageTypeEnum.JobTicketInvoiceDocument, name, _hostEnvironment, ImageSendType.Base64);

									JobTicketInvoiceDocuments jobTicketInvoiceDocuments = new JobTicketInvoiceDocuments()
									{
										InvoiceId = jobTicketInvoice.Id,
										FileName = savedImageName,
										OriginalFileName = itemAttach.file.FileName,
										IsAttachToEmail = itemAttach.IsAttachToEmail
									};
									db.JobTicketInvoiceDocuments.Add(jobTicketInvoiceDocuments);
								}
								else
								{
									if (!string.IsNullOrEmpty(itemAttach.FileName))
									{
										string base64 = doc.ConvertImageUrlToBase64img(_configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(itemAttach.FileName, ImageTypeEnum.JobTicketFile));
										if (!string.IsNullOrWhiteSpace(base64))
										{
											string name = Guid.NewGuid().ToString();
											string savedImageName = doc.SaveImage(base64, ImageTypeEnum.JobTicketInvoiceDocument, name, _hostEnvironment, ImageSendType.Base64);

											JobTicketInvoiceDocuments jobTicketInvoiceDocuments = new JobTicketInvoiceDocuments()
											{
												InvoiceId = jobTicketInvoice.Id,
												FileName = savedImageName,
												OriginalFileName = itemAttach.OriginalFileName,
												IsAttachToEmail = itemAttach.IsAttachToEmail
											};
											db.JobTicketInvoiceDocuments.Add(jobTicketInvoiceDocuments);
										}
									}
								}
							}
						}
						jobTicketInvoice.CustomerId = request.CustomerId;
						jobTicketInvoice.CustomerEmail = request.CustomerEmail;
						jobTicketInvoice.BillingAddress = request.BillingAddress;
						jobTicketInvoice.PaymentCycleId = request.PaymentCycleId;
						jobTicketInvoice.InvoiceNo = request.InvoiceNo;
						jobTicketInvoice.InvoiceDate = request.InvoiceDate;
						jobTicketInvoice.DueDate = request.DueDate;
						jobTicketInvoice.SubTotal = request.SubTotal;
						jobTicketInvoice.TaxTotal = request.TaxTotal;
						jobTicketInvoice.Total = request.Total;
						jobTicketInvoice.GrandTotal = request.GrandTotal;
						jobTicketInvoice.DiscountType = request.DiscountType;
						jobTicketInvoice.Discount = request.Discount;
						jobTicketInvoice.IsStandalone = request.IsStandalone;
						jobTicketInvoice.InvoiceFileType = request.InvoiceFileType;
						//jobTicketInvoice.PrintFileName = request.InvoiceFileType == 0 ? "" : PrintFileName.ToString() + ".pdf";
						jobTicketInvoice.PrintFileName = "";
						jobTicketInvoice.IsQuickBookInvoice = true;
						jobTicketInvoice.DocNumber = request.DocNumber;
						//if (request.IsStandalone == false)
						//{
						//    jobTicketInvoice.PrintWithTicketFileName = request.InvoiceFileType == 0 ? "" : PrintWithTicketFileName.ToString() + ".pdf";
						//}
						//else
						//{
						//    jobTicketInvoice.PrintWithTicketFileName = "";
						//}
						jobTicketInvoice.PrintWithTicketFileName = "";
						jobTicketInvoice.Description = request.Description;
						jobTicketInvoice.CustomerNote = request.CustomerNote;
						jobTicketInvoice.SalesTaxId = request.SalesTaxId;
						jobTicketInvoice.SalesTaxAmount = request.SalesTaxAmount;
						jobTicketInvoice.SalesTaxPercentage = request.SalesTaxPercentage;

						if (!request.IsSaveAndSend)
							jobTicketInvoice.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

						jobTicketInvoice.OrderBy = request.OrderBy;
						jobTicketInvoice.Lease = request.Lease;
						jobTicketInvoice.AFE = request.AFE;
						jobTicketInvoice.DepertmentId = request.DepertmentId;
						jobTicketInvoice.EnteredInOT = request.EnteredInOT;
						jobTicketInvoice.EnteredInOI = request.EnteredInOI;
						jobTicketInvoice.EmailedToCustomer = request.EmailedToCustomer;
						jobTicketInvoice.ApprovedInOI = request.ApprovedInOI;
						jobTicketInvoice.ApprovedInOT = request.ApprovedInOT;
						jobTicketInvoice.EmailedToAP = request.EmailedToAP;
						jobTicketInvoice.OrderByLableText = request.OrderByLableText;
						jobTicketInvoice.LeaseLableText = request.LeaseLableText;
						jobTicketInvoice.AFELableText = request.AFELableText;
						jobTicketInvoice.BilingTypeId = request.BilingTypeId;
						jobTicketInvoice.JobTicketNos = request.JobTicketNos;
						jobTicketInvoice.JobClassTypeId = request.JobClassTypeId;
						jobTicketInvoice.Factored = request.Factored;
						jobTicketInvoice.EmailSendDate = request.EmailedToCustomer;
						db.SaveChanges();

						if (request.Id == Guid.Empty)
						{
							SeriesNoMaster seriesNo = db.SeriesNoMaster.FirstOrDefault();
							seriesNo.CustomerInvoiceNo = request.InvoiceNo;
							db.Entry(seriesNo).State = EntityState.Modified;
							db.SaveChanges();
						}

						List<JobTicketInvoiceDetail> jobTicketInvoiceDetail = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == jobTicketInvoice.Id).ToList();
						if (jobTicketInvoiceDetail != null)
						{
							db.JobTicketInvoiceDetail.RemoveRange(jobTicketInvoiceDetail);
							db.SaveChanges();
						}
						if (request.JobTicketInvoiceDetailViewModels != null && request.JobTicketInvoiceDetailViewModels.Count > 0)
						{
							int i = 1;
							foreach (var itemDetail in request.JobTicketInvoiceDetailViewModels)
							{
								JobTicketInvoiceDetail invDetail = new JobTicketInvoiceDetail();
								invDetail.Id = itemDetail.Id != Guid.Empty ? itemDetail.Id : Guid.NewGuid();
								invDetail.JobTicketInvoiceId = jobTicketInvoice.Id;
								invDetail.ItemId = itemDetail.ItemId;
								invDetail.LineNum = i;
								invDetail.ItemName = itemDetail.ItemName == null ? string.Empty : itemDetail.ItemName;
								invDetail.ItemDescription = itemDetail.ItemDescription != null ? itemDetail.ItemDescription.Trim() : null;
								invDetail.SeviceDate = itemDetail.SeviceDate;
								invDetail.JobTicketId = itemDetail.JobTicketId;
								invDetail.TicketNo = itemDetail.TicketNo;
								invDetail.UOMId = itemDetail.UOMId;
								invDetail.UOMName = itemDetail.UOMName ?? string.Empty.Trim();
								invDetail.Quantity = itemDetail.Quantity;
								invDetail.UnitPrice = itemDetail.UnitPrice;
								invDetail.Total = itemDetail.Total;
								invDetail.Tax = itemDetail.Tax;
								invDetail.IsTaxApply = itemDetail.IsTaxApply;
								invDetail.SKU = itemDetail.SKU;
								invDetail.JobClassTypeId = itemDetail.ItemClassId;
								invDetail.ParentItemId = itemDetail.BundleId;
								invDetail.IsBundleItem = itemDetail.IsBundleItem;
								db.JobTicketInvoiceDetail.Add(invDetail);
								i++;
								db.SaveChanges();
							}
						}

						// When Inovice Approved Then SYNC TO QUICKBOOK

						////bool IsSyncWithQuickbook = false;
						//////IsSyncWithQuickbook = !string.IsNullOrEmpty(_configuration.GetSection("SyncSoloDataToQuickBook").Value) ?
						//////bool.Parse(_configuration.GetSection("SyncSoloDataToQuickBook").Value) : false;
						////string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbInvoice")?.Value;
						////IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
						////                        bool.Parse(SyncInvoice) : false;
						////if (IsSyncWithQuickbook)
						////{
						////    _quickbookRepository.SyncInvoice(jobTicketInvoice.Id);
						////    //if (request.Id == null || request.Id == Guid.Empty)
						////    //{
						////    //    //_quickbookRepository.SyncInvoice(jobTicketInvoice.Id);
						////    //    BackgroundJob.Enqueue(() => SyncInvoice(jobTicketInvoice.Id));
						////    //}
						////}

						// Approval Request //
						if (request.IsStandalone == true)
						{
							_CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.StandAloneInvoiceApproval, jobTicketInvoice.Id.ToString(), request.Id != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.Id == Guid.Empty ? false : true);
						}
						else
						{
							_CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.InvoiceApproval, jobTicketInvoice.Id.ToString(), request.Id != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.Id == Guid.Empty ? false : true);
						}

						FieldTicketSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new FieldTicketSummaryInvoiceModelViewModelData();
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
						// PDF Generate File Type
						//if (request.InvoiceFileType != 0)
						//{
						//    string htmlFileContent = string.Empty;
						//    string ISwithFThtmlFileContent = string.Empty;

						//    StringBuilder FTHtml = new StringBuilder();
						//    SaveDoc docs = new SaveDoc();
						//    var LogoImagename = ftsummaryinvoicedata.CompanyDetail.LogoImageUrl;
						//    var compurl = LogoImagename != null ? _configuration.GetSection("BaseAPIURL").Value + "" + docs.GetImageURL(LogoImagename, ImageTypeEnum.CompanyProfileLogo) : _configuration.GetSection("WebBaseUrl").Value + "" + "/images/NoImage103x52.png";
						//    if (!string.IsNullOrEmpty(compurl))
						//        compurl = CommonMethods.ImageUrlToBase64(compurl).Result;

						//    //Field Ticket Summary
						//    if (request.InvoiceFileType == (int)InvoiceFileTypeEnum.FieldTicketSummary)
						//    {
						//        ftsummaryinvoicedata = FieldTicketSummary(jobTicketInvoice.Id);

						//        // PDF 1 Start
						//        string TemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceSummary.html");

						//        using (System.IO.StreamReader file = new System.IO.StreamReader(TemplatesPath))
						//            htmlFileContent = file.ReadToEnd();

						//        htmlFileContent = htmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

						//        htmlFileContent = htmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);


						//        htmlFileContent = htmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
						//        htmlFileContent = htmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
						//        htmlFileContent = htmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
						//        htmlFileContent = htmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
						//        htmlFileContent = htmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
						//        htmlFileContent = htmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
						//        htmlFileContent = htmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
						//        htmlFileContent = htmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
						//        htmlFileContent = htmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);


						//        htmlFileContent = htmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
						//        htmlFileContent = htmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
						//        htmlFileContent = htmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

						//        htmlFileContent = htmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
						//        htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
						//        htmlFileContent = htmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

						//        StringBuilder tblItem = new StringBuilder();

						//        foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
						//        {
						//            tblItem.Append("<tbody>");
						//            tblItem.Append("<tr style='border:1px solid #000000;vertical-align:top;'>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
						//            if (item.ServiceDate != null)
						//            {
						//                tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
						//            }
						//            else
						//            {
						//                tblItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
						//            }
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
						//            tblItem.Append("</tr>");
						//            tblItem.Append("</tbody>");
						//        }

						//        htmlFileContent = htmlFileContent.Replace("{tbody}", tblItem.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

						//        // PDF 1 End

						//        // PDF 2 Start with FT 

						//        if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
						//        {
						//            string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceSummaryWithFT.html");

						//            using (System.IO.StreamReader file = new System.IO.StreamReader(ISwithFTTemplatesPath))
						//                ISwithFThtmlFileContent = file.ReadToEnd();

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

						//            StringBuilder tblFTItem = new StringBuilder();

						//            foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
						//            {
						//                tblFTItem.Append("<tbody>");
						//                tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
						//                tblFTItem.Append("</tr>");
						//                tblFTItem.Append("</tbody>");
						//            }

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

						//            FTHtml.Append(ISwithFThtmlFileContent);

						//            FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);

						//            // PDF 2 Start END FT 
						//        }

						//    } //Combined Item Summary
						//    else if (request.InvoiceFileType == (int)InvoiceFileTypeEnum.CombinedItemSummary)
						//    {
						//        ftsummaryinvoicedata = CombinedItemSummary(jobTicketInvoice.Id);


						//        // PDF 1 Start
						//        string TemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemSummary.html");

						//        using (System.IO.StreamReader file = new System.IO.StreamReader(TemplatesPath))
						//            htmlFileContent = file.ReadToEnd();

						//        htmlFileContent = htmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

						//        htmlFileContent = htmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

						//        htmlFileContent = htmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
						//        htmlFileContent = htmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
						//        htmlFileContent = htmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
						//        htmlFileContent = htmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
						//        htmlFileContent = htmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
						//        htmlFileContent = htmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
						//        htmlFileContent = htmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
						//        htmlFileContent = htmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
						//        htmlFileContent = htmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

						//        htmlFileContent = htmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
						//        htmlFileContent = htmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
						//        htmlFileContent = htmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

						//        htmlFileContent = htmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
						//        htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
						//        htmlFileContent = htmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

						//        StringBuilder tblItem = new StringBuilder();

						//        foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
						//        {
						//            tblItem.Append("<tbody>");
						//            tblItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
						//            tblItem.Append("</tr>");
						//            tblItem.Append("</tbody>");
						//        }

						//        htmlFileContent = htmlFileContent.Replace("{tbody}", tblItem.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

						//        // PDF 1 End

						//        // PDF 2 Start with FT 
						//        if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
						//        {
						//            string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemSummaryWithFT.html");

						//            using (System.IO.StreamReader file = new System.IO.StreamReader(ISwithFTTemplatesPath))
						//                ISwithFThtmlFileContent = file.ReadToEnd();

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

						//            StringBuilder tblFTItem = new StringBuilder();

						//            foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
						//            {
						//                tblFTItem.Append("<tbody>");
						//                tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
						//                tblFTItem.Append("</tr>");
						//                tblFTItem.Append("</tbody>");
						//            }

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

						//            FTHtml.Append(ISwithFThtmlFileContent);

						//            FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);
						//        }

						//    } //Item Detail Summary
						//    else if (request.InvoiceFileType == (int)InvoiceFileTypeEnum.ItemDetailSummary)
						//    {
						//        ftsummaryinvoicedata = ItemDetailSummary(jobTicketInvoice.Id);

						//        // PDF 1 Start
						//        string TemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemDetailSummary.html");

						//        using (System.IO.StreamReader file = new System.IO.StreamReader(TemplatesPath))
						//            htmlFileContent = file.ReadToEnd();

						//        htmlFileContent = htmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

						//        htmlFileContent = htmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
						//        htmlFileContent = htmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

						//        htmlFileContent = htmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
						//        htmlFileContent = htmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
						//        htmlFileContent = htmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
						//        htmlFileContent = htmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
						//        htmlFileContent = htmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
						//        htmlFileContent = htmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
						//        htmlFileContent = htmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
						//        htmlFileContent = htmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
						//        htmlFileContent = htmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

						//        htmlFileContent = htmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
						//        htmlFileContent = htmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
						//        htmlFileContent = htmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

						//        htmlFileContent = htmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
						//        htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
						//        htmlFileContent = htmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

						//        StringBuilder tblItem = new StringBuilder();

						//        foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
						//        {
						//            tblItem.Append("<tbody>");
						//            tblItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
						//            if (item.ServiceDate != null)
						//            {
						//                tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
						//            }
						//            else
						//            {
						//                tblItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
						//            }
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
						//            tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
						//            tblItem.Append("</tr>");
						//            tblItem.Append("</tbody>");
						//        }

						//        htmlFileContent = htmlFileContent.Replace("{tbody}", tblItem.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
						//        htmlFileContent = htmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

						//        // PDF 1 End

						//        if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
						//        {
						//            // PDF 2 Start with FT 
						//            string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemDetailSummaryWithFT.html");

						//            using (System.IO.StreamReader file = new System.IO.StreamReader(ISwithFTTemplatesPath))
						//                ISwithFThtmlFileContent = file.ReadToEnd();

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);


						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);

						//            StringBuilder tblFTItem = new StringBuilder();

						//            foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
						//            {
						//                tblFTItem.Append("<tbody>");
						//                tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ServiceDate.Value.ToString("MM/dd/yyyy") + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
						//                tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
						//                tblFTItem.Append("</tr>");
						//                tblFTItem.Append("</tbody>");
						//            }

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

						//            ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

						//            FTHtml.Append(ISwithFThtmlFileContent);

						//            FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);
						//        }
						//    }

						//    await OnlyInvociePDF(htmlFileContent, PrintFileName);

						//    if (request.IsStandalone == false)
						//    {
						//        await InvoicePDFwithJT(FTHtml.ToString(), PrintWithTicketFileName);
						//    }
						//}

						if (request.IsSaveAndSend)
						{
							string term = db.PaymentTerms.FirstOrDefault(p => p.id == jobTicketInvoice.PaymentCycleId)?.name;
							var customerNmae = db.Customer.FirstOrDefault(p => p.CustomerId == request.CustomerId).CustomerName;
							var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\JobTicketInvoiceCustomer.html";
							string readdata = File.ReadAllText(path);
							var body = readdata.Replace("{{CustomerName}}", customerNmae);
							body = body.Replace("{{InvoiceDate}}", (string.IsNullOrEmpty(request.DocNumber) || request.DocNumber == "?????") ? Convert.ToString(jobTicketInvoice.InvoiceNo) : request.DocNumber);
							body = body.Replace("{{InvoiceNo}}", Convert.ToString(request.InvoiceNo));
							body = body.Replace("{{InvoiceAmount}}", $"$ {Convert.ToString(request.GrandTotal)}");
							body = body.Replace("{{DueDate}}", request.DueDate.HasValue ? request.DueDate.Value.ToString("MM/dd/yyyy") : "");
							body = body.Replace("{{YourCompanyName}}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
							body = body.Replace("{{Terms}}", term);


							//doc.GetImageURL(request.PrintFileName, ImageTypeEnum.FTInvoicePDF)
							//string attachmentsFolderPath = Path.Combine(_configuration.GetSection("BaseAPIURL").Value, doc.GetImageURL(jobTicketInvoice.PrintFileName, ImageTypeEnum.FTInvoicePDF));
							//BackgroundJob.Enqueue(() => SendEmail(request.CustomerEmail, "Job Ticket Invoice", body, "Rogue Energy Service", attachment));
							//BackgroundJob.Enqueue(() => SendEmail(request.CustomerEmail, "Job Ticket Invoice", body, "Rogue Energy Service", attachment));
							string relativePath = string.Empty;
							string fullPath = string.Empty;
							List<Attachment> attachments = new List<Attachment>();
							var documents = db.JobTicketInvoiceDocuments.Where(p => p.InvoiceId == jobTicketInvoice.Id && p.IsAttachToEmail == true).ToList();
							if (documents.Any())
							{
								foreach (var itemDoc in documents)
								{
									relativePath = doc.GetImageURL(itemDoc.FileName, ImageTypeEnum.JobTicketInvoiceDocument);
									fullPath = Path.Combine(_hostEnvironment.ContentRootPath, relativePath.TrimStart('/').Replace("/", "\\"));
									var attachment = new Attachment(fullPath);
									attachment.Name = itemDoc.OriginalFileName; // Set the original file name
									attachment.ContentDisposition.FileName = itemDoc.OriginalFileName; // Ensure the email uses the original file name
									attachments.Add(attachment);
								}
							}

							relativePath = doc.GetImageURL(jobTicketInvoice.PrintFileName, ImageTypeEnum.FTInvoicePDF);
							fullPath = Path.Combine(_hostEnvironment.ContentRootPath, relativePath.TrimStart('/').Replace("/", "\\"));
							var attachmentInv = new Attachment(fullPath);
							string nameOfFile = "Invoice_" + ((string.IsNullOrEmpty(request.DocNumber) || request.DocNumber == "?????") ? Convert.ToString(jobTicketInvoice.InvoiceNo) : request.DocNumber) + ".pdf";
							attachmentInv.Name = nameOfFile; // Set the original file name
							attachmentInv.ContentDisposition.FileName = nameOfFile; // Ensure the email uses the original file name
																					//attachments.Add(attachment);
							attachments.Add(attachmentInv);

							if (!string.IsNullOrEmpty(request.CustomerEmail))
							{
								_emailHelper.SendEmailMultipleAttchment(request.CustomerEmail, "Job Ticket Invoice", body, "", attachments);
								response.Message = "Invoice has been successfully sent to the customer.";
							}
							else
							{
								string customerEmail = db.Customer.FirstOrDefault(p => p.CustomerId == request.CustomerId)?.Email;
								if (!string.IsNullOrEmpty(request.CustomerEmail))
								{
									_emailHelper.SendEmailMultipleAttchment(customerEmail, "Job Ticket Invoice", body, "", attachments);
									response.Message = "Invoice saved successfully. Invoice has been successfully sent to the customer.";
								}
							}
						}

						response.Data = jobTicketInvoice.Id;
					}
					catch (Exception ex)
					{
						continue;
					}
				}
				response.Message = $"Invoice {CommonString.SaveMsg}";
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo CombineAndGenerateInvoiceSave - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"Invoice {CommonString.SaveFailedMsg}";
			}
			return response;
		}

		public void SyncInvoice(Guid invoiceId)
		{
			_quickbookRepository.SyncInvoice(invoiceId);
		}

		public async Task<ApiResponseModel> GenerateInvoiceFile(Guid jobTicketInvoiceId)
		{
			var PrintFileName = Guid.NewGuid();
			var PrintWithTicketFileName = Guid.NewGuid();
			bool isFromAttachment = false;
			ApiResponseModel response = new ApiResponseModel();
			JobTicketInvoiceFileViewModel jobTicketInvoiceFileViewModel = new JobTicketInvoiceFileViewModel();
			try
			{
				SaveDoc doc = new SaveDoc();
				var request = db.JobTicketInvoice.FirstOrDefault(p => p.Id == jobTicketInvoiceId);
				FieldTicketSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new FieldTicketSummaryInvoiceModelViewModelData();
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
				// PDF Generate File Type
				if (request.InvoiceFileType != 0)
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
					if (request.InvoiceFileType == (int)InvoiceFileTypeEnum.FieldTicketSummary)
					{
						ftsummaryinvoicedata = FieldTicketSummary(jobTicketInvoiceId);

						// PDF 1 Start
						string TemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceSummary.html");

						using (System.IO.StreamReader file = new System.IO.StreamReader(TemplatesPath))
							htmlFileContent = file.ReadToEnd();

						htmlFileContent = htmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

						htmlFileContent = htmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
						htmlFileContent = htmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
						htmlFileContent = htmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
						htmlFileContent = htmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
						htmlFileContent = htmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
						htmlFileContent = htmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
						htmlFileContent = htmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
						htmlFileContent = htmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
						htmlFileContent = htmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);


						htmlFileContent = htmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
						htmlFileContent = htmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
						htmlFileContent = htmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
						htmlFileContent = htmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
						htmlFileContent = htmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
						htmlFileContent = htmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
						htmlFileContent = htmlFileContent.Replace("{InvoiceNo}", (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice == true) ? request.DocNumber : ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
						htmlFileContent = htmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
						htmlFileContent = htmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
						htmlFileContent = htmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

						htmlFileContent = htmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
						htmlFileContent = htmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
						htmlFileContent = htmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

						if (request.IsQuickBookInvoice != null && (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice.Value))
						{
							htmlFileContent = htmlFileContent.Replace("{OrderedByName}", request.OrderBy);
							htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", request.Lease);
							htmlFileContent = htmlFileContent.Replace("{AFE}", request.AFE);
						}
						else
						{
							htmlFileContent = htmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
							htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
							htmlFileContent = htmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);
						}

						StringBuilder tblItem = new StringBuilder();

						foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
						{
							tblItem.Append("<tbody>");
							tblItem.Append("<tr style='border:1px solid #000000;vertical-align:top;'>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
							if (item.ServiceDate != null)
							{
								var serviceDate = item.ServiceDate != null ? item.ServiceDate.Value.ToString("MM/dd/yyyy") : "";
								tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + serviceDate + "</td>");
							}
							else
							{
								tblItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
							}
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
							tblItem.Append("</tr>");
							tblItem.Append("</tbody>");
						}

						htmlFileContent = htmlFileContent.Replace("{tbody}", tblItem.ToString());
						htmlFileContent = htmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
						htmlFileContent = htmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
						htmlFileContent = htmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
						htmlFileContent = htmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

						// PDF 1 End

						// PDF 2 Start with FT 

						if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
						{
							string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceSummaryWithFT.html");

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
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice == true) ? request.DocNumber : ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);


							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

							if (request.IsQuickBookInvoice != null && (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice.Value))
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", request.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", request.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", request.AFE);
							}
							else
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);
							}

							StringBuilder tblFTItem = new StringBuilder();

							foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
							{
								tblFTItem.Append("<tbody>");
								tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
								if (item.ServiceDate != null)
								{
									var serviceDate = item.ServiceDate != null ? item.ServiceDate.Value.ToString("MM/dd/yyyy") : "";
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + serviceDate + "</td>");
								}
								else
								{
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
								}
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
								tblFTItem.Append("</tr>");
								tblFTItem.Append("</tbody>");
							}

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

							FTHtml.Append(ISwithFThtmlFileContent);

							FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);

							// PDF 2 Start END FT 
						}
						else
						{
							isFromAttachment = true;
							string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceSummaryWithFT.html");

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
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice == true) ? request.DocNumber : ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);


							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

							if (request.IsQuickBookInvoice != null && (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice.Value))
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", request.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", request.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", request.AFE);
							}
							else
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);
							}

							StringBuilder tblFTItem = new StringBuilder();

							foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
							{
								tblFTItem.Append("<tbody>");
								tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
								if (item.ServiceDate != null)
								{
									var serviceDate = item.ServiceDate != null ? item.ServiceDate.Value.ToString("MM/dd/yyyy") : "";
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + serviceDate + "</td>");
								}
								else
								{
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
								}
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
								tblFTItem.Append("</tr>");
								tblFTItem.Append("</tbody>");
							}

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

							//ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "");

							FTHtml.Append(ISwithFThtmlFileContent);
						}

					} //Combined Item Summary
					else if (request.InvoiceFileType == (int)InvoiceFileTypeEnum.CombinedItemSummary)
					{
						ftsummaryinvoicedata = CombinedItemSummary(jobTicketInvoiceId);


						// PDF 1 Start
						string TemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemSummary.html");

						using (System.IO.StreamReader file = new System.IO.StreamReader(TemplatesPath))
							htmlFileContent = file.ReadToEnd();

						htmlFileContent = htmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

						htmlFileContent = htmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
						htmlFileContent = htmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
						htmlFileContent = htmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
						htmlFileContent = htmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
						htmlFileContent = htmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
						htmlFileContent = htmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
						htmlFileContent = htmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
						htmlFileContent = htmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
						htmlFileContent = htmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

						htmlFileContent = htmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
						htmlFileContent = htmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
						htmlFileContent = htmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
						htmlFileContent = htmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
						htmlFileContent = htmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
						htmlFileContent = htmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
						htmlFileContent = htmlFileContent.Replace("{InvoiceNo}", (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice == true) ? request.DocNumber : ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
						htmlFileContent = htmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
						htmlFileContent = htmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
						htmlFileContent = htmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

						htmlFileContent = htmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
						htmlFileContent = htmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
						htmlFileContent = htmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

						if (request.IsQuickBookInvoice != null && (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice.Value))
						{
							htmlFileContent = htmlFileContent.Replace("{OrderedByName}", request.OrderBy);
							htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", request.Lease);
							htmlFileContent = htmlFileContent.Replace("{AFE}", request.AFE);
						}
						else
						{
							htmlFileContent = htmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
							htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
							htmlFileContent = htmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);
						}

						StringBuilder tblItem = new StringBuilder();

						foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
						{
							tblItem.Append("<tbody>");
							tblItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
							if (item.ServiceDate != null)
							{
								var serviceDate = item.ServiceDate != null ? item.ServiceDate.Value.ToString("MM/dd/yyyy") : "";
								tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + serviceDate + "</td>");
							}
							else
							{
								tblItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
							}
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
							tblItem.Append("</tr>");
							tblItem.Append("</tbody>");
						}

						htmlFileContent = htmlFileContent.Replace("{tbody}", tblItem.ToString());
						htmlFileContent = htmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
						htmlFileContent = htmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
						htmlFileContent = htmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
						htmlFileContent = htmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

						// PDF 1 End

						// PDF 2 Start with FT 
						if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
						{
							string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemSummaryWithFT.html");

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
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice == true) ? request.DocNumber : ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

							if (request.IsQuickBookInvoice != null && (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice.Value))
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", request.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", request.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", request.AFE);
							}
							else
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);
							}

							StringBuilder tblFTItem = new StringBuilder();

							foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
							{
								tblFTItem.Append("<tbody>");
								tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
								if (item.ServiceDate != null)
								{
									var serviceDate = item.ServiceDate != null ? item.ServiceDate.Value.ToString("MM/dd/yyyy") : "";
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + serviceDate + "</td>");
								}
								else
								{
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
								}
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
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

							FTHtml.Append(ISwithFThtmlFileContent);

							FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);
						}
						else
						{
							isFromAttachment = true;
							string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemSummaryWithFT.html");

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
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice == true) ? request.DocNumber : ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

							if (request.IsQuickBookInvoice != null && (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice.Value))
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", request.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", request.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", request.AFE);
							}
							else
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);
							}

							StringBuilder tblFTItem = new StringBuilder();

							foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
							{
								tblFTItem.Append("<tbody>");
								tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
								if (item.ServiceDate != null)
								{
									var serviceDate = item.ServiceDate != null ? item.ServiceDate.Value.ToString("MM/dd/yyyy") : "";
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + serviceDate + "</td>");
								}
								else
								{
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
								}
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
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

							//ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "");

							FTHtml.Append(ISwithFThtmlFileContent);
						}

					} //Item Detail Summary
					else if (request.InvoiceFileType == (int)InvoiceFileTypeEnum.ItemDetailSummary)
					{
						ftsummaryinvoicedata = ItemDetailSummary(jobTicketInvoiceId);

						// PDF 1 Start
						string TemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemDetailSummary.html");

						using (System.IO.StreamReader file = new System.IO.StreamReader(TemplatesPath))
							htmlFileContent = file.ReadToEnd();

						htmlFileContent = htmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

						htmlFileContent = htmlFileContent.Replace("{CompanyName}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
						htmlFileContent = htmlFileContent.Replace("{CompanyAddress}", ftsummaryinvoicedata.CompanyDetail.Address);
						htmlFileContent = htmlFileContent.Replace("{CompanyStateName}", ftsummaryinvoicedata.CompanyDetail.StateName);
						htmlFileContent = htmlFileContent.Replace("{CompanyCountyName}", ftsummaryinvoicedata.CompanyDetail.CountyName);
						htmlFileContent = htmlFileContent.Replace("{CompanyCityName}", ftsummaryinvoicedata.CompanyDetail.CityName);
						htmlFileContent = htmlFileContent.Replace("{CompanyZipCode}", ftsummaryinvoicedata.CompanyDetail.ZipCode);
						htmlFileContent = htmlFileContent.Replace("{CompanyPhoneNo}", ftsummaryinvoicedata.CompanyDetail.PhoneNo);
						htmlFileContent = htmlFileContent.Replace("{CompanyWebsite}", ftsummaryinvoicedata.CompanyDetail.Website);
						htmlFileContent = htmlFileContent.Replace("{CompanyEmail}", ftsummaryinvoicedata.CompanyDetail.Email);

						htmlFileContent = htmlFileContent.Replace("{CustomerName}", ftsummaryinvoicedata.FTSummaryInvoice.CompanyName);
						htmlFileContent = htmlFileContent.Replace("{Address}", ftsummaryinvoicedata.FTSummaryInvoice.BillingAddress);
						htmlFileContent = htmlFileContent.Replace("{City}", ftsummaryinvoicedata.FTSummaryInvoice.City);
						htmlFileContent = htmlFileContent.Replace("{ZipCode}", ftsummaryinvoicedata.FTSummaryInvoice.ZipCode);
						htmlFileContent = htmlFileContent.Replace("{State}", ftsummaryinvoicedata.FTSummaryInvoice.State);
						htmlFileContent = htmlFileContent.Replace("{Country}", ftsummaryinvoicedata.FTSummaryInvoice.Country);
						htmlFileContent = htmlFileContent.Replace("{InvoiceNo}", (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice == true) ? request.DocNumber : ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
						htmlFileContent = htmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
						htmlFileContent = htmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
						htmlFileContent = htmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

						htmlFileContent = htmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
						htmlFileContent = htmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
						htmlFileContent = htmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

						if (request.IsQuickBookInvoice != null && (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice.Value))
						{
							htmlFileContent = htmlFileContent.Replace("{OrderedByName}", request.OrderBy);
							htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", request.Lease);
							htmlFileContent = htmlFileContent.Replace("{AFE}", request.AFE);
						}
						else
						{
							htmlFileContent = htmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
							htmlFileContent = htmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
							htmlFileContent = htmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);
						}


						StringBuilder tblItem = new StringBuilder();

						foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
						{
							tblItem.Append("<tbody>");
							tblItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
							if (item.ServiceDate != null)
							{
								var serviceDate = item.ServiceDate != null ? item.ServiceDate.Value.ToString("MM/dd/yyyy") : "";
								tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + serviceDate + "</td>");
							}
							else
							{
								tblItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
							}
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
							tblItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
							tblItem.Append("</tr>");
							tblItem.Append("</tbody>");
						}

						htmlFileContent = htmlFileContent.Replace("{tbody}", tblItem.ToString());
						htmlFileContent = htmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
						htmlFileContent = htmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
						htmlFileContent = htmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
						htmlFileContent = htmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

						// PDF 1 End
						if (ftsummaryinvoicedata.JobTicketDetail != null && ftsummaryinvoicedata.JobTicketDetail.Count() > 0)
						{
							// PDF 2 Start with FT 
							string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemDetailSummaryWithFT.html");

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
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice == true) ? request.DocNumber : ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

							if (request.IsQuickBookInvoice != null && (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice.Value))
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", request.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", request.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", request.AFE);
							}
							else
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);
							}

							StringBuilder tblFTItem = new StringBuilder();

							foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
							{
								tblFTItem.Append("<tbody>");
								tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
								if (item.ServiceDate != null)
								{
									var serviceDate = item.ServiceDate != null ? item.ServiceDate.Value.ToString("MM/dd/yyyy") : "";
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + serviceDate + "</td>");
								}
								else
								{
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
								}
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
								tblFTItem.Append("</tr>");
								tblFTItem.Append("</tbody>");
							}

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");

							FTHtml.Append(ISwithFThtmlFileContent);

							FTHtml = TicketDetailHTML(FTHtml, ftsummaryinvoicedata.JobTicketDetail);
						}
						else
						{
							isFromAttachment = true;
							string ISwithFTTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/InvoiceItemDetailSummaryWithFT.html");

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
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceNo}", (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice == true) ? request.DocNumber : ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{InvoiceDate}", ftsummaryinvoicedata.FTSummaryInvoice.InvoiceDate.ToString("MM/dd/yyyy"));
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{DueDate}", ftsummaryinvoicedata.FTSummaryInvoice.DueDate != null ? ftsummaryinvoicedata.FTSummaryInvoice.DueDate.Value.ToString("MM/dd/yyyy") : "");
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{Terms}", ftsummaryinvoicedata.FTSummaryInvoice.Terms);

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderByLableText}", ftsummaryinvoicedata.FTSummaryInvoice.OrderByLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLableText}", ftsummaryinvoicedata.FTSummaryInvoice.LeaseLableText);
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFELableText}", ftsummaryinvoicedata.FTSummaryInvoice.AFELableText);

							if (request.IsQuickBookInvoice != null && (request.IsQuickBookInvoice != null && request.IsQuickBookInvoice.Value))
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", request.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", request.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", request.AFE);
							}
							else
							{
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{OrderedByName}", ftsummaryinvoicedata.FTSummaryInvoice.OrderBy);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{LeaseLocationName}", ftsummaryinvoicedata.FTSummaryInvoice.Lease);
								ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AFE}", ftsummaryinvoicedata.FTSummaryInvoice.AFENo);
							}

							StringBuilder tblFTItem = new StringBuilder();

							foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
							{
								tblFTItem.Append("<tbody>");
								tblFTItem.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.ItemName + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Description + "</td>");
								if (item.ServiceDate != null)
								{
									var serviceDate = item.ServiceDate != null ? item.ServiceDate.Value.ToString("MM/dd/yyyy") : "";
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + serviceDate + "</td>");
								}
								else
								{
									tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'></td>");
								}
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Qty + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Rate + "</td>");
								tblFTItem.Append("<td style='border:1px solid #000000;text-align:center;'>" + item.Amount + "</td>");
								tblFTItem.Append("</tr>");
								tblFTItem.Append("</tbody>");
							}

							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{tbody}", tblFTItem.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{SubTotal}", ftsummaryinvoicedata.FTSummaryInvoice.SubTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{TotalTax}", ftsummaryinvoicedata.FTSummaryInvoice.TaxTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{GrandTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{AmountDueTotal}", ftsummaryinvoicedata.FTSummaryInvoice.GrandTotal.ToString());

							//ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "<div style='page-break-after:always'>&nbsp;</div>");
							ISwithFThtmlFileContent = ISwithFThtmlFileContent.Replace("{pagebreak}", "");

							FTHtml.Append(ISwithFThtmlFileContent);
						}
					}

					OnlyInvociePDF(htmlFileContent, PrintFileName).Wait();

					//if (request.IsStandalone == false)
					//{
					InvoicePDFwithJTForQuickBook(FTHtml.ToString(), PrintWithTicketFileName, jobTicketInvoiceId, isFromAttachment);
					//}
				}
				request.PrintFileName = request.InvoiceFileType == 0 ? "" : PrintFileName.ToString() + ".pdf";
				//if (request.IsStandalone == false)
				//{
				request.PrintWithTicketFileName = request.InvoiceFileType == 0 ? "" : PrintWithTicketFileName.ToString() + ".pdf";
				//}
				//else
				//{
				//    request.PrintWithTicketFileName = "";
				//}

				jobTicketInvoiceFileViewModel.PrintFileName = request.PrintFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(request.PrintFileName, ImageTypeEnum.FTInvoicePDF) : "";
				jobTicketInvoiceFileViewModel.PrintWithTicketFileName = request.PrintWithTicketFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(request.PrintWithTicketFileName, ImageTypeEnum.FTInvoicePDF) : "";
				response.Data = jobTicketInvoiceFileViewModel;
				db.Entry(request).State = EntityState.Modified;
				db.SaveChanges();
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo CombineAndGenerateInvoiceSave - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"Invoice {CommonString.SaveFailedMsg}";
			}
			return response;
		}

		public async Task<ApiResponseModel> GenerateJobTicketPdf(Guid jobTicketId)
		{
			var PrintFileName = Guid.NewGuid();
			ApiResponseModel response = new ApiResponseModel();
			JobTicketInvoiceFileViewModel jobTicketInvoiceFileViewModel = new JobTicketInvoiceFileViewModel();
			try
			{
				SaveDoc doc = new SaveDoc();
				var request = db.JobTicket.FirstOrDefault(p => p.JobTicketId == jobTicketId);
				request.JobTicketPdf = PrintFileName.ToString() + ".pdf";

				var jtDetails = JobTicketDetailForPrint(request.JobTicketId);
				StringBuilder FTHtml = new StringBuilder();
				FTHtml = TicketDetailHTMLForPrint(jtDetails);
				if (!string.IsNullOrWhiteSpace(Convert.ToString(FTHtml)))
				{
					InvoicePDFwithJT(FTHtml.ToString(), PrintFileName, "JobTicketFile").Wait();
				}

				jobTicketInvoiceFileViewModel.PrintFileName = request.JobTicketPdf != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(request.JobTicketPdf, ImageTypeEnum.JobTicketFile) : "";
				response.Data = jobTicketInvoiceFileViewModel;
				db.JobTicket.Update(request);
				db.SaveChanges();
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo CombineAndGenerateInvoiceSave - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"Invoice {CommonString.SaveFailedMsg}";
			}
			return response;
		}

		public ApiResponseModel SendInvoiceToCustomer(Guid invoiceId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var request = db.JobTicketInvoice.FirstOrDefault(p => p.Id == invoiceId);
				if (request != null)
				{
					request.IsEmailed = true;
					request.EmailSendDate = DateTime.Now;
					FieldTicketSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new FieldTicketSummaryInvoiceModelViewModelData();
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

					string term = db.PaymentTerms.FirstOrDefault(p => p.id == request.PaymentCycleId)?.name;

					string invoiceStatus = "Pending";
					if (request.PaymentStatus.HasValue)
					{
						if (request.PaymentStatus.Value == (int)InvoicePaidStatusEnum.Pending)
							invoiceStatus = CommonString.Pending;
						else if (request.PaymentStatus.Value == (int)InvoicePaidStatusEnum.Paid)
							invoiceStatus = CommonString.Paid;
						else if (request.PaymentStatus.Value == (int)InvoicePaidStatusEnum.PartiallyPaid)
							invoiceStatus = CommonString.PartiallyPaid;
					}

					SaveDoc doc = new SaveDoc();
					var customerNmae = db.Customer.FirstOrDefault(p => p.CustomerId == request.CustomerId).CustomerName;
					var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\JobTicketInvoiceCustomer.html";
					string readdata = File.ReadAllText(path);
					var body = readdata.Replace("{{CustomerName}}", customerNmae);
					body = body.Replace("{{InvoiceDate}}", (string.IsNullOrEmpty(request.DocNumber) || request.DocNumber == "?????") ? Convert.ToString(request.InvoiceNo) : request.DocNumber);
					body = body.Replace("{{InvoiceNo}}", Convert.ToString(request.InvoiceNo));
					body = body.Replace("{{InvoiceAmount}}", $"$ {Convert.ToString(request.GrandTotal)}");
					body = body.Replace("{{YourCompanyName}}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
					body = body.Replace("{{DueDate}}", request.DueDate.HasValue ? request.DueDate.Value.ToString("MM/dd/yyyy") : "");
					body = body.Replace("{{Terms}}", term);
					body = body.Replace("{{InvoiceStatus}}", $"{invoiceStatus}");
					body = body.Replace("{{InvoiceBalance}}", $"$ {Convert.ToString(request.Balance)}");
					//doc.GetImageURL(request.PrintFileName, ImageTypeEnum.FTInvoicePDF)
					//string attachmentsFolderPath = Path.Combine(_configuration.GetSection("BaseAPIURL").Value, doc.GetImageURL(jobTicketInvoice.PrintFileName, ImageTypeEnum.FTInvoicePDF));
					string relativePath = string.Empty;
					string fullPath = string.Empty;
					List<Attachment> attachments = new List<Attachment>();
					var documents = db.JobTicketInvoiceDocuments.Where(p => p.InvoiceId == invoiceId && p.IsAttachToEmail == true).ToList();
					if (documents.Any())
					{
						foreach (var item in documents)
						{
							relativePath = doc.GetImageURL(item.FileName, ImageTypeEnum.JobTicketInvoiceDocument);
							fullPath = Path.Combine(_hostEnvironment.ContentRootPath, relativePath.TrimStart('/').Replace("/", "\\"));
							var attachment = new Attachment(fullPath);
							attachment.Name = item.OriginalFileName; // Set the original file name
							attachment.ContentDisposition.FileName = item.OriginalFileName; // Ensure the email uses the original file name
							attachments.Add(attachment);
						}
					}
					relativePath = doc.GetImageURL(request.PrintFileName, ImageTypeEnum.FTInvoicePDF);
					fullPath = Path.Combine(_hostEnvironment.ContentRootPath, relativePath.TrimStart('/').Replace("/", "\\"));
					if (!File.Exists(fullPath))
					{
						var res = GenerateInvoiceFile(invoiceId).Result;
						request = db.JobTicketInvoice.FirstOrDefault(p => p.Id == invoiceId);
						relativePath = doc.GetImageURL(request.PrintFileName, ImageTypeEnum.FTInvoicePDF);
						fullPath = Path.Combine(_hostEnvironment.ContentRootPath, relativePath.TrimStart('/').Replace("/", "\\"));
					}
					var attachmentInv = new Attachment(fullPath);
					string nameOfFile = "Invoice_" + ((string.IsNullOrEmpty(request.DocNumber) || request.DocNumber == "?????") ? Convert.ToString(request.InvoiceNo) : request.DocNumber) + ".pdf";
					attachmentInv.Name = nameOfFile; // Set the original file name
					attachmentInv.ContentDisposition.FileName = nameOfFile; // Ensure the email uses the original file name
																			//attachments.Add(attachment);
					attachments.Add(attachmentInv);

					//BackgroundJob.Enqueue(() => SendEmail(request.CustomerEmail, "Job Ticket Invoice", body, "Rogue Energy Service", attachment));
					string subject = $"{ftsummaryinvoicedata.CompanyDetail.CompanyName} - Invoice # {((string.IsNullOrEmpty(request.DocNumber) || request.DocNumber == "?????") ? Convert.ToString(request.InvoiceNo) : request.DocNumber)}";
					if (!string.IsNullOrEmpty(request.CustomerEmail))
					{
						//_emailHelper.SendEmailMultipleAttchment(request.CustomerEmail, subject, body, "", attachments);
						_emailHelper.SendEmailToCustomer(request.CustomerEmail, subject, body, "", attachments);
						response.Message = "Invoice has been successfully sent to the customer.";
					}
					else
					{
						string customerEmail = db.Customer.FirstOrDefault(p => p.CustomerId == request.CustomerId)?.Email;
						if (!string.IsNullOrEmpty(request.CustomerEmail))
						{
							//_emailHelper.SendEmailMultipleAttchment(customerEmail, subject, body, "", attachments);
							_emailHelper.SendEmailToCustomer(customerEmail, subject, body, "", attachments);
							response.Message = "Invoice has been successfully sent to the customer.";
						}
						else
						{
							response.Code = (int)HttpStatusCode.NotFound;
							response.Message = "Customer Email Address not found.";
						}
					}
					db.JobTicketInvoice.Update(request);
					db.SaveChanges();
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = "Invoice not found.";
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo SendInvoiceToCustomer - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"Invoice send to customer failed.";
			}
			return response;
		}

		public string DownloadInvoiceDocument(long documentId)
		{
			try
			{
				SaveDoc doc = new SaveDoc();
				string fileName = (from pd in db.JobTicketInvoiceDocuments
								   where pd.DocumentId == documentId
								   select pd.FileName
														).FirstOrDefault();
				fileName = doc.GetImageURL(fileName, ImageTypeEnum.JobTicketInvoiceDocument);
				return fileName;
			}
			catch (Exception ex)
			{
				_logger.LogError($"PurchaseOrderInvoiceRepo DownloadVendorPOInvoice - {ex}");
				return null;
			}
		}

		public ApiResponseModel GetByIdCombineAndGenerateInvoice(Guid id, bool isDuplicate = false)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				SaveDoc doc = new SaveDoc();
				JobTicketInvoiceViewModel jobTicketInvoice = (from JTI in db.JobTicketInvoice
															  where JTI.Id == id
															  select new JobTicketInvoiceViewModel()
															  {
																  Id = JTI.Id,
																  CustomerId = JTI.CustomerId,
																  CustomerEmail = JTI.CustomerEmail,
																  BillingAddress = JTI.BillingAddress,
																  PaymentCycleId = JTI.PaymentCycleId,
																  InvoiceNo = JTI.InvoiceNo,
																  DocNumber = JTI.DocNumber,
																  InvoiceDate = JTI.InvoiceDate,
																  DueDate = JTI.DueDate,
																  Description = JTI.Description,
																  CustomerNote = JTI.CustomerNote,
																  SubTotal = JTI.SubTotal,
																  TaxTotal = JTI.TaxTotal,
																  Total = JTI.Total,
																  GrandTotal = JTI.GrandTotal,
																  DiscountType = JTI.DiscountType,
																  Discount = JTI.Discount,
																  InvoiceFileType = JTI.InvoiceFileType,
																  PrintFileName = JTI.PrintFileName,
																  PrintWithTicketFileName = JTI.PrintWithTicketFileName,
																  CreatedBy = JTI.CreatedBy,
																  CreatedDate = JTI.CreatedDate,
																  UpdatedBy = JTI.UpdatedBy,
																  UpdatedDate = JTI.UpdatedDate,
																  IsStandalone = JTI.IsStandalone,
																  SalesTaxId = JTI.SalesTaxId,
																  SalesTaxAmount = JTI.SalesTaxAmount,
																  SalesTaxPercentage = JTI.SalesTaxPercentage,
																  OrderBy = JTI.OrderBy,
																  Lease = JTI.Lease,
																  AFE = JTI.AFE,
																  DepertmentId = JTI.DepertmentId,
																  EnteredInOT = JTI.EnteredInOT,
																  EnteredInOI = JTI.EnteredInOI,
																  EmailedToCustomer = JTI.EmailSendDate,
																  ApprovedInOI = JTI.ApprovedInOI,
																  ApprovedInOT = JTI.ApprovedInOT,
																  EmailedToAP = JTI.EmailedToAP,
																  OrderByLableText = JTI.OrderByLableText,
																  LeaseLableText = JTI.LeaseLableText,
																  AFELableText = JTI.AFELableText,
																  BilingTypeId = JTI.BilingTypeId,
																  JobTicketNos = JTI.JobTicketNos,
																  JobClassTypeId = JTI.JobClassTypeId,
																  Factored = JTI.Factored,
																  ApprovedStatus = JTI.ApprovedStatus,
																  PaymentStatus = JTI.PaymentStatus,
																  Balance = JTI.Balance ?? 0,
																  RejectReason = JTI.RejectReason,
																  ApprovedBy = JTI.ApprovedBy
															  }).FirstOrDefault();
				if (jobTicketInvoice != null)
				{
					var currentInvoiceNo = CommonMethods.ExtractNumbers(jobTicketInvoice.InvoiceNo);
					var relevantInvoices = db.JobTicketInvoice
						.Where(i => i.InvoiceNo != null)
						.Select(i => new { i.Id, i.InvoiceNo })
						.AsEnumerable()
						.Select(i => new { i.Id, NumericInvoiceNo = CommonMethods.ExtractNumbers(i.InvoiceNo) }) // Apply number extraction in memory
						.ToList();
					jobTicketInvoice.PreviousRecordId = relevantInvoices
						.Where(i => i.NumericInvoiceNo < currentInvoiceNo)
						.OrderByDescending(i => i.NumericInvoiceNo)
						.Select(i => i.Id)
						.FirstOrDefault();
					jobTicketInvoice.NextRecordId = relevantInvoices
						.Where(i => i.NumericInvoiceNo > currentInvoiceNo)
						.OrderBy(i => i.NumericInvoiceNo)
						.Select(i => i.Id)
						.FirstOrDefault();
					List<SelectListItem> yesNoList = new List<SelectListItem>
					{
						new SelectListItem{ Text="Yes", Value = "true" },
						new SelectListItem{ Text="No", Value =  "false"},
					};
					jobTicketInvoice.ListOfCustomer = (from c in db.Customer
													   join cm in db.CityMaster on c.CityId equals cm.CityId into aa
													   from cm in aa.DefaultIfEmpty()
													   join sm in db.StateMaster on c.StateId equals sm.StateId into bb
													   from sm in bb.DefaultIfEmpty()
													   join com in db.CountryMaster on c.CountyId equals com.CountryId into cc
													   from com in cc.DefaultIfEmpty()
													   where c.Status == (int)StatusEnum.Active && (c.ISExceptional == true || c.QuickBookId != null)
													   orderby c.CustomerName ascending
													   select new CustomerSelectList()
													   {
														   Text = c.CustomerName,
														   Value = c.CustomerId.ToString(),
														   EmailAddresss = c.Email,
														   InvoiceTypeId = c.InvoiceFileTypeId.HasValue ? Convert.ToString(c.InvoiceFileTypeId.Value) : null,
														   CustomerAddress = $"{c.Address} {cm.CityName} {sm.StateName} {com.CountryName} {c.ZipCode}",
														   PaymentTermId = c.PaymentCycleId
													   }).ToList();
					jobTicketInvoice.ListOfFactored = yesNoList;
					jobTicketInvoice.ListOfBilingType = (from bt in db.FieldTicketBilingType
														 join btbm in db.BilingTypeBranchMapping on bt.BilingTypeId equals btbm.BilingTypeId
														 where bt.Status == (int)StatusEnum.Active && btbm.BranchId == jobTicketInvoice.DepertmentId
														 orderby bt.BilingTypeName ascending
														 select new SelectListItem()
														 {
															 Text = bt.BilingTypeName,
															 Value = bt.BilingTypeId.ToString(),
														 }).ToList();
					jobTicketInvoice.ListOfJobClassType = (from jct in db.JobClassType
														   join jctbm in db.JobClassTypeBranchMapping on jct.JobClassTypeId equals jctbm.JobClassTypeId
														   where jct.Status == (int)StatusEnum.Active && jctbm.BranchId == jobTicketInvoice.DepertmentId
														   orderby jct.JobClassTypeName ascending
														   select new SelectListJTItemOption()
														   {
															   Text = jct.JobClassTypeName,
															   Value = jct.JobClassTypeId.ToString(),
															   IsTaxable = jct.TaxApplicable
														   }).ToList();
					jobTicketInvoice.ListOfPaymentCycle = (from dt in db.PaymentTerms
														   where dt.QuickBookId != null && dt.QuickStatus == true
														   orderby dt.name ascending
														   select new SelectListItem()
														   {
															   Text = dt.name,
															   Value = dt.id.ToString(),
														   }).ToList();
					jobTicketInvoice.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>();
					jobTicketInvoice.ListInvoiceFileType = Common.Helper.CommonMethods.GetEnumLists<InvoiceFileTypeEnum>();
					jobTicketInvoice.ListOfSalesTax = (from st in db.SalesTax
													   where st.Status == (int)StatusEnum.Active && st.QuickBookId != null
													   orderby st.SalesTaxName ascending
													   select new SelectListItem()
													   {
														   Text = st.SalesTaxName,
														   Value = st.SalesTaxId.ToString(),
													   }).ToList();
					jobTicketInvoice.ListOfDepartment = (from dt in db.BranchLocation
														 where dt.Status == (int)StatusEnum.Active && dt.QuickBookId != null
														 orderby dt.BranchLocationName ascending
														 select new SelectListItem()
														 {
															 Text = dt.BranchLocationName,
															 Value = dt.BranchId.ToString(),
														 }).ToList();
					jobTicketInvoice.InvoiceDocument = (from jid in db.JobTicketInvoiceDocuments
														where jid.InvoiceId == jobTicketInvoice.Id
														select new JobTicketInvoiceDocumentsViewModel()
														{
															DocumentId = jid.DocumentId,
															InvoiceId = jid.InvoiceId.Value,
															FileName = jid.FileName,
															OriginalFileName = jid.OriginalFileName,
															ImageFullPath = doc.GetImageURL(jid.FileName, ImageTypeEnum.JobTicketInvoiceDocument),
															IsAttachToEmail = jid.IsAttachToEmail.HasValue ? jid.IsAttachToEmail.Value : false
														}).ToList();
					jobTicketInvoice.ListOfSalesTax.Insert(0, new SelectListItem { Text = "+ Add New Sales Tax", Value = "-1" });
					List<JobTicketInvoiceDetail> JobTicketInvoiceDetail = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == id).OrderBy(p => p.LineNum).ToList();
					var items = db.ItemCode.Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type != (int)Intuit.Ipp.Data.ItemTypeEnum.Group : false));
					var bundles = db.Bundle.Where(b => b.Status == (int)StatusEnum.Active && b.ItemType == (int)BundleItemTypeEnum.Bundles);
					var combinedList = items
				   .Select(dt => new ItemCodeSelectListData
				   {
					   id = dt.ItemCodeId.ToString(),
					   text = dt.ItemName,
					   category = dt.ItemCategoryId.ToString()
				   })
				   .Union(bundles.Select(b => new ItemCodeSelectListData
				   {
					   id = b.Id.ToString(),
					   text = b.BundleName, // Replace with appropriate bundle description field
					   category = string.Empty
				   }));
					int page = 1;
					int pageSize = 25;
					var combinedListFinal = combinedList.OrderBy(dt => dt.text)
														.Skip((page - 1) * pageSize)
														.Take(pageSize)
														.Select(dt => new ItemCodeSelectListData
														{
															id = dt.id.ToString(), // Convert GUID to string
															text = dt.text
														}).ToList();
					var uomList = (from cpd in db.CustomerPriceSheetDetail
								   join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
								   join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
								   where cpd.IsDeleted == false
								   && cp.CustomerId == jobTicketInvoice.CustomerId
								   select new SelectListItem()
								   {
									   Text = uomcv.UnitOfMeasureName,
									   Value = Convert.ToString(uomcv.Id)
								   }).Distinct().ToList();
					var listOfItemClass = (from dt in db.ItemClass
										   where dt.Status == (int)StatusEnum.Active && dt.QuickBookId != null
										   orderby dt.ItemClassName ascending
										   select new SelectListItem()
										   {
											   Text = dt.ItemClassName,
											   Value = dt.ItemClassId.ToString(),
										   }).ToList();
					if (JobTicketInvoiceDetail != null && JobTicketInvoiceDetail.Count > 0)
					{
						foreach (var item in JobTicketInvoiceDetail)
						{
							JobTicketInvoiceDetailViewModel JTINVDetail = new JobTicketInvoiceDetailViewModel();
							JTINVDetail.Id = item.Id;
							JTINVDetail.ItemId = item.ItemId;
							JTINVDetail.ItemName = item.ItemName;
							JTINVDetail.ItemDescription = item.ItemDescription;
							JTINVDetail.SeviceDate = item.SeviceDate;
							JTINVDetail.JobTicketId = item.JobTicketId;
							JTINVDetail.TicketNo = item.TicketNo;
							JTINVDetail.UOMId = item.UOMId;
							JTINVDetail.UOMName = item.UOMName;
							JTINVDetail.Quantity = item.Quantity;
							JTINVDetail.UnitPrice = item.UnitPrice;
							JTINVDetail.IsTaxApply = item.IsTaxApply;
							JTINVDetail.Total = item.Total;
							JTINVDetail.Tax = item.Tax;
							JTINVDetail.IsStandalone = jobTicketInvoice.IsStandalone;
							JTINVDetail.SKU = item.SKU;
							JTINVDetail.ItemClassId = item.JobClassTypeId;
							JTINVDetail.IsBundleItem = item.IsBundleItem;
							JTINVDetail.BundleId = item.ParentItemId;
							if (item.JobClassTypeId != null)
								JTINVDetail.ItemClass = db.ItemClass.FirstOrDefault(p => p.ItemClassId == item.JobClassTypeId.Value)?.ItemClassName;
							JTINVDetail.ListOfItemClass = listOfItemClass;
							JTINVDetail.ListOfItemCode = combinedListFinal;
							if (item.ItemId != Guid.Empty && !JTINVDetail.ListOfItemCode.Any(i => Guid.Parse(i.id) == item.ItemId))
							{
								var selectedItem = combinedList
									.Where(i => i.id == item.ItemId.ToString())
									.Select(i => new ItemCodeSelectListData { id = Convert.ToString(i.id), text = i.text })
									.FirstOrDefault();
								if (selectedItem != null)
								{
									JTINVDetail.ListOfItemCode.Insert(0, selectedItem);
								}
							}
							JTINVDetail.ListOfUOM = uomList;
							jobTicketInvoice.JobTicketInvoiceDetailViewModels.Add(JTINVDetail);
						}
					}
					if (isDuplicate)
					{
						jobTicketInvoice.InvoiceNo = GenerateInvoiceNo() + 1;
						jobTicketInvoice.IsDuplicateInvoice = true;
						jobTicketInvoice.Id = Guid.Empty;
						jobTicketInvoice.DocNumber = "?????";
						foreach (var item in jobTicketInvoice.JobTicketInvoiceDetailViewModels)
						{
							item.Id = Guid.Empty;
						}
					}
					response.Data = jobTicketInvoice;
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetByIdCombineAndGenerateInvoice - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}

		public ApiResponseModel GetSendInvoiceLink(Guid invoiceId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				string webBaseUrl = _configuration.GetValue<string>("WebBaseUrl");
				response.Data = webBaseUrl + "/CustomerInvoice/InvoiceSummary?invoiceId=" + invoiceId;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetSendInvoiceLink - {ex}");
				return response;
			}
			return response;
		}

		public ApiResponseModel SendInvoiceSummaryToCustomer(Guid invoiceId, string summaryUrl)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var request = db.JobTicketInvoice.FirstOrDefault(p => p.Id == invoiceId);
				if (request != null)
				{
					FieldTicketSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new FieldTicketSummaryInvoiceModelViewModelData();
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

					string term = db.PaymentTerms.FirstOrDefault(p => p.id == request.PaymentCycleId)?.name;

					var url = "<a href = " + summaryUrl + "> Click to review .</a>";

					var customerNmae = db.Customer.FirstOrDefault(p => p.CustomerId == request.CustomerId).CustomerName;
					var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\CustomerInvoiceSummary.html";
					string readdata = File.ReadAllText(path);
					var body = readdata.Replace("{{CustomerName}}", customerNmae);
					body = body.Replace("{{InvoiceDate}}", request.InvoiceDate.ToString("MM/dd/yyyy"));
					body = body.Replace("{{InvoiceNo}}", Convert.ToString(request.InvoiceNo));
					body = body.Replace("{{InvoiceAmount}}", $"$ {Convert.ToString(request.GrandTotal)}");
					body = body.Replace("{{YourCompanyName}}", ftsummaryinvoicedata.CompanyDetail.CompanyName);
					body = body.Replace("{{DueDate}}", request.DueDate.HasValue ? request.DueDate.Value.ToString("MM/dd/yyyy") : "");
					body = body.Replace("{{Terms}}", term);
					body = body.Replace("{{CUSTSUMMARYURL}}", url);
					if (!string.IsNullOrEmpty(request.CustomerEmail))
					{
						_emailHelper.SendEmail(request.CustomerEmail, "Job Ticket Invoice", body, "");
						response.Message = "Invoice summary has been successfully sent to the customer.";
					}
					else
					{
						string customerEmail = db.Customer.FirstOrDefault(p => p.CustomerId == request.CustomerId)?.Email;
						if (!string.IsNullOrEmpty(request.CustomerEmail))
						{
							_emailHelper.SendEmail(customerEmail, "Job Ticket Invoice", body, "");
							response.Message = "Invoice summary has been successfully sent to the customer.";
						}
						else
						{
							response.Code = (int)HttpStatusCode.NotFound;
							response.Message = "Customer Email Address not found.";
						}
					}
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = "Invoice not found.";
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo SendInvoiceSummaryToCustomer - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"Invoice summary send to customer failed.";
			}
			return response;
		}

		public ApiResponseModel GetInvoiceSummaryData(Guid invoiceId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var invoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == invoiceId);
				if (invoice != null)
				{
					SaveDoc docs = new SaveDoc();
					string pdfUrl = _configuration.GetSection("BaseAPIURL").Value + "" + docs.GetImageURL(invoice.PrintFileName, ImageTypeEnum.FTInvoicePDF);
					if (!File.Exists(pdfUrl))
					{
						var res = GenerateInvoiceFile(invoiceId).Result;
						var invoicepath = db.JobTicketInvoice.FirstOrDefault(p => p.Id == invoiceId)?.PrintFileName;
						var relativePath = docs.GetImageURL(invoicepath, ImageTypeEnum.FTInvoicePDF);
						pdfUrl = _configuration.GetSection("BaseAPIURL").Value + "" + docs.GetImageURL(invoicepath, ImageTypeEnum.FTInvoicePDF);
					}
					CustomerInvoiceSummaryViewModel invoiceSummaryViewModel = new CustomerInvoiceSummaryViewModel()
					{
						InvoiceId = invoice.Id,
						CompanyData = _CommonRepo.GetFirstCompanayData(),
						InvoicePdfUrl = pdfUrl,
						PaymentStatus = invoice.PaymentStatus ?? 0,
						Balance = invoice.Balance.HasValue ? invoice.Balance.Value : 0,
						InvoiceNo = invoice.IsQuickBookInvoice.Value ? invoice.DocNumber : Convert.ToString(invoice.InvoiceNo),
						InvoiceAmount = invoice.GrandTotal,
						DueDate = invoice.DueDate.HasValue ? invoice.DueDate.Value : DateTime.Now
					};
					response.Data = invoiceSummaryViewModel;
					response.Message = CommonString.Success;
				}
				else
				{
					response.Message = CommonString.NoRecordFound;
					response.Code = (int)HttpStatusCode.NotFound;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetInvoiceSummaryData - {ex}");
				return response;
			}
			return response;
		}

		public string GenerateInvoiceNo()
		{
			string invoiceNo = db.SeriesNoMaster.FirstOrDefault().CustomerInvoiceNo;
			long invoice = 0;
			invoice = CommonMethods.ExtractNumbers(invoiceNo);
			return invoiceNo.Replace(invoice.ToString(), "") + (invoice + 1);
		}

		public ApiResponseModel AddJobTocketInvoiceDetail(long customerId, Guid itemId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var items = db.ItemCode.Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type != (int)Intuit.Ipp.Data.ItemTypeEnum.Group : false)); ;
				var bundles = db.Bundle.Where(b => b.Status == (int)StatusEnum.Active && b.ItemType == (int)BundleItemTypeEnum.Bundles);

				var combinedList = items
			   .Select(dt => new ItemCodeSelectListData
			   {
				   id = dt.ItemCodeId.ToString(),
				   text = dt.ItemName,
				   category = dt.ItemCategoryId.ToString(),
				   isbundle = false
			   })
			   .Union(bundles.Select(b => new ItemCodeSelectListData
			   {
				   id = b.Id.ToString(),
				   text = b.BundleName, // Replace with appropriate bundle description field
				   category = string.Empty,
				   isbundle = true
			   }));

				JobTicketInvoiceDetailViewModel jobTicketInvoiceDetail = new JobTicketInvoiceDetailViewModel();
				int page = 1;
				int pageSize = 25;
				jobTicketInvoiceDetail.ListOfItemCode = combinedList
					  .OrderBy(dt => dt.text)
					  .Skip((page - 1) * pageSize)
					  .Take(pageSize)
					  .Select(dt => new ItemCodeSelectListData
					  {
						  id = dt.id.ToString(), // Convert GUID to string
						  text = dt.text
					  }).ToList();

				// If item not found in List then Add Item in list.
				if (itemId != null && itemId != Guid.Empty)
				{
					if (!jobTicketInvoiceDetail.ListOfItemCode.Any(r => r.id == itemId.ToString()))
					{
						var AddItem = (from i in db.ItemCode
									   where i.ItemCodeId == itemId
									   select new ItemCodeSelectListData
									   {
										   id = i.ItemCodeId.ToString(),
										   text = i.ItemName,
										   category = i.ItemCategoryId.ToString(),
										   isbundle = false
									   }).FirstOrDefault();

						jobTicketInvoiceDetail.ListOfItemCode.Insert(0, AddItem);
					}
				}


				jobTicketInvoiceDetail.ListOfItemClass = (from dt in db.ItemClass
														  where dt.Status == (int)StatusEnum.Active && dt.QuickBookId != null
														  orderby dt.ItemClassName ascending
														  select new SelectListItem()
														  {
															  Text = dt.ItemClassName,
															  Value = dt.ItemClassId.ToString(),
														  }).ToList();
				jobTicketInvoiceDetail.ListOfUOM = (from cpd in db.CustomerPriceSheetDetail
													join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
													join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
													where cpd.IsDeleted == false
													&& cp.CustomerId == customerId
													select new SelectListItem()
													{
														Text = uomcv.UnitOfMeasureName,
														Value = Convert.ToString(uomcv.Id)
													}).Distinct().ToList();
				//jobTicketInvoiceDetail.ItemDescription = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == itemId)?.ItemDescription;
				jobTicketInvoiceDetail.Tax = 0;
				jobTicketInvoiceDetail.Quantity = 0;
				jobTicketInvoiceDetail.UnitPrice = 0;
				jobTicketInvoiceDetail.Total = 0;
				response.Data = jobTicketInvoiceDetail;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddJobTocketInvoiceDetail - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"AddJobTocketInvoiceDetail failed.";
			}
			return response;
		}

		public ApiResponseModel AddBundleItemJTInvoiceDetail(Guid bundleId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var bundle = db.BundleItemMapping.Where(r => r.BundleId == bundleId).ToList();
				response.Message = db.Bundle.FirstOrDefault(p => p.Id == bundleId)?.SalesDescription;
				response.Data = bundle;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddBundleItemJTInvoiceDetail - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"AddBundleItemJTInvoiceDetail failed.";
			}
			return response;
		}

		public ApiResponseModel GetItems(string searchTerm = "", int page = 1, int pageSize = 25)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var query = db.ItemCode.Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type != (int)Intuit.Ipp.Data.ItemTypeEnum.Group : false));

				// Assuming `BundleCode` is the table for bundles
				var bundles = db.Bundle.Where(b => b.Status == (int)StatusEnum.Active && b.ItemType == (int)BundleItemTypeEnum.Bundles);

				var combinedList = query
			   .Select(dt => new ItemCodeSelectListData
			   {
				   id = dt.ItemCodeId.ToString(),
				   text = dt.ItemName,
				   category = dt.ItemCategoryId.ToString(),
				   itemclassid = dt.ItemClassId,
				   isbundle = false
			   })
			   .Union(bundles.Select(b => new ItemCodeSelectListData
			   {
				   id = b.Id.ToString(),
				   text = b.BundleName, // Replace with appropriate bundle description field
				   category = string.Empty,
				   isbundle = true,
				   itemclassid = 0,
			   }));


				if (!string.IsNullOrEmpty(searchTerm))
				{
					combinedList = combinedList.Where(dt => dt.text.Contains(searchTerm));
					//query = query.Where(dt => dt.ItemDescription.Contains(searchTerm));
				}

				var totalRecords = combinedList.Count();
				var itemClasses = combinedList
								  .OrderBy(dt => dt.text)
								  .Skip((page - 1) * pageSize)
								  .Take(pageSize)
								  .Select(dt => new ItemCodeSelectListData
								  {
									  id = dt.id.ToString(),
									  text = dt.text,
									  category = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId.ToString() == dt.category).FullyQualifiedCategoryName,
									  isbundle = dt.isbundle,
									  itemclassid = dt.itemclassid
								  }).ToList();

				ItemCodePaginationModel itemCodePagination = new ItemCodePaginationModel();
				itemCodePagination.results = itemClasses;
				itemCodePagination.pagination = new { more = (page * pageSize) < totalRecords };
				response.Data = itemCodePagination;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetItems - {ex}");
				response.Data = new List<ItemCodeSelectListData>();
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"GetItems failed.";
			}
			return response;
		}

		public ApiResponseModel GetRates(Guid itemCodeId, Guid uomId, long customerId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				decimal rate = (from cpd in db.CustomerPriceSheetDetail
								join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
								join ic in db.ItemCategory on cpd.ItemCategoryId equals ic.ItemCategoryId
								join cls in db.ItemClass on cpd.ItemClassId equals cls.ItemClassId
								join itm in db.ItemCode on cpd.ItemCodeId equals itm.ItemCodeId
								join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
								//join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
								where cpd.IsDeleted == false
								&& cp.CustomerId == customerId && uomcv.Id == uomId && itm.ItemCodeId == itemCodeId
								select cpd.Price).FirstOrDefault();
				response.Data = rate;
				response.Message = $"GetRates success.";
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetRates - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"GetRates failed.";
			}
			return response;
		}

		public ApiResponseModel AddStandaloneInvoice()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				List<SelectListItem> yesNoList = new List<SelectListItem>
					{
						new SelectListItem{ Text="Yes", Value ="true" },
						new SelectListItem{ Text="No", Value = "false" },
					};
				JobTicketInvoiceViewModel jobTicketInvoiceViewModel = new JobTicketInvoiceViewModel();
				jobTicketInvoiceViewModel.ListOfCustomer = (from c in db.Customer
															join cm in db.CityMaster on c.CityId equals cm.CityId into aa
															from cm in aa.DefaultIfEmpty()
															join sm in db.StateMaster on c.StateId equals sm.StateId into bb
															from sm in bb.DefaultIfEmpty()
															join com in db.CountryMaster on c.CountyId equals com.CountryId into cc
															from com in cc.DefaultIfEmpty()
																//join jctbm in db.BranchLocationCustomerMapping on c.CustomerId equals jctbm.CustomerId
															where c.Status == (int)StatusEnum.Active && c.QuickBookId != null
															orderby c.CustomerName ascending
															select new CustomerSelectList()
															{
																Text = c.CustomerName,
																Value = c.CustomerId.ToString(),
																EmailAddresss = c.Email,
																InvoiceTypeId = c.InvoiceFileTypeId.HasValue ? Convert.ToString(c.InvoiceFileTypeId.Value) : null,
																CustomerAddress = $"{c.Address} {cm.CityName} {sm.StateName} {com.CountryName} {c.ZipCode}",
																PaymentTermId = c.PaymentCycleId
															}).ToList();
				jobTicketInvoiceViewModel.ListOfDepartment = (from dt in db.BranchLocation
															  where dt.Status == (int)StatusEnum.Active && dt.QuickBookId != null
															  orderby dt.BranchLocationName ascending
															  select new SelectListItem()
															  {
																  Text = dt.BranchLocationName,
																  Value = dt.BranchId.ToString(),
															  }).ToList();

				jobTicketInvoiceViewModel.ListOfPaymentCycle = (from dt in db.PaymentTerms
																where dt.QuickBookId != null && dt.QuickStatus == true
																orderby dt.name ascending
																select new SelectListItem()
																{
																	Text = dt.name,
																	Value = dt.id.ToString(),
																}).ToList();
				jobTicketInvoiceViewModel.ListOfFactored = yesNoList;

				jobTicketInvoiceViewModel.ListOfDiscountType = Common.Helper.CommonMethods.GetEnumLists<DiscountType>();
				jobTicketInvoiceViewModel.ListInvoiceFileType = Common.Helper.CommonMethods.GetEnumLists<InvoiceFileTypeEnum>();
				jobTicketInvoiceViewModel.DueDate = DateTime.Now;
				jobTicketInvoiceViewModel.IsStandalone = true;
				jobTicketInvoiceViewModel.InvoiceFileType = 3;
				jobTicketInvoiceViewModel.InvoiceDate = DateTime.Now;
				jobTicketInvoiceViewModel.DocNumber = "?????";
				string invoiceNo = GenerateInvoiceNo();
				jobTicketInvoiceViewModel.InvoiceNo = invoiceNo;
				jobTicketInvoiceViewModel.ListOfSalesTax = (from st in db.SalesTax
															where st.Status == (int)StatusEnum.Active && st.QuickBookId != null
															orderby st.SalesTaxName ascending
															select new SelectListItem()
															{
																Text = st.SalesTaxName,
																Value = st.SalesTaxId.ToString(),
															}).ToList();
				jobTicketInvoiceViewModel.ListOfSalesTax.Insert(0, new SelectListItem { Text = "+ Add New Sales Tax", Value = "-1" });
				//jobTicketInvoiceViewModel.ListOfBilingType = (from bt in db.FieldTicketBilingType
				//                                              join btbm in db.BilingTypeBranchMapping on bt.BilingTypeId equals btbm.BilingTypeId
				//                                              where bt.Status == (int)StatusEnum.Active /*&& btbm.BranchId == jobTicketdata.BranchLocationId*/
				//                                              orderby bt.BilingTypeName ascending
				//                                              select new SelectListItem()
				//                                              {
				//                                                  Text = bt.BilingTypeName,
				//                                                  Value = bt.BilingTypeId.ToString(),
				//                                              }).ToList();
				//jobTicketInvoiceViewModel.ListOfJobClassType = (from jct in db.JobClassType
				//                                                join jctbm in db.JobClassTypeBranchMapping on jct.JobClassTypeId equals jctbm.JobClassTypeId
				//                                                where jct.Status == (int)StatusEnum.Active /*&& jctbm.BranchId == jobTicketdata.BranchLocationId*/
				//                                                orderby jct.JobClassTypeName ascending
				//                                                select new SelectListJTItemOption()
				//                                                {
				//                                                    Text = jct.JobClassTypeName,
				//                                                    Value = jct.JobClassTypeId.ToString(),
				//                                                    IsTaxable = jct.TaxApplicable
				//                                                }).ToList();
				if (jobTicketInvoiceViewModel != null)
				{
					response.Data = jobTicketInvoiceViewModel;
					response.Message = "Add StandaloneInvoice Successfully.";
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo AddStandaloneInvoice - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = "AddStandaloneInvoice failed.";
			}
			return response;
		}


		public ApiResponseModel DeleteJobTicketInvoice(Guid Id)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				SaveDoc doc = new SaveDoc();
				JobTicketInvoice jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == Id);
				if (jobTicketInvoice != null)
				{
					List<JobTicketInvoiceDetail> jobTicketInvoiceDetails = db.JobTicketInvoiceDetail.Where(p => p.JobTicketInvoiceId == Id).ToList();
					if (jobTicketInvoiceDetails != null && jobTicketInvoiceDetails.Count > 0)
					{
						db.JobTicketInvoiceDetail.RemoveRange(jobTicketInvoiceDetails);
					}

					// Delete old invoice pdf file
					List<string> deletedlist = new List<string>();
					if (!string.IsNullOrEmpty(jobTicketInvoice.PrintFileName))
						deletedlist.Add(jobTicketInvoice.PrintFileName);

					if (!string.IsNullOrEmpty(jobTicketInvoice.PrintWithTicketFileName))
						deletedlist.Add(jobTicketInvoice.PrintWithTicketFileName);

					if (deletedlist.Count() > 0)
						doc.DeleteImages(deletedlist, ImageTypeEnum.FTInvoicePDF, _hostEnvironment);

					db.JobTicketInvoice.Remove(jobTicketInvoice);
					db.SaveChanges();
					bool IsSyncWithQuickbook = false;
					string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "EnableDeletionOfInvoicesFromSolo")?.Value;
					IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
											bool.Parse(SyncInvoice) : false;
					if (IsSyncWithQuickbook)
					{
						_quickbookRepository.DeleteQuickBookInvoice(jobTicketInvoice.QuickBookInvoiceId);
					}
					response.Message = $"Invoice {CommonString.DeleteMsg}";
					response.Data = jobTicketInvoice.Id;
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo DeleteJobTicketInvoice - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}

		public ApiResponseModel VoidJobTicketInvoice(Guid Id)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				SaveDoc doc = new SaveDoc();
				JobTicketInvoice jobTicketInvoice = db.JobTicketInvoice.FirstOrDefault(p => p.Id == Id);
				if (jobTicketInvoice != null)
				{
					jobTicketInvoice.ApprovedStatus = (int)ApprovedStatusEnum.Void;
					db.JobTicketInvoice.Update(jobTicketInvoice);
					db.SaveChanges();
					bool IsSyncWithQuickbook = false;
					string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "EnableDeletionOfInvoicesFromSolo")?.Value;
					IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
											bool.Parse(SyncInvoice) : false;
					if (IsSyncWithQuickbook)
					{
						_quickbookRepository.DeleteQuickBookInvoice(jobTicketInvoice.QuickBookInvoiceId, true);
					}
					response.Message = $"Invoice status successfully change to Voided.";
					response.Data = jobTicketInvoice.Id;
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo DeleteJobTicketInvoice - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = CommonString.InternalServerError;
			}
			return response;
		}


		#region 3 Type PDF Generate Code

		public FieldTicketSummaryInvoiceModelViewModelData FieldTicketSummary(Guid InvoiceID)
		{
			try
			{

				FieldTicketSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new FieldTicketSummaryInvoiceModelViewModelData();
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

				ftsummaryinvoicedata.FTSummaryInvoice = (from jti in db.JobTicketInvoice
														 join cust in db.Customer on jti.CustomerId equals cust.CustomerId
														 join ct in db.CityMaster on cust.CityId equals ct.CityId into bb
														 from ct in bb.DefaultIfEmpty()
														 join st in db.StateMaster on cust.StateId equals st.StateId into cc
														 from st in cc.DefaultIfEmpty()
														 join cou in db.CountyMaster on cust.CountyId equals cou.CountyId into dd
														 from cou in dd.DefaultIfEmpty()
														 join pc in db.PaymentTerms on jti.PaymentCycleId equals pc.id into aa
														 from pc in aa.DefaultIfEmpty()
														 join u in db.Users on jti.CreatedBy equals u.ID into xx
														 from u in xx.DefaultIfEmpty()
														 join l in db.LeaseLocation on cust.CustomerId equals l.CustomerId into ll
														 from l in ll.DefaultIfEmpty()
														 where jti.Id == InvoiceID
														 select new FieldTicketSummaryInvoiceModel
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
															 Terms = pc.name,
															 OrderBy = u.FirstName + " " + u.LastName,
															 Lease = l.LeaseLocationName,
															 AFENo = l.AFENumber,
															 InvTotal = jti.GrandTotal,
															 SubTotal = jti.SubTotal,
															 TaxTotal = jti.TaxTotal,
															 GrandTotal = jti.GrandTotal,
															 OrderByLableText = jti.OrderByLableText,
															 LeaseLableText = jti.LeaseLableText,
															 AFELableText = jti.AFELableText
														 }).FirstOrDefault();

				if (ftsummaryinvoicedata.FTSummaryInvoice != null)
				{
					if (db.JobTicketInvoiceDetail.Where(x => x.JobTicketInvoiceId == InvoiceID && x.JobTicketId != null).Count() > 0)
					{
						ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem = (from jtid in db.JobTicketInvoiceDetail
																			   join jt in db.JobTicket on jtid.JobTicketId equals jt.JobTicketId
																			   where jtid.JobTicketInvoiceId == InvoiceID //&& jtid.JobTicketId != null
																			   select new InvItem
																			   {
																				   JTId = jtid.JobTicketId,
																				   ItemName = jtid.TicketNo,
																				   Description = jt.Description,
																				   ServiceDate = jt.JobDate,
																				   Qty = 1,
																				   Rate = jt.TotalJobTicketAmount,
																				   Amount = jt.TotalJobTicketAmount
																			   }).ToList();
					}
					else
					{
						ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem = (from jtid in db.JobTicketInvoiceDetail
																				   //join jt in db.JobTicket on jtid.JobTicketId equals jt.JobTicketId
																			   where jtid.JobTicketInvoiceId == InvoiceID //&& jtid.JobTicketId != null
																			   select new InvItem
																			   {
																				   JTId = jtid.JobTicketId,
																				   ItemName = jtid.ItemName,
																				   Description = jtid.ItemDescription,
																				   ServiceDate = null,
																				   Qty = jtid.Quantity,
																				   Rate = jtid.UnitPrice,
																				   Amount = jtid.Total
																			   }).ToList();
					}


					if (ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem.Where(x => x.JTId != null).Count() > 0)
					{
						ftsummaryinvoicedata.JobTicketDetail = JobTicketDetail(ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem, ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo);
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

		public FieldTicketSummaryInvoiceModelViewModelData CombinedItemSummary(Guid InvoiceID)
		{
			try
			{

				FieldTicketSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new FieldTicketSummaryInvoiceModelViewModelData();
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

				ftsummaryinvoicedata.FTSummaryInvoice = (from jti in db.JobTicketInvoice
														 join cust in db.Customer on jti.CustomerId equals cust.CustomerId
														 join ct in db.CityMaster on cust.CityId equals ct.CityId into bb
														 from ct in bb.DefaultIfEmpty()
														 join st in db.StateMaster on cust.StateId equals st.StateId into cc
														 from st in cc.DefaultIfEmpty()
														 join cou in db.CountyMaster on cust.CountyId equals cou.CountyId into dd
														 from cou in dd.DefaultIfEmpty()
														 join pc in db.PaymentTerms on jti.PaymentCycleId equals pc.id into aa
														 from pc in aa.DefaultIfEmpty()
														 join u in db.Users on jti.CreatedBy equals u.ID
														 join l in db.LeaseLocation on cust.CustomerId equals l.CustomerId into ll
														 from l in ll.DefaultIfEmpty()
														 where jti.Id == InvoiceID
														 select new FieldTicketSummaryInvoiceModel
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
															 Terms = pc.name,
															 OrderBy = u.FirstName + " " + u.LastName,
															 Lease = l.LeaseLocationName,
															 AFENo = l.AFENumber,
															 InvTotal = jti.GrandTotal,
															 SubTotal = jti.SubTotal,
															 TaxTotal = jti.TaxTotal,
															 GrandTotal = jti.GrandTotal,
															 OrderByLableText = jti.OrderByLableText,
															 LeaseLableText = jti.LeaseLableText,
															 AFELableText = jti.AFELableText
														 }).FirstOrDefault();

				if (ftsummaryinvoicedata.FTSummaryInvoice != null)
				{

					var joinedData = (from jtid in db.JobTicketInvoiceDetail
										  ////join jt in db.JobTicket on jtid.JobTicketId equals jt.JobTicketId into JTT
										  ////from jt in JTT.DefaultIfEmpty() 
									  where jtid.JobTicketInvoiceId == InvoiceID //&& jtid.JobTicketId != null
									  select new InvItem
									  {
										  JTId = jtid.JobTicketId,
										  ItemName = jtid.ItemName,
										  UOMName = jtid.UOMName,
										  Description = jtid.ItemDescription, //jt.Description
										  ServiceDate = jtid.SeviceDate, //jt.SeviceDate
										  Qty = jtid.Quantity,
										  Rate = jtid.UnitPrice,
										  Amount = jtid.Total,
										  IsBundleItem = jtid.IsBundleItem,
										  ParentId = jtid.ParentItemId
									  }).ToList();

					#region Without Bundle Code OLD Grouping
					////var groupedData = from data in joinedData
					////                  group data by new { data.ItemName, data.UOMName, data.Rate, data.ServiceDate }
					////                  into pg
					////                  select new InvItem
					////                  {
					////                      ItemName = pg.Key.ItemName,
					////                      ServiceDate = pg.Key.ServiceDate,
					////                      Qty = pg.Sum(x => x.Qty),
					////                      Rate = pg.Average(x => x.Rate),
					////                      Amount = pg.Sum(x => x.Amount)
					////                  };
					#endregion

					ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem = joinedData.Where(r => r.IsBundleItem == false || r.ParentId == null).ToList(); ////groupedData.ToList();

					// OLD CODE 
					////foreach (var item in ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem)
					////{
					////    var desc = joinedData.Where(x => x.ItemName == item.ItemName).Select(x => x.Description).FirstOrDefault();
					////    item.Description = desc;
					////}

					if (joinedData.Where(x => x.JTId != null).Count() > 0)
					{
						ftsummaryinvoicedata.JobTicketDetail = JobTicketDetail(joinedData, ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo);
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

		public FieldTicketSummaryInvoiceModelViewModelData ItemDetailSummary(Guid InvoiceID)
		{
			try
			{

				FieldTicketSummaryInvoiceModelViewModelData ftsummaryinvoicedata = new FieldTicketSummaryInvoiceModelViewModelData();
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

				ftsummaryinvoicedata.FTSummaryInvoice = (from jti in db.JobTicketInvoice
														 join cust in db.Customer on jti.CustomerId equals cust.CustomerId
														 join ct in db.CityMaster on cust.CityId equals ct.CityId into bb
														 from ct in bb.DefaultIfEmpty()
														 join st in db.StateMaster on cust.StateId equals st.StateId into cc
														 from st in cc.DefaultIfEmpty()
														 join cou in db.CountyMaster on cust.CountyId equals cou.CountyId into dd
														 from cou in dd.DefaultIfEmpty()
														 join pc in db.PaymentTerms on jti.PaymentCycleId equals pc.id into aa
														 from pc in aa.DefaultIfEmpty()
														 join u in db.Users on jti.CreatedBy equals u.ID
														 join l in db.LeaseLocation on cust.CustomerId equals l.CustomerId into ll
														 from l in ll.DefaultIfEmpty()
														 where jti.Id == InvoiceID
														 select new FieldTicketSummaryInvoiceModel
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
															 Terms = pc.name,
															 OrderBy = u.FirstName + " " + u.LastName,
															 Lease = l.LeaseLocationName,
															 AFENo = l.AFENumber,
															 InvTotal = jti.GrandTotal,
															 SubTotal = jti.SubTotal,
															 TaxTotal = jti.TaxTotal,
															 GrandTotal = jti.GrandTotal,
															 OrderByLableText = jti.OrderByLableText,
															 LeaseLableText = jti.LeaseLableText,
															 AFELableText = jti.AFELableText
														 }).FirstOrDefault();

				if (ftsummaryinvoicedata.FTSummaryInvoice != null)
				{

					if (db.JobTicketInvoiceDetail.Where(x => x.JobTicketInvoiceId == InvoiceID && x.JobTicketId != null).Count() > 0)
					{
						ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem = (from jtid in db.JobTicketInvoiceDetail
																			   join jt in db.JobTicket on jtid.JobTicketId equals jt.JobTicketId
																			   where jtid.JobTicketInvoiceId == InvoiceID //&& jtid.JobTicketId != null
																			   select new InvItem
																			   {
																				   JTId = jtid.JobTicketId,
																				   ItemName = jtid.ItemName,
																				   Description = jtid.ItemDescription,
																				   ServiceDate = jt.JobDate,
																				   Qty = jtid.Quantity,
																				   Rate = jtid.UnitPrice,
																				   Amount = jtid.Total
																			   }).ToList();
					}
					else
					{
						ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem = (from jtid in db.JobTicketInvoiceDetail
																				   //join jt in db.JobTicket on jtid.JobTicketId equals jt.JobTicketId
																			   where jtid.JobTicketInvoiceId == InvoiceID //&& jtid.JobTicketId != null
																			   select new InvItem
																			   {
																				   JTId = jtid.JobTicketId,
																				   ItemName = jtid.ItemName,
																				   Description = jtid.ItemDescription,
																				   ServiceDate = jtid.SeviceDate,
																				   Qty = jtid.Quantity,
																				   Rate = jtid.UnitPrice,
																				   Amount = jtid.Total
																			   }).ToList();
					}



					if (ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem.Where(x => x.JTId != null).Count() > 0)
					{
						ftsummaryinvoicedata.JobTicketDetail = JobTicketDetail(ftsummaryinvoicedata.FTSummaryInvoice.ListOfInvItem, ftsummaryinvoicedata.FTSummaryInvoice.InvoiceNo);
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

		public List<FieldTicketInvoiceModel> JobTicketDetail(List<InvItem> ListOfInv, string InvNo)
		{
			List<FieldTicketInvoiceModel> ftinvLST = new List<FieldTicketInvoiceModel>();

			var JTids = ListOfInv.GroupBy(x => x.JTId).Select(x => x.First()).ToList();

			foreach (var item in JTids)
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
						 where jt.JobTicketId == item.JTId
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
												   where jte.JobTicketId == item.JTId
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
														  where jtf.JobTicketId == item.JTId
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
															   where jte.JobTicketId == item.JTId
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
														 where jth.JobTicketId == item.JTId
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
															where jts.JobTicketId == item.JTId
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
															 where jtm.JobTicketId == item.JTId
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

		private FieldTicketInvoiceModel JobTicketDetailForPrint(Guid jobTicketId)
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
					 where jt.JobTicketId == jobTicketId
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
						 BillingType = bt.BilingTypeName,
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
											   where jte.JobTicketId == jobTicketId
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
													  where jtf.JobTicketId == jobTicketId
													  select new Equipment()
													  {
														  Name = icn.ItemName,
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
														   where jte.JobTicketId == jobTicketId
														   select new Equipment()
														   {
															   Name = icn.ItemName,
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
													 where jth.JobTicketId == jobTicketId
													 select new Equipment()
													 {
														 Name = icn.ItemName,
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
														where jts.JobTicketId == jobTicketId
														select new Equipment()
														{
															Name = icn.ItemName,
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
														 where jtm.JobTicketId == jobTicketId
														 select new Equipment()
														 {
															 Name = icn.ItemName,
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
				#region JobTicketDocuments
				if (db.JobTicketDocuments.Any(c => c.JobTicketId == jobTicketId))
				{
					SaveDoc doc = new SaveDoc();
					string domainURL = _options.BaseAPIURL;
					List<JobTicketDocuments> jobTicketDocuments = db.JobTicketDocuments.AsNoTracking().Where(c => c.JobTicketId == jobTicketId).ToList();
					foreach (var item in jobTicketDocuments)
					{
						item.FileName = domainURL + doc.GetImageURL(item.FileName, ImageTypeEnum.JobTicketDocuments);
					}
					ftinv.ListOfJobTicketDocument.AddRange(jobTicketDocuments);
				}
				#endregion
			}
			return ftinv;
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
				if (jtditem != null)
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
			}

			return FTHtml;
		}

		private StringBuilder TicketDetailHTMLForPrint(FieldTicketInvoiceModel JobTicketDetail)
		{
			StringBuilder FTHtml = new StringBuilder();
			int i = 0;
			SaveDoc doc = new SaveDoc();
			string LogoImagename = db.Company.FirstOrDefault()?.LogoImageUrl;
			var compurl = LogoImagename != null ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(LogoImagename, ImageTypeEnum.CompanyProfileLogo) : _configuration.GetSection("WebBaseUrl").Value + "" + "/images/NoImage103x52.png";
			if (!string.IsNullOrEmpty(compurl))
				compurl = CommonMethods.ImageUrlToBase64(compurl).Result;
			if (JobTicketDetail != null)
			{
				decimal InvTotal = 0;
				i++;
				string DetailTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/JTDetail.html");
				string DetailhtmlFileContent = string.Empty;

				using (System.IO.StreamReader file = new System.IO.StreamReader(DetailTemplatesPath))
					DetailhtmlFileContent = file.ReadToEnd();

				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");

				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{JobTicketNo}", JobTicketDetail.JobTicketNo);
				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{CreatedDate}", JobTicketDetail.JobDate.ToString("MMMM dd, yyyy"));
				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{CustomerName}", JobTicketDetail.Customer);
				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{OrderedBy}", JobTicketDetail.OrderBy);
				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{SupervisorName}", JobTicketDetail.Supervisor);
				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{ClassName}", JobTicketDetail.ClassName);
				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{LeaseLocationName}", JobTicketDetail.Lease);
				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{AFENumber}", JobTicketDetail.AFE);
				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{BranchLocation}", JobTicketDetail.YardLocation);
				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{Gen}", JobTicketDetail.Gen);
				DetailhtmlFileContent = DetailhtmlFileContent.Replace("{BilingType}", JobTicketDetail.BillingType);
				//DetailhtmlFileContent = DetailhtmlFileContent.Replace("{InvoiceNumber}", JobTicketDetail.InvocieNo.ToString());

				FTHtml.Append(DetailhtmlFileContent);

				if (JobTicketDetail.ListOfLabor.Count() > 0)
				{
					string LaborTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/Labor.html");

					string LaborhtmlFileContent = string.Empty;

					using (System.IO.StreamReader file = new System.IO.StreamReader(LaborTemplatesPath))
						LaborhtmlFileContent = file.ReadToEnd();

					StringBuilder stlabor = new StringBuilder();

					foreach (var item in JobTicketDetail.ListOfLabor)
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
					LaborhtmlFileContent = LaborhtmlFileContent.Replace("{Total}", JobTicketDetail.ListOfLabor.Sum(x => x.Total).ToString());

					StringBuilder sttotal = new StringBuilder();
					sttotal.Append("<tr>");
					sttotal.Append("<td style='font-weight:bold;'>Labor Total</td>");
					sttotal.Append("<td>$" + JobTicketDetail.ListOfLabor.Sum(x => x.Total).ToString() + "</td>");
					sttotal.Append("</tr>");

					InvTotal = InvTotal + JobTicketDetail.ListOfLabor.Sum(x => x.Total);

					FTHtml = FTHtml.Replace("{LaborTotal}", sttotal.ToString());
					FTHtml = FTHtml.Replace("{Labor}", LaborhtmlFileContent);
				}
				else
				{
					FTHtml = FTHtml.Replace("{LaborTotal}", "");
					FTHtml = FTHtml.Replace("{Labor}", "");
				}

				string CommonTemplatesPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/CommonEquFltHMS.html");

				if (JobTicketDetail.ListOfEquipment.Count() > 0)
				{
					string commonhtmlFileContent = string.Empty;

					using (System.IO.StreamReader file = new System.IO.StreamReader(CommonTemplatesPath))
						commonhtmlFileContent = file.ReadToEnd();

					commonhtmlFileContent = commonhtmlFileContent.Replace("{TitleName}", "Equipment");

					StringBuilder stlequ = new StringBuilder();

					foreach (var item in JobTicketDetail.ListOfEquipment)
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
					commonhtmlFileContent = commonhtmlFileContent.Replace("{Total}", JobTicketDetail.ListOfEquipment.Sum(x => x.Total).ToString());


					StringBuilder sttotal = new StringBuilder();
					sttotal.Append("<tr>");
					sttotal.Append("<td style='font-weight:bold;'>Equipment Total</td>");
					sttotal.Append("<td>$" + JobTicketDetail.ListOfEquipment.Sum(x => x.Total).ToString() + "</td>");
					sttotal.Append("</tr>");
					InvTotal = InvTotal + JobTicketDetail.ListOfEquipment.Sum(x => x.Total);

					FTHtml = FTHtml.Replace("{EquipmentTotal}", sttotal.ToString());
					FTHtml = FTHtml.Replace("{FTEquipment}", commonhtmlFileContent);
				}
				else
				{
					FTHtml = FTHtml.Replace("{EquipmentTotal}", "");
					FTHtml = FTHtml.Replace("{FTEquipment}", "");
				}

				if (JobTicketDetail.ListOfFleet.Count() > 0)
				{
					string commonhtmlFileContent = string.Empty;

					using (System.IO.StreamReader file = new System.IO.StreamReader(CommonTemplatesPath))
						commonhtmlFileContent = file.ReadToEnd();

					commonhtmlFileContent = commonhtmlFileContent.Replace("{TitleName}", "Fleets");

					StringBuilder stlequ = new StringBuilder();

					foreach (var item in JobTicketDetail.ListOfFleet)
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
					commonhtmlFileContent = commonhtmlFileContent.Replace("{Total}", JobTicketDetail.ListOfFleet.Sum(x => x.Total).ToString());

					StringBuilder sttotal = new StringBuilder();
					sttotal.Append("<tr>");
					sttotal.Append("<td style='font-weight:bold;'>Fleets Total</td>");
					sttotal.Append("<td>$" + JobTicketDetail.ListOfFleet.Sum(x => x.Total).ToString() + "</td>");
					sttotal.Append("</tr>");
					InvTotal = InvTotal + JobTicketDetail.ListOfFleet.Sum(x => x.Total);

					FTHtml = FTHtml.Replace("{FleetsTotal}", sttotal.ToString());
					FTHtml = FTHtml.Replace("{FTFleets}", commonhtmlFileContent);
				}
				else
				{
					FTHtml = FTHtml.Replace("{FleetsTotal}", "");
					FTHtml = FTHtml.Replace("{FTFleets}", "");

				}
				if (JobTicketDetail.ListOfHaul.Count() > 0)
				{
					string commonhtmlFileContent = string.Empty;

					using (System.IO.StreamReader file = new System.IO.StreamReader(CommonTemplatesPath))
						commonhtmlFileContent = file.ReadToEnd();

					commonhtmlFileContent = commonhtmlFileContent.Replace("{TitleName}", "Hauls");

					StringBuilder stlequ = new StringBuilder();

					foreach (var item in JobTicketDetail.ListOfHaul)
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
					commonhtmlFileContent = commonhtmlFileContent.Replace("{Total}", JobTicketDetail.ListOfHaul.Sum(x => x.Total).ToString());

					StringBuilder sttotal = new StringBuilder();
					sttotal.Append("<tr>");
					sttotal.Append("<td style='font-weight:bold;'>Hauls Total</td>");
					sttotal.Append("<td>$" + JobTicketDetail.ListOfHaul.Sum(x => x.Total).ToString() + "</td>");
					sttotal.Append("</tr>");
					InvTotal = InvTotal + JobTicketDetail.ListOfHaul.Sum(x => x.Total);

					FTHtml = FTHtml.Replace("{HaulsTotal}", sttotal.ToString());
					FTHtml = FTHtml.Replace("{FtHauls}", commonhtmlFileContent);
				}
				else
				{
					FTHtml = FTHtml.Replace("{HaulsTotal}", "");
					FTHtml = FTHtml.Replace("{FtHauls}", "");
				}

				if (JobTicketDetail.ListOfService.Count() > 0)
				{
					string commonhtmlFileContent = string.Empty;

					using (System.IO.StreamReader file = new System.IO.StreamReader(CommonTemplatesPath))
						commonhtmlFileContent = file.ReadToEnd();

					commonhtmlFileContent = commonhtmlFileContent.Replace("{TitleName}", "Services");

					StringBuilder stlequ = new StringBuilder();

					foreach (var item in JobTicketDetail.ListOfService)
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
					commonhtmlFileContent = commonhtmlFileContent.Replace("{Total}", JobTicketDetail.ListOfService.Sum(x => x.Total).ToString());

					StringBuilder sttotal = new StringBuilder();
					sttotal.Append("<tr>");
					sttotal.Append("<td style='font-weight:bold;'>Services Total</td>");
					sttotal.Append("<td>$" + JobTicketDetail.ListOfService.Sum(x => x.Total).ToString() + "</td>");
					sttotal.Append("</tr>");
					InvTotal = InvTotal + JobTicketDetail.ListOfService.Sum(x => x.Total);

					FTHtml = FTHtml.Replace("{ServicesTotal}", sttotal.ToString());
					FTHtml = FTHtml.Replace("{FtServicesl}", commonhtmlFileContent);
				}
				else
				{
					FTHtml = FTHtml.Replace("{ServicesTotal}", "");
					FTHtml = FTHtml.Replace("{FtServicesl}", "");
				}

				if (JobTicketDetail.ListOfMaterial.Count() > 0)
				{
					string commonhtmlFileContent = string.Empty;

					using (System.IO.StreamReader file = new System.IO.StreamReader(CommonTemplatesPath))
						commonhtmlFileContent = file.ReadToEnd();

					commonhtmlFileContent = commonhtmlFileContent.Replace("{TitleName}", "Materials");

					StringBuilder stlequ = new StringBuilder();

					foreach (var item in JobTicketDetail.ListOfMaterial)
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
					commonhtmlFileContent = commonhtmlFileContent.Replace("{Total}", JobTicketDetail.ListOfMaterial.Sum(x => x.Total).ToString());

					StringBuilder sttotal = new StringBuilder();
					sttotal.Append("<tr>");
					sttotal.Append("<td style='font-weight:bold;'>Materials Total</td>");
					sttotal.Append("<td>$" + JobTicketDetail.ListOfMaterial.Sum(x => x.Total).ToString() + "</td>");
					sttotal.Append("</tr>");
					InvTotal = InvTotal + JobTicketDetail.ListOfMaterial.Sum(x => x.Total);

					FTHtml = FTHtml.Replace("{MaterialsTotal}", sttotal.ToString());
					FTHtml = FTHtml.Replace("{FTMaterials}", commonhtmlFileContent);
				}
				else
				{
					FTHtml = FTHtml.Replace("{MaterialsTotal}", "");
					FTHtml = FTHtml.Replace("{FTMaterials}", "");
				}

				FTHtml = FTHtml.Replace("{InvoiceTotal}", InvTotal.ToString());
				FTHtml = FTHtml.Replace("{Description}", JobTicketDetail.Description);

				StringBuilder imageGrid = new StringBuilder();
				if (JobTicketDetail.ListOfJobTicketDocument != null)
				{
					foreach (var jobTicketDocument in JobTicketDetail.ListOfJobTicketDocument)
					{
						imageGrid.Append($@"
        <table width='100%' style='page-break-before: always;border: none;height: 800px;'>
            <tr>
                <td style='padding: 0; vertical-align: middle; text-align: center;height: 800px;'>
                    <img src='{jobTicketDocument.FileName}' style='width:100%; height:auto; border:none;max-height: 600px' />
                </td>
            </tr>
            <tr>
                <td>
                    Latitude: {jobTicketDocument.Latitude} Longitude: {jobTicketDocument.Longitude} <br />
{jobTicketDocument.CreatedDate}
                </td>
</tr>
        </table>");
					}
				}
				FTHtml = FTHtml.Replace("{Images}", imageGrid.ToString());


			}

			return FTHtml;
		}

		public async System.Threading.Tasks.Task OnlyInvociePDF(string htmlFileContent, Guid PrintFileName)
		{
			string imgSubFolder = "JobticketInvoice";

			var folderPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", imgSubFolder));
			if (!System.IO.Directory.Exists(folderPath))
			{
				System.IO.Directory.CreateDirectory(folderPath);
			}

			#region Invoie Summary PDF
			if (htmlFileContent != string.Empty)
			{
				string jtfilename = "/" + PrintFileName.ToString() + ".pdf";

				var renderer = new HtmlToPdf();
				renderer.PrintOptions = new PdfPrintOptions
				{
					DPI = 300
				};
				var pdf = await renderer.RenderHtmlAsPdfAsync(htmlFileContent);

				byte[] pdfbyteArray = pdf.BinaryData;

				System.IO.FileStream files = System.IO.File.Create(folderPath + jtfilename);
				files.Write(pdfbyteArray, 0, pdfbyteArray.Length);
				files.Close();
			}
			#endregion Invoie Summary PDF
		}

		public async System.Threading.Tasks.Task InvoicePDFwithJT(string FTHtml, Guid PrintWithTicketFileName, string imgSubFolder = "JobticketInvoice")
		{
			#region Invocie Summary with FT PDF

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

		public void InvoicePDFwithJTForQuickBook(string FTHtml, Guid PrintWithTicketFileName, Guid? invoiceId = null, bool isFromDoc = false)
		{
			#region Invocie Summary with FT PDF

			string imgSubFolder = "JobticketInvoice";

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
				var pdf = renderer.RenderHtmlAsPdfAsync(FTHtml).Result;

				byte[] FTpdf = pdf.BinaryData;

				System.IO.FileStream FTfiles = System.IO.File.Create(folderPath + FTfilename);
				FTfiles.Write(FTpdf, 0, FTpdf.Length);
				FTfiles.Close();
				if (isFromDoc)
				{
					MergePDFs(folderPath + FTfilename, invoiceId.Value);
				}
			}
			#endregion  Invocie Summary with FT PDF
		}

		private void MergePDFs(string mainPdf, Guid invoiceId)
		{
			using (PdfSharp.Pdf.PdfDocument outputDocument = new PdfSharp.Pdf.PdfDocument())
			{
				using (PdfSharp.Pdf.PdfDocument pdf1Doc = PdfSharp.Pdf.IO.PdfReader.Open(mainPdf, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import))
				{
					foreach (PdfSharp.Pdf.PdfPage page in pdf1Doc.Pages)
					{
						outputDocument.AddPage(page);
					}
				}

				var query = db.JobTicketInvoiceDocuments.Where(p => p.InvoiceId == invoiceId)
				  .AsEnumerable() // Converts query to in-memory processing
				  .Select(doc1 => new
				  {
					  OriginalFileName = doc1.FileName,
					  TicketNumber = !string.IsNullOrEmpty(doc1.OriginalFileName) && doc1.OriginalFileName.Contains("#")
						  ? ExtractTicketNumber(doc1.OriginalFileName) // Calls helper method
						  : null
				  }).Where(p => p.TicketNumber != null).ToList();
				SaveDoc doc = new SaveDoc();
				foreach (var item in query)
				{
					string relativePath = doc.GetImageURL(item.OriginalFileName, ImageTypeEnum.JobTicketInvoiceDocument);
					string fullPath = Path.Combine(_hostEnvironment.ContentRootPath, relativePath.TrimStart('/').Replace("/", "\\"));
					using (PdfSharp.Pdf.PdfDocument pdf2Doc = PdfSharp.Pdf.IO.PdfReader.Open(fullPath, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import))
					{
						foreach (PdfSharp.Pdf.PdfPage page in pdf2Doc.Pages)
						{
							outputDocument.AddPage(page);
						}
					}
				}

				outputDocument.Save(mainPdf);
			}
		}

		private string ExtractTicketNumber(string fileName)
		{
			int hashIndex = fileName.IndexOf("#");
			if (hashIndex == -1)
				return null;

			int spaceIndex = fileName.IndexOf(" ", hashIndex + 1);
			if (spaceIndex == -1)
				spaceIndex = fileName.Length;

			return fileName.Substring(hashIndex + 1, spaceIndex - hashIndex - 1);
		}
		#endregion


		public ApiResponseModel FillICustomerPaymentCycle(long customerId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				CustomerDetailInvoice customerDetailInvoice = new CustomerDetailInvoice();
				customerDetailInvoice.ItemclassList = (from cp in db.CustomerPaymentCycle
													   where cp.Status == (int)StatusEnum.Active
													   && cp.CustomerId == customerId
													   orderby cp.PaymentCycleName ascending
													   select new SelectListItem
													   {
														   Text = cp.PaymentCycleName,
														   Value = cp.PaymentCycleId.ToString()
													   }).ToList();
				Customer customer = db.Customer.FirstOrDefault(p => p.CustomerId == customerId);
				customerDetailInvoice.PaymentCycleId = customer.PaymentCycleId;
				//string termsName = db.CustomerPaymentCycle.Where(p => p.PaymentCycleId == customer.PaymentCycleId).Select(p => p.PaymentCycleName).FirstOrDefault();
				//int days = Int32.Parse(Regex.Match(termsName, @"\d+").Value);
				if (customerDetailInvoice != null)
				{
					response.Data = customerDetailInvoice;
					response.Message = "FillICustomerPaymentCycle Success.";
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillICustomerPaymentCycle - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"FillICustomerPaymentCycle failed.";
			}
			return response;
		}

		public ApiResponseModel FillChangeOrderRequest(Guid projectId)
		{
			ApiResponseModel response = new ApiResponseModel();
			FillChangeOrderViewModel fillChangeOrderViewModel = new FillChangeOrderViewModel();
			try
			{
				fillChangeOrderViewModel.ListOfChangeOrder = (from cp in db.ChangeOrderRequest
															  where cp.ApprovedStatus == (int)ApprovedStatusEnum.Approved
															  && cp.ProjectId == projectId
															  orderby cp.ChangeOrderName ascending
															  select new SelectListItem
															  {
																  Text = cp.ChangeOrderName,
																  Value = cp.ChangeOrderId.ToString()
															  }).ToList();

				fillChangeOrderViewModel.LeaseLocationId = db.Project.FirstOrDefault(p => p.ProjectId == projectId).LeaseLocationId.Value;
				if (fillChangeOrderViewModel.ListOfChangeOrder != null)
				{
					response.Data = fillChangeOrderViewModel;
					response.Message = "FillChangeOrderRequest Success.";
				}
				else
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillChangeOrderRequest - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"FillChangeOrderRequest failed.";
			}
			return response;
		}

		public ApiResponseModel FillChangeOrderBidClass(Guid changeOrderRequestId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				FillBidClassViewModel fillBidClassViewModel = new FillBidClassViewModel();
				fillBidClassViewModel.ListOfBidClass = (from bd in db.ChangeOrderBidItemDetail
														join bcm in db.BidClassMaster on bd.BidClassId equals bcm.BidClassId
														where bcm.Status == (int)StatusEnum.Active
														where bd.ChangeOrderRequestId == changeOrderRequestId
														orderby bcm.BidClassName
														select new SelectListItem
														{
															Text = bcm.BidClassName,
															Value = bcm.BidClassId.ToString(),
														}).Distinct().ToList();

				//fillBidClassViewModel.LeaseLocationId = db.Project.FirstOrDefault(p => p.ProjectId == projectId).LeaseLocationId.Value;

				if (fillBidClassViewModel.ListOfBidClass == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = fillBidClassViewModel;
					response.Message = "FillChangeOrderBidClass Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillChangeOrderBidClass - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"FillChangeOrderBidClass failed.";
				response.Data = new List<SelectListItem>();
			}
			return response;
		}

		public ApiResponseModel FillChangeOrderBidItem(Guid changeOrderRequestId, Guid bidClassId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				List<SelectListItem> listOfBidItem = new List<SelectListItem>();

				listOfBidItem = (from bd in db.ChangeOrderBidItemDetail
								 join bci in db.BidItemMaster on bd.BidItemId equals bci.BidItemId
								 where bci.Status == (int)StatusEnum.Active
								 orderby bci.BidItemName
								 where bd.ChangeOrderRequestId == changeOrderRequestId && bci.BidClassId == bidClassId
								 select new SelectListItem
								 {
									 Text = bci.BidItemName,
									 Value = bci.BidItemId.ToString(),
								 }).Distinct().ToList();
				if (listOfBidItem == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = listOfBidItem;
					response.Message = "FillChangeOrderBidItem Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo FillChangeOrderBidItem - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"FillChangeOrderBidItem failed.";
				response.Data = new List<SelectListItem>();
			}
			return response;
		}

		public ApiResponseModel GetAllCustomersList()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfCustomer = (from j in db.JobTicket
									  join c in db.Customer on j.CustomerId equals c.CustomerId
									  //where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									  orderby c.CustomerName ascending
									  select new SelectListItem()
									  {
										  Text = c.CustomerName,
										  Value = c.CustomerId.ToString(),
									  }).Distinct().ToList();


				if (ListOfCustomer == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = ListOfCustomer;
					response.Message = "CustomersList Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllCustomersList - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"CustomersList failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}

		public ApiResponseModel GetAllSupervisorsList()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfSupervisor = (from j in db.JobTicket
										join u in db.Employee on j.SupervisorId equals u.ID // Emp title is supervisour then get user.
										join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
										where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true
										orderby u.FirstName + ' ' + u.LastName ascending
										select new SelectListItem()
										{
											Text = u.FirstName + ' ' + u.LastName,
											Value = u.ID.ToString(),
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
					response.Message = "SupervisorsList Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllSupervisorsList - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"SupervisorsList failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}

		public ApiResponseModel GetAllLeaseLocsList()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfLeaselocations = (from j in db.JobTicket
											join r in db.LeaseLocation on j.LeaseLocationId equals r.LeaseLocationId
											orderby r.LeaseLocationName ascending
											select new SelectListItem()
											{
												Text = r.LeaseLocationName,
												Value = r.LeaseLocationId.ToString(),
											}).Distinct().ToList();

				if (ListOfLeaselocations == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = ListOfLeaselocations;
					response.Message = "LeaseLocsList Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllLeaseLocsList - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"LeaseLocsList failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}

		public ApiResponseModel GetAllBillTypesList()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfBilingType = (from j in db.JobTicket
										join bt in db.FieldTicketBilingType on j.BillingTypeId equals bt.BilingTypeId
										where bt.Status != (int)StatusEnum.Deleted
										orderby bt.BilingTypeName ascending
										select new SelectListItem()
										{
											Text = bt.BilingTypeName,
											Value = bt.BilingTypeId.ToString(),
										}).Distinct().ToList();

				if (ListOfBilingType == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = ListOfBilingType;
					response.Message = "BillTypes Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllBillTypesList - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"BillTypes failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}

		public ApiResponseModel GetAllClassTypesList()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfJobClassType = (from j in db.JobTicket
										  join jct in db.JobClassType on j.JobClassTypeId equals jct.JobClassTypeId
										  where jct.Status != (int)StatusEnum.Deleted
										  orderby jct.JobClassTypeName ascending
										  select new SelectListItem()
										  {
											  Text = jct.JobClassTypeName,
											  Value = jct.JobClassTypeId.ToString()
										  }).Distinct().ToList();

				if (ListOfJobClassType == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = ListOfJobClassType;
					response.Message = "ClassTypes Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllClassTypesList - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ClassTypes failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}

		public ApiResponseModel GetAllJTOrderBy()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfSupervisor = (from j in db.JobTicket
										join u in db.Users on j.CreatedBy equals u.ID
										where u.Status != (int)StatusEnum.Deleted && u.IsDriver == false
										orderby u.FirstName + ' ' + u.LastName ascending
										select new SelectListItem()
										{
											Text = u.FirstName + ' ' + u.LastName,
											Value = u.ID.ToString(),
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
					response.Message = "SupervisorsList Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllJTOrderBy - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ClassTypes failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}

		public ApiResponseModel GetAllJTAFE()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from j in db.JobTicket
									select new SelectListItem()
									{
										Text = j.AFENumber,
										//Value = j.JobTicketId.ToString(),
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
					response.Message = "GetAllJTAFE Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllJTAFE - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ClassTypes failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}

		public ApiResponseModel GetAllJTInvoice()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfSupervisor = (from u in db.JobTicketInvoice
										select new SelectListItem()
										{
											Text = Convert.ToString(u.InvoiceNo),
											//Value = u.Id.ToString(),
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
					response.Message = "SupervisorsList Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllJTInvoice - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ClassTypes failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}

		public ApiResponseModel GetAllCustomerForemanList()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfCustomerForeman = (from j in db.JobTicket
											 join c in db.CustomerForeman on j.CustomerForemanId equals c.CustomerForemanId
											 where c.Status != (int)StatusEnum.Deleted
											 select new SelectListItem()
											 {
												 Text = c.FirstName + " " + c.LastName,
												 Value = c.CustomerForemanId.ToString(),
											 }).Distinct().ToList();


				if (ListOfCustomerForeman == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = ListOfCustomerForeman;
					response.Message = "CustomerForemanList Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAllCustomersList - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"CustomerForemanList failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}


		public ApiResponseModel InvoiceNumberListFilter()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from i in db.JobTicketInvoice
									select new SelectListItem()
									{
										Text = Convert.ToString(i.InvoiceNo)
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
					response.Message = "InvoiceNumberListFilter Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo InvoiceNumberListFilter - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"InvoiceNumberListFilter failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}
		public ApiResponseModel InvoiceCustomerNameListFilter()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from i in db.JobTicketInvoice
									join c in db.Customer on i.CustomerId equals c.CustomerId
									select new SelectListItem()
									{
										Text = c.CustomerName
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
					response.Message = "InvoiceCustomerNameListFilter Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo InvoiceCustomerNameListFilter - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"InvoiceCustomerNameListFilter failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}



		public ApiResponseModel ReadyToInvoiceJobTicketNoFilter()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from j in db.JobTicket
									where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									select new SelectListItem()
									{
										Text = j.JobTicketNo,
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
					response.Message = "ReadyToInvoiceJobTicketNoFilter Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo ReadyToInvoiceJobTicketNoFilter - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ReadyToInvoiceJobTicketNoFilter failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}
		public ApiResponseModel ReadyToInvoiceJobTicketCustomerFilter()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from j in db.JobTicket
									join c in db.Customer on j.CustomerId equals c.CustomerId
									where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									orderby c.CustomerName ascending
									select new SelectListItem()
									{
										Text = c.CustomerName,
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
					response.Message = "ReadyToInvoiceJobTicketCustomerFilter Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo ReadyToInvoiceJobTicketCustomerFilter - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ReadyToInvoiceJobTicketCustomerFilter failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}
		public ApiResponseModel ReadyToInvoiceJTOrderByFilter()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from j in db.JobTicket
									join u in db.Users on j.CreatedBy equals u.ID
									where u.Status != (int)StatusEnum.Deleted && u.IsDriver == false
									&& j.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									orderby u.FirstName + ' ' + u.LastName ascending
									select new SelectListItem()
									{
										Text = u.FirstName + ' ' + u.LastName,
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
					response.Message = "ReadyToInvoiceJTOrderByFilter Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo ReadyToInvoiceJTOrderByFilter - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ReadyToInvoiceJTOrderByFilter failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}
		public ApiResponseModel ReadyToInvoiceJobTicketSupervisorFilter()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from j in db.JobTicket
									join u in db.Employee on j.SupervisorId equals u.ID // Emp title is supervisour then get user.
									join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
									where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true
									&& j.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									orderby u.FirstName + ' ' + u.LastName ascending
									select new SelectListItem()
									{
										Text = u.FirstName + ' ' + u.LastName,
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
					response.Message = "ReadyToInvoiceJobTicketSupervisorFilter Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo ReadyToInvoiceJobTicketSupervisorFilter - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ReadyToInvoiceJobTicketSupervisorFilter failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}
		public ApiResponseModel ReadyToInvoiceJobTicketLeaseLocFilter()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from j in db.JobTicket
									join r in db.LeaseLocation on j.LeaseLocationId equals r.LeaseLocationId
									where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									orderby r.LeaseLocationName ascending
									select new SelectListItem()
									{
										Text = r.LeaseLocationName,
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
					response.Message = "ReadyToInvoiceJobTicketLeaseLocFilter Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo ReadyToInvoiceJobTicketLeaseLocFilter - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ReadyToInvoiceJobTicketLeaseLocFilter failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}
		public ApiResponseModel ReadyToInvoiceJTAFEFilter()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from j in db.JobTicket
									where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									select new SelectListItem()
									{
										Text = j.AFENumber,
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
					response.Message = "ReadyToInvoiceJTAFEFilter Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo ReadyToInvoiceJTAFEFilter - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ReadyToInvoiceJTAFEFilter failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}
		public ApiResponseModel ReadyToInvoiceJobTicketBillTypeFilter()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from j in db.JobTicket
									join bt in db.FieldTicketBilingType on j.BillingTypeId equals bt.BilingTypeId
									where bt.Status != (int)StatusEnum.Deleted
									&& j.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									orderby bt.BilingTypeName ascending
									select new SelectListItem()
									{
										Text = bt.BilingTypeName,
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
					response.Message = "ReadyToInvoiceJobTicketBillTypeFilter Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo ReadyToInvoiceJobTicketBillTypeFilter - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ReadyToInvoiceJobTicketBillTypeFilter failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}
		public ApiResponseModel ReadyToInvoiceJobTicketClassTypeFilter()
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfFilter = (from j in db.JobTicket
									join jct in db.JobClassType on j.JobClassTypeId equals jct.JobClassTypeId
									where jct.Status != (int)StatusEnum.Deleted
									&& j.ApprovedStatus == (int)ApprovedStatusEnum.Approved
									orderby jct.JobClassTypeName ascending
									select new SelectListItem()
									{
										Text = jct.JobClassTypeName,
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
					response.Message = "ReadyToInvoiceJobTicketClassTypeFilter Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo ReadyToInvoiceJobTicketClassTypeFilter - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"ReadyToInvoiceJobTicketClassTypeFilter failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}



		public bool IsDuplicateJobTicketNo(string jobTicketNo, Guid jobTicketId)
		{
			try
			{
				bool Isdup = false;
				if (jobTicketId != Guid.Empty)
					Isdup = db.JobTicket.Any(p => p.JobTicketNo == jobTicketNo && p.JobTicketId != jobTicketId);
				else
					Isdup = db.JobTicket.Any(p => p.JobTicketNo == jobTicketNo);
				return Isdup;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo IsDuplicateJobTicketNo - {ex}");
				return false;
			}
		}

		public List<SelectListItem> GetEmployeesByTitleId(Guid employeeTitleId, Guid userId)
		{
			try
			{
				List<SelectListItem> employeesModel = new List<SelectListItem>();

				var rolename = (from u in db.Users
								join ur in db.UserRoleMapping on u.ID equals ur.UserId
								join r in db.Role on ur.RoleId equals r.RoleId
								where r.Status == (int)StatusEnum.Active
								where u.ID == userId
								select r.RoleName).ToList();

				if (rolename.Contains("Super Admin"))
				{

					employeesModel = (from e in db.Employee
									  join et in db.EmployeeTitle
									  on e.EmployeeTitleId equals et.EmployeeTitleId
									  where et.EmployeeTitleId == employeeTitleId
									  select new SelectListItem()
									  {
										  Value = e.ID.ToString(),
										  Text = e.FirstName + " " + e.LastName
									  }).ToList();
				}
				else
				{
					var employeeId = db.Employee.FirstOrDefault(p => p.EmailId.Trim() == db.Users.FirstOrDefault(p => p.ID == userId).EmailId.Trim())?.ID;

					employeesModel = (from e in db.Employee
									  join et in db.EmployeeTitle
									  on e.EmployeeTitleId equals et.EmployeeTitleId
									  join eatm in db.EmployeeAssignToMapping
									  on e.ID equals eatm.EmployeeId
									  where et.EmployeeTitleId == employeeTitleId && eatm.AssignedToId == userId
									  select new SelectListItem()
									  {
										  Value = e.ID.ToString(),
										  Text = e.FirstName + " " + e.LastName
									  }).ToList();
				}


				return employeesModel;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetEmployeesByTitleId - {ex}");
				return null;
			}
		}

		//public async Task<ApiResponseModel> GetJobTicketEquipmentDataAsync()
		//{
		//    var response = new ApiResponseModel();

		//    try
		//    {
		//        var data = await (from gl in db.EquipmentGLCode
		//                          join ic in db.ItemCode on gl.EquipmentGLCodeId equals ic.EquipmentGLCodeId
		//                          where gl.Status == (int)StatusEnum.Active &&
		//                                ic.Status == (int)StatusEnum.Active &&
		//                                !ic.IsDeleted
		//                          select new
		//                          {
		//                              gl.EquipmentGLCodeId,
		//                              gl.GLCode,
		//                              gl.GLName,
		//                              gl.IsBillable,
		//                              gl.IsReleaseOption,
		//                              gl.IsRentalTracking,
		//                              gl.IsTruckCode,
		//                              gl.AccountType,
		//                              gl.AccountSubType,
		//                              ic.ItemCodeId,
		//                              ic.ItemCodeName
		//                          }).Distinct().ToListAsync();

		//        if (data == null || !data.Any())
		//        {
		//            response.Code = (int)HttpStatusCode.NotFound;
		//            response.Message = CommonString.NoRecordFound;
		//            response.Data = new List<object>();
		//        }
		//        else
		//        {
		//            response.Code = (int)HttpStatusCode.OK;
		//            response.Message = "Equipment data retrieved successfully.";
		//            response.Data = data;
		//        }
		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.LogError($"GetJobTicketEquipmentDataAsync Exception: {ex}");
		//        response.Code = (int)HttpStatusCode.InternalServerError;
		//        response.Message = "An error occurred while retrieving equipment data.";
		//        response.Data = new List<object>();
		//    }

		//    return response;
		//}


		public ApiResponseModel GetAFEs(string menuName, long customerId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var ListOfMenus = (from c in db.AFENumber
								   join l in db.LeaseLocation on c.LeaseLocationId equals l.LeaseLocationId into aa
								   from ll in aa.DefaultIfEmpty()
								   where c.Status == (int)StatusEnum.Active
								   && c.AFENumberOrAFEProperty.Contains(menuName) && c.CustomerId == customerId
								   orderby c.AFENumberOrAFEProperty ascending
								   select new SelectListAFENumber()
								   {
									   AFENumberId = c.AFENumberId,
									   AFENumber = c.AFENumberOrAFEProperty,
									   LeaseLocationId = c.LeaseLocationId,
									   LeaseLocationName = ll.LeaseLocationName
								   }).Distinct().ToList();

				if (ListOfMenus == null)
				{
					response.Code = (int)HttpStatusCode.NotFound;
					response.Message = CommonString.NoRecordFound;
					response.Data = new List<SelectListItem>();
				}
				else
				{
					response.Data = ListOfMenus;
					response.Message = "AFEsList Success.";
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError($"JobTicketRepo GetAFEs - {ex}");
				response.Code = (int)HttpStatusCode.InternalServerError;
				response.Message = $"AFEsList failed.";
				response.Data = new List<SelectListItem>();
				return response;
			}
		}

		#region GetJobTicket Loaders
		private void LoadPreviousAndNextRecords(JobTicketViewModel jobTicket)
		{
			var tickets = db.JobTicket
				.AsEnumerable()
				.OrderBy(j => CommonMethods.ExtractNumbers(j.JobTicketNo))
				.ToList();

			var currentIndex = tickets.FindIndex(j => j.JobTicketId == jobTicket.JobTicketId);

			if (currentIndex > 0)
			{
				jobTicket.PreviousRecordId = tickets[currentIndex - 1].JobTicketId;
			}

			if (currentIndex >= 0 && currentIndex < tickets.Count - 1)
			{
				jobTicket.NextRecordId = tickets[currentIndex + 1].JobTicketId;
			}
		}

		private List<JobTicketEmployeeDetailViewModel> LoadJobTicketEmployeeDetails(JobTicketViewModel jobTicket, bool isMarkupDisable, Guid? customerPriceSheetId)
		{
			List<JobTicketEmployeeDetailViewModel> detailList = new();
			db.LoadStoredProc("dbo.SP_DataTable_GetJobTicketEmployeeDetails")
				.WithSqlParam("JobTicketId", jobTicket.JobTicketId)
				.WithSqlParam("JobDate", jobTicket.JobDate)
				.WithSqlParam("JobClassTypeId", jobTicket.JobClassTypeId)
				.WithSqlParam("IsMarkupDisable", isMarkupDisable)
				.WithSqlParam("CustomerPriceSheetId", customerPriceSheetId)
				.ExecuteStoredProc((handler) =>
				{
					detailList = handler.ReadToList<JobTicketEmployeeDetailViewModel>().ToList();
					var chargesTypeList = handler.ReadToList<UOMForChargesTypeViewModel>().ToList();

					foreach (var detail in detailList)
					{
						detail.ListOfEmployeeChargesType = chargesTypeList.Select(c => new SelectListItem
						{
							Value = c.Value.ToString(),
							Text = c.Text
						}).ToList();

						detail.ListOfItemClass = jobTicket.ListOfClass;

						if (detail.ListOfEmployeeChargesType == null || !detail.ListOfEmployeeChargesType.Any())
						{
							detail.ListOfEmployeeChargesType = GetCustomerUnits(jobTicket.CustomerId);
						}
					}
				});

			return detailList;
		}
		private List<JobTicketFleetDetailViewModel> LoadFleetDetails(JobTicketViewModel jobTicket, Guid currentUserId, Guid? customerPriceSheetId, bool isMarkupDisable)
		{
			var jobTicketId = jobTicket.JobTicketId;
			var jobClassTypeId = jobTicket.JobClassTypeId ?? Guid.Empty;
			var branchId = jobTicket.BranchLocationId;
			var customerId = jobTicket.CustomerId;

			var customerUnitsList = GetCustomerUnits(customerId);
			var fleetDetails = db.JobTicketFleetDetail
				.Where(x => x.JobTicketId == jobTicketId)
				.ToList();

			var fleetIds = fleetDetails.Select(x => x.FleetId).Distinct().ToList();
			var poIds = fleetDetails.Where(x => x.PurchaseOrderId != Guid.Empty).Select(x => x.PurchaseOrderId.Value).Distinct().ToList();
			var assignAssetIds = fleetDetails.Where(x => x.AssignAssetId.HasValue).Select(x => x.AssignAssetId.Value).Distinct().ToList();
			var uomIds = fleetDetails.Where(x => x.UOMforCustomerAndVendorId.HasValue).Select(x => x.UOMforCustomerAndVendorId.Value).Distinct().ToList();

			var itemCodes = db.ItemCode.Where(x => fleetIds.Contains(x.ItemCodeId)).ToDictionary(x => x.ItemCodeId);
			var purchaseOrders = db.PurchaseOrder.Where(x => poIds.Contains(x.PurchaseOrderId)).ToDictionary(x => x.PurchaseOrderId);
			var assignAssets = db.AssignAsset.Where(x => assignAssetIds.Contains(x.Id)).ToDictionary(x => x.Id);
			var uoms = db.UOMforCustomerAndVendor.Where(x => uomIds.Contains(x.Id)).ToDictionary(x => x.Id);

			var measureTypeIds = uoms.Values.Select(x => x.MeasureTypeId).Distinct().ToList();
			var uomTypes = db.UnitOfMeasureTypeMaster.Where(x => measureTypeIds.Contains(x.MeasureTypeId)).ToDictionary(x => x.MeasureTypeId);

			var poUOMs = (
				from pod in db.PurchaseOrderDetail
				join uomcv in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals uomcv.Id
				where poIds.Contains(pod.PurchaseOrderId)
					&& fleetIds.Contains((Guid)pod.ItemCodeId)
					&& uomcv.Status == (int)StatusEnum.Active
					&& uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
				select new
				{
					pod.PurchaseOrderId,
					pod.ItemCodeId,
					uomcv.Id,
					uomcv.UnitOfMeasureName
				}
			).ToDictionary(
				x => (x.PurchaseOrderId, x.ItemCodeId),
				x => (x.Id, x.UnitOfMeasureName)
			);

			return fleetDetails.Select(jtf =>
			{
				var icn = itemCodes.GetValueOrDefault(jtf.FleetId);
				purchaseOrders.TryGetValue(jtf.PurchaseOrderId ?? Guid.Empty, out var po);
				assignAssets.TryGetValue(jtf.AssignAssetId ?? Guid.Empty, out var ass);
				uoms.TryGetValue(jtf.UOMforCustomerAndVendorId ?? Guid.Empty, out var uomcv);

				UnitOfMeasureTypeMaster uomt = null;
				if (uomcv?.MeasureTypeId != null)
					uomTypes.TryGetValue(uomcv.MeasureTypeId, out uomt);

				(Guid Id, string UnitOfMeasureName) poUom = (Guid.Empty, string.Empty);
				if (jtf.PurchaseOrderId.HasValue && jtf.FleetId != Guid.Empty)
					poUOMs.TryGetValue((jtf.PurchaseOrderId.Value, jtf.FleetId), out poUom);

				return new JobTicketFleetDetailViewModel
				{
					Id = jtf.Id,
					PurchaseOrderId = jtf.PurchaseOrderId == Guid.Empty ? jtf.AssignAssetId.Value : jtf.PurchaseOrderId.Value,
					IsAsset = jtf.PurchaseOrderId == Guid.Empty,
					POName = jtf.PurchaseOrderId == Guid.Empty
						? $"{ass?.AssignAssetNo} - {icn?.ItemName}"
						: $"PO-{po?.POName} - {icn?.ItemName}",
					JobTicketId = jtf.JobTicketId,
					FleetId = jtf.FleetId,
					FleetName = icn?.ItemName,
					UOMforCustomerAndVendorId = jtf.UOMforCustomerAndVendorId,
					UOMforCustomerAndVendorName = uomcv?.UnitOfMeasureName,
					IsMarkUp = jtf.IsMarkUp,
					RateTypeName = uomcv?.UnitOfMeasureName,
					Hours = jtf.Hours,
					Rate = jtf.Rate,
					IsTaxApply = jtf.IsTaxApply,
					TaxAmount = jtf.TaxAmount,
					Note = jtf.Note,
					RefId = jtf.RefId,
					ItemClassId = jtf.ItemClassId,
					MarkUpAmount = jtf.MarkUpAmount,
					JobClassType = GetJobClassTypeName(jobTicket.JobClassTypeId),
					IsMarkUpDisable = isMarkupDisable,
					UOMType = uomt?.MeasureTypeName,
					Amount = jtf.Amount,
					ListOfRateType = jtf.FleetId == Guid.Empty
						? customerUnitsList
						: LoadChargesTypes(jtf.FleetId, customerPriceSheetId, customerUnitsList),
					ListOfItemClass = jobTicket.ListOfClass,
					ListOfFleetPurchaseOrder = FillFleetPurchaseOrderNo(new PoToItemViewModel
					{
						CustomerId = customerId,
						BranchLocationId = branchId,
						JobClassTypeId = jobClassTypeId,
						Categories = new List<long> { Convert.ToInt64(jtf.ItemClassId) }
					}, currentUserId)?.ListOfFleetPurchaseOrder,
					POUOMforCustomerAndVendorId = poUom.Id,
					POUOMforCustomerAndVendorName = poUom.UnitOfMeasureName
				};
			}).ToList();
		}
		private List<JobTicketEquipmentsDetailViewModel> LoadEquipmentDetails(JobTicketViewModel jobTicket, Guid currentUserId, Guid? customerPriceSheetId, bool isMarkupDisable)
		{
			var jobTicketId = jobTicket.JobTicketId;
			var jobClassTypeId = jobTicket.JobClassTypeId ?? Guid.Empty;
			var branchId = jobTicket.BranchLocationId;
			var customerId = jobTicket.CustomerId;
			var customerUnitsList = GetCustomerUnits(customerId);

			var equipmentDetails = db.JobTicketEquipmentsDetail
				.Where(x => x.JobTicketId == jobTicketId)
				.ToList();

			var equipmentIds = equipmentDetails
				.Where(x => x.EquipmentId.HasValue)
				.Select(x => x.EquipmentId.Value)
				.Distinct()
				.ToList();

			var poIds = equipmentDetails
				.Where(x => x.PurchaseOrderId.HasValue && x.PurchaseOrderId != Guid.Empty)
				.Select(x => x.PurchaseOrderId.Value)
				.Distinct()
				.ToList();

			var assignAssetIds = equipmentDetails
				.Where(x => x.AssignAssetId.HasValue)
				.Select(x => x.AssignAssetId.Value)
				.Distinct()
				.ToList();

			var uomIds = equipmentDetails
				.Where(x => x.UOMforCustomerAndVendorId.HasValue)
				.Select(x => x.UOMforCustomerAndVendorId.Value)
				.Distinct()
				.ToList();

			var itemCodes = db.ItemCode
				.Where(x => equipmentIds.Contains(x.ItemCodeId))
				.ToDictionary(x => x.ItemCodeId);

			var purchaseOrders = db.PurchaseOrder
				.Where(x => poIds.Contains(x.PurchaseOrderId))
				.ToDictionary(x => x.PurchaseOrderId);

			var assignAssets = db.AssignAsset
				.Where(x => assignAssetIds.Contains(x.Id))
				.ToDictionary(x => x.Id);

			var uoms = db.UOMforCustomerAndVendor
				.Where(x => uomIds.Contains(x.Id))
				.ToDictionary(x => x.Id);

			var measureTypeIds = uoms.Values
				.Select(x => x.MeasureTypeId)
				.Distinct()
				.ToList();

			var uomTypes = db.UnitOfMeasureTypeMaster
				.Where(x => measureTypeIds.Contains(x.MeasureTypeId))
				.ToDictionary(x => x.MeasureTypeId);

			var poUOMs = (
				from pod in db.PurchaseOrderDetail
				join uomcv in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals uomcv.Id
				where poIds.Contains(pod.PurchaseOrderId)
					  && equipmentIds.Contains(pod.ItemCodeId ?? Guid.Empty)
					  && uomcv.Status == (int)StatusEnum.Active
					  && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
				select new
				{
					pod.PurchaseOrderId,
					ItemCodeId = pod.ItemCodeId ?? Guid.Empty,
					uomcv.Id,
					uomcv.UnitOfMeasureName
				}
			).ToDictionary(
				x => (x.PurchaseOrderId, x.ItemCodeId),
				x => (x.Id, x.UnitOfMeasureName)
			);

			return equipmentDetails.Select(jte =>
			{
				var equipmentId = jte.EquipmentId ?? Guid.Empty;

				itemCodes.TryGetValue(equipmentId, out var icn);
				purchaseOrders.TryGetValue(jte.PurchaseOrderId ?? Guid.Empty, out var po);
				assignAssets.TryGetValue(jte.AssignAssetId ?? Guid.Empty, out var ass);
				uoms.TryGetValue(jte.UOMforCustomerAndVendorId ?? Guid.Empty, out var uomcv);
				UnitOfMeasureTypeMaster uomt = null;
				if (uomcv != null)
				{
					uomTypes.TryGetValue(uomcv.MeasureTypeId, out uomt);
				}

				poUOMs.TryGetValue((jte.PurchaseOrderId ?? Guid.Empty, equipmentId), out var poUom);

				return new JobTicketEquipmentsDetailViewModel
				{
					Id = jte.Id,
					JobTicketId = jte.JobTicketId,
					EquipmentId = jte.EquipmentId,
					EquipmentName = icn?.ItemName,
					POName = jte.PurchaseOrderId == Guid.Empty
						? $"{ass?.AssignAssetNo} - {icn?.ItemName}"
						: $"PO{po?.PurchaseOrderNo} - {icn?.ItemName}",
					Quantity = jte.Quantity,
					IsMarkUp = jte.IsMarkUp,
					UOMforCustomerAndVendorId = jte.UOMforCustomerAndVendorId,
					UOMforCustomerAndVendorName = uomcv?.UnitOfMeasureName,
					ChargesTypeName = uomcv?.UnitOfMeasureName,
					Rate = jte.Rate,
					IsTaxApply = jte.IsTaxApply,
					TaxAmount = jte.TaxAmount,
					MarkUpAmount = jte.MarkUpAmount,
					Note = jte.Note,
					ItemClassId = jte.ItemClassId,
					PurchaseOrderId = jte.PurchaseOrderId == Guid.Empty ? jte.AssignAssetId.Value : jte.PurchaseOrderId.Value,
					IsAsset = jte.PurchaseOrderId == Guid.Empty,
					JobClassType = GetJobClassTypeName(jobTicket.JobClassTypeId),
					IsMarkUpDisable = isMarkupDisable,
					UOMType = uomt?.MeasureTypeName,
					Amount = jte.Amount,
					ListOfEquipmentChargesType = jte.EquipmentId == Guid.Empty
						? customerUnitsList
						: LoadChargesTypes(equipmentId, customerPriceSheetId, customerUnitsList),
					ListOfItemClass = jobTicket.ListOfClass,
					ListOfEquipmentTypePurchaseOrder = FillEquipmentPurchaseOrderNo(new PoToItemViewModel
					{
						CustomerId = customerId,
						BranchLocationId = branchId,
						JobClassTypeId = jobClassTypeId,
						Categories = new List<long> { Convert.ToInt64(jte.ItemClassId) }
					}, currentUserId)?.ListOfEquipmentTypePurchaseOrder,
					POUOMforCustomerAndVendorId = poUom.Id,
					POUOMforCustomerAndVendorName = poUom.UnitOfMeasureName
				};
			}).ToList();
		}
		private List<JobTicketHaulDetailViewModel> LoadHaulDetails(JobTicketViewModel jobTicket, Guid currentUserId, Guid? customerPriceSheetId, bool isMarkupDisable)
		{
			var jobTicketId = jobTicket.JobTicketId;
			var jobClassTypeId = jobTicket.JobClassTypeId ?? Guid.Empty;
			var branchId = jobTicket.BranchLocationId;
			var customerId = jobTicket.CustomerId;
			var customerUnitsList = GetCustomerUnits(customerId);

			var haulDetails = db.JobTicketHaulDetail
				.Where(x => x.JobTicketId == jobTicketId)
				.ToList();

			var haulIds = haulDetails.Select(x => x.HaulId).Distinct().ToList();
			var purchaseOrderIds = haulDetails.Where(x => x.PurchaseOrderId != Guid.Empty).Select(x => x.PurchaseOrderId).Distinct().ToList();
			var assignAssetIds = haulDetails.Where(x => x.AssignAssetId.HasValue).Select(x => x.AssignAssetId.Value).Distinct().ToList();
			var uomIds = haulDetails.Select(x => x.UOMforCustomerAndVendorId).Distinct().ToList();

			var itemCodes = db.ItemCode.Where(x => haulIds.Contains(x.ItemCodeId)).ToDictionary(x => x.ItemCodeId);
			var purchaseOrders = db.PurchaseOrder.Where(x => purchaseOrderIds.Contains(x.PurchaseOrderId)).ToDictionary(x => x.PurchaseOrderId);
			var assignAssets = db.AssignAsset.Where(x => assignAssetIds.Contains(x.Id)).ToDictionary(x => x.Id);
			var uoms = db.UOMforCustomerAndVendor.Where(x => uomIds.Contains(x.Id)).ToDictionary(x => x.Id);
			var measureTypeIds = uoms.Values.Select(x => x.MeasureTypeId).Distinct().ToList();
			var uomTypes = db.UnitOfMeasureTypeMaster.Where(x => measureTypeIds.Contains(x.MeasureTypeId)).ToDictionary(x => x.MeasureTypeId);

			var poUOMs = (from pod in db.PurchaseOrderDetail
						  join uomcv in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals uomcv.Id
						  where purchaseOrderIds.Contains(pod.PurchaseOrderId)
								&& haulIds.Contains(pod.ItemCodeId ?? Guid.Empty)
								&& uomcv.Status == (int)StatusEnum.Active
								&& uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
						  select new
						  {
							  pod.PurchaseOrderId,
							  ItemCodeId = pod.ItemCodeId ?? Guid.Empty,
							  uomcv.Id,
							  uomcv.UnitOfMeasureName
						  }).ToList()
						  .ToDictionary(
							  x => (x.PurchaseOrderId, x.ItemCodeId),
							  x => (x.Id, x.UnitOfMeasureName)
						  );

			var result = haulDetails.Select(jth =>
			{
				var icn = itemCodes.GetValueOrDefault(jth.HaulId);
				var po = jth.PurchaseOrderId.HasValue && purchaseOrders.TryGetValue(jth.PurchaseOrderId.Value, out var foundPo) ? foundPo : null;
				var ass = jth.AssignAssetId.HasValue ? assignAssets.GetValueOrDefault(jth.AssignAssetId.Value) : null;
				var uomcv = jth.UOMforCustomerAndVendorId.HasValue && uoms.TryGetValue(jth.UOMforCustomerAndVendorId.Value, out var foundUomcv) ? foundUomcv : null;
				var uomt = uomcv != null ? uomTypes.GetValueOrDefault(uomcv.MeasureTypeId) : null;
				poUOMs.TryGetValue((jth.PurchaseOrderId ?? Guid.Empty, jth.HaulId), out var poUom);

				return new JobTicketHaulDetailViewModel
				{
					Id = jth.Id,
					JobTicketId = jth.JobTicketId,
					HaulId = jth.HaulId,
					POName = jth.PurchaseOrderId == Guid.Empty
						? $"{ass?.AssignAssetNo} - {icn?.ItemName}"
						: $"PO{po?.PurchaseOrderNo} - {icn?.ItemName}",
					HaulName = icn?.ItemName,
					Quantity = jth.Quantity,
					IsMarkUp = jth.IsMarkUp,
					UOMforCustomerAndVendorId = jth.UOMforCustomerAndVendorId,
					UOMforCustomerAndVendorName = uomcv?.UnitOfMeasureName,
					RateTypeName = uomcv?.UnitOfMeasureName,
					Rate = jth.Rate,
					IsTaxApply = jth.IsTaxApply,
					TaxAmount = jth.TaxAmount,
					Note = jth.Note,
					ItemClassId = jth.ItemClassId,
					PurchaseOrderId = jth.PurchaseOrderId == Guid.Empty ? jth.AssignAssetId.Value : jth.PurchaseOrderId.Value,
					IsAsset = jth.PurchaseOrderId == Guid.Empty,
					JobClassType = GetJobClassTypeName(jobTicket.JobClassTypeId),
					IsMarkUpDisable = isMarkupDisable,
					MarkUpAmount = jth.MarkUpAmount,
					UOMType = uomt?.MeasureTypeName,
					Amount = jth.Amount,
					ListOfEquipmentChargesType = LoadChargesTypes(jth.HaulId, customerPriceSheetId, customerUnitsList),
					ListOfItemClass = jobTicket.ListOfClass,
					ListOfHaulPurchaseOrder = FillHaulPurchaseOrderNo(new PoToItemViewModel
					{
						CustomerId = customerId,
						BranchLocationId = branchId,
						JobClassTypeId = jobClassTypeId,
						Categories = new List<long> { Convert.ToInt64(jth.ItemClassId) }
					}, currentUserId)?.ListOfHaulPurchaseOrder,
					POUOMforCustomerAndVendorId = poUom.Id,
					POUOMforCustomerAndVendorName = poUom.UnitOfMeasureName
				};
			}).ToList();

			return result;
		}
		private List<JobTicketServiceDetailViewModel> LoadServiceDetails(JobTicketViewModel jobTicket, Guid currentUserId, Guid? customerPriceSheetId, bool isMarkupDisable)
		{
			var jobTicketId = jobTicket.JobTicketId;
			var customerId = jobTicket.CustomerId;
			var branchId = jobTicket.BranchLocationId;
			var jobClassTypeId = jobTicket.JobClassTypeId ?? Guid.Empty;
			var customerUnitsList = GetCustomerUnits(customerId);

			var serviceDetails = db.JobTicketServiceDetail.Where(x => x.JobTicketId == jobTicketId).ToList();
			if (!serviceDetails.Any()) return new List<JobTicketServiceDetailViewModel>();

			var serviceIds = serviceDetails.Select(x => x.ServiceId).Distinct().ToList();
			var poIds = serviceDetails.Where(x => x.PurchaseOrderId != Guid.Empty).Select(x => x.PurchaseOrderId.Value).Distinct().ToList();
			var assignIds = serviceDetails.Where(x => x.AssignAssetId.HasValue).Select(x => x.AssignAssetId.Value).Distinct().ToList();
			var uomIds = serviceDetails.Where(x => x.UOMforCustomerAndVendorId.HasValue).Select(x => x.UOMforCustomerAndVendorId.Value).Distinct().ToList();

			var itemCodes = db.ItemCode.Where(x => serviceIds.Contains(x.ItemCodeId)).ToDictionary(x => x.ItemCodeId);
			var purchaseOrders = db.PurchaseOrder.Where(x => poIds.Contains(x.PurchaseOrderId)).ToDictionary(x => x.PurchaseOrderId);
			var assignAssets = db.AssignAsset.Where(x => assignIds.Contains(x.Id)).ToDictionary(x => x.Id);
			var uoms = db.UOMforCustomerAndVendor.Where(x => uomIds.Contains(x.Id)).ToDictionary(x => x.Id);

			var measureTypeIds = uoms.Values.Select(x => x.MeasureTypeId).Distinct().ToList();
			var uomTypes = db.UnitOfMeasureTypeMaster.Where(x => measureTypeIds.Contains(x.MeasureTypeId)).ToDictionary(x => x.MeasureTypeId);

			var poDetails = db.PurchaseOrderDetail
				.Where(p => poIds.Contains(p.PurchaseOrderId) && p.ItemCodeId.HasValue && serviceIds.Contains(p.ItemCodeId.Value))
				.ToList()
				.GroupBy(p => (p.PurchaseOrderId, p.ItemCodeId.Value))
				.ToDictionary(g => g.Key, g => g.First());

			var priceSheetDetails = customerPriceSheetId.HasValue
				? db.CustomerPriceSheetDetail.Where(p => p.CustomerPriceSheetId == customerPriceSheetId.Value && serviceIds.Contains((Guid)p.ItemCodeId)).ToList()
				: new List<CustomerPriceSheetDetail>();

			var result = new List<JobTicketServiceDetailViewModel>();
			foreach (var jts in serviceDetails)
			{
				var icn = itemCodes.GetValueOrDefault(jts.ServiceId);
				var ass = jts.AssignAssetId.HasValue ? assignAssets.GetValueOrDefault(jts.AssignAssetId.Value) : null;
				purchaseOrders.TryGetValue(jts.PurchaseOrderId ?? Guid.Empty, out var po);
				uoms.TryGetValue(jts.UOMforCustomerAndVendorId ?? Guid.Empty, out var uomcv);
				var uomt = uomcv != null ? uomTypes.GetValueOrDefault(uomcv.MeasureTypeId) : null;

				var key = (jts.PurchaseOrderId ?? Guid.Empty, jts.ServiceId);
				poDetails.TryGetValue(key, out var pod);
				var cpsd = priceSheetDetails.FirstOrDefault(p => p.ItemCodeId == jts.ServiceId);

				decimal? finalRate = jts.Rate;
				Guid? finalUomId = jts.UOMforCustomerAndVendorId;
				string finalUomName = uomcv?.UnitOfMeasureName;

				if (finalRate == 0 && pod != null)
				{
					finalRate = pod.UnitPrice;
					finalUomId = pod.UOMforCustomerAndVendorId;
					finalUomName = uoms.TryGetValue(finalUomId ?? Guid.Empty, out var u) ? u.UnitOfMeasureName : finalUomName;
				}
				else if (finalRate == 0 && cpsd != null)
				{
					finalRate = cpsd.Price;
					finalUomId = cpsd.UOMForCustomerAndVendorId;
					finalUomName = uoms.TryGetValue(finalUomId ?? Guid.Empty, out var u) ? u.UnitOfMeasureName : finalUomName;
				}

				var equipmentCharges = LoadChargesTypes(jts.ServiceId, customerPriceSheetId, customerUnitsList);
				if (finalUomId.HasValue && !equipmentCharges.Any(x => x.Value == finalUomId.Value.ToString()))
				{
					equipmentCharges.Insert(0, new SelectListItem { Value = finalUomId.Value.ToString(), Text = finalUomName, Selected = true });
				}

				result.Add(new JobTicketServiceDetailViewModel
				{
					Id = jts.Id,
					JobTicketId = jts.JobTicketId,
					ServiceId = jts.ServiceId,
					POName = jts.PurchaseOrderId == Guid.Empty ? $"{ass?.AssignAssetNo} - {icn?.ItemName}" : $"PO{po?.PurchaseOrderNo} - {icn?.ItemName}",
					ServiceName = icn?.ItemName,
					Quantity = jts.Quantity,
					IsMarkUp = jts.IsMarkUp,
					UOMforCustomerAndVendorId = finalUomId,
					UOMforCustomerAndVendorName = finalUomName,
					RateTypeName = finalUomName,
					Rate = finalRate ?? 0,
					IsTaxApply = jts.IsTaxApply,
					TaxAmount = jts.TaxAmount,
					Note = jts.Note,
					ItemClassId = jts.ItemClassId,
					PurchaseOrderId = jts.PurchaseOrderId == Guid.Empty ? jts.AssignAssetId.Value : jts.PurchaseOrderId.Value,
					IsAsset = jts.PurchaseOrderId == Guid.Empty,
					JobClassType = GetJobClassTypeName(jobTicket.JobClassTypeId),
					IsMarkUpDisable = isMarkupDisable,
					MarkUpAmount = jts.MarkUpAmount,
					UOMType = uomt?.MeasureTypeName,
					Amount = jts.Quantity * (finalRate ?? 0),
					ListOfEquipmentChargesType = equipmentCharges,
					ListOfItemClass = jobTicket.ListOfClass,
					ListOfServicePurchaseOrder = FillServicePurchaseOrderNo(new PoToItemViewModel
					{
						CustomerId = customerId,
						BranchLocationId = branchId,
						JobClassTypeId = jobClassTypeId,
						SubCustomerId = jobTicket.SubCustomerId,
						Categories = new List<long> { Convert.ToInt64(jts.ItemClassId) }
					}, currentUserId)?.ListOfServicePurchaseOrder,
					POUOMforCustomerAndVendorId = pod?.UOMforCustomerAndVendorId ?? Guid.Empty,
					POUOMforCustomerAndVendorName = finalUomName
				});
			}

			return result;
		}


		private List<JobTicketMaterialDetailViewModel> LoadMaterialDetails(JobTicketViewModel jobTicket, Guid currentUserId, Guid? customerPriceSheetId, bool isMarkupDisable)
		{
			var jobTicketId = jobTicket.JobTicketId;
			var jobClassTypeId = jobTicket.JobClassTypeId ?? Guid.Empty;
			var branchId = jobTicket.BranchLocationId;
			var customerId = jobTicket.CustomerId;
			var customerUnitsList = GetCustomerUnits(customerId);

			var materialDetails = db.JobTicketMaterialDetail
				.Where(x => x.JobTicketId == jobTicketId)
				.ToList();

			var materialIds = materialDetails.Select(x => x.MaterialId).Distinct().ToList();
			var purchaseOrderIds = materialDetails.Where(x => x.PurchaseOrderId != Guid.Empty).Select(x => x.PurchaseOrderId).Distinct().ToList();
			var assignAssetIds = materialDetails.Where(x => x.AssignAssetId.HasValue).Select(x => x.AssignAssetId.Value).Distinct().ToList();
			var uomIds = materialDetails.Select(x => x.UOMforCustomerAndVendorId).Distinct().ToList();

			var itemCodes = db.ItemCode.Where(x => materialIds.Contains(x.ItemCodeId)).ToDictionary(x => x.ItemCodeId);
			var purchaseOrders = db.PurchaseOrder.Where(x => purchaseOrderIds.Contains(x.PurchaseOrderId)).ToDictionary(x => x.PurchaseOrderId);
			var assignAssets = db.AssignAsset.Where(x => assignAssetIds.Contains(x.Id)).ToDictionary(x => x.Id);
			var uoms = db.UOMforCustomerAndVendor.Where(x => uomIds.Contains(x.Id)).ToDictionary(x => x.Id);
			var measureTypeIds = uoms.Values.Select(x => x.MeasureTypeId).Distinct().ToList();
			var uomTypes = db.UnitOfMeasureTypeMaster.Where(x => measureTypeIds.Contains(x.MeasureTypeId)).ToDictionary(x => x.MeasureTypeId);

			var poUOMs = (from pod in db.PurchaseOrderDetail
						  join uomcv in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals uomcv.Id
						  where purchaseOrderIds.Contains(pod.PurchaseOrderId)
								&& materialIds.Contains(pod.ItemCodeId ?? Guid.Empty)
								&& uomcv.Status == (int)StatusEnum.Active
								&& uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
						  select new
						  {
							  pod.PurchaseOrderId,
							  ItemCodeId = pod.ItemCodeId ?? Guid.Empty,
							  uomcv.Id,
							  uomcv.UnitOfMeasureName
						  }).ToList()
						  .ToDictionary(
							  x => (x.PurchaseOrderId, x.ItemCodeId),
							  x => (x.Id, x.UnitOfMeasureName)
						  );

			var result = materialDetails.Select(jtm =>
			{
				var icn = itemCodes.GetValueOrDefault(jtm.MaterialId);
				purchaseOrders.TryGetValue(jtm.PurchaseOrderId ?? Guid.Empty, out var po);
				var ass = jtm.AssignAssetId.HasValue ? assignAssets.GetValueOrDefault(jtm.AssignAssetId.Value) : null;
				uoms.TryGetValue(jtm.UOMforCustomerAndVendorId ?? Guid.Empty, out var uomcv);
				var uomt = uomcv != null ? uomTypes.GetValueOrDefault(uomcv.MeasureTypeId) : null;

				poUOMs.TryGetValue((jtm.PurchaseOrderId ?? Guid.Empty, jtm.MaterialId), out var poUom);

				return new JobTicketMaterialDetailViewModel
				{
					Id = jtm.Id,
					JobTicketId = jtm.JobTicketId,
					MaterialId = jtm.MaterialId,
					POName = jtm.PurchaseOrderId == Guid.Empty
						? $"{ass?.AssignAssetNo} - {icn?.ItemName}"
						: $"PO{po?.PurchaseOrderNo} - {icn?.ItemName}",
					MaterialName = icn?.ItemName,
					Quantity = jtm.Quantity,
					IsMarkUp = jtm.IsMarkUp,
					UOMforCustomerAndVendorId = jtm.UOMforCustomerAndVendorId,
					UOMforCustomerAndVendorName = uomcv?.UnitOfMeasureName,
					RateTypeName = uomcv?.UnitOfMeasureName,
					Rate = jtm.Rate,
					IsTaxApply = jtm.IsTaxApply,
					TaxAmount = jtm.TaxAmount,
					Note = jtm.Note,
					ItemClassId = jtm.ItemClassId,
					PurchaseOrderId = jtm.PurchaseOrderId == Guid.Empty ? jtm.AssignAssetId.Value : jtm.PurchaseOrderId.Value,
					IsAsset = jtm.PurchaseOrderId == Guid.Empty,
					JobClassType = GetJobClassTypeName(jobTicket.JobClassTypeId),
					IsMarkUpDisable = isMarkupDisable,
					MarkUpAmount = jtm.MarkUpAmount,
					UOMType = uomt?.MeasureTypeName,
					Amount = jtm.Amount,
					ListOfEquipmentChargesType = LoadChargesTypes(jtm.MaterialId, customerPriceSheetId, customerUnitsList),
					ListOfItemClass = jobTicket.ListOfClass,
					ListOfMaterialPurchaseOrder = FillMaterialPurchaseOrderNo(new PoToItemViewModel
					{
						CustomerId = customerId,
						BranchLocationId = branchId,
						JobClassTypeId = jobClassTypeId,
						Categories = new List<long> { Convert.ToInt64(jtm.ItemClassId) }
					}, currentUserId)?.ListOfMaterialPurchaseOrder,
					POUOMforCustomerAndVendorId = poUom.Id,
					POUOMforCustomerAndVendorName = poUom.UnitOfMeasureName
				};
			}).ToList();

			return result;
		}
		private List<JobTicketHistoryViewModel> LoadHistory(Guid jobTicketId)
		{
			return db.JobTicketHistory
					 .Where(j => j.JobTicketId == jobTicketId)
					 .OrderByDescending(j => j.EffectDate)
					 .Select(j => new JobTicketHistoryViewModel
					 {
						 JobTicketHistoryId = j.JobTicketHistoryId,
						 JobTicketId = j.JobTicketId,
						 EffectDate = j.EffectDate,
						 Action = j.Action,
						 ChangesMadeBy = j.ChangesMadeBy,
						 Notes = j.Notes
					 }).ToList();
		}

		private List<CustomTaxRatesListViewModel> LoadCustomTaxRates(int? taxTypeId)
		{
			if (taxTypeId != (int)CustomerSalesTaxTypeEnum.CustomTax) return null;

			return db.CustomTaxRatesMaster
					 .Where(c => c.Status == (int)StatusEnum.Active)
					 .OrderBy(c => c.CustomTaxName)
					 .Select(c => new CustomTaxRatesListViewModel
					 {
						 Id = c.Id,
						 CustomTaxName = c.CustomTaxName,
						 TaxPercentage = c.TaxPercentage
					 }).ToList();
		}

		private List<SelectListItem> LoadCustomers(long branchId)
		{
			return (from c in db.Customer
					join map in db.BranchLocationCustomerMapping on c.CustomerId equals map.CustomerId
					where c.Status == (int)StatusEnum.Active && map.BranchId == branchId && (c.ISExceptional == true || c.QuickBookId != null) && c.ParentCustomerId == null
					orderby c.CustomerName
					select new SelectListItem { Text = c.CustomerName, Value = c.CustomerId.ToString() }).ToList();
		}

		private List<SelectListItem> LoadLeaseLocations(long customerId)
		{
			return db.LeaseLocation
					 .Where(r => r.Status == (int)StatusEnum.Active && r.ApprovedStatus == (int)ApprovedStatusEnum.Approved && r.CustomerId == customerId)
					 .OrderBy(r => r.LeaseLocationName)
					 .Select(r => new SelectListItem { Text = r.LeaseLocationName, Value = r.LeaseLocationId.ToString() })
					 .ToList();
		}

		private List<SelectListItem> LoadBillingTypes(Guid? jobClassTypeId)
		{
			return (from bt in db.FieldTicketBilingType
					join map in db.JobClassTypeBillingTypesMapping on bt.BilingTypeId equals map.BillingTypeId
					where bt.Status == (int)StatusEnum.Active && map.JobClassTypeId == jobClassTypeId
					orderby bt.BilingTypeName
					select new SelectListItem { Text = bt.BilingTypeName, Value = bt.BilingTypeId.ToString() }).ToList();
		}

		private List<SelectListItem> LoadItemClasses(long branchId)
		{
			return (from c in db.ItemClass
					join map in db.ItemClassBranchMapping on c.ItemClassId equals map.ItemClassId
					where c.Status == (int)StatusEnum.Active && map.BranchId == branchId /*&& c.QuickBookId != null*/
					orderby c.ItemClassName
					select new SelectListItem { Text = c.ItemClassName, Value = c.ItemClassId.ToString() }).ToList();
		}

		private void LoadEmployeeDropDowns(JobTicketViewModel jobTicket)
		{
			foreach (var row in jobTicket.JobTicketEmployeeDetailViewModels)
			{
				row.ListOfItemClass = jobTicket.ListOfClass;

				row.ListOfEmployeeTitle = db.EmployeeTitle
					.Where(r => r.Status == (int)StatusEnum.Active)
					.OrderBy(r => r.EmployeeTitleName)
					.Select(r => new SelectListItem
					{
						Text = r.EmployeeTitleName,
						Value = r.EmployeeTitleId.ToString(),
						Selected = row.EmployeeTitleId == r.EmployeeTitleId
					}).ToList();

				if (row.EmployeeTitleId.HasValue && row.EmployeeTitleId != Guid.Empty)
				{
					row.ListOfEmployee = db.Employee
						.Where(e => e.EmployeeTitleId == row.EmployeeTitleId && e.Status == (int)StatusEnum.Active)
						.OrderBy(e => e.FirstName + " " + e.LastName)
						.Select(e => new SelectListItem
						{
							Text = e.FirstName + " " + e.LastName,
							Value = e.ID.ToString(),
							Selected = row.EmployeeId == e.ID
						}).ToList();
				}
			}
		}

		private List<SelectListItem> LoadSupervisors(long branchId)
		{
			return (from u in db.Employee
					join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
					where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true && u.BranchLocationId == branchId
					orderby u.FirstName + " " + u.LastName
					select new SelectListItem { Text = u.FirstName + " " + u.LastName, Value = u.ID.ToString() }).ToList();
		}

		private List<SelectListJTItemOption> LoadJobClassTypes(long branchId)
		{
			return (from jct in db.JobClassType
					join map in db.JobClassTypeBranchMapping on jct.JobClassTypeId equals map.JobClassTypeId
					where jct.Status == (int)StatusEnum.Active && map.BranchId == branchId
					orderby jct.JobClassTypeName
					select new SelectListJTItemOption
					{
						Text = jct.JobClassTypeName,
						Value = jct.JobClassTypeId.ToString(),
						IsTaxable = jct.TaxApplicable
					}).ToList();
		}

		private List<SelectListItem> LoadCustomerForemen(long customerId)
		{
			return db.CustomerForeman
					 .Where(cf => cf.Status == (int)StatusEnum.Active && cf.CustomerId == customerId)
					 .OrderBy(cf => cf.FirstName + " " + cf.LastName)
					 .Select(cf => new SelectListItem { Text = cf.FirstName + " " + cf.LastName, Value = cf.CustomerForemanId.ToString() })
					 .ToList();
		}

		private List<SelectListItem> LoadBranchLocations()
		{
			var a = db.BranchLocation
					 .Where(bl => bl.Status == (int)StatusEnum.Active
								  && (bl.BranchLocationName.ToLower() == "midland, tx"
									  || bl.BranchLocationName.ToLower() == "haltom city, tx"))
					 .OrderBy(bl => bl.BranchLocationName)
					 .Select(bl => new SelectListItem
					 {
						 Text = bl.BranchLocationName,
						 Value = bl.BranchId.ToString()
					 })
					 .ToList();
			return a;
		}

		private List<SelectListItem> LoadProjects()
		{
			return db.Project
					 .Where(p => p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
					 .OrderBy(p => p.ProjectName)
					 .Select(p => new SelectListItem { Text = p.ProjectName, Value = p.ProjectId.ToString() })
					 .ToList();
		}

		private List<SelectListItem> LoadChangeOrderRequests(Guid? projectId)
		{
			return db.ChangeOrderRequest
					 .Where(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.ProjectId == projectId)
					 .OrderBy(p => p.ChangeOrderName)
					 .Select(p => new SelectListItem { Text = p.ChangeOrderName, Value = p.ChangeOrderId.ToString() })
					 .ToList();
		}

		private void LoadBidClassAndItems(JobTicketViewModel jobTicket)
		{
			var billtypeName = db.FieldTicketBilingType
								 .Where(x => x.BilingTypeId == jobTicket.BillingTypeId)
								 .Select(x => x.BilingTypeName)
								 .FirstOrDefault()?.ToLower();

			if (billtypeName == "changeorder")
			{
				jobTicket.ListOfProjectBidClass = (from bd in db.ChangeOrderBidItemDetail
												   join bcm in db.BidClassMaster on bd.BidClassId equals bcm.BidClassId
												   where bcm.Status == (int)StatusEnum.Active && bd.ChangeOrderRequestId == jobTicket.ChangeOrderId
												   orderby bcm.BidClassName
												   select new SelectListItem { Text = bcm.BidClassName, Value = bcm.BidClassId.ToString() }).ToList();

				jobTicket.ListOfProjectBidItems = (from bd in db.ChangeOrderBidItemDetail
												   join bci in db.BidItemMaster on bd.BidItemId equals bci.BidItemId
												   where bci.Status == (int)StatusEnum.Active && bd.ChangeOrderRequestId == jobTicket.ChangeOrderId && bci.BidClassId == jobTicket.ProjectBidClassId
												   orderby bci.BidItemName
												   select new SelectListItem { Text = bci.BidItemName, Value = bci.BidItemId.ToString() }).ToList();
			}
			else
			{
				jobTicket.ListOfProjectBidClass = (from bd in db.ProjectBidItemDetail
												   join bcm in db.BidClassMaster on bd.BidClassId equals bcm.BidClassId
												   where bcm.Status == (int)StatusEnum.Active && bd.ProjectId == jobTicket.ProjectId
												   orderby bcm.BidClassName
												   select new SelectListItem { Text = bcm.BidClassName, Value = bcm.BidClassId.ToString() }).ToList();

				jobTicket.ListOfProjectBidItems = (from bd in db.ProjectBidItemDetail
												   join bci in db.BidItemMaster on bd.BidItemId equals bci.BidItemId
												   where bci.Status == (int)StatusEnum.Active && bd.ProjectId == jobTicket.ProjectId && bci.BidClassId == jobTicket.ProjectBidClassId
												   orderby bci.BidItemName
												   select new SelectListItem { Text = bci.BidItemName, Value = bci.BidItemId.ToString() }).ToList();
			}
		}

		private (Guid Id, string UnitOfMeasureName)? GetPOUOMForItem(Guid purchaseOrderId, Guid itemCodeId)
		{
			return (from pod in db.PurchaseOrderDetail
					join uomcv in db.UOMforCustomerAndVendor on pod.UOMforCustomerAndVendorId equals uomcv.Id into cc
					from uomcv in cc.DefaultIfEmpty()
					where pod.PurchaseOrderId == purchaseOrderId
						  && pod.ItemCodeId == itemCodeId
						  && uomcv.Status == (int)StatusEnum.Active
						  && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
					select new ValueTuple<Guid, string>  // <- key fix here
					(
						uomcv.Id,
						uomcv.UnitOfMeasureName
					)).FirstOrDefault();
		}
		private string GetJobClassTypeName(Guid? jobClassTypeId)
		{
			if (jobClassTypeId == null || jobClassTypeId == Guid.Empty)
				return string.Empty;

			return db.JobClassType
					 .Where(x => x.JobClassTypeId == jobClassTypeId)
					 .Select(x => x.JobClassTypeName)
					 .FirstOrDefault();
		}

		private List<SelectListItem> LoadChargesTypes(Guid itemCodeId, Guid? customerPriceSheetId, List<SelectListItem> fallbackList)
		{
			if (itemCodeId == Guid.Empty || customerPriceSheetId == null)
				return fallbackList;

			var result = (from cpd in db.CustomerPriceSheetDetail
						  join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into uomJoin
						  from uom in uomJoin.DefaultIfEmpty()
						  where uom.Status == (int)StatusEnum.Active
								&& uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
								&& uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
								&& cpd.CustomerPriceSheetId == customerPriceSheetId
								&& cpd.IsDeleted == false
								&& cpd.ItemCodeId == itemCodeId
						  select new SelectListItem
						  {
							  Text = uom.UnitOfMeasureName,
							  Value = uom.Id.ToString(),
						  }).ToList();

			return result.Any() ? result : fallbackList;
		}
		private (Guid? Id, string UnitOfMeasureName) SafeGetPOUOMForItem(Guid purchaseOrderId, Guid itemCodeId)
		{
			var result = GetPOUOMForItem(purchaseOrderId, itemCodeId);
			if (result != null)
				return (result.Value.Id, result.Value.UnitOfMeasureName);

			return (Guid.Empty, string.Empty);
		}

		#endregion

	}
}