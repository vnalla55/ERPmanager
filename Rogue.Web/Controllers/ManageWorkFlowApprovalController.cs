using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System;
using Microsoft.Extensions.Logging;
using Rogue.Web.Models;
using Kendo.Mvc.UI;
using System.Linq;
using Microsoft.CodeAnalysis;
using Rogue.Common.DBModels;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ManageWorkFlowApprovalController : Controller
    {
        private readonly ILogger<ManageWorkFlowApprovalController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public ManageWorkFlowApprovalController(ILogger<ManageWorkFlowApprovalController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=WorkFlowApprovalList", tokenValue);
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
        /// Retrieves a list of Work Flow Approval List based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request which includes sorting, filtering, and paging information.</param>
        /// <param name="SearchText">The search text used to filter the purchase orders. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing the Work Flow Approval data and total count if the operation is successful; otherwise, returns a JSON response indicating failure.
        /// <br>If an exception occurs, it will log the error and return the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetWorkFlowApprovalList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("WorkFlowApproval/GetWorkFlowApprovalList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    WorkFlowApprovalListViewModelData objDataResponse = JsonConvert.DeserializeObject<WorkFlowApprovalListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"ManageWorkFlowApproval - GetWorkFlowApprovalList  {ex.Message}");
                return Json(response);
            }
        }



        /// <summary>
        /// Displays the view for creating a new approval.
        /// </summary>
        /// <param name="location">The location to redirect or use within the view (default is "Index").</param>
        /// <returns>
        /// A <see cref="ViewResult"/> representing the view for creating a approval.
        /// <br/>If the API call to get the approval data is successful and data is available, the view will be populated with the <see cref="ProjectViewModel"/> data.
        /// <br/>If the API call fails or an exception occurs, an empty <see cref="ProjectViewModel"/> is returned to the view. 
        /// <br/>In case of an exception, an error is logged, and an empty <see cref="ProjectViewModel"/> is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Add" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> CreateApproval(string location = "Index")
        {
            TempData["location"] = location;
            List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
            ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("WorkFlowApproval/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    WorkFlowApprovalRequestViewModel wfapprovalViewModel = JsonConvert.DeserializeObject<WorkFlowApprovalRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(wfapprovalViewModel);
                }
                else
                {
                    return View(new WorkFlowApprovalRequestViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageWorkFlowApproval - CreateApproval  {ex.Message}");
                return View(new WorkFlowApprovalRequestViewModel());
            }
        }

        /// <summary>
        /// Displays the view for creating a new approval.
        /// </summary>
        /// <param name="location">The location to redirect or use within the view (default is "Index").</param>
        /// <returns>
        /// A <see cref="ViewResult"/> representing the view for creating a approval.
        /// <br/>If the API call to get the approval data is successful and data is available, the view will be populated with the <see cref="ProjectViewModel"/> data.
        /// <br/>If the API call fails or an exception occurs, an empty <see cref="ProjectViewModel"/> is returned to the view. 
        /// <br/>In case of an exception, an error is logged, and an empty <see cref="ProjectViewModel"/> is returned.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Add" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> EditApproval(int id, string location = "Index")
        {
            TempData["location"] = location;
            List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
            ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("WorkFlowApproval/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    WorkFlowApprovalRequestViewModel wfapprovalViewModel = JsonConvert.DeserializeObject<WorkFlowApprovalRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("CreateApproval", wfapprovalViewModel);
                }
                else
                {
                    return View("CreateApproval", new WorkFlowApprovalRequestViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageWorkFlowApproval - EditApproval  {ex.Message}");
                return View("CreateApproval", new WorkFlowApprovalRequestViewModel());
            }
        }

        /// <summary>
        /// Deletes the Work Flow Approval based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier for the Work Flow Approval to be deleted.</param>
        /// <returns>
        /// A JsonResult containing the API response after attempting to delete the Work Flow Approval. 
        /// <br/>If an exception occurs, it will log the error and return a JsonResult with an internal server error message.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Delete" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("WorkFlowApproval/Delete?id=" + id, tokenValue);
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

                _logger.LogError($"ManageWorkFlowApproval - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of Approval Type for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of Approval Type as <see cref="SelectListItem"/> objects if the API call is successful.
        /// If the API call fails or no data is returned, the response will reflect this status.
        /// In case of an exception, the method returns a JSON response with status code 500 (Internal Server Error) and logs the error details.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> ApprovalTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("WorkFlowApproval/ApprovalTypeFilter", tokenValue);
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
                _logger.LogError($"ManageWorkFlowApproval - ApprovalTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        [HttpGet]
        public IActionResult LevelFilter()
        {
            List<SelectListItem> levels = new List<SelectListItem>
            {
                new SelectListItem { Text = "1", Value = "1" },
                new SelectListItem { Text = "2", Value = "2" },
                new SelectListItem { Text = "3", Value = "3" }
            };
            return Json(levels);
        }



        /// <summary>
        /// Retrieves data for Approval Criteria a approval type based on the provided approvaltypeId.
        /// </summary>
        /// <param name="approvaltypeId">The ID of the approval type to be bind.</param>
        /// <returns>
        /// A view displaying the approval criteria data for binding.<br />
        /// In case of an exception, the error is logged, and a JSON response with an internal server error is returned.
        /// </returns>
        /// <remarks>
        /// This method fetches the role data from the API for the specified approvaltype ID.<br />
        /// If the API response is successful and contains data, it is deserialized into a `RoleModel` and passed to the view for editing.<br />
        /// If the Approval Criteria data cannot be retrieved or an error occurs, the method returns a JSON response with the error details.<br />
        /// Exceptions are caught, logged, and an internal server error response is returned.<br />
        /// </remarks>
        public async Task<IActionResult> ApprovalCriteria(string approvaltypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("WorkFlowApproval/ApprovalCriteriaById?typeId=" + approvaltypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ApprovalCriteriaViewModel acViewModel = JsonConvert.DeserializeObject<ApprovalCriteriaViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    ViewBag.IsAddUpdateText = "Update";

                    //return PartialView("_ApprovalCriteria", acViewModel);
                    return Json(acViewModel);
                }
                //return PartialView("_ApprovalCriteria", new ApprovalCriteriaViewModel());
                return Json(null);

            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageWorkFlowApproval - ApprovalCriteria  {ex.Message}");
                //return View(new ApprovalCriteriaViewModel());
                return Json(null);


            }
        }


        /// <summary>
        /// Saves or updates a work flow approval request based on the provided <see cref="WorkFlowApprovalRequestViewModel"/>.
        /// </summary>
        /// <param name="request">The <see cref="WorkFlowApprovalRequestViewModel"/> containing the work flow approval request details to save or update.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> representing the outcome of the save or update operation.
        /// <br/>If the API call is successful and data is available, the response message is stored in <see cref="TempData"/> and returned.
        /// <br/>If the API call fails, the response message is still stored in <see cref="TempData"/> and returned.
        /// <br/>In case of an exception, the response is set to an internal server error, an error message is logged, and the response is returned.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdate(WorkFlowApprovalRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("WorkFlowApproval/Save", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TempData["Message"] = response.Message;
                    return Json(response);
                }
                else
                {
                    TempData["Message"] = response.Message;
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ManageWorkFlowApproval - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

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
                response = await _apiHelper.GetAsync("WorkFlowApproval/FillBranchMappingData?branchLocationId=" + branchLocationId, tokenValue);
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
                _logger.LogError($"ManageWorkFlowApproval - GetBranchMappingData  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves deparmenets mapping data based on the specified deparmenets ID.
        /// </summary>
        /// <param name="deptIds">The ID of the deparmenets for which the mapping data is to be retrieved.</param>
        /// <returns>A JSON response containing the branch mapping data for the specified deparmenets ID.
        /// If the request is successful, it returns the raw JSON response from the API endpoint.
        /// If the response code indicates failure, it returns the JSON response with the failure details.</returns>
        /// <remarks>
        /// This method processes a GET request to fetch branch mapping data for a given deparmenets ID.
        /// It constructs a request to the "JobTicket/FillBranchMappingData" API endpoint with the deparmenets ID as a query parameter.
        /// If the response code indicates success (HTTP 200 OK), it returns the raw JSON response from the API endpoint.
        /// If an error occurs during the API call, the method logs the exception and returns the JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> GetDeparmtnetsUsersData(List<Guid> deptIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (deptIds == null && deptIds.Count <= 0)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    return Json(response);
                }
                string depts = string.Join(",", deptIds);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("WorkFlowApproval/FillDepartmentUsersData?deptIds=" + depts, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    WorkFlowApprovalRequestViewModel wfapprovalViewModel = JsonConvert.DeserializeObject<WorkFlowApprovalRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (wfapprovalViewModel.WorkFlowExemptedUsersMappingViewModels != null && wfapprovalViewModel.WorkFlowExemptedUsersMappingViewModels.Count > 0)
                    {
                        return PartialView("_DepartmentUsersAdd", wfapprovalViewModel.WorkFlowExemptedUsersMappingViewModels);
                    }
                }
                return PartialView("_AddCustomer", new List<WorkFlowExemptedUsersMappingViewModel>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageWorkFlowApproval - GetBranchMappingData  {ex.Message}");
                return PartialView("_AddCustomer", new List<WorkFlowExemptedUsersMappingViewModel>());
            }
        }

        /// <summary>
        /// Retrieves customer data based on the specified customer ID and lease location ID.
        /// </summary>
        /// <param name="custId">The ID of the customer whose data is to be retrieved.</param>
        /// <param name="leaseLocId">The ID of the lease location associated with the customer.</param>
        /// <returns>A JSON result containing the customer data or an error response. The response will include status codes and messages indicating the success or failure of the data retrieval.</returns>
        /// <remarks>
        /// This method sends a GET request to the server to retrieve customer data. It constructs the request URL using the provided `custId` and `leaseLocId` parameters. Upon receiving
        /// the response, it checks if the response code indicates success (HTTP 200 OK). If successful, it returns the customer data in JSON format. If the response indicates failure or
        /// if an exception occurs, it logs the error and returns a JSON response with an internal server error status. The method is designed to handle potential errors by catching
        /// exceptions and providing appropriate feedback.
        /// </remarks>
        public async Task<IActionResult> GetAfeNumber(List<long> custId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string custs = string.Join(",", custId);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("WorkFlowApproval/GetCustomerData?customerId=" + custs, tokenValue);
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

                _logger.LogError($"ManageWorkFlowApproval - GetAfeNumber  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> FillProjectBidClassDdl(List<Guid> projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string projid = string.Join(",", projectId);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("WorkFlowApproval/FillBidClass?projectId=" + projid, tokenValue);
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
                _logger.LogError($"JobTicket - FillProjectBidClassDdl  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> FillProjectBidItemDdl(List<Guid> projectId, List<Guid> projectBidClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string projid = string.Join(",", projectId);
                string probcjid = string.Join(",", projectBidClassId);

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("WorkFlowApproval/FillBidItem?projectId=" + projid + "&bidClassId=" + probcjid, tokenValue);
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
                _logger.LogError($"JobTicket - FillProjectBidItemDdl  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> FillProject(List<long> custId, List<string> type)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string cids = string.Join(",", custId);
                string types = string.Join(",", type);

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("WorkFlowApproval/FillCustomerProjects?custId=" + cids + "&type=" + types, tokenValue);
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
                _logger.LogError($"JobTicket - FillProjectBidClassDdl  {ex.Message}");
                return Json(response);
            }
        }
    }
}
