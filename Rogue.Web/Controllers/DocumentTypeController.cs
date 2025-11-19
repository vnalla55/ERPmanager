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
    public class DocumentTypeController : Controller
    {
        private readonly ILogger<DocumentTypeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public DocumentTypeController(ILogger<DocumentTypeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves and displays the grid view column configuration for the "DocumentType" grid.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns the view for the index page.
        /// The view is populated with grid view column configuration data, which is fetched from an API.
        /// If the API request is successful and data is returned, it is used to populate the <see cref="ViewBag.CloumnList"/>
        /// property with a list of <see cref="GridViewColumnDynamicViewModel"/> objects representing the grid column configuration.
        /// If the API request fails or no data is returned, the <see cref="ViewBag.CloumnList"/> property is set to null.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to retrieve the grid view column configuration for the "DocumentType" grid.
        /// The data returned from the API is deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> objects.
        /// The resulting list is then stored in the <see cref="ViewBag.CloumnList"/> property for use in the view.
        /// If the API request fails or the data is not available, <see cref="ViewBag.CloumnList"/> will be set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=DocumentType", tokenValue);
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
        /// Saves or updates the grid column configuration for the "DocumentType" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved or updated.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON response indicating the result of the save or update operation.
        /// The response will contain an <see cref="ApiResponseModel"/> object with information about the success or failure of the operation.
        /// If the <paramref name="columnList"/> is empty, the response data will be set to 0.
        /// If the save or update operation is successful, the response code will be <see cref="HttpStatusCode.OK"/>.
        /// If the operation fails, the response will include the error details.
        /// </returns>
        /// <remarks>
        /// This method processes a list of grid column configurations and sends it to the API for saving or updating.
        /// The <paramref name="columnList"/> is serialized into a JSON string and sent to the API endpoint "Common/SaveGridColumn".
        /// The method handles different scenarios:
        /// - If <paramref name="columnList"/> is empty, it sets the response data to 0 and returns this as the result.
        /// - If the API request is successful, it returns the API response.
        /// - If an exception occurs during the process, it logs the error and returns the API response with an internal server error code.
        /// </remarks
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
                agc.GridName = "DocumentType";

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
                _logger.LogError($"DocumentType - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the "DocumentType" grid.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON response containing the dynamic grid column configuration.
        /// The response will be an <see cref="ApiResponseModel"/> object with information about the grid columns.
        /// If the request is successful and the API returns data, the response will include the grid column configuration.
        /// If the request fails or no data is returned, the response will include the error details or a null value.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint "Common/GetGridViewColumnDynamic" to fetch the current configuration of grid columns for "DocumentType".
        /// The method handles different scenarios:
        /// - If the API request is successful and returns data, it returns the JSON representation of the response.
        /// - If the request fails or no data is returned, it returns the JSON response with the failure details.
        /// - If an exception occurs during the process, it logs the error and returns the JSON response with the exception details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=DocumentType", tokenValue);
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
                _logger.LogError($"DocumentType - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all document types based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request model containing paging, sorting, and filtering information.</param>
        /// <param name="SearchText">The text to filter document types by. If null or empty, no filtering is applied.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON response containing the document type data.
        /// The response will be a <see cref="DataSourceResult"/> object with the document type data and total count.
        /// If the request is successful and the API returns data, the response will include the document type data and total count.
        /// If the request fails or no data is returned, the response will include a boolean value indicating failure.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint "DocumentType/GetAllDocumentType" to retrieve a list of document types.
        /// The method handles different scenarios:
        /// - If the API request is successful and returns data, it returns a <see cref="DataSourceResult"/> object with the document type data and total count.
        /// - If the request fails or no data is returned, it returns a boolean value indicating failure.
        /// - If an exception occurs during the process, it logs the error and returns a JSON response with the exception details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllDocumentType([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("DocumentType/GetAllDocumentType", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    DocumentTypeViewModelData objDataResponse = JsonConvert.DeserializeObject<DocumentTypeViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"DocumentType - GetAllDocumentType  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the view for adding a new document type.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a partial view for adding a document type.
        /// If the API request is successful and returns data, it returns the partial view with the document type model.
        /// If the request fails or no data is returned, it returns the partial view with a new, empty <see cref="DocumentTypeViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint "DocumentType/Add" to retrieve the data required for adding a new document type.
        /// It handles different scenarios:
        /// - If the API request is successful and returns data, it deserializes the data into a <see cref="DocumentTypeViewModel"/> object and returns the partial view with this model.
        /// - If the request fails or no data is returned, it returns the partial view with a new, empty <see cref="DocumentTypeViewModel"/>.
        /// - If an exception occurs during the process, it logs the error and returns the partial view with a new, empty <see cref="DocumentTypeViewModel"/>.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddDocumentType()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("DocumentType/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    DocumentTypeViewModel documentTypeViewModel = JsonConvert.DeserializeObject<DocumentTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Add";
                    return PartialView("_AddDocumentType", documentTypeViewModel);
                }
                else
                {
                    return PartialView("_AddDocumentType", new DocumentTypeViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentType - AddDocumentType  {ex.Message}");
                return PartialView("_AddDocumentType", new DocumentTypeViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a document type based on the provided <see cref="DocumentTypeViewModel"/>.
        /// </summary>
        /// <param name="request">The <see cref="DocumentTypeViewModel"/> object containing the details of the document type to be saved or updated.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON result indicating the success or failure of the operation.
        /// If the API request is successful, it returns a JSON response containing the result of the save or update operation.
        /// If the API request fails or an error occurs, it returns a JSON response indicating the error and logs the exception.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint "DocumentType/Save" with the serialized <see cref="DocumentTypeViewModel"/> object.
        /// It handles different scenarios:
        /// - If the API request is successful and returns data, it returns a JSON response with the result of the operation.
        /// - If the request fails or no data is returned, it still returns a JSON response with the result of the operation.
        /// - If an exception occurs during the process, it logs the error and returns a JSON response with an internal server error code and the exception message.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(DocumentTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("DocumentType/Save", requestBody, tokenValue);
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

                _logger.LogError($"DocumentType - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of a document type for editing based on the provided document type ID.
        /// </summary>
        /// <param name="documentTypeId">The ID of the document type to be edited.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a partial view for editing a document type.
        /// If the API request is successful and returns data, it returns a partial view with the <see cref="DocumentTypeViewModel"/> populated with the document type details.
        /// If the API request fails or no data is returned, it returns a partial view with a new <see cref="DocumentTypeViewModel"/> instance.
        /// In case of an exception, it logs the error and returns a JSON response indicating an internal server error.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint "DocumentType/Edit" with the document type ID as a query parameter.
        /// It handles different scenarios:
        /// - If the API request is successful and returns data, it populates the view with the document type details for editing.
        /// - If the request fails or no data is returned, it still returns a partial view with an empty <see cref="DocumentTypeViewModel"/> instance.
        /// - If an exception occurs during the process, it logs the error and returns a JSON response with an internal server error code and the exception message.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string documentTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("DocumentType/Edit?assetLocationId=" + documentTypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    DocumentTypeViewModel documentTypeViewModel = JsonConvert.DeserializeObject<DocumentTypeViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddDocumentType", documentTypeViewModel);
                }
                return PartialView("_AddDocumentType", new DocumentTypeViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"DocumentType - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a document type based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the document type to be deleted.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON response indicating the result of the delete operation.
        /// If the API request is successful and returns data, it returns a JSON response with the result of the delete operation.
        /// If the API request fails or no data is returned, it still returns a JSON response with the result of the operation.
        /// In case of an exception, it logs the error and returns a JSON response indicating an internal server error.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint "DocumentType/Delete" with the document type ID as a query parameter.
        /// It handles different scenarios:
        /// - If the API request is successful, it returns a JSON response with the result of the delete operation.
        /// - If the request fails or no data is returned, it still returns a JSON response with the result of the operation.
        /// - If an exception occurs during the process, it logs the error and returns a JSON response with an internal server error code and the exception message.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("DocumentType/Delete?assetLocationId=" + Id, tokenValue);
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

                _logger.LogError($"DocumentType - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of document locations for use in a filter dropdown.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON response with a list of <see cref="SelectListItem"/> objects.
        /// If the API request is successful and returns data, it returns a JSON response with the list of document locations.
        /// If the API request fails or no data is returned, it returns a JSON response with the result of the operation.
        /// In case of an exception, it logs the error and returns a JSON response indicating an internal server error.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint "DocumentType/DocumentLocationFilter".
        /// It handles different scenarios:
        /// - If the API request is successful and data is returned, it deserializes the data into a list of <see cref="SelectListItem"/> objects and returns it as a JSON response.
        /// - If the API request fails or no data is returned, it returns a JSON response with the result of the operation.
        /// - If an exception occurs during the process, it logs the error and returns a JSON response with an internal server error code and the exception message.
        /// </remarks>
        public async Task<IActionResult> DocumentLocationFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("DocumentType/DocumentLocationFilter", tokenValue);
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
                _logger.LogError($"DocumentType - DocumentLocationFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of document types for use in a filter dropdown.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON response with a list of <see cref="SelectListItem"/> objects.
        /// If the API request is successful and returns data, it returns a JSON response with the list of document types.
        /// If the API request fails or no data is returned, it returns a JSON response with the result of the operation.
        /// In case of an exception, it logs the error and returns a JSON response indicating an internal server error.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint "DocumentType/DocumentTypeFilter".
        /// It handles different scenarios:
        /// - If the API request is successful and data is returned, it deserializes the data into a list of <see cref="SelectListItem"/> objects and returns it as a JSON response.
        /// - If the API request fails or no data is returned, it returns a JSON response with the result of the operation.
        /// - If an exception occurs during the process, it logs the error and returns a JSON response with an internal server error code and the exception message.
        /// </remarks>
        public async Task<IActionResult> DocumentTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("DocumentType/DocumentTypeFilter", tokenValue);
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
                _logger.LogError($"DocumentType - DocumentTypeFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
