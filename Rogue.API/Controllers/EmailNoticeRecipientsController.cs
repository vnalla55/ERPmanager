using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class EmailNoticeRecipientsController : Controller
    {

        private readonly ILogger<EmailNoticeRecipientsController> _logger;
        private readonly IEmailNoticeRecipientsRepo _emailNoticeRecipientsRepo;
        private readonly IClaimsHelper _claimsHelper;

        public EmailNoticeRecipientsController(ILogger<EmailNoticeRecipientsController> logger, IEmailNoticeRecipientsRepo emailNoticeRecipientsRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _emailNoticeRecipientsRepo = emailNoticeRecipientsRepo;
            _claimsHelper = claimsHelper;
        }

        #region Update Email Notice Recipients

        /// <summary>
        /// Update email notice recipients in database.
        /// </summary>
        /// <param name="request"><see cref="EmailNoticeRecipientsViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update account detail type message.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("UpdateEmailNoticeRecipients")]
        public IActionResult UpdateEmailNoticeRecipients([FromBody] EmailNoticeRecipientsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _emailNoticeRecipientsRepo.UpdateEmailNoticeRecipients(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmailNoticeRecipientsController UpdateEmailNoticeRecipients - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetEmailNoticeRecipients

        /// <summary>
        /// Get all email notice recipients like AFEreview,Databasebackup,ExcessiveHours,FieldTicketReview  etc..
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with the  email notice recipients data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetEmailNoticeRecipients")]
        public IActionResult GetEmailNoticeRecipients()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _emailNoticeRecipientsRepo.GetEmailNoticeRecipients();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmailNoticeRecipientsController GetEmailNoticeRecipients - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetEmailNoticeRecipients

        /// <summary>
        /// Get all email notice recipients like Id,Emails,DisplayName,Action.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with the  email notice recipients list data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetEmailNoticeRecipientsList")]
        public IActionResult GetEmailNoticeRecipientsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _emailNoticeRecipientsRepo.GetEmailNoticeRecipientsList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmailNoticeRecipientsController GetEmailNoticeRecipientsList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
