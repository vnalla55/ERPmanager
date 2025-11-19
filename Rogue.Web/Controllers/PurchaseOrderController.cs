using DocumentFormat.OpenXml.Spreadsheet;
using ImageMagick;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using PdfSharp.Drawing;
using PdfSharp.Pdf.IO;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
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
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Tesseract;
using ColorType = ImageMagick.ColorType;
using PdfDocument = UglyToad.PdfPig.PdfDocument;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class PurchaseOrderController : Controller
    {
        private readonly ILogger<PurchaseOrderController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IHostEnvironment _hostingEnvironment;
        private readonly IActionContextAccessor _actionContext;
        private readonly IHttpClientFactory _httpClientFactory;
        public PurchaseOrderController(ILogger<PurchaseOrderController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IHostEnvironment hostingEnvironment, IActionContextAccessor actionContext, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _hostingEnvironment = hostingEnvironment;
            _actionContext = actionContext;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Displays the main view for the Purchase order, including grid column configurations for various lists.
        /// </summary>
        /// <param name="isListlocation">
        /// A string parameter indicating view is call from listing page or add page for redirecting purpose.<br />
        /// This parameter is used to set a value in TempData for use in the view.<br />
        /// </param>
        /// /// <param name="isFromPayable">
        /// A bool parameter indicating view is call from listing payable or not for redirecting purpose.<br />
        /// This parameter is used to set a value in TempData for use in the view.<br />
        /// </param>
        /// /// <param name="tabIndex">
        /// A int parameter indicating view is call from listing page or add page for redirecting purpose.<br />
        /// This parameter is used to set a value in TempData for use in the view.<br />
        /// </param>
        /// <returns>
        /// The view associated with the Index action.<br />
        /// This method retrieves grid column configuration data for different grids, populates ViewBag properties with this data,<br />
        /// and returns the main view for the Purchases section.<br />
        /// </returns>
        /// <remarks>
        /// This method fetch grid view column data based on predefined grid names.<br />
        /// If the data retrieval is successful, it populates ViewBag properties with the relevant grid columns.<br />
        /// Otherwise, it sets these properties to null.<br />
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation, bool isFromPayable = false, int tabIndex = 1)
        {
            TempData["IsListLocation"] = isListlocation;
            TempData["IsFromPayable"] = isFromPayable;
            TempData["TabIndex"] = tabIndex;
            string poGridNames = "POList,POOpenList,POReadyToBatchList,POBatchList,POClosedList,InvoiceOnHoldList,InvoiceReadyToBatchList";
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var resList = await _apiHelper.GetAsync("Common/GetMultiGridViewColumnDynamic?gridNames=" + poGridNames, tokenValue);
            if (resList.Code == (int)HttpStatusCode.OK && resList.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(resList.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                ViewBag.CloumnPOList = gcdv.Where(p => p.GridName == "POList").ToList();
                ViewBag.CloumnPOOpenList = gcdv.Where(p => p.GridName == "POOpenList").ToList();
                ViewBag.CloumnPOReadyToBatchList = gcdv.Where(p => p.GridName == "POReadyToBatchList").ToList();
                ViewBag.CloumnPOBatchList = gcdv.Where(p => p.GridName == "POBatchList").ToList();
                ViewBag.CloumnPOClosedList = gcdv.Where(p => p.GridName == "POClosedList").ToList();
                ViewBag.CloumnInvoiceOnHold = gcdv.Where(p => p.GridName == "InvoiceOnHoldList").ToList();
                ViewBag.CloumnInvoiceReadyToBatch = gcdv.Where(p => p.GridName == "InvoiceReadyToBatchList").ToList();
                ViewBag.POListHighlightedColumn = gcdv
                         .Where(p => p.GridName == GridNamesEnum.POList.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.ColumnName)
                         .FirstOrDefault();
                ViewBag.POListColumnSortDirection = gcdv
                         .Where(p => p.GridName == GridNamesEnum.POList.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.SortDirection)
                         .FirstOrDefault();

                ViewBag.POOpenListHighlightedColumn = gcdv
                        .Where(p => p.GridName == GridNamesEnum.POOpenList.ToString() && p.IsSortApplicable == true)
                        .Select(p => p.ColumnName)
                        .FirstOrDefault();
                ViewBag.POOpenListColumnSortDirection = gcdv
                     .Where(p => p.GridName == GridNamesEnum.POOpenList.ToString() && p.IsSortApplicable == true)
                     .Select(p => p.SortDirection)
                     .FirstOrDefault();

                ViewBag.POClosedListHighlightedColumn = gcdv
                   .Where(p => p.GridName == GridNamesEnum.POClosedList.ToString() && p.IsSortApplicable == true)
                   .Select(p => p.ColumnName)
                   .FirstOrDefault();
                            ViewBag.POClosedListColumnSortDirection = gcdv
                 .Where(p => p.GridName == GridNamesEnum.POClosedList.ToString() && p.IsSortApplicable == true)
                 .Select(p => p.SortDirection)
                 .FirstOrDefault();

            }
            else
            {
                ViewBag.CloumnPOList = null;
                ViewBag.CloumnPOOpenList = null;
                ViewBag.CloumnPOReadyToBatchList = null;
                ViewBag.CloumnPOBatchList = null;
                ViewBag.CloumnPOClosedList = null;
                ViewBag.CloumnInvoiceOnHold = null;
                ViewBag.CloumnInvoiceReadyToBatch = null;
            }

            return View();
        }

        /// <summary>
        /// Displays the view for purchase order billing.
        /// </summary>
        /// <returns>
        /// The view associated with the POBilling action.<br />
        /// This method returns the default view for purchase order billing, typically used to display billing-related information.<br />
        /// </returns>
        public IActionResult POBilling()
        {
            return View();
        }

        /// <summary>
        /// Displays the view of list of purchase orders.
        /// </summary>
        /// <returns>
        /// The view associated with the PurchaseOrderList action.<br />
        /// This method returns the default view for listing purchase orders.<br />
        /// </returns>
        public IActionResult PurchaseOrderList()
        {
            return View();
        }

        /// <summary>
        /// Retrieves all purchase orders based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the purchase orders. If null or whitespace, no filtering is applied.</param>
        /// <returns>A JSON result containing the purchase orders data and total count if the operation is successful; 
        /// otherwise, returns an error response if an exception occurs.
        /// <br>If an exception occurs, it will log the error and return the response.</returns>
        [HttpPost]
        public async Task<IActionResult> GetAllPurchaseOrder([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PurchaseOrder/GetAllPuchaseOrder", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderListViewModelData objDataResponse = JsonConvert.DeserializeObject<PurchaseOrderListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - GetAllPurchaseOrder  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of purchase orders based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the purchase orders. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing the purchase orders data and total count if the operation is successful; otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllPOList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PurchaseOrder/GetPurchaseOrderList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POListViewModelData objDataResponse = JsonConvert.DeserializeObject<POListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - GetAllPOList  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of open purchase orders based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the open purchase orders. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing the open purchase orders data and total count if the operation is successful; otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllOpenPOList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PurchaseOrder/GetOpenPurchaseOrderList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POOpenListViewModelData objDataResponse = JsonConvert.DeserializeObject<POOpenListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - GetAllOpenPOList  {ex.Message}");
                return Json(response);
            }

        }

        //[HttpPost]
        //public IActionResult GetInvoicesOnHoldList([DataSourceRequest] DataSourceRequest request, string SearchText)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
        //        {
        //            searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
        //            request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
        //        };

        //        string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

        //        response = await _apiHelper.PostAsync("PurchaseOrder/GetInvoicesOnHoldList", requestBody, tokenValue);
        //        if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            InvoicesOnHoldListViewModelData objDataResponse = JsonConvert.DeserializeObject<InvoicesOnHoldListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
        //            var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
        //            return Json(result);
        //        }
        //        else
        //        {
        //            return Json(false);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;

        //        _logger.LogError($"PurchaseOrder - GetInvoicesOnHoldList  {ex}");
        //        return Json(response);
        //    }
        //}

        //[HttpPost]
        //public IActionResult GetInvoicesReadyToBatchList([DataSourceRequest] DataSourceRequest request, string SearchText)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
        //        {
        //            searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
        //            request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
        //        };

        //        string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

        //        response = await _apiHelper.PostAsync("PurchaseOrder/GetInvoicesReadyToBatchList", requestBody, tokenValue);
        //        if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            InvoicesReadyToBatchListViewModelData objDataResponse = JsonConvert.DeserializeObject<InvoicesReadyToBatchListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
        //            var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
        //            return Json(result);
        //        }
        //        else
        //        {
        //            return Json(false);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;

        //        _logger.LogError($"PurchaseOrder - GetInvoicesOnHoldList  {ex}");
        //        return Json(response);
        //    }
        //}


        /// <summary>
        /// Retrieves a list of purchase orders ready for batching based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the purchase orders. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing the purchase orders ready for batching data and total count if the operation is successful; 
        /// otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllBatchPOList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PurchaseOrder/GetReadyToBatchPurchaseOrderList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POReadyToBatchListViewModelData objDataResponse = JsonConvert.DeserializeObject<POReadyToBatchListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - GetAllBatchPOList  {ex.Message}");
                return Json(response);
            }

        }

        //[HttpPost]
        //public IActionResult GetAllSendToBill([DataSourceRequest] DataSourceRequest request, string SearchText)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
        //        {
        //            searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
        //            request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
        //        };

        //        string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

        //        response = await _apiHelper.PostAsync("PurchaseOrder/GetPurchaseOrderBatchList", requestBody, tokenValue);
        //        if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            POBatchListViewModelData objDataResponse = JsonConvert.DeserializeObject<POBatchListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
        //            var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
        //            return Json(result);
        //        }
        //        else
        //        {
        //            return Json(false);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = ex.Message;

        //        _logger.LogError($"PurchaseOrder - GetAllSendToBill  {ex.Message}");
        //        return Json(response);
        //    }

        //}

        /// <summary>
        /// Retrieves a list of closed purchase orders based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the closed purchase orders. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing the closed purchase orders data and total count if the operation is successful; otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllClose([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PurchaseOrder/GetPurchaseOrderClosedList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POClosedListViewModelData objDataResponse = JsonConvert.DeserializeObject<POClosedListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - GetAllClose  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Creates batch invoices for the specified list of PO invoice IDs.
        /// </summary>
        /// <param name="IdList">The list of PO invoice IDs to be batched.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the batch invoice creation.
        /// <br>Requires "Batch Invoices" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Batch Invoices" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Batch Invoices")]
        public async Task<IActionResult> BatchInvoice(List<Guid> IdList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                POBatchInvoicesCreationRequest generateInvoice = new POBatchInvoicesCreationRequest();
                generateInvoice.InvoiceIds.AddRange(IdList);

                string requestBody = JsonConvert.SerializeObject(generateInvoice, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PurchaseOrderBatchInvoices/CreateBatchesFromPOInvoices", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - BatchInvoice  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Sends a batch of purchase orders to Bill.com for processing based on the provided list of batch IDs.
        /// </summary>
        /// <param name="IdList">The list of batch IDs to be sent to Bill.com.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of sending the batches to Bill.com.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Send To Bill.Com" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Send To Bill.Com")]
        public async Task<IActionResult> SendToBill(List<Guid> IdList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                POBatchesSendToBillDotComRequest generateInvoice = new POBatchesSendToBillDotComRequest();
                generateInvoice.BatchIds.AddRange(IdList);

                string requestBody = JsonConvert.SerializeObject(generateInvoice, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PurchaseOrderBatchInvoices/POBatchesSendToBillDotCom", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - SendToBill  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the asset view for a purchase order based on the provided purchase ID and location flag.
        /// </summary>
        /// <param name="purchaseId">The ID of the purchase order to be converted to assets.</param>
        /// <param name="isListlocation">A flag indicating whether the action is call from list or add.</param>
        /// <param name="isFromPayable">A flag indicating whether the action is call from payable page.</param>
        /// <returns>Returns the view for converting the purchase order to assets.</returns>
        /// <remarks>
        /// Requires the user to have "POs To Asset" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("POs To Asset")]
        public async Task<IActionResult> POToAssets(Guid purchaseId, string isListlocation, bool isFromPayable = false)
        {
            TempData["IsFromPayable"] = isFromPayable;
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=POToAssets", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            TempData["IsListLocation"] = isListlocation;
            ViewBag.PurchaseOrederId = purchaseId;
            return View();
        }

        /// <summary>
        /// Retrieves a list of purchase orders to be converted to assets based on the provided search text, data source request, and purchase order ID.
        /// </summary>
        /// <param name="request">The data source request which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the purchase orders. If null or whitespace, no filtering is applied.</param>
        /// <param name="purchaseOrderId">The ID of the purchase order for which assets are being retrieved.</param>
        /// <returns>
        /// A JSON result containing the purchase orders to be converted to assets data and total count if the operation is successful; otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> POToAssetsList([DataSourceRequest] DataSourceRequest request, string SearchText, Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    PurchaseOrderId = purchaseOrderId,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("PurchaseOrder/GetPOsToAssetList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POsToAssetViewModelData objDataResponse = JsonConvert.DeserializeObject<POsToAssetViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - POToAssetsList  {ex.Message}");
                return Json(response);
            }
        }


        /// <summary>
        /// Displays the view for converting a purchase order to assets based on the provided purchase ID and item code ID.
        /// </summary>
        /// <param name="purchaseId">The ID of the purchase order to be converted to assets.</param>
        /// <param name="itemCodeId">The ID of the item code associated with the asset conversion.</param>
        /// <param name="location">home page redirect purposes.</param>
        /// <returns>Returns the view for converting the purchase order to assets.</returns>
        /// <remarks>
        /// Requires the user to have appropriate permissions for accessing the "POToAssetsConvert" grid view.
        /// </remarks>
        public async Task<IActionResult> POToAssetsConvert(Guid purchaseId, Guid itemCodeId, string IsListLocation = "Assets")
        {
            TempData["IsListLocation"] = IsListLocation;
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=POToAssetsConvert", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            ViewBag.PurchaseOrederId = purchaseId;
            ViewBag.ItemCodeId = itemCodeId;
            return View();
        }

        /// <summary>
        /// Retrieves a list of items to be converted from a purchase order to assets based on the provided search text, data source request, purchase order ID, and item code ID.
        /// </summary>
        /// <param name="request">The data source request which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the items. If null or whitespace, no filtering is applied.</param>
        /// <param name="purchaseOrderId">The ID of the purchase order from which items are being converted to assets.</param>
        /// <param name="itemCodeId">The ID of the item code associated with the asset conversion.</param>
        /// <returns>
        /// A JSON result containing the list of items to be converted to assets and the total count if the operation is successful; otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> POToAssetsConvertList([DataSourceRequest] DataSourceRequest request, string SearchText, Guid purchaseOrderId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    PurchaseOrderId = purchaseOrderId,
                    ItemCodeId = itemCodeId,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("PurchaseOrder/GetConvertPOsItemsToAssetList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ConvertPOsItemsToAssetViewModelData objDataResponse = JsonConvert.DeserializeObject<ConvertPOsItemsToAssetViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - POToAssetsConvertList  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Assigns assets to a purchase order based on the provided request details.
        /// </summary>
        /// <param name="request">The request containing details for assigning assets, including purchase order ID, purchase order detail ID, item code ID, and the count of items to assign.</param>
        /// <returns>
        /// A partial view containing the assigned assets if the operation is successful; otherwise, returns an empty partial view.
        /// <br>If an exception occurs, it will log the error and return an empty partial view.
        /// </returns>
        public async Task<IActionResult> AssignAssets(AssignAssetsRequest request)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                MultipleAssignAssetsViewModel multiAssignAssets = new MultipleAssignAssetsViewModel();
                response = await _apiHelper.GetAsync("PurchaseOrder/AddAssignAssets?purchaseOrderId=" + request.PurchaseOrderId + "&purchaseOrderDetailId=" + request.PurchaseOrderDetailId + "&itemCodeId=" + request.ItenCodeId + "&selectedItemCount=" + request.ItemCount, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    for (int i = 0; i < request.ItemCount; i++)
                    {
                        AssignAssetsViewModel assignAssetsViewModel = JsonConvert.DeserializeObject<AssignAssetsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                        assignAssetsViewModel.PlacedInServiceDate = DateTime.Now;
                        multiAssignAssets.AssignAssets.Add(assignAssetsViewModel);
                    }
                    return PartialView("_MultipleAssignAssets", multiAssignAssets);
                }
                else
                {
                    return PartialView("_MultipleAssignAssets", multiAssignAssets);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - AssignAssets  {ex}");
                MultipleAssignAssetsViewModel multiAssignAssets = new MultipleAssignAssetsViewModel();
                return PartialView("_MultipleAssignAssets", multiAssignAssets);
            }

        }

        /// <summary>
        /// Saves the assigned assets details for a purchase order based on the provided model.
        /// </summary>
        /// <param name="request">The model containing details of multiple assigned assets to be saved. <see cref="MultipleAssignAssetsViewModel"/></param>
        /// <returns>
        /// A JSON result indicating the success or failure of saving the assigned assets. 
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> SaveAssignAssets(MultipleAssignAssetsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/SaveAssignAssetsFromPO", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - SaveAssignAssets  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and prepares the view for the assignment of assets, including dynamic grid column configurations.
        /// </summary>
        /// <returns>
        /// The view containing the grid for assigning assets. The grid's column configuration is dynamically retrieved based on the specified grid name.
        /// </returns>
        public async Task<IActionResult> AssignAssetsList(Guid purchaseId, Guid itemId)
        {
            ViewBag.PurchaseOrederId = purchaseId;
            ViewBag.ItemCodeId = itemId;
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AssignAssetsGrid", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            return View();
        }

        /// <summary>
        /// Saves the dynamic grid column configurations for the Assign Assets grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of saving the grid column configurations.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        public async Task<IActionResult> SaveGridColumnAssignAssetsDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "AssignAssetsGrid";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);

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
                _logger.LogError($"PurchaseOrder - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configurations for the Assign Assets grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column configurations if the operation is successful; otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        public async Task<IActionResult> GetGridColumnAssignAssetsDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AssignAssetsGrid", tokenValue);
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
                _logger.LogError($"PurchaseOrder - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of assigned assets based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the assigned assets. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing the assigned assets data and total count if the operation is successful; 
        /// otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAssignAssetsList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PurchaseOrder/AssignedAssetList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssignedAssetListViewModelData objDataResponse = JsonConvert.DeserializeObject<AssignedAssetListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - GetAssignAssetsList  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for creating a new purchase order.
        /// </summary>
        /// <param name="isListlocation">A flag indicating wether this action is call from list location or add location.</param>
        /// <returns>
        /// The view for creating a purchase order, populated with data if successful; otherwise, returns a new empty view model.
        /// <br>If an exception occurs, it will log the error and return a new empty view model.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Add" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> CreatePurchaseOrder(string isListlocation, bool isFromPayable = false, int tabIndex = 1)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                TempData["IsFromPayable"] = isFromPayable;
                TempData["TabIndex"] = tabIndex;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderViewModel purchaseOrderViewModel = JsonConvert.DeserializeObject<PurchaseOrderViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    purchaseOrderViewModel.RequestDate = DateTime.Now;
                    if (purchaseOrderViewModel.POInvoice == null)
                        purchaseOrderViewModel.POInvoice = new VendorUploadedInvoiceViewModel();
                    purchaseOrderViewModel.POInvoice.ServiceDate = purchaseOrderViewModel.POInvoice.ServiceDate == null ? DateTime.Now : purchaseOrderViewModel.POInvoice.ServiceDate;
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    ViewBag.IsInvoiceDetailShow = false;
                    ViewBag.IsInvoiceItemReceipt = false;
                    return View(purchaseOrderViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    return View(new PurchaseOrderViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - CreatePurchaseOrder  {ex.Message}");
                return View(new ItemCodeViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a purchase order based on the provided view model.
        /// </summary>
        /// <param name="request">The model containing the details of the purchase order to be saved or updated. <see cref="PurchaseOrderViewModel"/></param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save or update operation.
        /// <br>If the request contains invalid data, it will return a bad request response with an appropriate error message.
        /// <br>If an exception occurs, it will log the error and return an internal server error response.
        /// </returns>
        /// <remarks>
        /// The method validates the request data to ensure all required fields are filled and no duplicate items are present before proceeding with the save or update operation.
        /// </remarks>
        public IActionResult SaveOrUpdate(PurchaseOrderViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();

            if (request.PurchaseOrderDetailViewModels.Any(x => x.UOMforCustomerAndVendorId == Guid.Empty))
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                response.Message = "Please select UOM for item before saving.";
                return Json(response);
            }

            var query = request.PurchaseOrderDetailViewModels.GroupBy(x => x.ItemCodeId)
              .Where(g => g.Count() > 1)
              .Select(y => y.Key)
              .ToList();
            if (query.Count > 0)
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                response.Message = "Same item cannot be selected multiple times.";
                return Json(response);
            }
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {
                    { new StringContent(request.PurchaseOrderId.ToString()), "PurchaseOrderId" },
                    { new StringContent(request.PurchaseOrderNo), "PurchaseOrderNo" },
                    { new StringContent(request.RequestDate.ToString()), "RequestDate" },
                    { new StringContent(request.PORecurringTypeId.ToString()), "PORecurringTypeId" },
                    { new StringContent(request.CustomerId.ToString()), "CustomerId" },
                    { new StringContent(request.SubCustomerId.ToString()), "SubCustomerId" },
                     { new StringContent(request.CustomerForemanId.ToString()), "CustomerForemanId" },
                    //{ new StringContent(request.BillableId.ToString()), "BillableId" },
                    { new StringContent(request.VendorId.ToString()), "VendorId" },
                    { new StringContent(request.PaymentMethodId.ToString()), "PaymentMethodId" },
                    { new StringContent(request.BranchLocationId.ToString()), "BranchLocationId" },
                    { new StringContent(request.LeaseLocationId.ToString()), "LeaseLocationId" },
                    { new StringContent(request.POName.ToString()), "POName" },
                    { new StringContent(request.PrinterOverrideName!=null?request.PrinterOverrideName:string.Empty), "PrinterOverrideName" },
                    { new StringContent(request.BillingTypeId.ToString()), "BillingTypeId" },
                    { new StringContent(request.ProjectId.ToString()), "ProjectId" },

                };
                multiContent.Add(new StringContent(request.SalesTaxId.ToString()), "SalesTaxId");
                multiContent.Add(new StringContent(request.SalesTaxPercentage.ToString()), "SalesTaxPercentage");
                multiContent.Add(new StringContent(request.SalesTaxAmount.ToString()), "SalesTaxAmount");
                if (request.Description != null)
                    multiContent.Add(new StringContent(request.Description.ToString()), "Description");
                multiContent.Add(new StringContent(request.SubTotal.ToString()), "SubTotal");
                multiContent.Add(new StringContent(request.GrandTotal.ToString()), "GrandTotal");
                multiContent.Add(new StringContent(request.IsSaveAsDraft.ToString()), "IsSaveAsDraft");
                if (request.ApprovedStatus != 0)
                    multiContent.Add(new StringContent(request.ApprovedStatus.ToString()), "ApprovedStatus");
                if (request.ApprovedBy != null)
                    multiContent.Add(new StringContent(request.ApprovedBy.ToString()), "ApprovedBy");
                if (request.RejectReason != null)
                    multiContent.Add(new StringContent(request.RejectReason.ToString()), "RejectReason");

                if (request.PurchaseOrderDetailViewModels != null && request.PurchaseOrderDetailViewModels.Count > 0)
                {
                    for (int i = 0; i < request.PurchaseOrderDetailViewModels.Count; i++)
                    {
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].PurchaseOrderDetailId.ToString()), "PurchaseOrderDetailViewModels[" + i + "].PurchaseOrderDetailId");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].PurchaseOrderId.ToString()), "PurchaseOrderDetailViewModels[" + i + "].PurchaseOrderId");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].ItemCodeId.ToString()), "PurchaseOrderDetailViewModels[" + i + "].ItemCodeId");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].IsRogueAsset.ToString()), "PurchaseOrderDetailViewModels[" + i + "].IsRogueAsset");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].Qty.ToString()), "PurchaseOrderDetailViewModels[" + i + "].Qty");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].UOMforCustomerAndVendorId.ToString()), "PurchaseOrderDetailViewModels[" + i + "].UOMforCustomerAndVendorId");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].UnitPrice.ToString()), "PurchaseOrderDetailViewModels[" + i + "].UnitPrice");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].ReceivedQty.ToString()), "PurchaseOrderDetailViewModels[" + i + "].ReceivedQty");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].Tax.ToString()), "PurchaseOrderDetailViewModels[" + i + "].Tax");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].AdditionalFees.ToString()), "PurchaseOrderDetailViewModels[" + i + "].AdditionalFees");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].Total.ToString()), "PurchaseOrderDetailViewModels[" + i + "].Total");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].IsBillable.ToString()), "PurchaseOrderDetailViewModels[" + i + "].IsBillable");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].IsApplyTax.ToString()), "PurchaseOrderDetailViewModels[" + i + "].IsApplyTax");
                        if (request.PurchaseOrderDetailViewModels[i].GLCode != null)
                            multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].GLCode.ToString()), "PurchaseOrderDetailViewModels[" + i + "].GLCode");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].SalesTax.ToString()), "PurchaseOrderDetailViewModels[" + i + "].SalesTax");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].CitySalesTax.ToString()), "PurchaseOrderDetailViewModels[" + i + "].CitySalesTax");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].TerpTax.ToString()), "PurchaseOrderDetailViewModels[" + i + "].TerpTax");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].StateTax.ToString()), "PurchaseOrderDetailViewModels[" + i + "].StateTax");
                        multiContent.Add(new StringContent(request.PurchaseOrderDetailViewModels[i].EnvironmentalFees.ToString()), "PurchaseOrderDetailViewModels[" + i + "].EnvironmentalFees");
                    }
                }

                if (request.PurchaseOrderTaxDetailRequests != null && request.PurchaseOrderTaxDetailRequests.Count > 0)
                {
                    for (int i = 0; i < request.PurchaseOrderTaxDetailRequests.Count; i++)
                    {
                        multiContent.Add(new StringContent(request.PurchaseOrderTaxDetailRequests[i].TaxId.ToString()), "PurchaseOrderTaxDetailRequests[" + i + "].TaxId");
                        multiContent.Add(new StringContent(request.PurchaseOrderTaxDetailRequests[i].TaxValue.ToString()), "PurchaseOrderTaxDetailRequests[" + i + "].TaxValue");
                        multiContent.Add(new StringContent(request.PurchaseOrderTaxDetailRequests[i].IsUsed.ToString()), "PurchaseOrderTaxDetailRequests[" + i + "].IsUsed");
                    }
                }

                var categoryArray = request.AsignedToIds.ToArray();
                var jsoncategoryArray = JsonConvert.SerializeObject(categoryArray);
                if (request.AsignedToIds != null)
                {
                    //multiContent.Add(new StringContent(jsoncategoryArray), "AsignedToIds");
                    multiContent.Add(new StringContent(jsoncategoryArray), "StrAsignedToIds");
                }


                if (request.PurchaseOrderDocumentsViewModels != null && request.PurchaseOrderDocumentsViewModels.Count > 0)
                {
                    for (int m = 0; m < request.PurchaseOrderDocumentsViewModels.Count; m++)
                    {
                        if (request.PurchaseOrderDocumentsViewModels[m].file != null)
                        {
                            var fileContent = new ByteArrayContent(GetFileBytes(request.PurchaseOrderDocumentsViewModels[m].file));
                            fileContent.Headers.ContentType =
                                MediaTypeHeaderValue.Parse("multipart/form-data");
                            // multiContent.Add(fileContent, "PurchaseOrderDocumentsViewModels[" + m + "].file", request.PurchaseOrderDocumentsViewModels[m].file.Name);
                            multiContent.Add(fileContent, "PurchaseOrderDocumentsViewModels[" + m + "].file", request.PurchaseOrderDocumentsViewModels[m].file.FileName);
                            multiContent.Add(new StringContent(""), "PurchaseOrderDocumentsViewModels[" + m + "].FileName");
                        }
                        else
                        {
                            multiContent.Add(new StringContent(request.PurchaseOrderDocumentsViewModels[m].DocumentId.ToString()), "PurchaseOrderDocumentsViewModels[" + m + "].DocumentId");
                            multiContent.Add(new StringContent(request.PurchaseOrderDocumentsViewModels[m].FileName.ToString()), "PurchaseOrderDocumentsViewModels[" + m + "].FileName");
                        }
                    }
                }

                response = _apiHelper.PostFormDataAsync(multiContent, "PurchaseOrder/Save", tokenValue).Result;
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

                _logger.LogError($"PurchaseOrder - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a purchase order for editing based on the provided purchase order ID.
        /// </summary>
        /// <param name="purchaseOrderId">The ID of the purchase order to be edited.</param>
        /// <param name="isListlocation">A flag indicating if the location is a list location.</param>
        /// <returns>
        /// A view displaying the purchase order details for editing.
        /// <br>If the purchase order data is successfully retrieved, the method returns a view with the populated model.
        /// <br>If an exception occurs, it logs the error and returns a JSON response indicating an internal server error.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string purchaseOrderId, string isListlocation, bool isOpenFromBillClosed = false, bool IsFromPayable = false, int tabIndex = 1)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ViewBag.isOpenFromBillClosed = isOpenFromBillClosed;
                TempData["IsListLocation"] = isListlocation;
                TempData["IsFromPayable"] = IsFromPayable;
                TempData["TabIndex"] = tabIndex;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/Edit?purchaseOrderId=" + purchaseOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderViewModel purchaseOrderViewModel = JsonConvert.DeserializeObject<PurchaseOrderViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    ViewBag.IsAddUpdateText = "Update";
                    if (purchaseOrderViewModel.POInvoice == null)
                        purchaseOrderViewModel.POInvoice = new VendorUploadedInvoiceViewModel();
                    purchaseOrderViewModel.POInvoice.ServiceDate = purchaseOrderViewModel.POInvoice.ServiceDate == null ? DateTime.Now : purchaseOrderViewModel.POInvoice.ServiceDate;
                    ViewBag.IsInvoiceDetailShow = purchaseOrderViewModel.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? true : false;
                    ViewBag.IsInvoiceItemReceipt = true;
                    return View("CreatePurchaseOrder", purchaseOrderViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a purchase order based on the provided purchase order ID for detailed viewing.
        /// </summary>
        /// <param name="purchaseOrderId">The ID of the purchase order to be viewed in detail.</param>
        /// <returns>
        /// A view displaying the details of the purchase order.
        /// <br>If the purchase order data is successfully retrieved, the method returns a view with the populated model.
        /// <br>If an exception occurs, it logs the error and returns a JSON response indicating an internal server error.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "DetailView" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string purchaseOrderId, bool isFromPayable = false)
        {
            TempData["IsFromPayable"] = isFromPayable;
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/Edit?purchaseOrderId=" + purchaseOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderViewModel purchaseOrderViewModel = JsonConvert.DeserializeObject<PurchaseOrderViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (purchaseOrderViewModel.POInvoice == null)
                        purchaseOrderViewModel.POInvoice = new VendorUploadedInvoiceViewModel();
                    purchaseOrderViewModel.POInvoice.ServiceDate = purchaseOrderViewModel.POInvoice.ServiceDate == null ? DateTime.Now : purchaseOrderViewModel.POInvoice.ServiceDate;
                    ViewBag.IsInvoiceDetailShow = purchaseOrderViewModel.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? true : false;
                    return View(purchaseOrderViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - DetailView  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and returns a list of item descriptions based on the provided vendor ID.
        /// </summary>
        /// <param name="id">The ID of the vendor used to fetch item descriptions.</param>
        /// <returns>
        /// A JSON object containing the list of item descriptions for the specified vendor.
        /// <br>If an exception occurs, the exception is logged and an error response is returned with a status code of 500 (Internal Server Error).
        /// </returns>
        public async Task<IActionResult> ItemdescriptionFill(long id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/FillItemDescription?vendorId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> listItems = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = listItems });
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                ViewBag.IsAddUpdateText = "Update";
                _logger.LogError($"PurchaseOrder - ItemdescriptionFill  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and returns the details of an item based on the provided item code ID and vendor ID.
        /// </summary>
        /// <param name="id">The ID of the item code to fetch details for.</param>
        /// <param name="vendorId">The ID of the vendor associated with the item code.</param>
        /// <returns>
        /// A JSON object containing the details of the specified item.
        /// <br>If an exception occurs, the exception is logged and an error response is returned with a status code of 500 (Internal Server Error).
        /// </returns>
        public async Task<IActionResult> GetItemDetail(string id, long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetItemDetail?itemCodeId=" + id + "&vendorId=" + vendorId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemDetailViewModel itemDetailViewModel = JsonConvert.DeserializeObject<ItemDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = itemDetailViewModel });
                }
                return Json(new { data = new ItemDetailViewModel() });
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - GetItemDetail  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and returns the price of an item based on the provided vendor ID, item code ID, and unit of measure ID.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor associated with the item.</param>
        /// <param name="itemCodeId">The ID of the item code to get the price for.</param>
        /// <param name="unitOfMeasureId">The ID of the unit of measure for the item.</param>
        /// <returns>
        /// A JSON object containing the price of the specified item.
        /// <br>If an exception occurs, the exception is logged and an error response is returned with a status code of 500 (Internal Server Error).
        /// </returns>
        public async Task<IActionResult> GetItemRate(long vendorId, string itemCodeId, string unitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetPrice?vendorId=" + vendorId + "&itemCodeId=" + itemCodeId + "&unitOfMeasureId=" + unitOfMeasureId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectQuoteUOMTypeModel itemDetailViewModel = JsonConvert.DeserializeObject<ProjectQuoteUOMTypeModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //decimal itemDetailViewModel = JsonConvert.DeserializeObject<decimal>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { Data = itemDetailViewModel });
                }
                else
                {
                    return Json(new { Data = 0 });
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - GetItemRate  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and returns the details of an item for a given vendor and displays them in a partial view.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which item details are to be retrieved.</param>
        /// <returns>
        /// A partial view containing the item details based on given vendor.
        /// <br>If an exception occurs, it is logged and the exception is rethrown, resulting in an internal server error.
        /// </returns>
        public async Task<IActionResult> AddItemDetails(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrderDetailViewModel model = new PurchaseOrderDetailViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AddPurchaseOrderDetail?vendorId=" + vendorId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    model = JsonConvert.DeserializeObject<PurchaseOrderDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                }
                return PartialView("_ItemsDetails", model);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - AddItemDetails  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Approves or rejects a purchase order based on the provided id,status and reason.
        /// </summary>
        /// <param name="id">The unique identifier of the purchase order.</param>
        /// <param name="status">The approval status to be set (e.g., approved or rejected).</param>
        /// <param name="reason">Optional reason for rejection (if applicable).</param>
        /// <returns>
        /// A JSON response indicating the result of the approval or rejection process.
        /// <br>If an exception occurs, it is logged and the response indicates an error.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Approve/Reject" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> PurchaseOrderApproveReject(List<Guid> poidS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = poidS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PurchaseOrder/ChangeApprovedStatus", requestBody, tokenValue);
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
                                response.Message = $"Purchase Order No: {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                            {
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"Purchase Order No: {FailedName} status change failed. Because {jtAmodal.FirstOrDefault()?.Message ?? "No specific error message."}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Any Failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Purchase Order No: {ApprovedName} status changed to {statusText} successfully. And Purchase Order No: {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Purchase Order No: {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(ApprovedName))
                                {
                                    response.Message = $"Purchase Order No: {ApprovedName} status changed to {statusText} successfully.";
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
                _logger.LogError($"PurchaseOrder - PurchaseOrderApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects an invoice based on the provided id,status and reason.
        /// </summary>
        /// <param name="id">The unique identifier of the invoice.</param>
        /// <param name="status">The approval status to be set (e.g., approved or rejected).</param>
        /// <param name="reason">Optional reason for rejection (if applicable).</param>
        /// <returns>
        /// A JSON response indicating the result of the approval or rejection process.
        /// <br>If an exception occurs, it is logged and the response indicates an error.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Invoice Approve/Reject" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Invoice Approve/Reject")]
        public async Task<IActionResult> InvoiceApproveReject(List<Guid> invidS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = invidS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PurchaseOrder/ChangeVendorUplodedPOApprovedStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        response.Message = $"Bills: {ApprovedName} status changed to {statusText} successfully.";
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Bills: {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Bills: {ApprovedName} status changed to {statusText} successfully. " +
                                               $"Bills: {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Bills: {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Bills: {ApprovedName} status changed to {statusText} successfully.";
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
                _logger.LogError($"PurchaseOrder - InvoiceApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Archives a purchase order manually based on the provided ID.
        /// </summary>
        /// <param name="id">The unique identifier of the purchase order to be archived.</param>
        /// <returns>
        /// A JSON response indicating the result of the archive operation.
        /// <br>If an exception occurs, it is logged and the response indicates an error.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Archive" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Archive")]
        public async Task<IActionResult> PurchaseOrderManualuAchive(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PurchaseOrder/IsMauallyAchive?purchaseOrderId=" + id, "", tokenValue);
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
                _logger.LogError($"PurchaseOrder - PurchaseOrderManualuAchive  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays a list of items for a given purchase order id.
        /// </summary>
        /// <param name="id">The unique identifier of the purchase order.</param>
        /// <param name="poNo">The purchase order number.</param>
        /// <param name="PoName">The name of the purchase order.</param>
        /// <returns>
        /// A partial view containing the details of the items in the purchase order.
        /// <br>If an exception occurs, the exception is logged and an empty list is returned.
        /// </returns>
        public async Task<IActionResult> GetItemDetails(Guid id, string poNo, string PoName)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetPurchaseOrderItemListByPOId?purchaseOrderId=" + id, tokenValue);
                ViewBag.PoNo = poNo;
                ViewBag.PoName = PoName;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<PurchaseOrderItemListViewModel> purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<List<PurchaseOrderItemListViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return PartialView("_ItemDetail", purchaseOrderItemListViewModels);
                }
                else
                {
                    return PartialView("_ItemDetail", new List<PurchaseOrderItemListViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - GetItemDetails  {ex.Message}");
                return PartialView("_ItemDetail", new List<PurchaseOrderItemListViewModel>());
            }

        }

        /// <summary>
        /// Retrieves and displays the remaining quantity details for a specified item in a purchase order.
        /// </summary>
        /// <param name="id">The unique identifier of the purchase order.</param>
        /// <param name="itemCodeId">The unique identifier of the item code.</param>
        /// <param name="ItemDescription">The description of the item.</param>
        /// <returns>
        /// A partial view containing the remaining quantity details of the specified item in the purchase order.
        /// <br>If an exception occurs, the exception is logged and an empty list is returned.
        /// </returns>
        public async Task<IActionResult> GetItemDetailRemainingQty(Guid id, Guid itemCodeId, string ItemDescription)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetItemDetailRemainingQty?purchaseOrderId=" + id + "&itemCodeId=" + itemCodeId, tokenValue);
                ViewBag.ItemDescription = ItemDescription;
                //ViewBag.PoName = PoName;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<PurchaseItemDetailReceivedQtyViewModel> purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<List<PurchaseItemDetailReceivedQtyViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return PartialView("_ItemDetailReceivedQty", purchaseOrderItemListViewModels);
                }
                else
                {
                    return PartialView("_ItemDetailReceivedQty", new List<PurchaseItemDetailReceivedQtyViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - GetItemDetailRemainingQty  {ex.Message}");
                return PartialView("_ItemDetailReceivedQty", new List<PurchaseItemDetailReceivedQtyViewModel>());
            }

        }

        /// <summary>
        /// Saves the received quantity details for items in a purchase order.
        /// </summary>
        /// <param name="models">A list of <see cref="PurchaseItemDetailReceivedQtyViewModel"/> containing the received quantity details to be saved.</param>
        /// <returns>
        /// A JSON response indicating the result of the save operation.
        /// <br>If an exception occurs, the exception is logged and an error response is returned.
        /// </returns>
        public async Task<IActionResult> SavePurchaseItemDetailReceivedQty(List<PurchaseItemDetailReceivedQtyViewModel> models)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(models, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/SavePurchaseItemDetailReceivedQty", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - SavePurchaseItemDetailReceivedQty  {ex.Message}");
            }
            return Json(response);
        }

        /// <summary>
        /// Retrieves the billed out item details for a specific purchase order.
        /// </summary>
        /// <param name="id">The ID of the purchase order.</param>
        /// <param name="poNo">The purchase order number.</param>
        /// <param name="PoName">The name associated with the purchase order.</param>
        /// <returns>
        /// A partial view with a list of <see cref="PurchaseOrderBilledOutItemListViewModel"/> representing the billed out items.
        /// <br>If an exception occurs, the exception is logged and an empty list is returned in the partial view.
        /// </returns>
        public async Task<IActionResult> GetItemBilledOut(Guid id, string poNo, string PoName)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetBilledOutItemListByPOId?purchaseOrderId=" + id, tokenValue);
                ViewBag.PoNo = poNo;
                ViewBag.PoName = PoName;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<PurchaseOrderBilledOutItemListViewModel> purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<List<PurchaseOrderBilledOutItemListViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return PartialView("_ItemBilledOutDetail", purchaseOrderItemListViewModels);
                }
                else
                {
                    return PartialView("_ItemBilledOutDetail", new List<PurchaseOrderBilledOutItemListViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - GetItemBilledOut  {ex.Message}");
                return PartialView("_ItemBilledOutDetail", new List<PurchaseOrderBilledOutItemListViewModel>());
            }

        }

        // OLD Batch Details popup code.
        //public IActionResult GetBatchDetail(Guid id, string batchNo)
        //{
        //    try
        //    {
        //        ApiResponseModel response = new ApiResponseModel();
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        response = await _apiHelper.GetAsync("PurchaseOrder/GetPurchaseOrderBillableListByBatchId?batchId=" + id, tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            List<PurchaseOrderBillableListViewModel> billableListViewModels = JsonConvert.DeserializeObject<List<PurchaseOrderBillableListViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
        //            ViewBag.BatchNo = batchNo;
        //            return PartialView("_BatchDetail", billableListViewModels);
        //        }
        //        else
        //        {
        //            return PartialView("_BatchDetail", new List<PurchaseOrderBillableListViewModel>());
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"PurchaseOrder - AddReserve  {ex.Message}");
        //        return PartialView("_BatchDetail", new List<PurchaseOrderBillableListViewModel>());
        //    }

        //}

        /// <summary>
        /// Retrieves the list of invoices associated with a specific purchase order.
        /// </summary>
        /// <param name="id">The ID of the purchase order.</param>
        /// <param name="poNo">The purchase order number.</param>
        /// <param name="PoName">The name associated with the purchase order.</param>
        /// <returns>
        /// A partial view with a list of <see cref="PurchaseOrderInvoiceListViewModel"/> representing the purchase order invoices.
        /// <br>If an exception occurs, the exception is logged and an empty list is returned in the partial view.
        /// </returns>
        public async Task<IActionResult> GetPurchaseOrderInvoices(Guid id, string poNo, string PoName)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrderInvoice/GetPurchaseOrderInvoices?purchaseOrderId=" + id, tokenValue);
                ViewBag.PoNo = poNo;
                ViewBag.PoName = PoName;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<PurchaseOrderInvoiceListViewModel> purchaseOrderInvoiceLists = JsonConvert.DeserializeObject<List<PurchaseOrderInvoiceListViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return PartialView("_PurchaseInvoices", purchaseOrderInvoiceLists);
                }
                else
                {
                    return PartialView("_PurchaseInvoices", new List<PurchaseOrderInvoiceListViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - GetPurchaseOrderInvoices  {ex.Message}");
                return PartialView("_PurchaseInvoices", new List<PurchaseOrderInvoiceListViewModel>());
            }

        }

        /// <summary>
        /// Deletes a document associated with a specific ID.
        /// </summary>
        /// <param name="id">The ID of the document to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the delete operation.
        /// <br>If an exception occurs, the exception is logged and an appropriate response is returned.
        /// </returns>
        public async Task<IActionResult> DeleteFile(long id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("PurchaseOrder/DeleteDocument?documentId=" + id, tokenValue);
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
                _logger.LogError($"PurchaseOrder - DeleteFile  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves item classes for a given category ID and returns them as a JSON response.
        /// </summary>
        /// <param name="categoryId">The ID of the category to filter item classes.</param>
        /// <returns>
        /// A JSON response containing the list of item classes for the specified category.
        /// <br>If an exception occurs, it is logged, and an appropriate response is returned.
        /// </returns>
        public async Task<IActionResult> FillItemClassDdl()
        {
            //TODO:Change Api
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemClass/FillItemClassByCategoryId", tokenValue);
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
                _logger.LogError($"ItemCodes - FillItemClassDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the list of customer representatives for a given customer ID and returns them as a JSON response.
        /// </summary>
        /// <param name="customerId">The ID of the customer to filter representatives.</param>
        /// <returns>
        /// A JSON response containing the list of customer representatives for the specified customer.
        /// <br>If an exception occurs, it is logged, and an appropriate response is returned.
        /// </returns>
        public async Task<IActionResult> FillCustomerForemanDdl(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerForeman/GetCustomerRepresentativeList?CustomerId=" + customerId, tokenValue);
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
                _logger.LogError($"ItemCodes - FillItemClassDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Converts the content of an uploaded file to a byte array.
        /// </summary>
        /// <param name="file">The file to be converted to a byte array.</param>
        /// <returns>
        /// A byte array containing the contents of the file.
        /// <br>If the file cannot be read, an empty byte array is returned.
        /// </returns>
        private byte[] GetFileBytes(IFormFile file)
        {
            Stream sr = file.OpenReadStream();
            BinaryReader br = new BinaryReader(sr);
            return br.ReadBytes((Int32)sr.Length);
        }

        /// <summary>
        /// Retrieves a list of job pay types as enum values and their corresponding names.
        /// </summary>
        /// <returns>
        /// A JSON representation of a list of <see cref="EnumModel"/> instances.
        /// <br>Each instance contains an integer value and the name of an enumeration member from <see cref="ApprovedStatusEnum"/>.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves a list of purchase order status types as enum values and their corresponding names.
        /// </summary>
        /// <returns>
        /// A JSON representation of a list of <see cref="EnumModel"/> instances.
        /// <br>Each instance contains an integer value and the name of an enumeration member from <see cref="POStatusEnum"/>.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilters()
        {
            List<EnumModel> enumJobPayType = ((POStatusEnum[])Enum.GetValues(typeof(POStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves a list of approved status types as enum values and their corresponding names, excluding the "Draft" status.
        /// </summary>
        /// <returns>
        /// A JSON representation of a list of <see cref="EnumModel"/> instances.
        /// <br>Each instance contains an integer value and the name of an enumeration member from <see cref="ApprovedStatusEnum"/>.
        /// <br>Excludes the status with the value corresponding to <see cref="ApprovedStatusEnum.Draft"/>.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilterInv()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(p => p.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves a list of batch status types as enum values and their corresponding names.
        /// </summary>
        /// <returns>
        /// A JSON representation of a list of <see cref="EnumModel"/> instances.
        /// <br>Each instance contains an integer value and the name of an enumeration member from <see cref="BatchStatusEnum"/>.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilterBatchStatus()
        {
            List<EnumModel> enumJobPayType = ((BatchStatusEnum[])Enum.GetValues(typeof(BatchStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Downloads a document (invoice) based on the provided invoice ID.
        /// </summary>
        /// <param name="invoiceId">The ID of the invoice to be downloaded.</param>
        /// <param name="isListlocation">Indicates whether the action call from list location or add location for redirection purpose.</param>
        /// <returns>
        /// A file download response if the document is successfully retrieved; otherwise, redirects to the "Index" action.
        /// </returns>
        /// <remarks>
        /// Requires the "Download Invoice" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Download Invoice")]
        public async Task<IActionResult> DownloadDocument(Guid invoiceId, string isListlocation)
        {
            //TempData["IsListLocation"] = isListlocation;
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/DownloadVendorPOInvoice?InvoiceId=" + invoiceId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(response.Data);
                    return File(bytes, GetContentType(response.Data), Path.GetFileName(response.Data));
                }
                //return View("Index");
                return RedirectToAction("Index", new { isListlocation = "No" });
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrderInvoice - DownloadDocument  {ex.Message}");
                //return View("Index");
                return RedirectToAction("Index", new { isListlocation = "No" });
            }
        }

        /// <summary>
        /// Retrieves and displays the comments for a specific invoice.
        /// </summary>
        /// <param name="id">The ID of the invoice for which comments are to be retrieved.</param>
        /// <param name="poNo">The purchase order number associated with the invoice.</param>
        /// <param name="invNo">The invoice number.</param>
        /// <returns>
        /// A partial view containing the list of comments if the retrieval is successful; otherwise, an empty list of comments.
        /// </returns>
        /// <remarks>
        /// Requires the "View Comment" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("View Comment")]
        public async Task<IActionResult> GetCommentDetails(Guid id, string poNo, string invNo)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ViewBag.PoNo = poNo;
                ViewBag.InvNo = invNo;
                ViewBag.PoId = id;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetInvoiceComments?invoiceId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<PurchaseOrderInvoiceCommentsViewModel> purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<List<PurchaseOrderInvoiceCommentsViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return PartialView("_CommentDetail", purchaseOrderItemListViewModels);
                }
                else
                {
                    return PartialView("_CommentDetail", new List<PurchaseOrderInvoiceCommentsViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - GetCommentDetails  {ex.Message}");
                return PartialView("_CommentDetail", new List<PurchaseOrderInvoiceCommentsViewModel>());
            }

        }

        /// <summary>
        /// Adds a comment to the specified Puchase Order invoice.
        /// </summary>
        /// <param name="InvoiceId">The ID of the invoice to which the comment will be added.</param>
        /// <param name="Comment">The text of the comment to be added.</param>
        /// <param name="UserViewType">The type of user adding the comment.</param>
        /// <returns>
        /// A JSON response indicating the result of the operation. If the comment is successfully added, the response will contain the operation result;
        /// otherwise, it will contain error details.
        /// </returns>
        /// <remarks>
        /// Requires the "Add Comment" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add Comment")]
        public async Task<IActionResult> SaveComment(Guid InvoiceId, string Comment, int UserViewType)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                AddInvoiceCommentRequestViewModel request = new AddInvoiceCommentRequestViewModel
                {
                    PurchaseOrderId = InvoiceId,
                    InvoiceId = InvoiceId,
                    Comments = Comment,
                    UserType = UserViewType
                };
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/AddInvoiceComment", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - SaveComment  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Determines the content type for a file based on its file extension.
        /// </summary>
        /// <param name="path">The file path or name used to determine the content type.</param>
        /// <returns>
        /// The content type of the file. If the content type cannot be determined, "application/octet-stream" is returned.
        /// </returns>
        private string GetContentType(string path)
        {
            var provider = new FileExtensionContentTypeProvider();

            if (!provider.TryGetContentType(path, out string contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }

        /// <summary>
        /// Displays the partial view for uploading an invoice.
        /// </summary>
        /// <param name="id">The unique identifier for the purchase order.</param>
        /// <param name="Amount">The amount of the invoice.</param>
        /// <param name="invoiceId">The unique identifier for the invoice.</param>
        /// <param name="invoiceNo">The number of the invoice.</param>
        /// <param name="serviceDate">The date of service. If null, the current date is used.</param>
        /// <returns>
        /// Returns a partial view for uploading the invoice.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Upload Invoice" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Upload Invoice")]
        public IActionResult UploadInvoice(Guid id, decimal Amount, Guid invoiceId, string invoiceNo, DateTime? serviceDate = null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                VendorUploadedInvoiceViewModel vendorUploadedInvoiceViewModel = new VendorUploadedInvoiceViewModel
                {
                    InvoiceAmount = Amount,
                    InvoiceId = invoiceId,
                    PurchaseOrderId = id,
                    InvoiceNo = invoiceNo,
                    ServiceDate = serviceDate == null ? DateTime.Now : serviceDate
                };
                return PartialView("_UploadINV", vendorUploadedInvoiceViewModel);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - UploadInvoice  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Saves or updates an invoice based on the provided <see cref="VendorUploadedInvoiceViewModel"/> request.
        /// </summary>
        /// <param name="request">The invoice details including Purchase Order ID, invoice information, and the document file.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of saving or updating invoice. 
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        public IActionResult SaveOrUpdateInvoice(VendorUploadedInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {
                    { new StringContent(request.PurchaseOrderId.ToString()), "PurchaseOrderId" }
                };
                if (request.ImageFullPath != null)
                    multiContent.Add(new StringContent(request.ImageFullPath), "ImageFullPath");
                if (request.DisplayName != null)
                    multiContent.Add(new StringContent(request.DisplayName.ToString()), "DisplayName");
                if (request.InvoiceId != null)
                    multiContent.Add(new StringContent(request.InvoiceId.ToString()), "InvoiceId");
                if (request.InvoiceNo != null)
                    multiContent.Add(new StringContent(request.InvoiceNo.ToString()), "InvoiceNo");
                if (request.Comments != null)
                    multiContent.Add(new StringContent(request.Comments.ToString()), "Comments");
                if (request.ServiceDate != null)
                    multiContent.Add(new StringContent(request.ServiceDate.ToString()), "ServiceDate");
                multiContent.Add(new StringContent(request.InvoiceAmount.ToString()), "InvoiceAmount");

                if (request.DocumentFile != null)
                {
                    var fileContent = new ByteArrayContent(GetFileBytes(request.DocumentFile));
                    fileContent.Headers.ContentType =
                        MediaTypeHeaderValue.Parse("multipart/form-data");
                    multiContent.Add(fileContent, "DocumentFile", request.DocumentFile.Name);
                    multiContent.Add(new StringContent(""), "FileName", request.DocumentFile.Name);
                    multiContent.Add(new StringContent(""), "DisplayName", request.DocumentFile.Name);
                }

                response = _apiHelper.PostFormDataAsync(multiContent, "PurchaseOrder/UploadPOInvoice", tokenValue).Result;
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

                _logger.LogError($"PurchaseOrder - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates an invoice for a purchase order as an admin using the provided <see cref="PurchaseOrderViewModel"/> request.
        /// </summary>
        /// <param name="request">The purchase order details, including invoice information and the document file.</param>
        /// <returns>A JSON result indicating the success or failure of saving or updating the invoice.
        /// <br>If an exception occurs, it will log the error and return the response.</br>
        /// </returns>
        public IActionResult SaveOrUpdateInvoiceAdmin(PurchaseOrderViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {
                    { new StringContent(request.PurchaseOrderId.ToString()), "PurchaseOrderId" }
                };
                if (request.POInvoice.ImageFullPath != null)
                    multiContent.Add(new StringContent(request.POInvoice.ImageFullPath), "ImageFullPath");
                if (request.POInvoice.DisplayName != null)
                    multiContent.Add(new StringContent(request.POInvoice.DisplayName.ToString()), "DisplayName");
                if (request.POInvoice.InvoiceId != null)
                    multiContent.Add(new StringContent(request.POInvoice.InvoiceId.ToString()), "InvoiceId");
                if (request.POInvoice.InvoiceNo != null)
                    multiContent.Add(new StringContent(request.POInvoice.InvoiceNo.ToString()), "InvoiceNo");
                if (request.POInvoice.Description != null)
                    multiContent.Add(new StringContent(request.POInvoice.Description.ToString()), "Description");
                if (request.POInvoice.ServiceDate != null)
                    multiContent.Add(new StringContent(request.POInvoice.ServiceDate.ToString()), "ServiceDate");
                multiContent.Add(new StringContent(request.POInvoice.InvoiceAmount.ToString()), "InvoiceAmount");

                if (request.POInvoice.DocumentFile != null)
                {
                    var fileContent = new ByteArrayContent(GetFileBytes(request.POInvoice.DocumentFile));
                    fileContent.Headers.ContentType =
                        MediaTypeHeaderValue.Parse("multipart/form-data");
                    multiContent.Add(fileContent, "DocumentFile", request.POInvoice.DocumentFile.Name);
                    multiContent.Add(new StringContent(""), "FileName", request.POInvoice.DocumentFile.Name);
                    multiContent.Add(new StringContent(""), "DisplayName", request.POInvoice.DocumentFile.Name);
                }

                response = _apiHelper.PostFormDataAsync(multiContent, "PurchaseOrder/UploadPOInvoice", tokenValue).Result;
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

                _logger.LogError($"PurchaseOrder - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Handles the upload and preview of invoice files.
        /// </summary>
        /// <param name="files">A list of uploaded files to be processed.</param>
        /// <returns>A JSON result indicating the success of the file upload and preview.
        /// <br>If an exception occurs, it will log the error and continue execution.</br>
        /// </returns>
        [HttpPost]
        public IActionResult InvoiceView(IList<IFormFile> files)
        {
            try
            {
                foreach (IFormFile source in files)
                {
                    string filename = "PriviewInvoice.pdf";

                    var ms = new MemoryStream();
                    source.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    if (System.IO.File.Exists(this.GetPathAndFilename(filename)))
                    {
                        System.IO.File.Delete(this.GetPathAndFilename(filename));
                    }
                    using (var imageFile = new FileStream(this.GetPathAndFilename(filename), FileMode.Create))
                    {
                        imageFile.Write(fileBytes, 0, fileBytes.Length);
                        imageFile.Flush();
                        imageFile.Close();
                        imageFile.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - InvoiceView  {ex.Message}");
                //throw;
            }

            return Json(new { Status = true });
        }

        /// <summary>
        /// Retrieves lease locations for a specific customer and returns them in a dropdown list format.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom lease locations are to be retrieved.</param>
        /// <returns>A JSON result containing the lease locations as a list of <see cref="SelectListItem"/>.
        /// <br>If an exception occurs, it will log the error and return the response.</br>
        /// </returns>
        public async Task<IActionResult> LeaseLocationDdl(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/FillLeaseLocation?customerId=" + customerId, tokenValue);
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
                _logger.LogError($"PurchaseOrder - LeaseLocationDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Constructs the full file path for a given filename within the application's images directory.
        /// </summary>
        /// <param name="filename">The name of the file for which the path is to be generated.</param>
        /// <returns>The full file path as a string.</returns>
        private string GetPathAndFilename(string filename)
        {
            return _hostingEnvironment.ContentRootPath + "\\wwwroot\\images\\" + filename;
        }

        /// <summary>
        /// Saves a purchase order transfer based on the provided <see cref="POTransferViewModel"/> request.
        /// </summary>
        /// <param name="request">The transfer details to be saved.</param>
        /// <returns>A JSON result indicating the success or failure of saving the transfer.
        /// <br>If an exception occurs, it will log the error and return the response.</br>
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Transfer" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Transfer")]
        public async Task<IActionResult> SaveTransfer(POTransferViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/AddPOTransfer", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - SaveTransfer  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Releases a purchase order and returns a view with the details of the release.
        /// </summary>
        /// <param name="purchaseOrderId">The ID of the purchase order to be released.</param>
        /// <param name="isFromPayable">for redirect purpose.</param>
        /// <param name="tabIndex">for redirect purpose on which tab active in list view.</param>
        /// <returns>A view containing the details of the released purchase order if successful; otherwise, returns null.
        /// <br>If an exception occurs, it will log the error and return a JSON response indicating the internal server error.</br>
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Release" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Release")]
        public async Task<IActionResult> ReleasePurchaseOrder(Guid purchaseOrderId, bool isFromPayable = false, int tabIndex = 2)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsFromPayable"] = isFromPayable;
                TempData["TabIndex"] = tabIndex;

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/ReleasePurchaseOrder?purchaseOrderId=" + purchaseOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ReleasePurchaseOrderViewModel purchaseOrderViewModel = JsonConvert.DeserializeObject<ReleasePurchaseOrderViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    purchaseOrderViewModel.ReleaseDate = DateTime.Now;
                    return View(purchaseOrderViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrder - ReleasePurchaseOrder  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Saves the details of a released purchase order based on the provided <see cref="ReleasePurchaseOrderViewModel"/> request.
        /// </summary>
        /// <param name="request">The details of the release purchase order to be saved.</param>
        /// <returns>A JSON result indicating the success or failure of saving the release purchase order.
        /// <br>If an exception occurs, it will log the error and return a JSON response indicating an internal server error.</br>
        /// </returns>
        public async Task<IActionResult> ReleasePurchaseOrderSave(ReleasePurchaseOrderViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/ReleasePurchaseOrderSave", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - ReleasePurchaseOrderSave  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Returns the view for the release and transfer log.
        /// </summary>
        /// <returns>The view for displaying the release and transfer log.</returns>
        /// <remarks>
        /// Requires the user to have "PO Release/Transfer Log" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("PO Release/Transfer Log")]
        public IActionResult ReleaseAndTransferLogView()
        {
            return View();
        }

        /// <summary>
        /// Retrieves release and transfer log data based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request model containing paging, sorting, and filtering information.</param>
        /// <param name="SearchText">The search text to filter the log data.</param>
        /// <returns>A JSON result containing the release and transfer log data formatted for the data source.
        /// <br>If the operation is successful, it returns the data and total count for pagination.</br>
        /// <br>If an exception occurs, it will log the error and return a JSON response indicating an internal server error.</br>
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> ReleaseAndTransferLog([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("PurchaseOrder/ReleaseAndTransferLog", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ReleaseAndTransferLogViewModelData objDataResponse = JsonConvert.DeserializeObject<ReleaseAndTransferLogViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - ReleaseAndTransferLog  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves the transfer details for a specific purchase order and returns a partial view for adding a purchase order transfer.
        /// </summary>
        /// <param name="purchaseOrderId">The ID of the purchase order for which the transfer details are to be retrieved.</param>
        /// <returns>A partial view containing the details of the purchase order transfer.
        /// <br>If the operation is successful, it returns the partial view with the transfer details populated.</br>
        /// <br>If an exception occurs, it will log the error and return a JSON response indicating an internal server error.</br>
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Transfer" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Transfer")]
        public async Task<IActionResult> AddPOTransfer(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AddPOTransferRequest?purchaseOrderId=" + purchaseOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POTransferViewModel poTransferViewModel = JsonConvert.DeserializeObject<POTransferViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    poTransferViewModel.PurchaseOrderId = purchaseOrderId;
                    poTransferViewModel.TransferDate = DateTime.Now;
                    return PartialView("_AddPOTransfer", poTransferViewModel);
                }
                POTransferViewModel pOTransferViewModel = new POTransferViewModel();
                pOTransferViewModel.TransferDate = DateTime.Now;
                return PartialView("_AddPOTransfer", pOTransferViewModel);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"PurchaseOrder - AddPOTransfer  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and returns project data for a specific customer.
        /// </summary>
        /// <param name="custId">The ID of the customer for whom the project data is to be retrieved.</param>
        /// <returns>A JSON result containing the project data for the specified customer.
        /// <br>If the operation is successful, it returns the project data.</br>
        /// <br>If an exception occurs, it will log the error and return a JSON response indicating the failure.</br>
        /// </returns>
        public async Task<IActionResult> FillProject(long custId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicket/FillCustomerProjects?custId=" + custId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    //FillBidClassViewModel data = JsonConvert.DeserializeObject<FillBidClassViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //response.Data = data;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - FillProject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Updates the received quantities for a list of purchase order item details based on the provided <see cref="POItemDetailReceivedQtyViewModel"/> models.
        /// </summary>
        /// <param name="models">A list of item detail view models containing the updated received quantities.</param>
        /// <returns>A JSON result indicating the success or failure of the update operation.
        /// <br>If the operation is successful, it returns the updated response data.</br>
        /// <br>If an exception occurs, it will log the error and return a JSON response indicating an internal server error.</br>
        /// </returns>
        public async Task<IActionResult> UpdateItemDetailReceivedQty(List<POItemDetailReceivedQtyViewModel> models)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(models, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/UpdateItemDetailReceivedQty", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - SaveOrUpdate  {ex.Message}");
            }
            return Json(response);
        }

        /// <summary>
        /// Deletes a specific purchase order detail based on the provided IDs.
        /// </summary>
        /// <param name="purchaseOrderDetailId">The ID of the purchase order detail to be deleted.</param>
        /// <param name="itemCodeId">The ID of the item code associated with the purchase order detail.</param>
        /// <returns>A JSON result indicating the success or failure of the deletion operation.
        /// <br>If the operation is successful, it returns the response from the deletion request.</br>
        /// <br>If an exception occurs, it will log the error and return a JSON response indicating an internal server error.</br>
        /// </returns>
        public async Task<IActionResult> DeletePurchaseOrderDetail(long purchaseOrderDetailId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("PurchaseOrder/DeletePurchaseOrderDetail?purchaseOrderDetailId=" + purchaseOrderDetailId + "&itemCodeId=" + itemCodeId, tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"DeletePurchaseOrderDetail - Delete  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Returns the view for archived purchase orders and sets up the grid view columns dynamically based on the user's permissions.
        /// </summary>
        /// <returns>The view for displaying archived purchase orders.</returns>
        /// <remarks>
        /// Requires the user to have "ArchivedPOList" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("ArchivedPOList")]
        public async Task<IActionResult> ArchivedPurchaseOrder()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=POArchivedList", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                ViewBag.CloumnPOArchivedList = gcdv;
            }
            else
            {
                ViewBag.CloumnPOArchivedList = null;
            }
            return View();
        }

        /// <summary>
        /// Retrieves and returns a list of archived purchase orders based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request model containing paging, sorting, and filtering information.</param>
        /// <param name="SearchText">The search text to filter the archived purchase orders.</param>
        /// <returns>A JSON result containing the list of archived purchase orders formatted for the data source.
        /// <br>If the operation is successful, it returns the data and total count for pagination.</br>
        /// <br>If an exception occurs, it will log the error and return a JSON response indicating an internal server error.</br>
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetArchivedPurchaseOrderList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PurchaseOrder/GetArchivedPurchaseOrderList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POArchivedListViewModelData objDataResponse = JsonConvert.DeserializeObject<POArchivedListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - GetArchivedPurchaseOrderList  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes a specific archived purchase order based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the archived purchase order to be deleted.</param>
        /// <returns>A JSON result indicating the success or failure of the deletion operation.
        /// <br>If the operation is successful, it returns the response from the deletion request.</br>
        /// <br>If an exception occurs, it will log the error and return a JSON response indicating an internal server error.</br>
        /// </returns>
        /// <remarks>
        /// Requires the user to have "DeleteArchivedPO" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("DeleteArchivedPO")]
        public async Task<IActionResult> DeleteArchivedPurchaseOrder(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("PurchaseOrder/DeleteArchivedPurchaseOrder?Id=" + Id, tokenValue);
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

                _logger.LogError($"PurchaseOrder - DeleteArchivedPurchaseOrder  {ex.Message}");
                return Json(response);
            }
        }


        public async Task<IActionResult> AllDeleteArchivedPurchaseOrder(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string requestBody = JsonConvert.SerializeObject(ids, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PurchaseOrder/AllDeleteArchivedPurchaseOrder", requestBody, tokenValue);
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
                _logger.LogError($"PurchaseOrder - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific history record based on the provided ID.
        /// </summary>
        /// <param name="id">The ID of the history record to be retrieved.</param>
        /// <returns>A partial view containing the details of the specified history record.
        /// <br>If the operation is successful and data is available, it returns the partial view populated with the history details.</br>
        /// <br>If no data is available or an exception occurs, it returns an empty partial view with a new instance of <see cref="HistoryDetailListViewModel"/>.</br>
        /// </returns>
        /// <remarks>
        /// The method retrieves data asynchronously and handles exceptions by logging errors and returning a default view model.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ViewHistoryDetail(long id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/ViewHistoryDetail?historyId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    HistoryDetailListViewModel historyDetailListViewModel = JsonConvert.DeserializeObject<HistoryDetailListViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_HistoryDetails", historyDetailListViewModel);
                }
                else
                {
                    return PartialView("_HistoryDetails", new HistoryDetailListViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - ViewHistoryDetail  {ex}");
                return PartialView("_HistoryDetails", new HistoryDetailListViewModel());
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific invoice based on the provided invoice ID.
        /// </summary>
        /// <param name="invoiceId">The ID of the invoice to be retrieved.</param>
        /// <returns>A partial view containing the details of the specified invoice.
        /// <br>If the operation is successful and data is available, it returns the partial view populated with the invoice details.</br>
        /// <br>If no data is available, or an exception occurs, it returns a partial view with a new instance of <see cref="PurchaseOrderViewModel"/>.</br>
        /// </returns>
        /// <remarks>
        /// The method retrieves data asynchronously and handles exceptions by logging errors and returning a default view model.
        /// </remarks>
        public async Task<IActionResult> GetInvoiceDetail(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetInvoiceDetail?invoiceId=" + invoiceId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderViewModel invoiceDetail = JsonConvert.DeserializeObject<PurchaseOrderViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_InvoicesList", invoiceDetail);
                }
                return PartialView("_InvoicesList", new PurchaseOrderViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrder - GetInvoiceDetail  {ex.Message}");
                return Json(response);
            }

        }

        public async Task<IActionResult> SetItemNameUsingGLCode(Guid glCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetItemNameUsingGLCode?glCodeId=" + glCodeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {

                    ItemCodeSelectListData jobTicketInvoiceFileViewModel = JsonConvert.DeserializeObject<ItemCodeSelectListData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(jobTicketInvoiceFileViewModel);
                }
                else
                {
                    return Json(new ItemCodeSelectListData());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrder - SetItemNameUsingGLCode  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> GetItems(string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetItems?searchTerm=" + searchTerm + "&page=" + page + "&pageSize=" + pageSize, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodePaginationModel jobTicketInvoiceFileViewModel = JsonConvert.DeserializeObject<ItemCodePaginationModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(jobTicketInvoiceFileViewModel);
                }
                else
                {
                    return Json(new ItemCodePaginationModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrder - GetItems  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the invoice details for a specific purchase order based on the provided purchase ID.
        /// </summary>
        /// <param name="purchaseId">The ID of the purchase order for which the invoice is to be created.</param>
        /// <param name="isListlocation">A flag indicating if the invoice is for a list location. This value is stored in <see cref="TempData"/>.</param>
        /// <returns>A view containing the details of the purchase order invoice.
        /// <br>If the operation is successful and data is available, it returns the view populated with the invoice details.</br>
        /// <br>If no data is available or an exception occurs, it returns a view with a new instance of <see cref="PurchaseOrderInvoiceViewModel"/>.</br>
        /// </returns>
        /// <remarks>
        /// The method retrieves data asynchronously and handles exceptions by logging errors and returning a default view model.
        /// </remarks>
        public async Task<IActionResult> CreatePurchaseOrderInvoice(Guid purchaseId, string isListlocation, bool isFromPayable = false, int tabIndex = 1)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocationInvoice"] = isListlocation;
                TempData["IsFromPayable"] = isFromPayable;
                TempData["TabIndex"] = tabIndex;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/CreatePurchaseInvoice?purchaseId=" + purchaseId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = JsonConvert.DeserializeObject<PurchaseOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(purchaseOrderInvoiceViewModel);
                }
                return View(new PurchaseOrderInvoiceViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - Edit  {ex.Message}");
                return View(new PurchaseOrderInvoiceViewModel());
            }
        }


        #region Before form data code now commented for mutipart-formdata method create so
        /// <summary>
        /// Generates a PDF invoice for a purchase order and saves it.
        /// </summary>
        /// <param name="request">The view model containing the details of the purchase order invoice.</param>
        /// <returns>A JSON result indicating the success or failure of the invoice save operation.
        /// <br>If the invoice is successfully generated and saved, it returns the response as JSON.</br>
        /// <br>If an error occurs during the process, it logs the exception and returns the response as JSON.</br>
        /// </returns>
        /// <remarks>
        /// The method generates a PDF using the <see cref="ViewAsPdf"/> class and serializes the request model for posting.
        /// It handles exceptions by logging the error and returning a response with the appropriate status code.
        /// </remarks>
        //public IActionResult PurchaseOrderInvoiceSave(PurchaseOrderInvoiceViewModel request)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        ViewAsPdf pdf = new ViewAsPdf("_PurchaseOrderInvoice", request)
        //        {
        //            FileName = "PurchaseOrderInvoice.pdf",
        //            PageMargins = { Left = 0, Right = 0 }
        //        };
        //        byte[] data = pdf.BuildFile(_actionContext.ActionContext).Result;
        //        request.Invoice = data;
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

        //        string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
        //        response = await _apiHelper.PostAsync("PurchaseOrder/PurchaseOrderInvoiceSave", requestBody, tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            return Json(response);
        //        }
        //        else
        //        {
        //            return Json(response);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = ex.Message;
        //        _logger.LogError($"PurchaseOrder - PurchaseOrderInvoiceSave  {ex.Message}");
        //        return Json(response);
        //    }
        //}
        #endregion


        /// <summary>
        /// Generates a PDF invoice for a purchase order and saves it.
        /// </summary>
        /// <param name="request">The view model containing the details of the purchase order invoice.</param>
        /// <returns>A JSON result indicating the success or failure of the invoice save operation.
        /// <br>If the invoice is successfully generated and saved, it returns the response as JSON.</br>
        /// <br>If an error occurs during the process, it logs the exception and returns the response as JSON.</br>
        /// </returns>
        /// <remarks>
        /// The method generates a PDF using the <see cref="ViewAsPdf"/> class and serializes the request model for posting.
        /// It handles exceptions by logging the error and returning a response with the appropriate status code.
        /// </remarks>
        public IActionResult PurchaseOrderInvoiceSave(PurchaseOrderInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ViewAsPdf pdf = new ViewAsPdf("_PurchaseOrderInvoice", request)
                {
                    FileName = "PurchaseOrderInvoice.pdf",
                    PageMargins = { Left = 0, Right = 0 }
                };
                byte[] data = pdf.BuildFile(_actionContext.ActionContext).Result;
                request.Invoice = data;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {

                    { new StringContent(request.InvoiceId.ToString()), "InvoiceId" },
                    { new StringContent(request.VendorId.ToString()), "VendorId" },
                    { new StringContent(request.PurchaseOrderId.ToString()), "PurchaseOrderId" },
                    { new StringContent(request.VendorName.ToString()), "VendorName" },
                    { new StringContent(request.PaymentCycleId.ToString()), "PaymentCycleId" },
                    { new StringContent(request.PurchaseOrderNo.ToString()), "PurchaseOrderNo" },
                    { new StringContent(request.InvoiceDate.ToString()), "InvoiceDate" },
                    { new StringContent(request.InvoiceNo.ToString()), "InvoiceNo" },
                    { new StringContent(request.DueDate.ToString()), "DueDate" },
                    { new StringContent(request.IsUseThisExpenseDescription.ToString()), "IsUseThisExpenseDescription" },
                    { new StringContent(request.SubTotal.ToString()), "SubTotal" },
                    { new StringContent(request.TaxTotal.ToString()), "TaxTotal" },
                    { new StringContent(request.Total.ToString()), "Total" },
                    { new StringContent(request.DiscountType.ToString()), "DiscountType" },
                    { new StringContent(request.Discount.ToString()), "Discount" },
                    { new StringContent(request.TotalDiscount.ToString()), "TotalDiscount" },
                    { new StringContent(request.GrandTotal.ToString()), "GrandTotal" },
                    { new StringContent(request.ReceiptId.ToString()), "ReceiptId" },


                };

                if (request.Invoice != null && request.Invoice.Length > 0)
                {
                    //var byteContent = new ByteArrayContent(request.Invoice);
                    //byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                    //byteContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    //{
                    //    Name = "Invoice", 
                    //    FileName = "PurchaseOrderInvoice.pdf" 
                    //};
                    //multiContent.Add(byteContent, "Invoice", "PurchaseOrderInvoice.pdf");



                    var fileContent = new ByteArrayContent(request.Invoice);
                    fileContent.Headers.ContentType =
                        MediaTypeHeaderValue.Parse("multipart/form-data");
                    multiContent.Add(fileContent, "InvoiceFile", "PurchaseOrderInvoice.pdf");
                }
                //multiContent.Add(new ByteArrayContent(request.Invoice), "Invoice", "PurchaseOrderInvoice.pdf");

                if (request.BillingAddress != null)
                    multiContent.Add(new StringContent(request.BillingAddress.ToString()), "BillingAddress");
                if (request.Terms != null)
                    multiContent.Add(new StringContent(request.Terms.ToString()), "Terms");
                if (request.AttchedFileName != null)
                    multiContent.Add(new StringContent(request.AttchedFileName.ToString()), "AttchedFileName");
                if (request.AttchementBase64 != null)
                    multiContent.Add(new StringContent(request.AttchementBase64.ToString()), "AttchementBase64");
                if (request.Description != null)
                    multiContent.Add(new StringContent(request.Description.ToString()), "Description");
                if (request.SalesTaxId != null)
                    multiContent.Add(new StringContent(request.SalesTaxId.ToString()), "SalesTaxId");
                multiContent.Add(new StringContent(request.SalesTaxPercentage.ToString()), "SalesTaxPercentage");
                multiContent.Add(new StringContent(request.SalesTaxAmount.ToString()), "SalesTaxAmount");
                if (request.BillDescription != null)
                    multiContent.Add(new StringContent(request.BillDescription.ToString()), "BillDescription");
                if (request.InvoiceFileName != null)
                    multiContent.Add(new StringContent(request.InvoiceFileName.ToString()), "InvoiceFileName");
                if (request.InvoiceFullPath != null)
                    multiContent.Add(new StringContent(request.InvoiceFullPath.ToString()), "InvoiceFullPath");
                multiContent.Add(new StringContent(request.BillFrequency.ToString()), "BillFrequency");

                if (request.PurchaseOrderInvoiceDetailViewModels != null && request.PurchaseOrderInvoiceDetailViewModels.Count > 0)
                {
                    for (int i = 0; i < request.PurchaseOrderInvoiceDetailViewModels.Count; i++)
                    {
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].InvoiceDetailId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].InvoiceDetailId");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].InvoiceId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].InvoiceId");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].PurchaseOrderDetailId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].PurchaseOrderDetailId");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].VendorId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].VendorId");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].ItemCodeId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].ItemCodeId");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].UOMforCustomerAndVendorId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].UOMforCustomerAndVendorId");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].GLCodeId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].GLCodeId");
                        if (request.PurchaseOrderInvoiceDetailViewModels[i].ServiceStartDate != null)
                            multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].ServiceStartDate.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].ServiceStartDate");
                        if (request.PurchaseOrderInvoiceDetailViewModels[i].ServiceEndDate != null)
                            multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].ServiceEndDate.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].ServiceEndDate");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].Quantity.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].Quantity");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].UnitPrice.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].UnitPrice");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].Total.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].Total");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].TaxPercentage.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].TaxPercentage");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].Tax.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].Tax");
                        if (request.PurchaseOrderInvoiceDetailViewModels[i].Note != null)
                            multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].Note.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].Note");
                        if (request.PurchaseOrderInvoiceDetailViewModels[i].CustomerId != null)
                            multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].CustomerId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].CustomerId");
                        if (request.PurchaseOrderInvoiceDetailViewModels[i].LocationId != null)
                            multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].LocationId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].LocationId");
                        if (request.PurchaseOrderInvoiceDetailViewModels[i].ItemClassId != null)
                            multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].ItemClassId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].ItemClassId");
                        multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].IsBillable.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].IsBillable");
                        if (request.PurchaseOrderInvoiceDetailViewModels[i].LineOrder != null)
                            multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].LineOrder.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].LineOrder");
                        if (request.PurchaseOrderInvoiceDetailViewModels[i].BillComLineItemId != null)
                            multiContent.Add(new StringContent(request.PurchaseOrderInvoiceDetailViewModels[i].BillComLineItemId.ToString()), "PurchaseOrderInvoiceDetailViewModels[" + i + "].BillComLineItemId");


                    }
                }

                if (request.Attachments != null && request.Attachments.Count > 0)
                {
                    for (int m = 0; m < request.Attachments.Count; m++)
                    {
                        if (request.Attachments[m].File != null)
                        {
                            var fileContent = new ByteArrayContent(GetFileBytes(request.Attachments[m].File));
                            fileContent.Headers.ContentType =
                                MediaTypeHeaderValue.Parse("multipart/form-data");
                            multiContent.Add(fileContent, "Attachments[" + m + "].File", request.Attachments[m].File.FileName);
                            //multiContent.Add(new StringContent(""), "Attachments[" + m + "].FileName");
                            multiContent.Add(new StringContent(request.Attachments[m].FileName.ToString()), "Attachments[" + m + "].FileName");
                        }
                        //else
                        //{
                        //    multiContent.Add(new StringContent(request.Attachments[m].DocumentId.ToString()), "PurchaseOrderDocumentsViewModels[" + m + "].DocumentId");
                        //    multiContent.Add(new StringContent(request.Attachments[m].FileName.ToString()), "PurchaseOrderDocumentsViewModels[" + m + "].FileName");
                        //}
                    }
                }

                //if (request.PurchaseItemDetailQtyViewModel != null && request.PurchaseItemDetailQtyViewModel.Count > 0)
                //{
                //    for (int i = 0; i < request.PurchaseItemDetailQtyViewModel.Count; i++)
                //    {
                //        multiContent.Add(new StringContent(request.PurchaseItemDetailQtyViewModel[i].Id.ToString()), "PurchaseItemDetailQtyViewModel[" + i + "].Id");
                //        multiContent.Add(new StringContent(request.PurchaseItemDetailQtyViewModel[i].PurchaseOrderId.ToString()), "PurchaseItemDetailQtyViewModel[" + i + "].PurchaseOrderId");
                //        multiContent.Add(new StringContent(request.PurchaseItemDetailQtyViewModel[i].ServiceStartDate.ToString()), "PurchaseItemDetailQtyViewModel[" + i + "].ServiceStartDate");
                //        multiContent.Add(new StringContent(request.PurchaseItemDetailQtyViewModel[i].ServiceEndDate.ToString()), "PurchaseItemDetailQtyViewModel[" + i + "].ServiceEndDate");
                //        multiContent.Add(new StringContent(request.PurchaseItemDetailQtyViewModel[i].ReceivedDate.ToString()), "PurchaseItemDetailQtyViewModel[" + i + "].ReceivedDate");
                //        multiContent.Add(new StringContent(request.PurchaseItemDetailQtyViewModel[i].ReceivedBy.ToString()), "PurchaseItemDetailQtyViewModel[" + i + "].ReceivedBy");
                //        multiContent.Add(new StringContent(request.PurchaseItemDetailQtyViewModel[i].ReceivedByName.ToString()), "PurchaseItemDetailQtyViewModel[" + i + "].ReceivedByName");
                //    }
                //}

                response = _apiHelper.PostFormDataAsync(multiContent, "PurchaseOrder/PurchaseOrderInvoiceSave", tokenValue).Result;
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

                _logger.LogError($"PurchaseOrder - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }



        [HttpPost]
        public IActionResult SaveInvoiceWithFiles(List<IFormFile> files, Guid invoiceId)
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {
                    { new StringContent(invoiceId.ToString()), "InvoiceId" }
                };
                int i = 0;
                foreach (var item in files)
                {
                    if (item != null)
                    {
                        var fileContent = new ByteArrayContent(GetFileBytes(item));
                        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data");
                        multiContent.Add(fileContent, "AttachmentUpload[" + i + "].File", item.FileName);
                        multiContent.Add(new StringContent(""), "AttachmentUpload[" + i + "].FileName");

                    }
                    i++;
                }

                var response = _apiHelper.PostFormDataAsync(multiContent, "PurchaseOrder/SaveInvoiceAttachment", tokenValue).Result;
                return Json(response);
            }
            catch (Exception ex)
            {
                return Json(new ApiResponseModel());
            }
        }


        [HttpPost]
        public IActionResult SavePOInvoiceWithFiles(List<IFormFile> files, Guid invoiceId)
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {
                    { new StringContent(invoiceId.ToString()), "InvoiceId" }
                };
                int i = 0;
                foreach (var item in files)
                {
                    if (item != null)
                    {
                        var fileContent = new ByteArrayContent(GetFileBytes(item));
                        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data");
                        multiContent.Add(fileContent, "AttachmentUpload[" + i + "].File", item.FileName);
                        multiContent.Add(new StringContent(""), "AttachmentUpload[" + i + "].FileName");

                    }
                    i++;
                }

                var response = _apiHelper.PostFormDataAsync(multiContent, "PurchaseOrder/SavePOInvoiceAttachments", tokenValue).Result;
                return Json(response);
            }
            catch (Exception ex)
            {
                return Json(new ApiResponseModel());
            }
        }


        /// <summary>
        /// Retrieves and prepares the details for editing a purchase order invoice.
        /// </summary>
        /// <param name="invoiceId">The ID of the invoice to edit.</param>
        /// <param name="isOpenFromBillClosed">A flag indicating if the edit is triggered from a closed bill. Default is false.</param>
        /// <param name="vendorId">The ID of the vendor associated with the invoice. Default is 0.</param>
        /// <param name="location">The location context for the invoice. Default is "PO".</param>
        /// <param name="tabIndex">PO list tab index value where to redirect back. Default is "1".</param>
        /// <returns>The view for editing the purchase order invoice.
        /// <br>Returns the view "CreatePurchaseOrderInvoice" with the invoice details if successful.</br>
        /// <br>In case of an error, logs the exception and returns the view with an empty invoice model.</br>
        /// </returns>
        /// <remarks>
        /// The method populates the <see cref="PurchaseOrderInvoiceViewModel"/> with data retrieved from the API.
        /// It uses <see cref="ViewBag"/> to pass additional flags to the view.
        /// If an exception occurs, the method logs the error and returns an empty model.
        /// </remarks>
        public async Task<IActionResult> EditPurchaseOrderInvoice(Guid invoiceId, bool isOpenFromBillClosed = false, long vendorId = 0, string location = "PO", bool isFromPayable = false, int tabIndex = 1)
        {
            ApiResponseModel response = new ApiResponseModel();
            TempData["location"] = location;
            TempData["IsFromPayable"] = isFromPayable;
            TempData["TabIndex"] = tabIndex;
            try
            {
                PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = new PurchaseOrderInvoiceViewModel();
                purchaseOrderInvoiceViewModel.VendorId = vendorId;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/EditPurchaseOrderInvoice?invoiceId=" + invoiceId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    purchaseOrderInvoiceViewModel = JsonConvert.DeserializeObject<PurchaseOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsOpenFromBillClosed = isOpenFromBillClosed;
                    return View("CreatePurchaseOrderInvoice", purchaseOrderInvoiceViewModel);
                }
                ViewBag.IsOpenFromBillClosed = isOpenFromBillClosed;
                return View("CreatePurchaseOrderInvoice", purchaseOrderInvoiceViewModel);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - Edit  {ex.Message}");
                ViewBag.IsOpenFromBillClosed = isOpenFromBillClosed;
                return View("CreatePurchaseOrderInvoice", new PurchaseOrderInvoiceViewModel());
            }
        }

        [HttpGet]
        public IActionResult DownloadFile(string fileUrl)
        {
            try
            {
                using (var client = _httpClientFactory.CreateClient())
                {
                    // Send a HEAD request to avoid downloading the entire file
                    var request = new HttpRequestMessage(HttpMethod.Head, fileUrl);
                    var response = client.SendAsync(request).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var contentType = response.Content.Headers.ContentType.ToString();
                        var contentDisposition = response.Content.Headers.ContentDisposition;

                        string fileName = "downloadedFile"; // Default name in case it cannot be found
                        if (contentDisposition != null && !string.IsNullOrEmpty(contentDisposition.FileName))
                        {
                            fileName = contentDisposition.FileName.Trim('\"'); // Remove quotes if any
                        }
                        else
                        {
                            // If no file name in headers, try to get it from the URL
                            fileName = Path.GetFileName(fileUrl);
                        }

                        // Now download the file's content as bytes
                        var fileBytes = client.GetByteArrayAsync(fileUrl).Result;

                        // Return the file to the client with the correct content type and filename
                        return File(fileBytes, contentType, fileName);
                    }
                    else
                    {
                        return NotFound("File not found or invalid URL.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception (if needed)
                return BadRequest("Error occurred while downloading the file: " + ex.Message);
            }
        }


        /// <summary>
        /// Retrieves and prepares a new item detail for inclusion in an invoice based on the provided purchase ID.
        /// </summary>
        /// <param name="purchaseId">The ID of the purchase order associated with the new invoice item.</param>
        /// <param name="count">The index or count of the new item in the invoice detail list.</param>
        /// <returns>
        /// A partial view containing the new item detail for the invoice.
        /// <br>If the retrieval and preparation are successful, returns the partial view "_InvoiceDetailList" with the item detail.</br>
        /// <br>If an exception occurs, logs the error and returns the partial view with an empty model.</br>
        /// </returns>
        /// <remarks>
        /// The method initializes `ServiceStartDate` and `ServiceEndDate` to `null` for the new item detail.
        /// The index or count of the new item is passed to the view using <see cref="ViewBag"/>.
        /// </remarks>
        public async Task<IActionResult> AddNewItemInInvoiceDetail(Guid purchaseId, int count)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AddNewItemInInvoiceDetail?purchaseId=" + purchaseId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderInvoiceDetailViewModel purchaseOrderInvoiceDetail = JsonConvert.DeserializeObject<PurchaseOrderInvoiceDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    purchaseOrderInvoiceDetail.ServiceStartDate = null;
                    purchaseOrderInvoiceDetail.ServiceEndDate = null;
                    ViewBag.Index = count;
                    return PartialView("_InvoiceDetailList", purchaseOrderInvoiceDetail);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - AddNewItemInInvoiceDetail  {ex.Message}");
                throw;
            }
            return PartialView("_InvoiceDetailList", new PurchaseOrderInvoiceDetailViewModel());
        }

        /// <summary>
        /// Retrieves the tax rate for a specific item associated with a given vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which the item tax rate is requested.</param>
        /// <param name="itemCodeId">The ID of the item for which the tax rate is being retrieved.</param>
        /// <returns>
        /// A JSON result containing the item tax rate information.
        /// <br>If the request is successful and the data is available, returns the tax rate information as a <see cref="PurchaseOrderInvoiceItemDetail"/> object.</br>
        /// <br>If the request fails or no data is available, returns a JSON object with a default value of 0.</br>
        /// </returns>
        /// <remarks>
        /// The method handles exceptions by logging the error and returning a JSON result with the exception message and internal server error code.
        /// </remarks>
        public async Task<IActionResult> GetItemTaxRate(long vendorId, string itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetItemTaxRate?vendorId=" + vendorId + "&itemCodeId=" + itemCodeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderInvoiceItemDetail itemDetailViewModel = JsonConvert.DeserializeObject<PurchaseOrderInvoiceItemDetail>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //decimal itemDetailViewModel = JsonConvert.DeserializeObject<decimal>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { Data = itemDetailViewModel });
                }
                else
                {
                    return Json(new { Data = 0 });
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - GetItemTaxRate  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves the details of a sales tax record based on the provided sales tax ID.
        /// </summary>
        /// <param name="salesTaxId">The ID of the sales tax record to retrieve.</param>
        /// <returns>
        /// A JSON result containing the sales tax details.
        /// <br>If the request is successful and the data is available, returns the sales tax detail information as an <see cref="ApiResponseModel"/> object.</br>
        /// <br>If the request fails or no data is available, returns a JSON object containing the failure details.</br>
        /// </returns>
        /// <remarks>
        /// The method handles exceptions by logging the error and returning a JSON result with the exception message and internal server error code.
        /// </remarks>
        public async Task<IActionResult> GetSalesTaxDetail(Guid salesTaxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("SalesTax/Edit?salesTaxId=" + salesTaxId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    //SalesTaxViewModel salesTaxViewModel = JsonConvert.DeserializeObject<SalesTaxViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder  - GetSalesTaxDetail  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Initializes a new Sales Tax view model and returns the partial view for adding a new sales tax record.
        /// </summary>
        /// <returns>
        /// A partial view containing the form for adding a new sales tax record.
        /// <br>If successful, returns the partial view with an empty <see cref="SalesTaxViewModel"/> instance.</br>
        /// <br>If an exception occurs, logs the error and returns the partial view with a new <see cref="SalesTaxViewModel"/> instance.</br>
        /// </returns>
        /// <remarks>
        /// The method sets a flag to indicate that the view is for adding a new record and handles any exceptions by logging the error.
        /// </remarks>
        public IActionResult AddSalesTax()
        {
            try
            {
                SalesTaxViewModel salesTaxViewModel = new SalesTaxViewModel();
                ViewBag.IsAddUpdateText = "Add";
                return PartialView("_AddSalesTax", salesTaxViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"SalesTax - AddSalesTax  {ex.Message}");
                return PartialView("_AddSalesTax", new SalesTaxViewModel());
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid columns configuration for a specified grid.
        /// </summary>
        /// <param name="gridName">The name of the grid for which to retrieve the column configuration.</param>
        /// <returns>
        /// A JSON result containing the dynamic column configuration for the specified grid.
        /// <br>If successful, returns the column configuration data as JSON.</br>
        /// <br>If an exception occurs, logs the error and returns the original response, which may contain an error message.</br>
        /// </returns>
        /// <remarks>
        /// This method queries the grid column configuration based on the provided grid name and handles any exceptions by logging the error.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic(string gridName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=" + gridName, tokenValue);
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
                _logger.LogError($"PurchaseOrder - GridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid columns configuration for the Process List grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the dynamic column configuration for the Process List grid.
        /// <br>If successful, returns the column configuration data as JSON.</br>
        /// <br>If an exception occurs, logs the error and returns the original response, which may contain an error message.</br>
        /// </returns>
        /// <remarks>
        /// This method queries the grid column configuration for the Process List grid and handles any exceptions by logging the error.
        /// </remarks>
        public async Task<IActionResult> GetGridProcessList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ProcessListGrid", tokenValue);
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
                _logger.LogError($"PurchaseOrder - GridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Process List grid.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is empty, returns a JSON response with data set to 0.</br>
        /// <br>If the save operation is successful, returns the response from the API.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method serializes the provided grid column list into a request object and sends it to the server to save the configuration.
        /// </remarks>
        public async Task<IActionResult> SaveGridColumnProcessList(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "ProcessListGrid";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);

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
                _logger.LogError($"PerDiemRequest - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the Bills Closed grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column configuration for the Bills Closed grid.
        /// <br>If the request is successful and data is returned, the response will contain the grid column configuration.</br>
        /// <br>If the request fails or no data is returned, the response will still be returned as is.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to the server to get the dynamic column configuration for the specified grid.
        /// </remarks>
        public async Task<IActionResult> GetGridBillsClosed()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BillsClosedListGrid", tokenValue);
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
                _logger.LogError($"PurchaseOrder - GridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Bills Closed grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the list is empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Bills Closed grid.
        /// </remarks>
        public async Task<IActionResult> SaveGridColumnBillsClosed(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "BillsClosedListGrid";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);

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
                _logger.LogError($"PerDiemRequest - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Purchase Order List grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is null and empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Purchase Order List grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SavePOListGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "POList";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Purchase Order Open List grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is null and empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Purchase Order Open List grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SavePOOpenListGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "POOpenList";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOOpenListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Purchase Order Ready to Batch List grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is null or empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Purchase Order Ready to Batch List grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SavePOReadyToBatchListGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "POReadyToBatchList";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOReadyToBatchListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Purchase Order Batch List grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is null or empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Purchase Order Batch List grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SavePOBatchListGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "POBatchList";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOReadyToBatchListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Purchase Order Closed List grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is null or empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Purchase Order Closed List grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SavePOClosedListGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "POClosedList";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOReadyToBatchListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Purchase Order Archived List grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is null or empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Purchase Order Archived List grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SavePOArchivedListGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "POArchivedList";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOArchivedListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Purchase Order To Assets List grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is null or empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Purchase Order To Assets List grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SavePOToAssetsListGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "POToAssets";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOToAssetsListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Purchase Order To Assets Convert List grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is null or empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Purchase Order To Assets Convert List grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SavePOToAssetsConvertListGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "POToAssetsConvert";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOToAssetsConvertListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Invoice Ready To Batch List grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is null or empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Invoice Ready To Batch List grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SaveInvoiceReadyToBatchListColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "InvoiceReadyToBatchList";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOReadyToBatchListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveWaitingforApprovalListColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "WaitingforApprovalList";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SaveWaitingforApprovalListColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the grid column configuration for the Invoice On Hold List grid.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// <br>If the column list is null or empty, returns a response with data set to 0.</br>
        /// <br>If the request is successful and the response code is OK, returns the JSON response from the server.</br>
        /// <br>If the request fails, returns the JSON response from the server with any relevant error information.</br>
        /// <br>If an exception occurs, logs the error and returns the original response.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to save the grid column configuration for the Invoice On Hold List grid.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SaveInvoiceOnHoldListGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "InvoiceOnHoldList";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOReadyToBatchListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the comments associated with a specific invoice and returns them as a partial view.
        /// </summary>
        /// <param name="id">The unique identifier of the invoice for which comments are to be retrieved.</param>
        /// <returns>
        /// A partial view containing a list of comments related to the invoice.
        /// <br>If comments are successfully retrieved, returns the partial view with the list of comments.</br>
        /// <br>If no comments are found, returns the partial view with an empty list of comments.</br>
        /// <br>If an exception occurs during the retrieval process, logs the error and returns a JSON response indicating the failure.</br>
        /// </returns>
        /// <remarks>
        /// This method makes an API request to fetch comments for a given invoice. 
        /// If an exception is thrown, it is logged and the method returns the JSON response.
        /// </remarks>
        public async Task<IActionResult> GetInvoiceComment(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetInvoiceComments?invoiceId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<PurchaseOrderInvoiceCommentsViewModel> purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<List<PurchaseOrderInvoiceCommentsViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_InvoiceComments", purchaseOrderItemListViewModels);
                }
                else
                {
                    return PartialView("_InvoiceComments", new List<PurchaseOrderInvoiceCommentsViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - GetInvoiceComment  {ex}");
                return Json(response);
            }
        }

        #region Batch Invoice List

        /// <summary>
        /// Retrieves and displays invoice data for a specified batch, including grid view column details.
        /// </summary>
        /// <param name="batchId">The unique identifier of the batch for which invoice data is to be retrieved.</param>
        /// <param name="batchNo">The number associated with the batch.</param>
        /// <returns>
        /// A view displaying the invoices associated with the specified batch.
        /// <br>If invoice data is successfully retrieved, returns a view populated with the batch invoice data.</br>
        /// <br>If no invoice data is found, returns a view with an empty model.</br>
        /// <br>If an exception occurs during the data retrieval process, logs the error and returns a view with an empty model.</br>
        /// </returns>
        /// <remarks>
        /// This method fetches grid column definitions and invoice data for a batch from an API. 
        /// If the API calls are successful, the data is used to populate the view.
        /// In case of failure or exception, an empty model is used for the view and the error is logged.
        /// </remarks>
        public async Task<IActionResult> BatchInvoices(Guid batchId, string batchNo)
        {

            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ViewBag.BatchNo = batchNo;
                ViewBag.BatchId = batchId;

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var responseGrid = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=BatchInvoices", tokenValue);
                if (responseGrid.Code == (int)HttpStatusCode.OK && responseGrid.Data != null)
                {
                    List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(responseGrid.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    ViewBag.CloumnPOBatchList = gcdv;
                }
                else
                {
                    ViewBag.CloumnPOBatchList = null;
                }

                response = await _apiHelper.GetAsync("PurchaseOrder/GetBatchInvoiceByBatchId?batchId=" + batchId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POBatchInvoicesListViewModelData purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<POBatchInvoicesListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //POBatchInvoiceListViewModel purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<POBatchInvoiceListViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(purchaseOrderItemListViewModels);
                }
                else
                {
                    return View(new POBatchInvoicesListViewModelData());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - BatchInvoices  {ex}");
                return View(new POBatchInvoicesListViewModelData());
            }
        }

        /// <summary>
        /// Retrieves a list of purchase order invoices associated with a specific batch, filtered by a search text and batch ID.
        /// </summary>
        /// <param name="request">The data source request containing paging and sorting information.</param>
        /// <param name="SearchText">The text to filter the invoices by. If null or whitespace, no filtering is applied.</param>
        /// <param name="batchId">The unique identifier of the batch for which invoices are being retrieved.</param>
        /// <returns>
        /// A JSON response containing the filtered list of purchase order invoices.
        /// <br>If the data is successfully retrieved and deserialized, returns a JSON object with the data and total count.</br>
        /// <br>If the data retrieval fails or no data is found, returns a JSON boolean value of false.</br>
        /// <br>If an exception occurs during the process, logs the error and returns a JSON object with an error code and message.</br>
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the provided search text and batch ID, and sends it to an API endpoint.
        /// The API response is deserialized and returned as a DataSourceResult, which includes the data and total count for paging purposes.
        /// In case of failure or exception, appropriate error handling is performed and logged.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllPOBatchInvoices([DataSourceRequest] DataSourceRequest request, string SearchText, string batchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    BatchId = new Guid(batchId),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("PurchaseOrder/GetPurchaseOrderBillableListByBatchId", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POBatchInvoicesListViewModelData objDataResponse = JsonConvert.DeserializeObject<POBatchInvoicesListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"PurchaseOrder - GetAllPOBatchInvoices  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Saves the column configuration for the Batch Invoices grid.
        /// </summary>
        /// <param name="columnList">The list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the save operation.
        /// <br>If the column list is null or empty, returns a JSON object with a data value of 0.</br>
        /// <br>If the save operation is successful, returns the API response as a JSON object.</br>
        /// <br>If the save operation fails, returns the API response as a JSON object.</br>
        /// <br>If an exception occurs during the process, logs the error and returns the API response as a JSON object.</br>
        /// </returns>
        /// <remarks>
        /// This method creates an instance of <see cref="AddGirdColumn"/> with the provided column list and grid name "BatchInvoices", 
        /// and sends it to an API endpoint to save the grid column configuration. 
        /// The API response is returned as a JSON object, indicating the outcome of the operation.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SavePOBatchInvoiceListGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList != null && columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "BatchInvoices";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);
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
                _logger.LogError($"POController - SavePOBatchInvoiceListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves a comment for a batch invoice.
        /// </summary>
        /// <param name="InvoiceId">The unique identifier for the invoice.</param>
        /// <param name="Comment">The comment to be saved for the invoice.</param>
        /// <param name="UserViewType">The type of user viewing the comment (e.g., admin, user, etc.).</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the save operation.
        /// <br>If the save operation is successful, returns the API response as a JSON object.</br>
        /// <br>If the save operation fails, returns the API response as a JSON object.</br>
        /// <br>If an exception occurs during the process, logs the error and returns the API response as a JSON object with an InternalServerError code.</br>
        /// </returns>
        /// <remarks>
        /// This method creates an instance of <see cref="AddInvoiceCommentRequestViewModel"/> with the provided invoice ID, comment, and user type, 
        /// and sends it to an API endpoint to save the comment for the invoice. 
        /// The API response is returned as a JSON object, indicating the outcome of the operation.
        /// </remarks>
        public async Task<IActionResult> SaveBatchInvComment(Guid InvoiceId, string Comment, int UserViewType)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                AddInvoiceCommentRequestViewModel request = new AddInvoiceCommentRequestViewModel
                {
                    PurchaseOrderId = InvoiceId,
                    InvoiceId = InvoiceId,
                    Comments = Comment,
                    UserType = UserViewType
                };
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/AddInvoiceComment", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - SaveComment  {ex.Message}");
                return Json(response);
            }
        }

        #endregion

        /// <summary>
        /// Changes the approval status of a batch invoice and optionally provides a reason for rejection.
        /// </summary>
        /// <param name="batchId">The unique identifier for the batch of invoices.</param>
        /// <param name="approvedStatus">The new approval status for the batch invoice. This value should indicate whether the batch is approved or rejected.</param>
        /// <param name="rejectReason">Optional reason for rejection if the batch is not approved.</param>
        /// <returns>
        /// A JSON response indicating the result of the operation.
        /// <br>If the status change is successful, returns the API response as a JSON object.</br>
        /// <br>If the status change fails, returns the API response as a JSON object.</br>
        /// <br>If an exception occurs, logs the error and returns the API response with an InternalServerError code.</br>
        /// </returns>
        /// <remarks>
        /// Requires the "Batch Invoice Approve/Reject" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Batch Invoice Approve/Reject")]
        public async Task<IActionResult> BatchInvoiceChangeApprovedStatus(Guid batchId, int approvedStatus, string rejectReason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    Id = batchId,
                    ApprovedStatus = approvedStatus,
                    RejectReason = rejectReason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PurchaseOrderBatchInvoices/ChangeApprovedStatus", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - ChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }
        }

        #region PO Comments

        /// <summary>
        /// Retrieves and displays the details of comments associated with a specific purchase order.
        /// </summary>
        /// <param name="id">The unique identifier for the purchase order.</param>
        /// <param name="poNo">The purchase order number to be displayed in the view.</param>
        /// <returns>
        /// A partial view containing the details of comments associated with the specified purchase order.
        /// <br>If the request is successful and comments are retrieved, returns the partial view populated with the comments.</br>
        /// <br>If the request fails or no comments are found, returns the partial view with an empty list of comments.</br>
        /// <br>If an exception occurs, logs the error and returns the partial view with an empty list of comments.</br>
        /// </returns>
        /// <remarks>
        /// This method fetches comments related to a specific purchase order by calling an API endpoint. 
        /// It then populates a partial view with the retrieved comments or an empty list if no comments are found. 
        /// Requires the "PO View Comment" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("PO View Comment")]
        public async Task<IActionResult> POGetCommentDetails(Guid id, string poNo)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();

                ViewBag.PoNo = poNo;
                ViewBag.PoId = id;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetPOComments?poId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<POCommentsViewModel> purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<List<POCommentsViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_POCommentDetail", purchaseOrderItemListViewModels);
                }
                else
                {
                    return PartialView("_POCommentDetail", new List<POCommentsViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - POGetCommentDetails  {ex.Message}");
                return PartialView("_POCommentDetail", new List<POCommentsViewModel>());
            }

        }

        /// <summary>
        /// Saves a comment associated with a specific purchase order.
        /// </summary>
        /// <param name="POId">The unique identifier for the purchase order to which the comment is added.</param>
        /// <param name="Comment">The text of the comment to be added.</param>
        /// <param name="UserViewType">The type of user adding the comment, used for distinguishing comment contexts.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation.
        /// <br>If the operation is successful, returns a JSON response with status code 200 (OK) and any relevant data.</br>
        /// <br>If the operation fails, returns a JSON response with the appropriate status code and error message.</br>
        /// <br>If an exception occurs, logs the error and returns a JSON response with status code 500 (Internal Server Error) and the exception message.</br>
        /// </returns>
        /// <remarks>
        /// This method adds a comment to a purchase order by sending the comment data to an API endpoint. 
        /// The response is returned in JSON format, reflecting the success or failure of the operation. 
        /// The method requires the "PO Add Comment" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("PO Add Comment")]
        public async Task<IActionResult> SavePOComment(Guid POId, string Comment, int UserViewType)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                AddPOCommentRequestViewModel request = new AddPOCommentRequestViewModel
                {
                    PurchaseOrderId = POId,
                    Comments = Comment,
                    UserType = UserViewType
                };
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/AddPOComment", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - SavePOComment  {ex.Message}");
                return Json(response);
            }
        }
        #endregion

        #region Receive Item

        /// <summary>
        /// Initializes a view model for receiving items associated with a specific purchase order.
        /// </summary>
        /// <param name="purchaseOrerId">The unique identifier for the purchase order for which items are being received.</param>
        /// <param name="PoNumber">The purchase order number for which items are being received.</param>
        /// <returns>
        /// A view with the initialized <see cref="PurchaseOrderReceiveItemsViewModel"/> containing purchase order details.
        /// <br>If an exception occurs, logs the error and returns a view with a new, empty <see cref="PurchaseOrderReceiveItemsViewModel"/>.</br>
        /// </returns>
        /// <remarks>
        /// This method sets up the view model with the provided purchase order ID and number, and initializes the receive date to the current date.
        /// If an error occurs during initialization, it logs the error and provides a default, empty view model.
        /// </remarks>
        public async Task<IActionResult> CreateReceiveItems(Guid purchaseOrerId, string PoNumber)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PurchaseOrderReceiveItemsViewModel purchaseOrderReceiveItemsViewModel = new PurchaseOrderReceiveItemsViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AddReceipt?purchaseOrerId=" + purchaseOrerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    purchaseOrderReceiveItemsViewModel = JsonConvert.DeserializeObject<PurchaseOrderReceiveItemsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    purchaseOrderReceiveItemsViewModel.PurchaseOrderId = purchaseOrerId;
                    purchaseOrderReceiveItemsViewModel.PurchaseOrderNo = PoNumber;
                    purchaseOrderReceiveItemsViewModel.ReceiveDate = DateTime.Now;
                    return View(purchaseOrderReceiveItemsViewModel);
                }
                else
                {
                    purchaseOrderReceiveItemsViewModel.PurchaseOrderId = purchaseOrerId;
                    purchaseOrderReceiveItemsViewModel.PurchaseOrderNo = PoNumber;
                    purchaseOrderReceiveItemsViewModel.ReceiveDate = DateTime.Now;
                    return View(purchaseOrderReceiveItemsViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - CreateReceiveItems  {ex.Message}");
                return View(new PurchaseOrderReceiveItemsViewModel());
            }
        }

        /// <summary>
        /// Retrieves the details of items to be received for a specific purchase order and prepares the data for display.
        /// </summary>
        /// <param name="purchaseOrerId">The unique identifier of the purchase order for which item details are to be retrieved.</param>
        /// <returns>
        /// A partial view containing the details of the items to be received, represented by a <see cref="PurchaseOrderReceiveItemsDetailViewModel"/>.
        /// <br>If an exception occurs, logs the error and throws the exception.</br>
        /// </returns>
        /// <remarks>
        /// This method sends a request to fetch the list of items to be received for the given purchase order ID. 
        /// </remarks>
        public async Task<IActionResult> AddReceiveItemsDetails(Guid purchaseOrerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<CustomPOItemListViewModel> model = new List<CustomPOItemListViewModel>();
                PurchaseOrderReceiveItemsDetailViewModel purchaseOrderReceiveItemsDetailViewModel = new PurchaseOrderReceiveItemsDetailViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AddPOReceiveItem?purchaseOrderId=" + purchaseOrerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    model = JsonConvert.DeserializeObject<List<CustomPOItemListViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    purchaseOrderReceiveItemsDetailViewModel.ListOfItem = model;
                }
                return PartialView("_ReceiveItemDetail", purchaseOrderReceiveItemsDetailViewModel);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - AddItemDetails  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Saves or updates the receive items for a purchase order, including handling file uploads and item details validation.
        /// </summary>
        /// <param name="request">The <see cref="PurchaseOrderReceiveItemsViewModel"/> containing details of the items to be received and associated metadata.</param>
        /// <returns>
        /// A JSON result containing the outcome of the save or update operation.
        /// <br>If the same item is selected multiple times, returns a bad request response with an error message.</br>
        /// <br>If an exception occurs, logs the error and returns an internal server error response.</br>
        /// </returns>
        /// <remarks>
        /// This method first validates that no item is selected more than once. If validation passes, it constructs a multipart form data content 
        /// and sends it to the API for processing. The file, if provided, is included in the form data. The method handles both successful and 
        /// unsuccessful responses from the API and logs any exceptions that occur during the process.
        /// </remarks>
        public IActionResult SaveOrUpdateReceiveItems(PurchaseOrderReceiveItemsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();

            var query = request.PurchaseOrderReceiveItems.GroupBy(x => x.ItemCodeId)
              .Where(g => g.Count() > 1)
              .Select(y => y.Key)
              .ToList();
            if (query.Count > 0)
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                response.Message = "Same item cannot be selected multiple times.";
                return Json(response);
            }
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent();
                if (request.Id != null)
                    multiContent.Add(new StringContent(request.Id.ToString()), "Id");
                if (request.PurchaseOrderId != null)
                    multiContent.Add(new StringContent(request.PurchaseOrderId.ToString()), "PurchaseOrderId");
                if (request.PurchaseOrderNo != null)
                    multiContent.Add(new StringContent(request.PurchaseOrderNo.ToString()), "PurchaseOrderNo");
                if (request.ReceiveDate != null)
                    multiContent.Add(new StringContent(request.ReceiveDate.ToString()), "ReceiveDate");
                if (request.ReceiptNo != null)
                    multiContent.Add(new StringContent(request.ReceiptNo.ToString()), "ReceiptNo");
                if (request.InvoiceNo != null)
                    multiContent.Add(new StringContent(request.InvoiceNo.ToString()), "InvoiceNo");
                if (request.InvoiceId != null)
                    multiContent.Add(new StringContent(request.InvoiceId.ToString()), "InvoiceId");
                if (request.File != null)
                {
                    var fileContent = new ByteArrayContent(GetFileBytes(request.File));
                    fileContent.Headers.ContentType =
                        MediaTypeHeaderValue.Parse("multipart/form-data");
                    multiContent.Add(fileContent, "File", request.File.FileName);
                    multiContent.Add(new StringContent(""), "FileName");
                }

                if (request.PurchaseOrderReceiveItems != null && request.PurchaseOrderReceiveItems.Count > 0)
                {
                    for (int i = 0; i < request.PurchaseOrderReceiveItems.Count; i++)
                    {
                        multiContent.Add(new StringContent(request.PurchaseOrderReceiveItems[i].Id.ToString()), "PurchaseOrderReceiveItems[" + i + "].Id");
                        multiContent.Add(new StringContent(request.PurchaseOrderReceiveItems[i].POReceiveItemId.ToString()), "PurchaseOrderReceiveItems[" + i + "].POReceiveItemId");
                        multiContent.Add(new StringContent(request.PurchaseOrderReceiveItems[i].ItemCodeId.ToString()), "PurchaseOrderReceiveItems[" + i + "].ItemCodeId");
                        multiContent.Add(new StringContent(request.PurchaseOrderReceiveItems[i].ReceiveQty.ToString()), "PurchaseOrderReceiveItems[" + i + "].ReceiveQty");
                        multiContent.Add(new StringContent(request.PurchaseOrderReceiveItems[i].TotalQty.ToString()), "PurchaseOrderReceiveItems[" + i + "].TotalQty");
                    }
                }


                response = _apiHelper.PostFormDataAsync(multiContent, "PurchaseOrder/SavePOReceiveItem", tokenValue).Result;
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

                _logger.LogError($"PurchaseOrder - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific purchase order receive item for editing.
        /// </summary>
        /// <param name="receiptId">The unique identifier of the purchase order receive item to be edited.</param>
        /// <returns>
        /// A view containing the details of the receive item if the retrieval is successful.
        /// <br>If the item is not found or an exception occurs, returns a JSON response indicating an internal server error.</br>
        /// </returns>
        /// <remarks>
        /// This method fetches the details of the purchase order receive item based on the provided receipt ID.
        /// </remarks>
        public async Task<IActionResult> EditReceiveItems(Guid receiptId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetPOReceiveItem?POReceiveItemId=" + receiptId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderReceiveItemsViewModel receiveItemsViewModel = JsonConvert.DeserializeObject<PurchaseOrderReceiveItemsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("CreateReceiveItems", receiveItemsViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - Edit  {ex.Message}");
                return Json(response);
            }
        }

        #endregion

        /// <summary>
        /// Downloads a purchase order document based on the specified document ID.
        /// </summary>
        /// <param name="documentId">The unique identifier of the document to be downloaded.</param>
        /// <returns>
        /// A file result if the document is successfully retrieved and the content is available.
        /// <br>Returns <see cref="NoContentResult"/> if the document is not found or an error occurs.</br>
        /// </returns>
        /// <remarks>
        /// This method retrieves a document from the server using the provided document ID. If the document is successfully retrieved,
        /// it reads the file's byte content and returns it as a file download response with the appropriate content type and file name.
        /// If the document cannot be found, or if an exception occurs, it logs the error and returns a <see cref="NoContentResult"/>.
        /// </remarks>
        public async Task<ActionResult> DownloadPoDocument(long documentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/DownloadPoDocument?documentId=" + documentId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(response.Data);
                    return File(bytes, GetContentType(response.Data), Path.GetFileName(response.Data));
                }
                //return View("Index");
                return NoContent();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrderInvoice - DownloadDocument  {ex.Message}");
                //return View("Index");
                return NoContent();
            }
        }

        #region Invoices Billed Out Sections

        /// <summary>
        /// Retrieves and displays all tabs data for a specified invoice and purchase order.
        /// </summary>
        /// <param name="Invid">The unique identifier of the invoice.</param>
        /// <param name="PoId">The unique identifier of the purchase order.</param>
        /// <returns>
        /// A partial view containing the invoice and purchase order data if successful.
        /// <br>Returns <see cref="JsonResult"/> with error information if an exception occurs or if the data is not found.</br>
        /// </returns>
        /// <remarks>
        /// This method makes an asynchronous call to retrieve the data for the specified invoice and purchase order.
        /// If the data is successfully retrieved, it is deserialized into a view model and returned in a partial view.
        /// If the data is not found or an exception occurs, the error is logged and a <see cref="JsonResult"/> with error information is returned.
        /// </remarks>
        public async Task<IActionResult> GetInvoiceAllTabsData(string Invid, string PoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/BilledOutInvSection?purchaseOrderId=" + PoId + "&InvId=" + Invid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BilledOutPOInvSectionViewModel bopoinv = JsonConvert.DeserializeObject<BilledOutPOInvSectionViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_BilledOutSections", bopoinv);

                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - GetInvoiceAllTabsData  {ex.Message}");
                return Json(response);
            }
        }

        #endregion

        /// <summary>
        /// Saves the assigned receipt invoices for a purchase order.
        /// </summary>
        /// <param name="ReceiptList">A list of <see cref="SaveAssignReceiptInvoiceViewModel"/> containing the receipt invoices to be assigned.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> indicating the success or failure of the operation.
        /// <br>If the operation is successful, the JSON response contains the status code and data.</br>
        /// <br>If the operation fails, the JSON response contains the status code and error information.</br>
        /// If an exception occurs, the exception details are logged, and a JSON response with the error information is returned.
        /// </returns>
        /// <remarks>
        /// This method sends the receipt invoice data to the API endpoint to be saved. 
        /// The operation's outcome is captured in the API response, which is then returned as a JSON result.
        /// </remarks>
        public async Task<IActionResult> SaveAssignReceiptInvoice(List<SaveAssignReceiptInvoiceViewModel> ReceiptList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(ReceiptList, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/SaveAssignReceiptInvoice", requestBody, tokenValue);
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
                _logger.LogError($"PurchaseOrder - SaveAssignReceiptInvoice  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and prepares payment information for a specific purchase order and invoice payment.
        /// </summary>
        /// <param name="PurchaseOrderId">The unique identifier for the purchase order.</param>
        /// <param name="InvoicePaymentId">The unique identifier for the invoice payment.</param>
        /// <returns>
        /// A partial view containing the payment information to be added or updated.
        /// <br>If the API call is successful and data is returned, the partial view is populated with the payment information.</br>
        /// <br>If the API call fails or no data is returned, an empty view model is returned.</br>
        /// If an exception occurs, the exception details are logged, and an empty view model is returned in the partial view.
        /// </returns>
        /// <remarks>
        /// This method interacts with the API to retrieve payment information for the given purchase order and invoice payment. 
        /// It then returns a partial view to display this information.
        /// </remarks>
        public async Task<IActionResult> AddPaymentInfo(Guid PurchaseOrderId, Guid InvoicePaymentId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AddPaymentInfo", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POInvoicePaymentInfoViewModel paymentInfoViewModel = JsonConvert.DeserializeObject<POInvoicePaymentInfoViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    paymentInfoViewModel.PurchaseOrderId = PurchaseOrderId;
                    paymentInfoViewModel.InvoiceDetailId = InvoicePaymentId;
                    return PartialView("_AddPaymentInfo", paymentInfoViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddPaymentInfo", new POInvoicePaymentInfoViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - AddPaymentInfo  {ex.Message}");
                return PartialView("_AddPaymentInfo", new POInvoicePaymentInfoViewModel());
            }
        }

        /// <summary>
        /// Returns a partial view that displays the payment information grid.
        /// </summary>
        /// <returns>
        /// A partial view containing the payment information grid.
        /// <br>This method does not interact with any data sources or perform any processing; it simply returns the partial view.</br>
        /// </returns>
        public IActionResult GetPaymentInfoGrd()
        {
            return PartialView("_PaymentInfoGrd");
        }

        /// <summary>
        /// Retrieves a list of payment information for a given purchase order and invoice payment, filtered by search text and paginated based on the request.
        /// </summary>
        /// <param name="request">The Kendo UI DataSourceRequest containing pagination, sorting, and filtering parameters.</param>
        /// <param name="SearchText">The search text used to filter the payment information.</param>
        /// <param name="purchaseOrderId">The unique identifier for the purchase order.</param>
        /// <param name="InvoicePaymentId">The unique identifier for the invoice payment.</param>
        /// <returns>
        /// A JSON result containing the payment information and total count.
        /// <br>If the API call is successful and data is returned, the result contains the payment information and total count.</br>
        /// <br>If the API call fails or no data is returned, the result contains `false`.</br>
        /// If an exception occurs, the exception details are logged, and the response with error details is returned in JSON format.
        /// </returns>
        public async Task<IActionResult> GetPaymentInfoList([DataSourceRequest] DataSourceRequest request, string SearchText, Guid purchaseOrderId, Guid InvoicePaymentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    PurchaseOrderId = purchaseOrderId,
                    InvoicePaymentId = InvoicePaymentId,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("PurchaseOrder/GetPaymentInfoList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POInvoicePaymentInfoViewModelData objDataResponse = JsonConvert.DeserializeObject<POInvoicePaymentInfoViewModelData>(response.Data.ToString());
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

                _logger.LogError($"PurchaseOrder - GetPaymentInfoList  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Saves or updates payment information based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing payment information to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation.
        /// <br>If the API call is successful and data is returned, the result contains the response from the server.</br>
        /// <br>If the API call fails, the result contains the response from the server indicating the failure.</br>
        /// If an exception occurs, the exception details are logged, and the response with error details is returned in JSON format.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdatePaymentInfo(POInvoicePaymentInfoViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/SaveOrUpdatePaymentInfo", requestBody, tokenValue);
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

                _logger.LogError($"PurchaseOrder - SaveOrUpdatePaymentInfo  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the payment information for editing based on the provided payment info ID.
        /// </summary>
        /// <param name="paymentInfoId">The ID of the payment information to be edited.</param>
        /// <returns>
        /// A partial view containing the payment information to be edited.
        /// <br>If the API call is successful and data is returned, the partial view is populated with the payment information.</br>
        /// <br>If the API call fails or no data is returned, an empty view model is returned in the partial view.</br>
        /// If an exception occurs, the exception details are logged, and an empty view model is returned in the partial view.
        /// </returns>
        public async Task<IActionResult> EditPaymentInfo(Guid paymentInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/EditPaymentInfo?paymentInfoId=" + paymentInfoId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POInvoicePaymentInfoViewModel pOInvoicePaymentInfoView = JsonConvert.DeserializeObject<POInvoicePaymentInfoViewModel>(response.Data.ToString());
                    return PartialView("_AddPaymentInfo", pOInvoicePaymentInfoView);
                }
                return PartialView("_AddPaymentInfo", new POInvoicePaymentInfoViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrder - EditPaymentInfo  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes the payment information for the specified payment info ID.
        /// </summary>
        /// <param name="paymentInfoId">The ID of the payment information to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the delete operation.
        /// <br>If the API call is successful and data is returned, the JSON result reflects the success of the operation.</br>
        /// <br>If the API call fails or no data is returned, the JSON result reflects the failure.</br>
        /// If an exception occurs, the exception details are logged, and a JSON result indicating an internal server error is returned.
        /// </returns>
        public async Task<IActionResult> DeletePaymentInfo(Guid paymentInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("PurchaseOrder/DeletePaymentInfo?paymentInfoId=" + paymentInfoId, tokenValue);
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

                _logger.LogError($"PurchaseOrder - DeletePaymentInfo  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Changes the approval status of the payment information for the specified ID.
        /// </summary>
        /// <param name="id">The ID of the payment information whose status is to be changed.</param>
        /// <param name="status">The new approval status to set.</param>
        /// <param name="reason">The reason for rejecting the payment information, if applicable. This parameter is optional.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the status change operation.
        /// <br>If the API call is successful, the JSON result reflects the success of the operation.</br>
        /// <br>If the API call fails, the JSON result reflects the failure.</br>
        /// If an exception occurs, the exception details are logged, and a JSON result indicating an internal server error is returned.
        /// </returns>
        public async Task<IActionResult> PaymentInfoChangeApprovedStatus(Guid id, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    Id = id,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PurchaseOrder/PaymentInfoChangeApprovedStatus", requestBody, tokenValue);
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
                _logger.LogError($"PurchaseOrder - PaymentInfoChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the service date for a receipt based on the provided receipt ID and term.
        /// </summary>
        /// <param name="receiptId">The ID of the receipt for which the service date is to be retrieved.</param>
        /// <param name="termId">The payment term Id used to calculate or determine the service date.</param>
        /// <returns>
        /// A JSON result containing the service date information.
        /// <br>If the API call is successful and data is returned, the JSON result contains the service date.</br>
        /// <br>If the API call fails or no data is returned, the JSON result reflects the failure, but still returns a JSON response.</br>
        /// If an exception occurs, the exception details are logged, and a JSON result indicating an internal server error is returned.
        /// </returns>
        public async Task<IActionResult> GetRecieptServiceDate(Guid receiptId, Guid termId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetRecieptServiceDate?receiptId=" + receiptId + "&termId=" + termId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - GetItemDetail  {ex.Message}");
                return Json(response);
            }
        }



        /// <summary>
        /// Retrieves the service date for a receipt based on the provided receipt ID and term.
        /// </summary>
        /// <param name="receiptId">The ID of the receipt for which the service date is to be retrieved.</param>
        /// <param name="termId">The termid to calculate or determine the service date.</param>
        /// <returns>
        /// A JSON result containing the service date information.
        /// <br>If the API call is successful and data is returned, the JSON result contains the service date.</br>
        /// <br>If the API call fails or no data is returned, the JSON result reflects the failure, but still returns a JSON response.</br>
        /// If an exception occurs, the exception details are logged, and a JSON result indicating an internal server error is returned.
        /// </returns>
        public async Task<IActionResult> GetReceiptDetailForPOBillLines(Guid receiptId, Guid termId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetReceiptDetailForPOBillLines?receiptId=" + receiptId + "&termId=" + termId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"PurchaseOrder - GetReceiptDetailForPOBillLines  {ex}");
                return Json(response);
            }
        }


        /// <summary>
        /// Calculates the end date of a service based on the provided service date and term.
        /// </summary>
        /// <param name="serviceDate">The starting date of the service.</param>
        /// <param name="Term">The term (in days) to add to the service date to determine the end date.</param>
        /// <returns>
        /// A JSON result containing the calculated service end date.
        /// <br>The JSON result includes a `data` property with the end date of the service.</br>
        /// </returns>
        public IActionResult GetServiceEndDate(DateTime serviceDate, double Term)
        {
            var DueDate = serviceDate.AddDays(Term);
            return Json(new { data = DueDate });
        }

        #region Invoice OCR

        /// <summary>
        /// Processes and populates the purchase order invoice with details extracted from an uploaded invoice file.
        /// </summary>
        /// <param name="Invoice">The invoice file to be processed.</param>
        /// <param name="PurchaseOrderId">The unique identifier of the purchase order associated with the invoice.</param>
        /// <param name="VendorId">The unique identifier of the vendor associated with the invoice.</param>
        /// <returns>
        /// A view result containing the populated <see cref="PurchaseOrderInvoiceViewModel"/> with invoice details.
        /// <br>The view model includes the invoice details such as vendor name, invoice number, dates, and the filename of the processed invoice.</br>
        /// </returns>
        /// <exception cref="Exception">Throws if there is an error during the API call or data processing.</exception>
        public async Task<IActionResult> PurchaseOrderInvoicePopulate(IFormFile Invoice, Guid PurchaseOrderId, long VendorId)
        {
            string FileSaveName = string.Empty;
            var imageName = Guid.NewGuid();

            try
            {
                PurchaseOrderInvoiceViewModel purchaseOrderInvoice = new PurchaseOrderInvoiceViewModel();
                purchaseOrderInvoice.InvoiceDate = DateTime.Now;
                purchaseOrderInvoice.DueDate = DateTime.Now;
                var purchaseOrderInvoiceViewModel = await GetPaymentCycleList(PurchaseOrderId);
                MemoryStream ms = new MemoryStream();
                Invoice.CopyTo(ms);
                byte[] fileBytes = ms.ToArray();
                string base64 = Convert.ToBase64String(fileBytes);
                ms.Dispose();
                string extenstion = "pdf";
                var fileName = Guid.NewGuid();

                var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));

                if (!System.IO.Directory.Exists(folderPath))
                    System.IO.Directory.CreateDirectory(folderPath);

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
                        string imagePath = Path.Combine(folderPath, $"{imageName}.jpg");
                        image.Quality = 100;
                        image.ColorSpace = ColorSpace.Gray;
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

                using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                {
                    engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                    using (FileStream file = new FileStream(Path.Combine(folderPath, $"{imageName}.jpg"), FileMode.Open))
                    {
                        using (var image = new Bitmap(file))
                        {
                            using (var pix = PixConverter.ToPix(image))
                            {
                                using (var page = engine.Process(pix))
                                {
                                    pdfText = page.GetText();

                                    //XmlSerializer serializer = new XmlSerializer(typeof(OcrModelPage));
                                    //using StringReader reader = new StringReader(page.GetAltoText(1));
                                    //pdfXmlText = (OcrModelPage)serializer.Deserialize(reader);

                                    //meanConfidenceLabel.InnerText = String.Format("{0:P}", page.GetMeanConfidence());
                                    //var test = page.GetTsvText(1);
                                }
                            }

                            image.Dispose();
                        }
                    }
                }

                List<MainInvoiceOcrViewModel> mainInvoiceOcrViewModel = new List<MainInvoiceOcrViewModel>();
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetInvoiceOcrData?vendorId=" + VendorId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    mainInvoiceOcrViewModel = JsonConvert.DeserializeObject<List<MainInvoiceOcrViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (mainInvoiceOcrViewModel != null && mainInvoiceOcrViewModel.Count > 0)
                    {
                        using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                        {
                            string height;
                            string width;
                            engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                            using (var img = Pix.LoadFromFile(Path.Combine(folderPath, $"{imageName}.jpg")))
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

                                                foreach (var item in mainInvoiceOcrViewModel)
                                                {
                                                    var lst = item.ChildInvoiceOcr.Where(p => (p.Left >= minLeft && p.Left <= maxLeft) && (p.Top >= minTop && p.Top <= maxTop)).FirstOrDefault();
                                                    if (lst != null)
                                                    {
                                                        if (item.DestinationField == "VendorName")
                                                        {
                                                            if (purchaseOrderInvoice.VendorName != null)
                                                                purchaseOrderInvoice.VendorName = purchaseOrderInvoice.VendorName.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoice.VendorName = wordText.Trim();
                                                        }
                                                        else if (item.DestinationField == "PurchaseOrderNo")
                                                        {
                                                            if (purchaseOrderInvoice.PurchaseOrderNo != null)
                                                                purchaseOrderInvoice.PurchaseOrderNo = purchaseOrderInvoice.PurchaseOrderNo.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoice.PurchaseOrderNo = wordText.Trim();
                                                        }
                                                        else if (item.DestinationField == "InvoiceDate")
                                                        {
                                                            DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                            purchaseOrderInvoice.InvoiceDate = result;
                                                        }
                                                        else if (item.DestinationField == "DueDate")
                                                        {
                                                            DateTime.TryParseExact(wordText.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result);
                                                            purchaseOrderInvoice.DueDate = result;
                                                        }
                                                        else if (item.DestinationField == "BillingAddress")
                                                        {
                                                            if (purchaseOrderInvoice.BillingAddress != null)
                                                                purchaseOrderInvoice.BillingAddress = purchaseOrderInvoice.BillingAddress.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoice.BillingAddress = wordText.Trim();
                                                        }
                                                        else if (item.DestinationField == "InvoiceNo")
                                                        {
                                                            if (purchaseOrderInvoice.InvoiceNo != null)
                                                                purchaseOrderInvoice.InvoiceNo = purchaseOrderInvoice.InvoiceNo.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoice.InvoiceNo = wordText.Trim();
                                                        }
                                                        else if (item.DestinationField == "Description")
                                                        {
                                                            if (purchaseOrderInvoice.Description != null)
                                                                purchaseOrderInvoice.Description = purchaseOrderInvoice.Description.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoice.Description = wordText.Trim();
                                                        }
                                                        else if (item.DestinationField == "PaymentCycleId")
                                                        {
                                                            if (purchaseOrderInvoice.PaymentCycleText != null)
                                                                purchaseOrderInvoice.PaymentCycleText = purchaseOrderInvoice.PaymentCycleText.Trim() + " " + wordText.Trim();
                                                            else
                                                                purchaseOrderInvoice.PaymentCycleText = wordText.Trim();
                                                        }
                                                    }
                                                }

                                                //var invoiceTextBounding = new InvoiceTextBounding
                                                //{
                                                //    Word = wordText,
                                                //    FontSize = (CalculateFontSize((float)wordBoundingBox.X1, (float)wordBoundingBox.Y1, (float)wordBoundingBox.Width, (float)wordBoundingBox.Height, (float)wordBoundingBox.Width, (float)wordBoundingBox.Height) / 3.125) + "px",
                                                //    X = wordBoundingBox.X1,
                                                //    Y = wordBoundingBox.Y1,
                                                //    Height = wordBoundingBox.Height,
                                                //    Width = wordBoundingBox.Width
                                                //};
                                            }
                                        } while (pageIterator.Next(PageIteratorLevel.Word));
                                    }
                                }
                            }
                        }
                    }
                }

                #region OCR OLD CODE
                //string headerText = string.Empty;
                //string Date = string.Empty;
                //string dueDate = string.Empty;
                //string invoiceNo = string.Empty;
                //string terms = string.Empty;

                //headerText = pdfText.Substring(0, pdfText.Length);
                //headerText = headerText.Trim();

                //var headerTextline = headerText.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();

                //for (int i = 0; i < headerTextline.Count; i++)
                //{
                //    if (headerTextline[i].ToLower().Contains("due date"))
                //    {
                //        //string[] Word = headerTextline[i].ToLower().Split(new string[] { "date" }, StringSplitOptions.RemoveEmptyEntries);
                //        //if (headerTextline[i].Contains("\n"))
                //        //{
                //        //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                //        //    Date = Dates[1];
                //        //}
                //        //else
                //        //{
                //        //    dueDate = Word[1];
                //        //}
                //        dueDate = ExtractDates(headerTextline[i]);
                //    }
                //    else if (headerTextline[i].ToLower().Contains("date"))
                //    {
                //        //string[] Word = headerTextline[i].ToLower().Split(new string[] { "date" }, StringSplitOptions.RemoveEmptyEntries);
                //        //if (headerTextline[i].Contains("\n"))
                //        //{
                //        //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                //        //    Date = Dates[1];
                //        //}
                //        //else
                //        //{
                //        //    dueDate = Word[1];
                //        //}
                //        Date = ExtractDates(headerTextline[i]);
                //    }
                //    else if (headerTextline[i].ToLower().Contains("invoice#"))
                //    {
                //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                //        invoiceNo = GetNextElement(Word, "invoice#");
                //        //if (headerTextline[i].Contains("\n"))
                //        //{
                //        //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                //        //    Date = Dates[1];
                //        //}
                //        //else
                //        //{
                //        //    dueDate = Word[1];
                //        //}
                //    }
                //    else if (headerTextline[i].ToLower().Contains("invoice #:"))
                //    {
                //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                //        invoiceNo = GetNextElement(Word, "#:");
                //        //if (headerTextline[i].Contains("\n"))
                //        //{
                //        //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                //        //    Date = Dates[1];
                //        //}
                //        //else
                //        //{
                //        //    dueDate = Word[1];
                //        //}
                //    }
                //    else if (headerTextline[i].ToLower().Contains("invoice #"))
                //    {
                //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                //        if (string.IsNullOrEmpty(invoiceNo))
                //            invoiceNo = GetNextElement(Word, "#");
                //        //if (headerTextline[i].Contains("\n"))
                //        //{
                //        //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                //        //    Date = Dates[1];
                //        //}
                //        //else
                //        //{
                //        //    dueDate = Word[1];
                //        //}
                //    }
                //    else if (headerTextline[i].ToLower().Contains("invoice"))
                //    {
                //        string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                //        if (string.IsNullOrEmpty(invoiceNo))
                //            invoiceNo = GetNextElement(Word, "invoice");
                //        //if (headerTextline[i].Contains("\n"))
                //        //{
                //        //    var Dates = headerTextline[i].Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                //        //    Date = Dates[1];
                //        //}
                //        //else
                //        //{
                //        //    dueDate = Word[1];
                //        //}
                //    }
                //    else if (headerTextline[i].ToLower().Contains("terms"))
                //    {
                //        if (headerTextline[i].Substring(5, headerTextline[i].Length - 5).Length < 50)
                //            terms = headerTextline[i].Substring(5, headerTextline[i].Length - 5);
                //    }
                //    else if (headerTextline[i].ToLower().Contains("terms #"))
                //    {
                //        if (headerTextline[i].Substring(7, headerTextline[i].Length - 7).Length < 50)
                //            terms = headerTextline[i].Substring(7, headerTextline[i].Length);
                //    }
                //    else if (headerTextline[i].ToLower().Contains("terms #:"))
                //    {
                //        if (headerTextline[i].Substring(8, headerTextline[i].Length - 8).Length < 50)
                //            terms = headerTextline[i].Substring(8, headerTextline[i].Length);
                //    }
                //    else if (headerTextline[i].ToLower().Contains("terms no"))
                //    {
                //        if (headerTextline[i].Substring(8, headerTextline[i].Length - 8).Length < 50)
                //            terms = headerTextline[i].Substring(8, headerTextline[i].Length);
                //    }
                //    else if (headerTextline[i].ToLower().Contains("terms no:"))
                //    {
                //        if (headerTextline[i].Substring(9, headerTextline[i].Length - 9).Length < 50)
                //            terms = headerTextline[i].Substring(9, headerTextline[i].Length);
                //    }
                //}

                //string VendorName = string.Empty;
                //string billingAddress = string.Empty;

                //if (headerTextline != null && headerTextline.Count > 0)
                //{
                //    VendorName = headerTextline[0];
                //    if (!string.IsNullOrEmpty(Convert.ToString(headerTextline[1])))
                //    {
                //        string.Join(billingAddress, ", ", headerTextline[1]);
                //    }
                //    if (!string.IsNullOrEmpty(Convert.ToString(headerTextline[2])))
                //    {
                //        string.Join(billingAddress, ", ", headerTextline[2]);
                //    }
                //    if (!string.IsNullOrEmpty(Convert.ToString(headerTextline[3])))
                //    {
                //        string.Join(billingAddress, ", ", headerTextline[3]);
                //    }
                //}

                //purchaseOrderInvoice.VendorName = VendorName;
                //purchaseOrderInvoice.BillingAddress = billingAddress;
                //purchaseOrderInvoice.PaymentCycle = terms.Trim();

                //if (!string.IsNullOrEmpty(terms))
                //{
                //    var isTermExist = paymentCycleLst.Any(p => p.Text.ToLower() == terms.ToLower().Trim());
                //    if (!isTermExist)
                //    {
                //        paymentCycleLst.Add(new SelectListItem
                //        {
                //            Text = terms.Trim(),
                //            Value = terms.Trim()
                //        });
                //    }
                //}

                //purchaseOrderInvoice.ListOfPaymentCycle = paymentCycleLst;
                //purchaseOrderInvoice.IsPopulated = true;
                //purchaseOrderInvoice.InvoiceDate = string.IsNullOrEmpty(Date) ? DateTime.Now : DateTime.Parse(Date);
                //purchaseOrderInvoice.DueDate = string.IsNullOrEmpty(dueDate) ? DateTime.Now : DateTime.Parse(dueDate);
                //purchaseOrderInvoice.InvoiceNo = invoiceNo;
                #endregion

                purchaseOrderInvoice.ListOfPaymentCycle = purchaseOrderInvoiceViewModel.ListOfPaymentCycle;
                purchaseOrderInvoice.ListOfSalesTax = purchaseOrderInvoiceViewModel.ListOfSalesTax;
                purchaseOrderInvoice.ListOfReceipt = purchaseOrderInvoiceViewModel.ListOfReceipt;
                purchaseOrderInvoice.ListOfDiscountType = purchaseOrderInvoiceViewModel.ListOfDiscountType;
                purchaseOrderInvoice.IsPopulated = true;
                purchaseOrderInvoice.PurchaseOrderId = PurchaseOrderId;
                purchaseOrderInvoice.InvoiceFileName = Convert.ToString(imageName);

                return View("CreatePurchaseOrderInvoice", purchaseOrderInvoice);

            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - Purchaseorderinvoicepopulate  {ex.Message}");
                return View("CreatePurchaseOrderInvoice", new PurchaseOrderInvoiceViewModel());
            }
        }

        /// <summary>
        /// Retrieves the payment cycle list for a specified purchase order.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order for which payment cycles are retrieved.</param>
        /// <returns>
        /// A <see cref="PurchaseOrderInvoiceViewModel"/> containing the payment cycle list and other related data.
        /// <br>Returns an empty <see cref="PurchaseOrderInvoiceViewModel"/> if the request fails or if no data is found.</br>
        /// </returns>
        /// <exception cref="Exception">Throws if there is an error during the API call or data processing.</exception>
        public async Task<PurchaseOrderInvoiceViewModel> GetPaymentCycleList(Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetPaymentCycles?purchaseOrderId=" + purchaseOrderId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = JsonConvert.DeserializeObject<PurchaseOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return purchaseOrderInvoiceViewModel;
                }
                else
                {
                    return new PurchaseOrderInvoiceViewModel();
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrder  - GetPaymentCycleList  {ex}");
                return new PurchaseOrderInvoiceViewModel();
            }
        }

        /// <summary>
        /// Retrieves text bounding boxes from an image and returns them in a JSON response.
        /// </summary>
        /// <param name="ImagePath">The path to the image file (without extension) from which text bounding boxes are extracted.</param>
        /// <returns>
        /// A JSON object containing:
        /// <list type="bullet">
        /// <item><description>A list of <see cref="InvoiceTextBounding"/> objects representing the text bounding boxes detected in the image.</description></item>
        /// <item><description>The height of the image region of interest, in pixels.</description></item>
        /// <item><description>The width of the image region of interest, in pixels.</description></item>
        /// </list>
        /// <remarks>
        /// The method uses Tesseract OCR to process the image and extract text bounding boxes.
        /// The image must be in the "Resources" folder and have a ".jpg" extension.
        /// </remarks>
        /// <exception cref="DirectoryNotFoundException">Thrown if the "Resources" or "tessdata" directory is not found.</exception>
        /// <exception cref="FileNotFoundException">Thrown if the specified image file does not exist.</exception>
        /// <exception cref="Exception">Thrown if there is an error during OCR processing or data extraction.</exception>
        public IActionResult GetAllTextBoundings(string ImagePath)
        {
            var invoiceTextBoundings = new List<InvoiceTextBounding>();
            var folderPath = Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");

            string height;
            string width;

            using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
            {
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
        /// Calculates the font size based on the position and size of the text bounding box relative to the maximum width and height.
        /// </summary>
        /// <param name="x">The X coordinate of the text bounding box.</param>
        /// <param name="y">The Y coordinate of the text bounding box.</param>
        /// <param name="width">The width of the text bounding box.</param>
        /// <param name="height">The height of the text bounding box.</param>
        /// <param name="maxWidth">The maximum allowable width for the font size calculation.</param>
        /// <param name="maxHeight">The maximum allowable height for the font size calculation.</param>
        /// <returns>
        /// The calculated font size based on the position and size of the bounding box, adjusted by the maximum width and height constraints.
        /// </returns>
        /// <remarks>
        /// This method uses adjustable factors to fine-tune the calculation:
        /// <list type="bullet">
        /// <item><description><paramref name="positionFactor"/> determines the contribution of the bounding box position to the font size.</description></item>
        /// <item><description><paramref name="sizeFactor"/> determines the contribution of the bounding box size to the font size.</description></item>
        /// </list>
        /// You can adjust <paramref name="positionFactor"/> and <paramref name="sizeFactor"/> to fit specific requirements or improve accuracy.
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
        #endregion

        #region DropDown Filter
        /// <summary>
        /// Retrieves a list of purchase order numbers filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the purchase order numbers for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result. If there is an error or the data is null, it returns the error response.
        /// <br>In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListPONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListPONumberListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListPONumberListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of purchase order types filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the purchase order types for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result. If there is an error or the data is null, it returns the error response.
        /// <br>In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListPOTypeListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListPOTypeListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListPOTypeListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of actions filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the actions for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result. If there is an error or the data is null, it returns the error response.
        /// <br>In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListActionListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListActionListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListActionListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of billable items filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the billable items for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result. If there is an error or the data is null, it returns the error response.
        /// <br>In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListBillableListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListBillableListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListBillableListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of billed items filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the billed items for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result. If there is an error or the data is null, it returns the error response.
        /// <br>In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListBilledListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListBilledListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListBilledListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of vendors filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the vendors for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br>In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListVendorListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListVendorListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of requestors filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the requestors for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListRequestorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListRequestorListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListRequestorListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of locations filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the locations for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListLocationListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListLocationListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of submitters filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the submitters for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListSubmmitedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListSubmmitedByListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListSubmmitedByListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approvers filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the approvers for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListApprovedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListApprovedByListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListApprovedByListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of invoice numbers filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the invoice numbers for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListInvoiceNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListInvoiceNumberListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListInvoiceNumberListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of batch numbers filtered for the purchase order list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the batch numbers for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POListBatchNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POListBatchNumberListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POListBatchNumberListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of purchase order numbers filtered for the purchase order open list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve the open purchase order numbers for the purchase order list.
        /// If the response is successful, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POOpenPONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POOpenPONumberListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POOpenPONumberListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of purchase order types filtered for the purchase order open list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method performs an asynchronous API call to fetch open purchase order types for the purchase order list.
        /// If the response is successful and the data is not null, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POOpenPOTypeListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POOpenPOTypeListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POOpenPOTypeListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of billable items filtered for the purchase order open list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method performs an asynchronous API call to fetch billable items for the purchase order open list.
        /// If the response is successful and the data is not null, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POOpenBillableListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POOpenBillableListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POOpenBillableListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of vendors filtered for the purchase order open list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method performs an asynchronous API call to fetch vendors for the purchase order open list.
        /// If the response is successful and the data is not null, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POOpenVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POOpenVendorListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POOpenVendorListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of requestors filtered for the purchase order open list.
        /// </summary>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method performs an asynchronous API call to fetch requestors for the purchase order open list.
        /// If the response is successful and the data is not null, it returns the data as a JSON result.
        /// <br> If there is an error or the data is null, it returns the error response.
        /// <br> In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> POOpenRequestorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POOpenRequestorListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POOpenRequestorListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of locations for the purchase order open list.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered locations.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POOpenLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POOpenLocationListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POOpenLocationListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of "Submitted By" items for the purchase order open list.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered "Submitted By" items.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POOpenSubmmitedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POOpenSubmmitedByListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POOpenSubmmitedByListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of "Approved By" items for the purchase order open list.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered "Approved By" items.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POOpenApprovedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POOpenApprovedByListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POOpenApprovedByListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of invoice numbers for the purchase order open list.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered invoice numbers.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POOpenInvoiceNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POOpenInvoiceNumberListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POOpenInvoiceNumberListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of batch numbers for the purchase order open list.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered batch numbers.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POOpenBatchNumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POOpenBatchNumberListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POOpenBatchNumberListFilter  {ex.Message}");
                return Json(response);
            }
        }


        /// <summary>
        /// Retrieves a filtered list of closed purchase order numbers.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered closed purchase order numbers.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POClosePONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POClosePONumberListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POClosePONumberListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of vendors for closed purchase orders.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered vendors for closed purchase orders.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POCloseVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POCloseVendorListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POCloseVendorListFilter  {ex.Message}");
                return Json(response);
            }
        }


        /// <summary>
        /// Retrieves a filtered list of transaction branch for the POtoAsset grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered transaction branch for the POtoAsset grid.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POtoAssetTransactionBranchListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POtoAssetTransactionBranchListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POtoAssetTransactionBranchListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of purchase orders for the POtoAsset grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered purchase orders for the POtoAsset grid.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POtoAssetPOListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POtoAssetPOListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POtoAssetPOListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of locations for the POtoAsset grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered locations for the POtoAsset grid.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POtoAssetLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POtoAssetLocationListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POtoAssetLocationListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of transaction types for the POtoAsset grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered transaction types for the POtoAsset grid.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POtoAseetTransactionTypeListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POtoAseetTransactionTypeListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POtoAseetTransactionTypeListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of item descriptions for the POtoAsset grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered item descriptions for the POtoAsset grid.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> POtoAseetItemDescListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POtoAseetItemDescListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - POtoAseetItemDescListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of purchase order numbers for ArchivePO grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered archived purchase order numbers.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> ArchivedPONumberListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/ArchivedPONumberListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - ArchivedPONumberListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of purchase order types for the ArchivedPO grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered archived purchase order types.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> ArchivedPOTypeListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/ArchivedPOTypeListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - ArchivedPOTypeListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of purchase order action for the ArchivedPO grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered archived purchase order actions.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> ArchivedPOActionListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/ArchivedPOActionListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - ArchivedPOActionListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of billable for the ArchivedPO grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered billable.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> ArchivedPOBillableListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/ArchivedPOBillableListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - ArchivedPOBillableListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of vendors for the ArchivedPO grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered vendors.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> ArchivedPOVendorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/ArchivedPOVendorListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - ArchivedPOVendorListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of requestors for the ArchivedPO grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered requestors.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> ArchivedPORequestorListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/ArchivedPORequestorListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - ArchivedPORequestorListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of locations for the ArchivedPO grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered locations.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> ArchivedPOLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/ArchivedPOLocationListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - ArchivedPOLocationListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of asset IDs for assignment in the Purchase Order process.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered asset IDs.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> AssignAssetIDSListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AssignAssetIDSListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - AssignAssetIDSListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of asset descriptions for AssignAsset grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered asset descriptions.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> AssignAssetDescListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AssignAssetDescListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - AssignAssetDescListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of asset categories for AssignAsset grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered asset categories.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> AssignAssetCategoryListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AssignAssetCategoryListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - AssignAssetCategoryListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of departments for AssignAsset grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered departments.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> AssignAssetDepartmentListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AssignAssetDepartmentListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - AssignAssetDepartmentListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of "assign to" options for AssignAsset grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered "assign to" options.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> AssignAssetAssignToListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AssignAssetAssignToListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - AssignAssetAssignToListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of current administrators for AssignAsset grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the filtered current administrators.
        /// <br/>If the response is not successful or the data is null, it returns a JsonResult with the error response.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error message.
        /// </returns>
        public async Task<IActionResult> AssignAssetCurrentAdminListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/AssignAssetCurrentAdminListFilter", tokenValue);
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
                _logger.LogError($"PurchaseOrder - AssignAssetCurrentAdminListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of options for marking assets as billable or non-billable.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects with options for billable status.
        /// <br/>The list includes "Yes" and "No" options.
        /// </returns>
        public IActionResult AssignAssetBillableListFilter()
        {
            List<SelectListItem> billabeList = CommonMethods.YesNoDropDownList();
            return Json(billabeList);
        }

        /// <summary>
        /// Converts purchase orders to asset grid item description filters based on the provided item code and purchase order IDs.
        /// </summary>
        /// <param name="itemCodeId">The unique identifier for the item code.</param>
        /// <param name="purchaseOrderId">The unique identifier for the purchase order.</param>
        /// <returns>A JSON result containing a list of <see cref="SelectListItem"/> objects or an error response.</returns>
        /// <remarks>
        /// The method makes an asynchronous API call to retrieve asset item descriptions filtered by the given item code and purchase order IDs.
        /// If the response is successful, it returns the data as a JSON result. If there is an error or the data is null, it returns the error response.
        /// <br>In case of an exception, the error is logged and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> ConvertPOsToAssetsItemDescFilter(Guid itemCodeId, Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/ConvertPOsToAssetsItemDescFilter?itemCodeId=" + itemCodeId + "&purchaseOrderId=" + purchaseOrderId, tokenValue);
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
                _logger.LogError($"PurchaseOrder - ConvertPOsToAssetsItemDescFilter  {ex.Message}");
                return Json(response);
            }
        }
        #endregion

        /// <summary>
        /// Retrieves the details for adding a new vendor and returns a partial view for the vendor addition form.
        /// </summary>
        /// <returns>
        /// Returns a partial view containing the customer addition form.
        /// <br>If the operation is successful, the view is populated with the customer details.
        /// <br>If no details are retrieved or an error occurs, the view is populated with an empty customer view model.
        /// <br>If an exception occurs, the exception details are logged, and the view is populated with an empty customer view model.
        /// </returns>
        public async Task<IActionResult> AddVendor()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/AddVendor", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorMasterViewModel vendorMasterViewModel = JsonConvert.DeserializeObject<VendorMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

        public async Task<IActionResult> AddItem()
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
                    return PartialView("_AddItem", itemCodeViewModel);
                }
                //vendorMasterViewModel.VendorName = vendorName;
                return PartialView("_AddItem", new ItemCodeViewModel());
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrder - AddItem  {ex.Message}");
                return PartialView("_AddItem", new ItemCodeViewModel());

            }
        }

        public async Task<IActionResult> GetNetDueById(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetNetDueById?id=" + id, tokenValue);
                if (response != null)
                    return Json(response);
                else
                    return Json(new ApiResponseModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PaymentTerms - GetNetDueById  {ex}");
                return Json(response);
            }
        }

        public async Task<IActionResult> GetNextGLCodes(string searchTerm = "", int page = 1, int pageSize = 25, Guid? crntGlCodeId = (Guid?)null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetNextGLCodes?searchTerm=" + searchTerm + "&page=" + page + "&pageSize=" + pageSize + "&crntGlCodeId=" + crntGlCodeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    GLCodePaginationModel jobTicketInvoiceFileViewModel = JsonConvert.DeserializeObject<GLCodePaginationModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(jobTicketInvoiceFileViewModel);
                }
                else
                {
                    return Json(new GLCodePaginationModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicket - GetNextGLCodes  {ex}");
                return Json(response);
            }
        }


        #region PO invoice- Populate Throgh File

        /// <summary>
        /// Processes and populates the purchase order invoice with details extracted from an uploaded invoice file.
        /// </summary>
        /// <param name="Invoice">The invoice file to be processed.</param>
        /// <param name="PurchaseOrderId">The unique identifier of the purchase order associated with the invoice.</param>
        /// <param name="VendorId">The unique identifier of the vendor associated with the invoice.</param>
        /// <returns>
        /// A view result containing the populated <see cref="PurchaseOrderInvoiceViewModel"/> with invoice details.
        /// <br>The view model includes the invoice details such as vendor name, invoice number, dates, and the filename of the processed invoice.</br>
        /// </returns>
        /// <exception cref="Exception">Throws if there is an error during the API call or data processing.</exception>
        public IActionResult POInvoicePopulateFile(IFormFile Invoice, Guid PurchaseOrderId, long VendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string FileSaveName = string.Empty;
                string extenstion = "pdf";
                var imageName = Guid.NewGuid().ToString();
                var fileName = Guid.NewGuid().ToString();

                MemoryStream ms = new MemoryStream();
                Invoice.CopyTo(ms);
                byte[] fileBytes = ms.ToArray();
                string base64 = Convert.ToBase64String(fileBytes);
                ms.Dispose();

                var folderPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));
                var ImagePath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "BillImages"));
                if (!System.IO.Directory.Exists(folderPath))
                    System.IO.Directory.CreateDirectory(folderPath);
                if (!System.IO.Directory.Exists(ImagePath))
                    System.IO.Directory.CreateDirectory(ImagePath);

                System.IO.File.WriteAllBytes(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, extenstion)), Convert.FromBase64String(base64));

                #region New Code For Atatchement Saving
                var AttachmentsaveFilePath = Path.Combine(folderPath, string.Format("{0}.{1}", imageName, "pdf"));
                string attachmentBase64 = string.Empty;
                // Check if the file exists
                if (System.IO.File.Exists(AttachmentsaveFilePath))
                {
                    // Read the file content into a byte array
                    byte[] attchfileBytes = System.IO.File.ReadAllBytes(AttachmentsaveFilePath);
                    attachmentBase64 = Convert.ToBase64String(attchfileBytes); // Convert the byte array to a Base64 string
                }
                #endregion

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

                PurchaseOrderInvoiceViewModel purchaseOrderInvoiceViewModel = new PurchaseOrderInvoiceViewModel();
                purchaseOrderInvoiceViewModel.IsVendorExist = true;
                purchaseOrderInvoiceViewModel.InvoiceFileName = imageName;
                purchaseOrderInvoiceViewModel.AttchedFileName = Invoice.FileName;

                #region Ocr Code 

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

                using (iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(Path.Combine(folderPath, string.Format("{0}.{1}", imageName, "pdf"))))
                {
                    for (int page = 1; page <= reader.NumberOfPages; page++)
                    {
                        iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
                        pdfText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                    }
                }

                var languageFilePath = Path.Combine(_hostingEnvironment.ContentRootPath, "tessdata");

                using (var engine = new TesseractEngine(languageFilePath, "eng", EngineMode.Default))
                {
                    engine.DefaultPageSegMode = PageSegMode.SingleBlock;

                    using (System.IO.FileStream fs = new FileStream(Path.Combine(ImagePath, $"{imageName}.jpg"), FileMode.Open))
                    {
                        using (var image = new Bitmap(fs))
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
                    //else if (headerTextline[i].ToLower().Contains("p.o. number:"))
                    //{
                    //    string[] Word = headerTextline[i].ToLower().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                    //    if (string.IsNullOrEmpty(PoNo))
                    //        PoNo = GetNextElement(Word, "Number:");
                    //}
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

                if (string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.BillingAddress))
                    purchaseOrderInvoiceViewModel.BillingAddress = billingAddress;
                purchaseOrderInvoiceViewModel.GrandTotal = totalAmount;
                purchaseOrderInvoiceViewModel.IsPopulated = true;
                purchaseOrderInvoiceViewModel.InvoiceDate = string.IsNullOrEmpty(Date) ? DateTime.Now : DateTime.Parse(Date);
                purchaseOrderInvoiceViewModel.DueDate = string.IsNullOrEmpty(dueDate) ? DateTime.Now : DateTime.Parse(dueDate);
                purchaseOrderInvoiceViewModel.InvoiceNo = invoiceNo;

                #endregion

                #region HighLight Code 


                List<HighlightTextViewModel> highlightTextViewModels = new List<HighlightTextViewModel>();
                string[] words;
                //if (!string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.VendorName))
                //{
                //    words = purchaseOrderInvoiceViewModel.VendorName.Trim().Split(' ');
                //    foreach (var word in words)
                //    {
                //        highlightTextViewModels.Add(new HighlightTextViewModel
                //        {
                //            MainWord = word,
                //        });
                //    }
                //}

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

                //if (!string.IsNullOrWhiteSpace(purchaseOrderInvoiceViewModel.VendorName))
                //   textsToHighlight.Add(purchaseOrderInvoiceViewModel.VendorName);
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


                var pdfPath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}", "Resources"));

                var highlightFile = HighlightTextInPDF(Path.Combine(pdfPath, $"{imageName}.pdf"), highlightTextViewModels);
                if (highlightFile != null && highlightFile.Length > 0)
                {
                    var highLightFileName = Guid.NewGuid().ToString();
                    System.IO.File.WriteAllBytes(Path.Combine(pdfPath, $"{highLightFileName}.pdf"), highlightFile);
                    purchaseOrderInvoiceViewModel.InvoiceFullPath = Path.Combine(pdfPath, $"{highLightFileName}.pdf");
                    purchaseOrderInvoiceViewModel.InvoiceFileName = highLightFileName + extenstion;
                }

                purchaseOrderInvoiceViewModel.BillFrequency = true;

                if (!string.IsNullOrEmpty(attachmentBase64))
                {
                    purchaseOrderInvoiceViewModel.AttchementBase64 = attachmentBase64;
                }

                #endregion
                if (!string.IsNullOrEmpty(terms))
                {
                    purchaseOrderInvoiceViewModel.OcrTermName = terms.ToLower().Trim();
                }

                response.Data = purchaseOrderInvoiceViewModel;
                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrder - POInvoicePopulateFile  {ex}");
            }
            return Json(response);
        }

        #endregion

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

        #region Highlight use methods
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
        #endregion

        #region file ocr methods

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
        #endregion


        /// <summary>
        /// Retrieves branch mapping data based on the specified branch location ID.
        /// </summary>
        /// <param name="branchLocationId">The ID of the branch location for which the mapping data is to be retrieved.</param>
        /// <returns>A JSON response containing the branch mapping data for the specified branch location ID.
        /// If the request is successful, it returns the raw JSON response from the API endpoint.
        /// If the response code indicates failure, it returns the JSON response with the failure details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch branch mapping data for a given branch location ID.
        /// It constructs a request to the "JobTicket/FillBranchMappingData" API endpoint with the branch location ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK), it returns the raw JSON response from the API endpoint.
        /// If an error occurs during the API call, the method logs the exception and returns the JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> GetBranchMappingData(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/FillBranchMappingData?branchLocationId=" + branchLocationId, tokenValue);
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
                _logger.LogError($"PurchaseOrder - GetBranchMappingData  {ex}");
                return Json(response);
            }
        }


        public async Task<IActionResult> GetPODetailItems(long vendorId, string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetPODetailItems?vendorId=" + vendorId + "&searchTerm=" + searchTerm + "&page=" + page + "&pageSize=" + pageSize, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodePaginationModel jobTicketInvoiceFileViewModel = JsonConvert.DeserializeObject<ItemCodePaginationModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(jobTicketInvoiceFileViewModel);
                }
                else
                {
                    return Json(new ItemCodePaginationModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrder - GetPODetailItems  {ex}");
                return Json(response);
            }
        }


        public async Task<IActionResult> GetPOInvoiceAttachments(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetPOInvoiceAttachments?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<AttachmentViewModel> attachments = JsonConvert.DeserializeObject<List<AttachmentViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    response.Data = attachments;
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
                _logger.LogError($"PurchaseOrder - GetPOInvoiceAttachments  {ex}");
                return Json(response);
            }

        }

    }
}
