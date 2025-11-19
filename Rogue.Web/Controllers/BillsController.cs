using ImageMagick;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Tesseract;
using Path = System.IO.Path;
using ColorType = ImageMagick.ColorType;
using PdfSharp.Pdf.IO;
using PdfSharp.Drawing;
using PdfDocument = UglyToad.PdfPig.PdfDocument;
using UglyToad.PdfPig.Content;
using DocumentFormat.OpenXml.ExtendedProperties;
using Rogue.Common.Enums;
using SixLabors.ImageSharp;
using Org.BouncyCastle.Asn1.Ocsp;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Mail;
using SkiaSharp;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class BillsController : Controller
    {
        private readonly ILogger<BillsController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IHostEnvironment _hostingEnvironment;
        private readonly IActionContextAccessor _actionContext;
        public BillsController(ILogger<BillsController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IHostEnvironment hostingEnvironment, IActionContextAccessor actionContext)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _hostingEnvironment = hostingEnvironment;
            _actionContext = actionContext;
        }

        /// <summary>
        /// Renders the Index view with dynamic grid column configurations.
        /// </summary>
        /// <param name="isListlocation">
        /// A string indicating whether the location list is being displayed.
        /// </param>
        /// <returns>
        /// The Index view populated with dynamic grid column configurations.
        /// </returns>
        /// <remarks>
        /// This method fetches dynamic grid column configurations for multiple grids and stores them in the ViewBag for use in the Index view.
        /// The grid names include "POBatchList", "InvoiceOnHoldList", "InvoiceReadyToBatchList", "ProcessListGrid", and "BillsClosedListGrid".
        /// The method also stores the <paramref name="isListlocation"/> value in TempData for later use.
        /// If the API call is successful, the column configurations are assigned to the respective ViewBag properties.
        /// If the API call fails, the ViewBag properties are set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation, string isAddNewBill = "NO")
        {
            TempData["IsListLocation"] = isListlocation;
            TempData["IsAddNewBill"] = isAddNewBill;

            string poGridNames = "POBatchList,InvoiceOnHoldList,InvoiceReadyToBatchList,ProcessListGrid,BillsClosedListGrid";
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var resList = await _apiHelper.GetAsync("Common/GetMultiGridViewColumnDynamic?gridNames=" + poGridNames, tokenValue);
            if (resList.Code == (int)HttpStatusCode.OK && resList.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(resList.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnPOBatchList = gcdv.Where(p => p.GridName == "POBatchList").ToList();
                ViewBag.CloumnInvoiceOnHold = gcdv.Where(p => p.GridName == "InvoiceOnHoldList").ToList();
                ViewBag.CloumnInvoiceReadyToBatch = gcdv.Where(p => p.GridName == "InvoiceReadyToBatchList").ToList();
                ViewBag.CloumnWaitingforApproval = gcdv.Where(p => p.GridName == "WaitingforApprovalList").ToList();
                ViewBag.columnameProcessBills = gcdv.Where(p => p.GridName == "ProcessListGrid").ToList();
                ViewBag.columnameBillsClosed = gcdv.Where(p => p.GridName == "BillsClosedListGrid").ToList();
            }
            else
            {
                ViewBag.CloumnPOBatchList = null;
                ViewBag.CloumnInvoiceOnHold = null;
                ViewBag.CloumnInvoiceReadyToBatch = null;
                ViewBag.CloumnWaitingforApproval = null;
                ViewBag.columnameProcessBills = null;
                ViewBag.columnameBillsClosed = null;
            }
            //var response = await _apiHelper.GetAsync("Bills/GetAllProcessBillList", tokenValue);
            //if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            //{
            //    List<ProcessBillViewModel> processBillViewModels = JsonConvert.DeserializeObject<List<ProcessBillViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
            //    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
            //    foreach (var item in processBillViewModels)
            //    {
            //        item.PdfPath = Path.Combine(folderPath, string.Format("{0}.{1}", item.ImageName, "pdf"));
            //    }
            //    return View(processBillViewModels);
            //}
            return View();
        }

        public async Task<IActionResult> GetProcessBillList(int pageNumber = 1)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                MultipleAssignAssetsViewModel multiAssignAssets = new MultipleAssignAssetsViewModel();
                response = await _apiHelper.GetAsync("Bills/GetAllProcessBillList?pageNumber=" + pageNumber, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProcessBillViewModelData processBillViewModels = JsonConvert.DeserializeObject<ProcessBillViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                    foreach (var item in processBillViewModels.Data)
                    {
                        item.PdfPath = Path.Combine(folderPath, string.Format("{0}.{1}", item.ImageName, "pdf"));
                    }
                    var isNext = (pageNumber * 5) < processBillViewModels.Total;
                    ViewBag.PageNumber = pageNumber;
                    ViewBag.IsNext = isNext;
                    return PartialView("_ProcessBillList", processBillViewModels.Data);
                }
                else
                {
                    return PartialView("_ProcessBillList", new List<ProcessBillViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - GetProcessBillList  {ex}");
                return PartialView("_ProcessBillList", new List<ProcessBillViewModel>());
            }
        }

        public IActionResult GetFile(string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", fileName + ".pdf");
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var mimeType = "application/pdf";
            return PhysicalFile(filePath, mimeType);
        }

        /// <summary>
        /// Retrieves a filtered and paginated list of bill processes.
        /// </summary>
        /// <param name="request">
        /// A <see cref="DataSourceRequest"/> object containing the request data for Kendo UI Grid.
        /// </param>
        /// <param name="SearchText">
        /// A string representing the search text to filter the bill processes.
        /// </param>
        /// <returns>
        /// A JSON response containing the filtered and paginated list of bill processes as <see cref="DataSourceResult"/>.
        /// If the operation fails, an internal server error code and message will be included in the response.
        /// </returns>
        /// <remarks>
        /// This method constructs a <see cref="Rogue.Common.Models.SearchRequestModel"/> object using the provided search text and request data.
        /// The method then serializes the search request to a JSON string and sends it as a POST request to the "Bills/GetBillProcessList" API endpoint.
        /// If the API response is successful and contains data, the method returns the result as a JSON response, formatted for Kendo UI Grid.
        /// If the operation fails, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetProcessList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Bills/GetBillProcessList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProcessBillViewModelData objDataResponse = JsonConvert.DeserializeObject<ProcessBillViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"Bills - GetProcessList  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered and paginated list of invoices that are on hold.
        /// </summary>
        /// <param name="request">
        /// A <see cref="DataSourceRequest"/> object containing the request data for Kendo UI Grid.
        /// </param>
        /// <param name="SearchText">
        /// A string representing the search text to filter the invoices on hold.
        /// </param>
        /// <returns>
        /// A JSON response containing the filtered and paginated list of invoices on hold as <see cref="DataSourceResult"/>.
        /// If the operation fails, an internal server error code and message will be included in the response.
        /// </returns>
        /// <remarks>
        /// This method constructs a <see cref="Rogue.Common.Models.SearchRequestModel"/> object using the provided search text and request data.
        /// The method then serializes the search request to a JSON string and sends it as a POST request to the "Bills/GetInvoicesOnHoldList" API endpoint.
        /// If the API response is successful and contains data, the method returns the result as a JSON response, formatted for Kendo UI Grid.
        /// If the operation fails, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetInvoicesOnHoldList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Bills/GetInvoicesOnHoldList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    InvoicesOnHoldListViewModelData objDataResponse = JsonConvert.DeserializeObject<InvoicesOnHoldListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"Bills - GetInvoicesOnHoldList  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered and paginated list of invoices that are ready to be batched.
        /// </summary>
        /// <param name="request">
        /// A <see cref="DataSourceRequest"/> object containing the request data for Kendo UI Grid.
        /// </param>
        /// <param name="SearchText">
        /// A string representing the search text to filter the invoices ready for batching.
        /// </param>
        /// <returns>
        /// A JSON response containing the filtered and paginated list of invoices ready to batch as <see cref="DataSourceResult"/>.
        /// If the operation fails, an internal server error code and message will be included in the response.
        /// </returns>
        /// <remarks>
        /// This method constructs a <see cref="Rogue.Common.Models.SearchRequestModel"/> object using the provided search text and request data.
        /// The method then serializes the search request to a JSON string and sends it as a POST request to the "Bills/GetInvoicesReadyToBatchList" API endpoint.
        /// If the API response is successful and contains data, the method returns the result as a JSON response, formatted for Kendo UI Grid.
        /// If the operation fails, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetInvoicesReadyToBatchList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Bills/GetInvoicesReadyToBatchList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    InvoicesReadyToBatchListViewModelData objDataResponse = JsonConvert.DeserializeObject<InvoicesReadyToBatchListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"Bills - GetInvoicesReadyToBatchList  {ex}");
                return Json(response);
            }
        }


        /// <summary>
        /// Retrieves a filtered and paginated list of invoices that are Waiting for Approval.
        /// </summary>
        /// <param name="request">
        /// A <see cref="DataSourceRequest"/> object containing the request data for Kendo UI Grid.
        /// </param>
        /// <param name="SearchText">
        /// A string representing the search text to filter the invoices Waiting for Approval.
        /// </param>
        /// <returns>
        /// A JSON response containing the filtered and paginated list of invoices Waiting for Approval as <see cref="DataSourceResult"/>.
        /// If the operation fails, an internal server error code and message will be included in the response.
        /// </returns>
        /// <remarks>
        /// This method constructs a <see cref="Rogue.Common.Models.SearchRequestModel"/> object using the provided search text and request data.
        /// The method then serializes the search request to a JSON string and sends it as a POST request to the "Bills/GetWaitingforApprovalList" API endpoint.
        /// If the API response is successful and contains data, the method returns the result as a JSON response, formatted for Kendo UI Grid.
        /// If the operation fails, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetWaitingforApprovalList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Bills/GetWaitingforApprovalList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    InvoicesReadyToBatchListViewModelData objDataResponse = JsonConvert.DeserializeObject<InvoicesReadyToBatchListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"Bills - GetWaitingforApprovalList  {ex}");
                return Json(response);
            }
        }


        /// <summary>
        /// Retrieves a filtered and paginated list of invoices that are Partially Paid.
        /// </summary>
        /// <param name="request">
        /// A <see cref="DataSourceRequest"/> object containing the request data for Kendo UI Grid.
        /// </param>
        /// <param name="SearchText">
        /// A string representing the search text to filter the invoices ready for Partially Paid.
        /// </param>
        /// <returns>
        /// A JSON response containing the filtered and paginated list of invoices Partially Paid as <see cref="DataSourceResult"/>.
        /// If the operation fails, an internal server error code and message will be included in the response.
        /// </returns>
        /// <remarks>
        /// This method constructs a <see cref="Rogue.Common.Models.SearchRequestModel"/> object using the provided search text and request data.
        /// The method then serializes the search request to a JSON string and sends it as a POST request to the "Bills/GetInvoicesPartiallyPaidList" API endpoint.
        /// If the API response is successful and contains data, the method returns the result as a JSON response, formatted for Kendo UI Grid.
        /// If the operation fails, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetInvoicesPartiallyPaidList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Bills/GetInvoicesPartiallyPaidList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    InvoicesPartiallyPaidListViewModelData objDataResponse = JsonConvert.DeserializeObject<InvoicesPartiallyPaidListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"Bills - GetInvoicesPartiallyPaidList  {ex}");
                return Json(response);
            }
        }
        

        /// <summary>
        /// Retrieves a filtered and paginated list of purchase order batches to send to billing.
        /// </summary>
        /// <param name="request">
        /// A <see cref="DataSourceRequest"/> object containing the request data for Kendo UI Grid.
        /// </param>
        /// <param name="SearchText">
        /// A string representing the search text to filter the purchase order batches.
        /// </param>
        /// <returns>
        /// A JSON response containing the filtered and paginated list of purchase order batches as <see cref="DataSourceResult"/>.
        /// If the operation fails, an internal server error code and message will be included in the response.
        /// </returns>
        /// <remarks>
        /// This method constructs a <see cref="Rogue.Common.Models.SearchRequestModel"/> object using the provided search text and request data.
        /// The method then serializes the search request to a JSON string and sends it as a POST request to the "Bills/GetPurchaseOrderBatchList" API endpoint.
        /// If the API response is successful and contains data, the method returns the result as a JSON response, formatted for Kendo UI Grid.
        /// If the operation fails, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllSendToBill([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Bills/GetPurchaseOrderBatchList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POBatchListViewModelData objDataResponse = JsonConvert.DeserializeObject<POBatchListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Bills - GetAllSendToBill  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a filtered and paginated list of purchase order bill closed.
        /// </summary>
        /// <param name="request">
        /// A <see cref="DataSourceRequest"/> object containing the request data for Kendo UI Grid.
        /// </param>
        /// <param name="SearchText">
        /// A string representing the search text to filter the purchase order batches.
        /// </param>
        /// <returns>
        /// A JSON response containing the filtered and paginated list of purchase order batches as <see cref="DataSourceResult"/>.
        /// If the operation fails, an internal server error code and message will be included in the response.
        /// </returns>
        /// <remarks>
        /// This method constructs a <see cref="Rogue.Common.Models.SearchRequestModel"/> object using the provided search text and request data.
        /// The method then serializes the search request to a JSON string and sends it as a POST request to the "Bills/GetPurchaseOrderBatchList" API endpoint.
        /// If the API response is successful and contains data, the method returns the result as a JSON response, formatted for Kendo UI Grid.
        /// If the operation fails, it logs the error and returns a JSON response with an internal server error code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllBillsClosed([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PurchaseOrder/GetAllBillsClosed", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BillsClosedViewModelData objDataResponse = JsonConvert.DeserializeObject<BillsClosedViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"AccountDetailType - GetAllAccountType  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// This is use for extract invoice information from pdf like vendor details,Item details and all billing relalated details.
        /// This method multiple invoice to extract detail
        /// </summary>
        /// <param name="Invoices">
        /// A <see cref="IFormFile"/> object containing the data of invoices file.
        /// </param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation.
        /// If the operation is successful, the response will contain the relevant data.
        /// If the operation fails, an error message will be included in the response.
        /// </returns>
        public async Task<IActionResult> Bills(List<IFormFile> Invoices)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<BillsVendorList> billsVendorLists = new List<BillsVendorList>();
                List<ProcessBillViewModel> processBillViewModels = new List<ProcessBillViewModel>();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/GetVendorList", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    billsVendorLists = JsonConvert.DeserializeObject<List<BillsVendorList>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //Parallel.ForEach(Invoices, Invoice =>
                    //{
                    foreach (var Invoice in Invoices)
                    {
                        string FileSaveName = string.Empty;
                        var imageName = Guid.NewGuid();
                        MemoryStream ms = new MemoryStream();
                        Invoice.CopyTo(ms);
                        byte[] fileBytes = ms.ToArray();
                        string base64 = Convert.ToBase64String(fileBytes);
                        ms.Dispose();
                        string extenstion = "pdf";
                        var fileName = Guid.NewGuid();
                        var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                        var ImagePath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                        if (!System.IO.Directory.Exists(folderPath))
                            System.IO.Directory.CreateDirectory(folderPath);
                        if (!System.IO.Directory.Exists(ImagePath))
                            System.IO.Directory.CreateDirectory(ImagePath);
                        System.IO.File.WriteAllBytes(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion)), Convert.FromBase64String(base64));
                        FileSaveName = imageName + "." + extenstion;
                        var magickReadSettings = new MagickReadSettings
                        {
                            Density = new Density(300, 300),
                            AntiAlias = true,
                            FontFamily = "Arial",
                            ColorType = ColorType.TrueColor,
                            BackgroundColor = new MagickColor(255, 255, 255, 255),
                            UseMonochrome = true
                        };
                        using (MagickImageCollection images = new MagickImageCollection())
                        {
                            images.Read(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion)), magickReadSettings);
                            int pageNumber = 0;
                            foreach (MagickImage image in images)
                            {
                                string imagePath = Path.Combine(ImagePath, $"{imageName}.jpg");
                                image.Quality = 100;
                                image.ColorSpace = ColorSpace.Gray;
                                image.Threshold(new Percentage(60));
                                image.Despeckle();
                                image.ReduceNoise();
                                image.Sharpen();
                                image.Density = new Density(300);
                                image.ColorType = ColorType.TrueColor;
                                image.BackgroundColor = new MagickColor(255, 255, 255, 255);
                                image.Write(imagePath, MagickFormat.Jpg);
                                pageNumber++;
                                image.Dispose();
                            }
                            images.Dispose();
                        }
                        var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");
                        var pdfText = string.Empty;
                        var pdfTextVendor = string.Empty;

                        using (iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion))))
                        {
                            for (int page = 1; page <= reader.NumberOfPages; page++)
                            {
                                iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
                                pdfText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                            }
                        }

                        using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                        {
                            engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                            using (FileStream file = new FileStream(Path.Combine(ImagePath, $"{imageName}.jpg"), FileMode.Open))
                            {
                                using (var image = new Bitmap(file))
                                {
                                    using (var pix = PixConverter.ToPix(image))
                                    {
                                        using (var page = engine.Process(pix))
                                        {
                                            pdfTextVendor = page.GetText();
                                        }
                                    }

                                    image.Dispose();
                                }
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
                        bool isVendorExist = false;
                        foreach (var item in billsVendorLists)
                        {
                            isVendorExist = VendorName.ToLower().Contains(item.VendorName.ToLower());
                            if (isVendorExist)
                            {
                                VendorName = item.VendorName;
                                PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = new PurchaseOrderInvoiceViewModel();
                                response = await _apiHelper.GetAsync("Bills/GetVendorInvoiceOcrData?vendorName=" + item.VendorName, tokenValue);
                                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                                {
                                    purchaseOrderInvoiceViewModel = JsonConvert.DeserializeObject<PurchaseOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                                    if (purchaseOrderInvoiceViewModel != null && purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels.Count() > 0)
                                    {
                                        VendorName = string.Empty;
                                        using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                                        {
                                            engine.DefaultPageSegMode = PageSegMode.SingleBlock;
                                            using (var img = Pix.LoadFromFile(Path.Combine(ImagePath, $"{imageName}.jpg")))
                                            {
                                                using (var page = engine.Process(img))
                                                {
                                                    using (var pageIterator = page.GetIterator())
                                                    {
                                                        pageIterator.Begin();
                                                        do
                                                        {
                                                            if (pageIterator.TryGetBoundingBox(PageIteratorLevel.Word, out var wordBoundingBox))
                                                            {
                                                                var wordText = pageIterator.GetText(PageIteratorLevel.Word);
                                                                var left = wordBoundingBox.X1 / 3.125;
                                                                decimal top = Convert.ToDecimal(wordBoundingBox.Y1 / 3.125);

                                                                decimal minLeft = Convert.ToDecimal(left - 5);
                                                                decimal maxLeft = Convert.ToDecimal(left + 5);
                                                                decimal minTop = Convert.ToDecimal(top - 5);
                                                                decimal maxTop = Convert.ToDecimal(top + 5);

                                                                foreach (var invOcr in purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels)
                                                                {
                                                                    var lst = invOcr.ChildInvoiceOcr.Where(p => (p.Left >= minLeft && p.Left <= maxLeft) && (p.Top >= minTop && p.Top <= maxTop)).FirstOrDefault();
                                                                    if (lst != null)
                                                                    {
                                                                        if (invOcr.DestinationField == "VendorName")
                                                                        {
                                                                            if (!string.IsNullOrWhiteSpace(VendorName))
                                                                                VendorName = VendorName.Trim() + " " + wordText.Trim();
                                                                            else
                                                                                VendorName = wordText.Trim();
                                                                        }
                                                                        else if (invOcr.DestinationField == "PurchaseOrderNo")
                                                                        {
                                                                            if (!string.IsNullOrWhiteSpace(PoNo))
                                                                                PoNo = PoNo.Trim() + " " + wordText.Trim();
                                                                            else
                                                                                PoNo = wordText.Trim();
                                                                        }
                                                                        else if (invOcr.DestinationField == "InvoiceDate")
                                                                        {
                                                                            DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                                            Date = result;
                                                                        }
                                                                        else if (invOcr.DestinationField == "DueDate")
                                                                        {
                                                                            DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                                            dueDate = result;
                                                                        }
                                                                        else if (invOcr.DestinationField == "InvoiceNo")
                                                                        {
                                                                            if (!string.IsNullOrWhiteSpace(invoiceNo))
                                                                                invoiceNo = invoiceNo.Trim() + " " + wordText.Trim();
                                                                            else
                                                                                invoiceNo = wordText.Trim();
                                                                        }
                                                                        else if (invOcr.DestinationField == "Total")
                                                                        {
                                                                            Amount = wordText.Trim();
                                                                            if (Amount.Contains("$"))
                                                                            {
                                                                                Amount = Amount.Replace("$", "");
                                                                                Amount = Regex.Replace(Amount, "[^0-9.]", "");
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        } while (pageIterator.Next(PageIteratorLevel.Word));
                                                    }
                                                }
                                            }
                                            if (string.IsNullOrEmpty(VendorName))
                                            {
                                                VendorName = Regex.Replace(headerTextline[0], "[^a-zA-Z0-9 ,.]+", "");
                                            }
                                            if (dueDate == null)
                                            {
                                                var extDueDate = headerTextline.Where(p => p.ToLower().Contains("due date") || p.ToLower().Contains("date due")).FirstOrDefault();
                                                if (extDueDate != null)
                                                    dueDate = ExtractDates(extDueDate);
                                            }
                                            if (Date == null)
                                            {
                                                var extInvoiceDate = headerTextline.Where(p => p.ToLower().Contains("date") || p.ToLower().Contains("invoice date") || p.ToLower().Contains("date of invoice")).FirstOrDefault();
                                                if (extInvoiceDate != null)
                                                    Date = ExtractDates(extInvoiceDate);
                                            }
                                            if (string.IsNullOrEmpty(Amount))
                                            {
                                                var extAmount = headerTextline.Where(p => p.ToLower().Contains("due amount") || p.ToLower().Contains("amount due") || p.ToLower().Contains("total") || p.ToLower().Contains("balance due")
                                                || p.ToLower().Contains("total due")).FirstOrDefault();
                                                if (extAmount != null)
                                                {
                                                    if (extAmount.ToLower().Contains("due amount"))
                                                    {
                                                        string[] Word = extAmount.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                        var amt = GetNextElement(Word, "amount");
                                                        if (amt.Contains("$"))
                                                            Amount = amt.Replace("$", "");
                                                        else
                                                            Amount = amt;
                                                    }
                                                    else if (extAmount.ToLower().Contains("amount due"))
                                                    {
                                                        string[] Word = extAmount.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                        var amt = GetNextElement(Word, "due");
                                                        if (amt.Contains("$"))
                                                            Amount = amt.Replace("$", "");
                                                        else
                                                            Amount = amt;
                                                    }
                                                    else if (extAmount.ToLower().Contains("total"))
                                                    {
                                                        string[] Word = extAmount.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                        if (extAmount.Contains("\n"))
                                                        {
                                                            Amount = Word[1];
                                                        }
                                                        else
                                                        {
                                                            var data = extAmount.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                                            if (data.Count > 2)
                                                                Amount = data[data.Count - 1];
                                                        }
                                                        if (Amount.Contains("$"))
                                                        {
                                                            Amount = Amount.Replace("$", "");
                                                        }
                                                    }
                                                    else if (extAmount.ToLower().Contains("balance due"))
                                                    {
                                                        int index = headerTextline.FindIndex(word => word.Contains("due amount"));
                                                        var data = extAmount.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                                        if (data.Count > 2)
                                                            Amount = data[data.Count - 1];
                                                        else
                                                            Amount = headerTextline[index + 1];
                                                        if (Amount.Contains("$"))
                                                            Amount = Amount.Replace("$", "");
                                                    }
                                                }
                                            }
                                            if (string.IsNullOrEmpty(invoiceNo))
                                            {
                                                var extInvoiceNo = headerTextline.Where(p => p.ToLower().Contains("invoice#") || p.ToLower().Contains("invoice #:") || p.ToLower().Contains("invoice #")
                                                || p.ToLower().Contains("invoice") || p.ToLower().Contains("invoice:") || p.ToLower().Contains("invoice-") || p.ToLower().Contains("invoice no") || p.ToLower().Contains("invoice no:")
                                                || p.ToLower().Contains("invoice no-") || p.ToLower().Contains("invoice no.") || p.ToLower().Contains("invoice number") || p.ToLower().Contains("invoice number.") || p.ToLower().Contains("invoice number:")
                                                || p.ToLower().Contains("invoice number#") || p.ToLower().Contains("invoice number-") || p.ToLower().Contains("invoice num") || p.ToLower().Contains("invoice num.")
                                                || p.ToLower().Contains("invoice num:") || p.ToLower().Contains("invoice num#") || p.ToLower().Contains("invoice num-")).FirstOrDefault();
                                                if (extInvoiceNo != null)
                                                {
                                                    string[] Word = extInvoiceNo.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    if (extInvoiceNo.ToLower().Contains("invoice#"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice #:"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice #"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice:"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice-"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice no"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "no"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice no:"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "no:"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice no-"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "no-"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice no-"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "no-"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice no."))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "no."), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice number"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "number"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice number."))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "number."), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice number:"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "number:"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice number#"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "number#"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice number-"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "number-"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("iinvoice num"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "num"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("iinvoice num:"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "num:"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice num#"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "num#"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice num-"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "num-"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                }
                                            }
                                            if (string.IsNullOrEmpty(PoNo))
                                            {
                                                var exPoNo = headerTextline.Where(p => p.ToLower().Contains("p.o. number:") || p.ToLower().Contains("po")).FirstOrDefault();
                                                if (exPoNo != null)
                                                {
                                                    string[] Word = exPoNo.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    if (exPoNo != null)
                                                        PoNo = GetNextElement(Word, "Number:");
                                                }
                                            }
                                        }
                                    }
                                    else
                                        isVendorExist = false;
                                }
                                else
                                {
                                    isVendorExist = false;
                                }
                                break;
                            }

                        }
                        if (!isVendorExist)
                        {
                            //Parallel.For(0, headerTextline.Count, i =>
                            //{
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
                                //if (headerTextline[i].ToLower().Contains("due date") || headerTextline[i].ToLower().Contains("date due"))
                                //    dueDate = ExtractDates(headerTextline[i]);
                                //else if (headerTextline[i].ToLower().Contains("date") || headerTextline[i].ToLower().Contains("invoice date") || headerTextline[i].ToLower().Contains("date of invoice"))
                                //    Date = ExtractDates(headerTextline[i]);
                                //else 
                                if (headerTextlineForVendor[i].ToLower().Contains("total due"))
                                {
                                    string[] Word = headerTextlineForVendor[i].ToLower().Split(new string[] { "date" }, StringSplitOptions.RemoveEmptyEntries);
                                    if (headerTextlineForVendor[i].Contains("\n"))
                                    {
                                        var Dates = headerTextlineForVendor[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                        Amount = Word[Word.Count() - 1];
                                    }
                                    else
                                    {
                                        var data = headerTextlineForVendor[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                        Amount = data[data.Count() - 1];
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
                                //else if (headerTextline[i].ToLower().Contains("invoice#"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice #:"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice #"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice:"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice-"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice no"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "no"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice no:"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "no:"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice no-"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "no-"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice no."))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "no."), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice number"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "number"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice number."))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "number."), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice number:"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "number:"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice number#"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "number#"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice number-"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "number-"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice num"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "num"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice num."))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "num."), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice num:"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "num:"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice num#"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "num#"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice num-"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "num-"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                else if (headerTextline[i].ToLower().Contains("po location") || headerTextline[i].ToLower().Contains("p/o number"))
                                {
                                    string[] Word = headerTextline[i + 1].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                    if (string.IsNullOrEmpty(PoNo))
                                        PoNo = Word[0];
                                }
                                else if (headerTextline[i].ToLower().Contains("p.o. number:"))
                                {
                                    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                    if (string.IsNullOrEmpty(PoNo))
                                        PoNo = GetNextElement(Word, "Number:");
                                }
                                //});
                            }
                        }
                        decimal totalAount = 0;
                        try
                        {
                            totalAount = decimal.Parse(Amount);
                        }
                        catch
                        {
                            totalAount = 0;
                        }
                        ProcessBillViewModel processBillViewModel = new ProcessBillViewModel();
                        processBillViewModel.VendorName = VendorName;
                        processBillViewModel.InvoiceNo = invoiceNo;
                        processBillViewModel.InvoiceDate = Date;
                        processBillViewModel.DueDate = dueDate;
                        processBillViewModel.PoNo = PoNo;
                        processBillViewModel.Total = totalAount;
                        processBillViewModel.ImageName = Convert.ToString(imageName);
                        processBillViewModel.OriginalFileName = Invoice.FileName;
                        processBillViewModels.Add(processBillViewModel);
                        //});
                    }
                }
                else
                {
                    //    Parallel.ForEach(Invoices, Invoice =>
                    //{
                    foreach (var Invoice in Invoices)
                    {
                        string FileSaveName = string.Empty;
                        var imageName = Guid.NewGuid();
                        MemoryStream ms = new MemoryStream();
                        Invoice.CopyTo(ms);
                        byte[] fileBytes = ms.ToArray();
                        string base64 = Convert.ToBase64String(fileBytes);
                        ms.Dispose();
                        string extenstion = "pdf";
                        var fileName = Guid.NewGuid();
                        var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                        var ImagePath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                        if (!System.IO.Directory.Exists(folderPath))
                            System.IO.Directory.CreateDirectory(folderPath);
                        if (!System.IO.Directory.Exists(ImagePath))
                            System.IO.Directory.CreateDirectory(ImagePath);
                        System.IO.File.WriteAllBytes(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion)), Convert.FromBase64String(base64));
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
                        using (MagickImageCollection images = new MagickImageCollection())
                        {
                            images.Read(Path.Combine(folderPath, string.Format("{0}.{1}", fileName, extenstion)), magickReadSettings);
                            int pageNumber = 0;
                            foreach (MagickImage image in images)
                            {
                                string imagePath = Path.Combine(ImagePath, $"{imageName}.jpg");
                                image.Quality = 100;
                                image.ColorSpace = ColorSpace.Gray;
                                image.Threshold(new Percentage(60));
                                image.Despeckle();
                                image.ReduceNoise();
                                image.Sharpen();
                                image.Density = new Density(300);
                                image.ColorType = ColorType.TrueColor;
                                image.BackgroundColor = new MagickColor(255, 255, 255, 255);
                                image.Write(imagePath, MagickFormat.Jpg);
                                pageNumber++;
                                image.Dispose();
                            }
                            images.Dispose();
                        }
                        var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");
                        var pdfText = string.Empty;
                        var pdfTextVendor = string.Empty;

                        using (iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion))))
                        {
                            for (int page = 1; page <= reader.NumberOfPages; page++)
                            {
                                iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
                                pdfText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                            }
                        }

                        using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                        {
                            engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                            using (FileStream file = new FileStream(Path.Combine(ImagePath, $"{imageName}.jpg"), FileMode.Open))
                            {
                                using (var image = new Bitmap(file))
                                {
                                    using (var pix = PixConverter.ToPix(image))
                                    {
                                        using (var page = engine.Process(pix))
                                        {
                                            pdfTextVendor = page.GetText();
                                        }
                                    }

                                    image.Dispose();
                                }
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
                        //Parallel.For(0, headerTextline.Count, i =>
                        //{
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
                        for (int i = 0; i < headerTextline.Count; i++)
                        {
                            //if (headerTextline[i].ToLower().Contains("due date") || headerTextline[i].ToLower().Contains("date due"))
                            //    dueDate = ExtractDates(headerTextline[i]);
                            //else if (headerTextline[i].ToLower().Contains("date") || headerTextline[i].ToLower().Contains("invoice date") || headerTextline[i].ToLower().Contains("date of invoice"))
                            //    Date = ExtractDates(headerTextline[i]);
                            //else 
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
                                //string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //if (headerTextline[i].Contains("\n"))
                                //{
                                //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                //    Amount = Word[1];
                                //}
                                //else
                                //{
                                //    var data = headerTextline[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                //    Amount = data[data.Count - 1];
                                //}
                                //if (Amount.Contains("$"))
                                //{
                                //    Amount = Amount.Replace("$", "");
                                //}
                            }
                            else if (headerTextlineForVendor[i].ToLower().Contains("balance due"))
                            {
                                var data = headerTextline[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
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
                            //else if (headerTextline[i].ToLower().Contains("invoice#"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice #:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice #"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice no"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice no:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice no-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("nvoice no."))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "nvoice no."), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number."))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number."), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number#"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num."))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num."), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num#"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            else if (headerTextline[i].ToLower().Contains("po location") || headerTextline[i].ToLower().Contains("p/o number"))
                            {
                                string[] Word = headerTextline[i + 1].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                if (string.IsNullOrEmpty(PoNo))
                                    PoNo = Word[0];
                            }
                            else if (headerTextline[i].ToLower().Contains("p.o. number:"))
                            {
                                string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                if (string.IsNullOrEmpty(PoNo))
                                    PoNo = GetNextElement(Word, "Number:");
                            }
                            //});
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
                        ProcessBillViewModel processBillViewModel = new ProcessBillViewModel();
                        processBillViewModel.VendorName = VendorName;
                        processBillViewModel.InvoiceNo = invoiceNo;
                        processBillViewModel.InvoiceDate = Date;
                        processBillViewModel.DueDate = dueDate;
                        processBillViewModel.PoNo = PoNo;
                        processBillViewModel.Total = totalAmount;
                        processBillViewModel.ImageName = Convert.ToString(imageName);
                        processBillViewModel.OriginalFileName = Invoice.FileName;
                        processBillViewModels.Add(processBillViewModel);
                        //});
                    }
                }
                string requestBody = JsonConvert.SerializeObject(processBillViewModels, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Bills/ProcessBillsSave", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - BillsUpload(Bills)  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// This is use for extract invoice information from pdf like vendor details,Item details and all billing relalated details.
        /// This method single invoice to extract detail
        /// </summary>
        /// <param name="Invoices">
        /// A <see cref="IFormFile"/> object containing the data of invoices file.
        /// </param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation.
        /// If the operation is successful, the response will contain the relevant data.
        /// If the operation fails, an error message will be included in the response.
        /// </returns>
        public async Task<IActionResult> Bill(IFormFile invoice)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<BillsVendorList> billsVendorLists = new List<BillsVendorList>();
                List<ProcessBillViewModel> processBillViewModels = new List<ProcessBillViewModel>();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/GetVendorList", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    billsVendorLists = JsonConvert.DeserializeObject<List<BillsVendorList>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    string FileSaveName = string.Empty;
                    var imageName = Guid.NewGuid();
                    MemoryStream ms = new MemoryStream();
                    invoice.CopyTo(ms);
                    byte[] fileBytes = ms.ToArray();
                    string base64 = Convert.ToBase64String(fileBytes);
                    ms.Dispose();
                    string extenstion = "pdf";
                    var fileName = Guid.NewGuid();
                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                    var ImagePath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                    if (!System.IO.Directory.Exists(folderPath))
                        System.IO.Directory.CreateDirectory(folderPath);
                    if (!System.IO.Directory.Exists(ImagePath))
                        System.IO.Directory.CreateDirectory(ImagePath);
                    System.IO.File.WriteAllBytes(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion)), Convert.FromBase64String(base64));
                    FileSaveName = imageName + "." + extenstion;
                    var magickReadSettings = new MagickReadSettings
                    {
                        Density = new Density(300, 300),
                        AntiAlias = true,
                        FontFamily = "Arial",
                        ColorType = ColorType.TrueColor,
                        BackgroundColor = new MagickColor(255, 255, 255, 255),
                        UseMonochrome = true
                    };
                    using (MagickImageCollection images = new MagickImageCollection())
                    {
                        try
                        {
                            images.Read(Path.Combine(folderPath, $"{imageName}.{extenstion}"), magickReadSettings);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        int pageNumber = 0;
                        foreach (MagickImage image in images)
                        {
                            string imagePath = Path.Combine(ImagePath, $"{imageName}.jpg");
                            image.Quality = 100;
                            image.ColorSpace = ColorSpace.Gray;
                            image.Threshold(new Percentage(60));
                            image.Despeckle();
                            image.ReduceNoise();
                            image.Sharpen();
                            image.Density = new Density(300);
                            image.ColorType = ColorType.TrueColor;
                            image.BackgroundColor = new MagickColor(255, 255, 255, 255);
                            image.Write(imagePath, MagickFormat.Jpg);
                            pageNumber++;
                            image.Dispose();
                        }
                        images.Dispose();
                    }

                    var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");
                    var pdfText = string.Empty;
                    var pdfTextVendor = string.Empty;

                    using (iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion))))
                    {
                        for (int page = 1; page <= reader.NumberOfPages; page++)
                        {
                            iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
                            pdfText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                        }
                    }

                    using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                    {
                        engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                        using (FileStream file = new FileStream(Path.Combine(ImagePath, $"{imageName}.jpg"), FileMode.Open))
                        {
                            using (var image = new Bitmap(file))
                            {
                                using (var pix = PixConverter.ToPix(image))
                                {
                                    using (var page = engine.Process(pix))
                                    {
                                        pdfTextVendor = page.GetText();
                                    }
                                }

                                image.Dispose();
                            }
                        }
                    }

                    //using (var originalImage = new Bitmap(Path.Combine(ImagePath, $"{imageName}.jpg")))
                    //{
                    //    // Preprocess the image to remove non-textual elements
                    //    using (var processedImage = PreprocessImage(originalImage))
                    //    {
                    //using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                    //{
                    //    engine.SetVariable("tessedit_pageseg_mode", "6");//Best Choice
                    //                                                     //engine.DefaultPageSegMode = PageSegMode.SingleBlock;
                    //                                                     //engine.SetVariable("tessedit_char_whitelist", "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ");
                    //                                                     //engine.DefaultPageSegMode = PageSegMode.Auto;

                    //    using (FileStream file = new FileStream(Path.Combine(ImagePath, $"{imageName}.jpg"), FileMode.Open))
                    //    {
                    //        using (var image = new Bitmap(file))
                    //        {
                    //            using (var pix = PixConverter.ToPix(image))
                    //            {
                    //                using (var page = engine.Process(pix))
                    //                {
                    //                    pdfText = page.GetText();
                    //                }
                    //            }
                    //            image.Dispose();
                    //        }
                    //    }
                    //    //    }
                    //    //}
                    //}
                    string headerText = string.Empty;
                    string headerTextVendor = string.Empty;
                    DateTime? dueDate = null;
                    DateTime? Date = null;
                    string VendorName = string.Empty;
                    string Amount = string.Empty;
                    string invoiceNo = string.Empty;
                    string PoNo = string.Empty;
                    if (pdfText.Contains("Page 1 of 1"))
                        pdfText = pdfText.Replace("Page 1 of 1", "");
                    headerText = pdfText.Substring(0, pdfText.Length);
                    headerText = headerText.Trim();
                    var headerTextline = headerText.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                    headerTextline.RemoveAll(string.IsNullOrWhiteSpace);

                    if (pdfTextVendor.Contains("Page 1 of 1"))
                        pdfTextVendor = pdfTextVendor.Replace("Page 1 of 1", "");
                    headerTextVendor = pdfTextVendor.Substring(0, pdfTextVendor.Length);
                    var headerTextlineForVendor = headerTextVendor.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                    headerTextlineForVendor.RemoveAll(string.IsNullOrWhiteSpace);

                    if (headerTextlineForVendor != null && headerTextlineForVendor.Count > 0)
                    {
                        VendorName = Regex.Replace(headerTextlineForVendor[0], "[^a-zA-Z0-9 ,.]+", "");
                    }
                    bool isVendorExist = false;
                    foreach (var item in billsVendorLists)
                    {
                        isVendorExist = VendorName.ToLower().Contains(item.VendorName.ToLower());
                        if (isVendorExist)
                        {
                            VendorName = item.VendorName;
                            PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = new PurchaseOrderInvoiceViewModel();
                            response = await _apiHelper.GetAsync("Bills/GetVendorInvoiceOcrData?vendorName=" + item.VendorName, tokenValue);
                            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                            {
                                purchaseOrderInvoiceViewModel = JsonConvert.DeserializeObject<PurchaseOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                                if (purchaseOrderInvoiceViewModel != null && purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels.Count() > 0)
                                {
                                    using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                                    {
                                        engine.DefaultPageSegMode = PageSegMode.SingleBlock;
                                        using (var img = Pix.LoadFromFile(Path.Combine(ImagePath, $"{imageName}.jpg")))
                                        {
                                            using (var page = engine.Process(img))
                                            {
                                                using (var pageIterator = page.GetIterator())
                                                {
                                                    pageIterator.Begin();
                                                    do
                                                    {
                                                        if (pageIterator.TryGetBoundingBox(PageIteratorLevel.Word, out var wordBoundingBox))
                                                        {
                                                            var wordText = pageIterator.GetText(PageIteratorLevel.Word);
                                                            var left = wordBoundingBox.X1 / 3.125;
                                                            decimal top = Convert.ToDecimal(wordBoundingBox.Y1 / 3.125);

                                                            decimal minLeft = Convert.ToDecimal(left - 5);
                                                            decimal maxLeft = Convert.ToDecimal(left + 5);
                                                            decimal minTop = Convert.ToDecimal(top - 5);
                                                            decimal maxTop = Convert.ToDecimal(top + 5);

                                                            foreach (var invOcr in purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels)
                                                            {
                                                                var lst = invOcr.ChildInvoiceOcr.Where(p => (p.Left >= minLeft && p.Left <= maxLeft) && (p.Top >= minTop && p.Top <= maxTop)).FirstOrDefault();
                                                                if (lst != null)
                                                                {
                                                                    if (invOcr.DestinationField == "VendorName")
                                                                    {
                                                                        VendorName = string.Empty;
                                                                        if (!string.IsNullOrWhiteSpace(VendorName))
                                                                            VendorName = VendorName.Trim() + " " + wordText.Trim();
                                                                        else
                                                                            VendorName = wordText.Trim();
                                                                    }
                                                                    else if (invOcr.DestinationField == "PurchaseOrderId")
                                                                    {
                                                                        if (!string.IsNullOrWhiteSpace(PoNo))
                                                                            PoNo = PoNo.Trim() + " " + wordText.Trim();
                                                                        else
                                                                            PoNo = wordText.Trim();
                                                                    }
                                                                    else if (invOcr.DestinationField == "InvoiceDate")
                                                                    {
                                                                        DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                                        Date = result;
                                                                    }
                                                                    else if (invOcr.DestinationField == "DueDate")
                                                                    {
                                                                        DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                                        dueDate = result;
                                                                    }
                                                                    else if (invOcr.DestinationField == "InvoiceNo")
                                                                    {
                                                                        if (!string.IsNullOrWhiteSpace(invoiceNo))
                                                                            invoiceNo = invoiceNo.Trim() + " " + wordText.Trim();
                                                                        else
                                                                            invoiceNo = wordText.Trim();
                                                                    }
                                                                    else if (invOcr.DestinationField == "Total")
                                                                    {
                                                                        Amount = wordText.Trim();
                                                                        if (Amount.Contains("$"))
                                                                        {
                                                                            Amount = Amount.Replace("$", "");
                                                                            Amount = Regex.Replace(Amount, "[^0-9.]", "");
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    } while (pageIterator.Next(PageIteratorLevel.Word));
                                                }
                                            }
                                        }
                                        if (string.IsNullOrEmpty(VendorName))
                                        {
                                            VendorName = Regex.Replace(headerTextline[0], "[^a-zA-Z0-9 ,.]+", "");
                                        }
                                        if (dueDate == null)
                                        {
                                            var extDueDate = headerTextline.Where(p => p.ToLower().Contains("due date") || p.ToLower().Contains("date due")).FirstOrDefault();
                                            if (extDueDate != null)
                                                dueDate = ExtractDates(extDueDate);
                                        }
                                        if (Date == null)
                                        {
                                            var extInvoiceDate = headerTextline.Where(p => p.ToLower().Contains("date") || p.ToLower().Contains("invoice date") || p.ToLower().Contains("date of invoice")).FirstOrDefault();
                                            if (extInvoiceDate != null)
                                                Date = ExtractDates(extInvoiceDate);
                                        }
                                        if (string.IsNullOrEmpty(Amount))
                                        {
                                            var extAmount = headerTextline.Where(p => p.ToLower().Contains("due amount") || p.ToLower().Contains("amount due") || p.ToLower().Contains("total") || p.ToLower().Contains("balance due")
                                            || p.ToLower().Contains("total due")).FirstOrDefault();
                                            if (extAmount != null)
                                            {
                                                if (extAmount.ToLower().Contains("due amount"))
                                                {
                                                    string[] Word = extAmount.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    var amt = GetNextElement(Word, "amount");
                                                    if (amt.Contains("$"))
                                                        Amount = amt.Replace("$", "");
                                                    else
                                                        Amount = amt;
                                                }
                                                else if (extAmount.ToLower().Contains("amount due"))
                                                {
                                                    string[] Word = extAmount.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    var amt = GetNextElement(Word, "due");
                                                    if (amt.Contains("$"))
                                                        Amount = Amount.Replace("$", "");
                                                    else
                                                        Amount = amt;
                                                }
                                                else if (extAmount.ToLower().Contains("total"))
                                                {
                                                    string[] Word = extAmount.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    if (extAmount.Contains("\n"))
                                                    {
                                                        Amount = Word[1];
                                                    }
                                                    else
                                                    {
                                                        var data = extAmount.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                                        if (data.Count > 2)
                                                            Amount = data[data.Count - 1];
                                                    }
                                                    if (Amount.Contains("$"))
                                                    {
                                                        Amount = Amount.Replace("$", "");
                                                    }
                                                }
                                                else if (extAmount.ToLower().Contains("balance due"))
                                                {
                                                    int index = headerTextline.FindIndex(word => word.Contains("due amount"));
                                                    var data = extAmount.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                                    if (data.Count > 2)
                                                        Amount = data[data.Count - 1];
                                                    else
                                                        Amount = headerTextline[index + 1];
                                                    if (Amount.Contains("$"))
                                                        Amount = Amount.Replace("$", "");
                                                }
                                            }
                                        }
                                        if (string.IsNullOrEmpty(invoiceNo))
                                        {
                                            var extInvoiceNo = headerTextline.Where(p => p.ToLower().Contains("invoice#") || p.ToLower().Contains("invoice #:") || p.ToLower().Contains("invoice #")
                                            || p.ToLower().Contains("invoice") || p.ToLower().Contains("invoice:") || p.ToLower().Contains("invoice-") || p.ToLower().Contains("invoice no") || p.ToLower().Contains("invoice no:")
                                            || p.ToLower().Contains("invoice no-") || p.ToLower().Contains("invoice no.") || p.ToLower().Contains("invoice number") || p.ToLower().Contains("invoice number.") || p.ToLower().Contains("invoice number:")
                                            || p.ToLower().Contains("invoice number#") || p.ToLower().Contains("invoice number-") || p.ToLower().Contains("invoice num") || p.ToLower().Contains("invoice num.")
                                            || p.ToLower().Contains("invoice num:") || p.ToLower().Contains("invoice num#") || p.ToLower().Contains("invoice num-")).FirstOrDefault();
                                            if (extInvoiceNo != null)
                                            {
                                                string[] Word = extInvoiceNo.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                if (extInvoiceNo.ToLower().Contains("invoice#"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice #:"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice #"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice:"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice-"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice no"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "no"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice no:"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "no:"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice no-"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "no-"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice no-"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "no-"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice no."))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "no."), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice number"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "number"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice number."))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "number."), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice number:"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "number:"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice number#"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "number#"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice number-"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "number-"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("iinvoice num"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "num"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("iinvoice num:"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "num:"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice num#"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "num#"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                                else if (extInvoiceNo.ToLower().Contains("invoice num-"))
                                                {
                                                    invoiceNo = Regex.Replace(GetNextElement(Word, "num-"), "[^a-zA-Z0-9 ]+", "");
                                                }
                                            }
                                        }
                                        if (string.IsNullOrEmpty(PoNo))
                                        {
                                            var exPoNo = headerTextline.Where(p => p.ToLower().Contains("p.o. number:") || p.ToLower().Contains("po")).FirstOrDefault();
                                            if (exPoNo != null)
                                            {
                                                string[] Word = exPoNo.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                if (exPoNo != null)
                                                    PoNo = GetNextElement(Word, "Number:");
                                            }
                                        }
                                    }
                                }
                                else
                                    isVendorExist = false;
                            }
                            else
                            {
                                isVendorExist = false;
                            }
                            break;
                        }

                    }
                    if (!isVendorExist)
                    {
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
                        //Parallel.For(0, headerTextline.Count, i =>
                        //{
                        for (int i = 0; i < headerTextlineForVendor.Count; i++)
                        {
                            //if (headerTextline[i].ToLower().Contains("due date") || headerTextline[i].ToLower().Contains("date due"))
                            //    dueDate = ExtractDates(headerTextline[i]);
                            //if (headerTextline[i].ToLower().Contains("date") || headerTextline[i].ToLower().Contains("invoice date") || headerTextline[i].ToLower().Contains("date of invoice"))
                            //    Date = ExtractDates(headerTextline[i]);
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
                                //string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //if (headerTextline[i].Contains("\n"))
                                //{
                                //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                //    Amount = Word[1];
                                //}
                                //else
                                //{
                                //    var data = headerTextline[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                //    Amount = data[data.Count - 1];
                                //}
                                //if (Amount.Contains("$"))
                                //{
                                //    Amount = Amount.Replace("$", "");
                                //}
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
                            //else if (headerTextline[i].ToLower().Contains("invoice#"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice #:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice #"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice no"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "no"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice no:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "no:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice no-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "no-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice no."))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "no."), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "number"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number."))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "number."), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "number:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number#"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "number#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "number-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "num"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num."))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "num."), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "num:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num#"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "num#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "num-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            else if (headerTextline[i].ToLower().Contains("po location") || headerTextline[i].ToLower().Contains("p/o number"))
                            {
                                string[] Word = headerTextline[i + 1].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                if (string.IsNullOrEmpty(PoNo))
                                    PoNo = Word[0];
                            }
                            else if (headerTextline[i].ToLower().Contains("p.o. number:"))
                            {
                                string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                if (string.IsNullOrEmpty(PoNo))
                                    PoNo = GetNextElement(Word, "Number:");
                            }
                            //});
                        }
                    }

                    decimal totalAount = 0;
                    try
                    {
                        totalAount = decimal.Parse(Amount);
                    }
                    catch
                    {
                        totalAount = 0;
                    }

                    ProcessBillViewModel processBillViewModel = new ProcessBillViewModel
                    {
                        VendorName = VendorName,
                        InvoiceNo = invoiceNo,
                        InvoiceDate = Date,
                        DueDate = dueDate,
                        PoNo = PoNo,
                        Total = totalAount,
                        ImageName = Convert.ToString(imageName),
                        OriginalFileName = invoice.FileName
                    };
                    processBillViewModels.Add(processBillViewModel);
                }
                else
                {
                    string FileSaveName = string.Empty;
                    var imageName = Guid.NewGuid();
                    MemoryStream ms = new MemoryStream();
                    invoice.CopyTo(ms);
                    byte[] fileBytes = ms.ToArray();
                    string base64 = Convert.ToBase64String(fileBytes);
                    ms.Dispose();
                    string extenstion = "pdf";
                    var fileName = Guid.NewGuid();
                    var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                    var ImagePath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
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
                    using (MagickImageCollection images = new MagickImageCollection())
                    {
                        images.Read(Path.Combine(folderPath, string.Format("{0}.{1}", fileName, extenstion)), magickReadSettings);
                        int pageNumber = 0;
                        foreach (MagickImage image in images)
                        {
                            string imagePath = Path.Combine(ImagePath, $"{imageName}.jpg");
                            image.Quality = 100;
                            image.ColorSpace = ColorSpace.Gray;
                            image.Threshold(new Percentage(60));
                            image.Despeckle();
                            image.ReduceNoise();
                            image.Sharpen();
                            image.Density = new Density(300);
                            image.ColorType = ColorType.TrueColor;
                            image.BackgroundColor = new MagickColor(255, 255, 255, 255);
                            image.Write(imagePath, MagickFormat.Jpg);
                            pageNumber++;
                            image.Dispose();
                        }
                        images.Dispose();
                    }
                    var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");
                    var pdfText = string.Empty;
                    var pdfTextVendor = string.Empty;

                    using (iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion))))
                    {
                        for (int page = 1; page <= reader.NumberOfPages; page++)
                        {
                            iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
                            pdfText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                        }
                    }

                    using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                    {
                        engine.DefaultPageSegMode = PageSegMode.SingleBlock;
                        using (FileStream file = new FileStream(Path.Combine(ImagePath, $"{imageName}.jpg"), FileMode.Open))
                        {
                            using (var image = new Bitmap(file))
                            {
                                using (var pix = PixConverter.ToPix(image))
                                {
                                    using (var page = engine.Process(pix))
                                    {
                                        pdfTextVendor = page.GetText();
                                    }
                                }
                                image.Dispose();
                            }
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
                    //Parallel.For(0, headerTextline.Count, i =>
                    //{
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
                    for (int i = 0; i < headerTextline.Count; i++)
                    {
                        //if (headerTextline[i].ToLower().Contains("due date") || headerTextline[i].ToLower().Contains("date due"))
                        //    dueDate = ExtractDates(headerTextline[i]);
                        //else if (headerTextline[i].ToLower().Contains("date") || headerTextline[i].ToLower().Contains("invoice date") || headerTextline[i].ToLower().Contains("date of invoice"))
                        //    Date = ExtractDates(headerTextline[i]);
                        //else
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
                            //string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //if (headerTextline[i].Contains("\n"))
                            //{
                            //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                            //    Amount = Word[1];
                            //}
                            //else
                            //{
                            //    var data = headerTextline[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                            //    Amount = data[data.Count - 1];
                            //}
                            //if (Amount.Contains("$"))
                            //{
                            //    Amount = Amount.Replace("$", "");
                            //}
                        }
                        else if (headerTextlineForVendor[i].ToLower().Contains("balance due"))
                        {
                            var data = headerTextline[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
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
                        //else if (headerTextline[i].ToLower().Contains("invoice#"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice #:"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice #"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice:"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice-"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no:"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no:"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no-"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no-"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("nvoice no."))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "nvoice no."), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number."))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number."), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number:"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number:"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number#"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number#"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number-"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number-"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num."))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num."), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num:"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num:"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num#"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num#"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num-"))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num-"), "[^a-zA-Z0-9 ]+", "");
                        //}
                        else if (headerTextline[i].ToLower().Contains("po location") || headerTextline[i].ToLower().Contains("p/o number"))
                        {
                            string[] Word = headerTextline[i + 1].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            if (string.IsNullOrEmpty(PoNo))
                                PoNo = Word[0];
                        }
                        else if (headerTextline[i].ToLower().Contains("p.o. number:"))
                        {
                            string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            if (string.IsNullOrEmpty(PoNo))
                                PoNo = GetNextElement(Word, "Number:");
                        }
                    }
                    //});
                    decimal totalAmount = 0;
                    try
                    {
                        totalAmount = decimal.Parse(Amount);
                    }
                    catch
                    {
                        totalAmount = 0;
                    }
                    ProcessBillViewModel processBillViewModel = new ProcessBillViewModel();
                    processBillViewModel.VendorName = VendorName;
                    processBillViewModel.InvoiceNo = invoiceNo;
                    processBillViewModel.InvoiceDate = Date;
                    processBillViewModel.DueDate = dueDate;
                    processBillViewModel.PoNo = PoNo;
                    processBillViewModel.Total = totalAmount;
                    processBillViewModel.ImageName = Convert.ToString(imageName);
                    processBillViewModel.OriginalFileName = invoice.FileName;
                    processBillViewModels.Add(processBillViewModel);
                }
                string requestBody = JsonConvert.SerializeObject(processBillViewModels, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Bills/ProcessBillsSave", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    if (processBillViewModels.Any())
                        processBillViewModels.FirstOrDefault().BillNo = Convert.ToInt64(response.Data);
                    response.Data = processBillViewModels;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - Biils Upload(Bill)  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Extracts and parses the due date from a bill's header text.
        /// </summary>
        /// <param name="headerText">
        /// A string containing the header text from which the due date will be extracted.
        /// </param>
        /// <returns>
        /// A <see cref="DateTime?"/> representing the due date extracted from the header text.
        /// If no valid due date is found, returns <c>null</c>.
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

        /// <summary>
        /// Applies preprocessing steps to the given image to prepare it for further processing.
        /// </summary>
        /// <param name="image">
        /// A <see cref="Bitmap"/> object representing the image to be preprocessed.
        /// </param>
        /// <returns>
        /// A <see cref="Bitmap"/> object representing the preprocessed image.
        /// The preprocessing steps typically include converting the image to grayscale and applying a threshold.
        /// </returns>
        /// <remarks>
        /// This method performs the following preprocessing steps on the input image:
        /// <list type="bullet">
        ///     <item><description>Converts the image to grayscale using the <see cref="Grayscale"/> method.</description></item>
        ///     <item><description>Applies a threshold to the grayscale image using the <see cref="Threshold"/> method.</description></item>
        /// </list>
        /// The grayscale conversion helps in reducing the complexity of the image data by removing color information, which can be useful for many image processing tasks.
        /// The thresholding step further simplifies the image by converting it to a binary format, where pixels are either black or white based on the threshold value.
        /// You can modify or add more preprocessing steps based on specific requirements for your application.
        /// </remarks>
        private Bitmap PreprocessImage(Bitmap image)
        {
            // Example preprocessing steps (you can modify or add more steps based on your needs)
            var grayscaleImage = Grayscale(image);
            var thresholdedImage = Threshold(grayscaleImage);

            return thresholdedImage;
        }

        /// <summary>
        /// Converts the given image to grayscale by applying a weighted average to each pixel's color values.
        /// </summary>
        /// <param name="image">
        /// A <see cref="Bitmap"/> object representing the image to be converted to grayscale.
        /// </param>
        /// <returns>
        /// A <see cref="Bitmap"/> object representing the grayscale version of the input image.
        /// </returns>
        /// <remarks>
        /// This method processes each pixel of the input image and calculates the grayscale value using the following formula:
        /// <code>
        /// grayValue = (pixel.R * 0.3 + pixel.G * 0.59 + pixel.B * 0.11);
        /// </code>
        /// where <c>pixel.R</c>, <c>pixel.G</c>, and <c>pixel.B</c> are the red, green, and blue color components of the pixel, respectively.
        /// The resulting <c>grayValue</c> is used to create a new <see cref="Color"/> object where the red, green, and blue components are all set to the same grayscale value.
        /// This method is useful for reducing the complexity of the image by removing color information and highlighting intensity differences.
        /// </remarks>
        private Bitmap Grayscale(Bitmap image)
        {
            Bitmap grayscaleImage = new Bitmap(image.Width, image.Height);

            for (int x = 0; x < image.Width; x++)
            {
                for (int y = 0; y < image.Height; y++)
                {
                    System.Drawing.Color pixel = image.GetPixel(x, y);
                    int grayValue = (int)(pixel.R * 0.3 + pixel.G * 0.59 + pixel.B * 0.11);
                    System.Drawing.Color grayColor = System.Drawing.Color.FromArgb(grayValue, grayValue, grayValue);
                    grayscaleImage.SetPixel(x, y, grayColor);
                }
            }

            return grayscaleImage;
        }

        /// <summary>
        /// Applies a threshold filter to the given grayscale image, converting it to a binary image.
        /// </summary>
        /// <param name="image">
        /// A <see cref="Bitmap"/> object representing the grayscale image to be thresholded.
        /// </param>
        /// <returns>
        /// A <see cref="Bitmap"/> object representing the binary (black and white) version of the input image.
        /// </returns>
        /// <remarks>
        /// This method processes each pixel of the input image and applies a threshold filter to convert it to a binary image.
        /// Pixels with an intensity value greater than the specified threshold (in this case, 100) are set to white, while pixels with
        /// an intensity value less than or equal to the threshold are set to black. The threshold value can be adjusted as needed.
        ///
        /// The threshold value is hardcoded in this example, but it could be parameterized if dynamic adjustments are required.
        /// This method is commonly used for image binarization, which is a technique for simplifying images by reducing them to two colors.
        /// </remarks>
        private Bitmap Threshold(Bitmap image)
        {
            Bitmap thresholdedImage = new Bitmap(image.Width, image.Height);

            for (int x = 0; x < image.Width; x++)
            {
                for (int y = 0; y < image.Height; y++)
                {
                    System.Drawing.Color pixel = image.GetPixel(x, y);
                    int thresholdValue = 100; // Adjust threshold value as needed
                    System.Drawing.Color newColor = (pixel.R > thresholdValue) ? System.Drawing.Color.White : System.Drawing.Color.Black;
                    thresholdedImage.SetPixel(x, y, newColor);
                }
            }

            return thresholdedImage;
        }

        /// <summary>
        /// Creates a bill by extracting OCR data from the specified invoice file and populating a <see cref="PurchaseOrderInvoiceViewModel"/>.
        /// </summary>
        /// <param name="fileName">The name of the invoice file to process.</param>
        /// <param name="vendorName">The name of the vendor associated with the invoice.</param>
        /// <returns>An <see cref="IActionResult"/> that returns the result of the bill creation process.</returns>
        /// <remarks>
        /// The method first attempts to retrieve OCR data for the vendor's invoice from an external API.
        /// If successful, it processes the invoice image using Tesseract OCR to extract specific fields like VendorName, PurchaseOrderId, InvoiceDate, DueDate, etc.
        /// If the API call fails or returns no data, the method falls back to extracting data directly from the image using Tesseract OCR and processes the extracted text to identify key invoice fields.
        /// </remarks>
        /// <exception cref="Exception">Thrown when an error occurs during the bill creation process.</exception>
        public async Task<IActionResult> CreateBill(string fileName, string vendorName, long billNo)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //if (invoices != null && invoices.BillInvoiceListViewModel.Count > 0)
                //    vendorName = invoices.BillInvoiceListViewModel.FirstOrDefault(p => p.FileName == fileName).VendorName;

                var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                var ImagePath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));


                #region New Code For Atatchement Saving
                var AttachmentsaveFilePath = Path.Combine(folderPath, string.Format("{0}.{1}", fileName, "pdf"));
                string attachmentBase64 = string.Empty;
                // Check if the file exists
                if (System.IO.File.Exists(AttachmentsaveFilePath))
                {
                    // Read the file content into a byte array
                    byte[] attchfileBytes = System.IO.File.ReadAllBytes(AttachmentsaveFilePath);
                    attachmentBase64 = Convert.ToBase64String(attchfileBytes); // Convert the byte array to a Base64 string
                }
                #endregion

                var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");
                PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = new PurchaseOrderInvoiceViewModel();
                purchaseOrderInvoiceViewModel.InvoiceFullPath = Path.Combine(folderPath, $"{fileName}.jpg");
                purchaseOrderInvoiceViewModel.InvoiceFileName = fileName;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/GetVendorInvoiceOcrData?vendorName=" + vendorName, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    purchaseOrderInvoiceViewModel = JsonConvert.DeserializeObject<PurchaseOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    purchaseOrderInvoiceViewModel.IsVendorExist = true;
                    purchaseOrderInvoiceViewModel.InvoiceFileName = fileName;
                    //if (purchaseOrderInvoiceViewModel != null && purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels.Count() > 0)
                    //{
                    //    using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                    //    {
                    //        string height;
                    //        string width;
                    //        engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                    //        using (var img = Pix.LoadFromFile(Path.Combine(ImagePath, $"{fileName}.jpg")))
                    //        {
                    //            using (var page = engine.Process(img))
                    //            {
                    //                using (var pageIterator = page.GetIterator())
                    //                {
                    //                    height = page.RegionOfInterest.Height / 3.125 + "px";
                    //                    width = page.RegionOfInterest.Width / 3.125 + "px";

                    //                    pageIterator.Begin();

                    //                    do
                    //                    {
                    //                        if (pageIterator.TryGetBoundingBox(PageIteratorLevel.Word, out var wordBoundingBox))
                    //                        {
                    //                            var wordText = pageIterator.GetText(PageIteratorLevel.Word);
                    //                            var left = wordBoundingBox.X1 / 3.125;
                    //                            decimal top = Convert.ToDecimal(wordBoundingBox.Y1 / 3.125);

                    //                            decimal minLeft = Convert.ToDecimal(left - 5);
                    //                            decimal maxLeft = Convert.ToDecimal(left + 5);
                    //                            decimal minTop = Convert.ToDecimal(top - 5);
                    //                            decimal maxTop = Convert.ToDecimal(top + 5);

                    //                            foreach (var item in purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels)
                    //                            {
                    //                                var lst = item.ChildInvoiceOcr.Where(p => (p.Left >= minLeft && p.Left <= maxLeft) && (p.Top >= minTop && p.Top <= maxTop)).FirstOrDefault();
                    //                                if (lst != null)
                    //                                {
                    //                                    if (item.DestinationField == "VendorName")
                    //                                    {
                    //                                        if (purchaseOrderInvoiceViewModel.VendorName != null)
                    //                                            purchaseOrderInvoiceViewModel.VendorName = purchaseOrderInvoiceViewModel.VendorName.Trim() + " " + wordText.Trim();
                    //                                        else
                    //                                            purchaseOrderInvoiceViewModel.VendorName = wordText.Trim();
                    //                                    }
                    //                                    else if (item.DestinationField == "PurchaseOrderId")
                    //                                    {
                    //                                        if (purchaseOrderInvoiceViewModel.PurchaseOrderNo != null)
                    //                                            purchaseOrderInvoiceViewModel.PurchaseOrderNo = purchaseOrderInvoiceViewModel.PurchaseOrderNo.Trim() + " " + wordText.Trim();
                    //                                        else
                    //                                            purchaseOrderInvoiceViewModel.PurchaseOrderNo = wordText.Trim();
                    //                                    }
                    //                                    else if (item.DestinationField == "InvoiceDate")
                    //                                    {
                    //                                        DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                    //                                        purchaseOrderInvoiceViewModel.InvoiceDate = result;
                    //                                    }
                    //                                    else if (item.DestinationField == "DueDate")
                    //                                    {
                    //                                        DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                    //                                        purchaseOrderInvoiceViewModel.DueDate = result;
                    //                                    }
                    //                                    else if (item.DestinationField == "BillingAddress")
                    //                                    {
                    //                                        if (purchaseOrderInvoiceViewModel.BillingAddress != null)
                    //                                            purchaseOrderInvoiceViewModel.BillingAddress = purchaseOrderInvoiceViewModel.BillingAddress.Trim() + " " + wordText.Trim();
                    //                                        else
                    //                                            purchaseOrderInvoiceViewModel.BillingAddress = wordText.Trim();
                    //                                    }
                    //                                    else if (item.DestinationField == "InvoiceNo")
                    //                                    {
                    //                                        if (purchaseOrderInvoiceViewModel.InvoiceNo != null)
                    //                                            purchaseOrderInvoiceViewModel.InvoiceNo = purchaseOrderInvoiceViewModel.InvoiceNo.Trim() + " " + wordText.Trim();
                    //                                        else
                    //                                            purchaseOrderInvoiceViewModel.InvoiceNo = wordText.Trim();
                    //                                    }
                    //                                    else if (item.DestinationField == "Description")
                    //                                    {
                    //                                        if (purchaseOrderInvoiceViewModel.Description != null)
                    //                                            purchaseOrderInvoiceViewModel.Description = purchaseOrderInvoiceViewModel.Description.Trim() + " " + wordText.Trim();
                    //                                        else
                    //                                            purchaseOrderInvoiceViewModel.Description = wordText.Trim();
                    //                                    }
                    //                                    else if (item.DestinationField == "PaymentCycleId")
                    //                                    {
                    //                                        if (purchaseOrderInvoiceViewModel.PaymentCycleText != null)
                    //                                            purchaseOrderInvoiceViewModel.PaymentCycleText = purchaseOrderInvoiceViewModel.PaymentCycleText.Trim() + " " + wordText.Trim();
                    //                                        else
                    //                                            purchaseOrderInvoiceViewModel.PaymentCycleText = wordText.Trim();
                    //                                    }
                    //                                }
                    //                            }
                    //                        }
                    //                    } while (pageIterator.Next(PageIteratorLevel.Word));
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    string headerText = string.Empty;
                    string headerTextVendor = string.Empty;
                    string Date = string.Empty;
                    string dueDate = string.Empty;
                    string invoiceNo = string.Empty;
                    string terms = string.Empty;
                    string Amount = string.Empty;
                    string PoNo = string.Empty;

                    var pdfText = string.Empty;
                    var pdfTextVendor = string.Empty;

                    using (iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(Path.Combine(folderPath, string.Format("{0}.{1}", fileName, "pdf"))))
                    {
                        for (int page = 1; page <= reader.NumberOfPages; page++)
                        {
                            iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
                            pdfText += iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                        }
                    }

                    if (!System.IO.Directory.Exists(ImagePath))
                        System.IO.Directory.CreateDirectory(ImagePath);
                    var magickReadSettings = new MagickReadSettings
                    {
                        Density = new Density(300, 300),
                        AntiAlias = true,
                        FontFamily = "Arial",
                        ColorType = ColorType.TrueColor,
                        BackgroundColor = new MagickColor(255, 255, 255, 255),
                        UseMonochrome = true
                    };
                    string extenstion = "pdf";
                    var imageName = Guid.NewGuid();
                    using (MagickImageCollection images = new MagickImageCollection())
                    {
                        images.Read(Path.Combine(folderPath, string.Format("{0}.{1}", fileName, extenstion)), magickReadSettings);
                        int pageNumber = 1; // Start from page 1

                        foreach (MagickImage image in images)
                        {
                            // Generate a unique image path for each page
                            string crntImagePath = Path.Combine(ImagePath, $"{imageName}_Page{pageNumber}.jpg");

                            // Process the image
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

                            // Process the image with Tesseract
                            using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                            {
                                engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                                using (var inputStream = System.IO.File.OpenRead(crntImagePath))
                                {
                                    using (var skImage = SKBitmap.Decode(inputStream)) // Decode the image with SkiaSharp
                                    {
                                        // Convert SkiaSharp image to a memory stream
                                        using (var ms = new MemoryStream())
                                        {
                                            skImage.Encode(SKEncodedImageFormat.Jpeg, 100).SaveTo(ms);
                                            ms.Seek(0, SeekOrigin.Begin);

                                            // Load the image from the memory stream using Tesseract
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

                    headerText = pdfText.Substring(0, pdfText.Length);
                    headerText = headerText.Trim();

                    var headerTextline = headerText.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();

                    headerTextVendor = pdfTextVendor.Substring(0, pdfTextVendor.Length);
                    var headerTextlineForVendor = headerTextVendor.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                    headerTextlineForVendor.RemoveAll(string.IsNullOrWhiteSpace);

                    dueDate = Convert.ToString(GetDueDateFromBill(headerText));
                    if (string.IsNullOrWhiteSpace(dueDate))
                    {
                        if (string.IsNullOrWhiteSpace(dueDate))
                        {
                            dueDate = Convert.ToString(GetNextLineDueDateFromBill(headerText));
                        }
                        else if (string.IsNullOrWhiteSpace(dueDate))
                        {
                            dueDate = Convert.ToString(GetDueDateFromBill(headerTextVendor));
                        }
                    }
                    Date = Convert.ToString(GetInvoiceDateFromBill(headerText));
                    if (string.IsNullOrWhiteSpace(dueDate))
                    {
                        if (string.IsNullOrWhiteSpace(dueDate))
                            Date = Convert.ToString(GetNextLineInvoiceDateFromBill(headerText));
                        else if (string.IsNullOrWhiteSpace(dueDate))
                            Date = Convert.ToString(GetInvoiceDateFromBill(headerTextVendor));
                    }
                    invoiceNo = GetInvoiceNo(headerText);
                    if (invoiceNo == null)
                    {
                        invoiceNo = GetInvoiceNo(headerTextVendor);
                    }
                    for (int i = 0; i < headerTextlineForVendor.Count; i++)
                    {
                        //if (headerTextline[i].ToLower().Contains("due date") || headerTextline[i].ToLower().Contains("date due"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(dueDate))
                        //        dueDate = ExtractDateStr(headerTextline[i]);
                        //}
                        //else if (headerTextline[i].ToLower().Contains("date") || headerTextline[i].ToLower().Contains("invoice date") || headerTextline[i].ToLower().Contains("date of invoice"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(Date))
                        //        Date = ExtractDateStr(headerTextline[i]);
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice#"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice #:"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice #"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice:"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice-"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = GetNextElement(Word, "invoice no");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no:"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no:"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no-"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no-"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("nvoice no."))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "nvoice no."), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number."))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number."), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number:"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number:"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number#"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number#"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number-"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number-"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num."))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num."), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num:"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num:"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num#"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num#"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num-"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num-"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else 
                        if (headerTextline[i].ToLower().Contains("terms"))
                        {
                            if (headerTextline[i].Substring(5, headerTextline[i].Length - 5).Length < 50)
                                terms = headerTextline[i].Substring(5, headerTextline[i].Length - 5);
                        }
                        else if (headerTextline[i].ToLower().Contains("terms #"))
                        {
                            if (headerTextline[i].Substring(7, headerTextline[i].Length - 7).Length < 50)
                                terms = headerTextline[i].Substring(7, headerTextline[i].Length);
                        }
                        else if (headerTextline[i].ToLower().Contains("terms #:"))
                        {
                            if (headerTextline[i].Substring(8, headerTextline[i].Length - 8).Length < 50)
                                terms = headerTextline[i].Substring(8, headerTextline[i].Length);
                        }
                        else if (headerTextline[i].ToLower().Contains("terms no"))
                        {
                            if (headerTextline[i].Substring(8, headerTextline[i].Length - 8).Length < 50)
                                terms = headerTextline[i].Substring(8, headerTextline[i].Length);
                        }
                        else if (headerTextline[i].ToLower().Contains("terms no:"))
                        {
                            if (headerTextline[i].Substring(9, headerTextline[i].Length - 9).Length < 50)
                                terms = headerTextline[i].Substring(9, headerTextline[i].Length);
                        }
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
                            //string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //if (headerTextline[i].Contains("\n"))
                            //{
                            //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                            //    Amount = Word[1];
                            //}
                            //else
                            //{
                            //    var data = headerTextline[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                            //    Amount = data[data.Count - 1];
                            //}
                            //if (Amount.Contains("$"))
                            //{
                            //    Amount = Amount.Replace("$", "");
                            //}
                        }
                        else if (headerTextlineForVendor[i].ToLower().Contains("balance due"))
                        {
                            var data = headerTextline[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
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
                        else if (headerTextline[i].ToLower().Contains("p.o. number:"))
                        {
                            string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            if (string.IsNullOrEmpty(PoNo))
                                PoNo = GetNextElement(Word, "Number:");
                        }
                    }

                    string VendorName = string.Empty;
                    string billingAddress = string.Empty;

                    if (headerTextlineForVendor != null && headerTextlineForVendor.Count > 0)
                    {
                        VendorName = Regex.Replace(headerTextlineForVendor[0], "[^a-zA-Z0-9 ,.]+", "");
                    }
                    if (headerTextline != null && headerTextline.Count > 0)
                    {
                        //VendorName = Regex.Replace(headerTextline[0], "[^a-zA-Z0-9 ,.]+", "");
                        if (!string.IsNullOrEmpty(Convert.ToString(headerTextline[1])))
                        {
                            billingAddress = string.Join(billingAddress, " ", headerTextline[1]);
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(headerTextline[2])))
                        {
                            billingAddress = string.Join(billingAddress, " ", headerTextline[2]);
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(headerTextline[3])))
                        {
                            billingAddress = string.Join(billingAddress, " ", headerTextline[3]);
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

                    purchaseOrderInvoiceViewModel.VendorName = VendorName;
                    if (string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.BillingAddress))
                        purchaseOrderInvoiceViewModel.BillingAddress = billingAddress;
                    purchaseOrderInvoiceViewModel.GrandTotal = totalAmount;
                    purchaseOrderInvoiceViewModel.IsPopulated = true;
                    purchaseOrderInvoiceViewModel.PurchaseOrderNo = PoNo;
                    purchaseOrderInvoiceViewModel.InvoiceDate = string.IsNullOrEmpty(Date) ? DateTime.Now : DateTime.Parse(Date);
                    purchaseOrderInvoiceViewModel.DueDate = string.IsNullOrEmpty(dueDate) ? DateTime.Now : DateTime.Parse(dueDate);
                    purchaseOrderInvoiceViewModel.InvoiceNo = invoiceNo;
                    if (!string.IsNullOrEmpty(terms))
                    {
                        var ocrPaymentTermId = purchaseOrderInvoiceViewModel.ListOfPaymentCycle.FirstOrDefault(s => s.Text.ToLower() == terms.ToLower().Trim());
                        if (ocrPaymentTermId != null)
                        {
                            purchaseOrderInvoiceViewModel.PaymentCycleId = Guid.Parse(ocrPaymentTermId.Value);
                        }
                    }
                    //}
                }
                else
                {
                    purchaseOrderInvoiceViewModel.IsVendorExist = false;
                    string headerText = string.Empty;
                    string headerTextVendor = string.Empty;
                    string Date = string.Empty;
                    string dueDate = string.Empty;
                    string invoiceNo = string.Empty;
                    string terms = string.Empty;
                    string Amount = string.Empty;
                    string PoNo = string.Empty;

                    var pdfText = string.Empty;
                    var pdfTextVendor = string.Empty;

                    using (iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(Path.Combine(folderPath, string.Format("{0}.{1}", fileName, "pdf"))))
                    {
                        for (int page = 1; page <= reader.NumberOfPages; page++)
                        {
                            iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
                            pdfText += iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                        }
                    }

                    if (!System.IO.Directory.Exists(ImagePath))
                        System.IO.Directory.CreateDirectory(ImagePath);
                    var magickReadSettings = new MagickReadSettings
                    {
                        Density = new Density(300, 300),
                        AntiAlias = true,
                        FontFamily = "Arial",
                        ColorType = ColorType.TrueColor,
                        BackgroundColor = new MagickColor(255, 255, 255, 255),
                        UseMonochrome = true
                    };
                    string extenstion = "pdf";
                    var imageName = Guid.NewGuid();
                    using (MagickImageCollection images = new MagickImageCollection())
                    {
                        images.Read(Path.Combine(folderPath, string.Format("{0}.{1}", fileName, extenstion)), magickReadSettings);
                        int pageNumber = 1; // Start from page 1

                        foreach (MagickImage image in images)
                        {
                            // Generate a unique image path for each page
                            string crntImagePath = Path.Combine(ImagePath, $"{imageName}_Page{pageNumber}.jpg");

                            // Process the image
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

                            // Process the image with Tesseract
                            using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                            {
                                engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                                using (var inputStream = System.IO.File.OpenRead(crntImagePath))
                                {
                                    using (var skImage = SKBitmap.Decode(inputStream)) // Decode the image with SkiaSharp
                                    {
                                        // Convert SkiaSharp image to a memory stream
                                        using (var ms = new MemoryStream())
                                        {
                                            skImage.Encode(SKEncodedImageFormat.Jpeg, 100).SaveTo(ms);
                                            ms.Seek(0, SeekOrigin.Begin);

                                            // Load the image from the memory stream using Tesseract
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

                    headerText = pdfText.Substring(0, pdfText.Length);
                    headerText = headerText.Trim();
                    var headerTextline = headerText.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();

                    headerTextVendor = pdfTextVendor.Substring(0, pdfTextVendor.Length);
                    var headerTextlineForVendor = headerTextVendor.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                    headerTextlineForVendor.RemoveAll(string.IsNullOrWhiteSpace);
                    dueDate = Convert.ToString(GetDueDateFromBill(headerText));
                    if (string.IsNullOrWhiteSpace(dueDate))
                    {
                        if (string.IsNullOrWhiteSpace(dueDate))
                        {
                            dueDate = Convert.ToString(GetNextLineDueDateFromBill(headerText));
                        }
                        else if (string.IsNullOrWhiteSpace(dueDate))
                        {
                            dueDate = Convert.ToString(GetDueDateFromBill(headerTextVendor));
                        }
                    }
                    Date = Convert.ToString(GetInvoiceDateFromBill(headerText));
                    if (string.IsNullOrWhiteSpace(dueDate))
                    {
                        if (string.IsNullOrWhiteSpace(dueDate))
                            Date = Convert.ToString(GetNextLineInvoiceDateFromBill(headerText));
                        else if (string.IsNullOrWhiteSpace(dueDate))
                            Date = Convert.ToString(GetInvoiceDateFromBill(headerTextVendor));
                    }
                    invoiceNo = GetInvoiceNo(headerText);
                    if (invoiceNo == null)
                    {
                        invoiceNo = GetInvoiceNo(headerTextVendor);
                    }
                    for (int i = 0; i < headerTextlineForVendor.Count; i++)
                    {
                        //if (headerTextline[i].ToLower().Contains("due date") || headerTextline[i].ToLower().Contains("date due"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(dueDate))
                        //        dueDate = ExtractDateStr(headerTextline[i]);
                        //}
                        //else if (headerTextline[i].ToLower().Contains("date") || headerTextline[i].ToLower().Contains("invoice date") || headerTextline[i].ToLower().Contains("date of invoice"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(Date))
                        //        Date = ExtractDateStr(headerTextline[i]);
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice#"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice #:"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice #"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice:"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice-"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = GetNextElement(Word, "invoice no");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no:"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no:"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice no-"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no-"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("nvoice no."))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "nvoice no."), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number."))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number."), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number:"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number:"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number#"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number#"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice number-"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number-"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num."))
                        //{
                        //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //    if (string.IsNullOrEmpty(invoiceNo))
                        //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num."), "[^a-zA-Z0-9 ]+", "");
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num:"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num:"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num#"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num#"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else if (headerTextline[i].ToLower().Contains("invoice num-"))
                        //{
                        //    if (string.IsNullOrWhiteSpace(invoiceNo))
                        //    {
                        //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        //        if (string.IsNullOrEmpty(invoiceNo))
                        //            invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num-"), "[^a-zA-Z0-9 ]+", "");
                        //    }
                        //}
                        //else 
                        if (headerTextlineForVendor[i].ToLower().Contains("terms"))
                        {
                            if (headerTextlineForVendor[i].Substring(5, headerTextlineForVendor[i].Length - 5).Length < 50)
                                terms = headerTextlineForVendor[i].Substring(5, headerTextlineForVendor[i].Length - 5);
                        }
                        else if (headerTextlineForVendor[i].ToLower().Contains("terms #"))
                        {
                            if (headerTextlineForVendor[i].Substring(7, headerTextlineForVendor[i].Length - 7).Length < 50)
                                terms = headerTextlineForVendor[i].Substring(7, headerTextlineForVendor[i].Length);
                        }
                        else if (headerTextlineForVendor[i].ToLower().Contains("terms #:"))
                        {
                            if (headerTextlineForVendor[i].Substring(8, headerTextlineForVendor[i].Length - 8).Length < 50)
                                terms = headerTextlineForVendor[i].Substring(8, headerTextlineForVendor[i].Length);
                        }
                        else if (headerTextlineForVendor[i].ToLower().Contains("terms no"))
                        {
                            if (headerTextlineForVendor[i].Substring(8, headerTextlineForVendor[i].Length - 8).Length < 50)
                                terms = headerTextlineForVendor[i].Substring(8, headerTextlineForVendor[i].Length);
                        }
                        else if (headerTextlineForVendor[i].ToLower().Contains("terms no:"))
                        {
                            if (headerTextlineForVendor[i].Substring(9, headerTextlineForVendor[i].Length - 9).Length < 50)
                                terms = headerTextlineForVendor[i].Substring(9, headerTextlineForVendor[i].Length);
                        }
                        else if (headerTextlineForVendor[i].ToLower().Contains("total due"))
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
                            //string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //if (headerTextline[i].Contains("\n"))
                            //{
                            //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                            //    Amount = Word[1];
                            //}
                            //else
                            //{
                            //    var data = headerTextline[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                            //    Amount = data[data.Count - 1];
                            //}
                            //if (Amount.Contains("$"))
                            //{
                            //    Amount = Amount.Replace("$", "");
                            //}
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
                        else if (headerTextlineForVendor[i].ToLower().Contains("p.o. number:"))
                        {
                            string[] Word = headerTextlineForVendor[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            if (string.IsNullOrEmpty(PoNo))
                                PoNo = GetNextElement(Word, "Number:");
                        }
                    }

                    string VendorName = string.Empty;
                    string billingAddress = string.Empty;

                    if (headerTextlineForVendor != null && headerTextlineForVendor.Count > 0)
                    {
                        VendorName = Regex.Replace(headerTextlineForVendor[0], "[^a-zA-Z0-9 ,.]+", "");
                    }
                    if (headerTextline != null && headerTextline.Count > 0)
                    {
                        //VendorName = Regex.Replace(headerTextline[0], "[^a-zA-Z0-9 ,.]+", "");
                        if (!string.IsNullOrEmpty(Convert.ToString(headerTextline[1])))
                        {
                            billingAddress = string.Join(billingAddress, " ", headerTextline[1]);
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(headerTextline[2])))
                        {
                            billingAddress = string.Join(billingAddress, " ", headerTextline[2]);
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(headerTextline[3])))
                        {
                            billingAddress = string.Join(billingAddress, " ", headerTextline[3]);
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
                    purchaseOrderInvoiceViewModel.VendorName = VendorName;
                    if (string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.BillingAddress))
                        purchaseOrderInvoiceViewModel.BillingAddress = billingAddress;
                    purchaseOrderInvoiceViewModel.GrandTotal = totalAmount;
                    purchaseOrderInvoiceViewModel.IsPopulated = true;
                    purchaseOrderInvoiceViewModel.PurchaseOrderNo = PoNo;
                    purchaseOrderInvoiceViewModel.InvoiceDate = string.IsNullOrEmpty(Date) ? DateTime.Now : DateTime.Parse(Date);
                    purchaseOrderInvoiceViewModel.DueDate = string.IsNullOrEmpty(dueDate) ? DateTime.Now : DateTime.Parse(dueDate);
                    purchaseOrderInvoiceViewModel.InvoiceNo = invoiceNo;

                    if (!string.IsNullOrEmpty(terms))
                    {
                        var ocrPaymentTermId = purchaseOrderInvoiceViewModel.ListOfPaymentCycle.FirstOrDefault(s => s.Text.ToLower() == terms.ToLower().Trim());
                        if (ocrPaymentTermId != null)
                        {
                            purchaseOrderInvoiceViewModel.PaymentCycleId = Guid.Parse(ocrPaymentTermId.Value);
                        }
                    }
                }

                foreach (var item in purchaseOrderInvoiceViewModel.ListOfPurchaseNo)
                {
                    if (purchaseOrderInvoiceViewModel.PurchaseOrderNo != null)
                    {
                        if (item.Text.Trim() == purchaseOrderInvoiceViewModel.PurchaseOrderNo.Trim())
                        {
                            item.Selected = true;
                            purchaseOrderInvoiceViewModel.PurchaseOrderId = Guid.Parse(item.Value);
                        }
                    }
                }
                var pdfPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));

                List<HighlightTextViewModel> highlightTextViewModels = new List<HighlightTextViewModel>();
                string[] words;
                if (!string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.VendorName))
                {
                    words = purchaseOrderInvoiceViewModel.VendorName.Trim().Split(' ');
                    foreach (var word in words)
                    {
                        highlightTextViewModels.Add(new HighlightTextViewModel
                        {
                            MainWord = word,
                        });
                    }
                }
                if (!string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.BillingAddress))
                {
                    words = purchaseOrderInvoiceViewModel.BillingAddress.Trim().Split(' ');
                    foreach (var word in words)
                    {
                        highlightTextViewModels.Add(new HighlightTextViewModel
                        {
                            MainWord = word,
                        });
                    }
                }
                if (purchaseOrderInvoiceViewModel.GrandTotal > 0)
                {
                    highlightTextViewModels.Add(new HighlightTextViewModel
                    {
                        MainWord = Convert.ToString(purchaseOrderInvoiceViewModel.GrandTotal),
                        IsFirstWord = false
                    });
                }
                if (!string.IsNullOrWhiteSpace(Convert.ToString(purchaseOrderInvoiceViewModel.InvoiceDate)))
                {
                    highlightTextViewModels.Add(new HighlightTextViewModel
                    {
                        MainWord = purchaseOrderInvoiceViewModel.InvoiceDate.ToString("MM/dd/yyyy"),
                    });
                }
                if (!string.IsNullOrWhiteSpace(Convert.ToString(purchaseOrderInvoiceViewModel.DueDate)))
                {
                    highlightTextViewModels.Add(new HighlightTextViewModel
                    {
                        MainWord = purchaseOrderInvoiceViewModel.DueDate.ToString("MM/dd/yyyy")
                    });
                }
                if (!string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.InvoiceNo))
                {
                    words = purchaseOrderInvoiceViewModel.InvoiceNo.Trim().Split(' ');
                    foreach (var word in words)
                    {
                        highlightTextViewModels.Add(new HighlightTextViewModel
                        {
                            MainWord = word,
                        });
                    }
                }


                List<string> textsToHighlight = new List<string>();

                if (!string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.VendorName))
                    textsToHighlight.Add(purchaseOrderInvoiceViewModel.VendorName);
                if (!string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.BillingAddress))
                    textsToHighlight.Add(purchaseOrderInvoiceViewModel.BillingAddress);
                if (purchaseOrderInvoiceViewModel.GrandTotal > 0)
                    textsToHighlight.Add(Convert.ToString(purchaseOrderInvoiceViewModel.GrandTotal));
                if (!string.IsNullOrWhiteSpace(Convert.ToString(purchaseOrderInvoiceViewModel.InvoiceDate)))
                    textsToHighlight.Add(Convert.ToString(purchaseOrderInvoiceViewModel.InvoiceDate));
                if (!string.IsNullOrWhiteSpace(Convert.ToString(purchaseOrderInvoiceViewModel.DueDate)))
                    textsToHighlight.Add(Convert.ToString(purchaseOrderInvoiceViewModel.DueDate));
                if (!string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.InvoiceNo))
                    textsToHighlight.Add(purchaseOrderInvoiceViewModel.InvoiceNo);



                //var highlightFile = HighlightTextInPDF(Path.Combine(pdfPath, $"{fileName}.pdf"), textsToHighlight);
                var highlightFile = HighlightTextInPDF(Path.Combine(pdfPath, $"{fileName}.pdf"), highlightTextViewModels);
                if (highlightFile != null && highlightFile.Length > 0)
                {
                    fileName = Guid.NewGuid().ToString();
                    System.IO.File.WriteAllBytes(Path.Combine(pdfPath, $"{fileName}.pdf"), highlightFile);
                    purchaseOrderInvoiceViewModel.InvoiceFullPath = Path.Combine(pdfPath, $"{fileName}.pdf");
                }
               
                //purchaseOrderInvoiceViewModel.InvoiceFullPath = Path.Combine(pdfPath, $"{fileName}.pdf");/* ConvertFileToBase64(Path.Combine(folderPath, $"{fileName}.jpg"));*/
                purchaseOrderInvoiceViewModel.BillNo = billNo;
                purchaseOrderInvoiceViewModel.BillFrequency = true;

                if (!string.IsNullOrEmpty(attachmentBase64))
                {
                    purchaseOrderInvoiceViewModel.AttchementBase64 = attachmentBase64;
                }
                

                return View(purchaseOrderInvoiceViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Bills - CreateBill  {ex.Message}");
                return View(new PurchaseOrderInvoiceViewModel());
            }
        }

        private byte[] HighlightTextInPDF(string filePath, List<HighlightTextViewModel> textsToHighlight)
        {
            try
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    // Step 1: Extract text positions using PdfPig
                    List<TextPosition> textPositions = ExtractTextPositions(filePath, textsToHighlight);
                    XPen borderPen = new XPen(XColors.LightGreen, 1); // Increase pen width for better visibility
                    XBrush fillBrush = new XSolidBrush(XColor.FromArgb(50, 144, 238, 144));
                    double cornerRadius = 5; // Set a corner radius for rounded rectangles
                                             // Step 2: Open the PDF with PdfSharp and highlight text
                    using (PdfSharp.Pdf.PdfDocument document = PdfSharp.Pdf.IO.PdfReader.Open(filePath, PdfDocumentOpenMode.Modify))
                    {
                        foreach (var position in textPositions)
                        {
                            PdfSharp.Pdf.PdfPage page = document.Pages[position.PageNumber - 1];
                            using (XGraphics gfx = XGraphics.FromPdfPage(page))
                            {
                                // Adjust Y coordinate for highlighting
                                double adjustedY = page.Height - position.Y - position.Height; // Invert Y position

                                // Create a path for the rounded rectangle
                                var path = new XGraphicsPath();
                                path.AddRoundedRectangle(position.X, adjustedY, position.Width, position.Height, cornerRadius, cornerRadius);
                                gfx.DrawPath(fillBrush, path);

                                // Draw the border rounded rectangle
                                gfx.DrawPath(borderPen, path);
                            }
                        }

                        // Save the document directly to memory
                        document.Save(memoryStream, false);
                    }
                    return memoryStream.ToArray();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private List<TextPosition> ExtractTextPositions(string filePath, List<HighlightTextViewModel> textsToHighlight)
        {
            try
            {
                List<TextPosition> positions = new List<TextPosition>();

                using (PdfDocument document = PdfDocument.Open(filePath))
                {
                    foreach (var page in document.GetPages())
                    {
                        foreach (var text in textsToHighlight)
                        {
                            string normalizedText = text.MainWord.Replace(",", "");
                            normalizedText = normalizedText.Replace("$", "");
                            foreach (var word in page.GetWords())
                            {
                                string normalizedWord = word.Text.Replace(",", "");
                                normalizedWord = normalizedWord.Replace("$", "");

                                //DateTime parsedDate = DateTime.ParseExact(normalizedWord, "MM/dd/yy", null);
                                //string formattedDate = parsedDate.ToString("MM/dd/yyyy");
                                //if (!string.IsNullOrWhiteSpace(formattedDate))
                                //{
                                //    normalizedText = formattedDate;
                                //}
                                try
                                {
                                    normalizedWord = DateTime.ParseExact(normalizedWord, "MM/dd/yy", null).ToString("MM/dd/yyyy");
                                }
                                catch
                                {

                                }

                                if (normalizedText.Contains(normalizedWord))
                                {
                                    if (text.IsFirstWord)
                                    {
                                        positions.Add(new TextPosition(page.Number,
                                        word.BoundingBox.Left,
                                        word.BoundingBox.Bottom,
                                        word.BoundingBox.Width,
                                        word.BoundingBox.Height,
                                        text.MainWord));
                                        break;
                                    }
                                    else
                                    {
                                        positions.RemoveAll(p => p.Word.Equals(text.MainWord, StringComparison.OrdinalIgnoreCase));
                                        positions.Add(new TextPosition(page.Number,
                                       word.BoundingBox.Left,
                                       word.BoundingBox.Bottom,
                                       word.BoundingBox.Width,
                                       word.BoundingBox.Height,
                                       text.MainWord));
                                    }
                                }

                            }
                        }
                    }
                }

                return positions;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        private string ConvertFileToBase64(string filePath)
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            string base64String = Convert.ToBase64String(fileBytes);
            return base64String;
        }

        public IActionResult GetInvoicePDF(string filePath)
        {
            // Ensure the file exists
            if (System.IO.File.Exists(filePath))
            {
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                System.IO.File.Delete(filePath);
                return File(fileBytes, "application/pdf");
            }
            else
            {
                return NoContent();
            }
        }


        /// <summary>
        /// Retrieves a list of bills and returns the corresponding view.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> that renders the "Bills" view with the list of invoices.</returns>
        /// <remarks>
        /// This method attempts to retrieve a list of bills using a <see cref="BillInvoiceListViewModelData"/> object. 
        /// If the data retrieval is successful, it returns the "Bills" view populated with the invoices.
        /// If an error occurs or if the invoices object is null, it returns the "Bills" view with an empty <see cref="BillInvoiceListViewModelData"/>.
        /// </remarks>
        /// <exception cref="Exception">Thrown if an error occurs during the retrieval of bills.</exception>
        public IActionResult BillsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var invoices = new BillInvoiceListViewModelData();
                if (invoices != null)
                    return View("Bills", invoices);
                else
                    return View("Bills", new BillInvoiceListViewModelData());
            }
            catch (Exception)
            {
                return View("Bills", new BillInvoiceListViewModelData());
            }
        }

        /// <summary>
        /// Extracts a date from the specified text using a regular expression pattern.
        /// </summary>
        /// <param name="text">The text from which to extract the date.</param>
        /// <returns>
        /// A <see cref="DateTime"/> value representing the extracted date if a valid date is found; otherwise, <c>null</c>.
        /// </returns>
        /// <remarks>
        /// This method uses a regular expression pattern to search for dates in the "MM/dd/yyyy" format within the provided text.
        /// If a matching date is found, it attempts to parse the date. If parsing is successful, the method returns the <see cref="DateTime"/> value.
        /// If no valid date is found, the method returns <c>null</c>.
        /// </remarks>
        public DateTime? ExtractDates(string text)
        {
            string pattern = @"\b\d{2}/\d{2}/\d{4}\b";

            MatchCollection matches = Regex.Matches(text, pattern);

            foreach (Match match in matches)
            {
                if (DateTime.TryParseExact(match.Value, "MM/dd/yyyy", null, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }
            }
            return null;
        }

        /// <summary>
        /// Extracts the first decimal number found in the specified text.
        /// </summary>
        /// <param name="text">The text from which to extract the decimal number.</param>
        /// <returns>
        /// A <see cref="decimal"/> value representing the first extracted decimal number if a valid decimal is found; otherwise, <c>0</c>.
        /// </returns>
        /// <remarks>
        /// This method uses a regular expression pattern to search for decimal numbers within the provided text.
        /// If a matching decimal number is found, it attempts to parse the number. If parsing is successful, the method returns the <see cref="decimal"/> value.
        /// If no valid decimal number is found, the method returns <c>0</c>.
        /// </remarks>
        public decimal ExtractDecimal(string text)
        {
            string pattern = @"\d+\.\d+";

            MatchCollection matches = Regex.Matches(text, pattern);

            foreach (Match match in matches)
            {
                if (decimal.TryParse(match.Value, out decimal number))
                {
                    return number;
                }
            }
            return 0;
        }

        /// <summary>
        /// Retrieves the next element in an array after the specified target element.
        /// </summary>
        /// <param name="array">The array from which to find the next element.</param>
        /// <param name="targetElement">The element in the array for which the next element is to be found.</param>
        /// <returns>
        /// A <see cref="string"/> representing the next element in the array after the specified <paramref name="targetElement"/>.
        /// If the target element is the last element or not found in the array, the method returns an empty string.
        /// </returns>
        /// <remarks>
        /// This method searches the array for the specified <paramref name="targetElement"/> and, if found, returns the element that follows it in the array.
        /// If the target element is the last in the array or is not present, the method returns an empty string.
        /// </remarks>
        public string GetNextElement(string[] array, string targetElement)
        {
            int index = Array.IndexOf(array, targetElement);

            if (index >= 0 && index < array.Length - 1)
            {
                return array[index + 1];
            }

            return string.Empty;
        }

        /// <summary>
        /// Extracts the first date string from the provided text based on various date formats.
        /// </summary>
        /// <param name="text">The input text from which to extract the date string.</param>
        /// <returns>
        /// A <see cref="string"/> representing the first date found in the text. 
        /// If no date is found, the method returns an empty string.
        /// </returns>
        /// <remarks>
        /// This method attempts to extract a date string from the input text by checking three different date formats:
        /// <list type="bullet">
        /// <item><description>MM/dd/yyyy</description></item>
        /// <item><description>MM-dd-yyyy</description></item>
        /// <item><description>MM.dd.yyyy</description></item>
        /// </list>
        /// The method returns the first date string that matches any of the patterns. If no date is found, an empty string is returned.
        /// </remarks>
        public string ExtractDateStr(string text)
        {
            string pattern = @"\d{2}/\d{2}/\d{4}";
            MatchCollection matches = Regex.Matches(text, pattern);
            if (matches.Count == 0)
            {
                pattern = @"\d{2}-\d{2}-\d{4}";
                matches = Regex.Matches(text, pattern);
            }
            if (matches.Count == 0)
            {
                pattern = @"\d{2}.\d{2}.\d{4}";
                matches = Regex.Matches(text, pattern);
            }


            string[] dates = new string[matches.Count];
            for (int i = 0; i < matches.Count; i++)
            {
                dates[i] = matches[i].Value;
            }

            return dates.Length > 0 ? dates[0] : string.Empty;
        }

        /// <summary>
        /// Generates an invoice by processing an image file and extracting OCR data to populate a <see cref="PurchaseOrderInvoiceViewModel"/>.
        /// </summary>
        /// <param name="ImagePath">The path to the image file used to generate the invoice.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a partial view containing the generated <see cref="PurchaseOrderInvoiceViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method processes the image file located at the specified path using Tesseract OCR to extract text. 
        /// It then attempts to populate the <see cref="PurchaseOrderInvoiceViewModel"/> with the extracted information. 
        /// If OCR data retrieval from an external API succeeds, the method further processes the OCR data to fill in invoice details.
        /// If the API call fails or no relevant data is found, default values or the extracted text are used to populate the invoice details.
        /// The method also handles any exceptions that may occur during the process and returns the partial view with the invoice model, including any errors encountered.
        /// </remarks>
        /// <exception cref="Exception">Thrown when an error occurs during the invoice generation process.</exception>
        public async Task<IActionResult> GenerateInvoice(string ImagePath)
        {
            PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = new PurchaseOrderInvoiceViewModel();
            try
            {
                purchaseOrderInvoiceViewModel.InvoiceFileName = ImagePath;
                var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                var pdfText = string.Empty;
                var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");
                using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                {
                    engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                    using (FileStream file = new FileStream(Path.Combine(folderPath, $"{ImagePath}.jpg"), FileMode.Open))
                    {
                        using (var image = new Bitmap(file))
                        {
                            using (var pix = PixConverter.ToPix(image))
                            {
                                using (var page = engine.Process(pix))
                                {
                                    pdfText = page.GetText();
                                }
                            }

                            image.Dispose();
                        }
                    }
                }
                string headerText = string.Empty;
                headerText = pdfText.Substring(0, pdfText.Length);
                headerText = headerText.Trim();
                var headerTextline = headerText.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();

                string VendorName = string.Empty;

                if (headerTextline != null && headerTextline.Count > 0)
                {
                    VendorName = headerTextline[0];
                }
                if (!string.IsNullOrWhiteSpace(VendorName))
                {
                    ApiResponseModel response = new ApiResponseModel();
                    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                    response = await _apiHelper.GetAsync("Bills/GetVendorInvoiceOcrData?vendorName=" + VendorName, tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                    {
                        purchaseOrderInvoiceViewModel = JsonConvert.DeserializeObject<PurchaseOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                        purchaseOrderInvoiceViewModel.InvoiceFileName = ImagePath;
                        if (purchaseOrderInvoiceViewModel != null && purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels.Count() > 0)
                        {
                            using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                            {
                                string height;
                                string width;
                                engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                                using (var img = Pix.LoadFromFile(Path.Combine(folderPath, $"{ImagePath}.jpg")))
                                {
                                    using (var page = engine.Process(img))
                                    {
                                        using (var pageIterator = page.GetIterator())
                                        {
                                            height = page.RegionOfInterest.Height / 3.125 + "px";
                                            width = page.RegionOfInterest.Width / 3.125 + "px";

                                            pageIterator.Begin();

                                            do
                                            {
                                                if (pageIterator.TryGetBoundingBox(PageIteratorLevel.Word, out var wordBoundingBox))
                                                {
                                                    var wordText = pageIterator.GetText(PageIteratorLevel.Word);
                                                    var left = wordBoundingBox.X1 / 3.125;
                                                    decimal top = Convert.ToDecimal(wordBoundingBox.Y1 / 3.125);

                                                    decimal minLeft = Convert.ToDecimal(left - 5);
                                                    decimal maxLeft = Convert.ToDecimal(left + 5);
                                                    decimal minTop = Convert.ToDecimal(top - 5);
                                                    decimal maxTop = Convert.ToDecimal(top + 5);

                                                    foreach (var item in purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels)
                                                    {
                                                        var lst = item.ChildInvoiceOcr.Where(p => (p.Left >= minLeft && p.Left <= maxLeft) && (p.Top >= minTop && p.Top <= maxTop)).FirstOrDefault();
                                                        if (lst != null)
                                                        {
                                                            if (item.DestinationField == "VendorName")
                                                            {
                                                                if (purchaseOrderInvoiceViewModel.VendorName != null)
                                                                    purchaseOrderInvoiceViewModel.VendorName = purchaseOrderInvoiceViewModel.VendorName.Trim() + " " + wordText.Trim();
                                                                else
                                                                    purchaseOrderInvoiceViewModel.VendorName = wordText.Trim();
                                                            }
                                                            else if (item.DestinationField == "PurchaseOrderNo")
                                                            {
                                                                if (purchaseOrderInvoiceViewModel.PurchaseOrderNo != null)
                                                                    purchaseOrderInvoiceViewModel.PurchaseOrderNo = purchaseOrderInvoiceViewModel.PurchaseOrderNo.Trim() + " " + wordText.Trim();
                                                                else
                                                                    purchaseOrderInvoiceViewModel.PurchaseOrderNo = wordText.Trim();
                                                            }
                                                            else if (item.DestinationField == "InvoiceDate")
                                                            {
                                                                DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                                purchaseOrderInvoiceViewModel.InvoiceDate = result;
                                                            }
                                                            else if (item.DestinationField == "DueDate")
                                                            {
                                                                DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                                purchaseOrderInvoiceViewModel.DueDate = result;
                                                            }
                                                            else if (item.DestinationField == "BillingAddress")
                                                            {
                                                                if (purchaseOrderInvoiceViewModel.BillingAddress != null)
                                                                    purchaseOrderInvoiceViewModel.BillingAddress = purchaseOrderInvoiceViewModel.BillingAddress.Trim() + " " + wordText.Trim();
                                                                else
                                                                    purchaseOrderInvoiceViewModel.BillingAddress = wordText.Trim();
                                                            }
                                                            else if (item.DestinationField == "InvoiceNo")
                                                            {
                                                                if (purchaseOrderInvoiceViewModel.InvoiceNo != null)
                                                                    purchaseOrderInvoiceViewModel.InvoiceNo = purchaseOrderInvoiceViewModel.InvoiceNo.Trim() + " " + wordText.Trim();
                                                                else
                                                                    purchaseOrderInvoiceViewModel.InvoiceNo = wordText.Trim();
                                                            }
                                                            else if (item.DestinationField == "Description")
                                                            {
                                                                if (purchaseOrderInvoiceViewModel.Description != null)
                                                                    purchaseOrderInvoiceViewModel.Description = purchaseOrderInvoiceViewModel.Description.Trim() + " " + wordText.Trim();
                                                                else
                                                                    purchaseOrderInvoiceViewModel.Description = wordText.Trim();
                                                            }
                                                            else if (item.DestinationField == "PaymentCycleId")
                                                            {
                                                                if (purchaseOrderInvoiceViewModel.PaymentCycleText != null)
                                                                    purchaseOrderInvoiceViewModel.PaymentCycleText = purchaseOrderInvoiceViewModel.PaymentCycleText.Trim() + " " + wordText.Trim();
                                                                else
                                                                    purchaseOrderInvoiceViewModel.PaymentCycleText = wordText.Trim();
                                                            }
                                                        }
                                                    }
                                                }
                                            } while (pageIterator.Next(PageIteratorLevel.Word));
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            purchaseOrderInvoiceViewModel.InvoiceDate = DateTime.Now;
                            purchaseOrderInvoiceViewModel.DueDate = DateTime.Now;
                        }
                    }
                    else
                    {
                        purchaseOrderInvoiceViewModel.InvoiceDate = DateTime.Now;
                        purchaseOrderInvoiceViewModel.DueDate = DateTime.Now;
                    }
                }
                else
                {
                    purchaseOrderInvoiceViewModel.InvoiceDate = DateTime.Now;
                    purchaseOrderInvoiceViewModel.DueDate = DateTime.Now;
                }
                return PartialView("_GenerateInvoice", purchaseOrderInvoiceViewModel);
            }
            catch (Exception)
            {
                purchaseOrderInvoiceViewModel.InvoiceFileName = ImagePath;
                return PartialView("_GenerateInvoice", purchaseOrderInvoiceViewModel);
            }
        }

        /// <summary>
        /// Extracts the text bounding boxes from an image file and returns their details in JSON format.
        /// </summary>
        /// <param name="ImagePath">The path to the image file from which text bounding boxes are to be extracted.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="InvoiceTextBounding"/> objects, 
        /// each representing the bounding box details of a word in the image. Additionally, the response includes the height and width of the image.
        /// </returns>
        /// <remarks>
        /// This method uses Tesseract OCR to process the specified image and extract bounding boxes for each word found in the image.
        /// The bounding boxes include details such as the word's position, size, and font size. The method configures the OCR engine to use page segmentation mode 6, which is suited for extracting text from a single uniform block of text.
        /// If the image directory does not exist, it creates the directory to ensure the image can be loaded. The resulting bounding box details are returned as a JSON object that includes the list of text bounding boxes, as well as the image's height and width.
        /// </remarks>
        /// <exception cref="Exception">Thrown when an error occurs during the text extraction process.</exception>
        public IActionResult GetAllTextBoundings(string ImagePath)
        {
            var invoiceTextBoundings = new List<InvoiceTextBounding>();
            var folderPath = Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");

            string height;
            string width;

            using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
            {
                //engine.DefaultPageSegMode = PageSegMode.SingleBlock;
                engine.SetVariable("tessedit_pageseg_mode", "6");

                using (var img = Pix.LoadFromFile(Path.Combine(folderPath, $"{ImagePath}.jpg")))
                {
                    using (var page = engine.Process(img))
                    {
                        using (var pageIterator = page.GetIterator())
                        {
                            height = page.RegionOfInterest.Height / 3.125 + "px";
                            width = page.RegionOfInterest.Width / 3.125 + "px";

                            pageIterator.Begin();

                            do
                            {
                                if (pageIterator.TryGetBoundingBox(PageIteratorLevel.Word, out var wordBoundingBox))
                                {
                                    var wordText = pageIterator.GetText(PageIteratorLevel.Word);

                                    var invoiceTextBounding = new InvoiceTextBounding
                                    {
                                        Word = wordText,
                                        FontSize = (CalculateFontSize((float)wordBoundingBox.X1, (float)wordBoundingBox.Y1, (float)wordBoundingBox.Width, (float)wordBoundingBox.Height, (float)wordBoundingBox.Width, (float)wordBoundingBox.Height) / 3.125) + "px",
                                        X = wordBoundingBox.X1,
                                        Y = wordBoundingBox.Y1,
                                        Height = wordBoundingBox.Height,
                                        Width = wordBoundingBox.Width
                                    };

                                    invoiceTextBoundings.Add(invoiceTextBounding);
                                }
                            } while (pageIterator.Next(PageIteratorLevel.Word));
                        }
                    }
                }
            }

            return Json(new { data = invoiceTextBoundings, height = height, width = width });
        }

        /// <summary>
        /// Retrieves vendor details by extracting OCR data from the specified image and returns it as a JSON object.
        /// </summary>
        /// <param name="vendorName">The name of the vendor whose details are to be retrieved. Special characters are removed before making the request.</param>
        /// <param name="imagePath">The path to the image file that contains the invoice data.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing an <see cref="ApiResponseModel"/> object. The response includes the extracted details from the invoice, including vendor name, purchase order number, invoice date, due date, billing address, invoice number, description, and payment cycle ID.
        /// If an error occurs during the process, the response code is set to <see cref="HttpStatusCode.BadRequest"/>.
        /// </returns>
        /// <remarks>
        /// The method first sanitizes the vendor name by removing any non-alphanumeric characters. It then calls an external API to get OCR data for the specified vendor.
        /// If successful, the method processes the image using Tesseract OCR to extract various fields based on the OCR data. The extracted text is used to populate fields such as VendorName, PurchaseOrderNo, InvoiceDate, DueDate, BillingAddress, InvoiceNo, Description, and PaymentCycleId.
        /// If no data is returned or an error occurs, default values for the invoice date and due date are set to the current date.
        /// </remarks>
        /// <exception cref="Exception">Thrown when an error occurs during the vendor detail retrieval or OCR processing.</exception>
        public async Task<IActionResult> GetVendorDetail(string vendorName, string imagePath)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                vendorName = Regex.Replace(vendorName, "[^a-zA-Z0-9 ,.]+", "");
                var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");
                PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = new PurchaseOrderInvoiceViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/GetVendorInvoiceOcrData?vendorName=" + vendorName, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    purchaseOrderInvoiceViewModel = JsonConvert.DeserializeObject<PurchaseOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (purchaseOrderInvoiceViewModel != null && purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels.Count() > 0)
                    {
                        using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                        {
                            string height;
                            string width;
                            engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                            using (var img = Pix.LoadFromFile(Path.Combine(folderPath, $"{imagePath}.jpg")))
                            {
                                using (var page = engine.Process(img))
                                {
                                    using (var pageIterator = page.GetIterator())
                                    {
                                        height = page.RegionOfInterest.Height / 3.125 + "px";
                                        width = page.RegionOfInterest.Width / 3.125 + "px";

                                        pageIterator.Begin();

                                        do
                                        {
                                            if (pageIterator.TryGetBoundingBox(PageIteratorLevel.Word, out var wordBoundingBox))
                                            {
                                                var wordText = pageIterator.GetText(PageIteratorLevel.Word);
                                                var left = wordBoundingBox.X1 / 3.125;
                                                decimal top = Convert.ToDecimal(wordBoundingBox.Y1 / 3.125);

                                                decimal minLeft = Convert.ToDecimal(left - 5);
                                                decimal maxLeft = Convert.ToDecimal(left + 5);
                                                decimal minTop = Convert.ToDecimal(top - 5);
                                                decimal maxTop = Convert.ToDecimal(top + 5);

                                                foreach (var item in purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels)
                                                {
                                                    var lst = item.ChildInvoiceOcr.Where(p => (p.Left >= minLeft && p.Left <= maxLeft) && (p.Top >= minTop && p.Top <= maxTop)).FirstOrDefault();
                                                    if (lst != null)
                                                    {
                                                        if (item.DestinationField == "VendorName")
                                                        {
                                                            if (purchaseOrderInvoiceViewModel.VendorName != null)
                                                                purchaseOrderInvoiceViewModel.VendorName = purchaseOrderInvoiceViewModel.VendorName.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoiceViewModel.VendorName = wordText.Trim();
                                                        }
                                                        else if (item.DestinationField == "PurchaseOrderNo")
                                                        {
                                                            if (purchaseOrderInvoiceViewModel.PurchaseOrderNo != null)
                                                                purchaseOrderInvoiceViewModel.PurchaseOrderNo = purchaseOrderInvoiceViewModel.PurchaseOrderNo.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoiceViewModel.PurchaseOrderNo = wordText.Trim();
                                                        }
                                                        else if (item.DestinationField == "InvoiceDate")
                                                        {
                                                            DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                            purchaseOrderInvoiceViewModel.InvoiceDate = result;
                                                        }
                                                        else if (item.DestinationField == "DueDate")
                                                        {
                                                            DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                            purchaseOrderInvoiceViewModel.DueDate = result;
                                                        }
                                                        else if (item.DestinationField == "BillingAddress")
                                                        {
                                                            if (purchaseOrderInvoiceViewModel.BillingAddress != null)
                                                                purchaseOrderInvoiceViewModel.BillingAddress = purchaseOrderInvoiceViewModel.BillingAddress.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoiceViewModel.BillingAddress = wordText.Trim();
                                                        }
                                                        else if (item.DestinationField == "InvoiceNo")
                                                        {
                                                            if (purchaseOrderInvoiceViewModel.InvoiceNo != null)
                                                                purchaseOrderInvoiceViewModel.InvoiceNo = purchaseOrderInvoiceViewModel.InvoiceNo.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoiceViewModel.InvoiceNo = wordText.Trim();
                                                        }
                                                        else if (item.DestinationField == "Description")
                                                        {
                                                            if (purchaseOrderInvoiceViewModel.Description != null)
                                                                purchaseOrderInvoiceViewModel.Description = purchaseOrderInvoiceViewModel.Description.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoiceViewModel.Description = wordText.Trim();
                                                        }
                                                        else if (item.DestinationField == "PaymentCycleId")
                                                        {
                                                            if (purchaseOrderInvoiceViewModel.PaymentCycleText != null)
                                                                purchaseOrderInvoiceViewModel.PaymentCycleText = purchaseOrderInvoiceViewModel.PaymentCycleText.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoiceViewModel.PaymentCycleText = wordText.Trim();
                                                        }
                                                    }
                                                }

                                            }
                                        } while (pageIterator.Next(PageIteratorLevel.Word));
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        purchaseOrderInvoiceViewModel.InvoiceDate = DateTime.Now;
                        purchaseOrderInvoiceViewModel.DueDate = DateTime.Now;
                    }
                }
                else
                {
                    purchaseOrderInvoiceViewModel.InvoiceDate = DateTime.Now;
                    purchaseOrderInvoiceViewModel.DueDate = DateTime.Now;
                }
                response.Data = purchaseOrderInvoiceViewModel;
                return Json(response);
            }
            catch (Exception)
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                return Json(response);
            }
        }

        /// <summary>
        /// Adds a new item to the bill detail list for a specified vendor and term, and returns a partial view with the updated details.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for whom the purchase order invoice detail is being added.</param>
        /// <param name="term">The term associated with the purchase order invoice detail.</param>
        /// <param name="count">The count of items to be displayed in the bill detail list.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> containing a partial view of the bill detail list. If the API call is successful, the view is populated with the purchase order invoice detail data. If an error occurs, an empty view model is returned.
        /// </returns>
        /// <remarks>
        /// The method makes an API call to retrieve purchase order invoice details based on the provided vendor ID and term. If the API call is successful, it deserializes the response data into a <see cref="PurchaseOrderInvoiceDetailViewModel"/> and returns a partial view with this data.
        /// If an exception occurs, the response code is set to <see cref="HttpStatusCode.InternalServerError"/>, and the error is logged. The method also sets the index for the view and returns a partial view with an empty <see cref="PurchaseOrderInvoiceDetailViewModel"/> in case of failure.
        /// </remarks>
        /// <exception cref="Exception">Thrown when an error occurs during the API call or view rendering process.</exception>
        public async Task<IActionResult> AddNewItemInBillDetail(long vendorId, double term, int count)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/AddPurchaseOrderInvoiceDetailForBill?vendorId=" + vendorId + "&termId=" + term, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderInvoiceDetailViewModel purchaseOrderInvoiceDetail = JsonConvert.DeserializeObject<PurchaseOrderInvoiceDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.Index = count;
                    purchaseOrderInvoiceDetail.VendorId = vendorId;
                    return PartialView("_BillDetailList", purchaseOrderInvoiceDetail);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - AddNewItemInInvoiceDetail  {ex.Message}");
                throw;
            }
            return PartialView("_BillDetailList", new PurchaseOrderInvoiceDetailViewModel());
        }

        /// <summary>
        /// Calculates the font size based on the position and dimensions of a bounding box, as well as the maximum width and height constraints.
        /// </summary>
        /// <param name="x">The X-coordinate of the bounding box.</param>
        /// <param name="y">The Y-coordinate of the bounding box.</param>
        /// <param name="width">The width of the bounding box.</param>
        /// <param name="height">The height of the bounding box.</param>
        /// <param name="maxWidth">The maximum allowed width for the font size.</param>
        /// <param name="maxHeight">The maximum allowed height for the font size.</param>
        /// <returns>The calculated font size based on the provided parameters.</returns>
        /// <remarks>
        /// The method calculates the font size using two factors: position and size. The position factor is used to scale the font size based on the bounding box's position, while the size factor scales the font size based on the bounding box's dimensions. The final font size is adjusted to fit within the specified maximum width and height constraints.
        ///
        /// Adjust the <c>positionFactor</c> and <c>sizeFactor</c> values to fine-tune the calculation as needed. The font size is determined as the minimum of the initial calculated font size and the maximum allowed width and height.
        /// </remarks>
        public static float CalculateFontSize(float x, float y, float width, float height, float maxWidth, float maxHeight)
        {
            // You can adjust these factors to fine-tune the font size calculation
            float positionFactor = 0.1f; // Adjust as needed
            float sizeFactor = 0.8f; // Adjust as needed

            // Calculate font size based on position and size
            float positionSize = (x + y) * positionFactor;
            float sizeSize = (width + height) * sizeFactor;

            // Calculate an initial font size based on both factors
            float initialFontSize = Math.Min(positionSize, sizeSize);

            // Further adjust the font size based on the maximum width and height
            float fontSize = Math.Min(initialFontSize, Math.Min(maxWidth, maxHeight));

            return fontSize;
        }

        /// <summary>
        /// Saves the invoice by generating a PDF and sending it along with the invoice data to an API endpoint.
        /// </summary>
        /// <param name="request">The <see cref="PurchaseOrderInvoiceViewModel"/> containing the invoice details to be saved.</param>
        /// <returns>An <see cref="IActionResult"/> that contains the result of the save operation in JSON format.</returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Generates a PDF of the invoice using the <see cref="ViewAsPdf"/> class with the provided <paramref name="request"/> data.</item>
        ///     <item>Uploads the PDF to an API endpoint using an HTTP POST request.</item>
        ///     <item>Deletes any existing image file associated with the invoice from the server's file system.</item>
        /// </list>
        /// <para>
        /// If the API call to save the invoice is successful, the method returns a JSON response indicating success. If the API call fails or if an exception occurs during processing, the method returns an error response with an appropriate status code and message.
        /// </para>
        /// <exception cref="Exception">Thrown when an error occurs during the invoice saving process, such as file I/O errors or API call failures.</exception>
        /// </remarks>
        public async Task<IActionResult> BillInvoiceSave(PurchaseOrderInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                ViewAsPdf pdf = new ViewAsPdf("_PurchaseOrderInvoice", request)
                {
                    FileName = "PurchaseOrderInvoice.pdf",
                    PageMargins = { Left = 0, Right = 0 }
                };
                byte[] data = pdf.BuildFile(_actionContext.ActionContext).Result;
                request.Invoice = data;
                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Bills/BillSave", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    var folderPath = Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                    var imageName = $"{response.Data}.jpg";
                    var filePath = System.IO.Path.Combine(folderPath, imageName);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    var folderPathPdf = Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                    var pdfName = $"{response.Data}.pdf";
                    var filePdfPath = System.IO.Path.Combine(folderPathPdf, pdfName);
                    if (System.IO.File.Exists(filePdfPath))
                    {
                        System.IO.File.Delete(filePdfPath);
                    }
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - BillInvoiceSave  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a bill and its associated image file from the server.
        /// </summary>
        /// <param name="Id">The unique identifier of the bill to delete.</param>
        /// <returns>An <see cref="IActionResult"/> that contains the result of the delete operation in JSON format.</returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Sends an HTTP DELETE request to an API endpoint to remove the bill with the specified <paramref name="Id"/>.</item>
        ///     <item>Deletes the associated image file from the server's file system if the API call is successful.</item>
        /// </list>
        /// <para>
        /// If the API call to delete the bill is successful, the method returns a JSON response indicating success. If the API call fails or if an exception occurs during processing, the method returns an error response with an appropriate status code and message.
        /// </para>
        /// <exception cref="Exception">Thrown when an error occurs during the delete process, such as file I/O errors or API call failures.</exception>
        /// </remarks>
        public async Task<IActionResult> Delete(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("Bills/DeleteBill?id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var folderPath = Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                    var imageName = $"{response.Data}.jpg";
                    var filePath = System.IO.Path.Combine(folderPath, imageName);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Bills - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of receipt options for a specified purchase order ID and returns them in JSON format.
        /// </summary>
        /// <param name="purchaseId">The unique identifier of the purchase order for which to retrieve receipt options.</param>
        /// <returns>An <see cref="IActionResult"/> that contains a JSON response with the receipt options or an error message.</returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Sends an HTTP GET request to an API endpoint to retrieve receipt options associated with the specified <paramref name="purchaseId"/>.</item>
        ///     <item>Deserializes the response data into a list of <see cref="SelectListItem"/> objects.</item>
        ///     <item>Returns a JSON response containing the receipt options if the API call is successful.</item>
        /// </list>
        /// <para>
        /// If the API call fails or if an exception occurs during processing, the method returns a JSON response with an appropriate error message.
        /// </para>
        /// <exception cref="Exception">Thrown when an error occurs during the receipt retrieval process, such as API call failures or deserialization issues.</exception>
        /// </remarks>
        public async Task<IActionResult> FillPurchaseReciept(Guid purchaseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/GetRecieptByPo?purchaseId=" + purchaseId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    response.Data = data;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Bills - FillPurchaseReciept  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of bills no for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/BillsNoFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> BillsNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/BillsNoFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - BillsNoFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of bill vendor name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/BillVendorNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> BillVendorNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/BillVendorNameFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - BillVendorNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of bill invoice number for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/BillInvoiceNumberFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> BillInvoiceNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/BillInvoiceNumberFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - BillInvoiceNumberFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of bills po number for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/BillsPoNumberFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> BillsPoNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/BillsPoNumberFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - BillsPoNumberFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of hold bills no for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/HoldBillsNoFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> HoldBillsNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/HoldBillsNoFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - HoldBillsNoFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of hold bill vendor name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/HoldBillVendorNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> HoldBillVendorNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/HoldBillVendorNameFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - HoldBillVendorNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of hold bill po number for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/HoldBillPONumberFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> HoldBillPONumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/HoldBillPONumberFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - HoldBillPONumberFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of unpaid bills no for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/UnPaidBillsNoFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> UnPaidBillsNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/UnPaidBillsNoFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - UnPaidBillsNoFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of unpaid hold bill vendor name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/UnPaidHoldBillVendorNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> UnPaidHoldBillVendorNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/UnPaidHoldBillVendorNameFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - UnPaidHoldBillVendorNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of unpaid hold bill po number for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/UnPaidHoldBillPONumberFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> UnPaidHoldBillPONumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/UnPaidHoldBillPONumberFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - UnPaidHoldBillPONumberFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of batch bills batch no for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/BatchBillsBatchNoFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> BatchBillsBatchNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/BatchBillsBatchNoFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - BatchBillsBatchNoFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of batch bill submited by name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/BatchBillSubmitedByNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> BatchBillSubmitedByNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/BatchBillSubmitedByNameFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - BatchBillSubmitedByNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of closed bills no for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/ClosedBillsNoFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ClosedBillsNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/ClosedBillsNoFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - ClosedBillsNoFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of closed bill vendor name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/CloseddBillVendorNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> CloseddBillVendorNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/CloseddBillVendorNameFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - CloseddBillVendorNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of closed bill po number for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of base unit names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of base unit names from the "Bills/ClosedBillPONumberFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ClosedBillPONumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/ClosedBillPONumberFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - ClosedBillPONumberFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details for adding a new vendor and returns a partial view for the vendor addition form.
        /// </summary>
        /// <returns>
        /// Returns a partial view containing the customer addition form.
        /// <br>If the operation is successful, the view is populated with the customer details.
        /// <br>If no details are retrieved or an error occurs, the view is populated with an empty customer view model.
        /// <br>If an exception occurs, the exception details are logged, and the view is populated with an empty customer view model.
        /// </returns>
        public async Task<IActionResult> AddVendor(string vendorName)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/AddVendor", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorMasterViewModel vendorMasterViewModel = JsonConvert.DeserializeObject<VendorMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    vendorMasterViewModel.VendorName = vendorName;
                    vendorMasterViewModel.IsShowVendorPortal = true;
                    vendorMasterViewModel.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                    return PartialView("_AddVendor", vendorMasterViewModel);
                }
                //vendorMasterViewModel.VendorName = vendorName;
                return PartialView("_AddVendor", new VendorMasterViewModel());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Bill - AddVendor  {ex.Message}");
                return PartialView("_AddVendor", new VendorMasterViewModel());

            }
        }

        /// <summary>
        /// Retrieves the details for adding a new GLCode and returns a partial view for the vendor addition form.
        /// </summary>
        /// <returns>
        /// Returns a partial view containing the customer addition form.
        /// <br>If the operation is successful, the view is populated with the customer details.
        /// <br>If no details are retrieved or an error occurs, the view is populated with an empty customer view model.
        /// <br>If an exception occurs, the exception details are logged, and the view is populated with an empty customer view model.
        /// </returns>
        public async Task<IActionResult> AddGLCode()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EquipmentGLCode/AddGLcodeForBill", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EquipmentGLCodeViewModel gLCodeViewModel = JsonConvert.DeserializeObject<EquipmentGLCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddGLCode", gLCodeViewModel);
                }
                //vendorMasterViewModel.VendorName = vendorName;
                return PartialView("_AddGLCode", new EquipmentGLCodeViewModel());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Bill - AddGLCode  {ex.Message}");
                return PartialView("_AddGLCode", new EquipmentGLCodeViewModel());

            }
        }

        /// <summary>
        /// Retrieves the details for adding a new Item Code and returns a partial view for the vendor addition form.
        /// </summary>
        /// <returns>
        /// Returns a partial view containing the customer addition form.
        /// <br>If the operation is successful, the view is populated with the customer details.
        /// <br>If no details are retrieved or an error occurs, the view is populated with an empty customer view model.
        /// <br>If an exception occurs, the exception details are logged, and the view is populated with an empty customer view model.
        /// </returns>
        public async Task<IActionResult> AddItemCode()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodeViewModel itemCodeViewModel = JsonConvert.DeserializeObject<ItemCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemCodeViewModel.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                    return PartialView("_AddItemCode", itemCodeViewModel);
                }
                //vendorMasterViewModel.VendorName = vendorName;
                return PartialView("_AddItemCode", new ItemCodeViewModel());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Bill - AddItemCode  {ex.Message}");
                return PartialView("_AddItemCode", new ItemCodeViewModel());

            }
        }

        public async Task<IActionResult> GetBillPaymentList(Guid id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetAllPaymentOfBill?invoiceId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<POInvoicePaymentInfoViewModel> pOInvoicePaymentInfoViewModels = JsonConvert.DeserializeObject<List<POInvoicePaymentInfoViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_BillPaymentHistory", pOInvoicePaymentInfoViewModels);
                }
                else
                {
                    return PartialView("_BillPaymentHistory", new List<POInvoicePaymentInfoViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Bills - GetBillPaymentList  {ex.Message}");
                return PartialView("_BillPaymentHistory", new List<PurchaseOrderBillableListViewModel>());
            }

        }

        public async Task<IActionResult> DeleteBills(List<Guid> IdList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DeleteBills deleteBills = new DeleteBills();
                deleteBills.BillIds.AddRange(IdList);
                string requestBody = JsonConvert.SerializeObject(deleteBills, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Bills/DeleteBills", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    List<string> deletedBills = JsonConvert.DeserializeObject<List<string>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var folderPath = Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                    var folderPathPdf = Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                    foreach (var item in deletedBills)
                    {
                        var imageName = $"{item}.jpg";
                        var filePath = System.IO.Path.Combine(folderPath, imageName);
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                        var pdfName = $"{item}.pdf";
                        var filePdfPath = System.IO.Path.Combine(folderPathPdf, pdfName);
                        if (System.IO.File.Exists(filePdfPath))
                        {
                            System.IO.File.Delete(filePdfPath);
                        }
                    }
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Bills - DeleteBills  {ex.Message}");
                return Json(response);
            }
        }



        /// <summary>
        /// This is use for extract invoice information from pdf like vendor details,Item details and all billing relalated details.
        /// This method multiple invoice to extract detail
        /// </summary>
        /// <param name="Invoices">
        /// A <see cref="IFormFile"/> object containing the data of invoices file.
        /// </param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation.
        /// If the operation is successful, the response will contain the relevant data.
        /// If the operation fails, an error message will be included in the response.
        /// </returns>
        public async Task<IActionResult> CheckDuplicateBills(List<IFormFile> Invoices)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<BillsVendorList> billsVendorLists = new List<BillsVendorList>();
                List<ProcessBillViewModel> processBillViewModels = new List<ProcessBillViewModel>();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bills/GetVendorList", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    billsVendorLists = JsonConvert.DeserializeObject<List<BillsVendorList>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //Parallel.ForEach(Invoices, Invoice =>
                    //{
                    foreach (var Invoice in Invoices)
                    {
                        string FileSaveName = string.Empty;
                        var imageName = Guid.NewGuid();
                        MemoryStream ms = new MemoryStream();
                        Invoice.CopyTo(ms);
                        byte[] fileBytes = ms.ToArray();
                        string base64 = Convert.ToBase64String(fileBytes);
                        ms.Dispose();
                        string extenstion = "pdf";
                        var fileName = Guid.NewGuid();
                        var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                        var ImagePath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                        if (!System.IO.Directory.Exists(folderPath))
                            System.IO.Directory.CreateDirectory(folderPath);
                        if (!System.IO.Directory.Exists(ImagePath))
                            System.IO.Directory.CreateDirectory(ImagePath);
                        System.IO.File.WriteAllBytes(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion)), Convert.FromBase64String(base64));
                        FileSaveName = imageName + "." + extenstion;
                        var magickReadSettings = new MagickReadSettings
                        {
                            Density = new Density(300, 300),
                            AntiAlias = true,
                            FontFamily = "Arial",
                            ColorType = ColorType.TrueColor,
                            BackgroundColor = new MagickColor(255, 255, 255, 255),
                            UseMonochrome = true
                        };
                        using (MagickImageCollection images = new MagickImageCollection())
                        {
                            images.Read(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion)), magickReadSettings);
                            int pageNumber = 0;
                            foreach (MagickImage image in images)
                            {
                                string imagePath = Path.Combine(ImagePath, $"{imageName}.jpg");
                                image.Quality = 100;
                                image.ColorSpace = ColorSpace.Gray;
                                image.Threshold(new Percentage(60));
                                image.Despeckle();
                                image.ReduceNoise();
                                image.Sharpen();
                                image.Density = new Density(300);
                                image.ColorType = ColorType.TrueColor;
                                image.BackgroundColor = new MagickColor(255, 255, 255, 255);
                                image.Write(imagePath, MagickFormat.Jpg);
                                pageNumber++;
                                image.Dispose();
                            }
                            images.Dispose();
                        }
                        var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");
                        var pdfText = string.Empty;
                        var pdfTextVendor = string.Empty;

                        using (iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion))))
                        {
                            for (int page = 1; page <= reader.NumberOfPages; page++)
                            {
                                iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
                                pdfText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                            }
                        }

                        using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                        {
                            engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                            using (FileStream file = new FileStream(Path.Combine(ImagePath, $"{imageName}.jpg"), FileMode.Open))
                            {
                                using (var image = new Bitmap(file))
                                {
                                    using (var pix = PixConverter.ToPix(image))
                                    {
                                        using (var page = engine.Process(pix))
                                        {
                                            pdfTextVendor = page.GetText();
                                        }
                                    }

                                    image.Dispose();
                                }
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
                        bool isVendorExist = false;
                        foreach (var item in billsVendorLists)
                        {
                            isVendorExist = VendorName.ToLower().Contains(item.VendorName.ToLower());
                            if (isVendorExist)
                            {
                                VendorName = item.VendorName;
                                PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = new PurchaseOrderInvoiceViewModel();
                                response = await _apiHelper.GetAsync("Bills/GetVendorInvoiceOcrData?vendorName=" + item.VendorName, tokenValue);
                                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                                {
                                    purchaseOrderInvoiceViewModel = JsonConvert.DeserializeObject<PurchaseOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                                    if (purchaseOrderInvoiceViewModel != null && purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels.Count() > 0)
                                    {
                                        VendorName = string.Empty;
                                        using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                                        {
                                            engine.DefaultPageSegMode = PageSegMode.SingleBlock;
                                            using (var img = Pix.LoadFromFile(Path.Combine(ImagePath, $"{imageName}.jpg")))
                                            {
                                                using (var page = engine.Process(img))
                                                {
                                                    using (var pageIterator = page.GetIterator())
                                                    {
                                                        pageIterator.Begin();
                                                        do
                                                        {
                                                            if (pageIterator.TryGetBoundingBox(PageIteratorLevel.Word, out var wordBoundingBox))
                                                            {
                                                                var wordText = pageIterator.GetText(PageIteratorLevel.Word);
                                                                var left = wordBoundingBox.X1 / 3.125;
                                                                decimal top = Convert.ToDecimal(wordBoundingBox.Y1 / 3.125);

                                                                decimal minLeft = Convert.ToDecimal(left - 5);
                                                                decimal maxLeft = Convert.ToDecimal(left + 5);
                                                                decimal minTop = Convert.ToDecimal(top - 5);
                                                                decimal maxTop = Convert.ToDecimal(top + 5);

                                                                foreach (var invOcr in purchaseOrderInvoiceViewModel.MainInvoiceOcrViewModels)
                                                                {
                                                                    var lst = invOcr.ChildInvoiceOcr.Where(p => (p.Left >= minLeft && p.Left <= maxLeft) && (p.Top >= minTop && p.Top <= maxTop)).FirstOrDefault();
                                                                    if (lst != null)
                                                                    {
                                                                        if (invOcr.DestinationField == "VendorName")
                                                                        {
                                                                            if (!string.IsNullOrWhiteSpace(VendorName))
                                                                                VendorName = VendorName.Trim() + " " + wordText.Trim();
                                                                            else
                                                                                VendorName = wordText.Trim();
                                                                        }
                                                                        else if (invOcr.DestinationField == "PurchaseOrderNo")
                                                                        {
                                                                            if (!string.IsNullOrWhiteSpace(PoNo))
                                                                                PoNo = PoNo.Trim() + " " + wordText.Trim();
                                                                            else
                                                                                PoNo = wordText.Trim();
                                                                        }
                                                                        else if (invOcr.DestinationField == "InvoiceDate")
                                                                        {
                                                                            DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                                            Date = result;
                                                                        }
                                                                        else if (invOcr.DestinationField == "DueDate")
                                                                        {
                                                                            DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                                            dueDate = result;
                                                                        }
                                                                        else if (invOcr.DestinationField == "InvoiceNo")
                                                                        {
                                                                            if (!string.IsNullOrWhiteSpace(invoiceNo))
                                                                                invoiceNo = invoiceNo.Trim() + " " + wordText.Trim();
                                                                            else
                                                                                invoiceNo = wordText.Trim();
                                                                        }
                                                                        else if (invOcr.DestinationField == "Total")
                                                                        {
                                                                            Amount = wordText.Trim();
                                                                            if (Amount.Contains("$"))
                                                                            {
                                                                                Amount = Amount.Replace("$", "");
                                                                                Amount = Regex.Replace(Amount, "[^0-9.]", "");
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        } while (pageIterator.Next(PageIteratorLevel.Word));
                                                    }
                                                }
                                            }
                                            if (string.IsNullOrEmpty(VendorName))
                                            {
                                                VendorName = Regex.Replace(headerTextline[0], "[^a-zA-Z0-9 ,.]+", "");
                                            }
                                            if (dueDate == null)
                                            {
                                                var extDueDate = headerTextline.Where(p => p.ToLower().Contains("due date") || p.ToLower().Contains("date due")).FirstOrDefault();
                                                if (extDueDate != null)
                                                    dueDate = ExtractDates(extDueDate);
                                            }
                                            if (Date == null)
                                            {
                                                var extInvoiceDate = headerTextline.Where(p => p.ToLower().Contains("date") || p.ToLower().Contains("invoice date") || p.ToLower().Contains("date of invoice")).FirstOrDefault();
                                                if (extInvoiceDate != null)
                                                    Date = ExtractDates(extInvoiceDate);
                                            }
                                            if (string.IsNullOrEmpty(Amount))
                                            {
                                                var extAmount = headerTextline.Where(p => p.ToLower().Contains("due amount") || p.ToLower().Contains("amount due") || p.ToLower().Contains("total") || p.ToLower().Contains("balance due")
                                                || p.ToLower().Contains("total due")).FirstOrDefault();
                                                if (extAmount != null)
                                                {
                                                    if (extAmount.ToLower().Contains("due amount"))
                                                    {
                                                        string[] Word = extAmount.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                        var amt = GetNextElement(Word, "amount");
                                                        if (amt.Contains("$"))
                                                            Amount = amt.Replace("$", "");
                                                        else
                                                            Amount = amt;
                                                    }
                                                    else if (extAmount.ToLower().Contains("amount due"))
                                                    {
                                                        string[] Word = extAmount.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                        var amt = GetNextElement(Word, "due");
                                                        if (amt.Contains("$"))
                                                            Amount = amt.Replace("$", "");
                                                        else
                                                            Amount = amt;
                                                    }
                                                    else if (extAmount.ToLower().Contains("total"))
                                                    {
                                                        string[] Word = extAmount.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                        if (extAmount.Contains("\n"))
                                                        {
                                                            Amount = Word[1];
                                                        }
                                                        else
                                                        {
                                                            var data = extAmount.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                                            if (data.Count > 2)
                                                                Amount = data[data.Count - 1];
                                                        }
                                                        if (Amount.Contains("$"))
                                                        {
                                                            Amount = Amount.Replace("$", "");
                                                        }
                                                    }
                                                    else if (extAmount.ToLower().Contains("balance due"))
                                                    {
                                                        int index = headerTextline.FindIndex(word => word.Contains("due amount"));
                                                        var data = extAmount.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                                        if (data.Count > 2)
                                                            Amount = data[data.Count - 1];
                                                        else
                                                            Amount = headerTextline[index + 1];
                                                        if (Amount.Contains("$"))
                                                            Amount = Amount.Replace("$", "");
                                                    }
                                                }
                                            }
                                            if (string.IsNullOrEmpty(invoiceNo))
                                            {
                                                var extInvoiceNo = headerTextline.Where(p => p.ToLower().Contains("invoice#") || p.ToLower().Contains("invoice #:") || p.ToLower().Contains("invoice #")
                                                || p.ToLower().Contains("invoice") || p.ToLower().Contains("invoice:") || p.ToLower().Contains("invoice-") || p.ToLower().Contains("invoice no") || p.ToLower().Contains("invoice no:")
                                                || p.ToLower().Contains("invoice no-") || p.ToLower().Contains("invoice no.") || p.ToLower().Contains("invoice number") || p.ToLower().Contains("invoice number.") || p.ToLower().Contains("invoice number:")
                                                || p.ToLower().Contains("invoice number#") || p.ToLower().Contains("invoice number-") || p.ToLower().Contains("invoice num") || p.ToLower().Contains("invoice num.")
                                                || p.ToLower().Contains("invoice num:") || p.ToLower().Contains("invoice num#") || p.ToLower().Contains("invoice num-")).FirstOrDefault();
                                                if (extInvoiceNo != null)
                                                {
                                                    string[] Word = extInvoiceNo.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    if (extInvoiceNo.ToLower().Contains("invoice#"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice #:"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice #"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice:"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice-"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice no"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "no"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice no:"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "no:"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice no-"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "no-"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice no-"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "no-"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice no."))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "no."), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice number"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "number"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice number."))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "number."), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice number:"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "number:"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice number#"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "number#"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice number-"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "number-"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("iinvoice num"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "num"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("iinvoice num:"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "num:"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice num#"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "num#"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                    else if (extInvoiceNo.ToLower().Contains("invoice num-"))
                                                    {
                                                        invoiceNo = Regex.Replace(GetNextElement(Word, "num-"), "[^a-zA-Z0-9 ]+", "");
                                                    }
                                                }
                                            }
                                            if (string.IsNullOrEmpty(PoNo))
                                            {
                                                var exPoNo = headerTextline.Where(p => p.ToLower().Contains("p.o. number:") || p.ToLower().Contains("po")).FirstOrDefault();
                                                if (exPoNo != null)
                                                {
                                                    string[] Word = exPoNo.ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                    if (exPoNo != null)
                                                        PoNo = GetNextElement(Word, "Number:");
                                                }
                                            }
                                        }
                                    }
                                    else
                                        isVendorExist = false;
                                }
                                else
                                {
                                    isVendorExist = false;
                                }
                                break;
                            }

                        }
                        if (!isVendorExist)
                        {
                            //Parallel.For(0, headerTextline.Count, i =>
                            //{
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
                                //if (headerTextline[i].ToLower().Contains("due date") || headerTextline[i].ToLower().Contains("date due"))
                                //    dueDate = ExtractDates(headerTextline[i]);
                                //else if (headerTextline[i].ToLower().Contains("date") || headerTextline[i].ToLower().Contains("invoice date") || headerTextline[i].ToLower().Contains("date of invoice"))
                                //    Date = ExtractDates(headerTextline[i]);
                                //else 
                                if (headerTextlineForVendor[i].ToLower().Contains("total due"))
                                {
                                    string[] Word = headerTextlineForVendor[i].ToLower().Split(new string[] { "date" }, StringSplitOptions.RemoveEmptyEntries);
                                    if (headerTextlineForVendor[i].Contains("\n"))
                                    {
                                        var Dates = headerTextlineForVendor[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                        Amount = Word[Word.Count() - 1];
                                    }
                                    else
                                    {
                                        var data = headerTextlineForVendor[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                        Amount = data[data.Count() - 1];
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
                                //else if (headerTextline[i].ToLower().Contains("invoice#"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice #:"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice #"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice:"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice-"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice no"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "no"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice no:"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "no:"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice no-"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "no-"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice no."))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "no."), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice number"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "number"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice number."))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "number."), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice number:"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "number:"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice number#"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "number#"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice number-"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "number-"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice num"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "num"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice num."))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "num."), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice num:"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "num:"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice num#"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "num#"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                //else if (headerTextline[i].ToLower().Contains("invoice num-"))
                                //{
                                //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //    if (string.IsNullOrEmpty(invoiceNo))
                                //        invoiceNo = Regex.Replace(GetNextElement(Word, "num-"), "[^a-zA-Z0-9 ]+", "");
                                //}
                                else if (headerTextline[i].ToLower().Contains("po location") || headerTextline[i].ToLower().Contains("p/o number"))
                                {
                                    string[] Word = headerTextline[i + 1].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                    if (string.IsNullOrEmpty(PoNo))
                                        PoNo = Word[0];
                                }
                                else if (headerTextline[i].ToLower().Contains("p.o. number:"))
                                {
                                    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                    if (string.IsNullOrEmpty(PoNo))
                                        PoNo = GetNextElement(Word, "Number:");
                                }
                                //});
                            }
                        }
                        decimal totalAount = 0;
                        try
                        {
                            totalAount = decimal.Parse(Amount);
                        }
                        catch
                        {
                            totalAount = 0;
                        }
                        ProcessBillViewModel processBillViewModel = new ProcessBillViewModel();
                        processBillViewModel.VendorName = VendorName;
                        processBillViewModel.InvoiceNo = invoiceNo;
                        processBillViewModel.InvoiceDate = Date;
                        processBillViewModel.DueDate = dueDate;
                        processBillViewModel.PoNo = PoNo;
                        processBillViewModel.Total = totalAount;
                        processBillViewModel.ImageName = Convert.ToString(imageName);
                        processBillViewModel.OriginalFileName = Invoice.FileName;
                        processBillViewModels.Add(processBillViewModel);
                        //});
                    }
                }
                else
                {
                    //    Parallel.ForEach(Invoices, Invoice =>
                    //{
                    foreach (var Invoice in Invoices)
                    {
                        string FileSaveName = string.Empty;
                        var imageName = Guid.NewGuid();
                        MemoryStream ms = new MemoryStream();
                        Invoice.CopyTo(ms);
                        byte[] fileBytes = ms.ToArray();
                        string base64 = Convert.ToBase64String(fileBytes);
                        ms.Dispose();
                        string extenstion = "pdf";
                        var fileName = Guid.NewGuid();
                        var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                        var ImagePath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                        if (!System.IO.Directory.Exists(folderPath))
                            System.IO.Directory.CreateDirectory(folderPath);
                        if (!System.IO.Directory.Exists(ImagePath))
                            System.IO.Directory.CreateDirectory(ImagePath);
                        System.IO.File.WriteAllBytes(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion)), Convert.FromBase64String(base64));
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
                        using (MagickImageCollection images = new MagickImageCollection())
                        {
                            images.Read(Path.Combine(folderPath, string.Format("{0}.{1}", fileName, extenstion)), magickReadSettings);
                            int pageNumber = 0;
                            foreach (MagickImage image in images)
                            {
                                string imagePath = Path.Combine(ImagePath, $"{imageName}.jpg");
                                image.Quality = 100;
                                image.ColorSpace = ColorSpace.Gray;
                                image.Threshold(new Percentage(60));
                                image.Despeckle();
                                image.ReduceNoise();
                                image.Sharpen();
                                image.Density = new Density(300);
                                image.ColorType = ColorType.TrueColor;
                                image.BackgroundColor = new MagickColor(255, 255, 255, 255);
                                image.Write(imagePath, MagickFormat.Jpg);
                                pageNumber++;
                                image.Dispose();
                            }
                            images.Dispose();
                        }
                        var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");
                        var pdfText = string.Empty;
                        var pdfTextVendor = string.Empty;

                        using (iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion))))
                        {
                            for (int page = 1; page <= reader.NumberOfPages; page++)
                            {
                                iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
                                pdfText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                            }
                        }

                        using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                        {
                            engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                            using (FileStream file = new FileStream(Path.Combine(ImagePath, $"{imageName}.jpg"), FileMode.Open))
                            {
                                using (var image = new Bitmap(file))
                                {
                                    using (var pix = PixConverter.ToPix(image))
                                    {
                                        using (var page = engine.Process(pix))
                                        {
                                            pdfTextVendor = page.GetText();
                                        }
                                    }

                                    image.Dispose();
                                }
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
                        //Parallel.For(0, headerTextline.Count, i =>
                        //{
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
                        for (int i = 0; i < headerTextline.Count; i++)
                        {
                            //if (headerTextline[i].ToLower().Contains("due date") || headerTextline[i].ToLower().Contains("date due"))
                            //    dueDate = ExtractDates(headerTextline[i]);
                            //else if (headerTextline[i].ToLower().Contains("date") || headerTextline[i].ToLower().Contains("invoice date") || headerTextline[i].ToLower().Contains("date of invoice"))
                            //    Date = ExtractDates(headerTextline[i]);
                            //else 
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
                                //string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                //if (headerTextline[i].Contains("\n"))
                                //{
                                //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                //    Amount = Word[1];
                                //}
                                //else
                                //{
                                //    var data = headerTextline[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                //    Amount = data[data.Count - 1];
                                //}
                                //if (Amount.Contains("$"))
                                //{
                                //    Amount = Amount.Replace("$", "");
                                //}
                            }
                            else if (headerTextlineForVendor[i].ToLower().Contains("balance due"))
                            {
                                var data = headerTextline[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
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
                            //else if (headerTextline[i].ToLower().Contains("invoice#"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    invoiceNo = Regex.Replace(GetNextElement(Word, "invoice#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice #:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    invoiceNo = Regex.Replace(GetNextElement(Word, "#:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice #"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice no"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice no:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice no-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice no-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("nvoice no."))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "nvoice no."), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number."))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number."), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number#"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice number-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice number-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num."))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num."), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num:"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num:"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num#"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num#"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            //else if (headerTextline[i].ToLower().Contains("invoice num-"))
                            //{
                            //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            //    if (string.IsNullOrEmpty(invoiceNo))
                            //        invoiceNo = Regex.Replace(GetNextElement(Word, "invoice num-"), "[^a-zA-Z0-9 ]+", "");
                            //}
                            else if (headerTextline[i].ToLower().Contains("po location") || headerTextline[i].ToLower().Contains("p/o number"))
                            {
                                string[] Word = headerTextline[i + 1].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                if (string.IsNullOrEmpty(PoNo))
                                    PoNo = Word[0];
                            }
                            else if (headerTextline[i].ToLower().Contains("p.o. number:"))
                            {
                                string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                if (string.IsNullOrEmpty(PoNo))
                                    PoNo = GetNextElement(Word, "Number:");
                            }
                            //});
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
                        ProcessBillViewModel processBillViewModel = new ProcessBillViewModel();
                        processBillViewModel.VendorName = VendorName;
                        processBillViewModel.InvoiceNo = invoiceNo;
                        processBillViewModel.InvoiceDate = Date;
                        processBillViewModel.DueDate = dueDate;
                        processBillViewModel.PoNo = PoNo;
                        processBillViewModel.Total = totalAmount;
                        processBillViewModel.ImageName = Convert.ToString(imageName);
                        processBillViewModel.OriginalFileName = Invoice.FileName;
                        processBillViewModels.Add(processBillViewModel);
                        //});
                    }
                }
                string requestBody = JsonConvert.SerializeObject(processBillViewModels, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Bills/CheckDuplicateBills", requestBody, tokenValue); // here new api call
                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bills - CheckDuplicateBills(Bills)  {ex}");
                return Json(response);
            }
        }

        public async Task<IActionResult> PaymentInformation(Guid invoiceId, Guid paymentid,string IsListLocation,string Type) 
        {

            try
            {
                ViewBag.Type = Type;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("VendorPayment/GetPaymentInformation?invoiceId=" + invoiceId + "&paymentid=" + paymentid, tokenValue);
                //response = _apiHelper.GetAsync("VendorPayment/Add?invoiceId=" + invoiceId+ "&paymentid=" + paymentid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PaymentInformationViewModel receivePaymentViewModel = JsonConvert.DeserializeObject<PaymentInformationViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    receivePaymentViewModel.PaymentDate = DateTime.Now;
                    return View(receivePaymentViewModel);
                }
                else
                {
                    return View(new PaymentInformationViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Bills - PaymentInformation  {ex.Message}");
                ViewBag.IsViewOnly = false;
                return View(new JobTicketViewModel());
            }
        }
        public async Task<IActionResult> GetAllInvoiceForPayment([DataSourceRequest] DataSourceRequest request, string SearchText, long vendorId, Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    Id = invoiceId,
                    VendorId = vendorId
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("VendorPayment/GetAllInvoiceForPayment", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ReceivePaymentDetailViewModelData objDataResponse = JsonConvert.DeserializeObject<ReceivePaymentDetailViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Bills - GetAllInvoiceForPayment  {ex.Message}");
                return Json(response);
            }

        }

        public async Task<IActionResult> SaveOrUpdateVendorPayment(PaymentInformationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("VendorPayment/Save", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"JobTicket - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }


        public async Task<IActionResult> ChangeApprovedStatus(List<Guid> bIdS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = bIdS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Bills/ChangeApprovedStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal != null && jtAmodal.Count > 0)
                    {
                        // Single Grid Approve / Reject
                        if (jtAmodal.Count == 1)
                        {
                            response.Code = jtAmodal.FirstOrDefault().Code;
                            response.Message = jtAmodal.FirstOrDefault().Message;
                            return Json(response);
                        }
                        else // Multiple Approve / Reject 
                        {
                            if (jtAmodal.All(r => r.Status == 1)) // All Success
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                                response.Code = (int)HttpStatusCode.OK;
                                response.Message = $"Bills No: {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                            {
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"Bills No: {FailedName} status change failed. Because {jtAmodal.FirstOrDefault()?.Message ?? "No specific error message."}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Any Failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Bills No: {ApprovedName} status changed to {statusText} successfully. And Bills No: {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Bills No: {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(ApprovedName))
                                {
                                    response.Message = $"Bills No: {ApprovedName} status changed to {statusText} successfully.";
                                }
                            }
                        }
                    }
                    return Json(response);

                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Bills - ApproveReject  {ex.Message}");
                return Json(response);
            }
        }
    }
}
