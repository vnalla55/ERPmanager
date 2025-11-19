using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ExpenseManagementController : Controller
    {
        private readonly ILogger<ExpenseManagementController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ExpenseManagementController(ILogger<ExpenseManagementController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Loads the Expense Management view with dynamically configured grid columns.
        /// </summary>
        /// <returns>
        /// The view for Expense Management, with grid columns populated based on dynamic configuration.
        /// </returns>
        /// <remarks>
        /// This action method fetches the dynamic grid column configuration for the "ExpenseManagement" grid from an external API endpoint ("Common/GetGridViewColumnDynamic") using the authentication token from the user's claims.
        /// The response data is deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> and assigned to the `ViewBag.CloumnList` property for use in the view.
        /// If the response is unsuccessful or if no data is returned, `ViewBag.CloumnList` is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation = "No")
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ExpenseManagement", tokenValue);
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
            return View();
        }

        /// <summary>
        /// Saves the dynamic grid column configuration for the Expense Management grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. If the column list is empty, returns a response with data set to 0.
        /// </returns>
        /// <remarks>
        /// This action method sends a POST request to save the grid column configuration for the "ExpenseManagement" grid.
        /// It creates an <see cref="AddGirdColumn"/> object with the provided column list and grid name, serializes it to JSON, and sends it to the API endpoint ("Common/SaveGridColumn") using the authentication token from the user's claims.
        /// If the API response code is OK (200), it returns the response as JSON. Otherwise, it returns the response as JSON, regardless of the error code.
        /// In case of exceptions, the method logs the error and returns the response as JSON with the error details.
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
                agc.GridName = "ExpenseManagement";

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
                _logger.LogError($"ExpenseManagement - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the Expense Management grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column configuration. If the API response code is OK (200) and the data is not null, the method returns the API response as JSON.
        /// If the response code is not OK or the data is null, the method returns the response as JSON regardless of the status code.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to retrieve the grid column configuration for the "ExpenseManagement" grid.
        /// It uses the authentication token from the user's claims to authorize the request.
        /// In case of exceptions, the method logs the error and returns the response as JSON with the error details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ExpenseManagement", tokenValue);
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
                _logger.LogError($"ExpenseManagement - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Initializes and returns a view for adding a new expense.
        /// </summary>
        /// <returns>
        /// A view for adding a new expense. If the API call to retrieve the expense model is successful and data is available, 
        /// the method returns the view with a populated <see cref="ExpenseViewModel"/> instance with the current date set as the expense date.
        /// If the API call is unsuccessful or no data is returned, it returns a view with a new <see cref="PurchaseOrderViewModel"/> instance.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to initialize an expense model for adding a new expense.
        /// The method uses the authentication token from the user's claims to authorize the request.
        /// In case of exceptions, the method logs the error and returns a view with a new <see cref="ItemCodeViewModel"/> instance.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddExpense(string isListlocation = "No")
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Expense/Add", tokenValue);
                TempData["IsListLocation"] = isListlocation;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ExpenseViewModel expenseViewModel = JsonConvert.DeserializeObject<ExpenseViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    expenseViewModel.ExpenseDate = DateTime.Now;
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    ViewBag.IsViewOnly = false;
                    return View(expenseViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return View(new PurchaseOrderViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseManagement - AddExpense  {ex.Message}");
                return View(new ItemCodeViewModel());
            }
        }

        #region Employee
        /// <summary>
        /// Retrieves the details for adding an AddItemDetail to expense.
        /// </summary>
        /// <returns>A partial view containing the employee details for editing. If the data retrieval fails, returns an empty view model.</returns>
        /// <remarks>
        /// This method calls an API endpoint to get the details of the employee based on the provided job ticket detail ID and customer ID.
        /// It then deserializes the response into a <see cref="JobTicketEmployeeDetailViewModel"/> and returns a partial view for editing the employee details.
        /// In case of an error or if no data is returned, it logs the error and returns a partial view with an empty view model.
        /// </remarks>
        public async Task<IActionResult> AddItemDetail()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Expense/AddItemDetail", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ExpenseDetailViewModel expenseDetailViewModel = JsonConvert.DeserializeObject<ExpenseDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    //jobTicketViewModel.IsPrediem = false;
                    return PartialView("_ExpenseLineDetail", expenseDetailViewModel);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Expense Management - AddItemDetail  {ex.Message}");
                throw;
            }
            return PartialView("_ExpenseLineDetail", new ExpenseDetailViewModel());
        }
        #endregion


        /// <summary>
        /// Retrieves and initializes a view for editing an existing expense.
        /// </summary>
        /// <param name="expenseId">The unique identifier of the expense to be edited.</param>
        /// <param name="IsViewOnly">Optional flag indicating whether the view is for read-only purposes. Defaults to false.</param>
        /// <returns>
        /// A view for editing the specified expense. If the API call to retrieve the expense model is successful and data is available, 
        /// the method returns the view with a populated <see cref="ExpenseViewModel"/> instance. The view can be set to read-only based on the 
        /// <paramref name="IsViewOnly"/> parameter.
        /// If the API call is unsuccessful or no data is returned, it returns null.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to retrieve the details of the expense specified by <paramref name="expenseId"/> 
        /// and initializes a view for editing. The method uses the authentication token from the user's claims to authorize the request.
        /// In case of exceptions, the method logs the error and returns a JSON response indicating an internal server error.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(Guid expenseId, bool IsViewOnly = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Expense/Edit?expenseId=" + expenseId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ExpenseViewModel expenseViewModel = JsonConvert.DeserializeObject<ExpenseViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    if (IsViewOnly)
                        ViewBag.IsViewOnly = true;
                    else
                        ViewBag.IsViewOnly = false;
                    TempData["IsListLocation"] = "Yes";
                    return View("AddExpense", expenseViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ExpenseManagement - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific expense in a read-only view.
        /// </summary>
        /// <param name="expenseId">The unique identifier of the expense to be viewed.</param>
        /// <returns>
        /// A view displaying the details of the specified expense. If the API call to retrieve the expense model is successful and data is available, 
        /// the method returns the view with a populated <see cref="ExpenseViewModel"/> instance. If the API call is unsuccessful or no data is returned, 
        /// it returns null.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to retrieve the details of the expense specified by <paramref name="expenseId"/> 
        /// and initializes a view for displaying the expense details. The method uses the authentication token from the user's claims to authorize the request.
        /// In case of exceptions, the method logs the error and returns a JSON response indicating an internal server error.
        /// </remarks
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> Views(Guid expenseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Expense/Edit?expenseId=" + expenseId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ExpenseViewModel expenseViewModel = JsonConvert.DeserializeObject<ExpenseViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return View("Views", expenseViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ExpenseManagement - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of expenses based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters including paging, sorting, and filtering criteria.</param>
        /// <param name="SearchText">The text to search for within the expense records.</param>
        /// <returns>
        /// A JSON result containing the paginated list of expenses and total count. The result includes:
        /// <list type="bullet">
        ///   <item>
        ///     <description><see cref="DataSourceResult"/> object with properties <see cref="DataSourceResult.Data"/> and <see cref="DataSourceResult.Total"/> populated with the retrieved expense data and total count respectively.</description>
        ///   </item>
        ///   <item>
        ///     <description>If no data is found or an error occurs, the method returns false or an error response accordingly.</description>
        ///   </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This action method creates a <see cref="SearchRequestModel"/> instance to encapsulate search text and data source request parameters. 
        /// It then sends a POST request to retrieve the list of expenses from the backend API. The method uses the authentication token from the user's claims 
        /// for authorization. In case of exceptions, the method logs the error and returns a JSON response indicating an internal server error.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllExpenseList([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Expense/GetExpenseList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ExpenseViewModelData objDataResponse = JsonConvert.DeserializeObject<ExpenseViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"ExpenseManagement - GetAllExpenseList  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Saves or updates an expense record, including associated receipt files.
        /// </summary>
        /// <param name="request">The <see cref="ExpenseViewModel"/> instance containing the details of the expense to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. The result includes:
        /// <list type="bullet">
        ///   <item>
        ///     <description><see cref="ApiResponseModel"/> object with details about the outcome of the save or update operation.</description>
        ///   </item>
        ///   <item>
        ///     <description>If the operation is successful, the response contains the updated expense information. If there is an error, it contains an error message.</description>
        ///   </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This action method constructs a <see cref="MultipartFormDataContent"/> object to handle both form data and file uploads. 
        /// It populates the form data fields with the expense details and attaches any receipt files if present.
        /// The method uses the authentication token from the user's claims for authorization. It then sends a POST request to the backend API to save or update the expense record.
        /// In case of exceptions, the method logs the error and returns a JSON response indicating an internal server error.
        /// </remarks>
        public IActionResult SaveOrUpdate(ExpenseViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                MultipartFormDataContent multiContent = new MultipartFormDataContent
                {
                    { new StringContent(request.ExpenseId.ToString()), "ExpenseId" },
                    { new StringContent(request.ExpenseDate.ToString()), "ExpenseDate" },
                    { new StringContent(request.ExpenseTypeId.ToString()), "ExpenseTypeId" },
                    { new StringContent(request.PayeeId.ToString()), "PayeeId" },
                    { new StringContent(request.PaymentMethodId.ToString()), "PaymentMethodId" },
                    { new StringContent(request.Reason.ToString()), "Reason" },
                    { new StringContent(request.Amount.ToString()), "Amount" }
                };
                if (request.PaymentAccountId != null)
                    multiContent.Add(new StringContent(request.PaymentAccountId.ToString()), "PaymentAccountId");
                if (request.DepartmentId != null)
                    multiContent.Add(new StringContent(request.DepartmentId.ToString()), "DepartmentId");
                if (request.ReferenceNo != null)
                    multiContent.Add(new StringContent(request.ReferenceNo.ToString()), "ReferenceNo");

                if (request.ExpenseDetailViewModels != null && request.ExpenseDetailViewModels.Count > 0)
                {
                    for (int i = 0; i < request.ExpenseDetailViewModels.Count; i++)
                    {
                        if (request.ExpenseDetailViewModels[i].ExpenseDetaiId != null)
                            multiContent.Add(new StringContent(request.ExpenseDetailViewModels[i].ExpenseDetaiId.ToString()), "ExpenseDetailViewModels[" + i + "].ExpenseDetaiId");
                        if (request.ExpenseDetailViewModels[i].ExpenseId != null)
                            multiContent.Add(new StringContent(request.ExpenseDetailViewModels[i].ExpenseId.ToString()), "ExpenseDetailViewModels[" + i + "].ExpenseId");
                        if (request.ExpenseDetailViewModels[i].GlCodeId != null)
                            multiContent.Add(new StringContent(request.ExpenseDetailViewModels[i].GlCodeId.ToString()), "ExpenseDetailViewModels[" + i + "].GlCodeId");
                        if (request.ExpenseDetailViewModels[i].Description != null)
                            multiContent.Add(new StringContent(request.ExpenseDetailViewModels[i].Description.ToString()), "ExpenseDetailViewModels[" + i + "].Description");
                        if (request.ExpenseDetailViewModels[i].Amount != null)
                            multiContent.Add(new StringContent(request.ExpenseDetailViewModels[i].Amount.ToString()), "ExpenseDetailViewModels[" + i + "].Amount");
                        if (request.ExpenseDetailViewModels[i].CustomerId != null)
                            multiContent.Add(new StringContent(request.ExpenseDetailViewModels[i].CustomerId.ToString()), "ExpenseDetailViewModels[" + i + "].CustomerId");
                        if (request.ExpenseDetailViewModels[i].ItemClassId != null)
                            multiContent.Add(new StringContent(request.ExpenseDetailViewModels[i].ItemClassId.ToString()), "ExpenseDetailViewModels[" + i + "].ItemClassId");
                    }
                }

                if (request.ExpenseReceiptsViewModels != null && request.ExpenseReceiptsViewModels.Count > 0)
                {
                    for (int m = 0; m < request.ExpenseReceiptsViewModels.Count; m++)
                    {
                        var fileContent = new ByteArrayContent(GetFileBytes(request.ExpenseReceiptsViewModels[m].ReceiptFile));
                        fileContent.Headers.ContentType =
                            MediaTypeHeaderValue.Parse("multipart/form-data");
                        multiContent.Add(fileContent, "ExpenseReceiptsViewModels[" + m + "].ReceiptFile", request.ExpenseReceiptsViewModels[m].ReceiptFile.FileName);
                        multiContent.Add(new StringContent(""), "ExpenseReceiptsViewModels[" + m + "].FileName");
                    }
                }

                response = _apiHelper.PostFormDataAsync(multiContent, "Expense/Save", tokenValue).Result;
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

                _logger.LogError($"ExpenseManagement - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an expense receipt file based on the provided ID.
        /// </summary>
        /// <param name="id">The unique identifier of the expense receipt to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the delete operation. The result includes:
        /// <list type="bullet">
        ///   <item>
        ///     <description><see cref="ApiResponseModel"/> object with details about the outcome of the delete operation.</description>
        ///   </item>
        ///   <item>
        ///     <description>If the operation is successful, the response will indicate success. If there is an error, it will contain an error message.</description>
        ///   </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This action method sends a DELETE request to the backend API to remove the specified expense receipt.
        /// It uses the authentication token from the user's claims for authorization. If an exception occurs, it logs the error and returns a JSON response indicating an internal server error.
        /// </remarks>
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("Expense/DeleteExpenseReceipt?expenseReceiptId=" + id, tokenValue);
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
                _logger.LogError($"ExpenseManagement - DeleteFile  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a list of expense records based on the provided IDs.
        /// </summary>
        /// <param name="IdList">A list of unique identifiers for the expenses to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the delete operation. The result includes:
        /// <list type="bullet">
        ///   <item>
        ///     <description><see cref="ApiResponseModel"/> object with details about the outcome of the delete operation.</description>
        ///   </item>
        ///   <item>
        ///     <description>If the operation is successful, the response will indicate success. If there is an error, it will contain an error message.</description>
        ///   </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This action method sends a POST request to the backend API to delete the specified expense records.
        /// It uses the authentication token from the user's claims for authorization. The method logs any exceptions and returns a JSON response indicating an internal server error if an exception occurs.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(List<Guid> IdList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DeleteExpensies deleteJobBids = new DeleteExpensies();
                deleteJobBids.ExpenseIds.AddRange(IdList);
                string requestBody = JsonConvert.SerializeObject(deleteJobBids, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Expense/DeleteExpensies", requestBody, tokenValue);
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

                _logger.LogError($"ExpenseManagement - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects an expense based on the provided ID and status.
        /// </summary>
        /// <param name="id">The unique identifier of the expense to be approved or rejected.</param>
        /// <param name="status">The approval status. Typically, this would be a value indicating approval or rejection (e.g., 1 for approved, 0 for rejected).</param>
        /// <param name="reason">An optional reason for rejection if the status is to reject the expense. Can be left empty if not applicable.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the approval/rejection operation. The result includes:
        /// <list type="bullet">
        ///   <item>
        ///     <description><see cref="ApiResponseModel"/> object with details about the outcome of the operation.</description>
        ///   </item>
        ///   <item>
        ///     <description>If the operation is successful, the response will indicate success. If there is an error, it will contain an error message.</description>
        ///   </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This action method sends a POST request to the backend API to update the approval status of the specified expense.
        /// It uses the authentication token from the user's claims for authorization. The method logs any exceptions and returns a JSON response indicating an internal server error if an exception occurs.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ExpenseApproveReject(List<Guid> expIdS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = expIdS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Expense/ChangeApprovedStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        response.Message = $"Expense(s): {ApprovedName} status changed to {statusText} successfully.";
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Expense(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Expense(s): {ApprovedName} status changed to {statusText} successfully. " +
                                               $"Expense(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Expense(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Expense(s): {ApprovedName} status changed to {statusText} successfully.";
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
                _logger.LogError($"ExpenseManagement - ExpenseApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Converts an <see cref="IFormFile"/> into a byte array.
        /// </summary>
        /// <param name="file">The file to be converted to a byte array.</param>
        /// <returns>
        /// A byte array representing the contents of the file.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown when the <paramref name="file"/> is null.</exception>
        /// <remarks>
        /// This method reads the entire contents of the provided file into a byte array using a <see cref="BinaryReader"/>.
        /// Ensure that the <paramref name="file"/> parameter is not null before calling this method to avoid a <see cref="ArgumentNullException"/>.
        /// </remarks>
        private byte[] GetFileBytes(IFormFile file)
        {
            Stream sr = file.OpenReadStream();
            BinaryReader br = new BinaryReader(sr);
            return br.ReadBytes((Int32)sr.Length);
        }

        /// <summary>
        /// Retrieves a list of approved status enumeration values for use in filtering.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="EnumModel"/> objects that represent the approved status enum values.
        /// Each <see cref="EnumModel"/> includes an integer <see cref="EnumModel.Value"/> and a string <see cref="EnumModel.Name"/>.
        /// </returns>
        /// <remarks>
        /// This method generates a list of enum values from <see cref="ApprovedStatusEnum"/>, excluding any value with a value of 0.
        /// The resulting list is transformed into a list of <see cref="EnumModel"/> instances, which are then returned as JSON.
        /// </remarks>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != 0).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves a list of GL types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the GL types.
        /// If the request fails or if no data is returned, the method will return an appropriate error response.
        /// </returns>
        /// <remarks>
        /// This method makes an asynchronous GET request to the "Expense/GLTypeFilter" API endpoint to fetch GL types.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects, which is then returned as JSON.
        /// If an exception occurs during the process, an error response with a status code of 500 is returned.
        /// </remarks>
        public async Task<IActionResult> GLTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Expense/GLTypeFilter", tokenValue);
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
                _logger.LogError($"ExpenseManagement - GLTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of employee names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing employee names.
        /// If the request fails or if no data is returned, the method will return an appropriate error response.
        /// </returns>
        /// <remarks>
        /// This method makes an asynchronous GET request to the "Expense/EmployeeNameFilter" API endpoint to fetch employee names.
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects, which is then returned as JSON.
        /// If an exception occurs during the process, an error response with a status code of 500 is returned.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> EmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Expense/EmployeeNameFilter", tokenValue);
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
                _logger.LogError($"ExpenseManagement - EmployeeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<ActionResult> DownloadExpenseDocument(Guid expenseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Expense/DownloadExpenseDocument?expenseId=" + expenseId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<string> data = JsonConvert.DeserializeObject<List<string>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (data.Count > 1)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                            {
                                foreach (var item in data)
                                {
                                    var fileBytes = System.IO.File.ReadAllBytes(item);
                                    var fileName = Path.GetFileName(item);

                                    var zipEntry = archive.CreateEntry(fileName, CompressionLevel.NoCompression);
                                    using (var zipEntryStream = zipEntry.Open())
                                    {
                                        zipEntryStream.Write(fileBytes, 0, fileBytes.Length);
                                        zipEntryStream.Flush();
                                    }
                                }
                                archive.Dispose();
                            }
                            memoryStream.Seek(0, SeekOrigin.Begin);
                            return File(memoryStream.ToArray(), "application/zip", "ExpenseReceipts.zip");
                        }
                    }
                    else
                    {
                        byte[] bytes = System.IO.File.ReadAllBytes(data[0]);
                        return File(bytes, GetContentType(data[0]), Path.GetFileName(data[0]));
                    }
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ExpenseManagement - DownloadExpenseDocument  {ex.Message}");
                return NoContent();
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

        [HttpGet]
        public async Task<IActionResult> GetGlCodes(string searchTerm, int page = 0, int pageSize = 25,Guid? crntGlCodeId = (Guid?)null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Expense/GetGlCodes?searchTerm=" + searchTerm + "&page=" + page + "&pageSize=" + pageSize+ "&crntGlCodeId="+ crntGlCodeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    GlCodeSelectList glCodeSelectList = JsonConvert.DeserializeObject<GlCodeSelectList>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(glCodeSelectList);
                }
                return Json(new GlCodeSelectList());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ExpenseManagement - GetGlCodes  {ex.Message}");
                return Json(new GlCodeSelectList());
            }
        }

        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> AllDelete(List<Guid> GlIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                string requestBody = JsonConvert.SerializeObject(GlIds, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Expense/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"ExpenseManagement - AllDeleteExpense  {ex.Message}");
                return Json(response);
            }
        }

        public byte[] FileContents { get; set; }

        public async Task<ActionResult> ExportAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText)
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

            response = await _apiHelper.PostAsync("Expense/GetExpenseList", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                ExpenseViewModelData objDataResponse = JsonConvert.DeserializeObject<ExpenseViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Employee Name", typeof(string));
                dataTable.Columns.Add("Date Added", typeof(string));
                dataTable.Columns.Add("No.", typeof(string));
                dataTable.Columns.Add("Amount ($)", typeof(string));
                dataTable.Columns.Add("Reason", typeof(string));
                //dataTable.Columns.Add("Status", typeof(string));


                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[5];
                    values[0] = item.CreatedByName;
                    values[1] = item.ExpenseDate.ToString("MM-dd-yyyy");
                    values[2] = item.ReferenceNo;
                    values[3] = item.Amount;
                    values[4] = item.Reason;
                    //values[5] = item.ApprovedStatus;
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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Expense.xlsx");
            }
            else
            {
                return null;
            }
        }
    }
}
