using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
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
    public class EmployeeCertificateController : Controller
    {
        private readonly ILogger<EmployeeCertificateController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public EmployeeCertificateController(ILogger<EmployeeCertificateController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the Employee Certificate module, including dynamic grid columns.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> representing the view of the Employee Certificate index page.
        /// If the API call to fetch grid column configuration is successful (HTTP status code 200) and data is returned,
        /// the dynamic grid columns are retrieved and set in <see cref="ViewBag.CloumnList"/> for rendering in the view.
        /// If the API call fails or returns no data, <see cref="ViewBag.CloumnList"/> is set to null.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// - Retrieves the authorization token from the claims of the current user.
        /// - Sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the query parameter "gridName=EmployeeCertificate".
        /// - If the API response indicates success and contains data, it deserializes the response data into a list of <see cref="GridViewColumnDynamicViewModel"/> objects
        ///   and sets this list in <see cref="ViewBag.CloumnList"/> for use in the view.
        /// - If the API response indicates failure or no data is returned, it sets <see cref="ViewBag.CloumnList"/> to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=EmployeeCertificate", tokenValue);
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
        /// Saves or updates the dynamic grid column configuration for the Employee Certificate module.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved or updated.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> containing a JSON response with the result of the operation.
        /// If the <paramref name="columnList"/> is empty, the response data is set to 0.
        /// If the API call to "Common/SaveGridColumn" is successful (HTTP status code 200), the response is returned as is.
        /// If the API call fails, the response is returned with the failure details.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// - Checks if the <paramref name="columnList"/> is empty. If it is, sets the response data to 0 and returns it.
        /// - Creates an instance of <see cref="AddGirdColumn"/> and assigns the <paramref name="columnList"/> and the grid name "EmployeeCertificate" to it.
        /// - Retrieves the authorization token from the claims of the current user.
        /// - Serializes the <see cref="AddGirdColumn"/> object to JSON format.
        /// - Sends a POST request to the API endpoint "Common/SaveGridColumn" with the serialized JSON and the authorization token.
        /// - Returns the JSON response based on the API call result. If the call is successful, it returns the response; otherwise, it returns the response with error details.
        /// - Logs any exceptions that occur during the process with the error message.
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
                agc.GridName = "EmployeeCertificate";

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
                _logger.LogError($"EmployeeCertificate - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the Employee Certificate module.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> containing a JSON response with the grid column configuration.
        /// If the API call to "Common/GetGridViewColumnDynamic" is successful (HTTP status code 200), the response with the column configuration is returned.
        /// If the API call fails or if there is an error during the process, the response with failure details is returned.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// - Retrieves the authorization token from the claims of the current user.
        /// - Sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the grid name "EmployeeCertificate" and the authorization token.
        /// - Returns the JSON response based on the API call result. If the call is successful, it returns the response with the grid column configuration; otherwise, it returns the response with error details.
        /// - Logs any exceptions that occur during the process with the error message.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=EmployeeCertificate", tokenValue);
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
                _logger.LogError($"EmployeeCertificate - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of employee certificates based on search criteria and expiration parameters.
        /// </summary>
        /// <param name="request">The data source request parameters for pagination and sorting.</param>
        /// <param name="SearchText">The text to search for in employee certificates. If null or whitespace, no search filtering is applied.</param>
        /// <param name="expiredInDays">The number of days within which certificates are considered expired. Default value is -1, meaning no filter is applied.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> containing a JSON response with the employee certificate data.
        /// If the API call to "User/GetEmployeeCertificateList" is successful (HTTP status code 200), the response includes the employee certificate list and total count.
        /// If the API call fails or if there is an error during the process, a JSON response with failure details is returned.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// - Creates a search request model with the provided search text, data source request parameters, and expiration filter.
        /// - Serializes the search request model to a JSON string.
        /// - Retrieves the authorization token from the claims of the current user.
        /// - Sends a POST request to the API endpoint "User/GetEmployeeCertificateList" with the serialized search request and authorization token.
        /// - Returns a JSON response containing the employee certificate data if the API call is successful. If the call fails, returns a JSON response with a false value.
        /// - Logs any exceptions that occur during the process with the error message.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllEmployeeCertificate([DataSourceRequest] DataSourceRequest request, string SearchText, int expiredInDays = -1)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    ExpiredInDays = expiredInDays
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("User/GetEmployeeCertificateList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeeCertificateListViewModelData objDataResponse = JsonConvert.DeserializeObject<EmployeeCertificateListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"EmployeeCertificate - GetAllEmployeeCertificate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Downloads a certificate for the specified user based on user ID and certificate mapping ID.
        /// </summary>
        /// <param name="userId">The unique identifier of the user for whom the certificate is to be downloaded.</param>
        /// <param name="certificatesMappingId">The unique identifier of the certificate mapping for the download request.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> representing the file download operation.
        /// If the API call to "User/DownloadCertificate" is successful (HTTP status code 200) and the file is found, the method returns a file result with the certificate.
        /// If the file is not found, it redirects to the "Index" action with a message indicating that no image was found.
        /// In case of an exception, it logs the error and returns a JSON response with an internal server error status and the exception message.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// - Retrieves the authorization token from the claims of the current user.
        /// - Sends a GET request to the API endpoint "User/DownloadCertificate" with the specified user ID and certificate mapping ID, along with the authorization token.
        /// - If the API response is successful and contains data, it reads the file from the specified path and returns it as a file result with the appropriate content type and file name.
        /// - If the file is not found, sets TempData to display a message and redirects to the "Index" action.
        /// - If an exception occurs during the process, logs the error and returns a JSON response with the internal server error status and the exception message.
        /// </remarks>
        [ValidateUserPermission("Download Certificate")]
        public async Task<IActionResult> DownloadDocument(Guid userId, Guid certificatesMappingId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/DownloadCertificate?userId=" + userId + "&certificatesMappingId=" + certificatesMappingId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(response.Data);
                    return File(bytes, GetContentType(response.Data), Path.GetFileName(response.Data));
                }
                //return null;
                TempData["IsMessageDisplay"] = "Yes";
                TempData["Message"] = "No Image Found";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"EmployeeCertificate - DownloadDocument  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Gets the content type of a file based on its file path or extension.
        /// </summary>
        /// <param name="path">The file path or name of the file for which the content type is to be determined.</param>
        /// <returns>
        /// A string representing the content type of the file. If the content type cannot be determined based on the file extension,
        /// the method returns "application/octet-stream" as a default content type.
        /// </returns>
        /// <remarks>
        /// This method uses the <see cref="FileExtensionContentTypeProvider"/> to determine the MIME type of the file based on its extension.
        /// If the provider cannot determine the content type for the given path, the method defaults to "application/octet-stream", 
        /// which is a generic binary stream type that can be used for files of unknown or unspecified types.
        /// </remarks
        private string GetContentType(string path)
        {
            var provider = new FileExtensionContentTypeProvider();

            if (!provider.TryGetContentType(path, out string contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }


        #region DropDown Filter
        /// <summary>
        /// Retrieves a list of employee names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing employee names. If the request is unsuccessful or
        /// no data is found, it returns a JSON result with the response code and message indicating the failure.
        /// </returns>
        /// <remarks>
        /// This action method makes an asynchronous GET request to the "User/EmployeeCertificateEmployeeNameFilter" endpoint to retrieve
        /// a list of employee names. The data is expected to be a JSON array of <see cref="SelectListItem"/> objects, which are then returned as a
        /// JSON response. In case of an error or if the response does not contain data, it will return an error response with appropriate status and message.
        /// </remarks>
        public async Task<IActionResult> EmployeeCertificateEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/EmployeeCertificateEmployeeNameFilter", tokenValue);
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
                _logger.LogError($"EmployeeCertificate - EmployeeCertificateEmployeeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of filters for employee certificates.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the filter options for employee certificates. 
        /// If the request is unsuccessful or no data is found, it returns a JSON result with the response code and message indicating the failure.
        /// </returns>
        /// <remarks>
        /// This action method makes an asynchronous GET request to the "User/EmployeeCertificateFilter" endpoint to retrieve a list of filter options
        /// for employee certificates. The data is expected to be a JSON array of <see cref="SelectListItem"/> objects, which are then returned as a
        /// JSON response. In case of an error or if the response does not contain data, it will return an error response with appropriate status and message.
        /// </remarks>
        public async Task<IActionResult> EmployeeCertificateFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/EmployeeCertificateFilter", tokenValue);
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
                _logger.LogError($"EmployeeCertificate - EmployeeCertificateFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of branch filters for employee certificates.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the branch filter options for employee certificates. 
        /// If the request is unsuccessful or no data is found, it returns a JSON result with the response code and message indicating the failure.
        /// </returns>
        /// <remarks>
        /// This action method makes an asynchronous GET request to the "User/EmployeeCertificateBranchFilter" endpoint to retrieve a list of branch
        /// filter options for employee certificates. The data is expected to be a JSON array of <see cref="SelectListItem"/> objects, which are then
        /// returned as a JSON response. In case of an error or if the response does not contain data, it will return an error response with appropriate
        /// status and message.
        /// </remarks>
        public async Task<IActionResult> EmployeeCertificateBranchFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/EmployeeCertificateBranchFilter", tokenValue);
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
                _logger.LogError($"EmployeeCertificate - EmployeeCertificateBranchFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of department filters for employee certificates.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the department filter options for employee certificates.
        /// If the request is unsuccessful or no data is found, it returns a JSON result with the response code and message indicating the failure.
        /// </returns>
        /// <remarks>
        /// This action method makes an asynchronous GET request to the "User/EmployeeCertificateDepartmentFilter" endpoint to retrieve a list of department
        /// filter options for employee certificates. The data is expected to be a JSON array of <see cref="SelectListItem"/> objects, which are then
        /// returned as a JSON response. In case of an error or if the response does not contain data, it will return an error response with appropriate
        /// status and message.
        /// </remarks>
        public async Task<IActionResult> EmployeeCertificateDepartmentFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/EmployeeCertificateDepartmentFilter", tokenValue);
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
                _logger.LogError($"EmployeeCertificate - EmployeeCertificateDepartmentFilter  {ex.Message}");
                return Json(response);
            }
        }
        #endregion
    }
}
