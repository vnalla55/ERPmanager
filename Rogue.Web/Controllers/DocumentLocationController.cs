using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class DocumentLocationController : Controller
    {
        private readonly ILogger<DocumentLocationController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public DocumentLocationController(ILogger<DocumentLocationController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Renders the default view for the Index action.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> representing the view for the Index action.
        /// </returns>
        /// <remarks>
        /// This method returns the view associated with the Index action. It does not perform any additional logic.
        /// The view rendered by this method is typically used to display the main page or dashboard for the associated controller.
        /// </remarks>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Retrieves a list of document locations based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters for filtering and paging the results.</param>
        /// <param name="SearchText">The search text used to filter the document locations.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> containing the JSON representation of the document location data.
        /// The response includes a data source result with the filtered document locations and the total count.
        /// If an error occurs, an error response is returned.
        /// </returns>
        /// <remarks>
        /// This method processes a POST request to fetch document locations from the server based on the provided search text and request parameters.
        /// The results are serialized into a <see cref="DataSourceResult"/> object and returned as JSON.
        /// In case of an error, the method logs the error and returns an internal server error response.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllDocumentLocation([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("DocumentLocation/GetAllDocumentLocation", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    DocumentLocationViewModelData objDataResponse = JsonConvert.DeserializeObject<DocumentLocationViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"DocumentLocation - GetAllDocumentLocation  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new document location.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that renders a partial view for adding a document location.
        /// If an exception occurs, it logs the error and returns the partial view with an empty <see cref="DocumentLocationViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method initializes the view for adding a new document location by returning the partial view "_AddDocumentLocation"
        /// with a new <see cref="DocumentLocationViewModel"/> instance. If an error occurs during this process, it logs the error
        /// and still returns the partial view with an empty model to ensure the view is rendered even in case of failure.
        /// </remarks>
        public IActionResult AddDocumentLocation()
        {
            try
            {
                return PartialView("_AddDocumentLocation", new DocumentLocationViewModel());
            }
            catch (Exception ex)
            {
                _logger.LogError($"DocumentLocation - AddDocumentLocation  {ex.Message}");
                return PartialView("_AddDocumentLocation", new DocumentLocationViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a document location based on the provided view model.
        /// </summary>
        /// <param name="request">The <see cref="DocumentLocationViewModel"/> containing the details of the document location to be saved or updated.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON response indicating the result of the save or update operation.
        /// The response contains status information and any relevant data. If an error occurs, the response code is set to 500
        /// (Internal Server Error), and the error message is logged.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <see cref="DocumentLocationViewModel"/> to JSON and sends it to the API for saving
        /// or updating the document location. If the API call is successful, it returns the API response as JSON. If the call fails,
        /// it still returns the API response, including any error details. In case of an exception, the method logs the error and
        /// returns a JSON response with a 500 status code.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(DocumentLocationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("DocumentLocation/Save", requestBody, tokenValue);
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

                _logger.LogError($"DocumentLocation - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific document location for editing.
        /// </summary>
        /// <param name="DocumentLocationId">The unique identifier of the document location to be edited.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a partial view containing the details of the document location to be edited.
        /// If the document location is found and successfully retrieved, it is passed to the partial view. If an error occurs or
        /// the document location cannot be found, a new <see cref="DocumentLocationViewModel"/> is passed to the partial view.
        /// In case of an exception, the method logs the error and returns a JSON response with a 500 status code.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to retrieve the document location details based on the provided ID. It then
        /// deserializes the response into a <see cref="DocumentLocationViewModel"/> and returns it to the partial view for editing.
        /// If an exception occurs during the process, the error is logged, and a JSON response with an error message is returned.
        /// </remarks>
        public async Task<IActionResult> Edit(string DocumentLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("DocumentLocation/Edit?id=" + DocumentLocationId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    DocumentLocationViewModel accountTypeViewModel = JsonConvert.DeserializeObject<DocumentLocationViewModel>(response.Data.ToString());
                    return PartialView("_AddDocumentLocation", accountTypeViewModel);
                }
                return PartialView("_AddDocumentLocation", new DocumentLocationViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"DocumentLocation - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a specific document location based on the provided identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the document location to be deleted.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a JSON response indicating the success or failure of the delete operation.
        /// If the delete operation is successful, the response contains status information indicating the operation was successful.
        /// If the operation fails or if an error occurs, the response will contain relevant status and error information.
        /// In case of an exception, the method logs the error and returns a JSON response with a 500 status code and the error message.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API to delete the document location identified by the provided ID. It then
        /// returns a JSON response with the result of the delete operation. If an exception occurs during the process,
        /// the error is logged, and a JSON response with an error message is returned.
        /// </remarks>
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("DocumentLocation/Delete?id=" + Id, tokenValue);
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

                _logger.LogError($"DocumentLocation - Delete  {ex.Message}");
                return Json(response);
            }
        }
    }
}
