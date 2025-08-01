using System;
using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Linq;

namespace Rogue.API.Repository
{
    public class MasterCommonRepo : IMasterCommonRepo
    {
        private readonly MasterDbContext _db;
        private readonly ILogger<MasterCommonRepo> _logger;

        public MasterCommonRepo(MasterDbContext db, ILogger<MasterCommonRepo> logger)
        {
            _db = db;
            _logger = logger;
        }

        public ApiResponseModel GetGridViewColumnDynamic(string gridName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //var gridViewColumnDynamicViewModel = (from p in _db.MasterGridViewColumnDynamic
                //                                      where p.GridName.ToLower() == gridName.ToLower()
                //                                      orderby p.SortOrder
                //                                      select new MasterGridViewColumnDynamicViewModel()
                //                                      {
                //                                          Id = p.Id,
                //                                          GridName = p.GridName,
                //                                          ColumnName = p.ColumnName,
                //                                          IsVisible = p.IsVisible,
                //                                          UserId = p.UserId,
                //                                          DisplayName = p.DisplayName,
                //                                          ColumnWidth = p.ColumnWidth,
                //                                          SortOrder = p.SortOrder,
                //                                          IsSortApplicable = p.IsSortApplicable,
                //                                          SortDirection = p.SortDirection
                //                                      }).ToList();

                var gridViewColumnDynamicViewModel = _db.MasterGridViewColumnDynamic
                        .Where(m => m.GridName.ToLower() == gridName.ToLower())
                        .Select(p => new MasterGridViewColumnDynamicViewModel()
                        {
                            Id = p.Id,
                            GridName = p.GridName,
                            ColumnName = p.ColumnName,
                            IsVisible = p.IsVisible,
                            UserId = p.UserId,
                            DisplayName = p.DisplayName,
                            ColumnWidth = p.ColumnWidth,
                            SortOrder = p.SortOrder,
                            IsSortApplicable = p.IsSortApplicable,
                            SortDirection = p.SortDirection
                        }).ToList();

                if (gridViewColumnDynamicViewModel.Count > 0)
                {
                    response.Data = gridViewColumnDynamicViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GridViewColumnDynamic - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
    }
}
