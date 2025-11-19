using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using System.Net;
using System.Security.Claims;
using System;
using Microsoft.Extensions.Logging;
using Rogue.Web.Helpers;
using Rogue.Web.Models;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class NotificationController : Controller
    {
        private readonly ILogger<NotificationController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public NotificationController(ILogger<NotificationController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }


        /// <summary>
        /// Notification mark as read.
        /// </summary>
        /// <param name="id">The primary notification id which you to mark as read.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the mark as read operation.
        /// </returns>
        public async Task<IActionResult> MarkAsRead(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("Notification/MarkAsRead?id="+id, null, tokenValue);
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

                _logger.LogError($"Notification - MarkAsRead  {ex.Message}");
                return Json(response);
            }
        }
    }
}
