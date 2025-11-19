using ClosedXML.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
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
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class EmployeeController : Controller
    {
        private readonly ILogger<EmployeeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IWebHostEnvironment _env;
        public byte[] FileContents { get; set; }
        public EmployeeController(ILogger<EmployeeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IWebHostEnvironment env)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Retrieves a list of all Employee based on the specified search criteria and role ID.
        /// </summary>
        /// <param name="request">The data source request containing paging, sorting, and filtering information.</param>
        /// <param name="SearchText">The text to search for within user data. If null or empty, no search text is applied.</param>
        /// <param name="roleId">The role ID to filter Employee by. Defaults to 0 if not specified.</param>
        /// <returns>
        /// A JSON result containing a data source result with the list of Employee and the total count. 
        /// If the operation fails, returns a JSON response indicating the failure.
        /// If an exception occurs, logs the error and returns the response.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllEmployee([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("Employee/GetAllEmployee", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeesModelData userListModel = JsonConvert.DeserializeObject<EmployeesModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    List<EmployeesViewModel> objDataResponse = userListModel.Data;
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
        /// Loads the view for adding a new Employee, including necessary model data and configurations.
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
        public async Task<IActionResult> Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            response = await _apiHelper.GetAsync("Employee/Add", tokenValue);

            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                var userModel = JsonConvert.DeserializeObject<EmployeesViewModel>(response.Data.ToString());
                userModel.IsShowSaveButton = true;
                ViewBag.IsAddUpdateText = "Save";
                ViewBag.IsViewOnly = false;
                return View("Add", userModel);
            }
            else
            {
                EmployeesViewModel userModel = new EmployeesViewModel
                {
                    IsShowSaveButton = true
                };
                ViewBag.IsAddUpdateText = "Save";
                ViewBag.IsViewOnly = false;
                return View("Add", userModel);
            }
        }

        /// <summary>
        /// Saves or updates a Employee record based on the provided EmployeesViewModel request.
        /// </summary>
        /// <param name="request">The EmployeesViewModel object containing user details and role mappings.</param>
        /// <returns>
        /// JSON response indicating the success or failure of the operation.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> SaveOrUpdate(EmployeesViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Employee/Save", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    if (request.ID == Guid.Empty)
                        TempData["Message"] = response.Message;
                    else
                        TempData["Message"] = "";
                    return Json(response);
                }
                else
                {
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

                _logger.LogError($"EmployeeController - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the Employee details for editing based on the provided user ID.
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
        public async Task<IActionResult> Edit(string Id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Employee/Edit?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeesViewModel userModel = JsonConvert.DeserializeObject<EmployeesViewModel>(response.Data.ToString());
                    userModel.IsShowSaveButton = true;
                    ViewBag.IsAddUpdateText = "Update";

                    return View("Add", userModel);
                }
                else
                {
                    return View("Add", new EmployeesViewModel());
                }
            }
            catch (Exception)
            {
                return View("Add", new EmployeesViewModel());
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
        public async Task<IActionResult> DetailView(string Id)
        {
            try
            {
                ViewData["ViewOnly"] = true;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Employee/Edit?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeesViewModel userModel = JsonConvert.DeserializeObject<EmployeesViewModel>(response.Data.ToString());
                    foreach (var selectedroleIdValue in userModel.userRoles)
                    {
                        foreach (var item in userModel.Roles)
                        {
                            if (selectedroleIdValue == item.Value)
                                item.Selected = true;
                        }
                    }
                    return View("DetailView", userModel);
                }
                else
                {
                    return View("DetailView", new EmployeesViewModel());
                }
            }
            catch (Exception)
            {
                return View("DetailView", new EmployeesViewModel());
            }
        }


        /// <summary>
        /// Deletes a Employee based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the Employee to be deleted.</param>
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
                response = await _apiHelper.DeleteAsync("Employee/Delete?Id=" + Id, tokenValue);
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

                _logger.LogError($"EmployeeController - Delete  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> EmployeeApproveReject(List<Guid> uidS, int status, string reason = "")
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
                response = await _apiHelper.PostAsync("Employee/ChangeApprovedStatus", requestBody, tokenValue);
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
                agc.GridName = "Employee";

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
        public async Task<IActionResult> GetBranchMappingData(List<string> branchLocationIdss)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string branchLocationIds = string.Join(",", branchLocationIdss);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Employee/FillBranchMappingData?branchLocationIds=" + branchLocationIds, tokenValue);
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
                _logger.LogError($"Employee - GetBranchMappingData  {ex}");
                return Json(response);
            }
        }

        public async Task<ActionResult> ExportAllEmployee([DataSourceRequest] DataSourceRequest request, string SearchText)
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

            response = await _apiHelper.PostAsync("Employee/GetAllEmployee", requestBody, tokenValue);

            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                EmployeesModelData objDataResponse = JsonConvert.DeserializeObject<EmployeesModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Employee Name", typeof(string));
                dataTable.Columns.Add("Employee Title", typeof(string));
                dataTable.Columns.Add("EmailId", typeof(string));
                dataTable.Columns.Add("Phone Number", typeof(string));
                dataTable.Columns.Add("Branch Name", typeof(string));
                dataTable.Columns.Add("Department", typeof(string));
                dataTable.Columns.Add("Supervisor Name", typeof(string));
                dataTable.Columns.Add("Ticket Billing Access", typeof(string));
                dataTable.Columns.Add("Pay Schedule Type", typeof(string));
                dataTable.Columns.Add("Hourly Pay Rate", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[10];
                    values[0] = item.FullName;
                    values[1] = item.EmployeeTitle;
                    values[2] = item.EmailId;
                    values[3] = item.PhoneNumber;
                    values[4] = item.BranchName;
                    values[5] = item.Department;
                    values[6] = item.SupervisorName;
                    values[7] = item.BillingAccess ;
                    values[8] = item.PayScheduleType;
                    values[9] = item.HourlyPayRate;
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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Employee.xlsx");
            }
            else
            {
                return null;
            }
        }

        [HttpPost]
        public async Task<IActionResult> EmployeeUploadExcel(IFormFile files)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (files != null)
                {
                    var expectedColumns = new List<string>
            {
                "Employee Name", "Employee Title", "Email", "Phone Number", "Branch Name",
                "Department", "Supervisor Name", "Ticket Billing Access","Pay Schedule Type", "Hourly Pay Rate"
            };
                    var actualColumns = new List<string>();

                    IWorkbook workbook;
                    var supportedTypes = new[] { "xls", "xlsx" };
                    var fileExt = Path.GetExtension(files.FileName).Replace(".", "");

                    if (!supportedTypes.Contains(fileExt))
                    {
                        return Json(new { StatusCode = 400, Message = "Please select a valid file." });
                    }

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
                        IRow headerRow = sheet.GetRow(0);
                        var headerNames = new Dictionary<string, int>();

                        // Extract column names and store their index positions
                        for (int col = 0; col < headerRow.Cells.Count; col++)
                        {
                            string headerName = headerRow.GetCell(col).ToString();
                            headerNames[headerName] = col;
                            actualColumns.Add(headerName.Trim());
                        }

                        // Validate columns and check for missing columns
                        var columnValidationResult = ValidateColumnNames(expectedColumns, actualColumns);
                        if (!string.IsNullOrEmpty(columnValidationResult))
                        {
                            response.Code = (int)HttpStatusCode.InternalServerError;
                            response.Message = columnValidationResult;
                            return Json(response);
                        }

                        List<EmployeeViewModelExcel> employeeList = new List<EmployeeViewModelExcel>();

                        for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                        {
                            IRow row = sheet.GetRow(rowNo);
                            decimal hourlyRate = 0;

                            if (row.GetCell(headerNames["Hourly Pay Rate"]) != null)
                            {
                                decimal.TryParse(Convert.ToString(row.GetCell(headerNames["Hourly Pay Rate"])), out hourlyRate);
                            }

                            employeeList.Add(new EmployeeViewModelExcel
                            {
                                EmployeeName = row.GetCell(headerNames["Employee Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Employee Name"])) : null,
                                EmployeeTitle = row.GetCell(headerNames["Employee Title"]) != null ? Convert.ToString(row.GetCell(headerNames["Employee Title"])) : null,
                                Email = row.GetCell(headerNames["Email"]) != null ? Convert.ToString(row.GetCell(headerNames["Email"])) : null,
                                PhoneNumber = row.GetCell(headerNames["Phone Number"]) != null ? Convert.ToString(row.GetCell(headerNames["Phone Number"])) : null,
                                BranchName = row.GetCell(headerNames["Branch Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Branch Name"])) : null,
                                Department = row.GetCell(headerNames["Department"]) != null ? Convert.ToString(row.GetCell(headerNames["Department"])) : null,
                                SupervisorName = row.GetCell(headerNames["Supervisor Name"]) != null ? Convert.ToString(row.GetCell(headerNames["Supervisor Name"])) : null,
                                TicketBillingAccess = row.GetCell(headerNames["Ticket Billing Access"]) != null ? Convert.ToString(row.GetCell(headerNames["Ticket Billing Access"])) : null,
                                PayScheduleType = row.GetCell(headerNames["Pay Schedule Type"]) != null ? Convert.ToString(row.GetCell(headerNames["Pay Schedule Type"])) : null,
                                HourlyPayRate = hourlyRate
                            });
                        }

                        if (employeeList.Count > 0)
                        {
                            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                            string requestBody = JsonConvert.SerializeObject(employeeList, Formatting.Indented);
                            response = await _apiHelper.PostAsync("Employee/ImportExcelSave", requestBody, tokenValue);
                            return Json(response);
                        }

                        return Json(response);
                    }
                    catch (Exception ex)
                    {
                        response.Code = (int)HttpStatusCode.InternalServerError;
                        response.Message = ex.Message;
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please select a file.";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"Employee - EmployeeUploadExcel  {ex}");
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
    }
}
