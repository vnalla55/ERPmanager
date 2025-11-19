using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class JobTicketTaxMasterController : Controller
    {
        private readonly ILogger<JobTicketTaxMasterController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public JobTicketTaxMasterController(ILogger<JobTicketTaxMasterController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the main view for the job ticket tax master, configuring dynamic grid columns based on user permissions.
        /// </summary>
        /// <returns>
        /// A view of the job ticket tax master page. The view is populated with dynamic grid columns if the data retrieval is successful.
        /// If there is an error or no data is returned, the columns list in the view is set to null.
        /// </returns>
        /// <remarks>
        /// This method checks user permissions before retrieving dynamic grid column configurations for the "JobTicketTaxMaster" grid.
        /// It performs an API call to fetch the column configuration and then deserializes the response into a list of <see cref="GridViewColumnDynamicViewModel"/> objects.
        /// The column list is assigned to the ViewBag for use in the view. If the data retrieval fails or no data is available, the ViewBag.CloumnList is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=JobTicketTaxMaster", tokenValue);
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
        /// Saves the dynamic grid column configurations for the "JobTicketTaxMaster" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the column configurations to be saved.</param>
        /// <returns>
        /// A JSON response indicating the result of the save operation. If the column list is empty, the response contains a data value of 0.
        /// Otherwise, it contains the result of the API call to save the grid column configurations.
        /// </returns>
        /// <remarks>
        /// This method first checks if the provided <paramref name="columnList"/> is empty. If it is, a response with a data value of 0 is returned.
        /// If the column list is not empty, it creates an <see cref="AddGirdColumn"/> object with the list and a predefined grid name ("JobTicketTaxMaster").
        /// The method then serializes this object to JSON and sends it to the API endpoint "Common/SaveGridColumn" using a POST request.
        /// The response from the API is returned as a JSON result.
        /// In case of an exception, an error is logged and the response contains details of the failure.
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
                agc.GridName = "JobTicketTaxMaster";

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
                _logger.LogError($"JobTicketTaxMaster - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configurations for the "JobTicketTaxMaster" grid.
        /// </summary>
        /// <returns>
        /// A JSON response containing the grid column configurations retrieved from the API. If the API call is successful, the response includes
        /// the data for the grid columns. If the API call fails, the response will contain error details.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with a query parameter specifying the grid name
        /// ("JobTicketTaxMaster"). The API returns the current dynamic column configurations for the specified grid.
        /// The response is returned as a JSON result. In case of an exception, an error is logged, and the response will contain details of the failure.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=JobTicketTaxMaster", tokenValue);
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
                _logger.LogError($"JobTicketTaxMaster - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of job ticket tax records based on the specified search criteria.
        /// </summary>
        /// <param name="request">The data source request model containing pagination and sorting information.</param>
        /// <param name="SearchText">The text to search for within job ticket tax records. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing a paginated list of job ticket tax records. If the API call is successful, the response includes the data
        /// and total count of records. If the API call fails or no data is returned, the response will be false or contain details of the failure.
        /// </returns>
        /// <remarks>
        /// This method creates a search request model containing the search text and the data source request model, serializes it into JSON format,
        /// and sends it to the API endpoint "JobTicketTaxMaster/GetAllJobTicketTax". The API returns the job ticket tax records and their total count.
        /// The result is formatted as a DataSourceResult, which includes the data and total record count for the pagination. In case of an exception,
        /// an error is logged, and the response will include the error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllJobTicketTax([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("JobTicketTaxMaster/GetAllJobTicketTax", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketTaxMasterViewModelData objDataResponse = JsonConvert.DeserializeObject<JobTicketTaxMasterViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"JobTicketTaxMaster - GetAllJobTicketTax  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the form for adding a new job ticket tax record.
        /// </summary>
        /// <returns>
        /// A partial view containing the form to add a new job ticket tax record. If the API call is successful and data is returned, the view
        /// will be populated with a <see cref="JobTicketTaxMasterViewModel"/> instance. If the API call fails or no data is returned, the view
        /// will still be displayed but with an empty <see cref="JobTicketTaxMasterViewModel"/> instance. In case of an exception, the view will
        /// also be displayed with an empty <see cref="JobTicketTaxMasterViewModel"/> instance.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "JobTicketTaxMaster/Add" to retrieve the necessary data for adding a job ticket tax record.
        /// If the response is successful, it deserializes the data into a <see cref="JobTicketTaxMasterViewModel"/> and returns the partial view
        /// with the model. It also sets the `IsViewOnly` and `IsAddUpdateText` ViewBag properties to control the view behavior. In case of failure
        /// or exceptions, it logs the error and returns the partial view with an empty model.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddJobTicketTax()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketTaxMasterViewModel jobTicketTaxMasterViewModel = JsonConvert.DeserializeObject<JobTicketTaxMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return PartialView("_AddJobTicketTax", jobTicketTaxMasterViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddJobTicketTax", new JobTicketTaxMasterViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMaster - AddJobTicketTax  {ex.Message}");
                return PartialView("_AddJobTicketTax", new JobTicketTaxMasterViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a job ticket tax record based on the provided view model.
        /// </summary>
        /// <param name="request">The <see cref="JobTicketTaxMasterViewModel"/> containing the details of the job ticket tax record to be saved or updated.</param>
        /// <returns>
        /// A JSON result containing the response from the API. If the API call is successful, it returns the response with the status code 200 (OK).
        /// If the API call fails or does not return data, it returns the response received from the API. In case of an exception, the response will
        /// have a status code 500 (Internal Server Error) and will include the exception message.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <see cref="JobTicketTaxMasterViewModel"/> into a JSON request body and sends a POST request to
        /// the API endpoint "JobTicketTaxMaster/Save" to either save a new record or update an existing one. It uses the token obtained from
        /// the claims of the currently authenticated user for authentication. The method handles the API response and logs any exceptions that occur.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(JobTicketTaxMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("JobTicketTaxMaster/Save", requestBody, tokenValue);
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

                _logger.LogError($"JobTicketTaxMaster - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific job ticket tax record for editing based on the provided ID.
        /// </summary>
        /// <param name="jobTicketTaxId">The ID of the job ticket tax record to be edited.</param>
        /// <returns>
        /// A partial view containing the details of the job ticket tax record for editing. If the API call is successful and data is returned,
        /// the partial view is populated with the details of the record. If the API call fails or does not return data, an empty view model
        /// is passed to the partial view. In case of an exception, the response will have a status code 500 (Internal Server Error) and will
        /// include the exception message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "JobTicketTaxMaster/Edit" with the specified job ticket tax ID to retrieve
        /// the details of the record. It uses the token obtained from the claims of the currently authenticated user for authentication.
        /// If the API call is successful, it deserializes the response data into a <see cref="JobTicketTaxMasterViewModel"/> and returns it
        /// to the partial view for editing. In case of an exception, the error is logged and a response with an error message is returned.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string jobTicketTaxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/Edit?jobTicketTaxId=" + jobTicketTaxId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    JobTicketTaxMasterViewModel jobTicketTaxMasterViewModel = JsonConvert.DeserializeObject<JobTicketTaxMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddJobTicketTax", jobTicketTaxMasterViewModel);
                }
                return PartialView("_AddJobTicketTax", new JobTicketTaxMasterViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"JobTicketTaxMaster - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a job ticket tax record based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the job ticket tax record to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation. If the API call is successful and data is returned, the response
        /// contains the result of the operation. If the API call fails or does not return data, the response contains the error details.
        /// In case of an exception, the response will have a status code 500 (Internal Server Error) and will include the exception message.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API endpoint "JobTicketTaxMaster/Delete" with the specified job ticket tax ID to perform
        /// the deletion. It uses the token obtained from the claims of the currently authenticated user for authentication.
        /// If the API call is successful, it returns the response data as JSON. If there is an exception, the error is logged and a response
        /// with an error message is returned.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("JobTicketTaxMaster/Delete?jobTicketTaxId=" + Id, tokenValue);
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

                _logger.LogError($"JobTicketTaxMaster - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of counties for the given state agency ID and returns it as a JSON response.
        /// </summary>
        /// <param name="stateAgenecyId">The ID of the state agency for which counties are being retrieved.</param>
        /// <returns>
        /// A JSON response containing a list of counties represented as <see cref="SelectListItem"/> objects. If the API call is successful and
        /// data is returned, the response includes the list of counties. If the API call fails or the data is not available, the response
        /// contains the error details.
        /// In case of an exception, the response will have a status code 500 (Internal Server Error) and will include the exception message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "JobTicketTaxMaster/FillCounty" with the specified state agency ID to retrieve
        /// the list of counties. It uses the token obtained from the claims of the currently authenticated user for authentication.
        /// If the API call is successful, the list of counties is deserialized from the response data and returned as JSON. If there is an
        /// exception, the error is logged and a response with an error message is returned.
        /// </remarks>
        public async Task<IActionResult> FillCountyDdl(Guid stateAgenecyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/FillCounty?stateAgenecyId=" + stateAgenecyId, tokenValue);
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
                _logger.LogError($"JobTicketTaxMaster - FillCountyDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of cities for the given county ID and returns it as a JSON response.
        /// </summary>
        /// <param name="countyId">The ID of the county for which cities are being retrieved.</param>
        /// <returns>
        /// A JSON response containing a list of cities represented as <see cref="SelectListItem"/> objects. If the API call is successful and
        /// data is returned, the response includes the list of cities. If the API call fails or the data is not available, the response
        /// contains the error details.
        /// In case of an exception, the response will have a status code 500 (Internal Server Error) and will include the exception message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "JobTicketTaxMaster/FillCity" with the specified county ID to retrieve
        /// the list of cities. It uses the token obtained from the claims of the currently authenticated user for authentication.
        /// If the API call is successful, the list of cities is deserialized from the response data and returned as JSON. If there is an
        /// exception, the error is logged and a response with an error message is returned.
        /// </remarks>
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
                _logger.LogError($"JobTicketTaxMaster - FillCityDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of state agencies for job tickets and returns it as a JSON response.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of state agencies represented as <see cref="SelectListItem"/> objects. If the API call is successful
        /// and data is returned, the response includes the list of state agencies. If the API call fails or the data is not available, the response
        /// contains the error details.
        /// In case of an exception, the response will have a status code 500 (Internal Server Error) and will include the exception message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "JobTicketTaxMaster/JobTicketStateAgencyNameFilter" to retrieve a list of state agencies
        /// for job tickets. It uses the token obtained from the claims of the currently authenticated user for authentication.
        /// If the API call is successful, the list of state agencies is deserialized from the response data and returned as JSON. If there is an
        /// exception, the error is logged and a response with an error message is returned.
        /// </remarks>
        public async Task<IActionResult> JobTicketStateAgencyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/JobTicketStateAgencyNameFilter", tokenValue);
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
                _logger.LogError($"JobTicketTaxMaster - JobTicketStateAgencyNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of county names for job ticket tax masters and returns it as a JSON response.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of counties represented as <see cref="SelectListItem"/> objects. If the API call is successful
        /// and data is returned, the response includes the list of counties. If the API call fails or the data is not available, the response
        /// contains the error details.
        /// In case of an exception, the response will have a status code 500 (Internal Server Error) and will include the exception message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "JobTicketTaxMaster/JobTicketTaxMasterCountyNameFilter" to retrieve a list of counties
        /// for job ticket tax masters. It uses the token obtained from the claims of the currently authenticated user for authentication.
        /// If the API call is successful, the list of counties is deserialized from the response data and returned as JSON. If there is an
        /// exception, the error is logged and a response with an error message is returned.
        /// </remarks>
        public async Task<IActionResult> JobTicketTaxMasterCountyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/JobTicketTaxMasterCountyNameFilter", tokenValue);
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
                _logger.LogError($"JobTicketTaxMaster - JobTicketTaxMasterCountyNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of city names for job ticket tax masters and returns it as a JSON response.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of cities represented as <see cref="SelectListItem"/> objects. If the API call is successful
        /// and data is returned, the response includes the list of cities. If the API call fails or the data is not available, the response
        /// contains the error details.
        /// In case of an exception, the response will have a status code 500 (Internal Server Error) and will include the exception message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "JobTicketTaxMaster/JobTicketTaxMasterCityNameFilter" to retrieve a list of cities
        /// for job ticket tax masters. It uses the token obtained from the claims of the currently authenticated user for authentication.
        /// If the API call is successful, the list of cities is deserialized from the response data and returned as JSON. If there is an
        /// exception, the error is logged and a response with an error message is returned.
        /// </remarks>
        public async Task<IActionResult> JobTicketTaxMasterCityNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/JobTicketTaxMasterCityNameFilter", tokenValue);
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
                _logger.LogError($"JobTicketTaxMaster - JobTicketTaxMasterCityNameFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
