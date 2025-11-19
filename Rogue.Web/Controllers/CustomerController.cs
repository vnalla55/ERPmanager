using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Extensions.Hosting;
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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class CustomerController : Controller
    {
        private readonly ILogger<CustomerController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private IWebHostEnvironment _hostEnvironment;

        public CustomerController(ILogger<CustomerController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IWebHostEnvironment environment)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _hostEnvironment = environment;

        }

        /// <summary>
        /// Renders the Index view for the Customer page with dynamic grid view columns.
        /// </summary>
        /// <param name="isListlocation">A string parameter that indicates if the location list is to be shown.</param>
        /// <returns>Returns the Index view with a dynamically generated column list for the grid.</returns>
        /// <remarks>
        /// This method retrieves the grid view column configuration dynamically from the API for the "Customer" grid.
        /// It uses the <see cref="_claimsHelper"/> to obtain the token from the user claims and then calls the API to get the grid columns.
        /// The columns are then passed to the view via the <see cref="ViewBag.CloumnList"/>. 
        /// If the API call fails, the column list will be set to null.
        /// Additionally, the method stores the <paramref name="isListlocation"/> parameter in <see cref="TempData"/> for further use.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation)
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Customer", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
                ViewBag.CustomerListHighlightedColumn = gcdv
                         .Where(p => p.GridName == GridNamesEnum.Customer.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.ColumnName)
                         .FirstOrDefault();
                ViewBag.CustomerListColumnSortDirection = gcdv
                         .Where(p => p.GridName == GridNamesEnum.Customer.ToString() && p.IsSortApplicable == true)
                         .Select(p => p.SortDirection)
                         .FirstOrDefault();
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            TempData["IsListLocation"] = isListlocation;
            return View();
        }

        /// <summary>
        /// Retrieves a list of customers based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The <see cref="DataSourceRequest"/> containing parameters for data paging, sorting, and filtering.</param>
        /// <param name="SearchText">The search text to filter the customer list. If null or whitespace, all customers will be retrieved.</param>
        /// <returns>
        /// A JSON result containing the customer data as a <see cref="DataSourceResult"/> if the API call is successful. 
        /// Otherwise, returns a JSON response with a failure status.
        /// </returns>
        /// <remarks>
        /// This method performs a POST API call to retrieve customers based on the provided search criteria.
        /// It uses the <see cref="_claimsHelper"/> to get the token from the user claims and then calls the API endpoint to fetch the data.
        /// If the API call succeeds, the method deserializes the data into a <see cref="CustomerViewModelData"/> object 
        /// and returns it as a <see cref="DataSourceResult"/> in JSON format.
        /// If the API call fails or an exception occurs, the method logs the error and returns a JSON response containing the error information.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [HttpPost]
        public async Task<IActionResult> GetAllCustomer([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Customer/GetAllCustomer", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerViewModelData objDataResponse = JsonConvert.DeserializeObject<CustomerViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Customer - GetAllCustomer  {ex.Message}");
                return Json(response);
            }
        }
        [HttpPost]
        public async Task<IActionResult> GetAllCustomerTree()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                // No body, no payload
                var response = await _apiHelper.PostAsync("Customer/GetAllCustomerTree", "{}", tokenValue); // empty JSON

                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var obj = JsonConvert.DeserializeObject<CustomerViewModelData>(
                        response.Data.ToString(), new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All });

                    return Json(new DataSourceResult
                    {
                        Data = obj.Data,
                        Total = obj.Total
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Customer - GetAllCustomerTree {ex.Message}");
            }

            return Json(new DataSourceResult
            {
                Data = Enumerable.Empty<CustomerViewModel>(),
                Total = 0
            });
        }




        /// <summary>
        /// Handles the request to add a new customer. 
        /// This method retrieves the necessary data for the customer form and returns the view to add a new customer.
        /// </summary>
        /// <param name="isListlocation">A string value indicating whether the customer is to be added from a list location.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> which renders the view for adding a new customer.
        /// If the customer data is successfully retrieved, it populates the view model with the customer data.
        /// If an error occurs or the customer data is not available, it returns an empty customer view model.
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddCustomer(string isListlocation)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Customer/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerViewModel customerForemanViewModel = JsonConvert.DeserializeObject<CustomerViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    FillCustomerSalesTaxTypeList();
                    return View("CustomerTabs", customerForemanViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return View(new CustomerViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Customer - AddCustomer  {ex.Message}");
                return View(new CustomerViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a customer record. 
        /// This method sends the customer data to the API for saving or updating.
        /// </summary>
        /// <param name="request">The <see cref="CustomerViewModel"/> containing the customer data to be saved or updated.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the API response.
        /// If the operation is successful, the response will indicate success.
        /// If an error occurs, the response will contain the error message and status code.
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public IActionResult SaveOrUpdate(CustomerViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                using (var content = new MultipartFormDataContent())
                {
                    // Add basic customer properties
                    content.Add(new StringContent(request.CustomerId.ToString()), "CustomerId");
                    content.Add(new StringContent(request.CustomerName ?? ""), "CustomerName");
                    content.Add(new StringContent(request.Phone ?? ""), "Phone");
                    content.Add(new StringContent(request.Email ?? ""), "Email");
                    content.Add(new StringContent(request.FaxNumber ?? ""), "FaxNumber");
                    content.Add(new StringContent(request.Description ?? ""), "Description");
                    content.Add(new StringContent(request.Address ?? ""), "Address");
                    content.Add(new StringContent(request.City ?? ""), "City");
                    content.Add(new StringContent(request.CityId?.ToString() ?? ""), "CityId");
                    content.Add(new StringContent(request.State ?? ""), "State");
                    content.Add(new StringContent(request.StateId?.ToString() ?? ""), "StateId");
                    content.Add(new StringContent(request.Country ?? ""), "Country");
                    content.Add(new StringContent(request.County ?? ""), "County");
                    content.Add(new StringContent(request.CountyId?.ToString() ?? ""), "CountyId");
                    content.Add(new StringContent(request.ZipCode ?? ""), "ZipCode");
                    content.Add(new StringContent(request.OvertimeRateEnabled.ToString()), "OvertimeRateEnabled");
                    content.Add(new StringContent(request.OvertimeRate.ToString()), "OvertimeRate");
                    content.Add(new StringContent(request.CustomerSalesTaxTypeId.ToString()), "CustomerSalesTaxTypeId");
                    content.Add(new StringContent(request.CustomTaxRatesId?.ToString() ?? ""), "CustomTaxRatesId");
                    content.Add(new StringContent(request.CustomTaxRate ?? ""), "CustomTaxRate");
                    content.Add(new StringContent(request.InvoiceFileTypeId?.ToString() ?? ""), "InvoiceFileTypeId");
                    content.Add(new StringContent(request.TaxPercentage.ToString()), "TaxPercentage");
                    content.Add(new StringContent(request.IsShowUOMStartEndDateInInvoice.ToString()), "IsShowUOMStartEndDateInInvoice");
                    content.Add(new StringContent(request.PaymentCycleId?.ToString() ?? ""), "PaymentCycleId");
                    content.Add(new StringContent(request.PaymentCycle ?? ""), "PaymentCycle");
                    content.Add(new StringContent(request.IsSubCustomer.ToString()), "IsSubCustomer");
                    content.Add(new StringContent(request.ParentCustomerId?.ToString() ?? ""), "ParentCustomerId");
                    content.Add(new StringContent(request.ParentCustomerName ?? ""), "ParentrequestName");
                    if (request.BranchIds != null && request.BranchIds.Count > 0)
                    {
                        for (int i = 0; i < request.BranchIds.Count; i++)
                        {
                            content.Add(new StringContent(request.BranchIds[i].ToString()), "BranchIds[" + i + "]");
                        }
                    }
                    // Add attachments
                    if (request.Attachments != null && request.Attachments.Count > 0)
                    {
                        for (int i = 0; i < request.Attachments.Count; i++)
                        {

                            content.Add(new StringContent(request.Attachments[i].AttachmentName.ToString()), "Attachments[" + i + "].AttachmentName");
                            content.Add(new StringContent(request.Attachments[i].AttachmentId.ToString()), "Attachments[" + i + "].AttachmentId");
                            content.Add(new StringContent(request.Attachments[i].CustomerId.ToString()), "Attachments[" + i + "].CustomerId");
                            content.Add(new StringContent(request.Attachments[i].DisplayName.ToString()), "Attachments[" + i + "].DisplayName");
                            if (request.Attachments[i].Attachment != null)
                            {
                                var fileContent = new ByteArrayContent(GetFileBytes(request.Attachments[i].Attachment));
                                fileContent.Headers.ContentType =
                                    MediaTypeHeaderValue.Parse("multipart/form-data");
                                content.Add(fileContent, "Attachments[" + i + "].Attachment", request.Attachments[i].Attachment.Name);
                            }


                        }
                    }
                    response = _apiHelper.PostFormDataAsync(content, "Customer/Save", tokenValue).Result;
                    if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                    {
                        return Json(response);
                    }
                    else
                    {
                        return Json(response);
                    }
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Customer - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }
        private byte[] GetFileBytes(IFormFile file)
        {
            Stream sr = file.OpenReadStream();
            BinaryReader br = new BinaryReader(sr);
            return br.ReadBytes((Int32)sr.Length);
        }

        /// <summary>
        /// Handles the request to edit an existing customer. 
        /// This method retrieves the customer data by customer ID and returns the view for editing the customer.
        /// </summary>
        /// <param name="eqCusid">The customer ID of the customer to be edited.</param>
        /// <param name="isListlocation">A string value indicating whether the customer is being edited from a list location.</param>
        /// <param name="IsViewOnly">A boolean value that determines whether the view should be in read-only mode. Default is false.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> which renders the view for editing the customer. 
        /// If the customer data is successfully retrieved, it populates the view model with the customer data.
        /// If an error occurs, it logs the error and returns a JSON response containing the error message and status code.
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string eqCusid, string isListlocation, bool IsViewOnly = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Customer/Edit?customerId=" + eqCusid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerViewModel customerViewModel = JsonConvert.DeserializeObject<CustomerViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (IsViewOnly)
                        ViewBag.IsViewOnly = true;
                    else
                        ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Update";
                    FillCustomerSalesTaxTypeList();
                    return View("CustomerTabs", customerViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Customer - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the detailed view of a customer. 
        /// This method retrieves the customer data by customer ID and returns the view for displaying the customer details.
        /// </summary>
        /// <param name="eqCusid">The customer ID of the customer whose details are to be viewed.</param>
        /// <param name="isListlocation">A string value indicating whether the customer is being viewed from a list location.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> which renders the view for displaying the customer details.
        /// If the customer data is successfully retrieved, it populates the view model with the customer data.
        /// If an error occurs, it logs the error and returns a JSON response containing the error message and status code.
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> Views(string eqCusid, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Customer/Edit?customerId=" + eqCusid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerViewModel customerViewModel = JsonConvert.DeserializeObject<CustomerViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    FillCustomerSalesTaxTypeList();
                    return View("Views", customerViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Customer - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the price sheet for a specific customer. 
        /// This method fetches the dynamic grid view columns and the customer price sheet data from the API.
        /// </summary>
        /// <param name="customerId">The ID of the customer whose price sheet is to be viewed.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> which renders the view for displaying the customer's price sheet.
        /// If the price sheet data is successfully retrieved, it populates the view model with the customer price sheet data.
        /// If an error occurs or the data is not available, it returns an empty price sheet view model.
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> CustomerPriceSheet(long customerId)
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response1 = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=CustomerPriceSheet", tokenValue);
                if (response1.Code == (int)HttpStatusCode.OK && response1.Data != null)
                {
                    List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response1.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    ViewBag.CloumnList = gcdv;
                    ViewBag.CustomerPriceSheetHighlightedColumn = gcdv
                       .Where(p => p.GridName == GridNamesEnum.CustomerPriceSheet.ToString() && p.IsSortApplicable == true)
                       .Select(p => p.ColumnName)
                       .FirstOrDefault();
                    ViewBag.CustomerPriceSheetColumnSortDirection = gcdv
                             .Where(p => p.GridName == GridNamesEnum.CustomerPriceSheet.ToString() && p.IsSortApplicable == true)
                             .Select(p => p.SortDirection)
                             .FirstOrDefault();
                }
                else
                {
                    ViewBag.CloumnList = null;
                }
                ApiResponseModel response = new ApiResponseModel();
                response = await _apiHelper.GetAsync("CustomerPriceSheet/Edit?customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerPriceSheetViewModel customerPriceSheetViewModel = JsonConvert.DeserializeObject<CustomerPriceSheetViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(customerPriceSheetViewModel);
                }
                else
                {
                    return View(new CustomerPriceSheetViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Customer - CustomerPriceSheet  {ex.Message}");
                return View(new CustomerPriceSheetViewModel());
            }
        }

        /// <summary>
        /// Saves the dynamic grid columns configuration for the Customer Price Sheet grid. 
        /// This method sends the selected grid columns to the API for saving the configuration.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved for the Customer Price Sheet grid.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the API response.
        /// If the operation is successful, the response will indicate success.
        /// If the column list is empty, the response will contain a data value of 0.
        /// If an error occurs, it logs the error and returns a JSON response containing the error message and status code.
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> SaveGridCustomerPriceSheetColumnDynamic(List<GridColumn> columnList)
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
                agc.GridName = "CustomerPriceSheet";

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
                _logger.LogError($"Customer - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the Customer Price Sheet grid. 
        /// This method fetches the column configuration from the API.
        /// </summary>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the API response with the grid column configuration.
        /// If the operation is successful, the response will contain the grid column data.
        /// If an error occurs, it logs the error and returns a JSON response containing the error message and status code.
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> GetGridCustomerPriceSheetColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=CustomerPriceSheet", tokenValue);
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
                _logger.LogError($"Customer - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Updates the customer price sheet with the provided data. 
        /// This method sends the updated customer price sheet data to the API for saving.
        /// </summary>
        /// <param name="request">The <see cref="CustomerPriceSheetViewModel"/> containing the data to be updated.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the API response.
        /// If the operation is successful, the response will indicate success.
        /// If an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> UpdateCustomerPriceSheet(CustomerPriceSheetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("CustomerPriceSheet/Save", requestBody, tokenValue);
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

                _logger.LogError($"Customer - UpdateCustomerPriceSheet  {ex.Message}");
                return Json(response);
            }
        }

        //public IActionResult Delete(List<int> IdList)
        //{
        //    return null;
        //}
        /// <summary>
        /// Deletes a customer record based on the provided customer ID. 
        /// This method sends a delete request to the API to remove the specified customer.
        /// </summary>
        /// <param name="Id">The ID of the customer to be deleted.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the API response.
        /// If the operation is successful, the response will indicate success.
        /// If an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("Customer/Delete?customerId=" + Id, tokenValue);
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
        /// Retrieves a paginated list of customer price sheet details based on the search text and customer ID. 
        /// This method sends a search request to the API and returns the customer price sheet details in a paginated format.
        /// </summary>
        /// <param name="request">The <see cref="DataSourceRequest"/> object containing paging and sorting information.</param>
        /// <param name="SearchText">A string value used to filter the customer price sheet details. If null or empty, no filter is applied.</param>
        /// <param name="customerId">The ID of the customer for whom the price sheet details are to be retrieved.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the paginated customer price sheet details.
        /// If the operation is successful, it returns the data in a <see cref="DataSourceResult"/> format.
        /// If an error occurs, it logs the error and returns a JSON response containing the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        [HttpPost]
        public async Task<IActionResult> GetAllCustomerPriceSheet([DataSourceRequest] DataSourceRequest request, string SearchText, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    CustomerId = customerId
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("CustomerPriceSheet/GetAllCustomerPriceSheetDetail", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerPriceSheetDetailListViewModelData objDataResponse = JsonConvert.DeserializeObject<CustomerPriceSheetDetailListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Customer - GetAllCustomer  {ex.Message}");
                return Json(response);
            }
        }


        public async Task<IActionResult> GetCustomerPriceSheetHistory(Guid priceSheetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/GetCustomerPriceSheetHistory?priceSheetId=" + priceSheetId, tokenValue);
                List<CustomerPriceSheetDetailListViewModel> list = JsonConvert.DeserializeObject<List<CustomerPriceSheetDetailListViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"TicketCategoryMapping - GetCategoryList  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details for adding a new customer price sheet and returns the view for adding the price sheet.
        /// This method fetches the initial data required for creating a new customer price sheet based on the customer ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom the new price sheet is to be added.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> which renders the view for adding a new customer price sheet.
        /// If the data is successfully retrieved, it populates the view model with the customer price sheet details.
        /// If an error occurs or the data is not available, it returns an empty customer price sheet detail view model.
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> AddCustomerPriceSheet(long customerId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/AddCustomerPriceSheetDetail?customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerPriceSheetDetailViewModel customerPriceSheetDetailViewModel = JsonConvert.DeserializeObject<CustomerPriceSheetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Add";
                    ViewBag.CustId = customerId;
                    return View("_AddCustomerPriceSheet", customerPriceSheetDetailViewModel);
                }
                else
                {
                    return View(new CustomerPriceSheetDetailViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Customer - AddCustomerPriceSheet  {ex.Message}");
                return View(new CustomerPriceSheetDetailViewModel());
            }
        }

        /// <summary>
        /// Saves or updates the customer price sheet details based on the provided data. 
        /// This method sends the customer price sheet details to the API for saving or updating.
        /// </summary>
        /// <param name="request">The <see cref="CustomerPriceSheetDetailViewModel"/> containing the details to be saved or updated.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the API response.
        /// If the operation is successful, the response will indicate success.
        /// If an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> SaveOrUpdateCustomerPriceSheet(CustomerPriceSheetDetailViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("CustomerPriceSheet/SaveCustomerPriceSheetDetail", requestBody, tokenValue);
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

                _logger.LogError($"Customer - SaveOrUpdateCustomerPriceSheet  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item classes based on the specified category ID and returns it as a JSON-formatted response.
        /// This method fetches item classes from the API and formats them as a list of <see cref="SelectListItem"/> objects.
        /// </summary>
        /// <param name="categoryId">The ID of the category for which item classes are to be retrieved.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the list of item classes as <see cref="SelectListItem"/> objects.
        /// If the operation is successful, it returns the data formatted as a list of <see cref="SelectListItem"/>.
        /// If an error occurs, it logs the error and returns a JSON response containing the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> FillItemClassDdl()
        {//TODO:Change Api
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
        /// Retrieves a list of items based on the specified item class ID and returns it as a JSON-formatted response.
        /// This method fetches items from the API and formats them as a list of <see cref="SelectListItem"/> objects.
        /// </summary>
        /// <param name="itemClassId">The ID of the item class for which items are to be retrieved.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the list of items as <see cref="SelectListItem"/> objects.
        /// If the operation is successful, it returns the data formatted as a list of <see cref="SelectListItem"/>.
        /// If an error occurs, it logs the error and returns a JSON response containing the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> FillItem(long itemClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemCode/FillItemCode?itemClassId=" + itemClassId, tokenValue);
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
                _logger.LogError($"ItemCodes - FillItem  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the customer price sheet data based on the provided details. 
        /// This method sends the customer price sheet data to the API for saving.
        /// </summary>
        /// <param name="request">The <see cref="CustomerPriceSheetViewModel"/> containing the details to be saved.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the API response.
        /// If the operation is successful, the response will indicate success.
        /// If an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> SaveCustomerPriceSheet(CustomerPriceSheetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("CustomerPriceSheet/SaveCustomerPriceSheet", requestBody, tokenValue);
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

                _logger.LogError($"Customer - SaveOrUpdateCustomerPriceSheet  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of a specific customer price sheet for editing based on the provided ID. 
        /// This method fetches the price sheet details from the API and returns the view for editing the price sheet.
        /// </summary>
        /// <param name="id">The ID of the customer price sheet to be edited.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> which renders the view for editing the customer price sheet.
        /// If the data is successfully retrieved, it populates the view model with the customer price sheet details.
        /// If the data is not found or an error occurs, it logs the error and returns a JSON response with the error message and status code, set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> EditCusPriceSheet(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/GetCustomerPriceSheetDetail?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerPriceSheetDetailViewModel customerPriceSheetDetailViewModel = JsonConvert.DeserializeObject<CustomerPriceSheetDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddCustomerPriceSheet", customerPriceSheetDetailViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Customer - EditCusPriceSheet  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approved status enumeration values for filtering purposes.
        /// This method fetches all values from the <see cref="ApprovedStatusEnum"/> enumeration, converts them to a list of <see cref="EnumModel"/> objects, and excludes the "Draft" status.
        /// </summary>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing a list of <see cref="EnumModel"/> objects, each representing an approved status enumeration value.
        /// The list includes the enumeration value and its name, except for the "Draft" status.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Deletes a customer price sheet based on the provided ID.
        /// This method sends a request to the API to delete the customer price sheet associated with the given ID.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the customer price sheet to be deleted.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the API response.
        /// If the operation is successful, the response will indicate success.
        /// If the operation fails or an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> DeleteCustomerPriceSheet(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("CustomerPriceSheet/DeleteCustomerPriceSheetDetail?id=" + id, tokenValue);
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
        /// Approves or rejects a customer price sheet based on the provided ID and status.
        /// This method sends a request to the API to update the approval status of the customer price sheet, including an optional reason for rejection.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the customer price sheet to be approved or rejected.</param>
        /// <param name="status">The approval status to be set for the customer price sheet. This value indicates whether the sheet is approved or rejected.</param>
        /// <param name="reason">An optional reason for rejection. This parameter is used only if the status indicates rejection.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the API response.
        /// If the operation is successful, the response will indicate success.
        /// If the operation fails or an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> ApproveReject(List<Guid> cIdS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = cIdS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("CustomerPriceSheet/ChangeApprovedStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        response.Message = $"Customer Price(s): {ApprovedName} status changed to {statusText} successfully.";
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Customer Price(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Customer Price(s): {ApprovedName} status changed to {statusText} successfully. " +
                                               $"Customer Price(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Customer Price(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Customer Price(s): {ApprovedName} status changed to {statusText} successfully.";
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
                _logger.LogError($"UOMforCustomerAndVendor - ApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of custom tax rates from the API and returns it as a JSON-formatted response.
        /// This method fetches custom tax rates data and returns it in the form of a list of <see cref="CustomTaxRatesListViewModel"/> objects.
        /// </summary>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the list of custom tax rates as <see cref="CustomTaxRatesListViewModel"/> objects.
        /// If the operation is successful, the response will include the list of custom tax rates.
        /// If the operation fails or an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        [HttpGet]
        public async Task<IActionResult> FillCustomTaxRates()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomTaxRates/FillCustomTaxRatesName", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    List<CustomTaxRatesListViewModel> data = JsonConvert.DeserializeObject<List<CustomTaxRatesListViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Customer - FillCustomTaxRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Populates the ViewBag with a list of customer sales tax types for use in views.
        /// This method retrieves the enumeration values for <see cref="CustomerSalesTaxTypeEnum"/> and converts them into a list of <see cref="SelectListItem"/> objects.
        /// The list is then stored in the ViewBag under the key "CustomerSalesTaxTypeList" for access in the view.
        /// </summary>
        public void FillCustomerSalesTaxTypeList()
        {
            List<SelectListItem> CustomerSalesTaxTypeList = Common.CommonHelper.GetEnumLists<CustomerSalesTaxTypeEnum>();
            ViewBag.CustomerSalesTaxTypeList = CustomerSalesTaxTypeList;
        }

        /// <summary>
        /// Retrieves a list of counties based on the provided state ID and returns it as a JSON-formatted response.
        /// This method sends a request to the API to get a list of counties for the specified state and converts the response into a list of <see cref="SelectListItem"/> objects.
        /// </summary>
        /// <param name="stateId">The unique identifier of the state for which counties are to be retrieved.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the list of counties as <see cref="SelectListItem"/> objects.
        /// If the operation is successful, the response will include the list of counties.
        /// If the operation fails or an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> FillCountyDdl(long stateId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/FillCountyByStateId?stateId=" + stateId, tokenValue);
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
                _logger.LogError($"Customer - FillCountyDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of cities based on the provided county ID and returns it as a JSON-formatted response.
        /// This method sends a request to the API to get a list of cities for the specified county and converts the response into a list of <see cref="SelectListItem"/> objects.
        /// </summary>
        /// <param name="countyId">The unique identifier of the county for which cities are to be retrieved.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the list of cities as <see cref="SelectListItem"/> objects.
        /// If the operation is successful, the response will include the list of cities.
        /// If the operation fails or an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> FillCityDdl(long countyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/FillCity?countyId=" + countyId, tokenValue);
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
                _logger.LogError($"Customer - FillCityDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the custom tax rate for a specific ID and returns it as a JSON-formatted response.
        /// This method sends a request to the API to get the tax rate for the specified ID and converts the response into a <see cref="decimal"/> value.
        /// </summary>
        /// <param name="id">The unique identifier for which the custom tax rate is to be retrieved.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the custom tax rate as a <see cref="decimal"/> value.
        /// If the operation is successful, the response will include the custom tax rate.
        /// If the operation fails or an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> CustomTaxRates(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomTaxRates/CustomTaxRates?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    response.Data = JsonConvert.DeserializeObject<decimal>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Customer - FillCustomTaxRates  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid columns for a specified grid name and returns it as a JSON-formatted response.
        /// This method sends a request to the API to get the grid columns for the specified grid name and returns the response as-is.
        /// </summary>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> containing the grid columns for the specified grid name.
        /// If the operation is successful and the data is not null, the response will include the grid columns.
        /// If the operation fails or an error occurs, the response will contain the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Customer", tokenValue);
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
                _logger.LogError($"Customer - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        //[HttpPost]
        /// <summary>
        /// Saves the dynamic grid columns for the "Customer" grid.
        /// This method accepts a list of <see cref="GridColumn"/> objects, which represent the grid columns to be saved. 
        /// It sends this data to the API and returns the response as a JSON-formatted result.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved. If the list is empty, a default response is returned.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> indicating the success or failure of the operation. 
        /// If the operation is successful, the response will include the result from the API.
        /// If the list of columns is empty, the response will contain a default value of 0.
        /// If the operation fails or an error occurs, the response will include the error message and status code, with the status code set to 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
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
                agc.GridName = "Customer";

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
                _logger.LogError($"Customer - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customers to be used in a dropdown filter.
        /// This method fetches customer data from an API and returns it as a JSON-formatted list of <see cref="SelectListItem"/> objects.
        /// </summary>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> that contains a list of <see cref="SelectListItem"/> objects representing customers if the request is successful. 
        /// If the request fails or there is no data, the response will include the API response.
        /// If an error occurs, the response will include an error message and a status code of 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        [HttpGet]
        public async Task<IActionResult> CustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllCustomersList", tokenValue);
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
                _logger.LogError($"AFENumber - CustomerFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of unit of measure options for a specified customer and employee category status.
        /// This method fetches data from an API and returns it as a JSON-formatted list of <see cref="SelectListItem"/> objects.
        /// </summary>
        /// <param name="customerId">The ID of the customer for which the unit of measure options are to be retrieved.</param>
        /// <param name="isEmployeeCategory">A boolean indicating whether the unit of measure is related to employee category.</param>
        /// <returns>
        /// Returns a JSON-formatted <see cref="IActionResult"/> that contains a list of <see cref="SelectListItem"/> objects representing unit of measure options if the request is successful.
        /// If the request fails or there is no data, the response will include the API response.
        /// If an error occurs, the response will include an error message and a status code of 500 (Internal Server Error).
        /// </returns>
        /// <exception cref="Exception">Logs and returns the exception if any error occurs while processing the request.</exception>
        public async Task<IActionResult> FillUnitofMeasure(long customerId, bool isEmployeeCategory)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/FillUnitofMeasure?customerId=" + customerId + "&isEmployeeCategory=" + isEmployeeCategory, tokenValue);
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
                _logger.LogError($"Customer - FillUnitofMeasure  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Returns a partial view for adding a payment term, pre-populated with the specified vendor ID.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor for which the payment term is to be added.</param>
        /// <returns>
        /// Returns a <see cref="PartialViewResult"/> containing the partial view named "_AddPaymentTerm",
        /// pre-populated with a <see cref="PaymentTermViewModel"/> that includes the specified vendor ID.
        /// If an exception occurs, the method logs the error and still returns the partial view with the vendor ID.
        /// </returns>
        /// <exception cref="Exception">Logs and returns the partial view with the vendor ID if an error occurs.</exception>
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
                _logger.LogError($"Customer - AddPaymentTerm  {ex}");
                PaymentTermViewModel paymentTermViewModel = new PaymentTermViewModel
                {
                    VendorId = vendorId
                };
                return PartialView("_AddPaymentTerm", paymentTermViewModel);
            }
        }

        /// <summary>
        /// Saves or updates payment terms for a specified vendor.
        /// </summary>
        /// <param name="request">The <see cref="PaymentTermViewModel"/> containing payment term details and vendor ID.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> indicating the outcome of the save operation. If the vendor ID is zero, 
        /// it returns a message indicating that the save operation was unsuccessful. Otherwise, it sends a request to 
        /// save the payment terms and returns the API response. If an error occurs, it logs the error and returns an 
        /// internal server error response.
        /// </returns>
        /// <exception cref="Exception">Logs the error and returns an internal server error response if an exception occurs.</exception>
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
                response = await _apiHelper.PostAsync("PaymentTerm/CustomerSave", requestBody, tokenValue);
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
                _logger.LogError($"Customer - SavePaymentTerms  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item codes for a specified customer.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom item codes are to be retrieved.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects representing 
        /// the item codes. If the API response is successful and contains data, it returns the data as JSON. 
        /// If the API response is not successful, it returns the response. If an error occurs, it logs the error 
        /// and returns an internal server error response.
        /// </returns>
        /// <exception cref="Exception">Logs the error and returns an internal server error response if an exception occurs.</exception>
        [HttpGet]
        public async Task<IActionResult> CPSItemCodeFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/CPSItemCodeFilter?customerId=" + customerId, tokenValue);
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
                _logger.LogError($"Customer - CPSItemCodeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item descriptions for a specified customer.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom item descriptions are to be retrieved.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects representing 
        /// the item descriptions. If the API response is successful and contains data, it returns the data as JSON. 
        /// If the API response is not successful, it returns the response. If an error occurs, it logs the error 
        /// and returns an internal server error response.
        /// </returns>
        /// <exception cref="Exception">Logs the error and returns an internal server error response if an exception occurs.</exception>
        [HttpGet]
        public async Task<IActionResult> CPSItemDescFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/CPSItemDescFilter?customerId=" + customerId, tokenValue);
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
                _logger.LogError($"Customer - CPSItemDescFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item categories for a specified customer.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom item categories are to be retrieved.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects representing 
        /// the item categories. If the API response is successful and contains data, it returns the data as JSON. 
        /// If the API response is not successful, it returns the response. If an error occurs, it logs the error 
        /// and returns an internal server error response.
        /// </returns>
        /// <exception cref="Exception">Logs the error and returns an internal server error response if an exception occurs.</exception>
        [HttpGet]
        public async Task<IActionResult> CPSItemCategoryFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/CPSItemCategoryFilter?customerId=" + customerId, tokenValue);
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
                _logger.LogError($"Customer - CPSItemCategoryFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item classes for a specified customer.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom item classes are to be retrieved.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects representing 
        /// the item classes. If the API response is successful and contains data, it returns the data as JSON. 
        /// If the API response is not successful, it returns the response. If an error occurs, it logs the error 
        /// and returns an internal server error response.
        /// </returns>
        /// <exception cref="Exception">Logs the error and returns an internal server error response if an exception occurs.</exception>
        [HttpGet]
        public async Task<IActionResult> CPSItemClassFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/CPSItemClassFilter?customerId=" + customerId, tokenValue);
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
                _logger.LogError($"Customer - CPSItemClassFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of units of measure (UOM) for a specified customer.
        /// </summary>
        /// <param name="customerId">The ID of the customer for whom units of measure are to be retrieved.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects representing 
        /// the units of measure. If the API response is successful and contains data, it returns the data as JSON. 
        /// If the API response is not successful, it returns the response. If an error occurs, it logs the error 
        /// and returns an internal server error response.
        /// </returns>
        /// <exception cref="Exception">Logs the error and returns an internal server error response if an exception occurs.</exception>
        [HttpGet]
        public async Task<IActionResult> CPSUOMFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CustomerPriceSheet/CPSUOMFilter?customerId=" + customerId, tokenValue);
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
                _logger.LogError($"Customer - CPSUOMFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of taxable options for customer price sheets, specifically "Yes" or "No".
        /// </summary>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects representing
        /// the taxable options. The options are generated by the <see cref="CommonMethods.YesNoDropDownList"/> method.
        /// </returns>
        [HttpGet]
        public IActionResult CPSTaxableFilter()
        {
            List<SelectListItem> billabeList = CommonMethods.YesNoDropDownList();
            return Json(billabeList);
        }

        /// <summary>
        /// Returns a file for download, specifically an Excel spreadsheet template for holiday import.
        /// </summary>
        /// <returns>
        /// A <see cref="FileResult"/> containing the file to be downloaded.
        /// The file is an Excel spreadsheet with the content type "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet".
        /// </returns>
        /// <remarks>
        /// This method constructs the full path to the Excel file located in the "SampleFiles" directory under the application's content root path.
        /// It reads the file into a byte array and returns it as a <see cref="FileResult"/> with the appropriate MIME type for Excel files.
        /// The filename for the downloaded file is "HolidayImport.xlsx".
        /// </remarks>
        public FileResult DownloadFile()
        {
            var filename = "CustomerPriceSheet_sample.xlsx";
            string path = _hostEnvironment.ContentRootPath + @"\SampleFiles";
            var fullPath = Path.Combine(path, filename);
            var myfile = System.IO.File.ReadAllBytes(fullPath);
            return File(myfile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);

        }

        /// <summary>
        /// Handles the upload and processing of an Excel file to import customer price data.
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
        /// <see cref="HolidayMasterViewModel"/> object. The extracted data is then sent to an API for saving.
        /// If the file is valid and the data is successfully saved, a success response is returned.
        /// Otherwise, appropriate error messages are returned for invalid file types or missing files.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> UploadExcel(IFormFile files, Guid CustomerPriceSheetId, long CustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (files != null)
                {
                    var expectedColumns = new List<string> { "Item Name", /*"Item Description", "Item Category",*/ /*"Item Class",*/ "Unit of Measure", "Price ($)", "Taxable", "Item Id" }; // Expected column names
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

                            List<CustomerPriceSheetDetailListViewModel> custpriceViewModels = new List<CustomerPriceSheetDetailListViewModel>();

                            string ItemName = string.Empty;
                            //string ItemDesc = string.Empty;
                            //string ItemCat = string.Empty;
                            //string ItemClass = string.Empty;
                            string UOM = string.Empty;
                            string Price = string.Empty;
                            string IsTaxable = string.Empty;
                            string ItemId = string.Empty;

                            for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                            {
                                IRow row = sheet.GetRow(rowNo);

                                ItemName = row.GetCell(headerNames["Item Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Item Name"])) : null;
                                //ItemDesc = row.GetCell(headerNames["Item Description"]) != null ? Convert.ToString(row.GetCell(headerNames["Item Description"])) : null;
                                //ItemCat = row.GetCell(headerNames["Item Category"]) != null ? Convert.ToString(row.GetCell(headerNames["Item Category"])) : null;
                                //ItemClass = row.GetCell(headerNames["Item Class"]) != null ? Convert.ToString(row.GetCell(headerNames["Item Class"])) : null;
                                UOM = row.GetCell(headerNames["Unit of Measure"]) != null ? Convert.ToString(row.GetCell(headerNames["Unit of Measure"])) : null;
                                Price = row.GetCell(headerNames["Price ($)"]) != null ? Convert.ToString(row.GetCell(headerNames["Price ($)"])) : null;
                                IsTaxable = row.GetCell(headerNames["Taxable"]) != null ? Convert.ToString(row.GetCell(headerNames["Taxable"])) : null;
                                ItemId = row.GetCell(headerNames["Item Id"]) != null ? Convert.ToString(row.GetCell(headerNames["Item Id"])) : null;

                                //decimal myDate = decimal.Parse(Price);

                                CustomerPriceSheetDetailListViewModel cpsd = new CustomerPriceSheetDetailListViewModel();
                                cpsd.ItemName = ItemName;
                                //cpsd.ItemDescription = ItemDesc;
                                //cpsd.ItemCategoryName = ItemCat;
                                //cpsd.ItemClassName = ItemClass;
                                cpsd.UnitOfMeasureName = UOM;
                                cpsd.Price = !string.IsNullOrEmpty(Price) ? Convert.ToDecimal(Price) : 0;
                                cpsd.Taxable = !string.IsNullOrEmpty(IsTaxable) ? new CultureInfo("en-US").TextInfo.ToTitleCase(IsTaxable) : "No";
                                cpsd.ItemCodeId = !string.IsNullOrEmpty(ItemId) ? Guid.Parse(ItemId) : Guid.Empty;

                                custpriceViewModels.Add(cpsd);
                            }

                            if (custpriceViewModels.Count() > 0)
                            {
                                CustomerPriceSheetImportModel searchRequest = new CustomerPriceSheetImportModel
                                {
                                    customerId = CustomerId,
                                    customerPriceSheetId = CustomerPriceSheetId,
                                    customerPriceSheetList = custpriceViewModels
                                };

                                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                                response = await _apiHelper.PostAsync("CustomerPriceSheet/ImportExcelSave", requestBody, tokenValue);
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
                _logger.LogError($"Customer - UploadExcel  {ex}");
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



        public async Task<IActionResult> GetItems(long customerId, string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync($"CustomerPriceSheet/GetItems?customerId={customerId}&searchTerm={searchTerm}&page={page}&pageSize={pageSize}", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemCodePaginationModel itemList = JsonConvert.DeserializeObject<ItemCodePaginationModel>(
                        response.Data.ToString(),
                        new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    return Json(itemList);
                }
                else
                {
                    return Json(new ItemCodePaginationModel());
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Customer - GetItems  {ex.Message}");
                return Json(response);
            }
        }


        public byte[] FileContents { get; set; }

        public async Task<ActionResult> ExportAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();

            request.PageSize = int.MaxValue;
            request.Page = 1;

            Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
            {
                searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                CustomerId = customerId
            };

            string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            response = await _apiHelper.PostAsync("CustomerPriceSheet/GetAllCustomerPriceSheetDetail", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                CustomerPriceSheetDetailListViewModelData objDataResponse = JsonConvert.DeserializeObject<CustomerPriceSheetDetailListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Item Id", typeof(Guid));
                dataTable.Columns.Add("Item Name", typeof(string));
                //dataTable.Columns.Add("Item Description", typeof(string));
                //dataTable.Columns.Add("Item Category", typeof(string));
                //dataTable.Columns.Add("Item Class", typeof(string));
                dataTable.Columns.Add("Unit of Measure", typeof(string));
                dataTable.Columns.Add("Price ($)", typeof(decimal));
                dataTable.Columns.Add("Taxable", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[5];
                    values[0] = item.ItemCodeId;
                    values[1] = item.ItemCodeName;
                    //values[2] = item.ItemDescription;
                    //values[3] = item.ItemCategoryName;
                    //values[4] = item.ItemClassName;
                    values[2] = item.UnitOfMeasureName;
                    values[3] = item.Price;
                    values[4] = item.Taxable;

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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CustomerPriceSheet.xlsx");
            }
            else
            {
                return null;
            }
        }
        public async Task<ActionResult> ExportAllCustomer([DataSourceRequest] DataSourceRequest request, string SearchText)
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

            response = await _apiHelper.PostAsync("Customer/GetAllCustomer", requestBody, tokenValue);

            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                CustomerViewModelData objDataResponse = JsonConvert.DeserializeObject<CustomerViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Customer/ Company Name", typeof(string));
                dataTable.Columns.Add("Phone", typeof(string));
                dataTable.Columns.Add("Email", typeof(string));
                dataTable.Columns.Add("Invoice File Type", typeof(string));
                dataTable.Columns.Add("Description / Note", typeof(string));
                dataTable.Columns.Add("Address", typeof(string));
                dataTable.Columns.Add("State", typeof(string));
                dataTable.Columns.Add("County", typeof(string));
                dataTable.Columns.Add("City", typeof(string));
                dataTable.Columns.Add("Zip Code", typeof(string));
                dataTable.Columns.Add("Show UOM Time In Invoice", typeof(string));
                dataTable.Columns.Add("Overtime Rate Enabled", typeof(string));
                dataTable.Columns.Add("Overtime Rate", typeof(string));
                dataTable.Columns.Add("Customer Sales Tax Type", typeof(string));
                dataTable.Columns.Add("Custom Tax Name", typeof(string));
                dataTable.Columns.Add("Payment Terms", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[16];
                    values[0] = item.CustomerName;
                    values[1] = item.Phone;
                    values[2] = item.Email;
                    values[3] = CommonMethods.GetEnumDescription<InvoiceFileTypeEnum>(item.InvoiceFileTypeId);
                    values[4] = item.Address;
                    values[5] = item.Description;
                    values[6] = item.State;
                    values[7] = item.County;
                    values[8] = item.City;
                    values[9] = item.ZipCode;
                    values[10] = item.IsShowUOMStartEndDateInInvoice ? "Yes" : "No";
                    values[11] = item.OvertimeRateEnabled ? "Yes" : "No";
                    values[12] = item.OvertimeRate;
                    values[13] = item.CustomerSalesTaxTypeId == 0 ? "" : CommonMethods.GetEnumDescription<CustomerSalesTaxTypeEnum>(item.CustomerSalesTaxTypeId);
                    values[14] = item.CustomTaxRate;
                    values[15] = item.PaymentCycle;
                    dataTable.Rows.Add(values);
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add(dataTable, "Data");
                    worksheet.Columns().AdjustToContents();
                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        FileContents = stream.ToArray();
                    }
                }

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Customer.xlsx");
            }
            else
            {
                return null;
            }
        }

        [HttpPost]
        public async Task<IActionResult> CustomerUploadExcel(IFormFile files)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (files != null)
                {
                    var expectedColumns = new List<string> { "Customer/ Company Name", "Phone", "Email", "Invoice File Type", "Description / Note", "Address", "State", "County", "City", "Zip Code", "Show UOM Time In Invoice", "Overtime Rate Enabled", "Overtime Rate", "Customer Sales Tax Type", "Custom Tax Name", "Payment Terms" };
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

                            List<CustomerViewModelExcelViewModel> customerList = new List<CustomerViewModelExcelViewModel>();



                            // "Overtime Rate", "Overtime Rate Value", "Customer Sales Tax Type", "Custom Tax Name", "Payment Terms" };
                            for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                            {
                                IRow row = sheet.GetRow(rowNo);
                                decimal overTimeRateValue = 0;
                                if (row.GetCell(headerNames["Overtime Rate Enabled"]) != null && Convert.ToString(row.GetCell(headerNames["Overtime Rate Enabled"])).ToLower() == "yes")
                                {
                                    if (row.GetCell(headerNames["Overtime Rate"]) != null)
                                    {
                                        decimal.TryParse(Convert.ToString(row.GetCell(headerNames["Overtime Rate"])), out overTimeRateValue);
                                    }
                                }
                                ;
                                customerList.Add(new CustomerViewModelExcelViewModel
                                {
                                    CustomerName = row.GetCell(headerNames["Customer/ Company Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Customer/ Company Name"])) : null,
                                    Phone = row.GetCell(headerNames["Phone"]) != null ? Convert.ToString(row.GetCell(headerNames["Phone"])) : null,
                                    Email = row.GetCell(headerNames["Email"]) != null ? Convert.ToString(row.GetCell(headerNames["Email"])) : null,
                                    InvoiceFileType = row.GetCell(headerNames["Invoice File Type"]) != null ? Convert.ToString(row.GetCell(headerNames["Invoice File Type"])) : null,
                                    Description = row.GetCell(headerNames["Description / Note"]) != null ? Convert.ToString(row.GetCell(headerNames["Description / Note"])) : null,
                                    Address = row.GetCell(headerNames["Address"]) != null ? Convert.ToString(row.GetCell(headerNames["Address"])) : null,
                                    State = row.GetCell(headerNames["State"]) != null ? Convert.ToString(row.GetCell(headerNames["State"])) : null,
                                    County = row.GetCell(headerNames["County"]) != null ? Convert.ToString(row.GetCell(headerNames["County"])) : null,
                                    City = row.GetCell(headerNames["City"]) != null ? Convert.ToString(row.GetCell(headerNames["City"])) : null,
                                    ZipCode = row.GetCell(headerNames["Zip Code"]) != null ? Convert.ToString(row.GetCell(headerNames["Zip Code"])) : null,
                                    IsShowUOMStartEndDateInInvoice = row.GetCell(headerNames["Show UOM Time In Invoice"]) != null ? Convert.ToString(row.GetCell(headerNames["Show UOM Time In Invoice"])) : null,
                                    OvertimeRateEnabled = row.GetCell(headerNames["Overtime Rate Enabled"]) != null ? Convert.ToString(row.GetCell(headerNames["Overtime Rate Enabled"])) : null,
                                    OvertimeRate = overTimeRateValue,
                                    CustomerSalesTaxType = row.GetCell(headerNames["Customer Sales Tax Type"]) != null ? Convert.ToString(row.GetCell(headerNames["Customer Sales Tax Type"])) : null,
                                    CustomTaxRates = row.GetCell(headerNames["Custom Tax Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Custom Tax Name"])) : null,
                                    PaymentCycle = row.GetCell(headerNames["Payment Terms"]) != null ? Convert.ToString(row.GetCell(headerNames["Payment Terms"])) : null,
                                });

                            }

                            if (customerList.Count() > 0)
                            {

                                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                                string requestBody = JsonConvert.SerializeObject(customerList, Formatting.Indented);
                                response = await _apiHelper.PostAsync("Customer/ImportExcelSave", requestBody, tokenValue);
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
                _logger.LogError($"Customer - CustomerUploadExcel  {ex}");
                return Json(response);

            }
            return Json(response);
        }


        public IActionResult AddCustomerAttachment(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerAttachmentViewModel model = new CustomerAttachmentViewModel();
                model.CustomerId = customerId;
                return PartialView("_Attachments", model);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Customer - AddCustomerAttachment  {ex.Message}");
                throw;
            }
        }

        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> AllDelete(List<long> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                string requestBody = JsonConvert.SerializeObject(ids, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Customer/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"Customer - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

    }
}
