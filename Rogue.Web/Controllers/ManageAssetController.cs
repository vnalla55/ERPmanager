using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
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

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ManageAssetController : Controller
    {
        private readonly ILogger<ItemClassController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ManageAssetController(ILogger<ItemClassController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for managing assets.
        /// </summary>
        /// <returns>
        /// A view with a list of asset statuses and dynamic grid view columns if the data retrieval is successful.
        /// If no data is retrieved or an error occurs, the view is still returned with default or empty values.
        /// </returns>
        /// <remarks>
        /// This method retrieves the list of asset statuses based on the current user's menu permissions and dynamically loads
        /// grid view column configurations for the "ManageAsset" grid.
        /// It uses the user's permissions to filter and display relevant asset status options in the view.
        /// The method also fetches grid column configurations from an API and sets them in the `ViewBag` for use in the view.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation = "No")
        {
            List<EnumModel> enumTypelist = Common.CommonHelper.GetEnumList<AssetStatusEnum>();

            var menuaction = UserSession.MenuPermissions.Where(m => m.MenuItemController.ToLower() == "manageasset" && m.IsAccess == true).ToList();

            List<EnumModel> enumType = new List<EnumModel>();

            foreach (var item in menuaction)
            {
                var typeitem = enumTypelist.Where(x => x.Name.ToLower() == item.MenuItemActionName.ToLower() || (x.Name == "Edit" && item.MenuItemActionName == "Update")).FirstOrDefault();
                if (typeitem != null)
                {
                    EnumModel em = new EnumModel();
                    em.Name = typeitem.Name;
                    em.Value = typeitem.Value;
                    enumType.Add(em);
                }

            }

            ViewBag.AssetStatus = enumType;

            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ManageAsset", tokenValue);
            TempData["IsListLocation"] = isListlocation;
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
        /// Saves or updates the grid column configuration for the "ManageAsset" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved or updated.</param>
        /// <returns>
        /// A JSON result containing the response from the API call. If the list is empty, the response data is set to 0.
        /// If the API call is successful, the response is returned as is. If an error occurs, the error message is logged and the response is returned.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided column list into a JSON format and sends it to an API endpoint for saving or updating the grid column configuration.
        /// It handles empty lists by returning a response with data set to 0, and logs any exceptions that occur during the process.
        /// The grid name is hardcoded as "ManageAsset".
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
                agc.GridName = "ManageAsset";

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
                _logger.LogError($"ManageAsset - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the "ManageAsset" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the response from the API call. If the API call is successful and the response data is not null,
        /// the response is returned as is. If the API call is unsuccessful or the response data is null, the response is still returned.
        /// </returns>
        /// <remarks>
        /// This method sends a request to an API endpoint to fetch the current grid column configuration for the "ManageAsset" grid.
        /// Any exceptions encountered during the process are logged. The response from the API call is returned as JSON.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ManageAsset", tokenValue);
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
                _logger.LogError($"ManageAsset - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of assets based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters used for pagination and sorting.</param>
        /// <param name="SearchText">The search text used to filter the asset list.</param>
        /// <returns>
        /// A JSON result containing a <see cref="DataSourceResult"/> with the asset data and total count if the API call is successful.
        /// If the API call is unsuccessful or the response data is null, a JSON false is returned.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the provided search text and data source request parameters.
        /// It sends this model in a POST request to the API endpoint to retrieve the asset list. Any exceptions encountered
        /// during the process are logged. The result is returned as JSON, either with the asset data and total count or a false value.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllAsset([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("ManageAsset/ManageAssetList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ManageAssetListViewModelData objDataResponse = JsonConvert.DeserializeObject<ManageAssetListViewModelData>(response.Data.ToString());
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

                _logger.LogError($"ManageAsset - GetAllAsset  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves ticket details associated with a specific asset based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters used for pagination and sorting.</param>
        /// <param name="SearchText">The search text used to filter the ticket details list.</param>
        /// <param name="id">The unique identifier of the asset for which ticket details are being retrieved.</param>
        /// <returns>
        /// A JSON result containing a <see cref="DataSourceResult"/> with the ticket details data and total count if the API call is successful.
        /// If the API call is unsuccessful or the response data is null, a JSON false is returned.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the asset ID, search text, and data source request parameters.
        /// It sends this model in a POST request to the API endpoint to retrieve the ticket details associated with the asset.
        /// Any exceptions encountered during the process are logged with an internal server error message. The result is returned
        /// as JSON, either with the ticket details data and total count or a false value.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetTicketDetailsOfAsset([DataSourceRequest] DataSourceRequest request, string SearchText, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    AssignAssetId = id,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ManageAsset/GetTicketDetailsOfAsset", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TicketDetailsOfAssetViewModelData objDataResponse = JsonConvert.DeserializeObject<TicketDetailsOfAssetViewModelData>(response.Data.ToString());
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

                _logger.LogError($"ManageAsset - GetTicketDetailsOfAsset  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and prepares the appropriate view model based on the asset status and provided asset IDs.
        /// </summary>
        /// <param name="assetStatus">The status of the asset which determines which view model to prepare.</param>
        /// <param name="assetIds">A list of unique identifiers for the assets that the view model is associated with.</param>
        /// <returns>
        /// A partial view containing the relevant view model based on the asset status. The view model can be:
        /// - <see cref="CheckOutAssetViewModel"/> for checkout events
        /// - <see cref="CheckInAssetViewModel"/> for check-in events
        /// - <see cref="LostAssetViewModel"/> for lost or missing assets
        /// - <see cref="FoundAssetViewModel"/> for found assets
        /// - <see cref="RepairAssetViewModel"/> for assets in repair
        /// - <see cref="BrokenAssetViewModel"/> for broken assets
        /// - <see cref="DisposeAssetViewModel"/> for assets marked for disposal
        /// - <see cref="SellAssetViewModel"/> for assets marked for sale
        /// - <see cref="LeaseStartAssetViewModel"/> for assets to be leased
        /// - <see cref="LeaseReturnAssetViewModel"/> for assets being returned from lease
        /// - <see cref="LeaseTransferAssetViewModel"/> for assets being transferred
        /// - <see cref="ReserveAssetViewModel"/> for assets being reserved
        /// </returns>
        /// <remarks>
        /// This method determines the appropriate view model based on the asset status. It then retrieves any necessary data
        /// from the API based on the asset status and asset IDs. If the API call is successful, the view model is populated
        /// and returned as a partial view. If the API call fails or no data is found, a default empty view model is returned.
        /// Any exceptions encountered during this process are logged, and the method returns an appropriate partial view
        /// with an empty view model. The view models include properties specific to the asset status and are used to display
        /// relevant forms or information to the user.
        /// </remarks>
        public async Task<IActionResult> GetEventModel(int assetStatus, List<Guid> assetIds)
        {
            if ((int)AssetStatusEnum.Check_Out == assetStatus)
            {
                try
                {
                    ApiResponseModel response = new ApiResponseModel();
                    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                    response = await _apiHelper.GetAsync("ManageAsset/AddCheckOutAsset?assignAssetId=" + assetIds[0], tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                    {
                        CheckOutAssetViewModel checkOutAssetViewModel = JsonConvert.DeserializeObject<CheckOutAssetViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                        checkOutAssetViewModel.CheckOutDate = DateTime.Now;
                        checkOutAssetViewModel.IsCheckedOutToEmployee = true;
                        checkOutAssetViewModel.AssignAssetId = assetIds[0];
                        return PartialView("_CheckOut", checkOutAssetViewModel);
                    }
                    else
                    {
                        return PartialView("_CheckOut", new CheckOutAssetViewModel());
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ManageAsset - GetEventModel  {ex.Message}");
                    return PartialView("_CheckOut", new CheckOutAssetViewModel());
                }
            }
            else if ((int)AssetStatusEnum.Check_In == assetStatus)
            {
                try
                {
                    ApiResponseModel response = new ApiResponseModel();
                    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                    response = await _apiHelper.GetAsync("ManageAsset/AddCheckInAsset?assignAssetId=" + assetIds[0], tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                    {
                        CheckInAssetViewModel checkInAssetViewModel = JsonConvert.DeserializeObject<CheckInAssetViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                        checkInAssetViewModel.CheckInDate = DateTime.Now;
                        checkInAssetViewModel.AssignAssetId = assetIds[0];
                        return PartialView("_CheckIn", checkInAssetViewModel);
                    }
                    else
                    {
                        return PartialView("_CheckIn", new CheckInAssetViewModel());
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ManageAsset - GetEventModel  {ex.Message}");
                    return PartialView("_CheckIn", new CheckInAssetViewModel());
                }
            }
            else if ((int)AssetStatusEnum.Lost_Missing == assetStatus)
            {
                LostAssetViewModel lostAssetViewModel = new LostAssetViewModel
                {
                    LostDate = DateTime.Now.Date,
                    AssignAssetIds = assetIds
                };
                return PartialView("_LostMissingAsset", lostAssetViewModel);
            }
            else if ((int)AssetStatusEnum.Found_Asset == assetStatus)
            {
                FoundAssetViewModel foundAssetViewModel = new FoundAssetViewModel
                {
                    FoundDate = DateTime.Now.Date,
                    AssignAssetIds = assetIds
                };
                return PartialView("_FoundAsset", foundAssetViewModel);
            }
            else if ((int)AssetStatusEnum.Repair_Asset == assetStatus)
            {
                RepairAssetViewModel repairAssetViewModel = new RepairAssetViewModel
                {
                    ScheduleOn = DateTime.Now.Date,
                    CompletedOn = DateTime.Now.Date,
                    AssignAssetIds = assetIds
                };
                return PartialView("_RepairAsset", repairAssetViewModel);
            }
            else if ((int)AssetStatusEnum.Broken_Asset == assetStatus)
            {
                BrokenAssetViewModel brokenAssetViewModel = new BrokenAssetViewModel
                {
                    BrokenOn = DateTime.Now.Date,
                    AssignAssetIds = assetIds
                };
                return PartialView("_BrokenAsset", brokenAssetViewModel);
            }
            else if ((int)AssetStatusEnum.Dispose_Asset == assetStatus)
            {
                try
                {
                    ApiResponseModel response = new ApiResponseModel();
                    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                    response = await _apiHelper.GetAsync("ManageAsset/GetCustomerList", tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                    {
                        List<SelectListItem> CusSelectListItems = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                        DisposeAssetViewModel disposeAssetViewModel = new DisposeAssetViewModel
                        {
                            DisposedOn = DateTime.Now.Date,
                            AssignAssetIds = assetIds,
                            CustomerList = CusSelectListItems
                        };

                        return PartialView("_DisposeAsset", disposeAssetViewModel);
                    }
                    else
                    {
                        return PartialView("_DisposeAsset", new DisposeAssetViewModel());
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ManageAsset - GetEventModel  {ex.Message}");
                    return PartialView("_DisposeAsset", new DisposeAssetViewModel());
                }
            }
            else if ((int)AssetStatusEnum.Sell_Asset == assetStatus)
            {
                try
                {
                    ApiResponseModel response = new ApiResponseModel();
                    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                    response = await _apiHelper.GetAsync("ManageAsset/GetCustomerList", tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                    {
                        List<SelectListItem> CusSelectListItems = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                        SellAssetViewModel sellAssetViewModel = new SellAssetViewModel
                        {
                            SaleDate = DateTime.Now.Date,
                            AssignAssetIds = assetIds,
                            ListOfCustomer = CusSelectListItems
                        };

                        return PartialView("_SellAsset", sellAssetViewModel);
                    }
                    else
                    {
                        ViewBag.IsViewOnly = false;
                        return PartialView("_SellAsset", new DisposeAssetViewModel());
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ManageAsset - GetEventModel  {ex.Message}");
                    ViewBag.IsViewOnly = false;
                    return PartialView("_SellAsset", new DisposeAssetViewModel());
                }
                //return PartialView("_SellAsset");
            }
            else if ((int)AssetStatusEnum.Lease == assetStatus)
            {
                try
                {
                    ApiResponseModel response = new ApiResponseModel();
                    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                    response = await _apiHelper.GetAsync("ManageAsset/GetCustomerList", tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                    {
                        List<SelectListItem> CusSelectListItems = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                        LeaseStartAssetViewModel leaseStartAssetViewModel = new LeaseStartAssetViewModel
                        {
                            LeaseBeginsDate = DateTime.Now.Date,
                            LeaseEndDate = DateTime.Now.Date,
                            AssignAssetIds = assetIds,
                            ListOfCustomer = CusSelectListItems
                        };

                        return PartialView("_LeaseStart", leaseStartAssetViewModel);
                    }
                    else
                    {
                        return PartialView("_LeaseStart", new LeaseStartAssetViewModel());
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ManageAsset - GetEventModel  {ex.Message}");
                    return PartialView("_LeaseStart", new LeaseStartAssetViewModel());
                }
                //return PartialView("_LeaseStart");
            }
            else if ((int)AssetStatusEnum.Lease_Return == assetStatus)
            {
                try
                {
                    ApiResponseModel response = new ApiResponseModel();
                    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                    response = await _apiHelper.GetAsync("ManageAsset/AddLeaseReturnAssetList", tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                    {
                        LeaseReturnAssetViewModel leaseReturnAssetViewModel = JsonConvert.DeserializeObject<LeaseReturnAssetViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                        leaseReturnAssetViewModel.LeaseEndDate = DateTime.Now;
                        leaseReturnAssetViewModel.AssignAssetIds = assetIds;
                        return PartialView("_LeaseReturn", leaseReturnAssetViewModel);
                    }
                    else
                    {
                        ViewBag.IsViewOnly = false;
                        return PartialView("_LeaseReturn", new LeaseReturnAssetViewModel());
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ManageAsset - GetEventModel  {ex.Message}");
                    ViewBag.IsViewOnly = false;
                    return PartialView("_LeaseReturn", new LeaseReturnAssetViewModel());
                }
                //return PartialView("_LeaseReturn");
            }
            else if ((int)AssetStatusEnum.Transfer == assetStatus)
            {
                try
                {
                    ApiResponseModel response = new ApiResponseModel();
                    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                    response = await _apiHelper.GetAsync("ManageAsset/AddLeaseTransferAsset", tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                    {
                        LeaseTransferAssetViewModel leaseTransferAssetViewModel = JsonConvert.DeserializeObject<LeaseTransferAssetViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                        leaseTransferAssetViewModel.LeaseBeginsDate = DateTime.Now;
                        leaseTransferAssetViewModel.LeaseEndDate = DateTime.Now;
                        leaseTransferAssetViewModel.AssignAssetIds = assetIds;
                        return PartialView("_LeaseTransfer", leaseTransferAssetViewModel);
                    }
                    else
                    {
                        ViewBag.IsViewOnly = false;
                        return PartialView("_LeaseTransfer", new LeaseTransferAssetViewModel());
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ManageAsset - GetEventModel  {ex.Message}");
                    ViewBag.IsViewOnly = false;
                    return PartialView("_LeaseTransfer", new LeaseTransferAssetViewModel());
                }
                //return PartialView("_LeaseTransfer");
            }
            else if ((int)AssetStatusEnum.Reserve == assetStatus)
            {
                try
                {
                    ApiResponseModel response = new ApiResponseModel();
                    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                    response = await _apiHelper.GetAsync("ManageAsset/AddReserveAssetList", tokenValue);
                    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                    {
                        ReserveAssetViewModel reserveAssetViewModel = JsonConvert.DeserializeObject<ReserveAssetViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                        reserveAssetViewModel.ReserveBeginsDate = DateTime.Now;
                        reserveAssetViewModel.ReserveEndsDate = DateTime.Now;
                        reserveAssetViewModel.AssignAssetIds = assetIds;
                        return PartialView("_Reserve", reserveAssetViewModel);
                    }
                    else
                    {
                        ViewBag.IsViewOnly = false;
                        return PartialView("_Reserve", new ReserveAssetViewModel());
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ManageAsset - GetEventModel  {ex.Message}");
                    ViewBag.IsViewOnly = false;
                    return PartialView("_Reserve", new ReserveAssetViewModel());
                }
                //return PartialView("_Reserve");
            }
            return null;
        }

        /// <summary>
        /// Saves or updates information related to a lost asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing information about the lost asset to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method takes a <see cref="LostAssetViewModel"/> object, which contains details about the lost asset, and
        /// sends this information to the API endpoint for processing. The API call is performed using the HTTP POST method.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result with the response from the
        /// API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response for debugging purposes.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateLostAsset(LostAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveLostAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates information related to the check-out of an asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing information about the asset to be checked out.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method takes a <see cref="CheckOutAssetViewModel"/> object, which contains details about the asset being
        /// checked out, and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result with the response from the
        /// API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response for debugging purposes.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateCheckOutAsset(CheckOutAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveCheckOutAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdateCheckOutAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates information related to the check-in of an asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing information about the asset to be checked in.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method takes a <see cref="CheckInAssetViewModel"/> object, which contains details about the asset being
        /// checked in, and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result with the response from the
        /// API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response for debugging purposes.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateCheckInAsset(CheckInAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveCheckInAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdateCheckInAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates information related to a found asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing information about the asset that has been found.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method takes a <see cref="FoundAssetViewModel"/> object, which contains details about the asset that has been
        /// found, and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result with the response from the
        /// API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response for debugging purposes.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateFoundAsset(FoundAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveFoundAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates information related to a broken asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing information about the asset that is broken.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method accepts a <see cref="BrokenAssetViewModel"/> object, which holds details about the asset that is
        /// broken, and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result containing the response
        /// from the API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response to aid in debugging.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateBrokenAsset(BrokenAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveBrokenAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdateBrokenAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates information related to a repair asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing information about the asset that is being repaired.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method accepts a <see cref="RepairAssetViewModel"/> object, which holds details about the asset being repaired,
        /// and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result containing the response
        /// from the API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response to aid in debugging.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateRepairAsset(RepairAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveRepairAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdateRepairAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates information related to a disposed asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing information about the asset that is being disposed of.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method accepts a <see cref="DisposeAssetViewModel"/> object, which holds details about the asset being disposed of,
        /// and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result containing the response
        /// from the API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response to aid in debugging.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateDisposeAsset(DisposeAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveDisposeAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdateRepairAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates information related to a sold asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing information about the asset that is being sold.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method accepts a <see cref="SellAssetViewModel"/> object, which holds details about the asset being sold,
        /// and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result containing the response
        /// from the API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response to aid in debugging.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateSellAsset(SellAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveSellAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdateSellAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates the information related to the start of a lease for an asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing details about the asset lease that is starting.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method accepts a <see cref="LeaseStartAssetViewModel"/> object, which holds details about the lease start for an asset,
        /// and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result containing the response
        /// from the API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response to aid in debugging.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateLeaseStartAsset(LeaseStartAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveLeaseStartAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdateLeaseStartAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates the information related to the return of a lease for an asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing details about the asset lease return.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method accepts a <see cref="LeaseReturnAssetViewModel"/> object, which holds details about the lease return for an asset,
        /// and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result containing the response
        /// from the API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response to aid in debugging.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateLeaseReturnAsset(LeaseReturnAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveLeaseReturnAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdateLeaseReturnAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates the reservation details for an asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing details about the asset reservation.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method accepts a <see cref="ReserveAssetViewModel"/> object, which holds details about the reservation of an asset,
        /// and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result containing the response
        /// from the API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response to aid in debugging.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateLeaseReserveAsset(ReserveAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveReserveAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdateLeaseReturnAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates the lease transfer details for an asset based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing details about the lease transfer of the asset.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The response includes:
        /// - A status code indicating success or failure.
        /// - Any additional data or error messages.
        /// </returns>
        /// <remarks>
        /// This method accepts a <see cref="LeaseTransferAssetViewModel"/> object, which holds details about the lease transfer
        /// of an asset, and sends this information to the API endpoint for processing using an HTTP POST request.
        /// 
        /// If the API call is successful and returns valid data, the method returns a JSON result containing the response
        /// from the API. If the API call fails or returns an error, the method returns a JSON result with the failure details.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON result with an internal
        /// server error status. The exception message is included in the response to aid in debugging.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateLeaseTransferAsset(LeaseTransferAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveLeaseTransferAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveOrUpdateLeaseReturnAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customer representatives based on the provided customer ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom to retrieve the representatives.</param>
        /// <returns>
        /// A JSON result containing the list of customer representatives as <see cref="SelectListItem"/> objects.
        /// The response includes:
        /// - A status code indicating success or failure.
        /// - The list of representatives if the request is successful.
        /// </returns>
        /// <remarks>
        /// This method makes an HTTP GET request to the API endpoint to fetch the list of customer representatives
        /// associated with the specified customer ID. The response from the API is expected to be a JSON array of
        /// <see cref="SelectListItem"/> objects.
        /// 
        /// If the API call is successful and returns a valid list of representatives, this list is included in the JSON
        /// response. If the API call fails, the method returns the response received from the API, which may include
        /// an error message or status code.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON response indicating
        /// the failure. The exception message is included in the response for debugging purposes.
        /// </remarks>
        public async Task<IActionResult> CustomerRepDdl(long customerId)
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
                _logger.LogError($"ManageAsset - CustomerRepDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves lease start data, including customer representative and location details, based on the provided customer ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom to retrieve lease start data.</param>
        /// <returns>
        /// A JSON result containing the lease start data as a <see cref="FillCustomerLeaseLocationAndRepresentative"/> object.
        /// The response includes:
        /// - A status code indicating success or failure.
        /// - The lease start data if the request is successful.
        /// </returns>
        /// <remarks>
        /// This method makes an HTTP GET request to the API endpoint to fetch lease start data for the specified customer ID.
        /// The response from the API is expected to be a JSON object of <see cref="FillCustomerLeaseLocationAndRepresentative"/> type.
        /// 
        /// If the API call is successful and returns valid lease start data, this data is included in the JSON response.
        /// If the API call fails, the method returns the response received from the API, which may include an error message or status code.
        /// 
        /// In case of an exception during the process, the method logs the error and returns a JSON response indicating
        /// the failure. The exception message is included in the response for debugging purposes.
        /// </remarks>
        public async Task<IActionResult> CustomerRepAndLeaseDdl(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/AddLeaseStart?CustomerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    FillCustomerLeaseLocationAndRepresentative data = JsonConvert.DeserializeObject<FillCustomerLeaseLocationAndRepresentative>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"ManageAsset - CustomerRepDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and prepares data for editing an asset, including dynamic grid view columns and asset header details.
        /// </summary>
        /// <param name="assetId">The ID of the asset to be edited.</param>
        /// <returns>
        /// A view displaying the edit details of the asset, including dynamic column configurations for various grids.
        /// If successful, returns a view with <see cref="EditAssetHeaderDetailsViewModel"/> containing asset details.
        /// If the request fails or encounters an exception, it returns a JSON response indicating the error.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// 1. Fetches dynamic grid view column configurations for multiple grids using the API. The grids include:
        ///    - ManageAssetDetailGrid
        ///    - ManageAssetDocumentGrid
        ///    - ManageAssetReserveGrid
        ///    - ManageAssetIncomeGrid
        ///    - ManageAssetExpenseGrid
        ///    - ManageAssetHistoryGrid
        /// 
        ///    If the API response is successful, the column details for each grid are stored in ViewBag properties. If the
        ///    response is not successful, the ViewBag properties are set to null.
        /// 
        /// 2. Retrieves the details for the asset header to be edited using the API, based on the provided asset ID.
        ///    If successful, the method deserializes the response into an <see cref="EditAssetHeaderDetailsViewModel"/> object
        ///    and returns the corresponding view.
        /// 
        /// 3. In case of an exception during the process, the method logs the error and returns a JSON response indicating
        ///    the failure. The exception message is included in the response for debugging purposes.
        /// 
        /// This method is decorated with the <see cref="ValidateUserPermission"/> attribute to ensure the user has permission
        /// to perform the update action.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(Guid assetId, string isListlocation = "No",string editFromPage="ManageAsset")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var colresponse = await _apiHelper.GetAsync("Common/GetMultiGridViewColumnDynamic?gridNames=ManageAssetDetailGrid,ManageAssetDocumentGrid,ManageAssetReserveGrid,ManageAssetIncomeGrid,ManageAssetExpenseGrid,ManageAssetHistoryGrid", tokenValue);
                TempData["IsListLocation"] = isListlocation;
                TempData["EditFromPage"] = editFromPage;
                if (colresponse.Code == (int)HttpStatusCode.OK && colresponse.Data != null)
                {
                    List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(colresponse.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    List<GridViewColumnDynamicViewModel> manageAssetDetailGrid = gcdv.Where(p => p.GridName == "ManageAssetDetailGrid").ToList();
                    List<GridViewColumnDynamicViewModel> manageDocumentGrid = gcdv.Where(p => p.GridName == "ManageAssetDocumentGrid").ToList();
                    List<GridViewColumnDynamicViewModel> manageReserveGrid = gcdv.Where(p => p.GridName == "ManageAssetReserveGrid").ToList();
                    List<GridViewColumnDynamicViewModel> manageAssetIncomeGrid = gcdv.Where(p => p.GridName == "ManageAssetIncomeGrid").ToList();
                    List<GridViewColumnDynamicViewModel> manageAssetExpenseGrid = gcdv.Where(p => p.GridName == "ManageAssetExpenseGrid").ToList();
                    List<GridViewColumnDynamicViewModel> manageAssetHistoryGrid = gcdv.Where(p => p.GridName == "ManageAssetHistoryGrid").ToList();
                    ViewBag.columDetails = manageAssetDetailGrid;
                    ViewBag.ColumnDocumentList = manageDocumentGrid;
                    ViewBag.ColumnReservationList = manageReserveGrid;
                    ViewBag.ColumnIncomeList = manageAssetIncomeGrid;
                    ViewBag.ColumnExpenseList = manageAssetExpenseGrid;
                    ViewBag.ColumnAssetHistoryList = manageAssetHistoryGrid;
                }
                else
                {
                    ViewBag.columDetails = null;
                    ViewBag.ColumnDocumentList = null;
                    ViewBag.ColumnReservationList = null;
                    ViewBag.ColumnIncomeList = null;
                    ViewBag.ColumnExpenseList = null;
                    ViewBag.ColumnAssetHistoryList = null;
                }

                response = await _apiHelper.GetAsync("ManageAsset/GetEditAssetHeaderDetails?assignAssetId=" + assetId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EditAssetHeaderDetailsViewModel editAssetHeaderDetailsViewModel = JsonConvert.DeserializeObject<EditAssetHeaderDetailsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(editAssetHeaderDetailsViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"ManageAsset - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Returns a partial view containing the asset details grid.
        /// </summary>
        /// <returns>
        /// A partial view named "_Details" which represents the details grid.
        /// </returns>
        /// <remarks>
        /// This method returns a partial view that can be used to display detailed information related to the asset.
        /// The partial view is expected to be named "_Details" and should be located in the appropriate Views folder.
        /// This method is typically used to load or refresh the details grid asynchronously.
        /// </remarks>
        public IActionResult GetDetailGrd()
        {
            return PartialView("_Details");
        }

        /// <summary>
        /// Returns a partial view containing the reserves grid.
        /// </summary>
        /// <returns>
        /// A partial view named "_Reserves" which represents the reserves grid.
        /// </returns>
        /// <remarks>
        /// This method returns a partial view that displays information related to asset reserves.
        /// The partial view is expected to be named "_Reserves" and should be located in the appropriate Views folder.
        /// This method is used to load or refresh the reserves grid asynchronously.
        /// </remarks>
        public IActionResult GetReservGrd()
        {
            return PartialView("_Reserves");
        }

        /// <summary>
        /// Returns a partial view containing the asset history grid.
        /// </summary>
        /// <returns>
        /// A partial view named "_History" which represents the asset history grid.
        /// </returns>
        /// <remarks>
        /// This method returns a partial view that displays information related to asset history.
        /// The partial view is expected to be named "_History" and should be located in the appropriate Views folder.
        /// This method is used to load or refresh the asset history grid asynchronously.
        /// </remarks>
        public IActionResult GetHistoryGrd()
        {
            return PartialView("_History");
        }

        /// <summary>
        /// Returns a partial view for merging assets.
        /// </summary>
        /// <returns>
        /// A partial view named "_MergeAsset" which is used for the asset merging functionality.
        /// </returns>
        /// <remarks>
        /// This method returns a partial view that provides the user interface for merging assets.
        /// The partial view is expected to be named "_MergeAsset" and should be located in the appropriate Views folder.
        /// This method is used to load or refresh the asset merging interface asynchronously.
        /// </remarks>
        public IActionResult GetMergeAsset()
        {
            return PartialView("_MergeAsset");
        }

        /// <summary>
        /// Retrieves and returns a partial view for adding a reserve asset.
        /// </summary>
        /// <param name="id">The ID of the asset to be reserved.</param>
        /// <returns>
        /// A partial view named "_Reserve" that contains the form for adding a reserve asset. 
        /// If the API call is successful, the view model is populated with data retrieved from the server; otherwise, an empty view model is returned.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to retrieve data necessary for reserving an asset and initializes the `ReserveAssetViewModel` with default values for the reserve dates.
        /// It also adds the provided asset ID to the list of asset IDs in the view model. The method handles exceptions by logging the error and returning an empty `ReserveAssetViewModel` in case of failure.
        /// </remarks>
        public async Task<IActionResult> AddReserve(Guid id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/AddReserveAssetList", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ReserveAssetViewModel reserveAssetViewModel = JsonConvert.DeserializeObject<ReserveAssetViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    reserveAssetViewModel.ReserveBeginsDate = DateTime.Now;
                    reserveAssetViewModel.ReserveEndsDate = DateTime.Now;
                    reserveAssetViewModel.AssignAssetIds.Add(id);
                    return PartialView("_Reserve", reserveAssetViewModel);
                }
                else
                {
                    return PartialView("_Reserve", new ReserveAssetViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAsset - AddReserve  {ex.Message}");
                return PartialView("_Reserve", new ReserveAssetViewModel());
            }

        }

        /// <summary>
        /// Returns a partial view for displaying document-related data associated with an asset.
        /// </summary>
        /// <returns>
        /// A partial view named "_Documents" that contains the grid for displaying asset documents.
        /// </returns>
        /// <remarks>
        /// This method is used to render the document grid view for an asset. The view is provided as a partial view to be included in a larger page or layout.
        /// </remarks>
        public IActionResult GetDocumentGrd()
        {
            return PartialView("_Documents");
        }

        /// <summary>
        /// Returns a partial view for displaying expense-related data associated with an asset.
        /// </summary>
        /// <returns>
        /// A partial view named "_Expense" that contains the grid for displaying asset expenses.
        /// </returns>
        /// <remarks>
        /// This method is used to render the expense grid view for an asset. The view is provided as a partial view to be included in a larger page or layout.
        /// </remarks>
        public IActionResult GetExpenseGrd()
        {
            return PartialView("_Expense");
        }

        /// <summary>
        /// Returns a partial view for displaying income-related data associated with an asset.
        /// </summary>
        /// <returns>
        /// A partial view named "_Income" that contains the grid for displaying asset income.
        /// </returns>
        /// <remarks>
        /// This method is used to render the income grid view for an asset. The view is provided as a partial view to be included in a larger page or layout.
        /// </remarks>
        public IActionResult GetIncomeGrd()
        {
            return PartialView("_Income");
        }

        /// <summary>
        /// Returns a partial view for adding a document associated with a specified asset.
        /// </summary>
        /// <param name="id">The unique identifier of the asset for which the document is to be added.</param>
        /// <returns>
        /// A partial view named "_AddDocument" containing the form for adding a document to the specified asset.
        /// </returns>
        /// <remarks>
        /// This method fetches the necessary data for adding a document, initializes the document view model with the provided asset ID and default dates, and returns the partial view for user interaction.
        /// If the API call fails or returns no data, a new, empty document view model is provided.
        /// </remarks>
        public async Task<IActionResult> AddDocument(Guid id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/AddAssetDocument", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetDocumentViewModel assetDocumentViewModel = JsonConvert.DeserializeObject<AssetDocumentViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    assetDocumentViewModel.AssignAssetId = id;
                    assetDocumentViewModel.StartDate = DateTime.Now;
                    assetDocumentViewModel.ExpirationDate = DateTime.Now;
                    return PartialView("_AddDocument", assetDocumentViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddDocument", new AssetDocumentViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAsset - AddDocument  {ex.Message}");
                return PartialView("_AddDocument", new AssetDocumentViewModel());
            }
        }

        /// <summary>
        /// Returns a partial view for adding an expense associated with a specified asset.
        /// </summary>
        /// <param name="id">The unique identifier of the asset for which the expense is to be added.</param>
        /// <returns>
        /// A partial view named "_AddExpense" containing the form for adding an expense to the specified asset.
        /// </returns>
        /// <remarks>
        /// This method fetches the necessary data for adding an expense, initializes the expense view model with the provided asset ID and default dates, and returns the partial view for user interaction.
        /// If the API call fails or returns no data, a new, empty expense view model is provided.
        /// </remarks>
        public async Task<IActionResult> AddExpense(Guid id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/AddAssetExpense?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetExpenseViewModel assetExpenseViewModel = JsonConvert.DeserializeObject<AssetExpenseViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    assetExpenseViewModel.AssignAssetId = id;
                    assetExpenseViewModel.Source = true;
                    //assetExpenseViewModel.ListOfExpense = Common.CommonHelper.GetEnumLists<AssetExpenseEnum>();
                    assetExpenseViewModel.FrequencyTypes = CommonMethods.GetEnumLst<PayrollEnums.ExpenseFrequencyType>();
                    assetExpenseViewModel.ExpenseDate = DateTime.Now;
                    assetExpenseViewModel.StartDate = DateTime.Now;
                    assetExpenseViewModel.EndDate = DateTime.Now;
                    return PartialView("_AddExpense", assetExpenseViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddExpense", new AssetExpenseViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAsset - AddExpense  {ex.Message}");
                return PartialView("_AddExpense", new AssetExpenseViewModel());
            }
        }

        /// <summary>
        /// Returns a partial view for editing an existing expense associated with a specified expense ID.
        /// </summary>
        /// <param name="expenseId">The unique identifier of the expense to be edited.</param>
        /// <returns>
        /// A partial view named "_AddExpense" populated with the details of the specified expense for editing.
        /// </returns>
        /// <remarks>
        /// This method fetches the data for the specified expense, initializes the expense view model with the retrieved data, and returns the partial view for user interaction.
        /// If the API call fails or returns no data, a new, empty expense view model is provided.
        /// The frequency types for expenses are also populated from the `CommonMethods` utility.
        /// </remarks>
        public async Task<IActionResult> EditExpense(Guid expenseId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/EditAssetExpense?expenseId=" + expenseId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetExpenseViewModel assetExpenseViewModel = JsonConvert.DeserializeObject<AssetExpenseViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //assetExpenseViewModel.ListOfExpense = Common.CommonHelper.GetEnumLists<AssetExpenseEnum>();
                    assetExpenseViewModel.FrequencyTypes = CommonMethods.GetEnumLst<PayrollEnums.ExpenseFrequencyType>();
                    return PartialView("_AddExpense", assetExpenseViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddExpense", new AssetExpenseViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAsset - AddExpense  {ex.Message}");
                return PartialView("_AddExpense", new AssetExpenseViewModel());
            }
        }

        /// <summary>
        /// Saves or updates an asset document by posting the document's details and file to the server.
        /// </summary>
        /// <param name="request">The view model containing the document details and file to be saved or updated.</param>
        /// <returns>
        /// A JSON result containing the response from the server, indicating the success or failure of the operation.
        /// </returns>
        /// <remarks>
        /// This method constructs a `MultipartFormDataContent` object to include the document details and file data.
        /// It uses the `_apiHelper.PostFormDataAsync` method to send the request to the server.
        /// If the API call is successful and returns a valid response, the result is returned as JSON.
        /// Otherwise, an error is logged and the response is returned as JSON.
        /// </remarks>
        public IActionResult SaveOrUpdateDocument(AssetDocumentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                _logger.LogInformation($"StartDate - SaveOrUpdateDocument  {request.StartDate}");
                _logger.LogInformation($"ExpirationDate - SaveOrUpdateDocument  {request.ExpirationDate}");
                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {
                    { new StringContent(Convert.ToString(request.DocumentId)), "DocumentId" },
                    { new StringContent(Convert.ToString(request.AssignAssetId)), "AssignAssetId" },
                    { new StringContent(request.Description==null?"":request.Description.ToString()), "Description" },
                    { new StringContent(Convert.ToString(request.DocumentTypeId)), "DocumentTypeId" },
                    { new StringContent(Convert.ToString(request.StartDate)), "StartDate" },
                    { new StringContent(Convert.ToString(request.ExpirationDate)), "ExpirationDate" },
                    { new StringContent(Convert.ToString(request.File.FileName)), "DisplayName" }
                };

                if (request.File != null)
                {
                    var fileContent = new ByteArrayContent(GetFileBytes(request.File));
                    fileContent.Headers.ContentType =
                        MediaTypeHeaderValue.Parse("multipart/form-data");
                    multiContent.Add(fileContent, "File", request.File.Name);
                    multiContent.Add(new StringContent(""), "FileName");

                }

                response = _apiHelper.PostFormDataAsync(multiContent, "ManageAsset/SaveAssetDocument", tokenValue).Result;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                else
                {
                    _logger.LogError($"ManageAsset - SaveOrUpdateDocument  {response}");
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageAsset - SaveOrUpdateDocument  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates an asset expense by posting the expense details to the server.
        /// </summary>
        /// <param name="request">The view model containing the expense details to be saved or updated.</param>
        /// <returns>
        /// A JSON result containing the response from the server, indicating the success or failure of the operation.
        /// </returns>
        /// <remarks>
        /// This method serializes the `AssetExpenseViewModel` to a JSON string and sends it to the server using the `_apiHelper.PostAsync` method.
        /// If the API call is successful and returns a valid response, the result is returned as JSON.
        /// Otherwise, an error is logged and the response is returned as JSON.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdateExpense(AssetExpenseViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/SaveAssetExpense", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                else
                {
                    _logger.LogError($"ManageAsset - SaveOrUpdateExpense  {response}");
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageAsset - SaveOrUpdateExpense  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset reservations for editing purposes based on the provided search text and asset ID.
        /// </summary>
        /// <param name="request">The data source request parameters, including pagination and sorting information.</param>
        /// <param name="SearchText">The search text used to filter the list of reservations.</param>
        /// <param name="id">The unique identifier of the asset for which the reservations are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a data source result with the list of reservations and total count, or `false` if the retrieval fails.
        /// </returns>
        /// <remarks>
        /// This method creates a search request model including the asset ID and search text. It serializes this model to JSON and sends it to the server using the `_apiHelper.PostAsync` method.
        /// If the API call is successful and returns valid data, it is deserialized and returned as a `DataSourceResult` containing the reservation data and total count.
        /// If the API call fails or returns invalid data, the method returns `false` to indicate the failure.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetEditAssetReservationList([DataSourceRequest] DataSourceRequest request, string SearchText, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    AssignAssetId = id,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ManageAsset/GetEditAssetReservationList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EditAssetReservationListViewModelData objDataResponse = JsonConvert.DeserializeObject<EditAssetReservationListViewModelData>(response.Data.ToString());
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

                _logger.LogError($"ManageAsset - GetEditAssetReservationList  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of asset details for editing purposes based on the provided search text and asset ID.
        /// </summary>
        /// <param name="request">The data source request parameters, including pagination and sorting information.</param>
        /// <param name="SearchText">The search text used to filter the list of asset details.</param>
        /// <param name="id">The unique identifier of the asset for which the details are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a data source result with the list of asset details and total count, or `false` if the retrieval fails.
        /// </returns>
        /// <remarks>
        /// This method creates a search request model including the asset ID and search text. It serializes this model to JSON and sends it to the server using the `_apiHelper.PostAsync` method.
        /// If the API call is successful and returns valid data, it is deserialized and returned as a `DataSourceResult` containing the asset detail data and total count.
        /// If the API call fails or returns invalid data, the method returns `false` to indicate the failure.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetEditAssetDetailList([DataSourceRequest] DataSourceRequest request, string SearchText, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    AssignAssetId = id,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ManageAsset/GetEditAssetDetailList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetDetailViewModelData objDataResponse = JsonConvert.DeserializeObject<AssetDetailViewModelData>(response.Data.ToString());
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

                _logger.LogError($"ManageAsset - GetEditAssetReservationList  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of asset event histories for editing purposes based on the provided search text and asset ID.
        /// </summary>
        /// <param name="request">The data source request parameters, including pagination and sorting information.</param>
        /// <param name="SearchText">The search text used to filter the list of asset event histories.</param>
        /// <param name="id">The unique identifier of the asset for which the event histories are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a data source result with the list of asset event histories and total count, or `false` if the retrieval fails.
        /// </returns>
        /// <remarks>
        /// This method creates a search request model including the asset ID and search text. It serializes this model to JSON and sends it to the server using the `_apiHelper.PostAsync` method.
        /// If the API call is successful and returns valid data, it is deserialized and returned as a `DataSourceResult` containing the asset event history data and total count.
        /// If the API call fails or returns invalid data, the method returns `false` to indicate the failure.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetEditAssetHistoryList([DataSourceRequest] DataSourceRequest request, string SearchText, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    AssignAssetId = id,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ManageAsset/GetEditAssetHistoryList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetEventHistoryViewModelData objDataResponse = JsonConvert.DeserializeObject<AssetEventHistoryViewModelData>(response.Data.ToString());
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

                _logger.LogError($"ManageAsset - GetEditAssetReservationList  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of asset documents for editing purposes based on the provided search text and asset ID.
        /// </summary>
        /// <param name="request">The data source request parameters, including pagination and sorting information.</param>
        /// <param name="SearchText">The search text used to filter the list of asset documents.</param>
        /// <param name="id">The unique identifier of the asset for which the documents are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a data source result with the list of asset event histories and total count, or `false` if the retrieval fails.
        /// </returns>
        /// <remarks>
        /// This method creates a search request model including the asset ID and search text. It serializes this model to JSON and sends it to the server using the `_apiHelper.PostAsync` method.
        /// If the API call is successful and returns valid data, it is deserialized and returned as a `DataSourceResult` containing the asset event history data and total count.
        /// If the API call fails or returns invalid data, the method returns `false` to indicate the failure.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetEditAssetDocumentList([DataSourceRequest] DataSourceRequest request, string SearchText, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    AssignAssetId = id,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ManageAsset/GetEditAssetDocumentList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetDocumentViewModelData objDataResponse = JsonConvert.DeserializeObject<AssetDocumentViewModelData>(response.Data.ToString());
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

                _logger.LogError($"ManageAsset - GetEditAssetDocumentList  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of asset expenses for editing based on the provided search text and asset ID.
        /// </summary>
        /// <param name="request">The data source request parameters used for paging, sorting, and filtering.</param>
        /// <param name="SearchText">The text to search for within the asset expenses. If null or whitespace, no filtering is applied.</param>
        /// <param name="id">The unique identifier of the asset whose expenses are being retrieved.</param>
        /// <returns>
        /// A JSON result containing a data source result with the list of asset event histories and total count, or `false` if the retrieval fails.
        /// </returns>
        /// <remarks>
        /// This method creates a search request model including the asset ID and search text. It serializes this model to JSON and sends it to the server using the `_apiHelper.PostAsync` method.
        /// If the API call is successful and returns valid data, it is deserialized and returned as a `DataSourceResult` containing the asset event history data and total count.
        /// If the API call fails or returns invalid data, the method returns `false` to indicate the failure.
        /// </remarks>
        public async Task<IActionResult> GetEditAssetExpenseList([DataSourceRequest] DataSourceRequest request, string SearchText, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    AssignAssetId = id,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ManageAsset/GetEditAssetExpenseList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetExpenseViewModelData objDataResponse = JsonConvert.DeserializeObject<AssetExpenseViewModelData>(response.Data.ToString());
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

                _logger.LogError($"ManageAsset - GetEditAssetDocumentList  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Downloads a document from the server based on the provided file path.
        /// </summary>
        /// <param name="path">The relative or absolute file path to the document that needs to be downloaded.</param>
        /// <returns>
        /// A file result containing the document's content if the path is valid; otherwise, returns `null`.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method checks if the provided file path is not empty. If valid, it reads the file's bytes from the specified path and returns a `FileResult`
        /// with the document's content, content type, and file name. The content type is determined based on the file's extension.
        /// If the path is empty or an error occurs during file reading, the method returns `null` or a JSON error response, respectively.
        /// The method logs any exceptions that occur during the process.
        /// </remarks>
        public IActionResult DownloadDocument(string path)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!string.IsNullOrEmpty(path))
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(path);
                    return File(bytes, GetContentType(path), Path.GetFileName(path));
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageAsset - DownloadDocument  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates photos associated with an asset.
        /// </summary>
        /// <param name="request">An instance of <see cref="AssetPhotosViewModel"/> containing the asset ID and a list of photos to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. If successful, returns the API response. Otherwise, returns the API response indicating failure.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method creates a multipart form data request to send the asset photos along with the asset ID to the server. If the `AssetPhotoInfos` list is not null
        /// and contains photos, it iterates over the list and adds each photo to the form data. The file content is read into a byte array and added to the form data.
        /// If the API request is successful, the response is returned as a JSON result. If there is an error, the method logs the error and returns a JSON object with the
        /// error message and status code.
        /// </remarks>
        public IActionResult SaveOrUpdatePhotos(AssetPhotosViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {
                    { new StringContent(request.AssignAssetId.ToString()), "AssignAssetId" }
                };

                if (request.AssetPhotoInfos != null && request.AssetPhotoInfos.Count > 0)
                {
                    for (int m = 0; m < request.AssetPhotoInfos.Count; m++)
                    {
                        var fileContent = new ByteArrayContent(GetFileBytes(request.AssetPhotoInfos[m].AssetPhotos));
                        fileContent.Headers.ContentType =
                            MediaTypeHeaderValue.Parse("multipart/form-data");
                        multiContent.Add(fileContent, "AssetPhotoInfos[" + m + "].AssetPhotos", request.AssetPhotoInfos[m].AssetPhotos.Name);
                        multiContent.Add(new StringContent(""), "AssetPhotoInfos[" + m + "].FileName");
                        multiContent.Add(new StringContent(request.AssetPhotoInfos[m].AssetPhotos.FileName.ToString()), "AssetPhotoInfos[" + m + "].DisplayName");
                    }
                }

                response = _apiHelper.PostFormDataAsync(multiContent, "ManageAsset/SaveAssetPhotos", tokenValue).Result;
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
        /// Deletes an asset photo by its ID.
        /// </summary>
        /// <param name="id">The unique identifier of the asset photo to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. If successful, returns the API response indicating success.
        /// Otherwise, returns the API response indicating failure.
        /// In case of an error, returns a JSON object with the error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the server to delete the asset photo with the specified ID. The ID is passed as a query parameter
        /// to the API endpoint. If the API request is successful, the response is returned as a JSON result. If the request fails or if an error occurs,
        /// the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ManageAsset/DeleteAssetPhoto?assetPhotoId=" + id, tokenValue);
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
                _logger.LogError($"ManageAsset - DeleteFile  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an asset document by its ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the asset document to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. If successful, returns the API response indicating success.
        /// Otherwise, returns the API response indicating failure.
        /// In case of an error, returns a JSON object with the error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the server to delete the asset document with the specified ID. The ID is passed as a query parameter
        /// to the API endpoint. If the API request is successful, the response is returned as a JSON result. If the request fails or if an error occurs,
        /// the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ManageAsset/DeleteAssetDocument?documentId=" + Id, tokenValue);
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

                _logger.LogError($"Customer - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an asset expense by its ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the asset expense to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. If successful, returns the API response indicating success.
        /// Otherwise, returns the API response indicating failure.
        /// In case of an error, returns a JSON object with the error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the server to delete the asset expense with the specified ID. The ID is passed as a query parameter
        /// to the API endpoint. If the API request is successful, the response is returned as a JSON result. If the request fails or if an error occurs,
        /// the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> DeleteExpense(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ManageAsset/DeleteExpense?expenseId=" + Id, tokenValue);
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

                _logger.LogError($"Customer - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an asset by its ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the asset to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. If successful, returns the API response indicating success.
        /// Otherwise, returns the API response indicating failure.
        /// In case of an error, returns a JSON object with the error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the server to delete the asset with the specified ID. The ID is passed as a query parameter
        /// to the API endpoint. The method uses the `ValidateUserPermission` attribute to ensure that the user has the necessary permissions
        /// to perform the delete operation. If the API request is successful, the response is returned as a JSON result. If the request fails
        /// or if an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> AssetDelete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ManageAsset/DeleteAsset?id=" + Id, tokenValue);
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

                _logger.LogError($"ManageAsset - AssetDelete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Merges an asset to a parent or child asset based on the provided request data.
        /// </summary>
        /// <param name="request">The model containing the details for merging assets, including IDs and merge type.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the merge operation. If successful, returns the API response indicating success.
        /// Otherwise, returns the API response indicating failure.
        /// In case of an error, returns a JSON object with the error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the server to perform a merge operation on the asset based on the provided `SaveMergeAssetViewModel`.
        /// The request model is serialized to JSON and sent to the API endpoint. The method uses the `PostAsync` method of `_apiHelper` to send the request.
        /// The response from the server is returned as a JSON result. If an error occurs during the process, it is logged, and a JSON object with the error
        /// message and status code is returned.
        /// </remarks>
        public async Task<IActionResult> MergeAssetToParentOrChild(SaveMergeAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/MergeAssetToParentOrChild", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - MergeAssetToParentOrChild  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of merged assets based on the provided search criteria and asset ID.
        /// </summary>
        /// <param name="request">The data source request model for paging, sorting, and filtering the results.</param>
        /// <param name="SearchText">The text to search for in the merged asset list. If null or whitespace, it will be treated as an empty string.</param>
        /// <param name="id">The ID of the asset whose merged assets are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a `DataSourceResult` object with the data and total count of the merged assets.
        /// If the operation is successful and data is available, it returns a JSON object with the list of merged assets and total count.
        /// If the operation fails or no data is found, it returns `false` as a JSON object.
        /// In case of an error, returns a JSON object with the error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the server with a serialized JSON body containing search criteria and asset ID.
        /// The server processes the request and returns a list of merged assets matching the criteria. The response is then deserialized
        /// and returned as a `DataSourceResult` object. If an error occurs, it is logged, and a JSON object with the error message
        /// and internal server error status code is returned.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetEditMergedAssetList([DataSourceRequest] DataSourceRequest request, string SearchText, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    AssignAssetId = id,
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ManageAsset/GetEditMergedAssetList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    MergeAssetViewModelData objDataResponse = JsonConvert.DeserializeObject<MergeAssetViewModelData>(response.Data.ToString());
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

                _logger.LogError($"ManageAsset - GetEditMergedAssetList  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves asset details based on the provided search code and asset ID.
        /// </summary>
        /// <param name="Serchcode">The search code used to find the asset. This is a string that can be used to filter or identify assets.</param>
        /// <param name="id">The unique identifier of the asset to be retrieved.</param>
        /// <returns>
        /// A JSON result containing the response from the server. If the request is successful and data is found, it returns a JSON object
        /// with the asset details. If the request fails, it returns the response object with relevant error information.
        /// In case of an error, it logs the error message and returns the response object with an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server with the search code and asset ID as query parameters. It expects a response containing
        /// details of the asset in a `MergeAssetViewModel`. The response is deserialized and returned. If an error occurs during the request or
        /// while processing the response, an error message is logged, and a JSON object with the error information is returned.
        /// </remarks>
        public async Task<IActionResult> GetAsset(string Serchcode, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/AddMergeAsset?searchText=" + Serchcode + "&id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    MergeAssetViewModel data = JsonConvert.DeserializeObject<MergeAssetViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAsset - GetAsset  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Unlinks an asset from another asset based on the provided asset IDs.
        /// </summary>
        /// <param name="Id">The unique identifier of the asset to be unlinked.</param>
        /// <param name="assetId">The unique identifier of the asset to be removed from the link.</param>
        /// <returns>
        /// A JSON result containing the response from the server. If the unlink operation is successful, it returns a JSON object
        /// with the result of the operation. If the unlink operation fails, it returns the response object with relevant error information.
        /// In case of an error during the unlink process or while handling the response, an internal server error status code is returned
        /// along with the error message in the response object.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the server to unlink one asset from another. It creates an `UnlinkAssetViewModel` object
        /// with the provided asset IDs and serializes it to JSON format. The request is then sent to the server, and the response is handled
        /// accordingly. If an error occurs, the error message is logged, and a JSON object with the error details is returned.
        /// </remarks>
        public async Task<IActionResult> AssetUnlink(Guid Id, Guid assetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UnlinkAssetViewModel unlinkAssetViewModel = new UnlinkAssetViewModel
                {
                    AssignAssetId = Id,
                    EditAssignAssetId = assetId
                };

                string requestBody = JsonConvert.SerializeObject(unlinkAssetViewModel, Formatting.Indented);

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ManageAsset/UnlinkMergedAsset", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - AssetUnlink  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Updates the transaction status of an asset to indicate whether it should be processed as a whole or not.
        /// </summary>
        /// <param name="status">A boolean value indicating the new transaction status of the asset. `true` if the asset should be processed as a whole, otherwise `false`.</param>
        /// <param name="id">The unique identifier of the asset whose transaction status is to be updated.</param>
        /// <returns>
        /// A JSON result containing the response from the server. If the update operation is successful, it returns a JSON object
        /// with the result of the operation. If the update operation fails, it returns the response object with relevant error information.
        /// In case of an error during the update process or while handling the response, an internal server error status code is returned
        /// along with the error message in the response object.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the server to update the transaction status of an asset. It creates an
        /// `UpdateTransactAsAWholeViewModel` object with the provided asset ID and status, and serializes it to JSON format.
        /// The request is then sent to the server, and the response is handled accordingly. If an error occurs, the error message is logged,
        /// and a JSON object with the error details is returned.
        /// </remarks>
        public async Task<IActionResult> TransactStatus(bool status, Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UpdateTransactAsAWholeViewModel updateTransactAsAWholeViewModel = new UpdateTransactAsAWholeViewModel
                {
                    AssignAssetId = id,
                    IsTransactAsAwhole = status
                };
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(updateTransactAsAWholeViewModel, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("ManageAsset/UpdateTransactAsAWhole", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - TransactStatus  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and returns a list of asset numbers related to a specific asset ID for merging purposes.
        /// </summary>
        /// <param name="assetId">The unique identifier of the asset for which the related asset numbers are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing the list of asset numbers associated with the specified asset ID. If the request is successful,
        /// the JSON response will include the list of asset numbers in the `Data` property. If the request fails or encounters an error,
        /// the response will contain relevant error information. In case of an exception, the error message is logged, and the response
        /// object will be returned with an appropriate error status code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the server to fetch the asset numbers related to the specified asset ID. It
        /// deserializes the response data into a `MergeAssetViewModel` object and assigns the list of asset numbers to the `Data`
        /// property of the response. The method handles any errors by logging the exception details and returning a JSON object with
        /// the error information.
        /// </remarks>
        public async Task<IActionResult> FillAsset(Guid assetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/AddMergeAsset?id=" + assetId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    MergeAssetViewModel data = JsonConvert.DeserializeObject<MergeAssetViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    response.Data = data.ListOfAssignAssetNo;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAsset - FillAsset  {ex.Message}");
                return Json(response);
            }
        }

        #region New Asset
        /// <summary>
        /// Displays the view for adding a new asset, initializing the model with default values if available.
        /// </summary>
        /// <returns>
        /// A view containing the model for adding a new asset. If the request is successful and data is returned, the view will
        /// be populated with the `AssignAssetsViewModel` containing default values such as the current service date. If the request
        /// fails or no data is returned, the view will be populated with a new instance of `AssignAssetsViewModel` with default values.
        /// In case of an exception, the view will be populated with a new instance of `AssignAssetsViewModel`, and the error will be logged.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to fetch data for initializing the asset creation form. It deserializes the response into
        /// an `AssignAssetsViewModel` and sets the `PlacedInServiceDate` to the current date. If the API request is unsuccessful or
        /// returns no data, the view is still displayed with an empty `AssignAssetsViewModel`. Any exceptions encountered are logged,
        /// and the view is returned with a new `AssignAssetsViewModel` instance.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddAsset(string isListlocation = "No")
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/AddNewAsset", tokenValue);
                TempData["IsListLocation"] = isListlocation;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssignAssetsViewModel assignAssetsViewModel = JsonConvert.DeserializeObject<AssignAssetsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    assignAssetsViewModel.PlacedInServiceDate = DateTime.Now;
                    return View("AddAsset", assignAssetsViewModel);
                }
                else
                {
                    return View("AddAsset", new AssignAssetsViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAsset - AddAsset  {ex.Message}");
                return PartialView("AssignAssets", new AssignAssetsViewModel());
            }
        }

        /// <summary>
        /// Retrieves item codes based on the specified asset category and returns the data in JSON format.
        /// </summary>
        /// <param name="assetCategoryId">The unique identifier of the asset category for which item codes are to be retrieved.</param>
        /// <returns>
        /// A JSON response containing the item codes associated with the specified asset category. If the request is successful and
        /// data is available, the response will include an `AssetCategoryByItemCodeViewModel` with the relevant item codes. If the request
        /// fails or no data is found, the response will reflect the failure or lack of data. In case of an exception, the method logs the error
        /// and returns a JSON response with the exception details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to fetch item codes related to a given asset category by its ID. It deserializes the response into
        /// an `AssetCategoryByItemCodeViewModel`. If the API request is unsuccessful or returns no data, the response will still be returned
        /// as-is. Any exceptions encountered are logged, and the method returns a JSON response reflecting the exception details.
        /// </remarks>
        public async Task<IActionResult> FillItemCode(Guid assetCategoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/GetItemClassByAssetCategoryId?assetCategoryId=" + assetCategoryId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    AssetCategoryByItemCodeViewModel data = JsonConvert.DeserializeObject<AssetCategoryByItemCodeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"ManageAsset - FillItemCode  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the assignment of assets to a specified location or user.
        /// </summary>
        /// <param name="request">An instance of <see cref="AssignAssetsViewModel"/> containing details about the asset assignment, including any necessary metadata.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. If successful, returns the API response. Otherwise, returns the API response indicating failure.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method serializes the <paramref name="request"/> object to a JSON string and sends it as the body of a POST request to the server. The `IsFromNewAsset` property
        /// of the request is set to `true` before sending the request. If the API request is successful, the response is returned as a JSON result. If an exception occurs, 
        /// the method logs the error and returns a JSON object with the error message and an internal server error status code.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SaveAssignAssets(AssignAssetsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                request.IsFromNewAsset = true;
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PurchaseOrder/SaveAssignAssets", requestBody, tokenValue);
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

                _logger.LogError($"ManageAsset - SaveAssignAssets  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of an asset for editing purposes.
        /// </summary>
        /// <param name="assetId">The unique identifier of the asset whose details are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing the asset details for editing. If successful, returns the details as an <see cref="EditAssetHeaderDetailsViewModel"/>. 
        /// If the API request is unsuccessful or the asset details cannot be retrieved, returns <c>null</c>.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the details of the asset identified by <paramref name="assetId"/>.
        /// The response data is deserialized into an instance of <see cref="EditAssetHeaderDetailsViewModel"/>. If the API request is successful and
        /// the data is not null, the details are returned as a JSON result. If there is an error during the process, the method logs the error and
        /// returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetDetails(Guid assetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/GetEditAssetHeaderDetails?assignAssetId=" + assetId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EditAssetHeaderDetailsViewModel editAssetHeaderDetailsViewModel = JsonConvert.DeserializeObject<EditAssetHeaderDetailsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(editAssetHeaderDetailsViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"ManageAsset - Edit  {ex.Message}");
                return Json(response);
            }
        }

        #endregion
        /// <summary>
        /// Converts the content of an <see cref="IFormFile"/> to a byte array.
        /// </summary>
        /// <param name="file">The <see cref="IFormFile"/> instance representing the file whose content is to be converted to a byte array.</param>
        /// <returns>
        /// A byte array containing the content of the provided file.
        /// </returns>
        private byte[] GetFileBytes(IFormFile file)
        {
            Stream sr = file.OpenReadStream();
            BinaryReader br = new BinaryReader(sr);
            return br.ReadBytes((Int32)sr.Length);
        }

        /// <summary>
        /// Determines the MIME type (content type) for a given file path based on its file extension.
        /// </summary>
        /// <param name="path">The file path or name used to determine the MIME type.</param>
        /// <returns>
        /// A string representing the MIME type of the file. If the MIME type cannot be determined, returns "application/octet-stream" as a default content type.
        /// </returns>
        /// <remarks>
        /// This method uses the <see cref="FileExtensionContentTypeProvider"/> to map the file extension of the given <paramref name="path"/> to a MIME type.
        /// If the provider cannot determine the MIME type for the specified file extension, the method defaults to "application/octet-stream".
        /// This ensures that a valid content type is always returned for files, even if the extension is unknown or not recognized.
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
        /// Retrieves a list of enumeration values for <see cref="AssetStatusEnum"/>.
        /// </summary>
        /// <returns>
        /// A list of <see cref="EnumModel"/> objects representing the enumeration values for <see cref="AssetStatusEnum"/>.
        /// </returns>
        /// <remarks>
        /// This method calls a helper function <see cref="Common.CommonHelper.GetEnumList{TEnum}"/> to get a list of enumeration values for the specified enum type.
        /// In this case, it retrieves the enumeration values for <see cref="AssetStatusEnum"/> and returns them as a list of <see cref="EnumModel"/> objects.
        /// This can be used for filtering or displaying enumeration options in the application.
        /// </remarks>
        public List<EnumModel> TypeFilter()
        {
            List<EnumModel> enumType = Common.CommonHelper.GetEnumList<AssetStatusEnum>();
            return enumType;
        }

        #region Filter DropDown
        /// <summary>
        /// Retrieves a list of asset IDs for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset IDs for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset IDs for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If there is an error during the process, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetIdsListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetIdsListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetIdsListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset item descriptions for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset item descriptions for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset item descriptions for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If there is an error during the process, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAseetItemDescriptionListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAseetItemDescriptionListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAseetItemDescriptionListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset brands for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset brands for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset brands for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If there is an error during the process, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetBrandListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetBrandListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetBrandListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of sources for asset purchases for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the sources of asset purchases for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of sources where assets were purchased from, for filtering purposes. 
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetPurchasedFromListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetPurchasedFromListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetPurchasedFromListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset models for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset models for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset models for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetModelListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetModelListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetModelListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset serial numbers for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset serial numbers for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset serial numbers for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetSerialListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetSerialListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetSerialListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset branch locations for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset branch locations for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset branch locations for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetBranchLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetBranchLocationListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetBranchLocationListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset locations for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset locations for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset locations for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetLocationListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetLocationListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset categories for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset categories for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset categories for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetCategoryListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetCategoryListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetCategoryListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset departments for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset departments for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset departments for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetDepartmentListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetDepartmentListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetDepartmentListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of users or entities to whom assets are assigned, for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the users or entities assigned to assets. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of users or entities assigned to assets for filtering. 
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetAssignedToListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetAssignedToListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetAssignedToListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset statuses for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset statuses for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset statuses for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetStatusListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetStatusListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetStatusListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset relationships for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset relationships for filtering. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of asset relationships for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetRelationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetRelationListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetRelationListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of entities or individuals to whom assets are leased, for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the entities or individuals to whom assets are leased. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of entities or individuals to whom assets are leased for filtering. 
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetLeaseToListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetLeaseToListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetLeaseToListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customer locations associated with assets for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing customer locations. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of customer locations for filtering. The response data is deserialized into a list of 
        /// <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, the list is returned as a JSON result. 
        /// If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetCustomerLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetCustomerLocationListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetCustomerLocationListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of users or entities who created assets for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing users or entities who created assets. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch a list of users or entities who created assets for filtering. 
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with the error message and status code.
        /// </remarks>
        public async Task<IActionResult> ManageAssetCreatedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ManageAssetCreatedByListFilter", tokenValue);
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
                _logger.LogError($"ManageAsset - ManageAssetCreatedByListFilter  {ex.Message}");
                return Json(response);
            }
        }
        /// <summary>
        /// Retrieves a list of status options for a specific asset based on its ID, to be used in detail tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which status options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the available status options for the asset. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch status options for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> GetDetailTabStatusFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/DetailTabStatusFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - GetDetailTabStatusFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customer options for a specific asset based on its ID, to be used in detail tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which customer options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the available customer options for the asset. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch customer options for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> GetDetailTabCustomerFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/DetailTabCustomerFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - GetDetailTabCustomerFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customer representatives for a specific asset based on its ID, to be used in detail tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which customer representative options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the available customer representatives for the asset. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch customer representatives for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> GetDetailTabCustomerRepresenatativeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/DetailTabCustomerRepresenatativeFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - DetailTabCustomerRepresenatativeFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of branch locations for a specific asset based on its ID, to be used in detail tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which branch location options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the available branch locations for the asset. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch branch locations for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> GetDetailTabBranchLocationFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/DetailTabBranchLocationFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - GetDetailTabBranchLocationFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset locations for a specific asset based on its ID, to be used in detail tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which location options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the available asset locations for the asset. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch asset locations for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> GetDetailTabAssetLocationFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/DetailTabAssetLocationFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - DetailTabAssetLocationFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of assigned personnel for a specific asset based on its ID, to be used in detail tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which assigned personnel options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the personnel assigned to the asset. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of personnel assigned to the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> GetDetailTabAssignedToFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/DetailTabAssignedToFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - GetDetailTabAssignedToFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of file types available for a specific asset document based on its ID, to be used in the document tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which document file type options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the file types available for the asset's documents. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of document file types available for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> DocumentTabFileTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/DocumentTabFileTypeFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - DocumentTabFileTypeFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of file names available for a specific asset document based on its ID, to be used in the document tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which document file name options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the file names available for the asset's documents. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of document file names available for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> DocumentTabFileNameFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/DocumentTabFileNameFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - DocumentTabFileNameFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of document types available for a specific asset document based on its ID, to be used in the document tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which document type options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the document types available for the asset's documents. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of document types available for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> DocumentTabDocumentTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/DocumentTabDocumentTypeFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - DocumentTabDocumentTypeFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of users who added documents to a specific asset, based on its ID, to be used in the document tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which document added-by options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the users who added documents to the asset. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of users who added documents to the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> DocumentTabAddedByFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/DocumentTabAddedByFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - DocumentTabAddedByFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of reserve types for a specific asset, identified by its ID, to be used in the reserve tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which reserve type options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the reserve types available for the specified asset. 
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of reserve types for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> ReserveTabReserveTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/ReserveTabReserveTypeFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - ReserveTabReserveTypeFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customers for a specific asset, identified by its ID, to be used in the reserve tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which customer options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the customers associated with the specified asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of customers for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> ReserveTabCustomerFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/ReserveTabCustomerFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - ReserveTabCustomerFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customer representatives for a specific asset, identified by its ID, to be used in the reserve tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which customer representative options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the customer representatives associated with the specified asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of customer representatives for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> ReserveTabCustomerRepresentativeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/ReserveTabCustomerRepresentativeFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - ReserveTabCustomerRepresentativeFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of branch locations associated with a specific asset, identified by its ID, to be used in the reserve tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which branch location options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the branch locations associated with the specified asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of branch locations for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> ReserveTabBranchLocationFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/ReserveTabBranchLocationFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - ReserveTabBranchLocationFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset locations associated with a specific asset, identified by its ID, to be used in the reserve tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which asset location options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset locations associated with the specified asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of asset locations for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> ReserveTabAssetLocationFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/ReserveTabAssetLocationFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - ReserveTabAssetLocationFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of users or entities to whom the asset is assigned, identified by its ID, to be used in the reserve tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which assignment options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the users or entities to whom the asset can be assigned.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of users or entities assigned to the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> ReserveTabAssignedToFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/ReserveTabAssignedToFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - ReserveTabAssignedToFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of expense types for the asset identified by its ID to be used in the expense tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which expense types are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the expense types associated with the asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of expense types for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> ExpenseTabExpenseTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/ExpenseTabExpenseTypeFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - ExpenseTabExpenseTypeFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of vendor names for the asset identified by its ID to be used in the expense tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which vendor names are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the vendor names associated with the asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of vendor names for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> ExpenseTabVendorNameFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/ExpenseTabVendorNameFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - ExpenseTabVendorNameFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of expense sources for the asset identified by its ID to be used in the expense tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which expense sources are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the expense sources associated with the asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of expense sources for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> ExpenseTabSourceFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/ExpenseTabSourceFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - ExpenseTabSourceFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of events for the asset identified by its ID to be used in the history tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which events are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the events associated with the asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of events for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> HistoryTabEventFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/HistoryTabEventFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - HistoryTabEventFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of assigned personnel for the asset identified by its ID to be used in the history tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which assigned personnel are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the personnel assigned to the asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of assigned personnel for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> HistoryTabAssignedToFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/HistoryTabAssignedToFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - HistoryTabAssignedToFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset locations for the asset identified by its ID to be used in the history tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which asset locations are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the asset locations for the asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of asset locations for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> HistoryTabAssetLocationFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/HistoryTabAssetLocationFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - HistoryTabAssetLocationFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of status options for the asset identified by its ID to be used in the history tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which status options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the status options for the asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of status options for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> HistoryTabStatusFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/HistoryTabStatusFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - HistoryTabStatusFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of action-by options for the asset identified by its ID to be used in the history tab filtering.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which action-by options are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the action-by options for the asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of action-by options for the asset identified by <paramref name="assignAssetId"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> HistoryTabActionByFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/HistoryTabActionByFilter?assignAssetId=" + assignAssetId, tokenValue);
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
                _logger.LogError($"ManageAsset - HistoryTabActionByFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of filter options for the income tab based on the asset ID and field name.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset for which filter options are to be retrieved.</param>
        /// <param name="fieldName">The name of the field for which the filter options are being requested.</param>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the filter options for the specified field of the asset.
        /// If the API request is unsuccessful or the data is null, the response from the API is returned as a JSON result.
        /// In case of an error, returns a JSON object with an error message and an internal server error status code.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the server to fetch the list of filter options for the income tab based on <paramref name="assignAssetId"/> and <paramref name="fieldName"/>.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If the API request is successful and the data is not null, 
        /// the list is returned as a JSON result. If an error occurs, the method logs the error and returns a JSON object with a standard error message and status code.
        /// </remarks>
        public async Task<IActionResult> IncomeTabFilter(Guid assignAssetId,string fieldName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ManageAsset/IncomeTabFilter?assignAssetId=" + assignAssetId+"&fieldName="+ fieldName, tokenValue);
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
                _logger.LogError($"ManageAsset - IncomeTabFilter  {ex}");
                return Json(response);
            }
        }


        #endregion

        public async Task<IActionResult> ChangeApprovedStatus(List<Guid> alIdS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = alIdS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ManageAsset/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? "Approved" : status == 3 ? "Rejected" : "Pending";

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal != null && jtAmodal.Count > 0)
                    {
                        // Handling the case of single JobTicket
                        if (jtAmodal.Count == 1)
                        {
                            response.Code = jtAmodal.FirstOrDefault().Code;
                            response.Message = jtAmodal.FirstOrDefault().Message;
                            return Json(response);
                        }
                        else
                        {
                            // Handling multiple JobTickets
                            if (jtAmodal.All(r => r.Status == 1)) // All approved
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.OK;
                                response.Message = $"Asset(s): {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"Asset(s): {ApprovedName} status change failed. Reason: {jtAmodal.FirstOrDefault().Message}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Some approved, some failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Asset(s): {ApprovedName} status changed to {statusText} successfully. And Asset(s): {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Asset(s): {FailedName} status change failed.";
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
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"AssetLocation - ChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }

        }
    }
}
