using Google.Cloud.Translation.V2;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading.Tasks;
namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class JobTicketController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<JobTicketController> _logger;
        private readonly IJobTicketRepo _jobTicketRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IPurchaseOrderInvoiceRepo _purchaseOrderInvoiceRepo;
        private readonly IHostEnvironment _hostEnvironment;
        private readonly IConfiguration _configuration;
        private readonly ICommonRepo _commonrepo;

        public JobTicketController(IConfiguration configuration, ILogger<JobTicketController> logger, IJobTicketRepo jobTicketRepo, IClaimsHelper claimsHelper, IPurchaseOrderInvoiceRepo purchaseOrderInvoiceRepo, IHostEnvironment hostEnvironment, ICommonRepo commonRepo)
        {
            _configuration = configuration;
            _logger = logger;
            _jobTicketRepo = jobTicketRepo;
            _claimsHelper = claimsHelper;
            _purchaseOrderInvoiceRepo = purchaseOrderInvoiceRepo;
            _hostEnvironment = hostEnvironment;
            _commonrepo = commonRepo;
        }

        #endregion

        #region GetAllJobTicket
        /// <summary>
        /// Retrieves a list of all job tickets based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria to filter job tickets.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of job tickets that match the search criteria.
        /// <br/>If no records are found, returns a <see cref="HttpStatusCode.NotFound"/> status code with a message indicating that no records were found.
        /// </returns>
        [HttpPost]
        [Route("GetAllJobTicket")]
        public IActionResult GetAllJobTicket([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.UserId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _jobTicketRepo.GetAllJobTicket(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetAllJobTicket - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of all approved job tickets based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria to filter approved job tickets.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of approved job tickets that match the search criteria.
        /// <br/>If no records are found, returns a <see cref="HttpStatusCode.NotFound"/> status code with a message indicating that no records were found.
        /// </returns>
        [HttpPost]
        [Route("GetAllApprovedJobTicket")]
        public IActionResult GetAllApprovedJobTicket([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.UserId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _jobTicketRepo.GetAllApprovedJobTicket(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetAllApprovedJobTicket - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves a job ticket based on the provided details.
        /// </summary>
        /// <param name="request">The details of the job ticket to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid, including cases where required fields are missing or incorrect.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful save, returns the saved job ticket information with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        /// <remarks>
        /// The method processes various lists of purchase order IDs related to fleet, equipment, haul, services, and materials, 
        /// and assigns them to the request model. It also verifies the presence of user ID and date information for tracking changes.
        /// If the job ticket is saved successfully, a background job is enqueued to check and update the purchase order criteria status.
        /// </remarks>
        [HttpPost]
        [Route("Save")]
        [Consumes("multipart/form-data")]
        public IActionResult Save([FromForm] JobTicketViewModelStringContent request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || Convert.ToInt32(request.CustomerId) <= 0 || String.IsNullOrEmpty(request.LeaseLocationId) || Convert.ToInt32(request.BranchLocationId) <= 0 || String.IsNullOrEmpty(request.SupervisorId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var jobTicketViewModelRequest = new JobTicketViewModel();

                jobTicketViewModelRequest.JobTicketId = Guid.Parse(request.JobTicketId);
                jobTicketViewModelRequest.TotalJobTicketAmount = decimal.Parse(request.TotalJobTicketAmount);
                jobTicketViewModelRequest.JobTicketNo = request.JobTicketNo;
                jobTicketViewModelRequest.IsSaveAsDraft = request.IsSaveAsDraft == "True" ? true : false;
                jobTicketViewModelRequest.JobDate = Convert.ToDateTime(request.JobDate);
                jobTicketViewModelRequest.CustomerId = Convert.ToInt64(request.CustomerId);
                jobTicketViewModelRequest.SubCustomerId = Convert.ToInt64(request.SubCustomerId);
                jobTicketViewModelRequest.BillingTypeId = string.IsNullOrEmpty(request.BillingTypeId) ? (Guid?)null : Guid.Parse(request.BillingTypeId);
                jobTicketViewModelRequest.AFENumber = request.AFENumber;
                jobTicketViewModelRequest.SupervisorId = string.IsNullOrEmpty(request.SupervisorId) ? (Guid?)null : Guid.Parse(request.SupervisorId);
                jobTicketViewModelRequest.CustomerForemanId = Guid.Parse(request.CustomerForemanId);
                jobTicketViewModelRequest.JobClassTypeId = string.IsNullOrEmpty(request.JobClassTypeId) ? (Guid?)null : Guid.Parse(request.JobClassTypeId);
                jobTicketViewModelRequest.LeaseLocationId = Guid.Parse(request.LeaseLocationId);
                jobTicketViewModelRequest.ItemClassIdsHeader = request.ItemClassIdsHeader;
                jobTicketViewModelRequest.ItemClassIds = jobTicketViewModelRequest.GetItemclassIdsByItemClassIdsHeader();
                jobTicketViewModelRequest.BranchLocationId = Convert.ToInt64(request.BranchLocationId);
                jobTicketViewModelRequest.Description = request.Description;
                jobTicketViewModelRequest.ApprovedBy = request.ApprovedBy;
                jobTicketViewModelRequest.ApprovedStatus = Convert.ToInt32(request.ApprovedStatus);
                jobTicketViewModelRequest.RejectReason = request.RejectReason;
                jobTicketViewModelRequest.ContractEmployeeTotalAmount = Convert.ToDecimal(request.ContractEmployeeTotalAmount);
                jobTicketViewModelRequest.EmployeeDetailTotalAmount = Convert.ToDecimal(request.EmployeeDetailTotalAmount);
                jobTicketViewModelRequest.FleetDetailTotalAmount = Convert.ToDecimal(request.FleetDetailTotalAmount);
                jobTicketViewModelRequest.EquipmentsDetailTotalAmount = Convert.ToDecimal(request.EquipmentsDetailTotalAmount);
                jobTicketViewModelRequest.HaulDetailTotalAmount = Convert.ToDecimal(request.HaulDetailTotalAmount);
                jobTicketViewModelRequest.ServiceDetailTotalAmount = Convert.ToDecimal(request.ServiceDetailTotalAmount);
                jobTicketViewModelRequest.MaterialDetailTotalAmount = Convert.ToDecimal(request.MaterialDetailTotalAmount);


                jobTicketViewModelRequest.JobTicketFleetDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketFleetDetailViewModel>>(request.JobTicketFleetDetailViewModels);
                jobTicketViewModelRequest.JobTicketEquipmentsDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketEquipmentsDetailViewModel>>(request.JobTicketEquipmentsDetailViewModels);
                jobTicketViewModelRequest.JobTicketHaulDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketHaulDetailViewModel>>(request.JobTicketHaulDetailViewModels);
                //jobTicketViewModelRequest.JobTicketServiceDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketServiceDetailViewModel>>(request.JobTicketServiceDetailViewModels);
                var serviceDTOs = JsonConvert.DeserializeObject<List<JobTicketServiceDetailDTO>>(request.JobTicketServiceDetailViewModels);
                jobTicketViewModelRequest.JobTicketServiceDetailViewModels = new List<JobTicketServiceDetailViewModel>();

                for (int i = 0; i < serviceDTOs.Count; i++)
                {
                    var dto = serviceDTOs[i];
                    if ((dto.ItemCodeId == null || dto.ItemCodeId == Guid.Empty)
                        && dto.UploadedImages?.Any() == true
                        && dto.UploadedImages.First().ItemCodeId != null
                        && dto.UploadedImages.First().ItemCodeId != Guid.Empty)
                    {
                        dto.ItemCodeId = dto.UploadedImages.First().ItemCodeId;
                    }

                    var model = new JobTicketServiceDetailViewModel
                    {
                        Id = dto.Id,
                        JobTicketId = dto.JobTicketId,
                        PurchaseOrderId = dto.PurchaseOrderId,
                        PurchaseOrderDetailId = dto.PurchaseOrderDetailId,
                        ServiceId = dto.ServiceId,
                        ServiceName = dto.ServiceName,
                        Quantity = dto.Quantity,
                        Rate = dto.Rate,
                        Amount = dto.Amount,
                        IsAsset = dto.IsAsset,
                        ItemCodeId = dto.ItemCodeId,
                        ItemClassId = dto.ItemClassId,
                        UploadedImages = new List<JobTicketDocumentsViewModel>()
                    };

                    if (dto.UploadedImages != null)
                    {
                        foreach (var img in dto.UploadedImages)
                        {
                            var prefix = $"JobTicketServiceDetailViewModels[{i}].UploadedImages[{dto.UploadedImages.IndexOf(img)}]";
                            var formFile = Request.Form.Files
                                .FirstOrDefault(f => f.Name == $"{prefix}.file");

                            model.UploadedImages.Add(new JobTicketDocumentsViewModel
                            {
                                DisplayName = img.DisplayName,
                                Latitude = img.Latitude,
                                Longitude = img.Longitude,
                                ItemCodeId = img.ItemCodeId,
                                PurchaseOrderId = img.PurchaseOrderId,
                                RowId = img.RowId,
                                IsTimestamp = img.IsTimestamp,
                                file = formFile,
                                CreatedBy = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity),
                                CreatedOn = DateTime.UtcNow,
                                DocumentId = img.DocumentId,
                                Country = img.Country,
                                Street = img.Street,
                                CityStateZip = img.CityStateZip,
                                FormattedDate = img.FormattedDate
                            });
                        }
                    }

                    jobTicketViewModelRequest.JobTicketServiceDetailViewModels.Add(model);
                }
                jobTicketViewModelRequest.JobTicketMaterialDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketMaterialDetailViewModel>>(request.JobTicketMaterialDetailViewModels);
                jobTicketViewModelRequest.JobTicketEmployeeDetailViewModels = JsonConvert.DeserializeObject<List<JobTicketEmployeeDetailViewModel>>(request.JobTicketEmployeeDetailViewModels);
                jobTicketViewModelRequest.JobTicketDocumentsViewModels = request.JobTicketDocumentsViewModels;
                if (jobTicketViewModelRequest.JobTicketServiceDetailViewModels != null)
                {
                    foreach (var service in jobTicketViewModelRequest.JobTicketServiceDetailViewModels)
                    {
                        if (service.UploadedImages != null && service.UploadedImages.Count > 0)
                        {
                            foreach (var doc in service.UploadedImages)
                            {
                                if (doc.file != null)
                                {
                                    doc.CreatedBy = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                                    doc.CreatedOn = DateTime.UtcNow;
                                }
                            }
                        }
                    }
                }
                if (jobTicketViewModelRequest.JobTicketDocumentsViewModels != null)
                {
                    foreach (var item in jobTicketViewModelRequest.JobTicketDocumentsViewModels)
                    {
                        if (item.file != null)
                        {
                            item.CreatedBy = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                        }
                    }
                }

                //if (request.JobTicketDocumentsViewModels != null && request.JobTicketDocumentsViewModels.Count > 0)
                //{
                //    for (int m = 0; m < request.JobTicketDocumentsViewModels.Count; m++)
                //    {
                //        if (request.JobTicketDocumentsViewModels[m].file != null)
                //        {
                //            var fileContent = new ByteArrayContent(GetFileBytes(request.JobTicketDocumentsViewModels[m].file));
                //            fileContent.Headers.ContentType =
                //                MediaTypeHeaderValue.Parse("multipart/form-data");
                //            multiContent.Add(fileContent, "JobTicketDocumentsViewModels[" + m + "].file", request.JobTicketDocumentsViewModels[m].file.FileName);
                //            multiContent.Add(new StringContent(""), "JobTicketDocumentsViewModels[" + m + "].FileName");
                //        }
                //        else
                //        {
                //            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].DocumentId.ToString()), "JobTicketDocumentsViewModels[" + m + "].DocumentId");
                //            multiContent.Add(new StringContent(request.JobTicketDocumentsViewModels[m].FileName.ToString()), "JobTicketDocumentsViewModels[" + m + "].FileName");
                //        }
                //    }
                //}
                jobTicketViewModelRequest.FleetPOListIds = jobTicketViewModelRequest.JobTicketFleetDetailViewModels.Where(x => x.PurchaseOrderId != Guid.Empty && x.IsAsset == false).Select(r => r.PurchaseOrderId.ToString()).Distinct().ToList();
                jobTicketViewModelRequest.EquipmentsPOListIds = jobTicketViewModelRequest.JobTicketEquipmentsDetailViewModels.Where(x => x.PurchaseOrderId != Guid.Empty && x.IsAsset == false).Select(r => r.PurchaseOrderId.ToString()).Distinct().ToList();
                jobTicketViewModelRequest.HaulPOListIds = jobTicketViewModelRequest.JobTicketHaulDetailViewModels.Where(x => x.PurchaseOrderId != Guid.Empty && x.IsAsset == false).Select(r => r.PurchaseOrderId.ToString()).Distinct().ToList();
                jobTicketViewModelRequest.ServicesPOListIds = jobTicketViewModelRequest.JobTicketServiceDetailViewModels.Where(x => x.PurchaseOrderId != Guid.Empty && x.IsAsset == false).Select(r => r.PurchaseOrderId.ToString()).Distinct().ToList();
                jobTicketViewModelRequest.MaterialPOListIds = jobTicketViewModelRequest.JobTicketMaterialDetailViewModels.Where(x => x.PurchaseOrderId != Guid.Empty && x.IsAsset == false).Select(r => r.PurchaseOrderId.ToString()).Distinct().ToList();

                //if (request.FleetPOListIds.Count <= 0 && request.EquipmentsPOListIds.Count <= 0 && request.HaulPOListIds.Count <= 0 && request.ServicesPOListIds.Count <= 0 && request.MaterialPOListIds.Count <= 0)
                //{
                //    response.Code = (int)HttpStatusCode.BadRequest;
                //    response.Message = CommonString.PleaseEnterAtLeastOne + "Purchase Order.";

                //    return StatusCode(response.Code, response);
                //}

                //#region Uom not defiend
                //if ((request.JobTicketEquipmentsDetailViewModels.Count > 0) && (request.JobTicketEquipmentsDetailViewModels.Any(x => x.UOMforCustomerAndVendorId == Guid.Empty)))
                //{
                //    response.Code = (int)HttpStatusCode.BadRequest;
                //    response.Message = "UOM is not defined for this customer in Equipment so you will not create Job Ticket.";
                //    return StatusCode(response.Code, response);
                //}
                //if ((request.JobTicketHaulDetailViewModels.Count > 0) && (request.JobTicketHaulDetailViewModels.Any(x => x.UOMforCustomerAndVendorId == Guid.Empty)))
                //{
                //    response.Code = (int)HttpStatusCode.BadRequest;
                //    response.Message = "UOM is not defined for this customer in Haul so you will not create Job Ticket.";
                //    return StatusCode(response.Code, response);
                //}
                //if ((request.JobTicketServiceDetailViewModels.Count > 0) && (request.JobTicketServiceDetailViewModels.Any(x => x.UOMforCustomerAndVendorId == Guid.Empty)))
                //{
                //    response.Code = (int)HttpStatusCode.BadRequest;
                //    response.Message = "UOM is not defined for this customer in Service so you will not create Job Ticket.";
                //    return StatusCode(response.Code, response);
                //}
                //if ((request.JobTicketMaterialDetailViewModels.Count > 0) && (request.JobTicketMaterialDetailViewModels.Any(x => x.UOMforCustomerAndVendorId == Guid.Empty)))
                //{
                //    response.Code = (int)HttpStatusCode.BadRequest;
                //    response.Message = "UOM is not defined for this customer in Material so you will not create Job Ticket.";
                //    return StatusCode(response.Code, response);
                //}
                //#endregion
                var isDuplicate = _jobTicketRepo.IsDuplicateJobTicketNo(request.JobTicketNo, jobTicketViewModelRequest.JobTicketId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Job Ticket No {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (jobTicketViewModelRequest.JobTicketId != Guid.Empty)
                {
                    jobTicketViewModelRequest.UpdatedBy = Guid.Parse(userId);
                    jobTicketViewModelRequest.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    jobTicketViewModelRequest.CreatedBy = Guid.Parse(userId);
                    jobTicketViewModelRequest.CreatedDate = DateTime.UtcNow;
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _jobTicketRepo.SaveJobTicket(jobTicketViewModelRequest, changesMadeby, userId);

                #region Check & Update PO Criteria Status
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    //foreach (var item in response.Data)
                    //{
                    //    _purchaseOrderInvoiceRepo.CheckOpenPOCriteriaStatus(item);
                    //}

                    BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatus(response));
                }
                #endregion
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a job ticket for editing based on the provided job ticket ID.
        /// </summary>
        /// <param name="jobTicketId">The ID of the job ticket to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the job ticket ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the job ticket details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        /// <remarks>
        /// The method extracts the user ID from claims and uses it to get job ticket details from the repository.
        /// If the provided job ticket ID is invalid, a bad request status is returned. On success, the job ticket details are returned for editing.
        /// </remarks>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string jobTicketId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(jobTicketId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _jobTicketRepo.GetJobTicket(jobTicketId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete
        /// <summary>
        /// Deletes a job ticket based on the provided job ticket ID.
        /// </summary>
        /// <param name="jobTicketId">The ID of the job ticket to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the job ticket ID or user ID is null or empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful deletion, returns a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        /// <remarks>
        /// The method extracts the user ID from claims and uses it to delete the job ticket from the repository.
        /// If the provided job ticket ID or user ID is invalid, a bad request status is returned. On success, the job ticket is deleted.
        /// </remarks>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string jobTicketId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (string.IsNullOrEmpty(jobTicketId) || string.IsNullOrEmpty(userId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.DeleteJobTicket(jobTicketId, userId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        [HttpPost]
        [Route("AllDelete")]
        public IActionResult AllDelete([FromBody] List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!ids.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                string userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _jobTicketRepo.AllDelete(ids, userId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Retrieves the necessary data to create a new job ticket.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no data is found for adding a new job ticket.
        /// <br/>On successful retrieval, returns the data required to create a new job ticket with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketRepo.Add();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Updates the approved or reject status of a job ticket based on the provided request.
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> containing the job ticket ID, approval status, and optional rejection reason.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required information.
        /// <br/>Returns <see cref="HttpStatusCode.OK"/> on successful update of the approval status.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {
                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;

                    var result = _jobTicketRepo.ChangeApprovedStatus(arvm, Guid.Parse(userId));
                    //response = result;
                    jtmvLst.Add(result.Data);

                    #region Check & Update PO Criteria Status
                    if (result.Code == (int)HttpStatusCode.OK && result.Data?.PurchaseOrderIds != null)
                    {
                        List<Guid> PurchaseOrderIds = result.Data.PurchaseOrderIds;
                        BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatusAPPROVED(PurchaseOrderIds));
                    }
                    #endregion
                }
                response.Code = (int)HttpStatusCode.OK;
                response.Data = jtmvLst;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("InvoiceChangeApprovedStatus")]
        public IActionResult InvoiceChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {
                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;

                    var result = _jobTicketRepo.InvoiceChangeApprovedStatus(arvm, Guid.Parse(userId));
                    //response = result;
                    jtmvLst.Add(result.Data);
                }
                response.Code = (int)HttpStatusCode.OK;
                response.Data = jtmvLst;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController InvoiceChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Evaluates and updates the status of open purchase orders based on the criteria provided in the response data.
        /// </summary>
        /// <param name="response">
        /// An <see cref="ApiResponseModel"/> containing a list of data items. Each item is passed to the 
        /// <see cref="IPurchaseOrderInvoiceRepository.CheckOpenPOCriteriaStatus(object)"/> method for processing.
        /// </param>
        /// <remarks>
        /// This method iterates over each item in the <see cref="ApiResponseModel.Data"/> collection. For each item, it invokes the 
        /// <see cref="IPurchaseOrderInvoiceRepository.CheckOpenPOCriteriaStatus(object)"/> method to determine if any updates are necessary to the purchase order status.
        /// </remarks>
        /// <exception cref="ArgumentNullException">
        /// Thrown if the <paramref name="response"/> or its <see cref="ApiResponseModel.Data"/> property is null.
        /// </exception>
        [ApiExplorerSettings(IgnoreApi = true)]
        public void CheckOpenPoCriteriaStatus(ApiResponseModel response)
        {
            foreach (var item in response.Data)
            {
                _commonrepo.CheckOpenPOCriteriaStatus(item);
            }
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        public void CheckOpenPoCriteriaStatusAPPROVED(List<Guid> PurchaseOrderIds)
        {
            foreach (var item in PurchaseOrderIds)
            {
                _commonrepo.CheckOpenPOCriteriaStatus(item);
            }
        }

        #endregion

        #region Add Employee
        /// <summary>
        /// Adds an employee to a job ticket based on the provided customer ID and employee ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer to which the employee is being added.</param>
        /// <param name="id">The ID of the employee to add.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the customer ID is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful addition, returns the added employee data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("AddEmployee")]
        public IActionResult AddEmployee(long customerId, long id, Guid supervisorId, long branchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _jobTicketRepo.AddEmployee(Guid.Parse(userId), customerId, id, supervisorId, branchId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddEmployee - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves all the Employees based on the selected Employee Title.
        /// </summary>
        /// <param name="employeTitleId">Id of the selected Employee Title</param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetEmployeesByTitleId")]
        public IActionResult GetEmployeesByTitleId(Guid employeTitleId, Guid supervisorId, long branchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _jobTicketRepo.GetEmployeesByTitleId(employeTitleId, Guid.Parse(userId), supervisorId, branchId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.OK;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetEmployeesByTitleId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("GetEffectiveImageCount")]
        public IActionResult GetEffectiveImageCount(Guid itemCodeId, string afeNumber)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var countData = _jobTicketRepo.GetEffectiveImageCount(itemCodeId, afeNumber);
                response.Data = countData;
                response.Code = (int)HttpStatusCode.OK;
                return StatusCode(response.Code, response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetEffectiveImageCount - {ex}");
                return StatusCode(500, 0);
            }
        }

        /// <summary>
        /// Adds overtime details for an employee to a job ticket based on the provided customer ID, employee ID, and other parameters.
        /// </summary>
        /// <param name="customerId">The ID of the customer associated with the job ticket.</param>
        /// <param name="employeeId">The ID of the employee for whom overtime is being added.</param>
        /// <param name="id">The ID related to the specific job or task.</param>
        /// <param name="isProjectMarkup">Indicates whether the overtime is associated with project markup.</param>
        /// <param name="isDaily">Indicates whether the overtime is calculated on a daily basis.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the customer ID is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful addition, returns the added overtime details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("AddEmployeeOverTime")]
        public IActionResult AddEmployeeOverTime(long customerId, Guid employeeId, long id, bool isProjectMarkup, bool isDaily)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _jobTicketRepo.AddEmployeeOverTime(Guid.Parse(userId), customerId, employeeId, id, isProjectMarkup, isDaily);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddEmployeeOverTime - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add Contact Employee
        /// <summary>
        /// Adds a contract employee to a job ticket based on the provided supervisor ID, customer ID, and other parameters.
        /// </summary>
        /// <param name="supervisorId">The ID of the supervisor overseeing the job ticket.</param>
        /// <param name="customerId">The ID of the customer associated with the job ticket.</param>
        /// <param name="id">The ID related to the specific job or task.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful addition, returns the added contract employee details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("AddContactEmployee")]
        public IActionResult AddContactEmployee(Guid supervisorId, long customerId, long id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _jobTicketRepo.AddContractEmployee(Guid.Parse(userId), supervisorId, customerId, id);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddContactEmployee - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add Fleet
        /// <summary>
        /// Adds fleet information to a job ticket based on the provided fleet data model.
        /// </summary>
        /// <param name="request">The <see cref="AddFleetInJobTicketModel"/> containing the fleet details to be added.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful addition, returns the added fleet information with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no fleet records are found for the provided data.
        /// </returns>
        [HttpPost]
        [Route("AddFleet")]
        public IActionResult AddFleet(AddFleetInJobTicketModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketRepo.AddFleet(request);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddFleet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add New Equipments
        /// <summary>
        /// Adds new fleet information to a job ticket based on the provided purchase order and customer details.
        /// </summary>
        /// <param name="request">The <see cref="PoToItemViewModel"/> containing the purchase order and customer details for the fleet to be added.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request model is null, the purchase order list is empty, or the customer ID is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful addition, returns the added fleet information with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no fleet records are found for the provided data.
        /// </returns>
        [HttpPost]
        [Route("AddNewFleets")]
        public IActionResult AddNewFleets(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.PurchaseOrderId.Count <= 0 || request.CustomerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.AddNewFleets(request);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddNewFleets - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add New Equipments
        /// <summary>
        /// Adds new equipment information to a job ticket based on the provided purchase order and customer details.
        /// </summary>
        /// <param name="request">The <see cref="PoToItemViewModel"/> containing the purchase order and customer details for the equipment to be added.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request model is null, the purchase order list is empty, or the customer ID is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful addition, returns the added equipment information with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no equipment records are found for the provided data.
        /// </returns>
        [HttpPost]
        [Route("AddNewEquipments")]
        public IActionResult AddNewEquipments(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.PurchaseOrderId.Count <= 0 || request.CustomerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.AddNewEquipments(request);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddNewEquipments - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Fleet Item Data
        /// <summary>
        /// Retrieves job ticket fleet details based on the specified equipment, purchase order, project, and customer criteria.
        /// </summary>
        /// <param name="equipmentId">The unique identifier of the equipment.</param>
        /// <param name="purchaseId">The unique identifier of the purchase order.</param>
        /// <param name="projectId">The unique identifier of the project, if applicable.</param>
        /// <param name="custId">The customer ID associated with the job ticket.</param>
        /// <param name="isAsset">Indicates whether the fleet is considered an asset.</param>
        /// <param name="IsCheckInProject">Indicates whether the fleet is checked in as part of a project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if any required parameters are missing or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the fleet details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching records are found.
        /// </returns>
        [HttpGet]
        [Route("GetJobticketFleets")]
        public IActionResult GetJobticketFleets(Guid equipmentId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (equipmentId == null || purchaseId == null || equipmentId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.GetFleetPOItem(equipmentId, purchaseId, projectId, custId, isAsset, IsCheckInProject);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetJobticketFleets - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Equipments Item Data
        /// <summary>
        /// Retrieves job ticket equipment details based on the specified equipment, purchase order, project, and customer criteria.
        /// </summary>
        /// <param name="equipmentId">The unique identifier of the equipment.</param>
        /// <param name="purchaseId">The unique identifier of the purchase order.</param>
        /// <param name="projectId">The unique identifier of the project, if applicable.</param>
        /// <param name="custId">The customer ID associated with the job ticket.</param>
        /// <param name="isAsset">Indicates whether the equipment is considered an asset.</param>
        /// <param name="IsCheckInProject">Indicates whether the equipment is checked in as part of a project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if any required parameters are missing or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the equipment details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching records are found.
        /// </returns>
        [HttpGet]
        [Route("GetJobticketEquipments")]
        public IActionResult GetJobticketEquipments(Guid equipmentId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (equipmentId == null || purchaseId == null || equipmentId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.GetEquipmentsPOItem(equipmentId, purchaseId, projectId, custId, isAsset, IsCheckInProject);

                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetJobticketEquipments - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add New Hauls
        /// <summary>
        /// Adds new haul records to the job ticket based on the provided purchase order and customer information.
        /// </summary>
        /// <param name="request">The <see cref="PoToItemViewModel"/> containing the purchase order IDs and customer ID for the haul records.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null, or if any required parameters in the request are missing or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful addition, returns the newly added haul records with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found or added.
        /// </returns>
        [HttpPost]
        [Route("AddNewHauls")]
        public IActionResult AddNewHauls(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.PurchaseOrderId.Count <= 0 || request.CustomerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.AddNewHauls(request);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddNewHauls - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Haul Item Data
        /// <summary>
        /// Retrieves the haul information associated with a job ticket based on the provided parameters.
        /// </summary>
        /// <param name="haulId">The unique identifier of the haul record.</param>
        /// <param name="purchaseId">The unique identifier of the purchase order.</param>
        /// <param name="projectId">The optional unique identifier of the project.</param>
        /// <param name="custId">The unique identifier of the customer.</param>
        /// <param name="isAsset">Indicates whether the haul is an asset.</param>
        /// <param name="IsCheckInProject">Indicates whether the haul is checked in as part of a project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if any required parameters are missing or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the haul information with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no haul records are found.
        /// </returns>
        [HttpGet]
        [Route("GetJobticketHaul")]
        public IActionResult GetJobticketHaul(Guid haulId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (haulId == null || purchaseId == null || haulId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.GetHaulPOItem(haulId, purchaseId, projectId, custId, isAsset, IsCheckInProject);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetJobticketHaul - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add New Services
        /// <summary>
        /// Adds new services to a job ticket based on the provided purchase order details.
        /// </summary>
        /// <param name="request">An instance of <see cref="PoToItemViewModel"/> containing the purchase order details and other relevant data.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null, the purchase order list is empty, or the customer ID is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful addition, returns the details of the added services with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no services were added.
        /// </returns>
        [HttpPost]
        [Route("AddNewServices")]
        public IActionResult AddNewServices(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.PurchaseOrderId.Count <= 0 || request.CustomerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.AddNewServices(request);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddNewServices - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Services Item Data
        /// <summary>
        /// Retrieves service details for a job ticket based on the provided service and purchase order IDs.
        /// </summary>
        /// <param name="serviceId">The unique identifier for the service.</param>
        /// <param name="purchaseId">The unique identifier for the purchase order.</param>
        /// <param name="projectId">The optional unique identifier for the project, if applicable.</param>
        /// <param name="custId">The customer ID associated with the job ticket.</param>
        /// <param name="isAsset">Indicates whether the service is related to an asset.</param>
        /// <param name="IsCheckInProject">Indicates whether the service is being checked in for a project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the service ID, purchase ID, or customer ID is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the service details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching service records are found.
        /// </returns>
        [HttpGet]
        [Route("GetJobticketService")]
        public IActionResult GetJobticketService(Guid serviceId, Guid purchaseId, Guid? projectId, long custId, long? subCustomerId, bool isAsset, bool IsCheckInProject, string afeNumber)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (serviceId == null || purchaseId == null || serviceId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.GetServicePOItem(serviceId, purchaseId, projectId, custId, subCustomerId, isAsset, IsCheckInProject, afeNumber);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetJobticketService - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add New Materials
        /// <summary>
        /// Adds new materials to a job ticket based on the provided purchase order and customer information.
        /// </summary>
        /// <param name="request">The request model containing purchase order IDs, customer ID, and other relevant details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request model is null or contains invalid values.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful addition, returns the added materials data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching records are found.
        /// </returns>
        [HttpPost]
        [Route("AddNewMaterials")]
        public IActionResult AddNewMaterials(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.PurchaseOrderId.Count <= 0 || request.CustomerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.AddNewMaterials(request);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddNewMaterials - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Materials Item Data
        /// <summary>
        /// Retrieves job ticket material details based on the provided material ID, purchase ID, and other relevant criteria.
        /// </summary>
        /// <param name="materialId">The unique identifier for the material.</param>
        /// <param name="purchaseId">The unique identifier for the purchase order.</param>
        /// <param name="projectId">The optional unique identifier for the project.</param>
        /// <param name="custId">The unique identifier for the customer.</param>
        /// <param name="isAsset">A boolean flag indicating if the item is an asset.</param>
        /// <param name="IsCheckInProject">A boolean flag indicating if the item is checked in the project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if any of the required parameters are invalid or missing.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the material details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching material records are found.
        /// </returns>
        [HttpGet]
        [Route("GetJobticketMaterial")]
        public IActionResult GetJobticketMaterial(Guid materialId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (materialId == null || purchaseId == null || materialId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.GetMaterialPOItem(materialId, purchaseId, projectId, custId, isAsset, IsCheckInProject);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetJobticketMaterial - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill PurchaseOrder
        /// <summary>
        /// Fills a purchase order with the provided details.
        /// </summary>
        /// <param name="request">An instance of <see cref="PoToItemViewModel"/> containing the purchase order details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided request is null or contains invalid values.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful completion, returns the filled purchase order details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching records are found or if the operation could not be completed.
        /// </returns>
        [HttpPost]
        [Route("FillPurchaseOrder")]
        public IActionResult FillPurchaseOrder(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _jobTicketRepo.FillPurchaseOrderNo(request, userId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FillPurchaseOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill Equipment Purchase OrderNo
        /// <summary>
        /// Fills an equipment purchase order with the provided details.
        /// </summary>
        /// <param name="request">An instance of <see cref="PoToItemViewModel"/> containing the equipment purchase order details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided request is null or contains invalid values.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful completion, returns the filled equipment purchase order details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching records are found or if the operation could not be completed.
        /// </returns>
        [HttpPost]
        [Route("FillEquipmentPurchaseOrderNo")]
        public IActionResult FillEquipmentPurchaseOrderNo(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _jobTicketRepo.FillEquipmentPurchaseOrderNo(request, userId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FillPurchaseOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill Fleet Purchase OrderNo
        /// <summary>
        /// Fills a fleet purchase order with the provided details.
        /// </summary>
        /// <param name="request">An instance of <see cref="PoToItemViewModel"/> containing the fleet purchase order details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided request is null or contains invalid values.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful completion, returns the filled fleet purchase order details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching records are found or if the operation could not be completed.
        /// </returns>
        [HttpPost]
        [Route("FillFleetPurchaseOrderNo")]
        public IActionResult FillFleetPurchaseOrderNo(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _jobTicketRepo.FillFleetPurchaseOrderNo(request, userId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FillFleetPurchaseOrderNo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill Haul Purchase OrderNo
        /// <summary>
        /// Fills a haul purchase order with the provided details.
        /// </summary>
        /// <param name="request">An instance of <see cref="PoToItemViewModel"/> containing the haul purchase order details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided request is null or contains invalid values.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful completion, returns the filled haul purchase order details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching records are found or if the operation could not be completed.
        /// </returns>
        [HttpPost]
        [Route("FillHaulPurchaseOrderNo")]
        public IActionResult FillHaulPurchaseOrderNo(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _jobTicketRepo.FillHaulPurchaseOrderNo(request, userId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FillHaulPurchaseOrderNo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill Service Purchase OrderNo
        /// <summary>
        /// Fills a service purchase order with the provided details.
        /// </summary>
        /// <param name="request">An instance of <see cref="PoToItemViewModel"/> containing the service purchase order details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided request is null or contains invalid values.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful completion, returns the filled service purchase order details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching records are found or if the operation could not be completed.
        /// </returns>
        [HttpPost]
        [Route("FillServicePurchaseOrderNo")]
        public IActionResult FillServicePurchaseOrderNo(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _jobTicketRepo.FillServicePurchaseOrderNo(request, userId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FillHaulPurchaseOrderNo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill Material Purchase OrderNo
        /// <summary>
        /// Fills a material purchase order with the provided details.
        /// </summary>
        /// <param name="request">An instance of <see cref="PoToItemViewModel"/> containing the material purchase order details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided request is null or contains invalid values.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful completion, returns the filled material purchase order details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching records are found or if the operation could not be completed.
        /// </returns>
        [HttpPost]
        [Route("FillMaterialPurchaseOrderNo")]
        public IActionResult FillMaterialPurchaseOrderNo(PoToItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                var result = _jobTicketRepo.FillMaterialPurchaseOrderNo(request, userId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FillMaterialPurchaseOrderNo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetCustomerData
        /// <summary>
        /// Retrieves customer data based on the provided identifiers and location details.
        /// </summary>
        /// <param name="customerId">The unique identifier for the customer.</param>
        /// <param name="jobClassTypeId">The unique identifier for the job class type.</param>
        /// <param name="leaseLocationId">The unique identifier for the lease location.</param>
        /// <param name="branchLocationId">The unique identifier for the branch location.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the customer ID is invalid (less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the customer data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetCustomerData")]
        public IActionResult GetCustomerData(long branchId, long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, long? subcustomer, Guid? billingTypeId, string currentAFENumber = null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.GetCustomerData(branchId, customerId, jobClassTypeId, leaseLocationId, branchLocationId, subcustomer, billingTypeId, currentAFENumber);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobBidController GetCustomerData - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetCustomerData
        /// <summary>
        /// Retrieves the tax percentage applicable for a job ticket based on customer and location details.
        /// </summary>
        /// <param name="customerId">The unique identifier for the customer.</param>
        /// <param name="CustomerSalesTaxTypeId">The identifier for the customer's sales tax type.</param>
        /// <param name="leaseLocationId">The unique identifier for the lease location.</param>
        /// <param name="branchLocationId">The unique identifier for the branch location.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the customer ID is invalid (less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the tax percentage with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetTaxPercentageForJobTicket")]
        public IActionResult GetTaxPercentageForJobTicket(long customerId, int CustomerSalesTaxTypeId, Guid leaseLocationId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response.Data = _jobTicketRepo.GetTaxPercentageForJobTicket(customerId, CustomerSalesTaxTypeId, leaseLocationId, branchLocationId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicket GetTaxPercentageForJobTicket - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region Add Per Diem Request
        /// <summary>
        /// Adds or retrieves a per diem request based on the provided ID.
        /// </summary>
        /// <param name="id">The unique identifier for the per diem request. If null, a new request is created.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval or addition, returns the per diem request data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("AddPerDiemRequest")]
        public IActionResult AddPerDiemRequest(Guid? id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.AddPerDiemRequest(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddPerDiemRequest - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of per diem request dates for a specific employee.
        /// </summary>
        /// <param name="employeeId">The unique identifier for the employee whose per diem request dates are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="employeeId"/> is empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns a list of per diem request dates with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetPerDiemRequestDateList")]
        public IActionResult GetPerDiemRequestDateList(Guid employeeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (employeeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.GetPerDiemRequestDateList(employeeId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetPerDiemRequestDateList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves per diem request data for a specific employee and request ID.
        /// </summary>
        /// <param name="employeeId">The unique identifier for the employee whose per diem request data is to be retrieved.</param>
        /// <param name="perDiemRequestId">The unique identifier for the per diem request.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if either <paramref name="employeeId"/> or <paramref name="perDiemRequestId"/> is empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the per diem request data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetPerDiemRequestData")]
        public IActionResult GetPerDiemRequestData(Guid employeeId, Guid perDiemRequestId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (employeeId == Guid.Empty || perDiemRequestId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.GetPerDiemRequestData(employeeId, perDiemRequestId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetPerDiemRequestData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region FillBidClass
        /// <summary>
        /// Retrieves bid class information for a specified project.
        /// </summary>
        /// <param name="projectId">The unique identifier for the project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if <paramref name="projectId"/> is empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the bid class data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillBidClass")]
        public IActionResult FillBidClass(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.FillBidClass(projectId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController FillBidClass - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Fill Project
        /// <summary>
        /// Retrieves a list of projects associated with a specified customer.
        /// </summary>
        /// <param name="custId">The unique identifier for the customer.</param>
        /// <param name="type">The type of projects to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if <paramref name="custId"/> is less than or equal to 0.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the project data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillCustomerProjects")]
        public IActionResult FillCustomerProjects(long custId, string type)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (custId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.FillProject(custId, type);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController FillCustomerProjects - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region FillBidItem
        /// <summary>
        /// Retrieves a list of bid items associated with a specified project and bid class.
        /// </summary>
        /// <param name="projectId">The unique identifier for the project.</param>
        /// <param name="bidClassId">The unique identifier for the bid class.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if <paramref name="projectId"/> or <paramref name="bidClassId"/> is an empty GUID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the bid item data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>

        [HttpGet]
        [Route("FillBidItem")]
        public IActionResult FillBidItem(Guid projectId, Guid bidClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty || bidClassId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.FillBidItem(projectId, bidClassId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController FillBidItem - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region FillBidClass
        /// <summary>
        /// Retrieves the name of a purchase order by its unique identifier.
        /// </summary>
        /// <param name="poId">The unique identifier for the purchase order.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if <paramref name="poId"/> is an empty GUID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the purchase order name with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetPONameById")]
        public IActionResult GetPONameById(Guid poId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (poId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.GetPONameById(poId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController FillBidClass - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Retrieves the item associated with a specific asset ID for a given customer.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier for the asset.</param>
        /// <param name="customerId">The unique identifier for the customer.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no record is found for the provided <paramref name="assignAssetId"/> and <paramref name="customerId"/>.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the associated item with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetAssetIdToItem")]
        public IActionResult GetAssetIdToItem(Guid assignAssetId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketRepo.GetAssetIdToItem(assignAssetId, customerId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetAssetIdToItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }


        /// <summary>
        /// Retrieves the item associated with a specific Invoice Type for a given customer.
        /// </summary>
        /// <param name="customerId">The unique identifier for the customer.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no record is found for the provided <paramref name="assignAssetId"/> and <paramref name="customerId"/>.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the associated item with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetCustInvType")]
        public IActionResult GetCustInvType(string idcustname)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketRepo.GetCustInvType(idcustname);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetAssetIdToItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #region FillBidClass
        /// <summary>
        /// Retrieves per diem information for an employee based on the provided job ticket date, customer ID, and project ID.
        /// </summary>
        /// <param name="employeeId">The unique identifier for the employee.</param>
        /// <param name="jobTicketDate">The date of the job ticket for which per diem information is being requested.</param>
        /// <param name="customerId">The unique identifier for the customer associated with the job ticket.</param>
        /// <param name="projectId">The unique identifier for the project associated with the job ticket.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="employeeId"/> is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the per diem information with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetEmployeePrediem")]
        public IActionResult GetEmployeePrediem(Guid employeeId, DateTime jobTicketDate, long customerId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (employeeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.GetEmployeePrediem(employeeId, jobTicketDate, customerId, projectId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetEmployeePrediem - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Matches the quantity of items received against the purchase order (PO) quantity.
        /// </summary>
        /// <param name="itemId">The unique identifier for the item to match.</param>
        /// <param name="poId">The unique identifier for the purchase order.</param>
        /// <param name="type">An integer representing the type of match operation. The specific values and their meanings should be defined in the documentation or codebase.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no matching records are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful matching, returns the matched quantity information with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("MatchPOReceiveQuantity")]
        public IActionResult MatchPOReceiveQuantity(Guid itemId, Guid poId, int type, int detailId, Guid uomTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketRepo.MatchPOReceiveQuantity(itemId, poId, type, detailId, uomTypeId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController MatchPOReceiveQuantity - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #region Branch Mapping Data
        /// <summary>
        /// Retrieves the branch mapping data for a specified branch location.
        /// </summary>
        /// <param name="branchLocationId">The unique identifier for the branch location.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no branch mapping data is found for the given branch location ID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the branch mapping data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillBranchMappingData")]
        public IActionResult FillBranchMappingData(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketRepo.FillBranchMappingData(branchLocationId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FillBranchMappingData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("FillBillingTypeBasedOnJobType")]
        public IActionResult FillBillingTypeBasedOnJobType(Guid jobClassTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.FillBillingTypeBasedOnJobType(jobClassTypeId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FillBranchMappingData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Itemclassids mapping Data
        [HttpPost]
        [Route("GetJobClassTypesByItemClass")]
        public IActionResult GetJobClassTypesByItemClass([FromBody] List<long> itemClassIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketRepo.GetJobClassTypesByItemClass(itemClassIds);
                if (result == null || !result.Any())
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = null;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.OK;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetJobClassTypesByItemClass - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Customers mapping Data
        [HttpPost]
        [Route("GetSubCustomersByParent")]
        public IActionResult GetSubCustomersByParent([FromBody] long parentCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _jobTicketRepo.GetSubCustomersByParent(parentCustomerId);
                if (result == null || !result.Any())
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = null;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.OK;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetSubCustomersByParent - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion
        #region ViewHistoryDetail
        /// <summary>
        /// Retrieves the details of a specific history entry based on the provided history ID.
        /// </summary>
        /// <param name="historyId">The unique identifier for the history entry.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="historyId"/> is invalid (i.e., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no history entry is found for the given <paramref name="historyId"/>.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the history details with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("ViewHistoryDetail")]
        public IActionResult ViewHistoryDetail(long historyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (historyId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.ViewHistoryDetail(historyId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController ViewHistoryDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Employee Title UOM
        /// <summary>
        /// Retrieves the unit of measure (UOM) information for a specific employee based on their title, project, and customer.
        /// </summary>
        /// <param name="employeeTitleId">The unique identifier for the employee's title.</param>
        /// <param name="projectId">The unique identifier for the project.</param>
        /// <param name="custId">The unique identifier for the customer.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="employeeTitleId"/> is null or <paramref name="custId"/> is less than zero.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no UOM information is found for the given parameters.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the UOM information with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetEmployeeUOM")]
        public IActionResult GetEmployeeUOM(Guid employeeTitleId, Guid projectId, long custId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (employeeTitleId == null || custId < 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _jobTicketRepo.GetEmployeeUOM(employeeTitleId, projectId, custId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetJobticketMaterial - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get JobTicket Comments
        /// <summary>
        /// Retrieves comments related to a specific job ticket based on the provided job ticket identifier.
        /// </summary>
        /// <param name="jobTicketId">The unique identifier for the job ticket.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="jobTicketId"/> is empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the job ticket comments with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetJobTicketComments")]
        public IActionResult GetJobTicketComments(Guid jobTicketId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (jobTicketId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;



                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.GetJobTicketComments(jobTicketId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;



                _logger.LogError($"JobTicketController GetInvoiceComments - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region Add Job Ticket Comment
        /// <summary>
        /// Adds a comment to a specific job ticket based on the provided request data.
        /// </summary>
        /// <param name="request">The <see cref="AddJobTicketCommentRequestViewModel"/> containing the job ticket ID and comment text.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="request"/> is invalid (e.g., null, empty comment, or empty job ticket ID).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful addition, returns the result of the comment addition with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpPost]
        [Route("AddJobTicketComment")]
        public IActionResult AddJobTicketComment([FromBody] AddJobTicketCommentRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Comments) || request.JobTicketId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;



                    return StatusCode(response.Code, response);
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _jobTicketRepo.AddJobTicketComment(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"JobTicketController AddJobTicketComment - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Mileage Request Data
        /// <summary>
        /// Retrieves the data associated with a specific mileage request based on the provided request ID.
        /// </summary>
        /// <param name="mileageRequestId">The unique identifier of the mileage request.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the <paramref name="mileageRequestId"/> is invalid (e.g., Guid.Empty).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the data associated with the mileage request with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("GetMileageRequestData")]
        public IActionResult GetMileageRequestData(Guid mileageRequestId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (mileageRequestId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.GetMileageRequestData(mileageRequestId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetInvoiceComments - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Combines and generates an invoice based on the provided request data.
        /// </summary>
        /// <param name="request">The <see cref="GenerateInvoice"/> object containing the necessary information to generate the invoice.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful generation, returns the combined invoice data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpPost]
        [Route("CombineAndGenerateInvoice")]
        public IActionResult CombineAndGenerateInvoice(GenerateInvoice request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _jobTicketRepo.GetCombineAndGenerateInvoice(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController CombineAndGenerateInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Combines and generates Multiple an invoice based on the provided request data.
        /// </summary>
        /// <param name="request">The <see cref="GenerateInvoice"/> object containing the necessary information to generate the invoice.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful generation, returns the combined invoice data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpPost]
        [Route("CombineAndGenerateMultiInvoice")]
        public IActionResult CombineAndGenerateMultiInvoice(GenerateInvoice request)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _jobTicketRepo.GetMultipleCombineAndGenerateInvoice(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController CombineAndGenerateMultiInvoice - {ex}");
            }

            return StatusCode(response.Code, response);
        }




        /// <summary>
        /// Combines and generates an invoice and saves it based on the provided request data.
        /// </summary>
        /// <param name="request">The <see cref="JobTicketInvoiceViewModel"/> object containing the necessary information to generate and save the invoice.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request object is invalid or required fields are missing.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if a record with the same invoice number already exists.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful save, returns the status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpPost]
        [Consumes("multipart/form-data")]
        [Route("CombineAndGenerateInvoiceSave")]
        public async Task<IActionResult> CombineAndGenerateInvoiceSave([FromForm] JobTicketInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || CommonMethods.ExtractNumbers(request.InvoiceNo) == 0 || request.CustomerId == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                //var isDuplicateRecord = _jobTicketRepo.IsDuplicateCombineAndGenerateInvoice(request.Id, request.InvoiceNo);
                //if (isDuplicateRecord)
                //{
                //    response.Code = (int)HttpStatusCode.AlreadyReported;
                //    response.Message = "Record already exists! Choose Different Invoice No.";

                //    return StatusCode(response.Code, response);
                //}
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = await _jobTicketRepo.CombineAndGenerateInvoiceSave(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController CombineAndGenerateInvoiceSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Combines and generates an invoice and saves it based on the provided request data.
        /// </summary>
        /// <param name="request">The <see cref="JobTicketInvoiceViewModel"/> object containing the necessary information to generate and save the invoice.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request object is invalid or required fields are missing.
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if a record with the same invoice number already exists.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful save, returns the status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpPost]
        [Consumes("multipart/form-data")]
        [Route("CombineAndGenerateMultiInvoiceSave")]
        public async Task<IActionResult> CombineAndGenerateMultiInvoiceSave([FromForm] MultiplJobTicketInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.JobTicketInvoiceViewModels.Any(p => p.CustomerId == 0))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                foreach (var item in request.JobTicketInvoiceViewModels)
                {
                    item.CreatedBy = Guid.Parse(userId);
                }
                //var isDuplicateRecord = _jobTicketRepo.IsDuplicateCombineAndGenerateInvoice(request.Id, request.InvoiceNo);
                //if (isDuplicateRecord)
                //{
                //    response.Code = (int)HttpStatusCode.AlreadyReported;
                //    response.Message = "Record already exists! Choose Different Invoice No.";

                //    return StatusCode(response.Code, response);
                //}
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = await _jobTicketRepo.CombineAndGenerateMultiInvoiceSave(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController CombineAndGenerateInvoiceSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("GetItems")]
        public ActionResult GetItems(string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetItems(searchTerm, page, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicket GetItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }

        #region Download Vendor PO Invoice
        /// <summary>
        /// Downloads a purchase order document by its ID.
        /// </summary>
        /// <param name="documentId">The unique identifier of the document to download.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> with the file path of the downloaded document if successful.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if the document cannot be found or an error occurs.
        /// </returns>
        [HttpGet]
        [Route("DownloadInvoiceDocument")]
        public ActionResult DownloadInvoiceDocument(long documentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string filepath = _jobTicketRepo.DownloadInvoiceDocument(documentId);
                if (filepath != null)
                {
                    string filePath = _hostEnvironment.ContentRootPath.ToString() + $"{filepath}";
                    response.Data = filePath;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController DownloadVendorPOInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }
        #endregion

        #region Download Vendor PO Invoice
        /// <summary>
        /// Get Invoice pdf file.
        /// </summary>
        /// <param name="documentId">The unique identifier of the document to download.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> with the file path of the downloaded document if successful.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if the document cannot be found or an error occurs.
        /// </returns>
        [HttpGet]
        [Route("GenerateInvoicePdf")]
        public ActionResult GenerateInvoicePdf(Guid jobTicketId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (jobTicketId != Guid.Empty)
                {
                    response = _jobTicketRepo.GenerateInvoiceFile(jobTicketId).Result;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController DownloadVendorPOInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }

        [HttpGet]
        [Route("GenerateJobTicketPdf")]
        public ActionResult GenerateJobTicketPdf(Guid jobTicketId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (jobTicketId != Guid.Empty)
                {
                    response = _jobTicketRepo.GenerateJobTicketPdf(jobTicketId).Result;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController DownloadVendorPOInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }

        [HttpPost]
        [Route("BulkDownloadJobTicketPdfs")]
        public async Task<IActionResult> BulkDownloadJobTicketPdfs([FromBody] List<Guid> ticketIds)
        {
            try
            {
                _logger.LogInformation($"BulkDownloadJobTicketPdfs called with {ticketIds?.Count ?? 0} ticket IDs");

                if (ticketIds == null || ticketIds.Count == 0)
                {
                    _logger.LogWarning("BulkDownloadJobTicketPdfs: No tickets provided");
                    return BadRequest("No tickets provided.");
                }

                var zipBytes = await _jobTicketRepo.BulkGenerateJobTicketPdfs(ticketIds);

                if (zipBytes == null || zipBytes.Length == 0)
                {
                    return StatusCode((int)HttpStatusCode.InternalServerError, "Failed to generate PDFs.");
                }

                return File(zipBytes, "application/zip", $"FieldTickets_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController BulkDownloadJobTicketPdfs - {ex}");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while generating PDFs.");
            }
        }

        #endregion

        #region Download Vendor PO Invoice
        /// <summary>
        /// invoice send to the customer.
        /// </summary>
        /// <param name="documentId">The unique identifier of the document to download.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> with the file path of the downloaded document if successful.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if the document cannot be found or an error occurs.
        /// </returns>
        [HttpGet]
        [Route("SendInvoiceToCustomer")]
        public ActionResult SendInvoiceToCustomer(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (invoiceId != Guid.Empty)
                {
                    response = _jobTicketRepo.SendInvoiceToCustomer(invoiceId);
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController DownloadVendorPOInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }

        [HttpGet]
        [Route("SendInvoiceSummaryToCustomer")]
        public ActionResult SendInvoiceSummaryToCustomer(Guid invoiceId, string summaryUrl)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (invoiceId != Guid.Empty)
                {
                    response = _jobTicketRepo.SendInvoiceSummaryToCustomer(invoiceId, summaryUrl);
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController DownloadVendorPOInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }
        #endregion



        /// <summary>
        /// Retrieves a combined and generated invoice by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the invoice to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the invoice data.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is empty or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the status code of <see cref="HttpStatusCode.OK"/> with the invoice data in the response.
        /// </returns>
        [HttpGet]
        [Route("GetByIdCombineAndGenerateInvoice")]
        public IActionResult GetByIdCombineAndGenerateInvoice(Guid id, bool isDuplicate = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.GetByIdCombineAndGenerateInvoice(id, isDuplicate);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetByIdCombineAndGenerateInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves details for job ticket invoices based on the customer ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for which invoice details are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the invoice details.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided customer ID is zero or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the status code of <see cref="HttpStatusCode.OK"/> with the invoice details in the response.
        /// </returns>
        [HttpGet]
        [Route("AddJobTocketInvoiceDetail")]
        public IActionResult AddJobTocketInvoiceDetail(long customerId, Guid itemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.AddJobTocketInvoiceDetail(customerId, itemId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddJobTocketInvoiceDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }


        [HttpGet]
        [Route("AddBundleItemJTInvoiceDetail")]
        public IActionResult AddBundleItemJTInvoiceDetail(Guid itemid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (itemid == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.AddBundleItemJTInvoiceDetail(itemid);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddBundleItemJTInvoiceDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the rates for a specified item and unit of measure (UOM) for a given customer.
        /// </summary>
        /// <param name="itemCodeId">The ID of the item code for which rates are to be retrieved.</param>
        /// <param name="uomId">The ID of the unit of measure associated with the item.</param>
        /// <param name="customerId">The ID of the customer for whom the rates are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the rate information.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided item code ID or UOM ID is empty or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the status code of <see cref="HttpStatusCode.OK"/> with the rate details in the response.
        /// </returns>
        [HttpGet]
        [Route("GetRates")]
        public IActionResult GetRates(Guid itemCodeId, Guid uomId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (itemCodeId == Guid.Empty || uomId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.GetRates(itemCodeId, uomId, customerId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController GetItemClassRateForProject - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Adds a standalone invoice by calling the repository method to process the invoice creation.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful processing, returns the status code of <see cref="HttpStatusCode.OK"/> with details of the newly created invoice in the response.
        /// </returns>
        [HttpGet]
        [Route("AddStandaloneInvoice")]
        public IActionResult AddStandaloneInvoice()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.AddStandaloneInvoice();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController AddStandaloneInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Deletes a job ticket invoice by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the job ticket invoice to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided identifier is empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful deletion, returns <see cref="HttpStatusCode.OK"/> with a response indicating the result of the deletion.
        /// </returns>
        [HttpDelete]
        [Route("DeleteJobTicketInvoice")]
        public IActionResult DeleteJobTicketInvoice(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.DeleteJobTicketInvoice(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController DeleteJobTicketInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Deletes a job ticket invoice by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the job ticket invoice to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided identifier is empty.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful deletion, returns <see cref="HttpStatusCode.OK"/> with a response indicating the result of the deletion.
        /// </returns>
        [HttpDelete]
        [Route("VoidJobTicketInvoice")]
        public IActionResult VoidJobTicketInvoice(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.VoidJobTicketInvoice(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController DeleteJobTicketInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region FillICustomerPaymentCycle
        /// <summary>
        /// Retrieves the payment cycle details for a specific customer.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer for whom to retrieve the payment cycle details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided customer identifier is less than or equal to zero.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the payment cycle details in the response data.
        /// </returns>
        [HttpGet]
        [Route("FillICustomerPaymentCycle")]
        public IActionResult FillICustomerPaymentCycle(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.FillICustomerPaymentCycle(customerId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FillICustomerPaymentCycle - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Retrieves change order details for a specific project.
        /// </summary>
        /// <param name="ProjectId">The unique identifier of the project for which to retrieve the change order details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided project identifier is an empty GUID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the change order details in the response data.
        /// </returns>
        [HttpGet]
        [Route("FillChangeOrder")]
        public IActionResult FillChangeOrder(Guid ProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (ProjectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.FillChangeOrderRequest(ProjectId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController FillChangeOrder - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region ChangeOrder FillBidClass
        /// <summary>
        /// Retrieves the bid class details for a specific change order.
        /// </summary>
        /// <param name="ChangeOrderId">The unique identifier of the change order for which to retrieve bid class details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided change order identifier is an empty GUID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the bid class details in the response data.
        /// </returns>
        [HttpGet]
        [Route("FillChangeOrderBidClass")]
        public IActionResult FillChangeOrderBidClass(Guid ChangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (ChangeOrderId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.FillChangeOrderBidClass(ChangeOrderId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController FillChangeOrderBidClass - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeOrder FillBidItem
        /// <summary>
        /// Retrieves the bid item details for a specific change order and bid class.
        /// </summary>
        /// <param name="ChangeOrderId">The unique identifier of the change order for which to retrieve bid items.</param>
        /// <param name="bidClassId">The unique identifier of the bid class for which to retrieve bid items.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if either the change order identifier or the bid class identifier is an empty GUID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the bid item details in the response data.
        /// </returns>
        [HttpGet]
        [Route("FillChangeOrderBidItem")]
        public IActionResult FillChangeOrderBidItem(Guid ChangeOrderId, Guid bidClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (ChangeOrderId == Guid.Empty || bidClassId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _jobTicketRepo.FillChangeOrderBidItem(ChangeOrderId, bidClassId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController FillChangeOrderBidItem - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCustomersList
        /// <summary>
        /// Retrieves a list of all customers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of all customers in the response data.
        /// </returns>
        [HttpGet]
        [Route("GetAllCustomersList")]
        public IActionResult GetAllCustomersList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetAllCustomersList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetAllCustomersList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllSupervisorsList
        /// <summary>
        /// Retrieves a list of all supervisors.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of all supervisors in the response data.
        /// </returns>
        [HttpGet]
        [Route("GetAllSupervisorsList")]
        public IActionResult GetAllSupervisorsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetAllSupervisorsList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetAllSupervisorsList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllLeaseLocsList
        /// <summary>
        /// Retrieves a list of all lease locations.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of all lease locations in the response data.
        /// </returns>
        [HttpGet]
        [Route("GetAllLeaseLocsList")]
        public IActionResult GetAllLeaseLocsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetAllLeaseLocsList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetAllLeaseLocsList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllBillTypesList
        /// <summary>
        /// Retrieves a list of all billing types.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of all billing types in the response data.
        /// </returns>
        [HttpGet]
        [Route("GetAllBillTypesList")]
        public IActionResult GetAllBillTypesList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetAllBillTypesList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetAllSupervisorsList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllClassTypesList
        /// <summary>
        /// Retrieves a list of all class types.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of all class types in the response data.
        /// </returns>
        [HttpGet]
        [Route("GetAllClassTypesList")]
        public IActionResult GetAllClassTypesList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetAllClassTypesList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetAllClassTypesList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllJTOrderBy
        /// <summary>
        /// Retrieves a list of all job ticket order options.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of all job ticket order options in the response data.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTOrderBy")]
        public IActionResult GetAllJTOrderBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetAllJTOrderBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetAllJTNoList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllJTAFE
        /// <summary>
        /// Retrieves a list of all job ticket AFE records.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of all job ticket AFE records in the response data.
        /// </returns>

        [HttpGet]
        [Route("GetAllJTAFE")]
        public IActionResult GetAllJTAFE()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetAllJTAFE();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllJTAFE - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllJTInvoice
        /// <summary>
        /// Retrieves a list of all job ticket invoices.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of all job ticket invoices in the response data.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTInvoice")]
        public IActionResult GetAllJTInvoice()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetAllJTInvoice();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllJTInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCustomerForemanList
        /// <summary>
        /// Retrieves a list of all customer foremen.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of all customer foremen in the response data.
        /// </returns>
        [HttpGet]
        [Route("GetAllCustomerForemanList")]
        public IActionResult GetAllCustomerForemanList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetAllCustomerForemanList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllCustomerForemanList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        /// <summary>
        /// Retrieves a filtered list of invoice numbers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the filtered list of invoice numbers in the response data.
        /// </returns>
        [HttpGet]
        [Route("InvoiceNumberListFilter")]
        public IActionResult InvoiceNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _jobTicketRepo.InvoiceNumberListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController InvoiceNumberListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        /// <summary>
        /// Retrieves a filtered list of customer names for invoices.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the filtered list of customer names in the response data.
        /// </returns>
        [HttpGet]
        [Route("InvoiceCustomerNameListFilter")]
        public IActionResult InvoiceCustomerNameListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _jobTicketRepo.InvoiceCustomerNameListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController InvoiceCustomerNameListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region ReadyToInvoiceJobTicketNoFilter
        /// <summary>
        /// Retrieves a filtered list of job ticket numbers that are ready to be invoiced.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the filtered list of job ticket numbers in the response data.
        /// </returns>
        [HttpGet]
        [Route("ReadyToInvoiceJobTicketNoFilter")]
        public IActionResult ReadyToInvoiceJobTicketNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.ReadyToInvoiceJobTicketNoFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController ReadyToInvoiceJobTicketNoFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region ReadyToInvoiceJobTicketCustomerFilter
        /// <summary>
        /// Retrieves a filtered list of job tickets based on customers that are ready to be invoiced.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the filtered list of job tickets by customer in the response data.
        /// </returns>
        [HttpGet]
        [Route("ReadyToInvoiceJobTicketCustomerFilter")]
        public IActionResult ReadyToInvoiceJobTicketCustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.ReadyToInvoiceJobTicketCustomerFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController ReadyToInvoiceJobTicketCustomerFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region ReadyToInvoiceJTOrderByFilter
        /// <summary>
        /// Retrieves a list of job tickets ready to be invoiced, ordered by a specific filter.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the ordered list of job tickets ready for invoicing in the response data.
        /// </returns>
        [HttpGet]
        [Route("ReadyToInvoiceJTOrderByFilter")]
        public IActionResult ReadyToInvoiceJTOrderByFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.ReadyToInvoiceJTOrderByFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController ReadyToInvoiceJTOrderByFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region ReadyToInvoiceJobTicketSupervisorFilter
        /// <summary>
        /// Retrieves a list of job tickets ready to be invoiced, filtered by supervisor.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of job tickets filtered by supervisor in the response data.
        /// </returns>
        [HttpGet]
        [Route("ReadyToInvoiceJobTicketSupervisorFilter")]
        public IActionResult ReadyToInvoiceJobTicketSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.ReadyToInvoiceJobTicketSupervisorFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController ReadyToInvoiceJobTicketSupervisorFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ReadyToInvoiceJobTicketLeaseLocFilter
        /// <summary>
        /// Retrieves a list of job tickets ready to be invoiced, filtered by lease location.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of job tickets filtered by lease location in the response data.
        /// </returns>
        [HttpGet]
        [Route("ReadyToInvoiceJobTicketLeaseLocFilter")]
        public IActionResult ReadyToInvoiceJobTicketLeaseLocFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.ReadyToInvoiceJobTicketLeaseLocFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController ReadyToInvoiceJobTicketLeaseLocFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region ReadyToInvoiceJTAFEFilter
        /// <summary>
        /// Retrieves a list of job tickets ready to be invoiced, filtered by jobticket afe criteria.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of job tickets filtered by JTAFE criteria in the response data.
        /// </returns>
        [HttpGet]
        [Route("ReadyToInvoiceJTAFEFilter")]
        public IActionResult ReadyToInvoiceJTAFEFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.ReadyToInvoiceJTAFEFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController ReadyToInvoiceJTAFEFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region ReadyToInvoiceJobTicketBillTypeFilter
        /// <summary>
        /// Retrieves a list of job tickets ready to be invoiced, filtered by bill type criteria.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of job tickets filtered by bill type criteria in the response data.
        /// </returns>
        [HttpGet]
        [Route("ReadyToInvoiceJobTicketBillTypeFilter")]
        public IActionResult ReadyToInvoiceJobTicketBillTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.ReadyToInvoiceJobTicketBillTypeFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController ReadyToInvoiceJobTicketBillTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ReadyToInvoiceJobTicketClassTypeFilter
        /// <summary>
        /// Retrieves a list of job tickets ready to be invoiced, filtered by class type criteria.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns <see cref="HttpStatusCode.OK"/> with the list of job tickets filtered by class type criteria in the response data.
        /// </returns>
        [HttpGet]
        [Route("ReadyToInvoiceJobTicketClassTypeFilter")]
        public IActionResult ReadyToInvoiceJobTicketClassTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.ReadyToInvoiceJobTicketClassTypeFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController ReadyToInvoiceJobTicketClassTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        ///  Get all menu with it's link for direct redirect 
        /// </summary>
        /// <param name="menuName">For perticular menu like PurchaseOrder,JobTicket etc..</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 404 status code if the menuName is invalid.
        /// - A 200 status code if the retrieval is successful, with the menu with it's link data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAFEs")]
        public IActionResult GetAFEs(string afeName, long customerId, long subcustomerId, long branchLocationId, Guid jobClassTypeId, Guid billingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.GetAFEs(afeName, customerId, subcustomerId, branchLocationId, jobClassTypeId, billingTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetAFEs - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Translate a description to the target language.
        /// </summary>
        /// <param name="description">Text to translate</param>
        /// <param name="targetLanguage">Target language code (e.g., 'es' for Spanish)</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if translation is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("TranslateDescription")]
        public IActionResult TranslateDescription(string description, string targetLanguage)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
               
                response = _jobTicketRepo.TranslateDescription(description, targetLanguage);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController TranslateDescription - {ex}");
            }

            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("RephraseDescription")]
        public IActionResult RephraseDescription(string description)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.RephraseDescription(description);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController RephraseDescription - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }

            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("FetchServiceImagesForModal")]
        public IActionResult FetchServiceImagesForModal(string afeNo, string serviceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _jobTicketRepo.FetchServiceImagesForModal(afeNo, serviceId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FetchServiceImagesForModal - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }

            return StatusCode(response.Code, response);
        }
    }
}
