using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Rogue.Web.Areas.Vendor.Controllers
{
    [Area("Vendor")]
    [ValidateVendorLogin]
    public class GeneralController : Controller
    {
        private readonly ILogger<GeneralController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public GeneralController(ILogger<GeneralController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var Id = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/Edit?Id=" + Id + "&IsShowVendorPortal=" + true, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorMasterViewModel vendorMasterViewModel = JsonConvert.DeserializeObject<VendorMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Add";
                    return View(vendorMasterViewModel);
                }
                else
                {
                    return View(new VendorMasterViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"General - AddVender  {ex.Message}");
                return View(new VendorMasterViewModel());
            }
        }

        public async Task<IActionResult> AddVendorItem()
        {
            ApiResponseModel response = new ApiResponseModel();
            VendorItemDetailsViewModel model = new VendorItemDetailsViewModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/AddVendorItem", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorItemDetailsViewModel vendorItemDetailsViewModel = JsonConvert.DeserializeObject<VendorItemDetailsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_ItemDetails", vendorItemDetailsViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"General - AddVendorItem  {ex.Message}");
                throw;
            }
            return PartialView("_ItemDetails", model);
        }

        [HttpPost]
        public IActionResult SaveOrUpdate(VendorMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                request.IsShowVendorPortal = true;
                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {
                    { new StringContent(request.Id.ToString()), "Id" },
                    { new StringContent(request.VendorID), "VendorID" },
                    { new StringContent(request.IsShowVendorPortal.ToString()), "IsShowVendorPortal" },
                    { new StringContent(request.ApprovedStatus.ToString()), "ApprovedStatus" },
                    { new StringContent(request.Status.ToString()), "Status" }
                };
                if (request.ApprovedBy != null)
                    multiContent.Add(new StringContent(request.ApprovedBy.ToString()), "ApprovedBy");
                if (request.RejectReason != null)
                    multiContent.Add(new StringContent(request.RejectReason.ToString()), "RejectReason");
                multiContent.Add(new StringContent(request.TotalBalance.ToString()), "TotalBalance");
                multiContent.Add(new StringContent(request.PrePaymentBalance.ToString()), "PrePaymentBalance");

                if (request.VendorName != null)
                    multiContent.Add(new StringContent(request.VendorName.ToString()), "VendorName");
                if (request.IsAddToHauler != null)
                    multiContent.Add(new StringContent(request.IsAddToHauler.ToString()), "IsAddToHauler");
                if (request.Note != null)
                    multiContent.Add(new StringContent(request.Note.ToString()), "Note");
                if (request.CompanyName != null)
                    multiContent.Add(new StringContent(request.CompanyName.ToString()), "CompanyName");
                if (request.ContactName != null)
                    multiContent.Add(new StringContent(request.ContactName.ToString()), "ContactName");
                if (request.Email != null)
                    multiContent.Add(new StringContent(request.Email.ToString()), "Email");
                if (request.Web != null)
                    multiContent.Add(new StringContent(request.Web.ToString()), "Web");
                if (request.PaymentMethodId != null)
                    multiContent.Add(new StringContent(request.PaymentMethodId.ToString()), "PaymentMethodId");
                if (request.Phone1 != null)
                    multiContent.Add(new StringContent(request.Phone1.ToString()), "Phone1");
                if (request.Phone2 != null)
                    multiContent.Add(new StringContent(request.Phone2.ToString()), "Phone2");
                if (request.Fax != null)
                    multiContent.Add(new StringContent(request.Fax.ToString()), "Fax");
                if (request.AccountReference != null)
                    multiContent.Add(new StringContent(request.AccountReference.ToString()), "AccountReference");
                if (request.BillingAddress != null)
                    multiContent.Add(new StringContent(request.BillingAddress.ToString()), "BillingAddress");
                if (request.BillingAddressCity != null)
                    multiContent.Add(new StringContent(request.BillingAddressCity.ToString()), "BillingAddressCity");
                if (request.BillingAddressState != null)
                    multiContent.Add(new StringContent(request.BillingAddressState.ToString()), "BillingAddressState");
                if (request.BillingAddressCountry != null)
                    multiContent.Add(new StringContent(request.BillingAddressCountry.ToString()), "BillingAddressCountry");
                if (request.BillingAddressZipCode != null)
                    multiContent.Add(new StringContent(request.BillingAddressZipCode.ToString()), "BillingAddressZipCode");
                if (request.PhysicalAddress != null)
                    multiContent.Add(new StringContent(request.PhysicalAddress.ToString()), "PhysicalAddress");
                if (request.PhysicalAddressCity != null)
                    multiContent.Add(new StringContent(request.PhysicalAddressCity.ToString()), "PhysicalAddressCity");
                if (request.PhysicalAddressState != null)
                    multiContent.Add(new StringContent(request.PhysicalAddressState.ToString()), "PhysicalAddressState");
                if (request.PhysicalAddressCountry != null)
                    multiContent.Add(new StringContent(request.PhysicalAddressCountry.ToString()), "PhysicalAddressCountry");
                if (request.PhysicalAddressZipCode != null)
                    multiContent.Add(new StringContent(request.PhysicalAddressZipCode.ToString()), "PhysicalAddressZipCode");
                if (request.PaymentCycleId != null)
                    multiContent.Add(new StringContent(request.PaymentCycleId.ToString()), "PaymentCycleId");
                if (request.PaymentTermNote != null)
                    multiContent.Add(new StringContent(request.PaymentTermNote.ToString()), "Description");
                if (request.PaymentById != null)
                    multiContent.Add(new StringContent(request.PaymentById.ToString()), "PaymentById");
                if (request.PaymentTypeId != null)
                    multiContent.Add(new StringContent(request.PaymentTypeId.ToString()), "PaymentTypeId");
                if (request.PaymentMethodId != null)
                    multiContent.Add(new StringContent(request.PaymentMethodId.ToString()), "PaymentMethodId");
                var categoryArray = request.VendorTypes.ToArray();
                var jsoncategoryArray = JsonConvert.SerializeObject(categoryArray);
                if (request.VendorTypes != null)
                {
                    multiContent.Add(new StringContent(jsoncategoryArray), "VendorTypes");
                    multiContent.Add(new StringContent(jsoncategoryArray), "StrVendorTypes");
                }
                multiContent.Add(new StringContent(request.Status.ToString()), "Status");
                if (request.VendorContactsViewModels != null && request.VendorContactsViewModels.Count > 0)
                {
                    for (int i = 0; i < request.VendorContactsViewModels.Count; i++)
                    {
                        if (request.VendorContactsViewModels[i].VendorContactId != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].VendorContactId.ToString()), "VendorContactsViewModels[" + i + "].VendorContactId");
                        multiContent.Add(new StringContent(request.VendorContactsViewModels[i].VendorId.ToString()), "VendorContactsViewModels[" + i + "].VendorId");
                        if (request.VendorContactsViewModels[i].CompanyName != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].CompanyName.ToString()), "VendorContactsViewModels[" + i + "].CompanyName");
                        if (request.VendorContactsViewModels[i].Name != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].Name.ToString()), "VendorContactsViewModels[" + i + "].Name");
                        if (request.VendorContactsViewModels[i].JobTitle != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].JobTitle.ToString()), "VendorContactsViewModels[" + i + "].JobTitle");
                        //if (request.VendorContactsViewModels[i].City != null)
                        //    multiContent.Add(new StringContent(request.VendorContactsViewModels[i].City.ToString()), "VendorContactsViewModels[" + i + "].City");
                        //if (request.VendorContactsViewModels[i].State != null)
                        //    multiContent.Add(new StringContent(request.VendorContactsViewModels[i].State.ToString()), "VendorContactsViewModels[" + i + "].State");
                        if (request.VendorContactsViewModels[i].CityId != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].CityId.ToString()), "VendorContactsViewModels[" + i + "].CityId");
                        if (request.VendorContactsViewModels[i].StateId != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].StateId.ToString()), "VendorContactsViewModels[" + i + "].StateId");
                        if (request.VendorContactsViewModels[i].CountyId != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].CountyId.ToString()), "VendorContactsViewModels[" + i + "].CountyId");
                        if (request.VendorContactsViewModels[i].Email != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].Email.ToString()), "VendorContactsViewModels[" + i + "].Email");
                        if (request.VendorContactsViewModels[i].Phone != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].Phone.ToString()), "VendorContactsViewModels[" + i + "].Phone");
                        if (request.VendorContactsViewModels[i].IsContactPersonNotification != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].IsContactPersonNotification.ToString()), "VendorContactsViewModels[" + i + "].IsContactPersonNotification");
                    }
                }

                if (request.VendorItemDetailsViewModels != null && request.VendorItemDetailsViewModels.Count > 0)
                {
                    for (int i = 0; i < request.VendorItemDetailsViewModels.Count; i++)
                    {
                        if (request.VendorItemDetailsViewModels[i].ItemCodeId != null)
                            multiContent.Add(new StringContent(request.VendorItemDetailsViewModels[i].ItemCodeId.ToString()), "VendorItemDetailsViewModels[" + i + "].ItemCodeId");
                        if (request.VendorItemDetailsViewModels[i].ItemDescription != null)
                            multiContent.Add(new StringContent(request.VendorItemDetailsViewModels[i].ItemDescription.ToString()), "VendorItemDetailsViewModels[" + i + "].ItemDescription");
                        if (request.VendorItemDetailsViewModels[i].ItemClassName != null)
                            multiContent.Add(new StringContent(request.VendorItemDetailsViewModels[i].ItemClassName.ToString()), "VendorContactsViewModels[" + i + "].ItemClassName");
                        if (request.VendorItemDetailsViewModels[i].RentalUnitName != null)
                            multiContent.Add(new StringContent(request.VendorItemDetailsViewModels[i].RentalUnitName.ToString()), "VendorItemDetailsViewModels[" + i + "].RentalUnitName");
                        if (request.VendorItemDetailsViewModels[i].PurchaseUnitName != null)
                            multiContent.Add(new StringContent(request.VendorItemDetailsViewModels[i].PurchaseUnitName.ToString()), "VendorItemDetailsViewModels[" + i + "].PurchaseUnitName");
                        if (request.VendorItemDetailsViewModels[i].LeaseUnitName != null)
                            multiContent.Add(new StringContent(request.VendorItemDetailsViewModels[i].LeaseUnitName.ToString()), "VendorItemDetailsViewModels[" + i + "].LeaseUnitName");
                        if (request.VendorItemDetailsViewModels[i].TaxAndAdditionalCharges != null)
                            multiContent.Add(new StringContent(request.VendorItemDetailsViewModels[i].TaxAndAdditionalCharges.ToString()), "VendorItemDetailsViewModels[" + i + "].TaxAndAdditionalCharges");
                        multiContent.Add(new StringContent(request.VendorItemDetailsViewModels[i].ApprovedStatus.ToString()), "VendorItemDetailsViewModels[" + i + "].ApprovedStatus");
                        if (request.VendorItemDetailsViewModels[i].ApprovedStatusText != null)
                            multiContent.Add(new StringContent(request.VendorItemDetailsViewModels[i].ApprovedStatusText.ToString()), "VendorItemDetailsViewModels[" + i + "].ApprovedStatusText");
                    }
                }

                if (request.ItemPriceCostInfoViewModels != null && request.ItemPriceCostInfoViewModels.Count > 0)
                {
                    for (int i = 0; i < request.ItemPriceCostInfoViewModels.Count; i++)
                    {
                        multiContent.Add(new StringContent(request.ItemPriceCostInfoViewModels[i].PriceCostInfoId.ToString()), "ItemPriceCostInfoViewModels[" + i + "].PriceCostInfoId");
                        if (request.ItemPriceCostInfoViewModels[i].ItemCodeId != null)
                            multiContent.Add(new StringContent(request.ItemPriceCostInfoViewModels[i].ItemCodeId.ToString()), "ItemPriceCostInfoViewModels[" + i + "].ItemCodeId");
                        multiContent.Add(new StringContent(request.ItemPriceCostInfoViewModels[i].VendorId.ToString()), "ItemPriceCostInfoViewModels[" + i + "].VendorId");
                        if (request.ItemPriceCostInfoViewModels[i].VendorName != null)
                            multiContent.Add(new StringContent(request.ItemPriceCostInfoViewModels[i].VendorName.ToString()), "ItemPriceCostInfoViewModels[" + i + "].VendorName");
                        multiContent.Add(new StringContent(request.ItemPriceCostInfoViewModels[i].ApprovedStatus.ToString()), "ItemPriceCostInfoViewModels[" + i + "].ApprovedStatus");
                        multiContent.Add(new StringContent(request.ItemPriceCostInfoViewModels[i].ApprovedStatusText.ToString()), "ItemPriceCostInfoViewModels[" + i + "].ApprovedStatusText");
                    }
                }

                if (request.VendorDocumentsMappingViewModels != null && request.VendorDocumentsMappingViewModels.Count > 0)
                {
                    for (int m = 0; m < request.VendorDocumentsMappingViewModels.Count; m++)
                    {
                        if (request.VendorDocumentsMappingViewModels[m].DocumentFile != null)
                        {
                            var fileContent = new ByteArrayContent(GetFileBytes(request.VendorDocumentsMappingViewModels[m].DocumentFile));
                            fileContent.Headers.ContentType =
                                MediaTypeHeaderValue.Parse("multipart/form-data");
                            multiContent.Add(fileContent, "VendorDocumentsMappingViewModels[" + m + "].DocumentFile", request.VendorDocumentsMappingViewModels[m].DocumentFile.Name);
                            multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].DocumentMappingId.ToString()), "VendorDocumentsMappingViewModels[" + m + "].DocumentMappingId");
                            multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].VendorId.ToString()), "VendorDocumentsMappingViewModels[" + m + "].VendorId");
                            multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].DateAdded.ToString()), "VendorDocumentsMappingViewModels[" + m + "].DateAdded");
                            multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].DateEdited.ToString()), "VendorDocumentsMappingViewModels[" + m + "].DateEdited");
                            multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].DocumentFile.FileName), "VendorDocumentsMappingViewModels[" + m + "].DisplayName");
                            multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].DocumentId.ToString()), "VendorDocumentsMappingViewModels[" + m + "].DocumentId");
                        }
                    }
                }

                response = _apiHelper.PostFormDataAsync(multiContent, "Vendor/Save", tokenValue).Result;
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

                _logger.LogError($"General - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> GetItemDetails(Guid itemCodeID)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorItemDetail?itemCodeID=" + itemCodeID, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ManageVendorItemAndPriceCostInfo manageVendorItemAndPriceCostInfo = JsonConvert.DeserializeObject<ManageVendorItemAndPriceCostInfo>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = manageVendorItemAndPriceCostInfo, Code = 200 });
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

                _logger.LogError($"Vendor - GetItemDetails  {ex.Message}");
                return Json(response);
            }
        }

        public IActionResult GetPriceRateDetails(ItemPriceCostInfoViewModel model)
        {
            return PartialView("_PriceRates", model);
        }

        public async Task<IActionResult> GetVendorUnitList(long vendorId, Guid itemCodeId, string itemName)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetVendorUnitList?vendorId=" + vendorId + "&itemCodeId=" + itemCodeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<VendorItemDetailListViewModel> vendorItemDetailListViewModels = JsonConvert.DeserializeObject<List<VendorItemDetailListViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.ItemName = itemName;
                    return PartialView("_ItemUnitDetail", vendorItemDetailListViewModels);
                }
                else
                {
                    return PartialView("_ItemUnitDetail", new List<VendorItemDetailListViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"General - GetVendorUnitList  {ex.Message}");
                return PartialView("_ItemUnitDetail", new List<VendorItemDetailListViewModel>());
            }

        }

        public async Task<IActionResult> GetVendorItemTaxesList(long vendorId, Guid itemCodeId, string itemName)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetVendorItemTaxesList?vendorId=" + vendorId + "&itemCodeId=" + itemCodeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<VendorItemTaxDetailListViewModel> vendorItemDetailListViewModels = JsonConvert.DeserializeObject<List<VendorItemTaxDetailListViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.ItemName = itemName;
                    return PartialView("_ItemTaxDetail", vendorItemDetailListViewModels);
                }
                else
                {
                    return PartialView("_ItemTaxDetail", new List<VendorItemTaxDetailListViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"General - GetVendorItemTaxesList  {ex.Message}");
                return PartialView("_ItemTaxDetail", new List<VendorItemTaxDetailListViewModel>());
            }

        }

        private byte[] GetFileBytes(IFormFile file)
        {
            Stream sr = file.OpenReadStream();
            BinaryReader br = new BinaryReader(sr);
            return br.ReadBytes((Int32)sr.Length);
        }

        public async Task<IActionResult> ExportVendorContacts(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/ExportVendorContacts?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<VendorContactsExportViewModel> vendorMasterViewModel = JsonConvert.DeserializeObject<List<VendorContactsExportViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    byte[] filebytes = ExportCsvHelper.ConvertToCSV<VendorContactsExportViewModel>(vendorMasterViewModel);
                    return File(filebytes, "text/csv", "VendorContacts.csv");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageVender - Edit  {ex.Message}");
                return Json(response);
            }

        }
    }
}
