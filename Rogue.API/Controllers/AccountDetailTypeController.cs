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
    public class AccountDetailTypeController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<AccountDetailTypeController> _logger;
        private readonly IAccountDetailTypeRepo _accountDetailTypeRepo;
        private readonly IClaimsHelper _claimsHelper;

        public AccountDetailTypeController(ILogger<AccountDetailTypeController> logger, IAccountDetailTypeRepo accountDetailTypeRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _accountDetailTypeRepo = accountDetailTypeRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllAccountDetailType

        /// <summary>
        /// Get all account detail type from database
        /// </summary>
        /// <param name="request"> <see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all account detail type if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllAccountDetailType")]
        public IActionResult GetAllAccountDetailType([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _accountDetailTypeRepo.GetAllAccountDetailType(request);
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

                _logger.LogError($"AccountDetailTypeController GetAllAccountDetailType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update account detail type in database.
        /// </summary>
        /// <param name="request"> <see cref="AccountDetailTypeViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update account detail type message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] AccountDetailTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.AccountDetailTypeName) || request.AccountId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.AccountDetailTypeId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _accountDetailTypeRepo.SaveAccountDetailType(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AccountDetailTypeController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get account detail type by perticular account detail type id from database.
        /// </summary>
        /// <param name="accountDetailTypeId">The AccountDetailType identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the account detail type data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid accountDetailTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (accountDetailTypeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _accountDetailTypeRepo.GetAccountDetailType(accountDetailTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AccountDetailTypeController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _accountDetailTypeRepo.Add();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete

        /// <summary>
        /// Delete account detail type by perticular account detail type id from database.
        /// </summary>
        /// <param name="accountDetailTypeId">The AccountDetailType identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid accountDetailTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (accountDetailTypeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _accountDetailTypeRepo.DeleteAccountDetailType(accountDetailTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AccountDetailTypeController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region FillAccountDetailType By accountTypeId

        /// <summary>
        /// Get all account detail type based on AccountType
        /// </summary>
        /// <param name="accountTypeId">The AccountType identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 200 status code if the retrieval is successful, with account detail type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("FillAccountDetailType")]
        public IActionResult FillAccountDetailType(Guid accountTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (accountTypeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _accountDetailTypeRepo.FillAccountDetailType(accountTypeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AccountDetailTypeController FillAccountDetailType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        /// <summary>
        /// This is use for grid column account type dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with account type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("AccountTypeFilter")]
        public IActionResult AccountTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _accountDetailTypeRepo.AccountTypeFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AccountDetailTypeController AccountTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

    }
}
