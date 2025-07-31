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
    public interface IJobTicketTaxMaster
    {
        /// <summary>
        /// Get all job ticket tax from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJobTicketTax(SearchRequestModel searchRequest);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="JobTicketTaxMasterViewModel"/> object.
        /// </returns>
        JobTicketTaxMasterViewModel Add();

        /// <summary>
        /// Get job ticket tax by perticular job ticket tax id from database.
        /// </summary>
        /// <param name="id">The JobTicketTax identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetJobTicketTax(Guid id);

        /// <summary>
        /// Insert or update job ticket tax in database.
        /// </summary>
        /// <param name="request"><see cref="JobTicketTaxMasterViewModel"/>The JobTicketTaxMaster model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveJobTicketTax(JobTicketTaxMasterViewModel request);

        /// <summary>
        /// Delete job ticket tax by perticular job ticket tax id from database.
        /// </summary>
        /// <param name="id">The JobTicketTaxMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteJobTicketTax(Guid id);

        /// <summary>
        /// Get list of country based on state agency
        /// </summary>
        /// <param name="stateAgencyId">The StateAgency identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillCounty(Guid stateAgencyId);

        /// <summary>
        /// Get list of country based on state
        /// </summary>
        /// <param name="stateId">The State identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillCountyByStateId(long stateId);

        /// <summary>
        /// Get list of city based on country
        /// </summary>
        /// <param name="countyName">The Country identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillCity(long countyName);

        /// <summary>
        /// Get tax percentage based on customer,lease location,brach location etc..
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Lease Location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <param name="employeeId">The Employee identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOM identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetTaxPercentage(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid employeeId, Guid UOMForCustomerAndVendorId);

        /// <summary>
        /// Get asset tax percentage based on customer,lease location,brach location etc..
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Lease Location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <param name="assignAssetId">The AssignAsset identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOM identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetTaxPercentageForAsset(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid assignAssetId, Guid UOMForCustomerAndVendorId);

        /// <summary>
        /// This is use for grid column job ticket state agency name dropdown filter.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel JobTicketStateAgencyNameFilter();

        /// <summary>
        /// This is use for grid column job ticket taxmaster county name dropdown filter.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel JobTicketTaxMasterCountyNameFilter();

        /// <summary>
        /// This is use for grid column job ticket tax master city name dropdown filter.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel JobTicketTaxMasterCityNameFilter();

    }
    public class JobTicketTaxMasterRepo : IJobTicketTaxMaster
    {
        private readonly ILogger<JobTicketTaxMasterRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public JobTicketTaxMasterRepo(ILogger<JobTicketTaxMasterRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllJobTicketTax(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                JobTicketTaxMasterViewModelData jobTicketTaxMasterViewModelData = new JobTicketTaxMasterViewModelData();
                IQueryable<JobTicketTaxMasterViewModel> jobTicketTaxMasterViewModel = (from jtm in db.JobTicketTaxMaster
                                                                                       join cot in db.CountyMaster on jtm.CountyId equals cot.CountyId
                                                                                       join cty in db.CityMaster on jtm.CityId equals cty.CityId
                                                                                       join sam in db.StateAgencyMaster on jtm.StateAgencyId equals sam.StateAgencyId
                                                                                       join sm in db.StateMaster on sam.StateId equals sm.StateId
                                                                                       where jtm.Status != (int)StatusEnum.Deleted
                                                                                       select new JobTicketTaxMasterViewModel()
                                                                                       {
                                                                                           Id = jtm.Id,
                                                                                           StateAgencyName = sm.StateName + '-' + sam.TaxDepartmentName,
                                                                                           CountyId = jtm.CountyId,
                                                                                           CountyName = cot.CountyName,
                                                                                           CityId = jtm.CityId,
                                                                                           CityName = cty.CityName,
                                                                                           TotalTaxPercentage = jtm.TotalTaxPercentage,
                                                                                           CreatedBy = jtm.CreatedBy,
                                                                                           CreatedDate = jtm.CreatedDate,
                                                                                           UpdatedBy = jtm.UpdatedBy,
                                                                                           UpdatedDate = jtm.UpdatedDate,
                                                                                           Status = jtm.Status
                                                                                       });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    jobTicketTaxMasterViewModel = jobTicketTaxMasterViewModel.Where(e => (e.CountyName != null && e.CountyName.ToLower().Contains(searchTextLower)) ||
                                                     (e.CityName != null && e.CityName.ToLower().Contains(searchTextLower)) ||
                                                     e.StateAgencyName.ToLower().Contains(searchTextLower) ||
                                                     e.TotalTaxPercentage.ToString().Contains(searchTextLower));
                }
                jobTicketTaxMasterViewModel = jobTicketTaxMasterViewModel.ApplyFiltering(searchRequest.request.Filters);
                jobTicketTaxMasterViewModelData.Total = jobTicketTaxMasterViewModel.Count();
                jobTicketTaxMasterViewModel = jobTicketTaxMasterViewModel.ApplySorting(searchRequest.request.Sorts);
                jobTicketTaxMasterViewModel = jobTicketTaxMasterViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                jobTicketTaxMasterViewModelData.Data = jobTicketTaxMasterViewModel.ToList();
                response.Data = jobTicketTaxMasterViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo GetAllJobTicketTax - {ex }");
                return null;
            }
        }

        public JobTicketTaxMasterViewModel Add()
        {
            try
            {
                JobTicketTaxMasterViewModel jobTicketTaxMasterViewModel = new JobTicketTaxMasterViewModel
                {
                    ListOfStateAgency = (from sam in db.StateAgencyMaster
                                         join sm in db.StateMaster on sam.StateId equals sm.StateId
                                         orderby sm.StateName + '-' + sam.TaxDepartmentName
                                         where sam.Status == (int)StatusEnum.Active
                                         select new SelectListItem
                                         {
                                             Text = sm.StateName + '-' + sam.TaxDepartmentName,
                                             Value = sam.StateAgencyId.ToString(),
                                         }).ToList()
                };
                return jobTicketTaxMasterViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetJobTicketTax(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                JobTicketTaxMasterViewModel jobTicketTaxMasterViewModel = (from jt in db.JobTicketTaxMaster
                                                                           where jt.Status != (int)StatusEnum.Deleted
                                                                                  && jt.Id == id
                                                                           select new JobTicketTaxMasterViewModel()
                                                                           {
                                                                               Id = jt.Id,
                                                                               StateAgencyId = jt.StateAgencyId,
                                                                               CountyId = jt.CountyId,
                                                                               CityId = jt.CityId,
                                                                               TotalTaxPercentage = jt.TotalTaxPercentage
                                                                           }).FirstOrDefault();
                if (jobTicketTaxMasterViewModel != null)
                {
                    jobTicketTaxMasterViewModel.ListOfStateAgency = (from sam in db.StateAgencyMaster
                                                                     join sm in db.StateMaster on sam.StateId equals sm.StateId
                                                                     orderby sm.StateName + '-' + sam.TaxDepartmentName
                                                                     where sam.Status == (int)StatusEnum.Active
                                                                     select new SelectListItem
                                                                     {
                                                                         Text = sm.StateName + '-' + sam.TaxDepartmentName,
                                                                         Value = sam.StateAgencyId.ToString(),
                                                                     }).ToList();
                    StateAgencyMaster stateAgencyMaster = db.StateAgencyMaster.FirstOrDefault(p => p.StateAgencyId == jobTicketTaxMasterViewModel.StateAgencyId);
                    jobTicketTaxMasterViewModel.ListOfCounty = (from lm in db.CountyMaster
                                                                orderby lm.CountyName
                                                                where lm.StateId == stateAgencyMaster.StateId
                                                                select new SelectListItem
                                                                {
                                                                    Text = lm.CountyName,
                                                                    Value = lm.CountyId.ToString(),
                                                                }).ToList();
                    jobTicketTaxMasterViewModel.ListOfCity = (from ctm in db.CityMaster
                                                              orderby ctm.CityName
                                                              where ctm.CountyId == jobTicketTaxMasterViewModel.CountyId
                                                              select new SelectListItem
                                                              {
                                                                  Text = ctm.CityName,
                                                                  Value = ctm.CityId.ToString(),
                                                              }).ToList();
                    response.Data = jobTicketTaxMasterViewModel;
                    response.Message = "Get Job Ticket Tax Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo GetJobTicketTax - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Get Job Ticket Tax failed.";
            }
            return response;
        }

        public ApiResponseModel SaveJobTicketTax(JobTicketTaxMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.Id != Guid.Empty)
                    Isdup = db.JobTicketTaxMaster.Any(p => p.StateAgencyId == request.StateAgencyId && p.CountyId == request.CountyId && p.CityId == request.CityId && p.Id != request.Id && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.JobTicketTaxMaster.Any(p => p.StateAgencyId == request.StateAgencyId && p.CountyId == request.CountyId && p.CityId == request.CityId && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Job Ticket Tax {CommonString.AlreadyExist}";
                    return response;
                }

                JobTicketTaxMaster jobTicketTaxMaster;
                if (request.Id != Guid.Empty)//Update
                {
                    jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.Id == request.Id);
                    jobTicketTaxMaster.UpdatedBy = request.UpdatedBy;
                    jobTicketTaxMaster.UpdatedDate = request.UpdatedDate;
                    db.Entry(jobTicketTaxMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    jobTicketTaxMaster = new JobTicketTaxMaster
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.JobTicketTaxMaster.Add(jobTicketTaxMaster);
                }
                jobTicketTaxMaster.StateAgencyId = request.StateAgencyId;
                jobTicketTaxMaster.CountyId = request.CountyId;
                jobTicketTaxMaster.CityId = request.CityId;
                jobTicketTaxMaster.TotalTaxPercentage = request.TotalTaxPercentage;
                db.SaveChanges();
                response.Message = $"Job Ticket Tax {CommonString.SaveMsg}";
                response.Data = jobTicketTaxMaster.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo SaveJobTicketTax - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Job Ticket Tax {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteJobTicketTax(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.Id == id);
                if (jobTicketTaxMaster != null)
                {
                    jobTicketTaxMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(jobTicketTaxMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"job Ticket Tax {CommonString.DeleteMsg}";
                    response.Data = jobTicketTaxMaster.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo Delete jobTicketTax - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"job Ticket Tax {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel FillCounty(Guid stateAgencyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                StateAgencyMaster stateAgencyMaster = db.StateAgencyMaster.FirstOrDefault(p => p.StateAgencyId == stateAgencyId);
                List<SelectListItem> listOfCounty = new List<SelectListItem>();
                listOfCounty = (from cm in db.CountyMaster
                                orderby cm.CountyName
                                where cm.StateId == stateAgencyMaster.StateId
                                select new SelectListItem
                                {
                                    Text = cm.CountyName,
                                    Value = cm.CountyId.ToString(),
                                }).ToList();
                if (listOfCounty == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfCounty;
                    response.Message = "FillCounty Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo FillCounty - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillCounty failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel FillCountyByStateId(long stateId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfCounty = new List<SelectListItem>();
                listOfCounty = (from cm in db.CountyMaster
                                orderby cm.CountyName
                                where cm.StateId == stateId
                                select new SelectListItem
                                {
                                    Text = cm.CountyName,
                                    Value = cm.CountyId.ToString(),
                                }).ToList();
                if (listOfCounty == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfCounty;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo FillCountyByStateId - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillCountyByStateId failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel FillCity(long countyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> ListOfCity = new List<SelectListItem>();
                ListOfCity = (from lm in db.CityMaster
                              orderby lm.CityName
                              where lm.CountyId == countyId
                              select new SelectListItem
                              {
                                  Text = lm.CityName,
                                  Value = lm.CityId.ToString(),
                              }).ToList();
                if (ListOfCity == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfCity;
                    response.Message = "FillCity Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo FillCity - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillCity failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel GetTaxPercentage(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid employeeId, Guid UOMForCustomerAndVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SalesTaxInfoViewModel commonSalesTaxInfoViewModel = new SalesTaxInfoViewModel
                {
                    IsTaxApply = false,
                    TaxPercentage = 0
                };
                SalesTaxInfoViewModel taxApplyButValueNotFound = new SalesTaxInfoViewModel
                {
                    IsTaxApply = true,
                    TaxPercentage = 0
                };
                //User user = db.Users.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.ID == employeeId);
                CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                if (customerPriceSheet == null)
                {
                    response.Data = commonSalesTaxInfoViewModel;
                    return response;
                }
                string taxable = (from cpd in db.CustomerPriceSheetDetail
                                  join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                                  join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                  where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved

                                  where
                                    //cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                    cpd.IsDeleted == false
                                  && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                  && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId

                                  select cpd.Taxable
                               ).FirstOrDefault();
                if (string.IsNullOrEmpty(taxable) || taxable == "No")
                {
                    response.Data = commonSalesTaxInfoViewModel;
                    return response;
                }
                string jobClassType = db.JobClassType.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.JobClassTypeId == jobClassTypeId)?.TaxApplicable;
                if (!string.IsNullOrEmpty(jobClassType) || jobClassType == "Yes")
                {
                    Customer customer = db.Customer.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                    if (customer != null)
                    {
                        if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
                        {
                            if (customer.CityId == null)
                            {
                                response.Data = taxApplyButValueNotFound;
                                return response;
                            }
                            else
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == customer.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                                    {
                                        IsTaxApply = true,
                                        TaxPercentage = jobTicketTaxMaster.TotalTaxPercentage
                                    };
                                    response.Data = salesTaxInfoViewModel;
                                    return response;
                                }
                                else
                                {
                                    response.Data = taxApplyButValueNotFound;
                                    return response;
                                }
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
                        {
                            LeaseLocation leaseLocation = db.LeaseLocation.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.LeaseLocationId == leaseLocationId);
                            if (leaseLocation != null && leaseLocation.CityId != null)
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == leaseLocation.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                                    {
                                        IsTaxApply = true,
                                        TaxPercentage = jobTicketTaxMaster.TotalTaxPercentage
                                    };
                                    response.Data = salesTaxInfoViewModel;
                                    return response;
                                }
                                else
                                {
                                    response.Data = taxApplyButValueNotFound;
                                    return response;
                                }
                            }
                            else
                            {
                                response.Data = taxApplyButValueNotFound;
                                return response;
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
                        {
                            BranchLocation branchLocation = db.BranchLocation.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.BranchId == branchLocationId);
                            if (branchLocation != null && branchLocation.CityId != null)
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == branchLocation.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                                    {
                                        IsTaxApply = true,
                                        TaxPercentage = jobTicketTaxMaster.TotalTaxPercentage
                                    };
                                    response.Data = salesTaxInfoViewModel;
                                    return response;
                                }
                                else
                                {
                                    response.Data = taxApplyButValueNotFound;
                                    return response;
                                }
                            }
                            else
                            {
                                response.Data = taxApplyButValueNotFound;
                                return response;
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                        {
                            CustomTaxRatesMaster customTaxRatesMaster = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.Id == customer.CustomTaxRatesId);
                            if (customTaxRatesMaster != null)
                            {
                                SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                                {
                                    IsTaxApply = true,
                                    TaxPercentage = customTaxRatesMaster.TaxPercentage
                                };
                                response.Data = salesTaxInfoViewModel;
                                return response;
                            }
                            else
                            {
                                response.Data = taxApplyButValueNotFound;
                                return response;
                            }
                        }
                    }
                    else
                    {
                        response.Data = taxApplyButValueNotFound;
                        return response;
                    }
                }
                else
                {
                    response.Data = commonSalesTaxInfoViewModel;
                    return response;
                }
            }
            catch (Exception)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                {
                    IsTaxApply = false,
                    TaxPercentage = 0
                };
                response.Data = salesTaxInfoViewModel;
                return response;
            }
            return response;
        }

        public ApiResponseModel GetTaxPercentageForAsset(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid assignAssetId, Guid UOMForCustomerAndVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(p => p.IsDeleted == false && p.Id == assignAssetId);
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.ItemCodeId == assignAsset.ItemCodeId);
                CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                if (assignAsset != null || itemCode == null || customerPriceSheet == null)
                {
                    SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                    {
                        IsTaxApply = false,
                        TaxPercentage = 0
                    };
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Data = salesTaxInfoViewModel;
                    return response;
                }
                string isTaxable = (from cpd in db.CustomerPriceSheetDetail
                                    join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                    where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    where 
                                    //cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                    cpd.IsDeleted == false
                                    && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                    && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId
                                    select cpd.Taxable
                                   ).FirstOrDefault();
                if (!string.IsNullOrEmpty(isTaxable) || isTaxable == "No")
                {
                    SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                    {
                        IsTaxApply = false,
                        TaxPercentage = 0
                    };
                    response.Data = salesTaxInfoViewModel;
                    return response;
                }

                SalesTaxInfoViewModel commonSalesTaxInfoViewModel = new SalesTaxInfoViewModel
                {
                    IsTaxApply = false,
                    TaxPercentage = 0
                };
                SalesTaxInfoViewModel taxApplyButValueNotFound = new SalesTaxInfoViewModel
                {
                    IsTaxApply = true,
                    TaxPercentage = 0
                };
                string jobClassType = db.JobClassType.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.JobClassTypeId == jobClassTypeId)?.TaxApplicable;
                if (!string.IsNullOrEmpty(jobClassType) || jobClassType == "Yes")
                {
                    Customer customer = db.Customer.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                    if (customer != null)
                    {
                        if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
                        {
                            if (customer.CityId == null)
                            {
                                response.Data = taxApplyButValueNotFound;
                                return response;
                            }
                            else
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == customer.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                                    {
                                        IsTaxApply = true,
                                        TaxPercentage = jobTicketTaxMaster.TotalTaxPercentage
                                    };
                                    response.Data = salesTaxInfoViewModel;
                                    return response;
                                }
                                else
                                {
                                    response.Data = taxApplyButValueNotFound;
                                    return response;
                                }
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
                        {
                            LeaseLocation leaseLocation = db.LeaseLocation.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.LeaseLocationId == leaseLocationId);
                            if (leaseLocation != null && leaseLocation.CityId != null)
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == leaseLocation.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                                    {
                                        IsTaxApply = true,
                                        TaxPercentage = jobTicketTaxMaster.TotalTaxPercentage
                                    };
                                    response.Data = salesTaxInfoViewModel;
                                    return response;
                                }
                                else
                                {
                                    response.Data = taxApplyButValueNotFound;
                                    return response;
                                }
                            }
                            else
                            {
                                response.Data = taxApplyButValueNotFound;
                                return response;
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
                        {
                            BranchLocation branchLocation = db.BranchLocation.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.BranchId == branchLocationId);
                            if (branchLocation != null && branchLocation.CityId != null)
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == branchLocation.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                                    {
                                        IsTaxApply = true,
                                        TaxPercentage = jobTicketTaxMaster.TotalTaxPercentage
                                    };
                                    response.Data = salesTaxInfoViewModel;
                                    return response;
                                }
                                else
                                {
                                    response.Data = taxApplyButValueNotFound;
                                    return response;
                                }
                            }
                            else
                            {
                                response.Data = taxApplyButValueNotFound;
                                return response;
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                        {
                            CustomTaxRatesMaster customTaxRatesMaster = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.Id == customer.CustomTaxRatesId);
                            if (customTaxRatesMaster != null)
                            {
                                SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                                {
                                    IsTaxApply = true,
                                    TaxPercentage = customTaxRatesMaster.TaxPercentage
                                };
                                response.Data = salesTaxInfoViewModel;
                                return response;
                            }
                            else
                            {
                                response.Data = taxApplyButValueNotFound;
                                return response;
                            }
                        }
                    }
                    else
                    {
                        response.Data = taxApplyButValueNotFound;
                        return response;
                    }
                }
                else
                {
                    response.Data = commonSalesTaxInfoViewModel;
                    return response;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo GetTaxPercentageForAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                SalesTaxInfoViewModel salesTaxInfoViewModel = new SalesTaxInfoViewModel
                {
                    IsTaxApply = false,
                    TaxPercentage = 0
                };
                response.Data = salesTaxInfoViewModel;
                return response;
            }
            return response;
        }

        public ApiResponseModel JobTicketStateAgencyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from jtm in db.JobTicketTaxMaster
                                    join sam in db.StateAgencyMaster on jtm.StateAgencyId equals sam.StateAgencyId
                                    join sm in db.StateMaster on sam.StateId equals sm.StateId
                                    where jtm.Status != (int)StatusEnum.Deleted
                                    orderby sm.StateName
                                    select new SelectListItem()
                                    {
                                        Text = sm.StateName + '-' + sam.TaxDepartmentName,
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
                    response.Message = " JobTicketStateAgencyNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo JobTicketStateAgencyNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"JobTicketStateAgencyNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel JobTicketTaxMasterCountyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from jtm in db.JobTicketTaxMaster
                                    join cot in db.CountyMaster on jtm.CountyId equals cot.CountyId
                                    where jtm.Status != (int)StatusEnum.Deleted
                                    orderby cot.CountyName
                                    select new SelectListItem()
                                    {
                                        Text = cot.CountyName,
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
                    response.Message = " JobTicketTaxMasterCountyNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo JobTicketTaxMasterCountyNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"JobTicketTaxMasterCountyNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel JobTicketTaxMasterCityNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from jtm in db.JobTicketTaxMaster
                                    join cty in db.CityMaster on jtm.CityId equals cty.CityId
                                    where jtm.Status != (int)StatusEnum.Deleted
                                    orderby cty.CityName
                                    select new SelectListItem()
                                    {
                                        Text = cty.CityName,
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
                    response.Message = " JobTicketTaxMasterCityNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo JobTicketTaxMasterCityNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"JobTicketTaxMasterCityNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
