using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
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
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class UserController : Controller
    {
        private readonly ILogger<UserController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IWebHostEnvironment _env;

        public UserController(ILogger<UserController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IWebHostEnvironment env)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _env = env;
        }

        /// <summary>
        /// Displays the index view for the current controller, with grid view columns dynamically loaded based on the specified grid name.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> that renders the User Management view.
        /// <br/>On successful data retrieval:
        /// <list type="bullet">
        /// <item><description>Populates <see cref="ViewBag.CloumnList"/> with dynamic grid column configurations.</description></item>
        /// <item><description>Populates <see cref="ViewBag.Roles"/> with a list of roles.</description></item>
        /// </list>
        /// <br/>If data retrieval fails:
        /// <list type="bullet">
        /// <item><description><see cref="ViewBag.CloumnList"/> is set to null if grid column data retrieval fails.</description></item>
        /// <item><description><see cref="ViewBag.Roles"/> is set to an empty list if role data retrieval fails.</description></item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// Requires the user to have "View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("View")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                var responseGrid = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=UserManagement", tokenValue);
                if (responseGrid.Code == (int)HttpStatusCode.OK && responseGrid.Data != null)
                {
                    List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(responseGrid.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    ViewBag.CloumnList = gcdv;
                }
                else
                {
                    ViewBag.CloumnList = null;
                }

                response = await _apiHelper.GetAsync("User/FillRolesForListing", tokenValue);
                var listofrole = new List<SelectListItem>();
                if (TempData["Message"] != null)
                    ViewBag.Message = (string)TempData["Message"];
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserListModel userListModel = new UserListModel();
                    listofrole = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString());
                    ViewBag.Roles = listofrole;
                    return View("Index", userListModel);
                }
                else
                {
                    UserListModel userListModel = new UserListModel();
                    ViewBag.Roles = listofrole;
                    userListModel.UserModels = new List<UserModel>();
                    return View("Index", userListModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"User - Index  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Saves the dynamic grid column configuration for the "UserManagement" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved.</param>
        /// <returns>
        /// A JSON result containing the status of the save operation. 
        /// <br/>If the column list is empty, returns a response with data set to 0.
        /// <br/>On successful save, returns the API response with an HTTP status of OK.
        /// <br/>If an exception occurs, logs the error and returns the response.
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
                agc.GridName = "UserManagement";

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
                _logger.LogError($"User - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the "UserManagement" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the dynamic grid columns or an error message. 
        /// <br/>On successful retrieval, returns the grid column configuration with an HTTP status of OK.
        /// <br/>If the retrieval fails, returns the response as-is.
        /// <br/>If an exception occurs, logs the error and returns the response.
        /// </returns>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=UserManagement", tokenValue);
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
                _logger.LogError($"User - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of all users based on the specified search criteria and role ID.
        /// </summary>
        /// <param name="request">The data source request containing paging, sorting, and filtering information.</param>
        /// <param name="SearchText">The text to search for within user data. If null or empty, no search text is applied.</param>
        /// <param name="roleId">The role ID to filter users by. Defaults to 0 if not specified.</param>
        /// <returns>
        /// A JSON result containing a data source result with the list of users and the total count. 
        /// If the operation fails, returns a JSON response indicating the failure.
        /// If an exception occurs, logs the error and returns the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllUsers([DataSourceRequest] DataSourceRequest request, string SearchText, long roleId = 0)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    roleId = roleId
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("User/GetAllUsers", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserModelData userListModel = JsonConvert.DeserializeObject<UserModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    List<UserModel> objDataResponse = userListModel.Data;
                    var result = new DataSourceResult() { Data = objDataResponse, Total = userListModel.Total };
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

                _logger.LogError($"User - GetAllUsers  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the user addition page, initializing a new user model for the view.
        /// </summary>
        /// <returns>
        /// Renders the Add view for creating a new user. 
        /// The view is populated with a user model, either fetched from an API or initialized with default values.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to an API endpoint to fetch the details required for adding a new user.
        /// Requires a valid user token obtained from the claims in the current user’s identity.
        /// If an exception occurs, logs the error and returns the response.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            // using HttpClient client = new HttpClient(); //for mocking commenting this line
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            response = await _apiHelper.GetAsync("User/Add", tokenValue);

            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                var userModel = JsonConvert.DeserializeObject<UserModel>(response.Data.ToString());
                userModel.IsShowSaveButton = true;
                ViewBag.IsAddUpdateText = "Save";
                ViewBag.IsViewOnly = false;
                return View("Add", userModel);
            }
            else
            {
                UserModel userModel = new UserModel
                {
                    IsShowSaveButton = true
                };
                ViewBag.IsAddUpdateText = "Save";
                ViewBag.IsViewOnly = false;
                return View("Add", userModel);
            }
        }


        /// <summary>
        /// Loads the view for adding a new user, including necessary model data and configurations.
        /// </summary>
        /// <returns>
        /// A partial view for adding new user with a populated <see cref="UserModel"/>. 
        /// <br/>On successful data retrieval:
        /// <list type="bullet">
        /// <item><description>Initializes several <see cref="UserPTOVacationViewModel"/> instances with PTO, vacation, and sick leave pay rules.</description></item>
        /// <item><description>Populates item and customer lists as dropdown options.</description></item>
        /// <item><description>Sets flags to display the save button and sets the view mode to "Add" (not view-only).</description></item>
        /// </list>
        /// <br/>If the data retrieval fails:
        /// <list type="bullet">
        /// <item><description>Initializes a basic <see cref="UserModel"/> with default settings.</description></item>
        /// <item><description>Ensures the view is prepared to display in "Add" mode.</description></item>
        /// </list>
        /// <br/>If an exception occurs, it will log the error and return the response.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Add" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add")]
        [HttpGet]
        public async Task<IActionResult> AddUser(string location = "user", long branchId = 0)
        {
            //TempData["location"] = "user";
            TempData["location"] = location;
            TempData["BranchId"] = branchId;
            using HttpClient client = new HttpClient(); //for mocking commenting this line
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            response = await _apiHelper.GetAsync($"User/Add?branchId={branchId}", tokenValue);
            TempData["BranchName"] = response.Data.BranchName;

            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                //UserCommissionBonusViewModel userCommission = new UserCommissionBonusViewModel();
                //userCommission.CommissionFreqTypes = CommonMethods.GetEnumLst<PayrollEnums.CommitionFrequency>();
                //userCommission.PayFreqTypes = CommonMethods.GetEnumLst<PayrollEnums.PayFrequencyType>();

                //userCommission.Flag = 1;

                //UserCommissionBonusViewModel userBonus = new UserCommissionBonusViewModel();
                //userBonus.CommissionFreqTypes = CommonMethods.GetEnumLst<PayrollEnums.CommitionFrequency>();
                //userBonus.PayFreqTypes = CommonMethods.GetEnumLst<PayrollEnums.PayFrequencyType>();
                //userBonus.Flag = 2;

                UserPTOVacationViewModel userPTO = new UserPTOVacationViewModel();
                userPTO.PayRuleTypes = CommonMethods.GetEnumLst<PayrollEnums.PTOVacationPayRule>();
                userPTO.PayType = (int)PayrollEnums.PayType.PTOPay;

                UserPTOVacationViewModel userVacation = new UserPTOVacationViewModel();
                userVacation.PayRuleTypes = CommonMethods.GetEnumLst<PayrollEnums.PTOVacationPayRule>();
                userVacation.PayType = (int)PayrollEnums.PayType.VacationPay;

                UserPTOVacationViewModel userSickLeave = new UserPTOVacationViewModel();
                userSickLeave.PayRuleTypes = CommonMethods.GetEnumLst<PayrollEnums.PTOVacationPayRule>();
                userSickLeave.PayType = (int)PayrollEnums.PayType.SickLeavePay;

                var userModel = JsonConvert.DeserializeObject<UserModel>(response.Data.ToString());
                //userModel.PayFrequencyTypes = CommonMethods.GetEnumLst<PayrollEnums.PayFrequencyType>();
                //userModel.StartWeekDayList = CommonMethods.GetEnumLst<PayrollEnums.WeekDay>();

                List<SelectListItem> items = new SelectList(userModel.ListOfItem, "Value", "Text").ToList();
                items.Insert(0, new SelectListItem("All", "-1"));

                List<SelectListItem> cust = new SelectList(userModel.ListOfCustomer, "Value", "Text").ToList();
                cust.Insert(0, new SelectListItem("All", "-1"));

                //userCommission.ListOfItem = items;
                //userBonus.ListOfItem = items;
                //userCommission.ListOfCustomer = cust;
                //userBonus.ListOfCustomer = cust;

                //userModel.UserCommissionBonusModel.Add(userCommission);
                //userModel.UserCommissionBonusModel.Add(userBonus);

                userModel.UserPTOVacationModel.Add(userPTO);
                userModel.UserPTOVacationModel.Add(userVacation);
                userModel.UserPTOVacationModel.Add(userSickLeave);
                //userModel.EffectiveDate = DateTime.Now;


                userModel.IsShowSaveButton = true;
                ViewBag.IsAddUpdateText = "Save";
                ViewBag.IsViewOnly = false;
                return View("AddUser", userModel);
            }
            else
            {
                UserModel userModel = new UserModel
                {
                    IsShowSaveButton = true
                };
                ViewBag.IsAddUpdateText = "Save";
                ViewBag.IsViewOnly = false;
                return View("AddUser", userModel);
            }
        }

        [ValidateUserPermission("Add")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                ViewBag.IsAddUpdateText = "Save";
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/AddUser", tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var userModel = JsonConvert.DeserializeObject<UserViewModel>(response.Data.ToString());
                    return View(userModel);
                }
                else
                {
                    return View(new UserViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController - Create  {ex}");
                return View(new UserViewModel());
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
                response = await _apiHelper.GetAsync("User/FillBranchMappingData?branchLocationId=" + branchLocationId, tokenValue);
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


        /// <summary>
        /// Saves or updates a user record based on the provided UserModel request.
        /// </summary>
        /// <param name="request">The UserModel object containing user details and role mappings.</param>
        /// <returns>
        /// JSON response indicating the success or failure of the operation.
        /// </returns>
        //[HttpPost]
        //public IActionResult SaveOrUpdate(UserModel request)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        List<UserRoleMappingViewModel> roleMappings = new List<UserRoleMappingViewModel>();
        //        foreach (var roleId in request.userRoles)
        //        {
        //            UserRoleMappingViewModel userRoleMapping = new UserRoleMappingViewModel
        //            {
        //                RoleId = Convert.ToInt64(roleId)
        //            };
        //            roleMappings.Add(userRoleMapping);
        //        }
        //        request.UserRoleMappings = roleMappings;

        //        ////foreach (var cbItem in request.UserCommissionBonusModel)
        //        ////{
        //        ////    if (request.IsCommission == true)
        //        ////    { cbItem.Flag = 1; }
        //        ////    else if (request.IsBonus == true)
        //        ////    { cbItem.Flag = 2; }
        //        ////    else
        //        ////    { cbItem.Flag = 0; }
        //        ////}

        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

        //        string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
        //        response = await _apiHelper.PostAsync("User/Save", requestBody, tokenValue);
        //        if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            //_notyf.Success(response.Message);
        //            if (request.ID == Guid.Empty)
        //                TempData["Message"] = response.Message;
        //            else
        //                TempData["Message"] = "";
        //            return Json(response);
        //        }
        //        else
        //        {
        //            //_notyf.Error(response.Message);
        //            if (request.ID == Guid.Empty)
        //                TempData["Message"] = response.Message;
        //            else
        //                TempData["Message"] = "";
        //            return Json(response);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = ex.Message;

        //        _logger.LogError($"UserController - SaveOrUpdate  {ex.Message}");
        //        return Json(response);
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> SaveOrUpdate(UserModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                // PATCH: Ensure BranchLocationId gets set even if model binding fails
                if (request.BranchLocationId == 0 && long.TryParse(Request.Form["BranchLocationId"], out var parsedBranchId))
                {
                    request.BranchLocationId = parsedBranchId;
                    _logger.LogInformation("BranchLocationId manually set from Request.Form: " + parsedBranchId);
                }

                // CASE 1: Assigning employees to a branch directly
                if ((request.ID == Guid.Empty || string.IsNullOrEmpty(request.EmailId)) &&
                    request.SelectedEmployeeIds != null &&
                    request.SelectedEmployeeIds.Any() &&
                    request.BranchLocationId > 0)
                {
                    var assignRequest = new
                    {
                        BranchId = request.BranchLocationId,
                        EmployeeIds = request.SelectedEmployeeIds
                    };

                    string assignPayload = JsonConvert.SerializeObject(assignRequest);
                    _logger.LogInformation("Calling AssignEmployeesToBranch with payload: " + assignPayload);

                    var assignResponse = await _apiHelper.PostAsync("BranchLocation/AssignEmployeesToBranch", assignPayload, tokenValue);

                    TempData["Message"] = assignResponse.Message;
                    return Json(assignResponse);
                }

                // CASE 2: Full User Save + optional employee assignment
                if (request.userRoles != null)
                {
                    request.UserRoleMappings = request.userRoles
                        .Select(roleId => new UserRoleMappingViewModel
                        {
                            RoleId = Convert.ToInt64(roleId)
                        }).ToList();
                }

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("User/Save", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK)
                {
                    // Optional Assign
                    if (request.SelectedEmployeeIds != null && request.SelectedEmployeeIds.Any() && request.BranchLocationId > 0)
                    {
                        var assignRequest = new
                        {
                            BranchId = request.BranchLocationId,
                            EmployeeIds = request.SelectedEmployeeIds
                        };

                        string assignPayload = JsonConvert.SerializeObject(assignRequest);
                        var assignResponse = await _apiHelper.PostAsync("BranchLocation/AssignEmployeesToBranch", assignPayload, tokenValue);

                        if (assignResponse.Code != (int)HttpStatusCode.OK)
                        {
                            _logger.LogWarning("AssignEmployeesToBranch failed: " + assignResponse.Message);
                        }
                    }

                    TempData["Message"] = request.ID == Guid.Empty ? response.Message : "";
                    return Json(response);
                }
                else
                {
                    TempData["Message"] = request.ID == Guid.Empty ? response.Message : "";
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"UserController - SaveOrUpdate exception: {ex.Message}", ex);
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates a user record based on the provided UserModel request.
        /// </summary>
        /// <param name="request">The UserModel object containing user details and role mappings.</param>
        /// <returns>
        /// JSON response indicating the success or failure of the operation.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate(UserViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<UserRoleMappingViewModel> roleMappings = new List<UserRoleMappingViewModel>();
                foreach (var roleId in request.userRoles)
                {
                    UserRoleMappingViewModel userRoleMapping = new UserRoleMappingViewModel
                    {
                        RoleId = Convert.ToInt64(roleId)
                    };
                    roleMappings.Add(userRoleMapping);
                }
                request.UserRoleMappings = roleMappings;

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("User/CreateOrUpdate", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    //_notyf.Success(response.Message);
                    if (request.ID == Guid.Empty)
                        TempData["Message"] = response.Message;
                    else
                        TempData["Message"] = "";
                    return Json(response);
                }
                else
                {
                    //_notyf.Error(response.Message);
                    if (request.ID == Guid.Empty)
                        TempData["Message"] = response.Message;
                    else
                        TempData["Message"] = "";
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"UserController - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the user details for editing based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user to be edited.</param>
        /// <param name="IsShowPer">A flag indicating whether to show certain permissions. Defaults to false.</param>
        /// <param name="location">redirect purpose. Defaults to user.</param>
        /// <param name="branchId">redirect purpose back redirect to branch users page. Defaults to 0.</param>
        /// <returns>
        /// An IActionResult that renders the view for editing the user. If the user details are successfully retrieved,
        /// the view is populated with the user data. Otherwise, an empty user model is passed to the view.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        [HttpGet]
        public async Task<IActionResult> Edit(string Id, bool IsShowPer = false, string location = "user", long branchId = 0)
        {
            try
            {
                TempData["BranchId"] = branchId;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/Edit?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserModel userModel = JsonConvert.DeserializeObject<UserModel>(response.Data.ToString());
                    foreach (var selectedroleIdValue in userModel.userRoles)
                    {
                        foreach (var item in userModel.Roles)
                        {
                            if (selectedroleIdValue == item.Value)
                                item.Selected = true;
                        }
                    }
                    //userModel.PayFrequencyTypes = CommonMethods.GetEnumLst<PayrollEnums.PayFrequencyType>();
                    ////userModel.StartWeekDayList = CommonMethods.GetEnumLst<PayrollEnums.WeekDay>();
                    ////if (userModel.EffectiveDate == null || userModel.EffectiveDate == DateTime.MinValue)
                    ////{
                    ////    userModel.EffectiveDate = DateTime.Now.Date;
                    ////}

                    userModel.IsShowSaveButton = true;
                    ViewBag.IsAddUpdateText = "Update";
                    ViewBag.IsShowPer = IsShowPer;
                    TempData["location"] = location;

                    return View("AddUser", userModel);
                }
                else
                {
                    return View("AddUser", new UserModel());
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves and displays the user details for editing based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user to be edited.</param>
        /// <param name="IsShowPer">A flag indicating whether to show certain permissions. Defaults to false.</param>
        /// <param name="location">redirect purpose. Defaults to user.</param>
        /// <param name="branchId">redirect purpose back redirect to branch users page. Defaults to 0.</param>
        /// <returns>
        /// An IActionResult that renders the view for editing the user. If the user details are successfully retrieved,
        /// the view is populated with the user data. Otherwise, an empty user model is passed to the view.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        [HttpGet]
        public async Task<IActionResult> EditUser(string Id, bool IsShowPer = false, string location = "user", long branchId = 0)
        {
            try
            {
                TempData["BranchId"] = branchId;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/EditUser?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserViewModel userModel = JsonConvert.DeserializeObject<UserViewModel>(response.Data.ToString());
                    foreach (var selectedroleIdValue in userModel.userRoles)
                    {
                        foreach (var item in userModel.Roles)
                        {
                            if (selectedroleIdValue == item.Value)
                                item.Selected = true;
                        }
                    }
                    ViewBag.IsAddUpdateText = "Update";
                    ViewBag.IsShowPer = IsShowPer;
                    TempData["location"] = location;

                    return View("Create", userModel);
                }
                else
                {
                    return View("Create", new UserViewModel());
                }
            }
            catch (Exception)
            {
                return View("Create", new UserViewModel());
            }
        }

        /// <summary>
        /// Retrieves and displays the user details for viewing based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user whose details are to be viewed.</param>
        /// <param name="IsShowPer">A flag indicating whether to show certain permissions. Defaults to false.</param>
        /// <param name="location">redirect purpose. Defaults to user.</param>
        /// <param name="branchId">redirect purpose back redirect to branch users page. Defaults to 0.</param>
        /// <returns>
        /// An IActionResult that renders the view for displaying the user details. If the user details are successfully retrieved,
        /// the view is populated with the user data. Otherwise, an empty user model is passed to the view.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "DetailView" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        [HttpGet]
        public async Task<IActionResult> Views(string Id, bool IsShowPer = false, string location = "user", long branchId = 0)
        {
            try
            {
                TempData["BranchId"] = branchId;
                TempData["location"] = location;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/EditUser?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserViewModel userModel = JsonConvert.DeserializeObject<UserViewModel>(response.Data.ToString());
                    foreach (var selectedroleIdValue in userModel.userRoles)
                    {
                        foreach (var item in userModel.Roles)
                        {
                            if (selectedroleIdValue == item.Value)
                                item.Selected = true;
                        }
                    }
                    ViewBag.IsAddUpdateText = "Create";
                    ViewBag.IsShowPer = IsShowPer;
                    return View("DetailView", userModel);
                }
                else
                {
                    return View("DetailView", new UserViewModel());
                }
            }
            catch (Exception)
            {
                return View("DetailView", new UserViewModel());
            }
        }


        /// <summary>
        /// Processes and adds a certificate for a user, converting the uploaded file to a base64-encoded string.
        /// </summary>
        /// <param name="model">The UserCertificateMapping model.</param>
        /// <returns>
        /// A PartialViewResult that renders the _AddCertificate partial view, populated with the user certificate mapping data.
        /// </returns>
        public IActionResult AddCertificate(UserCertificateMappingViewModel model)
        {
            UserCertificateMappingViewModel userCertificateMappingVM = new UserCertificateMappingViewModel
            {
                ExpirationDate = model.ExpirationDate,
                FileName = model.CertificateFile.FileName
            };
            if (model.CertificateFile.Length > 0)
            {
                using var ms = new MemoryStream();
                model.CertificateFile.CopyTo(ms);
                var fileBytes = ms.ToArray();
                string base64 = Convert.ToBase64String(fileBytes);
                userCertificateMappingVM.ImageBase64 = base64;
            }
            return PartialView("_AddCertificate", userCertificateMappingVM);
        }

        /// <summary>
        /// Deletes a user based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user to be deleted.</param>
        /// <returns>
        /// A JsonResult containing the response from the deletion operation. If successful, returns the response data.
        /// In case of failure, returns the response with appropriate error information.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "Delete" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("User/Delete?Id=" + Id, tokenValue);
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

                _logger.LogError($"UserController - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of status values, excluding a specific status (Delete) , and returns it as JSON.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of status values represented by <see cref="EnumModel"/> objects. 
        /// The status with value 3 (Delete) is excluded from the list.
        /// </returns>
        [HttpGet]
        public IActionResult UserStatusFilter()
        {
            List<EnumModel> enumJobPayType = ((StatusEnum[])Enum.GetValues(typeof(StatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != 3).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// This is used for Approval or rejection decision for a user driver based on the provided status and reason.
        /// </summary>
        /// <param name="id">The unique identifier of the user driver to be approved or rejected.</param>
        /// <param name="status">The approval status to set. Typically, this would be a value indicating approval or rejection.</param>
        /// <param name="reason">An optional reason for rejection if the status indicates rejection. Defaults to an empty string.</param>
        /// <returns>
        /// A JsonResult containing the response from the approval or rejection operation. If successful, it returns the response data; 
        /// otherwise, it returns the response with error information.
        /// <br/>If an exception occurs, it will log the error and return the response.
        /// </returns>
        public async Task<IActionResult> UserDriverApproveReject(List<Guid> uidS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = uidS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("User/ChangeDriverApprovedStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        response.Message = $"User(s): {ApprovedName} status changed to {statusText} successfully.";
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"User(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"User(s): {ApprovedName} status changed to {statusText} successfully. " +
                                               $"User(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"User(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"User(s): {ApprovedName} status changed to {statusText} successfully.";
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
        /// Retrieves and displays document details for adding or editing based on the provided user and certificate mapping information.
        /// </summary>
        /// <param name="userCertificate">The view model containing user ID and certificate mapping information for document processing.</param>
        /// <returns>
        /// A PartialViewResult rendering the _AddDocument partial view, populated with the document details. 
        /// If the certificate mapping ID is valid, it fetches existing data; otherwise, it initializes a new document view model.
        /// </returns>
        /// <exception cref="Exception">Logs and rethrows any exception that occurs during the execution of the method.</exception>
        public async Task<IActionResult> AddDocument(UserCertificateMappingViewModel userCertificate)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/AddEditDocument?userId=" + userCertificate.UserId + "&certificateMappingId=" + userCertificate.CertificateMappingId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserCertificateMappingViewModel userCertificates = JsonConvert.DeserializeObject<UserCertificateMappingViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (userCertificates.CertificateMappingId != Guid.Empty)
                    {
                        return PartialView("_AddDocument", userCertificates);

                    }
                    else
                    {
                        userCertificate.SubmittedDate = DateTime.Now;
                        userCertificate.ListOfDocumentType = userCertificates.ListOfDocumentType;
                        return PartialView("_AddDocument", userCertificate);
                    }
                }
                return PartialView("_AddDocument", new UserCertificateMappingViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"user - AddDocument  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Assign asset for perticular user.
        /// </summary>
        /// <param name="userCertificate">The view model containing user ID and certificate mapping information for document processing.</param>
        /// <returns>
        /// A PartialViewResult rendering the _AddDocument partial view, populated with the document details. 
        /// If the certificate mapping ID is valid, it fetches existing data; otherwise, it initializes a new document view model.
        /// </returns>
        /// <exception cref="Exception">Logs and rethrows any exception that occurs during the execution of the method.</exception>
        public async Task<IActionResult> AddAssets(Guid userId, List<Guid> assignAssetIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AddUserAssetViewModel assetViewModel = new AddUserAssetViewModel
                {
                    UserId = userId,
                    AssignAssetIds = assignAssetIds
                };
                string requestBody = JsonConvert.SerializeObject(assetViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("User/GetAvalableAssignList", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<UserAssetViewModel> userAssetViewModels = JsonConvert.DeserializeObject<List<UserAssetViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_AddAssignAssts", userAssetViewModels);
                }
                return PartialView("_AddAssignAssts", new List<UserAssetViewModel>());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"user - AddAssets  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Displays the document details for adding based on the provided user certificate information.
        /// </summary>
        /// <param name="userCertificate">The view model containing user certificate details for document processing.</param>
        /// <returns>
        /// A PartialViewResult rendering the _AddDocument partial view, populated with the provided user certificate details.
        /// In the current implementation, it directly returns the provided view model without further processing or API calls.
        /// </returns>
        /// <exception cref="Exception">Logs and rethrows any exception that occurs during the execution of the method.</exception>
        public IActionResult AddDocuments(UserCertificateMappingViewModel userCertificate)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                //response = _apiHelper.GetAsync("User/AddEditDocument?userId=" + id + "&certificateMappingId=" + documentId, tokenValue);
                //if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                //{
                //    UserCertificateMappingViewModel userCertificate = JsonConvert.DeserializeObject<UserCertificateMappingViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                //    return PartialView("_AddDocument", userCertificate);
                //}
                return PartialView("_AddDocument", userCertificate);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"user - AddDocument  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Processes and prepares a document for saving or updating based on the provided user certificate information.
        /// </summary>
        /// <param name="request">The view model containing user certificate details and file data for document processing.</param>
        /// <returns>
        /// A PartialViewResult rendering the _DocumentRow partial view, populated with the processed document information. 
        /// This includes converting the file to a base64-encoded string and calculating expiration details.
        /// <br/>If an exception occurs, it will log the error and return the response.
        /// </returns>
        public IActionResult SaveOrUpdateDocument(UserCertificateMappingViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request.CertificateFile != null)
                    if (request.CertificateFile.Length > 0)
                    {
                        using var ms = new MemoryStream();
                        request.CertificateFile.CopyTo(ms);
                        var fileBytes = ms.ToArray();
                        request.ImageBase64 = Convert.ToBase64String(fileBytes);
                    }
                var expDays = (request.ExpirationDate ?? request.IssueDate) - DateTime.UtcNow;
                request.ExpiringInDays = expDays.HasValue ? expDays.Value.Days : 0;
                request.strExpirationDate = request.ExpirationDate.Value.ToString("MM/dd/yyyy");
                request.strSubmittedDate = request.SubmittedDate.Value.ToString("MM/dd/yyyy");
                request.strIssueDate = request.IssueDate.Value.ToString("MM/dd/yyyy");
                return PartialView("_DocumentRow", request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"User - SaveOrUpdateDocument  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the partial view for adding a system, initializing a new user third-party credential view model.
        /// </summary>
        /// <returns>
        /// A PartialViewResult rendering the _UserSystem partial view, populated with a new instance of 
        /// <see cref="UserThirdPartyCredentialViewModel"/>.
        /// <br/>If an exception occurs, it will log the error and thow the error
        /// </returns>
        public IActionResult AddSystem()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                return PartialView("_UserSystem", new UserThirdPartyCredentialViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"user - AddDocument  {ex.Message}");
                throw;
            }
        }


        /// <summary>
        /// Processes and prepares a third-party credential for saving or updating based on the provided user credentials view model.
        /// </summary>
        /// <param name="request">The view model containing user third-party credential details for processing.</param>
        /// <returns>
        /// A PartialViewResult rendering the _UserCredemtialRow partial view, populated with the provided user credentials information.
        /// <br/>If an exception occurs, it will log the error and return the response.
        /// </returns>
        public IActionResult SaveOrUpdateCre(UserThirdPartyCredentialViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                return PartialView("_UserCredemtialRow", request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"User - SaveOrUpdateDocument  {ex.Message}");
                return Json(response);
            }
        }

        public byte[] FileContents { get; set; }

        /// <summary>
        /// Exports user system data as a CSV file based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user whose system data is to be exported.</param>
        /// <returns>
        /// A FileResult that provides a CSV file download with the user system data. 
        /// If no data is found, it returns a NoContent result.
        /// <br/>If an exception occurs, it will log the error and throw the exception.
        /// </returns>
        public async Task<IActionResult> MyExportAction(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/GetUserSystemExport?id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<UserThirdPartyCredentialExportModel> userPerformanceReviewViewModel = JsonConvert.DeserializeObject<List<UserThirdPartyCredentialExportModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    byte[] filebytes = ExportCsvHelper.ConvertToCSV<UserThirdPartyCredentialExportModel>(userPerformanceReviewViewModel);

                    return File(filebytes, "text/csv", "UserSystem.csv");

                }
                else
                {
                    return NoContent();

                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"user - Export  {ex.Message}");
                throw;
            }

            // return File(ms.ToArray(), "text/csv", $"export_{DateTime.UtcNow.Ticks}.csv");
        }

        /// <summary>
        /// Retrieves and serves a CSV file containing imported records from a temporary file location.
        /// </summary>
        /// <param name="name">The name of the temporary file to be retrieved from the server.</param>
        /// <returns>
        /// A FileResult that provides a CSV file download with the imported records. The file is read from a temporary location 
        /// and deleted after being served.
        /// </returns>
        public FileResult ImportRecords(string name)
        {
            string tempPath = _env.ContentRootPath;
            tempPath += "/TempFiles/" + name;
            FileContents = System.IO.File.ReadAllBytes(tempPath);
            System.IO.File.Delete(tempPath);
            return File(FileContents, "text/csv", "UserCredentials.csv");
        }

        /// <summary>
        /// Retrieves and displays a performance review form for the specified user, initializing review dates.
        /// </summary>
        /// <param name="userId">The unique identifier of the user for whom the performance review is to be added.</param>
        /// <returns>
        /// A ViewResult rendering the performance review form. If the performance review data is successfully retrieved, 
        /// the view is populated with this data and initialized review dates. Otherwise, an empty performance review view model is used.
        /// <br/>If an exception occurs, it will log the error and throw the exception.
        /// </returns>
        public async Task<IActionResult> AddPerformanceReview(Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/AddUserPerformanceReview?userId=" + userId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserPerformanceReviewViewModel userPerformanceReviewViewModel = JsonConvert.DeserializeObject<UserPerformanceReviewViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    userPerformanceReviewViewModel.StartsFromDate = DateTime.UtcNow;
                    userPerformanceReviewViewModel.EndToDate = DateTime.UtcNow;
                    userPerformanceReviewViewModel.EmployeeSignDate = DateTime.UtcNow;
                    userPerformanceReviewViewModel.SupervisorSignDate = DateTime.UtcNow;

                    return View(userPerformanceReviewViewModel);
                }
                else
                {
                    return View(new UserPerformanceReviewViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"user - AddDocument  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Retrieves and displays the performance review details for the specified user.
        /// </summary>
        /// <param name="id">The unique identifier of the user whose performance review is to be retrieved.</param>
        /// <returns>
        /// A ViewResult rendering the performance review form. If the performance review data is successfully retrieved, 
        /// the view is populated with this data. Otherwise, an empty performance review view model is used.
        /// <br/>If an exception occurs, it will log the error and throw the exception.
        /// </returns>
        public async Task<IActionResult> GetUserPerformanceReview(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/GetUserPerformanceReview?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserPerformanceReviewViewModel userPerformanceReviewViewModel = JsonConvert.DeserializeObject<UserPerformanceReviewViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return View("AddPerformanceReview", userPerformanceReviewViewModel);
                }
                else
                {
                    return View("AddPerformanceReview", new UserPerformanceReviewViewModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"user - AddDocument  {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Saves or updates a performance review based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing the performance review details to be saved or updated.</param>
        /// <returns>
        /// A JsonResult indicating the outcome of the save or update operation. If the operation is successful, it returns the response from the API.
        /// If the operation fails, it returns the response indicating the failure.
        /// <br/>If an exception occurs, it will log the error and return the response.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdatePerfReview(UserPerformanceReviewViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("User/SaveUserPerformanceReview", requestBody, tokenValue);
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

                _logger.LogError($"User - SaveOrUpdatePerfReview  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customer representatives based on the provided customer IDs and returns it as a JSON result.
        /// </summary>
        /// <param name="customerIds">A comma-separated string of customer IDs for which representative data is to be retrieved.</param>
        /// <returns>
        /// A JsonResult containing a list of select list items representing customer representatives. If the retrieval is successful, 
        /// the JSON response will contain this list. If retrieval fails, the JSON response will reflect the failure.
        /// <br/>If an exception occurs, it will log the error and return the response.
        /// </returns>
        public async Task<IActionResult> FillCustomerRepIdsDdl(string customerIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerForeman/GetMultipleCustomersRepresentativeList?customerIds=" + customerIds, tokenValue);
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
                _logger.LogError($"User - CustomerRepIds {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Prepares and displays the view for resetting a user's password based on the provided user ID.
        /// </summary>
        /// <param name="id">The unique identifier of the user whose password is to be reset.</param>
        /// <returns>
        /// A PartialViewResult rendering the password reset view. The view is populated with a model containing the user ID for password reset.
        /// If an exception occurs, the view will be rendered with an empty model.
        /// <br/>If an exception occurs, it will log the error and return the view with an empty model.
        /// </returns>
        public IActionResult ResetUserPassword(Guid id)
        {
            try
            {
                ResetUserPasswordViewModel resetUserPasswordViewModel = new ResetUserPasswordViewModel();
                resetUserPasswordViewModel.UserId = id;
                return PartialView("_ResetUserPassword", resetUserPasswordViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"User - ResetUserPassword  {ex}");
                return PartialView("_ResetUserPassword", new ResetUserPasswordViewModel());
            }
        }

        /// <summary>
        /// Updates the password for a user based on the provided reset password view model.
        /// </summary>
        /// <param name="request">The view model containing the details for resetting the user's password.</param>
        /// <returns>
        /// A JsonResult indicating the outcome of the password update operation. If successful, it returns the response from the API.
        /// If the operation fails, it returns the API response indicating the failure.
        /// <br/>If an exception occurs, it will log the error and return a response with an internal server error message.
        /// <returns>
        /// <remarks>
        /// for Admin Update User Password
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> UpdateUserPassword(ResetUserPasswordViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("User/ResetUserPassword", requestBody, tokenValue);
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

                _logger.LogError($"User - UpdateUserPassword  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of user names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of select list items for user names. If the operation fails, it returns an API response indicating the failure.
        /// <br/>If an exception occurs, it will log the error and return a response with an internal server error message.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> GetUserListUserNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/GetUserListUserNameFilter", tokenValue);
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
                _logger.LogError($"User - GetUserListUserNameFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of full names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of select list items for full names. If the operation fails, it returns an API response indicating the failure.
        /// <br/>If an exception occurs, it will log the error and return a response with an internal server error message.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> GetUserListFullNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/GetUserListFullNameFilter", tokenValue);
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
                _logger.LogError($"User - GetUserListFullNameFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of email addresses for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of select list items for email addresses. If the operation fails, it returns an API response indicating the failure.
        /// <br/>If an exception occurs, it will log the error and return a response with an internal server error message.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> GetUserListEmailFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/GetUserListEmailFilter", tokenValue);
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
                _logger.LogError($"User - GetUserListEmailFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of phone numbers for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JsonResult containing a list of select list items for phone numbers. If the operation fails, it returns an API response indicating the failure.
        /// <br/>If an exception occurs, it will log the error and return a response with an internal server error message.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> GetUserListPhoneNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/GetUserListPhoneNoFilter", tokenValue);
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
                _logger.LogError($"User - GetUserListPhoneNoFilter  {ex}");
                return Json(response);
            }
        }

        public async Task<IActionResult> ChangeApprovedStatusPR(List<Guid> Ids, int status, int type, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = Ids,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string valuename = string.Empty;
                if (type == 1)
                {
                    valuename = "Pay Raise";
                    response = await _apiHelper.PostAsync("User/ChangeApprovedStatusPR", requestBody, tokenValue);
                }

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
                                response.Message = $"{valuename}(s): {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"{valuename}(s): {ApprovedName} status change failed. Reason: {jtAmodal.FirstOrDefault().Message}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Some approved, some failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"{valuename}(s): {ApprovedName} status changed to {statusText} successfully. And {valuename}(s): {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"{valuename}(s): {FailedName} status change failed.";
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
                _logger.LogError($"UserControlller - ChangedStatusApproveReject  {ex}");
                return Json(response);
            }
        }

        public async Task<IActionResult> ChangeApprovedStatusET(List<long> Ids, int status, int type, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdsLong = Ids,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string valuename = string.Empty;
                if (type == 2)
                {
                    valuename = "Employee Transfer";
                    response = await _apiHelper.PostAsync("User/ChangeApprovedStatusET", requestBody, tokenValue);
                }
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
                                response.Message = $"{valuename}(s): {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"{valuename}(s): {ApprovedName} status change failed. Reason: {jtAmodal.FirstOrDefault().Message}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Some approved, some failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"{valuename}(s): {ApprovedName} status changed to {statusText} successfully. And {valuename}(s): {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"{valuename}(s): {FailedName} status change failed.";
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
                _logger.LogError($"UserControlller - ChangedStatusApproveReject  {ex}");
                return Json(response);
            }
        }


        public async Task<IActionResult> ActivateUsers(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string requestBody = JsonConvert.SerializeObject(ids, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("User/ActivateUsers", requestBody, tokenValue);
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
                _logger.LogError($"UserControlller - ActivateUsers  {ex}");
                return Json(response);
            }
        }
    }
}
