using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class EmailNoticeRecipientsController : Controller
    {
        private readonly ILogger<EmailNoticeRecipientsController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public EmailNoticeRecipientsController(ILogger<EmailNoticeRecipientsController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves a list of email notice recipients and returns it to the view.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a partial view containing a list of <see cref="EmailNoticeRecipientsViewModel"/> objects.
        /// If the API request is successful and data is returned, it deserializes the data into a list of <see cref="EmailNoticeRecipientsViewModel"/> objects and returns it as a partial view.
        /// If the API request fails or no data is returned, it returns a JSON response with an empty <see cref="EmailNoticeRecipientsViewModel"/> and a success status code.
        /// </returns>
        /// <remarks>
        /// This method sends a request to the API endpoint "EmailNoticeRecipients/GetEmailNoticeRecipientsList".
        /// It handles different scenarios:
        /// - If the API request is successful and data is returned, it deserializes the data into a list of <see cref="EmailNoticeRecipientsViewModel"/> objects and returns it as a partial view.
        /// - If the API request fails or no data is returned, it returns a JSON response containing an empty <see cref="EmailNoticeRecipientsViewModel"/> object with a success status code of 200.
        /// </remarks>
        public async Task<IActionResult> EmailNoticeRecipientsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            response = await _apiHelper.GetAsync("EmailNoticeRecipients/GetEmailNoticeRecipientsList", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                var emailNoticeRecipientsViewModel = JsonConvert.DeserializeObject<List<EmailNoticeRecipientsViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                return PartialView("_EmailNoticeRecipients", emailNoticeRecipientsViewModel);
            }
            else
            {
                return Json(new { data = new EmailNoticeRecipientsViewModel(), Code = 200 });
            }
        }

        /// <summary>
        /// Retrieves and displays the email notice recipients for the view.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> that returns a view containing an <see cref="EmailNoticeRecipientsViewModel"/>.
        /// If the API request is successful and data is returned, it deserializes the data into an <see cref="EmailNoticeRecipientsViewModel"/> object and returns it to the view.
        /// If the API request fails or no data is returned, it returns a view with a new instance of <see cref="EmailNoticeRecipientsViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// - Checks if there's a message stored in <see cref="TempData"/> and sets it to <see cref="ViewBag.Message"/> if available.
        /// - Sends a request to the API endpoint "EmailNoticeRecipients/GetEmailNoticeRecipients" to retrieve email notice recipients data.
        /// - If the API request is successful and data is returned, it deserializes the data into an <see cref="EmailNoticeRecipientsViewModel"/> object and returns it to the view.
        /// - If the API request fails or no data is returned, it returns a view with a new instance of <see cref="EmailNoticeRecipientsViewModel"/>.
        /// - In case of an exception, it logs the error and returns a JSON response with an empty <see cref="EmailNoticeRecipientsViewModel"/> object and a success status code of 200.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            try
            {
                //if (TempData["Message"] != null)
                //    ViewBag.Message = (string)TempData["Message"];
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("EmailNoticeRecipients/GetEmailNoticeRecipients", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var emailNoticeRecipientsViewModel = JsonConvert.DeserializeObject<EmailNoticeRecipientsViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(emailNoticeRecipientsViewModel);
                }
                else
                {
                    EmailNoticeRecipientsViewModel model = new EmailNoticeRecipientsViewModel();
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmailNoticeRecipients - EmailNoticeRecipients  {ex.Message}");
                return Json(new { data = new EmailNoticeRecipientsViewModel(), Code = 200 });
            }
        }

        /// <summary>
        /// Saves or updates the email notice recipients based on the provided view model.
        /// </summary>
        /// <param name="request">An <see cref="EmailNoticeRecipientsViewModel"/> object containing the data to be saved or updated.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the result of the save or update operation.
        /// If the operation is successful, it returns a JSON response with the result and stores the message in <see cref="TempData"/>.
        /// If the operation fails or the API response indicates an error, it returns a JSON response with the result and stores the error message in <see cref="TempData"/>.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// - Serializes the provided <see cref="EmailNoticeRecipientsViewModel"/> into a JSON string.
        /// - Sends a POST request to the API endpoint "EmailNoticeRecipients/UpdateEmailNoticeRecipients" with the serialized data and authorization token.
        /// - If the API response indicates success (HTTP status code 200) and contains data, it stores the response message in <see cref="TempData"/> and returns a JSON response with the result.
        /// - If the API response indicates an error or contains no data, it stores the response message in <see cref="TempData"/> and returns a JSON response with the result.
        /// - In case of an exception, it logs the error and returns a JSON response with an internal server error status code (500) and the exception message.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> SaveOrUpdateEmailNoticeRecipients(EmailNoticeRecipientsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("EmailNoticeRecipients/UpdateEmailNoticeRecipients", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    //TempData["Message"] = response.Message;
                    return Json(response);
                }
                else
                {
                    //TempData["Message"] = response.Message;
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"EmailNoticeRecipients - SaveOrUpdateEmailNoticeRecipients  {ex.Message}");
                return Json(response);
            }
        }
    }
}
