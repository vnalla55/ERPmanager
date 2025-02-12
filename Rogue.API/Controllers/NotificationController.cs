using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Net;
using System.Security.Claims;
using System;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<NotificationController> _logger;
        private readonly INotificationRepo _notificationRepo;
        private readonly IClaimsHelper _claimsHelper;

        public NotificationController(ILogger<NotificationController> logger, INotificationRepo notificationRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _notificationRepo = notificationRepo;
            _claimsHelper = claimsHelper;
        }

        #endregion


        #region Mark As Read

        /// <summary>
        /// Notification mark as read in database.
        /// </summary>
        /// <param name="id">The Notification identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with mark as read notification message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("MarkAsRead")]
        public IActionResult MarkAsRead(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id ==Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                
                response = _notificationRepo.MarkAsRead(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"NotificationController MarkAsRead - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
