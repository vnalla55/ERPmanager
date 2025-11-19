using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using System;
using System.Net;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class EmployeePerformanceReview : Controller
    {
        private readonly ILogger<EmployeePerformanceReview> _logger;
        private readonly IApiHelper _apiHelper;
        public EmployeePerformanceReview(ILogger<EmployeePerformanceReview> logger, IApiHelper apiHelper)
        {
            _logger = logger;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves and displays user performance review details based on the provided performance review ID (prId).
        /// </summary>
        /// <param name="prId">The unique identifier for the performance review.</param>
        /// <returns>
        /// A view containing the user performance review details. If the performance review data is successfully retrieved,
        /// it is passed to the view as a <see cref="UserPerformanceReviewViewModel"/> object. If no data is found or an error occurs,
        /// an empty <see cref="UserPerformanceReviewDetailViewModel"/> object is returned to the view.
        /// </returns>
        /// <remarks>
        /// This action method sends a GET request to the "EmployeeSignPerformance/GetUserPerformanceReview" endpoint with
        /// the specified performance review ID. The response data is deserialized into a <see cref="UserPerformanceReviewViewModel"/>.
        /// If the request fails or an exception occurs, the error is logged, and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> Index(string prId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _apiHelper.GetAsync("EmployeeSignPerformance/GetUserPerformanceReview?prId=" + prId);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserPerformanceReviewViewModel userPerformanceReviewViewModel = JsonConvert.DeserializeObject<UserPerformanceReviewViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(userPerformanceReviewViewModel);
                }
                return View(new UserPerformanceReviewDetailViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"EmployeePerformanceReview - Index  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates the performance review details for a user.
        /// </summary>
        /// <param name="request">The <see cref="UserPerformanceReviewViewModel"/> object containing the performance review details to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. If the operation is successful, the response
        /// will have an OK status code. If there is an error or failure, the response will contain details of the failure.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <see cref="UserPerformanceReviewViewModel"/> object into a JSON request body and sends
        /// a POST request to the "EmployeeSignPerformance/SaveUserPerformanceReview" endpoint. The server's response is checked for
        /// an OK status code. In case of an error, the exception message is logged, and the response is returned to the client.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdatePerfReview(UserPerformanceReviewViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("EmployeeSignPerformance/SaveUserPerformanceReview", requestBody);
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
                _logger.LogError($"EmployeePerformanceReview - SaveOrUpdatePerfReview  {ex.Message}");
                return Json(response);
            }
        }
    }
}
