using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Microsoft.AspNetCore.Hosting;
using Rogue.API.Helpers;
using Rogue.API.CustomBinding;

namespace Rogue.API.Repository
{
    public interface IItemRepo
    {
        ApiResponseModel GetAllItem(SearchRequestModel searchRequest);
    }
    public class ItemRepo : IItemRepo
    {
        private readonly ILogger<ItemRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly ICommonRepo _CommonRepo;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public ItemRepo(ILogger<ItemRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper, ICommonRepo commonRepo, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _CommonRepo = commonRepo;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }
        public ApiResponseModel GetAllItem(SearchRequestModel searchRequest)
        {
            try
            {
                ItemListViewModelData itemListViewModelData = new ItemListViewModelData();
                ApiResponseModel response = new ApiResponseModel();
                IQueryable<ItemListViewModel> query = from ic in db.Item
                                                      join glInc in db.EquipmentGLCode on ic.GLCodeIdIncome equals glInc.EquipmentGLCodeId into glIncGroup
                                                      from glInc in glIncGroup.DefaultIfEmpty()
                                                      join glExp in db.EquipmentGLCode on ic.GLCodeExpenseNonBillable equals glExp.EquipmentGLCodeId into glExpGroup
                                                      from glExp in glExpGroup.DefaultIfEmpty()
                                                      where ic.Status != 3
                                                      orderby ic.CreatedDate descending
                                                      select new ItemListViewModel
                                                      {
                                                          Id = ic.Id,
                                                          ItemName = ic.ItemName,
                                                          GLCodeIdIncome = glInc != null ? (glInc.GLCode + " - " + glInc.GLName) : null,
                                                          GLCodeExpenseNonBillable = glExp != null ? (glExp.GLCode + " - " + glExp.GLName) : null,
                                                          SerialNumber = ic.SerialNumber,
                                                          StockedItems = ic.StockedItems == 1 ? "Yes" : "No",
                                                          Status = ic.Status,
                                                          AttachToCustomerRate = ic.AttachToCustomerRate ? "Yes" : "No",
                                                          IsTaxable = ic.IsTaxable ? "Yes" : "No",
                                                          ApprovedStatus = ic.ApprovedStatus
                                                      };

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    query = query.Where(e => e.ItemName.ToLower().Contains(searchTextLower) || (!string.IsNullOrEmpty(e.GLCodeIdIncome) && e.GLCodeIdIncome.ToLower().Contains(searchTextLower))
                    || (!string.IsNullOrEmpty(e.GLCodeExpenseNonBillable) && e.GLCodeExpenseNonBillable.ToLower().Contains(searchTextLower)) || (!string.IsNullOrEmpty(e.SerialNumber) && e.SerialNumber.ToLower().Contains(searchTextLower))
                    );
                }
                query = query.ApplyFiltering(searchRequest.request.Filters);
                itemListViewModelData.Total = query.Count();
                query = query.ApplySorting(searchRequest.request.Sorts);
                query = query.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                itemListViewModelData.Data = query.ToList();
                response.Data = itemListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Item GetAllItemCode - {ex}");
                return null;
            }
        }
    }
}
