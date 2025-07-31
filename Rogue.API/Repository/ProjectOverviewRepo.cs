using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.Common.Models;
using System.Linq;
using System;
using Rogue.Common.Enums;
using Snickler.EFCore;
using System.Collections.Generic;
using Rogue.API.CustomBinding;

namespace Rogue.API.Repository
{
    public interface IProjectOverviewRepo
    {
        /// <summary>
        /// Get all approved project for Gross Profit By Project Tab from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetGrossProfitByProject(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all approved project for Cost By Project Tab from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCostByProject(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all approved project for Status By Project Tab from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetStatusByProject(SearchRequestModel searchRequest);

    }

    public class ProjectOverviewRepo : IProjectOverviewRepo
    {
        private readonly ILogger<ProjectOverviewRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public ProjectOverviewRepo(ILogger<ProjectOverviewRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetGrossProfitByProject(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                GrossProfitByProjectViewModelData grossProfitByProjectViewModelData = new GrossProfitByProjectViewModelData();
                List<GrossProfitByProjectViewModel> model = new List<GrossProfitByProjectViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_GrossProfitByProject")
                    .WithSqlParam("@ApprovedStatus", (int)ApprovedStatusEnum.Approved)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<GrossProfitByProjectViewModel>().ToList();
                   });
                IQueryable<GrossProfitByProjectViewModel> grossProfitByProjectViewModel = model.AsQueryable();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    grossProfitByProjectViewModel = grossProfitByProjectViewModel.Where(e => e.ProjectName.ToLower().Contains(searchTextLower) ||
                                                        e.CurrentProjectTotal.ToString().Contains(searchTextLower) ||
                                                        e.CurrentTotalProjectCost.ToString().Contains(searchTextLower) ||
                                                        e.CurrentGrossProfit.ToString().Contains(searchTextLower) ||
                                                        e.CurrentGrossProfitPercentage.ToString().Contains(searchTextLower)
                                                        );
                }
                grossProfitByProjectViewModel = grossProfitByProjectViewModel.ApplyFiltering(searchRequest.request.Filters);
                grossProfitByProjectViewModelData.Total = grossProfitByProjectViewModel.Count();
                grossProfitByProjectViewModel = grossProfitByProjectViewModel.ApplySorting(searchRequest.request.Sorts);
                grossProfitByProjectViewModel = grossProfitByProjectViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                grossProfitByProjectViewModelData.Data = grossProfitByProjectViewModel.ToList();
                response.Data = grossProfitByProjectViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectOverviewRepo GetGrossProfitByProject - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetCostByProject(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                CostByProjectViewModelData costByProjectViewModelData = new CostByProjectViewModelData();
                List<CostByProjectViewModel> model = new List<CostByProjectViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_CostByProject")
                    .WithSqlParam("@POStatus", (int)POStatusEnum.Open)
                    .WithSqlParam("@ApprovedStatus", (int)ApprovedStatusEnum.Approved)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<CostByProjectViewModel>().ToList();
                   });

                // -- SP Pending Calculation is Here --//
                model.ForEach(p =>
                {
                    p.CurrentProjectCost = p.Payrollcost + p.BillInvoiceCost;
                    p.RemainingCost = p.RemainingCost - p.BillInvoiceCost - p.OpenPOCost;
                    p.RemainingCostPercentage = ((p.RemainingCostPercentage - p.BillInvoiceCost - p.OpenPOCost) / (p.CurrentTotalProjectCost == 0 ? 1 : p.CurrentTotalProjectCost)) * 100;
                });

                IQueryable<CostByProjectViewModel> costByProjectViewModel = model.AsQueryable();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    costByProjectViewModel = costByProjectViewModel.Where(e => e.ProjectName.ToLower().Contains(searchTextLower) ||
                                                        e.CurrentTotalProjectCost.ToString().Contains(searchTextLower) ||
                                                        e.CurrentProjectCost.ToString().Contains(searchTextLower) ||
                                                        e.OpenPOCost.ToString().Contains(searchTextLower) ||
                                                        e.RemainingCost.ToString().Contains(searchTextLower) || 
                                                        e.RemainingCostPercentage.ToString().Contains(searchTextLower) 
                                                        );
                }
                costByProjectViewModel = costByProjectViewModel.ApplyFiltering(searchRequest.request.Filters);
                costByProjectViewModelData.Total = costByProjectViewModel.Count();
                costByProjectViewModel = costByProjectViewModel.ApplySorting(searchRequest.request.Sorts);
                costByProjectViewModel = costByProjectViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                costByProjectViewModelData.Data = costByProjectViewModel.ToList();
                response.Data = costByProjectViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectOverviewRepo GetCostByProject - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetStatusByProject(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                StatusByProjectViewModelData statusByProjectViewModelData = new StatusByProjectViewModelData();
                IQueryable<StatusByProjectViewModel> statusByProjectViewModels = (from p in db.Project
                                                                                  where p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                  let changeOrderCounts = (from co in db.ChangeOrderRequest
                                                                                                           where co.ProjectId == p.ProjectId &&
                                                                                                           co.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                           select co.ChangeOrderId).Count()
                                                                                  let changeOrderAmounts = (from co in db.ChangeOrderRequest
                                                                                                            where co.ProjectId == p.ProjectId &&
                                                                                                            co.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                            select co.TotalPriceToCustomer.HasValue ? co.TotalPriceToCustomer.Value : 0).Sum()
                                                                                  orderby p.CreatedDate descending
                                                                                  select new StatusByProjectViewModel()
                                                                                  {
                                                                                      ProjectId = p.ProjectId,
                                                                                      ProjectName = p.ProjectName,
                                                                                      OriginalProjectTotal = p.TotalPriceToCustomer,
                                                                                      NoOfChangeOrders = changeOrderCounts,
                                                                                      ApprovedChangeOrderTotal = changeOrderAmounts,
                                                                                      RevisedProjectTotal = p.TotalPriceToCustomer + changeOrderAmounts
                                                                                  });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    statusByProjectViewModels = statusByProjectViewModels.Where(e => e.ProjectName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                                            e.OriginalProjectTotal.ToString().Contains(searchRequest.searchText) ||
                                                            e.ApprovedChangeOrderTotal.ToString().Contains(searchRequest.searchText) ||
                                                            e.RevisedProjectTotal.ToString().Contains(searchRequest.searchText) ||
                                                            e.NoOfChangeOrders.ToString().Contains(searchRequest.searchText)
                                                            );
                }
                statusByProjectViewModels = statusByProjectViewModels.ApplyFiltering(searchRequest.request.Filters);
                statusByProjectViewModelData.Total = statusByProjectViewModels.Count();
                statusByProjectViewModels = statusByProjectViewModels.ApplySorting(searchRequest.request.Sorts);
                statusByProjectViewModels = statusByProjectViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                statusByProjectViewModelData.Data = statusByProjectViewModels.ToList();
                response.Data = statusByProjectViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectOverviewRepo GetStatusByProject - {ex}");
                return null;
            }
        }


    }
}
