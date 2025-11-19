using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Rogue.Web.Areas.Vendor.Controllers
{
    [Area("Vendor")]
    [ValidateVendorLogin]
    public class PurchaseOrderController : Controller
    {
        private readonly ILogger<PurchaseOrderController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public PurchaseOrderController(ILogger<PurchaseOrderController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }
        public IActionResult Index()
        {
            return View();
        }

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

                response = await _apiHelper.PostAsync("VendorPurchaseOrder/GetVendorsPurchaseOrders", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorPurchaseOrdersData objDataResponse = JsonConvert.DeserializeObject<VendorPurchaseOrdersData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                response = _apiHelper.PostFormDataAsync(multiContent, "PurchaseOrderInvoice/UploadPOInvoice", tokenValue).Result;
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

        private byte[] GetFileBytes(IFormFile file)
        {
            Stream sr = file.OpenReadStream();
            BinaryReader br = new BinaryReader(sr);
            return br.ReadBytes((Int32)sr.Length);
        }

        [HttpGet]
        public IActionResult StatusFilters()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).ToList();
            return Json(enumJobPayType);
        }

        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(p => p.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }

        public async Task<IActionResult> DownloadDocument(Guid InvoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrderInvoice/DownloadVendorPOInvoice?InvoiceId=" + InvoiceId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(response.Data);
                    return File(bytes, GetContentType(response.Data), Path.GetFileName(response.Data));
                }
                return View("Index");
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrderInvoice - DownloadDocument  {ex.Message}");
                return View("Index");
            }
        }

        private string GetContentType(string path)
        {
            var provider = new FileExtensionContentTypeProvider();

            if (!provider.TryGetContentType(path, out string contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }

        public async Task<IActionResult> GetCommentDetails(Guid id, string poNo, string invNo)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrderInvoice/GetInvoiceComments?invoiceId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<PurchaseOrderInvoiceCommentsViewModel> purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<List<PurchaseOrderInvoiceCommentsViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.PoNo = poNo;
                    ViewBag.InvNo = invNo;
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

        public async Task<IActionResult> SaveComment(Guid InvoiceId, string Comment)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                AddInvoiceCommentRequestViewModel request = new AddInvoiceCommentRequestViewModel
                {
                    InvoiceId = InvoiceId,
                    Comments = Comment
                };
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrderInvoice/AddInvoiceComment", requestBody, tokenValue);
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

        public async Task<IActionResult> PurchaseOrderDetail(Guid purchaseOrderId, Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("VendorPurchaseOrder/GetVendorPurchaseOrderDetail?purchaseOrderId=" + purchaseOrderId + "&invoiceId=" + invoiceId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorPODetailViewModel vendorPODetailViewModel = JsonConvert.DeserializeObject<VendorPODetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(vendorPODetailViewModel);
                }
                return View(new VendorPODetailViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PurchaseOrderInvoice - PurchaseOrderDetail  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> DetailView(string purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/Edit?purchaseOrderId=" + purchaseOrderId + "&isVendorPortal=true", tokenValue);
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
    }
}
