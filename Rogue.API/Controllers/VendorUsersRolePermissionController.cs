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
    public class VendorUsersRolePermissionController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection     

        private readonly ILogger<VendorUsersRolePermissionController> _logger;
        private readonly IVendorUserRolePermisssionRepo _vendorUserRolePermissionRepo;
        private readonly IVendorClaimHelper _vendorClaimsHelper;

        public VendorUsersRolePermissionController(ILogger<VendorUsersRolePermissionController> logger, IVendorUserRolePermisssionRepo vendorUserRolePermissionRepo, IVendorClaimHelper vendorClaimsHelper)
        {
            _logger = logger;
            _vendorUserRolePermissionRepo = vendorUserRolePermissionRepo;
            _vendorClaimsHelper = vendorClaimsHelper;
        }

        #endregion

        #region Get All UserRole Permission
        /// <summary>
        /// Retrieves all user role permissions based on the search criteria provided in the request.
        /// </summary>
        /// <param name="request">The search criteria model for filtering user role permissions.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A status code and response with user role permissions if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllUserRolePermission")]
        public IActionResult GetAllUserRolePermission([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorUserRolePermissionRepo.GetAllUserRolePermission(request);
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

                _logger.LogError($"VendorUsersController GetAllUserRolePermission - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save - Save & Update
        /// <summary>
        /// Saves or updates the role and permissions for a vendor user.
        /// </summary>
        /// <param name="request">The <see cref="VendorUserRoleViewModel"/> containing the role and permissions data.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing:
        /// - A 400 status code if the request is invalid.
        /// - A 409 status code if the role already exists.
        /// - A 200 status code if the save or update is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] VendorUserRoleViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null && string.IsNullOrEmpty(request.RoleName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _vendorUserRolePermissionRepo.IsDuplicateRole(request.RoleName, request.VendorRoleId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Role & Permission {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _vendorClaimsHelper.GetVendorIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.VendorRoleId != Guid.Empty)
                {
                    request.UpdatedBy = userId;
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = userId;
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _vendorUserRolePermissionRepo.SaveRolePermission(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorUsersRolePermissionController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a user role permission for editing based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user role permission to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the user role permission data in the response.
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
                response = _vendorUserRolePermissionRepo.GetUserRolePermisssion(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorUsersRolePermissionController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a user role permission based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the user role permission to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid Id)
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
                response = _vendorUserRolePermissionRepo.DeleteUserRolePermission(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorUsersRolePermissionController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
