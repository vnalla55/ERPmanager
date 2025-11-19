using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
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
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ManageVendorController : Controller
    {
        private readonly ILogger<ManageVendorController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ManageVendorController(ILogger<ManageVendorController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the main view for managing vendors, including grid columns and vendor types.
        /// </summary>
        /// <param name="isListlocation">A string parameter indicating whether to display a list location view.</param>
        /// <returns>
        /// The main view for managing vendors, with populated view bags for grid columns and vendor types.
        /// If an exception occurs, it rethrows the exception for handling by a global error handler.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// 1. Stores the `isListlocation` parameter in `TempData` to be used in the view.
        /// 2. Retrieves dynamic grid column settings for multiple grids and sets them in `ViewBag` properties.
        /// 3. Retrieves a list of vendor types and sets them in `ViewBag`.
        /// 4. Returns the `Index` view with the populated `VendorListViewModel`.
        /// In case of an exception, the method rethrows the exception for handling by a global error handler.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ApiResponseModel response = new ApiResponseModel();
                VendorListViewModel vendorListViewModel = new VendorListViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                //var colresponse = _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ManageVender", tokenValue);
                var colresponse = await _apiHelper.GetAsync("Common/GetMultiGridViewColumnDynamic?gridNames=ManageVender,VendorRatesGrid,VendorBillsGrid", tokenValue);
                if (colresponse.Code == (int)HttpStatusCode.OK && colresponse.Data != null)
                {
                    List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(colresponse.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //ViewBag.CloumnList = gcdv;
                    var manageVendorGrid = gcdv.Where(p => p.GridName == "ManageVender").ToList();
                    var vendorRatesGrid = gcdv.Where(p => p.GridName == "VendorRatesGrid").ToList();
                    var vendorBillsGrid = gcdv.Where(p => p.GridName == "VendorBillsGrid").ToList();
                    ViewBag.CloumnList = manageVendorGrid;
                    ViewBag.ColumVendorRatesGrid = vendorRatesGrid;
                    ViewBag.VendorBillsGrid = vendorBillsGrid;
                }
                else
                {
                    ViewBag.CloumnList = null;
                    ViewBag.ColumVendorRatesGrid = null;
                    ViewBag.VendorBillsGrid = null;
                }

                response = await _apiHelper.GetAsync("Vendor/FillVendorTypes", tokenValue);
                var listOfVendor = new List<SelectListItem>();
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    listOfVendor = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString());
                    ViewBag.listOfVendor = listOfVendor;
                    return View("Index", vendorListViewModel);
                }
                else
                {
                    ViewBag.listOfVendor = listOfVendor;
                    return View("Index", vendorListViewModel);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Retrieves a list of vendors based on the provided search text and item class ID, and returns it in a data source format.
        /// </summary>
        /// <param name="request">The data source request model containing paging and sorting information.</param>
        /// <param name="SearchText">The search text used to filter the vendors.</param>
        /// <param name="itemClassId">The item class ID used to filter vendors by item class.</param>
        /// <returns>
        /// A JSON result containing a `DataSourceResult` with the filtered list of vendors and the total count.
        /// If the operation fails or an exception occurs, a JSON response indicating the failure is returned.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the trimmed search text, item class ID, and data source request details.
        /// It sends the request to the API to retrieve vendors and returns the results in a `DataSourceResult` format.
        /// If the retrieval fails or an exception occurs, it logs the error and returns a JSON response indicating an internal server error.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetVendors([DataSourceRequest] DataSourceRequest request, string SearchText, long itemClassId = 0)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    ItemClassId = itemClassId
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("Vendor/GetVendors", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorListViewModelData vendorSearchViewModel = JsonConvert.DeserializeObject<VendorListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //VendorSearchViewModel vendorSearchViewModel = JsonConvert.DeserializeObject<VendorSearchViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //List<VendorListViewModel> objDataResponse = vendorSearchViewModel.VendorListViewModels;
                    //var result = new DataSourceResult() { Data = objDataResponse, Total = objDataResponse.Count };
                    var result = new DataSourceResult() { Data = vendorSearchViewModel.Data, Total = vendorSearchViewModel.Total };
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

                _logger.LogError($"Vendor - GetVendors  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a vendor tax rate based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the vendor tax rate to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the delete operation.
        /// If the operation fails or an exception occurs, a JSON response with the error details is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to delete the vendor tax rate with the specified ID.
        /// It returns the response from the API as a JSON result. If the deletion fails or an exception occurs,
        /// it logs the error and returns a JSON response indicating an internal server error.
        /// </remarks>
        public async Task<IActionResult> DeleteVendorTaxRate(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("Vendor/DeleteVendorTaxRate?Id=" + Id, tokenValue);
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

                _logger.LogError($"ManageVender - DeleteVendorTaxRate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new vendor, including necessary grid column data and vendor details.
        /// </summary>
        /// <param name="isListlocation">A flag indicating whether to display a list location. This is used to pass additional view logic.</param>
        /// <returns>
        /// A view for adding a new vendor. It includes data for grid columns and vendor details.
        /// If an error occurs, a new empty <see cref="VendorMasterViewModel"/> is returned.
        /// </returns>
        /// <remarks>
        /// This method retrieves grid column configuration for Vendor Rates and Vendor Bills grids and vendor details 
        /// from the API to populate the view for adding a new vendor. If any errors occur during the API calls or 
        /// processing, an error is logged and an empty vendor view model is returned to the view.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddVendor(string isListlocation)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                var colresponse = await _apiHelper.GetAsync("Common/GetMultiGridViewColumnDynamic?gridNames=VendorRatesGrid,VendorBillsGrid", tokenValue);
                if (colresponse.Code == (int)HttpStatusCode.OK && colresponse.Data != null)
                {
                    List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(colresponse.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var vendorRatesGrid = gcdv.Where(p => p.GridName == "VendorRatesGrid").ToList();
                    var vendorBillsGrid = gcdv.Where(p => p.GridName == "VendorBillsGrid").ToList();
                    ViewBag.ColumVendorRatesGrid = vendorRatesGrid;
                    ViewBag.VendorBillsGrid = vendorBillsGrid;
                }
                else
                {
                    ViewBag.ColumVendorRatesGrid = null;
                    ViewBag.VendorBillsGrid = null;
                }

                response = await _apiHelper.GetAsync("Vendor/AddVendor", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorMasterViewModel vendorMasterViewModel = JsonConvert.DeserializeObject<VendorMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Add";

                    return View(vendorMasterViewModel);
                }
                else
                {
                    ViewBag.IsAddUpdateText = "Add";
                    return View(new VendorMasterViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageVendor - AddVender {ex}");
                ViewBag.IsAddUpdateText = "Add";
                return View(new VendorMasterViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a vendor based on the provided <see cref="VendorMasterViewModel"/> request.
        /// </summary>
        /// <param name="request">The vendor information to be saved or updated. This includes details such as ID, vendor name, contact information, address, financial settings, and associated documents.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. If successful, it returns the <see cref="ApiResponseModel"/> with the result. 
        /// If there is an error, it returns a JSON representation of the <see cref="ApiResponseModel"/> indicating the failure.
        /// </returns>
        /// <remarks>
        /// This method constructs a multipart form data content object to handle file uploads and other data. It sends this data to the API endpoint for saving or updating a vendor.
        /// If an error occurs during processing, it logs the error and returns an internal server error response.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SaveOrUpdate(VendorMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {
                    { new StringContent(request.Id.ToString()), "Id" },
                    { new StringContent(request.VendorID), "VendorID" }
                };
                if (request.VendorName != null)
                    multiContent.Add(new StringContent(request.VendorName.ToString()), "VendorName");
                if (request.VendorEmail != null)
                    multiContent.Add(new StringContent(request.VendorEmail.ToString()), "VendorEmail");
                if (request.IsAddToHauler != null)
                    multiContent.Add(new StringContent(request.IsAddToHauler.ToString()), "IsAddToHauler");
                if (request.IsAccessVendorPannel != null)
                    multiContent.Add(new StringContent(request.IsAccessVendorPannel.ToString()), "IsAccessVendorPannel");
                if (request.IsShowVendorPortal != null)
                    multiContent.Add(new StringContent(request.IsShowVendorPortal.ToString()), "IsShowVendorPortal");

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
                if (request.Password != null)
                    multiContent.Add(new StringContent(request.Password.ToString()), "Password");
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
                //if (request.BillingAddressCity != null)
                //    multiContent.Add(new StringContent(request.BillingAddressCity.ToString()), "BillingAddressCity");

                if (request.BillingAddressStateId != null)
                    multiContent.Add(new StringContent(request.BillingAddressStateId.ToString()), "BillingAddressStateId");
                if (request.BillingAddressCountyId != null)
                    multiContent.Add(new StringContent(request.BillingAddressCountyId.ToString()), "BillingAddressCountyId");
                if (request.BillingAddressCityId != null)
                    multiContent.Add(new StringContent(request.BillingAddressCityId.ToString()), "BillingAddressCityId");
                if (request.PhysicalAddressStateId != null)
                    multiContent.Add(new StringContent(request.PhysicalAddressStateId.ToString()), "PhysicalAddressStateId");
                if (request.PhysicalAddressCountyId != null)
                    multiContent.Add(new StringContent(request.PhysicalAddressCountyId.ToString()), "PhysicalAddressCountyId");
                if (request.PhysicalAddressCityId != null)
                    multiContent.Add(new StringContent(request.PhysicalAddressCityId.ToString()), "PhysicalAddressCityId");

                //if (request.BillingAddressCountry != null)
                //    multiContent.Add(new StringContent(request.BillingAddressCountry.ToString()), "BillingAddressCountry");
                if (request.BillingAddressZipCode != null)
                    multiContent.Add(new StringContent(request.BillingAddressZipCode.ToString()), "BillingAddressZipCode");
                if (request.PhysicalAddress != null)
                    multiContent.Add(new StringContent(request.PhysicalAddress.ToString()), "PhysicalAddress");
                //if (request.PhysicalAddressCity != null)
                //    multiContent.Add(new StringContent(request.PhysicalAddressCity.ToString()), "PhysicalAddressCity");
                //if (request.PhysicalAddressState != null)
                //    multiContent.Add(new StringContent(request.PhysicalAddressState.ToString()), "PhysicalAddressState");
                //if (request.PhysicalAddressCountry != null)
                //    multiContent.Add(new StringContent(request.PhysicalAddressCountry.ToString()), "PhysicalAddressCountry");
                if (request.PhysicalAddressZipCode != null)
                    multiContent.Add(new StringContent(request.PhysicalAddressZipCode.ToString()), "PhysicalAddressZipCode");
                if (request.PaymentCycleId != null)
                    multiContent.Add(new StringContent(request.PaymentCycleId.ToString()), "PaymentCycleId");
                if (request.PaymentTermNote != null)
                    multiContent.Add(new StringContent(request.PaymentTermNote.ToString()), "PaymentTermNote");
                if (request.PaymentById != null)
                    multiContent.Add(new StringContent(request.PaymentById.ToString()), "PaymentById");
                if (request.PaymentTypeId != null)
                    multiContent.Add(new StringContent(request.PaymentTypeId.ToString()), "PaymentTypeId");
                if (request.PaymentMethodId != null)
                    multiContent.Add(new StringContent(request.PaymentMethodId.ToString()), "PaymentMethodId");
                if (request.NewPaymentTerms != null)
                    multiContent.Add(new StringContent(request.NewPaymentTerms.ToString()), "NewPaymentTerms");
                if (request.PaymentTermSelectedOption != null)
                    multiContent.Add(new StringContent(request.PaymentTermSelectedOption.ToString()), "PaymentTermSelectedOption");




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

                        multiContent.Add(new StringContent(request.VendorContactsViewModels[i].VendorContactId.ToString()), "VendorContactsViewModels[" + i + "].VendorContactId");
                        multiContent.Add(new StringContent(request.VendorContactsViewModels[i].VendorId.ToString()), "VendorContactsViewModels[" + i + "].VendorId");
                        if (request.VendorContactsViewModels[i].CompanyName != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].CompanyName.ToString()), "VendorContactsViewModels[" + i + "].CompanyName");
                        if (request.VendorContactsViewModels[i].Name != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].Name.ToString()), "VendorContactsViewModels[" + i + "].Name");
                        if (request.VendorContactsViewModels[i].JobTitle != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].JobTitle.ToString()), "VendorContactsViewModels[" + i + "].JobTitle");
                        //multiContent.Add(new StringContent(request.VendorContactsViewModels[i].City.ToString()), "VendorContactsViewModels[" + i + "].City");
                        //multiContent.Add(new StringContent(request.VendorContactsViewModels[i].State.ToString()), "VendorContactsViewModels[" + i + "].State");
                        if (request.VendorContactsViewModels[i].StateId != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].StateId.ToString()), "VendorContactsViewModels[" + i + "].StateId");
                        if (request.VendorContactsViewModels[i].CountyId != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].CountyId.ToString()), "VendorContactsViewModels[" + i + "].CountyId");
                        if (request.VendorContactsViewModels[i].CityId != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].CityId.ToString()), "VendorContactsViewModels[" + i + "].CityId");
                        if (request.VendorContactsViewModels[i].Email != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].Email.ToString()), "VendorContactsViewModels[" + i + "].Email");
                        if (request.VendorContactsViewModels[i].Phone != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].Phone.ToString()), "VendorContactsViewModels[" + i + "].Phone");
                        if (request.VendorContactsViewModels[i].IsContactPersonNotification != null)
                            multiContent.Add(new StringContent(request.VendorContactsViewModels[i].IsContactPersonNotification.ToString()), "VendorContactsViewModels[" + i + "].IsContactPersonNotification");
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
                        else
                        {
                            multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].DocumentMappingId.ToString()), "VendorDocumentsMappingViewModels[" + m + "].DocumentMappingId");
                            multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].VendorId.ToString()), "VendorDocumentsMappingViewModels[" + m + "].VendorId");
                            multiContent.Add(new StringContent(Convert.ToString(request.VendorDocumentsMappingViewModels[m].DateAdded)), "VendorDocumentsMappingViewModels[" + m + "].DateAdded");
                            multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].DateEdited.ToString()), "VendorDocumentsMappingViewModels[" + m + "].DateEdited");
                            if (request.VendorDocumentsMappingViewModels[m].DisplayName != null)
                                multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].DisplayName.ToString()), "VendorDocumentsMappingViewModels[" + m + "].DisplayName");
                            multiContent.Add(new StringContent(request.VendorDocumentsMappingViewModels[m].DocumentId.ToString()), "VendorDocumentsMappingViewModels[" + m + "].DocumentId");
                        }
                    }
                }

                if (request.Id == 0)
                {
                    //if (request.NewVendorItemDetailsViewModels != null && request.NewVendorItemDetailsViewModels.Count > 0)
                    //{
                    //    for (int i = 0; i < request.NewVendorItemDetailsViewModels.Count; i++)
                    //    {
                    //        multiContent.Add(new StringContent(request.NewVendorItemDetailsViewModels[i].VendorId.ToString()), "NewVendorItemDetailsViewModels[" + i + "].VendorId");
                    //        if (request.NewVendorItemDetailsViewModels[i].ItemCodeId != null)
                    //            multiContent.Add(new StringContent(request.NewVendorItemDetailsViewModels[i].ItemCodeId.ToString()), "NewVendorItemDetailsViewModels[" + i + "].ItemCodeId");
                    //        if (request.NewVendorItemDetailsViewModels[i].UOMId != null)
                    //            multiContent.Add(new StringContent(request.NewVendorItemDetailsViewModels[i].UOMId.ToString()), "NewVendorItemDetailsViewModels[" + i + "].UOMId");
                    //            multiContent.Add(new StringContent(request.NewVendorItemDetailsViewModels[i].Price.ToString()), "NewVendorItemDetailsViewModels[" + i + "].Price");
                    //    }
                    //}

                    if (request.VendorItemTaxDetailsViewModels != null && request.VendorItemTaxDetailsViewModels.Count > 0)
                    {
                        for (int i = 0; i < request.VendorItemTaxDetailsViewModels.Count; i++)
                        {
                            multiContent.Add(new StringContent(request.VendorItemTaxDetailsViewModels[i].VendorId.ToString()), "VendorItemTaxDetailsViewModels[" + i + "].VendorId");
                            if (request.VendorItemTaxDetailsViewModels[i].ItemCodeId != null)
                                multiContent.Add(new StringContent(request.VendorItemTaxDetailsViewModels[i].ItemCodeId.ToString()), "VendorItemTaxDetailsViewModels[" + i + "].ItemCodeId");
                            if (request.VendorItemTaxDetailsViewModels[i].TaxId != null)
                                multiContent.Add(new StringContent(request.VendorItemTaxDetailsViewModels[i].TaxId.ToString()), "VendorItemTaxDetailsViewModels[" + i + "].TaxId");
                            multiContent.Add(new StringContent(request.VendorItemTaxDetailsViewModels[i].TaxPercentage.ToString()), "VendorItemTaxDetailsViewModels[" + i + "].TaxPercentage");
                        }
                    }

                }
                if (request.VendorFinancialSettingViewModel != null && request.VendorFinancialSettingViewModel.Count > 0)
                {
                    for (int i = 0; i < request.VendorFinancialSettingViewModel.Count; i++)
                    {
                        if (request.VendorFinancialSettingViewModel[i].Id != null)
                            multiContent.Add(new StringContent(request.VendorFinancialSettingViewModel[i].Id.ToString()), "VendorFinancialSettingViewModel[" + i + "].Id");
                        if (request.VendorFinancialSettingViewModel[i].PaymentCycleId != null)
                            multiContent.Add(new StringContent(request.VendorFinancialSettingViewModel[i].PaymentCycleId.ToString()), "VendorFinancialSettingViewModel[" + i + "].PaymentCycleId");
                        //multiContent.Add(new StringContent(request.VendorFinancialSettingViewModel[i].UOMType.ToString()), "VendorFinancialSettingViewModel[" + i + "].UOMType");
                        multiContent.Add(new StringContent(request.VendorFinancialSettingViewModel[i].NoOfUOM.ToString()), "VendorFinancialSettingViewModel[" + i + "].NoOfUOM");
                        if (request.VendorFinancialSettingViewModel[i].UnitOfMeasureId != null)
                            multiContent.Add(new StringContent(request.VendorFinancialSettingViewModel[i].UnitOfMeasureId.ToString()), "VendorFinancialSettingViewModel[" + i + "].UnitOfMeasureId");
                    }
                }

                if (request.Id > 0 && request.DeletedVendorFinancialSettings != null && request.DeletedVendorFinancialSettings.Count > 0)
                {
                    for (int i = 0; i < request.DeletedVendorFinancialSettings.Count; i++)
                    {
                        if (request.DeletedVendorFinancialSettings[i].Id != null)
                            multiContent.Add(new StringContent(request.DeletedVendorFinancialSettings[i].Id.ToString()), "DeletedVendorFinancialSettings[" + i + "].Id");
                        if (request.DeletedVendorFinancialSettings[i].PaymentCycleId != null)
                            multiContent.Add(new StringContent(request.DeletedVendorFinancialSettings[i].PaymentCycleId.ToString()), "DeletedVendorFinancialSettings[" + i + "].PaymentCycleId");
                        multiContent.Add(new StringContent(request.DeletedVendorFinancialSettings[i].NoOfUOM.ToString()), "DeletedVendorFinancialSettings[" + i + "].NoOfUOM");
                        if (request.DeletedVendorFinancialSettings[i].UnitOfMeasureId != null)
                            multiContent.Add(new StringContent(request.DeletedVendorFinancialSettings[i].UnitOfMeasureId.ToString()), "DeletedVendorFinancialSettings[" + i + "].UnitOfMeasureId");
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

                _logger.LogError($"ManageVender - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
            //try
            //{
            //    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            //    string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
            //    response = await _apiHelper.PostAsync("Vendor/Save", requestBody, tokenValue);
            //    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            //    {
            //        return Json(response);
            //    }
            //    else 
            //    {
            //        return Json(response);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    response.Code = (int)HttpStatusCode.InternalServerError;
            //    response.Message = ex.Message;

            //    _logger.LogError($"ManageVendor - SaveOrUpdate  {ex.Message}");
            //    return Json(response);
            //}
        }

        /// <summary>
        /// Converts an <see cref="IFormFile"/> to a byte array.
        /// </summary>
        /// <param name="file">The file to be converted to a byte array.</param>
        /// <returns>A byte array containing the contents of the file.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="file"/> is null.</exception>
        /// <exception cref="IOException">Thrown if there is an error reading the file stream.</exception>
        private byte[] GetFileBytes(IFormFile file)
        {
            //using var stream = file.OpenReadStream();
            //var reader = new System.IO.BinaryReader(stream);
            //var aa = reader.ReadBytes((int)stream.Length);
            //return reader.ReadBytes((int)stream.Length);
            Stream sr = file.OpenReadStream();
            BinaryReader br = new BinaryReader(sr);
            return br.ReadBytes((Int32)sr.Length);
        }

        /// <summary>
        /// Displays the view for editing an existing vendor, including necessary grid column data and vendor details.
        /// </summary>
        /// <param name="Id">The ID of the vendor to be edited.</param>
        /// <param name="isListlocation">A flag indicating whether to display a list location. This is used to pass additional view logic.</param>
        /// <returns>
        /// A view for editing a vendor. It includes data for grid columns and vendor details.
        /// If the vendor is found, the method returns the view with the vendor details. If not found, it returns null.
        /// In case of an error, it returns a JSON response indicating the error.
        /// </returns>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(long Id, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var colresponse = await _apiHelper.GetAsync("Common/GetMultiGridViewColumnDynamic?gridNames=VendorRatesGrid,VendorBillsGrid", tokenValue);
                if (colresponse.Code == (int)HttpStatusCode.OK && colresponse.Data != null)
                {
                    List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(colresponse.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var vendorRatesGrid = gcdv.Where(p => p.GridName == "VendorRatesGrid").ToList();
                    var vendorBillsGrid = gcdv.Where(p => p.GridName == "VendorBillsGrid").ToList();
                    ViewBag.ColumVendorRatesGrid = vendorRatesGrid;
                    ViewBag.VendorBillsGrid = vendorBillsGrid;
                }
                else
                {
                    ViewBag.ColumVendorRatesGrid = null;
                    ViewBag.VendorBillsGrid = null;
                }

                response = await _apiHelper.GetAsync("Vendor/Edit?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorMasterViewModel vendorMasterViewModel = JsonConvert.DeserializeObject<VendorMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //if (IsViewOnly)
                    //    ViewBag.IsViewOnly = true;
                    //else
                    //    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddVendor", vendorMasterViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageVender - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of status options for filtering, excluding the "Draft" status.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of status options. Each option is represented by an <see cref="EnumModel"/> object,
        /// which includes an integer value and the name of the status. The "Draft" status is excluded from the list.
        /// </returns>
        /// <remarks>
        /// This method constructs a list of `EnumModel` objects from the `ApprovedStatusEnum` enumeration, excluding the "Draft" status.
        /// The list is then returned as a JSON response, which can be used for populating filter options in the UI.
        /// </remarks>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves the details for adding a new vendor contact and returns a partial view with the data.
        /// </summary>
        /// <returns>
        /// A partial view named "_VendorContact" populated with a <see cref="VendorContactsViewModel"/> object.
        /// If an error occurs during data retrieval, an exception is thrown and logged.
        /// </returns>
        /// <remarks>
        /// This method makes an asynchronous API call to retrieve the initial data required for adding a vendor contact. 
        /// It expects a successful response with data to populate a <see cref="VendorContactsViewModel"/> object, which is then 
        /// passed to a partial view for rendering. If an error occurs during the process, it logs the error and rethrows the exception.
        /// </remarks>
        public async Task<IActionResult> AddVendorContact()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                VendorContactsViewModel model = new VendorContactsViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/AddVendorContact", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    model = JsonConvert.DeserializeObject<VendorContactsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                }
                return PartialView("_VendorContact", model);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"ManageVender - AddVendorContact  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Changes the approval status of a vendor and optionally provides a rejection reason.
        /// </summary>
        /// <param name="id">The ID of the vendor whose status is being changed.</param>
        /// <param name="status">The new approval status for the vendor. This typically represents approval or rejection status.</param>
        /// <param name="reason">An optional reason for rejection, used only if the status indicates rejection.</param>
        /// <returns>
        /// A JSON result containing the response from the API indicating the success or failure of the operation.
        /// If an error occurs during the process, it logs the error and returns the response with the error information.
        /// </returns>
        /// <remarks>
        /// This method constructs a request body with the vendor's ID, the new approval status, and an optional rejection reason.
        /// It then sends this data to the API endpoint "Vendor/ChangeApprovedStatus" to update the vendor's approval status.
        /// The method expects a successful response from the API and returns the result in JSON format. In case of an error,
        /// the error is logged and the method returns the response indicating the failure.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> VendorApproveReject(List<long> vidS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                VendorApproveRejectViewModel approveRejectViewModel = new VendorApproveRejectViewModel
                {
                    IdsLst = vidS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Vendor/ChangeApprovedStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        response.Message = $"Vendor(s): {ApprovedName} status changed to {statusText} successfully.";
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Vendor(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Vendor(s): {ApprovedName} status changed to {statusText} successfully. " +
                                               $"Vendor(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Vendor(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Vendor(s): {ApprovedName} status changed to {statusText} successfully.";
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
                _logger.LogError($"ManageVendor - VendorApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a vendor based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the vendor to be deleted.</param>
        /// <returns>
        /// A JSON result containing the response from the API indicating the success or failure of the delete operation.
        /// If an error occurs during the process, it logs the error and returns a response with the error information.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API endpoint "Vendor/Delete" with the vendor's ID.
        /// It expects a successful response from the API and returns the result in JSON format. In case of an error,
        /// the error is logged, and the method returns the response indicating the failure.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("Vendor/Delete?Id=" + Id, tokenValue);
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

                _logger.LogError($"ManageVendor - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Downloads a document associated with a vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which the document is associated.</param>
        /// <param name="documentMappingId">The unique identifier of the document mapping.</param>
        /// <returns>
        /// A file result containing the requested document if the download is successful.
        /// In case of failure or error, it returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Vendor/DownloadDocument" with the provided vendor ID and document mapping ID.
        /// It expects a successful response with the file path or URL and uses it to read the document's bytes and return it as a file result.
        /// If the document cannot be retrieved or an error occurs, it logs the error and returns a JSON response with the error information.
        /// </remarks>
        public async Task<IActionResult> DownloadDocument(long vendorId, Guid documentMappinigId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/DownloadDocument?vendorId=" + vendorId + "&documentMappingId=" + documentMappinigId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(response.Data);
                    return File(bytes, GetContentType(response.Data), Path.GetFileName(response.Data));
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"EmployeeCertificate - DownloadDocument  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Determines the content type (MIME type) of a file based on its extension.
        /// </summary>
        /// <param name="path">The path or file name for which the content type needs to be determined.</param>
        /// <returns>
        /// The content type (MIME type) of the file. If the content type cannot be determined, it returns "application/octet-stream".
        /// </returns>
        /// <remarks>
        /// This method uses the <see cref="FileExtensionContentTypeProvider"/> class to map file extensions to their corresponding content types.
        /// If the file extension is not recognized, it defaults to "application/octet-stream", which is a generic binary content type.
        /// </remarks>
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
        /// Retrieves a list of vendor units for a specific item code and vendor, and returns a partial view with the details.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which the unit list is to be retrieved.</param>
        /// <param name="itemCodeId">The ID of the item code for which the unit list is to be retrieved.</param>
        /// <param name="itemName">The name of the item to be displayed in the view.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> that contains a partial view with the list of vendor item details. 
        /// If the request fails or no data is returned, an empty list is passed to the partial view.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "ItemCode/GetVendorUnitList" API endpoint with the vendor ID and item code ID as query parameters.
        /// If the response is successful and contains data, it deserializes the data into a list of <see cref="VendorItemDetailListViewModel"/> objects.
        /// The method sets the <see cref="ViewBag.ItemName"/> to the provided item name and returns the "_ItemUnitDetail" partial view with the item details.
        /// In case of an error or if no data is returned, it logs the error and returns the partial view with an empty list.
        /// </remarks>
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
                _logger.LogError($"ManageVendor - GetVendorUnitList  {ex.Message}");
                return PartialView("_ItemUnitDetail", new List<VendorItemDetailListViewModel>());
            }

        }

        /// <summary>
        /// Retrieves a list of vendor item taxes for a specific item code and vendor, and returns a partial view with the tax details.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which the item taxes list is to be retrieved.</param>
        /// <param name="itemCodeId">The ID of the item code for which the item taxes list is to be retrieved.</param>
        /// <param name="itemName">The name of the item to be displayed in the view.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> that contains a partial view with the list of vendor item tax details. 
        /// If the request fails or no data is returned, an empty list is passed to the partial view.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "ItemCode/GetVendorItemTaxesList" API endpoint with the vendor ID and item code ID as query parameters.
        /// If the response is successful and contains data, it deserializes the data into a list of <see cref="VendorItemTaxDetailListViewModel"/> objects.
        /// The method sets the <see cref="ViewBag.ItemName"/> to the provided item name and returns the "_ItemTaxDetail" partial view with the item tax details.
        /// In case of an error or if no data is returned, it logs the error and returns the partial view with an empty list.
        /// </remarks>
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
                _logger.LogError($"ManageVendor - GetVendorItemTaxesList  {ex.Message}");
                return PartialView("_ItemTaxDetail", new List<VendorItemTaxDetailListViewModel>());
            }

        }

        /// <summary>
        /// Exports a list of vendor contacts to a CSV file and returns it as a downloadable file.
        /// </summary>
        /// <param name="Id">The ID of the vendor for which the contacts are to be exported.</param>
        /// <returns>
        /// A <see cref="FileResult"/> containing the CSV file with vendor contact details if the export is successful; otherwise, a <see cref="NoContentResult"/>.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "Vendor/ExportVendorContacts" API endpoint with the vendor ID as a query parameter.
        /// If the response is successful and contains data, it deserializes the data into a list of <see cref="VendorContactsExportViewModel"/> objects.
        /// The method then converts the list to a CSV file using the <see cref="ExportCsvHelper.ConvertToCSV"/> method and returns it as a downloadable file with the MIME type "text/csv" and filename "VendorContacts.csv".
        /// If the request fails or no data is returned, the method returns a <see cref="NoContentResult"/>.
        /// In case of an error, it logs the error and returns a JSON response with the error details.
        /// </remarks>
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

                _logger.LogError($"ManageVender - Edit  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays a partial view for adding a new payment term for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which the payment term is to be added.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> that renders the "_AddPaymentTerm" partial view with the <see cref="PaymentTermViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method creates a new instance of <see cref="PaymentTermViewModel"/> with the provided vendor ID and returns it to the "_AddPaymentTerm" partial view.
        /// If an exception occurs during the execution, it logs the error and still returns the partial view with the provided vendor ID.
        /// This ensures that the view is always returned, even in case of an error, allowing the user to see the form for adding a payment term.
        /// </remarks>
        public IActionResult AddPaymentTerm(long vendorId)
        {
            try
            {
                PaymentTermViewModel paymentTermViewModel = new PaymentTermViewModel
                {
                    VendorId = vendorId
                };
                return PartialView("_AddPaymentTerm", paymentTermViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageVender - AddPaymentTerm  {ex}");
                PaymentTermViewModel paymentTermViewModel = new PaymentTermViewModel
                {
                    VendorId = vendorId
                };
                return PartialView("_AddPaymentTerm", paymentTermViewModel);
            }
        }

        /// <summary>
        /// Saves the payment terms for a vendor.
        /// </summary>
        /// <param name="request">The <see cref="PaymentTermViewModel"/> containing the details of the payment term to be saved.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the status of the save operation. 
        /// Returns a JSON object with the status code and message.
        /// </returns>
        /// <remarks>
        /// This method checks if the <see cref="PaymentTermViewModel"/> has a valid vendor ID. If the vendor ID is 0, it sets a message indicating a save operation message and returns a JSON response with the status code and message.
        /// If the vendor ID is valid, it serializes the request object to JSON and sends a POST request to save the payment term. It returns the JSON response from the API.
        /// In case of an error, it logs the error and returns a JSON response with an internal server error message.
        /// </remarks>
        public async Task<IActionResult> SavePaymentTerms(PaymentTermViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request.VendorId == 0)
                {
                    response.Message = $"Payment Term {CommonString.SaveMsg}";
                    response.Data = 0;
                    return Json(response);
                }
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PaymentTerm/Save", requestBody, tokenValue);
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
                _logger.LogError($"ManageVender - SavePaymentTerms  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the price cost information for a vendor, or initializes a new view model if no data is found.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor. If null, a new instance of <see cref="ItemPriceCostInfoViewModel"/> is initialized.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> rendering the "_AddPriceCost" partial view with the <see cref="ItemUOMFromVendorViewModel"/> or a new instance of <see cref="ItemPriceCostInfoViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method fetches item unit of measure (UOM) information for the specified vendor by sending a GET request to the API.
        /// If the API response is successful and contains data, it deserializes the data into an <see cref="ItemUOMFromVendorViewModel"/> instance, sets the `ApprovedStatus` to `Approved`, and generates a new `UniqueId` for the view model.
        /// If the API response is unsuccessful or does not contain data, it initializes and returns a new instance of <see cref="ItemPriceCostInfoViewModel"/>.
        /// In case of an exception, it logs the error and returns a new instance of <see cref="ItemPriceCostInfoViewModel"/>.
        /// </remarks>
        public async Task<IActionResult> AddPriceCost(long? vendorId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/AddItemUOM?vendorId=" + vendorId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemUOMFromVendorViewModel itemPriceCostInfoViewModel = JsonConvert.DeserializeObject<ItemUOMFromVendorViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemPriceCostInfoViewModel.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                    itemPriceCostInfoViewModel.UniqueId = Guid.NewGuid();
                    return PartialView("_AddPriceCost", itemPriceCostInfoViewModel);
                }
                else
                {
                    return PartialView("_AddPriceCost", new ItemPriceCostInfoViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageVender - AddPriceCost  {ex}");
                return PartialView("_AddPriceCost", new ItemPriceCostInfoViewModel());
            }
        }

        /// <summary>
        /// Saves or updates the price cost information for a vendor based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing the price cost information to be saved or updated.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> indicating the success or failure of the operation.
        /// The response includes a <see cref="NewVendorItemDetailsViewModel"/> if the operation is successful, or an error message if it fails.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API to save or update item unit of measure (UOM) information for the vendor.
        /// If the API response indicates success (HTTP 200 OK) and contains data, it deserializes the data into a <see cref="NewVendorItemDetailsViewModel"/> instance and returns it in the response.
        /// If the API response indicates forbidden access (HTTP 403 Forbidden), it returns the response as-is.
        /// If the API response indicates an error or contains no data, it sets the response code to HTTP 500 Internal Server Error and includes a generic error message.
        /// In case of an exception, it logs the error and returns a response with HTTP 500 Internal Server Error and the exception message.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdatePriceCost(ItemUOMFromVendorViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Vendor/SaveItemUOM", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    NewVendorItemDetailsViewModel newVendorItemDetailsViewModel = JsonConvert.DeserializeObject<NewVendorItemDetailsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //newVendorItemDetailsViewModel.UniqueId = Guid.NewGuid();
                    response.Data = newVendorItemDetailsViewModel;
                    return Json(response);
                }
                else if (response.Code == (int)HttpStatusCode.Forbidden)
                {
                    return Json(response);
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageVender - SaveOrUpdatePriceCost  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the item tax details for a vendor and returns a partial view with the details.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which to retrieve item tax details. If null, default values are used.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> containing the item tax details view or an empty view model if the retrieval fails.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to fetch item tax details for the specified vendor.
        /// If the API response indicates success (HTTP 200 OK) and contains data, it deserializes the data into a <see cref="VendorItemTaxDetailsViewModel"/> instance,
        /// assigns a new unique identifier (GUID) to it, and returns a partial view with this model.
        /// If the API response indicates failure or contains no data, it returns a partial view with a new <see cref="ItemPriceCostInfoViewModel"/> instance.
        /// In case of an exception, it logs the error and returns a partial view with a new <see cref="ItemPriceCostInfoViewModel"/> instance.
        /// </remarks>
        public async Task<IActionResult> AddItemTax(long? vendorId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/AddItemTax?vendorId=" + vendorId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorItemTaxDetailsViewModel vendorItemTaxDetailsViewModel = JsonConvert.DeserializeObject<VendorItemTaxDetailsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    vendorItemTaxDetailsViewModel.UniqueId = Guid.NewGuid();
                    return PartialView("_AddItemTax", vendorItemTaxDetailsViewModel);
                }
                else
                {
                    return PartialView("_AddItemTax", new ItemPriceCostInfoViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageVender - AddItemTax  {ex}");
                return PartialView("_AddItemTax", new ItemPriceCostInfoViewModel());
            }
        }

        /// <summary>
        /// Saves the item tax details for a vendor and returns a JSON response with the result.
        /// </summary>
        /// <param name="request">The item tax details to be saved, encapsulated in a <see cref="VendorItemTaxDetailsViewModel"/> instance.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the result of the save operation. 
        /// If the operation is successful (HTTP 200 OK), the response data includes the saved item tax details with a new unique identifier (GUID). 
        /// If the operation is forbidden (HTTP 403 Forbidden), the response contains the appropriate status code. 
        /// For other errors, the response contains an internal server error (HTTP 500) message.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <see cref="VendorItemTaxDetailsViewModel"/> instance into a JSON string and sends it as a POST request to the API endpoint for saving item tax details.
        /// If the API response indicates success (HTTP 200 OK) and contains data, it deserializes the response data into a <see cref="VendorItemTaxDetailsViewModel"/> instance,
        /// assigns a new unique identifier (GUID) to it, and returns a JSON result with this updated model.
        /// If the API response indicates that the request is forbidden (HTTP 403 Forbidden), it returns a JSON result with the same status.
        /// For other types of errors or if an exception occurs, it logs the error and returns a JSON result with an internal server error message.
        /// </remarks>
        public async Task<IActionResult> SaveItemTax(VendorItemTaxDetailsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Vendor/SaveItemTax", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorItemTaxDetailsViewModel vendorItemTaxDetailsViewModel = JsonConvert.DeserializeObject<VendorItemTaxDetailsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    vendorItemTaxDetailsViewModel.UniqueId = Guid.NewGuid();
                    response.Data = vendorItemTaxDetailsViewModel;
                    return Json(response);
                }
                else if (response.Code == (int)HttpStatusCode.Forbidden)
                {
                    return Json(response);
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageVender - SaveItemTax  {ex}");
                return Json(response);
            }
        }

        //public IActionResult EditPriceCost(ItemUOMFromVendorViewModel model)
        //{
        //    try
        //    {
        //        ApiResponseModel response = new ApiResponseModel();
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        response = await _apiHelper.GetAsync("Vendor/AddItemUOM?vendorId=" + model.VendorId, tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            ItemUOMFromVendorViewModel itemPriceCostInfoViewModel = JsonConvert.DeserializeObject<ItemUOMFromVendorViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
        //            itemPriceCostInfoViewModel.VendorId = model.VendorId;
        //            itemPriceCostInfoViewModel.Price = model.Price;
        //            itemPriceCostInfoViewModel.PriceCostInfoId = model.PriceCostInfoId;
        //            itemPriceCostInfoViewModel.UOMforCustomerAndVendorId = model.UOMforCustomerAndVendorId;
        //            itemPriceCostInfoViewModel.ItemCodeId = model.ItemCodeId;
        //            itemPriceCostInfoViewModel.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
        //            itemPriceCostInfoViewModel.UniqueId = model.UniqueId;
        //            return PartialView("_AddPriceCost", itemPriceCostInfoViewModel);
        //        }
        //        else
        //        {
        //            return PartialView("_AddPriceCost", new ItemUOMFromVendorViewModel());
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"ManageVendor - AddPriceCost  {ex}");
        //        return PartialView("_AddPriceCost", new ItemUOMFromVendorViewModel());
        //    }
        //}
        /// <summary>
        /// Retrieves and displays the price cost information for a specific item from a vendor for editing purposes.
        /// </summary>
        /// <param name="priceCostInfoId">The unique identifier of the price cost information to be retrieved.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> rendering the "_AddPriceCost" view with the price cost information model. 
        /// If the retrieval is successful (HTTP 200 OK) and the data is not null, the view is populated with the item price cost information retrieved from the API.
        /// If the retrieval fails or no data is found, the view is populated with a new, empty <see cref="ItemUOMFromVendorViewModel"/> instance.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to retrieve the item price cost information based on the provided unique identifier (priceCostInfoId).
        /// If the API response indicates success (HTTP 200 OK) and contains data, it deserializes the response data into an <see cref="ItemUOMFromVendorViewModel"/> instance.
        /// This instance is then passed to the "_AddPriceCost" partial view for rendering.
        /// In case of an error or failure, the method logs the exception and returns the "_AddPriceCost" view with a new, empty <see cref="ItemUOMFromVendorViewModel"/> instance.
        /// </remarks>
        public async Task<IActionResult> EditPriceCost(long priceCostInfoId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorItemPriceCostInfo?priceCostInfoId=" + priceCostInfoId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemUOMFromVendorViewModel itemPriceCostInfoViewModel = JsonConvert.DeserializeObject<ItemUOMFromVendorViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddPriceCost", itemPriceCostInfoViewModel);
                }
                else
                {
                    return PartialView("_AddPriceCost", new ItemUOMFromVendorViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageVendor - AddPriceCost  {ex}");
                return PartialView("_AddPriceCost", new ItemUOMFromVendorViewModel());
            }
        }

        /// <summary>
        /// Retrieves and displays the tax rate details for editing purposes based on the provided model.
        /// </summary>
        /// <param name="model">The model containing tax rate details and identifiers for the item and vendor to be edited.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> rendering the "_AddItemTax" view with the tax rate details model. 
        /// If the retrieval is successful (HTTP 200 OK) and the data is not null, the view is populated with the item tax rate details retrieved from the API.
        /// If the retrieval fails or no data is found, the view is populated with a new, empty <see cref="VendorItemTaxDetailsViewModel"/> instance.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to retrieve the item tax details for editing. 
        /// It then updates the tax rate details in the view model with the data from the API response and the provided model.
        /// The method handles exceptions by logging the error and returning a new, empty <see cref="VendorItemTaxDetailsViewModel"/> instance in the partial view.
        /// </remarks>
        public async Task<IActionResult> EditVendorTaxRate(VendorItemTaxDetailsViewModel model)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/AddItemTax", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorItemTaxDetailsViewModel itemTaxRatesDetailViewModel = JsonConvert.DeserializeObject<VendorItemTaxDetailsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemTaxRatesDetailViewModel.VendorId = model.VendorId;
                    itemTaxRatesDetailViewModel.TaxId = model.TaxId;
                    itemTaxRatesDetailViewModel.TaxPercentage = model.TaxPercentage;
                    itemTaxRatesDetailViewModel.Id = model.Id;
                    itemTaxRatesDetailViewModel.ItemCodeId = model.ItemCodeId;
                    itemTaxRatesDetailViewModel.UniqueId = model.UniqueId;
                    return PartialView("_AddItemTax", itemTaxRatesDetailViewModel);
                }
                else
                {
                    return PartialView("_AddItemTax", new VendorItemTaxDetailsViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageVender - EditVendorTaxRate  {ex}");
                return PartialView("_AddItemTax", new VendorItemTaxDetailsViewModel());
            }
        }

        /// <summary>
        /// Retrieves and displays the basic vendor information based on the provided vendor ID.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose details are to be retrieved.</param>
        /// <returns>
        /// A <see cref="ViewResult"/> rendering the view with the basic vendor information.
        /// If the retrieval is successful (HTTP 200 OK) and the data is not null, the view is populated with the vendor details retrieved from the API.
        /// If the retrieval fails or no data is found, the view is populated with a new, empty <see cref="BasicVendorInfoViewModel"/> instance.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to retrieve the basic information for the specified vendor.
        /// It then updates the view model with the data from the API response. 
        /// The method handles exceptions by logging the error and returning a new, empty <see cref="BasicVendorInfoViewModel"/> instance in the view.
        /// </remarks>
        public async Task<IActionResult> VendorItemDetails(long vendorId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorBasicInfo?Id=" + vendorId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BasicVendorInfoViewModel basicVendorInfoViewModel = JsonConvert.DeserializeObject<BasicVendorInfoViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(basicVendorInfoViewModel);
                }
                else
                {
                    return View(new BasicVendorInfoViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageVender - VendorItemDetails  {ex}");
                return View(new BasicVendorInfoViewModel());
            }
        }

        /// <summary>
        /// Retrieves a list of vendor item Units of Measure (UOMs) based on the provided search text and vendor ID.
        /// </summary>
        /// <param name="request">The data source request parameters used for paging, sorting, and filtering the results.</param>
        /// <param name="SearchText">The text to search for within the vendor items. If null or whitespace, it defaults to an empty string.</param>
        /// <param name="vendorId">The ID of the vendor for which to retrieve item UOMs.</param>
        /// <returns>
        /// A JSON result containing a <see cref="DataSourceResult"/> with the vendor item UOMs data and total count.
        /// If the API request is successful (HTTP 200 OK) and data is retrieved, the result contains the data and total count from the response.
        /// If the API request fails or no data is found, the method returns `false` or an error response.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint to fetch the vendor item UOMs, including pagination, sorting, and filtering options.
        /// It handles exceptions by logging the error and returning an appropriate response.
        /// The search text is trimmed, and the request parameters are serialized into the request body.
        /// The response from the API is deserialized into a <see cref="NewVendorItemDetailsViewModelData"/> object, and the result is formatted as a <see cref="DataSourceResult"/>.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetVendorItemUOMs([DataSourceRequest] DataSourceRequest request, string SearchText, long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    VendorId = vendorId
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("Vendor/GetVendorItemUOMs", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    NewVendorItemDetailsViewModelData objDataResponse = JsonConvert.DeserializeObject<NewVendorItemDetailsViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"ManageVender - GetVendorItemUOMs  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects the item price cost information based on the provided ID and status.
        /// </summary>
        /// <param name="id">The ID of the item price cost information to approve or reject.</param>
        /// <param name="status">The approval status to set. Typically, this would be a status code indicating approval or rejection.</param>
        /// <param name="reason">Optional. The reason for rejection if the status indicates a rejection. Defaults to an empty string.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation.
        /// If the API request is successful (HTTP 200 OK), the method returns the response from the API.
        /// If the API request fails, it returns the error response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint to update the approval status of the item price cost information.
        /// It serializes the approval details into the request body and includes an authentication token.
        /// The response from the API is returned as JSON.
        /// The method handles exceptions by logging the error and returning the API response.
        /// </remarks>
        public async Task<IActionResult> ApproveRejectItemPriceCostInfo(long id, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectWithIdBigIntViewModel approveRejectViewModel = new ApproveRejectWithIdBigIntViewModel
                {
                    Id = id,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ItemCode/ChangePriceCostInfoApprovedStatus", requestBody, tokenValue);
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
                _logger.LogError($"ManageVender - ApproveReject  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes the price cost information for the specified item by its ID.
        /// </summary>
        /// <param name="Id">The ID of the price cost information to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the deletion operation.
        /// If the API request is successful (HTTP 200 OK), the method returns the response from the API.
        /// If the API request fails or the response is not OK, it returns the error response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API endpoint to remove the specified price cost information.
        /// It includes an authentication token in the request.
        /// The response from the API is returned as JSON.
        /// In case of an exception, the method logs the error and returns an internal server error response.
        /// </remarks>
        public async Task<IActionResult> DeletePriceCostInfo(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ItemCode/DeletePriceCostInfo?id=" + Id, tokenValue);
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

                _logger.LogError($"ManageVender - DeletePriceCostInfo  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the specified grid.
        /// </summary>
        /// <param name="gridName">The name of the grid for which to retrieve the column configuration.</param>
        /// <returns>
        /// A JSON result containing the dynamic grid column configuration.
        /// If the API request is successful (HTTP 200 OK) and data is returned, the method returns the API response as JSON.
        /// If the API request fails or no data is returned, the method returns the API response as JSON, potentially with an error code or message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch the column configuration for the specified grid.
        /// It includes an authentication token in the request.
        /// The response from the API is returned as JSON.
        /// In case of an exception, the method logs the error and returns the API response as JSON, which may include error details.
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
                _logger.LogError($"ManageVender - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the dynamic grid column configuration for the specified grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved.</param>
        /// <returns>
        /// A JSON result containing the outcome of the save operation.
        /// If the list of columns is empty, the method returns a JSON response with a data value of 0.
        /// If the save operation is successful (HTTP 200 OK), the method returns the API response as JSON.
        /// If the save operation fails, the method returns the API response as JSON, potentially with an error code or message.
        /// </returns>
        /// <remarks>
        /// This method serializes the list of grid columns into a JSON string and sends it to the API endpoint for saving.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns the API response as JSON, which may include error details.
        /// </remarks>
        public async Task<IActionResult> SaveGridColumnDynamic(List<GridColumn> columnList)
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
                agc.GridName = "ManageVender";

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
                _logger.LogError($"ManageVender - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the financial settings for a vendor based on the specified payment cycle ID.
        /// </summary>
        /// <param name="paymentCycleId">The unique identifier of the payment cycle for which to retrieve financial settings.</param>
        /// <returns>
        /// A JSON result containing the financial settings for the vendor.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns the API response as JSON.
        /// If no data is available or if the retrieval fails, the method still returns the API response as JSON.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch the financial settings based on the payment cycle ID.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns the API response as JSON, which may include error details.
        /// </remarks>
        public async Task<IActionResult> GetVendorFinancialSetting(Guid paymentCycleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorFinancialSetting?paymentCycleId=" + paymentCycleId, tokenValue);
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
                _logger.LogError($"ManageVender - GetVendorFinancialSetting  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the comments for a specific purchase order invoice based on the provided invoice ID.
        /// </summary>
        /// <param name="id">The unique identifier of the invoice for which to retrieve comments.</param>
        /// <returns>
        /// A partial view containing the comments for the specified purchase order invoice.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a partial view with the comments.
        /// If no data is available or if the retrieval fails, the method returns a partial view with an empty list of comments.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch comments associated with the given invoice ID.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns an empty list of comments.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetPOInvoiceComment(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/GetInvoiceComments?invoiceId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<PurchaseOrderInvoiceCommentsViewModel> purchaseOrderItemListViewModels = JsonConvert.DeserializeObject<List<PurchaseOrderInvoiceCommentsViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_VendorInvoiceComments", purchaseOrderItemListViewModels);
                }
                else
                {
                    return PartialView("_VendorInvoiceComments", new List<PurchaseOrderInvoiceCommentsViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageVender - GetPOInvoiceComment  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of purchase order invoices for a specific vendor based on the provided search text and vendor ID.
        /// </summary>
        /// <param name="request">The data source request containing pagination and sorting information.</param>
        /// <param name="SearchText">The text to filter the purchase order invoices by. If null or whitespace, no filtering is applied.</param>
        /// <param name="vendorId">The unique identifier of the vendor for whom to retrieve purchase order invoices.</param>
        /// <returns>
        /// A JSON result containing a paginated list of purchase order invoices for the specified vendor.
        /// The result includes the filtered data and total count of invoices.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a JSON object with the data and total count.
        /// If no data is available or if the retrieval fails, the method returns `false`.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint to fetch purchase order invoices for the specified vendor.
        /// The request includes an authentication token obtained from the user's claims and the request payload serialized as JSON.
        /// In case of an exception, the method logs the error and returns an error response with an internal server error status.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetVendorPOInvoices([DataSourceRequest] DataSourceRequest request, string SearchText, long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    VendorId = vendorId
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("Vendor/GetVendorPOInvoices", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorPOInvoicesViewModelListData objDataResponse = JsonConvert.DeserializeObject<VendorPOInvoicesViewModelListData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"ManageVender - GetVendorPOInvoices  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all vendor names for use in a filter or dropdown.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of vendor names as `SelectListItem` objects.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a JSON object with the list of vendor names.
        /// If no data is available or if the retrieval fails, the method returns the original response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch a list of all vendor names.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns an error response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> VendorNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetAllVendorNameList", tokenValue);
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
                _logger.LogError($"ManageVender - VendorNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all vendor IDs for use in a filter or dropdown.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of vendor IDs as `SelectListItem` objects.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a JSON object with the list of vendor IDs.
        /// If no data is available or if the retrieval fails, the method returns the original response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch a list of all vendor IDs.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns an error response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> VendorIDFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetAllVendorIDList", tokenValue);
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
                _logger.LogError($"ManageVender - VendorIDFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all vendor class types for use in a filter or dropdown.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of vendor class types as `SelectListItem` objects.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a JSON object with the list of vendor class types.
        /// If no data is available or if the retrieval fails, the method returns the original response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch a list of all vendor class types.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns an error response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> VendorClassTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetAllVendorClassTypeList", tokenValue);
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
                _logger.LogError($"ManageVender - VendorClassTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all available options for the "Update By" filter, used for ordering or filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of filter options as `SelectListItem` objects.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a JSON object with the list of filter options.
        /// If no data is available or if the retrieval fails, the method returns the original response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch a list of all options for the "Update By" filter.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns an error response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> UpdateByFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetAllJTOrderBy", tokenValue);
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
                _logger.LogError($"ManageVender - UpdateByFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all cities for use in a filter or dropdown.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of cities as `SelectListItem` objects.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a JSON object with the list of cities.
        /// If no data is available or if the retrieval fails, the method returns the original response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch a list of all cities.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns an error response with an internal server error status.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> CityFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetAllCity", tokenValue);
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
                _logger.LogError($"ManageVender - CityFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all states for use in a filter or dropdown.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of states as `SelectListItem` objects.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a JSON object with the list of states.
        /// If no data is available or if the retrieval fails, the method returns the original response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch a list of all states.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns an error response with an internal server error status.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> StateFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetAllState", tokenValue);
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
                _logger.LogError($"ManageVender - StateFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all payment cycles for use in a filter or dropdown.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of payment cycles as `SelectListItem` objects.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a JSON object with the list of payment cycles.
        /// If no data is available or if the retrieval fails, the method returns the original response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch a list of all payment cycles.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns an error response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> PaymentCycleFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetAllPaymentCycle", tokenValue);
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
                _logger.LogError($"ManageVender - PaymentCycleFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all terms for use in a filter or dropdown.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of terms as `SelectListItem` objects.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a JSON object with the list of terms.
        /// If no data is available or if the retrieval fails, the method returns the original response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch a list of all terms.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns an error response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetTerms()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetTerms", tokenValue);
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
                _logger.LogError($"ManageVender - GetTerms  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the Unit of Measurement (UOM) settings for a specified vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which to retrieve UOM settings.</param>
        /// <returns>
        /// A JSON result containing the UOM settings for the specified vendor.
        /// If the retrieval is successful (HTTP 200 OK) and data is present, the method returns a JSON object with the UOM settings.
        /// If no data is available or if the retrieval fails, the method returns the original response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch UOM settings for the specified vendor ID.
        /// The request includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns an error response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> AddUOMSetting(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/AddUOMSetting?vendorId=" + vendorId, tokenValue);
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
                _logger.LogError($"ManageVender - AddUOMSetting  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the configuration for grid columns related to vendor item Unit of Measurement (UOM) settings.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation.
        /// If the list of columns is empty, the method returns a JSON response with data set to 0.
        /// If the list contains columns, the method sends a POST request to save the configuration and returns the response.
        /// If the operation fails, the method returns the response from the API or an error message in case of an exception.
        /// </returns>
        /// <remarks>
        /// This method constructs a request object containing the grid column configurations and the grid name "VendorRatesGrid".
        /// The request is sent to the API endpoint to save the column settings. The method includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns the API response with an internal server error status.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SaveVendorItemUOMGridColumn(List<GridColumn> columnList)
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
                agc.GridName = "VendorRatesGrid";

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
                _logger.LogError($"ManageVender - SaveVendorItemUOMGridColumn  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the configuration for grid columns related to vendor bills settings.
        /// </summary>
        /// <param name="columnList">A list of grid column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation.
        /// If the list of columns is empty, the method returns a JSON response with data set to 0.
        /// If the list contains columns, the method sends a POST request to save the configuration and returns the response.
        /// If the operation fails, the method returns the response from the API or an error message in case of an exception.
        /// </returns>
        /// <remarks>
        /// This method constructs a request object containing the grid column configurations and the grid name "VendorBillsGrid".
        /// The request is sent to the API endpoint to save the column settings. The method includes an authentication token obtained from the user's claims.
        /// In case of an exception, the method logs the error and returns the API response with an internal server error status.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SaveVendorBillsGridColumn(List<GridColumn> columnList)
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
                agc.GridName = "VendorBillsGrid";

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
                _logger.LogError($"ManageVender - SaveVendorItemUOMGridColumn  {ex.Message}");
                return Json(response);
            }
        }

        #region Vendor Item Uom Grid Filter
        /// <summary>
        /// Retrieves a list of item codes for a specified vendor and returns them as a filterable list.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose item codes are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of item codes for the specified vendor. 
        /// If the vendor ID is 0, the method returns an empty list.
        /// If the API call is successful and data is available, it returns the data as a list of <see cref="SelectListItem"/>.
        /// If the API call fails or the data is null, it returns the API response as a JSON result.
        /// In case of an exception, it returns a JSON response with an internal server error status and an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch item codes based on the vendor ID. 
        /// The method includes an authentication token obtained from the user's claims.
        /// If the vendor ID is 0, it immediately returns an empty list of <see cref="SelectListItem"/>.
        /// If an error occurs during the process, the method logs the error and returns a JSON response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetVendorItemsItemCodeFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId == 0)
                {
                    var data = new List<SelectListItem>();
                    return Json(data);
                }

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorItemsItemCodeFilter?vendorId=" + vendorId, tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ManageVender - GetVendorItemsItemCodeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item descriptions for a specified vendor and returns them as a filterable list.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose item descriptions are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of item descriptions for the specified vendor. 
        /// If the vendor ID is 0, the method returns an empty list.
        /// If the API call is successful and data is available, it returns the data as a list of <see cref="SelectListItem"/>.
        /// If the API call fails or the data is null, it returns the API response as a JSON result.
        /// In case of an exception, it returns a JSON response with an internal server error status and an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch item descriptions based on the vendor ID. 
        /// The method includes an authentication token obtained from the user's claims.
        /// If the vendor ID is 0, it immediately returns an empty list of <see cref="SelectListItem"/>.
        /// If an error occurs during the process, the method logs the error and returns a JSON response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetVendorItemsItemDescriptionFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId == 0)
                {
                    var data = new List<SelectListItem>();
                    return Json(data);
                }

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorItemsItemDescriptionFilter?vendorId=" + vendorId, tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ManageVender - GetVendorItemsItemCodeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item categories for a specified vendor and returns them as a filterable list.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose item categories are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of item categories for the specified vendor. 
        /// If the vendor ID is 0, the method returns an empty list.
        /// If the API call is successful and data is available, it returns the data as a list of <see cref="SelectListItem"/>.
        /// If the API call fails or the data is null, it returns the API response as a JSON result.
        /// In case of an exception, it returns a JSON response with an internal server error status and an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch item categories based on the vendor ID. 
        /// The method includes an authentication token obtained from the user's claims.
        /// If the vendor ID is 0, it immediately returns an empty list of <see cref="SelectListItem"/>.
        /// If an error occurs during the process, the method logs the error and returns a JSON response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetVendorItemsItemCategoryFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId == 0)
                {
                    var data = new List<SelectListItem>();
                    return Json(data);
                }

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorItemsItemCategoryFilter?vendorId=" + vendorId, tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ManageVender - GetVendorItemsItemCategoryFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item classes for a specified vendor and returns them as a filterable list.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose item classes are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of item classes for the specified vendor. 
        /// If the vendor ID is 0, the method returns an empty list.
        /// If the API call is successful and data is available, it returns the data as a list of <see cref="SelectListItem"/>.
        /// If the API call fails or the data is null, it returns the API response as a JSON result.
        /// In case of an exception, it returns a JSON response with an internal server error status and an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch item classes based on the vendor ID. 
        /// The method includes an authentication token obtained from the user's claims.
        /// If the vendor ID is 0, it immediately returns an empty list of <see cref="SelectListItem"/>.
        /// If an error occurs during the process, the method logs the error and returns a JSON response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetVendorItemsItemClassFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId == 0)
                {
                    var data = new List<SelectListItem>();
                    return Json(data);
                }

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorItemsItemClassFilter?vendorId=" + vendorId, tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ManageVender - GetVendorItemsItemClassFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item classes for a specified vendor and returns them as a filterable list.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose item classes are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of item classes for the specified vendor. 
        /// If the vendor ID is 0, the method returns an empty list.
        /// If the API call is successful and data is available, it returns the data as a list of <see cref="SelectListItem"/>.
        /// If the API call fails or the data is null, it returns the API response as a JSON result.
        /// In case of an exception, it returns a JSON response with an internal server error status and an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch item classes based on the vendor ID. 
        /// The method includes an authentication token obtained from the user's claims.
        /// If the vendor ID is 0, it immediately returns an empty list of <see cref="SelectListItem"/>.
        /// If an error occurs during the process, the method logs the error and returns a JSON response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetVendorItemsUOMFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId == 0)
                {
                    var data = new List<SelectListItem>();
                    return Json(data);
                }

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorItemsUOMFilter?vendorId=" + vendorId, tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ManageVender - GetVendorItemsUOMFilter  {ex.Message}");
                return Json(response);
            }
        }

        #endregion

        #region Vendor Bills Grid 
        /// <summary>
        /// Retrieves a list of purchase order (PO) numbers for a specified vendor and returns them as a filterable list.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose PO numbers are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of PO numbers for the specified vendor. 
        /// If the vendor ID is 0, the method returns an empty list.
        /// If the API call is successful and data is available, it returns the data as a list of <see cref="SelectListItem"/>.
        /// If the API call fails or the data is null, it returns the API response as a JSON result.
        /// In case of an exception, it returns a JSON response with an internal server error status and an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch PO numbers based on the vendor ID. 
        /// The method includes an authentication token obtained from the user's claims.
        /// If the vendor ID is 0, it immediately returns an empty list of <see cref="SelectListItem"/>.
        /// If an error occurs during the process, the method logs the error and returns a JSON response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetVendorBillsPONumberFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId == 0)
                {
                    var data = new List<SelectListItem>();
                    return Json(data);
                }
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorBillsPONumberFilter?vendorId=" + vendorId, tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ManageVender - GetVendorBillsPONumberFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of bill numbers for a specified vendor and returns them as a filterable list.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose bill numbers are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of bill numbers for the specified vendor. 
        /// If the vendor ID is 0, the method returns an empty list.
        /// If the API call is successful and data is available, it returns the data as a list of <see cref="SelectListItem"/>.
        /// If the API call fails or the data is null, it returns the API response as a JSON result.
        /// In case of an exception, it returns a JSON response with an internal server error status and an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch bill numbers based on the vendor ID. 
        /// The method includes an authentication token obtained from the user's claims.
        /// If the vendor ID is 0, it immediately returns an empty list of <see cref="SelectListItem"/>.
        /// If an error occurs during the process, the method logs the error and returns a JSON response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetVendorBillsBillNoFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId == 0)
                {
                    var data = new List<SelectListItem>();
                    return Json(data);
                }
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorBillsBillNoFilter?vendorId=" + vendorId, tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ManageVender - GetVendorBillsBillNoFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of payment methods for a specified vendor and returns them as a filterable list.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose payment methods are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of payment methods for the specified vendor. 
        /// If the vendor ID is 0, the method returns an empty list.
        /// If the API call is successful and data is available, it returns the data as a list of <see cref="SelectListItem"/>.
        /// If the API call fails or the data is null, it returns the API response as a JSON result.
        /// In case of an exception, it returns a JSON response with an internal server error status and an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to fetch payment methods based on the vendor ID. 
        /// The method includes an authentication token obtained from the user's claims.
        /// If the vendor ID is 0, it immediately returns an empty list of <see cref="SelectListItem"/>.
        /// If an error occurs during the process, the method logs the error and returns a JSON response with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> GetVendorBillsPaymentMethodFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId == 0)
                {
                    var data = new List<SelectListItem>();
                    return Json(data);
                }
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorBillsPaymentMethodFilter?vendorId=" + vendorId, tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ManageVender - GetVendorBillsPaymentMethodFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of status options for vendor bills and returns them as a filterable list.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of status options for vendor bills. 
        /// The list includes statuses such as Pending, Approved, and On Hold / Rejected, each represented by an <see cref="EnumModel"/> object.
        /// </returns>
        /// <remarks>
        /// This method returns a static list of status options for vendor bills, with each status represented as an <see cref="EnumModel"/> object. 
        /// The list includes:
        /// - Pending
        /// - Approved
        /// - On Hold / Rejected
        /// Each status is associated with a corresponding value from the <see cref="ApprovedStatusEnum"/> enumeration.
        /// </remarks>
        [HttpGet]
        public IActionResult GetVendorBillsStatusFilter()
        {
            List<EnumModel> enumJobPayType = new List<EnumModel>() {
                new EnumModel{Name=CommonString.Pending,Value=(int)ApprovedStatusEnum.Pending },
                new EnumModel{Name=CommonString.Approved,Value=(int)ApprovedStatusEnum.Approved },
                new EnumModel{Name="On Hold / " + CommonString.Rejected,Value=(int)ApprovedStatusEnum.Rejected },
            };
            return Json(enumJobPayType);
        }

        #endregion


        /// <summary>
        /// Handles the upload and processing of an Excel file to import Vendors data.
        /// </summary>
        /// <param name="files">The Excel file to be uploaded.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> indicating the status of the operation.
        /// Returns a success response if the file is processed and data is saved successfully,
        /// or an error response if the file type is invalid or if an exception occurs during processing.
        /// </returns>
        /// <remarks>
        /// This method checks the file type to ensure it is either an "xls" or "xlsx" format.
        /// It then reads the file and extracts data from the first sheet, converting each row into a 
        /// <see cref="VendorListViewModel"/> object. The extracted data is then sent to an API for saving.
        /// If the file is valid and the data is successfully saved, a success response is returned.
        /// Otherwise, appropriate error messages are returned for invalid file types or missing files.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> UploadExcel(IFormFile files)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (files != null)
                {
                    var expectedColumns = new List<string> { "VendorId", "Vendor Name", "Company Name", "Contact Name", "Contact Email","Contact Web", "Contact Phone1", "Contact Phone2", "Fax", "AccountRef#", "Billing Address", "Billing State", "Billing County", "Billing City", "Billing ZipCode", "Physical Address", "Physical State", "Physical County", "Physical City", "Physical ZipCode", "Payment Terms", "Payment TermNote", "Payment Method", "Vendor Type/Class" }; // Expected column names
                    var actualColumns = new List<string>();

                    IWorkbook workbook;
                    var supportedTypes = new[] { "xls", "xlsx" };
                    var fileExt = Path.GetExtension(files.FileName);
                    fileExt = fileExt.Replace(".", "");
                    if (!supportedTypes.Contains(fileExt))
                    {
                        return Json(new { StatusCode = 400, Message = "Please Select valid file." });
                    }
                    else
                    {
                        if (fileExt.Equals("-xls"))
                        {
                            workbook = new HSSFWorkbook(files.OpenReadStream(), true);
                        }
                        else
                        {
                            workbook = new XSSFWorkbook(files.OpenReadStream());
                        }

                        ISheet sheet = workbook.GetSheetAt(0);

                        try
                        {
                            IRow HeaderRow = sheet.GetRow(0);
                            var headerNames = new Dictionary<string, int>();

                            // Extract column names and store their index positions
                            for (int col = 0; col < HeaderRow.Cells.Count; col++)
                            {
                                string headerName = HeaderRow.GetCell(col).ToString();
                                headerNames[headerName] = col;
                                actualColumns.Add(headerName.Trim());
                            }

                            // Validate columns and get the differences
                            var columnValidationResult = ValidateColumnNames(expectedColumns, actualColumns);

                            if (!string.IsNullOrEmpty(columnValidationResult))
                            {
                                response.Code = (int)HttpStatusCode.InternalServerError;
                                response.Message = columnValidationResult; //"Column names in the Excel file do not match the expected columns.";
                                return Json(response);
                            }

                            List<VendorListViewModel> custpriceViewModels = new List<VendorListViewModel>();

                            string VeId = string.Empty;
                            string VeName = string.Empty;
                            string CompName = string.Empty;
                            string ContName = string.Empty;
                            string ContEmail = string.Empty;
                            string ContWeb = string.Empty;
                            string ContP1 = string.Empty;
                            string ContP2 = string.Empty;
                            string Fax = string.Empty;
                            string AcctRef = string.Empty;
                            string BillAddr = string.Empty;
                            string BillState = string.Empty;
                            string BillCounty = string.Empty;
                            string BillCity = string.Empty;
                            string BillZipc = string.Empty;
                            string PhyAddr = string.Empty;
                            string PhyState = string.Empty;
                            string PhyCounty = string.Empty;
                            string PhyCity = string.Empty;
                            string PhyZipc = string.Empty;
                            string Payt = string.Empty;
                            string PayTN = string.Empty;
                            string PayM = string.Empty;
                            string VeTC = string.Empty;

                            for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                            {
                                IRow row = sheet.GetRow(rowNo);

                                VeId = row.GetCell(headerNames["VendorId"]) != null ? Convert.ToString(row.GetCell(headerNames["VendorId"])) : null;
                                VeName = row.GetCell(headerNames["Vendor Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Vendor Name"])) : null;
                                CompName = row.GetCell(headerNames["Company Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Company Name"])) : null;
                                ContName = row.GetCell(headerNames["Contact Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Contact Name"])) : null;
                                ContEmail = row.GetCell(headerNames["Contact Email"]) != null ? Convert.ToString(row.GetCell(headerNames["Contact Email"])) : null;
                                ContWeb = row.GetCell(headerNames["Contact Web"]) != null ? Convert.ToString(row.GetCell(headerNames["Contact Web"])) : null;
                                ContP1 = row.GetCell(headerNames["Contact Phone1"]) != null ? Convert.ToString(row.GetCell(headerNames["Contact Phone1"])) : null;
                                ContP2 = row.GetCell(headerNames["Contact Phone2"]) != null ? Convert.ToString(row.GetCell(headerNames["Contact Phone2"])) : null;
                                Fax = row.GetCell(headerNames["Fax"]) != null ? Convert.ToString(row.GetCell(headerNames["Fax"])) : null;
                                AcctRef = row.GetCell(headerNames["AccountRef#"]) != null ? Convert.ToString(row.GetCell(headerNames["AccountRef#"])) : null;
                                BillAddr = row.GetCell(headerNames["Billing Address"]) != null ? Convert.ToString(row.GetCell(headerNames["Billing Address"])) : null;
                                BillState = row.GetCell(headerNames["Billing State"]) != null ? Convert.ToString(row.GetCell(headerNames["Billing State"])) : null;
                                BillCounty = row.GetCell(headerNames["Billing County"]) != null ? Convert.ToString(row.GetCell(headerNames["Billing County"])) : null;
                                BillCity = row.GetCell(headerNames["Billing City"]) != null ? Convert.ToString(row.GetCell(headerNames["Billing City"])) : null;
                                BillZipc = row.GetCell(headerNames["Billing ZipCode"]) != null ? Convert.ToString(row.GetCell(headerNames["Billing ZipCode"])) : null;
                                PhyAddr = row.GetCell(headerNames["Physical Address"]) != null ? Convert.ToString(row.GetCell(headerNames["Physical Address"])) : null;
                                PhyState = row.GetCell(headerNames["Physical State"]) != null ? Convert.ToString(row.GetCell(headerNames["Physical State"])) : null;
                                PhyCounty = row.GetCell(headerNames["Physical County"]) != null ? Convert.ToString(row.GetCell(headerNames["Physical County"])) : null;
                                PhyCity = row.GetCell(headerNames["Physical City"]) != null ? Convert.ToString(row.GetCell(headerNames["Physical City"])) : null;
                                PhyZipc = row.GetCell(headerNames["Physical ZipCode"]) != null ? Convert.ToString(row.GetCell(headerNames["Physical ZipCode"])) : null;
                                Payt = row.GetCell(headerNames["Payment Terms"]) != null ? Convert.ToString(row.GetCell(headerNames["Payment Terms"])) : null;
                                PayTN = row.GetCell(headerNames["Payment TermNote"]) != null ? Convert.ToString(row.GetCell(headerNames["Payment TermNote"])) : null;
                                PayM = row.GetCell(headerNames["Payment Method"]) != null ? Convert.ToString(row.GetCell(headerNames["Payment Method"])) : null;
                                VeTC = row.GetCell(headerNames["Vendor Type/Class"]) != null ? Convert.ToString(row.GetCell(headerNames["Vendor Type/Class"])) : null;


                                VendorListViewModel ven = new VendorListViewModel();
                                ven.VendorId = VeId;
                                ven.VendorName = VeName;
                                ven.CompanyName = CompName;
                                ven.ContactName = ContName;
                                ven.ContactEmail= ContEmail;
                                ven.ContactWeb = ContWeb;
                                ven.ContactPhone1 = ContP1;
                                ven.ContactPhone2 = ContP2;
                                ven.Fax = Fax;
                                ven.AccountRef = AcctRef;
                                ven.BillingAddress = BillAddr;
                                ven.BillingCity = BillCity;
                                ven.BillingState = BillState;
                                ven.BillingCounty = BillCounty;
                                ven.BillingZipcode = BillZipc;
                                ven.PhysicalAddress = PhyAddr;
                                ven.PhysicalAddressCity = PhyCity;
                                ven.PhysicalAddressState = PhyState;
                                ven.PhysicalCounty = PhyCounty;
                                ven.PhysicalZipcode = PhyZipc;
                                ven.PaymentTerm = Payt;
                                ven.PaymentTermNote = PayTN;
                                ven.PaymentMethod = PayM;
                                ven.VendorTypeClass = VeTC;

                                custpriceViewModels.Add(ven);
                            }

                            if (custpriceViewModels.Count() > 0)
                            {

                                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                                string requestBody = JsonConvert.SerializeObject(custpriceViewModels, Formatting.Indented);
                                response = await _apiHelper.PostAsync("Vendor/ImportExcelSave", requestBody, tokenValue);
                                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                                {
                                    return Json(response);
                                }
                                else
                                {
                                    return Json(response);
                                }
                            }
                            return Json(response);
                        }
                        catch (Exception ex)
                        {
                            response.Code = (int)HttpStatusCode.InternalServerError;
                            response.Message = ex.Message;
                        }
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please select File";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"ManageVendor - UploadExcel  {ex}");
                return Json(response);

            }
            return Json(response);
        }

        private string ValidateColumnNames(List<string> expectedColumns, List<string> actualColumns)
        {
            var missingColumns = expectedColumns.Except(actualColumns).ToList();
            var extraColumns = actualColumns.Except(expectedColumns).ToList();

            var errorMessages = new List<string>();

            if (missingColumns.Any())
            {
                errorMessages.Add($"Excel File Missing columns: {string.Join(", ", missingColumns)}");
            }

            if (extraColumns.Any())
            {
                errorMessages.Add($"Excel File Extra columns: {string.Join(", ", extraColumns)}");
            }

            return errorMessages.Any() ? string.Join(". ", errorMessages) : string.Empty;
        }

        public byte[] FileContents { get; set; }

        public async Task<ActionResult> ExportAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText, long itemClassId = 0)
        {
            ApiResponseModel response = new ApiResponseModel();

            request.PageSize = int.MaxValue;
            request.Page = 1;

            Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
            {
                searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                ItemClassId = itemClassId
            };

            string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            response = await _apiHelper.PostAsync("Vendor/GetVendors", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                VendorListViewModelData vendorSearchViewModel = JsonConvert.DeserializeObject<VendorListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("VendorId", typeof(string));
                dataTable.Columns.Add("Vendor Name", typeof(string));
                dataTable.Columns.Add("Company Name", typeof(string));
                dataTable.Columns.Add("Contact Name", typeof(string));
                dataTable.Columns.Add("Contact Email", typeof(string));
                dataTable.Columns.Add("Contact Web", typeof(string));
                dataTable.Columns.Add("Contact Phone1", typeof(string));
                dataTable.Columns.Add("Contact Phone2", typeof(string));
                dataTable.Columns.Add("Fax", typeof(string));
                dataTable.Columns.Add("AccountRef#", typeof(string));
                dataTable.Columns.Add("Billing Address", typeof(string));
                dataTable.Columns.Add("Billing State", typeof(string));
                dataTable.Columns.Add("Billing County", typeof(string));
                dataTable.Columns.Add("Billing City", typeof(string));
                dataTable.Columns.Add("Billing ZipCode", typeof(string));
                dataTable.Columns.Add("Physical Address", typeof(string));
                dataTable.Columns.Add("Physical State", typeof(string));
                dataTable.Columns.Add("Physical County", typeof(string));
                dataTable.Columns.Add("Physical City", typeof(string));
                dataTable.Columns.Add("Physical ZipCode", typeof(string));
                dataTable.Columns.Add("Payment Terms", typeof(string));
                dataTable.Columns.Add("Payment TermNote", typeof(string));
                dataTable.Columns.Add("Payment Method", typeof(string));
                dataTable.Columns.Add("Vendor Type/Class", typeof(string));

                foreach (var item in vendorSearchViewModel.Data)
                {
                    var values = new object[24];
                    values[0] = item.VendorId;
                    values[1] = item.VendorName;
                    values[2] = item.CompanyName;
                    values[3] = item.ContactName;
                    values[4] = item.ContactEmail;
                    values[5] = item.ContactWeb;
                    values[6] = item.ContactPhone1;
                    values[7] = item.ContactPhone2;
                    values[8] = item.Fax;
                    values[9] = item.AccountRef;
                    values[10] = item.BillingAddress;
                    values[11] = item.BillingState;
                    values[12] = item.BillingCounty;
                    values[13] = item.BillingCity;
                    values[14] = item.BillingZipcode;
                    values[15] = item.PhysicalAddress;
                    values[16] = item.PhysicalAddressState;
                    values[17] = item.PhysicalCounty;
                    values[18] = item.PhysicalAddressCity;
                    values[19] = item.PhysicalZipcode;
                    values[20] = item.PaymentTerm;
                    values[21] = item.PaymentTermNote;
                    values[22] = item.PaymentMethod ?? string.Empty;
                    values[23] = item.VendorTypeNames.Count() > 0 ? string.Join(",", item.VendorTypeNames) : string.Empty;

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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Vendors.xlsx");
            }
            else
            {
                return null;
            }
        }


        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> AllDelete(List<long> vidS)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                
                string requestBody = JsonConvert.SerializeObject(vidS, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Vendor/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"ManageVendor - VendorApproveReject  {ex.Message}");
                return Json(response);
            }
        }



    }
}
