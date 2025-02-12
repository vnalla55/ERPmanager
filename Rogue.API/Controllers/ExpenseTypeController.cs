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
    public class ExpenseTypeController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ExpenseTypeController> _logger;
        private readonly IExpenseTypeRepo _expenseTypeRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ExpenseTypeController(ILogger<ExpenseTypeController> logger, IExpenseTypeRepo expenseTypeRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _expenseTypeRepo = expenseTypeRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllExpenseType
        /// <summary>
        /// Retrieves all expense types based on the provided search criteria.
        /// </summary>
        /// <param name="request">The <see cref="SearchRequestModel"/> containing the search criteria.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of expense types if found.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no expense types are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetAllExpenseType")]
        public IActionResult GetAllExpenseType([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _expenseTypeRepo.GetAllExpenseType(request);
                if (result != null)
                {
                    response.Data = result;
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

                _logger.LogError($"ExpenseTypeController GetAllExpenseType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or update the expense type details.
        /// </summary>
        /// <param name="request">The <see cref="ExpenseTypeViewModel"/> containing the expense type details to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the outcome of the save operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid (e.g., missing required fields).
        /// <br/>Returns <see cref="HttpStatusCode.AlreadyReported"/> if an expense type with the same name already exists.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] ExpenseTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.ExpenseTypeName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _expenseTypeRepo.IsDuplicateExpenseTypeName(request.ExpenseTypeName, request.ExpenseTypeId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Expense Type Name {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ExpenseTypeId > 0)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                var result = _expenseTypeRepo.SaveExpenseType(request);
                if (result != null && result.ExpenseTypeId > 0)
                {
                    response.Data = result;
                    response.Message = $"Expense Type {CommonString.SaveMsg}";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Expense Type {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseTypeController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific expense type for editing.
        /// </summary>
        /// <param name="ExpenseTypeId">The ID of the expense type to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the expense type if found.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid (e.g., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the expense type.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long ExpenseTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (ExpenseTypeId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _expenseTypeRepo.GetExpenseType(ExpenseTypeId);
                response.Data = result;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseTypeController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a specific expense type based on the provided ID.
        /// </summary>
        /// <param name="ExpenseTypeId">The ID of the expense type to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid (e.g., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while deleting the expense type.
        /// <br/>If the delete operation is successful, the response will contain the ID of the deleted expense type and a success message.
        /// <br/>If the delete operation fails, the response will contain the ID and a failure message.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(long ExpenseTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (ExpenseTypeId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                long result = _expenseTypeRepo.DeleteExpenseType(ExpenseTypeId);
                if (result > 0)
                {
                    response.Data = result;
                    response.Message = $"Expense Type {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Data = result;
                    response.Message = $"Expense Type {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseTypeController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
