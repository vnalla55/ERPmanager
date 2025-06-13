using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{

    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<UserController> _logger;
        private readonly IUserRepo _userRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IHostEnvironment _hostEnvironment;

        public UserController(ILogger<UserController> logger, IUserRepo userRepo, IClaimsHelper claimsHelper, IHostEnvironment hostEnvironment)
        {
            _logger = logger;
            _userRepo = userRepo;
            _claimsHelper = claimsHelper;
            _hostEnvironment = hostEnvironment;
        }
        #endregion

        #region GetAllUser 
        /// <summary>
        /// Retrieves a list of users based on the specified search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing search parameters.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of users if the request is successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllUsers")]
        public IActionResult GetAllUsers([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _userRepo.GetAllUsers(request);
                if (result != null)
                {
                    response = result;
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

                _logger.LogError($"UserController GetAllUser - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get Employee Certificate List 
        /// <summary>
        /// Retrieves a list of employee certificates based on the specified search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing search parameters.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of certificates if the request is successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetEmployeeCertificateList")]
        public IActionResult GetEmployeeCertificateList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _userRepo.GetEmployeeCertificateList(request);
                if (result != null)
                {
                    response = result;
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

                _logger.LogError($"UserController GetEmployeeCertificateList - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetAuthLog
        /// <summary>
        /// Retrieves authentication(login) logs based on the specified search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing search parameters.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of authentication logs if the request is successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAuthLog")]
        public IActionResult GetAuthLog([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _userRepo.GetAuthLog(request);
                if (result != null)
                {
                    response = result;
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

                _logger.LogError($"UserController GetAuthLog - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save => Save & Update
        /// <summary>
        /// Saves user information. If the user ID is provided, it updates the existing user; otherwise, it creates a new user.
        /// </summary>
        /// <param name="request">An instance of <see cref="UserModel"/> containing user details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the save operation if successful.
        /// - A 400 status code if the input values are invalid or if the phone number or social security number contain non-numeric characters.
        /// - A 409 status code if the user already exists (duplicate email or username).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] UserModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.FirstName) || string.IsNullOrEmpty(request.LastName) || string.IsNullOrEmpty(request.UserName) || request.BranchLocationId == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (!string.IsNullOrEmpty(request.PhoneNumber) && !request.PhoneNumber.All(Char.IsDigit))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PhoneNumberOnlyAllowNumberMsg;
                    return StatusCode(response.Code, response);
                }
                if (!string.IsNullOrEmpty(request.SocialSecurityNo) && !request.SocialSecurityNo.All(Char.IsDigit))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.SocialSecurityNoOnlyAllowNumberMsg;
                    return StatusCode(response.Code, response);
                }
                if (request.IsEnable == true && string.IsNullOrEmpty(request.EmailId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.EmailIsRequired;

                    return StatusCode(response.Code, response);
                }

                var isDuplicate = _userRepo.IsDuplicateRecord(request.EmailId, request.UserName, request.ID);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = "User's UserName Or EmailId already exists!";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ID != Guid.Empty)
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
                response = _userRepo.SaveUser(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Saves user information. If the user ID is provided, it updates the existing user; otherwise, it creates a new user.
        /// </summary>
        /// <param name="request">An instance of <see cref="UserModel"/> containing user details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the save operation if successful.
        /// - A 400 status code if the input values are invalid or if the phone number or social security number contain non-numeric characters.
        /// - A 409 status code if the user already exists (duplicate email or username).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("CreateOrUpdate")]
        public IActionResult CreateOrUpdate([FromBody] UserViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.FirstName) || string.IsNullOrEmpty(request.LastName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (!string.IsNullOrEmpty(request.PhoneNumber) && !request.PhoneNumber.All(Char.IsDigit))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PhoneNumberOnlyAllowNumberMsg;
                    return StatusCode(response.Code, response);
                }

                var isDuplicate = _userRepo.IsDuplicateRecord(request.EmailId, request.UserName, request.ID);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = "User's UserName Or EmailId already exists!";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ID != Guid.Empty)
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
                response = _userRepo.CreateOrUpdate(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves user information for editing based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the user information if the request is successful.
        /// - A 400 status code if the user ID is invalid or missing.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(Id))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _userRepo.GetUser(Guid.Parse(Id));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves user information for editing based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the user information if the request is successful.
        /// - A 400 status code if the user ID is invalid or missing.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("EditUser")]
        public IActionResult EditUser(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(Id))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _userRepo.GetUserById(Guid.Parse(Id));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Avalable assign list
        /// <summary>
        /// Get all available assign list.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the user information if the request is successful.
        /// - A 400 status code if the user ID is invalid or missing.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAvalableAssignList")]
        public IActionResult GetAvalableAssignList(AddUserAssetViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.GetAvailableAssetList(model.UserId, model.AssignAssetIds);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a user based on the provided user ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the user is successfully deleted.
        /// - A 400 status code if the user ID is invalid or missing.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(Id))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _userRepo.DeleteUser(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Retrieves data for adding a new user based on the currently authenticated user's ID.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result data if successful.
        /// - A 404 status code if no record is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add([FromQuery] long branchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _userRepo.Add(Guid.Parse(userId), branchId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("AddUser")]
        public IActionResult AddUser()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _userRepo.AddUser();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Branch Mapping Data
        /// <summary>
        /// Retrieves the branch mapping data for a specified branch location.
        /// </summary>
        /// <param name="branchLocationId">The unique identifier for the branch location.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no branch mapping data is found for the given branch location ID.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the branch mapping data with a status code of <see cref="HttpStatusCode.OK"/>.
        /// </returns>
        [HttpGet]
        [Route("FillBranchMappingData")]
        public IActionResult FillBranchMappingData(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _userRepo.FillBranchMappingData(Guid.Parse(userId),branchLocationId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController FillBranchMappingData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region FillRolesForListing
        /// <summary>
        /// Retrieves a list of roles for display or selection in a listing.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of roles if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("FillRolesForListing")]
        public IActionResult FillRolesForListing()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _userRepo.FillRolesForListing();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController FillRolesForListing - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Change Password
        /// <summary>
        /// Changes the user's password based on the provided old password, new password, and confirmation.
        /// </summary>
        /// <param name="request">An instance of <see cref="ChangePasswordViewModel"/> containing the old and new passwords and their confirmation.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the password change if successful.
        /// - A 400 status code if the request is invalid (e.g., missing old or new passwords, or if passwords do not match).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("ChangePassword")]
        public IActionResult ChangePassword(ChangePasswordViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                if (request == null || userId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(request.OldPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please Enter Old Password.";

                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(request.NewPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please Enter New Password.";

                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(request.ConfirmPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please Enter Confirm Password.";

                    return StatusCode(response.Code, response);
                }
                if (request.NewPassword != request.ConfirmPassword)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = $"New password and confirm password do not match.";

                    return StatusCode(response.Code, response);
                }
                response = _userRepo.ChangePassword(request, userId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController ChangePassword - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Reset User Password 
        /// <summary>
        /// Resets the user's password based on the provided new password and its confirmation.
        /// </summary>
        /// <param name="request">An instance of <see cref="ResetUserPasswordViewModel"/> containing the new password and its confirmation.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the password reset if successful.
        /// - A 400 status code if the request is invalid (e.g., missing new or confirm passwords, or if passwords do not match).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("ResetUserPassword")]
        public IActionResult ResetUserPassword(ResetUserPasswordViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                if (request == null || userId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(request.NewPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please Enter New Password.";

                    return StatusCode(response.Code, response);
                }
                if (string.IsNullOrEmpty(request.ConfirmPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please Enter Confirm Password.";

                    return StatusCode(response.Code, response);
                }
                if (request.NewPassword != request.ConfirmPassword)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = $"New password and confirm password do not match.";

                    return StatusCode(response.Code, response);
                }
                response = _userRepo.ResetUserPassword(request, userId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController ResetUserPassword - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Change Driver ApprovedStatus
        /// <summary>
        /// Changes the approved or reject status of a driver based on the provided request information.
        /// </summary>
        /// <param name="request">An instance of <see cref="ApproveRejectViewModel"/> containing the driver's ID, approval status, and optional rejection reason.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the status change if successful.
        /// - A 400 status code if the request is invalid (e.g., missing ID, invalid approval status, or missing rejection reason when rejected).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("ChangeDriverApprovedStatus")]
        public IActionResult ChangeDriverApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count < 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _userRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController ChangeDriverApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DownloadCertificate
        /// <summary>
        /// Downloads the certificate for the specified user and certificate mapping ID.
        /// </summary>
        /// <param name="userId">The unique identifier of the user whose certificate is to be downloaded.</param>
        /// <param name="certificatesMappingId">The unique identifier of the certificate mapping record.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the file path if the certificate is found and can be accessed.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("DownloadCertificate")]
        public ActionResult DownloadCertificate(Guid userId, Guid certificatesMappingId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userCertificatesMappingviewModel = _userRepo.GetCertificate(userId, certificatesMappingId);
                if (userCertificatesMappingviewModel != null && !string.IsNullOrEmpty(userCertificatesMappingviewModel.ImageFullPath))
                {
                    string path = $"{ userCertificatesMappingviewModel.ImageFullPath }";
                    var filePath = _hostEnvironment.ContentRootPath.ToString() + path;
                    response.Data = filePath;
                }
                else
                {
                    response.Data = null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController DownloadCertificate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }
        #endregion

        #region GetUsersByEmployeeTitleId
        /// <summary>
        /// Retrieves users based on the provided list of employee title IDs.
        /// </summary>
        /// <param name="employeeTitleId">A list of unique identifiers for employee titles.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of users if successful.
        /// - A 400 status code if the list of employee title IDs is empty.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetUsersByEmployeeTitleId")]
        public IActionResult GetUsersByEmployeeTitleId(List<Guid> employeeTitleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (employeeTitleId.Count() == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _userRepo.GetUsersByEmployeeTitleId(employeeTitleId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController GetUsersByEmployeeTitleId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region  AddEdit Document
        /// <summary>
        /// Retrieves or updates a document for a specific user and certificate mapping ID.
        /// </summary>
        /// <param name="userId">The unique identifier of the user associated with the document.</param>
        /// <param name="certificateMappingId">The unique identifier of the certificate mapping record.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the document information if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddEditDocument")]
        public ActionResult AddEditDocument(Guid userId, Guid certificateMappingId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.AddEditDocument(userId, certificateMappingId);
                if (response != null && response.Data != null && certificateMappingId != Guid.Empty)
                {
                    response.Data.ImageFullPath = _hostEnvironment.ContentRootPath.ToString() + response.Data.ImageFullPath;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController AddEditDocument - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }

        #endregion

        #region AddUserPerformanceReview
        /// <summary>
        /// Retrieves or initiates a performance review for the specified user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user for whom the performance review is to be added.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the performance review operation if successful.
        /// - A 400 status code if the user ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddUserPerformanceReview")]
        public ActionResult AddUserPerformanceReview(Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (userId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _userRepo.AddUserPerformanceReview(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController AddUserPerformanceReview - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region SaveUserPerformanceReview
        /// <summary>
        /// Saves or updates a user performance review based on the provided review details.
        /// </summary>
        /// <param name="request">An instance of <see cref="UserPerformanceReviewViewModel"/> containing the performance review details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the save or update operation if successful.
        /// - A 400 status code if the request is invalid (e.g., missing required dates).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveUserPerformanceReview")]
        public IActionResult SaveUserPerformanceReview([FromBody] UserPerformanceReviewViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.StartsFromDate == null || request.EndToDate == null || request.SupervisorSignDate == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != Guid.Empty)
                    request.UpdatedBy = Guid.Parse(userId);
                else
                    request.CreatedBy = Guid.Parse(userId);
                response = _userRepo.SaveUserPerformanceReview(request, false);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController SaveUserPerformanceReview - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get UserPerformance Review
        /// <summary>
        /// Retrieves the performance review for a specific user based on the provided ID.
        /// </summary>
        /// <param name="id">The unique identifier of the performance review to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the performance review details if successful.
        /// - A 400 status code if the ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetUserPerformanceReview")]
        public ActionResult GetUserPerformanceReview(Guid id)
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
                response = _userRepo.GetUserPerformanceReview(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController GetUserPerformanceReview - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get UserSystem Export
        /// <summary>
        /// Retrieves the system export data for a specific user based on the provided ID.
        /// </summary>
        /// <param name="id">The unique identifier of the user for whom to retrieve system export data.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the system export data if successful.
        /// - A 400 status code if the ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetUserSystemExport")]
        public ActionResult GetUserSystemExport(Guid id)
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
                response = _userRepo.GetUserSystemExportData(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController GetUserSystemExport - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Employee User List 
        /// <summary>
        /// Retrieves a list of employees based on the provided search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing the search criteria.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the employee user list if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetEmployeeUserList")]
        public IActionResult GetEmployeeUserList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _userRepo.GetEmployeeUserList(request);
                if (result != null)
                {
                    response = result;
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

                _logger.LogError($"UserController GetEmployeeUserList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region EmployeeUserStatusChange
        /// <summary>
        /// Updates the status of an employee user based on the provided model.
        /// </summary>
        /// <param name="model">An instance of <see cref="EmployeeUserStatusChangeViewModel"/> containing the employee user ID and the new status.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the status change if successful.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("EmployeeUserStatusChange")]
        public IActionResult EmployeeUserStatusChange(EmployeeUserStatusChangeViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (model.Id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _userRepo.EmployeeUserStatusChange(model);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController EmployeeUserStatusChange - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get Driver User List 
        /// <summary>
        /// Retrieves a list of drivers based on the provided search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing the search criteria.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the employee user list if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetDriverUserList")]
        public IActionResult GetDriverUserList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _userRepo.GetDriverUserList(request);
                if (result != null)
                {
                    response = result;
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

                _logger.LogError($"UserController GetDriverUserList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DropDown Filter
        #region EmployeeCertificateEmployeeNameFilter
        /// <summary>
        /// Retrieves a list of employee names for filtering employee certificates.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of employee names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("EmployeeCertificateEmployeeNameFilter")]
        public IActionResult EmployeeCertificateEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.EmployeeCertificateEmployeeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController EmployeeCertificateEmployeeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region EmployeeCertificateFilter
        /// <summary>
        /// Retrieves a list of employee certificates for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of employee certificates if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("EmployeeCertificateFilter")]
        public IActionResult EmployeeCertificateFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.EmployeeCertificateFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController EmployeeCertificateFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region EmployeeCertificateBranchFilter
        /// <summary>
        /// Retrieves a list of employee certificates filtered by branch.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of employee certificates filtered by branch if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("EmployeeCertificateBranchFilter")]
        public IActionResult EmployeeCertificateBranchFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.EmployeeCertificateBranchFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController EmployeeCertificateBranchFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region EmployeeCertificateDepartmentFilter
        /// <summary>
        /// Retrieves a list of employee certificates filtered by department.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of employee certificates filtered by department if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("EmployeeCertificateDepartmentFilter")]
        public IActionResult EmployeeCertificateDepartmentFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.EmployeeCertificateDepartmentFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController EmployeeCertificateDepartmentFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region EmployeeListEmployeeNameFilter
        /// <summary>
        /// Retrieves a list of employees filtered by employee name.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of employees filtered by employee name if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("EmployeeListEmployeeNameFilter")]
        public IActionResult EmployeeListEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.EmployeeListEmployeeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController EmployeeListEmployeeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region EmployeeListSupervisorFilter
        /// <summary>
        /// Retrieves a list of employees filtered by their supervisor.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of employees filtered by supervisor if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("EmployeeListSupervisorFilter")]
        public IActionResult EmployeeListSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.EmployeeListSupervisorFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController EmployeeListSupervisorFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region EmployeeListAssignedUserFilter
        /// <summary>
        /// Retrieves a list of employees filtered by assigned users.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of employees filtered by assigned users if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("EmployeeListAssignedUserFilter")]
        public IActionResult EmployeeListAssignedUserFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.EmployeeListAssignedUserFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController EmployeeListAssignedUserFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region EmployeeListEmployeeTitleFilter
        /// <summary>
        /// Retrieves a list of employee titles for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of employee titles if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("EmployeeListEmployeeTitleFilter")]
        public IActionResult EmployeeListEmployeeTitleFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.EmployeeListEmployeeTitleFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController EmployeeListEmployeeTitleFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region EmployeeListEmployeeNameFilter
        /// <summary>
        /// Retrieves a list of Drivers filtered by employee name.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of Drivers filtered by employee name if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("DriverListDriverNameFilter")]
        public IActionResult DriverListDriverNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.DriverListDriverNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController DriverListEmployeeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region EmployeeListSupervisorFilter
        /// <summary>
        /// Retrieves a list of Drivers filtered by their supervisor.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of Drivers filtered by supervisor if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("DriverListSupervisorFilter")]
        public IActionResult DriverListSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.DriverListSupervisorFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController DriverListSupervisorFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region EmployeeListAssignedUserFilter
        /// <summary>
        /// Retrieves a list of employees filtered by assigned users.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of employees filtered by assigned users if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("DriverListAssignedUserFilter")]
        public IActionResult DriverListAssignedUserFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.DriverListAssignedUserFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController DriverListAssignedUserFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region EmployeeListEmployeeTitleFilter
        /// <summary>
        /// Retrieves a list of Drivers titles for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of Drivers titles if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("DriverListEmployeeTitleFilter")]
        public IActionResult DriverListEmployeeTitleFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.DriverListEmployeeTitleFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController DriverListEmployeeTitleFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region GetAuthLogListEmailFilter
        /// <summary>
        /// Retrieves a list of email addresses for filtering authentication logs.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of emails if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAuthLogListEmailFilter")]
        public IActionResult GetAuthLogListEmailFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.GetAuthLogListEmailFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController GetAuthLogListEmailFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetAuthLogListIPFilter
        /// <summary>
        /// Retrieves a list of IP addresses for filtering authentication logs.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of IP addresses if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAuthLogListIPFilter")]
        public IActionResult GetAuthLogListIPFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.GetAuthLogListIPFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController GetAuthLogListIPFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #endregion

        #region User List Dropdown filter

        #region GetUserListUserNameFilter
        /// <summary>
        /// Retrieves a list of usernames for filtering user lists.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of usernames if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetUserListUserNameFilter")]
        public IActionResult GetUserListUserNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.GetUserListUserNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController GetUserListUserNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetUserListFullNameFilter
        /// <summary>
        /// Retrieves a list of full names for filtering user lists.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of full names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetUserListFullNameFilter")]
        public IActionResult GetUserListFullNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.GetUserListFullNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController GetUserListFullNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetUserListEmailFilter
        /// <summary>
        /// Retrieves a list of email addresses for filtering user lists.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of email addresses if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetUserListEmailFilter")]
        public IActionResult GetUserListEmailFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.GetUserListEmailFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController GetUserListEmailFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetUserListPhoneNoFilter
        /// <summary>
        /// Retrieves a list of phone numbers for filtering user lists.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of phone numbers if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetUserListPhoneNoFilter")]
        public IActionResult GetUserListPhoneNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _userRepo.GetUserListPhoneNoFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController GetUserListPhoneNoFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #endregion

        #region My Profile Add
        /// <summary>
        /// Retrieves the profile information for the current user.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the profile information if successful.
        /// - A 404 status code if no profile is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddProfile")]
        public IActionResult AddProfile()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _userRepo.AddProfile(Guid.Parse(userId));
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates the profile information for the current user.
        /// </summary>
        /// <param name="request">The profile information to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the profile was saved or updated successfully.
        /// - A 400 status code if the request is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("ProfileSave")]
        public IActionResult ProfileSave([FromBody] UserProfileViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.FirstName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ID != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }

                response = _userRepo.SaveMyProfile(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController ProfileSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Change ApprovedStatus PayRiase
       
        [HttpPost]
        [Route("ChangeApprovedStatusPR")]
        public IActionResult ChangeApprovedStatusPR(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count < 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _userRepo.ChangeApprovedStatusPR(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController ChangeDriverApprovedStatusPR - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Change ApprovedStatus Emp Transfer

        [HttpPost]
        [Route("ChangeApprovedStatusET")]
        public IActionResult ChangeApprovedStatusET(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdsLong == null || request.IdsLong.Count < 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _userRepo.ChangeApprovedStatusET(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserController ChangeDriverApprovedStatusET - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        
        [HttpPost]
        [Route("ActivateUsers")]
        public IActionResult ActivateUsers([FromBody] List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!ids.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response = _userRepo.ActivateUsers(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController ActivateUsers - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
