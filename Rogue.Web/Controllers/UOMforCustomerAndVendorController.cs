using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class UOMforCustomerAndVendorController : Controller
    {
        private readonly ILogger<UOMforCustomerAndVendorController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public UOMforCustomerAndVendorController(ILogger<UOMforCustomerAndVendorController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the UOM for Customer and Vendor grid.
        /// </summary>
        /// <returns>
        /// A ViewResult containing the index view. If grid column data is successfully retrieved, it will be passed to the view via ViewBag. 
        /// If the operation fails or no data is found, an empty column list is set in ViewBag.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=UOMforCustomerAndVendor", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            if (TempData["Message"] != null)
                ViewBag.Message = (string)TempData["Message"];
            return View();
        }

        /// <summary>
        /// Saves the dynamic grid column configuration for the UOM for Customer and Vendor grid.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved.</param>
        /// <returns>
        /// A JsonResult indicating the success or failure of the operation. If the list is empty, a response with a data value of 0 is returned. 
        /// If an exception occurs, it will log the error and return the response.
        /// </returns>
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
                agc.GridName = "UOMforCustomerAndVendor";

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
                _logger.LogError($"UOMforCustomerAndVendor - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the UOM for Customer and Vendor grid.
        /// </summary>
        /// <returns>
        /// A JsonResult containing the grid column configuration. If an exception occurs, it will log the error and return the response.
        ///  <br> If an exception occurs, it will log the error and return the response.
        /// </returns>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=UOMforCustomerAndVendor", tokenValue);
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
                _logger.LogError($"UOMforCustomerAndVendor - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of UOM (Units of Measure) for customers and vendors based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request containing pagination and sorting information.</param>
        /// <param name="SearchText">The text to search for in the UOM data.</param>
        /// <returns>
        /// A JsonResult containing the paginated list of UOM data. 
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllUOMforCustomerAndVendor([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("UOMforCustomerAndVendor/GetAllUOMforCustomerAndVendor", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UOMforCustomerAndVendorListViewModelData objDataResponse = JsonConvert.DeserializeObject<UOMforCustomerAndVendorListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"UOMforCustomerAndVendor - GetAllUOMforCustomerAndVendor  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the view for adding a new UOM (Unit of Measure) for customers and vendors.
        /// </summary>
        /// <returns>
        /// A ViewResult that renders the view for adding a new UOM. 
        /// <br>If an exception occurs, it will log the error and return a view with a new UOMforCustomerAndVendorViewModel instance.
        /// </returns>
        /// <remarks>
        /// Requires the "Add" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddUOMforCustomerAndVendor()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UOMforCustomerAndVendor/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UOMforCustomerAndVendorViewModel uOMforCustomerAndVendorViewModel = JsonConvert.DeserializeObject<UOMforCustomerAndVendorViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return View(uOMforCustomerAndVendorViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return View(new UOMforCustomerAndVendorViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorViewModel - AddUOMforCustomerAndVendor  {ex.Message}");
                ViewBag.IsViewOnly = false;
                return View(new UOMforCustomerAndVendorViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a UOM (Unit of Measure) for customers and vendors.
        /// </summary>
        /// <param name="request">The UOMforCustomerAndVendorViewModel instance containing the data to be saved or updated.</param>
        /// <returns>
        /// A JsonResult containing the result of the save or update operation. 
        /// <br>If an exception occurs, it will log the error and return a JsonResult with the error details.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdate(UOMforCustomerAndVendorViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("UOMforCustomerAndVendor/Save", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TempData["Message"] = response.Message;
                    return Json(response);
                }
                else
                {
                    TempData["Message"] = "";
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"UOMforCustomerAndVendor - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a UOM (Unit of Measure) for editing.
        /// </summary>
        /// <param name="id">The ID of the UOM to be edited.</param>
        /// <param name="IsViewOnly">A flag indicating if the view is in read-only mode.</param>
        /// <returns>
        /// A ViewResult displaying the UOM details for editing. 
        /// <br>If an exception occurs, it will log the error and return a JsonResult with the error details.
        /// </returns>
        /// <remarks>
        /// Requires the "Update" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string id, bool IsViewOnly = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UOMforCustomerAndVendor/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UOMforCustomerAndVendorViewModel uOMforCustomerAndVendorViewModel = JsonConvert.DeserializeObject<UOMforCustomerAndVendorViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (IsViewOnly)
                        ViewBag.IsViewOnly = true;
                    else
                        ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddUOMforCustomerAndVendor", uOMforCustomerAndVendorViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"UOMforCustomerAndVendor - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a UOM (Unit of Measure) in view-only mode.
        /// </summary>
        /// <param name="id">The ID of the UOM to be viewed.</param>
        /// <returns>
        /// A ViewResult displaying the UOM details in a read-only view. 
        /// <br>If an exception occurs, it will log the error and return a JsonResult with the error details.
        /// </returns>
        /// <remarks>
        /// Requires the "DetailView" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> Views(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UOMforCustomerAndVendor/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UOMforCustomerAndVendorViewModel uOMforCustomerAndVendorViewModel = JsonConvert.DeserializeObject<UOMforCustomerAndVendorViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return View("Views", uOMforCustomerAndVendorViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"UOMforCustomerAndVendor - DetailView  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a UOM (Unit of Measure) for customers and vendors.
        /// </summary>
        /// <param name="id">The ID of the UOM to be deleted.</param>
        /// <returns>
        /// A JsonResult indicating the result of the delete operation.
        /// <br>If an exception occurs, it will log the error and return a JsonResult with the error details.
        /// </returns>
        /// <remarks>
        /// Requires the "Delete" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("UOMforCustomerAndVendor/Delete?id=" + id, tokenValue);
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

                _logger.LogError($"UOMforCustomerAndVendor - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects a UOM (Unit of Measure) for customers and vendors.
        /// </summary>
        /// <param name="id">The ID of the UOM to be approved or rejected.</param>
        /// <param name="status">The approval status to set (e.g., approved or rejected).</param>
        /// <param name="reason">The reason for rejection, if applicable. Defaults to an empty string.</param>
        /// <returns>
        /// A JsonResult indicating the result of the approval or rejection operation.
        /// <br>If an exception occurs, it will log the error and return a JsonResult with the error details.
        /// </returns>
        /// <remarks>
        /// Requires the "Approve/Reject" permission as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ApproveReject(Guid id, int status, string reason = "")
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
                response = await _apiHelper.PostAsync("UOMforCustomerAndVendor/ChangeApprovedStatus", requestBody, tokenValue);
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
                _logger.LogError($"UOMforCustomerAndVendor - ApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of base units of measure for a specified measure type and populates a dropdown list.
        /// </summary>
        /// <param name="measureTypeId">The ID of the measure type for which to retrieve base units of measure.</param>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the base units of measure.
        /// <br>If an exception occurs, it will log the error and return a JsonResult with the error details.
        /// </returns>
        public async Task<IActionResult> FillBaseUnitOfMeasureDdl(Guid measureTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("BaseUnitOfMeasure/FillBaseUnitOfMeasure?measureTypeId=" + measureTypeId, tokenValue);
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
                _logger.LogError($"UOMforCustomerAndVendor - FillBaseUnitOfMeasureDdl  {ex.Message}");
                return Json(response);
            }
        }

        //public IActionResult FillUnits(Guid unitOfMeasureId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        response = await _apiHelper.GetAsync("UnitOfMeasure/GetUOMDetails?unitOfMeasureId=" + unitOfMeasureId, tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK)
        //        {
        //            UOMDetailsByUnitOfMeasureId data = JsonConvert.DeserializeObject<UOMDetailsByUnitOfMeasureId>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
        //            response.Data = data;
        //            return Json(response);
        //        }
        //        else
        //        {
        //            return Json(response);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"UOMforCustomerAndVendor - FillUnitOfMeasureDdl  {ex.Message}");
        //        return Json(response);
        //    }
        //}

        /// <summary>
        /// Retrieves a list of customers or vendors for a specified price list type and populates a dropdown list.
        /// </summary>
        /// <param name="priceListTypeId">The ID of the price list type for which to retrieve customers or vendors.</param>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing the customers or vendors.
        /// <br>If an exception occurs, it will log the error and return a JsonResult with the error details.
        /// </returns>
        public async Task<IActionResult> FillCustomerIdOrVendorDdl(int priceListTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UOMforCustomerAndVendor/FillCustomerOrVendor?priceListId=" + priceListTypeId, tokenValue);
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
                _logger.LogError($"UOMforCustomerAndVendor - UOMforCustomerAndVendor  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of status types for filtering purposes, excluding the "Draft" status.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="EnumModel"/> objects representing the available status types.
        /// <br>Each <see cref="EnumModel"/> includes a value and name corresponding to an enum status, with "Draft" status excluded from the list.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves a list of Unit of Measure (UOM) names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing UOM names.
        /// <br>If successful, the list will be populated with UOM names.
        /// <br>If an error occurs, a JsonResult with error details will be returned.
        /// </returns>
        public async Task<IActionResult> UOMNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UOMforCustomerAndVendor/UOMNameFilter", tokenValue);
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
                _logger.LogError($"UOMforCustomerAndVendor - UOMNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of Unit of Measure (UOM) type names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing UOM type names.
        /// <br>If successful, the list will be populated with UOM type names.
        /// <br>If an error occurs, a JsonResult with error details will be returned.
        /// </returns>
        public async Task<IActionResult> UOMTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UOMforCustomerAndVendor/UOMTypeNameFilter", tokenValue);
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
                _logger.LogError($"UOMforCustomerAndVendor - UOMTypeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of base Unit of Measure (UOM) type names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects representing base UOM type names.
        /// <br>If successful, the list will be populated with base UOM type names.
        /// <br>If an error occurs, a JsonResult with error details will be returned.
        /// </returns>
        public async Task<IActionResult> BaseUOMTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UOMforCustomerAndVendor/BaseUOMTypeNameFilter", tokenValue);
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
                _logger.LogError($"UOMforCustomerAndVendor - BaseUOMTypeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of Unit of Measure (UOM) price list type names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects for UOM price list type names.
        /// <br/>If the operation fails, it returns an API response indicating the failure.
        /// <br/>If an exception occurs, it will log the error and return a response with an internal server error message.
        /// </returns>
        public async Task<IActionResult> UOMPriceListTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UOMforCustomerAndVendor/UOMPriceListTypeNameFilter", tokenValue);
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
                _logger.LogError($"UOMforCustomerAndVendor - UOMPriceListTypeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of company names related to Unit of Measure (UOM) for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of <see cref="SelectListItem"/> objects for UOM company names. 
        /// If the operation fails, it returns an API response indicating the failure.
        /// <br/>If an exception occurs, it will log the error and return a response with an internal server error message.
        /// </returns>
        public async Task<IActionResult> UOMCompanyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("UOMforCustomerAndVendor/UOMCompanyNameFilter", tokenValue);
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
                _logger.LogError($"UOMforCustomerAndVendor - UOMCompanyNameFilter  {ex.Message}");
                return Json(response);
            }
        }

    }
}
