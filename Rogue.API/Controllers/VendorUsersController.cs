using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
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
    public class VendorUsersController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<VendorUsersController> _logger;
        private readonly IVendorUserRepo _vendorUserRepo;
        private readonly IVendorClaimHelper _vendorclaimsHelper;

        public VendorUsersController(ILogger<VendorUsersController> logger, IVendorUserRepo vendorUserRepo, IVendorClaimHelper vendorclaimsHelper)
        {
            _logger = logger;
            _vendorUserRepo = vendorUserRepo;
            _vendorclaimsHelper = vendorclaimsHelper;
        }
        #endregion

        #region Get Vendor Users
        /// <summary>
        /// Retrieves a list of vendor users based on the provided search criteria.
        /// </summary>
        /// <param name="request">The <see cref="SearchRequestModel"/> containing the search criteria.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor users if found.
        /// - A 404 status code if no vendor users are found.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetVendorUsers")]
        public IActionResult GetVendorUsers([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var vendorId = _vendorclaimsHelper.GetVendorIdFromClaims(User.Identity as ClaimsIdentity);
                response = _vendorUserRepo.GetVendorsUsers(request, vendorId);
                if (response != null)
                {
                    response.Data = response.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorUsersController GetVendorUsers - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save => Save & Update
        /// <summary>
        /// Saves or updates a vendor user's information.
        /// </summary>
        /// <param name="request">The <see cref="VendorUserViewModel"/> containing the user's information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the input values are invalid.
        /// - A 409 status code if the email ID already exists.
        /// - A 200 status code if the save or update operation is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] VendorUserViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.FirstName) || string.IsNullOrEmpty(request.LastName) || string.IsNullOrEmpty(request.PhoneNumber) ||
                    request.Email == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (request.Id == Guid.Empty && string.IsNullOrEmpty(request.Password))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please enter Password.";

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _vendorUserRepo.IsDuplicateEmailId(request.Email, request.Id);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"User's EmailId {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var vendorId = _vendorclaimsHelper.GetVendorIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != Guid.Empty)
                {
                    request.UpdatedBy = vendorId;
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = vendorId;
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _vendorUserRepo.SaveVendorUser(request, vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorUsersController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a vendor user based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the vendor user.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is invalid.
        /// - A 404 status code if the vendor user is not found.
        /// - A 200 status code with the vendor user details if successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorUserRepo.GetVendorUser(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorUsersController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add Vendor User
        /// <summary>
        /// Prepares the data required to add a new vendor user.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the data needed to add a vendor user if successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("AddVendorUser")]
        public IActionResult AddVendorUser()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorUserRepo.AddVendorUser();
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorUsersController AddVendorUser - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
