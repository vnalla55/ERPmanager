using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class OnboardingTemplateController : ControllerBase
    {

        private readonly ILogger<OnboardingTemplateController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IOnboardingTemplateRepo _onboardingTemplateRepo;


        public OnboardingTemplateController(ILogger<OnboardingTemplateController> logger, IClaimsHelper claimsHelper, IOnboardingTemplateRepo onboardingTemplateRepo)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _onboardingTemplateRepo = onboardingTemplateRepo;
        }

        #region GetAllOnboardingTemplate
        /// <summary>
        /// Retrieves all onboarding templates based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria for retrieving onboarding templates.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no onboarding templates are found based on the search criteria.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpPost]
        [Route("GetAllOnboardingTemplate")]
        public IActionResult GetAllOnboardingTemplate([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _onboardingTemplateRepo.GetAllOnboardingTemplate(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"OnboardingTemplateController GetAllOnboardingTemplate - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves the onboarding template. If the template ID is provided, updates the existing template; otherwise, creates a new one.
        /// </summary>
        /// <param name="request">The onboarding template data to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid.
        /// Returns <see cref="HttpStatusCode.AlreadyReported"/> if a duplicate onboarding template is detected.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] OnboardingTemplateViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.TemplateName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _onboardingTemplateRepo.IsDuplicateOnboardingTemplate(request.TemplateName, request.Id);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Onboarding Template {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _onboardingTemplateRepo.SaveOnboardingTemplate(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"OnboardingTemplateController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the onboarding template for the specified ID.
        /// </summary>
        /// <param name="id">The unique identifier of the onboarding template to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _onboardingTemplateRepo.GetOnboardingTemplate(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"OnboardingTemplateController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes the onboarding template with the specified ID.
        /// </summary>
        /// <param name="id">The unique identifier of the onboarding template to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the deletion operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion operation.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _onboardingTemplateRepo.DeleteOnboardingTemplate(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"OnboardingTemplateController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add
        /// <summary>
        /// This is use for grid column onboarding template name dropdown filter.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the addition operation.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the addition operation.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _onboardingTemplateRepo.Add();
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplateController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region OnboardingTemplateNameFilter
        /// <summary>
        /// Retrieves a list of onboarding templates by name.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the filtered onboarding template names.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpGet]
        [Route("OnboardingTemplateNameFilter")]
        public IActionResult OnboardingTemplateNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _onboardingTemplateRepo.OnboardingTemplateNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"OnboardingTemplateController OnboardingTemplateNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetApproveBy

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with approveby dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetApproveBy")]
        public IActionResult GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _onboardingTemplateRepo.GetApproveBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"OnboardingTemplateController GetApproveBy - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeApprovedStatus
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _onboardingTemplateRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"OnboardingTemplateController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}