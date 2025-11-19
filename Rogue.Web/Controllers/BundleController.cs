using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using System.Net;
using System.Security.Claims;
using System;
using Microsoft.Extensions.Logging;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using Rogue.Common.Helper;
using Rogue.Common.Enums;
using System.Collections.Generic;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class BundleController : Controller
    {
        private readonly ILogger<BundleController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public BundleController(ILogger<BundleController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the view for managing bundles with dynamic grid columns.
        /// </summary>
        /// <returns>
        /// A view displaying the bundles with dynamically retrieved grid columns.
        /// If the operation is successful, the view will be populated with the grid columns for "bundle".
        /// If the response code is not OK or the data is null, the view will be provided with no grid column data.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch the grid view column configuration from the "Common/GetGridViewColumnDynamic" API endpoint,
        /// specifically for the grid name "Bundle".
        /// In case of an issue with the API request, the method sets the ViewBag property "CloumnList" to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Bundle", tokenValue);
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
        /// Retrieves a list of bundles based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request model used for pagination and sorting.</param>
        /// <param name="SearchText">The text used for filtering the results.</param>
        /// <returns>
        /// A JSON response containing the filtered list of bundles and total count.
        /// If the operation fails or there is an error, the response contains the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the "Bundle/GetAllBundle" API endpoint with a serialized search request model.
        /// The search text is trimmed and used to filter the results. In case of an exception, the method logs the error and returns a JSON response indicating the failure.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllBundle([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Bundle/GetAllBundle", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BundleListViewModelData objDataResponse = JsonConvert.DeserializeObject<BundleListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Bundle - GetAllBundle  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and returns the details of an item for a given vendor and displays them in a partial view.
        /// </summary>
        /// <returns>
        /// A partial view containing the item details based on given vendor.
        /// <br>If an exception occurs, it is logged and the exception is rethrown, resulting in an internal server error.
        /// </returns>
        public IActionResult AddBundleDetail()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                BundleItemMappingViewModel model = new BundleItemMappingViewModel();
                return PartialView("_AddBundleItemDetails", model);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Bundle - AddBundleDetail  {ex}");
                throw;
            }
        }


        /// <summary>
        /// Initializes the creation of a bundle.
        /// </summary>
        /// <param name="isListlocation">A string parameter indicating the location to redirect. This value is stored in TempData for use in the view.</param>
        /// <returns>
        [ValidateUserPermission("Add")]
        public IActionResult AddBundle(string isListlocation)
        {
            TempData["IsListLocation"] = isListlocation;
            BundleViewModel model = new BundleViewModel()
            {
                ListOfItemType=CommonMethods.GetEnumLists<BundleItemTypeEnum>()
            };
            return View(model);
        }

        /// <summary>
        /// Saves or updates a bundle.
        /// </summary>
        /// <param name="request">
        /// A <see cref="BundleViewModel"/> object containing the data to be saved or updated.
        /// </param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation.
        /// If the operation is successful, the response will contain the relevant data.
        /// If the operation fails, an error message will be included in the response.
        /// </returns>
        /// <remarks>
        /// This method serializes the <paramref name="request"/> object to a JSON string and sends it as a POST request to the "Bundle/Save" API endpoint.
        /// The method retrieves the authentication token from the current user's claims and includes it in the API request.
        /// If the API response is successful and contains data, it returns the response as JSON. Otherwise, it logs the error and returns the response with an internal server error code.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(BundleViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Bundle/Save", requestBody, tokenValue);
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

                _logger.LogError($"Bundle - SaveOrUpdate  {ex}");
                return Json(response);
            }
        }



        /// <summary>
        /// Edits an existing field ticket billing type.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the field ticket billing type to be edited.
        /// </param>
        /// <returns>
        /// If the operation is successful, returns a view populated with the data of the field ticket billing type to be edited.
        /// If the operation fails, logs the error and returns a JSON response with an internal server error code.
        /// </returns>
        /// <remarks>
        /// This method retrieves the field ticket billing type data from the API by sending a GET request to the "FieldTicketBillingType/Edit" endpoint with the provided <paramref name="billingid"/>.
        /// The method retrieves the authentication token from the current user's claims and includes it in the API request.
        /// If the API response is successful and contains data, the method deserializes the data into a <see cref="FieldTicketBillingTypeViewModel"/> object and returns the "AddFieldTicketBillingTypes" view populated with this data.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(Guid id, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ViewBag.IsDetailView = false;
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bundle/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BundleViewModel model = JsonConvert.DeserializeObject<BundleViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("AddBundle", model);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Bundle - Edit  {ex}");
                return Json(response);
            }

        }

        /// <summary>
        /// Renders the detail view of a specified bundle.
        /// </summary>
        /// <param name="id">The ID of the Bundle to view.</param>
        /// <returns>Returns the detail view of the specified field ticket billing type.</returns>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bundle/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    BundleViewModel bundleViewModel = JsonConvert.DeserializeObject<BundleViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(bundleViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Bundle - DetailView  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a specified bundle.
        /// </summary>
        /// <param name="id">
        /// A string representing the ID of the bundle to be deleted.
        /// </param>
        /// <returns>
        /// A JSON response indicating the success or failure of the delete operation.
        /// If the operation is successful, the response will contain the relevant data.
        /// If the operation fails, an internal server error code and message will be included in the response.
        /// </returns>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> DeleteBundle(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("Bundle/Delete?id=" + id, tokenValue);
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

                _logger.LogError($"Bundle - DeleteBundle  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of items based on the specified search term and pagination parameters.
        /// </summary>
        /// <param name="searchTerm">The term to search for items. Defaults to an empty string if not provided.</param>
        /// <param name="page">The page number for pagination. Defaults to 1.</param>
        /// <param name="pageSize">The number of items per page for pagination. Defaults to 25.</param>
        /// <returns>A JSON result containing the paginated list of items.
        /// <br>If an error occurs, exception details are logged, and an error response is returned.</br>
        /// </returns>
        public async Task<IActionResult> GetItems(string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bundle/GetItems?searchTerm=" + searchTerm + "&page=" + page + "&pageSize=" + pageSize, tokenValue);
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
                _logger.LogError($"Bundle - GetItems  {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
               
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of bundle name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of bundle names as select list items.
        /// If the operation is successful, the response will include the bundle names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of bundle names from the "Bundle/BundleNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> BundleNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bundle/BundleNameFilter", tokenValue);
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
                _logger.LogError($"Bundle - BundleNameFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of sku for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of sku as select list items.
        /// If the operation is successful, the response will include the sku for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of sku from the "Bundle/BundleSkuFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> BundleSkuFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Bundle/BundleSkuFilter", tokenValue);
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
                _logger.LogError($"Bundle - BundleSkuFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects an bundle based on the provided status and reason.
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
        public async Task<IActionResult> ChangeApprovedStatus(List<Guid> bidS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = bidS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Bundle/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        response.Message = $"Bundle(s): {ApprovedName} status changed to {statusText} successfully.";
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Bundle(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Bundle(s): {ApprovedName} status changed to {statusText} successfully. " +
                                               $"Bundle(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Bundle(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Bundle(s): {ApprovedName} status changed to {statusText} successfully.";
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
                _logger.LogError($"Bundle - BundleApproveReject  {ex.Message}");
                return Json(response);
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
                response = await _apiHelper.PostAsync("Bundle/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"Bundle - AllDelete  {ex.Message}");
                return Json(response);
            }
        }
    }
}
