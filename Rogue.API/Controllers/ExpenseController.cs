using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ExpenseController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ExpenseController> _logger;
        private readonly IExpenseRepo _expenseRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IHostEnvironment _hostEnvironment;

        public ExpenseController(ILogger<ExpenseController> logger, IExpenseRepo purchaseOrderRepo, IClaimsHelper claimsHelper, IHostEnvironment hostEnvironment)
        {
            _logger = logger;
            _expenseRepo = purchaseOrderRepo;
            _claimsHelper = claimsHelper;
            _hostEnvironment = hostEnvironment;
        }
        #endregion

        #region Get Expense List
        /// <summary>
        /// Retrieves a list of expenses based on the provided search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing the search parameters.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the request.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no records are found that match the search criteria.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the expenses.
        /// <br/>If the retrieval is successful, the response will include the list of expenses in the <see cref="ApiResponseModel.Data"/> property.
        /// </returns>
        [HttpPost]
        [Route("GetExpenseList")]
        public IActionResult GetExpenseList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _expenseRepo.GetExpenseList(request);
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

                _logger.LogError($"ExpenseController GetExpenseList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates an expense based on the provided details.
        /// </summary>
        /// <param name="request">An instance of <see cref="ExpenseViewModel"/> containing the details of the expense to save or update.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required fields.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while saving the expense.
        /// <br/>If the save operation is successful, the response will include a success message and the result in the <see cref="ApiResponseModel.Data"/> property.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromForm] ExpenseViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null /*|| request.ExpenseTypeId <= 0*/ || string.IsNullOrEmpty(request.Reason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.ExpenseId != Guid.Empty)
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
                var result = _expenseRepo.SaveExpense(request, changesMadeby);
                if (!string.IsNullOrEmpty(result))
                {
                    response.Data = result;
                    response.Message = $"Expense {CommonString.SaveMsg}";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Expense {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of an expense based on the provided expense ID.
        /// </summary>
        /// <param name="expenseId">The unique identifier of the expense to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the expense.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided expense ID is empty or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the expense.
        /// <br/>If the operation is successful, the response will include the expense details in the <see cref="ApiResponseModel.Data"/> property.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid expenseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (expenseId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _expenseRepo.GetExpense(expenseId);
                response.Data = result;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes an expense based on the provided expense ID.
        /// </summary>
        /// <param name="expenseId">The unique identifier of the expense to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the deletion operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided expense ID is empty or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while deleting the expense.
        /// <br/>If the operation is successful, the response will include a message indicating whether the expense was successfully deleted.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid expenseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (expenseId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _expenseRepo.DeleteExpense(expenseId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete Expensies
        /// <summary>
        /// Deletes multiple expenses based on the provided list of expense IDs.
        /// </summary>
        /// <param name="ExpenseIds">An instance of <see cref="DeleteExpensies"/> containing the IDs of the expenses to delete.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the bulk deletion operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the model state is invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while deleting the expenses.
        /// <br/>If the operation is successful, the response will include a message indicating the result of the deletion operation.
        /// </returns>
        [HttpPost]
        [Route("DeleteExpensies")]
        public IActionResult DeleteExpensies(DeleteExpensies ExpenseIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (ModelState.IsValid)
                {
                    response = _expenseRepo.DeleteExpensies(ExpenseIds);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add
        /// <summary>
        /// Retrieves the data necessary for adding a new expense.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the data required for creating a new expense.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no data is available for the add operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the data.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _expenseRepo.Add();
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
                _logger.LogError($"ExpenseController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("AddItemDetail")]
        public IActionResult AddItemDetail()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _expenseRepo.AddItemDetail();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController AddEmployee - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the aprrove or reject status of an expense.
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> containing the details for updating the approval status, including the ID of the expense, the new status, and, if rejected, the reason for rejection.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the status change operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid (e.g., missing required fields or reject reason).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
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
                var result = _expenseRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
                response = result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete Expense Receipt
        /// <summary>
        /// Deletes an expense receipt based on the provided receipt ID.
        /// </summary>
        /// <param name="expenseReceiptId">The ID of the expense receipt to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the delete operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is invalid (i.e., empty GUID).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpDelete]
        [Route("DeleteExpenseReceipt")]
        public IActionResult DeleteExpenseReceipt(Guid expenseReceiptId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (expenseReceiptId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _expenseRepo.DeleteExpenseReceipt(expenseReceiptId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseController DeleteDocument - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Retrieves a list of GL types for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of GL types.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("GLTypeFilter")]
        public IActionResult GLTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _expenseRepo.GLTypeFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseController GLTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of employee names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of employee names.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("EmployeeNameFilter")]
        public IActionResult EmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _expenseRepo.EmployeeNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseController EmployeeNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Downloads a purchase order document by its ID.
        /// </summary>
        /// <param name="documentId">The unique identifier of the document to download.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> with the file path of the downloaded document if successful.
        /// Returns a <see cref="HttpStatusCode.InternalServerError"/> if the document cannot be found or an error occurs.
        /// </returns>
        [HttpGet]
        [Route("DownloadExpenseDocument")]
        public ActionResult DownloadExpenseDocument(Guid expenseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<string> filepaths = _expenseRepo.DownloadExpenseDocument(expenseId);
                if (filepaths != null)
                {
                    List<string> fileFullPath = new List<string>();
                    foreach (var item in filepaths)
                    {
                        fileFullPath.Add(_hostEnvironment.ContentRootPath.ToString() + $"{item}");
                    }
                    //string filePath = _hostEnvironment.ContentRootPath.ToString() + $"{filepath}";
                    response.Data = fileFullPath;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseController DownloadExpenseDocument - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);

        }

        [HttpGet]
        [Route("GetGlCodes")]
        public IActionResult GetGlCodes(string searchTerm, int page = 0, int pageSize = 25, Guid? crntGlCodeId = (Guid?)null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _expenseRepo.GetGlCodes(searchTerm,page,pageSize, crntGlCodeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseController GetGlCodes - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        [HttpPost]
        [Route("AllDelete")]
        public IActionResult AllDelete([FromBody] List<Guid> expIdS)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!expIdS.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response = _expenseRepo.AllDeleteExpense(expIdS);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ExpenseController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
