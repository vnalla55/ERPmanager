using ClosedXML.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ItemCodesController : Controller
    {
        private readonly ILogger<ItemCodesController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ItemCodesController(ILogger<ItemCodesController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for item codes, including dynamic grid view columns.
        /// </summary>
        /// <param name="isListlocation">
        /// An optional parameter indicating whether to display the list location view.
        /// </param>
        /// <returns>
        /// The view for displaying item codes, populated with dynamic grid column settings if the API call is successful.
        /// If the API call fails or no data is returned, the grid column list in the view will be set to null.
        /// </returns>
        /// <remarks>
        /// This method sets the <see cref="TempData"/> entry "IsListLocation" based on the provided parameter. It retrieves the token from the user's claims
        /// for authentication and sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the grid name "ItemCodes". The response is
        /// deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> objects, which is then assigned to the <see cref="ViewBag"/> for use in the view.
        /// In case of failure, the <see cref="ViewBag"/> entry for columns is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation)
        {
            TempData["IsListLocation"] = isListlocation;
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ItemCodes", tokenValue);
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
        /// Saves or updates the grid column settings for the "ItemCodes" grid.
        /// </summary>
        /// <param name="columnList">
        /// A list of <see cref="GridColumn"/> objects representing the grid columns to be saved or updated.
        /// </param>
        /// <returns>
        /// A JSON result containing the status of the save or update operation. If the column list is empty, the response data will be set to 0.
        /// If the API call is successful, the response is returned as-is. If the API call fails, the response is still returned as-is with the error message.
        /// </returns>
        /// <remarks>
        /// This method first checks if the provided column list is empty. If so, it sets the response data to 0 and returns it. 
        /// Otherwise, it creates an instance of <see cref="AddGirdColumn"/> to hold the grid column list and grid name "ItemCodes". 
        /// It then serializes the object to JSON and sends it in a POST request to the API endpoint "Common/SaveGridColumn" using the user's authentication token.
        /// The response is logged in case of an exception. The method returns the JSON result of the API call, regardless of its success or failure.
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
                agc.GridName = "ItemCodes";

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
                _logger.LogError($"ItemCodes - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column settings for the "ItemCodes" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column settings. If the API call is successful and data is available, it returns the data as a JSON object.
        /// If the API call fails or no data is available, it still returns the response as a JSON object, which may include error information.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the grid name "ItemCodes" to fetch the grid column settings.
        /// The request includes the user's authentication token, which is retrieved from the claims.
        /// The response from the API is directly returned as JSON. In case of an exception, the error is logged and the response is returned as JSON with error details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ItemCodes", tokenValue);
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
                _logger.LogError($"ItemCodes - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item codes based on the specified search criteria and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters used to fetch the item codes. This includes pagination and sorting information.</param>
        /// <param name="SearchText">The search text to filter the item codes. If null or empty, all item codes are returned.</param>
        /// <returns>
        /// A JSON result containing the item codes list and the total count of items. The result is formatted as a <see cref="DataSourceResult"/> which includes the data and the total count.
        /// If the API call fails or no data is available, it returns a boolean `false` indicating failure.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint "ItemCode/GetAllItemCode" with the search criteria and data source request parameters.
        /// The request includes the user's authentication token, retrieved from the claims. The response from the API is deserialized into an <see cref="ItemCodeListViewModelData"/> object.
        /// In case of an exception, an error message is logged and the response is returned as JSON with error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllItemCodes([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("ItemCode/GetAllItemCode", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodeListViewModelData objDataResponse = JsonConvert.DeserializeObject<ItemCodeListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"ItemCodes - GetAllItemCodes  {ex.Message}");
                return Json(response);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetAllItemCodesChild([DataSourceRequest] DataSourceRequest request, Guid itemCode)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    ItemCodeId = itemCode,
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ItemCode/GetAllItemCodeChild", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodeListViewModelData objDataResponse = JsonConvert.DeserializeObject<ItemCodeListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"ItemCodes - GetAllItemCodes  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new item code. If successful, initializes the view model with default values for a new item code.
        /// </summary>
        /// <param name="isListlocation">A flag indicating whether to list locations. This is stored in TempData and used in the view to control display logic.</param>
        /// <returns>
        /// The view for adding an item code. If the API call succeeds and returns data, the view is populated with the returned <see cref="ItemCodeViewModel"/>.
        /// If the API call fails or no data is available, a new instance of <see cref="ItemCodeViewModel"/> with default settings is provided to the view.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "ItemCode/Add" to retrieve the initial data for the item code. The response is deserialized into an <see cref="ItemCodeViewModel"/>.
        /// The view is configured with additional properties for the view model (`IsCustomerRate` is set to `true`). If an exception occurs, an error is logged and an empty view model is returned.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddItemCode(string isListlocation, string name)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodeViewModel itemCodeViewModel = JsonConvert.DeserializeObject<ItemCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    itemCodeViewModel.IsCustomerRate = true;  //new code Added
                    if (!string.IsNullOrEmpty(name))
                    {
                        itemCodeViewModel.ItemName = name;
                    }
                    //itemCodeViewModel.IsAttachItemToEmployeeTitle = true; //new code Added
                    return View(itemCodeViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    ItemCodeViewModel itemCodeViewModel = new ItemCodeViewModel();
                    itemCodeViewModel.IsCustomerRate = true; //new code Added
                    //itemCodeViewModel.IsAttachItemToEmployeeTitle = true; //new code Added
                    if (!string.IsNullOrEmpty(name))
                    {
                        itemCodeViewModel.ItemName = name;
                    }
                    return View(itemCodeViewModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - AddItemCode  {ex.Message}");
                return View(new ItemCodeViewModel());
            }
        }

        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddItemCodePartial(string isListlocation, string name)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodeViewModel itemCodeViewModel = JsonConvert.DeserializeObject<ItemCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    itemCodeViewModel.IsCustomerRate = true;  //new code Added
                    if (!string.IsNullOrEmpty(name))
                    {
                        itemCodeViewModel.ItemName = name;
                    }
                    //itemCodeViewModel.IsAttachItemToEmployeeTitle = true; //new code Added
                    return PartialView("_AddItemCodePartial", itemCodeViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    ItemCodeViewModel itemCodeViewModel = new ItemCodeViewModel();
                    itemCodeViewModel.IsCustomerRate = true; //new code Added
                    //itemCodeViewModel.IsAttachItemToEmployeeTitle = true; //new code Added
                    if (!string.IsNullOrEmpty(name))
                    {
                        itemCodeViewModel.ItemName = name;
                    }
                    return PartialView("_AddItemCodePartial", itemCodeViewModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - AddItemCode  {ex.Message}");
                return PartialView("_AddItemCodePartial", new ItemCodeViewModel());
            }
        }


        /// <summary>
        /// Saves or updates an item code based on the provided view model.
        /// </summary>
        /// <param name="request">
        /// An instance of <see cref="ItemCodeViewModel"/> that contains the data to be saved or updated.
        /// </param>
        /// <returns>
        /// Returns a JSON response indicating the result of the save or update operation. 
        /// If the operation is successful and the response contains data, the JSON response will include that data. 
        /// In case of an error, a JSON response with an error message and status code is returned.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdate(ItemCodeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ItemCode/Save", requestBody, tokenValue);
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

                _logger.LogError($"ItemCodes - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Edits an item code based on the provided item code ID and location list flag.
        /// </summary>
        /// <param name="itemCodeId">
        /// The unique identifier of the item code to be edited.
        /// </param>
        /// <param name="isListlocation">
        /// A flag indicating whether the location is a list location or not. 
        /// This value is used to determine how the data is handled or displayed.
        /// </param>
        /// <returns>
        /// Returns an IActionResult that renders the view for editing an item code if successful, or null if not. 
        /// In case of an error, returns a JSON response with an error message and status code.
        /// </returns>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string itemCodeId, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/Edit?itemCodeId=" + itemCodeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodeViewModel itemCodeViewModel = JsonConvert.DeserializeObject<ItemCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";

                    //foreach (var itemUnitOfMeasure in itemCodeViewModel.ItemUnitOfMeasures)
                    //{
                    //    foreach (var item in itemCodeViewModel.ListOfItemUnitOfMeasure)
                    //    {
                    //        if (itemUnitOfMeasure == item.Value)
                    //            item.Selected = true;
                    //    }
                    //}

                    return View("AddItemCode", itemCodeViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                ViewBag.IsAddUpdateText = "Update";
                _logger.LogError($"ItemCodes - Edit  {ex.Message}");
                return Json(response);
            }
        }

        [ValidateUserPermission("Update")]
        public async Task<IActionResult> EditPartial(string itemCodeId, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/Edit?itemCodeId=" + itemCodeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodeViewModel itemCodeViewModel = JsonConvert.DeserializeObject<ItemCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";

                    //foreach (var itemUnitOfMeasure in itemCodeViewModel.ItemUnitOfMeasures)
                    //{
                    //    foreach (var item in itemCodeViewModel.ListOfItemUnitOfMeasure)
                    //    {
                    //        if (itemUnitOfMeasure == item.Value)
                    //            item.Selected = true;
                    //    }
                    //}

                    return View("_AddItemCodePartial", itemCodeViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                ViewBag.IsAddUpdateText = "Update";
                _logger.LogError($"ItemCodes - Edit  {ex.Message}");
                return Json(response);
            }
        }

        //public IActionResult PriceCostApproveReject(long id, int status)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        response = await _apiHelper.PostAsync("ItemCode/ChangePriceCostInfoApprovedStatus?priceCostInfoId=" + id + "&approvedStatus=" + status, "", tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK)
        //        {
        //            //response = JsonConvert.DeserializeObject<ApiResponseModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
        //            return Json(response);
        //        }
        //        else
        //        {
        //            return Json(response);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"ItemCodes - PriceCostApproveReject  {ex.Message}");
        //        return Json(response);
        //    }
        //}

        /// <summary>
        /// Approves or rejects an item code based on the provided status and reason.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the item code to be approved or rejected.
        /// </param>
        /// <param name="status">
        /// The status indicating whether to approve or reject the item code. 
        /// Typically, a value of 1 might represent approval and 0 rejection, but this depends on the specific implementation.
        /// </param>
        /// <param name="reason">
        /// An optional reason for rejection if the item code is being rejected. 
        /// This parameter is ignored if the status indicates approval.
        /// </param>
        /// <returns>
        /// Returns a JSON response indicating the result of the approval or rejection operation. 
        /// If successful, the JSON response will include information from the API. 
        /// In case of an error, a JSON response with an error message and status code is returned.
        /// </returns>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ItemCodeApproveReject(List<Guid> icidS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = icidS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ItemCode/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        response.Message = $"Item Code(s): {ApprovedName} status changed to {statusText} successfully.";
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Item Code(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Item Code(s): {ApprovedName} status changed to {statusText} successfully. " +
                                               $"Item Code(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Item Code(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Item Code(s): {ApprovedName} status changed to {statusText} successfully.";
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
                _logger.LogError($"ItemCodes - ItemCodeApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays vendor details for item price and cost information based on the provided vendor and item code IDs.
        /// </summary>
        /// <param name="vendorId">
        /// The unique identifier of the vendor whose details are to be retrieved.
        /// </param>
        /// <param name="itemCodeId">
        /// The unique identifier of the item code associated with the vendor. 
        /// This is used to set the return URL for redirecting after viewing the vendor details. 
        /// If not provided, a default URL for adding a new item code is used.
        /// </param>
        /// <returns>
        /// Returns a view with the vendor details populated if successful. 
        /// If the retrieval fails or if there is an error, the method returns a JSON response with an error message and status code.
        /// </returns>
        public async Task<IActionResult> ViewVendor(long vendorId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Vendor/GetVendorDetailForItemPriceCostInfo?Id=" + vendorId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    VendorDetailForPriceCostInfo vendorDetailForPriceCost = JsonConvert.DeserializeObject<VendorDetailForPriceCostInfo>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (itemCodeId != Guid.Empty)
                        vendorDetailForPriceCost.ReturnURl = "/ItemCodes/Edit?itemCodeId=" + itemCodeId;
                    else
                        vendorDetailForPriceCost.ReturnURl = "/ItemCodes/AddItemCode";
                    return View(vendorDetailForPriceCost);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                _logger.LogError($"ItemCodes - ViewVendor  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Initializes and displays a partial view for adding a vendor with associated item price and cost information.
        /// </summary>
        /// <param name="vendorId">
        /// The unique identifier of the vendor to be added.
        /// </param>
        /// <param name="vendorName">
        /// The name of the vendor to be added.
        /// </param>
        /// <param name="itemCodeId">
        /// The unique identifier of the item code associated with the vendor. 
        /// This value is used to populate the model with the appropriate item code information.
        /// </param>
        /// <returns>
        /// Returns a partial view populated with the item price and cost information model. 
        /// In case of an error, an exception is thrown and logged with an internal server error status.
        /// </returns>
        public async Task<IActionResult> AddVendor(long vendorId, string vendorName, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemPriceCostInfoViewModel model = new ItemPriceCostInfoViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/AddItemPriceCostInfo", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    model = JsonConvert.DeserializeObject<ItemPriceCostInfoViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    model.VendorName = vendorName;
                    model.VendorId = vendorId;
                    model.ItemCodeId = itemCodeId;
                }
                return PartialView("_AddVendor", model);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"ItemCodes - AddVendor  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Deletes a list of item codes based on the provided list of unique item code identifiers.
        /// </summary>
        /// <param name="IdList">
        /// A list of unique identifiers for the item codes to be deleted.
        /// </param>
        /// <returns>
        /// Returns a JSON response indicating the result of the deletion operation. 
        /// If successful, the JSON response will reflect that the deletion was successful. 
        /// In case of an error, a JSON response with an error message and internal server error status code is returned.
        /// </returns>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Deletes(List<Guid> IdList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DeleteItemCodes deleteItemCodes = new DeleteItemCodes();
                deleteItemCodes.ItemCodeIds.AddRange(IdList);
                string requestBody = JsonConvert.SerializeObject(deleteItemCodes, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ItemCode/DeleteItemCodes", requestBody, tokenValue);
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

                _logger.LogError($"ItemCodes - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of status enum values excluding a specific status value.
        /// </summary>
        /// <returns>
        /// Returns a JSON response containing a list of <see cref="EnumModel"/> objects, 
        /// each representing a status enum value with its integer value and name. 
        /// The list excludes the enum value with a value of 3.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((StatusEnum[])Enum.GetValues(typeof(StatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != 3).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves a list of item classes based on the provided category ID and returns it as a JSON response.
        /// </summary>
        /// <param name="categoryId">
        /// The unique identifier of the category for which item classes are to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a JSON response containing a list of <see cref="SelectListItem"/> objects representing the item classes. 
        /// If the retrieval is successful, the response includes the item class data. 
        /// In case of an error, the response will contain an error message and status code.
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
        /// Retrieves a list of item classes based on the provided category ID and returns it as a JSON response.
        /// </summary>
        /// <param name="categoryId">
        /// The unique identifier of the category for which item classes are to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a JSON response containing a list of <see cref="SelectListItem"/> objects representing the item classes. 
        /// If the retrieval is successful, the response includes the item class data. 
        /// In case of an error, the response will contain an error message and status code.
        /// </returns>
        public async Task<IActionResult> FillItemCategoryDdl(Guid glCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCategory/FillItemCategoryByGlCode?glCodeId=" + glCodeId, tokenValue);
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
                _logger.LogError($"ItemCodes - FillItemCategoryDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a filtered list of approved status enum values, excluding the "Draft" status.
        /// </summary>
        /// <returns>
        /// Returns a JSON response containing a list of <see cref="EnumModel"/> objects, 
        /// each representing an approved status enum value with its integer value and name. 
        /// The list excludes the enum value corresponding to "Draft".
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilterItem()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Deletes an item code based on the provided unique identifier.
        /// </summary>
        /// <param name="Id">
        /// The unique identifier of the item code to be deleted.
        /// </param>
        /// <returns>
        /// Returns a JSON response indicating the result of the deletion operation. 
        /// If successful and the response contains data, it is included in the JSON response. 
        /// In case of an error, a JSON response with an error message and an internal server error status code is returned.
        /// </returns>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ItemCode/Delete?itemCodeId=" + Id, tokenValue);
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

                _logger.LogError($"ItemCodes - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an item code based on the provided unique identifier.
        /// </summary>
        /// <param name="Id">
        /// The unique identifier of the item code to be deleted.
        /// </param>
        /// <returns>
        /// Returns a JSON response indicating the result of the deletion operation. 
        /// If successful and the response contains data, it is included in the JSON response. 
        /// In case of an error, a JSON response with an error message and an internal server error status code is returned.
        /// </returns>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> CheckItemDelete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ItemCode/CheckItemDelete?itemCodeId=" + Id, tokenValue);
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

                _logger.LogError($"ItemCodes - CheckItemDelete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Initializes and displays a partial view for adding item price and cost information.
        /// </summary>
        /// <returns>
        /// Returns a partial view populated with an <see cref="ItemPriceCostInfoViewModel"/> model. 
        /// If the data retrieval is successful, the model is populated with item price and cost information, 
        /// an approved status of "Pending", and a new unique identifier. 
        /// If data retrieval fails or an exception occurs, the partial view is returned with an empty model.
        /// </returns>
        public async Task<IActionResult> AddPriceCost()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/AddItemPriceCostInfo", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemPriceCostInfoViewModel itemPriceCostInfoViewModel = JsonConvert.DeserializeObject<ItemPriceCostInfoViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemPriceCostInfoViewModel.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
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
                _logger.LogError($"ItemCodes - AddPriceCost  {ex.Message}");
                return PartialView("_AddPriceCost", new ItemPriceCostInfoViewModel());
            }
        }

        /// <summary>
        /// Initializes and displays a partial view for editing item price and cost information based on the provided model.
        /// </summary>
        /// <param name="model">
        /// An instance of <see cref="ItemPriceCostInfoViewModel"/> containing the current item price and cost information, 
        /// including vendor ID, price, and unique identifiers.
        /// </param>
        /// <returns>
        /// Returns a partial view populated with an <see cref="ItemPriceCostInfoViewModel"/> model. 
        /// If the data retrieval is successful, the model is populated with the retrieved item price and cost information, 
        /// and updated with values from the provided model. 
        /// If data retrieval fails or an exception occurs, the partial view is returned with an empty model.
        /// </returns>
        public async Task<IActionResult> EditPriceCost(ItemPriceCostInfoViewModel model)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/AddItemPriceCostInfo?vendorId=" + model.VendorId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemPriceCostInfoViewModel itemPriceCostInfoViewModel = JsonConvert.DeserializeObject<ItemPriceCostInfoViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemPriceCostInfoViewModel.VendorId = model.VendorId;
                    itemPriceCostInfoViewModel.Price = model.Price;
                    itemPriceCostInfoViewModel.PriceCostInfoId = model.PriceCostInfoId;
                    //itemPriceCostInfoViewModel.UnitOfMeasureId = model.UnitOfMeasureId;
                    itemPriceCostInfoViewModel.UOMforCustomerAndVendorId = model.UOMforCustomerAndVendorId;
                    itemPriceCostInfoViewModel.UniqueId = model.UniqueId;

                    return PartialView("_AddPriceCost", itemPriceCostInfoViewModel);
                }
                else
                {
                    return PartialView("_AddPriceCost", new ItemPriceCostInfoViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - AddPriceCost  {ex.Message}");
                return PartialView("_AddPriceCost", new ItemPriceCostInfoViewModel());
            }
        }

        /// <summary>
        /// Prepares a partial view for saving or updating item price and cost information based on the provided model.
        /// </summary>
        /// <param name="request">
        /// An instance of <see cref="ItemPriceCostInfoViewModel"/> containing the item price and cost information to be saved or updated.
        /// The approved status of the request is set to "Pending" before returning the view.
        /// </param>
        /// <returns>
        /// Returns a partial view populated with the provided <see cref="ItemPriceCostInfoViewModel"/> model. 
        /// If an error occurs, a JSON response with an error message and internal server error status code is returned.
        /// </returns>
        public IActionResult SaveOrUpdatePriceCost(ItemPriceCostInfoViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                return PartialView("_PriceCostInfos", request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemCodes - SaveOrUpdatePriceCost  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects item price and cost information based on the provided ID, status, and reason.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the item price and cost information to be approved or rejected.
        /// </param>
        /// <param name="status">
        /// The status indicating whether to approve or reject the item price and cost information. 
        /// This value determines the final status of the item (e.g., approved or rejected).
        /// </param>
        /// <param name="reason">
        /// An optional reason for rejection if the item price and cost information is being rejected. 
        /// This parameter is ignored if the status indicates approval.
        /// </param>
        /// <returns>
        /// Returns a JSON response indicating the result of the approval or rejection operation. 
        /// If successful, the JSON response will include the result of the operation. 
        /// In case of an error, a JSON response with an error message and status code is returned.
        /// </returns>
        public async Task<IActionResult> PriceCostApproveReject(long id, int status, string reason = "")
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
                _logger.LogError($"ItemCodes - PriceCostApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Initializes and displays a partial view for adding vendor tax rate details.
        /// </summary>
        /// <returns>
        /// Returns a partial view populated with an <see cref="ItemTaxRatesDetailViewModel"/> model. 
        /// If the data retrieval is successful, the model is populated with tax rate details, 
        /// an approved status of "Pending", and a new unique identifier. 
        /// If data retrieval fails or an exception occurs, the partial view is returned with an empty model.
        /// </returns>
        public async Task<IActionResult> AddVendorTaxRate()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/AddItemTaxRateDetail", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemTaxRatesDetailViewModel itemTaxRatesDetailViewModel = JsonConvert.DeserializeObject<ItemTaxRatesDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemTaxRatesDetailViewModel.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    itemTaxRatesDetailViewModel.UniqueId = Guid.NewGuid();
                    return PartialView("_AddVendorTaxRate", itemTaxRatesDetailViewModel);
                }
                else
                {
                    return PartialView("_AddVendorTaxRate", new ItemTaxRatesDetailViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - AddVendorTaxRate  {ex.Message}");
                return PartialView("_AddVendorTaxRate", new ItemTaxRatesDetailViewModel());
            }
        }

        /// <summary>
        /// Initializes and displays a partial view for editing vendor tax rate details based on the provided model.
        /// </summary>
        /// <param name="model">
        /// An instance of <see cref="ItemTaxRatesDetailViewModel"/> containing the current vendor tax rate details, 
        /// including vendor ID, tax ID, tax rate percentage, and unique identifiers.
        /// </param>
        /// <returns>
        /// Returns a partial view populated with an <see cref="ItemTaxRatesDetailViewModel"/> model. 
        /// If the data retrieval is successful, the model is populated with the retrieved tax rate details, 
        /// and updated with values from the provided model. 
        /// If data retrieval fails or an exception occurs, the partial view is returned with an empty model.
        /// </returns>
        public async Task<IActionResult> EditVendorTaxRate(ItemTaxRatesDetailViewModel model)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/AddItemTaxRateDetail", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemTaxRatesDetailViewModel itemTaxRatesDetailViewModel = JsonConvert.DeserializeObject<ItemTaxRatesDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemTaxRatesDetailViewModel.VendorId = model.VendorId;
                    itemTaxRatesDetailViewModel.TaxId = model.TaxId;
                    itemTaxRatesDetailViewModel.TaxRatePercentage = model.TaxRatePercentage;
                    itemTaxRatesDetailViewModel.Id = model.Id;
                    itemTaxRatesDetailViewModel.ItemCodeId = model.ItemCodeId;
                    itemTaxRatesDetailViewModel.UniqueId = model.UniqueId;
                    return PartialView("_AddVendorTaxRate", itemTaxRatesDetailViewModel);
                }
                else
                {
                    return PartialView("_AddVendorTaxRate", new ItemTaxRatesDetailViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - EditVendorTaxRate  {ex.Message}");
                return PartialView("_AddVendorTaxRate", new ItemTaxRatesDetailViewModel());
            }
        }

        /// <summary>
        /// Prepares a partial view for saving or updating vendor tax rate details based on the provided model.
        /// </summary>
        /// <param name="request">
        /// An instance of <see cref="ItemTaxRatesDetailViewModel"/> containing the vendor tax rate details to be saved or updated.
        /// The approved status of the request is set to "Pending" before returning the view.
        /// </param>
        /// <returns>
        /// Returns a partial view populated with the provided <see cref="ItemTaxRatesDetailViewModel"/> model. 
        /// If an error occurs, a JSON response with an error message and internal server error status code is returned.
        /// </returns>
        public IActionResult SaveOrUpdateVendorTaxRate(ItemTaxRatesDetailViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                return PartialView("_VendorTaxRate", request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemCodes - SaveOrUpdateVendorTaxRate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects a vendor tax rate based on the provided ID, status, and optional rejection reason.
        /// </summary>
        /// <param name="id">
        /// A <see cref="Guid"/> representing the unique identifier of the vendor tax rate to be approved or rejected.
        /// </param>
        /// <param name="status">
        /// An <see cref="int"/> representing the approval status, where a specific value indicates approval or rejection.
        /// </param>
        /// <param name="reason">
        /// An optional <see cref="string"/> providing the reason for rejection, if applicable.
        /// </param>
        /// <returns>
        /// Returns a JSON response indicating the result of the approval or rejection operation.
        /// If the operation is successful, the JSON response contains a status code and relevant data.
        /// In case of an error, a JSON response with an error message and status code is returned.
        /// </returns>
        public async Task<IActionResult> VendorTaxRateApproveReject(Guid id, int status, string reason = "")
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
                response = await _apiHelper.PostAsync("ItemCode/ChangeItemTaxRatesDetailApprovedStatus", requestBody, tokenValue);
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
                _logger.LogError($"ItemCodes - PriceCostApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of units for a specified vendor based on the vendor ID.
        /// </summary>
        /// <param name="vendorId">
        /// A <see cref="long"/> representing the unique identifier of the vendor whose units are to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a JSON response containing a list of <see cref="SelectListItem"/> objects representing the units associated with the vendor.
        /// If the operation is successful, the JSON response contains the list of units. 
        /// In case of an error, a JSON response with an error message and status code is returned.
        /// </returns>
        public async Task<IActionResult> GetUnitForVendor(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetUnitForVendor?vendorId=" + vendorId, tokenValue);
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
                _logger.LogError($"ItemCodes - GetUnitForVendor  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of units for a specified vendor based on the customer ID.
        /// </summary>
        /// <param name="customerId">
        /// A <see cref="long"/> representing the unique identifier of the vendor whose units are to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a JSON response containing a list of <see cref="SelectListItem"/> objects representing the units associated with the vendor.
        /// If the operation is successful, the JSON response contains the list of units. 
        /// In case of an error, a JSON response with an error message and status code is returned.
        /// </returns>
        public async Task<IActionResult> GetUnitForCustomer(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetUnitForCustomer?customerId=" + customerId, tokenValue);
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
                _logger.LogError($"ItemCodes - GetUnitForCustomer  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes the price cost information for a specified item based on the given ID.
        /// </summary>
        /// <param name="Id">
        /// A <see cref="long"/> representing the unique identifier of the price cost information to be deleted.
        /// </param>
        /// <returns>
        /// Returns a JSON response indicating the success or failure of the delete operation.
        /// If the operation is successful, the JSON response contains the status code and any relevant data.
        /// In case of an error, a JSON response with an error message and status code is returned.
        /// </returns>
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

                _logger.LogError($"ItemCodes - DeletePriceCostInfo  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes the tax rates detail associated with the specified ID.
        /// </summary>
        /// <param name="Id">
        /// A <see cref="Guid"/> representing the unique identifier of the tax rates detail to be deleted.
        /// </param>
        /// <returns>
        /// Returns a JSON response indicating the result of the delete operation.
        /// If successful, the response contains a status code and relevant data. 
        /// In case of an error, it returns an error message and a status code.
        /// </returns>
        /// <exception cref="Exception">
        /// Logs an error and returns an internal server error status code if an exception occurs.
        /// </exception>
        public async Task<IActionResult> DeleteTaxRatesDetail(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ItemCode/DeleteTaxRatesDetail?id=" + Id, tokenValue);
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

                _logger.LogError($"ItemCodes - DeleteTaxRatesDetail  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the history details associated with the specified history ID.
        /// </summary>
        /// <param name="id">
        /// A <see cref="Guid"/> representing the unique identifier of the history record to view.
        /// </param>
        /// <returns>
        /// Returns a partial view containing the history details.
        /// If the retrieval is successful, it returns the view populated with the history details.
        /// If the retrieval fails, it returns an empty view model.
        /// </returns>
        /// <exception cref="Exception">
        /// Logs an error and returns a partial view with an empty view model if an exception occurs.
        /// </exception>
        [HttpGet]
        public async Task<IActionResult> ViewHistoryDetail(Guid id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/ViewHistoryDetail?historyId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    HistoryDetailListViewModel historyDetailListViewModel = JsonConvert.DeserializeObject<HistoryDetailListViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_HistroyDetails", historyDetailListViewModel);
                }
                else
                {
                    return PartialView("_HistroyDetails", new HistoryDetailListViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - ViewHistoryDetail  {ex}");
                return PartialView("_HistroyDetails", new HistoryDetailListViewModel());
            }
        }

        /// <summary>
        /// Retrieves a list of item categories for filtering purposes.
        /// </summary>
        /// <returns>
        /// Returns a JSON result containing a list of <see cref="SelectListItem"/> representing the item categories.
        /// If the retrieval is successful, the JSON result contains the list of categories.
        /// If the retrieval fails, it returns an error response in JSON format.
        /// </returns>
        /// <exception cref="Exception">
        /// Logs an error and returns a JSON result with an error response if an exception occurs.
        /// </exception>
        [HttpGet]
        public async Task<IActionResult> GetItemCategoryFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetItemCategoryFilter", tokenValue);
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
                _logger.LogError($"ItemCodes - GetItemCategoryFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item classes for filtering purposes.
        /// </summary>
        /// <returns>
        /// Returns a JSON result containing a list of <see cref="SelectListItem"/> representing the item classes.
        /// If the retrieval is successful, the JSON result contains the list of item classes.
        /// If the retrieval fails, it returns an error response in JSON format.
        /// </returns>
        /// <exception cref="Exception">
        /// Logs an error and returns a JSON result with an error response if an exception occurs.
        /// </exception>
        [HttpGet]
        public async Task<IActionResult> GetItemClassFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetItemClassFilter", tokenValue);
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
                _logger.LogError($"ItemCodes - GetItemCategoryFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item descriptions for filtering purposes.
        /// </summary>
        /// <returns>
        /// Returns a JSON result containing a list of <see cref="SelectListItem"/> representing the item descriptions.
        /// If the retrieval is successful, the JSON result contains the list of item descriptions.
        /// If the retrieval fails, it returns an error response in JSON format.
        /// </returns>
        /// <exception cref="Exception">
        /// Logs an error and returns a JSON result with an error response if an exception occurs.
        /// </exception>
        [HttpGet]
        public async Task<IActionResult> GetItemDescriptionFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetItemDescriptionFilter", tokenValue);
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
                _logger.LogError($"ItemCodes - GetItemCategoryFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item codes for filtering purposes.
        /// </summary>
        /// <returns>
        /// Returns a JSON result containing a list of <see cref="SelectListItem"/> representing the item codes.
        /// If the retrieval is successful, the JSON result contains the list of item codes.
        /// If the retrieval fails, it returns an error response in JSON format.
        /// </returns>
        /// <exception cref="Exception">
        /// Logs an error and returns a JSON result with an error response if an exception occurs.
        /// </exception>
        [HttpGet]
        public async Task<IActionResult> GetItemCodeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetItemCodeFilter", tokenValue);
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
                _logger.LogError($"ItemCodes - GetItemCodeFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of GL codes for income filtering purposes.
        /// </summary>
        /// <returns>
        /// Returns a JSON result containing a list of <see cref="SelectListItem"/> representing the GL codes for income.
        /// If the retrieval is successful, the JSON result contains the list of GL codes.
        /// If the retrieval fails, it returns an error response in JSON format.
        /// </returns>
        /// <exception cref="Exception">
        /// Logs an error and returns a JSON result with an error response if an exception occurs.
        /// </exception>
        [HttpGet]
        public async Task<IActionResult> GetGLCodeIncomeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetGLCodeIncomeFilter", tokenValue);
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
                _logger.LogError($"ItemCodes - GetGLCodeIncomeFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of GL codes for expense filtering purposes.
        /// </summary>
        /// <returns>
        /// Returns a JSON result containing a list of <see cref="SelectListItem"/> representing the GL codes for expenses.
        /// If the retrieval is successful, the JSON result contains the list of GL codes.
        /// If the retrieval fails, it returns an error response in JSON format.
        /// </returns>
        /// <exception cref="Exception">
        /// Logs an error and returns a JSON result with an error response if an exception occurs.
        /// </exception>
        [HttpGet]
        public async Task<IActionResult> GetGLCodeExpenseFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/GetGLCodeExpenseFilter", tokenValue);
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
                _logger.LogError($"ItemCodes - GetGLCodeExpenseFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays more items details for adding or editing in a itemcode.
        /// </summary>
        /// <param name="id">The unique identifier of the itempcode detail entry.</param>
        /// <param name="itemcodeId">The unique identifier of the itemcode.</param>
        /// <returns>
        /// A partial view with itemcode details if the request is successful.
        /// If the request fails or an exception occurs, a partial view with an empty itemcode detail model is returned.
        /// </returns>
        public async Task<IActionResult> AddEditMoreItem(Guid id, Guid itemId, string itemName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/AddEditMoreItem?itemId=" + itemId + "&detailTableId=" + id + "&itemName=" + itemName, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AddMoreItemViewModal addMoreItemViewModel = JsonConvert.DeserializeObject<AddMoreItemViewModal>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddEditMoreItem", addMoreItemViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"ItemCodes - AddEditMoreItem  {ex.Message}");
                throw;
            }
            return PartialView("_AddEditMoreItem", new AddMoreItemViewModal());
        }

        #region Customer Price Sheet

        /// <summary>
        /// Initializes and displays a partial view for adding item price and cost information.
        /// </summary>
        /// <returns>
        /// Returns a partial view populated with an <see cref="CustomerPriceSheetDetailViewModel"/> model. 
        /// If the data retrieval is successful, the model is populated with item price and cost information, 
        /// an approved status of "Pending", and a new unique identifier. 
        /// If data retrieval fails or an exception occurs, the partial view is returned with an empty model.
        /// </returns>
        public async Task<IActionResult> AddCustomerPriceCost()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/AddCustomerItemPriceCostInfo", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerPriceSheetDetailViewModel itemPriceCostInfoViewModel = JsonConvert.DeserializeObject<CustomerPriceSheetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemPriceCostInfoViewModel.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    itemPriceCostInfoViewModel.UniqueId = Guid.NewGuid();
                    return PartialView("_AddCustomerPriceCost", itemPriceCostInfoViewModel);
                }
                else
                {
                    return PartialView("_AddCustomerPriceCost", new CustomerPriceSheetDetailViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - AddCustomerPriceCost  {ex.Message}");
                return PartialView("_AddCustomerPriceCost", new CustomerPriceSheetDetailViewModel());
            }
        }

        /// <summary>
        /// Initializes and displays a partial view for adding item price and cost information.
        /// </summary>
        /// <returns>
        /// Returns a partial view populated with an <see cref="CustomerPriceSheetDetailViewModel"/> model. 
        /// If the data retrieval is successful, the model is populated with item price and cost information, 
        /// an approved status of "Pending", and a new unique identifier. 
        /// If data retrieval fails or an exception occurs, the partial view is returned with an empty model.
        /// </returns>
        public async Task<IActionResult> AddChildItem()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodeViewModel itemCodeViewModel = JsonConvert.DeserializeObject<ItemCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    itemCodeViewModel.IsCustomerRate = true;
                    return PartialView("_AddChildItem", itemCodeViewModel);
                }
                else
                {
                    return PartialView("_AddChildItem", new ItemCodeViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - AddChildItem  {ex.Message}");
                return PartialView("_AddChildItem", new ItemCodeViewModel());
            }
        }

        public async Task<IActionResult> EditChildItem(Guid itemCodeId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/Edit?itemCodeId=" + itemCodeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodeViewModel itemCodeViewModel = JsonConvert.DeserializeObject<ItemCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    itemCodeViewModel.IsCustomerRate = true;
                    return PartialView("_AddChildItem", itemCodeViewModel);
                }
                else
                {
                    return PartialView("_AddChildItem", new ItemCodeViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - AddChildItem  {ex.Message}");
                return PartialView("_AddChildItem", new ItemCodeViewModel());
            }
        }

        /// <summary>
        /// Initializes and displays a partial view for editing item price and cost information based on the provided model.
        /// </summary>
        /// <param name="model">
        /// An instance of <see cref="CustomerPriceSheetDetailViewModel"/> containing the current item price and cost information, 
        /// including vendor ID, price, and unique identifiers.
        /// </param>
        /// <returns>
        /// Returns a partial view populated with an <see cref="CustomerPriceSheetDetailViewModel"/> model. 
        /// If the data retrieval is successful, the model is populated with the retrieved item price and cost information, 
        /// and updated with values from the provided model. 
        /// If data retrieval fails or an exception occurs, the partial view is returned with an empty model.
        /// </returns>
        public async Task<IActionResult> EditCustomerPriceCost(CustomerPriceSheetDetailViewModel model)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/AddCustomerItemPriceCostInfo?vendorId=" + model.CustomerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerPriceSheetDetailViewModel itemPriceCostInfoViewModel = JsonConvert.DeserializeObject<CustomerPriceSheetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    itemPriceCostInfoViewModel.Price = model.Price;
                    itemPriceCostInfoViewModel.CustomerId = model.CustomerId;
                    itemPriceCostInfoViewModel.Id = model.Id;
                    itemPriceCostInfoViewModel.UOMForCustomerAndVendorId = model.UOMForCustomerAndVendorId;
                    itemPriceCostInfoViewModel.ItemCodeId = model.ItemCodeId;
                    itemPriceCostInfoViewModel.UniqueId = model.UniqueId;
                    itemPriceCostInfoViewModel.Taxable = model.Taxable;
                    return PartialView("_AddCustomerPriceCost", itemPriceCostInfoViewModel);
                }
                else
                {
                    return PartialView("_AddCustomerPriceCost", new CustomerPriceSheetDetailViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - _AddCustomerPriceCost  {ex.Message}");
                return PartialView("_AddCustomerPriceCost", new CustomerPriceSheetDetailViewModel());
            }
        }

        /// <summary>
        /// Prepares a partial view for saving or updating item price and cost information based on the provided model.
        /// </summary>
        /// <param name="request">
        /// An instance of <see cref="CustomerPriceSheetDetailViewModel"/> containing the item price and cost information to be saved or updated.
        /// The approved status of the request is set to "Pending" before returning the view.
        /// </param>
        /// <returns>
        /// Returns a partial view populated with the provided <see cref="CustomerPriceSheetDetailViewModel"/> model. 
        /// If an error occurs, a JSON response with an error message and internal server error status code is returned.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdateCustomerPriceCost(CustomerPriceSheetDetailViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                return PartialView("_CustomerPriceCostInfos", request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemCodes - SaveOrUpdateCustomerPriceCost  {ex.Message}");
                return Json(response);
            }
        }

        #endregion


        public async Task<IActionResult> GetPriceCostInfoAsync(
        [DataSourceRequest] DataSourceRequest request,
        Guid ItemCodeId,
        List<ItemPriceCostInfoViewModel> PriceCostInfoList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {


                // Construct request model
                var searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                };

                var payload = new
                {
                    ItemCodeId,
                    SearchRequest = searchRequest,
                    PriceCostInfoList
                };

                // Retrieve token
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                if (string.IsNullOrEmpty(tokenValue))
                    return Json(new { success = false, message = "Unauthorized access." });

                // Serialize payload
                string requestBody = JsonConvert.SerializeObject(payload, Formatting.Indented);

                // Make API call
                response = await _apiHelper.PostAsync("ItemCode/GetPriceCostInfo", requestBody, tokenValue);

                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var objDataResponse = JsonConvert.DeserializeObject<ItemPriceCostInfoViewModelData>(response.Data.ToString(),
                        new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All });

                    var result = new DataSourceResult
                    {
                        Data = objDataResponse.Data,
                        Total = objDataResponse.Total
                    };

                    return Json(result);
                }

                // Handle API failure
                return Json(new { success = false, message = "API response error." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - GetPriceCostInfo: {ex}");
                return Json(new { success = false, message = ex.Message });
            }
        }


        public async Task<IActionResult> GetCustomerPriceSheetAsync(
     [DataSourceRequest] DataSourceRequest request,
     Guid ItemCodeId,
     List<CustomerPriceSheetDetailViewModel> CustomerPriceSheet)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {


                // Construct request model
                var searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                };

                var payload = new
                {
                    ItemCodeId,
                    SearchRequest = searchRequest,
                    CustomerPriceSheet
                };

                // Retrieve token
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                if (string.IsNullOrEmpty(tokenValue))
                    return Json(new { success = false, message = "Unauthorized access." });

                // Serialize payload
                string requestBody = JsonConvert.SerializeObject(payload, Formatting.Indented);

                // Make API call
                response = await _apiHelper.PostAsync("ItemCode/GetCustomerPriceSheet", requestBody, tokenValue);

                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var objDataResponse = JsonConvert.DeserializeObject<CustomerPriceSheetDetailViewModelData>(response.Data.ToString(),
                        new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All });

                    var result = new DataSourceResult
                    {
                        Data = objDataResponse.Data,
                        Total = objDataResponse.Total
                    };

                    return Json(result);
                }

                // Handle API failure
                return Json(new { success = false, message = "API response error." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - GetCustomerPriceSheet: {ex}");
                return Json(new { success = false, message = ex.Message });
            }
        }


        //[HttpPost]
        //public IActionResult GetCustomerPriceSheet([DataSourceRequest] DataSourceRequest request, Guid ItemCodeId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
        //        {
        //            request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
        //        };
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);

        //        response = await _apiHelper.PostAsync("ItemCode/GetCustomerPriceSheet?ItemCodeId=" + ItemCodeId, requestBody, tokenValue);
        //        if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            CustomerPriceSheetDetailViewModelData objDataResponse = JsonConvert.DeserializeObject<CustomerPriceSheetDetailViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

        //        _logger.LogError($"ItemCodes - GetCustomerPriceSheet  {ex}");
        //        return Json(response);
        //    }

        //}

        public async Task<IActionResult> CustomerPriceCostDuplicateCheck(Guid id, Guid uOMForCustomerAndVendorId, Guid itemCodeId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/CustomerPriceCostDuplicateCheck?id=" + id + "&uOMForCustomerAndVendorId=" + uOMForCustomerAndVendorId + "&itemCodeId=" + itemCodeId + "&customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                ViewBag.IsAddUpdateText = "Update";
                _logger.LogError($"ItemCodes - Edit  {ex.Message}");
                return Json(response);
            }
        }
        public async Task<IActionResult> ItemPriceConstDuplicateCheck(Guid ItemCodeId, long VendorId, Guid uOMForCustomerAndVendorId, long PriceCostInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/ItemPriceConstDuplicateCheck?ItemCodeId=" + ItemCodeId + "&VendorId=" + VendorId + "&UOMforCustomerAndVendorId=" + uOMForCustomerAndVendorId + "&PriceCostInfoId=" + PriceCostInfoId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                ViewBag.IsAddUpdateText = "Update";
                _logger.LogError($"ItemCodes - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Handles the upload and processing of an Excel file to import ItemCode data.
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
        /// <see cref="ItemCodeListViewModel"/> object. The extracted data is then sent to an API for saving.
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
                    var expectedColumns = new List<string> { "ItemCategory Name", "ItemClass Name", "ItemCode Name", "Item Description", "GLCode Income", "GLName Income", "GLCode Expense", "GLName Expense", "Serial Number", "Stocked Items", "IsCustomerRate", "IsTaxable" }; // Expected column names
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

                            List<ItemCodeListViewModel> custpriceViewModels = new List<ItemCodeListViewModel>();

                            string ICatName = string.Empty;
                            string IClassName = string.Empty;
                            string ICodeName = string.Empty;
                            string ItemDesc = string.Empty;
                            string SerialNum = string.Empty;
                            string StockedItem = string.Empty;
                            string GLCInc = string.Empty;
                            string GLNInc = string.Empty;
                            string GLCExp = string.Empty;
                            string GLNExp = string.Empty;
                            string IsCutst = string.Empty;
                            string IsTax = string.Empty;


                            for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                            {
                                IRow row = sheet.GetRow(rowNo);

                                ICatName = row.GetCell(headerNames["ItemCategory Name"]) != null ? Convert.ToString(row.GetCell(headerNames["ItemCategory Name"])) : null;
                                IClassName = row.GetCell(headerNames["ItemClass Name"]) != null ? Convert.ToString(row.GetCell(headerNames["ItemClass Name"])) : null;
                                ICodeName = row.GetCell(headerNames["ItemCode Name"]) != null ? Convert.ToString(row.GetCell(headerNames["ItemCode Name"])) : null;
                                ItemDesc = row.GetCell(headerNames["Item Description"]) != null ? Convert.ToString(row.GetCell(headerNames["Item Description"])) : null;
                                SerialNum = row.GetCell(headerNames["Serial Number"]) != null ? Convert.ToString(row.GetCell(headerNames["Serial Number"])) : "No";
                                StockedItem = row.GetCell(headerNames["Stocked Items"]) != null ? Convert.ToString(row.GetCell(headerNames["Stocked Items"])) : "No";
                                GLCInc = row.GetCell(headerNames["GLCode Income"]) != null ? Convert.ToString(row.GetCell(headerNames["GLCode Income"])) : null;
                                GLNInc = row.GetCell(headerNames["GLName Income"]) != null ? Convert.ToString(row.GetCell(headerNames["GLName Income"])) : null;
                                GLCExp = row.GetCell(headerNames["GLCode Expense"]) != null ? Convert.ToString(row.GetCell(headerNames["GLCode Expense"])) : null;
                                GLNExp = row.GetCell(headerNames["GLName Expense"]) != null ? Convert.ToString(row.GetCell(headerNames["GLName Expense"])) : null;
                                IsCutst = row.GetCell(headerNames["IsCustomerRate"]) != null ? Convert.ToString(row.GetCell(headerNames["IsCustomerRate"])) : "No";
                                IsTax = row.GetCell(headerNames["IsTaxable"]) != null ? Convert.ToString(row.GetCell(headerNames["IsTaxable"])) : "No";

                                ItemCodeListViewModel ven = new ItemCodeListViewModel();
                                ven.ItemCategoryName = ICatName;
                                ven.ItemClassName = IClassName;
                                ven.ItemCodeName = ICodeName;
                                ven.ItemDescription = ItemDesc;
                                ven.SerialNumber = new CultureInfo("en-US").TextInfo.ToTitleCase(SerialNum);
                                ven.StockedItem = new CultureInfo("en-US").TextInfo.ToTitleCase(StockedItem);
                                ven.GLCodeInc = GLCInc;
                                ven.GLNameInc = GLNInc;
                                ven.GLCodeExp = GLCExp;
                                ven.GLNameExp = GLNExp;
                                ven.CustomerRate = IsCutst;
                                ven.IsTaxable = IsTax;

                                custpriceViewModels.Add(ven);
                            }

                            if (custpriceViewModels.Count() > 0)
                            {

                                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                                string requestBody = JsonConvert.SerializeObject(custpriceViewModels, Formatting.Indented);
                                response = await _apiHelper.PostAsync("ItemCode/ImportExcelSave", requestBody, tokenValue);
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
                _logger.LogError($"ItemCodes - UploadExcel  {ex}");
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
                request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
            };

            string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            response = await _apiHelper.PostAsync("ItemCode/GetAllItemCode", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                ItemCodeListViewModelData objDataResponse = JsonConvert.DeserializeObject<ItemCodeListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("ItemCategory Name", typeof(string));
                dataTable.Columns.Add("ItemClass Name", typeof(string));
                dataTable.Columns.Add("ItemCode Name", typeof(string));
                dataTable.Columns.Add("Item Description", typeof(string));
                dataTable.Columns.Add("GLCode Income", typeof(string));
                dataTable.Columns.Add("GLName Income", typeof(string));
                dataTable.Columns.Add("GLCode Expense", typeof(string));
                dataTable.Columns.Add("GLName Expense", typeof(string));
                dataTable.Columns.Add("Serial Number", typeof(string));
                dataTable.Columns.Add("Stocked Items", typeof(string));
                dataTable.Columns.Add("IsCustomerRate", typeof(string));
                dataTable.Columns.Add("IsTaxable", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[12];
                    values[0] = item.ItemCategoryName;
                    values[1] = item.ItemClassName;
                    values[2] = item.ItemCodeName;
                    values[3] = item.ItemDescription;
                    values[4] = item.GLCodeInc;
                    values[5] = item.GLNameInc;
                    values[6] = item.GLCodeExp;
                    values[7] = item.GLNameExp;
                    values[8] = item.SerialNumber;
                    values[9] = item.StockedItem;
                    values[10] = item.CustomerRate;
                    values[11] = item.IsTaxable;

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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ItemCode.xlsx");
            }
            else
            {
                return null;
            }
        }

        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> AllDelete(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                string requestBody = JsonConvert.SerializeObject(ids, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ItemCode/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"ItemCodes - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

    }
}
