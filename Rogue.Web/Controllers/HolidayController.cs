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
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class HolidayController : Controller
    {
        private readonly ILogger<HolidayController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private IWebHostEnvironment _hostEnvironment;

        public HolidayController(ILogger<HolidayController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IWebHostEnvironment environment)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _hostEnvironment = environment;
        }

        /// <summary>
        /// Retrieves and displays the grid view columns for the "Holiday" management page.
        /// </summary>
        /// <returns>
        /// The view for the "Holiday" management page. It sets the <see cref="ViewBag.CloumnList"/> with the list of grid columns dynamically 
        /// retrieved from the API. If the retrieval fails or no data is found, <see cref="ViewBag.CloumnList"/> is set to null.
        /// </returns>
        /// <remarks>
        /// This method uses the user's token for authentication to fetch grid view column configuration from the "Common/GetGridViewColumnDynamic" 
        /// endpoint. The retrieved data is deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> and passed to the view.
        /// In case of failure, it initializes the <see cref="ViewBag.CloumnList"/> with null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Holiday", tokenValue);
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
        /// Saves the grid column configuration for the "Holiday" management page.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. If <paramref name="columnList"/> is empty, it returns a response 
        /// with a data value of 0. Otherwise, it posts the grid column data to the "Common/SaveGridColumn" API endpoint and returns the 
        /// API response.
        /// </returns>
        /// <remarks>
        /// This method constructs an <see cref="AddGirdColumn"/> object with the provided grid columns and the grid name "Holiday". It then 
        /// serializes this object to JSON and sends it to the API for saving. The user's authentication token is used to authorize the request.
        /// In case of an exception, the error is logged and the response returned indicates failure.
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
                agc.GridName = "Holiday";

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
                _logger.LogError($"Holiday - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the "Holiday" management page.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column configuration. If the request is successful, the JSON response will include the column 
        /// configuration data. If the request fails or if no data is available, the JSON response will reflect the failure or lack of data.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "Common/GetGridViewColumnDynamic" API endpoint to retrieve the current grid column settings 
        /// for the "Holiday" page. The request includes the user's authentication token. If the API call succeeds and returns data, it is 
        /// included in the JSON response. In case of an exception, the error is logged, and the response will indicate failure or an empty result.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Holiday", tokenValue);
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
                _logger.LogError($"Holiday - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of holidays based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters, including paging, sorting, and filtering information.</param>
        /// <param name="SearchText">The search text used to filter the list of holidays. If not provided or is empty, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing the holiday data. If the request is successful, the JSON response will include a data source result with 
        /// the list of holidays and the total count. If the request fails or if no data is found, the JSON response will indicate failure or an empty result.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the "Holiday/GetAllHolidays" API endpoint to retrieve the list of holidays based on the search text 
        /// and data source request parameters. The request includes the user's authentication token. If the API call succeeds and returns data, 
        /// it is formatted into a `DataSourceResult` object containing the holiday data and total count, which is then included in the JSON response. 
        /// In case of an exception, the error is logged, and the response will reflect failure or an empty result.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetHoliday([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("Holiday/GetAllHolidays", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    HolidayMasterViewModelData objDataResponse = JsonConvert.DeserializeObject<HolidayMasterViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Holiday - GetHoliday  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the view for adding a new holiday.
        /// </summary>
        /// <returns>
        /// A view containing an empty `HolidayMasterViewModel` instance, initialized with the current date.
        /// </returns>
        /// <remarks>
        /// This method creates a new instance of `HolidayMasterViewModel` and sets the `Date` property to the current date. 
        /// The view presented by this method is used for entering details of a new holiday. Access to this action is restricted by 
        /// user permissions, as indicated by the `ValidateUserPermission` attribute with the "Add" permission.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public IActionResult AddHoliday()
        {
            HolidayMasterViewModel holidayMasterViewModel = new HolidayMasterViewModel();
            holidayMasterViewModel.Date = DateTime.Now;
            return View(holidayMasterViewModel);
        }

        /// <summary>
        /// Saves or updates a holiday record based on the provided details.
        /// </summary>
        /// <param name="request">The holiday details to be saved or updated.</param>
        /// <returns>
        /// A JSON result containing the status of the operation. If successful, it returns the API response. 
        /// Otherwise, it returns the error response.
        /// </returns>
        /// <remarks>
        /// This method serializes the `HolidayMasterViewModel` instance into a JSON string and sends it to the "Holiday/Save" API endpoint.
        /// The API token is obtained from the user's claims. If the API call is successful and returns data, the response is returned as JSON. 
        /// If any errors occur during the process, the method catches the exception, logs it, and returns an internal server error response as JSON.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(HolidayMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("Holiday/Save", requestBody, tokenValue);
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

                _logger.LogError($"Holiday - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a holiday record for editing.
        /// </summary>
        /// <param name="Id">The ID of the holiday record to be edited.</param>
        /// <returns>
        /// A view containing the details of the specified holiday for editing. 
        /// If an error occurs, it returns an internal server error response as JSON.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "Holiday/Edit" API endpoint to fetch the details of the holiday record identified by the provided ID.
        /// The response is deserialized into a `HolidayMasterViewModel` and passed to the "AddHoliday" view.
        /// If the API call is successful and data is retrieved, it returns the view with the holiday details.
        /// If the API call fails or an exception is thrown, the method logs the error and returns an internal server error response as JSON.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Holiday/Edit?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    HolidayMasterViewModel holidayMasterViewModel = JsonConvert.DeserializeObject<HolidayMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("AddHoliday", holidayMasterViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Holiday - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the details of a specific holiday record.
        /// </summary>
        /// <param name="Id">The ID of the holiday record to be displayed.</param>
        /// <returns>
        /// A view containing the details of the specified holiday.
        /// If an error occurs, it returns an internal server error response as JSON.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "Holiday/Edit" API endpoint to fetch the details of the holiday record identified by the provided ID.
        /// The response is deserialized into a `HolidayMasterViewModel` and passed to the view for display.
        /// If the API call is successful and data is retrieved, it returns the view with the holiday details.
        /// If the API call fails or an exception is thrown, the method logs the error and returns an internal server error response as JSON.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Holiday/Edit?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    HolidayMasterViewModel holidayMasterViewModel = JsonConvert.DeserializeObject<HolidayMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(holidayMasterViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Holiday - DetailView  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes a specific holiday record.
        /// </summary>
        /// <param name="Id">The ID of the holiday record to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the delete operation.
        /// If an error occurs, it returns an internal server error response as JSON.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the "Holiday/Delete" API endpoint to remove the holiday record identified by the provided ID.
        /// The response is evaluated to determine if the operation was successful. If the API call is successful and the response code is OK, the method returns the response as JSON.
        /// If the API call fails or an exception is thrown, the method logs the error and returns an internal server error response as JSON.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("Holiday/Delete?Id=" + Id, tokenValue);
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

                _logger.LogError($"Holiday - Delete  {ex.Message}");
                return Json(response);
            }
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
            var filename = "HolidayImport.xlsx";
            string path = _hostEnvironment.ContentRootPath + @"\SampleFiles";
            var fullPath = Path.Combine(path, filename);
            var myfile = System.IO.File.ReadAllBytes(fullPath);
            return File(myfile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);

        }

        /// <summary>
        /// Handles the upload and processing of an Excel file to import holiday data.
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
        public async Task<IActionResult> UploadExcel(IFormFile files)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (files != null)
                {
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

                            List<HolidayMasterViewModel> holidayMasterViewModels = new List<HolidayMasterViewModel>();

                            string Name = string.Empty;
                            string Date;

                            for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                            {
                                IRow row = sheet.GetRow(rowNo);

                                Name = row.GetCell(0) != null ? row.GetCell(0).ToString() : null;
                                Date = row.GetCell(1) != null ? row.GetCell(1).ToString() : null;

                                DateTime myDate = DateTime.ParseExact(Date, "MM/dd/yyyy",
                                       System.Globalization.CultureInfo.InvariantCulture);

                                HolidayMasterViewModel Hvm = new HolidayMasterViewModel();
                                Hvm.Name = Name;
                                Hvm.Date = myDate;

                                holidayMasterViewModels.Add(Hvm);
                            }

                            if (holidayMasterViewModels.Count() > 0)
                            {
                                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                                string requestBody = JsonConvert.SerializeObject(holidayMasterViewModels, Formatting.Indented);
                                response = await _apiHelper.PostAsync("Holiday/ImportExcelSave", requestBody, tokenValue);
                                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                                {
                                    return Json(response);
                                }
                                else
                                {
                                    return Json(response);
                                }
                                //ImportExcelSave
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
                _logger.LogError($"Holiday - UploadExcel  {ex}");
                return Json(response);

            }
            return Json(response);
        }

        /// <summary>
        /// Returns a partial view containing details of a holiday based on the provided model.
        /// </summary>
        /// <param name="poiDetailsViewModel">The <see cref="HolidayMasterViewModel"/> containing the details of the holiday to be displayed.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> that renders the "_PoiDetail" partial view with the provided holiday details.
        /// </returns>
        /// <remarks>
        /// This method accepts a <see cref="HolidayMasterViewModel"/> as a parameter and returns a partial view named "_PoiDetail".
        /// The partial view is populated with the details provided in the model. This is typically used to render a detailed view of 
        /// a specific holiday within a larger page without performing a full page reload.
        /// </remarks>
        [HttpPost]
        public ActionResult HolidayDetailList(HolidayMasterViewModel poiDetailsViewModel)
        {
            var aa = PartialView("_PoiDetail", poiDetailsViewModel);
            return aa;
        }

        /// <summary>
        /// Retrieves a list of holiday names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects representing the holiday names.
        /// If the request is unsuccessful or if an error occurs, a JSON object containing the error information is returned.
        /// </returns>
        /// <remarks>
        /// This method performs an asynchronous GET request to retrieve holiday names that can be used for filtering in a UI component. 
        /// The response data is deserialized into a list of <see cref="SelectListItem"/> objects. If an error occurs during the request, 
        /// or if the response is not successful, the method will return a JSON object with the appropriate status code and error message.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> GetHolidayNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Holiday/GetHolidayNameFilter", tokenValue);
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
                _logger.LogError($"Holiday - GetHolidayNameFilter  {ex}");
                return Json(response);
            }
        }
    }
}
