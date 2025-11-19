using ClosedXML.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ProjectOverviewController : Controller
    {
        private readonly ILogger<ProjectInvoiceController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ProjectOverviewController(ILogger<ProjectInvoiceController> logger, IApiHelper apiHelper, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _apiHelper = apiHelper;
            _claimsHelper=claimsHelper;
        }

        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            string gridNames = "GrossProfitByProject,CostByProject,StatusByProject";
            var response = await _apiHelper.GetAsync("Common/GetMultiGridViewColumnDynamic?gridNames=" + gridNames, tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                ViewBag.CloumnGrossProfitByProjectList = gcdv.Where(p => p.GridName == "GrossProfitByProject").ToList();
                ViewBag.CloumnCostByProjectList = gcdv.Where(p => p.GridName == "CostByProject").ToList();
                ViewBag.CloumnStatusByProjectList = gcdv.Where(p => p.GridName == "StatusByProject").ToList();
            }
            else
            {
                ViewBag.CloumnGrossProfitByProjectList = null;
                ViewBag.CloumnCostByProjectList = null;
                ViewBag.CloumnStatusByProjectList = null;
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetGrossProfitByProject([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ProjectOverview/GetGrossProfitByProject", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    GrossProfitByProjectViewModelData objDataResponse = JsonConvert.DeserializeObject<GrossProfitByProjectViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
                    return Json(result);
                }
                else
                {
                    return Json(false);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectOverview - GetGrossProfitByProject  {ex.Message}");
                return Json(response);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetCostByProject([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ProjectOverview/GetCostByProject", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CostByProjectViewModelData objDataResponse = JsonConvert.DeserializeObject<CostByProjectViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
                    return Json(result);
                }
                else
                {
                    return Json(false);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectOverview - GetCostByProject  {ex.Message}");
                return Json(response);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetStatusByProject([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ProjectOverview/GetStatusByProject", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    StatusByProjectViewModelData objDataResponse = JsonConvert.DeserializeObject<StatusByProjectViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
                    return Json(result);
                }
                else
                {
                    return Json(false);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectOverview - GetStatusByProject  {ex.Message}");
                return Json(response);
            }
        }

        public byte[] FileContents { get; set; }

        public async Task<ActionResult> ExportGrossProjAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();

            request.PageSize = int.MaxValue;
            request.Page = 1;

            Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
            {
                searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
            };

            string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            response = await _apiHelper.PostAsync("ProjectOverview/GetGrossProfitByProject", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                GrossProfitByProjectViewModelData objDataResponse = JsonConvert.DeserializeObject<GrossProfitByProjectViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Project Name", typeof(string));
                dataTable.Columns.Add("Current Project Total ($)", typeof(string));
                dataTable.Columns.Add("Total Project Cost ($)", typeof(string));
                dataTable.Columns.Add("Current Gross Profit ($)", typeof(string));
                dataTable.Columns.Add("Current Gross Profit %", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[5];
                    values[0] = item.ProjectName;
                    values[1] = item.CurrentProjectTotal;
                    values[2] = item.CurrentTotalProjectCost;
                    values[3] = item.CurrentGrossProfit;
                    values[4] = item.CurrentGrossProfitPercentage;
                    
                    dataTable.Rows.Add(values);
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add(dataTable, "Data");

                    // Automatically adjust column width based on content
                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        FileContents = stream.ToArray();
                    }
                }
                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "GrossProfitByProject.xlsx");
            }
            else
            {
                return null;
            }
        }

        public async Task<ActionResult> ExportCostProjAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();

            request.PageSize = int.MaxValue;
            request.Page = 1;

            Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
            {
                searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
            };

            string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            response = await _apiHelper.PostAsync("ProjectOverview/GetCostByProject", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                CostByProjectViewModelData objDataResponse = JsonConvert.DeserializeObject<CostByProjectViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Project Name", typeof(string));
                dataTable.Columns.Add("Total Project Cost ($)", typeof(string));
                dataTable.Columns.Add("Current Project Cost ($)", typeof(string));
                dataTable.Columns.Add("Open PO Cost ($)", typeof(string));
                dataTable.Columns.Add("Remaining Cost ($)", typeof(string));
                dataTable.Columns.Add("Remaining Cost %", typeof(string));
              
                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[6];
                    values[0] = item.ProjectName;
                    values[1] = item.CurrentTotalProjectCost;
                    values[2] = item.CurrentProjectCost;
                    values[3] = item.OpenPOCost;
                    values[4] = item.RemainingCost;
                    values[5] = item.RemainingCostPercentage;
                  
                    dataTable.Rows.Add(values);
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add(dataTable, "Data");

                    // Automatically adjust column width based on content
                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        FileContents = stream.ToArray();
                    }
                }
                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CostByProject.xlsx");
            }
            else
            {
                return null;
            }
        }

        public async Task<ActionResult> ExportStatusProjAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();

            request.PageSize = int.MaxValue;
            request.Page = 1;

            Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
            {
                searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
            };

            string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            response = await _apiHelper.PostAsync("ProjectOverview/GetStatusByProject", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                StatusByProjectViewModelData objDataResponse = JsonConvert.DeserializeObject<StatusByProjectViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Project Name", typeof(string));
                dataTable.Columns.Add("Original Project Total", typeof(string));
                dataTable.Columns.Add("Approved Chage Order Total ($)", typeof(string));
                dataTable.Columns.Add("No. Of Changes Orders", typeof(string));
                dataTable.Columns.Add("Revised Project Total ($)", typeof(string));
              
                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[5];
                    values[0] = item.ProjectName;
                    values[1] = item.OriginalProjectTotal;
                    values[2] = item.ApprovedChangeOrderTotal;
                    values[3] = item.NoOfChangeOrders;
                    values[4] = item.RevisedProjectTotal;
                    
                    dataTable.Rows.Add(values);
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add(dataTable, "Data");

                    // Automatically adjust column width based on content
                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        FileContents = stream.ToArray();
                    }
                }
                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "StatusByProject.xlsx");
            }
            else
            {
                return null;
            }
        }

    }
}
